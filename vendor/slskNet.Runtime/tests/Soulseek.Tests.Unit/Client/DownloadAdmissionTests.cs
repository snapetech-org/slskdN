// <copyright file="DownloadAdmissionTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
//     SPDX-License-Identifier: GPL-3.0-only
// </copyright>

namespace Soulseek.Tests.Unit.Client
{
    using System;
    using System.IO;
    using System.Net;
    using System.Threading;
    using System.Threading.Tasks;
    using Moq;
    using Soulseek.Messaging;
    using Soulseek.Messaging.Messages;
    using Soulseek.Network;
    using Soulseek.Network.Tcp;
    using Xunit;

    public sealed class DownloadAdmissionTests
    {
        [Fact]
        public async Task RemotelyQueuedDownloadReleasesGlobalSlotButStillCountsAgainstPeer()
        {
            var options = new SoulseekClientOptions(
                maximumConcurrentDownloads: 1,
                maximumConcurrentDownloadsPerUser: 1,
                additionalRemoteDownloadQueueSlots: 1,
                downloadRequestTimeout: 3_000);
            var endpoint = new IPEndPoint(IPAddress.Loopback, 50000);
            var conn = new Mock<IMessageConnection>();
            conn.Setup(m => m.State).Returns(ConnectionState.Connected);
            var connectionManager = new Mock<IPeerConnectionManager>();
            connectionManager.Setup(m => m.GetOrAddMessageConnectionAsync(
                    It.IsAny<string>(), It.IsAny<IPEndPoint>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(conn.Object);

            using (var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(10)))
            using (var firstCancellation = CancellationTokenSource.CreateLinkedTokenSource(deadline.Token))
            using (var waiter = new Waiter(5_000))
            using (var client = new SoulseekClient(
                minorVersion: 9999, options: options, waiter: waiter,
                serverConnection: conn.Object, peerConnectionManager: connectionManager.Object))
            {
                client.SetProperty("State", SoulseekClientStates.Connected | SoulseekClientStates.LoggedIn);

                conn.Setup(m => m.WriteAsync(It.IsAny<IOutgoingMessage>(), It.IsAny<CancellationToken>()))
                    .Callback<IOutgoingMessage, CancellationToken>((message, _) =>
                    {
                        if (message is UserAddressRequest address)
                        {
                            waiter.Complete(
                                new WaitKey(MessageCode.Server.GetPeerAddress, address.Username),
                                new UserAddressResponse(address.Username, endpoint));
                        }
                        else if (message is TransferRequest request)
                        {
                            var username = request.Token <= 2 ? "alice" : request.Token == 3 ? "bob" : "charlie";
                            waiter.Complete(
                                new WaitKey(MessageCode.Peer.TransferResponse, username, request.Token),
                                new TransferResponse(request.Token, "Queued"));
                        }
                    })
                    .Returns(Task.CompletedTask);

                var firstQueued = NewSignal();
                var secondQueued = NewSignal();
                var otherPeerQueued = NewSignal();
                var overCapacityQueued = NewSignal();

                var first = Queue("alice", 1, firstQueued, firstCancellation.Token);
                await firstQueued.Task.WaitAsync(deadline.Token);
                var second = Queue("alice", 2, secondQueued, deadline.Token);
                var otherPeer = Queue("bob", 3, otherPeerQueued, deadline.Token);
                await otherPeerQueued.Task.WaitAsync(deadline.Token);
                var overCapacity = Queue("charlie", 4, overCapacityQueued, deadline.Token);

                Assert.Equal(TransferStates.Queued | TransferStates.Locally, client.DownloadDictionary[2].State);
                Assert.Equal(TransferStates.Queued | TransferStates.Locally, client.DownloadDictionary[4].State);

                firstCancellation.Cancel();
                await Assert.ThrowsAnyAsync<OperationCanceledException>(() => first);
                await overCapacityQueued.Task.WaitAsync(deadline.Token);
                Assert.False(secondQueued.Task.IsCompleted);

                deadline.Cancel();
                await Assert.ThrowsAnyAsync<OperationCanceledException>(() => second);
                await Assert.ThrowsAnyAsync<OperationCanceledException>(() => otherPeer);
                await Assert.ThrowsAnyAsync<OperationCanceledException>(() => overCapacity);
                Assert.Empty(client.DownloadDictionary);

                Task<Transfer> Queue(string username, int token, TaskCompletionSource<bool> remotelyQueued, CancellationToken cancellationToken)
                {
                    return client.DownloadAsync(
                        username, $"track-{token}.flac",
                        () => Task.FromResult<Stream>(new MemoryStream()),
                        size: 10, token: token,
                        options: new TransferOptions(stateChanged: args =>
                        {
                            if (args.Transfer.State == (TransferStates.Queued | TransferStates.Remotely))
                            {
                                remotelyQueued.TrySetResult(true);
                            }
                        }),
                        cancellationToken: cancellationToken);
                }
            }
        }

        [Fact]
        public async Task PeerByteBudgetAllowsOversizeFileAloneAndRemovesCancelledWaiter()
        {
            var slots = new DownloadPeerSlots(fileLimit: 0, byteLimit: 100);
            using (var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(10)))
            using (var cancelled = CancellationTokenSource.CreateLinkedTokenSource(deadline.Token))
            using (var first = await slots.AcquireAsync("Alice", 60, deadline.Token))
            {
                var oversized = slots.AcquireAsync("alice", 200, cancelled.Token);
                var next = slots.AcquireAsync("ALICE", 40, deadline.Token);
                Assert.False(oversized.IsCompleted);
                Assert.False(next.IsCompleted);
                cancelled.Cancel();
                await Assert.ThrowsAnyAsync<OperationCanceledException>(() => oversized);
                using (await next.WaitAsync(deadline.Token))
                {
                    var beyondBudget = slots.AcquireAsync("alice", 1, deadline.Token);
                    Assert.False(beyondBudget.IsCompleted);
                    deadline.Cancel();
                    await Assert.ThrowsAnyAsync<OperationCanceledException>(() => beyondBudget);
                }
            }

            using (await slots.AcquireAsync("Alice", 200, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(10)))
            {
                using (var cancelled = new CancellationTokenSource())
                {
                    var next = slots.AcquireAsync("Alice", 1, cancelled.Token);
                    Assert.False(next.IsCompleted);
                    cancelled.Cancel();
                    await Assert.ThrowsAnyAsync<OperationCanceledException>(() => next);
                }
            }
        }

        private static TaskCompletionSource<bool> NewSignal()
            => new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
