// <copyright file="MultiSourceController.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Transfers.MultiSource.API
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Asp.Versioning;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Options;
    using Serilog;
    using slskd.Core.Security;
    using slskd.Transfers.Downloads;
    using slskd.Transfers.MultiSource.Discovery;
    using Soulseek;
    using IOPath = System.IO.Path;
    using LoggingSanitizer = slskd.Common.Security.LoggingSanitizer;

    /// <summary>
    ///     Experimental multi-source download API.
    /// </summary>
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("0")]
    [ApiController]
    [Produces("application/json")]
    [Consumes("application/json")]
    [ValidateCsrfForCookiesOnly] // CSRF protection for cookie-based auth (exempts JWT/API key)
    [FeatureGate(FeatureId.MultiSourceDownloads)]
    public class MultiSourceController : ControllerBase
    {
        /// <summary>
        ///     Initializes a new instance of the <see cref="MultiSourceController"/> class.
        /// </summary>
        /// <param name="multiSourceService">The multi-source download service.</param>
        /// <param name="soulseekClient">The Soulseek client.</param>
        /// <param name="transferService">The transfer service.</param>
        /// <param name="discoveryService">The source discovery service.</param>
        /// <param name="contentVerificationService">The content verification service.</param>
        /// <param name="soulseekSafetyLimiter">The Soulseek network safety limiter.</param>
        /// <param name="optionsMonitor">The options monitor.</param>
        public MultiSourceController(
            IMultiSourceDownloadService multiSourceService,
            ISoulseekClient soulseekClient,
            ITransferService transferService,
            ISourceDiscoveryService discoveryService,
            IContentVerificationService contentVerificationService,
            slskd.Common.Security.ISoulseekSafetyLimiter? soulseekSafetyLimiter = null,
            IOptionsMonitor<slskd.Options>? optionsMonitor = null)
        {
            MultiSource = multiSourceService;
            Client = soulseekClient;
            Transfers = transferService;
            Discovery = discoveryService;
            ContentVerification = contentVerificationService;
            SoulseekSafetyLimiter = soulseekSafetyLimiter;
            OptionsMonitor = optionsMonitor;
        }

        private IMultiSourceDownloadService MultiSource { get; }
        private ISoulseekClient Client { get; }
        private ITransferService Transfers { get; }
        private ISourceDiscoveryService Discovery { get; }
        private IContentVerificationService ContentVerification { get; }
        private slskd.Common.Security.ISoulseekSafetyLimiter? SoulseekSafetyLimiter { get; }
        private IOptionsMonitor<slskd.Options>? OptionsMonitor { get; }
        private ILogger Log { get; } = Serilog.Log.ForContext<MultiSourceController>();

        // Store last search results for drill-down
        private static List<SearchResponse> LastSearchResults { get; set; } = new();
        private static string LastSearchQuery { get; set; } = string.Empty;

        private string? GetDownloadExclusion(string filename)
            => DownloadFilter.GetMatchingExclusion(
                filename,
                OptionsMonitor?.CurrentValue?.Filters.Download.Exclude);

        private IActionResult DownloadBlocked(string filename, string exclusion)
        {
            var problem = new ProblemDetails
            {
                Type = "download_blocked",
                Title = "Download blocked",
                Detail = $"The remote path matched the configured global download exclusion '{exclusion}'.",
            };
            problem.Extensions["filename"] = filename;
            problem.Extensions["exclusion"] = exclusion;
            return StatusCode(StatusCodes.Status403Forbidden, problem);
        }

        private bool TryConsumeSearchBudget(string source, out IActionResult? result)
        {
            if (SoulseekSafetyLimiter?.TryConsumeSearch(source) == false)
            {
                Log.Warning("[MultiSource] Search safety limiter exhausted for {Source}", source);
                result = StatusCode(
                    StatusCodes.Status429TooManyRequests,
                    new { error = "Soulseek search safety budget exhausted; try again later." });
                return false;
            }

            result = null;
            return true;
        }

        /// <summary>
        ///     Step 1: Search and get top users ranked by quality.
        /// </summary>
        /// <param name="searchText">The search query.</param>
        /// <returns>Top 10 users with file counts.</returns>
        [HttpGet("users")]
        [Authorize(Policy = AuthPolicy.Any)]
        public async Task<IActionResult> GetTopUsers([FromQuery] string searchText)
        {
            searchText = searchText?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return BadRequest("Search text is required");
            }

            var cancellationToken = HttpContext?.RequestAborted ?? CancellationToken.None;

            Log.Information("[MultiSource] Searching for users: {SearchText}", LoggingSanitizer.SanitizeQueryText(searchText));

            if (!TryConsumeSearchBudget("multisource-users", out var limitedResult))
            {
                return limitedResult!;
            }

            var searchResults = new List<SearchResponse>();

            // Cast a WIDE net: much higher limits for finding multi-source candidates
            var searchOptions = new SearchOptions(
                searchTimeout: 60000,   // 60s after last response (default 15s)
                responseLimit: 5000,    // Up to 5000 peers (default 250)
                fileLimit: 500000,      // Up to 500k files (default 25k)
                filterResponses: true,
                minimumResponseFileCount: 1);

            try
            {
                await Client.SearchAsync(
                    SearchQuery.FromText(searchText),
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
                Log.Warning("[MultiSource] Search failed: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                return StatusCode(500, new { error = "Search failed" });
            }

            // Store for drill-down
            LastSearchResults = searchResults;
            LastSearchQuery = searchText;

            // Rank users by: free slots, speed, queue length, file count
            var userStats = searchResults
                .GroupBy(r => r.Username)
                .Select(g => new
                {
                    Username = g.Key,
                    FileCount = g.Sum(r => r.Files.Count()),
                    FlacCount = g.Sum(r => r.Files.Count(f => f.Filename.EndsWith(".flac", StringComparison.OrdinalIgnoreCase))),
                    HasFreeSlot = g.Any(r => r.HasFreeUploadSlot),
                    AvgSpeed = g.Average(r => r.UploadSpeed),
                    MinQueue = g.Min(r => r.QueueLength),
                    Score = (g.Any(r => r.HasFreeUploadSlot) ? 1000 : 0) +
                            (g.Average(r => r.UploadSpeed) / 1000) +
                            (100 - Math.Min(g.Min(r => r.QueueLength), 100)) +
                            g.Sum(r => r.Files.Count(f => f.Filename.EndsWith(".flac", StringComparison.OrdinalIgnoreCase))),
                })
                .OrderByDescending(u => u.Score)
                .Take(10)
                .Select((u, i) => new
                {
                    Index = i + 1,
                    u.Username,
                    u.FileCount,
                    u.FlacCount,
                    u.HasFreeSlot,
                    Speed = $"{u.AvgSpeed / 1024:F0} KB/s",
                    Queue = u.MinQueue,
                    u.Score,
                })
                .ToList();

            return Ok(new
            {
                query = searchText,
                totalResponses = searchResults.Count,
                users = userStats,
                hint = "Use /api/v0/multisource/users/{username}/files to list files from a user",
            });
        }

        /// <summary>
        ///     Step 2: List files from a specific user (from last search).
        /// </summary>
        /// <param name="username">The username.</param>
        /// <param name="filter">Optional filter (e.g., "flac").</param>
        /// <returns>Files from the user.</returns>
        [HttpGet("users/{username}/files")]
        [Authorize(Policy = AuthPolicy.Any)]
        public IActionResult GetUserFiles(string username, [FromQuery] string? filter = null)
        {
            username = username?.Trim() ?? string.Empty;
            filter = string.IsNullOrWhiteSpace(filter) ? null : filter.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                return BadRequest("Username is required");
            }

            if (LastSearchResults == null || LastSearchResults.Count == 0)
            {
                return BadRequest("No search results. Call /users?searchText=... first");
            }

            var userResponses = LastSearchResults.Where(r => r.Username.Equals(username, StringComparison.OrdinalIgnoreCase)).ToList();

            if (userResponses.Count == 0)
            {
                return NotFound("User not found in last search results");
            }

            var files = userResponses
                .SelectMany(r => r.Files)
                .Where(f => string.IsNullOrEmpty(filter) || f.Filename.Contains(filter, StringComparison.OrdinalIgnoreCase))
                .Select((f, i) => new
                {
                    Index = i + 1,
                    Filename = IOPath.GetFileName(f.Filename),
                    FullPath = f.Filename,
                    f.Size,
                    SizeMB = $"{f.Size / 1024.0 / 1024.0:F1} MB",
                    f.BitRate,
                    f.SampleRate,
                    f.BitDepth,
                    Extension = IOPath.GetExtension(f.Filename).ToLowerInvariant(),
                })
                .OrderBy(f => f.FullPath)
                .ToList();

            // Group by directory for easier browsing
            var directories = files
                .GroupBy(f => IOPath.GetDirectoryName(f.FullPath)?.Replace("\\", "/") ?? string.Empty)
                .Select(g => new
                {
                    Directory = g.Key.Split('/').LastOrDefault() ?? g.Key,
                    FullDirectory = g.Key,
                    FileCount = g.Count(),
                    Files = g.Take(20).ToList(), // Limit files shown per dir
                })
                .OrderBy(d => d.Directory)
                .ToList();

            return Ok(new
            {
                username,
                lastQuery = LastSearchQuery,
                filter,
                totalFiles = files.Count,
                directories,
                hint = "Pick a file and use POST /api/v0/multisource/file-sources with {filename, size} to find other sources",
            });
        }

        /// <summary>
        ///     Step 3: Find all sources for a specific file.
        /// </summary>
        /// <param name="request">The file to search for.</param>
        /// <returns>All sources that have this exact file.</returns>
        [HttpPost("file-sources")]
        [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
        public async Task<IActionResult> FindFileSources([FromBody] FileSourceRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Filename))
            {
                return BadRequest("Filename is required");
            }

            request.Filename = request.Filename.Trim();

            var requestedExclusion = GetDownloadExclusion(request.Filename);
            if (requestedExclusion is not null)
            {
                return DownloadBlocked(request.Filename, requestedExclusion);
            }

            var cancellationToken = HttpContext?.RequestAborted ?? CancellationToken.None;

            var searchTerm = IOPath.GetFileNameWithoutExtension(request.Filename);
            Log.Information("[MultiSource] Searching for file sources: {Filename} ({Size} bytes)",
                LoggingSanitizer.SanitizeFilePath(request.Filename), request.Size);

            if (!TryConsumeSearchBudget("multisource-file-sources", out var limitedResult))
            {
                return limitedResult!;
            }

            var searchResults = new List<SearchResponse>();

            // Use wider search for file-sources to find all matches
            var searchOptions = new SearchOptions(
                searchTimeout: 30000,   // 30s timeout for better coverage
                responseLimit: 1000,    // Allow more responses
                fileLimit: 100000,
                filterResponses: true,
                minimumResponseFileCount: 1);

            try
            {
                await Client.SearchAsync(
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
                Log.Warning("[MultiSource] Search failed: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                return StatusCode(500, new { error = "Search failed" });
            }

            // Find exact matches
            var targetFilename = IOPath.GetFileName(request.Filename);
            var sources = new List<object>();

            foreach (var response in searchResults)
            {
                foreach (var file in response.Files)
                {
                    var filename = IOPath.GetFileName(file.Filename);
                    var sizeMatch = request.Size == 0 || file.Size == request.Size;
                    var nameMatch = filename.Equals(targetFilename, StringComparison.OrdinalIgnoreCase);

                    if (nameMatch && sizeMatch)
                    {
                        sources.Add(new
                        {
                            response.Username,
                            FullPath = file.Filename,
                            file.Size,
                            SizeMB = $"{file.Size / 1024.0 / 1024.0:F1} MB",
                            response.HasFreeUploadSlot,
                            QueueLength = (int)response.QueueLength,
                            Speed = $"{response.UploadSpeed / 1024:F0} KB/s",
                            file.BitRate,
                            file.SampleRate,
                        });
                    }
                }
            }

            // Group by size to show which files are identical
            var bySize = sources
                .GroupBy(s => ((dynamic)s).Size)
                .Select(g => new
                {
                    Size = (long)g.Key,
                    SizeMB = $"{(long)g.Key / 1024.0 / 1024.0:F1} MB",
                    SourceCount = g.Count(),
                    Sources = g.ToList(),
                })
                .OrderByDescending(g => g.SourceCount)
                .ToList();

            var bestGroup = bySize.FirstOrDefault();

            return Ok(new
            {
                filename = targetFilename,
                requestedSize = request.Size,
                totalSources = sources.Count,
                sizeGroups = bySize,
                bestMatch = bestGroup != null ? new
                {
                    bestGroup.Size,
                    bestGroup.SizeMB,
                    bestGroup.SourceCount,
                    canMultiSource = bestGroup.SourceCount >= 2,
                }
                : null,
                hint = bestGroup?.SourceCount >= 2
                    ? $"Use POST /api/v0/multisource/download-file with filename and size={bestGroup.Size} to start multi-source download"
                    : "Not enough sources with identical file size for multi-source download",
            });
        }

        /// <summary>
        ///     Step 4: Download a file from multiple sources.
        /// </summary>
        /// <param name="request">The download request.</param>
        /// <returns>Download result.</returns>
        [HttpPost("download-file")]
        [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
        public async Task<IActionResult> DownloadFile([FromBody] FileSourceRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Filename) || request.Size == 0)
            {
                return BadRequest("Filename and size are required");
            }

            request.Filename = request.Filename.Trim();

            var requestedExclusion = GetDownloadExclusion(request.Filename);
            if (requestedExclusion is not null)
            {
                return DownloadBlocked(request.Filename, requestedExclusion);
            }

            var cancellationToken = HttpContext?.RequestAborted ?? CancellationToken.None;

            // First find sources with wide search
            var searchTerm = IOPath.GetFileNameWithoutExtension(request.Filename);
            var searchResults = new List<SearchResponse>();

            if (!TryConsumeSearchBudget("multisource-download-file", out var limitedResult))
            {
                return limitedResult!;
            }

            try
            {
                await Client.SearchAsync(
                    SearchQuery.FromText(searchTerm),
                    responseHandler: (response) => searchResults.Add(response),
                    options: new SearchOptions(
                        searchTimeout: 30000,
                        responseLimit: 1000,
                        fileLimit: 100000,
                        filterResponses: true,
                        minimumResponseFileCount: 1),
                    cancellationToken: cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                Log.Warning("[MultiSource] Download search failed: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                return StatusCode(500, new { error = "Search failed" });
            }

            // Find exact matches with same size
            var targetFilename = IOPath.GetFileName(request.Filename);
            var sources = new List<(string Username, string FullPath)>();
            string? blockedSourceExclusion = null;

            foreach (var response in searchResults)
            {
                foreach (var file in response.Files)
                {
                    var sourceExclusion = GetDownloadExclusion(file.Filename);
                    if (sourceExclusion is not null)
                    {
                        blockedSourceExclusion ??= sourceExclusion;
                        continue;
                    }

                    var filename = IOPath.GetFileName(file.Filename);
                    if (filename.Equals(targetFilename, StringComparison.OrdinalIgnoreCase) && file.Size == request.Size)
                    {
                        sources.Add((response.Username, file.Filename));
                    }
                }
            }

            if (sources.Count < 2)
            {
                if (blockedSourceExclusion is not null)
                {
                    return DownloadBlocked(request.Filename, blockedSourceExclusion);
                }

                return BadRequest("Not enough sources for multi-source download");
            }

            // Verify sources
            Log.Information("[MultiSource] Verifying {Count} sources for {Filename}",
                sources.Count, LoggingSanitizer.SanitizeFilePath(targetFilename));

            var verificationResult = await MultiSource.FindVerifiedSourcesAsync(
                sources.First().FullPath,
                request.Size,
                cancellationToken: cancellationToken);

            var chosenSources = await MultiSource.SelectCanonicalSourcesAsync(verificationResult, cancellationToken);
            var targetFingerprint = verificationResult.BestSemanticFingerprint ?? verificationResult.BestHash;
            var targetSemanticKey = verificationResult.BestSemanticKey;

            if (chosenSources.Count < 2)
            {
                return BadRequest("Not enough verified sources for multi-source download");
            }

            // Download
            var outputPath = IOPath.Combine(IOPath.GetTempPath(), "slskdn-test", $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{targetFilename}");

            var downloadResult = await MultiSource.DownloadAsync(
                new MultiSourceDownloadRequest
                {
                    Filename = sources.First().FullPath,
                    FileSize = request.Size,
                    ExpectedHash = verificationResult.BestHash,
                    OutputPath = outputPath,
                    Sources = chosenSources,
                    TargetMusicBrainzRecordingId = verificationResult.BestSemanticRecordingId,
                    TargetFingerprint = targetFingerprint,
                    TargetSemanticKey = targetSemanticKey,
                },
                cancellationToken);

            return Ok(downloadResult);
        }

        /// <summary>
        ///     SWARM MODE: Download file using multiple sources in parallel.
        ///     First to complete wins. No chunking (Soulseek doesn't support it well).
        /// </summary>
        /// <param name="request">The swarm download request.</param>
        /// <returns>Download result with per-source stats.</returns>
        [HttpPost("swarm")]
        [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
        public async Task<IActionResult> SwarmDownload([FromBody] SwarmDownloadRequest request)
        {
            if (request == null)
            {
                return BadRequest("Size is required (exact file size in bytes).");
            }

            request.Filename = string.IsNullOrWhiteSpace(request.Filename) ? string.Empty : request.Filename.Trim();

            if (request.Size == 0)
            {
                return BadRequest("Size is required (exact file size in bytes).");
            }

            var requestedExclusion = GetDownloadExclusion(request.Filename);
            if (requestedExclusion is not null)
            {
                return DownloadBlocked(request.Filename, requestedExclusion);
            }

            var cancellationToken = HttpContext?.RequestAborted ?? CancellationToken.None;

            Log.Information("[SWARM] Starting swarm download: {Filename} ({Size} bytes, useDb={UseDb})",
                LoggingSanitizer.SanitizeFilePath(request.Filename), request.Size, request.UseDiscoveryDb);

            var allSources = new List<(string Username, string FullPath, int Speed)>();
            string? blockedSourceExclusion = null;

            // Option 1: Use pre-built discovery database (much faster, more sources)
            if (request.UseDiscoveryDb)
            {
                var dbSources = Discovery.GetSourcesBySize(request.Size, 100);
                Log.Information("[SWARM] Discovery DB returned {Count} sources for size {Size}", dbSources.Count, request.Size);

                foreach (var src in dbSources)
                {
                    var sourceExclusion = GetDownloadExclusion(src.Filename);
                    if (sourceExclusion is not null)
                    {
                        blockedSourceExclusion ??= sourceExclusion;
                        continue;
                    }

                    if (!allSources.Any(s => s.Username.Equals(src.Username, StringComparison.OrdinalIgnoreCase)))
                    {
                        allSources.Add((src.Username, src.Filename, src.UploadSpeed));
                    }
                }
            }
            else
            {
                // Option 2: Do a fresh search (slower, may find fewer sources)
                if (string.IsNullOrWhiteSpace(request.Filename))
                {
                    return BadRequest("Filename is required when not using discovery DB.");
                }

                var searchResults = new List<SearchResponse>();

                if (!TryConsumeSearchBudget("multisource-swarm", out var limitedResult))
                {
                    return limitedResult!;
                }

                try
                {
                    await Client.SearchAsync(
                        SearchQuery.FromText(request.Filename),
                        responseHandler: (response) => searchResults.Add(response),
                        options: new SearchOptions(
                            searchTimeout: request.SearchTimeout,
                            responseLimit: 2000,
                            fileLimit: 100000,
                            filterResponses: true,
                            minimumResponseFileCount: 1),
                        cancellationToken: cancellationToken);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    Log.Warning("[MultiSource] Swarm search failed: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                    return StatusCode(500, new { error = "Search failed" });
                }

                Log.Information("[SWARM] Search complete: {Count} responses", searchResults.Count);

                foreach (var response in searchResults)
                {
                    foreach (var file in response.Files)
                    {
                        var sourceExclusion = GetDownloadExclusion(file.Filename);
                        if (sourceExclusion is not null)
                        {
                            blockedSourceExclusion ??= sourceExclusion;
                            continue;
                        }

                        if (file.Size == request.Size)
                        {
                            if (!allSources.Any(s => s.Username.Equals(response.Username, StringComparison.OrdinalIgnoreCase)))
                            {
                                allSources.Add((response.Username, file.Filename, response.UploadSpeed));
                            }
                        }
                    }
                }
            }

            // Sort by speed descending
            allSources = allSources.OrderByDescending(s => s.Speed).ToList();

            Log.Information("[SWARM] Found {Count} sources with size {Size}", allSources.Count, request.Size);

            if (allSources.Count < 2)
            {
                if (blockedSourceExclusion is not null)
                {
                    return DownloadBlocked(request.Filename, blockedSourceExclusion);
                }

                return BadRequest("Not enough sources for swarm download");
            }

            var chunkSize = request.ChunkSize > 0 ? request.ChunkSize : 512 * 1024;

            Log.Information("[SWARM] Starting REAL swarm with {Count} sources, {ChunkSize} byte chunks, skipVerification={Skip}",
                allSources.Count, chunkSize, request.SkipVerification);

            List<VerifiedSource> verifiedSources;
            string? expectedHash = null;
            ContentVerificationResult? verificationResult = null;

            if (request.SkipVerification)
            {
                // NO VERIFICATION - just use all sources (risky for multi-source!)
                verifiedSources = allSources.Select(s => new VerifiedSource
                {
                    Username = s.Username,
                    FullPath = s.FullPath,
                    Method = VerificationMethod.None,
                }).ToList();
            }
            else
            {
                // VERIFY sources by FLAC MD5 - critical for multi-source integrity!
                Log.Information("[SWARM] Verifying {Count} sources by FLAC hash...", allSources.Count);

                verificationResult = await ContentVerification.VerifySourcesAsync(
                    new ContentVerificationRequest
                    {
                        Filename = allSources.First().FullPath,
                        FileSize = request.Size,
                        CandidateSources = allSources.ToDictionary(s => s.Username, s => s.FullPath),
                        TimeoutMs = 30000,
                    },
                    cancellationToken);

                if (verificationResult.BestSources.Count < 2)
                {
                    return BadRequest(new
                    {
                        error = "Not enough verified sources for swarm download",
                        hashGroups = verificationResult.SourcesByHash.Count,
                        failedSources = verificationResult.FailedSources.Count,
                    });
                }

                verifiedSources = await MultiSource.SelectCanonicalSourcesAsync(verificationResult, cancellationToken);
                expectedHash = verificationResult.BestSemanticFingerprint ?? verificationResult.BestHash;

                if (verifiedSources.Count < 2)
                {
                    return BadRequest(new
                    {
                        error = "Multi-source declined by hard floor (need >=2 hash-matched sources or all-mesh sources)",
                        hashGroups = verificationResult.SourcesByHash.Count,
                        failedSources = verificationResult.FailedSources.Count,
                    });
                }

                Log.Information("[SWARM] Verified {Count} sources with matching hash {Hash}",
                    verifiedSources.Count, LoggingSanitizer.SanitizeHash(expectedHash));
            }

            // Calculate chunks for display
            var numChunks = (int)Math.Ceiling((double)request.Size / chunkSize);

            // Call the REAL swarm download service
            var targetFilename = IOPath.GetFileName(verifiedSources.First().FullPath);
            var outputPath = IOPath.Combine(IOPath.GetTempPath(), "slskdn-swarm", $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{targetFilename}");

            var downloadResult = await MultiSource.DownloadAsync(
                new MultiSourceDownloadRequest
                {
                    Filename = verifiedSources.First().FullPath,
                    FileSize = request.Size,
                    OutputPath = outputPath,
                    Sources = verifiedSources,
                    ChunkSize = chunkSize,
                    TargetMusicBrainzRecordingId = verificationResult?.BestSemanticRecordingId,
                    TargetFingerprint = verificationResult?.BestSemanticFingerprint ?? expectedHash,
                    TargetSemanticKey = verificationResult?.BestSemanticKey,
                },
                cancellationToken);

            if (!downloadResult.Success && !string.IsNullOrWhiteSpace(downloadResult.Error))
            {
                Log.Warning("Swarm download failed for {Filename}: {Error}",
                    LoggingSanitizer.SanitizeFilePath(request.Filename), LoggingSanitizer.SanitizeExternalIdentifier(downloadResult.Error));
            }

            return Ok(new
            {
                mode = "SWARM",
                completionMethod = downloadResult.CompletionMethod,
                description = downloadResult.CompletionMethod switch
                {
                    "single_source" => "One peer supplied the file.",
                    "sequential_failover" => "The download switched peers and resumed from the last received byte.",
                    "parallel_chunks" => "Mesh peers downloaded chunks from a shared queue.",
                    _ => "No completion method recorded.",
                },
                success = downloadResult.Success,
                fileSize = request.Size,
                fileSizeMB = $"{request.Size / 1024.0 / 1024.0:F1} MB",
                chunkSize = chunkSize,
                chunkSizeKB = chunkSize / 1024,
                totalChunks = numChunks,
                totalSources = allSources.Count,
                sourcesUsed = downloadResult.SourcesUsed,
                timeMs = downloadResult.TotalTimeMs,
                timeSeconds = downloadResult.TotalTimeMs > 0 ? $"{downloadResult.TotalTimeMs / 1000.0:F1}s" : "N/A",
                speedMBps = downloadResult.TotalTimeMs > 0
                    ? $"{(request.Size / 1024.0 / 1024.0) / (downloadResult.TotalTimeMs / 1000.0):F2} MB/s"
                    : "N/A",
                outputPath = downloadResult.OutputPath,
                finalHash = downloadResult.FinalHash,
                error = downloadResult.Success ? null : "Swarm download failed",
                chunks = downloadResult.Chunks?.GroupBy(c => c.Username)
                    .Select(g => new { User = g.Key, ChunksCompleted = g.Count(c => c.Success), ChunksFailed = g.Count(c => !c.Success) })
                    .OrderByDescending(g => g.ChunksCompleted),
            });
        }

        /// <summary>
        ///     Start swarm download in background (non-blocking). Returns job ID for polling.
        /// </summary>
        /// <param name="request">The swarm download request.</param>
        /// <returns>Job ID and initial status.</returns>
        [HttpPost("swarm/async")]
        [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
        public async Task<IActionResult> SwarmDownloadAsync([FromBody] SwarmDownloadRequest request)
        {
            if (request == null)
            {
                return BadRequest("Size is required (exact file size in bytes).");
            }

            request.Filename = string.IsNullOrWhiteSpace(request.Filename) ? string.Empty : request.Filename.Trim();

            if (request.Size == 0)
            {
                return BadRequest("Size is required (exact file size in bytes).");
            }

            var requestedExclusion = GetDownloadExclusion(request.Filename);
            if (requestedExclusion is not null)
            {
                return DownloadBlocked(request.Filename, requestedExclusion);
            }

            var allSources = new List<(string Username, string FullPath, int Speed)>();
            string? blockedSourceExclusion = null;
            var chunkSize = request.ChunkSize > 0 ? request.ChunkSize : 512 * 1024;

            if (request.UseDiscoveryDb)
            {
                var dbSources = Discovery.GetSourcesBySize(request.Size, 100);
                foreach (var src in dbSources)
                {
                    var sourceExclusion = GetDownloadExclusion(src.Filename);
                    if (sourceExclusion is not null)
                    {
                        blockedSourceExclusion ??= sourceExclusion;
                        continue;
                    }

                    if (!allSources.Any(s => s.Username.Equals(src.Username, StringComparison.OrdinalIgnoreCase)))
                    {
                        allSources.Add((src.Username, src.Filename, src.UploadSpeed));
                    }
                }
            }

            if (allSources.Count < 2)
            {
                if (blockedSourceExclusion is not null)
                {
                    return DownloadBlocked(request.Filename, blockedSourceExclusion);
                }

                return BadRequest("Not enough sources for swarm download");
            }

            List<VerifiedSource> verifiedSources;
            string? expectedHash = null;

            if (request.SkipVerification)
            {
                // NO VERIFICATION - just use all sources (risky for multi-source!)
                verifiedSources = allSources.Select(s => new VerifiedSource
                {
                    Username = s.Username,
                    FullPath = s.FullPath,
                    Method = VerificationMethod.None,
                }).ToList();
            }
            else
            {
                // VERIFY sources by FLAC MD5 - critical for multi-source integrity!
                Log.Information("[SWARM ASYNC] Verifying {Count} sources by FLAC hash...", allSources.Count);

                var verificationResult = await ContentVerification.VerifySourcesAsync(
                    new ContentVerificationRequest
                    {
                        Filename = allSources.First().FullPath,
                        FileSize = request.Size,
                        CandidateSources = allSources.ToDictionary(s => s.Username, s => s.FullPath),
                        TimeoutMs = 30000,
                    },
                    HttpContext.RequestAborted);

                if (verificationResult.BestSources.Count < 2)
                {
                    return BadRequest(new
                    {
                        error = "Not enough verified sources for swarm download",
                        hashGroups = verificationResult.SourcesByHash.Count,
                        failedSources = verificationResult.FailedSources.Count,
                    });
                }

                verifiedSources = await MultiSource.SelectCanonicalSourcesAsync(verificationResult, HttpContext.RequestAborted);
                expectedHash = verificationResult.BestHash;

                if (verifiedSources.Count < 2)
                {
                    return BadRequest(new
                    {
                        error = "Multi-source declined by hard floor (need >=2 hash-matched sources or all-mesh sources)",
                        hashGroups = verificationResult.SourcesByHash.Count,
                        failedSources = verificationResult.FailedSources.Count,
                    });
                }

                Log.Information("[SWARM ASYNC] Verified {Count} sources with matching hash {Hash}",
                    verifiedSources.Count, LoggingSanitizer.SanitizeHash(expectedHash));
            }

            var targetFilename = IOPath.GetFileName(verifiedSources.First().FullPath);
            var outputPath = IOPath.Combine(IOPath.GetTempPath(), "slskdn-swarm", $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{targetFilename}");

            var downloadRequest = new MultiSourceDownloadRequest
            {
                Filename = verifiedSources.First().FullPath,
                FileSize = request.Size,
                ExpectedHash = expectedHash,
                OutputPath = outputPath,
                Sources = verifiedSources,
                ChunkSize = chunkSize,
            };

            // Start in background - don't await
            _ = ObserveBackgroundTaskAsync(
                Task.Run(() => MultiSource.DownloadAsync(downloadRequest, System.Threading.CancellationToken.None), System.Threading.CancellationToken.None),
                "[SWARM ASYNC] Background download failed: {Message}");

            // Give it a moment to start
            await Task.Delay(500);

            // Return the job ID for polling
            return Ok(new
            {
                jobId = downloadRequest.Id,
                message = "Swarm download started in background. Poll /api/v0/multisource/jobs/{jobId} for status.",
                totalSources = verifiedSources.Count,
                verifiedSources = verifiedSources.Count,
                totalChunks = (int)Math.Ceiling((double)request.Size / chunkSize),
                verificationEnabled = !request.SkipVerification,
                expectedHash = expectedHash,
            });
        }

        /// <summary>
        ///     Get status of a running or completed swarm download job.
        /// </summary>
        /// <param name="jobId">The job ID.</param>
        /// <returns>Job status and progress.</returns>
        [HttpGet("jobs/{jobId}")]
        [Authorize(Policy = AuthPolicy.Any)]
        public IActionResult GetJobStatus(Guid jobId)
        {
            if (MultiSource.GetStatus(jobId) is not { } status)
            {
                return NotFound(new { error = "Job not found. It may have completed or been cancelled." });
            }

            return Ok(new
            {
                jobId,
                state = status.State.ToString(),
                completionMethod = status.CompletionMethod,
                totalChunks = status.TotalChunks,
                completedChunks = status.CompletedChunks,
                percentComplete = status.State == MultiSourceDownloadState.Completed ? 100 : status.PercentComplete,
                activeWorkers = status.ActiveWorkers,
                chunksPerSecond = status.State == MultiSourceDownloadState.Completed ? 0 : status.ChunksPerSecond,
                estimatedSecondsRemaining = status.State == MultiSourceDownloadState.Completed ? 0 : status.EstimatedSecondsRemaining,
                bytesDownloaded = status.BytesDownloaded,
                bytesDownloadedMB = status.BytesDownloaded / 1024.0 / 1024.0,
            });
        }

        /// <summary>
        ///     List all active swarm download jobs.
        /// </summary>
        /// <returns>List of active jobs.</returns>
        [HttpGet("jobs")]
        [Authorize(Policy = AuthPolicy.Any)]
        public IActionResult ListJobs()
        {
            var jobs = MultiSource.ActiveDownloads.Select(kvp => new
            {
                jobId = kvp.Key,
                state = kvp.Value.State.ToString(),
                totalChunks = kvp.Value.TotalChunks,
                completedChunks = kvp.Value.CompletedChunks,
                percentComplete = kvp.Value.PercentComplete,
                chunksPerSecond = kvp.Value.ChunksPerSecond,
            }).ToList();

            return Ok(new { count = jobs.Count, jobs });
        }

        /// <summary>
        ///     Searches for files and returns candidates for multi-source download.
        /// </summary>
        /// <param name="searchText">The search query.</param>
        /// <returns>Search results with verification info.</returns>
        [HttpGet("search")]
        [Authorize(Policy = AuthPolicy.Any)]
        public async Task<IActionResult> Search([FromQuery] string searchText)
        {
            searchText = searchText?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return BadRequest("Search text is required");
            }

            Log.Information("[MultiSource] Searching for: {SearchText}", LoggingSanitizer.SanitizeQueryText(searchText));

            var searchResults = new List<SearchResponse>();
            var searchOptions = new SearchOptions(
                filterResponses: true,
                minimumResponseFileCount: 1,
                responseLimit: 100);
            var cancellationToken = HttpContext?.RequestAborted ?? CancellationToken.None;

            if (!TryConsumeSearchBudget("multisource-search", out var limitedResult))
            {
                return limitedResult!;
            }

            try
            {
                await Client.SearchAsync(
                    SearchQuery.FromText(searchText),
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
                Log.Warning("[MultiSource] Search failed: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                return StatusCode(500, new { error = "Search failed" });
            }

            // Group files by filename + size (potential multi-source candidates)
            var fileGroups = new Dictionary<string, MultiSourceCandidate>();

            foreach (var response in searchResults)
            {
                foreach (var file in response.Files)
                {
                    var filename = IOPath.GetFileName(file.Filename);
                    var key = $"{filename}|{file.Size}";

                    if (!fileGroups.TryGetValue(key, out var candidate))
                    {
                        candidate = new MultiSourceCandidate
                        {
                            Filename = filename,
                            Size = file.Size,
                            Extension = IOPath.GetExtension(filename).ToLowerInvariant(),
                            Sources = new List<SourceInfo>(),
                        };
                        fileGroups[key] = candidate;
                    }

                    // Store full path for first occurrence
                    if (string.IsNullOrEmpty(candidate.FullPath))
                    {
                        candidate.FullPath = file.Filename;
                    }

                    candidate.Sources.Add(new SourceInfo
                    {
                        Username = response.Username,
                        FullPath = file.Filename,
                        HasFreeUploadSlot = response.HasFreeUploadSlot,
                        QueueLength = (int)response.QueueLength,
                        UploadSpeed = response.UploadSpeed,
                        BitRate = file.BitRate,
                        SampleRate = file.SampleRate,
                        BitDepth = file.BitDepth,
                    });
                }
            }

            // Sort by source count (most sources first) and return top candidates
            var candidates = fileGroups.Values
                .Where(c => c.Sources.Count >= 2) // Only files with multiple sources
                .OrderByDescending(c => c.Sources.Count)
                .ThenByDescending(c => c.Size)
                .Take(50)
                .ToList();

            Log.Information(
                "[MultiSource] Found {Total} files, {Candidates} with multiple sources",
                fileGroups.Count,
                candidates.Count);

            return Ok(new
            {
                query = searchText,
                totalFiles = fileGroups.Count,
                multiSourceCandidates = candidates.Count,
                candidates,
            });
        }

        /// <summary>
        ///     Verifies sources for a specific file.
        /// </summary>
        /// <param name="request">The verification request.</param>
        /// <returns>Verification results with sources grouped by content hash.</returns>
        [HttpPost("verify")]
        [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
        public async Task<IActionResult> VerifySources([FromBody] VerifyRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Filename))
            {
                return BadRequest("Filename is required");
            }

            request.Filename = request.Filename.Trim();
            request.Usernames = request.Usernames?
                .Select(username => username?.Trim() ?? string.Empty)
                .Where(username => !string.IsNullOrWhiteSpace(username))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? new List<string>();

            if (request.Usernames == null || request.Usernames.Count == 0)
            {
                return BadRequest("At least one username is required");
            }

            Log.Information(
                "[MultiSource] Verifying {Count} sources for {Filename}",
                request.Usernames.Count,
                LoggingSanitizer.SanitizeFilePath(request.Filename));

            var result = await MultiSource.FindVerifiedSourcesAsync(
                request.Filename,
                request.FileSize,
                cancellationToken: HttpContext.RequestAborted);

            return Ok(result);
        }

        /// <summary>
        ///     Starts a multi-source download.
        /// </summary>
        /// <param name="request">The download request.</param>
        /// <returns>Download result.</returns>
        [HttpPost("download")]
        [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
        public async Task<IActionResult> Download([FromBody] DownloadRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Filename))
            {
                return BadRequest("Filename is required");
            }

            request.Filename = request.Filename.Trim();
            request.ExpectedHash = string.IsNullOrWhiteSpace(request.ExpectedHash) ? null : request.ExpectedHash.Trim();

            var requestedExclusion = GetDownloadExclusion(request.Filename);
            if (requestedExclusion is not null)
            {
                return DownloadBlocked(request.Filename, requestedExclusion);
            }

            if (request.Sources == null || request.Sources.Count < 2)
            {
                return BadRequest("At least 2 verified sources are required");
            }

            request.Sources = request.Sources
                .Select(source => new SourceRequest
                {
                    Username = source.Username?.Trim() ?? string.Empty,
                    FullPath = string.IsNullOrWhiteSpace(source.FullPath) ? request.Filename : source.FullPath.Trim(),
                    ContentHash = string.IsNullOrWhiteSpace(source.ContentHash) ? string.Empty : source.ContentHash.Trim(),
                    Method = source.Method,
                })
                .Where(source => !string.IsNullOrWhiteSpace(source.Username))
                .ToList();

            var blockedSourceExclusion = request.Sources
                .Select(source => GetDownloadExclusion(source.FullPath))
                .FirstOrDefault(exclusion => exclusion is not null);
            request.Sources = request.Sources
                .Where(source => GetDownloadExclusion(source.FullPath) is null)
                .ToList();

            if (request.Sources.Count < 2)
            {
                if (blockedSourceExclusion is not null)
                {
                    return DownloadBlocked(request.Filename, blockedSourceExclusion);
                }

                return BadRequest("At least 2 verified sources are required");
            }

            var outputPath = IOPath.Combine(
                IOPath.GetTempPath(),
                "slskdn-test",
                IOPath.GetFileName(request.Filename));
            var chunkSize = request.ChunkSize > 0 ? request.ChunkSize : 512 * 1024;

            Log.Information(
                "[MultiSource] Starting download of {Filename} from {Count} sources",
                LoggingSanitizer.SanitizeFilePath(request.Filename),
                request.Sources.Count);

            var downloadRequest = new MultiSourceDownloadRequest
            {
                Filename = request.Filename,
                FileSize = request.FileSize,
                ExpectedHash = request.ExpectedHash,
                OutputPath = outputPath,
                ChunkSize = chunkSize,
                Sources = request.Sources.Select(s => new VerifiedSource
                {
                    Username = s.Username,
                    FullPath = s.FullPath ?? request.Filename,
                    ContentHash = s.ContentHash,
                    Method = s.Method,
                }).ToList(),
            };

            Log.Information("[SWARM] Starting with {Sources} sources, {ChunkSize}KB chunks",
                request.Sources.Count, chunkSize / 1024);

            var result = await MultiSource.DownloadAsync(downloadRequest, HttpContext.RequestAborted);

            return Ok(result);
        }

        /// <summary>
        ///     One-click test: search, verify, and download.
        /// </summary>
        /// <param name="request">The test request.</param>
        /// <returns>Complete test results.</returns>
        [HttpPost("test")]
        [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
        public async Task<IActionResult> RunTest([FromBody] TestRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.SearchText))
            {
                return BadRequest("Search text is required");
            }

            request.SearchText = request.SearchText.Trim();

            var requestedExclusion = GetDownloadExclusion(request.SearchText);
            if (requestedExclusion is not null)
            {
                return DownloadBlocked(request.SearchText, requestedExclusion);
            }

            var testResult = new TestResult
            {
                SearchText = request.SearchText,
                StartedAt = DateTime.UtcNow,
            };

            Log.Information("[MultiSource] Starting test for: {SearchText}", LoggingSanitizer.SanitizeQueryText(request.SearchText));

            // Step 1: Wide net search
            var searchResults = new List<SearchResponse>();
            if (!TryConsumeSearchBudget("multisource-test", out var limitedResult))
            {
                testResult.Error = "Soulseek search safety budget exhausted; try again later.";
                return StatusCode(StatusCodes.Status429TooManyRequests, testResult);
            }

            try
            {
                await Client.SearchAsync(
                    SearchQuery.FromText(request.SearchText),
                    responseHandler: (r) => searchResults.Add(r),
                    options: new SearchOptions(
                        searchTimeout: 45000,   // 45s for wide coverage
                        responseLimit: 2000,    // Up to 2000 peers
                        fileLimit: 100000,
                        filterResponses: true,
                        minimumResponseFileCount: 1));

                testResult.SearchResponseCount = searchResults.Count;
            }
            catch (Exception ex)
            {
                Log.Warning("[MultiSource] Search test failed: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                testResult.Error = "Search failed";
                return Ok(testResult);
            }

            // Step 2: Find best candidate (most sources, FLAC preferred)
            var candidates = new Dictionary<string, (string Filename, long Size, List<string> Users)>();

            foreach (var response in searchResults)
            {
                foreach (var file in response.Files)
                {
                    if (GetDownloadExclusion(file.Filename) is not null)
                    {
                        continue;
                    }

                    var fname = IOPath.GetFileName(file.Filename);
                    var key = $"{fname}|{file.Size}";

                    if (!candidates.TryGetValue(key, out var c))
                    {
                        c = (file.Filename, file.Size, new List<string>());
                        candidates[key] = c;
                    }

                    if (!c.Users.Contains(response.Username))
                    {
                        c.Users.Add(response.Username);
                    }
                }
            }

            var bestCandidate = candidates.Values
                .Where(c => c.Users.Count >= 2)
                .OrderByDescending(c => c.Filename.EndsWith(".flac", StringComparison.OrdinalIgnoreCase) ? 1 : 0)
                .ThenByDescending(c => c.Users.Count)
                .FirstOrDefault();

            if (bestCandidate.Filename == null)
            {
                testResult.Error = "No files with multiple sources found";
                return Ok(testResult);
            }

            testResult.SelectedFile = IOPath.GetFileName(bestCandidate.Filename);
            testResult.FileSize = bestCandidate.Size;
            testResult.CandidateSources = bestCandidate.Users.Count;

            Log.Information(
                "[MultiSource] Best candidate: {File} ({Size} bytes) with {Sources} sources",
                LoggingSanitizer.SanitizeFilePath(testResult.SelectedFile),
                testResult.FileSize,
                testResult.CandidateSources);

            // Step 3: Verify sources
            var verificationResult = await MultiSource.FindVerifiedSourcesAsync(
                bestCandidate.Filename,
                bestCandidate.Size,
                cancellationToken: HttpContext.RequestAborted);

            testResult.VerifiedSources = verificationResult.BestSources.Count;
            testResult.VerificationMethod = verificationResult.BestSources.FirstOrDefault()?.Method.ToString() ?? string.Empty;
            testResult.ContentHash = verificationResult.BestHash ?? string.Empty;

            if (verificationResult.BestSources.Count < 2)
            {
                testResult.Error = "Not enough verified sources for multi-source test";
                return Ok(testResult);
            }

            // Step 4: Download
            var outputPath = IOPath.Combine(
                IOPath.GetTempPath(),
                "slskdn-test",
                $"multitest_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{IOPath.GetFileName(bestCandidate.Filename)}");

            var downloadRequest = new MultiSourceDownloadRequest
            {
                Filename = bestCandidate.Filename,
                FileSize = bestCandidate.Size,
                ExpectedHash = verificationResult.BestHash,
                OutputPath = outputPath,
                Sources = verificationResult.BestSources,
            };

            var downloadResult = await MultiSource.DownloadAsync(downloadRequest, HttpContext.RequestAborted);

            testResult.DownloadSuccess = downloadResult.Success;
            testResult.CompletionMethod = downloadResult.CompletionMethod;
            testResult.DownloadTimeMs = downloadResult.TotalTimeMs;
            testResult.BytesDownloaded = downloadResult.BytesDownloaded;
            testResult.SourcesUsed = downloadResult.SourcesUsed;
            testResult.OutputPath = downloadResult.OutputPath;
            testResult.FinalHash = downloadResult.FinalHash;
            testResult.CompletedAt = DateTime.UtcNow;

            if (downloadResult.TotalTimeMs > 0)
            {
                testResult.AverageSpeedMBps = (downloadResult.BytesDownloaded / 1024.0 / 1024.0) / (downloadResult.TotalTimeMs / 1000.0);
            }

            if (!downloadResult.Success)
            {
                testResult.Error = "Multi-source test download failed";
            }

            Log.Information(
                "[MultiSource] Test complete: {Success}, {Size} bytes in {Time}ms ({Speed:F2} MB/s)",
                testResult.DownloadSuccess,
                testResult.BytesDownloaded,
                testResult.DownloadTimeMs,
                testResult.AverageSpeedMBps);

            return Ok(testResult);
        }

        private async Task ObserveBackgroundTaskAsync(Task task, string messageTemplate)
        {
            try
            {
                await task.ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Log.Error("{MessageTemplate}: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(messageTemplate),
                    LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            }
        }
    }

    /// <summary>
    ///     A candidate file for multi-source download.
    /// </summary>
    public class MultiSourceCandidate
    {
        /// <summary>Gets or sets the filename.</summary>
        public string Filename { get; set; } = string.Empty;

        /// <summary>Gets or sets the full path from first source.</summary>
        public string FullPath { get; set; } = string.Empty;

        /// <summary>Gets or sets the file size.</summary>
        public long Size { get; set; }

        /// <summary>Gets or sets the file extension.</summary>
        public string Extension { get; set; } = string.Empty;

        /// <summary>Gets or sets the list of sources.</summary>
        public List<SourceInfo> Sources { get; set; } = new();

        /// <summary>Gets the source count.</summary>
        public int SourceCount => Sources?.Count ?? 0;
    }

    /// <summary>
    ///     Information about a source.
    /// </summary>
    public class SourceInfo
    {
        /// <summary>Gets or sets the username.</summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>Gets or sets the full path.</summary>
        public string FullPath { get; set; } = string.Empty;

        /// <summary>Gets or sets whether user has free upload slots.</summary>
        public bool HasFreeUploadSlot { get; set; }

        /// <summary>Gets or sets queue length.</summary>
        public int QueueLength { get; set; }

        /// <summary>Gets or sets upload speed.</summary>
        public int UploadSpeed { get; set; }

        /// <summary>Gets or sets bit rate.</summary>
        public int? BitRate { get; set; }

        /// <summary>Gets or sets sample rate.</summary>
        public int? SampleRate { get; set; }

        /// <summary>Gets or sets bit depth.</summary>
        public int? BitDepth { get; set; }
    }

    /// <summary>
    ///     Request to verify sources.
    /// </summary>
    public class VerifyRequest
    {
        /// <summary>Gets or sets the filename.</summary>
        public string Filename { get; set; } = string.Empty;

        /// <summary>Gets or sets the file size.</summary>
        public long FileSize { get; set; }

        /// <summary>Gets or sets the usernames to verify.</summary>
        public List<string> Usernames { get; set; } = new();
    }

    /// <summary>
    ///     Request to download from multiple sources.
    /// </summary>
    public class DownloadRequest
    {
        /// <summary>Gets or sets the filename.</summary>
        public string Filename { get; set; } = string.Empty;

        /// <summary>Gets or sets the file size.</summary>
        public long FileSize { get; set; }

        /// <summary>Gets or sets the expected content hash.</summary>
        public string? ExpectedHash { get; set; }

        /// <summary>Gets or sets the chunk size in bytes (default 256KB).</summary>
        public long ChunkSize { get; set; } = 512 * 1024;  // 512KB default

        /// <summary>Gets or sets the verified sources.</summary>
        public List<SourceRequest> Sources { get; set; } = new();
    }

    /// <summary>
    ///     A source in a download request.
    /// </summary>
    public class SourceRequest
    {
        /// <summary>Gets or sets the username.</summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>Gets or sets the full path on the user's share.</summary>
        public string FullPath { get; set; } = string.Empty;

        /// <summary>Gets or sets the content hash.</summary>
        public string ContentHash { get; set; } = string.Empty;

        /// <summary>Gets or sets the verification method.</summary>
        public VerificationMethod Method { get; set; }
    }

    /// <summary>
    ///     Request for a one-click test.
    /// </summary>
    public class TestRequest
    {
        /// <summary>Gets or sets the search text.</summary>
        public string SearchText { get; set; } = string.Empty;
    }

    /// <summary>
    ///     Result of a multi-source test.
    /// </summary>
    public class TestResult
    {
        /// <summary>Gets or sets the search text.</summary>
        public string SearchText { get; set; } = string.Empty;

        /// <summary>Gets or sets when the test started.</summary>
        public DateTime StartedAt { get; set; }

        /// <summary>Gets or sets when the test completed.</summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>Gets or sets the search response count.</summary>
        public int SearchResponseCount { get; set; }

        /// <summary>Gets or sets the selected file.</summary>
        public string SelectedFile { get; set; } = string.Empty;

        /// <summary>Gets or sets the file size.</summary>
        public long FileSize { get; set; }

        /// <summary>Gets or sets the number of candidate sources.</summary>
        public int CandidateSources { get; set; }

        /// <summary>Gets or sets the number of verified sources.</summary>
        public int VerifiedSources { get; set; }

        /// <summary>Gets or sets the verification method used.</summary>
        public string? VerificationMethod { get; set; }

        /// <summary>Gets or sets the content hash.</summary>
        public string? ContentHash { get; set; }

        /// <summary>Gets or sets whether download succeeded.</summary>
        public bool DownloadSuccess { get; set; }

        /// <summary>Gets or sets the download time in ms.</summary>
        public long DownloadTimeMs { get; set; }

        /// <summary>Gets or sets bytes downloaded.</summary>
        public long BytesDownloaded { get; set; }

        /// <summary>Gets or sets sources used.</summary>
        public int SourcesUsed { get; set; }

        /// <summary>Gets or sets the download completion method.</summary>
        public string? CompletionMethod { get; set; }

        /// <summary>Gets or sets the output path.</summary>
        public string OutputPath { get; set; } = string.Empty;

        /// <summary>Gets or sets the final hash.</summary>
        public string FinalHash { get; set; } = string.Empty;

        /// <summary>Gets or sets average speed in MB/s.</summary>
        public double AverageSpeedMBps { get; set; }

        /// <summary>Gets or sets the error message.</summary>
        public string Error { get; set; } = string.Empty;
    }

    /// <summary>
    ///     Request to find sources for a specific file.
    /// </summary>
    public class FileSourceRequest
    {
        /// <summary>Gets or sets the filename.</summary>
        public string Filename { get; set; } = string.Empty;

        /// <summary>Gets or sets the file size (0 to match any size).</summary>
        public long Size { get; set; }
    }

    /// <summary>
    ///     Request for swarm download.
    /// </summary>
    public class SwarmDownloadRequest
    {
        /// <summary>Gets or sets the filename/search term (optional if using discovery DB).</summary>
        public string Filename { get; set; } = string.Empty;

        /// <summary>Gets or sets the exact file size.</summary>
        public long Size { get; set; }

        /// <summary>Gets or sets the chunk size (default 128KB).</summary>
        public int ChunkSize { get; set; } = 512 * 1024;  // 512KB default

        /// <summary>Gets or sets the search timeout in ms (default 30s). Only used if not using discovery DB.</summary>
        public int SearchTimeout { get; set; } = 30000;

        /// <summary>Gets or sets whether to skip verification (faster, but unsafe for raw Soulseek alternates).</summary>
        public bool SkipVerification { get; set; } = false;

        /// <summary>Gets or sets whether to use the pre-built discovery database instead of a fresh search (default true).</summary>
        public bool UseDiscoveryDb { get; set; } = true;
    }
}
