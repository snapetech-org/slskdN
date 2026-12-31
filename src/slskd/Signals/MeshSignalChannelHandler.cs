// <copyright file="MeshSignalChannelHandler.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Signals;

using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using slskd.Mesh.Messages;
using LoggingSanitizer = slskd.Common.Security.LoggingSanitizer;

/// <summary>
/// Channel handler for delivering signals over the Mesh overlay network.
/// </summary>
public sealed class MeshSignalChannelHandler : ISignalChannelHandler
{
    private readonly ILogger<MeshSignalChannelHandler> logger;
    private readonly SignalSystemOptions options;
    private readonly IMeshMessageSender meshSender;
    private readonly string localPeerId;
    private readonly object receivingLock = new();
    private Func<Signal, CancellationToken, Task>? onSignalReceived;
    private bool receivingStarted;
    private bool disposed;

    private readonly NetworkActivity? activity;

    public MeshSignalChannelHandler(
        ILogger<MeshSignalChannelHandler> logger,
        IOptionsMonitor<SignalSystemOptions> optionsMonitor,
        IMeshMessageSender? meshSender,
        string localPeerId,
        NetworkActivity? activity = null)
    {
        this.activity = activity;
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        options = optionsMonitor?.CurrentValue ?? throw new ArgumentNullException(nameof(optionsMonitor));
        this.meshSender = meshSender ?? throw new InvalidOperationException("IMeshMessageSender not available. Mesh signal channel requires MeshCore to be initialized.");
        this.localPeerId = localPeerId ?? throw new ArgumentNullException(nameof(localPeerId));
    }

    /// <inheritdoc />
    public bool CanSendTo(string peerId)
    {
        if (!options.MeshChannel.Enabled)
            return false;

        if (string.IsNullOrWhiteSpace(peerId))
            return false;

        if (string.Equals(peerId, localPeerId, StringComparison.Ordinal))
            return false;

        // Route discovery is not exposed here, so only claim sendability for structurally valid remote peers.
        return true;
    }

    /// <inheritdoc />
    public async Task SendAsync(Signal signal, CancellationToken cancellationToken = default)
    {
        if (signal == null)
            throw new ArgumentNullException(nameof(signal));

        if (!options.MeshChannel.Enabled)
        {
            logger.LogWarning("Mesh channel is disabled, cannot send signal {SignalId}",
                LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId));
            return;
        }

        try
        {
            // Serialize signal to JSON
            var signalJson = JsonSerializer.Serialize(signal, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            // Wrap in SlskdnSignal message envelope
            var envelope = new SlskdnSignalMessage
            {
                SignalId = signal.SignalId,
                FromPeerId = signal.FromPeerId,
                ToPeerId = signal.ToPeerId,
                Type = signal.Type,
                Body = signalJson,
                SentAt = signal.SentAt,
                Ttl = signal.Ttl
            };

            // Send via Mesh overlay
            await meshSender.SendToPeerAsync(signal.ToPeerId, envelope, cancellationToken);
            activity?.Observe(NetworkService.Signals, sent: true);

            logger.LogDebug("Signal {SignalId} sent via Mesh to peer {PeerId}",
                LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId),
                LoggingSanitizer.SanitizeExternalIdentifier(signal.ToPeerId));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to send signal {SignalId} via Mesh: {Exception}",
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
                // Subscribe to SlskdnSignal messages from Mesh only once.
                meshSender.OnSlskdnSignalReceived += HandleIncomingSignal;
                receivingStarted = true;
            }
        }

        logger.LogInformation("Mesh signal channel handler started receiving");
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
                meshSender.OnSlskdnSignalReceived -= HandleIncomingSignal;
                receivingStarted = false;
            }
        }

        onSignalReceived = null;
        disposed = true;
    }

    private async Task HandleIncomingSignal(SlskdnSignalMessage envelope, CancellationToken cancellationToken)
    {
        if (envelope == null || onSignalReceived == null)
            return;

        try
        {
            // Deserialize signal body
            var bodyDict = JsonSerializer.Deserialize<Dictionary<string, object>>(envelope.Body, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new Dictionary<string, object>();

            // Reconstruct Signal object
            var signal = new Signal(
                signalId: envelope.SignalId,
                fromPeerId: envelope.FromPeerId,
                toPeerId: envelope.ToPeerId,
                sentAt: envelope.SentAt,
                type: envelope.Type,
                body: bodyDict,
                ttl: envelope.Ttl,
                preferredChannels: new[] { SignalChannel.Mesh });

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
            logger.LogError("Error handling incoming Mesh signal {SignalId}: {Exception}",
                LoggingSanitizer.SanitizeExternalIdentifier(envelope.SignalId),
                LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
        }
    }
}

/// <summary>
/// Interface for sending messages via Mesh overlay.
/// </summary>
public interface IMeshMessageSender
{
    /// <summary>
    /// Send a message to a specific peer via Mesh overlay.
    /// </summary>
    Task SendToPeerAsync(string peerId, object message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Event fired when a SlskdnSignal message is received.
    /// </summary>
    event Func<SlskdnSignalMessage, CancellationToken, Task>? OnSlskdnSignalReceived;
}

/// <summary>
/// Mesh message envelope for slskdn signals.
/// </summary>
public class SlskdnSignalMessage
{
    public string SignalId { get; set; } = string.Empty;
    public string FromPeerId { get; set; } = string.Empty;
    public string ToPeerId { get; set; } = string.Empty;
    public DateTimeOffset SentAt { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty; // JSON-serialized signal body
    public TimeSpan Ttl { get; set; }
}
