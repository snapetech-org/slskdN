// <copyright file="PodJoinLeaveController.cs" company="slskdN Team">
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
/// Pod join/leave operations API controller.
/// </summary>
[Route("api/v{version:apiVersion}/podcore/membership")]
[ApiVersion("0")]
[ApiController]
[Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.AdministratorOnly)]
[ValidateCsrfForCookiesOnly] // CSRF protection for cookie-based auth (exempts JWT/API key)
[FeatureGate(FeatureId.Pods)]
public class PodJoinLeaveController : ControllerBase
{
    private readonly ILogger<PodJoinLeaveController> _logger;
    private readonly IPodJoinLeaveService _joinLeaveService;

    public PodJoinLeaveController(
        ILogger<PodJoinLeaveController> logger,
        IPodJoinLeaveService joinLeaveService)
    {
        _logger = logger;
        _joinLeaveService = joinLeaveService;
    }

    /// <summary>
    /// Submits a signed join request to a pod.
    /// </summary>
    /// <param name="joinRequest">The signed join request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The join result.</returns>
    [HttpPost("join")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    public async Task<IActionResult> RequestJoin([FromBody] PodJoinRequest joinRequest, CancellationToken cancellationToken = default)
    {
        if (joinRequest == null)
        {
            return BadRequest(new { error = "Valid join request with PodId and PeerId is required" });
        }

        joinRequest = joinRequest with
        {
            PodId = joinRequest.PodId?.Trim() ?? string.Empty,
            PeerId = joinRequest.PeerId?.Trim() ?? string.Empty,
            RequestedRole = joinRequest.RequestedRole?.Trim() ?? string.Empty,
            PublicKey = joinRequest.PublicKey?.Trim() ?? string.Empty,
            Signature = joinRequest.Signature?.Trim() ?? string.Empty,
            Message = string.IsNullOrWhiteSpace(joinRequest.Message) ? null : joinRequest.Message.Trim(),
            Nonce = string.IsNullOrWhiteSpace(joinRequest.Nonce) ? null : joinRequest.Nonce.Trim()
        };

        if (string.IsNullOrWhiteSpace(joinRequest.PodId) || string.IsNullOrWhiteSpace(joinRequest.PeerId))
        {
            return BadRequest(new { error = "Valid join request with PodId and PeerId is required" });
        }

        try
        {
            var result = await _joinLeaveService.RequestJoinAsync(joinRequest, cancellationToken);

            if (result.Success)
            {
                _logger.LogInformation("[PodJoinLeave] Join request submitted for {PeerId} to join {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(result.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(result.PodId));
                return Ok(result);
            }
            else
            {
                _logger.LogWarning("[PodJoinLeave] Join request failed for {PeerId} to {PodId}: {Error}", LoggingSanitizer.SanitizeExternalIdentifier(result.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(result.PodId), result.ErrorMessage);
                return BadRequest(new { error = "Join request could not be processed" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodJoinLeave] Error processing join request; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to process join request" });
        }
    }

    /// <summary>
    /// Accepts or rejects a pending join request.
    /// </summary>
    /// <param name="acceptance">The signed acceptance.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The acceptance result.</returns>
    [HttpPost("join/accept")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    public async Task<IActionResult> AcceptJoin([FromBody] PodJoinAcceptance acceptance, CancellationToken cancellationToken = default)
    {
        if (acceptance == null)
        {
            return BadRequest(new { error = "Valid acceptance with PodId and PeerId is required" });
        }

        acceptance = acceptance with
        {
            PodId = acceptance.PodId?.Trim() ?? string.Empty,
            PeerId = acceptance.PeerId?.Trim() ?? string.Empty,
            AcceptedRole = acceptance.AcceptedRole?.Trim() ?? string.Empty,
            AcceptorPeerId = acceptance.AcceptorPeerId?.Trim() ?? string.Empty,
            AcceptorPublicKey = acceptance.AcceptorPublicKey?.Trim() ?? string.Empty,
            Signature = acceptance.Signature?.Trim() ?? string.Empty,
            Message = string.IsNullOrWhiteSpace(acceptance.Message) ? null : acceptance.Message.Trim()
        };

        if (string.IsNullOrWhiteSpace(acceptance.PodId) || string.IsNullOrWhiteSpace(acceptance.PeerId))
        {
            return BadRequest(new { error = "Valid acceptance with PodId and PeerId is required" });
        }

        try
        {
            var result = await _joinLeaveService.ProcessJoinAcceptanceAsync(acceptance, cancellationToken);

            if (result.Success)
            {
                _logger.LogInformation("[PodJoinLeave] Join acceptance processed for {PeerId} in {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(result.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(result.PodId));
                return Ok(result);
            }
            else
            {
                _logger.LogWarning("[PodJoinLeave] Join acceptance failed for {PeerId} in {PodId}: {Error}", LoggingSanitizer.SanitizeExternalIdentifier(result.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(result.PodId), result.ErrorMessage);
                return BadRequest(new { error = "Join acceptance could not be processed" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodJoinLeave] Error processing join acceptance; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to process join acceptance" });
        }
    }

    /// <summary>
    /// Submits a signed leave request from a pod.
    /// </summary>
    /// <param name="leaveRequest">The signed leave request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The leave result.</returns>
    [HttpPost("leave")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    public async Task<IActionResult> RequestLeave([FromBody] PodLeaveRequest leaveRequest, CancellationToken cancellationToken = default)
    {
        if (leaveRequest == null)
        {
            return BadRequest(new { error = "Valid leave request with PodId and PeerId is required" });
        }

        leaveRequest = leaveRequest with
        {
            PodId = leaveRequest.PodId?.Trim() ?? string.Empty,
            PeerId = leaveRequest.PeerId?.Trim() ?? string.Empty,
            PublicKey = leaveRequest.PublicKey?.Trim() ?? string.Empty,
            Signature = leaveRequest.Signature?.Trim() ?? string.Empty,
            Message = string.IsNullOrWhiteSpace(leaveRequest.Message) ? null : leaveRequest.Message.Trim()
        };

        if (string.IsNullOrWhiteSpace(leaveRequest.PodId) || string.IsNullOrWhiteSpace(leaveRequest.PeerId))
        {
            return BadRequest(new { error = "Valid leave request with PodId and PeerId is required" });
        }

        try
        {
            var result = await _joinLeaveService.RequestLeaveAsync(leaveRequest, cancellationToken);

            if (result.Success)
            {
                _logger.LogInformation("[PodJoinLeave] Leave request submitted for {PeerId} from {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(result.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(result.PodId));
                return Ok(result);
            }
            else
            {
                _logger.LogWarning("[PodJoinLeave] Leave request failed for {PeerId} from {PodId}: {Error}", LoggingSanitizer.SanitizeExternalIdentifier(result.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(result.PodId), result.ErrorMessage);
                return BadRequest(new { error = "Leave request could not be processed" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodJoinLeave] Error processing leave request; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to process leave request" });
        }
    }

    /// <summary>
    /// Accepts a pending leave request.
    /// </summary>
    /// <param name="acceptance">The signed acceptance.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The acceptance result.</returns>
    [HttpPost("leave/accept")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    public async Task<IActionResult> AcceptLeave([FromBody] PodLeaveAcceptance acceptance, CancellationToken cancellationToken = default)
    {
        if (acceptance == null)
        {
            return BadRequest(new { error = "Valid acceptance with PodId and PeerId is required" });
        }

        acceptance = acceptance with
        {
            PodId = acceptance.PodId?.Trim() ?? string.Empty,
            PeerId = acceptance.PeerId?.Trim() ?? string.Empty,
            AcceptorPeerId = acceptance.AcceptorPeerId?.Trim() ?? string.Empty,
            AcceptorPublicKey = acceptance.AcceptorPublicKey?.Trim() ?? string.Empty,
            Signature = acceptance.Signature?.Trim() ?? string.Empty,
            Message = string.IsNullOrWhiteSpace(acceptance.Message) ? null : acceptance.Message.Trim()
        };

        if (string.IsNullOrWhiteSpace(acceptance.PodId) || string.IsNullOrWhiteSpace(acceptance.PeerId))
        {
            return BadRequest(new { error = "Valid acceptance with PodId and PeerId is required" });
        }

        try
        {
            var result = await _joinLeaveService.ProcessLeaveAcceptanceAsync(acceptance, cancellationToken);

            if (result.Success)
            {
                _logger.LogInformation("[PodJoinLeave] Leave acceptance processed for {PeerId} from {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(result.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(result.PodId));
                return Ok(result);
            }
            else
            {
                _logger.LogWarning("[PodJoinLeave] Leave acceptance failed for {PeerId} from {PodId}: {Error}", LoggingSanitizer.SanitizeExternalIdentifier(result.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(result.PodId), result.ErrorMessage);
                return BadRequest(new { error = "Leave acceptance could not be processed" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodJoinLeave] Error processing leave acceptance; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to process leave acceptance" });
        }
    }

    /// <summary>
    /// Gets pending join requests for a pod.
    /// </summary>
    /// <param name="podId">The pod ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Pending join requests.</returns>
    [HttpGet("join/pending/{podId}")]
    public async Task<IActionResult> GetPendingJoinRequests(string podId, CancellationToken cancellationToken = default)
    {
        podId = podId?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(podId))
        {
            return BadRequest(new { error = "PodId is required" });
        }

        try
        {
            var requests = await _joinLeaveService.GetPendingJoinRequestsAsync(podId, cancellationToken);
            return Ok(new { pendingJoinRequests = requests });
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodJoinLeave] Error getting pending join requests for {PodId}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(podId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to get pending join requests" });
        }
    }

    /// <summary>
    /// Gets pending leave requests for a pod.
    /// </summary>
    /// <param name="podId">The pod ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Pending leave requests.</returns>
    [HttpGet("leave/pending/{podId}")]
    public async Task<IActionResult> GetPendingLeaveRequests(string podId, CancellationToken cancellationToken = default)
    {
        podId = podId?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(podId))
        {
            return BadRequest(new { error = "PodId is required" });
        }

        try
        {
            var requests = await _joinLeaveService.GetPendingLeaveRequestsAsync(podId, cancellationToken);
            return Ok(new { pendingLeaveRequests = requests });
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodJoinLeave] Error getting pending leave requests for {PodId}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(podId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to get pending leave requests" });
        }
    }

    /// <summary>
    /// Cancels a pending join request.
    /// </summary>
    /// <param name="podId">The pod ID.</param>
    /// <param name="peerId">The peer ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The cancellation result.</returns>
    [HttpDelete("join/{podId}/{peerId}")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    public async Task<IActionResult> CancelJoinRequest(string podId, string peerId, CancellationToken cancellationToken = default)
    {
        podId = podId?.Trim() ?? string.Empty;
        peerId = peerId?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(podId) || string.IsNullOrWhiteSpace(peerId))
        {
            return BadRequest(new { error = "PodId and PeerId are required" });
        }

        try
        {
            var cancelled = await _joinLeaveService.CancelJoinRequestAsync(podId, peerId, cancellationToken);

            if (cancelled)
            {
                _logger.LogInformation("[PodJoinLeave] Cancelled join request for {PeerId} from {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(peerId), LoggingSanitizer.SanitizeExternalIdentifier(podId));
                return Ok(new { cancelled = true });
            }
            else
            {
                return NotFound(new { error = "No pending join request found" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodJoinLeave] Error cancelling join request for {PeerId} from {PodId}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(peerId), LoggingSanitizer.SanitizeExternalIdentifier(podId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to cancel join request" });
        }
    }

    /// <summary>
    /// Cancels a pending leave request.
    /// </summary>
    /// <param name="podId">The pod ID.</param>
    /// <param name="peerId">The peer ID.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The cancellation result.</returns>
    [HttpDelete("leave/{podId}/{peerId}")]
    [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
    public async Task<IActionResult> CancelLeaveRequest(string podId, string peerId, CancellationToken cancellationToken = default)
    {
        podId = podId?.Trim() ?? string.Empty;
        peerId = peerId?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(podId) || string.IsNullOrWhiteSpace(peerId))
        {
            return BadRequest(new { error = "PodId and PeerId are required" });
        }

        try
        {
            var cancelled = await _joinLeaveService.CancelLeaveRequestAsync(podId, peerId, cancellationToken);

            if (cancelled)
            {
                _logger.LogInformation("[PodJoinLeave] Cancelled leave request for {PeerId} from {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(peerId), LoggingSanitizer.SanitizeExternalIdentifier(podId));
                return Ok(new { cancelled = true });
            }
            else
            {
                return NotFound(new { error = "No pending leave request found" });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodJoinLeave] Error cancelling leave request for {PeerId} from {PodId}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(peerId), LoggingSanitizer.SanitizeExternalIdentifier(podId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return StatusCode(500, new { error = "Failed to cancel leave request" });
        }
    }
}
