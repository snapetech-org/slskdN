// <copyright file="IncompleteRetryPathTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Transfers.Downloads;

using System;
using System.IO;
using slskd.Transfers;
using slskd.Transfers.Downloads;
using Xunit;

public sealed class IncompleteRetryPathTests : IDisposable
{
    private readonly string root = Directory.CreateTempSubdirectory().FullName;

    [Fact]
    public void ResumeUsesOnlyMatchingShortUpstreamFileWhenForkFileIsAbsent()
    {
        var current = Path.Combine(root, "shared", "fixture.bin");
        var upstream = Path.Combine(root, "alice", "shared", "fixture.bin");
        Directory.CreateDirectory(Path.GetDirectoryName(upstream)!);
        File.WriteAllText(upstream, "test");
        Assert.Equal(upstream, Resolve("alice"));
        Assert.Equal(current, Resolve("bob"));
        Assert.Equal(current, Resolve("alice", RetryIncompleteStrategy.Overwrite));
        Assert.Equal(current, Resolve("alice", size: 4));
        Assert.Equal(current, Resolve("alice", size: 2));
        Assert.Equal(current, Resolve("x/../alice"));
        Assert.Equal(current, Resolve("."));
        var batch = Guid.NewGuid();
        Assert.Equal(Path.Combine(root, batch.ToString(), "shared", "fixture.bin"), Resolve("alice", batch: batch));
        Directory.CreateDirectory(Path.GetDirectoryName(current)!);
        File.WriteAllText(current, "fork");
        Assert.Equal(current, Resolve("alice"));
    }

    public void Dispose() => Directory.Delete(root, recursive: true);

    private string Resolve(string peer, RetryIncompleteStrategy strategy = RetryIncompleteStrategy.Resume, long size = 10, Guid? batch = null) =>
        DownloadService.GetIncompleteRetryFilename(
            new Transfer { Username = peer, Filename = @"shared\fixture.bin", Size = size, BatchId = batch }, root, strategy);
}
