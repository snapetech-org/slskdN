// <copyright file="MultiSourceDownloadServiceFailoverTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Transfers.MultiSource;

using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using slskd;
using slskd.Tests.Unit;
using slskd.Transfers.MultiSource;
using Soulseek;
using Xunit;
using Directory = System.IO.Directory;
using File = System.IO.File;

public class MultiSourceDownloadServiceFailoverTests
{
    [Theory]
    [InlineData("complete")]
    [InlineData("withdraw")]
    [InlineData("stall")]
    [InlineData("mismatch")]
    public async Task DownloadAsync_ResumesOnceAndPublishesOnlyVerifiedBytes(string scenario)
    {
        var root = Directory.CreateTempSubdirectory("slskdn-failover-");
        try
        {
            var path = Path.Combine(root.FullName, "sample.mp3");
            var content = "ID3-synthetic-audio-data"u8.ToArray();
            var original = "previous library file"u8.ToArray();
            await File.WriteAllBytesAsync(path, original);
            var attempts = new List<(string Peer, long Offset)>();
            var client = new Mock<ISoulseekClient>();
            client.Setup(c => c.DownloadAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Func<Task<Stream>>>(),
                It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int?>(), It.IsAny<TransferOptions>(),
                It.IsAny<CancellationToken>()))
                .Returns(async (string peer, string filename, Func<Task<Stream>> open, long size,
                    long offset, int? token, TransferOptions options, CancellationToken ct) =>
                {
                    attempts.Add((peer, offset));
                    var output = await open();
                    if (peer == "first" && scenario != "complete")
                    {
                        await output.WriteAsync(content.AsMemory(0, 7), ct);
                        if (scenario == "stall")
                        {
                            await Task.Delay(Timeout.Infinite, ct);
                        }

                        throw new IOException("Peer withdrew");
                    }

                    var tail = content[(int)offset..];
                    if (scenario == "mismatch")
                    {
                        tail[^1] ^= 1;
                    }

                    await output.WriteAsync(tail, ct);
                    return new Transfer(TransferDirection.Download, peer, filename, token ?? 1,
                        TransferStates.Completed | TransferStates.Succeeded, size, offset, offset + tail.Length);
                });

            var settings = new Options { Directories = new Options.DirectoriesOptions { Downloads = root.FullName } };
            var activity = new NetworkActivity();
            var service = new MultiSourceDownloadService(
                NullLogger<MultiSourceDownloadService>.Instance, client.Object,
                Mock.Of<IContentVerificationService>(), optionsMonitor: new TestOptionsMonitor<Options>(settings), activity: activity);
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            var result = await service.DownloadAsync(new MultiSourceDownloadRequest
            {
                Filename = "sample.mp3",
                OutputPath = path,
                FileSize = content.Length,
                ExpectedHash = Convert.ToHexString(SHA256.HashData(content)),
                Sources =
                [
                    new VerifiedSource { Username = "first", FullPath = "sample.mp3" },
                    new VerifiedSource { Username = "FIRST", FullPath = "duplicate.mp3" },
                    new VerifiedSource { Username = "second", FullPath = "sample.mp3" },
                ],
            }, deadline.Token);

            Assert.Equal(scenario == "complete" ? 1 : 2, attempts.Count);
            Assert.Equal(("first", 0L), attempts[0]);
            if (scenario != "complete")
            {
                Assert.Equal(("second", 7L), attempts[1]);
            }

            Assert.Equal(attempts.Count, result.SourcesUsed);
            Assert.Equal(content.Length, result.BytesDownloaded);
            if (scenario == "mismatch")
            {
                Assert.False(result.Success);
                Assert.Contains("hash verification failed", result.Error, StringComparison.Ordinal);
                Assert.Null(result.CompletionMethod);
                Assert.Equal(original, await File.ReadAllBytesAsync(path));
            }
            else
            {
                Assert.True(result.Success, result.Error);
                Assert.Equal(scenario == "complete" ? "single_source" : "sequential_failover", result.CompletionMethod);
                Assert.Equal(content, await File.ReadAllBytesAsync(path));
            }

            Assert.True(activity.Snapshot()["swarm"].Recent);
            Assert.Empty(service.ActiveDownloads);
            var summary = service.GetStatus(result.Id);
            if (result.Success)
            {
                Assert.NotNull(summary);
                Assert.Equal(result.CompletionMethod, summary.CompletionMethod);
                Assert.Equal(MultiSourceDownloadState.Completed, summary.State);
                Assert.Equal(100, summary.PercentComplete);
                Assert.Empty(summary.Filename);
            }
            else
            {
                Assert.Null(summary);
            }

            Assert.Single(root.GetFiles());
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData("withdraw")]
    [InlineData("stall")]
    [InlineData("mismatch")]
    [InlineData("unverified")]
    [InlineData("race")]
    public async Task MeshWorkers_PreserveExistingFileUntilVerifiedAssembly(string scenario)
    {
        var root = Directory.CreateTempSubdirectory("slskdn-parallel-");
        try
        {
            var path = Path.Combine(root.FullName, "test.mp3");
            var original = "previous file"u8.ToArray();
            await File.WriteAllBytesAsync(path, original);
            var bytes = RandomNumberGenerator.GetBytes(131072);
            "ID3"u8.CopyTo(bytes);
            var workers = new System.Collections.Concurrent.ConcurrentDictionary<string, int>();
            var ready = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(45));
            var client = new Mock<ISoulseekClient>();
            client.Setup(c => c.DownloadAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Func<Task<Stream>>>(),
                It.IsAny<long>(), It.IsAny<long>(), It.IsAny<int?>(), It.IsAny<TransferOptions>(),
                It.IsAny<CancellationToken>()))
                .Returns(async (string peer, string filename, Func<Task<Stream>> open, long size,
                    long offset, int? token, TransferOptions options, CancellationToken ct) =>
                {
                    workers.AddOrUpdate(peer, 1, (_, count) => count + 1);
                    if (workers.Count == 2)
                    {
                        ready.TrySetResult();
                    }

                    await ready.Task.WaitAsync(deadline.Token);
                    var output = await open();
                    if (peer == "first" && scenario is "stall" or "withdraw")
                    {
                        await output.WriteAsync(bytes.AsMemory((int)offset, 7), ct);
                        if (scenario == "stall")
                        {
                            await Task.Delay(Timeout.Infinite, ct);
                        }

                        throw new IOException("Peer withdrew");
                    }

                    var chunk = bytes[(int)offset..];
                    if (scenario == "mismatch")
                    {
                        chunk[8] ^= 1;
                    }

                    await output.WriteAsync(chunk, ct);
                    return new Transfer(TransferDirection.Download, peer, filename, token ?? 1,
                        TransferStates.Completed | TransferStates.Succeeded, size, offset, offset + chunk.Length);
                });
            var settings = new Options { Directories = new Options.DirectoriesOptions { Downloads = root.FullName } };
            var activity = new NetworkActivity();
            var service = new MultiSourceDownloadService(
                NullLogger<MultiSourceDownloadService>.Instance, client.Object,
                Mock.Of<IContentVerificationService>(), optionsMonitor: new TestOptionsMonitor<Options>(settings), activity: activity);
            var result = await service.DownloadAsync(new MultiSourceDownloadRequest
            {
                Filename = "test.mp3",
                OutputPath = path,
                FileSize = bytes.Length,
                ChunkSize = scenario == "race" ? bytes.Length : 32768,
                RequireRecordingMatch = scenario == "unverified",
                TargetMusicBrainzRecordingId = scenario == "unverified" ? Guid.NewGuid().ToString() : null,
                ExpectedHash = Convert.ToHexString(SHA256.HashData(bytes)),
                Sources =
                [
                    new VerifiedSource { Username = "first", FullPath = "test.mp3", Method = VerificationMethod.MeshOverlay },
                    new VerifiedSource { Username = "FIRST", FullPath = "test.mp3", Method = VerificationMethod.MeshOverlay },
                    new VerifiedSource { Username = "second", FullPath = "test.mp3", Method = VerificationMethod.MeshOverlay },
                ],
            }, deadline.Token);

            Assert.Equal(2, workers.Count);
            if (scenario is "mismatch" or "unverified")
            {
                Assert.False(result.Success);
                Assert.Contains(scenario == "mismatch" ? "hash verification failed" : "recording verification failed", result.Error);
                Assert.Null(result.CompletionMethod);
                Assert.Equal(original, await File.ReadAllBytesAsync(path));
            }
            else
            {
                Assert.True(result.Success, result.Error);
                Assert.Equal("parallel_chunks", result.CompletionMethod);
                Assert.Equal(scenario == "race" ? 1 : 4, result.Chunks.Count);
                var status = Assert.IsType<MultiSourceDownloadStatus>(service.GetStatus(result.Id));
                Assert.Equal(result.Chunks.Count, status.CompletedChunks);
                Assert.Equal(bytes.Length, status.BytesDownloaded);
                Assert.Equal(bytes, await File.ReadAllBytesAsync(path));
            }

            Assert.Single(root.GetFiles());
            Assert.True(activity.Snapshot()["swarm"].Recent);
            Assert.Empty(service.ActiveDownloads);
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }
}
