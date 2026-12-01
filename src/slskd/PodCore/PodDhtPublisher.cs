// <copyright file="PodDhtPublisher.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.PodCore;

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using slskd.Common.Security;
using slskd.Mesh.Dht;
using slskd.Mesh.Overlay;

/// <summary>
/// Service for publishing pod metadata to the DHT with cryptographic signatures.
/// </summary>
public class PodDhtPublisher : IPodDhtPublisher
{
    private readonly ILogger<PodDhtPublisher> _logger;
    private readonly IMeshDhtClient _dhtClient;
    private readonly IControlSigner _signer;
    private readonly IPodService _podService;

    // Statistics tracking
    private readonly ConcurrentDictionary<string, PublishedPodInfo> _publishedPods = new();
    private readonly ConcurrentDictionary<string, int> _publicationsByDomain = new();
    private readonly ConcurrentDictionary<PodVisibility, int> _publicationsByVisibility = new();

    private int _totalPublished;
    private int _activePublications;
    private int _expiredPublications;
    private int _failedPublications;
    private long _totalPublishTimeMs;
    private DateTimeOffset _lastPublishOperation = DateTimeOffset.MinValue;

    public PodDhtPublisher(
        ILogger<PodDhtPublisher> logger,
        IMeshDhtClient dhtClient,
        IControlSigner signer,
        IPodService podService)
    {
        _logger = logger;
        _dhtClient = dhtClient;
        _signer = signer;
        _podService = podService;
    }

    /// <inheritdoc/>
    public async Task<PodPublishResult> PublishAsync(Pod pod, CancellationToken cancellationToken = default)
    {
        var startTime = DateTimeOffset.UtcNow;
        var dhtKey = GetDhtKey(pod.PodId);

        try
        {
            _logger.LogInformation("[PodDhtPublisher] Publishing pod {PodId} to DHT key {DhtKey}", pod.PodId, dhtKey);

            // Create signed pod metadata
            var signedPod = CreateSignedPod(pod);

            // Publish to DHT with 24 hour TTL
            await _dhtClient.PutAsync(dhtKey, SerializeSignedPod(signedPod), ttlSeconds: 24 * 60 * 60, cancellationToken);

            // Assume success for now - in a real implementation, we'd check the result
            // For now, PutAsync doesn't return detailed error info

            // Track publication
            var publishedAt = DateTimeOffset.UtcNow;
            var expiresAt = publishedAt.AddHours(24); // 24 hour TTL

            var publishInfo = new PublishedPodInfo(
                PodId: pod.PodId,
                DhtKey: dhtKey,
                PublishedAt: publishedAt,
                ExpiresAt: expiresAt,
                OwnerSignature: signedPod.Signature);

            _publishedPods[pod.PodId] = publishInfo;

            // Update statistics
            Interlocked.Increment(ref _totalPublished);
            Interlocked.Increment(ref _activePublications);
            Interlocked.Add(ref _totalPublishTimeMs, (long)(publishedAt - startTime).TotalMilliseconds);
            _lastPublishOperation = publishedAt;

            // Update domain and visibility stats
            if (!string.IsNullOrEmpty(pod.FocusContentId))
            {
                // Extract domain from content ID (e.g., "content:audio:artist:..." -> "audio")
                var domain = pod.FocusContentId.Split(':').Skip(1).FirstOrDefault() ?? "unknown";
                _publicationsByDomain.AddOrUpdate(domain, 1, (_, count) => count + 1);
            }

            _publicationsByVisibility.AddOrUpdate(pod.Visibility, 1, (_, count) => count + 1);

            _logger.LogInformation(
                "[PodDhtPublisher] Successfully published pod {PodId} to DHT, expires at {ExpiresAt}",
                pod.PodId, expiresAt);

            return new PodPublishResult(
                Success: true,
                PodId: pod.PodId,
                DhtKey: dhtKey,
                PublishedAt: publishedAt,
                ExpiresAt: expiresAt);
        }
        catch (Exception ex)
        {
            Interlocked.Increment(ref _failedPublications);
            _logger.LogError("[PodDhtPublisher] Error publishing pod {PodId}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(pod.PodId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return new PodPublishResult(
                Success: false,
                PodId: pod.PodId,
                DhtKey: dhtKey,
                PublishedAt: startTime,
                ExpiresAt: startTime,
                ErrorMessage: "Failed to publish pod");
        }
    }

