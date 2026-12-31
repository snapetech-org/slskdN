// <copyright file="LibraryHealthRemediationServiceTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.LibraryHealth;

using System.Collections.Concurrent;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using ContentSafety = slskd.Common.Security.ContentSafety;
using slskd.HashDb;
using slskd.Integrations.MusicBrainz;
using slskd.Integrations.MusicBrainz.Models;
using slskd.LibraryHealth;
using slskd.LibraryHealth.Remediation;
using slskd.Transfers.MultiSource;
using Xunit;

public class LibraryHealthRemediationServiceTests
{
    private sealed class TemporaryDirectory : IDisposable
    {
        public string Path { get; } = Directory.CreateTempSubdirectory().FullName;

        public void Dispose() => Directory.Delete(Path);
    }

    [Fact]
    public void RejectsRepairViaWritableDirectoryLinkToSharedAlbum()
    {
        if (OperatingSystem.IsWindows())
        {
            return; // Link creation requires additional Windows privileges.
        }

        using var album = new TemporaryDirectory();
        using var separate = new TemporaryDirectory();
        var link = Path.Combine(separate.Path, "album");
        Directory.CreateSymbolicLink(link, album.Path);
        try
        {
            var shares = new[] { "[Music]" + album.Path };
            Assert.True(slskd.Core.API.StorageReview.AllowsRepair(separate.Path, shares));
            Assert.False(slskd.Core.API.StorageReview.AllowsRepair(link, shares));
        }
        finally
        {
            Directory.Delete(link);
        }
    }

    [Theory]
    [InlineData("shared")]
    [InlineData("missing")]
    [InlineData("fixing")]
    [InlineData("unidentified")]
    public async Task RejectsUnsafeSelectionBeforeStartingAnyDownload(string reason)
    {
        using var folder = new TemporaryDirectory();
        var issue = new LibraryIssue
        {
            IssueId = "one",
            Status = reason == "fixing" ? LibraryIssueStatus.Fixing : LibraryIssueStatus.Detected,
            CanAutoFix = true,
            Type = LibraryIssueType.CorruptedFile,
            MusicBrainzRecordingId = reason == "unidentified" ? "" : "rec-1",
            FilePath = Path.Combine(folder.Path, "song.flac"),
        };
        var options = new slskd.Options
        {
            Shares = new() { Directories = reason == "shared" ? new[] { "[Alias]" + folder.Path } : Array.Empty<string>() },
        };
        var hashDb = new Mock<IHashDbService>(MockBehavior.Strict);
        hashDb.Setup(db => db.GetLibraryIssuesByIdsAsync(It.IsAny<IEnumerable<string>>(), default))
            .ReturnsAsync(new List<LibraryIssue> { issue });
        var service = new LibraryHealthRemediationService(
            Mock.Of<IServiceProvider>(),
            Mock.Of<IOptionsMonitor<slskd.Options>>(o => o.CurrentValue == options),
            hashDb.Object,
            new Mock<IMultiSourceDownloadService>(MockBehavior.Strict).Object,
            new Mock<IMusicBrainzClient>(MockBehavior.Strict).Object,
            NullLogger<LibraryHealthRemediationService>.Instance);
        var ids = new List<string> { "one" };
        if (reason == "missing")
        {
            ids.Add("unavailable");
        }

        await Assert.ThrowsAsync<InvalidRemediationSelectionException>(() => service.CreateRemediationJobAsync(ids));
        Assert.Empty(Directory.EnumerateFileSystemEntries(folder.Path));
    }

