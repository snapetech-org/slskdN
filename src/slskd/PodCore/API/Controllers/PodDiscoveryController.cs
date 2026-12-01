// <copyright file="PodDiscoveryController.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using slskd.Common.Security;
using System.Threading;
using System.Threading.Tasks;

namespace slskd.PodCore.API.Controllers;

using Asp.Versioning;
using slskd.Core.Security;

/// <summary>
/// Pod discovery API controller.
/// </summary>
[Route("api/v{version:apiVersion}/podcore/discovery")]
[ApiVersion("0")]
[ApiController]
[Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.AdministratorOnly)]
[ValidateCsrfForCookiesOnly] // CSRF protection for cookie-based auth (exempts JWT/API key)
[FeatureGate(FeatureId.Pods)]
public class PodDiscoveryController : ControllerBase
{
    private const int MaxAnonymousQueryLength = 128;
    private const int MaxAnonymousTags = 16;
    private const int MaxAnonymousDiscoverAllLimit = 100;
    private readonly ILogger<PodDiscoveryController> _logger;
    private readonly IPodDiscoveryService _discoveryService;

    public PodDiscoveryController(
        ILogger<PodDiscoveryController> logger,
        IPodDiscoveryService discoveryService)
    {
        _logger = logger;
        _discoveryService = discoveryService;
    }