    /// <inheritdoc/>
    public async Task<PodPublishResult> UpdateAsync(Pod pod, CancellationToken cancellationToken = default)
    {
        // For updates, we unpublish the old version and publish the new one
        await UnpublishAsync(pod.PodId, cancellationToken);
        return await PublishAsync(pod, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PodUnpublishResult> UnpublishAsync(string podId, CancellationToken cancellationToken = default)
    {
        var dhtKey = GetDhtKey(podId);

        try
        {
            _logger.LogInformation("[PodDhtPublisher] Unpublishing pod {PodId} from DHT key {DhtKey}", LoggingSanitizer.SanitizeExternalIdentifier(podId), LoggingSanitizer.SanitizeExternalIdentifier(dhtKey));

            // Note: DHT typically doesn't support explicit deletion, so we just don't renew
            // The entry will expire naturally. For unpublishing, we just remove from local tracking.

            // Remove from local tracking
            _publishedPods.TryRemove(podId, out _);

            // Update statistics
            Interlocked.Decrement(ref _activePublications);
            Interlocked.Increment(ref _expiredPublications);

            _logger.LogInformation(
                "[PodDhtPublisher] Unpublished pod {PodId} from local tracking",
                LoggingSanitizer.SanitizeExternalIdentifier(podId));

            return Task.FromResult(new PodUnpublishResult(
                Success: true, // Always successful since we just remove from local tracking
                PodId: podId,
                DhtKey: dhtKey,
                ErrorMessage: null));
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodDhtPublisher] Error unpublishing pod {PodId}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(podId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return Task.FromResult(new PodUnpublishResult(
                Success: false,
                PodId: podId,
                DhtKey: dhtKey,
                ErrorMessage: "Failed to unpublish pod"));
        }
    }

    /// <inheritdoc/>
    public async Task<PodMetadataResult> GetPublishedMetadataAsync(string podId, CancellationToken cancellationToken = default)
    {
        var dhtKey = GetDhtKey(podId);

        try
        {
            _logger.LogDebug("[PodDhtPublisher] Retrieving published metadata for pod {PodId}", LoggingSanitizer.SanitizeExternalIdentifier(podId));

            var signedPod = await GetSignedPodAsync(dhtKey, cancellationToken);

            if (signedPod == null)
            {
                return new PodMetadataResult(
                    Found: false,
                    PodId: podId,
                    PublishedPod: null,
                    RetrievedAt: DateTimeOffset.UtcNow,
                    ExpiresAt: DateTimeOffset.MinValue,
                    IsValidSignature: false,
                    ErrorMessage: "Pod not found in DHT");
            }

            var retrievedAt = DateTimeOffset.UtcNow;

            // Verify signature
            var isValidSignature = VerifyPodSignature(signedPod);
            if (!isValidSignature)
            {
                return new PodMetadataResult(
                    Found: false,
                    PodId: podId,
                    PublishedPod: null,
                    RetrievedAt: retrievedAt,
                    ExpiresAt: DateTimeOffset.MinValue,
                    IsValidSignature: false,
                    ErrorMessage: "Pod metadata signature is invalid");
            }

            // Calculate expiration (assuming 24 hour TTL)
            var expiresAt = signedPod.SignedAt.AddHours(24);

            _logger.LogDebug(
                "[PodDhtPublisher] Retrieved pod {PodId}, signature valid: {IsValid}, expires: {ExpiresAt}",
                LoggingSanitizer.SanitizeExternalIdentifier(podId), isValidSignature, expiresAt);

            return new PodMetadataResult(
                Found: true,
                PodId: podId,
                PublishedPod: signedPod.Pod,
                RetrievedAt: retrievedAt,
                ExpiresAt: expiresAt,
                IsValidSignature: isValidSignature);
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodDhtPublisher] Error retrieving metadata for pod {PodId}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(podId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return new PodMetadataResult(
                Found: false,
                PodId: podId,
                PublishedPod: null,
                RetrievedAt: DateTimeOffset.UtcNow,
                ExpiresAt: DateTimeOffset.MinValue,
                IsValidSignature: false,
                ErrorMessage: "Failed to retrieve pod metadata");
        }
    }

    /// <inheritdoc/>
    public async Task<PodRefreshResult> RefreshAsync(string podId, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!_publishedPods.TryGetValue(podId, out var publishInfo))
            {
                return new PodRefreshResult(
                    Success: false,
                    PodId: podId,
                    WasRepublished: false,
                    NextRefresh: DateTimeOffset.MinValue,
                    ErrorMessage: "Pod not found in local tracking");
            }

            var now = DateTimeOffset.UtcNow;
            var timeToExpiry = publishInfo.ExpiresAt - now;
            var needsRefresh = timeToExpiry < TimeSpan.FromHours(6); // Refresh if < 6 hours left

            if (!needsRefresh)
            {
                var nextRefresh = publishInfo.ExpiresAt.AddHours(-6);
                return new PodRefreshResult(
                    Success: true,
                    PodId: podId,
                    WasRepublished: false,
                    NextRefresh: nextRefresh);
            }

            var pod = await _podService.GetPodAsync(podId, cancellationToken).ConfigureAwait(false);
            if (pod == null)
            {
                return new PodRefreshResult(
                    Success: false,
                    PodId: podId,
                    WasRepublished: false,
                    NextRefresh: DateTimeOffset.MinValue,
                    ErrorMessage: "Pod not found in pod service");
            }

            var dhtKey = GetDhtKey(podId);
            var refreshedPod = CreateSignedPod(pod);
            await _dhtClient.PutAsync(dhtKey, SerializeSignedPod(refreshedPod), ttlSeconds: 24 * 60 * 60, cancellationToken).ConfigureAwait(false);

            var refreshedAt = DateTimeOffset.UtcNow;
            var expiresAt = refreshedAt.AddHours(24);
            _publishedPods[podId] = new PublishedPodInfo(
                PodId: pod.PodId,
                DhtKey: dhtKey,
                PublishedAt: refreshedAt,
                ExpiresAt: expiresAt,
                OwnerSignature: refreshedPod.Signature);
            _lastPublishOperation = refreshedAt;

            return new PodRefreshResult(
                Success: true,
                PodId: podId,
                WasRepublished: true,
                NextRefresh: expiresAt.AddHours(-6));
        }
        catch (Exception ex)
        {
            _logger.LogError("[PodDhtPublisher] Error refreshing pod {PodId}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(podId), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            return new PodRefreshResult(
                Success: false,
                PodId: podId,
                WasRepublished: false,
                NextRefresh: DateTimeOffset.MinValue,
                ErrorMessage: "Failed to refresh pod publication");
        }
    }

