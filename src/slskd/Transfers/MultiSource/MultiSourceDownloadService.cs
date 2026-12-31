// <copyright file="MultiSourceDownloadService.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Transfers.MultiSource;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Soulseek;
using slskd;
using slskd.Audio;
using slskd.Common.Security;
using slskd.HashDb;
using slskd.HashDb.Models;
using slskd.Integrations.AcoustId;
using slskd.Integrations.AutoTagging;
using slskd.Integrations.Chromaprint;
using slskd.Mesh;
using slskd.Telemetry;
using slskd.Transfers.Downloads;
using slskd.Transfers.MultiSource.Playback;
using static slskd.Telemetry.SwarmMetrics;
using FileAccess = System.IO.FileAccess;
using FileMode = System.IO.FileMode;
using FileStream = System.IO.FileStream;
using IODirectory = System.IO.Directory;
using IOPath = System.IO.Path;
using slskdOptions = slskd.Options;
using Stream = System.IO.Stream;

/// <summary>
///     Experimental multi-source download service.
/// </summary>
public class MultiSourceDownloadService : IMultiSourceDownloadService
{
    /// <summary>
    ///     Default chunk size for parallel downloads (1MB).
    /// </summary>
    public const int DefaultChunkSize = 512 * 1024;  // 512KB - balance between overhead amortization and failure recovery

    private const double DefaultMinQualityImprovement = 0.1;
    private const double DefaultLocalQualityThreshold = 0.85;
    private const string LowThroughputChunkError = "Chunk download timed out due to low throughput";

    private readonly DownloadJobTracker _jobs = new();
    private readonly ILogger<MultiSourceDownloadService> _logger;
    private readonly ISoulseekClient _client;
    private readonly IContentVerificationService _contentVerification;
    private readonly IHashDbService? _hashDb;
    private readonly IMeshSyncService? _meshSync;
    private readonly ICanonicalStatsService? canonicalStatsService;
    private readonly IFingerprintExtractionService? fingerprintExtractionService;
    private readonly IAcoustIdClient? acoustIdClient;
    private readonly IAutoTaggingService? autoTaggingService;
    private readonly IOptionsMonitor<slskdOptions>? optionsMonitor;
    private readonly IMediaCoreSwarmService? _mediaCoreSwarmService;
    private readonly IPlaybackPriorityService? _playbackPriorityService;
    private readonly Optimization.IChunkSizeOptimizer? _chunkSizeOptimizer;
    private readonly ISoulseekSafetyLimiter? _soulseekSafetyLimiter;

    private readonly NetworkActivity? activity;

    /// <summary>
    ///     Initializes a new instance of the <see cref="MultiSourceDownloadService"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="soulseekClient">The Soulseek client.</param>
    /// <param name="contentVerificationService">The content verification service.</param>
    /// <param name="hashDb">The hash database service (optional).</param>
    /// <param name="meshSync">The mesh sync service (optional).</param>
    /// <param name="fingerprintExtractionService">The fingerprint extraction service (optional).</param>
    /// <param name="acoustIdClient">The AcoustID client (optional).</param>
    /// <param name="autoTaggingService">The auto-tagging service (optional).</param>
    /// <param name="optionsMonitor">The options monitor (optional).</param>
    /// <param name="canonicalStatsService">The canonical stats service (optional).</param>
    /// <param name="mediaCoreSwarmService">The MediaCore swarm service (optional).</param>
    /// <param name="playbackPriorityService">The playback priority service (optional).</param>
    /// <param name="chunkSizeOptimizer">The chunk size optimizer (optional).</param>
    /// <param name="soulseekSafetyLimiter">The Soulseek network safety limiter (optional).</param>
    /// <param name="activity">Recent network activity for this daemon.</param>
    public MultiSourceDownloadService(
        ILogger<MultiSourceDownloadService> logger,
        ISoulseekClient soulseekClient,
        IContentVerificationService contentVerificationService,
        IHashDbService? hashDb = null,
        IMeshSyncService? meshSync = null,
        IFingerprintExtractionService? fingerprintExtractionService = null,
        IAcoustIdClient? acoustIdClient = null,
        IAutoTaggingService? autoTaggingService = null,
        IOptionsMonitor<slskdOptions>? optionsMonitor = null,
        ICanonicalStatsService? canonicalStatsService = null,
        IMediaCoreSwarmService? mediaCoreSwarmService = null,
        IPlaybackPriorityService? playbackPriorityService = null,
        Optimization.IChunkSizeOptimizer? chunkSizeOptimizer = null,
        ISoulseekSafetyLimiter? soulseekSafetyLimiter = null,
        NetworkActivity? activity = null)
    {
        this.activity = activity;
        _logger = logger;
        _client = soulseekClient;
        _contentVerification = contentVerificationService;
        _hashDb = hashDb;
        _meshSync = meshSync;
        this.fingerprintExtractionService = fingerprintExtractionService;
        this.acoustIdClient = acoustIdClient;
        this.autoTaggingService = autoTaggingService;
        this.optionsMonitor = optionsMonitor;
        this.canonicalStatsService = canonicalStatsService;
        _mediaCoreSwarmService = mediaCoreSwarmService;
        _playbackPriorityService = playbackPriorityService;
        _chunkSizeOptimizer = chunkSizeOptimizer;
        _soulseekSafetyLimiter = soulseekSafetyLimiter;
    }

    /// <inheritdoc/>
    public ConcurrentDictionary<Guid, MultiSourceDownloadStatus> ActiveDownloads => _jobs.Active;

    private async Task<ContentSafetyDisposition> InspectOutputContentAsync(
        string outputPath,
        string quarantineFilename,
        CancellationToken cancellationToken)
    {
        var options = optionsMonitor?.CurrentValue;
        if (options == null)
        {
            return ContentSafetyDisposition.Skipped;
        }

        var outputRoot = GetAllowedOutputRoot(outputPath)
            ?? throw new InvalidOperationException("Output path is outside allowed roots");
        return await ContentSafety.InspectAndApplyPolicyAsync(
            outputPath,
            outputRoot,
            options.Directories.Downloads,
            options.Security,
            cancellationToken,
            _logger,
            quarantineFilename).ConfigureAwait(false);
    }

    private static bool IsContentVariantMatch(string filename, long fileSize, ContentVariantsResult contentVariants)
    {
        var baseFilename = IOPath.GetFileName(filename);

        // Check if this file could be a variant of the known content
        foreach (var variant in contentVariants.Variants)
        {
            // Check filename similarity (simplified - could use more sophisticated matching)
            var filenameSimilarity = CalculateFilenameSimilarity(baseFilename, variant.Filename);

            // Check size compatibility (allow some variance for different encodings)
            var sizeSimilarity = fileSize > 0 && variant.Descriptor?.SizeBytes > 0
                ? 1.0 - Math.Abs(fileSize - variant.Descriptor.SizeBytes.Value) / (double)Math.Max(fileSize, variant.Descriptor.SizeBytes.Value)
                : 0.5;

            // Consider it a match if both filename and size are reasonably similar
            if (filenameSimilarity > 0.7 && sizeSimilarity > 0.8)
            {
                return true;
            }
        }

        return false;
    }

    private static double CalculateFilenameSimilarity(string filename1, string filename2)
    {
        // Simple similarity based on common substrings
        // In practice, this could use Levenshtein distance or other similarity metrics
        var commonChars = CountDistinctCommonAsciiCharacters(filename1, filename2);
        var maxLength = Math.Max(filename1.Length, filename2.Length);

        return maxLength > 0 ? commonChars / (double)maxLength : 0.0;
    }

    private static int CountDistinctCommonAsciiCharacters(string first, string second)
    {
        Span<ulong> secondCharacters = stackalloc ulong[2];
        secondCharacters.Clear();
        foreach (var character in second)
        {
            if (character > 0x7f)
            {
                return first.Intersect(second).Count();
            }

            secondCharacters[character >> 6] |= 1UL << (character & 0x3f);
        }

        var commonCharacters = 0;
        foreach (var character in first)
        {
            if (character > 0x7f)
            {
                return first.Intersect(second).Count();
            }

            ref var characters = ref secondCharacters[character >> 6];
            var characterMask = 1UL << (character & 0x3f);
            if ((characters & characterMask) != 0)
            {
                commonCharacters++;
                characters &= ~characterMask;
            }
        }

        return commonCharacters;
    }

