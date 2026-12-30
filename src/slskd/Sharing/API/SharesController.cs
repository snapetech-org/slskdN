// <copyright file="SharesController.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Sharing.API;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using slskd.Common.Security;
using slskd.Core.Security;
using slskd.Sharing;
using slskd.Transfers.Downloads;
using Soulseek;

/// <summary>Share-grant CRUD, token, and manifest. "Shares" = grants of a collection to a user/group. Requires Feature.CollectionsSharing (or Streaming for manifest with token).</summary>
[ApiController]
[ApiVersion("0")]
[Route("api/v{version:apiVersion}/share-grants")]
[ValidateCsrfForCookiesOnly]
[Produces("application/json")]
[Consumes("application/json")]
public class SharesController : ControllerBase
{
    private const long MaxBackfillHttpDownloadBytes = 512L * 1024L * 1024L;
    private static readonly TimeSpan MaxShareTokenLifetime = TimeSpan.FromDays(30);

    private readonly ISharingService _sharing;
    private readonly IShareTokenService _tokens;
    private readonly ILogger<SharesController> _log;
    private readonly IOptionsMonitor<slskd.Options> _options;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ISoulseekClient? _soulseekClient;
    private readonly slskd.Shares.IShareService? _shareService;
    private readonly slskd.Transfers.Downloads.IDownloadService? _downloadService;
    private readonly ShareGrantAnnouncementService? _announcementService;

    public SharesController(ISharingService sharing, IShareTokenService tokens, ILogger<SharesController> log, IOptionsMonitor<slskd.Options> options, IHttpClientFactory httpClientFactory, ISoulseekClient? soulseekClient = null, slskd.Shares.IShareService? shareService = null, slskd.Transfers.Downloads.IDownloadService? downloadService = null, ShareGrantAnnouncementService? announcementService = null)
    {
        _sharing = sharing;
        _tokens = tokens;
        _log = log;
        _options = options;
        _httpClientFactory = httpClientFactory;
        _soulseekClient = soulseekClient;
        _shareService = shareService;
        _downloadService = downloadService;
        _announcementService = announcementService;
    }

    private string? GetCurrentUserId() => AuthenticatedWebUserId.Resolve(User);

    private bool CollectionsEnabled => _options.CurrentValue.Feature.CollectionsSharing;

