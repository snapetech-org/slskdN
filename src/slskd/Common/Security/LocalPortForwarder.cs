// <copyright file="LocalPortForwarder.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
using Microsoft.Extensions.Logging;
using slskd.Mesh;
using slskd.Mesh.ServiceFabric;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace slskd.Common.Security;

/// <summary>
/// Manages local port forwarding through VPN tunnels to remote services.
/// </summary>
public class LocalPortForwarder : IDisposable, IAsyncDisposable
{
    private readonly ILogger<LocalPortForwarder> _logger;
    private readonly IMeshServiceClient _meshClient;
    private readonly object _lifecycleLock = new();

    // Active forwarders: localPort -> ForwarderInstance
    private readonly ConcurrentDictionary<int, ForwarderInstance> _activeForwarders = new();

    // Forwarder instances track individual tunnel connections
    private readonly ConcurrentDictionary<string, ForwarderConnection> _activeConnections = new();
    private bool _disposed;

    public LocalPortForwarder(
        ILogger<LocalPortForwarder> logger,
        IMeshServiceClient meshClient)
    {
        _logger = logger;
        _meshClient = meshClient;
    }

    /// <summary>
    /// Starts forwarding a local port to a remote service through a VPN tunnel.
    /// </summary>
    /// <param name="localPort">The local port to listen on.</param>
    /// <param name="podId">The pod ID for the VPN tunnel.</param>
    /// <param name="destinationHost">The remote destination hostname/IP.</param>
    /// <param name="destinationPort">The remote destination port.</param>
    /// <param name="serviceName">Optional service name for registered services.</param>
    /// <returns>A task representing the forwarding operation.</returns>
    public Task StartForwardingAsync(
        int localPort,
        string podId,
        string destinationHost,
        int destinationPort,
        string? serviceName = null)
    {
        try
        {
            StartForwarding(localPort, podId, destinationHost, destinationPort, serviceName);
            return Task.CompletedTask;
        }
        catch (Exception exception)
        {
            return Task.FromException(exception);
        }
    }

    private void StartForwarding(
        int localPort,
        string podId,
        string destinationHost,
        int destinationPort,
        string? serviceName)
    {
        var forwarder = new ForwarderInstance(
            localPort,
            podId,
            destinationHost,
            destinationPort,
            serviceName,
            this,
            _logger);

        lock (_lifecycleLock)
        {
            if (_disposed)
            {
                forwarder.Dispose();
                throw new ObjectDisposedException(nameof(LocalPortForwarder));
            }

            // The lifecycle lock fences listener startup against disposal. TryAdd
            // prevents concurrent starts from replacing a live listener for a port.
            if (!_activeForwarders.TryAdd(localPort, forwarder))
            {
                forwarder.Dispose();
                throw new InvalidOperationException($"Port {localPort} is already being forwarded");
            }

            try
            {
                forwarder.Start();
            }
            catch (Exception ex)
            {
                _activeForwarders.TryRemove(localPort, out _);
                forwarder.Dispose();
                _logger.LogError(ex,
                    "[PortForward] Failed to start forwarding on port {LocalPort}", localPort);
                throw;
            }
        }

        _logger.LogInformation(
            "[PortForward] Started forwarding local port {LocalPort} to {Host}:{Port} via pod {PodId}",
            localPort, LoggingSanitizer.SanitizeExternalIdentifier(destinationHost), destinationPort, LoggingSanitizer.SanitizeExternalIdentifier(podId));
    }

    /// <summary>
    /// Stops forwarding on a specific local port.
    /// </summary>
    /// <param name="localPort">The local port to stop forwarding.</param>
    public async Task StopForwardingAsync(int localPort)
    {
        ForwarderInstance? forwarder = null;
        if (_activeForwarders.TryRemove(localPort, out forwarder))
        {
            try
            {
                await forwarder.StopAsync().ConfigureAwait(false);
                forwarder.Dispose();
                forwarder = null;
                _logger.LogInformation(
                    "[PortForward] Stopped forwarding on local port {LocalPort}", localPort);
            }
            finally
            {
                forwarder?.Dispose();
            }
        }
    }

    /// <summary>
    /// Gets the status of all active port forwarders.
    /// </summary>
    public IEnumerable<PortForwardingStatus> GetForwardingStatus()
    {
        return _activeForwarders.Values.Select(f => f.GetStatus());
    }

