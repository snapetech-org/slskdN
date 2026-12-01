// <copyright file="PodJoinLeaveService.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.PodCore;

using System.Collections.Concurrent;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using slskd.Common.Security;
using Microsoft.Extensions.Options;
using slskd.Mesh.Transport;

/// <summary>
/// Service for handling signed pod join and leave operations.
/// </summary>
public class PodJoinLeaveService : IPodJoinLeaveService
{
    private static readonly TimeSpan ReplayCacheTtl = TimeSpan.FromMinutes(5);
    private const string SignaturePrefix = "ed25519:";
    private const int CanonicalVersion = 1;
    private const long TimestampSkewMs = 5 * 60 * 1000;

    private readonly ILogger<PodJoinLeaveService> _logger;
    private readonly IPodService _podService;
    private readonly IPodMembershipService _membershipService;
    private readonly IPodMembershipVerifier _membershipVerifier;
    private readonly IOptionsMonitor<PodJoinOptions> _joinOptions;
    private readonly Ed25519Signer _ed25519;

    // In-memory storage for pending requests (in production, this would be persisted)
    private readonly ConcurrentDictionary<string, ConcurrentBag<PodJoinRequest>> _pendingJoinRequests = new();
    private readonly ConcurrentDictionary<string, ConcurrentBag<PodLeaveRequest>> _pendingLeaveRequests = new();

    // 6.4: replay protection when SignatureMode is Enforce. Key: PodId:PeerId:Nonce, Value: expiry.
    private readonly ConcurrentDictionary<string, DateTimeOffset> _joinReplayCache = new();

    public PodJoinLeaveService(
        ILogger<PodJoinLeaveService> logger,
        IPodService podService,
        IPodMembershipService membershipService,
        IPodMembershipVerifier membershipVerifier,
        IOptionsMonitor<PodJoinOptions> joinOptions,
        Ed25519Signer ed25519)
    {
        _logger = logger;
        _podService = podService;
        _membershipService = membershipService;
        _membershipVerifier = membershipVerifier;
        _joinOptions = joinOptions;
        _ed25519 = ed25519;
    }