    [HttpGet]
    [Authorize(Policy = AuthPolicy.Any)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType(typeof(List<ShareGrant>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        if (!CollectionsEnabled) return NotFound();
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null) return Forbid();

        var list = await _sharing.GetShareGrantsAccessibleByUserAsync(currentUserId, ct);
        return Ok(list);
    }

    /// <summary>
    /// Gets share grants for a collection owned by the current user. This is the "outgoing shares" view (owner perspective).
    /// </summary>
    [HttpGet("by-collection/{collectionId}")]
    [Authorize(Policy = AuthPolicy.Any)]
    [ProducesResponseType(typeof(List<ShareGrant>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetByCollection([FromRoute] Guid collectionId, CancellationToken ct)
    {
        if (!CollectionsEnabled) return NotFound();
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null) return Forbid();
        var c = await _sharing.GetCollectionAsync(collectionId, ct);
        if (c == null || c.OwnerUserId != currentUserId) return NotFound();
        var list = await _sharing.GetShareGrantsByCollectionAsync(collectionId, ct);
        return Ok(list.ToList());
    }

    [HttpGet("{id}")]
    [Authorize(Policy = AuthPolicy.Any)]
    [ProducesResponseType(typeof(ShareGrant), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Get([FromRoute] Guid id, CancellationToken ct)
    {
        if (!CollectionsEnabled) return NotFound();
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null) return Forbid();
        var g = await _sharing.GetAccessibleShareGrantAsync(id, currentUserId, ct);
        if (g == null) return NotFound();
        return Ok(g);
    }

    [HttpPost]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    [ProducesResponseType(typeof(ShareGrant), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Create([FromBody, Required] CreateShareGrantRequest req, CancellationToken ct)
    {
        if (!CollectionsEnabled) return NotFound();
        if (req == null)
            return BadRequest(new Microsoft.AspNetCore.Mvc.ProblemDetails { Status = 400, Title = "Request is required.", Detail = "Request is required." });
        if (req.CollectionId == default)
            return BadRequest(new Microsoft.AspNetCore.Mvc.ProblemDetails { Status = 400, Title = "CollectionId is required.", Detail = "CollectionId is required." });
        if (string.IsNullOrWhiteSpace(req.AudienceType) || string.IsNullOrWhiteSpace(req.AudienceId))
            return BadRequest(new Microsoft.AspNetCore.Mvc.ProblemDetails { Status = 400, Title = "AudienceType and AudienceId are required.", Detail = "AudienceType and AudienceId are required." });
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null) return Forbid();
        var c = await _sharing.GetCollectionAsync(req.CollectionId, ct);
        if (c == null || c.OwnerUserId != currentUserId) return NotFound();
        var g = new ShareGrant
        {
            CollectionId = req.CollectionId,
            AudienceType = req.AudienceType.Trim(),
            AudienceId = req.AudienceId.Trim(),
            AudiencePeerId = string.IsNullOrWhiteSpace(req.AudiencePeerId) ? null : req.AudiencePeerId.Trim(),
            AllowStream = req.AllowStream,
            AllowDownload = req.AllowDownload,
            AllowReshare = req.AllowReshare,
            ExpiryUtc = req.ExpiryUtc,
            MaxConcurrentStreams = req.MaxConcurrentStreams <= 0 ? 1 : req.MaxConcurrentStreams,
            MaxBitrateKbps = req.MaxBitrateKbps,
        };
        var created = await _sharing.CreateShareGrantAsync(g, ct);

        // Best-effort cross-node discovery: announce incoming share to recipients via PM with token + owner endpoint
        if (_soulseekClient == null)
        {
            _log.LogWarning("[ShareGrantAnnounce] Soulseek client not available; cannot announce share {ShareId}", created.Id);
        }

        _ = TaskObservation.Observe(
            Task.Run(async () =>
            {
                try
                {
                    await AnnounceShareGrantAsync(created, currentUserId, CancellationToken.None).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    _log.LogWarning(ex, "[ShareGrantAnnounce] Announcement task failed for share {ShareId}", created.Id);
                }
            }, CancellationToken.None),
            ex => _log.LogWarning(ex, "[ShareGrantAnnounce] Unobserved announcement task failure for share {ShareId}", created.Id));

        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    private async Task AnnounceShareGrantAsync(ShareGrant created, string ownerUserId, CancellationToken ct)
    {
        if (_soulseekClient == null) return;

        var configuredEndpoint = _options.CurrentValue.Sharing.ExternalEndpoint;
        var ownerEndpoint = string.IsNullOrWhiteSpace(configuredEndpoint)
            ? null
            : configuredEndpoint.TrimEnd('/');

        var token = await _sharing.CreateTokenAsync(created.Id, TimeSpan.FromDays(7), ct).ConfigureAwait(false);
        var collection = await _sharing.GetCollectionAsync(created.CollectionId, ct).ConfigureAwait(false);
        var items = await _sharing.GetCollectionItemsAsync(created.CollectionId, ct).ConfigureAwait(false);

        var recipients = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (string.Equals(created.AudienceType, AudienceTypes.User, StringComparison.OrdinalIgnoreCase))
        {
            if (!string.IsNullOrWhiteSpace(created.AudienceId)) recipients.Add(created.AudienceId);
        }
        else if (string.Equals(created.AudienceType, AudienceTypes.ShareGroup, StringComparison.OrdinalIgnoreCase))
        {
            if (Guid.TryParse(created.AudienceId, out var groupId))
            {
                var members = await _sharing.GetShareGroupMembersAsync(groupId, ct).ConfigureAwait(false);
                foreach (var m in members.Where(x => !string.IsNullOrWhiteSpace(x)))
                {
                    recipients.Add(m);
                }
            }
        }

        recipients.Remove(ownerUserId);

        if (recipients.Count == 0)
        {
            _log.LogInformation("[ShareGrantAnnounce] No recipients for share {ShareId}", created.Id);
            return;
        }

        if (ownerEndpoint == null)
        {
            _log.LogWarning("[ShareGrantAnnounce] Sharing.ExternalEndpoint is not configured; recipients will not be able to stream this share over HTTP");
        }

        foreach (var recipient in recipients)
        {
            var msg = new ShareGrantAnnouncement
            {
                ShareGrantId = created.Id,
                CollectionId = created.CollectionId,
                CollectionTitle = collection?.Title,
                CollectionDescription = collection?.Description,
                CollectionType = collection?.Type,
                OwnerUserId = ownerUserId,
                OwnerEndpoint = ownerEndpoint,
                Token = token,
                RecipientUserId = recipient,
                AllowStream = created.AllowStream,
                AllowDownload = created.AllowDownload,
                AllowReshare = created.AllowReshare,
                ExpiryUtc = created.ExpiryUtc,
                MaxConcurrentStreams = created.MaxConcurrentStreams,
                MaxBitrateKbps = created.MaxBitrateKbps,
                Items = items.Select(i => new ShareGrantAnnouncementItem
                {
                    Ordinal = i.Ordinal,
                    ContentId = i.ContentId,
                    MediaKind = i.MediaKind,
                }).ToList(),
            };

            var payload = JsonSerializer.Serialize(msg);
            try
            {
                await _soulseekClient.SendPrivateMessageAsync(recipient, $"SHAREGRANT:{payload}", ct).ConfigureAwait(false);
                _log?.LogInformation("[ShareGrantAnnounce] Sent SHAREGRANT {ShareId} to {Recipient}", created.Id, LoggingSanitizer.SanitizeExternalIdentifier(recipient));
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _log?.LogWarning(ex, "[ShareGrantAnnounce] Failed to send SHAREGRANT {ShareId} to {Recipient}", created.Id, LoggingSanitizer.SanitizeExternalIdentifier(recipient));
            }
        }
    }

    [HttpPut("{id}")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody, Required] UpdateShareGrantRequest req, CancellationToken ct)
    {
        if (!CollectionsEnabled) return NotFound();
        if (req == null) return BadRequest();
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null) return Forbid();
        var g = await _sharing.GetShareGrantAsync(id, ct);
        if (g == null) return NotFound();
        var c = await _sharing.GetCollectionAsync(g.CollectionId, ct);
        if (c == null || c.OwnerUserId != currentUserId) return NotFound();
        if (req.AllowStream != null) g.AllowStream = req.AllowStream.Value;
        if (req.AllowDownload != null) g.AllowDownload = req.AllowDownload.Value;
        if (req.AllowReshare != null) g.AllowReshare = req.AllowReshare.Value;
        if (req.ExpiryUtc != null) g.ExpiryUtc = req.ExpiryUtc;
        if (req.MaxConcurrentStreams != null) g.MaxConcurrentStreams = req.MaxConcurrentStreams.Value <= 0 ? 1 : req.MaxConcurrentStreams.Value;
        if (req.MaxBitrateKbps != null) g.MaxBitrateKbps = req.MaxBitrateKbps;
        await _sharing.UpdateShareGrantAsync(g, ct);
        return Ok(g);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct)
    {
        if (!CollectionsEnabled) return NotFound();
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null) return Forbid();
        var g = await _sharing.GetShareGrantAsync(id, ct);
        if (g == null) return NotFound();
        var c = await _sharing.GetCollectionAsync(g.CollectionId, ct);
        if (c == null || c.OwnerUserId != currentUserId) return NotFound();
        await _sharing.DeleteShareGrantAsync(id, ct);
        return NoContent();
    }

    /// <summary>Ingest a share-grant announcement directly (E2E only).</summary>
    [HttpPost("announce")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Announce([FromBody] ShareGrantAnnouncement req, CancellationToken ct)
    {
        if (Environment.GetEnvironmentVariable("SLSKDN_E2E_SHARE_ANNOUNCE") != "1")
        {
            return NotFound();
        }

        if (!CollectionsEnabled) return NotFound();
        if (_announcementService == null) return StatusCode(500, "Announcement service not available.");
        if (req == null) return BadRequest("Announcement request is required.");
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null) return Forbid();
        req.RecipientUserId = req.RecipientUserId?.Trim();
        req.OwnerUserId = req.OwnerUserId?.Trim();
        req.OwnerEndpoint = req.OwnerEndpoint?.Trim();
        req.Token = req.Token?.Trim();

        if (req.ShareGrantId == Guid.Empty || req.CollectionId == Guid.Empty || string.IsNullOrWhiteSpace(req.RecipientUserId))
        {
            return BadRequest("ShareGrantId, CollectionId, and RecipientUserId are required.");
        }

        await _announcementService.IngestForWebAccountAsync(req, currentUserId, ct).ConfigureAwait(false);
        return Ok();
    }

    /// <summary>Create a share token for this grant. Caller must own the collection. Requires Sharing:TokenSigningKey.</summary>
    [HttpPost("{id}/token")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    [ProducesResponseType(typeof(TokenResponse), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> CreateToken([FromRoute] Guid id, [FromBody] CreateTokenRequest req, CancellationToken ct)
    {
        if (!CollectionsEnabled) return NotFound();
        req ??= new CreateTokenRequest();
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null) return Forbid();
        var g = await _sharing.GetShareGrantAsync(id, ct);
        if (g == null) return NotFound();
        var c = await _sharing.GetCollectionAsync(g.CollectionId, ct);
        if (c == null || c.OwnerUserId != currentUserId) return NotFound();
        var expiresIn = req.ExpiresInSeconds.HasValue && req.ExpiresInSeconds.Value > 0
            ? TimeSpan.FromSeconds(req.ExpiresInSeconds.Value)
            : TimeSpan.FromHours(24);
        if (expiresIn > MaxShareTokenLifetime)
        {
            return BadRequest($"Token lifetime cannot exceed {(int)MaxShareTokenLifetime.TotalDays} days.");
        }

        try
        {
            var token = await _sharing.CreateTokenAsync(id, expiresIn, ct);
            return Ok(new TokenResponse { Token = token, ExpiresInSeconds = (int)expiresIn.TotalSeconds });
        }
        catch (InvalidOperationException)
        {
            return BadRequest("Token signing is not configured (Sharing:TokenSigningKey).");
        }
    }

    /// <summary>Get manifest. Auth: normal (requires Authorize) or ?token= or Authorization: Bearer. If AllowStream=false, streamUrl is omitted.</summary>
    [HttpGet("{id}/manifest")]
    [ProducesResponseType(typeof(ShareManifestDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetManifest([FromRoute] Guid id, [FromQuery] string? token, CancellationToken ct)
    {
        var collectionsOrStreaming = CollectionsEnabled || _options.CurrentValue.Feature.Streaming;
        if (!collectionsOrStreaming) return NotFound();

        string? tokenForStream = string.IsNullOrWhiteSpace(token) ? null : token.Trim();

        // Prefer a share token passed in a header so the secret stays out of the URL (and therefore out of
        // browser history, proxy logs, and our access logs). The web UI uses the dedicated X-Share-Token
        // header (its axios client overwrites Authorization with the session JWT); non-UI clients may use
        // Authorization: Bearer share:<token>. The mandatory share: prefix disambiguates a share token from
        // a JWT so a JWT is never treated as a share token.
        if (tokenForStream is null)
        {
            var xShareToken = Request.Headers["X-Share-Token"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(xShareToken))
            {
                tokenForStream = xShareToken.Trim();
            }
            else
            {
                var authHeader = Request.Headers.Authorization.FirstOrDefault();
                if (authHeader != null && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    var value = authHeader.Substring("Bearer ".Length).Trim();
                    if (value.StartsWith("share:", StringComparison.OrdinalIgnoreCase))
                    {
                        var headerToken = value.Substring("share:".Length).Trim();
                        tokenForStream = string.IsNullOrEmpty(headerToken) ? null : headerToken;
                    }
                }
            }
        }

        // IMPORTANT: The web UI uses a JWT in the Authorization header. Share tokens may also be passed via query (?token=)
        // or (for non-UI clients) via Authorization: Bearer share:<share-token>. We must not treat a JWT as a share token.
        if (!string.IsNullOrEmpty(tokenForStream))
        {
            var claims = await _tokens.ValidateAsync(tokenForStream, ct);
            if (claims == null) return Unauthorized();
            if (!SecurityUtils.ConstantTimeEquals(claims.ShareId, id.ToString())) return NotFound();
            var m = await _sharing.GetManifestAsync(id, tokenForStream, null, ct);
            if (m == null) return NotFound();
            return Ok(m);
        }

        // If no query token was provided, do NOT attempt to interpret Authorization: Bearer <jwt> as a share token.
        // Authenticated users should use their normal JWT to access manifests for shares they can see.
        if (User?.Identity?.IsAuthenticated != true)
            return Unauthorized();
        var currentUserId = GetCurrentUserId();
        if (currentUserId is null) return Forbid();
        var m2 = await _sharing.GetManifestAsync(id, null, currentUserId, ct);
        if (m2 == null) return NotFound();
        return Ok(m2);
    }

    /// <summary>
    /// Backfill (download) all items from a shared collection. Requires AllowDownload policy.
    /// Supports both HTTP downloads (for cross-node shares, no Soulseek required) and Soulseek downloads (if owner is a Soulseek user).
    /// </summary>
    [HttpPost("{id}/backfill")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    [ProducesResponseType(typeof(BackfillResponse), 200)]
    [ProducesResponseType(403)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Backfill([FromRoute] Guid id, CancellationToken ct)
    {
        if (!CollectionsEnabled) return NotFound();

        var currentUserId = GetCurrentUserId();
        if (currentUserId is null) return Forbid();

        var grant = await _sharing.GetAccessibleShareGrantAsync(id, currentUserId, ct).ConfigureAwait(false);
        if (grant == null) return NotFound();

        // Check AllowDownload policy
        if (!grant.AllowDownload)
            return StatusCode(403, "Download not allowed for this share");

        // Get the collection and manifest
        var collection = await _sharing.GetCollectionAsync(grant.CollectionId, ct).ConfigureAwait(false);
        if (collection == null) return NotFound();

        var manifest = await _sharing.GetManifestAsync(id, grant.ShareToken, currentUserId, ct).ConfigureAwait(false);
        if (manifest == null || manifest.Items == null || manifest.Items.Count == 0)
            return Ok(new BackfillResponse { Enqueued = 0, Failed = 0, Message = "No items to backfill" });

        var enqueued = 0;
        var failed = 0;
        var errors = new List<string>();

        // Determine download method: HTTP (cross-node) or Soulseek (same network)
        var ownerEndpoint = grant.OwnerEndpoint;
        var ownerUsername = collection.OwnerUserId;
        var useHttpDownload = !string.IsNullOrWhiteSpace(ownerEndpoint) && !string.IsNullOrWhiteSpace(grant.ShareToken);

        if (useHttpDownload)
        {
            // HTTP download from owner's endpoint (cross-node, no Soulseek required)
            _log.LogInformation("[Backfill] Using HTTP download from {OwnerEndpoint} for {Count} items", ownerEndpoint, manifest.Items.Count);

            var downloadsDir = _options.CurrentValue.Directories.Downloads;
            if (string.IsNullOrWhiteSpace(downloadsDir) || !System.IO.Directory.Exists(downloadsDir))
            {
                return StatusCode(500, "Downloads directory not configured or does not exist");
            }

            using var publicHttpClient = _httpClientFactory.CreateClient(OutboundUriGuard.NoRedirectHttpClientName);
            publicHttpClient.Timeout = TimeSpan.FromMinutes(30);
            using var trustedPrivateHttpClient = _httpClientFactory.CreateClient(OutboundUriGuard.LocalNoRedirectHttpClientName);
            trustedPrivateHttpClient.Timeout = TimeSpan.FromMinutes(30);
            var trustedPrivateOwnerOrigins = _options.CurrentValue.Sharing.TrustedPrivateOwnerOrigins;

            foreach (var item in manifest.Items)
            {
                ct.ThrowIfCancellationRequested();

                if (string.IsNullOrWhiteSpace(item.ContentId) || string.IsNullOrWhiteSpace(item.StreamUrl))
                {
                    failed++;
                    errors.Add($"Item missing ContentId or StreamUrl");
                    continue;
                }

                string? stagingPath = null;
                try
                {
                    if (!TryBuildBackfillUri(item.StreamUrl, ownerEndpoint, out var streamUri))
                    {
                        failed++;
                        errors.Add($"Invalid download URL for {item.ContentId.Substring(0, Math.Min(16, item.ContentId.Length))}...");
                        continue;
                    }

                    var (safe, reason) = await OutboundUriGuard.CheckAsync(streamUri, ct).ConfigureAwait(false);
                    var trustedPrivateOrigin = !safe && IsTrustedPrivateOwnerOrigin(ownerEndpoint, streamUri, trustedPrivateOwnerOrigins);
                    if (!safe && !trustedPrivateOrigin)
                    {
                        _log.LogWarning("[Backfill] Blocked unsafe stream URL for {ContentId} from {Host}: {Reason}", item.ContentId, streamUri.Host, reason);
                        failed++;
                        errors.Add($"Blocked unsafe download URL for {item.ContentId.Substring(0, Math.Min(16, item.ContentId.Length))}...");
                        continue;
                    }

                    _log.LogDebug("[Backfill] Downloading {ContentId} from {Endpoint}", item.ContentId, DescribeBackfillUri(streamUri));

                    // Download file
                    using var request = new HttpRequestMessage(HttpMethod.Get, streamUri);
                    if (!string.IsNullOrWhiteSpace(grant.ShareToken))
                    {
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", grant.ShareToken);
                    }

                    var httpClient = trustedPrivateOrigin ? trustedPrivateHttpClient : publicHttpClient;
                    using var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
                    if (IsRedirect(response.StatusCode))
                    {
                        throw new InvalidOperationException("Redirects are not allowed for share backfill downloads.");
                    }

                    response.EnsureSuccessStatusCode();
                    if (response.Content.Headers.ContentLength > MaxBackfillHttpDownloadBytes)
                    {
                        throw new InvalidOperationException("Share backfill download exceeds the maximum allowed size.");
                    }

                    // Preserve the owner's real extension when present. MediaKind alone does not identify
                    // the codec, so use .bin rather than falsely labeling arbitrary audio as MP3.
                    var safeFilename = string.IsNullOrWhiteSpace(item.FileName)
                        ? $"{PathGuard.SanitizeFilename(item.ContentId)}.bin"
                        : PathGuard.SanitizeFilename(item.FileName);
                    var filename = string.IsNullOrWhiteSpace(Path.GetExtension(safeFilename))
                        ? $"{safeFilename}.bin"
                        : safeFilename;

                    // Skip paths already occupied by files or links, then open the selected path without following links.
                    var nameWithoutExtension = Path.GetFileNameWithoutExtension(filename);
                    var extension = Path.GetExtension(filename);
                    var counter = 0;
                    string filePath;
                    while (true)
                    {
                        var candidateFilename = counter == 0 ? filename : $"{nameWithoutExtension}_{counter}{extension}";
                        counter++;

                        var candidatePath = PathGuard.NormalizeAndValidate(candidateFilename, downloadsDir);
                        if (candidatePath == null || System.IO.File.Exists(candidatePath))
                        {
                            continue;
                        }

                        filePath = candidatePath;
                        break;
                    }

                    // Save to a private staging path until content-safety policy accepts the bytes.
                    stagingPath = ContentSafety.CreateStagingPath(filePath, downloadsDir);
                    System.IO.FileStream? fileStream = null;
                    try
                    {
#pragma warning disable CA2000 // The stream is disposed in finally and before failed-file cleanup.
                        fileStream = SecureFileWriter.Open(stagingPath, downloadsDir);
#pragma warning restore CA2000
                        await CopyContentToFileWithLimitAsync(response.Content, fileStream, MaxBackfillHttpDownloadBytes, ct).ConfigureAwait(false);
                    }
                    catch
                    {
                        fileStream?.Dispose();
                        fileStream = null;
                        TryDeletePartialBackfillFile(stagingPath, downloadsDir);
                        throw;
                    }
                    finally
                    {
                        fileStream?.Dispose();
                    }

                    var contentSafetyDisposition = await ContentSafety.InspectAndApplyPolicyAsync(
                        stagingPath,
                        downloadsDir,
                        downloadsDir,
                        _options.CurrentValue.Security,
                        ct,
                        _log,
                        Path.GetFileName(filePath)).ConfigureAwait(false);
                    if (contentSafetyDisposition.Rejected)
                    {
                        failed++;
                        errors.Add($"Content safety rejected {item.ContentId.Substring(0, Math.Min(16, item.ContentId.Length))}...");
                        continue;
                    }

                    try
                    {
                        ct.ThrowIfCancellationRequested();
                        ContentSafety.PublishStagedFile(stagingPath, filePath, downloadsDir);
                    }
                    catch
                    {
                        TryDeletePartialBackfillFile(stagingPath, downloadsDir);
                        throw;
                    }

                    enqueued++;
                    _log.LogInformation("[Backfill] Downloaded {ContentId} to {Path}", item.ContentId, filePath);
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    if (stagingPath != null)
                    {
                        TryDeletePartialBackfillFile(stagingPath, downloadsDir);
                    }

                    throw;
                }
                catch (Exception ex)
                {
                    if (stagingPath != null)
                    {
                        TryDeletePartialBackfillFile(stagingPath, downloadsDir);
                    }

                    _log.LogWarning(ex, "[Backfill] Failed to download {ContentId}", item.ContentId);
                    failed++;
                    errors.Add($"Failed to download {item.ContentId.Substring(0, Math.Min(16, item.ContentId.Length))}...");
                }
            }
        }
        else if (!string.IsNullOrWhiteSpace(ownerUsername) && _downloadService != null)
        {
            // Soulseek download (same network, owner is a Soulseek user)
            _log.LogInformation("[Backfill] Using Soulseek download from {Owner} for {Count} items", ownerUsername, manifest.Items.Count);

            if (_shareService == null)
                return StatusCode(503, "Share service not available");

            // Resolve each ContentId to filename and enqueue download
            var repo = _shareService.GetLocalRepository();
            var filesToDownload = new List<(string Filename, long Size)>();

            foreach (var item in manifest.Items)
            {
                if (string.IsNullOrWhiteSpace(item.ContentId))
                {
                    failed++;
                    errors.Add($"Item has no ContentId");
                    continue;
                }

                try
                {
                    // Try to resolve ContentId to masked filename (what the owner is sharing)
                    var contentItem = repo.FindContentItem(item.ContentId);
                    if (contentItem == null)
                    {
                        _log.LogDebug("[Backfill] ContentId {ContentId} not found locally, skipping", item.ContentId);
                        failed++;
                        errors.Add($"ContentId {item.ContentId.Substring(0, Math.Min(16, item.ContentId.Length))}... not found locally");
                        continue;
                    }

                    var fileInfo = repo.FindFileInfo(contentItem.Value.MaskedFilename);
                    if (string.IsNullOrEmpty(fileInfo.Filename) || fileInfo.Size <= 0)
                    {
                        failed++;
                        errors.Add($"Could not resolve filename for ContentId {item.ContentId.Substring(0, Math.Min(16, item.ContentId.Length))}...");
                        continue;
                    }

                    // Use masked filename (remote path) for download
                    filesToDownload.Add((contentItem.Value.MaskedFilename, fileInfo.Size));
                }
                catch (Exception ex)
                {
                    _log.LogWarning(ex, "[Backfill] Failed to resolve ContentId {ContentId}", item.ContentId);
                    failed++;
                    errors.Add($"Error resolving {item.ContentId.Substring(0, Math.Min(16, item.ContentId.Length))}...");
                }
            }

            // Enqueue all downloads in one batch
            if (filesToDownload.Count > 0)
            {
                try
                {
                    var (enqueuedTransfers, failedFiles) = await _downloadService.EnqueueAsync(ownerUsername, filesToDownload, ct).ConfigureAwait(false);
                    enqueued = enqueuedTransfers.Count;
                    failed += failedFiles.Count;
                    if (failedFiles.Count > 0)
                    {
                        errors.AddRange(failedFiles);
                    }
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "[Backfill] Failed to enqueue downloads from {Owner}", ownerUsername);
                    return StatusCode(500, "Failed to enqueue downloads");
                }
            }
        }
        else
        {
            return BadRequest("Cannot backfill: owner endpoint and token not available for HTTP download, and owner username or download service not available for Soulseek download");
        }

        return Ok(new BackfillResponse
        {
            Enqueued = enqueued,
            Failed = failed,
            Total = manifest.Items.Count,
            Message = failed == 0
                ? $"Successfully downloaded {enqueued} files"
                : $"Downloaded {enqueued}, failed {failed}",
            Errors = errors.Count > 0 ? errors : null,
        });
    }

    private static async Task CopyContentToFileWithLimitAsync(HttpContent content, Stream destination, long maxBytes, CancellationToken cancellationToken)
    {
        var buffer = new byte[81920];
        var total = 0L;

        await using var source = await content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        while (true)
        {
            var read = await source.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken).ConfigureAwait(false);
            if (read == 0)
            {
                return;
            }

            total += read;
            if (total > maxBytes)
            {
                throw new InvalidOperationException("Share backfill download exceeds the maximum allowed size.");
            }

            await destination.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
        }
    }

    private static string DescribeBackfillUri(Uri uri)
    {
        return $"{uri.Scheme}://{uri.Authority}{uri.AbsolutePath}";
    }

    private static bool IsRedirect(HttpStatusCode statusCode)
    {
        var code = (int)statusCode;
        return code >= 300 && code < 400;
    }

    private static bool TryBuildBackfillUri(string streamUrl, string? ownerEndpoint, out Uri uri)
    {
        if (string.IsNullOrWhiteSpace(ownerEndpoint))
        {
            uri = null!;
            return false;
        }

        if (!Uri.TryCreate(ownerEndpoint, UriKind.Absolute, out var ownerUri) ||
            (!string.Equals(ownerUri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
             !string.Equals(ownerUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)) ||
            !string.IsNullOrEmpty(ownerUri.UserInfo) ||
            !string.IsNullOrEmpty(ownerUri.Query) ||
            !string.IsNullOrEmpty(ownerUri.Fragment))
        {
            uri = null!;
            return false;
        }

        if (!Uri.TryCreate(ownerUri, streamUrl, out uri!))
        {
            return false;
        }

        return string.Equals(uri.Scheme, ownerUri.Scheme, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(uri.Authority, ownerUri.Authority, StringComparison.OrdinalIgnoreCase) &&
            string.IsNullOrEmpty(uri.UserInfo);
    }

    private static bool IsTrustedPrivateOwnerOrigin(string? ownerEndpoint, Uri streamUri, IEnumerable<string> trustedOrigins)
    {
        if (!Uri.TryCreate(ownerEndpoint, UriKind.Absolute, out var ownerUri))
        {
            return false;
        }

        foreach (var trustedOrigin in trustedOrigins)
        {
            if (!Uri.TryCreate(trustedOrigin, UriKind.Absolute, out var trustedUri))
            {
                continue;
            }

            if (string.Equals(ownerUri.Scheme, trustedUri.Scheme, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(ownerUri.IdnHost, trustedUri.IdnHost, StringComparison.OrdinalIgnoreCase) &&
                ownerUri.Port == trustedUri.Port &&
                string.Equals(streamUri.Scheme, trustedUri.Scheme, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(streamUri.IdnHost, trustedUri.IdnHost, StringComparison.OrdinalIgnoreCase) &&
                streamUri.Port == trustedUri.Port)
            {
                return true;
            }
        }

        return false;
    }

    private void TryDeletePartialBackfillFile(string filePath, string downloadsDirectory)
    {
        try
        {
            ContentSafety.DeleteStagedFile(filePath, downloadsDirectory);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _log.LogWarning(
                "[Backfill] Failed to remove staged download ({ExceptionType}, HRESULT {HResult})",
                ex.GetType().Name,
                ex.HResult);
        }
    }
}

public class CreateShareGrantRequest
{
    [Required]
    public Guid CollectionId { get; set; }

    [Required]
    public string? AudienceType { get; set; }

    [Required]
    public string? AudienceId { get; set; }

    /// <summary>Contact PeerId when AudienceType is User and audience is Contact-based (Identity &amp; Friends).</summary>
    public string? AudiencePeerId { get; set; }
    public bool AllowStream { get; set; } = true;
    public bool AllowDownload { get; set; } = true;
    public bool AllowReshare { get; set; }
    public DateTime? ExpiryUtc { get; set; }
    public int MaxConcurrentStreams { get; set; } = 1;
    public int? MaxBitrateKbps { get; set; }
}

public class UpdateShareGrantRequest
{
    public bool? AllowStream { get; set; }
    public bool? AllowDownload { get; set; }
    public bool? AllowReshare { get; set; }
    public DateTime? ExpiryUtc { get; set; }
    public int? MaxConcurrentStreams { get; set; }
    public int? MaxBitrateKbps { get; set; }
}

public class CreateTokenRequest { public int? ExpiresInSeconds { get; set; } }
public class TokenResponse { public string Token { get; set; } = string.Empty; public int ExpiresInSeconds { get; set; } }

public class BackfillResponse
{
    public int Enqueued { get; set; }
    public int Failed { get; set; }
    public int Total { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<string>? Errors { get; set; }
}