    /// <summary>
    /// Gets the status of a specific port forwarder.
    /// </summary>
    public PortForwardingStatus? GetForwardingStatus(int localPort)
    {
        return _activeForwarders.TryGetValue(localPort, out var forwarder)
            ? forwarder.GetStatus()
            : null;
    }

    /// <summary>
    /// Called by ForwarderInstance when a new connection needs a tunnel.
    /// </summary>
    internal async Task<ForwarderConnection?> CreateTunnelConnectionAsync(
        string podId,
        string destinationHost,
        int destinationPort,
        string? serviceName,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            // Call the private-gateway service to open a tunnel
            var openTunnelRequest = new OpenTunnelRequest
            {
                PodId = podId,
                DestinationHost = destinationHost,
                DestinationPort = destinationPort,
                ServiceName = serviceName,
                RequestNonce = Guid.NewGuid().ToString("N"),
                RequestTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };

            var response = await _meshClient.CallServiceAsync(
                "private-gateway",
                "OpenTunnel",
                JsonSerializer.SerializeToUtf8Bytes(openTunnelRequest),
                cancellationToken).ConfigureAwait(false);

            if (response.StatusCode != ServiceStatusCodes.OK)
            {
                _logger.LogWarning(
                    "[PortForward] Failed to open tunnel: {Error}",
                    response.ErrorMessage);
                return null;
            }

            var json = Encoding.UTF8.GetString(response.Payload);
            var tunnelResponse = JsonSerializer.Deserialize<OpenTunnelResponse>(json);

            if (tunnelResponse == null || !tunnelResponse.Accepted)
            {
                _logger.LogWarning(
                    "[PortForward] Tunnel request rejected: {Error}",
                    response.ErrorMessage ?? "Unknown error");
                return null;
            }

            ForwarderConnection? connection = null;
            lock (_lifecycleLock)
            {
                if (!_disposed)
                {
                    connection = new ForwarderConnection(
                        tunnelResponse.TunnelId,
                        podId,
                        destinationHost,
                        destinationPort,
                        this,
                        _logger);

                    _activeConnections[tunnelResponse.TunnelId] = connection;
                }
            }

            if (connection is null)
            {
                await CloseTunnelAsync(tunnelResponse.TunnelId);
                return null;
            }

            _logger.LogInformation(
                "[PortForward] Created tunnel connection {TunnelId} for {Host}:{Port}",
                tunnelResponse.TunnelId, LoggingSanitizer.SanitizeExternalIdentifier(destinationHost), destinationPort);

            return connection;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "[PortForward] Failed to create tunnel connection to {Host}:{Port}",
                LoggingSanitizer.SanitizeExternalIdentifier(destinationHost), destinationPort);
            return null;
        }
    }

    /// <summary>
    /// Called by ForwarderConnection when data needs to be sent through the tunnel.
    /// </summary>
    internal async Task SendTunnelDataAsync(string tunnelId, byte[] data, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            var dataRequest = new TunnelDataRequest
            {
                TunnelId = tunnelId,
                Data = data
            };

            var response = await _meshClient.CallServiceAsync(
                "private-gateway",
                "TunnelData",
                JsonSerializer.SerializeToUtf8Bytes(dataRequest),
                cancellationToken).ConfigureAwait(false);

            if (response.StatusCode != ServiceStatusCodes.OK)
            {
                _logger.LogWarning(
                    "[PortForward] Failed to send tunnel data for {TunnelId}: {Error}",
                    tunnelId, response.ErrorMessage);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "[PortForward] Error sending tunnel data for {TunnelId}", tunnelId);
        }
    }

    /// <summary>
    /// Called by ForwarderConnection when it needs to receive data from the tunnel.
    /// </summary>
    internal async Task<byte[]?> ReceiveTunnelDataAsync(string tunnelId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            var getDataRequest = new GetTunnelDataRequest
            {
                TunnelId = tunnelId
            };

            var response = await _meshClient.CallServiceAsync(
                "private-gateway",
                "GetTunnelData",
                JsonSerializer.SerializeToUtf8Bytes(getDataRequest),
                cancellationToken).ConfigureAwait(false);

            if (response.StatusCode != ServiceStatusCodes.OK)
            {
                _logger.LogWarning(
                    "[PortForward] Failed to get tunnel data for {TunnelId}: {Error}",
                    tunnelId, response.ErrorMessage);
                return null;
            }

            var json = Encoding.UTF8.GetString(response.Payload);
            var dataResponse = JsonSerializer.Deserialize<GetTunnelDataResponse>(json);

            return dataResponse?.Data ?? Array.Empty<byte>();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "[PortForward] Error receiving tunnel data for {TunnelId}", tunnelId);
            return null;
        }
    }

    /// <summary>
    /// Called by ForwarderConnection when the tunnel should be closed.
    /// </summary>
    internal async Task CloseTunnelAsync(string tunnelId)
    {
        try
        {
            var closeRequest = new CloseTunnelRequest
            {
                TunnelId = tunnelId
            };

            var response = await _meshClient.CallServiceAsync(
                "private-gateway",
                "CloseTunnel",
                JsonSerializer.SerializeToUtf8Bytes(closeRequest),
                CancellationToken.None).ConfigureAwait(false);

            if (response.StatusCode != ServiceStatusCodes.OK)
            {
                _logger.LogWarning(
                    "[PortForward] Failed to close tunnel {TunnelId}: {Error}",
                    tunnelId, response.ErrorMessage);
            }
            else
            {
                _logger.LogInformation(
                    "[PortForward] Closed tunnel {TunnelId}", tunnelId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "[PortForward] Error closing tunnel {TunnelId}", tunnelId);
        }
        finally
        {
            _activeConnections.TryRemove(tunnelId, out _);
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    public async ValueTask DisposeAsync()
    {
        if (!TryBeginDisposal(disposing: true, out var forwarders, out var connections))
        {
            GC.SuppressFinalize(this);
            return;
        }

        try
        {
            var failures = new List<Exception>();
            foreach (var forwarder in forwarders)
            {
                try
                {
                    await forwarder.DisposeAsync().ConfigureAwait(false);
                }
                catch (Exception exception)
                {
                    failures.Add(exception);
                }
            }

            foreach (var connection in connections)
            {
                try
                {
                    await connection.DisposeAsync().ConfigureAwait(false);
                }
                catch (Exception exception)
                {
                    failures.Add(exception);
                }
            }

            if (failures.Count > 0)
            {
                throw new AggregateException("One or more local port-forwarding resources failed to close.", failures);
            }
        }
        finally
        {
            GC.SuppressFinalize(this);
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!TryBeginDisposal(disposing, out var forwarders, out var connections))
        {
            return;
        }

        foreach (var forwarder in forwarders)
        {
            forwarder.Dispose();
        }

        foreach (var connection in connections)
        {
            connection.Dispose();
        }
    }

    private bool TryBeginDisposal(
        bool disposing,
        out ForwarderInstance[] forwarders,
        out ForwarderConnection[] connections)
    {
        lock (_lifecycleLock)
        {
            if (_disposed)
            {
                forwarders = Array.Empty<ForwarderInstance>();
                connections = Array.Empty<ForwarderConnection>();
                return false;
            }

            _disposed = true;
            if (!disposing)
            {
                forwarders = Array.Empty<ForwarderInstance>();
                connections = Array.Empty<ForwarderConnection>();
                return true;
            }

            forwarders = _activeForwarders.Values.ToArray();
            connections = _activeConnections.Values.ToArray();
            _activeForwarders.Clear();
            _activeConnections.Clear();
            return true;
        }
    }
}

/// <summary>
/// Represents a single port forwarding instance.
/// </summary>
internal class ForwarderInstance : IDisposable, IAsyncDisposable
{
    private readonly int _localPort;
    private readonly string _podId;
    private readonly string _destinationHost;
    private readonly int _destinationPort;
    private readonly string? _serviceName;
    private readonly LocalPortForwarder _parent;
    private readonly ILogger _logger;

    private TcpListener? _listener;
    private CancellationTokenSource? _cts;
    private Task? _listenTask;

    // Statistics
    private int _activeConnections;
    private long _bytesForwarded;

    public ForwarderInstance(
        int localPort,
        string podId,
        string destinationHost,
        int destinationPort,
        string? serviceName,
        LocalPortForwarder parent,
        ILogger logger)
    {
        _localPort = localPort;
        _podId = podId;
        _destinationHost = destinationHost;
        _destinationPort = destinationPort;
        _serviceName = serviceName;
        _parent = parent;
        _logger = logger;
    }

    public void Start()
    {
        _cts = new CancellationTokenSource();
        _listener = new TcpListener(IPAddress.Loopback, _localPort);
        _listener.Start();

        _listenTask = ListenForConnectionsAsync(_cts.Token);
    }

    public async Task StopAsync()
    {
        var cts = _cts;
        _cts = null;

        if (cts != null)
        {
            try
            {
                cts.Cancel();
            }
            catch (ObjectDisposedException)
            {
                // Already disposed via a previous stop/dispose path.
            }
        }

        if (_listenTask != null)
        {
            try
            {
                await _listenTask.WaitAsync(TimeSpan.FromSeconds(5)).ConfigureAwait(false);
            }
            catch (OperationCanceledException ex) when (
                cts is { IsCancellationRequested: true } &&
                ex.CancellationToken == cts.Token)
            {
                // Expected if the cancellation token was already triggered.
            }
            catch (TimeoutException)
            {
                // Task didn't complete in time, continue with cleanup
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[PortForward] Error while stopping listener on port {LocalPort}", _localPort);
            }
        }

        _listener?.Stop();
        cts?.Dispose();
    }

    public PortForwardingStatus GetStatus()
    {
        // Aggregate stream stats from all active connections
        var streamStats = new List<StreamMappingStats>();

        // Note: In a real implementation, we'd track individual connection stats
        // For now, provide aggregate statistics
        var totalBytesTransferred = Interlocked.Read(ref _bytesForwarded);

        return new PortForwardingStatus
        {
            LocalPort = _localPort,
            PodId = _podId,
            DestinationHost = _destinationHost,
            DestinationPort = _destinationPort,
            ServiceName = _serviceName,
            IsActive = _cts != null && !_cts.IsCancellationRequested,
            ActiveConnections = _activeConnections,
            BytesForwarded = totalBytesTransferred,
            StreamMappingEnabled = true,
            StreamStats = null, // Would be populated with aggregate stats in production
            Performance = new PortForwardingPerformance
            {
                ActiveConnections = _activeConnections,
                TotalBytesTransferred = totalBytesTransferred
            }
        };
    }

    public void Dispose()
    {
        try
        {
            StopAsync().ConfigureAwait(false).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "[PortForward] Error disposing forwarder on port {LocalPort}", _localPort);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync().ConfigureAwait(false);
    }

    private async Task ListenForConnectionsAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var client = await _listener!.AcceptTcpClientAsync(cancellationToken).ConfigureAwait(false);
                _ = HandleClientConnectionAsync(client, cancellationToken);
            }
            catch (OperationCanceledException ex) when (
                cancellationToken.IsCancellationRequested &&
                ex.CancellationToken == cancellationToken)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "[PortForward] Error accepting connection on port {LocalPort}", _localPort);
            }
        }
    }

    private async Task HandleClientConnectionAsync(TcpClient client, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _activeConnections);

        ForwarderConnection? tunnelConnection = null;

        try
        {
            // Create tunnel connection
            tunnelConnection = await _parent.CreateTunnelConnectionAsync(
                _podId, _destinationHost, _destinationPort, _serviceName, cancellationToken).ConfigureAwait(false);

            if (tunnelConnection == null)
            {
                _logger.LogWarning(
                    "[PortForward] Failed to create tunnel connection for local port {LocalPort}",
                    _localPort);
                client.Close();
                return;
            }

            // Get local stream
            var localStream = client.GetStream();

            // Map streams for efficient bidirectional data transfer
            tunnelConnection.MapToStream(localStream, cancellationToken);

            // Wait for the stream mapping to complete (connection closes).
            await tunnelConnection.WaitForStreamMappingAsync(cancellationToken).ConfigureAwait(false);

            _logger.LogDebug("[PortForward] Stream mapping completed for local port {LocalPort}", _localPort);
        }
        catch (OperationCanceledException ex) when (
            cancellationToken.IsCancellationRequested &&
            ex.CancellationToken == cancellationToken)
        {
            // Expected when connection is closed or cancelled
            _logger.LogDebug("[PortForward] Connection cancelled for local port {LocalPort}", _localPort);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "[PortForward] Error handling client connection on port {LocalPort}", _localPort);
        }
        finally
        {
            if (tunnelConnection != null)
            {
                Interlocked.Add(ref _bytesForwarded, tunnelConnection.GetStats().TotalBytesTransferred);
            }

            // Clean up tunnel connection
            if (tunnelConnection != null)
            {
                try
                {
                    await tunnelConnection.CloseAsync().ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex,
                        "[PortForward] Error closing tunnel connection for local port {LocalPort}", _localPort);
                }
            }

            // Clean up client connection
            try
            {
                client.Close();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "[PortForward] Error closing client connection for local port {LocalPort}", _localPort);
            }

            Interlocked.Decrement(ref _activeConnections);
        }
    }

}