    /// <inheritdoc/>
    public async Task<PodJoinResult> RequestJoinAsync(PodJoinRequest joinRequest, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("[PodJoinLeave] Processing join request for {PeerId} to join {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(joinRequest.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(joinRequest.PodId));

            // 0. 6.4: When SignatureMode is Enforce, require Nonce and enforce replay protection
            var mode = _joinOptions.CurrentValue.SignatureMode;
            if (mode == SignatureMode.Enforce)
            {
                if (string.IsNullOrWhiteSpace(joinRequest.Nonce))
                {
                    return new PodJoinResult(
                        Success: false,
                        PodId: joinRequest.PodId,
                        PeerId: joinRequest.PeerId,
                        ErrorMessage: "Nonce is required when PodCore.Join.SignatureMode is Enforce");
                }

                var replayKey = $"{joinRequest.PodId}:{joinRequest.PeerId}:{joinRequest.Nonce}";
                EvictExpiredJoinReplayEntries();
                if (!_joinReplayCache.TryAdd(replayKey, DateTimeOffset.UtcNow + ReplayCacheTtl))
                {
                    _logger.LogWarning("[PodJoinLeave] Replay rejected: duplicate Nonce for {PeerId} in {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(joinRequest.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(joinRequest.PodId));
                    return new PodJoinResult(
                        Success: false,
                        PodId: joinRequest.PodId,
                        PeerId: joinRequest.PeerId,
                        ErrorMessage: "Replay detected: nonce already used");
                }
            }

            // 1. Verify the join request signature
            if (!await VerifyJoinRequestSignatureAsync(joinRequest, cancellationToken))
            {
                _logger.LogWarning("[PodJoinLeave] Invalid signature on join request from {PeerId}", LoggingSanitizer.SanitizeExternalIdentifier(joinRequest.PeerId));
                return new PodJoinResult(
                    Success: false,
                    PodId: joinRequest.PodId,
                    PeerId: joinRequest.PeerId,
                    ErrorMessage: "Invalid join request signature");
            }

            // 2. Check if pod exists
            var pod = await _podService.GetPodAsync(joinRequest.PodId, cancellationToken);
            if (pod == null)
            {
                return new PodJoinResult(
                    Success: false,
                    PodId: joinRequest.PodId,
                    PeerId: joinRequest.PeerId,
                    ErrorMessage: "Pod not found");
            }

            // 3. Check if already a member
            var members = await _podService.GetMembersAsync(joinRequest.PodId, cancellationToken);
            if (members.Any(m => string.Equals(m.PeerId, joinRequest.PeerId, StringComparison.OrdinalIgnoreCase)))
            {
                return new PodJoinResult(
                    Success: false,
                    PodId: joinRequest.PodId,
                    PeerId: joinRequest.PeerId,
                    ErrorMessage: "Already a member of this pod");
            }

            // 4. Check if already has pending request
            var pendingRequests = _pendingJoinRequests.GetOrAdd(joinRequest.PodId, _ => new ConcurrentBag<PodJoinRequest>());
            if (pendingRequests.Any(r => string.Equals(r.PeerId, joinRequest.PeerId, StringComparison.OrdinalIgnoreCase)))
            {
                return new PodJoinResult(
                    Success: false,
                    PodId: joinRequest.PodId,
                    PeerId: joinRequest.PeerId,
                    ErrorMessage: "Pending join request already exists");
            }

            // 5. Store the pending request
            pendingRequests.Add(joinRequest);

            _logger.LogInformation("[PodJoinLeave] Join request from {PeerId} to {PodId} is now pending", LoggingSanitizer.SanitizeExternalIdentifier(joinRequest.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(joinRequest.PodId));

            return new PodJoinResult(
                Success: true,
                PodId: joinRequest.PodId,
                PeerId: joinRequest.PeerId,
                JoinRequest: joinRequest);
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodJoinLeave] Error processing join request from {PeerId} to {PodId}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(joinRequest.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(joinRequest.PodId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return new PodJoinResult(
                Success: false,
                PodId: joinRequest.PodId,
                PeerId: joinRequest.PeerId,
                ErrorMessage: "Failed to process join request");
        }
    }

    /// <inheritdoc/>
    public async Task<PodMembershipOperationResult> ProcessJoinAcceptanceAsync(PodJoinAcceptance acceptance, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("[PodJoinLeave] Processing join acceptance for {PeerId} in {PodId} by {Acceptor}", LoggingSanitizer.SanitizeExternalIdentifier(acceptance.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(acceptance.PodId), LoggingSanitizer.SanitizeExternalIdentifier(acceptance.AcceptorPeerId));

            // 1. Verify the acceptance signature
            if (!await VerifyAcceptanceSignatureAsync(acceptance, cancellationToken))
            {
                _logger.LogWarning("[PodJoinLeave] Invalid signature on join acceptance from {Acceptor}", LoggingSanitizer.SanitizeExternalIdentifier(acceptance.AcceptorPeerId));
                return new PodMembershipOperationResult(
                    Success: false,
                    PodId: acceptance.PodId,
                    PeerId: acceptance.PeerId,
                    Operation: "join_acceptance",
                    ErrorMessage: "Invalid acceptance signature");
            }

            // 2. Verify acceptor has permission (owner or mod)
            var hasPermission = await _membershipVerifier.HasRoleAsync(acceptance.PodId, acceptance.AcceptorPeerId, PodRoles.Owner, cancellationToken) ||
                               await _membershipVerifier.HasRoleAsync(acceptance.PodId, acceptance.AcceptorPeerId, PodRoles.Moderator, cancellationToken);
            if (!hasPermission)
            {
                return new PodMembershipOperationResult(
                    Success: false,
                    PodId: acceptance.PodId,
                    PeerId: acceptance.PeerId,
                    Operation: "join_acceptance",
                    ErrorMessage: "Acceptor does not have permission to accept join requests");
            }

            // 3. Find and remove the pending request
            var pendingRequests = _pendingJoinRequests.GetOrAdd(acceptance.PodId, _ => new ConcurrentBag<PodJoinRequest>());
            var request = pendingRequests.FirstOrDefault(r => string.Equals(r.PeerId, acceptance.PeerId, StringComparison.OrdinalIgnoreCase));
            if (request == null)
            {
                return new PodMembershipOperationResult(
                    Success: false,
                    PodId: acceptance.PodId,
                    PeerId: acceptance.PeerId,
                    Operation: "join_acceptance",
                    ErrorMessage: "No pending join request found");
            }

            // Remove from pending (simplified - in production would be more robust)
            var newRequests = new ConcurrentBag<PodJoinRequest>();
            foreach (var r in pendingRequests.Where(r => !string.Equals(r.PeerId, acceptance.PeerId, StringComparison.OrdinalIgnoreCase)))
            {
                newRequests.Add(r);
            }

            _pendingJoinRequests[acceptance.PodId] = newRequests;

            // 4. Add member to pod
            var newMember = new PodMember
            {
                PeerId = acceptance.PeerId,
                Role = acceptance.AcceptedRole,
                IsBanned = false,
                PublicKey = request.PublicKey
            };

            var joinResult = await _podService.JoinAsync(acceptance.PodId, newMember, cancellationToken);
            if (!joinResult)
            {
                return new PodMembershipOperationResult(
                    Success: false,
                    PodId: acceptance.PodId,
                    PeerId: acceptance.PeerId,
                    Operation: "join_acceptance",
                    ErrorMessage: "Failed to add member to pod");
            }

            // 5. Publish signed membership record
            var membershipResult = await _membershipService.PublishMembershipAsync(acceptance.PodId, newMember, cancellationToken);
            if (!membershipResult.Success)
            {
                _logger.LogWarning("[PodJoinLeave] Failed to publish membership record for {PeerId} in {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(acceptance.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(acceptance.PodId));

                // Note: Member was added but DHT publication failed - this is not a fatal error
            }

            _logger.LogInformation("[PodJoinLeave] Successfully accepted {PeerId} as {Role} in {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(acceptance.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(acceptance.AcceptedRole), LoggingSanitizer.SanitizeExternalIdentifier(acceptance.PodId));

            return new PodMembershipOperationResult(
                Success: true,
                PodId: acceptance.PodId,
                PeerId: acceptance.PeerId,
                Operation: "join_acceptance",
                Request: request,
                Response: acceptance);
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodJoinLeave] Error processing join acceptance for {PeerId} in {PodId}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(acceptance.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(acceptance.PodId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return new PodMembershipOperationResult(
                Success: false,
                PodId: acceptance.PodId,
                PeerId: acceptance.PeerId,
                Operation: "join_acceptance",
                ErrorMessage: "Failed to process join acceptance");
        }
    }

    /// <inheritdoc/>
    public async Task<PodLeaveResult> RequestLeaveAsync(PodLeaveRequest leaveRequest, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("[PodJoinLeave] Processing leave request from {PeerId} leaving {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(leaveRequest.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(leaveRequest.PodId));

            // 1. Verify the leave request signature
            if (!await VerifyLeaveRequestSignatureAsync(leaveRequest, cancellationToken))
            {
                _logger.LogWarning("[PodJoinLeave] Invalid signature on leave request from {PeerId}", LoggingSanitizer.SanitizeExternalIdentifier(leaveRequest.PeerId));
                return new PodLeaveResult(
                    Success: false,
                    PodId: leaveRequest.PodId,
                    PeerId: leaveRequest.PeerId,
                    ErrorMessage: "Invalid leave request signature");
            }

            // 2. Check if actually a member
            var members = await _podService.GetMembersAsync(leaveRequest.PodId, cancellationToken);
            if (!members.Any(m => string.Equals(m.PeerId, leaveRequest.PeerId, StringComparison.OrdinalIgnoreCase)))
            {
                return new PodLeaveResult(
                    Success: false,
                    PodId: leaveRequest.PodId,
                    PeerId: leaveRequest.PeerId,
                    ErrorMessage: "Not a member of this pod");
            }

            // 3. For regular members, process immediately
            // For owners/mods, require acceptance
            var member = members.First(m => string.Equals(m.PeerId, leaveRequest.PeerId, StringComparison.OrdinalIgnoreCase));
            if (member.Role == PodRoles.Member)
            {
                // Regular member can leave immediately
                var leaveResult = await _podService.LeaveAsync(leaveRequest.PodId, leaveRequest.PeerId, cancellationToken);
                if (!leaveResult)
                {
                    return new PodLeaveResult(
                        Success: false,
                        PodId: leaveRequest.PodId,
                        PeerId: leaveRequest.PeerId,
                        ErrorMessage: "Failed to remove member from pod");
                }

                // Remove membership record from DHT
                await _membershipService.RemoveMembershipAsync(leaveRequest.PodId, leaveRequest.PeerId, cancellationToken);

                _logger.LogInformation("[PodJoinLeave] {PeerId} left {PodId} successfully", LoggingSanitizer.SanitizeExternalIdentifier(leaveRequest.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(leaveRequest.PodId));

                return new PodLeaveResult(
                    Success: true,
                    PodId: leaveRequest.PodId,
                    PeerId: leaveRequest.PeerId,
                    LeaveRequest: leaveRequest);
            }
            else
            {
                // Owner/mod leave requires acceptance - store as pending
                var pendingRequests = _pendingLeaveRequests.GetOrAdd(leaveRequest.PodId, _ => new ConcurrentBag<PodLeaveRequest>());
                if (pendingRequests.Any(r => string.Equals(r.PeerId, leaveRequest.PeerId, StringComparison.OrdinalIgnoreCase)))
                {
                    return new PodLeaveResult(
                        Success: false,
                        PodId: leaveRequest.PodId,
                        PeerId: leaveRequest.PeerId,
                        ErrorMessage: "Pending leave request already exists");
                }

                pendingRequests.Add(leaveRequest);

                _logger.LogInformation("[PodJoinLeave] Leave request from {Role} {PeerId} in {PodId} is now pending", member.Role, LoggingSanitizer.SanitizeExternalIdentifier(leaveRequest.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(leaveRequest.PodId));

                return new PodLeaveResult(
                    Success: true,
                    PodId: leaveRequest.PodId,
                    PeerId: leaveRequest.PeerId,
                    LeaveRequest: leaveRequest);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodJoinLeave] Error processing leave request from {PeerId} in {PodId}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(leaveRequest.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(leaveRequest.PodId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return new PodLeaveResult(
                Success: false,
                PodId: leaveRequest.PodId,
                PeerId: leaveRequest.PeerId,
                ErrorMessage: "Failed to process leave request");
        }
    }

    /// <inheritdoc/>
    public async Task<PodMembershipOperationResult> ProcessLeaveAcceptanceAsync(PodLeaveAcceptance acceptance, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("[PodJoinLeave] Processing leave acceptance for {PeerId} in {PodId} by {Acceptor}", LoggingSanitizer.SanitizeExternalIdentifier(acceptance.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(acceptance.PodId), LoggingSanitizer.SanitizeExternalIdentifier(acceptance.AcceptorPeerId));

            // 1. Verify the acceptance signature
            if (!await VerifyLeaveAcceptanceSignatureAsync(acceptance, cancellationToken))
            {
                _logger.LogWarning("[PodJoinLeave] Invalid signature on leave acceptance from {Acceptor}", LoggingSanitizer.SanitizeExternalIdentifier(acceptance.AcceptorPeerId));
                return new PodMembershipOperationResult(
                    Success: false,
                    PodId: acceptance.PodId,
                    PeerId: acceptance.PeerId,
                    Operation: "leave_acceptance",
                    ErrorMessage: "Invalid acceptance signature");
            }

            // 2. Verify acceptor has permission
            var hasPermission = await _membershipVerifier.HasRoleAsync(acceptance.PodId, acceptance.AcceptorPeerId, PodRoles.Owner, cancellationToken) ||
                               await _membershipVerifier.HasRoleAsync(acceptance.PodId, acceptance.AcceptorPeerId, PodRoles.Moderator, cancellationToken);
            if (!hasPermission)
            {
                return new PodMembershipOperationResult(
                    Success: false,
                    PodId: acceptance.PodId,
                    PeerId: acceptance.PeerId,
                    Operation: "leave_acceptance",
                    ErrorMessage: "Acceptor does not have permission to accept leave requests");
            }

            // 3. Find and remove the pending request
            var pendingRequests = _pendingLeaveRequests.GetOrAdd(acceptance.PodId, _ => new ConcurrentBag<PodLeaveRequest>());
            var request = pendingRequests.FirstOrDefault(r => string.Equals(r.PeerId, acceptance.PeerId, StringComparison.OrdinalIgnoreCase));
            if (request == null)
            {
                return new PodMembershipOperationResult(
                    Success: false,
                    PodId: acceptance.PodId,
                    PeerId: acceptance.PeerId,
                    Operation: "leave_acceptance",
                    ErrorMessage: "No pending leave request found");
            }

            // Remove from pending (simplified)
            var newRequests = new ConcurrentBag<PodLeaveRequest>();
            foreach (var r in pendingRequests.Where(r => !string.Equals(r.PeerId, acceptance.PeerId, StringComparison.OrdinalIgnoreCase)))
            {
                newRequests.Add(r);
            }

            _pendingLeaveRequests[acceptance.PodId] = newRequests;

            // 4. Remove member from pod
            var leaveResult = await _podService.LeaveAsync(acceptance.PodId, acceptance.PeerId, cancellationToken);
            if (!leaveResult)
            {
                return new PodMembershipOperationResult(
                    Success: false,
                    PodId: acceptance.PodId,
                    PeerId: acceptance.PeerId,
                    Operation: "leave_acceptance",
                    ErrorMessage: "Failed to remove member from pod");
            }

            // 5. Remove membership record from DHT
            await _membershipService.RemoveMembershipAsync(acceptance.PodId, acceptance.PeerId, cancellationToken);

            _logger.LogInformation("[PodJoinLeave] Successfully processed leave of {PeerId} from {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(acceptance.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(acceptance.PodId));

            return new PodMembershipOperationResult(
                Success: true,
                PodId: acceptance.PodId,
                PeerId: acceptance.PeerId,
                Operation: "leave_acceptance",
                Request: request,
                Response: acceptance);
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodJoinLeave] Error processing leave acceptance for {PeerId} in {PodId}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(acceptance.PeerId), LoggingSanitizer.SanitizeExternalIdentifier(acceptance.PodId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return new PodMembershipOperationResult(
                Success: false,
                PodId: acceptance.PodId,
                PeerId: acceptance.PeerId,
                Operation: "leave_acceptance",
                ErrorMessage: "Failed to process leave acceptance");
        }
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<PodJoinRequest>> GetPendingJoinRequestsAsync(string podId, CancellationToken cancellationToken = default)
    {
        if (_pendingJoinRequests.TryGetValue(podId, out var pendingRequests))
        {
            return Task.FromResult<IReadOnlyList<PodJoinRequest>>(pendingRequests.ToList());
        }

        return Task.FromResult<IReadOnlyList<PodJoinRequest>>(Array.Empty<PodJoinRequest>());
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<PodLeaveRequest>> GetPendingLeaveRequestsAsync(string podId, CancellationToken cancellationToken = default)
    {
        if (_pendingLeaveRequests.TryGetValue(podId, out var pendingRequests))
        {
            return Task.FromResult<IReadOnlyList<PodLeaveRequest>>(pendingRequests.ToList());
        }

        return Task.FromResult<IReadOnlyList<PodLeaveRequest>>(Array.Empty<PodLeaveRequest>());
    }

    /// <inheritdoc/>
    public Task<bool> CancelJoinRequestAsync(string podId, string peerId, CancellationToken cancellationToken = default)
    {
        if (!_pendingJoinRequests.TryGetValue(podId, out var pendingRequests))
        {
            return Task.FromResult(false);
        }

        var newRequests = new ConcurrentBag<PodJoinRequest>();
        var found = false;

        foreach (var request in pendingRequests)
        {
            if (!string.Equals(request.PeerId, peerId, StringComparison.OrdinalIgnoreCase))
            {
                newRequests.Add(request);
            }
            else
            {
                found = true;
            }
        }

        if (found)
        {
            _pendingJoinRequests[podId] = newRequests;
            _logger.LogInformation("[PodJoinLeave] Cancelled join request from {PeerId} for {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(peerId), LoggingSanitizer.SanitizeExternalIdentifier(podId));
        }

        return Task.FromResult(found);
    }

    /// <inheritdoc/>
    public Task<bool> CancelLeaveRequestAsync(string podId, string peerId, CancellationToken cancellationToken = default)
    {
        if (!_pendingLeaveRequests.TryGetValue(podId, out var pendingRequests))
        {
            return Task.FromResult(false);
        }

        var newRequests = new ConcurrentBag<PodLeaveRequest>();
        var found = false;

        foreach (var request in pendingRequests)
        {
            if (!string.Equals(request.PeerId, peerId, StringComparison.OrdinalIgnoreCase))
            {
                newRequests.Add(request);
            }
            else
            {
                found = true;
            }
        }

        if (found)
        {
            _pendingLeaveRequests[podId] = newRequests;
            _logger.LogInformation("[PodJoinLeave] Cancelled leave request from {PeerId} for {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(peerId), LoggingSanitizer.SanitizeExternalIdentifier(podId));
        }

        return Task.FromResult(found);
    }

    private void EvictExpiredJoinReplayEntries()
    {
        var now = DateTimeOffset.UtcNow;
        foreach (var k in _joinReplayCache.Where(e => e.Value < now).Select(e => e.Key).ToList())
            _joinReplayCache.TryRemove(k, out _);
    }

    // Helper methods for signature verification
    private Task<bool> VerifyJoinRequestSignatureAsync(PodJoinRequest request, CancellationToken cancellationToken)
    {
        _ = cancellationToken;
        return Task.FromResult(VerifySignedPayload(
            request.Signature,
            request.PublicKey,
            request.TimestampUnixMs,
            BuildJoinRequestPayload(request),
            "join request"));
    }

    private Task<bool> VerifyAcceptanceSignatureAsync(PodJoinAcceptance acceptance, CancellationToken cancellationToken)
    {
        _ = cancellationToken;
        return Task.FromResult(VerifySignedPayload(
            acceptance.Signature,
            acceptance.AcceptorPublicKey,
            acceptance.TimestampUnixMs,
            BuildJoinAcceptancePayload(acceptance),
            "join acceptance"));
    }

    private Task<bool> VerifyLeaveRequestSignatureAsync(PodLeaveRequest request, CancellationToken cancellationToken)
    {
        _ = cancellationToken;
        return Task.FromResult(VerifySignedPayload(
            request.Signature,
            request.PublicKey,
            request.TimestampUnixMs,
            BuildLeaveRequestPayload(request),
            "leave request"));
    }

    private Task<bool> VerifyLeaveAcceptanceSignatureAsync(PodLeaveAcceptance acceptance, CancellationToken cancellationToken)
    {
        _ = cancellationToken;
        return Task.FromResult(VerifySignedPayload(
            acceptance.Signature,
            acceptance.AcceptorPublicKey,
            acceptance.TimestampUnixMs,
            BuildLeaveAcceptancePayload(acceptance),
            "leave acceptance"));
    }

    private bool VerifySignedPayload(string signature, string publicKey, long timestampUnixMs, string payload, string operation)
    {
        var mode = _joinOptions.CurrentValue.SignatureMode;

        try
        {
            if (string.IsNullOrWhiteSpace(signature))
            {
                if (mode == SignatureMode.Enforce)
                {
                    _logger.LogWarning("[PodJoinLeave] Missing Ed25519 signature on {Operation}", operation);
                    return false;
                }

                if (mode == SignatureMode.Warn)
                {
                    _logger.LogWarning("[PodJoinLeave] Missing Ed25519 signature on {Operation}; accepting because PodCore.Join.SignatureMode is Warn", operation);
                }

                return true;
            }

            if (!signature.StartsWith(SignaturePrefix, StringComparison.OrdinalIgnoreCase))
            {
                if (mode == SignatureMode.Enforce)
                {
                    _logger.LogWarning("[PodJoinLeave] Non-Ed25519 signature on {Operation} rejected because PodCore.Join.SignatureMode is Enforce", operation);
                    return false;
                }

                if (mode == SignatureMode.Warn)
                {
                    _logger.LogWarning("[PodJoinLeave] Non-Ed25519 signature on {Operation}; accepting legacy signature because PodCore.Join.SignatureMode is Warn", operation);
                }

                return true;
            }

            if (Math.Abs(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - timestampUnixMs) > TimestampSkewMs)
            {
                _logger.LogWarning("[PodJoinLeave] Timestamp skew too large on {Operation}", operation);
                return false;
            }

            var signatureBytes = Convert.FromBase64String(signature[SignaturePrefix.Length..]);
            var publicKeyBytes = Convert.FromBase64String(publicKey);
            var payloadBytes = Encoding.UTF8.GetBytes(payload);

            if (signatureBytes.Length != 64 || publicKeyBytes.Length != 32)
            {
                _logger.LogWarning("[PodJoinLeave] Invalid Ed25519 signature material on {Operation}", operation);
                return false;
            }

            var isValid = _ed25519.Verify(payloadBytes, signatureBytes, publicKeyBytes);
            if (!isValid)
            {
                _logger.LogWarning("[PodJoinLeave] Invalid Ed25519 signature on {Operation}", operation);
            }

            return isValid;
        }
        catch (FormatException ex)
        {
            _logger.LogWarning("[PodJoinLeave] Invalid base64 Ed25519 signature material on {Operation}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(operation), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogWarning("[PodJoinLeave] Error verifying Ed25519 signature on {Operation}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(operation), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return false;
        }
    }

    internal static string BuildJoinRequestPayload(PodJoinRequest request)
        => $"{CanonicalVersion}|join-request|{request.PodId}|{request.PeerId}|{request.RequestedRole}|{request.TimestampUnixMs}|{request.Message ?? string.Empty}|{request.Nonce ?? string.Empty}";

    internal static string BuildJoinAcceptancePayload(PodJoinAcceptance acceptance)
        => $"{CanonicalVersion}|join-acceptance|{acceptance.PodId}|{acceptance.PeerId}|{acceptance.AcceptedRole}|{acceptance.AcceptorPeerId}|{acceptance.TimestampUnixMs}|{acceptance.Message ?? string.Empty}";

    internal static string BuildLeaveRequestPayload(PodLeaveRequest request)
        => $"{CanonicalVersion}|leave-request|{request.PodId}|{request.PeerId}|{request.TimestampUnixMs}|{request.Message ?? string.Empty}";

    internal static string BuildLeaveAcceptancePayload(PodLeaveAcceptance acceptance)
        => $"{CanonicalVersion}|leave-acceptance|{acceptance.PodId}|{acceptance.PeerId}|{acceptance.AcceptorPeerId}|{acceptance.TimestampUnixMs}|{acceptance.Message ?? string.Empty}";
}
