// <copyright file="NetworkActivity.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Per-daemon observations. No peer addresses, identifiers or payloads are retained.</summary>
public sealed class NetworkActivity(TimeProvider? clock = null)
{
    private readonly TimeProvider time = clock ?? TimeProvider.System;
    private readonly Dictionary<string, (DateTimeOffset At, bool Sent)> latest = new();

    internal void Observe(NetworkService service, bool sent = false)
    {
        lock (latest)
        {
            latest[service.ToString()] = (time.GetUtcNow(), sent);
        }
    }

    internal IReadOnlyDictionary<string, NetworkObservation> Snapshot()
    {
        lock (latest)
        {
            var now = time.GetUtcNow();
            return latest.ToDictionary(
                entry => System.Text.Json.JsonNamingPolicy.CamelCase.ConvertName(entry.Key),
                entry => new NetworkObservation(
                    entry.Value.At,
                    entry.Value.At <= now && now - entry.Value.At < TimeSpan.FromMinutes(5),
                    entry.Value.Sent));
        }
    }
}

internal enum NetworkService
{
    Pods,
    Federation,
    Signals,
    VirtualSoulfind,
    Swarm,
}

/// <summary>A successful operation in the last five minutes counts as recent activity.</summary>
public sealed record NetworkObservation(DateTimeOffset At, bool Recent, bool Sent);
