// <copyright file="SharedMeshUdpListenerTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.DhtRendezvous;

using System.Net;
using System.Net.Sockets;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Threading;
using MessagePack;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MonoTorrent;
using slskd.DhtRendezvous;
using slskd.Mesh.Overlay;
using Xunit;

public class SharedMeshUdpListenerTests
{
    [Fact]
    public void RestrictedInterfaceEnumeration_UsesOnlyTheRequestedEndpoint()
    {
        var any = new IPEndPoint(IPAddress.Any, 50300);
        var local = new IPEndPoint(IPAddress.Loopback, 50300);
        Assert.Equal(any, Assert.Single(SharedMeshUdpListener.GetBindEndPoints(
            any, () => throw new System.Net.NetworkInformation.NetworkInformationException())));
        Assert.Equal(local, Assert.Single(SharedMeshUdpListener.GetBindEndPoints(
            local, () => throw new System.InvalidOperationException("Explicit binds must skip enumeration"))));
    }

    [Fact]
    public void IsQuicInitialPacket_RequiresSupportedVersionInitialTypeAndMinimumSize()
    {
        Assert.True(SharedMeshUdpListener.IsQuicInitialPacket(CreateQuicInitialPacket()));
        Assert.True(SharedMeshUdpListener.IsQuicInitialPacket(CreateQuicInitialPacket(version: 0x6b3343cf, firstByte: 0xd0)));
        Assert.False(SharedMeshUdpListener.IsQuicInitialPacket(CreateQuicInitialPacket(firstByte: 0xd0)));
        Assert.False(SharedMeshUdpListener.IsQuicInitialPacket(CreateQuicInitialPacket(version: 0)));
        Assert.False(SharedMeshUdpListener.IsQuicInitialPacket(new byte[] { 0xc0, 0x00, 0x00, 0x00, 0x01 }));
    }

    [Theory]
    [InlineData(new byte[] { 0x41, 0x00, 0x00 }, true)]
    [InlineData(new byte[] { 0x7f, 0x00, 0x00 }, true)]
    [InlineData(new byte[] { 0xc3, 0x00, 0x00 }, false)]
    [InlineData(new byte[] { 0x96, 0xa4, 0x70, 0x69, 0x6e, 0x67 }, false)]
    [InlineData(new byte[] { }, false)]
    public void IsQuicShortHeaderPacket_MatchesShortHeaderRange(byte[] datagram, bool expected)
    {
        Assert.Equal(expected, SharedMeshUdpListener.IsQuicShortHeaderPacket(datagram));
    }

    [Theory]
    [InlineData(new byte[] { 0x64, 0x31, 0x3a }, true)]
    [InlineData(new byte[] { 0x96, 0xa4, 0x70, 0x69, 0x6e, 0x67 }, false)]
    [InlineData(new byte[] { 0xc3, 0x00, 0x00 }, false)]
    [InlineData(new byte[] { }, false)]
    public void IsDhtPacket_OnlyMatchesBencodedDictionary(byte[] datagram, bool expected)
    {
        Assert.Equal(expected, SharedMeshUdpListener.IsDhtPacket(datagram));
    }

