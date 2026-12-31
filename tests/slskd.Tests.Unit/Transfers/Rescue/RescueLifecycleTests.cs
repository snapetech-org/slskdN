// <copyright file="RescueLifecycleTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Transfers.Rescue;

using System;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using slskd.Mesh;
using slskd.Transfers.MultiSource;
using slskd.Transfers.Rescue;
using Xunit;

public sealed class RescueLifecycleTests
{
    [Theory]
    [InlineData("withdraw")]
    [InlineData("deactivate")]
    [InlineData("failed")]
    [InlineData("success")]
    public async Task OneJobPerTransferAndTerminalStateReleasesSlot(string outcome)
    {
        var directory = new Mock<IMeshDirectory>();
        directory.Setup(d => d.FindPeersByContentAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new MeshPeerDescriptor("source"), new MeshPeerDescriptor("other"), new MeshPeerDescriptor("OTHER")]);
        var worker = new Mock<IMultiSourceDownloadService>();
        var started = new TaskCompletionSource<MultiSourceDownloadRequest>(TaskCreationOptions.RunContinuationsAsynchronously);
        var finish = new TaskCompletionSource<MultiSourceDownloadResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        var cancelled = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        worker.Setup(w => w.DownloadAsync(It.IsAny<MultiSourceDownloadRequest>(), It.IsAny<CancellationToken>()))
            .Returns(async (MultiSourceDownloadRequest request, CancellationToken ct) =>
            {
                started.TrySetResult(request);
                try
                {
                    return await finish.Task.WaitAsync(ct);
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    // A separate callback can be disposed when WaitAsync unwinds.
                    cancelled.TrySetResult();
                    throw;
                }
            });

        var service = new RescueService(meshDirectory: directory.Object, multiSource: worker.Object);
        var id = Guid.NewGuid().ToString();
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        Task<RescueActivationResult> Start(RescueService target) => target.ActivateRescueModeAsync(
            id, "source", "track [mbid-550e8400-e29b-41d4-a716-446655440000].flac", 2048, 512,
            UnderperformanceReason.ThroughputTooLow, deadline.Token);

        var unavailable = new RescueService(meshDirectory: directory.Object);
        Assert.Equal(RescueActivationOutcome.MultiSourceUnavailable, (await Start(unavailable)).Outcome);
        Assert.False(unavailable.IsRescueActive(id));
        var activation = await Start(service);
        Assert.Equal(RescueActivationOutcome.Activated, activation.Outcome);
        var request = await started.Task.WaitAsync(deadline.Token);
        Assert.Equal(request.Id.ToString(), activation.Job!.MultiSourceJobId);
        Assert.True(request.RequireRecordingMatch);
        Assert.Equal("other", Assert.Single(request.Sources).Username);
        Assert.True(service.IsRescueActive(id));
        Assert.Equal(RescueActivationOutcome.GuardrailDenied, (await Start(service)).Outcome);
        if (outcome == "deactivate")
        {
            await service.DeactivateRescueModeAsync(id);
            await cancelled.Task.WaitAsync(deadline.Token);
        }
        else if (outcome == "withdraw")
        {
            finish.SetException(new InvalidOperationException("Peer withdrew"));
        }
        else
        {
            finish.SetResult(new MultiSourceDownloadResult { Success = outcome == "success", Id = request.Id });
        }

        while (service.IsRescueActive(id))
        {
            await Task.Delay(5, deadline.Token);
        }

        worker.Verify(w => w.DownloadAsync(It.IsAny<MultiSourceDownloadRequest>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