    /// <inheritdoc/>
    public Task<PodPublishingStats> GetStatsAsync(CancellationToken cancellationToken = default)
    {
        // Clean up expired publications
        var expired = _publishedPods.Where(kvp => kvp.Value.ExpiresAt < DateTimeOffset.UtcNow)
                                   .Select(kvp => kvp.Key)
                                   .ToList();

        foreach (var podId in expired)
        {
            _publishedPods.TryRemove(podId, out _);
            Interlocked.Increment(ref _expiredPublications);
            Interlocked.Decrement(ref _activePublications);
        }

        var averagePublishTime = _totalPublished > 0
            ? TimeSpan.FromMilliseconds(_totalPublishTimeMs / _totalPublished)
            : TimeSpan.Zero;

        return Task.FromResult(new PodPublishingStats(
            TotalPublished: _totalPublished,
            ActivePublications: _activePublications,
            ExpiredPublications: _expiredPublications,
            FailedPublications: _failedPublications,
            AveragePublishTime: averagePublishTime,
            PublicationsByDomain: _publicationsByDomain.ToDictionary(kvp => kvp.Key, kvp => kvp.Value),
            PublicationsByVisibility: _publicationsByVisibility.ToDictionary(kvp => kvp.Key, kvp => kvp.Value),
            LastPublishOperation: _lastPublishOperation));
    }

    // Helper methods
    private static string GetDhtKey(string podId) => $"pod:{podId}:meta";

    private SignedPod CreateSignedPod(Pod pod)
    {
        var signedAt = DateTimeOffset.UtcNow;

        // Create a control envelope for the pod data
        var envelope = new ControlEnvelope
        {
            Type = "pod-metadata",
            Payload = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(pod),
            TimestampUnixMs = signedAt.ToUnixTimeMilliseconds()
        };

        // Sign the envelope
        var signedEnvelope = _signer.Sign(envelope);

        return new SignedPod
        {
            Pod = pod,
            SignedAt = signedAt,
            Signature = signedEnvelope.Signature,
            PublicKey = signedEnvelope.PublicKey
        };
    }

    private async Task<SignedPod?> GetSignedPodAsync(string dhtKey, CancellationToken cancellationToken)
    {
        var raw = await _dhtClient.GetRawAsync(dhtKey, cancellationToken).ConfigureAwait(false);
        return raw == null ? null : JsonSerializer.Deserialize<SignedPod>(raw);
    }

    private static byte[] SerializeSignedPod(SignedPod signedPod)
    {
        return JsonSerializer.SerializeToUtf8Bytes(signedPod);
    }

    private bool VerifyPodSignature(SignedPod signedPod)
    {
        try
        {
            // Create the envelope that would have been signed
            var envelope = new ControlEnvelope
            {
                Type = "pod-metadata",
                Payload = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(signedPod.Pod),
                TimestampUnixMs = signedPod.SignedAt.ToUnixTimeMilliseconds(),
                Signature = signedPod.Signature,
                PublicKey = signedPod.PublicKey
            };

            return _signer.Verify(envelope);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Signed pod metadata for DHT storage.
    /// </summary>
    private sealed class SignedPod
    {
        public Pod Pod { get; set; } = new();
        public DateTimeOffset SignedAt { get; set; }
        public string Signature { get; set; } = string.Empty;
        public string PublicKey { get; set; } = string.Empty;
    }

    /// <summary>
    /// Information about a published pod.
    /// </summary>
    private record PublishedPodInfo(
        string PodId,
        string DhtKey,
        DateTimeOffset PublishedAt,
        DateTimeOffset ExpiresAt,
        string OwnerSignature);
}
