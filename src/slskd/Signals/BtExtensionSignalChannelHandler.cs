// <copyright file="BtExtensionSignalChannelHandler.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Signals;

using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using LoggingSanitizer = slskd.Common.Security.LoggingSanitizer;

/// <summary>
/// Channel handler for delivering signals over BitTorrent extension protocol.
/// </summary>
public sealed class BtExtensionSignalChannelHandler : ISignalChannelHandler
{
    private readonly ILogger<BtExtensionSignalChannelHandler> logger;
    private readonly SignalSystemOptions options;
    private readonly IBtExtensionSender btExtensionSender;
    private readonly string localPeerId;
    private readonly object receivingLock = new();
    private Func<Signal, CancellationToken, Task>? onSignalReceived;
    private bool receivingStarted;
    private bool disposed;

    private readonly NetworkActivity? activity;

    public BtExtensionSignalChannelHandler(
        ILogger<BtExtensionSignalChannelHandler> logger,
        IOptionsMonitor<SignalSystemOptions> optionsMonitor,
        IBtExtensionSender btExtensionSender,
        string localPeerId,
        NetworkActivity? activity = null)
    {
        this.activity = activity;
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        options = optionsMonitor?.CurrentValue ?? throw new ArgumentNullException(nameof(optionsMonitor));
        this.btExtensionSender = btExtensionSender ?? throw new InvalidOperationException("IBtExtensionSender not available. BT extension signal channel requires BitTorrent backend to be initialized.");
        this.localPeerId = localPeerId ?? throw new ArgumentNullException(nameof(localPeerId));
    }

    /// <inheritdoc />
    public bool CanSendTo(string peerId)
    {
        if (!options.BtExtensionChannel.Enabled)
            return false;

        if (options.BtExtensionChannel.RequireActiveSession)
        {
            // Check if we have an active BT session with this peer
            return btExtensionSender.HasActiveSession(peerId);
        }

        return true;
    }

    /// <inheritdoc />
    public async Task SendAsync(Signal signal, CancellationToken cancellationToken = default)
    {
        if (signal == null)
            throw new ArgumentNullException(nameof(signal));

        if (!options.BtExtensionChannel.Enabled)
        {
            logger.LogWarning("BT extension channel is disabled, cannot send signal {SignalId}",
                LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId));
            return;
        }

        try
        {
            // Serialize signal to CBOR (or JSON for now)
            var signalJson = JsonSerializer.Serialize(signal, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            // Wrap in slskdn extension message
            var extensionMessage = new SlskdnExtensionMessage
            {
                Kind = SlskdnSignalKind.SignalEnvelope,
                Payload = signalJson
            };

            // Send via BT extension
            await btExtensionSender.SendExtensionMessageAsync(signal.ToPeerId, extensionMessage, cancellationToken);
            activity?.Observe(NetworkService.Signals, sent: true);

            logger.LogDebug("Signal {SignalId} sent via BT extension to peer {PeerId}",
                LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId),
                LoggingSanitizer.SanitizeExternalIdentifier(signal.ToPeerId));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to send signal {SignalId} via BT extension: {Exception}",
                LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId),
                LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            throw;
        }
    }

    /// <inheritdoc />
    public Task StartReceivingAsync(Func<Signal, CancellationToken, Task> onSignalReceived, CancellationToken cancellationToken = default)
    {
        this.onSignalReceived = onSignalReceived ?? throw new ArgumentNullException(nameof(onSignalReceived));

        lock (receivingLock)
        {
            if (!receivingStarted)
            {
                // Subscribe to slskdn extension messages only once.
                btExtensionSender.OnSlskdnExtensionMessageReceived += HandleIncomingMessage;
                receivingStarted = true;
            }
        }

        logger.LogInformation("BT extension signal channel handler started receiving");
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        if (disposed)
        {
            return;
        }

        lock (receivingLock)
        {
            if (receivingStarted)
            {
                btExtensionSender.OnSlskdnExtensionMessageReceived -= HandleIncomingMessage;
                receivingStarted = false;
            }
        }

        onSignalReceived = null;
        disposed = true;
    }

    private async Task HandleIncomingMessage(SlskdnExtensionMessage message, string fromPeerId, CancellationToken cancellationToken)
    {
        if (message == null || message.Kind != SlskdnSignalKind.SignalEnvelope || onSignalReceived == null)
            return;

        try
        {
            // Deserialize signal from payload
            var signal = JsonSerializer.Deserialize<Signal>(message.Payload, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (signal == null)
            {
                logger.LogWarning("Failed to deserialize signal from BT extension message");
                return;
            }

            // Only process if this signal is for us
            if (signal.ToPeerId != localPeerId)
            {
                logger.LogDebug("Ignoring signal {SignalId} not addressed to us (target: {ToPeerId}, local: {LocalPeerId})",
                    LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId),
                    LoggingSanitizer.SanitizeExternalIdentifier(signal.ToPeerId),
                    LoggingSanitizer.SanitizeExternalIdentifier(localPeerId));
                return;
            }

            await onSignalReceived(signal, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError("Error handling incoming BT extension signal from peer {PeerId}: {Exception}",
                LoggingSanitizer.SanitizeExternalIdentifier(fromPeerId),
                LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
        }
    }
}

/// <summary>
/// Interface for sending messages via BitTorrent extension protocol.
/// </summary>
public interface IBtExtensionSender
{
    /// <summary>
    /// Check if there's an active BT session with the specified peer.
    /// </summary>
    bool HasActiveSession(string peerId);

    /// <summary>
    /// Send an extension message to a peer via BT extension protocol.
    /// </summary>
    Task SendExtensionMessageAsync(string peerId, SlskdnExtensionMessage message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Event fired when a slskdn extension message is received.
    /// </summary>
    event Func<SlskdnExtensionMessage, string, CancellationToken, Task>? OnSlskdnExtensionMessageReceived;
}

/// <summary>
/// BitTorrent extension message for slskdn signals.
/// </summary>
public class SlskdnExtensionMessage
{
    public SlskdnSignalKind Kind { get; set; }
    public string Payload { get; set; } = string.Empty; // CBOR or JSON serialized signal
}

/// <summary>
/// Types of slskdn extension messages.
/// </summary>
public enum SlskdnSignalKind
{
    /// <summary>
    /// Signal envelope containing a Signal object.
    /// </summary>
    SignalEnvelope = 1
}
