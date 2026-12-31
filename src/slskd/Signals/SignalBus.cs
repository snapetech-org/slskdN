// <copyright file="SignalBus.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Signals;

using System.Collections.Concurrent;
using System.Threading;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using slskd.Common.CodeQuality;
using LoggingSanitizer = slskd.Common.Security.LoggingSanitizer;

/// <summary>
/// Central signal routing and deduplication service.
/// </summary>
public class SignalBus : ISignalBus, IDisposable
{
    private readonly ILogger<SignalBus> logger;
    private readonly SignalSystemOptions options;
    private readonly ConcurrentDictionary<SignalChannel, ISignalChannelHandler> channelHandlers = new();
    private readonly CancellationTokenSource cleanupCancellationTokenSource = new();
    private readonly ConcurrentDictionary<string, DateTimeOffset> seenSignalIds = new(); // LRU cache for deduplication
    private readonly List<Func<Signal, CancellationToken, Task>> subscribers = new();
    private readonly SemaphoreSlim subscribersLock = new(1, 1);
    private readonly Task cleanupTask;
    private int disposed;

    // Statistics
    private long signalsSent;
    private long signalsReceived;
    private long duplicateSignalsDropped;
    private long expiredSignalsDropped;

    private readonly NetworkActivity? activity;

    public SignalBus(
        ILogger<SignalBus> logger,
        IOptionsMonitor<SignalSystemOptions> optionsMonitor,
        NetworkActivity? activity = null)
    {
        this.activity = activity;
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        options = optionsMonitor?.CurrentValue ?? throw new ArgumentNullException(nameof(optionsMonitor));

        // LongRunning ensures a dedicated OS thread starts immediately, avoiding thread-pool
        // saturation delays that would prevent the cleanup task from starting in tests.
        cleanupTask = Task.Factory.StartNew(CleanupExpiredSignalIds, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
    }

    /// <inheritdoc />
    public void RegisterChannelHandler(SignalChannel channel, ISignalChannelHandler handler)
    {
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        if (!channelHandlers.TryAdd(channel, handler))
        {
            handler.Dispose();
            logger.LogDebug("Signal channel {Channel} is already registered; ignoring duplicate handler registration", channel);
            return;
        }

        logger.LogInformation("Registered signal channel handler: {Channel}", channel);

        // Start receiving from this channel
        _ = ObserveChannelStartAsync(handler, channel);
    }

    private async Task ObserveChannelStartAsync(ISignalChannelHandler handler, SignalChannel channel)
    {
        try
        {
            await handler.StartReceivingAsync(OnSignalReceivedAsync, CancellationToken.None).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            logger.LogError(
                "Signal channel handler {Channel} failed to start receiving: {Exception}",
                channel,
                LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
        }
    }

    /// <inheritdoc />
    public async Task SendAsync(Signal signal, CancellationToken cancellationToken = default)
    {
        if (signal == null)
            throw new ArgumentNullException(nameof(signal));

        if (signal.IsExpired(DateTimeOffset.UtcNow))
        {
            logger.LogWarning("Attempted to send expired signal: {SignalId}",
                LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId));
            return;
        }

        logger.LogDebug("Sending signal: {Type} from {FromPeerId} to {ToPeerId} via {Channels}",
            LoggingSanitizer.SanitizeExternalIdentifier(signal.Type),
            LoggingSanitizer.SanitizeExternalIdentifier(signal.FromPeerId),
            LoggingSanitizer.SanitizeExternalIdentifier(signal.ToPeerId),
            string.Join(", ", signal.PreferredChannels));

        // Try each preferred channel in order
        foreach (var channel in signal.PreferredChannels)
        {
            if (!channelHandlers.TryGetValue(channel, out var handler))
            {
                logger.LogDebug("Channel handler not registered: {Channel}", channel);
                continue;
            }

            if (!handler.CanSendTo(signal.ToPeerId))
            {
                logger.LogDebug("Channel {Channel} cannot send to peer {PeerId}",
                    channel, LoggingSanitizer.SanitizeExternalIdentifier(signal.ToPeerId));
                continue;
            }

            try
            {
                await handler.SendAsync(signal, cancellationToken);
                Interlocked.Increment(ref signalsSent);
                logger.LogDebug("Signal {SignalId} sent successfully via {Channel}",
                    LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId), channel);
                return; // Success, don't try other channels
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.LogWarning(
                    "Failed to send signal {SignalId} via {Channel}, trying next channel: {Exception}",
                    LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId),
                    channel,
                    LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));

                // Continue to next channel
            }
        }

        logger.LogWarning("Failed to send signal {SignalId} via any preferred channel",
            LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId));
    }

    /// <inheritdoc />
    public async Task SubscribeAsync(Func<Signal, CancellationToken, Task> handler, CancellationToken cancellationToken = default)
    {
        if (handler == null)
            throw new ArgumentNullException(nameof(handler));

        await subscribersLock.WaitAsync(cancellationToken);
        try
        {
            subscribers.Add(handler);
            logger.LogDebug("Subscribed to signal bus (total subscribers: {Count})", subscribers.Count);
        }
        finally
        {
            subscribersLock.Release();
        }
    }

    /// <summary>
    /// Called when a signal is received from any channel.
    /// This method is public for testing purposes but should only be called by channel handlers.
    /// </summary>
    public async Task OnSignalReceivedAsync(Signal signal, CancellationToken cancellationToken)
    {
        if (signal == null)
            return;

        cancellationToken.ThrowIfCancellationRequested();

        // Preserve duplicate classification for cached IDs before checking expiry.
        if (seenSignalIds.ContainsKey(signal.SignalId))
        {
            Interlocked.Increment(ref duplicateSignalsDropped);
            logger.LogDebug("Dropping duplicate signal: {SignalId}",
                LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId));
            return;
        }

        if (signal.IsExpired(DateTimeOffset.UtcNow))
        {
            Interlocked.Increment(ref expiredSignalsDropped);
            logger.LogDebug("Dropping expired signal: {SignalId}",
                LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId));
            return;
        }

        if (!seenSignalIds.TryAdd(signal.SignalId, signal.SentAt))
        {
            Interlocked.Increment(ref duplicateSignalsDropped);
            logger.LogDebug("Dropping duplicate signal: {SignalId}",
                LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId));
            return;
        }

        Interlocked.Increment(ref signalsReceived);
        activity?.Observe(NetworkService.Signals);

        // Forward to all subscribers
        await subscribersLock.WaitAsync(cancellationToken);
        List<Func<Signal, CancellationToken, Task>> currentSubscribers;
        try
        {
            currentSubscribers = new List<Func<Signal, CancellationToken, Task>>(subscribers);
        }
        finally
        {
            subscribersLock.Release();
        }

        logger.LogDebug("Forwarding signal {SignalId} ({Type}) to {Count} subscribers",
            LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId),
            LoggingSanitizer.SanitizeExternalIdentifier(signal.Type),
            currentSubscribers.Count);

        var tasks = currentSubscribers.Select(subscriber => InvokeSubscriberAsync(subscriber, signal, cancellationToken));
        await Task.WhenAll(tasks);
    }

    private async Task InvokeSubscriberAsync(
        Func<Signal, CancellationToken, Task> subscriber,
        Signal signal,
        CancellationToken cancellationToken)
    {
        try
        {
            await subscriber(signal, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                "Signal subscriber failed for {SignalId}: {Exception}",
                LoggingSanitizer.SanitizeExternalIdentifier(signal.SignalId),
                LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
        }
    }

    /// <summary>
    /// Cleanup expired signal IDs from the deduplication cache.
    /// Runs entirely on the dedicated LongRunning OS thread so that cancellation
    /// via WaitHandle.WaitOne wakes up synchronously without requiring a thread-pool
    /// continuation, making Dispose() reliably fast under thread-pool saturation.
    /// </summary>
    private void CleanupExpiredSignalIds()
    {
        while (!cleanupCancellationTokenSource.IsCancellationRequested)
        {
            // Block the dedicated thread until cancelled or 5 minutes elapses.
            // WaitHandle.WaitOne returns immediately (synchronously) when Cancel() is called.
            cleanupCancellationTokenSource.Token.WaitHandle.WaitOne(TimeSpan.FromMinutes(5));
            if (cleanupCancellationTokenSource.IsCancellationRequested) break;

            try
            {
                var now = DateTimeOffset.UtcNow;
                var expired = seenSignalIds
                    .Where(kvp => now > kvp.Value + TimeSpan.FromHours(1)) // Keep IDs for 1 hour
                    .Select(kvp => kvp.Key)
                    .ToList();

                foreach (var signalId in expired)
                {
                    seenSignalIds.TryRemove(signalId, out _);
                }

                // Enforce cache size limit
                var removed = 0;
                if (seenSignalIds.Count > options.DeduplicationCacheSize)
                {
                    var toRemove = seenSignalIds
                        .OrderBy(kvp => kvp.Value)
                        .Take(seenSignalIds.Count - options.DeduplicationCacheSize)
                        .Select(kvp => kvp.Key)
                        .ToList();

                    foreach (var signalId in toRemove)
                    {
                        if (seenSignalIds.TryRemove(signalId, out _))
                            removed++;
                    }
                }

                if (expired.Count > 0 || removed > 0)
                {
                    logger.LogDebug("Cleaned up {Expired} expired and {Removed} excess signal IDs from cache",
                        expired.Count, removed);
                }
            }
            catch (Exception ex)
            {
                logger.LogError("Error in signal ID cleanup task: {Exception}",
                    LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString()));
            }
        }
    }

    /// <inheritdoc />
    public SignalBusStatistics GetStatistics()
    {
        return new SignalBusStatistics
        {
            SignalsSent = Interlocked.Read(ref signalsSent),
            SignalsReceived = Interlocked.Read(ref signalsReceived),
            DuplicateSignalsDropped = Interlocked.Read(ref duplicateSignalsDropped),
            ExpiredSignalsDropped = Interlocked.Read(ref expiredSignalsDropped)
        };
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref disposed, 1) != 0)
        {
            return;
        }

        if (disposing)
        {
            foreach (var handler in channelHandlers.Values)
            {
                handler.Dispose();
            }

            channelHandlers.Clear();
            cleanupCancellationTokenSource.Cancel();

            bool stopped;
            try
            {
                stopped = cleanupTask.Wait(TimeSpan.FromSeconds(1));
            }
            catch (AggregateException ex) when (ex.InnerExceptions.All(inner => inner is OperationCanceledException))
            {
                stopped = true;
            }
            catch (AggregateException)
            {
                stopped = true;
            }

            if (stopped)
            {
                DisposeCleanupCancellationTokenSource(cleanupTask);
            }
            else
            {
                logger.LogWarning("Signal ID cleanup task did not stop within one second during disposal");
                var completionTask = cleanupTask.ContinueWith(
                    completedTask => DisposeCleanupCancellationTokenSource(completedTask),
                    CancellationToken.None,
                    TaskContinuationOptions.ExecuteSynchronously,
                    TaskScheduler.Default);
                _ = TaskObservation.Observe(
                    completionTask,
                    ex => logger.LogError("Signal ID cleanup completion handler failed: {Exception}",
                        LoggingSanitizer.SanitizeExternalIdentifier(ex.ToString())));
            }

            // Subscribers and receive callbacks can still be unwinding through this
            // managed semaphore, so leave it to garbage collection.
        }
    }

    private void DisposeCleanupCancellationTokenSource(Task completedTask)
    {
        if (completedTask.IsFaulted && completedTask.Exception is { } exception)
        {
            logger.LogError("Signal ID cleanup task failed after disposal: {Exception}",
                LoggingSanitizer.SanitizeExternalIdentifier(exception.ToString()));
        }

        cleanupCancellationTokenSource.Dispose();
    }
}