/// <summary>
/// Represents a single tunnel connection for forwarding with enhanced stream mapping.
/// </summary>
internal class ForwarderConnection : IDisposable, IAsyncDisposable
{
    private readonly string _tunnelId;
    private readonly string _podId;
    private readonly string _destinationHost;
    private readonly int _destinationPort;
    private readonly LocalPortForwarder _parent;
    private readonly ILogger _logger;

    // Stream mapping and performance tracking
    private readonly object _streamLock = new();
    private readonly object _closeLock = new();
    private bool _isStreamMapped;
    private bool _closing;
    private DateTimeOffset _lastActivity;
    private long _bytesSent;
    private long _bytesReceived;
    private int _sendQueueDepth;
    private readonly Queue<byte[]> _sendQueue = new();
    private readonly SemaphoreSlim _sendSemaphore = new(1, 1);
    private CancellationTokenSource? _streamMappingCts;
    private TaskCompletionSource _streamMappingCompletion = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private Task? _closeTask;
    private int _disposed;

    public ForwarderConnection(
        string tunnelId,
        string podId,
        string destinationHost,
        int destinationPort,
        LocalPortForwarder parent,
        ILogger logger)
    {
        _tunnelId = tunnelId;
        _podId = podId;
        _destinationHost = destinationHost;
        _destinationPort = destinationPort;
        _parent = parent;
        _logger = logger;
        _lastActivity = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Maps this tunnel connection to a local stream for efficient data transfer.
    /// </summary>
    public void MapToStream(NetworkStream localStream, CancellationToken cancellationToken)
    {
        lock (_streamLock)
        {
            if (_closing || Volatile.Read(ref _disposed) != 0)
            {
                throw new ObjectDisposedException(nameof(ForwarderConnection));
            }

            if (_isStreamMapped)
            {
                throw new InvalidOperationException("Connection is already mapped to a stream");
            }

            _streamMappingCompletion = new(TaskCreationOptions.RunContinuationsAsynchronously);

            if (cancellationToken.IsCancellationRequested)
            {
                _isStreamMapped = false;
                _streamMappingCompletion.TrySetResult();
                return;
            }

            _isStreamMapped = true;
            var streamMappingCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            _streamMappingCts = streamMappingCts;

            // One coordinator owns both worker tasks, cancellation, and cleanup.
            _ = TaskObservation.Observe(
                Task.Run(() => RunStreamMappingAsync(localStream, streamMappingCts), CancellationToken.None),
                ex => _logger.LogWarning(ex, "[PortForward] Stream-mapping workers failed for tunnel {TunnelId}", _tunnelId));
        }
    }

    /// <summary>
    /// Waits for the stream mapping tasks to finish.
    /// </summary>
    public Task WaitForStreamMappingAsync(CancellationToken cancellationToken = default)
    {
        Task completionTask;
        lock (_streamLock)
        {
            if (_streamMappingCts == null || _streamMappingCompletion.Task.IsCompleted)
            {
                return Task.CompletedTask;
            }

            completionTask = _streamMappingCompletion.Task;
        }

        if (cancellationToken.CanBeCanceled)
        {
            return completionTask.WaitAsync(cancellationToken);
        }

        return completionTask;
    }

    /// <summary>
    /// Sends data through the mapped stream with queuing and flow control.
    /// </summary>
    public async Task SendDataAsync(byte[] data, CancellationToken cancellationToken = default)
    {
        if (Volatile.Read(ref _disposed) != 0)
        {
            throw new ObjectDisposedException(nameof(ForwarderConnection));
        }

        await _sendSemaphore.WaitAsync(cancellationToken);
        try
        {
            if (_isStreamMapped)
            {
                // Queue data for the mapped stream handler
                lock (_sendQueue)
                {
                    _sendQueue.Enqueue(data);
                    _sendQueueDepth = _sendQueue.Count;
                }
            }
            else
            {
                // Fallback to direct tunnel sending
                await _parent.SendTunnelDataAsync(_tunnelId, data, cancellationToken);
            }

            Interlocked.Add(ref _bytesSent, data.Length);
            _lastActivity = DateTimeOffset.UtcNow;
        }
        finally
        {
            _sendSemaphore.Release();
        }
    }

    /// <summary>
    /// Receives data from the mapped stream.
    /// </summary>
    public async Task<byte[]?> ReceiveDataAsync(CancellationToken cancellationToken = default)
    {
        // For mapped streams, data is handled by the mapping task
        // This method provides a compatibility interface
        if (_isStreamMapped)
        {
            // Wait briefly for data from the stream mapping
            await Task.Delay(1, cancellationToken);
            return null; // Data is handled by the stream mapping task
        }

        // Fallback for non-mapped connections
        var data = await _parent.ReceiveTunnelDataAsync(_tunnelId, cancellationToken);
        if (data != null)
        {
            Interlocked.Add(ref _bytesReceived, data.Length);
            _lastActivity = DateTimeOffset.UtcNow;
        }

        return data;
    }

    /// <summary>
    /// Gets stream mapping statistics.
    /// </summary>
    public StreamMappingStats GetStats()
    {
        return new StreamMappingStats
        {
            TunnelId = _tunnelId,
            IsStreamMapped = _isStreamMapped,
            LastActivity = _lastActivity,
            BytesSent = _bytesSent,
            BytesReceived = _bytesReceived,
            SendQueueDepth = _sendQueueDepth,
            TotalBytesTransferred = _bytesSent + _bytesReceived
        };
    }

    /// <summary>
    /// Efficiently maps local and remote streams for bidirectional data transfer.
    /// </summary>
    private async Task RunStreamMappingAsync(NetworkStream localStream, CancellationTokenSource streamMappingCts)
    {
        var cancellationToken = streamMappingCts.Token;
        var mapTask = MapStreamsAsync(localStream, streamMappingCts);
        var sendQueueTask = ProcessSendQueueAsync(cancellationToken);

        try
        {
            await Task.WhenAll(mapTask, sendQueueTask).ConfigureAwait(false);
        }
        finally
        {
            streamMappingCts.Cancel();
            lock (_streamLock)
            {
                _isStreamMapped = false;
                if (ReferenceEquals(_streamMappingCts, streamMappingCts))
                {
                    _streamMappingCts = null;
                }

                streamMappingCts.Dispose();
                _streamMappingCompletion.TrySetResult();
            }
        }
    }

    private async Task MapStreamsAsync(NetworkStream localStream, CancellationTokenSource streamMappingCts)
    {
        try
        {
            _logger.LogDebug("[PortForward] Starting stream mapping for tunnel {TunnelId}", _tunnelId);
            var cancellationToken = streamMappingCts.Token;

            // Create tasks for bidirectional data transfer
            var localToRemote = MapLocalToRemoteAsync(localStream, cancellationToken);
            var remoteToLocal = MapRemoteToLocalAsync(localStream, cancellationToken);

            // Wait for either direction to complete (indicating connection closure)
            await Task.WhenAny(localToRemote, remoteToLocal).ConfigureAwait(false);
            streamMappingCts.Cancel();

            try
            {
                await Task.WhenAll(localToRemote, remoteToLocal).ConfigureAwait(false);
            }
            catch (OperationCanceledException ex) when (
                cancellationToken.IsCancellationRequested &&
                ex.CancellationToken == cancellationToken)
            {
                // expected when token is cancelled
            }

            _logger.LogDebug("[PortForward] Stream mapping completed for tunnel {TunnelId}", _tunnelId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "[PortForward] Error in stream mapping for tunnel {TunnelId}", _tunnelId);
        }
        finally
        {
            if (!streamMappingCts.IsCancellationRequested)
            {
                streamMappingCts.Cancel();
            }
        }
    }

    /// <summary>
    /// Maps data from local stream to remote tunnel.
    /// </summary>
    private async Task MapLocalToRemoteAsync(NetworkStream localStream, CancellationToken cancellationToken)
    {
        var buffer = new byte[8192]; // 8KB buffer for efficient transfer

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                // Read from local stream
                var bytesRead = await localStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
                if (bytesRead == 0)
                {
                    // Local connection closed
                    _logger.LogDebug("[PortForward] Local stream closed for tunnel {TunnelId}", _tunnelId);
                    break;
                }

                // Send to tunnel (with queuing for flow control)
                var dataToSend = new byte[bytesRead];
                Array.Copy(buffer, dataToSend, bytesRead);

                await SendDataAsync(dataToSend, cancellationToken);

                _logger.LogTrace("[PortForward] Mapped {Bytes} bytes local->remote for tunnel {TunnelId}",
                    bytesRead, _tunnelId);
            }
        }
        catch (OperationCanceledException ex) when (
            cancellationToken.IsCancellationRequested &&
            ex.CancellationToken == cancellationToken)
        {
            // Expected when cancellation token is triggered
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "[PortForward] Error mapping local->remote for tunnel {TunnelId}", _tunnelId);
        }
    }

    /// <summary>
    /// Maps data from remote tunnel to local stream.
    /// </summary>
    private async Task MapRemoteToLocalAsync(NetworkStream localStream, CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                // Get data from tunnel
                var tunnelData = await _parent.ReceiveTunnelDataAsync(_tunnelId, cancellationToken);

                if (tunnelData == null || tunnelData.Length == 0)
                {
                    // No data available, wait briefly before polling again
                    await Task.Delay(10, cancellationToken);
                    continue;
                }

                // Write to local stream
                await localStream.WriteAsync(tunnelData, 0, tunnelData.Length, cancellationToken);
                await localStream.FlushAsync(cancellationToken);

                Interlocked.Add(ref _bytesReceived, tunnelData.Length);
                _lastActivity = DateTimeOffset.UtcNow;

                _logger.LogTrace("[PortForward] Mapped {Bytes} bytes remote->local for tunnel {TunnelId}",
                    tunnelData.Length, _tunnelId);
            }
        }
        catch (OperationCanceledException ex) when (
            cancellationToken.IsCancellationRequested &&
            ex.CancellationToken == cancellationToken)
        {
            // Expected when cancellation token is triggered
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "[PortForward] Error mapping remote->local for tunnel {TunnelId}", _tunnelId);
        }
    }

    /// <summary>
    /// Processes queued data for mapped streams.
    /// </summary>
    private async Task ProcessSendQueueAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            byte[]? dataToSend = null;

            lock (_sendQueue)
            {
                if (_sendQueue.Count > 0)
                {
                    dataToSend = _sendQueue.Dequeue();
                    _sendQueueDepth = _sendQueue.Count;
                }
            }

            try
            {
                if (dataToSend != null)
                {
                    await _parent.SendTunnelDataAsync(_tunnelId, dataToSend, cancellationToken);
                }
                else
                {
                    // No data to send, wait briefly
                    await Task.Delay(1, cancellationToken);
                }
            }
            catch (OperationCanceledException ex) when (
                cancellationToken.IsCancellationRequested &&
                ex.CancellationToken == cancellationToken)
            {
                // expected when mapping is cancelled
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "[PortForward] Error processing send queue for tunnel {TunnelId}", _tunnelId);
            }
        }

        // The coordinator signals completion only after both mapping and queue workers finish.
    }

    public Task CloseAsync()
    {
        lock (_closeLock)
        {
            return _closeTask ??= CloseCoreAsync();
        }
    }

    private async Task CloseCoreAsync()
    {
        Task mappingCompletionTask;
        lock (_streamLock)
        {
            _closing = true;
            if (_streamMappingCts is null)
            {
                _streamMappingCompletion.TrySetResult();
            }
            else
            {
                _streamMappingCts.Cancel();
            }

            mappingCompletionTask = _streamMappingCompletion.Task;
        }

        if (!mappingCompletionTask.IsCompleted)
        {
            using var closeTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(1));
            try
            {
                await mappingCompletionTask.WaitAsync(closeTimeout.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (closeTimeout.IsCancellationRequested)
            {
                _logger.LogWarning(
                    "[PortForward] Stream-mapping workers did not stop within one second for tunnel {TunnelId}",
                    _tunnelId);
            }
        }

        await _parent.CloseTunnelAsync(_tunnelId).ConfigureAwait(false);
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        try
        {
            CloseAsync().ConfigureAwait(false).GetAwaiter().GetResult();
        }
        finally
        {
            DisposeSendSemaphoreWhenSafe();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        try
        {
            await CloseAsync().ConfigureAwait(false);
        }
        finally
        {
            DisposeSendSemaphoreWhenSafe();
        }
    }

    private void DisposeSendSemaphoreWhenSafe()
    {
        Task mappingCompletionTask;
        lock (_streamLock)
        {
            mappingCompletionTask = _streamMappingCompletion.Task;
        }

        if (mappingCompletionTask.IsCompleted)
        {
            _sendSemaphore.Dispose();
            return;
        }

        var semaphoreDisposalTask = mappingCompletionTask.ContinueWith(
            _ => _sendSemaphore.Dispose(),
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);
        _ = TaskObservation.Observe(
            semaphoreDisposalTask,
            exception => _logger.LogError(exception, "[PortForward] Failed to dispose send semaphore for tunnel {TunnelId}", _tunnelId));
    }
}

/// <summary>
/// Statistics for stream mapping performance.
/// </summary>
public class StreamMappingStats
{
    /// <summary>
    /// The tunnel ID.
    /// </summary>
    public string TunnelId { get; init; } = string.Empty;

    /// <summary>
    /// Whether the connection is mapped to a stream.
    /// </summary>
    public bool IsStreamMapped { get; init; }

    /// <summary>
    /// Last activity timestamp.
    /// </summary>
    public DateTimeOffset LastActivity { get; init; }

    /// <summary>
    /// Total bytes sent through the tunnel.
    /// </summary>
    public long BytesSent { get; init; }

    /// <summary>
    /// Total bytes received from the tunnel.
    /// </summary>
    public long BytesReceived { get; init; }

    /// <summary>
    /// Current send queue depth.
    /// </summary>
    public int SendQueueDepth { get; init; }

    /// <summary>
    /// Total bytes transferred in both directions.
    /// </summary>
    public long TotalBytesTransferred { get; init; }
}

/// <summary>
/// Status information for a port forwarding instance.
/// </summary>
public class PortForwardingStatus
{
    /// <summary>
    /// The local port being forwarded.
    /// </summary>
    public int LocalPort { get; init; }

    /// <summary>
    /// The pod ID used for tunneling.
    /// </summary>
    public string PodId { get; init; } = string.Empty;

    /// <summary>
    /// The remote destination hostname/IP.
    /// </summary>
    public string DestinationHost { get; init; } = string.Empty;

    /// <summary>
    /// The remote destination port.
    /// </summary>
    public int DestinationPort { get; init; }

    /// <summary>
    /// Optional service name for registered services.
    /// </summary>
    public string? ServiceName { get; init; }

    /// <summary>
    /// Whether the forwarder is currently active.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Number of active connections.
    /// </summary>
    public int ActiveConnections { get; init; }

    /// <summary>
    /// Total bytes forwarded.
    /// </summary>
    public long BytesForwarded { get; init; }

    /// <summary>
    /// Stream mapping performance statistics.
    /// </summary>
    public StreamMappingStats? StreamStats { get; init; }

    /// <summary>
    /// Whether stream mapping is enabled for this forwarder.
    /// </summary>
    public bool StreamMappingEnabled { get; init; } = true;

    /// <summary>
    /// Performance indicators.
    /// </summary>
    public PortForwardingPerformance Performance { get; init; } = new();
}

/// <summary>
/// Performance indicators for port forwarding.
/// </summary>
public class PortForwardingPerformance
{
    /// <summary>
    /// Average bytes per connection.
    /// </summary>
    public long AverageBytesPerConnection => ActiveConnections > 0 ? TotalBytesTransferred / ActiveConnections : 0;

    /// <summary>
    /// Whether this is considered high-throughput forwarding.
    /// </summary>
    public bool IsHighThroughput => TotalBytesTransferred > 1024 * 1024; // > 1MB

    /// <summary>
    /// Current active connections.
    /// </summary>
    public int ActiveConnections { get; init; }

    /// <summary>
    /// Total bytes transferred.
    /// </summary>
    public long TotalBytesTransferred { get; init; }

    /// <summary>
    /// Connection efficiency rating (higher is better).
    /// </summary>
    public double EfficiencyRating => ActiveConnections > 0 && TotalBytesTransferred > 0
        ? (double)TotalBytesTransferred / (ActiveConnections * 1000)
        : 0;
}

// Request/Response DTOs for mesh service calls
internal record OpenTunnelRequest
{
    public string PodId { get; init; } = string.Empty;
    public string DestinationHost { get; init; } = string.Empty;
    public int DestinationPort { get; init; }
    public string? ServiceName { get; init; }
    public string RequestNonce { get; init; } = string.Empty;
    public long RequestTimestamp { get; init; }
}

internal record OpenTunnelResponse
{
    public string TunnelId { get; init; } = string.Empty;
    public bool Accepted { get; init; }
}

internal record TunnelDataRequest
{
    public string TunnelId { get; init; } = string.Empty;
    public byte[] Data { get; init; } = Array.Empty<byte>();
}

internal record GetTunnelDataRequest
{
    public string TunnelId { get; init; } = string.Empty;
}

internal record GetTunnelDataResponse
{
    public byte[] Data { get; init; } = Array.Empty<byte>();
}

internal record CloseTunnelRequest
{
    public string TunnelId { get; init; } = string.Empty;
}