    [Theory]
    [InlineData("success")]
    [InlineData("second failed")]
    [InlineData("second threw")]
    [InlineData("unavailable")]
    [InlineData("collision")]
    [InlineData("stale")]
    public async Task AlbumCompletionRequiresEveryRecording(string scenario)
    {
        using var folder = new TemporaryDirectory();
        var albumDirectory = folder.Path;
        using var metadata = JsonDocument.Parse("""
            [
              { "recording_id": "rec-1" },
              { "recording_id": "rec-2" }
            ]
            """);

        var issue = new LibraryIssue
        {
            IssueId = "issue-1",
            Type = LibraryIssueType.MissingTrackInRelease,
            FilePath = albumDirectory,
            MusicBrainzReleaseId = "release-1",
            CanAutoFix = true,
            Status = LibraryIssueStatus.Detected,
            Metadata = new Dictionary<string, object>
            {
                ["missing_tracks"] = metadata.RootElement.Clone(),
            },
        };

        var hashDb = new Mock<IHashDbService>();
        hashDb
            .Setup(service => service.GetLibraryIssuesByIdsAsync(It.IsAny<IEnumerable<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<LibraryIssue> { issue });
        hashDb
            .Setup(service => service.UpdateLibraryIssueStatusesAsync(
                It.IsAny<IEnumerable<string>>(),
                LibraryIssueStatus.Fixing,
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(scenario == "stale" ? 0 : 1);

        var musicBrainz = new Mock<IMusicBrainzClient>();
        musicBrainz
            .Setup(service => service.GetRecordingAsync("rec-1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TrackTarget { MusicBrainzRecordingId = "rec-1", Artist = "Artist", Title = "Track One" });
        musicBrainz
            .Setup(service => service.GetRecordingAsync("rec-2", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new TrackTarget { MusicBrainzRecordingId = "rec-2", Artist = "Artist", Title = "Track Two" });

        if (scenario == "unavailable")
        {
            musicBrainz.Setup(client => client.GetRecordingAsync("rec-2", It.IsAny<CancellationToken>()))
                .ReturnsAsync((TrackTarget?)null);
        }
        else if (scenario == "collision")
        {
            musicBrainz.Setup(client => client.GetRecordingAsync("rec-2", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new TrackTarget { Artist = "Artist", Title = "Track One" });
        }

        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var finished = new TaskCompletionSource<LibraryIssueStatus>(TaskCreationOptions.RunContinuationsAsynchronously);
        hashDb.Setup(db => db.UpdateLibraryIssueStatusesAsync(
                It.IsAny<IEnumerable<string>>(), It.Is<LibraryIssueStatus>(status => status != LibraryIssueStatus.Fixing),
                It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns((IEnumerable<string> _, LibraryIssueStatus status, string? _, CancellationToken _) =>
            {
                finished.SetResult(status);
                return Task.FromResult(1);
            });

        var requests = new ConcurrentBag<MultiSourceDownloadRequest>();
        var allDownloadsQueued = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var queuedDownloadCount = 0;
        var multiSource = new Mock<IMultiSourceDownloadService>();
        multiSource
            .Setup(service => service.FindVerifiedSourcesAsync(It.IsAny<string>(), 0, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((string filename, long _, string? _, CancellationToken _) => new ContentVerificationResult
            {
                Filename = filename,
                FileSize = 1234,
                BestSemanticKey = "rec/flac",
                SourcesByHash = new Dictionary<string, List<VerifiedSource>>
                {
                    ["hash"] = new()
                    {
                        new VerifiedSource { Username = "peer", FullPath = filename, ContentHash = "hash" },
                    },
                },
                SourcesBySemanticKey = new Dictionary<string, List<VerifiedSource>>
                {
                    ["rec/flac"] = new()
                    {
                        new VerifiedSource { Username = "peer", FullPath = filename, ContentHash = "hash" },
                    },
                },
            });
        multiSource
            .Setup(service => service.SelectCanonicalSourcesAsync(It.IsAny<ContentVerificationResult>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ContentVerificationResult result, CancellationToken _) => result.BestSources);
        multiSource
            .Setup(service => service.DownloadAsync(It.IsAny<MultiSourceDownloadRequest>(), It.IsAny<CancellationToken>()))
            .Callback<MultiSourceDownloadRequest, CancellationToken>((request, _) =>
            {
                requests.Add(request);
                if (Interlocked.Increment(ref queuedDownloadCount) == 2)
                {
                    allDownloadsQueued.TrySetResult();
                }
            })
            .Returns(async (MultiSourceDownloadRequest request, CancellationToken _) =>
            {
                var second = request.TargetMusicBrainzRecordingId == "rec-2";
                if (second)
                {
                    await release.Task;
                    if (scenario == "second threw")
                    {
                        throw new IOException("Simulated failure");
                    }
                }

                return new MultiSourceDownloadResult
                {
                    Id = request.Id,
                    Filename = request.Filename,
                    OutputPath = request.OutputPath,
                    Success = !second || scenario == "success",
                };
            });

        var service = new LibraryHealthRemediationService(
            Mock.Of<IServiceProvider>(),
            Mock.Of<IOptionsMonitor<slskd.Options>>(o => o.CurrentValue == new slskd.Options()),
            hashDb.Object,
            multiSource.Object,
            musicBrainz.Object,
            NullLogger<LibraryHealthRemediationService>.Instance);

        if (scenario is "unavailable" or "collision" or "stale")
        {
            await Assert.ThrowsAsync<InvalidRemediationSelectionException>(
                () => service.CreateRemediationJobAsync(new List<string> { "issue-1" }));
            multiSource.Verify(source => source.DownloadAsync(
                It.IsAny<MultiSourceDownloadRequest>(), It.IsAny<CancellationToken>()), Times.Never);
            return;
        }

        var jobId = await service.CreateRemediationJobAsync(new List<string> { "issue-1" });

        Assert.True(Guid.TryParse(jobId, out _));
        musicBrainz.Verify(client => client.GetRecordingAsync("rec-1", It.IsAny<CancellationToken>()), Times.Once);
        musicBrainz.Verify(client => client.GetRecordingAsync("rec-2", It.IsAny<CancellationToken>()), Times.Once);
        multiSource.Verify(service => service.FindVerifiedSourcesAsync("Artist - Track One.flac", 0, null, It.IsAny<CancellationToken>()), Times.Once);
        multiSource.Verify(service => service.FindVerifiedSourcesAsync("Artist - Track Two.flac", 0, null, It.IsAny<CancellationToken>()), Times.Once);
        hashDb.Verify(service => service.GetLibraryIssuesByIdsAsync(
            It.Is<IEnumerable<string>>(ids => ids.SequenceEqual(new[] { "issue-1" })),
            It.IsAny<CancellationToken>()), Times.Once);
        hashDb.Verify(service => service.UpdateLibraryIssueStatusesAsync(
            It.Is<IEnumerable<string>>(ids => ids.SequenceEqual(new[] { "issue-1" })),
            LibraryIssueStatus.Fixing,
            It.Is<string>(value => IsGuid(value)),
            It.IsAny<CancellationToken>()), Times.Once);
        hashDb.Verify(service => service.GetLibraryIssuesAsync(
            It.IsAny<LibraryHealthIssueFilter>(),
            It.IsAny<CancellationToken>()), Times.Never);
        hashDb.Verify(service => service.UpdateLibraryIssueStatusAsync(
            It.IsAny<string>(),
            It.IsAny<LibraryIssueStatus>(),
            It.IsAny<CancellationToken>()), Times.Never);

        await allDownloadsQueued.Task.WaitAsync(TimeSpan.FromSeconds(2));
        Assert.DoesNotContain(requests, request => request.Id.ToString() == jobId);
        Assert.False(finished.Task.IsCompleted);
        release.SetResult();
        Assert.Equal(scenario == "success" ? LibraryIssueStatus.Resolved : LibraryIssueStatus.Failed,
            await finished.Task.WaitAsync(TimeSpan.FromSeconds(5)));
        Assert.Contains(
            requests,
            request => request.TargetMusicBrainzRecordingId == "rec-1" &&
                request.OutputPath == Path.Combine(albumDirectory, "Artist - Track One.flac"));
        Assert.Contains(
            requests,
            request => request.TargetMusicBrainzRecordingId == "rec-2" &&
                request.OutputPath == Path.Combine(albumDirectory, "Artist - Track Two.flac"));
    }

    [Fact]
    public async Task CheckJobStatusAndResolveIssuesAsync_UsesIndexedJobReadAndSetUpdate()
    {
        var jobId = Guid.NewGuid();
        var issues = Enumerable.Range(1, 100)
            .Select(index => new LibraryIssue
            {
                IssueId = $"issue-{index}",
                RemediationJobId = jobId.ToString(),
                Status = LibraryIssueStatus.Fixing,
            })
            .ToList();
        var hashDb = new Mock<IHashDbService>();
        hashDb.Setup(service => service.GetLibraryIssuesByRemediationJobAsync(
                jobId.ToString(),
                LibraryIssueStatus.Fixing,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(issues);
        hashDb.Setup(service => service.UpdateLibraryIssueStatusesAsync(
                It.IsAny<IEnumerable<string>>(),
                LibraryIssueStatus.Resolved,
                jobId.ToString(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(100);
        var multiSource = new Mock<IMultiSourceDownloadService>();
        multiSource.Setup(service => service.GetStatus(jobId))
            .Returns(new MultiSourceDownloadStatus { Id = jobId, State = MultiSourceDownloadState.Completed });
        var service = new LibraryHealthRemediationService(
            Mock.Of<IServiceProvider>(),
            Mock.Of<IOptionsMonitor<slskd.Options>>(o => o.CurrentValue == new slskd.Options()),
            hashDb.Object,
            multiSource.Object,
            Mock.Of<IMusicBrainzClient>(),
            NullLogger<LibraryHealthRemediationService>.Instance);

        await service.CheckJobStatusAndResolveIssuesAsync(jobId.ToString());

        hashDb.Verify(value => value.UpdateLibraryIssueStatusesAsync(
            It.Is<IEnumerable<string>>(ids => ids.Count() == 100),
            LibraryIssueStatus.Resolved,
            jobId.ToString(),
            It.IsAny<CancellationToken>()), Times.Once);
        hashDb.Verify(value => value.UpdateLibraryIssueStatusAsync(
            It.IsAny<string>(),
            It.IsAny<LibraryIssueStatus>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public void RepairPublishesOutsideSharesAndRemovesStagingFiles()
    {
        using var album = new TemporaryDirectory();
        using var downloads = new TemporaryDirectory();
        var shares = new[] { "[Music]" + album.Path };
        var original = Path.Combine(album.Path, "song.flac");
        var output = Path.Combine(downloads.Path, "song.flac");
        File.WriteAllText(original, "library");
        File.WriteAllText(output, "previous download");
        try
        {
            var modified = File.GetLastWriteTimeUtc(original);
            Assert.True(slskd.Core.API.StorageReview.AllowsRepair(downloads.Path, shares));
            Assert.False(slskd.Core.API.StorageReview.AllowsRepair(album.Path, shares));
            foreach (var publish in new[] { false, true })
            {
                var staged = ContentSafety.CreateStagingPath(output, downloads.Path);
                Directory.CreateDirectory(Path.GetDirectoryName(staged)!);
                File.WriteAllText(staged, "replacement");
                if (publish)
                {
                    ContentSafety.PublishStagedFile(staged, output, downloads.Path, overwrite: true);
                }
                else
                {
                    ContentSafety.DeleteStagedFile(staged, downloads.Path);
                }

                Assert.False(Directory.Exists(Path.GetDirectoryName(staged)));
                Assert.Equal(publish ? "replacement" : "previous download", File.ReadAllText(output));
                Assert.Equal("library", File.ReadAllText(original));
                Assert.Equal(modified, File.GetLastWriteTimeUtc(original));
            }
        }
        finally
        {
            File.Delete(original);
            File.Delete(output);
        }
    }

    private static bool IsGuid(string value) => Guid.TryParse(value, out _);
}