    /// <inheritdoc/>
    public async Task<List<VerifiedSource>> SelectCanonicalSourcesAsync(
        ContentVerificationResult verificationResult,
        CancellationToken cancellationToken = default)
    {
        // FUTURE: Multi-swarm synergy - combine Soulseek sources with mesh peers.
        // Coordinate parallel downloads through MediaCore chunking when both source types have the file.
        List<VerifiedSource> selected;

        // Use MediaCore swarm intelligence if available
        if (_mediaCoreSwarmService != null)
        {
            try
            {
                // Group sources by ContentID using MediaCore
                var swarmGrouping = await _mediaCoreSwarmService.GroupSourcesByContentIdAsync(
                    verificationResult, cancellationToken);

                // Select optimal peers using swarm intelligence
                var peerSelection = await _mediaCoreSwarmService.SelectOptimalPeersAsync(
                    swarmGrouping, maxPeers: 5, cancellationToken);

                _logger.LogInformation(
                    "[MediaCore] Selected {PeerCount} optimal peers using {Strategy} strategy",
                    peerSelection.SelectedPeers.Count, peerSelection.Strategy);

                selected = peerSelection.SelectedPeers.Select(p => p.Source).ToList();
                return ApplyHardFloor(selected);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    "[MediaCore] Swarm intelligence failed, falling back to legacy selection: {Exception}",
                    LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            }
        }

        // Fallback to original logic
        var semanticSources = verificationResult.BestSemanticSources.ToList();
        var bestSources = verificationResult.BestSources.ToList();

        var recordingId = verificationResult.BestSemanticRecordingId;

        if (canonicalStatsService == null || string.IsNullOrWhiteSpace(recordingId))
        {
            selected = semanticSources.Count >= 2 ? semanticSources : bestSources;
            return ApplyHardFloor(selected);
        }

        var candidates = await canonicalStatsService.GetCanonicalVariantCandidatesAsync(recordingId, cancellationToken).ConfigureAwait(false);
        if (candidates == null || candidates.Count == 0)
        {
            selected = semanticSources.Count >= 2 ? semanticSources : bestSources;
            return ApplyHardFloor(selected);
        }

        // Prefer sources that match the canonical recording
        var canonicalSources = semanticSources
            .Where(s => string.Equals(s.MusicBrainzRecordingId, recordingId, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (canonicalSources.Count >= 2)
        {
            return ApplyHardFloor(canonicalSources);
        }

        selected = semanticSources.Count >= 2 ? semanticSources : bestSources;
        return ApplyHardFloor(selected);
    }

    /// <summary>
    ///     Hard floor for multi-source eligibility: refuse to chunk unless we have either
    ///     >=2 hash-matched sources, or all candidates are trusted mesh-overlay peers.
    ///     Returning an empty list signals to callers "do not chunk; fall back to single-source."
    /// </summary>
    private List<VerifiedSource> ApplyHardFloor(List<VerifiedSource> selected)
    {
        if (selected == null || selected.Count == 0)
        {
            Telemetry.SwarmMetrics.SwarmHardFloorFallbacksTotal.WithLabels("no_sources").Inc();
            return new List<VerifiedSource>();
        }

        var allMesh = selected.All(s => s.IsMeshOverlay());
        if (allMesh)
        {
            return selected;
        }

        var hashGroup = selected
            .Where(s => !string.IsNullOrEmpty(s.ContentHash))
            .GroupBy(s => s.ContentHash, StringComparer.OrdinalIgnoreCase)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();

        if (hashGroup != null && hashGroup.Count() >= 2)
        {
            return hashGroup.ToList();
        }

        // Mixed/untrusted set without a >=2 hash group: refuse to chunk.
        var reason = selected.Any(s => !s.IsMeshOverlay() && string.IsNullOrEmpty(s.ContentHash))
            ? "mixed_untrusted"
            : "insufficient_hash_group";
        Telemetry.SwarmMetrics.SwarmHardFloorFallbacksTotal.WithLabels(reason).Inc();
        _logger.LogInformation(
            "[SWARM] Hard-floor: declining multi-source ({Reason}); caller should fall back to single-source",
            reason);
        return new List<VerifiedSource>();
    }

    /// <inheritdoc/>
    public async Task<bool> ShouldSkipDownloadAsync(
        string recordingId,
        AudioVariant proposedVariant,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(recordingId) || _hashDb == null)
        {
            return false;
        }

        var bestLocal = await _hashDb
            .GetBestVariantByRecordingAsync(recordingId, cancellationToken)
            .ConfigureAwait(false);
        if (bestLocal == null)
        {
            return false;
        }

        var proposedScore = proposedVariant?.QualityScore ?? bestLocal.QualityScore;

        if (bestLocal.QualityScore >= DefaultLocalQualityThreshold &&
            (proposedScore - bestLocal.QualityScore) <= DefaultMinQualityImprovement)
        {
            _logger.LogInformation("[CANONICAL] Skipping download; local quality {Local:F2} vs proposed {Proposed:F2}", bestLocal.QualityScore, proposedScore);
            return true;
        }

        return false;
    }

    /// <inheritdoc/>
    public async Task<ContentVerificationResult> FindVerifiedSourcesAsync(
        string filename,
        long fileSize,
        string? excludeUsername = null,
        CancellationToken cancellationToken = default)
    {
        var exclusions = optionsMonitor?.CurrentValue?.Filters.Download.Exclude ?? Array.Empty<string>();
        var targetExclusion = DownloadFilter.GetMatchingExclusion(filename, exclusions);
        if (targetExclusion is not null)
        {
            _logger.LogInformation(
                "[SWARM] Skipping source discovery for {Filename}; blocked by global exclusion {Exclusion}",
                LoggingSanitizer.SanitizeFilePath(filename),
                LoggingSanitizer.SanitizeExternalIdentifier(targetExclusion));
            return new ContentVerificationResult
            {
                Filename = filename,
                FileSize = fileSize,
            };
        }

        // Extract just the filename for searching
        // Soulseek paths use backslashes even on Unix hosts.
        var originalFilename = IOPath.GetFileName(filename.Replace('\\', '/'));
        var searchTerm = IOPath.GetFileNameWithoutExtension(originalFilename);

        _logger.LogInformation("Searching for alternative sources: {SearchTerm}", LoggingSanitizer.SanitizeQueryText(searchTerm));

        // Use MediaCore to discover content variants if available
        ContentVariantsResult? contentVariants = null;
        if (_mediaCoreSwarmService != null)
        {
            try
            {
                contentVariants = await _mediaCoreSwarmService.DiscoverContentVariantsAsync(
                    filename, fileSize, cancellationToken);

                if (contentVariants.Variants.Any())
                {
                    _logger.LogInformation(
                        "[MediaCore] Discovered {VariantCount} content variants for {Filename}",
                        contentVariants.Variants.Count, LoggingSanitizer.SanitizeFilePath(filename));
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    "[MediaCore] Failed to discover content variants for {Filename}: {Exception}",
                    LoggingSanitizer.SanitizeFilePath(filename),
                    LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            }
        }

        // Search for the file
        var searchResults = new List<SearchResponse>();
        var searchOptions = new SearchOptions(
            filterResponses: true,
            minimumResponseFileCount: 1,
            responseLimit: 50);

        try
        {
            if (_soulseekSafetyLimiter?.TryConsumeSearch("multisource-source-discovery") == false)
            {
                _logger.LogWarning("Search skipped by Soulseek safety limiter: {SearchTerm}", LoggingSanitizer.SanitizeQueryText(searchTerm));
                return new ContentVerificationResult
                {
                    Filename = filename,
                    FileSize = fileSize,
                };
            }

            await _client.SearchAsync(
                SearchQuery.FromText(searchTerm),
                responseHandler: (response) => searchResults.Add(response),
                options: searchOptions,
                cancellationToken: cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Search failed: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
        }

        // Find exact matches (same filename, same size)
        var candidates = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var unknownSize = fileSize == 0;

        foreach (var response in searchResults)
        {
            if (excludeUsername != null && response.Username.Equals(excludeUsername, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            foreach (var file in response.Files)
            {
                if (DownloadFilter.IsExcluded(file.Filename, exclusions))
                {
                    continue;
                }

                var responseFilename = IOPath.GetFileName(file.Filename.Replace('\\', '/'));
                var sameName = responseFilename.Equals(originalFilename, StringComparison.OrdinalIgnoreCase);
                if (file.Size <= 0 || (!unknownSize && file.Size != fileSize))
                {
                    continue;
                }

                // Repairs start without a size. Never infer it from a fuzzy variant
                // or silently mix different lengths in a single verification group.
                if (unknownSize)
                {
                    if (!sameName)
                    {
                        continue;
                    }

                    if (fileSize != 0 && fileSize != file.Size)
                    {
                        _logger.LogWarning("[SWARM] Conflicting lengths for a recording without a known size");
                        return new ContentVerificationResult { Filename = filename };
                    }

                    fileSize = file.Size;
                }
                else if (!sameName && (contentVariants == null || !IsContentVariantMatch(file.Filename, file.Size, contentVariants)))
                {
                    continue;
                }

                if (sameName || !candidates.ContainsKey(response.Username))
                {
                    candidates[response.Username] = file.Filename;
                }
            }
        }

        _logger.LogInformation("Found {Count} candidate sources with exact match", candidates.Count);

        if (candidates.Count == 0)
        {
            return new ContentVerificationResult
            {
                Filename = filename,
                FileSize = fileSize,
            };
        }

        // Verify sources
        return await _contentVerification.VerifySourcesAsync(
            new ContentVerificationRequest
            {
                Filename = filename,
                FileSize = fileSize,
                CandidateSources = candidates,
            },
            cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<MultiSourceDownloadResult> DownloadAsync(
        MultiSourceDownloadRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = new MultiSourceDownloadResult
        {
            Id = request.Id,
            Filename = request.Filename,
            OutputPath = request.OutputPath,
        };
        var exclusions = optionsMonitor?.CurrentValue?.Filters.Download.Exclude ?? Array.Empty<string>();
        var filenameExclusion = DownloadFilter.GetMatchingExclusion(request.Filename, exclusions);
        if (filenameExclusion is not null)
        {
            result.BlockedByPolicy = true;
            result.Error = $"Download blocked by global exclusion '{filenameExclusion}'";
            _logger.LogInformation(
                "[SWARM] Blocked multi-source download of {Filename} by global exclusion {Exclusion}",
                LoggingSanitizer.SanitizeFilePath(request.Filename),
                LoggingSanitizer.SanitizeExternalIdentifier(filenameExclusion));
            return result;
        }

        var allowedSources = request.Sources
            .Where(source => !DownloadFilter.IsExcluded(source.FullPath, exclusions))
            .ToList();
        if (allowedSources.Count == 0 && request.Sources.Count > 0)
        {
            result.BlockedByPolicy = true;
            result.Error = "Download blocked because every source path matched a global exclusion";
            _logger.LogInformation(
                "[SWARM] Blocked multi-source download of {Filename}; all {Count} source paths matched policy",
                LoggingSanitizer.SanitizeFilePath(request.Filename),
                request.Sources.Count);
            return result;
        }

        if (allowedSources.Count != request.Sources.Count)
        {
            _logger.LogInformation(
                "[SWARM] Removed {BlockedCount} policy-blocked source(s) from multi-source download of {Filename}",
                request.Sources.Count - allowedSources.Count,
                LoggingSanitizer.SanitizeFilePath(request.Filename));
            request = new MultiSourceDownloadRequest
            {
                Id = request.Id,
                Filename = request.Filename,
                FileSize = request.FileSize,
                ExpectedHash = request.ExpectedHash,
                RequireRecordingMatch = request.RequireRecordingMatch,
                Sources = allowedSources,
                OutputPath = request.OutputPath,
                ChunkSize = request.ChunkSize,
                TargetSemanticKey = request.TargetSemanticKey,
                TargetMusicBrainzRecordingId = request.TargetMusicBrainzRecordingId,
                TargetFingerprint = request.TargetFingerprint,
                TargetDurationMs = request.TargetDurationMs,
            };
        }

        if (!IsAllowedOutputPath(request.OutputPath))
        {
            result.Success = false;
            result.Error = "Output path is outside allowed download or temporary directories";
            return result;
        }

        Activity? activity = MultiSourceActivitySource.Source.StartActivity("swarm.download");
        activity?.SetTag("swarm.download.id", request.Id);
        activity?.SetTag("swarm.download.filename", LoggingSanitizer.SanitizeFilePath(request.Filename));
        activity?.SetTag("swarm.download.size", request.FileSize);
        activity?.SetTag("swarm.download.sources", request.Sources.Count);

        var stopwatch = Stopwatch.StartNew();

        var status = new MultiSourceDownloadStatus
        {
            Id = request.Id,
            Filename = request.Filename,
            FileSize = request.FileSize,
            State = MultiSourceDownloadState.Downloading,
        };
        status.TargetMusicBrainzRecordingId = request.TargetMusicBrainzRecordingId;
        status.TargetFingerprint = request.TargetFingerprint;
        status.TargetSemanticKey = request.TargetSemanticKey;
        string? stagingOutputPath = null;
        string? outputRoot = null;
        string? tempDir = null;

        if (!_jobs.TryStart(status))
        {
            activity?.Dispose();
            result.Error = "Download job is already running";
            return result;
        }

        try
        {
            Telemetry.SwarmMetrics.SwarmDownloadsActive.Inc();
            Telemetry.SwarmMetrics.SwarmDownloadsTotal.WithLabels("started").Inc();
            cancellationToken.ThrowIfCancellationRequested();

            if (request.Sources.Count == 0)
            {
                result.Error = "No verified sources provided";
                result.Success = false;
                return result;
            }

            // Policy split: parallel chunking is only safe for trusted mesh-overlay peers.
            // Soulseek peers (or mixed sets) use sequential failover so we never produce
            // mid-stream cancellations that show as "transfer failed" on Nicotine+/SoulseekQt UIs.
            outputRoot = GetAllowedOutputRoot(request.OutputPath)
                ?? throw new InvalidOperationException("Output path is outside allowed roots");
            stagingOutputPath = ContentSafety.CreateStagingPath(request.OutputPath, outputRoot);
            var allMesh = request.Sources.All(s => s.IsMeshOverlay());
            if (!allMesh)
            {
                _logger.LogInformation(
                    "[SWARM] Soulseek/mixed source set ({Count} sources); using sequential failover instead of parallel chunking",
                    request.Sources.Count);
                return await DownloadSequentialFailoverAsync(
                    request,
                    stagingOutputPath,
                    request.OutputPath,
                    outputRoot,
                    status,
                    result,
                    stopwatch,
                    activity,
                    cancellationToken);
            }

            var meshSources = request.Sources.DistinctBy(peer => peer.Username, StringComparer.OrdinalIgnoreCase).ToList();
            // Calculate chunks - optimize chunk size if optimizer available
            var chunkSize = request.ChunkSize > 0
                ? request.ChunkSize
                : await OptimizeChunkSizeAsync(request.FileSize, meshSources.Count, cancellationToken);

            var chunks = CalculateChunksFixed(request.FileSize, chunkSize);
            status.TotalChunks = chunks.Count;
            activity?.SetTag("swarm.download.chunk_size", chunkSize);
            activity?.SetTag("swarm.download.total_chunks", chunks.Count);

            _logger.LogInformation(
                "SWARM DOWNLOAD: {Filename} ({Size} bytes) = {Chunks} chunks from {Sources} sources",
                LoggingSanitizer.SanitizeFilePath(request.Filename),
                request.FileSize,
                chunks.Count,
                meshSources.Count);

            // Create temp directory for chunks
            var chunkTempDir = IOPath.Combine(IOPath.GetTempPath(), "slskdn-multidownload", request.Id.ToString());
            tempDir = chunkTempDir;
            IODirectory.CreateDirectory(chunkTempDir);

            // SWARM MODE: Shared work queue (priority-aware if playback feedback available)
            var chunkQueue = new ConcurrentQueue<ChunkInfo>();
            var jobId = request.Id.ToString("N");

            // Create chunk info objects with priorities
            var chunkInfos = chunks.Select(chunk =>
            {
                // Calculate priority based on playback position if available
                int priority = 5; // Default: mid priority
                if (_playbackPriorityService != null)
                {
                    var zone = _playbackPriorityService.GetChunkPriority(jobId, chunk.StartOffset, chunk.EndOffset);
                    priority = zone switch
                    {
                        Playback.PriorityZone.High => 10,  // Highest priority
                        Playback.PriorityZone.Mid => 5,     // Medium priority
                        Playback.PriorityZone.Low => 1,    // Lowest priority
                        _ => 5
                    };
                }

                return new ChunkInfo
                {
                    Index = chunk.Index,
                    StartOffset = chunk.StartOffset,
                    EndOffset = chunk.EndOffset,
                    Priority = priority,
                };
            }).ToList();

            // Sort by priority (descending) so high-priority chunks are dequeued first
            // Then enqueue in priority order
            foreach (var chunkInfo in chunkInfos.OrderByDescending(c => c.Priority))
            {
                chunkQueue.Enqueue(chunkInfo);
            }

            if (_playbackPriorityService != null)
            {
                var highPriorityCount = chunkInfos.Count(c => c.Priority == 10);
                var midPriorityCount = chunkInfos.Count(c => c.Priority == 5);
                var lowPriorityCount = chunkInfos.Count(c => c.Priority == 1);
                _logger.LogDebug("[SWARM] Chunk priorities for job {JobId}: High={High}, Mid={Mid}, Low={Low}",
                LoggingSanitizer.SanitizeExternalIdentifier(jobId), highPriorityCount, midPriorityCount, lowPriorityCount);
            }

            var completedChunks = new ConcurrentDictionary<int, ChunkResult>();
            var sourceStats = new ConcurrentDictionary<string, int>(); // username -> chunks completed
            var failedUsers = new ConcurrentDictionary<string, bool>(); // username -> failed hard

            // Spawn worker for EACH source - they all grab from the shared queue.
            // Limit concurrency to avoid opening unbounded Soulseek peer connections when
            // a download has many sources (exhausts router connection tables).
            var workerTasks = new List<Task>();
            var maxSwarm = optionsMonitor?.CurrentValue.Soulseek.Safety.MaxConcurrentSwarmConnections ?? 0;
            using var swarmSemaphore = maxSwarm > 0 ? new SemaphoreSlim(maxSwarm, maxSwarm) : null;

            foreach (var source in meshSources)
            {
                var capturedSource = source;
                workerTasks.Add(Task.Run(async () =>
                {
                    if (swarmSemaphore != null)
                        await swarmSemaphore.WaitAsync(cancellationToken);
                    try
                    {
                        await RunSourceWorkerAsync(
                            capturedSource,
                            request.Filename,
                            request.FileSize,
                            chunkQueue,
                            chunks,
                            completedChunks,
                            sourceStats,
                            failedUsers,
                            chunkTempDir,
                            status,
                            request.Id,
                            cancellationToken);
                    }
                    finally
                    {
                        swarmSemaphore?.Release();
                    }
                }, cancellationToken));
            }

            // Wait for all workers (they exit when queue is empty or all chunks complete)
            await Task.WhenAll(workerTasks);
            cancellationToken.ThrowIfCancellationRequested();

            // Check results after first pass
            var failedCount = chunks.Count - completedChunks.Count;
            _logger.LogInformation("[SWARM] First pass: {Completed}/{Total} chunks", completedChunks.Count, chunks.Count);

            // If chunks remain, keep retrying until complete or truly stuck
            var retryAttempt = 0;
            var stuckCount = 0;  // Track consecutive retries with no progress
            const int maxStuckRetries = 3;  // Give up after 3 retries with ZERO progress

            // Limit concurrency for retries to avoid flooding resources
            const int MaxConcurrentRetryWorkers = 10;
            using var workerSemaphore = new SemaphoreSlim(MaxConcurrentRetryWorkers);

            while (failedCount > 0 && stuckCount < maxStuckRetries)
            {
                retryAttempt++;
                var successfulSources = sourceStats
                    .Where(s => s.Value > 0 && !failedUsers.ContainsKey(s.Key) && !status.IsPeerInTimeout(s.Key))
                    .Select(s => s.Key).ToList();

                // If we don't have enough proven sources, try other candidates (excluding failed ones)
                // This prevents stalling on a single peer
                if (successfulSources.Count < 3)
                {
                    var candidates = meshSources
                        .Where(s => !failedUsers.ContainsKey(s.Username) && !status.IsPeerInTimeout(s.Username))
                        .Select(s => s.Username)
                        .ToList();

                    if (candidates.Count > 0)
                    {
                        _logger.LogWarning("[SWARM] Only {Count} proven sources. Retrying with {Candidates} candidates (excluding failed/timed-out).",
                            successfulSources.Count, candidates.Count);
                        successfulSources = candidates;
                    }
                    else
                    {
                        // Desperation: Clear all timeouts and blacklist, retry everyone
                        _logger.LogWarning("[SWARM] All sources failed/timed-out. Clearing timeouts and retrying everyone.");
                        failedUsers.Clear();
                        status.PeerTimeouts.Clear();
                        successfulSources = meshSources.Select(s => s.Username).ToList();
                    }
                }

                if (successfulSources.Count == 0)
                {
                    _logger.LogWarning("[SWARM] No sources available to retry with");
                    break;
                }

                _logger.LogInformation("[SWARM] Retry {Attempt}: {Missing} chunks remaining, using {Sources} sources (stuck={Stuck}/{MaxStuck})",
                    retryAttempt, failedCount, successfulSources.Count, stuckCount, maxStuckRetries);

                // Re-enqueue missing chunks (with priority recalculation)
                var retryJobId = request.Id.ToString("N");
                var retryChunks = chunks
                    .Where(chunk => !completedChunks.ContainsKey(chunk.Index))
                    .Select(chunk =>
                    {
                        // Recalculate priority for retry chunks if playback feedback available
                        int priority = 5; // Default: mid priority
                        if (_playbackPriorityService != null)
                        {
                            var zone = _playbackPriorityService.GetChunkPriority(retryJobId, chunk.StartOffset, chunk.EndOffset);
                            priority = zone switch
                            {
                                Playback.PriorityZone.High => 10,
                                Playback.PriorityZone.Mid => 5,
                                Playback.PriorityZone.Low => 1,
                                _ => 5
                            };
                        }

                        return new ChunkInfo
                        {
                            Index = chunk.Index,
                            StartOffset = chunk.StartOffset,
                            EndOffset = chunk.EndOffset,
                            Priority = priority,
                        };
                    })
                    .OrderByDescending(c => c.Priority)
                    .ToList();

                foreach (var chunk in retryChunks)
                {
                    chunkQueue.Enqueue(chunk);
                }

                // Spawn workers only for selected sources
                var retryTasks = new List<Task>();
                foreach (var username in successfulSources)
                {
                    var source = meshSources.FirstOrDefault(s => s.Username == username);
                    if (source != null)
                    {
                        retryTasks.Add(Task.Run(async () =>
                        {
                            await workerSemaphore.WaitAsync(cancellationToken);
                            try
                            {
                                await RunSourceWorkerAsync(
                                    source,
                                    request.Filename,
                                    request.FileSize,
                                    chunkQueue,
                                    chunks,
                                    completedChunks,
                                    sourceStats,
                                    failedUsers,
                                    chunkTempDir,
                                    status,
                                    request.Id,
                                    cancellationToken);
                            }
                            finally
                            {
                                workerSemaphore.Release();
                            }
                        }, cancellationToken));
                    }
                }

                await Task.WhenAll(retryTasks);
                cancellationToken.ThrowIfCancellationRequested();
                var newFailedCount = chunks.Count - completedChunks.Count;

                // Track progress - if no chunks completed this round, we're stuck
                if (newFailedCount >= failedCount)
                {
                    stuckCount++;
                    _logger.LogWarning("[SWARM] Retry {Attempt} made NO progress ({Stuck}/{MaxStuck} stuck rounds)",
                        retryAttempt, stuckCount, maxStuckRetries);
                }
                else
                {
                    stuckCount = 0;  // Reset - we made progress!
                    _logger.LogInformation("[SWARM] After retry {Attempt}: {Completed}/{Total} chunks (+{Progress})",
                        retryAttempt, completedChunks.Count, chunks.Count, failedCount - newFailedCount);
                }

                failedCount = newFailedCount;
            }

            result.Chunks = completedChunks.Values.ToList();
            result.SourcesUsed = sourceStats.Count(s => s.Value > 0);

            if (failedCount > 0)
            {
                result.Error = $"{failedCount} chunks failed after {retryAttempt} retries ({stuckCount} stuck rounds)";
                result.Success = false;
                status.State = MultiSourceDownloadState.Failed;

                _logger.LogError("[SWARM] FAILED: {Failed}/{Total} chunks missing after all retries", failedCount, chunks.Count);
                return result;
            }

            // Log source distribution
            _logger.LogInformation("[SWARM] SUCCESS! Chunk distribution:");
            foreach (var stat in sourceStats.OrderByDescending(s => s.Value))
            {
                _logger.LogInformation("  {Username}: {Count} chunks", LoggingSanitizer.SanitizeExternalIdentifier(stat.Key), stat.Value);
            }

            // Assemble chunks
            status.State = MultiSourceDownloadState.Assembling;
            _logger.LogInformation("Assembling {Count} chunks into final file", chunks.Count);

            await AssembleChunksAsync(chunkTempDir, chunks.Count, stagingOutputPath, cancellationToken);

            // Verify final file
            status.State = MultiSourceDownloadState.VerifyingFinal;
            var finalHash = await ComputeFileHashAsync(stagingOutputPath, cancellationToken);
            result.FinalHash = finalHash;

            var contentSafetyDisposition = await InspectOutputContentAsync(
                stagingOutputPath,
                IOPath.GetFileName(request.OutputPath),
                cancellationToken);
            if (contentSafetyDisposition.Rejected)
            {
                result.Error = $"Content safety rejected final output: {contentSafetyDisposition.Verification?.Message ?? "configured safety check failed"}";
                result.Success = false;
                status.State = MultiSourceDownloadState.Failed;
                return result;
            }

            if (request.ExpectedHash != null && !finalHash.Equals(request.ExpectedHash, StringComparison.OrdinalIgnoreCase))
            {
                _logger.LogWarning(
                    "Final hash mismatch! Expected: {Expected}, Got: {Actual}",
                    LoggingSanitizer.SanitizeHash(request.ExpectedHash),
                    LoggingSanitizer.SanitizeHash(finalHash));
                result.Error = "Final hash verification failed";
                result.Success = false;
                status.State = MultiSourceDownloadState.Failed;
                return result;
            }

            var verification = string.IsNullOrWhiteSpace(request.TargetFingerprint)
                && string.IsNullOrWhiteSpace(request.TargetSemanticKey)
                && string.IsNullOrWhiteSpace(request.TargetMusicBrainzRecordingId)
                ? new FingerprintVerificationResult(null, false, null)
                : await VerifyFinalFileAsync(
                    stagingOutputPath,
                    request.TargetFingerprint,
                    request.TargetSemanticKey,
                    request.TargetMusicBrainzRecordingId,
                    request.FileSize,
                    status,
                    cancellationToken);
            result.Fingerprint = verification.Fingerprint ?? string.Empty;
            result.FingerprintVerified = verification.Verified;
            result.ResolvedRecordingId = verification.ResolvedRecordingId;
            status.Fingerprint = verification.Fingerprint ?? string.Empty;
            status.FingerprintVerified = verification.Verified;
            status.ResolvedRecordingId = verification.ResolvedRecordingId;
            if (request.RequireRecordingMatch && (string.IsNullOrWhiteSpace(verification.ResolvedRecordingId) ||
                !string.Equals(request.TargetMusicBrainzRecordingId, verification.ResolvedRecordingId, StringComparison.OrdinalIgnoreCase)))
            {
                result.Error = "Rescue recording verification failed";
                result.Success = false;
                status.State = MultiSourceDownloadState.Failed;
                return result;
            }

            cancellationToken.ThrowIfCancellationRequested();
            ContentSafety.PublishStagedFile(stagingOutputPath, request.OutputPath, outputRoot, overwrite: true);

            stopwatch.Stop();
            result.TotalTimeMs = stopwatch.ElapsedMilliseconds;
            result.BytesDownloaded = request.FileSize;
            status.CompletionMethod = result.CompletionMethod = "parallel_chunks";
            result.Success = true;
            status.State = MultiSourceDownloadState.Completed;

            activity?.SetTag("swarm.download.success", true);
            activity?.SetTag("swarm.download.duration_ms", result.TotalTimeMs);
            activity?.SetTag("swarm.download.sources_used", result.SourcesUsed);
            activity?.SetTag("swarm.download.speed_mbps", (request.FileSize / 1024.0 / 1024.0) / (result.TotalTimeMs / 1000.0));

            // Update Prometheus metrics
            var durationSeconds = result.TotalTimeMs / 1000.0;
            var speedBytesPerSecond = durationSeconds > 0 ? request.FileSize / durationSeconds : 0;
            SwarmDownloadDurationSeconds.Observe(durationSeconds);
            SwarmDownloadSpeedBytesPerSecond.Observe(speedBytesPerSecond);
            SwarmDownloadSourcesUsed.Observe(result.SourcesUsed);
            SwarmBytesDownloadedTotal.Inc(request.FileSize);
            SwarmDownloadsTotal.WithLabels("success").Inc();
            _logger.LogInformation(
                "SWARM SUCCESS: {Filename} in {Time}ms ({Speed:F2} MB/s) from {Sources} sources",
                LoggingSanitizer.SanitizeFilePath(request.Filename),
                result.TotalTimeMs,
                (request.FileSize / 1024.0 / 1024.0) / (result.TotalTimeMs / 1000.0),
                result.SourcesUsed);

            // Phase 5 Integration: Store hash after successful download
            await PublishDownloadedHashAsync(request.Filename, request.FileSize, finalHash, cancellationToken);

            return result;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            activity?.SetTag("swarm.download.cancelled", true);
            throw;
        }
        catch (Exception ex)
        {
            activity?.SetTag("swarm.download.success", false);
            activity?.SetTag("swarm.download.error", LoggingSanitizer.SanitizeExternalIdentifier(ex.Message));
            activity?.SetStatus(ActivityStatusCode.Error, LoggingSanitizer.SanitizeExternalIdentifier(ex.Message));
            _logger.LogError("SWARM DOWNLOAD FAILED: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            result.CompletionMethod = null;
            result.Error = "Multi-source download failed";
            result.Success = false;
            status.State = MultiSourceDownloadState.Failed;
            return result;
        }
        finally
        {
            if (tempDir != null)
            {
                try
                {
                    if (IODirectory.Exists(tempDir))
                    {
                        IODirectory.Delete(tempDir, recursive: true);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        "Failed to remove temporary chunks for multi-source download {DownloadId}: {Exception}",
                        request.Id,
                        LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                }
            }

            try
            {
                if (stagingOutputPath != null && outputRoot != null)
                {
                    ContentSafety.DeleteStagedFile(stagingOutputPath, outputRoot);
                }
            }
            finally
            {
                Telemetry.SwarmMetrics.SwarmDownloadsActive.Dec();
                activity?.Dispose();

                _jobs.Finish(status, result);
            }
        }
    }

    /// <summary>
    ///     Sequential failover for Soulseek (or mixed) source sets. One peer streams the file
    ///     from the current resume offset to EOF; on stall/error we close the stream cleanly
    ///     and switch to the next peer at the byte position we have. This produces at most one
    ///     mid-stream cancellation per failover (vs. one per chunk per peer for parallel chunking),
    ///     which is what the receiving Soulseek client sees as a "transfer failed" entry.
    /// </summary>
    private async Task<MultiSourceDownloadResult> DownloadSequentialFailoverAsync(
        MultiSourceDownloadRequest request,
        string stagingOutputPath,
        string finalOutputPath,
        string outputRoot,
        MultiSourceDownloadStatus status,
        MultiSourceDownloadResult result,
        Stopwatch stopwatch,
        Activity? activity,
        CancellationToken cancellationToken)
    {
        const int absoluteMinSpeedBps = 5 * 1024;
        const int slowDurationMs = 12000;
        const int peerTimeoutSeconds = 30;

        var outputDir = IOPath.GetDirectoryName(stagingOutputPath);
        if (!string.IsNullOrEmpty(outputDir))
        {
            IODirectory.CreateDirectory(outputDir);
        }

        var triedSources = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var soulseekSources = request.Sources
            .Where(s => s.IsSoulseekPeer())
            .ToList();
        var sourcesUsed = 0;
        long bytesReceived = 0;

        if (soulseekSources.Count == 0)
        {
            result.Error = "Sequential failover requires at least one Soulseek source";
            result.Success = false;
            status.State = MultiSourceDownloadState.Failed;
            activity?.SetTag("swarm.download.success", false);
            return result;
        }

        // FileStream stays open across failover attempts; each peer resumes at bytesReceived.
        await using var fileStream = SecureFileWriter.Open(stagingOutputPath, outputRoot);

        while (bytesReceived < request.FileSize && !cancellationToken.IsCancellationRequested)
        {
            // Pick the next untried source, preferring sources we haven't visited yet.
            var source = soulseekSources.FirstOrDefault(s => !triedSources.Contains(s.Username));
            if (source == null)
            {
                _logger.LogWarning("[FAILOVER] All sources tried; {Got}/{Total} bytes received",
                    bytesReceived, request.FileSize);
                break;
            }

            triedSources.Add(source.Username);
            sourcesUsed++;

            _logger.LogInformation(
                "[FAILOVER] Attempting {Username} from offset {Offset} ({Remaining} bytes remaining)",
                LoggingSanitizer.SanitizeExternalIdentifier(source.Username),
                bytesReceived,
                request.FileSize - bytesReceived);

            using var attemptCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            var attemptStartBytes = bytesReceived;
            DateTime? slowSince = null;
            long lastBytesObservedForSpeed = bytesReceived;
            string? attemptError = null;
            var stalledForFailover = false;

            // Speed monitor: detect stall and trigger clean failover.
            var speedMonitorTask = Task.Run(async () =>
            {
                while (!attemptCts.Token.IsCancellationRequested)
                {
                    await Task.Delay(2000 + Random.Shared.Next(1000), attemptCts.Token).ConfigureAwait(false);

                    var current = Interlocked.Read(ref bytesReceived);
                    var deltaBps = (current - lastBytesObservedForSpeed) / 2;
                    lastBytesObservedForSpeed = current;

                    if (deltaBps < absoluteMinSpeedBps && current > attemptStartBytes)
                    {
                        slowSince ??= DateTime.UtcNow;
                        if ((DateTime.UtcNow - slowSince.Value).TotalMilliseconds >= slowDurationMs)
                        {
                            _logger.LogWarning(
                                "[FAILOVER] {Username} stalled at {Bps} bytes/s; switching peer (clean cancel)",
                                LoggingSanitizer.SanitizeExternalIdentifier(source.Username),
                                deltaBps);
                            stalledForFailover = true;
                            attemptError = "Stalled";
                            status.SetPeerTimeout(source.Username, TimeSpan.FromSeconds(peerTimeoutSeconds));
                            Telemetry.SwarmMetrics.SwarmSequentialFailoverTotal.WithLabels("stalled").Inc();
                            attemptCts.Cancel();
                            return;
                        }
                    }
                    else
                    {
                        slowSince = null;
                    }
                }
            }, attemptCts.Token);

            try
            {
                fileStream.Seek(bytesReceived, SeekOrigin.Begin);
                using var counter = new ProgressCountingStream(fileStream, written =>
                {
                    status.BytesDownloaded = Interlocked.Add(ref bytesReceived, written);
                    if (written > 0)
                    {
                        this.activity?.Observe(NetworkService.Swarm);
                    }
                });

                try
                {
                    await _client.DownloadAsync(
                        username: source.Username,
                        remoteFilename: source.FullPath,
                        outputStreamFactory: () => Task.FromResult<Stream>(counter),
                        size: request.FileSize,
                        startOffset: bytesReceived,
                        cancellationToken: attemptCts.Token,
                        options: new TransferOptions(
                            maximumLingerTime: 1500,
                            disposeOutputStreamOnCompletion: false));
                }
                catch (OperationCanceledException) when (stalledForFailover)
                {
                    // Stall-cancel produces exactly one mid-stream cancellation visible to the peer.
                    Telemetry.SwarmMetrics.SwarmMidStreamCancellationsTotal.WithLabels("soulseek", "failover_stall").Inc();
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    attemptError = ex.Message;
                    Telemetry.SwarmMetrics.SwarmSequentialFailoverTotal.WithLabels("errored").Inc();
                    _logger.LogWarning(
                        "[FAILOVER] {Username} errored: {Exception}",
                        LoggingSanitizer.SanitizeExternalIdentifier(source.Username),
                        LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                }
            }
            finally
            {
                try
                {
                    attemptCts.Cancel();
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        "Failed to stop sequential speed monitor for {Username}: {Exception}",
                        LoggingSanitizer.SanitizeExternalIdentifier(source.Username),
                        LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                }

                try
                {
                    await speedMonitorTask.ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (attemptCts.IsCancellationRequested)
                {
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        "Sequential speed monitor failed for {Username}: {Exception}",
                        LoggingSanitizer.SanitizeExternalIdentifier(source.Username),
                        LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                }
            }

            status.BytesDownloaded = bytesReceived;

            if (bytesReceived >= request.FileSize)
            {
                break;
            }

            if (attemptError != null)
            {
                _logger.LogInformation(
                    "[FAILOVER] {Username} produced {Bytes} bytes before failure ({Reason}); will try next source",
                    LoggingSanitizer.SanitizeExternalIdentifier(source.Username),
                    bytesReceived - attemptStartBytes,
                    LoggingSanitizer.SanitizeExternalIdentifier(attemptError));
            }
            else if (bytesReceived == attemptStartBytes)
            {
                // Peer accepted the request but produced no data (queued / no slot). Move on.
                Telemetry.SwarmMetrics.SwarmSequentialFailoverTotal.WithLabels("queue_too_deep").Inc();
                _logger.LogInformation("[FAILOVER] {Username} produced no bytes; trying next source", LoggingSanitizer.SanitizeExternalIdentifier(source.Username));
            }
        }

        await fileStream.FlushAsync(cancellationToken).ConfigureAwait(false);
        await fileStream.DisposeAsync().ConfigureAwait(false);

        result.SourcesUsed = sourcesUsed;
        result.BytesDownloaded = bytesReceived;
        stopwatch.Stop();
        result.TotalTimeMs = stopwatch.ElapsedMilliseconds;

        if (bytesReceived < request.FileSize)
        {
            result.Error = $"Sequential failover exhausted; received {bytesReceived}/{request.FileSize} bytes from {sourcesUsed} sources";
            result.Success = false;
            status.State = MultiSourceDownloadState.Failed;
            activity?.SetTag("swarm.download.success", false);
            return result;
        }

        // Final hash + fingerprint verification (same as parallel path).
        status.State = MultiSourceDownloadState.VerifyingFinal;
        var finalHash = await ComputeFileHashAsync(stagingOutputPath, cancellationToken).ConfigureAwait(false);
        result.FinalHash = finalHash;

        var contentSafetyDisposition = await InspectOutputContentAsync(
            stagingOutputPath,
            IOPath.GetFileName(finalOutputPath),
            cancellationToken).ConfigureAwait(false);
        if (contentSafetyDisposition.Rejected)
        {
            result.Error = $"Content safety rejected final output: {contentSafetyDisposition.Verification?.Message ?? "configured safety check failed"}";
            result.Success = false;
            status.State = MultiSourceDownloadState.Failed;
            return result;
        }

        if (!string.IsNullOrEmpty(request.ExpectedHash) &&
            !finalHash.Equals(request.ExpectedHash, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning(
                "[FAILOVER] Final hash mismatch! Expected: {Expected}, Got: {Actual}",
                LoggingSanitizer.SanitizeHash(request.ExpectedHash),
                LoggingSanitizer.SanitizeHash(finalHash));
            result.Error = "Final hash verification failed";
            result.Success = false;
            status.State = MultiSourceDownloadState.Failed;
            return result;
        }

        var verification = string.IsNullOrWhiteSpace(request.TargetFingerprint)
            && string.IsNullOrWhiteSpace(request.TargetSemanticKey)
            && string.IsNullOrWhiteSpace(request.TargetMusicBrainzRecordingId)
            ? new FingerprintVerificationResult(null, false, null)
            : await VerifyFinalFileAsync(
                stagingOutputPath,
                request.TargetFingerprint,
                request.TargetSemanticKey,
                request.TargetMusicBrainzRecordingId,
                request.FileSize,
                status,
                cancellationToken).ConfigureAwait(false);
        result.Fingerprint = verification.Fingerprint ?? string.Empty;
        result.FingerprintVerified = verification.Verified;
        result.ResolvedRecordingId = verification.ResolvedRecordingId;
        status.Fingerprint = verification.Fingerprint ?? string.Empty;
        status.FingerprintVerified = verification.Verified;
        status.ResolvedRecordingId = verification.ResolvedRecordingId;
        if (request.RequireRecordingMatch && (string.IsNullOrWhiteSpace(verification.ResolvedRecordingId) ||
            !string.Equals(request.TargetMusicBrainzRecordingId, verification.ResolvedRecordingId, StringComparison.OrdinalIgnoreCase)))
        {
            result.Error = "Rescue recording verification failed";
            result.Success = false;
            status.State = MultiSourceDownloadState.Failed;
            return result;
        }

        cancellationToken.ThrowIfCancellationRequested();
        ContentSafety.PublishStagedFile(stagingOutputPath, finalOutputPath, outputRoot, overwrite: true);

        status.CompletionMethod = result.CompletionMethod = sourcesUsed > 1 ? "sequential_failover" : "single_source";
        result.Success = true;
        status.State = MultiSourceDownloadState.Completed;
        activity?.SetTag("swarm.download.success", true);
        activity?.SetTag("swarm.download.policy", "sequential_failover");
        Telemetry.SwarmMetrics.SwarmDownloadsTotal.WithLabels("success").Inc();

        return result;
    }

    /// <summary>
    ///     Pass-through write stream that reports bytes written to a callback; used so the
    ///     sequential-failover loop can update <see cref="MultiSourceDownloadStatus.BytesDownloaded"/>
    ///     in real time without having to poll the underlying FileStream position.
    /// </summary>
    private sealed class ProgressCountingStream : Stream
    {
        private readonly Stream _inner;
        private readonly Action<long> _onBytesWritten;

        public ProgressCountingStream(Stream inner, Action<long> onBytesWritten)
        {
            _inner = inner;
            _onBytesWritten = onBytesWritten;
        }

        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => _inner.Length;
        public override long Position { get => _inner.Position; set => _inner.Position = value; }

        public override void Flush() => _inner.Flush();
        public override Task FlushAsync(CancellationToken cancellationToken) => _inner.FlushAsync(cancellationToken);
        public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count)
        {
            _inner.Write(buffer, offset, count);
            if (count > 0) _onBytesWritten(count);
        }

        public override async Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            await _inner.WriteAsync(buffer, offset, count, cancellationToken).ConfigureAwait(false);
            if (count > 0) _onBytesWritten(count);
        }
    }

    private async Task RunSourceWorkerAsync(
        VerifiedSource source,
        string filename,
        long fileSize,
        ConcurrentQueue<ChunkInfo> chunkQueue,
        List<(int Index, long StartOffset, long EndOffset)> allChunks,
        ConcurrentDictionary<int, ChunkResult> completedChunks,
        ConcurrentDictionary<string, int> sourceStats,
        ConcurrentDictionary<string, bool> failedUsers,
        string tempDir,
        MultiSourceDownloadStatus status,
        Guid downloadId,
        CancellationToken cancellationToken)
    {
        var username = source.Username;
        var sourcePath = source.FullPath;
        sourceStats.TryAdd(username, 0);
        var consecutiveFailures = 0;
        const int maxConsecutiveFailures = 3;

        status.IncrementActiveWorkers();
        _logger.LogInformation("[SWARM] Worker started: {Username}", LoggingSanitizer.SanitizeExternalIdentifier(username));

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                // Check if all chunks done
                if (completedChunks.Count >= status.TotalChunks)
                {
                    break;
                }

                // Check if this peer is in timeout (was too slow recently)
                if (status.IsPeerInTimeout(username))
                {
                    _logger.LogDebug("[SWARM] {Username} is in timeout, waiting...", LoggingSanitizer.SanitizeExternalIdentifier(username));
                    await Task.Delay(5000, cancellationToken); // Check again in 5s
                    continue;
                }

                // Try to grab a chunk from the queue
                if (!chunkQueue.TryDequeue(out var chunk))
                {
                    // Queue empty - check if we're done or should wait
                    if (completedChunks.Count >= status.TotalChunks)
                    {
                        break; // All done!
                    }

                    // Find any incomplete chunk (speculative execution / work stealing)
                    // This allows fast workers to re-attempt chunks that slow workers are struggling with
                    var incompleteChunkData = allChunks
                        .Where(c => !completedChunks.ContainsKey(c.Index))
                        .FirstOrDefault();

                    if (incompleteChunkData.Index >= 0 || incompleteChunkData.EndOffset > 0)
                    {
                        // Recalculate priority for stolen chunk if playback feedback available
                        int priority = 5; // Default: mid priority
                        if (_playbackPriorityService != null)
                        {
                            var stealJobId = downloadId.ToString("N");
                            var zone = _playbackPriorityService.GetChunkPriority(stealJobId, incompleteChunkData.StartOffset, incompleteChunkData.EndOffset);
                            priority = zone switch
                            {
                                Playback.PriorityZone.High => 10,
                                Playback.PriorityZone.Mid => 5,
                                Playback.PriorityZone.Low => 1,
                                _ => 5
                            };
                        }

                        chunk = new ChunkInfo
                        {
                            Index = incompleteChunkData.Index,
                            StartOffset = incompleteChunkData.StartOffset,
                            EndOffset = incompleteChunkData.EndOffset,
                            Priority = priority,
                        };
                        _logger.LogDebug("[SWARM] {Username} stealing chunk {Index} (speculative, priority {Priority})", LoggingSanitizer.SanitizeExternalIdentifier(username), chunk.Index, chunk.Priority);
                    }
                    else
                    {
                        // Wait a bit and check again
                        await Task.Delay(100, cancellationToken);
                        continue;
                    }
                }

                // Skip if already completed by another worker
                if (completedChunks.ContainsKey(chunk.Index))
                {
                    continue;
                }

                // Use unique temp file per worker to avoid race conditions
                // Then atomically move to final path only if we're first to complete
                var usernameHash = Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(username))).Substring(0, 16);
                var workerTempPath = IOPath.Combine(tempDir, $"chunk_{chunk.Index:D4}_{usernameHash}.tmp");
                var chunkPath = IOPath.Combine(tempDir, $"chunk_{chunk.Index:D4}.bin");

                try
                {
                    // AGGRESSIVE timeout - 10s max per chunk to prevent stragglers
                    // Fast peers do 256KB chunks in 1-5 seconds; 10s is plenty
                    ChunkResult result;
#pragma warning disable CA2000 // The timeout source is disposed by the using scope immediately after the chunk request completes.
                    using (var chunkCts = CreateChunkTimeoutSource(cancellationToken))
#pragma warning restore CA2000
                    {
                        chunkCts.CancelAfter(10000); // 10s max per chunk

                        result = await DownloadChunkAsync(
                            username,
                            sourcePath,
                            fileSize,
                            chunk.StartOffset,
                            chunk.EndOffset,
                            workerTempPath,  // Write to worker-specific temp file
                            status,
                            chunkCts.Token,
                            cancellationToken);
                    }

                    result.MusicBrainzRecordingId = source.MusicBrainzRecordingId ?? status.TargetMusicBrainzRecordingId;
                    result.Fingerprint = source.AudioFingerprint ?? status.TargetFingerprint;

                    if (result.Success)
                    {
                        // Atomic: Only move to final path if we're first to complete this chunk
                        // TryAdd returns false if another worker already completed it
                        if (completedChunks.TryAdd(chunk.Index, result))
                        {
                            try
                            {
                                System.IO.File.Move(workerTempPath, chunkPath, overwrite: true);
                            }
                            catch
                            {
                                completedChunks.TryRemove(chunk.Index, out _);
                                throw;
                            }

                            // Speculative workers may download the same range. Count the winner once.
                            status.AddBytesDownloaded(result.BytesDownloaded);
                            this.activity?.Observe(NetworkService.Swarm);
                            status.IncrementCompletedChunks();
                            using var chunkActivity = MultiSourceActivitySource.Source.StartActivity("swarm.chunk.completed");
                            chunkActivity?.SetTag("swarm.chunk.index", chunk.Index);
                            chunkActivity?.SetTag("swarm.chunk.username", username);
                            chunkActivity?.SetTag("swarm.chunk.speed_kbps", result.SpeedBps / 1024.0);

                            // Update Prometheus metrics
                            SwarmChunksCompletedTotal.WithLabels("success").Inc();
                            SwarmChunkDurationMilliseconds.Observe(result.TimeMs);
                            SwarmChunkSpeedBytesPerSecond.Observe(result.SpeedBps);
                        }
                        else
                        {
                            // Another worker won - delete our temp file
                            if (System.IO.File.Exists(workerTempPath))
                            {
                                System.IO.File.Delete(workerTempPath);
                            }

                            _logger.LogDebug("[SWARM] {Username} completed chunk {Index} but another worker won the race", LoggingSanitizer.SanitizeExternalIdentifier(username), chunk.Index);
                            continue;
                        }

                        sourceStats.AddOrUpdate(username, 1, (_, count) => count + 1);
                        consecutiveFailures = 0; // Reset on success

                        _logger.LogInformation(
                            "[SWARM] ✓ {Username} chunk {Index} @ {Speed:F0} KB/s [{Completed}/{Total}]",
                            LoggingSanitizer.SanitizeExternalIdentifier(username),
                            chunk.Index,
                            result.SpeedBps / 1024.0,
                            completedChunks.Count,
                            status.TotalChunks);
                    }
                    else
                    {
                        // Update Prometheus metrics for failed chunks
                        var statusLabel = "failed";
                        if (result.Error?.Contains("timeout") == true || result.Error?.Contains("timed out") == true)
                        {
                            statusLabel = "timeout";
                        }
                        else if (result.Error?.Contains("corrupted") == true || result.Error?.Contains("hash") == true)
                        {
                            statusLabel = "corrupted";
                        }

                        SwarmChunksCompletedTotal.WithLabels(statusLabel).Inc();

                        // Check for rejection (peer doesn't support partial downloads)
                        var isRejection = result.Error?.Contains("reported as failed") == true ||
                                          result.Error?.Contains("rejected") == true;

                        // Immediately blacklist peers who reject - they won't support ANY chunks
                        if (isRejection)
                        {
                            _logger.LogWarning("[SWARM] {Username} rejected partial download - blacklisting", LoggingSanitizer.SanitizeExternalIdentifier(username));
                            failedUsers.TryAdd(username, true);
                            chunkQueue.Enqueue(chunk);
                            break; // Exit this worker immediately
                        }

                        // Don't count "Too slow" as a hard failure that kills the worker
                        var isSpeedFailure = string.Equals(result.Error, LowThroughputChunkError, StringComparison.Ordinal);
                        if (!isSpeedFailure)
                        {
                            consecutiveFailures++;
                        }

                        _logger.LogWarning("[SWARM] ✗ {Username} chunk {Index}: {Error} (fail {Fails}/{Max})",
                            LoggingSanitizer.SanitizeExternalIdentifier(username), chunk.Index,
                            LoggingSanitizer.SanitizeExternalIdentifier(result.Error), consecutiveFailures, maxConsecutiveFailures);

                        // Put chunk back for another worker
                        chunkQueue.Enqueue(chunk);

                        // Only exit if too many consecutive HARD failures
                        if (consecutiveFailures >= maxConsecutiveFailures)
                        {
                            _logger.LogWarning("[SWARM] {Username} giving up after {Fails} consecutive failures", LoggingSanitizer.SanitizeExternalIdentifier(username), consecutiveFailures);
                            failedUsers.TryAdd(username, true);

                            // T-1405: Trigger peer degradation for chunk reassignment (if using ChunkScheduler)
                            // Note: MultiSourceDownloadService uses work-stealing queue, so chunks are already re-queued
                            // This is more relevant for SwarmDownloadOrchestrator which uses ChunkScheduler directly
                            break;
                        }

                        // Delay before retry - longer for speed failures to let others grab it
                        await Task.Delay(isSpeedFailure ? 2000 : 500, cancellationToken);
                    }
                }
                catch (OperationCanceledException)
                {
                    chunkQueue.Enqueue(chunk);

                    // If main token cancelled, exit
                    if (cancellationToken.IsCancellationRequested)
                    {
                        break;
                    }

                    // Otherwise it's likely a speed cancellation from within DownloadChunkAsync
                    // Back off and continue
                    _logger.LogWarning("[SWARM] {Username} dropped chunk {Index} (cancellation) - backing off", LoggingSanitizer.SanitizeExternalIdentifier(username), chunk.Index);
                    await Task.Delay(2000, cancellationToken);
                    continue;
                }
                catch (Exception ex)
                {
                    consecutiveFailures++;
                    _logger.LogWarning("[SWARM] ✗ {Username} chunk {Index} exception: {Exception} (fail {Fails}/{Max})",
                        LoggingSanitizer.SanitizeExternalIdentifier(username), chunk.Index,
                        LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()), consecutiveFailures, maxConsecutiveFailures);

                    chunkQueue.Enqueue(chunk);

                    if (consecutiveFailures >= maxConsecutiveFailures)
                    {
                        _logger.LogWarning("[SWARM] {Username} giving up after {Fails} consecutive failures", LoggingSanitizer.SanitizeExternalIdentifier(username), consecutiveFailures);
                        failedUsers.TryAdd(username, true);
                        break;
                    }

                    await Task.Delay(500, cancellationToken);
                }
            }
        }
        finally
        {
            status.DecrementActiveWorkers();
            _logger.LogInformation("[SWARM] Worker finished: {Username} (Completed: {Count})", LoggingSanitizer.SanitizeExternalIdentifier(username), sourceStats.GetValueOrDefault(username, 0));
        }
    }

    private class ChunkInfo
    {
        public int Index { get; set; }
        public long StartOffset { get; set; }
        public long EndOffset { get; set; }
        public int Priority { get; set; } // Higher = more important (for priority queue ordering)
    }

    /// <inheritdoc/>
    public MultiSourceDownloadStatus? GetStatus(Guid downloadId) => _jobs.Get(downloadId);

    private List<(int Index, long StartOffset, long EndOffset)> CalculateChunks(long fileSize, int sourceCount)
    {
        var chunks = new List<(int Index, long StartOffset, long EndOffset)>();

        // Use smaller chunks if we have more sources
        var chunkSize = Math.Max(DefaultChunkSize, fileSize / Math.Max(sourceCount * 2, 4));
        var offset = 0L;
        var index = 0;

        while (offset < fileSize)
        {
            var endOffset = Math.Min(offset + chunkSize, fileSize);
            chunks.Add((index, offset, endOffset));
            offset = endOffset;
            index++;
        }

        return chunks;
    }

    /// <summary>
    ///     Optimizes chunk size based on file size, peer count, and performance metrics.
    /// </summary>
    private async Task<int> OptimizeChunkSizeAsync(long fileSize, int peerCount, CancellationToken cancellationToken)
    {
        if (_chunkSizeOptimizer == null)
        {
            return DefaultChunkSize;
        }

        try
        {
            // Get average performance metrics if available
            double? avgThroughput = null;
            double? avgRtt = null;

            // Peer performance metrics are optional; use the base optimization path when unavailable.
            var optimizedSize = await _chunkSizeOptimizer.RecommendChunkSizeAsync(
                fileSize,
                peerCount,
                avgThroughput,
                avgRtt,
                cancellationToken);

            _logger.LogInformation(
                "Optimized chunk size: {OptimizedSize} bytes (file: {FileSize}, peers: {PeerCount}, default: {DefaultSize})",
                optimizedSize,
                fileSize,
                peerCount,
                DefaultChunkSize);

            return optimizedSize;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                "Failed to optimize chunk size, using default: {DefaultSize}: {Exception}",
                DefaultChunkSize,
                LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return DefaultChunkSize;
        }
    }

    internal List<(int Index, long StartOffset, long EndOffset)> CalculateChunksFixed(long fileSize, long chunkSize)
    {
        // A non-positive chunk size would never advance the loop offset, producing an
        // infinite loop that grows the list until the process runs out of memory. The
        // size can originate from request.ChunkSize or a pluggable IChunkSizeOptimizer,
        // so guard the invariant here rather than trusting every caller.
        if (chunkSize <= 0)
        {
            _logger.LogWarning(
                "Non-positive chunk size {ChunkSize} supplied for a {FileSize}-byte transfer; falling back to {DefaultChunkSize}.",
                chunkSize,
                fileSize,
                DefaultChunkSize);
            chunkSize = DefaultChunkSize;
        }

        var chunks = new List<(int Index, long StartOffset, long EndOffset)>();
        var offset = 0L;
        var index = 0;

        while (offset < fileSize)
        {
            var endOffset = Math.Min(offset + chunkSize, fileSize);
            chunks.Add((index, offset, endOffset));
            offset = endOffset;
            index++;
        }

        return chunks;
    }

    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "Returned CTS is disposed by the caller in the surrounding finally block.")]
    private static CancellationTokenSource CreateChunkTimeoutSource(CancellationToken cancellationToken)
        => CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

    private async Task<ChunkResult> DownloadChunkAsync(
        string username,
        string filename,
        long fileSize,
        long startOffset,
        long endOffset,
        string outputPath,
        MultiSourceDownloadStatus status,
        CancellationToken cancellationToken,
        CancellationToken callerCancellationToken)
    {
        const int absoluteMinSpeedBps = 5 * 1024;  // 5 KB/s absolute floor
        const double minSpeedPercent = 0.15;       // 15% of best speed
        const int slowDurationMs = 8000;           // 8 seconds of slow = too slow (512KB chunks)
        const int peerTimeoutSeconds = 20;         // Timeout duration for slow peers

        var result = new ChunkResult
        {
            Username = username,
            StartOffset = startOffset,
            EndOffset = endOffset,
        };

        var stopwatch = Stopwatch.StartNew();
        status.IncrementActiveChunks();

        try
        {
            var chunkSize = endOffset - startOffset;

            _logger.LogDebug(
                "Downloading chunk from {Username}: {Start}-{End} ({Size} bytes of {FileSize})",
                LoggingSanitizer.SanitizeExternalIdentifier(username),
                startOffset,
                endOffset,
                chunkSize,
                fileSize);

            // Soulseek requires size when startOffset > 0
            // We use a limited stream that cancels after receiving our chunk
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            var outputRoot = GetAllowedOutputRoot(outputPath)
                ?? throw new InvalidOperationException("Chunk output path is outside allowed roots");
            using var fileStream = SecureFileWriter.Open(outputPath, outputRoot);
            using var limitedStream = new LimitedWriteStream(fileStream, chunkSize, cts);

            // Timing metrics
            var firstByteTime = (long?)null;  // Time to first byte (connection overhead)
            var transferStartTime = (long?)null;  // When actual transfer started

            // Speed monitor - cancel if too slow for too long
            var slowSince = (DateTime?)null;
            var lastBytes = 0L;
            var speedMonitorTask = Task.Run(async () =>
            {
                while (!cts.Token.IsCancellationRequested && !limitedStream.LimitReached)
                {
                    // Randomize check interval to prevent simultaneous cancellations
                    await Task.Delay(2000 + Random.Shared.Next(1000), cts.Token).ConfigureAwait(false);

                    var currentBytes = limitedStream.BytesWritten;
                    var bytesInInterval = currentBytes - lastBytes;
                    var speedBps = bytesInInterval / 2; // 2 second interval (approx)
                    lastBytes = currentBytes;

                    // Track time to first byte
                    if (currentBytes > 0 && firstByteTime == null)
                    {
                        firstByteTime = stopwatch.ElapsedMilliseconds;
                        transferStartTime = stopwatch.ElapsedMilliseconds;
                    }

                    // Update best speed if this is faster
                    if (speedBps > 0)
                    {
                        status.UpdateBestSpeed(speedBps);
                    }

                    // Dynamic threshold: 15% of best speed, minimum 5 KB/s
                    var dynamicMinSpeed = Math.Max(absoluteMinSpeedBps, (long)(status.BestSpeedBps * minSpeedPercent));

                    // Log live rate periodically (every 2s)
                    if (currentBytes > 0)
                    {
                        _logger.LogDebug("[SWARM] {Username} rate: {Speed:F1} KB/s (threshold: {Threshold:F1} KB/s)",
                            LoggingSanitizer.SanitizeExternalIdentifier(username), speedBps / 1024.0, dynamicMinSpeed / 1024.0);
                    }

                    if (speedBps < dynamicMinSpeed && currentBytes > 0)
                    {
                        slowSince ??= DateTime.UtcNow;
                        var slowDuration = (DateTime.UtcNow - slowSince.Value).TotalMilliseconds;

                        if (slowDuration >= slowDurationMs)
                        {
                            // Only cycle out if we have other workers available
                            if (status.ActiveWorkers > 1)
                            {
                                _logger.LogWarning("[SWARM] {Username} too slow ({Speed:F1} KB/s < {Threshold:F1} KB/s for {Duration:F0}s) - timeout {Timeout}s",
                                    LoggingSanitizer.SanitizeExternalIdentifier(username), speedBps / 1024.0, dynamicMinSpeed / 1024.0, slowDuration / 1000.0, peerTimeoutSeconds);
                                result.Error = LowThroughputChunkError;

                                // Set timeout instead of blacklist - peer can retry later
                                status.SetPeerTimeout(username, TimeSpan.FromSeconds(peerTimeoutSeconds));
                                cts.Cancel();
                                return;
                            }
                            else
                            {
                                _logger.LogWarning("[SWARM] {Username} is slow ({Speed:F1} KB/s) but is the LAST WORKER - keeping alive",
                                    LoggingSanitizer.SanitizeExternalIdentifier(username), speedBps / 1024.0);
                                slowSince = DateTime.UtcNow; // Reset timer to avoid log spam
                            }
                        }
                    }
                    else
                    {
                        slowSince = null; // Reset if speed recovered
                    }
                }
            }, cts.Token);

            try
            {
                try
                {
                    // Pass the file size (required when startOffset > 0)
                    // The limited stream will cancel after we get our chunk
                    await _client.DownloadAsync(
                        username: username,
                        remoteFilename: filename,
                        outputStreamFactory: () => Task.FromResult<Stream>(limitedStream),
                        size: fileSize,
                        startOffset: startOffset,
                        cancellationToken: cts.Token,
                        options: new TransferOptions(
                            maximumLingerTime: 3000,
                            disposeOutputStreamOnCompletion: false));
                }
                catch (OperationCanceledException) when (callerCancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (OperationCanceledException) when (limitedStream.LimitReached)
                {
                    // Expected - we cancelled after getting our chunk
                    _logger.LogDebug("Chunk complete (cancelled remaining) from {Username}", LoggingSanitizer.SanitizeExternalIdentifier(username));
                }
                catch (OperationCanceledException) when (string.Equals(result.Error, LowThroughputChunkError, StringComparison.Ordinal))
                {
                    // Speed monitor cancelled us
                    return result;
                }
            }
            finally
            {
                try
                {
                    cts.Cancel();
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        "Failed to cancel chunk speed monitor for {Username}: {Exception}",
                        LoggingSanitizer.SanitizeExternalIdentifier(username),
                        LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                }

                try
                {
                    await speedMonitorTask.ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (cts.IsCancellationRequested)
                {
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        "Chunk speed monitor failed for {Username}: {Exception}",
                        LoggingSanitizer.SanitizeExternalIdentifier(username),
                        LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                }
            }

            stopwatch.Stop();
            var totalMs = stopwatch.ElapsedMilliseconds;
            var ttfb = firstByteTime ?? totalMs;  // If no bytes, ttfb = total time
            var transferMs = transferStartTime.HasValue ? (totalMs - transferStartTime.Value) : 0;

            result.BytesDownloaded = limitedStream.BytesWritten;
            result.TimeMs = totalMs;
            result.TimeToFirstByteMs = ttfb;
            result.TransferTimeMs = transferMs;
            result.Success = limitedStream.BytesWritten >= chunkSize;

            if (result.Success)
            {
                // Detailed timing log
                _logger.LogInformation(
                    "[CHUNK] {Username}: {Size}KB in {Total}ms | TTFB:{TTFB}ms Transfer:{Transfer}ms | Overhead:{Overhead:F0}% | Speed:{Speed:F0}KB/s (raw:{RawSpeed:F0}KB/s)",
                    LoggingSanitizer.SanitizeExternalIdentifier(username),
                    chunkSize / 1024,
                    totalMs,
                    ttfb,
                    transferMs,
                    result.OverheadPercent,
                    result.SpeedBps / 1024.0,
                    result.TransferSpeedBps / 1024.0);
            }
            else
            {
                result.Error ??= "Incomplete chunk download";
            }

            return result;
        }
        catch (OperationCanceledException) when (callerCancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            result.TimeMs = stopwatch.ElapsedMilliseconds;
            result.Error = "Chunk download failed";
            result.Success = false;

            _logger.LogWarning(
                "Chunk download failed from {Username}: {Exception}",
                LoggingSanitizer.SanitizeExternalIdentifier(username),
                LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return result;
        }
        finally
        {
            status.DecrementActiveChunks();
        }
    }

    /// <summary>
    ///     Publishes the hash of a successfully downloaded file to the hash database and mesh.
    /// </summary>
    private async Task PublishDownloadedHashAsync(string filename, long fileSize, string hash, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(hash))
        {
            return;
        }

        try
        {
            // Store in local hash database
            if (_hashDb != null)
            {
                await _hashDb.StoreHashFromVerificationAsync(filename, fileSize, hash, cancellationToken: cancellationToken);
                _logger.LogDebug("[HASHDB] Stored downloaded file hash: {Filename} -> {Hash}", LoggingSanitizer.SanitizeFilePath(filename), LoggingSanitizer.SanitizeHash(hash));
            }

            // Publish to mesh for other slskdn clients
            if (_meshSync != null)
            {
                var flacKey = HashDbEntry.GenerateFlacKey(filename, fileSize);
                await _meshSync.PublishHashAsync(flacKey, hash, fileSize, cancellationToken: cancellationToken);
                _logger.LogDebug("[MESH] Published hash to mesh: {Key} -> {Hash}", LoggingSanitizer.SanitizeExternalIdentifier(flacKey), LoggingSanitizer.SanitizeHash(hash));
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                "[HASHDB] Error publishing hash for {Filename}: {Exception}",
                LoggingSanitizer.SanitizeFilePath(filename),
                LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
        }
    }

    private async Task AssembleChunksAsync(string tempDir, int chunkCount, string outputPath, CancellationToken cancellationToken)
    {
        if (!IsAllowedOutputPath(outputPath))
        {
            throw new InvalidOperationException("Output path is outside allowed download or temporary directories");
        }

        var outputRoot = GetAllowedOutputRoot(outputPath)
            ?? throw new InvalidOperationException("Output path is outside allowed roots");
        using var outputStream = SecureFileWriter.Open(outputPath, outputRoot);

        for (int i = 0; i < chunkCount; i++)
        {
            var chunkPath = IOPath.Combine(tempDir, $"chunk_{i:D4}.bin");
            using var chunkStream = new FileStream(chunkPath, FileMode.Open, FileAccess.Read);
            await chunkStream.CopyToAsync(outputStream, cancellationToken);
        }
    }

    private bool IsAllowedOutputPath(string? outputPath)
    {
        if (string.IsNullOrWhiteSpace(outputPath))
        {
            return false;
        }

        var roots = new List<string> { IOPath.GetTempPath() };
        var options = optionsMonitor?.CurrentValue;
        if (!string.IsNullOrWhiteSpace(options?.Directories.Downloads))
        {
            roots.Add(options.Directories.Downloads);
        }

        if (!string.IsNullOrWhiteSpace(options?.Directories.Incomplete))
        {
            roots.Add(options.Directories.Incomplete);
        }

        try
        {
            return roots.Any(root =>
                PathGuard.NormalizeAbsolutePathWithinRoots(IOPath.GetFullPath(outputPath), new[] { root }) != null);
        }
        catch (ArgumentException)
        {
            return false;
        }
        catch (NotSupportedException)
        {
            return false;
        }
    }

    private string? GetAllowedOutputRoot(string outputPath)
    {
        var roots = new List<string> { IOPath.GetTempPath() };
        var options = optionsMonitor?.CurrentValue;
        if (!string.IsNullOrWhiteSpace(options?.Directories.Downloads))
        {
            roots.Add(options.Directories.Downloads);
        }

        if (!string.IsNullOrWhiteSpace(options?.Directories.Incomplete))
        {
            roots.Add(options.Directories.Incomplete);
        }

        return roots.FirstOrDefault(root =>
            PathGuard.NormalizeAbsolutePathWithinRoots(IOPath.GetFullPath(outputPath), new[] { root }) != null);
    }

    private async Task<string> ComputeFileHashAsync(string filePath, CancellationToken cancellationToken)
    {
        using var sha256 = SHA256.Create();
        using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        var hashBytes = await sha256.ComputeHashAsync(stream, cancellationToken);
        return BitConverter.ToString(hashBytes).Replace("-", string.Empty).ToLowerInvariant();
    }

    private async Task<FingerprintVerificationResult> VerifyFinalFileAsync(
        string filePath,
        string? targetFingerprint,
        string? targetSemanticKey,
        string? targetRecordingId,
        long fileSize,
        MultiSourceDownloadStatus status,
        CancellationToken cancellationToken)
    {
        if (fingerprintExtractionService == null)
        {
            return new FingerprintVerificationResult(null, false, null);
        }

        try
        {
            var fingerprint = await fingerprintExtractionService.ExtractFingerprintAsync(filePath, cancellationToken).ConfigureAwait(false);

            if (!string.IsNullOrWhiteSpace(fingerprint) && _hashDb != null)
            {
                await _hashDb.UpdateHashFingerprintAsync(HashDbEntry.GenerateFlacKey(status.Filename ?? filePath, fileSize), fingerprint, cancellationToken).ConfigureAwait(false);
            }

            string? resolvedRecordingId = null;
            var verified = false;

            if (!string.IsNullOrWhiteSpace(fingerprint))
            {
                if (!string.IsNullOrWhiteSpace(targetFingerprint) && fingerprint.Equals(targetFingerprint, StringComparison.OrdinalIgnoreCase))
                {
                    verified = true;
                }
                else if (!string.IsNullOrWhiteSpace(targetSemanticKey) && !string.IsNullOrWhiteSpace(status.TargetSemanticKey) && targetSemanticKey.Equals(status.TargetSemanticKey, StringComparison.OrdinalIgnoreCase))
                {
                    verified = true;
                }
            }

            if (acoustIdClient != null && optionsMonitor != null && !string.IsNullOrWhiteSpace(fingerprint))
            {
                var chromaOptions = optionsMonitor.CurrentValue.Integration.Chromaprint;
                var result = await acoustIdClient.LookupAsync(fingerprint, chromaOptions.SampleRate, chromaOptions.DurationSeconds, cancellationToken).ConfigureAwait(false);
                resolvedRecordingId = result?.Recordings?.FirstOrDefault()?.Id;

                if (!verified && !string.IsNullOrWhiteSpace(resolvedRecordingId))
                {
                    if (!string.IsNullOrWhiteSpace(targetRecordingId) && targetRecordingId.Equals(resolvedRecordingId, StringComparison.OrdinalIgnoreCase))
                    {
                        verified = true;
                    }
                    else if (!string.IsNullOrWhiteSpace(targetSemanticKey) && !string.IsNullOrWhiteSpace(status.TargetSemanticKey) && targetSemanticKey.Equals(status.TargetSemanticKey, StringComparison.OrdinalIgnoreCase))
                    {
                        verified = true;
                    }
                }
            }

            return new FingerprintVerificationResult(fingerprint, verified, resolvedRecordingId);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                "[AUTO-TAGGING] Final fingerprint verification failed ({ExceptionType}, HRESULT {HResult})",
                ex.GetType().Name,
                ex.HResult);
            return new FingerprintVerificationResult(null, false, null);
        }
    }

    private sealed record FingerprintVerificationResult(string? Fingerprint, bool Verified, string? ResolvedRecordingId);
}
