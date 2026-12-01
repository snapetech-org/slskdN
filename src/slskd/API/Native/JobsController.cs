// <copyright file="JobsController.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.API.Native;

using System.Collections.Generic;
using System.Text.Json.Serialization;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using slskd.Common.Security;
using slskd.Core.Security;
using slskd.Integrations.MusicBrainz;
using slskd.Jobs;

/// <summary>
/// Provides slskdn-native job management API.
/// </summary>
[ApiController]
[Route("api/jobs")]
[Route("api/v{version:apiVersion}/jobs")]
[ApiVersion("0")]
[Produces("application/json")]
[ValidateCsrfForCookiesOnly] // CSRF protection for cookie-based auth (exempts JWT/API key)
public class JobsController : ControllerBase
{
    private readonly IDiscographyJobService discographyJobService;
    private readonly ILabelCrateJobService labelCrateJobService;
    private readonly IMusicBrainzClient musicBrainzClient;
    private readonly IJobServiceWithList? jobServiceList;
    private readonly ILogger<JobsController> logger;

    public JobsController(
        IDiscographyJobService discographyJobService,
        ILabelCrateJobService labelCrateJobService,
        IMusicBrainzClient musicBrainzClient,
        ILogger<JobsController> logger,
        IJobServiceWithList? jobServiceList = null)
    {
        this.discographyJobService = discographyJobService;
        this.labelCrateJobService = labelCrateJobService;
        this.musicBrainzClient = musicBrainzClient;
        this.jobServiceList = jobServiceList;
        this.logger = logger;
    }

