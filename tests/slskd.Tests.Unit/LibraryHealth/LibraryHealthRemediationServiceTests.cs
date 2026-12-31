// <copyright file="LibraryHealthRemediationServiceTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.LibraryHealth;

using System.Collections.Concurrent;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using ContentSafety = slskd.Common.Security.ContentSafety;
using slskd.HashDb;
using slskd.Integrations.MusicBrainz;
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

    // MusicBrainz recording lookups from 2026-12-31. These distinct recordings have
    // the same title. Losing artist-credit would collapse their output paths.
    private const string FirstRecording = "5e1609ce-e24e-4433-bd74-53ff6784155e";
    private const string SecondRecording = "9305ee40-ee26-4360-9320-278dbce76852";

    private sealed class RecordingHandler(string scenario) : HttpMessageHandler
    {
        public List<string> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var id = request.RequestUri!.Segments.Last();
            Requests.Add(id);
            var second = id == SecondRecording;
            if (second && scenario == "unavailable")
            {
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
            }

            var metadata = new Dictionary<string, object>
            {
                ["id"] = second && scenario == "wrong recording" ? "rec-3" : id,
                ["title"] = second && scenario == "missing title" ? " " : "Silence, Silence",
                ["artist-credit"] = new[] { new { name = second && scenario != "collision" ? "Discharge" : "I Am the Architect" } },
            };
            if (second && scenario == "missing artist")
            {
                metadata.Remove("artist-credit");
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonSerializer.Serialize(metadata)),
            });
        }
    }

    [Theory]
    [InlineData("no fingerprint")]
    [InlineData("no provider")]
    [InlineData("no client id")]
    [InlineData("wrong recording")]
    [InlineData("missing title")]
    [InlineData("missing artist")]
    [InlineData("success")]
    [InlineData("second failed")]
    [InlineData("unverified result")]
    [InlineData("wrong result")]
    [InlineData("second threw")]
    [InlineData("unavailable")]
    [InlineData("collision")]
    [InlineData("stale")]
    public async Task AlbumCompletionRequiresEveryRecording(string scenario)
    {
        using var folder = new TemporaryDirectory();
        var albumDirectory = folder.Path;
        using var metadata = JsonDocument.Parse($$"""
            [
              { "recording_id": "{{FirstRecording}}" },
              { "recording_id": "{{SecondRecording}}" }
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

        using var handler = new RecordingHandler(scenario);
        var factory = new Mock<IHttpClientFactory>();
        factory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(() => new HttpClient(handler, false));
        var musicBrainz = new MusicBrainzClient(
            factory.Object,
            new TestOptionsMonitor<slskd.Options>(new slskd.Options()),
            NullLogger<MusicBrainzClient>.Instance);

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
                var second = request.TargetMusicBrainzRecordingId == SecondRecording;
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
                    Success = !second || scenario != "second failed",
                    FingerprintVerified = !second || scenario != "unverified result",
                    ResolvedRecordingId = second && scenario == "wrong result" ? FirstRecording : request.TargetMusicBrainzRecordingId,
                };
            });

        var settings = new slskd.Options
        {
            Integration = new()
            {
                Chromaprint = new() { Enabled = scenario != "no fingerprint" },
                AcoustId = new() { Enabled = scenario != "no provider", ClientId = scenario == "no client id" ? " " : "fixture" },
            },
        };
        var service = new LibraryHealthRemediationService(
            Mock.Of<IServiceProvider>(),
            new TestOptionsMonitor<slskd.Options>(settings),
            hashDb.Object,
            multiSource.Object,
            musicBrainz,
            NullLogger<LibraryHealthRemediationService>.Instance);

        if (scenario is "no fingerprint" or "no provider" or "no client id")
        {
            var error = await Assert.ThrowsAsync<InvalidRemediationSelectionException>(
                () => service.CreateRemediationJobAsync(new List<string> { "issue-1" }));
            Assert.Contains("Chromaprint", error.PublicMessage);
            Assert.Empty(handler.Requests);
            multiSource.VerifyNoOtherCalls();
            hashDb.Verify(db => db.UpdateLibraryIssueStatusesAsync(
                It.IsAny<IEnumerable<string>>(), It.IsAny<LibraryIssueStatus>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
            return;
        }

        if (scenario is "unavailable" or "collision" or "stale" or "missing artist" or "missing title" or "wrong recording")
        {
            await Assert.ThrowsAsync<InvalidRemediationSelectionException>(
                () => service.CreateRemediationJobAsync(new List<string> { "issue-1" }));
            multiSource.Verify(source => source.DownloadAsync(
                It.IsAny<MultiSourceDownloadRequest>(), It.IsAny<CancellationToken>()), Times.Never);
            return;
        }

        var jobId = await service.CreateRemediationJobAsync(new List<string> { "issue-1" });

        Assert.True(Guid.TryParse(jobId, out _));
        Assert.Equal(new[] { FirstRecording, SecondRecording }, handler.Requests);
        multiSource.Verify(service => service.FindVerifiedSourcesAsync("I Am the Architect - Silence, Silence.flac", 0, null, It.IsAny<CancellationToken>()), Times.Once);
        multiSource.Verify(service => service.FindVerifiedSourcesAsync("Discharge - Silence, Silence.flac", 0, null, It.IsAny<CancellationToken>()), Times.Once);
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
        Assert.All(requests, request => Assert.True(request.RequireRecordingMatch));
        Assert.DoesNotContain(requests, request => request.Id.ToString() == jobId);
        Assert.False(finished.Task.IsCompleted);
        release.SetResult();
        Assert.Equal(scenario == "success" ? LibraryIssueStatus.Resolved : LibraryIssueStatus.Failed,
            await finished.Task.WaitAsync(TimeSpan.FromSeconds(5)));
        Assert.Contains(
            requests,
            request => request.TargetMusicBrainzRecordingId == FirstRecording &&
                request.OutputPath == Path.Combine(albumDirectory, "I Am the Architect - Silence, Silence.flac"));
        Assert.Contains(
            requests,
            request => request.TargetMusicBrainzRecordingId == SecondRecording &&
                request.OutputPath == Path.Combine(albumDirectory, "Discharge - Silence, Silence.flac"));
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