    /// <summary>
    /// Registers a pod for discovery.
    /// </summary>
    /// <param name="pod">The pod to register.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The registration result.</returns>
    [HttpPost("register")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    public async Task<IActionResult> RegisterPod([FromBody] Pod pod, CancellationToken cancellationToken = default)
    {
        if (pod != null)
        {
            pod.PodId = pod.PodId?.Trim() ?? string.Empty;
            pod.Name = pod.Name?.Trim() ?? string.Empty;
            pod.Description = pod.Description?.Trim() ?? string.Empty;
            pod.Tags = pod.Tags?
                .Select(tag => tag?.Trim() ?? string.Empty)
                .Where(tag => !string.IsNullOrWhiteSpace(tag))
                .Distinct()
                .ToList() ?? new List<string>();
        }

        if (pod == null || string.IsNullOrWhiteSpace(pod.PodId))
        {
            return BadRequest(new { error = "Valid pod with PodId is required" });
        }

        try
        {
            var result = await _discoveryService.RegisterPodAsync(pod, cancellationToken);

            if (result.Success)
            {
                _logger.LogInformation("[PodDiscovery] Registered pod {PodId} for discovery with {Count} keys", LoggingSanitizer.SanitizeExternalIdentifier(result.PodId), result.DiscoveryKeys.Count);
                return Ok(result);
            }
            else
            {
                _logger.LogWarning("[PodDiscovery] Failed to register pod {PodId}: {Error}", LoggingSanitizer.SanitizeExternalIdentifier(result.PodId), result.ErrorMessage);
                return StatusCode(500, new { error = "Failed to register pod" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodDiscovery] Error registering pod; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to register pod" });
        }
    }

    /// <summary>
    /// Unregisters a pod from discovery.
    /// </summary>
    /// <param name="podId">The pod ID to unregister.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The unregistration result.</returns>
    [HttpDelete("unregister/{podId}")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    public async Task<IActionResult> UnregisterPod(string podId, CancellationToken cancellationToken = default)
    {
        podId = podId?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(podId))
        {
            return BadRequest(new { error = "PodId is required" });
        }

        try
        {
            var result = await _discoveryService.UnregisterPodAsync(podId, cancellationToken);

            if (result.Success)
            {
                _logger.LogInformation("[PodDiscovery] Unregistered pod {PodId} from discovery", LoggingSanitizer.SanitizeExternalIdentifier(result.PodId));
                return Ok(result);
            }
            else
            {
                _logger.LogWarning("[PodDiscovery] Failed to unregister pod {PodId}: {Error}", LoggingSanitizer.SanitizeExternalIdentifier(result.PodId), result.ErrorMessage);
                return StatusCode(500, new { error = "Failed to unregister pod" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodDiscovery] Error unregistering pod {PodId}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(podId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to unregister pod" });
        }
    }

    /// <summary>
    /// Updates pod discovery information.
    /// </summary>
    /// <param name="pod">The updated pod.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The update result.</returns>
    [HttpPost("update")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    public async Task<IActionResult> UpdatePod([FromBody] Pod pod, CancellationToken cancellationToken = default)
    {
        if (pod != null)
        {
            pod.PodId = pod.PodId?.Trim() ?? string.Empty;
            pod.Name = pod.Name?.Trim() ?? string.Empty;
            pod.Description = pod.Description?.Trim() ?? string.Empty;
            pod.Tags = pod.Tags?
                .Select(tag => tag?.Trim() ?? string.Empty)
                .Where(tag => !string.IsNullOrWhiteSpace(tag))
                .Distinct()
                .ToList() ?? new List<string>();
        }

        if (pod == null || string.IsNullOrWhiteSpace(pod.PodId))
        {
            return BadRequest(new { error = "Valid pod with PodId is required" });
        }

        try
        {
            var result = await _discoveryService.UpdatePodAsync(pod, cancellationToken);

            if (result.Success)
            {
                _logger.LogInformation("[PodDiscovery] Updated pod {PodId} discovery information", LoggingSanitizer.SanitizeExternalIdentifier(result.PodId));
                return Ok(result);
            }
            else
            {
                _logger.LogWarning("[PodDiscovery] Failed to update pod {PodId}: {Error}", LoggingSanitizer.SanitizeExternalIdentifier(result.PodId), result.ErrorMessage);
                return StatusCode(500, new { error = "Failed to update pod discovery" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodDiscovery] Error updating pod discovery; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to update pod discovery" });
        }
    }

    /// <summary>
    /// Discovers pods by name.
    /// </summary>
    /// <param name="name">The pod name to search for.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Matching pods.</returns>
    [HttpGet("name/{name}")]
    [AllowAnonymous]
    public async Task<IActionResult> DiscoverPodsByName(string name, CancellationToken cancellationToken = default)
    {
        name = name?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name) || name.Length > MaxAnonymousQueryLength)
        {
            return BadRequest(new { error = "Name is required and must be within length limits" });
        }

        try
        {
            var result = await _discoveryService.DiscoverPodsByNameAsync(name, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodDiscovery] Error discovering pods by name: {Name}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(name), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to discover pods by name" });
        }
    }

    /// <summary>
    /// Discovers pods by tag.
    /// </summary>
    /// <param name="tag">The tag to search for.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Pods with the specified tag.</returns>
    [HttpGet("tag/{tag}")]
    [AllowAnonymous]
    public async Task<IActionResult> DiscoverPodsByTag(string tag, CancellationToken cancellationToken = default)
    {
        tag = tag?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(tag) || tag.Length > MaxAnonymousQueryLength)
        {
            return BadRequest(new { error = "Tag is required and must be within length limits" });
        }

        try
        {
            var result = await _discoveryService.DiscoverPodsByTagAsync(tag, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodDiscovery] Error discovering pods by tag: {Tag}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(tag), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to discover pods by tag" });
        }
    }

    /// <summary>
    /// Discovers pods by multiple tags.
    /// </summary>
    /// <param name="tags">Comma-separated list of tags.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Pods matching all tags.</returns>
    [HttpGet("tags/{tags}")]
    [AllowAnonymous]
    public async Task<IActionResult> DiscoverPodsByTags(string tags, CancellationToken cancellationToken = default)
    {
        tags = tags?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(tags) || tags.Length > MaxAnonymousQueryLength * MaxAnonymousTags)
        {
            return BadRequest(new { error = "Tags are required and must be within length limits" });
        }

        try
        {
            var tagList = tags
                .Split(',')
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct()
                .ToList();

            if (tagList.Count == 0 || tagList.Count > MaxAnonymousTags || tagList.Any(tag => tag.Length > MaxAnonymousQueryLength))
            {
                return BadRequest(new { error = "At least one non-empty tag is required and tag count/length limits must be respected" });
            }

            var result = await _discoveryService.DiscoverPodsByTagsAsync(tagList, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodDiscovery] Error discovering pods by tags: {Tags}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(tags), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to discover pods by tags" });
        }
    }

    /// <summary>
    /// Gets a general list of discoverable pods.
    /// </summary>
    /// <param name="limit">Maximum number of pods to return (default: 50).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A sample of discoverable pods.</returns>
    [HttpGet("all")]
    [AllowAnonymous]
    public async Task<IActionResult> DiscoverAllPods([FromQuery] int limit = 50, CancellationToken cancellationToken = default)
    {
        if (limit <= 0 || limit > MaxAnonymousDiscoverAllLimit)
        {
            return BadRequest(new { error = $"Limit must be between 1 and {MaxAnonymousDiscoverAllLimit}" });
        }

        try
        {
            var result = await _discoveryService.DiscoverAllPodsAsync(limit, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodDiscovery] Error discovering all pods; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to discover pods" });
        }
    }

    /// <summary>
    /// Discovers pods by content ID.
    /// </summary>
    /// <param name="contentId">The content ID to search for.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Pods associated with the content.</returns>
    [HttpGet("content/{*contentId}")]
    public async Task<IActionResult> DiscoverPodsByContent(string contentId, CancellationToken cancellationToken = default)
    {
        contentId = contentId?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(contentId))
        {
            return BadRequest(new { error = "ContentId is required" });
        }

        try
        {
            var result = await _discoveryService.DiscoverPodsByContentAsync(contentId, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodDiscovery] Error discovering pods by content: {ContentId}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(contentId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to discover pods by content" });
        }
    }

    /// <summary>
    /// Gets pod discovery statistics.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Discovery statistics.</returns>
    [HttpGet("stats")]
    public async Task<IActionResult> GetDiscoveryStats(CancellationToken cancellationToken = default)
    {
        try
        {
            var stats = await _discoveryService.GetStatsAsync(cancellationToken);
            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodDiscovery] Error getting discovery stats; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to get discovery statistics" });
        }
    }

    /// <summary>
    /// Refreshes pod discovery entries.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The refresh result.</returns>
    [HttpPost("refresh")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    public async Task<IActionResult> RefreshDiscovery(CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await _discoveryService.RefreshDiscoveryAsync(cancellationToken);
            _logger.LogInformation("[PodDiscovery] Refresh discovery completed: success={Success}, republished={Republished}",
                result.Success, result.WasRepublished);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodDiscovery] Error refreshing discovery; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to refresh discovery" });
        }
    }
}
