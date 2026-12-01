// <copyright file="DhtMeshServiceDirectory.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using slskd.Mesh;
using slskd.Mesh.Dht;
using slskd.Mesh.Transport;
using LoggingSanitizer = slskd.Common.Security.LoggingSanitizer;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace slskd.Mesh.ServiceFabric;

/// <summary>
/// DHT-backed implementation of IMeshServiceDirectory.
/// Uses DHT key pattern: svc:&lt;ServiceName&gt;
/// </summary>
public class DhtMeshServiceDirectory : IMeshServiceDirectory
{
    private readonly ILogger<DhtMeshServiceDirectory> _logger;
    private readonly IMeshDhtClient _dhtClient;
    private readonly IMeshServiceDescriptorValidator _validator;
    private readonly MeshServiceFabricOptions _options;
    private readonly SecurityEventLogger? _securityLogger;
    private readonly int _maxPayload;

    // Discovery metrics: peerId -> (queryCount, serviceNamesQueried, windowStart)
    private readonly ConcurrentDictionary<string, DiscoveryStats> _discoveryMetrics = new();
    private const int MaxDiscoveryIdentities = 2048;

    public DhtMeshServiceDirectory(
        ILogger<DhtMeshServiceDirectory> logger,
        IMeshDhtClient dhtClient,
        IMeshServiceDescriptorValidator validator,
        Microsoft.Extensions.Options.IOptions<MeshServiceFabricOptions> options,
        SecurityEventLogger? securityLogger = null,
        IOptions<MeshOptions>? meshOptions = null)
    {
        _logger = logger;
        _dhtClient = dhtClient;
        _validator = validator;
        _options = options.Value;
        _securityLogger = securityLogger;
        _maxPayload = meshOptions?.Value?.Security?.GetEffectiveMaxPayloadSize() ?? SecurityUtils.MaxRemotePayloadSize;
    }

    public async Task<IReadOnlyList<MeshServiceDescriptor>> FindByNameAsync(
        string serviceName,
        CancellationToken cancellationToken = default)
    {
        return await FindByNameAsync(serviceName, requestPeerId: null, cancellationToken);
    }

    public async Task<IReadOnlyList<MeshServiceDescriptor>> FindByNameAsync(
        string serviceName,
        string? requestPeerId,
        CancellationToken cancellationToken = default)
    {
        var normalizedServiceName = NormalizeKey(serviceName);
        var normalizedRequestPeerId = NormalizeKey(requestPeerId);

        if (string.IsNullOrWhiteSpace(normalizedServiceName))
        {
            _logger.LogWarning("[ServiceDirectory] FindByName called with empty service name");
            return Array.Empty<MeshServiceDescriptor>();
        }

        // Track discovery metrics if peer ID provided
        if (!string.IsNullOrWhiteSpace(normalizedRequestPeerId))
        {
            TrackDiscoveryQuery(normalizedRequestPeerId, normalizedServiceName);
        }

        try
        {
            var dhtKey = $"svc:{normalizedServiceName}";
            var rawValue = await _dhtClient.GetRawAsync(dhtKey, cancellationToken);

            if (rawValue == null || rawValue.Length == 0)
            {
                _logger.LogDebug("[ServiceDirectory] No DHT value found for service: {ServiceName}", LoggingSanitizer.SanitizeExternalIdentifier(normalizedServiceName));
                return Array.Empty<MeshServiceDescriptor>();
            }

            // Check DHT value size limit
            if (rawValue.Length > _options.MaxDhtValueBytes)
            {
                _logger.LogWarning(
                    "[ServiceDirectory] DHT value too large for {ServiceName}: {Size} > {Max}",
                    LoggingSanitizer.SanitizeExternalIdentifier(normalizedServiceName), rawValue.Length, _options.MaxDhtValueBytes);
                return Array.Empty<MeshServiceDescriptor>();
            }

            // Deserialize list of descriptors (safe parse: size/depth limits; MaxDhtValueBytes already enforced above)
            List<MeshServiceDescriptor>? descriptors;
            try
            {
                descriptors = SecurityUtils.ParseMessagePackSafely<List<MeshServiceDescriptor>>(rawValue, _maxPayload);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "[ServiceDirectory] Payload too large or invalid for {ServiceName}", LoggingSanitizer.SanitizeExternalIdentifier(normalizedServiceName));
                return Array.Empty<MeshServiceDescriptor>();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[ServiceDirectory] Failed to deserialize descriptors for {ServiceName}", LoggingSanitizer.SanitizeExternalIdentifier(normalizedServiceName));
                return Array.Empty<MeshServiceDescriptor>();
            }

            if (descriptors == null || descriptors.Count == 0)
            {
                return Array.Empty<MeshServiceDescriptor>();
            }

            // Validate and filter descriptors
            var validated = new List<MeshServiceDescriptor>();
            var seenServiceIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var descriptor in descriptors)
            {
                var normalizedDescriptor = NormalizeDescriptor(descriptor);
                if (normalizedDescriptor == null ||
                    !string.Equals(normalizedDescriptor.ServiceName, normalizedServiceName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var (isValid, reason) = await _validator.ValidateAsync(normalizedDescriptor);
                if (!isValid)
                {
                    _logger.LogDebug(
                        "[ServiceDirectory] Invalid descriptor for {ServiceName}: {Reason}",
                        LoggingSanitizer.SanitizeExternalIdentifier(normalizedServiceName), reason);
                    continue;
                }

                if (!seenServiceIds.Add(normalizedDescriptor.ServiceId))
                {
                    continue;
                }

                validated.Add(normalizedDescriptor);

                // Stop at max limit
                if (validated.Count >= _options.MaxDescriptorsPerLookup)
                {
                    break;
                }
            }

            _logger.LogInformation(
                "[ServiceDirectory] Found {Count} valid descriptors for service: {ServiceName}",
                validated.Count, LoggingSanitizer.SanitizeExternalIdentifier(normalizedServiceName));

            return validated;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[ServiceDirectory] Error finding service by name: {ServiceName}", LoggingSanitizer.SanitizeExternalIdentifier(normalizedServiceName));
            return Array.Empty<MeshServiceDescriptor>();
        }
    }

