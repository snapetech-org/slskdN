// <copyright file="PodMessageRouter.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.PodCore;

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using slskd.Mesh.Overlay;
using slskd.Mesh.Privacy;
using slskd.Mesh.ServiceFabric;
using LoggingSanitizer = slskd.Common.Security.LoggingSanitizer;

/// <summary>
/// Service for routing pod messages through the decentralized overlay network.
/// </summary>
public class PodMessageRouter : IPodMessageRouter
{
    private static readonly SemaphoreSlim ListenAlongRoutingGate = new(8, 8);
    private static readonly TimeSpan ListenAlongRoutingBudget = TimeSpan.FromSeconds(2);
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<PodMessageRouter> _logger;
    private readonly IPodService _podService;
    private readonly IOverlayClient _overlayClient;
    private readonly IControlSigner _controlSigner;
    private readonly IPeerResolutionService _peerResolution;
    private readonly IPrivacyLayer? _privacyLayer;
    private readonly IMeshServiceClient? _meshServiceClient;

    // Time-windowed Bloom filter for efficient deduplication
    private readonly TimeWindowedBloomFilter _deduplicationFilter;

    // Routing statistics
    private long _totalMessagesRouted;
    private long _totalRoutingAttempts;
    private long _successfulRoutingCount;
    private long _failedRoutingCount;
    private long _totalRoutingTimeMs;
    private readonly ConcurrentDictionary<string, long> _routingStatsByPod = new();
    private DateTimeOffset _lastRoutingOperation = DateTimeOffset.MinValue;

    private readonly NetworkActivity? activity;

    public PodMessageRouter(
        ILogger<PodMessageRouter> logger,
        IPodService podService,
        IOverlayClient overlayClient,
        IControlSigner controlSigner,
        IPeerResolutionService peerResolution,
        IPrivacyLayer? privacyLayer = null,
        IMeshServiceClient? meshServiceClient = null,
        TimeProvider? timeProvider = null,
        NetworkActivity? activity = null)
    {
        this.activity = activity;
        _timeProvider = timeProvider ?? TimeProvider.System;
        _logger = logger;
        _podService = podService;
        _overlayClient = overlayClient;
        _controlSigner = controlSigner ?? throw new ArgumentNullException(nameof(controlSigner));
        _peerResolution = peerResolution ?? throw new ArgumentNullException(nameof(peerResolution));
        _privacyLayer = privacyLayer;
        _meshServiceClient = meshServiceClient;

        // Initialize time-windowed Bloom filter for efficient deduplication
        // 24-hour windows, expected 10,000 messages per window, 1% false positive rate
        _deduplicationFilter = new TimeWindowedBloomFilter(10_000, TimeSpan.FromHours(24), 0.01);
    }

    // ADR-0025: Isolate authenticated room-state delivery from generic overlay routing and bound its latency.
    /// <inheritdoc/>
    public async Task<PodMessageRoutingResult> RouteListenAlongMessageAsync(PodMessage message, CancellationToken cancellationToken = default)
    {
        var startedAt = _timeProvider.GetTimestamp();
        var podId = message?.PodId?.Trim() ?? string.Empty;
        var channelId = message?.ChannelId?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(podId) || string.IsNullOrWhiteSpace(channelId) || string.IsNullOrWhiteSpace(message?.SenderPeerId))
        {
            return new PodMessageRoutingResult(
                false, message?.MessageId ?? string.Empty, podId, 0, 0, 0,
                _timeProvider.GetElapsedTime(startedAt),
                "PodId, ChannelId and SenderPeerId are required");
        }

        var validation = PodValidation.ValidateMessage(message);
        if (string.IsNullOrWhiteSpace(message.MessageId) ||
            !message.MessageId.StartsWith("listen-", StringComparison.Ordinal) || !validation.IsValid)
        {
            return new PodMessageRoutingResult(
                false, message.MessageId ?? string.Empty, podId, 0, 0, 0,
                _timeProvider.GetElapsedTime(startedAt),
                "A valid listen-along message is required");
        }

