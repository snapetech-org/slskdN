// <copyright file="NetworkControllerTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>

namespace slskd.Tests.Unit.Core.API;

using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Moq;
using slskd.Backfill;
using slskd.Capabilities;
using slskd.Core.API;
using slskd.DhtRendezvous;
using slskd.HashDb;
using slskd.Identity;
using slskd.Mesh;
using slskd.Transfers.MultiSource;
using Xunit;

public class NetworkControllerTests
{
    private sealed class Clock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = DateTimeOffset.UtcNow;
        public override DateTimeOffset GetUtcNow() => Now;
    }

    [Fact]
    public void ServiceHistoryIsPerDaemonAndOnlyReportsObservedOperations()
    {
        var clock = new Clock();
        var history = new NetworkActivity(clock);
        Assert.Empty(history.Snapshot());
        var start = clock.Now;
        history.Observe(NetworkService.Pods, sent: true);
        history.Observe(NetworkService.Federation);
        history.Observe(NetworkService.VirtualSoulfind);
        history.Observe(NetworkService.Swarm);
        history.Observe(NetworkService.Signals, sent: true);
        clock.Now = start.AddSeconds(299);
        var recent = history.Snapshot();
        Assert.Equal(5, recent.Count);
        Assert.All(recent.Values, item => Assert.True(item.Recent));
        Assert.True(recent["pods"].Sent);
        Assert.False(recent["virtualSoulfind"].Sent);
        history.Observe(NetworkService.Signals);
        clock.Now = start.AddMinutes(5);
        var next = history.Snapshot();
        Assert.False(next["pods"].Recent);
        Assert.Equal(start, next["pods"].At);
        Assert.True(next["signals"].Recent);
        Assert.False(next["signals"].Sent);
        Assert.True(recent["signals"].Sent);
        Assert.Empty(new NetworkActivity(clock).Snapshot());
    }

    [Theory]
    [InlineData(true, 0, true)]
    [InlineData(true, 29, true)]
    [InlineData(true, 30, false)]
    [InlineData(true, -1, false)]
    [InlineData(false, 2, false)]
    public void Lan_Advertisements_Require_Recent_Success(bool running, int age, bool expected)
    {
        var now = DateTimeOffset.UtcNow;
        var sent = now.AddSeconds(-age);
        var status = LanAdvertisementStatus.Snapshot(running, sent, now);
        Assert.Equal(expected, status.Active);
        Assert.Equal(sent, status.LastSentAt);
        Assert.False(LanAdvertisementStatus.Snapshot(running, null, now).Active);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(4, 2)]
    [InlineData(4, 1)]
    public async Task GetStats_Returns_One_Combined_Snapshot_With_Peers(int chunks, int completed)
    {
        var fixture = CreateFixture(chunks, completed);

        var result = await fixture.Controller.GetStats(includePeers: true);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<NetworkStatsResponse>(ok.Value);
        Assert.Equal("slskdn/1.0+mesh", response.CapabilitiesVersion);
        Assert.Equal(42, response.HashDb.TotalHashEntries);
        Assert.True(response.LanAdvertisement?.Active);
        Assert.True(response.Activity?["pods"].Sent);
        Assert.Equal(3, response.Mesh.KnownMeshPeers);
        Assert.Single(response.MeshPeers);
        Assert.Single(response.DiscoveredPeers);
        var swarmJob = Assert.Single(response.SwarmJobs);
        Assert.Equal(2, swarmJob.ActiveSources);
        Assert.Equal(512, swarmJob.DownloadedBytes);
        Assert.Equal("album/track.flac", swarmJob.Filename);
        Assert.Equal(50, swarmJob.ProgressPercent);
        Assert.Equal(1_024, swarmJob.TotalBytes);
        Assert.Equal(7, response.Transport.ActiveDhtSessions);
        Assert.DoesNotContain("outputPath", JsonSerializer.Serialize(response), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GetStats_Without_Peers_Skips_Peer_List_Enumeration()
    {
        var fixture = CreateFixture();

        var result = await fixture.Controller.GetStats(includePeers: false);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<NetworkStatsResponse>(ok.Value);
        Assert.Empty(response.MeshPeers);
        Assert.Empty(response.DiscoveredPeers);
        fixture.MeshSync.Verify(service => service.GetMeshPeers(), Times.Never);
        fixture.Capabilities.Verify(service => service.GetAllSlskdnPeers(), Times.Never);
    }

    private static Fixture CreateFixture(int chunks = 4, int completed = 2)
    {
        var capabilities = new Mock<ICapabilityService>();
        capabilities.SetupGet(service => service.VersionString).Returns("slskdn/1.0+mesh");
        capabilities
            .Setup(service => service.GetCapabilityFileContent())
            .Returns("{\"version\":\"1.0\",\"features\":[\"mesh_sync\"]}");
        capabilities
            .Setup(service => service.GetAllSlskdnPeers())
            .Returns([
                new PeerCapabilities
                {
                    ClientVersion = "slskdn/1.0",
                    LastSeen = DateTime.UtcNow,
                    Username = "discovered-peer",
                },
            ]);

        var hashDb = new Mock<IHashDbService>();
        hashDb.Setup(service => service.GetStats()).Returns(new HashDbStats
        {
            CurrentSeqId = 9,
            TotalHashEntries = 42,
        });

        var meshSync = new Mock<IMeshSyncService>();
        meshSync.SetupGet(service => service.Stats).Returns(new MeshSyncStats
        {
            CurrentSeqId = 9,
            KnownMeshPeers = 3,
        });
        meshSync.Setup(service => service.GetMeshPeers()).Returns([
            new slskd.Mesh.MeshPeerInfo
            {
                LatestSeqId = 8,
                Username = "mesh-peer",
            },
        ]);

        var backfill = new Mock<IBackfillSchedulerService>();
        backfill.SetupGet(service => service.Stats).Returns(new BackfillStats
        {
            Active = 1,
        });

        var activeDownloads = new ConcurrentDictionary<Guid, MultiSourceDownloadStatus>();
        activeDownloads[Guid.NewGuid()] = new MultiSourceDownloadStatus
        {
            ActiveWorkers = 2,
            BytesDownloaded = 512,
            CompletedChunks = completed,
            FileSize = 1_024,
            Filename = "album/track.flac",
            TotalChunks = chunks,
        };
        var multiSource = new Mock<IMultiSourceDownloadService>();
        multiSource.SetupGet(service => service.ActiveDownloads).Returns(activeDownloads);

        var dht = new Mock<IDhtRendezvousService>();
        dht.Setup(service => service.GetStats()).Returns(new DhtRendezvousStats
        {
            DhtNodeCount = 7,
            IsDhtRunning = true,
        });

        var meshStats = new Mock<IMeshStatsCollector>();
        meshStats
            .Setup(service => service.GetStatsAsync())
            .ReturnsAsync(new MeshTransportStats(7, 2, 0, slskd.Mesh.NatType.Direct));

        var activity = new NetworkActivity();
        activity.Observe(NetworkService.Pods, sent: true);
        return new Fixture(
            new NetworkController(
                capabilities.Object,
                hashDb.Object,
                meshSync.Object,
                backfill.Object,
                multiSource.Object,
                dht.Object,
                meshStats.Object,
                Mock.Of<ILanDiscoveryService>(s => s.Advertisement == new LanAdvertisementStatus(true, DateTimeOffset.UtcNow)),
                activity),
            capabilities,
            meshSync);
    }

    private sealed record Fixture(
        NetworkController Controller,
        Mock<ICapabilityService> Capabilities,
        Mock<IMeshSyncService> MeshSync);
}
