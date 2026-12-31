// <copyright file="RescueService.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Transfers.Rescue
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Threading;
    using System.Threading.Tasks;
    using Serilog;
    using slskd.Common.Security;
    using slskd.HashDb;
    using slskd.Integrations.AcoustId;
    using slskd.Integrations.Chromaprint;
    using slskd.Mesh;
    using slskd.Transfers.Downloads;
    using slskd.Transfers.MultiSource;
    using slskd.Transfers.MultiSource.Metrics;

    /// <summary>
    ///     Service for activating rescue mode on underperforming transfers.
    /// </summary>
    public interface IRescueService
    {
        /// <summary>
        ///     Activate rescue mode for a transfer.
        /// </summary>
        Task<RescueActivationResult> ActivateRescueModeAsync(
            string transferId,
            string username,
            string filename,
            long totalBytes,
            long bytesTransferred,
            UnderperformanceReason reason,
            CancellationToken ct = default);

        /// <summary>
        ///     Deactivate rescue mode (transfer recovered or completed).
        /// </summary>
        Task DeactivateRescueModeAsync(string transferId, CancellationToken ct = default);

        /// <summary>
        ///     Returns whether rescue mode is currently active (or pending) for the given transfer.
        /// </summary>
        bool IsRescueActive(string transferId);
    }

    public enum RescueActivationOutcome
    {
        Activated,
        GuardrailDenied,
        NoRecordingId,
        NoOverlayPeers,
        MultiSourceDenied,
        MultiSourceUnavailable,
        Failed,
    }

    public sealed record RescueActivationResult(RescueActivationOutcome Outcome, RescueJob? Job = null)
    {
        public static RescueActivationResult Activated(RescueJob job) => new(RescueActivationOutcome.Activated, job);
        public static RescueActivationResult Skipped(RescueActivationOutcome outcome) => new(outcome);
    }

    /// <summary>
    ///     Implements rescue mode for underperforming Soulseek transfers.
    /// </summary>
    public class RescueService : IRescueService
    {
        private readonly IHashDbService? hashDb;
        private readonly IFingerprintExtractionService? fingerprinting;
        private readonly IAcoustIdClient? acoustId;
        private readonly IMeshSyncService? meshSync;
        private readonly IMeshDirectory? meshDirectory;
        private readonly IMultiSourceDownloadService? multiSource;
        private readonly IDownloadService? downloadService;
        private readonly IRescueGuardrailService guardrails;
        private readonly ConcurrentDictionary<string, CancellationTokenSource> activeRescueJobs = new();
        private readonly ILogger log = Log.ForContext<RescueService>();

        /// <summary>
        ///     Initializes a new instance of the <see cref="RescueService"/> class.
        /// </summary>
        public RescueService(
            IHashDbService? hashDb = null,
            IFingerprintExtractionService? fingerprinting = null,
            IAcoustIdClient? acoustId = null,
            IMeshSyncService? meshSync = null,
            IMeshDirectory? meshDirectory = null,
            IMultiSourceDownloadService? multiSource = null,
            IDownloadService? downloadService = null,
            IRescueGuardrailService? guardrails = null)
        {
            this.hashDb = hashDb;
            this.fingerprinting = fingerprinting;
            this.acoustId = acoustId;
            this.meshSync = meshSync;
            this.meshDirectory = meshDirectory;
            this.multiSource = multiSource;
            this.downloadService = downloadService;
            this.guardrails = guardrails ?? new RescueGuardrailService();  // Default if not provided
        }

        /// <inheritdoc/>
        public async Task<RescueActivationResult> ActivateRescueModeAsync(
            string transferId,
            string username,
            string filename,
            long totalBytes,
            long bytesTransferred,
            UnderperformanceReason reason,
            CancellationToken ct = default)
        {
            log.Information("[RESCUE] Activating rescue mode for {File} (reason: {Reason})", LoggingSanitizer.SanitizeFilePath(filename), reason);

            // Step 0: Check guardrails
            var (allowed, guardReason) = await guardrails.CheckRescueAllowedAsync(transferId, filename, ct);
            if (!allowed)
            {
                log.Debug("[RESCUE] Rescue mode not allowed: {Reason}", LoggingSanitizer.SanitizeExternalIdentifier(guardReason));
                return RescueActivationResult.Skipped(RescueActivationOutcome.GuardrailDenied);
            }

            // Step 1: Resolve MusicBrainz Recording ID
            string? recordingId = await ResolveRecordingIdAsync(filename, bytesTransferred, ct);

            if (recordingId == null)
            {
                log.Debug("[RESCUE] Cannot activate rescue: unable to resolve MusicBrainz Recording ID for {File}", LoggingSanitizer.SanitizeFilePath(filename));
                return RescueActivationResult.Skipped(RescueActivationOutcome.NoRecordingId);
            }

            log.Information("[RESCUE] Resolved recording ID: {RecordingId}", LoggingSanitizer.SanitizeExternalIdentifier(recordingId));

            // Step 2: Query overlay mesh for peers with this recording
            var overlayPeers = (await DiscoverOverlayPeersAsync(recordingId, ct))
                .Where(peer => !string.IsNullOrWhiteSpace(peer.PeerId) &&
                    !string.Equals(peer.PeerId, username, StringComparison.OrdinalIgnoreCase))
                .DistinctBy(peer => peer.PeerId, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (overlayPeers.Count == 0)
            {
                log.Debug("[RESCUE] Cannot activate rescue: no overlay peers found for recording {RecordingId}", LoggingSanitizer.SanitizeExternalIdentifier(recordingId));
                return RescueActivationResult.Skipped(RescueActivationOutcome.NoOverlayPeers);
            }

            log.Information("[RESCUE] Found {Count} overlay peers with recording {RecordingId}", overlayPeers.Count, LoggingSanitizer.SanitizeExternalIdentifier(recordingId));

            // Step 2.5: Check guardrails for multi-source job
            // For now, assume original Soulseek transfer counts as 1 Soulseek peer
            int soulseekPeerCount = 1;  // The underperforming transfer
            var (jobAllowed, jobReason) = await guardrails.CheckMultiSourceJobAllowedAsync(
                overlayPeers.Count,
                soulseekPeerCount,
                ct);

            if (!jobAllowed)
            {
                log.Information("[RESCUE] Multi-source job not allowed: {Reason}", LoggingSanitizer.SanitizeExternalIdentifier(jobReason));
                return RescueActivationResult.Skipped(RescueActivationOutcome.MultiSourceDenied);
            }

            // Step 3: Determine missing byte ranges
            var missingRanges = ComputeMissingRanges(totalBytes, bytesTransferred);

            log.Information("[RESCUE] Computed {Count} missing ranges totaling {Bytes} bytes", missingRanges.Count, missingRanges.Sum(r => r.Length));

            // Step 4: Create rescue job
            var rescueJob = new RescueJob
            {
                RescueJobId = Guid.NewGuid().ToString(),
                OriginalTransferId = transferId,
                RecordingId = recordingId,
                Filename = filename,
                MissingRanges = missingRanges,
                OverlayPeerCount = overlayPeers.Count,
                ActivatedAt = DateTimeOffset.UtcNow,
                Reason = reason,
            };

            if (multiSource == null)
            {
                return RescueActivationResult.Skipped(RescueActivationOutcome.MultiSourceUnavailable);
            }

            var request = new MultiSourceDownloadRequest
            {
                Filename = filename,
                FileSize = totalBytes,
                Sources = overlayPeers.Select(p => new VerifiedSource
                {
                    Username = p.PeerId,
                    FullPath = filename,
                    MusicBrainzRecordingId = recordingId,
                    Method = VerificationMethod.MeshOverlay,
                }).ToList(),
                TargetMusicBrainzRecordingId = recordingId,
                RequireRecordingMatch = true,
                OutputPath = GetOutputPathForTransfer(transferId),
            };

            ct.ThrowIfCancellationRequested();
            var lifetime = CancellationTokenSource.CreateLinkedTokenSource(ct);
            if (!activeRescueJobs.TryAdd(transferId, lifetime))
            {
                lifetime.Dispose();
                return RescueActivationResult.Skipped(RescueActivationOutcome.GuardrailDenied);
            }

            rescueJob.MultiSourceJobId = request.Id.ToString();
            _ = ObserveBackgroundTaskAsync(
                RunRescueAsync(),
                "[RESCUE] Multi-source download threw exception: {Message}");
            return RescueActivationResult.Activated(rescueJob);

            async Task RunRescueAsync()
            {
                try
                {
                    var result = await multiSource.DownloadAsync(request, lifetime.Token).ConfigureAwait(false);
                    if (!result.Success)
                    {
                        log.Warning("[RESCUE] Original download retained after rescue failure: {Error}",
                            LoggingSanitizer.SanitizeExternalIdentifier(result.Error));
                    }
                }
                catch (OperationCanceledException) when (lifetime.IsCancellationRequested)
                {
                    // Deactivation leaves the original download in charge.
                }
                finally
                {
                    activeRescueJobs.TryRemove(new KeyValuePair<string, CancellationTokenSource>(transferId, lifetime));
                    lifetime.Dispose();
                }
            }
        }

        /// <inheritdoc/>
        public async Task DeactivateRescueModeAsync(string transferId, CancellationToken ct = default)
        {
            if (activeRescueJobs.TryGetValue(transferId, out var lifetime))
            {
                try
                {
                    await lifetime.CancelAsync().ConfigureAwait(false);
                }
                catch (ObjectDisposedException)
                {
                    // The job finished between the lookup and the cancellation request.
                }
            }
        }

        public bool IsRescueActive(string transferId)
        {
            return !string.IsNullOrEmpty(transferId) && activeRescueJobs.ContainsKey(transferId);
        }

        private string GetOutputPathForTransfer(string transferId)
        {
            if (downloadService == null || !Guid.TryParse(transferId, out var transferGuid))
            {
                return Path.Combine(Path.GetTempPath(), "slskd", "rescue", $"rescue_{Guid.NewGuid():N}.tmp");
            }

            try
            {
                var transfer = downloadService.Find(t => t.Id == transferGuid);
                if (transfer != null)
                {
                    // Use organized temp directory structure for rescue downloads
                    // Note: In a full implementation, this would use OptionsMonitor.CurrentValue.Directories.Downloads
                    // but RescueService doesn't currently have access to options
                    var rescueDir = Path.Combine(Path.GetTempPath(), "slskd", "rescue");
                    Directory.CreateDirectory(rescueDir);
                    var safeFilename = Path.GetFileName(transfer.Filename) ?? $"rescue_{Guid.NewGuid():N}.tmp";

                    // Ensure filename is safe and unique
                    return Path.Combine(rescueDir, $"{transferId}_{safeFilename}");
                }
            }
            catch (Exception ex)
            {
                log.Warning("[RESCUE] Failed to get output path for transfer {TransferId}, using temp: {Exception}",
                    LoggingSanitizer.SanitizeExternalIdentifier(transferId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            }

            return Path.Combine(Path.GetTempPath(), "slskd", "rescue", $"rescue_{Guid.NewGuid():N}.tmp");
        }

        private async Task<string?> ResolveRecordingIdAsync(string filename, long bytesTransferred, CancellationToken ct)
        {
            // Strategy 1: Check HashDb for existing fingerprint by file hash
            if (hashDb != null)
            {
                try
                {
                    var partialFilePath = GetPartialFilePath(filename);
                    if (partialFilePath != null && File.Exists(partialFilePath))
                    {
                        // Compute file hash for lookup
                        var fileHash = await ComputeFileHashAsync(partialFilePath, ct);
                        if (!string.IsNullOrEmpty(fileHash))
                        {
                            // Lookup by hash in HashDb
                            var flacKey = slskd.HashDb.Models.HashDbEntry.GenerateFlacKey(filename, bytesTransferred);
                            var hashEntry = await hashDb.LookupHashAsync(flacKey, ct);

                            if (hashEntry != null && !string.IsNullOrEmpty(hashEntry.MusicBrainzId))
                            {
                                log.Debug("[RESCUE] Found recording ID in HashDb: {RecordingId}", LoggingSanitizer.SanitizeExternalIdentifier(hashEntry.MusicBrainzId));
                                return hashEntry.MusicBrainzId;
                            }

                            // Try lookup by size
                            var entriesBySize = await hashDb.LookupHashesBySizeAsync(bytesTransferred, ct);
                            var matchingEntry = entriesBySize.FirstOrDefault(e => e.ByteHash == fileHash);
                            if (matchingEntry != null && !string.IsNullOrEmpty(matchingEntry.MusicBrainzId))
                            {
                                log.Debug("[RESCUE] Found recording ID in HashDb by size/hash: {RecordingId}", LoggingSanitizer.SanitizeExternalIdentifier(matchingEntry.MusicBrainzId));
                                return matchingEntry.MusicBrainzId;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Debug("[RESCUE] HashDb lookup failed, continuing: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                }
            }

            // Strategy 2: Try fingerprinting partial file if enough data downloaded
            // At least 5 MB.
            if (fingerprinting != null && acoustId != null && bytesTransferred > 5 * 1024 * 1024)
            {
                try
                {
                    var partialFilePath = GetPartialFilePath(filename);
                    if (partialFilePath != null && File.Exists(partialFilePath))
                    {
                        var fingerprint = await fingerprinting.ExtractFingerprintAsync(partialFilePath, ct);
                        if (!string.IsNullOrEmpty(fingerprint))
                        {
                            // Estimate duration from bytes transferred (rough estimate: ~1MB per minute for FLAC)
                            var estimatedDurationSeconds = Math.Max(30, (int)(bytesTransferred / (1024.0 * 1024.0))); // At least 30 seconds
                            var sampleRate = 44100; // Default, could be improved by reading file metadata

                            var lookupResult = await acoustId.LookupAsync(fingerprint, sampleRate, estimatedDurationSeconds, ct);
                            if (lookupResult != null && lookupResult.Recordings != null && lookupResult.Recordings.Any())
                            {
                                var recordingId = lookupResult.Recordings[0].Id;
                                log.Debug("[RESCUE] Resolved recording ID via AcoustID fingerprint: {RecordingId}", LoggingSanitizer.SanitizeExternalIdentifier(recordingId));
                                return recordingId;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Debug("[RESCUE] Fingerprinting failed, continuing: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                }
            }

            // Strategy 3: Parse filename for MBID hint (e.g., "Song [mbid-abc123].flac")
            var mbidFromFilename = ExtractMbidFromFilename(filename);
            if (mbidFromFilename != null)
            {
                log.Debug("[RESCUE] Extracted recording ID from filename: {RecordingId}", LoggingSanitizer.SanitizeExternalIdentifier(mbidFromFilename));
                return mbidFromFilename;
            }

            log.Debug("[RESCUE] Unable to resolve recording ID via any strategy");
            return null;
        }

        private async Task<List<OverlayPeerInfo>> DiscoverOverlayPeersAsync(string recordingId, CancellationToken ct)
        {
            var peers = new List<OverlayPeerInfo>();

            if (meshDirectory != null)
            {
                try
                {
                    // Query mesh DHT for peers advertising this recording
                    var contentId = $"mbid:recording:{recordingId}";
                    log.Debug("[RESCUE] Querying mesh DHT for content ID: {ContentId}", LoggingSanitizer.SanitizeExternalIdentifier(contentId));

                    var meshPeers = await meshDirectory.FindPeersByContentAsync(contentId, ct);

                    foreach (var meshPeer in meshPeers)
                    {
                        peers.Add(new OverlayPeerInfo
                        {
                            PeerId = meshPeer.PeerId,
                            Endpoint = meshPeer.Address != null && meshPeer.Port.HasValue
                                ? $"{meshPeer.Address}:{meshPeer.Port.Value}"
                                : string.Empty,
                            AvailabilityScore = 1.0, // Default score, could be improved with peer metrics
                        });
                    }

                    log.Debug("[RESCUE] Found {Count} mesh peers for recording {RecordingId}", peers.Count, LoggingSanitizer.SanitizeExternalIdentifier(recordingId));
                }
                catch (Exception ex)
                {
                    log.Warning("[RESCUE] Mesh query failed: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                }
            }
            else
            {
                log.Debug("[RESCUE] MeshDirectory not available, skipping overlay peer discovery");
            }

            return peers;
        }

        private string? GetPartialFilePath(string filename)
        {
            if (downloadService == null)
            {
                return null;
            }

            try
            {
                // Try to find transfer by filename
                var transfer = downloadService.Find(t => t.Filename == filename && t.Direction == Soulseek.TransferDirection.Download);
                if (transfer != null)
                {
                    // Construct partial file path (typically in downloads directory)
                    var downloadDir = Path.Combine(Path.GetTempPath(), "slskd", "downloads");
                    var partialPath = Path.Combine(downloadDir, $"{transfer.Id}.partial");

                    if (File.Exists(partialPath))
                    {
                        return partialPath;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Debug("[RESCUE] Failed to get partial file path for {Filename}: {Exception}",
                    LoggingSanitizer.SanitizeFilePath(filename), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            }

            return null;
        }

        private async Task<string?> ComputeFileHashAsync(string filePath, CancellationToken ct)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return null;
                }

                using var sha256 = SHA256.Create();
                using var stream = File.OpenRead(filePath);
                var hashBytes = await sha256.ComputeHashAsync(stream, ct);
                return Convert.ToHexString(hashBytes).ToLowerInvariant();
            }
            catch (Exception ex)
            {
                log.Debug("[RESCUE] Failed to compute file hash for {Path}: {Exception}",
                    LoggingSanitizer.SanitizeFilePath(filePath), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                return null;
            }
        }

        private List<ByteRange> ComputeMissingRanges(long totalBytes, long bytesTransferred)
        {
            var missingRanges = new List<ByteRange>();

            // For now, assume missing bytes are at the end (simple case)
            // In full implementation, would need to track which chunks are complete
            if (bytesTransferred < totalBytes)
            {
                missingRanges.Add(new ByteRange
                {
                    Offset = bytesTransferred,
                    Length = totalBytes - bytesTransferred,
                });
            }

            return missingRanges;
        }

        private string? ExtractMbidFromFilename(string filename)
        {
            // Simple regex to extract MBID from filename like "[mbid-UUID]"
            var match = System.Text.RegularExpressions.Regex.Match(
                filename,
                @"\[mbid-([a-f0-9\-]{36})\]",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            if (match.Success)
            {
                return match.Groups[1].Value;
            }

            return null;
        }

        private async Task ObserveBackgroundTaskAsync(Task task, string messageTemplate)
        {
            try
            {
                await task.ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                log.Error(messageTemplate, LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            }
        }
    }

    /// <summary>
    ///     Represents a rescue job for an underperforming transfer.
    /// </summary>
    public class RescueJob
    {
        /// <summary>
        ///     Gets or sets the rescue job ID.
        /// </summary>
        public string RescueJobId { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the original transfer ID.
        /// </summary>
        public string OriginalTransferId { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the MusicBrainz Recording ID.
        /// </summary>
        public string RecordingId { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the filename.
        /// </summary>
        public string Filename { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the missing byte ranges.
        /// </summary>
        public List<ByteRange> MissingRanges { get; set; } = new();

        /// <summary>
        ///     Gets or sets the number of overlay peers available.
        /// </summary>
        public int OverlayPeerCount { get; set; }

        /// <summary>
        ///     Gets or sets the activation timestamp.
        /// </summary>
        public DateTimeOffset ActivatedAt { get; set; }

        /// <summary>
        ///     Gets or sets the underperformance reason.
        /// </summary>
        public UnderperformanceReason Reason { get; set; }

        /// <summary>
        ///     Gets or sets the multi-source job ID (if created).
        /// </summary>
        public string MultiSourceJobId { get; set; } = string.Empty;
    }

    /// <summary>
    ///     Represents a byte range in a file.
    /// </summary>
    public class ByteRange
    {
        /// <summary>
        ///     Gets or sets the offset in bytes.
        /// </summary>
        public long Offset { get; set; }

        /// <summary>
        ///     Gets or sets the length in bytes.
        /// </summary>
        public long Length { get; set; }
    }

    /// <summary>
    ///     Information about an overlay peer.
    /// </summary>
    public class OverlayPeerInfo
    {
        /// <summary>
        ///     Gets or sets the peer ID.
        /// </summary>
        public string PeerId { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the peer endpoint (IP:Port or overlay address).
        /// </summary>
        public string Endpoint { get; set; } = string.Empty;

        /// <summary>
        ///     Gets or sets the availability score (0.0 - 1.0).
        /// </summary>
        public double AvailabilityScore { get; set; }
    }

    /// <summary>
    ///     Reasons for transfer underperformance.
    /// </summary>
    public enum UnderperformanceReason
    {
        /// <summary>
        ///     Transfer queued for too long.
        /// </summary>
        QueuedTooLong,

        /// <summary>
        ///     Throughput below minimum threshold.
        /// </summary>
        ThroughputTooLow,

        /// <summary>
        ///     Transfer stalled (no progress).
        /// </summary>
        Stalled,

        /// <summary>
        ///     Peer disconnected.
        /// </summary>
        PeerDisconnected,
    }
}