        if (_meshServiceClient == null)
        {
            return new PodMessageRoutingResult(
                false, message.MessageId, podId, 0, 0, 0,
                _timeProvider.GetElapsedTime(startedAt),
                "Authenticated mesh service transport is unavailable");
        }

        try
        {
            if (await _podService.GetChannelAsync(podId, channelId, cancellationToken).ConfigureAwait(false) == null)
            {
                return new PodMessageRoutingResult(
                    false, message.MessageId, podId, 0, 0, 0,
                    _timeProvider.GetElapsedTime(startedAt),
                    $"Channel {channelId} does not exist in pod {podId}");
            }

            var members = await _podService.GetMembersAsync(podId, cancellationToken).ConfigureAwait(false);
            var targets = members
                .Where(member => !member.IsBanned && !string.Equals(member.PeerId, message.SenderPeerId, StringComparison.OrdinalIgnoreCase))
                .Select(member => member.PeerId)
                .Where(peerId => !string.IsNullOrWhiteSpace(peerId))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            if (targets.Length == 0)
            {
                return new PodMessageRoutingResult(
                    true, message.MessageId, podId, 0, 0, 0,
                    _timeProvider.GetElapsedTime(startedAt));
            }

            var outcomes = new bool[targets.Length];
            using var deadline = new CancellationTokenSource(ListenAlongRoutingBudget, _timeProvider);
            using var routeBudget = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, deadline.Token);
            try
            {
                await Parallel.ForEachAsync(
                    Enumerable.Range(0, targets.Length),
                    new ParallelOptions { CancellationToken = routeBudget.Token, MaxDegreeOfParallelism = 8 },
                    async (index, token) =>
                    {
                        outcomes[index] = await RouteListenAlongMessageToPeerAsync(message, targets[index], token).ConfigureAwait(false);
                    }).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                // The fixed fan-out budget bounds how long offline members can delay a room update.
            }

            var successful = outcomes.Count(outcome => outcome);
            var failedPeers = targets.Where((_, index) => !outcomes[index]).ToArray();
            var budgetExpired = routeBudget.IsCancellationRequested && !cancellationToken.IsCancellationRequested;
            var duration = _timeProvider.GetElapsedTime(startedAt);
            Interlocked.Add(ref _totalMessagesRouted, 1);
            Interlocked.Add(ref _totalRoutingAttempts, targets.Length);
            Interlocked.Add(ref _successfulRoutingCount, successful);
            Interlocked.Add(ref _failedRoutingCount, failedPeers.Length);
            Interlocked.Add(ref _totalRoutingTimeMs, (long)duration.TotalMilliseconds);
            _routingStatsByPod.AddOrUpdate(podId, 1, (_, count) => count + 1);
            _lastRoutingOperation = DateTimeOffset.UtcNow;

