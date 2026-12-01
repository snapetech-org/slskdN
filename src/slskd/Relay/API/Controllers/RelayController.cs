// <copyright file="RelayController.cs" company="slskd Team">
//     Copyright (c) slskd Team. All rights reserved.
//
//     This program is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Affero General Public License as published
//     by the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//
//     This program is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Affero General Public License for more details.
//
//     You should have received a copy of the GNU Affero General Public License
//     along with this program.  If not, see https://www.gnu.org/licenses/.
// </copyright>

// <copyright file="RelayController.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
using Microsoft.Extensions.Options;

namespace slskd.Relay
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Text;
    using System.Threading.Tasks;
    using Asp.Versioning;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.WebUtilities;
    using Microsoft.Net.Http.Headers;
    using Serilog;
    using slskd.Common.Security;
    using slskd.Core.Security;
    using slskd.Shares;
    using slskd.Streaming;

    /// <summary>
    ///     Relay.
    /// </summary>
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("0")]
    [ApiController]
    [ValidateCsrfForCookiesOnly] // CSRF protection for cookie-based auth (exempts JWT/API key)
    public class RelayController : ControllerBase
    {
        private const long ONE_GIBIBYTE = 1L * 1024L * 1024L * 1024L; // 1073741824
        private const long ONE_TEBIBYTE = 1024L * ONE_GIBIBYTE; // 1099511627776
        private const long MaxShareUploadBytes = ONE_GIBIBYTE;

        /// <summary>
        ///     Initializes a new instance of the <see cref="RelayController"/> class.
        /// </summary>
        /// <param name="relayService"></param>
        /// <param name="shareRepository">The share repository for content moderation checks.</param>
        /// <param name="optionsMonitor">The options monitor.</param>
        /// <param name="optionsAtStartup">The startup options snapshot.</param>
        /// <param name="contentLocator">The optional content locator used for moderation checks.</param>
        public RelayController(
            IRelayService relayService,
            IShareRepository shareRepository,
            IOptionsMonitor<Options> optionsMonitor,
            OptionsAtStartup optionsAtStartup,
            IContentLocator? contentLocator = null)
        {
            Relay = relayService;
            ShareRepository = shareRepository;
            OptionsMonitor = optionsMonitor;
            OptionsAtStartup = optionsAtStartup;
            ContentLocator = contentLocator;
        }

        private ILogger Log { get; } = Serilog.Log.ForContext<RelayController>();
        private IRelayService Relay { get; }
        private IShareRepository ShareRepository { get; }
        private OptionsAtStartup OptionsAtStartup { get; }
        private RelayMode OperationMode => OptionsAtStartup.Relay.Mode.ToEnum<RelayMode>();
        private IOptionsMonitor<Options> OptionsMonitor { get; }
        private IContentLocator? ContentLocator { get; }

        private static string GetAgentFileToken(string agentName) => GetAgentLogId(agentName).Replace("agent:", string.Empty, StringComparison.Ordinal);

        private static string GetAgentLogId(string agentName)
        {
            if (string.IsNullOrWhiteSpace(agentName))
            {
                return "agent:unknown";
            }

            var digest = SHA256.HashData(Encoding.UTF8.GetBytes(agentName));
            return $"agent:{Convert.ToHexString(digest.AsSpan(0, 6)).ToLowerInvariant()}";
        }

        private static string GetRelayTokenLogId(Guid token)
        {
            var digest = SHA256.HashData(Encoding.UTF8.GetBytes(token.ToString()));
            return $"relay-token:{Convert.ToHexString(digest.AsSpan(0, 6)).ToLowerInvariant()}";
        }

        /// <summary>
        ///     Connects to the configured controller.
        /// </summary>
        /// <returns></returns>
        [HttpPut("agent")]
        [Authorize(Policy = AuthPolicy.JwtOnly, Roles = AuthRole.AdministratorOnly)]
        public async Task<IActionResult> Connect()
        {
            if (!OptionsAtStartup.Relay.Enabled || !new[] { RelayMode.Agent, RelayMode.Debug }.Contains(OperationMode))
            {
                return Forbid();
            }

            await Relay.Client.StartAsync();
            return Ok();
        }

        /// <summary>
        ///     Disconnects from the connected controller.
        /// </summary>
        /// <returns></returns>
        [HttpDelete("agent")]
        [Authorize(Policy = AuthPolicy.JwtOnly, Roles = AuthRole.AdministratorOnly)]
        public async Task<IActionResult> Disconnect()
        {
            if (!OptionsAtStartup.Relay.Enabled || !new[] { RelayMode.Agent, RelayMode.Debug }.Contains(OperationMode))
            {
                return Forbid();
            }

            await Relay.Client.StopAsync();
            return NoContent();
        }

        /// <summary>
        ///     Downloads a file from the connected controller.
        /// </summary>
        /// <param name="token">The unique identifier for the request.</param>
        /// <returns></returns>
        [HttpGet("controller/downloads/{token}")]
        [Authorize(Policy = AuthPolicy.ApiKeyOnly, Roles = AuthRole.Any)]
        public Task<IActionResult> DownloadFile([FromRoute] string token)
        {
            if (!OptionsAtStartup.Relay.Enabled || !new[] { RelayMode.Controller, RelayMode.Debug }.Contains(OperationMode))
            {
                return Task.FromResult<IActionResult>(Forbid());
            }

            token = token?.Trim() ?? string.Empty;
            if (!Guid.TryParse(token, out var guid))
            {
                return Task.FromResult<IActionResult>(BadRequest("Token is not in a valid format"));
            }

            var agentName = Request.Headers["X-Relay-Agent"].FirstOrDefault()?.Trim();
            var credential = Request.Headers["X-Relay-Credential"].FirstOrDefault()?.Trim();

            if (string.IsNullOrEmpty(credential))
            {
                return Task.FromResult<IActionResult>(Unauthorized());
            }

            Log.Information("Handling file download for token {Token} from a caller claiming to be agent {Agent}", GetRelayTokenLogId(guid), GetAgentLogId(agentName ?? string.Empty));

            // note: the token remains valid after the validation attempt, unlike most other endpoints.
            // this is done to support retries
            if (!Relay.TryValidateFileDownloadCredential(token: guid, credential, out var validatedAgentName, out var validatedFilename))
            {
                Log.Warning("Failed to authenticate relay download token {Token} from a caller claiming to be agent {Agent}", GetRelayTokenLogId(guid), GetAgentLogId(agentName ?? string.Empty));
                return Task.FromResult<IActionResult>(Unauthorized());
            }

            var sourceFile = PathGuard.NormalizeAndValidate(validatedFilename, OptionsMonitor.CurrentValue.Directories.Downloads);
            if (sourceFile == null)
            {
                Log.Warning("[SECURITY] Blocked relay download outside downloads root | Filename={Filename}", validatedFilename);
                return Task.FromResult<IActionResult>(BadRequest("Invalid filename"));
            }

            var relativeFilename = Path.GetRelativePath(OptionsMonitor.CurrentValue.Directories.Downloads, sourceFile);

            // H-MCP01: Check if content is advertisable before serving via relay
            // Use ListContentItemsForFile to check all content items associated with this file
            var contentItems = ShareRepository.ListContentItemsForFile(relativeFilename);
            if (contentItems.Any())
            {
                // If any content items exist, at least one must be advertisable
                var hasAdvertisable = contentItems.Any(item => item.IsAdvertisable);
                if (!hasAdvertisable)
                {
                    Log.Warning(
                        "[SECURITY] MCP blocked relay download | Filename={Filename} | Reason=Content not advertisable",
                        validatedFilename);
                    return Task.FromResult<IActionResult>(Unauthorized());
                }
            }

            Log.Information("Agent {Agent} authenticated for relay token {Token}. Sending file {Filename}", GetAgentLogId(validatedAgentName), GetRelayTokenLogId(guid), validatedFilename);

            return Task.FromResult<IActionResult>(PhysicalFile(sourceFile, "application/octet-stream"));
        }

        /// <summary>
        ///     Uploads a file to the connected controller.
        /// </summary>
        /// <param name="token">The unique identifier for the request.</param>
        /// <returns></returns>
        [HttpPost("controller/files/{token}")]
        [RequestSizeLimit(10L * ONE_TEBIBYTE)]
        [RequestFormLimits(MultipartBodyLengthLimit = 10L * ONE_TEBIBYTE)]
        [DisableFormValueModelBinding]
        [Authorize(Policy = AuthPolicy.ApiKeyOnly, Roles = AuthRole.ReadWriteOrAdministrator)]
        public async Task<IActionResult> UploadFile(string token)
        {
            if (!OptionsAtStartup.Relay.Enabled || !new[] { RelayMode.Controller, RelayMode.Debug }.Contains(OperationMode))
            {
                return Forbid();
            }

            token = token?.Trim() ?? string.Empty;
            if (!Guid.TryParse(token, out var guid))
            {
                return BadRequest("Token is not in a valid format");
            }

            if (!Request.HasFormContentType
                || !MediaTypeHeaderValue.TryParse(Request.ContentType, out var mediaTypeHeader)
                || string.IsNullOrEmpty(mediaTypeHeader.Boundary.Value))
            {
                return new UnsupportedMediaTypeResult();
            }

            var agentName = Request.Headers["X-Relay-Agent"].FirstOrDefault()?.Trim();
            var credential = Request.Headers["X-Relay-Credential"].FirstOrDefault()?.Trim();

            if (string.IsNullOrEmpty(credential))
            {
                return Unauthorized();
            }

            Stream? stream = null;
            string filename = string.Empty;

            try
            {
                try
                {
                    // note: while the actual HTTP request is the same as the one we use for uploading shares, we handle it
                    // differently so that we can capture the stream 'in flight' and avoid any buffering. resist the urge to
                    // refactor one or the other to make them match!
                    var boundary = HeaderUtilities.RemoveQuotes(mediaTypeHeader.Boundary).Value;
                    if (string.IsNullOrWhiteSpace(boundary))
                    {
                        throw new ArgumentException("Upload boundary is null or empty");
                    }

                    var reader = new MultipartReader(boundary, Request.Body);
                    var fileSection = await reader.ReadNextSectionAsync();
                    if (fileSection == null || fileSection.ContentDisposition == null)
                    {
                        throw new ArgumentException("Upload file section is missing");
                    }

                    var contentDisposition = ContentDispositionHeaderValue.Parse(fileSection.ContentDisposition);
                    filename = contentDisposition.FileName.Value ?? string.Empty;
                    stream = fileSection.Body;

                    if (string.IsNullOrEmpty(filename))
                    {
                        throw new ArgumentException("Upload filename is null or empty");
                    }

                    if (stream == null || !stream.CanRead)
                    {
                        throw new ArgumentException("Unable to obtain stream from request");
                    }
                }
                catch (Exception ex)
                {
                    Log.Warning("Failed to handle file upload for relay token {Token} from a caller claiming to be agent {Agent}", GetRelayTokenLogId(guid), GetAgentLogId(agentName ?? string.Empty));
                    Log.Debug(ex, "Failed to handle file upload");

                    return BadRequest();
                }

                Log.Information("Handling file upload of {Filename} for relay token {Token} from a caller claiming to be agent {Agent}", filename, GetRelayTokenLogId(guid), GetAgentLogId(agentName ?? string.Empty));

                // agents must encrypt the Id they were given in the request with the secret they share with the controller, and
                // provide the encrypted value as the credential with the request. the validation below verifies a bunch of
                // things, including that the encrypted value matches the expected value. the goal here is to ensure that the
                // caller is the same caller that received the request, and that the caller knows the shared secret.
                if (!Relay.TryValidateFileStreamResponseCredential(token: guid, filename: filename, credential: credential, out var validatedAgentName))
                {
                    Log.Warning("Failed to authenticate relay upload token {Token} from a caller claiming to be agent {Agent}", GetRelayTokenLogId(guid), GetAgentLogId(agentName ?? string.Empty));
                    return Unauthorized();
                }

                // H-MCP01: Check if filename indicates acceptable content before relay upload
                // Note: Full moderation happens at destination, but we can do basic filename checks
                if (string.IsNullOrEmpty(filename) || filename.Contains("..") || Path.GetInvalidFileNameChars().Any(c => filename.Contains(c)))
                {
                    Log.Warning(
                        "[SECURITY] MCP blocked relay upload | Filename={Filename} | Reason=Invalid filename",
                        filename);
                    return BadRequest("Invalid filename");
                }

                Log.Information("Agent {Agent} authenticated for relay token {Token}. Forwarding file stream for {Filename}", GetAgentLogId(validatedAgentName), GetRelayTokenLogId(guid), filename);

                // pass the stream back to the relay service, which will in turn pass it to the upload service, and use it to
                // feed data into the remote upload. await this call, it will complete when the upload is complete, one way or the other.
                await Relay.HandleFileStreamResponseAsync(validatedAgentName, id: guid, stream);

                Log.Information("File upload of {Filename} for relay token {Token} from agent {Agent} complete", filename, GetRelayTokenLogId(guid), GetAgentLogId(validatedAgentName));
                return Ok();
            }
            finally
            {
                stream?.TryDispose();
            }
        }

        /// <summary>
        ///     Uploads share information to the connected controller.
        /// </summary>
        /// <param name="token">The unique identifier for the request.</param>
        /// <returns></returns>
        [HttpPost("controller/shares/{token}")]
        [RequestSizeLimit(MaxShareUploadBytes)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxShareUploadBytes)]
        [Authorize(Policy = AuthPolicy.ApiKeyOnly, Roles = AuthRole.ReadWriteOrAdministrator)]
        public async Task<IActionResult> UploadShares(string token)
        {
            if (!OptionsAtStartup.Relay.Enabled || !new[] { RelayMode.Controller, RelayMode.Debug }.Contains(OperationMode))
            {
                return Forbid();
            }

            token = token?.Trim() ?? string.Empty;
            if (!Guid.TryParse(token, out var guid))
            {
                return BadRequest("Token is not a valid Guid");
            }

            if (!Request.HasFormContentType
                || !MediaTypeHeaderValue.TryParse(Request.ContentType, out var mediaTypeHeader)
                || string.IsNullOrEmpty(mediaTypeHeader.Boundary.Value))
            {
                return new UnsupportedMediaTypeResult();
            }

            var agentName = Request.Headers["X-Relay-Agent"].FirstOrDefault()?.Trim();
            var credential = Request.Headers["X-Relay-Credential"].FirstOrDefault()?.Trim();

            if (string.IsNullOrEmpty(credential))
            {
                return Unauthorized();
            }

            Log.Information("Handling share upload for relay token {Token} from a caller claiming to be agent {Agent}", GetRelayTokenLogId(guid), GetAgentLogId(agentName ?? string.Empty));

            if (!Relay.TryValidateShareUploadCredential(token: guid, credential, out var validatedAgentName))
            {
                Log.Warning("Failed to authenticate share upload from caller claiming to be agent {Agent} using relay token {Token}", GetAgentLogId(agentName ?? string.Empty), GetRelayTokenLogId(guid));
                return Unauthorized();
            }

            IEnumerable<Share> shares;
            IFormFile database;

            try
            {
                shares = Request.Form["shares"].ToString().FromJson<IEnumerable<Share>>() ?? Array.Empty<Share>();
                database = Request.Form.Files[0];
            }
            catch (Exception ex)
            {
                Log.Warning("Failed to handle share upload from caller claiming to be agent {Agent}", GetAgentLogId(agentName ?? string.Empty));
                Log.Debug(ex, "Failed to handle share upload");
                return BadRequest();
            }

            Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Program.AppName));
            var temp = Path.Combine(Path.GetTempPath(), Program.AppName, $"share_{GetAgentFileToken(validatedAgentName)}_{Path.GetRandomFileName()}.db");

            try
            {
                Log.Information("Agent {Agent} authenticated for relay token {Token}. Beginning download of shares to a temporary file", GetAgentLogId(validatedAgentName), GetRelayTokenLogId(guid));

                var sw = new Stopwatch();
                sw.Start();

                using var outputStream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write);
                using var inputStream = database.OpenReadStream();

                await inputStream.CopyToAsync(outputStream);

                sw.Stop();

                Log.Information("Download of shares from {Agent} for relay token {Token} complete ({Size} in {Duration}ms)", GetAgentLogId(validatedAgentName), GetRelayTokenLogId(guid), ((double)inputStream.Length).SizeSuffix(), sw.ElapsedMilliseconds);

                await Relay.HandleShareUploadAsync(validatedAgentName, id: guid, shares, temp);

                return Ok();
            }
            catch (ShareValidationException ex)
            {
                Log.Warning(ex, "Share upload validation failed for agent {Agent}", GetAgentLogId(validatedAgentName));
                return BadRequest("Share upload validation failed");
            }
            finally
            {
                try
                {
                    System.IO.File.Delete(temp);
                    System.IO.File.Delete(temp + "-wal");
                    System.IO.File.Delete(temp + "-shm");
                }
                catch (Exception ex)
                {
                    Log.Debug(ex, "Failed to remove temporary share upload file: {Message}", ex.Message);
                }
            }
        }

        /// <summary>
        ///     Streams content by ContentId through relay agents (Phase 5: relay streaming fallback).
        ///     Resolves ContentId to filename, then uses existing relay file streaming.
        /// </summary>
        /// <param name="contentId">Content identifier to stream.</param>
        /// <param name="agentName">Agent name to request the file from.</param>
        /// <param name="token">Optional token for authentication.</param>
        /// <returns>File stream result.</returns>
        [HttpGet("streams/{contentId}")]
        [ProducesResponseType(typeof(FileStreamResult), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(503)]
        [Authorize(Policy = AuthPolicy.Any)]
        public async Task<IActionResult> StreamContent(string contentId, [FromQuery] string? agentName, [FromQuery] string? token)
        {
            if (!OptionsAtStartup.Relay.Enabled || !OptionsMonitor.CurrentValue.Feature.StreamingRelayFallback)
            {
                return StatusCode(503, "Relay streaming fallback is not enabled");
            }

            if (!new[] { RelayMode.Controller, RelayMode.Debug }.Contains(OperationMode))
            {
                return Forbid();
            }

            if (ContentLocator == null)
            {
                Log.Warning("[RelayStreams] ContentLocator not available");
                return StatusCode(503, "Content locator not available");
            }

            contentId = contentId?.Trim() ?? string.Empty;
            agentName = string.IsNullOrWhiteSpace(agentName) ? null : agentName.Trim();
            token = string.IsNullOrWhiteSpace(token) ? null : token.Trim();

            if (string.IsNullOrWhiteSpace(contentId))
            {
                return BadRequest("contentId is required");
            }

            // Resolve ContentId to filename
            var resolved = ContentLocator.Resolve(contentId, HttpContext.RequestAborted);
            if (resolved == null)
            {
                Log.Debug("[RelayStreams] ContentId {ContentId} not found", LoggingSanitizer.SanitizeExternalIdentifier(contentId));
                return NotFound();
            }

            // Extract filename from absolute path (get relative path from share)
            var filename = resolved.AbsolutePath;
            var shareRepo = ShareRepository;
            var contentItem = shareRepo.FindContentItem(contentId);
            if (contentItem.HasValue)
            {
                var fileInfo = shareRepo.FindFileInfo(contentItem.Value.MaskedFilename);
                if (!string.IsNullOrEmpty(fileInfo.Filename))
                {
                    // Use the masked filename for relay (virtual path)
                    filename = contentItem.Value.MaskedFilename;
                }
            }

            if (string.IsNullOrEmpty(agentName))
            {
                return BadRequest("agentName query parameter is required");
            }

            if (Relay.RegisteredAgents == null || !Relay.RegisteredAgents.Any(a => a.Name == agentName))
            {
                return NotFound("Agent is not registered");
            }

            var id = Guid.NewGuid();
            try
            {
                // Use existing relay file streaming mechanism
                var stream = await Relay.GetFileStreamAsync(agentName, filename, startOffset: 0, id, timeout: 30000, HttpContext.RequestAborted);

                Log.Information("[RelayStreams] Streaming content {ContentId} (filename: {Filename}) from agent {Agent}", LoggingSanitizer.SanitizeExternalIdentifier(contentId), filename, LoggingSanitizer.SanitizeExternalIdentifier(agentName));

                return File(stream, resolved.ContentType, enableRangeProcessing: true);
            }
            catch (TimeoutException ex)
            {
                Log.Warning(ex, "[RelayStreams] Timeout streaming {ContentId} from {Agent}", LoggingSanitizer.SanitizeExternalIdentifier(contentId), LoggingSanitizer.SanitizeExternalIdentifier(agentName));
                return StatusCode(504, "Gateway timeout");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "[RelayStreams] Failed to stream {ContentId} from {Agent}", LoggingSanitizer.SanitizeExternalIdentifier(contentId), LoggingSanitizer.SanitizeExternalIdentifier(agentName));
                return StatusCode(500, "Failed to stream content");
            }
        }
    }
}
