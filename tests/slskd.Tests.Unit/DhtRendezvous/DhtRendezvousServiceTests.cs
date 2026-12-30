// <copyright file="DhtRendezvousServiceTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.DhtRendezvous;

using System.Collections.Concurrent;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using MonoTorrent;
using MonoTorrent.Dht;
using MonoTorrent.Dht.Messages;
using Moq;
using slskd.DhtRendezvous;
using slskd.Mesh;
using slskd.Mesh.Overlay;
using Xunit;

public class DhtRendezvousServiceTests
{
    [Fact]
    public void ExposureConfigurationId_ReflectsPublicEndpointsButNotRetryTiming()
    {
        var options = new DhtRendezvousOptions();
        var original = DhtRendezvousService.ExposureConfigurationId(options);
        options.BootstrapTimeoutSeconds++;
        Assert.Equal(original, DhtRendezvousService.ExposureConfigurationId(options));
        options.AdvertisedOverlayPort = 51234;
        var changed = DhtRendezvousService.ExposureConfigurationId(options);
        Assert.NotEqual(original, changed);
        options.BootstrapRouters = ["router.invalid:1234"];
        Assert.NotEqual(changed, DhtRendezvousService.ExposureConfigurationId(options));
    }

    [Theory]
    [InlineData("127.0.0.1", 6)]
    [InlineData("::1", 18)]
    public void CompactEndpoint_RoundTripsNetworkBytes(string address, int length)
    {
        var ip = IPAddress.Parse(address);
        var original = new CompactEndPoint(ip, 50300);
        var bytes = new byte[length];
        Assert.True(original.TryWriteBytes(bytes, out var written));
        Assert.Equal(length, written);
        var decoded = CompactEndPoint.FromCompact(bytes, ip.AddressFamily);
        Assert.Equal(ip, new IPAddress(decoded.Address));
        Assert.Equal(50300, decoded.Port);
        Assert.Equal(original, decoded);
    }

    [Fact]
    public async Task Bootstrap_MissingNodeIdDoesNotConsumePendingQuery()
    {
        using var router = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        var port = ((IPEndPoint)router.Client.LocalEndPoint!).Port;
        using var engine = new DhtEngine();
        var factories = MonoTorrent.Factories.Default;
        var listener = factories.CreateDhtListener(factories.CreateUdpListener(new IPEndPoint(IPAddress.Loopback, 0)));
        await engine.SetListenerAsync(listener);
        await engine.SetBootstrapRoutersAsync(new[] { new BootstrapRouter("127.0.0.1", port) });
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await engine.StartAsync();
        try
        {
            var packet = await router.ReceiveAsync(timeout.Token);
            var query = KrpcMessage.Parse(packet.Buffer);
            var missingId = KrpcMessageEncoder.EncodeFindNodeResponse(query.TransactionId, default, default);
            var valid = KrpcMessageEncoder.EncodeFindNodeResponse(query.TransactionId, new byte[20], default);
            await router.SendAsync(missingId, packet.RemoteEndPoint, timeout.Token);
            await router.SendAsync(valid, packet.RemoteEndPoint, timeout.Token);

            // With no additional nodes the traversal must finish in NotReady.
            // Dropping the query after the first reply leaves it stuck in Initialising.
            while (engine.State == DhtState.Initialising)
            {
                await Task.Delay(20, timeout.Token);
            }

            Assert.Equal(DhtState.NotReady, engine.State);
        }
        finally
        {
            await engine.StopAsync();
        }
    }

    [Fact]
    public async Task EmptyTraversal_DoesNotConfirmDiscoveryOrAnnouncement()
    {
        using var engine = new DhtEngine();
        // A previously ready engine can lose all reachable nodes during an outage.
        typeof(DhtEngine).GetProperty(nameof(DhtEngine.State))!.SetValue(engine, DhtState.Ready);
        var hash = InfoHash.FromMemory(new byte[20]);
        Assert.False(await engine.GetPeersWithResponseAsync(hash));
        Assert.False(await engine.AnnounceWithResponseAsync(hash, 50300));
    }

    [Fact]
    public async Task Announce_StalledQueryReleasesCallerAndObservesLateFailure()
    {
        var pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.False(await DhtRendezvousService.WaitForAnnounceAsync(
            pending.Task, TimeSpan.Zero, CancellationToken.None));
        Assert.False(pending.Task.IsCompleted);
        pending.SetException(new InvalidOperationException("Late DHT failure"));
        Assert.True(await DhtRendezvousService.WaitForAnnounceAsync(
            Task.CompletedTask, TimeSpan.FromSeconds(1), CancellationToken.None));
    }

