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

            // The batch shares a single output directory.
            var targets = issues.Select(issue => album ? issue.FilePath : Path.GetDirectoryName(issue.FilePath))
                .Distinct().ToList();
            if (targets.Count != 1 || string.IsNullOrWhiteSpace(targets[0]) ||
                !StorageReview.AllowsRepair(targets[0]!, options.CurrentValue.Shares.Directories))
            {
                throw new InvalidRemediationSelectionException("Choose one writable directory outside the shared collection");
            }

            var integration = options.CurrentValue.Integration;
            if (!integration.Chromaprint.Enabled || !integration.AcoustId.Enabled ||
                string.IsNullOrWhiteSpace(integration.AcoustId.ClientId))
            {
                throw InvalidRemediationSelectionException.VerificationUnavailable();
            }

            var requests = strategy switch
            {
                RemediationStrategy.RedownloadTracks or RemediationStrategy.ReplaceWithCanonical =>
                    await CreateTrackRedownloadJobAsync(issues, cancellationToken).ConfigureAwait(false),
                RemediationStrategy.CompleteAlbum =>
                    await CreateAlbumCompletionJobAsync(issues, cancellationToken).ConfigureAwait(false),
                _ => throw new NotSupportedException($"Remediation strategy {strategy} not supported"),
            };

            // A multi-track job must never inherit a single child's terminal state.
            var jobId = (requests.Count == 1 ? requests[0].Id : Guid.NewGuid()).ToString();
            var ids = issues.Select(issue => issue.IssueId).ToArray();
            var claimed = await hashDb.UpdateLibraryIssueStatusesAsync(
                ids, LibraryIssueStatus.Fixing, jobId, cancellationToken).ConfigureAwait(false);
            if (claimed != ids.Length)
            {
                throw new InvalidRemediationSelectionException("Selection changed while preparing repairs");
            }

            // A disconnected HTTP client must not abandon an already claimed job.
            _ = RunRepairAsync(requests, ids, jobId);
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
                    jobId, cancellationToken).ConfigureAwait(false);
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
                    jobId, cancellationToken).ConfigureAwait(false);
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

        private async Task<List<MultiSourceDownloadRequest>> CreateTrackRedownloadJobAsync(List<LibraryIssue> issues, CancellationToken ct)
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

        private async Task<List<MultiSourceDownloadRequest>> CreateRecordingDownloadJobsAsync(
            IReadOnlyCollection<string> recordingIds,
            string targetDir,
            CancellationToken ct)
        {
            log.LogInformation(
                "[LH-Remediation] Creating recording remediation jobs for {Count} recordings to {Dir}",
                recordingIds.Count,
                targetDir);

            // Create download jobs for each recording
            var requests = new List<MultiSourceDownloadRequest>();
            var outputs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var recordingId in recordingIds)
            {
                // Get track metadata from MusicBrainz
                var trackMetadata = await musicBrainzClient.GetRecordingAsync(recordingId, ct).ConfigureAwait(false);

                if (trackMetadata == null
                    || !string.Equals(trackMetadata.MusicBrainzRecordingId, recordingId, StringComparison.OrdinalIgnoreCase)
                    || string.IsNullOrWhiteSpace(trackMetadata.Artist)
                    || string.IsNullOrWhiteSpace(trackMetadata.Title))
                {
                    log.LogWarning("[LH-Remediation] Incomplete or mismatched metadata for recording {RecordingId}", recordingId);
                    throw new InvalidRemediationSelectionException("Every selected recording needs metadata and a verified source");
                }

                // Find verified sources using multi-source download service
                // Note: We need a filename - use a constructed one based on metadata
                var constructedFilename = SanitizeFileName($"{trackMetadata.Artist} - {trackMetadata.Title}.flac");

                if (!outputs.Add(constructedFilename))
                {
                    throw new InvalidRemediationSelectionException("Multiple recordings have the same destination");
                }

                // Try to find sources - this will search and verify
                var verificationResult = await multiSourceDownloads.FindVerifiedSourcesAsync(
                    constructedFilename,
                    fileSize: 0, // Unknown size, will be determined during search
                    excludeUsername: null,
                    ct).ConfigureAwait(false);

                if (verificationResult.FileSize <= 0 || verificationResult.BestSources.Count == 0)
                {
                    log.LogWarning("[LH-Remediation] No verified sources found for recording {RecordingId}", recordingId);
                    throw new InvalidRemediationSelectionException("Every selected recording needs metadata and a verified source");
                }

                // Select canonical sources if available
                var sources = await multiSourceDownloads.SelectCanonicalSourcesAsync(verificationResult, ct).ConfigureAwait(false);

                if (sources.Count == 0)
                {
                    log.LogWarning("[LH-Remediation] No suitable sources selected for recording {RecordingId}", recordingId);
                    throw new InvalidRemediationSelectionException("Every selected recording needs metadata and a verified source");
                }

                // Create download request
                var downloadRequest = new MultiSourceDownloadRequest
                {
                    Id = Guid.NewGuid(),
                    Filename = constructedFilename,
                    FileSize = verificationResult.FileSize,
                    Sources = sources,
                    OutputPath = Path.Combine(targetDir, constructedFilename),
                    RequireRecordingMatch = true,
                    TargetMusicBrainzRecordingId = recordingId,
                    TargetSemanticKey = verificationResult.BestSemanticKey
                };

                requests.Add(downloadRequest);
            }

            return requests;
        }

        private async Task<List<MultiSourceDownloadRequest>> CreateAlbumCompletionJobAsync(List<LibraryIssue> issues, CancellationToken ct)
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

            return await CreateRecordingDownloadJobsAsync(missingRecordingIds, targetDir, ct).ConfigureAwait(false);
        }

        private async Task RunRepairAsync(List<MultiSourceDownloadRequest> requests, string[] ids, string jobId)
        {
            async Task<bool> DownloadAsync(MultiSourceDownloadRequest request)
            {
                try
                {
                    var result = await multiSourceDownloads.DownloadAsync(request, CancellationToken.None).ConfigureAwait(false);
                    return result.Success && result.Id == request.Id &&
                        result.FingerprintVerified &&
                        !string.IsNullOrWhiteSpace(result.ResolvedRecordingId) &&
                        string.Equals(result.ResolvedRecordingId, request.TargetMusicBrainzRecordingId, StringComparison.OrdinalIgnoreCase);
                }
                catch (Exception ex)
                {
                    log.LogError(ex, "[LH-Remediation] Download failed for job {JobId}", jobId);
                    return false;
                }
            }

            try
            {
                var results = await Task.WhenAll(requests.Select(DownloadAsync)).ConfigureAwait(false);
                await hashDb.UpdateLibraryIssueStatusesAsync(
                    ids,
                    results.All(success => success) ? LibraryIssueStatus.Resolved : LibraryIssueStatus.Failed,
                    jobId,
                    CancellationToken.None).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "[LH-Remediation] Could not finish job {JobId}", jobId);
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
