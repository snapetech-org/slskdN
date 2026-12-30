// <copyright file="DhtRendezvousService.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.DhtRendezvous;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MonoTorrent;
using MonoTorrent.Connections.Dht;
using MonoTorrent.Dht;
using slskd.Common.IO;
using slskd.Integrations.VPN;
using slskd.Mesh;
using slskd.Mesh.Overlay;
using slskd.Mesh.Transport;
using LoggingSanitizer = slskd.Common.Security.LoggingSanitizer;

/// <summary>
/// Service for discovering and connecting to mesh peers via BitTorrent DHT rendezvous.
///
/// Uses MonoTorrent's DHT implementation to:
/// - Beacons: announce_peer on rendezvous infohash to advertise overlay port
/// - Seekers: get_peers on rendezvous infohash to discover beacons
/// </summary>
public sealed class DhtRendezvousService : BackgroundService, IDhtRendezvousService
{
    private const int DefaultBootstrapRouterPort = 6881;
    private readonly object _lifecycleSync = new();
    private readonly object _peerDiscoverySync = new();
    private readonly SemaphoreSlim _announceLock = new(1, 1);
    private readonly ILogger<DhtRendezvousService> _logger;
    private readonly IMeshOverlayServer _overlayServer;
    private readonly IMeshOverlayConnector _overlayConnector;
    private readonly MeshNeighborRegistry _registry;
    private readonly IMeshPeerManager _peerManager;
    private readonly DhtRendezvousOptions _options;
    private readonly string _exposureConfigurationId;
    private readonly OverlayOptions _overlayOptions;
    private readonly ILoggerFactory _loggerFactory;
    private readonly IControlDispatcher? _overlayDispatcher;
    private readonly ConnectionThrottler? _connectionThrottler;
    private readonly IOptions<OverlayOptions>? _overlayOptionsMonitor;
    private readonly IOptions<MeshOptions>? _meshOptions;
    private readonly DataOverlayOptions _dataOverlayOptions;
    private Task? _activePeerDiscoveryTask;
    private volatile Task? _stalledAnnounce;
    private static readonly TimeSpan AnnounceTimeout = TimeSpan.FromSeconds(30);
    private volatile int _vpnAdvertisedOverlayPort = 0;

    // MonoTorrent DHT components
    private DhtEngine? _dhtEngine;
    private IDhtListener? _dhtListener;

    // SECURITY: Use a bounded collection to prevent memory exhaustion
    private readonly ConcurrentDictionary<string, IPEndPoint> _discoveredPeers = new();
    private readonly ConcurrentDictionary<string, DateTimeOffset> _peerConnectionAttemptedAt = new();
    private readonly ConcurrentDictionary<string, int> _peerConnectionFailureCounts = new();
    private readonly ConcurrentDictionary<string, byte> _pendingPeerConnections = new();
    private const int MaxDiscoveredPeers = 1000;
    internal const int MaxConcurrentPeerConnectionAttempts = MeshOverlayConnector.MaxConcurrentAttempts;
    internal const int MaxOverlayStartAttempts = 30;
    private static readonly TimeSpan PeerReconnectInterval = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan MaxPeerReconnectInterval = TimeSpan.FromHours(1);
    private static readonly TimeSpan OverlayStartRetryDelay = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan SummaryLogInterval = TimeSpan.FromMinutes(2);
    private DateTimeOffset? _lastAnnounceTime;
    private DateTimeOffset? _lastDiscoveryTime;
    private DateTimeOffset? _lastSummaryLogTime;
    private DateTimeOffset? _startedAt;
    private long _totalDhtRecoveryAttempts;
    private long _lastDhtRecoveryAtUtcTicks;
    private long _lastDhtReadyAtUtcTicks;
    private long _lastSuccessfulDhtContactAtUtcTicks;
    private string? _lastDhtRecoveryReason;
    private long _totalPeersDiscovered;
    private long _totalCandidateEndpointsSeen;
    private long _totalCandidatesAccepted;
    private long _totalCandidatesSkippedDhtPort;
    private long _totalCandidatesSkippedDiscoveredCapacity;
    private long _totalCandidatesDeferredConnectorCapacity;
    private long _totalCandidatesSkippedReconnectBackoff;
    private long _totalConnectionsAttempted;
    private long _totalConnectionsSucceeded;
    private int _loadedSavedNodeTableBytes;
    private CancellationTokenSource? _backgroundInitializationCts;
    private Task? _backgroundInitializationTask;
    private bool _backgroundServiceStarted;

    // Rendezvous infohashes (SHA1 of key strings)
    private static readonly InfoHash MainInfohash = InfoHash.FromMemory(SHA1.HashData(Encoding.UTF8.GetBytes("slskdn-mesh-v1")));
    private static readonly InfoHash BackupInfohash1 = InfoHash.FromMemory(SHA1.HashData(Encoding.UTF8.GetBytes("slskdn-mesh-v1-backup-1")));
    private static readonly InfoHash BackupInfohash2 = InfoHash.FromMemory(SHA1.HashData(Encoding.UTF8.GetBytes("slskdn-mesh-v1-backup-2")));

    public DhtRendezvousService(
        ILogger<DhtRendezvousService> logger,
        IMeshOverlayServer overlayServer,
        IMeshOverlayConnector overlayConnector,
        MeshNeighborRegistry registry,
        IMeshPeerManager peerManager,
        DhtRendezvousOptions options,
        IOptions<OverlayOptions>? overlayOptions = null,
        ILoggerFactory? loggerFactory = null,
        IControlDispatcher? overlayDispatcher = null,
        ConnectionThrottler? connectionThrottler = null,
        IOptions<MeshOptions>? meshOptions = null,
        VPNService? vpnService = null,
        IOptions<DataOverlayOptions>? dataOverlayOptions = null)
    {
        _logger = logger;
        _overlayServer = overlayServer;
        _overlayConnector = overlayConnector;
        _registry = registry;
        _peerManager = peerManager;
        _options = options;
        _exposureConfigurationId = ExposureConfigurationId(options);
        _overlayOptions = overlayOptions?.Value ?? new OverlayOptions();
        _loggerFactory = loggerFactory ?? Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance;
        _overlayDispatcher = overlayDispatcher;
        _connectionThrottler = connectionThrottler;
        _overlayOptionsMonitor = overlayOptions;
        _meshOptions = meshOptions;
        _dataOverlayOptions = dataOverlayOptions?.Value ?? new DataOverlayOptions();

        if (vpnService is not null && _options.VpnPortSyncMode != VpnOverlayPortSyncMode.Disabled)
        {
            if (_options.VpnPortSyncMode == VpnOverlayPortSyncMode.Primary)
            {
                // Standard VPN clients that expose a single forwarded port (e.g. stock gluetun).
                if (vpnService.Status.ForwardedPort is int fp && fp > 0)
                    _vpnAdvertisedOverlayPort = fp;

                vpnService.PrimaryForwardedPortChanged += (_, port) =>
                {
                    var prev = _vpnAdvertisedOverlayPort;
                    _vpnAdvertisedOverlayPort = port;
                    if (prev != port)
                    {
                        _logger.LogInformation(
                            "VPN primary forwarded port changed: {Prev} -> {New}; re-announcing to DHT",
                            prev, port);
                        QueueAnnounceAfterVpnPortChange();
                    }
                };
            }
            else if (_options.VpnPortSyncMode == VpnOverlayPortSyncMode.TargetPort)
            {
                // Multi-slot VPN forwarding: match the forward entry whose local target port equals overlay_port.
                foreach (var forward in vpnService.Status.PortForwards)
                {
                    if (forward.TargetPort == _options.OverlayPort && forward.PublicPort > 0)
                        _vpnAdvertisedOverlayPort = forward.PublicPort;
                }

                vpnService.PortForwardChanged += (_, forward) =>
                {
                    if (forward.TargetPort != _options.OverlayPort)
                        return;

                    var prev = _vpnAdvertisedOverlayPort;
                    _vpnAdvertisedOverlayPort = forward.PublicPort;

                    if (prev != forward.PublicPort)
                    {
                        _logger.LogInformation(
                            "VPN port forward for overlay port {Local} changed: {Prev} -> {New}; re-announcing to DHT",
                            _options.OverlayPort, prev, forward.PublicPort);
                        QueueAnnounceAfterVpnPortChange();
                    }
                };
            }
        }
    }