    [Fact]
    public async Task SharedListener_RoutesDhtToMessageReceivedAndQuicToBackend()
    {
        using var backend = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        using var listener = new SharedMeshUdpListener(
            new IPEndPoint(IPAddress.Loopback, 0),
            (IPEndPoint)backend.Client.LocalEndPoint!,
            NullLogger<SharedMeshUdpListener>.Instance);
        using var client = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));

        var dhtReceived = new TaskCompletionSource<byte[]>(TaskCreationOptions.RunContinuationsAsynchronously);
        var dhtRemoteEndpoint = new TaskCompletionSource<CompactEndPoint>(TaskCreationOptions.RunContinuationsAsynchronously);
        listener.MessageReceived += (payload, endpoint) =>
        {
            dhtRemoteEndpoint.TrySetResult(endpoint);
            dhtReceived.TrySetResult(payload.ToArray());
        };
        listener.Start();

        var publicEndpoint = listener.LocalEndPoint;
        var dhtPacket = new byte[] { 0x64, 0x31, 0x3a, 0x79 };
        await client.SendAsync(dhtPacket, publicEndpoint);

        Assert.Equal(dhtPacket, await dhtReceived.Task.WaitAsync(TimeSpan.FromSeconds(2)));

        var dhtResponse = new byte[] { 0x64, 0x31, 0x3a, 0x72 };
        await listener.SendAsync(dhtResponse, await dhtRemoteEndpoint.Task.WaitAsync(TimeSpan.FromSeconds(2)));
        var dhtClientResult = await client.ReceiveAsync().WaitAsync(TimeSpan.FromSeconds(2));
        Assert.Equal(dhtResponse, dhtClientResult.Buffer);
        Assert.Equal(publicEndpoint, dhtClientResult.RemoteEndPoint);

        var quicPacket = CreateQuicInitialPacket();
        await client.SendAsync(quicPacket, publicEndpoint);
        var backendResult = await backend.ReceiveAsync().WaitAsync(TimeSpan.FromSeconds(2));

        Assert.Equal(quicPacket, backendResult.Buffer);

        var quicResponse = new byte[] { 0x40, 0x02 };
        await backend.SendAsync(quicResponse, backendResult.RemoteEndPoint);
        var clientResult = await client.ReceiveAsync().WaitAsync(TimeSpan.FromSeconds(2));

        Assert.Equal(quicResponse, clientResult.Buffer);
        Assert.Equal(publicEndpoint, clientResult.RemoteEndPoint);

        var quicShortHeaderPacket = new byte[] { 0x41, 0x00, 0x02 };
        await client.SendAsync(quicShortHeaderPacket, publicEndpoint);
        var shortHeaderBackendResult = await backend.ReceiveAsync().WaitAsync(TimeSpan.FromSeconds(2));

        Assert.Equal(quicShortHeaderPacket, shortHeaderBackendResult.Buffer);
    }

    [Fact]
    public async Task SharedListener_RoutesQuicByAlpn_ToControlOrDataBackend()
    {
        using var controlBackend = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        using var dataBackend = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        using var listener = new SharedMeshUdpListener(
            new IPEndPoint(IPAddress.Loopback, 0),
            (IPEndPoint)controlBackend.Client.LocalEndPoint!,
            NullLogger<SharedMeshUdpListener>.Instance,
            overlayDispatcher: null,
            connectionThrottler: null,
            overlayOptions: null,
            meshOptions: null,
            quicDataBackendEndPoint: (IPEndPoint)dataBackend.Client.LocalEndPoint!);
        listener.Start();

        var publicEndpoint = listener.LocalEndPoint;

        using var controlClient = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        var controlPacket = QuicTestPacketBuilder.BuildClientInitialPacket(RandomNumberGenerator.GetBytes(8), "slskdn-overlay");
        await controlClient.SendAsync(controlPacket, publicEndpoint);
        var controlResult = await controlBackend.ReceiveAsync().WaitAsync(TimeSpan.FromSeconds(2));
        Assert.Equal(controlPacket, controlResult.Buffer);

        using var dataClient = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        var dataPacket = QuicTestPacketBuilder.BuildClientInitialPacket(RandomNumberGenerator.GetBytes(8), "slskdn-overlay-data");
        await dataClient.SendAsync(dataPacket, publicEndpoint);
        var dataResult = await dataBackend.ReceiveAsync().WaitAsync(TimeSpan.FromSeconds(2));
        Assert.Equal(dataPacket, dataResult.Buffer);
    }

    [Fact]
    public void QuicProxyAdmissionGate_BoundsAttemptsByNetworkPrefix()
    {
        var gate = new QuicProxyAdmissionGate();
        var now = DateTimeOffset.UtcNow;
        var leases = Enumerable.Range(1, QuicProxyAdmissionGate.PrefixAttemptLimit)
            .Select(index => gate.TryAcquire(new IPEndPoint(IPAddress.Parse($"203.0.113.{index}"), 5000 + index), now))
            .ToList();

        var rejected = gate.TryAcquire(new IPEndPoint(IPAddress.Parse("203.0.113.99"), 5099), now);

        Assert.All(leases, Assert.NotNull);
        Assert.Null(rejected);
        leases.ForEach(lease => lease!.Dispose());
    }

    [Fact]
    public void QuicProxyAdmissionGate_ExpiresAttemptWindowWithoutLeakingActiveCounts()
    {
        var gate = new QuicProxyAdmissionGate();
        var endpoint = new IPEndPoint(IPAddress.Parse("198.51.100.1"), 5000);
        var leases = Enumerable.Range(0, QuicProxyAdmissionGate.PrefixAttemptLimit)
            .Select(_ => gate.TryAcquire(endpoint, DateTimeOffset.UnixEpoch))
            .ToList();
        leases.ForEach(lease => lease!.Dispose());

        var admitted = gate.TryAcquire(endpoint, DateTimeOffset.UnixEpoch + QuicProxyAdmissionGate.AttemptWindow + TimeSpan.FromTicks(1));

        Assert.NotNull(admitted);
        admitted!.Dispose();
    }

    [Fact]
    public async Task SharedListener_RoutesUdpOverlayEnvelopeToDispatcher()
    {
        var dispatcher = new CapturingDispatcher();
        using var listener = new SharedMeshUdpListener(
            new IPEndPoint(IPAddress.Loopback, 0),
            quicBackendEndPoint: null,
            NullLogger<SharedMeshUdpListener>.Instance,
            dispatcher);
        using var client = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));

        listener.Start();

        var envelope = new ControlEnvelope
        {
            Type = OverlayControlTypes.Ping,
            Payload = Array.Empty<byte>(),
        };
        var payload = MessagePackSerializer.Serialize(envelope);
        await client.SendAsync(payload, listener.LocalEndPoint);

        var received = await dispatcher.Received.Task.WaitAsync(TimeSpan.FromSeconds(2));

        Assert.Equal(OverlayControlTypes.Ping, received.Type);
    }

    [Fact]
    public async Task SharedListener_MalformedOverlayDatagram_LogsRateLimitedInformationWithoutException()
    {
        var logger = new CapturingLogger<SharedMeshUdpListener>();
        using var listener = new SharedMeshUdpListener(
            new IPEndPoint(IPAddress.Loopback, 0),
            quicBackendEndPoint: null,
            logger,
            new CapturingDispatcher());
        using var client = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));

        listener.Start();

        var payload = new byte[] { 0x96, 0xa4, 0x70 };
        var targetEndpoint = listener.LocalEndPoint;

        // Retry sending the malformed datagram until the listener has logged it.
        // The listener's receive loop may not have reached ReceiveAsync yet when
        // Start() returns, so the first UDP datagram may be lost.
        await WaitUntilAsync(
            async () =>
            {
                await client.SendAsync(payload, targetEndpoint);

                return logger.Entries.ToArray().Any(entry =>
                    entry.Level == LogLevel.Information &&
                    entry.Message.Contains("Dropped malformed overlay datagram", StringComparison.Ordinal));
            },
            TimeSpan.FromSeconds(10),
            pollIntervalMs: 50);

        var logEntries = logger.Entries.ToArray();
        var information = Assert.Single(logEntries, entry =>
            entry.Level == LogLevel.Information &&
            entry.Message.Contains("Dropped malformed overlay datagram", StringComparison.Ordinal));
        Assert.Contains("Dropped malformed overlay datagram", information.Message, StringComparison.Ordinal);
        Assert.Null(information.Exception);
        var debugEntries = logEntries
            .Where(entry => entry.Level == LogLevel.Debug && entry.Message.Contains("Failed to decode malformed overlay datagram", StringComparison.Ordinal))
            .ToArray();
        Assert.NotEmpty(debugEntries);
        foreach (var debug in debugEntries)
        {
            Assert.Contains("exception:", debug.Message, StringComparison.Ordinal);
            Assert.DoesNotContain('\r', debug.Message);
            Assert.DoesNotContain('\n', debug.Message);
            Assert.Null(debug.Exception);
        }
    }

    private static async Task WaitUntilAsync(Func<Task<bool>> predicate, TimeSpan timeout, int pollIntervalMs = 25)
    {
        var startedAt = DateTimeOffset.UtcNow;
        while (DateTimeOffset.UtcNow - startedAt < timeout)
        {
            if (await predicate().ConfigureAwait(false))
            {
                return;
            }

            await Task.Delay(pollIntervalMs).ConfigureAwait(false);
        }

        throw new TimeoutException("Timed out waiting for predicate.");
    }

    private static byte[] CreateQuicInitialPacket(uint version = 1, byte firstByte = 0xc0)
    {
        var datagram = new byte[1200];
        datagram[0] = firstByte;
        System.Buffers.Binary.BinaryPrimitives.WriteUInt32BigEndian(datagram.AsSpan(1, 4), version);
        return datagram;
    }

    private sealed class CapturingDispatcher : IControlDispatcher
    {
        public TaskCompletionSource<ControlEnvelope> Received { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task<bool> HandleAsync(ControlEnvelope envelope, CancellationToken ct = default)
        {
            Received.TrySetResult(envelope);
            return Task.FromResult(true);
        }

        public Task<bool> HandleAsync(ControlEnvelope envelope, slskd.Mesh.Dht.MeshPeerDescriptor peerDescriptor, string peerId, CancellationToken ct = default)
        {
            return HandleAsync(envelope, ct);
        }
    }

    private sealed class CapturingLogger<T> : ILogger<T>
    {
        public ConcurrentQueue<LogEntry> Entries { get; } = new();

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull
            => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            Entries.Enqueue(new LogEntry(logLevel, formatter(state, exception), exception));
        }
    }

    private sealed record LogEntry(LogLevel Level, string Message, Exception? Exception);
}
