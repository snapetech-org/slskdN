// <copyright file="I2PTransportTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using slskd.Common.Security;
using Xunit;

namespace slskd.Tests.Unit.Mesh.Transport;

public class I2PTransportTests
{
    private sealed class ProbeTimeProvider : TimeProvider
    {
        public TimeSpan DueTime { get; private set; }
        public Action? Expire { get; private set; }

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            DueTime = dueTime;
            Expire = () => callback(state);
            return Moq.Mock.Of<ITimer>();
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task IsAvailableAsync_SamPeerAcceptsButDoesNotRespond_UsesProbeTimeout(bool cancelCaller)
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var endpoint = (IPEndPoint)listener.LocalEndpoint;
        var options = new I2POptions { SamAddress = $"127.0.0.1:{endpoint.Port}" };
        var clock = new ProbeTimeProvider();
        var transport = new I2PTransport(options, NullLogger<I2PTransport>.Instance) { ProbeClock = clock };

        // The watchdog only bounds the fixture. Trigger the probe deadline after
        // HELLO so host scheduling cannot turn a timeout into caller cancellation.
        using var watchdog = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        using var caller = new CancellationTokenSource();
        var accept = listener.AcceptTcpClientAsync(watchdog.Token);
        var probe = transport.IsAvailableAsync(caller.Token);
        using var client = await accept;
        using var reader = new StreamReader(client.GetStream());
        Assert.Equal("HELLO VERSION MIN=3.1 MAX=3.1", await reader.ReadLineAsync(watchdog.Token));
        Assert.Equal(TimeSpan.FromSeconds(5), clock.DueTime);
        Assert.False(probe.IsCompleted);

        if (cancelCaller)
        {
            caller.Cancel();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => probe.WaitAsync(watchdog.Token));
            Assert.False(watchdog.IsCancellationRequested);
        }
        else
        {
            Assert.NotNull(clock.Expire);
            clock.Expire();
            Assert.False(await probe.WaitAsync(watchdog.Token));
            Assert.Equal("I2P SAM bridge availability check timed out", transport.GetStatus().LastError);
        }

        Assert.Null(await reader.ReadLineAsync(watchdog.Token));
    }
}