    public async Task<IReadOnlyList<MeshServiceDescriptor>> FindByIdAsync(
        string serviceId,
        CancellationToken cancellationToken = default)
    {
        return await FindByIdAsync(serviceId, requestPeerId: null, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<MeshServiceDescriptor>> FindByIdAsync(
        string serviceId,
        string? requestPeerId,
        CancellationToken cancellationToken = default)
    {
        var normalizedServiceId = NormalizeKey(serviceId);
        var normalizedRequestPeerId = NormalizeKey(requestPeerId);

        if (string.IsNullOrWhiteSpace(normalizedServiceId))
        {
            _logger.LogWarning("[ServiceDirectory] FindById called with empty service ID");
            return Array.Empty<MeshServiceDescriptor>();
        }

        // Track discovery metrics if peer ID provided
        if (!string.IsNullOrWhiteSpace(normalizedRequestPeerId))
        {
            TrackDiscoveryQuery(normalizedRequestPeerId, $"id:{normalizedServiceId}");
        }

        try
        {
            var rawValue = await _dhtClient.GetRawAsync($"svcid:{normalizedServiceId}", cancellationToken).ConfigureAwait(false);
            if (rawValue == null || rawValue.Length == 0)
            {
                _logger.LogDebug("[ServiceDirectory] No DHT value found for service ID: {ServiceId}", normalizedServiceId);
                return Array.Empty<MeshServiceDescriptor>();
            }

            if (rawValue.Length > _options.MaxDhtValueBytes)
            {
                _logger.LogWarning(
                    "[ServiceDirectory] DHT value too large for service ID {ServiceId}: {Size} > {Max}",
                    normalizedServiceId,
                    rawValue.Length,
                    _options.MaxDhtValueBytes);
                return Array.Empty<MeshServiceDescriptor>();
            }

            MeshServiceDescriptor? descriptor;
            try
            {
                descriptor = SecurityUtils.ParseMessagePackSafely<MeshServiceDescriptor>(rawValue, _maxPayload);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "[ServiceDirectory] Payload too large or invalid for service ID {ServiceId}", normalizedServiceId);
                return Array.Empty<MeshServiceDescriptor>();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[ServiceDirectory] Failed to deserialize descriptor for service ID {ServiceId}", normalizedServiceId);
                return Array.Empty<MeshServiceDescriptor>();
            }

            descriptor = NormalizeDescriptor(descriptor);
            if (descriptor == null ||
                !string.Equals(descriptor.ServiceId, normalizedServiceId, StringComparison.OrdinalIgnoreCase))
            {
                return Array.Empty<MeshServiceDescriptor>();
            }

            var (isValid, reason) = await _validator.ValidateAsync(descriptor).ConfigureAwait(false);
            if (!isValid)
            {
                _logger.LogDebug(
                    "[ServiceDirectory] Invalid descriptor for service ID {ServiceId}: {Reason}",
                    normalizedServiceId,
                    reason);
                return Array.Empty<MeshServiceDescriptor>();
            }

            return new[] { descriptor };
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[ServiceDirectory] Error finding service by ID: {ServiceId}", normalizedServiceId);
            return Array.Empty<MeshServiceDescriptor>();
        }
    }

    private static string NormalizeKey(string? value)
    {
        return value?.Trim() ?? string.Empty;
    }

    private static MeshServiceDescriptor? NormalizeDescriptor(MeshServiceDescriptor? descriptor)
    {
        if (descriptor == null)
        {
            return null;
        }

        var normalizedServiceId = NormalizeKey(descriptor.ServiceId);
        var normalizedServiceName = NormalizeKey(descriptor.ServiceName);
        var normalizedOwnerPeerId = NormalizeKey(descriptor.OwnerPeerId);
        if (string.IsNullOrWhiteSpace(normalizedServiceId) ||
            string.IsNullOrWhiteSpace(normalizedServiceName) ||
            string.IsNullOrWhiteSpace(normalizedOwnerPeerId) ||
            descriptor.Endpoint == null)
        {
            return null;
        }

        var normalizedMetadata = descriptor.Metadata != null && descriptor.Metadata.Count > 0
            ? descriptor.Metadata
                .Where(kvp => !string.IsNullOrWhiteSpace(kvp.Key))
                .GroupBy(kvp => NormalizeKey(kvp.Key), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    group => group.Key,
                    group => NormalizeKey(group.Last().Value),
                    StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, string>();

        return descriptor with
        {
            ServiceId = normalizedServiceId,
            ServiceName = normalizedServiceName,
            OwnerPeerId = normalizedOwnerPeerId,
            Version = NormalizeKey(descriptor.Version),
            Endpoint = descriptor.Endpoint with
            {
                Protocol = NormalizeKey(descriptor.Endpoint.Protocol),
                Host = NormalizeKey(descriptor.Endpoint.Host),
                Path = NormalizeKey(descriptor.Endpoint.Path),
            },
            Metadata = normalizedMetadata,
        };
    }

    /// <summary>
    /// Track discovery query for abuse detection.
    /// </summary>
    private void TrackDiscoveryQuery(string peerId, string serviceName)
    {
        var now = DateTimeOffset.UtcNow;
        var windowDuration = TimeSpan.FromMinutes(1);

        foreach (var expired in _discoveryMetrics
            .Where(entry => now - entry.Value.WindowStart > windowDuration)
            .Select(entry => entry.Key)
            .ToList())
        {
            _discoveryMetrics.TryRemove(expired, out _);
        }

        if (_discoveryMetrics.Count >= MaxDiscoveryIdentities && !_discoveryMetrics.ContainsKey(peerId))
        {
            return;
        }

        var stats = _discoveryMetrics.AddOrUpdate(
            peerId,
            _ => new DiscoveryStats
            {
                QueryCount = 1,
                ServiceNamesQueried = new HashSet<string> { serviceName },
                WindowStart = now
            },
            (_, existing) =>
            {
                // Reset window if expired
                if (now - existing.WindowStart > windowDuration)
                {
                    return new DiscoveryStats
                    {
                        QueryCount = 1,
                        ServiceNamesQueried = new HashSet<string> { serviceName },
                        WindowStart = now
                    };
                }

                // Return a new object rather than mutating in place: AddOrUpdate may call
                // the update delegate multiple times on CAS collision, so in-place mutation
                // would over-count QueryCount and duplicate-insert ServiceNamesQueried.
                return new DiscoveryStats
                {
                    QueryCount = existing.QueryCount + 1,
                    ServiceNamesQueried = new HashSet<string>(existing.ServiceNamesQueried) { serviceName },
                    WindowStart = existing.WindowStart,
                };
            });

        // Check for suspicious patterns
        DetectDiscoveryAbuse(peerId, stats);
    }

    /// <summary>
    /// Detect suspicious discovery patterns.
    /// </summary>
    private void DetectDiscoveryAbuse(string peerId, DiscoveryStats stats)
    {
        // Pattern 1: Enumeration (querying many different service names)
        if (stats.ServiceNamesQueried.Count > 10)
        {
            _securityLogger?.LogDiscoveryAbuse(
                peerId,
                "Enumeration",
                stats.QueryCount,
                stats.ServiceNamesQueried.Count);

            _logger.LogWarning(
                "[ServiceDirectory] Possible enumeration attack from {PeerId}: {Count} unique service names queried in last minute",
                peerId, stats.ServiceNamesQueried.Count);
        }

        // Pattern 2: Rapid-fire queries (too many queries per minute)
        if (stats.QueryCount > 50)
        {
            _securityLogger?.LogDiscoveryAbuse(
                peerId,
                "RapidFire",
                stats.QueryCount,
                stats.ServiceNamesQueried.Count);

            _logger.LogWarning(
                "[ServiceDirectory] Possible discovery spam from {PeerId}: {Count} queries in last minute",
                peerId, stats.QueryCount);
        }

        // Pattern 3: Scanning behavior (combination of high count + high diversity)
        if (stats.QueryCount > 30 && stats.ServiceNamesQueried.Count > 5)
        {
            _securityLogger?.LogDiscoveryAbuse(
                peerId,
                "Scanning",
                stats.QueryCount,
                stats.ServiceNamesQueried.Count);

            _logger.LogWarning(
                "[ServiceDirectory] Possible scanning behavior from {PeerId}: {QueryCount} queries, {UniqueCount} unique services",
                peerId, stats.QueryCount, stats.ServiceNamesQueried.Count);
        }
    }

    /// <summary>
    /// Get discovery metrics for monitoring.
    /// </summary>
    public DiscoveryMetrics GetDiscoveryMetrics()
    {
        var now = DateTimeOffset.UtcNow;
        var windowDuration = TimeSpan.FromMinutes(1);

        // Filter to recent activity only
        var recentStats = _discoveryMetrics
            .Where(kvp => now - kvp.Value.WindowStart <= windowDuration)
            .ToList();

        return new DiscoveryMetrics
        {
            TotalPeersTracked = _discoveryMetrics.Count,
            ActivePeersLastMinute = recentStats.Count,
            TotalQueriesLastMinute = recentStats.Sum(kvp => kvp.Value.QueryCount),
            SuspiciousPeers = recentStats
                .Where(kvp => kvp.Value.QueryCount > 30 || kvp.Value.ServiceNamesQueried.Count > 5)
                .Select(kvp => new SuspiciousPeerInfo
                {
                    PeerId = kvp.Key,
                    QueryCount = kvp.Value.QueryCount,
                    UniqueServiceCount = kvp.Value.ServiceNamesQueried.Count
                })
                .ToList()
        };
    }
}

/// <summary>
/// Discovery statistics per peer.
/// </summary>
internal class DiscoveryStats
{
    public int QueryCount { get; set; }
    public HashSet<string> ServiceNamesQueried { get; set; } = new();
    public DateTimeOffset WindowStart { get; set; }
}

/// <summary>
/// Discovery metrics for monitoring.
/// </summary>
public sealed record DiscoveryMetrics
{
    public int TotalPeersTracked { get; init; }
    public int ActivePeersLastMinute { get; init; }
    public int TotalQueriesLastMinute { get; init; }
    public List<SuspiciousPeerInfo> SuspiciousPeers { get; init; } = new();
}

/// <summary>
/// Information about a suspicious peer.
/// </summary>
public sealed record SuspiciousPeerInfo
{
    public string PeerId { get; init; } = string.Empty;
    public int QueryCount { get; init; }
    public int UniqueServiceCount { get; init; }
}