    [Fact]
    public async Task Announce_ShutdownInterruptsStalledQuery()
    {
        using var cts = new CancellationTokenSource();
        var pending = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var wait = DhtRendezvousService.WaitForAnnounceAsync(pending.Task, TimeSpan.FromMinutes(1), cts.Token);
        cts.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => wait);
        pending.SetResult();
    }

    [Fact]
    public async Task Bootstrap_StalledRouterReplacesEngineWithoutRestartingOverlay()
    {
        var overlay = new Mock<IMeshOverlayServer>();
        using var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance, overlay.Object, Mock.Of<IMeshOverlayConnector>(),
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            new MeshPeerManager(NullLogger<MeshPeerManager>.Instance),
            new DhtRendezvousOptions
            {
                Enabled = true,
                DhtPort = 0,
                BootstrapRouters = new[] { "127.0.0.1" },
                ColdBootstrapTimeoutSeconds = 2,
                BootstrapTimeoutSeconds = 2,
            });
        var field = typeof(DhtRendezvousService).GetField("_dhtEngine", BindingFlags.Instance | BindingFlags.NonPublic)!;
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        await service.StartAsync(timeout.Token);
        while (field.GetValue(service) is null)
        {
            await Task.Delay(20, timeout.Token);
        }

        var original = Assert.IsType<DhtEngine>(field.GetValue(service));
        while (field.GetValue(service) is not DhtEngine current || current == original)
        {
            await Task.Delay(20, timeout.Token);
        }

        Assert.True(original.Disposed);
        var recoveryStats = service.GetStats();
        Assert.True(recoveryStats.TotalDhtRecoveryAttempts >= 1);
        Assert.Equal("bootstrap-timeout", recoveryStats.LastDhtRecoveryReason);
        Assert.NotNull(recoveryStats.LastDhtRecoveryAt);
        overlay.Verify(server => server.StartAsync(It.IsAny<CancellationToken>()), Times.Once);
        await service.StopAsync(timeout.Token);
        Assert.Null(field.GetValue(service));
    }

    [Fact]
    public void CreateBootstrapRouters_UsesConfiguredHostsAndDefaultBittorrentPort()
    {
        var routers = DhtRendezvousService.CreateBootstrapRouters(
            new[] { " router.bittorrent.com ", "", "router.utorrent.com" });

        Assert.Equal(new[] { "router.bittorrent.com", "router.utorrent.com" }, routers.Select(router => router.Host));
        Assert.All(routers, router => Assert.Equal(6881, router.Port));
    }

    [Fact]
    public void CreateBootstrapRouters_UsesExplicitPortForControlledRouter()
    {
        var router = Assert.Single(DhtRendezvousService.CreateBootstrapRouters(new[] { "127.0.0.1:49152" }));

        Assert.Equal("127.0.0.1", router.Host);
        Assert.Equal(49152, router.Port);
    }

    [Fact]
    public async Task PublicDht_SendsBootstrapDatagramToConfiguredRouter()
    {
        using var router = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        var routerPort = ((IPEndPoint)router.Client.LocalEndPoint!).Port;
        var service = CreateDhtService(new DhtRendezvousOptions
        {
            Enabled = true,
            DhtPort = 0,
            BootstrapRouters = new[] { "127.0.0.1:" + routerPort },
        });

        try
        {
            await InvokeInitializeDhtAsync(service);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var datagram = await router.ReceiveAsync(timeout.Token);

            Assert.NotEmpty(datagram.Buffer);
            Assert.Equal(IPAddress.Loopback, datagram.RemoteEndPoint.Address);
        }
        finally
        {
            await service.StopAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task LanOnly_DoesNotSendBootstrapDatagramToConfiguredRouter()
    {
        using var router = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        var routerPort = ((IPEndPoint)router.Client.LocalEndPoint!).Port;
        var service = CreateDhtService(new DhtRendezvousOptions
        {
            Enabled = true,
            LanOnly = true,
            DhtPort = 0,
            BootstrapRouters = new[] { "127.0.0.1:" + routerPort },
        });

        try
        {
            await InvokeInitializeDhtAsync(service);
            await AssertNoDhtTrafficAsync(router);
        }
        finally
        {
            await service.StopAsync(CancellationToken.None);
        }
    }

    [Fact]
    public async Task DisabledDht_DoesNotSendBootstrapDatagramToConfiguredRouter()
    {
        using var router = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        var routerPort = ((IPEndPoint)router.Client.LocalEndPoint!).Port;
        var service = CreateDhtService(new DhtRendezvousOptions
        {
            Enabled = false,
            DhtPort = 0,
            BootstrapRouters = new[] { "127.0.0.1:" + routerPort },
        });

        try
        {
            await service.StartAsync(CancellationToken.None);
            await AssertNoDhtTrafficAsync(router);
        }
        finally
        {
            await service.StopAsync(CancellationToken.None);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task LanOnly_InitializesOverlayTransportWithoutPublicDhtEngine(bool sharedUdp)
    {
        using var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            Mock.Of<IMeshOverlayServer>(),
            Mock.Of<IMeshOverlayConnector>(),
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            new MeshPeerManager(NullLogger<MeshPeerManager>.Instance),
            new DhtRendezvousOptions { Enabled = true, LanOnly = true, DhtPort = 0 },
            Microsoft.Extensions.Options.Options.Create(new OverlayOptions { Enable = sharedUdp, ListenPort = 0 }));
        var initialize = typeof(DhtRendezvousService).GetMethod("InitializeDhtAsync", BindingFlags.Instance | BindingFlags.NonPublic)!;
        await (Task)initialize.Invoke(service, new object[] { CancellationToken.None })!;

        Assert.Null(typeof(DhtRendezvousService).GetField("_dhtEngine", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(service));
        var listener = typeof(DhtRendezvousService).GetField("_dhtListener", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(service);
        Assert.Equal(sharedUdp, listener is SharedMeshUdpListener);
        Assert.Equal(0, service.DhtNodeCount);
        Assert.False(service.IsDhtRunning);
        service.AddPeerEndpoint(new IPEndPoint(IPAddress.Loopback, 50305));
        Assert.Equal(IPAddress.Loopback, Assert.Single(service.GetDiscoveredPeers()).Address);
        Assert.Equal(0, await service.DiscoverPeersAsync());
        await service.AnnounceAsync();
    }

    [Fact]
    public void LanOnly_RejectsDhtPeerCallbacksBeforeTrackingOrConnection()
    {
        var connector = new Mock<IMeshOverlayConnector>();
        using var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            Mock.Of<IMeshOverlayServer>(), connector.Object,
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            new MeshPeerManager(NullLogger<MeshPeerManager>.Instance),
            new DhtRendezvousOptions { Enabled = true, LanOnly = true });

        InvokeOnPeersFound(service, CreatePeersFoundEventArgs("ipv4://203.0.113.10:50305"));
        Assert.Empty(service.GetDiscoveredPeers());
        connector.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task LanOnly_StartIsIdempotentAndStopReleasesTransport()
    {
        var overlay = new Mock<IMeshOverlayServer>();
        overlay.Setup(server => server.StartAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        overlay.Setup(server => server.StopAsync()).Returns(Task.CompletedTask);
        using var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            overlay.Object, Mock.Of<IMeshOverlayConnector>(),
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            new MeshPeerManager(NullLogger<MeshPeerManager>.Instance),
            new DhtRendezvousOptions { Enabled = true, LanOnly = true, DhtPort = 0 },
            Microsoft.Extensions.Options.Options.Create(new OverlayOptions
            {
                ListenPort = 0,
                EnableQuic = false,
                ShareQuicWithDhtPort = false,
            }));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        await service.StartAsync(timeout.Token);
        await service.StartAsync(timeout.Token);
        while (service.GetStats().StartedAt is null)
        {
            await Task.Delay(10, timeout.Token);
        }

        await service.StartAsync(timeout.Token);
        overlay.Verify(server => server.StartAsync(It.IsAny<CancellationToken>()), Times.Once);
        Assert.Equal(0, service.DhtNodeCount);
        await service.StopAsync(timeout.Token);
        Assert.Null(service.GetStats().StartedAt);
        Assert.False(service.IsDhtRunning);
        overlay.Verify(server => server.StopAsync(), Times.Once);
    }

    [Fact]
    public async Task LanOnly_StopDuringInitializationDoesNotRetainCompletedStartupState()
    {
        var entered = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var overlay = new Mock<IMeshOverlayServer>();
        overlay.Setup(server => server.StartAsync(It.IsAny<CancellationToken>())).Returns(async () =>
        {
            entered.TrySetResult(true);
            await release.Task;
        });
        overlay.Setup(server => server.StopAsync()).Returns(Task.CompletedTask);
        using var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            overlay.Object, Mock.Of<IMeshOverlayConnector>(),
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            new MeshPeerManager(NullLogger<MeshPeerManager>.Instance),
            new DhtRendezvousOptions { Enabled = true, LanOnly = true, DhtPort = 0 },
            Microsoft.Extensions.Options.Options.Create(new OverlayOptions
            {
                ListenPort = 0,
                EnableQuic = false,
                ShareQuicWithDhtPort = false,
            }));
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
        await service.StartAsync(timeout.Token);
        await entered.Task.WaitAsync(timeout.Token);
        var stopped = service.StopAsync(timeout.Token);
        release.TrySetResult(true);
        await stopped;
        Assert.Null(service.GetStats().StartedAt);
    }

    [Fact]
    public void ShouldShareDhtPortWithQuic_WhenConfiguredForSharedPortAndRuntimeAvailable_ReturnsRuntimeSupport()
    {
        var result = DhtRendezvousService.ShouldShareDhtPortWithQuic(
            new DhtRendezvousOptions
            {
                Enabled = true,
                DhtPort = 50305,
            },
            new OverlayOptions
            {
                Enable = true,
                EnableQuic = true,
                ShareQuicWithDhtPort = true,
                QuicListenPort = 50305,
                QuicBackendListenPort = 55305,
            });

        Assert.Equal(QuicRuntime.IsAvailable(), result);
    }

    [Fact]
    public void ShouldShareDhtPortWithQuic_WhenBackendUsesPublicPort_ReturnsFalse()
    {
        var result = DhtRendezvousService.ShouldShareDhtPortWithQuic(
            new DhtRendezvousOptions
            {
                Enabled = true,
                DhtPort = 50305,
            },
            new OverlayOptions
            {
                Enable = true,
                EnableQuic = true,
                ShareQuicWithDhtPort = true,
                QuicListenPort = 50305,
                QuicBackendListenPort = 50305,
            });

        Assert.False(result);
    }

    [Fact]
    public void ShouldUseSharedMeshUdpListener_WhenUdpOverlayUsesDhtPort_ReturnsTrue()
    {
        var result = DhtRendezvousService.ShouldUseSharedMeshUdpListener(
            new DhtRendezvousOptions
            {
                Enabled = true,
                DhtPort = 50305,
            },
            new OverlayOptions
            {
                Enable = true,
                ListenPort = 50305,
                EnableQuic = false,
            });

        Assert.True(result);
    }

    [Fact]
    public void ShouldUseSharedMeshUdpListener_WhenOverlayUsesSeparatePortAndQuicIsDisabled_ReturnsFalse()
    {
        var result = DhtRendezvousService.ShouldUseSharedMeshUdpListener(
            new DhtRendezvousOptions
            {
                Enabled = true,
                DhtPort = 50305,
            },
            new OverlayOptions
            {
                Enable = true,
                ListenPort = 50400,
                EnableQuic = false,
            });

        Assert.False(result);
    }

    [Fact]
    public void OnPeersFound_WhenRendezvousPeersAreDiscovered_TracksUnverifiedCandidateWithoutClaimingCircuitCapability()
    {
        var peerManager = new MeshPeerManager(NullLogger<MeshPeerManager>.Instance);
        var connector = new Mock<IMeshOverlayConnector>();
        connector
            .Setup(x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()))
            .ReturnsAsync(0);

        var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            Mock.Of<IMeshOverlayServer>(),
            connector.Object,
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            peerManager,
            new DhtRendezvousOptions { Enabled = true });

        InvokeOnPeersFound(service, CreatePeersFoundEventArgs("ipv4://203.0.113.10:50305"));

        var stats = peerManager.GetStatistics();
        var peer = peerManager.GetPeer("203.0.113.10:50305");

        Assert.NotNull(peer);
        Assert.Equal(1, stats.TotalPeers);
        Assert.Equal(1, stats.ActivePeers);
        Assert.Equal(0, stats.OnionRoutingPeers);
        Assert.Equal("dht-discovered", peer!.Version);
        Assert.False(peer.SupportsOnionRouting);
        Assert.Equal(IPAddress.Parse("203.0.113.10"), peer.GetBestAddress().Address);
    }

    [Fact]
    public async Task OnPeersFound_WhenImmediateOverlayConnectFails_PeerRemainsTrackedButNotCircuitCapable()
    {
        var peerManager = new MeshPeerManager(NullLogger<MeshPeerManager>.Instance);
        var connector = new Mock<IMeshOverlayConnector>();
        connector
            .Setup(x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()))
            .ReturnsAsync(0);

        var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            Mock.Of<IMeshOverlayServer>(),
            connector.Object,
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            peerManager,
            new DhtRendezvousOptions { Enabled = true });

        InvokeOnPeersFound(service, CreatePeersFoundEventArgs("ipv4://203.0.113.11:50305"));
        await Task.Delay(100);

        var circuitPeers = await peerManager.GetCircuitPeersAsync();
        var peer = peerManager.GetPeer("203.0.113.11:50305");

        Assert.Empty(circuitPeers);
        Assert.NotNull(peer);
        Assert.Equal("dht-discovered", peer!.Version);
        Assert.False(peer.SupportsOnionRouting);
    }

    [Fact]
    public async Task OnPeersFound_WhenCandidateUsesConfiguredDhtPort_IgnoresEndpoint()
    {
        var peerManager = new MeshPeerManager(NullLogger<MeshPeerManager>.Instance);
        var connector = new Mock<IMeshOverlayConnector>();

        var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            Mock.Of<IMeshOverlayServer>(),
            connector.Object,
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            peerManager,
            new DhtRendezvousOptions
            {
                Enabled = true,
                OverlayPort = 50305,
                DhtPort = 50306,
            });

        InvokeOnPeersFound(service, CreatePeersFoundEventArgs("ipv4://203.0.113.15:50306"));
        await Task.Delay(100);

        connector.Verify(x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()), Times.Never);
        Assert.Equal(0, service.DiscoveredPeerCount);
        Assert.Equal(0, peerManager.GetStatistics().TotalPeers);
        Assert.Equal(1, service.GetStats().TotalCandidatesSkippedDhtPort);
    }

    [Fact]
    public async Task OnPeersFound_WhenOverlayAndDhtPortsMatch_DoesNotFilterCandidate()
    {
        var peerManager = new MeshPeerManager(NullLogger<MeshPeerManager>.Instance);
        var connector = new Mock<IMeshOverlayConnector>();
        connector
            .Setup(x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()))
            .ReturnsAsync(0);

        var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            Mock.Of<IMeshOverlayServer>(),
            connector.Object,
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            peerManager,
            new DhtRendezvousOptions
            {
                Enabled = true,
                OverlayPort = 50305,
                DhtPort = 50305,
            });

        InvokeOnPeersFound(service, CreatePeersFoundEventArgs("ipv4://203.0.113.16:50305"));
        await Task.Delay(100);

        connector.Verify(x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()), Times.Once);
        Assert.Equal(1, service.DiscoveredPeerCount);
        Assert.Equal(1, service.GetStats().TotalCandidatesAccepted);
    }

    [Fact]
    public void GetBootstrapTimeoutSeconds_UsesAdaptiveWarmColdAndLanOnlyWindows()
    {
        var options = new DhtRendezvousOptions
        {
            LanOnly = false,
            BootstrapTimeoutSeconds = 120,
            ColdBootstrapTimeoutSeconds = 180,
            LanOnlyBootstrapTimeoutSeconds = 30,
        };

        Assert.Equal(120, DhtRendezvousService.GetBootstrapTimeoutSeconds(options, savedNodeTableBytes: 256));
        Assert.Equal(180, DhtRendezvousService.GetBootstrapTimeoutSeconds(options, savedNodeTableBytes: 0));

        options.LanOnly = true;

        Assert.Equal(30, DhtRendezvousService.GetBootstrapTimeoutSeconds(options, savedNodeTableBytes: 0));
        Assert.Equal(30, DhtRendezvousService.GetBootstrapTimeoutSeconds(options, savedNodeTableBytes: 256));
    }

    private static void InvokeOnPeersFound(DhtRendezvousService service, PeersFoundEventArgs eventArgs)
    {
        var method = typeof(DhtRendezvousService).GetMethod("OnPeersFound", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("OnPeersFound was not found.");

        method.Invoke(service, new object?[] { null, eventArgs });
    }

    [Fact]
    public async Task OnPeersFound_WhenOverlayConnectSucceeds_PeerBecomesCircuitCapable()
    {
        var peerManager = new MeshPeerManager(NullLogger<MeshPeerManager>.Instance);
        var connector = new Mock<IMeshOverlayConnector>();
        connector
            .Setup(x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()))
            .ReturnsAsync(1);

        var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            Mock.Of<IMeshOverlayServer>(),
            connector.Object,
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            peerManager,
            new DhtRendezvousOptions { Enabled = true });

        InvokeOnPeersFound(service, CreatePeersFoundEventArgs("ipv4://203.0.113.12:50305"));
        await Task.Delay(100);

        var circuitPeers = await peerManager.GetCircuitPeersAsync();
        var peer = Assert.Single(circuitPeers);
        Assert.Equal("203.0.113.12:50305", peer.PeerId);
        Assert.True(peer.SupportsOnionRouting);
        Assert.Equal("overlay-verified", peer.Version);
    }


    [Fact]
    public async Task OnPeersFound_WhenPeerIsRediscoveredAfterBackoff_FailedCandidatesAreRetried()
    {
        var peerManager = new MeshPeerManager(NullLogger<MeshPeerManager>.Instance);
        var connector = new Mock<IMeshOverlayConnector>();
        connector
            .SetupSequence(x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()))
            .ReturnsAsync(0)
            .ReturnsAsync(1);

        var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            Mock.Of<IMeshOverlayServer>(),
            connector.Object,
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            peerManager,
            new DhtRendezvousOptions { Enabled = true });

        InvokeOnPeersFound(service, CreatePeersFoundEventArgs("ipv4://203.0.113.13:50305"));
        await Task.Delay(100);

        SetLastAttempt(service, "203.0.113.13:50305", DateTimeOffset.UtcNow.AddMinutes(-6));
        InvokeOnPeersFound(service, CreatePeersFoundEventArgs("ipv4://203.0.113.13:50305"));
        await Task.Delay(100);

        connector.Verify(x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()), Times.Exactly(2));
        var peer = peerManager.GetPeer("203.0.113.13:50305");
        Assert.NotNull(peer);
        Assert.True(peer!.SupportsOnionRouting);
        Assert.Equal("overlay-verified", peer.Version);
    }

    [Fact]
    public async Task OnPeersFound_WhenPeerIsRediscoveredImmediately_DoesNotHammerFailedCandidate()
    {
        var peerManager = new MeshPeerManager(NullLogger<MeshPeerManager>.Instance);
        var connector = new Mock<IMeshOverlayConnector>();
        connector
            .Setup(x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()))
            .ReturnsAsync(0);

        var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            Mock.Of<IMeshOverlayServer>(),
            connector.Object,
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            peerManager,
            new DhtRendezvousOptions { Enabled = true });

        InvokeOnPeersFound(service, CreatePeersFoundEventArgs("ipv4://203.0.113.14:50305"));
        InvokeOnPeersFound(service, CreatePeersFoundEventArgs("ipv4://203.0.113.14:50305"));
        await Task.Delay(100);

        connector.Verify(x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()), Times.Once);
        Assert.Equal(1, service.GetStats().TotalCandidatesSkippedReconnectBackoff);
    }

    [Fact]
    public async Task OnPeersFound_WhenPeerFailsRepeatedly_UsesProgressiveReconnectBackoff()
    {
        var peerManager = new MeshPeerManager(NullLogger<MeshPeerManager>.Instance);
        var connector = new Mock<IMeshOverlayConnector>();
        connector
            .SetupSequence(x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()))
            .ReturnsAsync(0)
            .ReturnsAsync(0)
            .ReturnsAsync(1);

        var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            Mock.Of<IMeshOverlayServer>(),
            connector.Object,
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            peerManager,
            new DhtRendezvousOptions { Enabled = true });

        InvokeOnPeersFound(service, CreatePeersFoundEventArgs("ipv4://203.0.113.17:50305"));
        await Task.Delay(100);

        SetLastAttempt(service, "203.0.113.17:50305", DateTimeOffset.UtcNow.AddMinutes(-6));
        InvokeOnPeersFound(service, CreatePeersFoundEventArgs("ipv4://203.0.113.17:50305"));
        await Task.Delay(100);

        SetLastAttempt(service, "203.0.113.17:50305", DateTimeOffset.UtcNow.AddMinutes(-6));
        InvokeOnPeersFound(service, CreatePeersFoundEventArgs("ipv4://203.0.113.17:50305"));
        await Task.Delay(100);

        connector.Verify(x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()), Times.Exactly(2));
        Assert.Equal(1, service.GetStats().TotalCandidatesSkippedReconnectBackoff);

        SetLastAttempt(service, "203.0.113.17:50305", DateTimeOffset.UtcNow.AddMinutes(-16));
        InvokeOnPeersFound(service, CreatePeersFoundEventArgs("ipv4://203.0.113.17:50305"));
        await Task.Delay(100);

        connector.Verify(x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()), Times.Exactly(3));
        var peer = peerManager.GetPeer("203.0.113.17:50305");
        Assert.NotNull(peer);
        Assert.True(peer!.SupportsOnionRouting);
    }

    [Fact]
    public async Task OnPeersFound_WhenConnectorCapacityIsFull_DefersExtraCandidatesWithoutCountingAttempts()
    {
        var peerManager = new MeshPeerManager(NullLogger<MeshPeerManager>.Instance);
        var connector = new Mock<IMeshOverlayConnector>();
        var pendingConnection = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        connector
            .Setup(x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()))
            .Returns(pendingConnection.Task);

        var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            Mock.Of<IMeshOverlayServer>(),
            connector.Object,
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            peerManager,
            new DhtRendezvousOptions { Enabled = true });

        InvokeOnPeersFound(
            service,
            CreatePeersFoundEventArgs(
                "ipv4://203.0.113.20:50305",
                "ipv4://203.0.113.21:50305",
                "ipv4://203.0.113.22:50305",
                "ipv4://203.0.113.23:50305"));

        await WaitForAsync(
            () => service.GetStats().TotalConnectionsAttempted == DhtRendezvousService.MaxConcurrentPeerConnectionAttempts,
            TimeSpan.FromSeconds(1));

        connector.Verify(
            x => x.ConnectToCandidatesAsync(It.IsAny<IEnumerable<IPEndPoint>>()),
            Times.Exactly(DhtRendezvousService.MaxConcurrentPeerConnectionAttempts));
        Assert.Equal(DhtRendezvousService.MaxConcurrentPeerConnectionAttempts, service.GetStats().TotalConnectionsAttempted);
        Assert.Equal(1, service.GetStats().TotalCandidatesDeferredConnectorCapacity);

        pendingConnection.SetResult(0);
    }

    [Fact]
    public async Task StartOverlayServerIfPossible_WhenPortIsTemporarilyInUse_RetriesAndStartsOverlay()
    {
        var overlayServer = new Mock<IMeshOverlayServer>();
        overlayServer
            .SetupSequence(x => x.StartAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new SocketException((int)SocketError.AddressAlreadyInUse))
            .ThrowsAsync(new SocketException((int)SocketError.AddressAlreadyInUse))
            .Returns(Task.CompletedTask);

        var service = new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            overlayServer.Object,
            Mock.Of<IMeshOverlayConnector>(),
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            new MeshPeerManager(NullLogger<MeshPeerManager>.Instance),
            new DhtRendezvousOptions { Enabled = true, OverlayPort = 50305 });

        var result = await InvokeStartOverlayServerIfPossibleAsync(service);

        Assert.True(result);
        overlayServer.Verify(x => x.StartAsync(It.IsAny<CancellationToken>()), Times.Exactly(3));
    }

    [Theory]
    [InlineData(true, false, false, false, false)]
    [InlineData(false, true, false, false, false)]
    [InlineData(false, false, true, false, false)]
    [InlineData(false, false, false, true, false)]
    [InlineData(false, false, false, false, true)]
    public void ShouldRetryPeerConnection_RespectsVerificationConnectionAndPendingState(
        bool isConnected,
        bool isVerified,
        bool isPending,
        bool hasRecentAttempt,
        bool expected)
    {
        var lastAttempt = hasRecentAttempt ? DateTimeOffset.UtcNow.AddMinutes(-1) : (DateTimeOffset?)null;

        var result = DhtRendezvousService.ShouldRetryPeerConnection(
            DateTimeOffset.UtcNow,
            lastAttempt,
            isConnected,
            isVerified,
            isPending,
            TimeSpan.FromMinutes(5));

        Assert.Equal(expected, result);
    }

    [Fact]
    public void ShouldRetryPeerConnection_WhenBackoffElapsed_ReturnsTrue()
    {
        var result = DhtRendezvousService.ShouldRetryPeerConnection(
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddMinutes(-6),
            isConnected: false,
            isVerified: false,
            isPending: false,
            reconnectInterval: TimeSpan.FromMinutes(5));

        Assert.True(result);
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(1, 5)]
    [InlineData(2, 15)]
    [InlineData(3, 30)]
    [InlineData(4, 60)]
    [InlineData(9, 60)]
    public void GetPeerReconnectInterval_ProgressivelyDeprioritizesRepeatedFailures(
        int consecutiveFailures,
        int expectedMinutes)
    {
        Assert.Equal(
            TimeSpan.FromMinutes(expectedMinutes),
            DhtRendezvousService.GetPeerReconnectInterval(consecutiveFailures));
    }

    [Theory]
    [InlineData(1, 12, 3, 1, "connected")]
    [InlineData(0, 0, 0, 0, "searching-no-peers")]
    [InlineData(0, 12, 0, 0, "peers-discovered-awaiting-connect")]
    [InlineData(0, 12, 4, 0, "opportunistic-peers-not-connected")]
    [InlineData(0, 12, 4, 2, "opportunistic-no-active-links")]
    public void DescribeOverlayConnectivity_SummarizesDiscoveredPeerState(
        int activeMeshConnections,
        int discoveredPeerCount,
        long totalConnectionsAttempted,
        long totalConnectionsSucceeded,
        string expected)
    {
        Assert.Equal(
            expected,
            DhtRendezvousService.DescribeOverlayConnectivity(
                activeMeshConnections,
                discoveredPeerCount,
                totalConnectionsAttempted,
                totalConnectionsSucceeded));
    }

    private static DhtRendezvousService CreateDhtService(DhtRendezvousOptions options)
    {
        return new DhtRendezvousService(
            NullLogger<DhtRendezvousService>.Instance,
            Mock.Of<IMeshOverlayServer>(),
            Mock.Of<IMeshOverlayConnector>(),
            new MeshNeighborRegistry(NullLogger<MeshNeighborRegistry>.Instance),
            new MeshPeerManager(NullLogger<MeshPeerManager>.Instance),
            options);
    }

    private static async Task InvokeInitializeDhtAsync(DhtRendezvousService service)
    {
        var method = typeof(DhtRendezvousService).GetMethod("InitializeDhtAsync", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("InitializeDhtAsync was not found.");
        await (Task)method.Invoke(service, new object[] { CancellationToken.None })!;
    }

    private static async Task AssertNoDhtTrafficAsync(UdpClient router)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromMilliseconds(300));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => router.ReceiveAsync(timeout.Token).AsTask());
    }

    private static void SetLastAttempt(DhtRendezvousService service, string peerId, DateTimeOffset lastAttempt)
    {
        var field = typeof(DhtRendezvousService).GetField("_peerConnectionAttemptedAt", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("_peerConnectionAttemptedAt was not found.");
        var attempts = (ConcurrentDictionary<string, DateTimeOffset>)field.GetValue(service)!;
        attempts[peerId] = lastAttempt;
    }

    private static async Task<bool> InvokeStartOverlayServerIfPossibleAsync(DhtRendezvousService service)
    {
        var method = typeof(DhtRendezvousService).GetMethod("StartOverlayServerIfPossibleAsync", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("StartOverlayServerIfPossibleAsync was not found.");

        var task = (Task<bool>)method.Invoke(service, new object[] { CancellationToken.None })!;
        return await task;
    }

    private static async Task WaitForAsync(Func<bool> predicate, TimeSpan timeout)
    {
        var startedAt = DateTimeOffset.UtcNow;
        while (!predicate())
        {
            if (DateTimeOffset.UtcNow - startedAt > timeout)
            {
                throw new TimeoutException("Timed out waiting for condition.");
            }

            await Task.Delay(10);
        }
    }

    private static PeersFoundEventArgs CreatePeersFoundEventArgs(params string[] connectionUris)
    {
        var infoHash = InfoHash.FromMemory(SHA1.HashData(Encoding.UTF8.GetBytes("slskdn-mesh-v1")));
        var peers = connectionUris.Select(uri => new PeerInfo(new Uri(uri))).ToList();
        return new PeersFoundEventArgs(infoHash, peers);
    }
}
