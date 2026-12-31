// <copyright file="ILanDiscoveryService.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Identity;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

/// <summary>Service for LAN discovery via mDNS.</summary>
public interface ILanDiscoveryService : IDisposable
{
    /// <summary>Latest local announcement activity, without peer or host details.</summary>
    LanAdvertisementStatus? Advertisement => null;

    /// <summary>Start advertising this peer via mDNS.</summary>
    Task StartAdvertisingAsync(CancellationToken ct = default);

    /// <summary>Stop advertising.</summary>
    Task StopAdvertisingAsync();

    /// <summary>Browse for nearby peers.</summary>
    Task<IReadOnlyList<DiscoveredPeer>> BrowseAsync(CancellationToken ct = default);

    /// <summary>Event fired when a peer is discovered.</summary>
    event EventHandler<DiscoveredPeer>? PeerDiscovered;
}

/// <summary>A successful local multicast send does not establish receipt by a peer.</summary>
public sealed record LanAdvertisementStatus(bool Active, DateTimeOffset? LastSentAt)
{
    /// <summary>Expire activity after three missed ten-second announcements.</summary>
    public static LanAdvertisementStatus Snapshot(bool running, DateTimeOffset? lastSentAt, DateTimeOffset now)
        => new(running && lastSentAt is { } sent && sent <= now && now - sent < TimeSpan.FromSeconds(30), lastSentAt);
}

/// <summary>A peer discovered via mDNS.</summary>
public sealed class DiscoveredPeer
{
    public string PeerCode { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string PeerId { get; set; } = string.Empty;
    public string Endpoint { get; set; } = string.Empty; // "https://ip:port"
    public int Capabilities { get; set; }
}
