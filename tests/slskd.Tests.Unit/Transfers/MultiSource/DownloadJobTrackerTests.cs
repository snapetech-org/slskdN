// <copyright file="DownloadJobTrackerTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Transfers.MultiSource;

using System;
using slskd.Transfers.MultiSource;
using Xunit;

public class DownloadJobTrackerTests
{
    [Fact]
    public void DuplicateAndLateCompletionCannotReplaceCurrentJob()
    {
        var jobs = new DownloadJobTracker();
        var first = new MultiSourceDownloadStatus { Id = Guid.NewGuid(), Filename = "private" };
        var retry = new MultiSourceDownloadStatus { Id = first.Id };
        var success = new MultiSourceDownloadResult { Success = true, BytesDownloaded = 41 };
        Assert.True(jobs.TryStart(first));
        Assert.False(jobs.TryStart(retry));
        Assert.Same(first, jobs.Get(first.Id));
        jobs.Finish(first, success);
        var summary = Assert.IsType<MultiSourceDownloadStatus>(jobs.Get(first.Id));
        Assert.Empty(summary.Filename);
        summary.BytesDownloaded = 0;
        Assert.Equal(41, jobs.Get(first.Id)?.BytesDownloaded);
        Assert.True(jobs.TryStart(retry));
        jobs.Finish(first, success);
        Assert.Same(retry, jobs.Get(first.Id));
        jobs.Finish(retry, new MultiSourceDownloadResult());
        Assert.Null(jobs.Get(first.Id));
    }

    [Fact]
    public void CompletionHistoryEvictsOnlyOldestSuccessfulJob()
    {
        var jobs = new DownloadJobTracker();
        var ids = new Guid[129];
        for (var i = 0; i < ids.Length; i++)
        {
            ids[i] = Guid.NewGuid();
            var status = new MultiSourceDownloadStatus { Id = ids[i] };
            Assert.True(jobs.TryStart(status));
            jobs.Finish(status, new MultiSourceDownloadResult { Success = true });
        }

        Assert.Empty(jobs.Active);
        Assert.Null(jobs.Get(ids[0]));
        Assert.All(ids[1..], id => Assert.NotNull(jobs.Get(id)));
    }
}