            return new PodMessageRoutingResult(
                failedPeers.Length == 0,
                message.MessageId,
                podId,
                targets.Length,
                successful,
                failedPeers.Length,
                duration,
                ErrorMessage: budgetExpired ? "Listen-along mesh fan-out exceeded its 2-second time budget" : null,
                FailedPeerIds: failedPeers);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            var exceptionText = string.IsNullOrEmpty(message.Body)
                ? ex.ToString()
                : ex.ToString().Replace(message.Body, "[redacted-message-body]", StringComparison.Ordinal);
            _logger.LogWarning("[PodMessageRouter] Failed to route listen-along message {MessageId}: {Exception}",
                LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
                LoggingSanitizer.SanitizeExternalIdentifier(exceptionText));
            return new PodMessageRoutingResult(
                false, message.MessageId, podId, 0, 0, 0,
                _timeProvider.GetElapsedTime(startedAt),
                "Failed to route listen-along message");
        }
    }

    private async Task<bool> RouteListenAlongMessageToPeerAsync(PodMessage message, string peerId, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

        try
        {
            await ListenAlongRoutingGate.WaitAsync(timeout.Token).ConfigureAwait(false);
            try
            {
                timeout.CancelAfter(TimeSpan.FromSeconds(1));
                var reply = await _meshServiceClient!.CallAsync(peerId, new ServiceCall
                {
                    ServiceName = "pods",
                    Method = "ApplyListenAlong",
                    CorrelationId = Guid.NewGuid().ToString("N"),
                    Payload = JsonSerializer.SerializeToUtf8Bytes(message),
                }, timeout.Token).ConfigureAwait(false);

                if (reply.StatusCode == ServiceStatusCodes.OK)
                {
                    activity?.Observe(NetworkService.Pods);
                    return true;
                }

                _logger.LogDebug(
                    "[PodMessageRouter] Peer {PeerId} rejected listen-along message {MessageId} with status {StatusCode}: {ErrorMessage}",
                    LoggingSanitizer.SanitizeExternalIdentifier(peerId),
                    LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
                    reply.StatusCode,
                    LoggingSanitizer.SanitizeExternalIdentifier(reply.ErrorMessage));
                return false;
            }
            finally
            {
                ListenAlongRoutingGate.Release();
            }
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogDebug(
                "[PodMessageRouter] Timed out routing listen-along message {MessageId} to peer {PeerId}",
                LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
                LoggingSanitizer.SanitizeExternalIdentifier(peerId));
            return false;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            var exceptionText = string.IsNullOrEmpty(message.Body)
                ? ex.ToString()
                : ex.ToString().Replace(message.Body, "[redacted-message-body]", StringComparison.Ordinal);
            _logger.LogDebug(
                "[PodMessageRouter] Could not route listen-along message {MessageId} to peer {PeerId}: {Exception}",
                LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
                LoggingSanitizer.SanitizeExternalIdentifier(peerId),
                LoggingSanitizer.SanitizeExternalIdentifier(exceptionText));
            return false;
        }
    }

    /// <inheritdoc/>
    public async Task<PodMessageRoutingResult> RouteMessageAsync(PodMessage message, CancellationToken cancellationToken = default)
    {
        var startTime = DateTimeOffset.UtcNow;

        try
        {
            var podId = message.PodId?.Trim() ?? string.Empty;
            var channelId = message.ChannelId?.Trim() ?? string.Empty;

            _logger.LogDebug("[PodMessageRouter] Routing message {MessageId} to pod {PodId}",
                LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
                LoggingSanitizer.SanitizeExternalIdentifier(podId));

            if (string.IsNullOrWhiteSpace(podId) || string.IsNullOrWhiteSpace(channelId))
            {
                return new PodMessageRoutingResult(
                    Success: false,
                    MessageId: message.MessageId,
                    PodId: podId,
                    TargetPeerCount: 0,
                    SuccessfullyRoutedCount: 0,
                    FailedRoutingCount: 0,
                    RoutingDuration: DateTimeOffset.UtcNow - startTime,
                    ErrorMessage: "PodId and ChannelId are required");
            }

            // Validate that the channel exists in the pod
            var channel = await _podService.GetChannelAsync(podId, channelId, cancellationToken);
            if (channel == null)
            {
                _logger.LogWarning("[PodMessageRouter] Attempted to route message to non-existent channel {ChannelId} in pod {PodId}",
                    LoggingSanitizer.SanitizeExternalIdentifier(channelId),
                    LoggingSanitizer.SanitizeExternalIdentifier(podId));
                return new PodMessageRoutingResult(
                    Success: false,
                    MessageId: message.MessageId,
                    PodId: podId,
                    TargetPeerCount: 0,
                    SuccessfullyRoutedCount: 0,
                    FailedRoutingCount: 0,
                    RoutingDuration: DateTimeOffset.UtcNow - startTime,
                    ErrorMessage: $"Channel {channelId} does not exist in pod {podId}");
            }

            // Check for duplicate routing using Bloom filter
            if (IsMessageSeen(message.MessageId, podId))
            {
                _logger.LogDebug("[PodMessageRouter] Skipping duplicate message {MessageId} for pod {PodId}",
                    LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
                    LoggingSanitizer.SanitizeExternalIdentifier(podId));
                return new PodMessageRoutingResult(
                    Success: true,
                    MessageId: message.MessageId,
                    PodId: podId,
                    TargetPeerCount: 0,
                    SuccessfullyRoutedCount: 0,
                    FailedRoutingCount: 0,
                    RoutingDuration: DateTimeOffset.UtcNow - startTime,
                    ErrorMessage: "Message already routed (duplicate)");
            }

            // Get pod members (excluding sender to avoid echo)
            var members = await _podService.GetMembersAsync(podId, cancellationToken);
            var targetPeerIds = members
                .Where(m => m.PeerId != message.SenderPeerId && !m.IsBanned)
                .Select(m => m.PeerId)
                .ToList();

            if (!targetPeerIds.Any())
            {
                RegisterMessageSeen(message.MessageId, podId);
                _logger.LogDebug("[PodMessageRouter] No target peers for message {MessageId} in pod {PodId}",
                    LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
                    LoggingSanitizer.SanitizeExternalIdentifier(podId));
                return new PodMessageRoutingResult(
                    Success: true,
                    MessageId: message.MessageId,
                    PodId: podId,
                    TargetPeerCount: 0,
                    SuccessfullyRoutedCount: 0,
                    FailedRoutingCount: 0,
                    RoutingDuration: DateTimeOffset.UtcNow - startTime);
            }

            // Route to all target peers
            var routingResult = await RouteMessageToPeersAsync(message, targetPeerIds, cancellationToken);
            if (routingResult.Success)
            {
                RegisterMessageSeen(message.MessageId, podId);
            }

            // Update statistics
            var duration = DateTimeOffset.UtcNow - startTime;
            Interlocked.Add(ref _totalMessagesRouted, 1);
            Interlocked.Add(ref _totalRoutingAttempts, targetPeerIds.Count);
            Interlocked.Add(ref _successfulRoutingCount, routingResult.SuccessfullyRoutedCount);
            Interlocked.Add(ref _failedRoutingCount, routingResult.FailedRoutingCount);
            Interlocked.Add(ref _totalRoutingTimeMs, (long)duration.TotalMilliseconds);
            _routingStatsByPod.AddOrUpdate(podId, 1, (_, count) => count + 1);
            _lastRoutingOperation = DateTimeOffset.UtcNow;

            _logger.LogDebug(
                "[PodMessageRouter] Routed message {MessageId} to {Success}/{Total} peers in pod {PodId} ({Duration}ms)",
                LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
                routingResult.SuccessfullyRoutedCount,
                targetPeerIds.Count,
                LoggingSanitizer.SanitizeExternalIdentifier(podId),
                duration.TotalMilliseconds);

            return routingResult with
            {
                RoutingDuration = duration
            };
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            var exceptionText = string.IsNullOrEmpty(message.Body)
                ? ex.ToString()
                : ex.ToString().Replace(message.Body, "[redacted-message-body]", StringComparison.Ordinal);
            _logger.LogError("[PodMessageRouter] Error routing message {MessageId}: {Exception}",
                LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
                LoggingSanitizer.SanitizeExternalIdentifier(exceptionText));
            return new PodMessageRoutingResult(
                Success: false,
                MessageId: message.MessageId,
                PodId: message.PodId?.Trim() ?? string.Empty,
                TargetPeerCount: 0,
                SuccessfullyRoutedCount: 0,
                FailedRoutingCount: 0,
                RoutingDuration: DateTimeOffset.UtcNow - startTime,
                ErrorMessage: "Failed to route message");
        }
    }

    /// <inheritdoc/>
    public async Task<PodMessageRoutingResult> RouteMessageToPeersAsync(PodMessage message, IEnumerable<string> targetPeerIds, CancellationToken cancellationToken = default)
    {
        var startTime = DateTimeOffset.UtcNow;
        var targetList = targetPeerIds
            .Where(peerId => !string.IsNullOrWhiteSpace(peerId))
            .Select(peerId => peerId.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var successCount = 0;
        var failureCount = 0;
        var failedPeers = new List<string>();

        // Use the canonical message pod identity for context.
        var podId = message.PodId?.Trim() ?? string.Empty;

        _logger.LogDebug("[PodMessageRouter] Routing message {MessageId} to {Count} specific peers",
            LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
            targetList.Count);

        // Route message to each target peer via overlay
        var routingTasks = targetList.Select(async peerId =>
        {
            try
            {
                var routeResult = await RouteMessageToPeerAsync(message, peerId, cancellationToken);
                if (routeResult)
                {
                    Interlocked.Increment(ref successCount);
                }
                else
                {
                    Interlocked.Increment(ref failureCount);
                    lock (failedPeers)
                    {
                        failedPeers.Add(peerId);
                    }
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                var exceptionText = string.IsNullOrEmpty(message.Body)
                    ? ex.ToString()
                    : ex.ToString().Replace(message.Body, "[redacted-message-body]", StringComparison.Ordinal);
                _logger.LogWarning("[PodMessageRouter] Failed to route message {MessageId} to peer {PeerId}: {Exception}",
                    LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
                    LoggingSanitizer.SanitizeExternalIdentifier(peerId),
                    LoggingSanitizer.SanitizeExternalIdentifier(exceptionText));
                Interlocked.Increment(ref failureCount);
                lock (failedPeers)
                {
                    failedPeers.Add(peerId);
                }
            }
        });

        await Task.WhenAll(routingTasks);

        var duration = DateTimeOffset.UtcNow - startTime;

        return new PodMessageRoutingResult(
            Success: failureCount == 0,
            MessageId: message.MessageId,
            PodId: podId,
            TargetPeerCount: targetList.Count,
            SuccessfullyRoutedCount: successCount,
            FailedRoutingCount: failureCount,
            RoutingDuration: duration,
            FailedPeerIds: failedPeers);
    }

    /// <inheritdoc/>
    public async Task<PodMessageRoutingStats> GetRoutingStatsAsync(CancellationToken cancellationToken = default)
    {
        // Clean up expired entries
        await CleanupSeenMessagesAsync(cancellationToken);

        var averageRoutingTime = _totalMessagesRouted > 0
            ? (double)_totalRoutingTimeMs / _totalMessagesRouted
            : 0.0;

        // Get Bloom filter statistics
        var (deduplicationItems, fillRatio, estimatedFalsePositiveRate) = _deduplicationFilter.GetStats();

        return new PodMessageRoutingStats(
            TotalMessagesRouted: _totalMessagesRouted,
            TotalRoutingAttempts: _totalRoutingAttempts,
            SuccessfulRoutingCount: _successfulRoutingCount,
            FailedRoutingCount: _failedRoutingCount,
            AverageRoutingTimeMs: averageRoutingTime,
            ActiveDeduplicationItems: deduplicationItems,
            BloomFilterFillRatio: fillRatio,
            EstimatedFalsePositiveRate: estimatedFalsePositiveRate,
            LastRoutingOperation: _lastRoutingOperation,
            RoutingStatsByPod: _routingStatsByPod.ToDictionary(kvp => kvp.Key, kvp => kvp.Value));
    }

    /// <inheritdoc/>
    public bool RegisterMessageSeen(string messageId, string podId)
    {
        var deduplicationKey = $"{messageId}:{podId}";
        var wasAdded = _deduplicationFilter.Add(deduplicationKey);

        if (wasAdded)
        {
            _logger.LogTrace("[PodMessageRouter] Registered message {MessageId} as seen for pod {PodId}",
                LoggingSanitizer.SanitizeExternalIdentifier(messageId),
                LoggingSanitizer.SanitizeExternalIdentifier(podId));
        }

        return wasAdded;
    }

    /// <inheritdoc/>
    public bool IsMessageSeen(string messageId, string podId)
    {
        var deduplicationKey = $"{messageId}:{podId}";
        return _deduplicationFilter.Contains(deduplicationKey);
    }

    /// <inheritdoc/>
    public Task<PodMessageCleanupResult> CleanupSeenMessagesAsync(CancellationToken cancellationToken = default)
    {
        _ = cancellationToken;

        var startTime = DateTimeOffset.UtcNow;

        // Force cleanup of the time-windowed Bloom filter
        _deduplicationFilter.ForceCleanup();

        var duration = DateTimeOffset.UtcNow - startTime;

        // Get current filter stats
        var (itemCount, fillRatio, estimatedFalsePositiveRate) = _deduplicationFilter.GetStats();

        _logger.LogDebug(
            "[PodMessageRouter] Bloom filter cleanup completed in {Duration}ms. Stats: {Items} items, {FillRatio:P2} fill ratio, {FPRate:P4} estimated false positive rate",
            duration.TotalMilliseconds, itemCount, fillRatio, estimatedFalsePositiveRate);

        return Task.FromResult(new PodMessageCleanupResult(
            MessagesCleaned: 0, // Time-windowed filter handles cleanup automatically
            MessagesRetained: (int)itemCount,
            CleanupDuration: duration,
            CompletedAt: DateTimeOffset.UtcNow));
    }

    // Helper method to route a message to a single peer via overlay
    private async Task<bool> RouteMessageToPeerAsync(PodMessage message, string peerId, CancellationToken cancellationToken)
    {
        try
        {
            // Create overlay control envelope for pod message
            var messageJson = JsonSerializer.Serialize(message);
            var payload = System.Text.Encoding.UTF8.GetBytes(messageJson);

            // Apply outbound privacy transforms if enabled
            if (_privacyLayer != null && _privacyLayer.IsEnabled && payload.Length > 0)
            {
                payload = await _privacyLayer.ProcessOutboundMessageAsync(payload, cancellationToken);
                if (payload.Length == 0)
                {
                    // Message was queued for batching, not ready to send yet
                    _logger.LogTrace("[PodMessageRouter] Message {MessageId} queued for privacy batching, not sent yet",
                        LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId));
                    return false;
                }

                _logger.LogTrace("[PodMessageRouter] Applied outbound privacy transforms to message {MessageId}",
                    LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId));
            }

            var envelope = new ControlEnvelope
            {
                Type = "pod_message",
                Payload = payload,
                TimestampUnixMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            };
            _controlSigner.Sign(envelope);

            var endpoint = await _peerResolution.ResolvePeerIdToEndpointAsync(peerId, cancellationToken);
            if (endpoint == null)
            {
                _logger.LogWarning("[PodMessageRouter] No endpoint for peer {PeerId}, cannot route message {MessageId}",
                    LoggingSanitizer.SanitizeExternalIdentifier(peerId),
                    LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId));
                return false;
            }

            _logger.LogInformation("[PodMessageRouter] Attempting to route message {MessageId} to peer {PeerId} at {Endpoint}",
                LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
                LoggingSanitizer.SanitizeExternalIdentifier(peerId),
                endpoint);

            var sendResult = await _overlayClient.SendAsync(envelope, endpoint, cancellationToken);

            if (sendResult)
            {
                activity?.Observe(NetworkService.Pods, sent: true);
                _logger.LogTrace("[PodMessageRouter] Successfully routed message {MessageId} to peer {PeerId}",
                    LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
                    LoggingSanitizer.SanitizeExternalIdentifier(peerId));
                return true;
            }
            else
            {
                _logger.LogWarning("[PodMessageRouter] Failed to route message {MessageId} to peer {PeerId}",
                    LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
                    LoggingSanitizer.SanitizeExternalIdentifier(peerId));
                return false;
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            var exceptionText = string.IsNullOrEmpty(message.Body)
                ? ex.ToString()
                : ex.ToString().Replace(message.Body, "[redacted-message-body]", StringComparison.Ordinal);
            _logger.LogError("[PodMessageRouter] Error routing message {MessageId} to peer {PeerId}: {Exception}",
                LoggingSanitizer.SanitizeExternalIdentifier(message.MessageId),
                LoggingSanitizer.SanitizeExternalIdentifier(peerId),
                LoggingSanitizer.SanitizeExternalIdentifier(exceptionText));
            return false;
        }
    }
}
