// <copyright file="DhtExposureWarningService.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.DhtRendezvous;

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using LoggingSanitizer = slskd.Common.Security.LoggingSanitizer;

/// <summary>
///     Periodically reminds operators that public DHT rendezvous can expose this node's
///     network source address and, for beacon-capable nodes, its advertised overlay endpoint.
/// </summary>
/// <remarks>
///     <para>
///         Public mode sends UDP discovery traffic to configured bootstrap routers and the DHT
///         peers contacted during lookup. Those peers see the source address used by this node.
///         A beacon-capable node may also announce its reachable overlay endpoint under the shared
///         slskdN rendezvous keys. These are peer-discovery keys; Soulseek file hashes are not
///         announced in the DHT.
///     </para>
///     <para>
///         A one-shot log at startup is easy to miss. This service repeats an operator reminder
///         every 60 minutes while <c>Enabled</c> is true and <c>LanOnly</c> is false. Set
///         <c>LanOnly</c> to use private or local discovery paths, or set <c>Enabled</c> to false
///         to disable DHT peer discovery.
///     </para>
/// </remarks>
public sealed class DhtExposureWarningService : BackgroundService
{
    private const int IntervalMinutes = 60;

    private readonly IOptionsMonitor<slskd.Options> _options;
    private readonly ILogger<DhtExposureWarningService> _logger;

    public DhtExposureWarningService(IOptionsMonitor<slskd.Options> options, ILogger<DhtExposureWarningService> logger)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // BackgroundService.StartAsync blocks host startup until the first await, so yield immediately.
        await Task.Yield();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var dht = _options.CurrentValue.DhtRendezvous;

                if (dht != null && dht.Enabled && !dht.LanOnly)
                {
                    _logger.LogWarning(
                        "[DHT] Public rendezvous is enabled ({BootstrapCount} configured bootstrap routers). " +
                        "Routers and DHT peers contacted during discovery can observe this node's source address. " +
                        "Beacon-capable nodes may announce their reachable overlay endpoint under slskdN rendezvous " +
                        "keys; Soulseek file hashes are not announced. Set dht.lan_only: true to avoid public " +
                        "bootstrap and use private or local discovery paths, or dht.enabled: false to disable DHT.",
                        dht.BootstrapRouters?.Length ?? 0);
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug("[DHT] DhtExposureWarningService tick failed (non-fatal); exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            }

            try
            {
                await Task.Delay(TimeSpan.FromMinutes(IntervalMinutes), stoppingToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }
}
