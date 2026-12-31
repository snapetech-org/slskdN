// <copyright file="LibraryHealthRemediationService.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.LibraryHealth.Remediation
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using slskd.Core.API;
    using slskd.HashDb;
    using slskd.Integrations.MusicBrainz;
    using slskd.Transfers.MultiSource;

    /// <summary>
    ///     Service for creating remediation jobs from library health issues.
    /// </summary>
    public class LibraryHealthRemediationService : ILibraryHealthRemediationService
    {
        private readonly IServiceProvider serviceProvider;
        private readonly IOptionsMonitor<slskd.Options> options;
        private readonly IHashDbService hashDb;
        private readonly IMultiSourceDownloadService multiSourceDownloads;
        private readonly IMusicBrainzClient musicBrainzClient;
        private readonly ILogger<LibraryHealthRemediationService> log;
        private ILibraryHealthService? healthService;

        /// <summary>
        ///     Initializes a new instance of the <see cref="LibraryHealthRemediationService"/> class.
        /// </summary>
        public LibraryHealthRemediationService(
            IServiceProvider serviceProvider,
            IOptionsMonitor<slskd.Options> options,
            IHashDbService hashDb,
            IMultiSourceDownloadService multiSourceDownloads,
            IMusicBrainzClient musicBrainzClient,
            ILogger<LibraryHealthRemediationService> log)
        {
            this.serviceProvider = serviceProvider;
            this.options = options;
            this.hashDb = hashDb;
            this.multiSourceDownloads = multiSourceDownloads;
            this.musicBrainzClient = musicBrainzClient;
            this.log = log;
        }

        private ILibraryHealthService HealthService =>
            healthService ??= serviceProvider.GetRequiredService<ILibraryHealthService>();

        /// <inheritdoc/>
        public async Task<string> CreateRemediationJobAsync(List<string> issueIds, CancellationToken cancellationToken = default)
        {
            if (issueIds == null || issueIds.Count == 0 || issueIds.Any(string.IsNullOrWhiteSpace))
            {
                throw new InvalidRemediationSelectionException("Select at least one valid issue");
            }

            // Validate the whole selection before scheduling any work.
            var issues = (await hashDb.GetLibraryIssuesByIdsAsync(issueIds, cancellationToken).ConfigureAwait(false))
                .Where(issue => issue.CanAutoFix &&
                    (issue.Status == LibraryIssueStatus.Detected ||
                     issue.Status == LibraryIssueStatus.Acknowledged ||
                     issue.Status == LibraryIssueStatus.Failed))
                .ToList();

            if (!issueIds.ToHashSet().SetEquals(issues.Select(issue => issue.IssueId)))
            {
                throw new InvalidRemediationSelectionException("Selection contains unavailable issues");
            }

            var strategy = DetermineRemediationStrategy(issues);
            var album = strategy == RemediationStrategy.CompleteAlbum;
            if (issues.Any(issue => album
                ? string.IsNullOrWhiteSpace(issue.MusicBrainzReleaseId) || !ExtractMissingRecordingIds(issue).Any(id => !string.IsNullOrWhiteSpace(id))
                : issue.Type == LibraryIssueType.MissingTrackInRelease || string.IsNullOrWhiteSpace(issue.MusicBrainzRecordingId)))
            {
                throw new InvalidRemediationSelectionException("Selection lacks required recording metadata");
            }

            // Existing download code uses the first issue's directory for every track.
            var targets = issues.Select(issue => album ? issue.FilePath : Path.GetDirectoryName(issue.FilePath))
                .Distinct().ToList();
            if (targets.Count != 1 || string.IsNullOrWhiteSpace(targets[0]) ||
                !StorageReview.AllowsRepair(targets[0]!, options.CurrentValue.Shares.Directories))
            {
                throw new InvalidRemediationSelectionException("Choose one writable directory outside the shared collection");
            }

            string? jobId = null;

            switch (strategy)
            {
                case RemediationStrategy.RedownloadTracks:
                    jobId = await CreateTrackRedownloadJobAsync(issues, cancellationToken).ConfigureAwait(false);
                    break;

                case RemediationStrategy.CompleteAlbum:
                    jobId = await CreateAlbumCompletionJobAsync(issues, cancellationToken).ConfigureAwait(false);
                    break;

                case RemediationStrategy.ReplaceWithCanonical:
                    jobId = await CreateCanonicalReplacementJobAsync(issues, cancellationToken).ConfigureAwait(false);
                    break;

                default:
                    throw new NotSupportedException($"Remediation strategy {strategy} not supported");
            }

            // Link job to issues
            await hashDb.UpdateLibraryIssueStatusesAsync(
                issues.Select(issue => issue.IssueId),
                LibraryIssueStatus.Fixing,
                jobId,
                cancellationToken).ConfigureAwait(false);

            return jobId;
        }

        /// <inheritdoc/>
        public async Task LinkJobToIssuesAsync(string jobId, List<string> issueIds, CancellationToken cancellationToken = default)
        {
            var issues = await hashDb.GetLibraryIssuesByIdsAsync(issueIds, cancellationToken).ConfigureAwait(false);
            if (issues.Count > 0)
            {
                await hashDb.UpdateLibraryIssueStatusesAsync(
                    issues.Select(issue => issue.IssueId),
                    LibraryIssueStatus.Fixing,
                    jobId,
                    cancellationToken).ConfigureAwait(false);
            }

            foreach (var issue in issues)
            {
                log.LogInformation("[LH-Remediation] Linked issue {IssueId} to job {JobId}", issue.IssueId, jobId);
            }
        }

        /// <inheritdoc/>
        public async Task CheckJobStatusAndResolveIssuesAsync(string jobId, CancellationToken cancellationToken = default)
        {
            // Get all issues linked to this job
            var linkedIssues = await hashDb
                .GetLibraryIssuesByRemediationJobAsync(jobId, LibraryIssueStatus.Fixing, cancellationToken)
                .ConfigureAwait(false);

            if (linkedIssues.Count == 0)
            {
                log.LogWarning("[LH-Remediation] No issues found linked to job {JobId}", jobId);
                return;
            }

            // Check multi-source download status
            if (!Guid.TryParse(jobId, out var downloadId))
            {
                log.LogWarning("[LH-Remediation] Job ID {JobId} is not a valid GUID", jobId);
                return;
            }

            var downloadStatus = multiSourceDownloads.GetStatus(downloadId);

            if (downloadStatus == null)
            {
                log.LogWarning("[LH-Remediation] Download status not found for job {JobId}", jobId);
                return;
            }

            // Resolve issues if download completed successfully
            if (downloadStatus.State == MultiSourceDownloadState.Completed)
            {
                await hashDb.UpdateLibraryIssueStatusesAsync(
                    linkedIssues.Select(issue => issue.IssueId),
                    LibraryIssueStatus.Resolved,
                    cancellationToken: cancellationToken).ConfigureAwait(false);
                foreach (var issue in linkedIssues)
                {
                    log.LogInformation("[LH-Remediation] Resolved issue {IssueId} - download completed", issue.IssueId);
                }
            }
            else if (downloadStatus.State == MultiSourceDownloadState.Failed)
            {
                await hashDb.UpdateLibraryIssueStatusesAsync(
                    linkedIssues.Select(issue => issue.IssueId),
                    LibraryIssueStatus.Failed,
                    cancellationToken: cancellationToken).ConfigureAwait(false);
                foreach (var issue in linkedIssues)
                {
                    log.LogWarning("[LH-Remediation] Failed to fix issue {IssueId} - download failed", issue.IssueId);
                }
            }
        }

        private RemediationStrategy DetermineRemediationStrategy(List<LibraryIssue> issues)
        {
            // Check if all issues are from same release and type is MissingTrackInRelease
            if (issues.All(i => i.Type == LibraryIssueType.MissingTrackInRelease))
            {
                var releaseIds = issues.Where(i => !string.IsNullOrEmpty(i.MusicBrainzReleaseId))
                                      .Select(i => i.MusicBrainzReleaseId)
                                      .Distinct()
                                      .ToList();

                if (releaseIds.Count == 1)
                {
                    return RemediationStrategy.CompleteAlbum;
                }
            }

            // Check if issues are about non-canonical variants
            if (issues.Any(i => i.Type == LibraryIssueType.NonCanonicalVariant))
            {
                return RemediationStrategy.ReplaceWithCanonical;
            }

            // Default: redownload tracks (handles transcodes, corruption, etc.)
            return RemediationStrategy.RedownloadTracks;
        }

        private async Task<string> CreateTrackRedownloadJobAsync(List<LibraryIssue> issues, CancellationToken ct)
        {
            // Extract unique recording IDs from issues
            var recordingIds = issues
                .Where(i => !string.IsNullOrEmpty(i.MusicBrainzRecordingId))
                .Select(i => i.MusicBrainzRecordingId)
                .Distinct()
                .ToList();

            if (recordingIds.Count == 0)
            {
                throw new InvalidRemediationSelectionException("No MusicBrainz recording IDs found in issues");
            }

            // Determine target directory from first issue
            string? targetDir = Path.GetDirectoryName(issues.First().FilePath);
            if (string.IsNullOrEmpty(targetDir))
            {
                targetDir = Path.GetDirectoryName(Path.GetFullPath(issues.First().FilePath));
            }

            return await CreateRecordingDownloadJobsAsync(recordingIds, targetDir ?? string.Empty, ct).ConfigureAwait(false);
        }

        private async Task<string> CreateRecordingDownloadJobsAsync(
            IReadOnlyCollection<string> recordingIds,
            string targetDir,
            CancellationToken ct)
        {
            log.LogInformation(
                "[LH-Remediation] Creating recording remediation jobs for {Count} recordings to {Dir}",
                recordingIds.Count,
                targetDir);

            // Create download jobs for each recording
            var downloadJobs = new List<Guid>();

            foreach (var recordingId in recordingIds)
            {
                try
                {
                    // Get track metadata from MusicBrainz
                    var trackMetadata = await musicBrainzClient.GetRecordingAsync(recordingId, ct).ConfigureAwait(false);

                    if (trackMetadata == null)
                    {
                        log.LogWarning("[LH-Remediation] Could not fetch metadata for recording {RecordingId}", recordingId);
                        continue;
                    }

                    // Construct search query from track metadata
                    var searchQuery = $"{trackMetadata.Artist} {trackMetadata.Title}";

                    // Find verified sources using multi-source download service
                    // Note: We need a filename - use a constructed one based on metadata
                    var constructedFilename = SanitizeFileName($"{trackMetadata.Artist} - {trackMetadata.Title}.flac");

                    // Try to find sources - this will search and verify
                    var verificationResult = await multiSourceDownloads.FindVerifiedSourcesAsync(
                        constructedFilename,
                        fileSize: 0, // Unknown size, will be determined during search
                        excludeUsername: null,
                        ct).ConfigureAwait(false);

                    if (verificationResult.BestSources.Count == 0)
                    {
                        log.LogWarning("[LH-Remediation] No verified sources found for recording {RecordingId}", recordingId);
                        continue;
                    }

                    // Select canonical sources if available
                    var sources = await multiSourceDownloads.SelectCanonicalSourcesAsync(verificationResult, ct).ConfigureAwait(false);

                    if (sources.Count == 0)
                    {
                        log.LogWarning("[LH-Remediation] No suitable sources selected for recording {RecordingId}", recordingId);
                        continue;
                    }

                    // Get file size from verification result
                    var fileSize = verificationResult.FileSize > 0 ? verificationResult.FileSize : 0;

                    // Create download request
                    var downloadRequest = new MultiSourceDownloadRequest
                    {
                        Id = Guid.NewGuid(),
                        Filename = constructedFilename,
                        FileSize = fileSize,
                        Sources = sources,
                        OutputPath = Path.Combine(targetDir ?? string.Empty, constructedFilename),
                        TargetMusicBrainzRecordingId = recordingId,
                        TargetSemanticKey = verificationResult.BestSemanticKey
                    };

                    // Start download asynchronously (fire and forget for now)
                    _ = ObserveBackgroundTaskAsync(
                        Task.Run(() => multiSourceDownloads.DownloadAsync(downloadRequest, CancellationToken.None), CancellationToken.None),
                        recordingId);

                    downloadJobs.Add(downloadRequest.Id);
                    log.LogInformation(
                        "[LH-Remediation] Created download job {DownloadId} for recording {RecordingId}",
                        downloadRequest.Id,
                        recordingId);
                }
                catch (Exception ex)
                {
                    log.LogError(ex, "[LH-Remediation] Failed to create download job for recording {RecordingId}", recordingId);
                }
            }

            if (downloadJobs.Count == 0)
            {
                throw new InvalidOperationException("Failed to create any download jobs");
            }

            // Return the first job ID as the main job ID
            // All jobs are tracked individually via multi-source download service
            var jobId = downloadJobs[0].ToString();

            log.LogInformation(
                "[LH-Remediation] Created {Count} download jobs, main job ID: {JobId}",
                downloadJobs.Count,
                jobId);

            return jobId;
        }

        private async Task<string> CreateAlbumCompletionJobAsync(List<LibraryIssue> issues, CancellationToken ct)
        {
            // Extract unique release ID
            var releaseIds = issues
                .Where(i => !string.IsNullOrEmpty(i.MusicBrainzReleaseId))
                .Select(i => i.MusicBrainzReleaseId)
                .Distinct()
                .ToList();

            if (releaseIds.Count != 1)
            {
                throw new InvalidRemediationSelectionException("Album completion requires all issues to be from the same release");
            }

            string releaseId = releaseIds.First();

            var missingRecordingIds = issues
                .SelectMany(ExtractMissingRecordingIds)
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Select(id => id.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (missingRecordingIds.Count == 0)
            {
                throw new InvalidRemediationSelectionException("No missing track recording IDs found in issue metadata");
            }

            // Determine target directory
            string targetDir = issues.First().FilePath; // For MissingTrackInRelease, FilePath is the directory

            log.LogInformation(
                "[LH-Remediation] Creating album completion job for release {ReleaseId}, {Count} missing tracks to {Dir}",
                releaseId,
                missingRecordingIds.Count,
                targetDir);

            var jobId = await CreateRecordingDownloadJobsAsync(missingRecordingIds, targetDir, ct).ConfigureAwait(false);

            log.LogInformation(
                "[LH-Remediation] Created album completion remediation job {JobId}",
                jobId);

            return jobId;
        }

        private async Task<string> CreateCanonicalReplacementJobAsync(List<LibraryIssue> issues, CancellationToken ct)
        {
            // For canonical replacement, use the same logic as track redownload
            // but ensure canonical sources are strongly preferred
            log.LogInformation("[LH-Remediation] Creating canonical replacement job for {Count} files", issues.Count);

            return await CreateTrackRedownloadJobAsync(issues, ct).ConfigureAwait(false);
        }

        private async Task ObserveBackgroundTaskAsync(Task task, string recordingId)
        {
            try
            {
                await task.ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "[LH-Remediation] Download failed for recording {RecordingId}", recordingId);
            }
        }

        private static IEnumerable<string> ExtractMissingRecordingIds(LibraryIssue issue)
        {
            if (issue.Metadata == null || !issue.Metadata.TryGetValue("missing_tracks", out var missingObj) || missingObj == null)
            {
                yield break;
            }

            if (missingObj is System.Text.Json.JsonElement jsonElement && jsonElement.ValueKind == System.Text.Json.JsonValueKind.Array)
            {
                foreach (var trackElement in jsonElement.EnumerateArray())
                {
                    if (trackElement.TryGetProperty("recording_id", out var recIdProperty))
                    {
                        var recordingId = recIdProperty.GetString();
                        if (!string.IsNullOrWhiteSpace(recordingId))
                        {
                            yield return recordingId;
                        }
                    }
                }

                yield break;
            }

            if (missingObj is IEnumerable<Dictionary<string, object>> dictionaries)
            {
                foreach (var track in dictionaries)
                {
                    if (track.TryGetValue("recording_id", out var recordingId) && recordingId is string id)
                    {
                        yield return id;
                    }
                }
            }
        }

        private static string SanitizeFileName(string filename)
        {
            foreach (var c in Path.GetInvalidFileNameChars())
            {
                filename = filename.Replace(c, '_');
            }

            return filename;
        }
    }
}