    /// <summary>
    /// Create a MusicBrainz release download job.
    /// </summary>
    /// <returns>The created job identifier and pending status.</returns>
    [HttpPost("mb-release")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    [Authorize(Policy = AuthPolicy.Any)]
    public async Task<IActionResult> CreateMbReleaseJob(
        [FromBody] MbReleaseJobRequest request,
        CancellationToken cancellationToken)
    {
        if (request == null)
        {
            return BadRequest("Request is required");
        }

        var releaseId = request.MbReleaseId?.Trim() ?? string.Empty;
        var targetDir = string.IsNullOrWhiteSpace(request.TargetDir) ? string.Empty : request.TargetDir.Trim();

        if (string.IsNullOrWhiteSpace(releaseId))
        {
            return BadRequest("mb_release_id is required");
        }

        logger.LogInformation("Creating MB release job for {ReleaseId}", LoggingSanitizer.SanitizeExternalIdentifier(releaseId));

        var release = await musicBrainzClient.GetReleaseAsync(releaseId, cancellationToken);
        if (release == null || string.IsNullOrWhiteSpace(release.MusicBrainzArtistId))
        {
            return NotFound("Unable to resolve release into a SongID-ready MusicBrainz target.");
        }

        var jobId = await discographyJobService.CreateJobAsync(
            new DiscographyJobRequest
            {
                ArtistId = release.MusicBrainzArtistId,
                Profile = DiscographyProfile.AllReleases,
                TargetDirectory = targetDir,
                ReleaseIds = new List<string> { releaseId },
            },
            cancellationToken);

        return Ok(new
        {
            job_id = jobId,
            status = "pending",
        });
    }

    /// <summary>
    /// Create a discography download job.
    /// </summary>
    /// <returns>The created job identifier and pending status.</returns>
    [HttpPost("discography")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    [Authorize(Policy = AuthPolicy.Any)]
    public async Task<IActionResult> CreateDiscographyJob(
        [FromBody] DiscographyJobRequest request,
        CancellationToken cancellationToken)
    {
        if (request == null)
        {
            return BadRequest("Request is required");
        }

        request.ArtistId = request.ArtistId?.Trim() ?? string.Empty;
        request.TargetDirectory = request.TargetDirectory?.Trim() ?? string.Empty;
        request.ReleaseIds = request.ReleaseIds?
            .Select(id => id?.Trim() ?? string.Empty)
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (string.IsNullOrWhiteSpace(request.ArtistId))
        {
            return BadRequest("artist_id is required");
        }

        logger.LogInformation("Creating discography job for {ArtistId}", LoggingSanitizer.SanitizeExternalIdentifier(request.ArtistId));

        var jobId = await discographyJobService.CreateJobAsync(request, cancellationToken);

        return Ok(new
        {
            job_id = jobId,
            status = "pending",
        });
    }

    /// <summary>
    /// Create a label crate download job.
    /// </summary>
    /// <returns>The created job identifier and pending status.</returns>
    [HttpPost("label-crate")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    [Authorize(Policy = AuthPolicy.Any)]
    public async Task<IActionResult> CreateLabelCrateJob(
        [FromBody] LabelCrateJobRequest request,
        CancellationToken cancellationToken)
    {
        if (request == null)
        {
            return BadRequest("Request is required");
        }

        request.LabelId = string.IsNullOrWhiteSpace(request.LabelId) ? null : request.LabelId.Trim();
        request.LabelName = string.IsNullOrWhiteSpace(request.LabelName) ? null : request.LabelName.Trim();

        if (string.IsNullOrWhiteSpace(request.LabelId) && string.IsNullOrWhiteSpace(request.LabelName))
        {
            return BadRequest("label_id or label_name is required");
        }

        logger.LogInformation("Creating label crate job for {Label}", LoggingSanitizer.SanitizeExternalIdentifier(request.LabelName ?? request.LabelId));

        var jobId = await labelCrateJobService.CreateJobAsync(request, cancellationToken);

        return Ok(new
        {
            job_id = jobId,
            status = "pending",
        });
    }

    /// <summary>
    /// Get all jobs with optional filtering, pagination, and sorting (T-1410).
    /// </summary>
    /// <returns>The filtered, sorted, and paginated job list.</returns>
    [HttpGet]
    [Authorize(Policy = AuthPolicy.Any)]
    public async Task<IActionResult> GetJobs(
        [FromQuery] string? type,
        [FromQuery] string? status,
        [FromQuery] int? limit,
        [FromQuery] int? offset,
        [FromQuery] string? sortBy,
        [FromQuery] string? sortOrder,
        CancellationToken cancellationToken)
    {
        type = string.IsNullOrWhiteSpace(type) ? null : type.Trim();
        status = string.IsNullOrWhiteSpace(status) ? null : status.Trim();
        sortBy = string.IsNullOrWhiteSpace(sortBy) ? null : sortBy.Trim();
        sortOrder = string.IsNullOrWhiteSpace(sortOrder) ? null : sortOrder.Trim();

        logger.LogDebug("Getting jobs with filters: type={Type}, status={Status}, limit={Limit}, offset={Offset}, sortBy={SortBy}, sortOrder={SortOrder}",
            LoggingSanitizer.SanitizeExternalIdentifier(type), LoggingSanitizer.SanitizeExternalIdentifier(status), limit, offset, LoggingSanitizer.SanitizeExternalIdentifier(sortBy), LoggingSanitizer.SanitizeExternalIdentifier(sortOrder));

        var effectiveOffset = Math.Max(0, offset ?? 0);
        var effectiveLimit = limit > 0 ? Math.Min(limit.Value, 100) : 100; // Default limit 100, max reasonable
        var sortOrderLower = (sortOrder ?? "asc").ToLowerInvariant();
        var descending = sortOrderLower == "desc" || sortOrderLower == "descending";
        var page = jobServiceList == null
            ? new JobListPage(Array.Empty<JobListItem>(), 0)
            : await jobServiceList.GetJobListPageAsync(
                type,
                status,
                effectiveLimit,
                effectiveOffset,
                sortBy,
                descending,
                cancellationToken).ConfigureAwait(false);
        var jobs = page.Items.Select(job => new
        {
            id = job.Id,
            type = job.Type,
            status = job.Status,
            created_at = job.CreatedAt,
            progress = new
            {
                releases_total = job.TotalReleases,
                releases_done = job.CompletedReleases,
                releases_failed = job.FailedReleases,
            },
        }).ToList();

        return Ok(new
        {
            jobs,
            total = page.Total,
            limit = effectiveLimit,
            offset = effectiveOffset,
            has_more = (effectiveOffset + effectiveLimit) < page.Total,
        });
    }

    /// <summary>
    /// Get a single job by ID.
    /// </summary>
    /// <returns>The requested job details when found.</returns>
    [HttpGet("{id}")]
    [Authorize(Policy = AuthPolicy.Any)]
    public async Task<IActionResult> GetJob(
        string id,
        CancellationToken cancellationToken)
    {
        id = id?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(id))
        {
            return BadRequest();
        }

        logger.LogDebug("Getting job: {JobId}", LoggingSanitizer.SanitizeExternalIdentifier(id));

        // Try discography job first
        var discographyJob = await discographyJobService.GetJobAsync(id, cancellationToken);
        if (discographyJob != null)
        {
            return Ok(new
            {
                id = discographyJob.JobId,
                type = "discography",
                status = MapStatus(discographyJob.Status),
                spec = new
                {
                    artist_id = discographyJob.ArtistId,
                    profile = discographyJob.Profile.ToString(),
                    target_dir = discographyJob.TargetDirectory,
                },
                progress = new
                {
                    releases_total = discographyJob.TotalReleases,
                    releases_done = discographyJob.CompletedReleases,
                    releases_failed = discographyJob.FailedReleases,
                },
                created_at = discographyJob.CreatedAt,
            });
        }

        // Try label crate job
        var labelCrateJob = await labelCrateJobService.GetJobAsync(id, cancellationToken);
        if (labelCrateJob != null)
        {
            return Ok(new
            {
                id = labelCrateJob.JobId,
                type = "label_crate",
                status = MapStatus(labelCrateJob.Status),
                spec = new
                {
                    label_name = labelCrateJob.LabelName,
                },
                progress = new
                {
                    releases_total = labelCrateJob.TotalReleases,
                    releases_done = labelCrateJob.CompletedReleases,
                    releases_failed = labelCrateJob.FailedReleases,
                },
                created_at = labelCrateJob.CreatedAt,
            });
        }

        return NotFound();
    }

    private static string MapStatus(JobStatus status)
    {
        return status switch
        {
            JobStatus.Pending => "pending",
            JobStatus.Running => "running",
            JobStatus.Completed => "completed",
            JobStatus.Failed => "failed",
            _ => "unknown",
        };
    }
}

public record MbReleaseJobRequest(
    [property: JsonPropertyName("mb_release_id")] string MbReleaseId,
    [property: JsonPropertyName("target_dir")] string TargetDir,
    [property: JsonPropertyName("tracks")] string Tracks = "all",
    [property: JsonPropertyName("constraints")] JobConstraints? Constraints = null);

public record JobConstraints(
    [property: JsonPropertyName("preferred_codecs")] string[]? PreferredCodecs = null,
    [property: JsonPropertyName("allow_lossy")] bool AllowLossy = false,
    [property: JsonPropertyName("prefer_canonical")] bool PreferCanonical = true,
    [property: JsonPropertyName("use_overlay")] bool UseOverlay = true);

/// <summary>
/// Provides bounded combined job-list pages.
/// </summary>
public interface IJobServiceWithList
{
    Task<JobListPage> GetJobListPageAsync(
        string? type,
        string? status,
        int limit,
        int offset,
        string? sortBy,
        bool descending,
        CancellationToken cancellationToken = default);
}