    public bool IsBeaconCapable { get; private set; }
    public bool IsDhtRunning => _dhtEngine?.State == DhtState.Ready;
    public int DhtNodeCount => _dhtEngine?.NodeCount ?? 0;
    public int DiscoveredPeerCount => _discoveredPeers.Values.Count;
    public int ActiveMeshConnections => _registry.Count;

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        var shouldStartBackgroundService = false;

        lock (_lifecycleSync)
        {
            if (!_backgroundServiceStarted)
            {
                _backgroundServiceStarted = true;
                shouldStartBackgroundService = true;
            }
        }

        if (shouldStartBackgroundService)
        {
            await base.StartAsync(cancellationToken).ConfigureAwait(false);
        }

        if (!_options.Enabled)
        {
            _logger.LogInformation("DHT rendezvous is disabled");
            return;
        }

        _logger.LogInformation(_options.LanOnly
            ? "Starting LAN-only mesh rendezvous service"
            : "Starting DHT rendezvous service with MonoTorrent DHT");

        lock (_lifecycleSync)
        {
            if (_dhtEngine is not null || _startedAt is not null || _backgroundInitializationTask is { IsCompleted: false })
            {
                return;
            }

            CancelBackgroundInitializationNoLock();

            var backgroundInitializationCts = new CancellationTokenSource();
            _backgroundInitializationCts = backgroundInitializationCts;
            _backgroundInitializationTask = StartBackgroundInitializationAsync(backgroundInitializationCts.Token);
        }
    }

    private async Task StartBackgroundInitializationAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Run(async () =>
            {
                // Initialize MonoTorrent DHT
                await InitializeDhtAsync(cancellationToken).ConfigureAwait(false);

                await InitializeOverlayAsync(cancellationToken).ConfigureAwait(false);
                _logger.LogInformation("DHT rendezvous service initialization complete");
            }, CancellationToken.None).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation("DHT rendezvous service initialization cancelled");
        }
        catch (Exception ex)
        {
            _logger.LogError("Failed to initialize DHT rendezvous service in background; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken = default)
    {
        CancellationTokenSource? backgroundInitializationCts;
        Task? backgroundInitializationTask;
        DhtEngine? dhtEngine;
        IDhtListener? dhtListener;
        var shouldStopBackgroundService = false;

        lock (_lifecycleSync)
        {
            shouldStopBackgroundService = _backgroundServiceStarted;
            _backgroundServiceStarted = false;
            backgroundInitializationCts = _backgroundInitializationCts;
            _backgroundInitializationCts = null;
            backgroundInitializationTask = _backgroundInitializationTask;
            _backgroundInitializationTask = null;
        }

        backgroundInitializationCts?.Cancel();

        if (backgroundInitializationTask != null)
        {
            await backgroundInitializationTask.ConfigureAwait(false);
        }

        backgroundInitializationCts?.Dispose();
        lock (_lifecycleSync)
        {
            dhtEngine = DetachDhtEngineNoLock();
            dhtListener = DetachDhtListenerNoLock();
            _startedAt = null;
            IsBeaconCapable = false;
        }

        _logger.LogInformation("Stopping DHT rendezvous service");

        try
        {
            // Save DHT state for faster restart
            if (dhtEngine is not null)
            {
                var dhtStatePath = Path.Combine(Program.AppDirectory, "dht_nodes.bin");
                var nodes = await dhtEngine.SaveNodesAsync();
                if (nodes.Length > 0)
                {
                    await AtomicFileWriter.WriteAllBytesAsync(dhtStatePath, nodes.ToArray(), cancellationToken);
                    _logger.LogDebug("Saved {Count} bytes of DHT state", nodes.Length);
                }

                await dhtEngine.StopAsync();
                dhtEngine.Dispose();
            }

            dhtListener?.Stop();
            await _overlayServer.StopAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Error during DHT shutdown; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
        }

        if (shouldStopBackgroundService)
        {
            await base.StopAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    Task IDhtRendezvousService.StopAsync(CancellationToken cancellationToken)
    {
        return StopAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Critical: never block host startup (BackgroundService.StartAsync runs until first await)
        await Task.Yield();

        if (!_options.Enabled)
        {
            _logger.LogInformation("DHT rendezvous disabled; skipping initialization wait and background loop");
            return;
        }

        var bootstrap = System.Diagnostics.Stopwatch.StartNew();
        var waitingForFirstReady = !_options.LanOnly;

        // Main loop
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (!_options.LanOnly)
                {
                    if (IsDhtRunning)
                    {
                        bootstrap.Reset();
                        waitingForFirstReady = false;
                    }
                    else if (!bootstrap.IsRunning)
                    {
                        bootstrap.Start();
                    }

                    var timeout = GetBootstrapTimeoutSeconds(_options, _loadedSavedNodeTableBytes);
                    if (bootstrap.Elapsed >= TimeSpan.FromSeconds(timeout) || _stalledAnnounce is { IsCompleted: false })
                    {
                        waitingForFirstReady = false;
                        bootstrap.Restart();
                        TryRestartDht();
                    }

                    if (waitingForFirstReady)
                    {
                        LogBootstrapStatusIfDue(bootstrap.Elapsed, timeout);
                        await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                        continue;
                    }
                }

                // Announce if beacon capable
                if (!_options.LanOnly && IsBeaconCapable && ShouldAnnounce())
                {
                    await AnnounceAsync(stoppingToken);
                }

                // Discover peers if needed
                if (!_options.LanOnly && _registry.NeedsMoreNeighbors && ShouldDiscover())
                {
                    await DiscoverPeersAsync(stoppingToken);
                }

                // Cleanup stale connections
                await _registry.CleanupStaleConnectionsAsync();
                LogPeriodicSummaryIfDue();
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Error in DHT rendezvous loop; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }

    public override void Dispose()
    {
        CancellationTokenSource? backgroundInitializationCts;
        DhtEngine? dhtEngine;
        IDhtListener? dhtListener;

        lock (_lifecycleSync)
        {
            _backgroundServiceStarted = false;
            backgroundInitializationCts = _backgroundInitializationCts;
            _backgroundInitializationCts = null;
            _backgroundInitializationTask = null;
            dhtEngine = DetachDhtEngineNoLock();
            dhtListener = DetachDhtListenerNoLock();
        }

        backgroundInitializationCts?.Cancel();
        backgroundInitializationCts?.Dispose();
        dhtListener?.Stop();
        dhtEngine?.Dispose();

        base.Dispose();
    }

    private async Task InitializeOverlayAsync(CancellationToken token)
    {
        IsBeaconCapable = await StartOverlayServerIfPossibleAsync(token).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        _startedAt = DateTimeOffset.UtcNow;
    }

    private void TryRestartDht()
    {
        lock (_lifecycleSync)
        {
            if (!_backgroundServiceStarted || _backgroundInitializationCts is null ||
                _backgroundInitializationTask is { IsCompleted: false } || _options.LanOnly ||
                (IsDhtRunning && _stalledAnnounce is not { IsCompleted: false }))
            {
                return;
            }

            var recoveryReason = _stalledAnnounce is { IsCompleted: false }
                ? "stalled-announce"
                : "bootstrap-timeout";
            Interlocked.Increment(ref _totalDhtRecoveryAttempts);
            Interlocked.Exchange(ref _lastDhtRecoveryAtUtcTicks, DateTimeOffset.UtcNow.UtcDateTime.Ticks);
            Volatile.Write(ref _lastDhtRecoveryReason, recoveryReason);

            _logger.LogWarning("Restarting stalled DHT on UDP port {Port} (state: {State}, nodes: {Nodes}, announcePending: {Pending}, recoveryAttempt: {RecoveryAttempt}, reason: {RecoveryReason})",
                _options.DhtPort, _dhtEngine?.State, DhtNodeCount, _stalledAnnounce is { IsCompleted: false },
                Interlocked.Read(ref _totalDhtRecoveryAttempts), recoveryReason);
            var engine = DetachDhtEngineNoLock();
            var listener = DetachDhtListenerNoLock();
            _lastAnnounceTime = null;
            _lastDiscoveryTime = null;
            lock (_peerDiscoverySync)
            {
                _activePeerDiscoveryTask = null;
            }

            // StopAsync cancels and joins this task before releasing the transport.
            _backgroundInitializationTask = RestartDhtAsync(engine, listener, _backgroundInitializationCts.Token);
        }
    }

    private async Task RestartDhtAsync(DhtEngine? engine, IDhtListener? listener, CancellationToken token)
    {
        await Task.Yield();
        try
        {
            listener?.Stop();
            engine?.Dispose();
            token.ThrowIfCancellationRequested();

            // A stale saved table must not strand every subsequent attempt.
            _loadedSavedNodeTableBytes = 0;
            await StartEngineAsync(token, loadSavedNodes: false).ConfigureAwait(false);
            if (_startedAt is null)
            {
                // Initial binding may have failed before the overlay was started.
                await InitializeOverlayAsync(token).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // Service shutdown.
        }
        catch (Exception ex)
        {
            _logger.LogWarning("DHT restart failed, will retry after bootstrap timeout. Exception: {Exception}",
                LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
        }
    }

    private async Task InitializeDhtAsync(CancellationToken cancellationToken)
    {
        if (_options.LanOnly)
        {
            // The installed engine falls back to public routers for an empty bootstrap list.
            // Keep shared overlay/QUIC UDP transport without creating a public DHT engine (ADR-0016).
            if (ShouldUseSharedMeshUdpListener(_options, _overlayOptions))
            {
                var sharedListener = CreateDhtListener(_options.DhtPort);
                try
                {
                    sharedListener.Start();
                    lock (_lifecycleSync)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        _dhtListener = sharedListener;
                    }
                }
                catch
                {
                    sharedListener.Stop();
                    throw;
                }
            }

            _logger.LogInformation("LAN-only mesh: public DHT engine, bootstrap, saved nodes, announcements and discovery are disabled; known-peer overlay transport remains available");
            return;
        }

        await StartEngineAsync(cancellationToken, loadSavedNodes: true).ConfigureAwait(false);
    }

    private async Task StartEngineAsync(CancellationToken cancellationToken, bool loadSavedNodes)
    {
        _logger.LogDebug("Initializing MonoTorrent DHT engine");

        DhtEngine? dhtEngine = null;
        IDhtListener? dhtListener = null;

        try
        {
            // Create DHT engine
            dhtEngine = new DhtEngine();

            // Subscribe to peer discovery events
            dhtEngine.PeersFound += OnPeersFound;
            dhtEngine.StateChanged += OnDhtStateChanged;

            // Use a stable UDP port so operators can forward or allow-list it explicitly.
            var dhtPort = _options.DhtPort;
            dhtListener = CreateDhtListener(dhtPort);

            if (dhtListener is null)
            {
                throw new InvalidOperationException("Failed to create DHT listener");
            }

            _logger.LogDebug("Created DHT listener for port {Port}", dhtPort);

            // Attach listener to engine
            await dhtEngine.SetListenerAsync(dhtListener);

            // Try to load saved DHT state
            var dhtStatePath = Path.Combine(Program.AppDirectory, "dht_nodes.bin");
            ReadOnlyMemory<byte> initialNodes = default;

            if (loadSavedNodes && File.Exists(dhtStatePath))
            {
                try
                {
                    initialNodes = await File.ReadAllBytesAsync(dhtStatePath, cancellationToken);
                    _loadedSavedNodeTableBytes = initialNodes.Length;
                    _logger.LogDebug("Loaded {Bytes} bytes of saved DHT state", initialNodes.Length);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning("Failed to load saved DHT state; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                }
            }

            var bootstrapRouters = CreateBootstrapRouters(_options.BootstrapRouters);
            await dhtEngine.SetBootstrapRoutersAsync(bootstrapRouters);

            if (initialNodes.Length > 0)
            {
                await dhtEngine.StartAsync(initialNodes);
            }
            else
            {
                await dhtEngine.StartAsync();
            }

            cancellationToken.ThrowIfCancellationRequested();

            // SECURITY: Verify we actually bound to the expected port after startup
            // Note: LocalEndPoint may not be available until after engine starts
            var actualEndpoint = dhtListener.LocalEndPoint;
            if (actualEndpoint is not null && actualEndpoint.Port != dhtPort)
            {
                _logger.LogWarning(
                    "DHT listener bound to unexpected port! Expected {Expected}, got {Actual}. Possible local attack.",
                    dhtPort,
                    actualEndpoint.Port);
            }

            _logger.LogInformation("DHT engine started on port {Port}, state: {State}",
                actualEndpoint?.Port ?? dhtPort, dhtEngine.State);

            lock (_lifecycleSync)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    throw new OperationCanceledException(cancellationToken);
                }

                _dhtEngine = dhtEngine;
                _dhtListener = dhtListener;
                dhtEngine = null;
                dhtListener = null;
            }
        }
        catch
        {
            if (dhtEngine is not null)
            {
                dhtEngine.PeersFound -= OnPeersFound;
                dhtEngine.StateChanged -= OnDhtStateChanged;
                dhtEngine.Dispose();
            }

            dhtListener?.Stop();
            throw;
        }
    }

    private IDhtListener CreateDhtListener(int dhtPort)
    {
        if (ShouldUseSharedMeshUdpListener(_options, _overlayOptions))
        {
            var quicBackendEndPoint = ShouldProxyQuicOnSharedDhtPort(_options, _overlayOptions)
                ? new IPEndPoint(IPAddress.Loopback, _overlayOptions.QuicBackendListenPort)
                : null;

            var quicDataBackendEndPoint = ShouldProxyDataQuicOnSharedDhtPort(_options, _overlayOptions, _dataOverlayOptions)
                ? new IPEndPoint(IPAddress.Loopback, _dataOverlayOptions.BackendListenPort)
                : null;

            return new SharedMeshUdpListener(
                new IPEndPoint(IPAddress.Any, dhtPort),
                quicBackendEndPoint,
                _loggerFactory.CreateLogger<SharedMeshUdpListener>(),
                _overlayDispatcher,
                _connectionThrottler,
                _overlayOptionsMonitor,
                _meshOptions,
                quicDataBackendEndPoint);
        }

        var factories = MonoTorrent.Factories.Default;
        return factories.CreateDhtListener(factories.CreateUdpListener(new IPEndPoint(IPAddress.Any, dhtPort)));
    }

    internal static bool ShouldShareDhtPortWithQuic(DhtRendezvousOptions dhtOptions, OverlayOptions overlayOptions)
    {
        return ShouldProxyQuicOnSharedDhtPort(dhtOptions, overlayOptions);
    }

    internal static bool ShouldUseSharedMeshUdpListener(DhtRendezvousOptions dhtOptions, OverlayOptions overlayOptions)
    {
        return dhtOptions.Enabled &&
               overlayOptions.Enable &&
               (overlayOptions.ListenPort == dhtOptions.DhtPort ||
                ShouldProxyQuicOnSharedDhtPort(dhtOptions, overlayOptions));
    }

    internal static IReadOnlyList<BootstrapRouter> CreateBootstrapRouters(IEnumerable<string>? configuredRouters)
    {
        return configuredRouters?
            .Where(router => !string.IsNullOrWhiteSpace(router))
            .Select(ParseBootstrapRouter)
            .Distinct()
            .ToArray() ?? Array.Empty<BootstrapRouter>();
    }

    private static BootstrapRouter ParseBootstrapRouter(string configuredRouter)
    {
        var value = configuredRouter.Trim();
        if (Uri.TryCreate($"udp://{value}", UriKind.Absolute, out var endpoint) &&
            !endpoint.IsDefaultPort &&
            string.IsNullOrEmpty(endpoint.UserInfo) &&
            endpoint.AbsolutePath == "/" &&
            string.IsNullOrEmpty(endpoint.Query) &&
            string.IsNullOrEmpty(endpoint.Fragment))
        {
            return new BootstrapRouter(endpoint.Host, endpoint.Port);
        }

        return new BootstrapRouter(value, DefaultBootstrapRouterPort);
    }

    internal static bool ShouldProxyQuicOnSharedDhtPort(DhtRendezvousOptions dhtOptions, OverlayOptions overlayOptions)
    {
        return dhtOptions.Enabled &&
               overlayOptions.Enable &&
               overlayOptions.EnableQuic &&
               overlayOptions.ShareQuicWithDhtPort &&
               overlayOptions.QuicListenPort == dhtOptions.DhtPort &&
               overlayOptions.QuicBackendListenPort != dhtOptions.DhtPort &&
               QuicRuntime.IsAvailable();
    }

    /// <summary>
    /// True when the mesh QUIC data-plane listener (<see cref="QuicDataServer"/>) should bind its
    /// loopback backend port and rely on <see cref="SharedMeshUdpListener"/> to proxy inbound
    /// traffic to it (by ALPN) instead of binding <see cref="DataOverlayOptions.ListenPort"/>
    /// directly and publicly.
    /// </summary>
    internal static bool ShouldProxyDataQuicOnSharedDhtPort(
        DhtRendezvousOptions dhtOptions,
        OverlayOptions overlayOptions,
        DataOverlayOptions dataOverlayOptions)
    {
        return dhtOptions.Enabled &&
               overlayOptions.Enable &&
               dataOverlayOptions.Enable &&
               dataOverlayOptions.ShareWithDhtPort &&
               dataOverlayOptions.ListenPort == dhtOptions.DhtPort &&
               dataOverlayOptions.BackendListenPort != dhtOptions.DhtPort &&
               QuicRuntime.IsAvailable();
    }

    private void OnPeersFound(object? sender, PeersFoundEventArgs e)
    {
        if (_options.LanOnly)
        {
            return;
        }

        _logger.LogDebug("[DHT EVENT] OnPeersFound fired - InfoHash: {Hash}, Peer count: {Count}, IsOurs: {IsOurs}",
            e.InfoHash, e.Peers.Count, IsOurRendezvousHash(e.InfoHash));

        // Check if this is for one of our rendezvous infohashes
        if (!IsOurRendezvousHash(e.InfoHash))
        {
            return;
        }

        _logger.LogDebug("DHT found {Count} peers for rendezvous hash {Hash}",
            e.Peers.Count, e.InfoHash);

        foreach (var peerInfo in e.Peers)
        {
            try
            {
                // PeerInfo contains a ConnectionUri with the peer address
                var uri = peerInfo.ConnectionUri;
                if (uri is null)
                {
                    continue;
                }

                // Parse IP and port from URI (format: ipv4://192.168.1.1:port or ipv6://[::1]:port)
                if (!IPAddress.TryParse(uri.Host, out var ip))
                {
                    _logger.LogDebug("Could not parse IP from peer URI: {Uri}", LoggingSanitizer.SanitizeExternalIdentifier(uri.ToString()));
                    continue;
                }

                var endpoint = new IPEndPoint(ip, uri.Port);
                var endpointKey = $"{ip}:{uri.Port}";
                Interlocked.Increment(ref _totalCandidateEndpointsSeen);

                if (IsLikelyDhtContactPort(endpoint.Port, _options.DhtPort, _options.OverlayPort))
                {
                    Interlocked.Increment(ref _totalCandidatesSkippedDhtPort);
                    _logger.LogDebug(
                        "Ignoring DHT rendezvous candidate {Endpoint} because it uses the configured DHT UDP port, not the TCP overlay port {OverlayPort}",
                        OverlayLogSanitizer.Endpoint(endpoint),
                        _options.OverlayPort);
                    continue;
                }

                // SECURITY: Cap discovered peers to prevent memory exhaustion
                if (_discoveredPeers.Count >= MaxDiscoveredPeers)
                {
                    Interlocked.Increment(ref _totalCandidatesSkippedDiscoveredCapacity);
                    _logger.LogDebug("Discovered peers at capacity ({Max}), skipping {Endpoint}", MaxDiscoveredPeers, OverlayLogSanitizer.Endpoint(endpoint));
                    continue;
                }

                Interlocked.Increment(ref _totalCandidatesAccepted);

                // Don't add ourselves or already-known peers
                if (_discoveredPeers.TryAdd(endpointKey, endpoint))
                {
                    Interlocked.Increment(ref _totalPeersDiscovered);
                    _logger.LogDebug("Discovered new mesh peer: {Endpoint}", OverlayLogSanitizer.Endpoint(endpoint));
                }

                PublishDiscoveredPeer(endpointKey, endpoint);
                SchedulePeerConnection(endpointKey, endpoint);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Failed to parse peer info: {Peer}; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(peerInfo.ToString()), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            }
        }
    }

    private void PublishDiscoveredPeer(string peerId, IPEndPoint endpoint)
    {
        _peerManager.UpdatePeerInfo(
            peerId,
            new List<IPEndPoint> { endpoint },
            version: "dht-discovered",
            supportsOnionRouting: false);
    }

    private void SchedulePeerConnection(string peerId, IPEndPoint endpoint)
    {
        var now = DateTimeOffset.UtcNow;
        var peer = _peerManager.GetPeer(peerId);
        _peerConnectionAttemptedAt.TryGetValue(peerId, out var lastAttempt);
        var reconnectInterval = GetPeerReconnectInterval(
            _peerConnectionFailureCounts.TryGetValue(peerId, out var failureCount)
                ? failureCount
                : 0);

        if (_pendingPeerConnections.Count >= MaxConcurrentPeerConnectionAttempts)
        {
            Interlocked.Increment(ref _totalCandidatesDeferredConnectorCapacity);
            _logger.LogDebug(
                "Deferring DHT peer connection to {Endpoint}; {PendingCount}/{MaxPending} rendezvous attempts are already pending",
                OverlayLogSanitizer.Endpoint(endpoint),
                _pendingPeerConnections.Count,
                MaxConcurrentPeerConnectionAttempts);
            return;
        }

        if (!ShouldRetryPeerConnection(
                now,
                _peerConnectionAttemptedAt.ContainsKey(peerId) ? lastAttempt : null,
                _registry.IsConnectedTo(endpoint),
                peer?.SupportsOnionRouting == true,
                _pendingPeerConnections.ContainsKey(peerId),
                reconnectInterval))
        {
            if (_peerConnectionAttemptedAt.ContainsKey(peerId) &&
                lastAttempt != default &&
                now - lastAttempt < reconnectInterval &&
                !_registry.IsConnectedTo(endpoint) &&
                peer?.SupportsOnionRouting != true &&
                !_pendingPeerConnections.ContainsKey(peerId))
            {
                Interlocked.Increment(ref _totalCandidatesSkippedReconnectBackoff);
            }

            return;
        }

        if (!_pendingPeerConnections.TryAdd(peerId, 0))
        {
            return;
        }

        _peerConnectionAttemptedAt[peerId] = now;
        _ = TryConnectToPeerAsync(peerId, endpoint);
    }

    private async Task TryConnectToPeerAsync(string peerId, IPEndPoint endpoint)
    {
        var startedAt = DateTimeOffset.UtcNow;

        try
        {
            Interlocked.Increment(ref _totalConnectionsAttempted);
            var connected = await _overlayConnector.ConnectToCandidatesAsync(new[] { endpoint });
            if (connected > 0)
            {
                Interlocked.Increment(ref _totalConnectionsSucceeded);
                var latencyMs = Math.Max(1, (int)(DateTimeOffset.UtcNow - startedAt).TotalMilliseconds);
                _peerManager.UpdatePeerInfo(
                    peerId,
                    version: "overlay-verified",
                    supportsOnionRouting: true);
                _peerManager.RecordConnectionSuccess(peerId, latencyMs);
                _peerConnectionFailureCounts.TryRemove(peerId, out _);
                return;
            }

            _peerManager.RecordConnectionFailure(peerId);
            RecordPeerConnectionFailure(peerId);
        }
        catch (Exception ex)
        {
            _peerManager.RecordConnectionFailure(peerId);
            RecordPeerConnectionFailure(peerId);
            _logger.LogDebug("Failed to connect to discovered peer {Endpoint}; exception: {Exception}", OverlayLogSanitizer.Endpoint(endpoint), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
        }
        finally
        {
            _pendingPeerConnections.TryRemove(peerId, out _);
        }
    }

    internal static bool ShouldRetryPeerConnection(
        DateTimeOffset now,
        DateTimeOffset? lastAttempt,
        bool isConnected,
        bool isVerified,
        bool isPending,
        TimeSpan reconnectInterval)
    {
        if (isConnected || isVerified || isPending)
        {
            return false;
        }

        return !lastAttempt.HasValue || now - lastAttempt.Value >= reconnectInterval;
    }

    internal static TimeSpan GetPeerReconnectInterval(int consecutiveFailures)
    {
        if (consecutiveFailures <= 1)
        {
            return PeerReconnectInterval;
        }

        var minutes = consecutiveFailures switch
        {
            2 => 15,
            3 => 30,
            _ => 60,
        };

        var interval = TimeSpan.FromMinutes(minutes);
        return interval <= MaxPeerReconnectInterval ? interval : MaxPeerReconnectInterval;
    }

    internal static int GetBootstrapTimeoutSeconds(DhtRendezvousOptions options, int savedNodeTableBytes)
    {
        if (options.LanOnly)
        {
            return Math.Max(1, options.LanOnlyBootstrapTimeoutSeconds);
        }

        if (savedNodeTableBytes <= 0)
        {
            return Math.Max(1, options.ColdBootstrapTimeoutSeconds);
        }

        return Math.Max(1, options.BootstrapTimeoutSeconds);
    }

    private void RecordPeerConnectionFailure(string peerId)
    {
        _peerConnectionFailureCounts.AddOrUpdate(peerId, 1, (_, count) => Math.Min(count + 1, 4));
    }

    internal static bool IsLikelyDhtContactPort(int candidatePort, int dhtPort, int overlayPort)
    {
        return dhtPort > 0 &&
               candidatePort == dhtPort &&
               candidatePort != overlayPort;
    }

    private void OnDhtStateChanged(object? sender, EventArgs e)
    {
        var dhtEngine = sender as DhtEngine;
        if (dhtEngine?.State == DhtState.Ready)
        {
            Interlocked.Exchange(ref _lastDhtReadyAtUtcTicks, DateTimeOffset.UtcNow.UtcDateTime.Ticks);
        }

        _logger.LogInformation("DHT state changed to: {State}, nodes: {NodeCount}",
            dhtEngine?.State ?? _dhtEngine?.State, dhtEngine?.NodeCount ?? _dhtEngine?.NodeCount ?? 0);
    }

    private bool IsOurRendezvousHash(InfoHash hash)
    {
        return hash.Equals(MainInfohash) ||
               hash.Equals(BackupInfohash1) ||
               hash.Equals(BackupInfohash2);
    }

    public async Task<int> DiscoverPeersAsync(CancellationToken cancellationToken = default)
    {
        if (_options.LanOnly)
        {
            return 0;
        }

        var dhtEngine = _dhtEngine;
        if (dhtEngine is null || dhtEngine.State != DhtState.Ready)
        {
            _logger.LogWarning("Cannot discover peers - DHT not ready (state: {State})", dhtEngine?.State);
            return 0;
        }

        _logger.LogInformation("Running DHT peer discovery (get_peers) - DHT state: {State}, nodes: {NodeCount}",
            dhtEngine.State, dhtEngine.NodeCount);
        _lastDiscoveryTime = DateTimeOffset.UtcNow;

        var beforeCount = _totalPeersDiscovered;

        // Query all rendezvous infohashes. MonoTorrent 3.9 exposes these as
        // asynchronous operations; keep one bounded batch in flight so repeated
        // discovery requests do not pile up while the DHT is slow.
        var lookupTask = StartPeerDiscoveryTask(dhtEngine);

        try
        {
            await lookupTask.WaitAsync(TimeSpan.FromSeconds(5), cancellationToken).ConfigureAwait(false);
        }
        catch (TimeoutException)
        {
            _logger.LogDebug("DHT peer discovery is still in progress after the 5 second observation window");
        }

        var newPeers = (int)(_totalPeersDiscovered - beforeCount);
        _logger.LogInformation("DHT discovery found {Count} new peers (total: {Total})", newPeers, _totalPeersDiscovered);

        return newPeers;
    }

    public async Task AnnounceAsync(CancellationToken cancellationToken = default)
    {
        if (_options.LanOnly)
        {
            return;
        }

        if (!IsBeaconCapable)
        {
            _logger.LogWarning("Cannot announce - not beacon capable");
            return;
        }

        var dhtEngine = _dhtEngine;
        if (dhtEngine is null || dhtEngine.State != DhtState.Ready)
        {
            _logger.LogInformation("DHT announce deferred until ready (state: {State})", dhtEngine?.State);
            return;
        }

        var advertisedOverlayPort = _vpnAdvertisedOverlayPort > 0
            ? _vpnAdvertisedOverlayPort
            : _options.EffectiveOverlayPort;

        _logger.LogDebug("Announcing to DHT (announce_peer) with overlay port {Port}", advertisedOverlayPort);

        await _announceLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (dhtEngine != _dhtEngine || _stalledAnnounce is { IsCompleted: false })
            {
                return;
            }

            // Announce sequentially to avoid issuing concurrent DHT traversals.
            foreach (var infoHash in new[] { MainInfohash, BackupInfohash1, BackupInfohash2 })
            {
                cancellationToken.ThrowIfCancellationRequested();
                var announce = dhtEngine.AnnounceWithResponseAsync(infoHash, advertisedOverlayPort);
                if (!await WaitForAnnounceAsync(announce, AnnounceTimeout, cancellationToken).ConfigureAwait(false))
                {
                    lock (_lifecycleSync)
                    {
                        if (dhtEngine == _dhtEngine)
                        {
                            _stalledAnnounce = announce;
                        }
                    }

                    _logger.LogWarning("DHT announce timed out after {Seconds}s. Continuing peer discovery.", AnnounceTimeout.TotalSeconds);
                    return;
                }

                if (!await announce.ConfigureAwait(false) || dhtEngine != _dhtEngine)
                {
                    _logger.LogDebug("DHT announcement was not acknowledged by the active engine");
                    return;
                }

                RecordSuccessfulDhtContact();
            }

            _lastAnnounceTime = DateTimeOffset.UtcNow;
        }
        finally
        {
            _announceLock.Release();
        }

        _logger.LogInformation("Announced overlay port {Port} to DHT on {Count} infohashes",
            advertisedOverlayPort, 3);
    }

    internal static async Task<bool> WaitForAnnounceAsync(Task announce, TimeSpan timeout, CancellationToken token)
    {
        try
        {
            await announce.WaitAsync(timeout, token).ConfigureAwait(false);
            return true;
        }
        catch (TimeoutException)
        {
            return false;
        }
        finally
        {
            // MonoTorrent has no cancellation parameter. Observe faults even after the caller leaves.
            _ = announce.ContinueWith(static task => { _ = task.Exception; }, CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
        }
    }

    private Task StartPeerDiscoveryTask(DhtEngine dhtEngine)
    {
        lock (_peerDiscoverySync)
        {
            if (dhtEngine != _dhtEngine)
            {
                return Task.CompletedTask;
            }

            if (_activePeerDiscoveryTask is { IsCompleted: false })
            {
                return _activePeerDiscoveryTask;
            }

            _activePeerDiscoveryTask = QueryRendezvousInfohashesAsync(dhtEngine);
            return _activePeerDiscoveryTask;
        }
    }

    private async Task QueryRendezvousInfohashesAsync(DhtEngine dhtEngine)
    {
        var infoHashes = new[] { MainInfohash, BackupInfohash1, BackupInfohash2 };
        for (var index = 0; index < infoHashes.Length; index++)
        {
            if (dhtEngine.Disposed)
            {
                return;
            }

            try
            {
                _logger.LogInformation("Querying DHT for rendezvous infohash {Index}: {Hash}", index + 1, infoHashes[index]);
                if (await dhtEngine.GetPeersWithResponseAsync(infoHashes[index]).ConfigureAwait(false) &&
                    dhtEngine == _dhtEngine)
                {
                    RecordSuccessfulDhtContact();
                }
            }
            catch (Exception ex)
            {
                if (dhtEngine.Disposed)
                {
                    _logger.LogDebug("DHT peer discovery stopped because the engine was disposed; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                    return;
                }

                _logger.LogWarning("DHT peer discovery failed for rendezvous infohash {Hash}; exception: {Exception}", LoggingSanitizer.SanitizeHash(infoHashes[index].ToString()), LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            }
        }
    }

    private void QueueAnnounceAfterVpnPortChange()
    {
        _ = AnnounceAfterVpnPortChangeAsync();
    }

    private async Task AnnounceAfterVpnPortChangeAsync()
    {
        try
        {
            await AnnounceAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("DHT re-announce failed after VPN forwarded-port change; exception: {Exception}", LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
        }
    }

    public IReadOnlyList<IPEndPoint> GetDiscoveredPeers()
    {
        return _discoveredPeers.Values.ToList();
    }

    public IReadOnlyList<MeshPeerInfo> GetMeshPeers()
    {
        return _registry.GetPeerInfo();
    }

    // Scope the UI acknowledgment to configured exposure, without putting
    // the router list in the browser or invalidating it on health changes.
    internal static string ExposureConfigurationId(DhtRendezvousOptions options)
        => Compute.Sha256Hash(System.Text.Json.JsonSerializer.Serialize(new
        {
            options.Enabled,
            options.LanOnly,
            options.DhtPort,
            options.EffectiveOverlayPort,
            options.BootstrapRouters,
            options.EnableUpnp,
            options.EnableStun,
            options.VpnPortSync,
        }));

    public DhtRendezvousStats GetStats()
    {
        return new DhtRendezvousStats
        {
            IsEnabled = _options.Enabled,
            LanOnly = _options.LanOnly,
            ExposureConfigurationId = _exposureConfigurationId,
            IsBeaconCapable = IsBeaconCapable,
            IsDhtRunning = IsDhtRunning,
            DhtNodeCount = DhtNodeCount,
            DhtState = _dhtEngine?.State.ToString() ?? "NotStarted",
            DiscoveredPeerCount = DiscoveredPeerCount,
            ActiveMeshConnections = ActiveMeshConnections,
            VerifiedBeaconCount = (int)_totalConnectionsSucceeded,
            TotalPeersDiscovered = _totalPeersDiscovered,
            TotalCandidateEndpointsSeen = _totalCandidateEndpointsSeen,
            TotalCandidatesAccepted = _totalCandidatesAccepted,
            TotalCandidatesSkippedDhtPort = _totalCandidatesSkippedDhtPort,
            TotalCandidatesSkippedDiscoveredCapacity = _totalCandidatesSkippedDiscoveredCapacity,
            TotalCandidatesDeferredConnectorCapacity = _totalCandidatesDeferredConnectorCapacity,
            TotalCandidatesSkippedReconnectBackoff = _totalCandidatesSkippedReconnectBackoff,
            TotalConnectionsAttempted = _totalConnectionsAttempted,
            TotalConnectionsSucceeded = _totalConnectionsSucceeded,
            LastAnnounceTime = _lastAnnounceTime,
            LastDiscoveryTime = _lastDiscoveryTime,
            StartedAt = _startedAt,
            TotalDhtRecoveryAttempts = Interlocked.Read(ref _totalDhtRecoveryAttempts),
            LastDhtRecoveryAt = ReadUtcTimestamp(Interlocked.Read(ref _lastDhtRecoveryAtUtcTicks)),
            LastDhtRecoveryReason = Volatile.Read(ref _lastDhtRecoveryReason),
            LastDhtReadyAt = ReadUtcTimestamp(Interlocked.Read(ref _lastDhtReadyAtUtcTicks)),
            LastSuccessfulDhtContactAt = ReadUtcTimestamp(Interlocked.Read(ref _lastSuccessfulDhtContactAtUtcTicks)),
            RendezvousInfohashes = new[]
            {
                MainInfohash.ToHex(),
                BackupInfohash1.ToHex(),
                BackupInfohash2.ToHex(),
            },
        };
    }

    private static DateTimeOffset? ReadUtcTimestamp(long utcTicks)
    {
        return utcTicks > 0 ? new DateTimeOffset(utcTicks, TimeSpan.Zero) : null;
    }

    private void RecordSuccessfulDhtContact(DateTimeOffset? completedAt = null)
    {
        var timestamp = completedAt ?? DateTimeOffset.UtcNow;
        Interlocked.Exchange(ref _lastSuccessfulDhtContactAtUtcTicks, timestamp.UtcDateTime.Ticks);
    }

    /// <summary>
    /// Add a peer endpoint manually (for testing or configuration).
    /// </summary>
    public void AddPeerEndpoint(IPEndPoint endpoint)
    {
        var key = $"{endpoint.Address}:{endpoint.Port}";
        if (_discoveredPeers.TryAdd(key, endpoint))
        {
            _logger.LogDebug("Added manual peer endpoint {Endpoint}", OverlayLogSanitizer.Endpoint(endpoint));
        }
    }

    private bool ShouldAnnounce()
    {
        if (_lastAnnounceTime is null)
        {
            return true;
        }

        return DateTimeOffset.UtcNow - _lastAnnounceTime.Value > TimeSpan.FromSeconds(_options.AnnounceIntervalSeconds);
    }

    private bool ShouldDiscover()
    {
        if (_lastDiscoveryTime is null)
        {
            return true;
        }

        return DateTimeOffset.UtcNow - _lastDiscoveryTime.Value > TimeSpan.FromSeconds(_options.DiscoveryIntervalSeconds);
    }

    private void LogBootstrapStatusIfDue(TimeSpan elapsed, int timeoutSeconds)
    {
        var now = DateTimeOffset.UtcNow;
        if (_lastSummaryLogTime.HasValue && now - _lastSummaryLogTime.Value < SummaryLogInterval)
        {
            return;
        }

        _lastSummaryLogTime = now;
        _logger.LogInformation(
            "DHT bootstrap pending: state={State} nodes={NodeCount} elapsedSeconds={ElapsedSeconds} timeoutSeconds={TimeoutSeconds} recoveryAttempts={RecoveryAttempts} lastRecoveryAt={LastRecoveryAt} recoveryReason={RecoveryReason} lastSuccessfulContact={LastSuccessfulDhtContactAt}",
            _dhtEngine?.State ?? DhtState.NotReady,
            DhtNodeCount,
            (long)elapsed.TotalSeconds,
            timeoutSeconds,
            Interlocked.Read(ref _totalDhtRecoveryAttempts),
            ReadUtcTimestamp(Interlocked.Read(ref _lastDhtRecoveryAtUtcTicks)),
            Volatile.Read(ref _lastDhtRecoveryReason) ?? "none",
            ReadUtcTimestamp(Interlocked.Read(ref _lastSuccessfulDhtContactAtUtcTicks)));
    }

    private void LogPeriodicSummaryIfDue()
    {
        var now = DateTimeOffset.UtcNow;
        if (_lastSummaryLogTime.HasValue && now - _lastSummaryLogTime.Value < SummaryLogInterval)
        {
            return;
        }

        _lastSummaryLogTime = now;
        var connectorStats = _overlayConnector.GetStats();
        var topFailures = new List<string>();

        AppendFailureReason(topFailures, "timeout", connectorStats.FailureReasons.ConnectTimeouts);
        AppendFailureReason(topFailures, "no-route", connectorStats.FailureReasons.NoRouteFailures);
        AppendFailureReason(topFailures, "conn-refused", connectorStats.FailureReasons.ConnectionRefusedFailures);
        AppendFailureReason(topFailures, "conn-reset", connectorStats.FailureReasons.ConnectionResetFailures);
        AppendFailureReason(topFailures, "tls-eof", connectorStats.FailureReasons.TlsEofFailures);
        AppendFailureReason(topFailures, "tls-handshake", connectorStats.FailureReasons.TlsHandshakeFailures);
        AppendFailureReason(topFailures, "protocol", connectorStats.FailureReasons.ProtocolHandshakeFailures);
        AppendFailureReason(topFailures, "registration", connectorStats.FailureReasons.RegistrationFailures);

        var degradedEndpoints = connectorStats.TopProblemEndpoints
            .Where(endpoint => endpoint.ConsecutiveFailureCount > 0)
            .Take(3)
            .Select(endpoint => $"{endpoint.Endpoint}:{endpoint.LastFailureReason}x{endpoint.ConsecutiveFailureCount}")
            .ToArray();

        var connectivity = DescribeOverlayConnectivity(
            ActiveMeshConnections,
            DiscoveredPeerCount,
            _totalConnectionsAttempted,
            _totalConnectionsSucceeded);

        _logger.LogInformation(
            "DHT/overlay summary: state={State} nodes={NodeCount} connectivity={Connectivity} activeMesh={ActiveMesh} discovered={Discovered} seen={Seen} accepted={Accepted} skippedPort={SkippedPort} skippedCapacity={SkippedCapacity} deferredCapacity={DeferredCapacity} retryBackoff={RetryBackoff} recoveryAttempts={RecoveryAttempts} lastRecoveryAt={LastRecoveryAt} recoveryReason={RecoveryReason} lastAnnounce={LastAnnounceAt} lastSuccessfulContact={LastSuccessfulDhtContactAt} attempts={Attempts} successes={Successes} cooldownSkips={CooldownSkips} failureMix=[{FailureMix}] degraded=[{DegradedEndpoints}]",
            _dhtEngine?.State ?? DhtState.NotReady,
            DhtNodeCount,
            connectivity,
            ActiveMeshConnections,
            DiscoveredPeerCount,
            _totalCandidateEndpointsSeen,
            _totalCandidatesAccepted,
            _totalCandidatesSkippedDhtPort,
            _totalCandidatesSkippedDiscoveredCapacity,
            _totalCandidatesDeferredConnectorCapacity,
            _totalCandidatesSkippedReconnectBackoff,
            Interlocked.Read(ref _totalDhtRecoveryAttempts),
            ReadUtcTimestamp(Interlocked.Read(ref _lastDhtRecoveryAtUtcTicks)),
            Volatile.Read(ref _lastDhtRecoveryReason) ?? "none",
            _lastAnnounceTime,
            ReadUtcTimestamp(Interlocked.Read(ref _lastSuccessfulDhtContactAtUtcTicks)),
            _totalConnectionsAttempted,
            _totalConnectionsSucceeded,
            connectorStats.EndpointCooldownSkips,
            topFailures.Count > 0 ? string.Join(", ", topFailures) : "none",
            degradedEndpoints.Length > 0 ? string.Join(", ", degradedEndpoints) : "none");
    }

    internal static string DescribeOverlayConnectivity(
        int activeMeshConnections,
        int discoveredPeerCount,
        long totalConnectionsAttempted,
        long totalConnectionsSucceeded)
    {
        if (activeMeshConnections > 0)
        {
            return "connected";
        }

        if (discoveredPeerCount <= 0)
        {
            return "searching-no-peers";
        }

        if (totalConnectionsAttempted <= 0)
        {
            return "peers-discovered-awaiting-connect";
        }

        if (totalConnectionsSucceeded <= 0)
        {
            return "opportunistic-peers-not-connected";
        }

        return "opportunistic-no-active-links";
    }

    private static void AppendFailureReason(ICollection<string> reasons, string label, long count)
    {
        if (count > 0)
        {
            reasons.Add($"{label}={count}");
        }
    }

    private async Task<bool> StartOverlayServerIfPossibleAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxOverlayStartAttempts; attempt++)
        {
            try
            {
                _logger.LogInformation("Starting overlay server on port {Port}", _options.OverlayPort);
                await _overlayServer.StartAsync(cancellationToken).ConfigureAwait(false);
                _logger.LogInformation("This client is beacon-capable on overlay port {Port}", _options.OverlayPort);
                return true;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (SocketException ex) when (ex.SocketErrorCode == SocketError.AddressAlreadyInUse && attempt < MaxOverlayStartAttempts)
            {
                _logger.LogWarning(
                    "Overlay port {Port} is still in use during startup; retrying bind attempt {Attempt}/{MaxAttempts} after {DelayMs}ms",
                    _options.OverlayPort,
                    attempt,
                    MaxOverlayStartAttempts,
                    (int)OverlayStartRetryDelay.TotalMilliseconds);
                await Task.Delay(OverlayStartRetryDelay, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Could not start overlay server on port {Port}; this node will connect to beacons but will not announce itself; exception: {Exception}", _options.OverlayPort, LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
                return false;
            }
        }

        _logger.LogWarning(
            "Could not start overlay server on port {Port} after {Attempts} attempts; this node will connect to beacons but will not announce itself",
            _options.OverlayPort,
            MaxOverlayStartAttempts);
        return false;
    }

    private void CancelBackgroundInitializationNoLock()
    {
        _backgroundInitializationCts?.Cancel();
        _backgroundInitializationCts?.Dispose();
        _backgroundInitializationCts = null;
        _backgroundInitializationTask = null;
    }

    private DhtEngine? DetachDhtEngineNoLock()
    {
        var dhtEngine = _dhtEngine;
        if (dhtEngine is null)
        {
            return null;
        }

        dhtEngine.PeersFound -= OnPeersFound;
        dhtEngine.StateChanged -= OnDhtStateChanged;
        _dhtEngine = null;
        _stalledAnnounce = null;

        return dhtEngine;
    }

    private IDhtListener? DetachDhtListenerNoLock()
    {
        var dhtListener = _dhtListener;
        _dhtListener = null;
        return dhtListener;
    }
}

/// <summary>
/// Configuration options for DHT rendezvous.
/// </summary>
public sealed class DhtRendezvousOptions
{
    /// <summary>
    /// Whether DHT rendezvous is enabled.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Port for the overlay TCP listener.
    /// </summary>
    public int OverlayPort { get; set; } = 50305;

    /// <summary>
    /// Public TCP overlay port announced to DHT peers. Defaults to <see cref="OverlayPort"/>.
    /// </summary>
    public int AdvertisedOverlayPort { get; set; }

    /// <summary>
    /// Public TCP overlay port to announce to peers.
    /// </summary>
    public int EffectiveOverlayPort => AdvertisedOverlayPort > 0 ? AdvertisedOverlayPort : OverlayPort;

    /// <summary>
    /// UDP port for DHT. Shares a public UDP socket with the mesh overlay control channel and
    /// QUIC (control- and data-plane) when their listen ports are configured to match this value
    /// (the default). Intentionally matches <see cref="slskd.Options.SoulseekOptions.ListenPort"/>'s
    /// default so a single port number covers both the TCP Soulseek peer listener and all UDP
    /// mesh/DHT/QUIC traffic.
    /// </summary>
    public int DhtPort { get; set; } = 50300;

    /// <summary>
    /// Bootstrap routers used to seed the public BitTorrent DHT when no saved node table is available.
    /// </summary>
    public string[] BootstrapRouters { get; set; } =
    {
        "router.bittorrent.com",
        "router.utorrent.com",
        "dht.transmissionbt.com",
    };

    /// <summary>
    /// HARDENING-2026-04-20 H12: disable all contact with the public BitTorrent DHT. Skips the
    /// bootstrap router list on engine start, so this node will not publish (ip, port) to any
    /// public rendezvous server — peer discovery is confined to whatever local / private
    /// transports (LAN multicast, locally-known peers, etc.) are still configured.
    /// Default <c>false</c>; operators who don't want their residential IP enumerable via the
    /// public DHT should flip this to <c>true</c>.
    /// </summary>
    public bool LanOnly { get; set; } = false;

    /// <summary>
    /// Interval between DHT announcements (seconds).
    /// </summary>
    public int AnnounceIntervalSeconds { get; set; } = 900; // 15 minutes

    /// <summary>
    /// Interval between DHT discovery cycles (seconds).
    /// </summary>
    public int DiscoveryIntervalSeconds { get; set; } = 600; // 10 minutes

    /// <summary>
    /// Minimum mesh neighbors before triggering discovery.
    /// </summary>
    public int MinNeighbors { get; set; } = 3;

    /// <summary>
    /// Warm bootstrap grace period in seconds when a saved DHT node table is present.
    /// </summary>
    public int BootstrapTimeoutSeconds { get; set; } = 120;

    /// <summary>
    /// Cold bootstrap grace period in seconds when no saved DHT node table is available.
    /// </summary>
    public int ColdBootstrapTimeoutSeconds { get; set; } = 180;

    /// <summary>
    /// LAN-only bootstrap grace period in seconds. This is shorter because public bootstrap routers are intentionally disabled.
    /// </summary>
    public int LanOnlyBootstrapTimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Enable UPnP/NAT-PMP port mapping.
    /// WARNING: UPnP has known security issues. Only enable if you understand the risks
    /// and need automatic port forwarding. Most users should manually configure port
    /// forwarding or use a VPN instead.
    /// Default: false (opt-in only)
    /// </summary>
    public bool EnableUpnp { get; set; } = false;

    /// <summary>
    /// Enable STUN for public IP detection.
    /// Uses external STUN servers to detect your public IP address.
    /// This is generally safe but does contact external servers.
    /// Default: true
    /// </summary>
    public bool EnableStun { get; set; } = true;

    /// <summary>
    /// Enable Soulseek username verification for overlay peers.
    /// Verifies that peers control the Soulseek account they claim by checking
    /// for a challenge token in their UserInfo description.
    /// Default: false (adds latency to handshake)
    /// </summary>
    public bool EnableUsernameVerification { get; set; } = false;

    /// <summary>
    /// Enable peer diversity checks (anti-eclipse attack protection).
    /// Ensures mesh neighbors come from diverse IP ranges and ASNs.
    /// Default: true
    /// </summary>
    public bool EnablePeerDiversity { get; set; } = true;

    /// <summary>
    /// Controls automatic synchronisation of the announced <c>advertised_overlay_port</c> from VPN port forwarding.
    /// Requires <c>integration.vpn.enabled: true</c> and <c>integration.vpn.port_forwarding: true</c>.
    /// <list type="bullet">
    ///   <item><c>disabled</c> – no sync; <c>advertised_overlay_port</c> is used as-is (default)</item>
    ///   <item><c>primary</c> – track the VPN's single forwarded port (<see cref="VPNStatus.ForwardedPort"/>); use this with a standard gluetun setup</item>
    ///   <item><c>target_port</c> – track the VPN port-forward entry whose local target port matches <c>overlay_port</c>; use this when the VPN exposes multiple forwarded ports and one specifically targets the overlay port</item>
    /// </list>
    /// </summary>
    public string VpnPortSync { get; set; } = "disabled";

    /// <summary>
    /// Parsed <see cref="VpnPortSync"/> value. Accepts documented config spellings such as
    /// <c>target_port</c> as well as CLR enum names such as <c>TargetPort</c>.
    /// </summary>
    public VpnOverlayPortSyncMode VpnPortSyncMode => ParseVpnPortSync(VpnPortSync);

    internal static VpnOverlayPortSyncMode ParseVpnPortSync(string? value)
    {
        return value?.Trim().Replace("-", string.Empty, StringComparison.Ordinal).Replace("_", string.Empty, StringComparison.Ordinal).ToLowerInvariant() switch
        {
            null or "" or "disabled" => VpnOverlayPortSyncMode.Disabled,
            "primary" => VpnOverlayPortSyncMode.Primary,
            "targetport" => VpnOverlayPortSyncMode.TargetPort,
            _ => throw new InvalidOperationException($"Invalid dht.vpn_port_sync value '{value}'. Expected disabled, primary, or target_port."),
        };
    }
}

/// <summary>
/// Determines how <see cref="DhtRendezvousService"/> follows VPN port-forward changes when
/// computing the port to announce to DHT peers.
/// </summary>
public enum VpnOverlayPortSyncMode
{
    /// <summary>No VPN sync. The static <c>advertised_overlay_port</c> (or <c>overlay_port</c>) is used.</summary>
    Disabled,

    /// <summary>
    /// Follow <see cref="VPNStatus.ForwardedPort"/> — the single port that most VPN clients (e.g. gluetun)
    /// forward on behalf of the container. When this port changes the DHT announcement is updated automatically.
    /// </summary>
    Primary,

    /// <summary>
    /// Follow the <see cref="VPNPortForward"/> entry whose <c>TargetPort</c> equals <c>overlay_port</c>.
    /// Intended for setups with multi-slot VPN port forwarding where the overlay port has its own dedicated slot.
    /// </summary>
    TargetPort,
}
