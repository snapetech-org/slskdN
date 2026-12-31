// ApplicationHub sends a fresh snapshot on every connection. Socket readiness
// alone is sufficient only for older daemons that omit the login flag.
export function soulseekStatus(server, watchdog) {
  if (!server || server.snapshotStale) {
    return { phase: 'stale', label: 'Waiting for status', color: 'grey', ready: false };
  }
  const connected = server.isConnected ?? server.IsConnected;
  const loggedIn = server.isLoggedIn ?? server.IsLoggedIn;
  if (server.isConnecting || server.IsConnecting) {
    return { phase: 'connecting', label: 'Connecting', color: 'yellow', ready: false };
  }
  if (server.isLoggingIn || server.IsLoggingIn || (connected && loggedIn === false)) {
    return {
      phase: 'authenticating',
      label: loggedIn === false ? 'Connected, not logged in' : 'Connecting',
      color: 'yellow',
      ready: false,
    };
  }
  if (server.isTransitioning || server.IsTransitioning) {
    return { phase: 'disconnecting', label: 'Disconnected', color: 'yellow', ready: false };
  }
  if (connected !== false && (loggedIn === true || (connected === true && loggedIn == null))) {
    return { phase: 'authenticated', label: 'Connected', color: 'green', ready: true };
  }
  if (watchdog?.isAttemptingConnection || (watchdog?.isEnabled && watchdog?.nextAttemptAt)) {
    return { phase: 'retrying', label: 'Retrying...', color: 'yellow', ready: false };
  }
  return { phase: 'disconnected', label: 'Disconnected', color: 'red', ready: false };
}

// Older setup screens received a flat connection flag. A live server snapshot
// takes precedence, including during reconnect when its fields are stale.
export function snapshotStatus(state = {}) {
  const server = state.server ?? state.Server;
  const legacy = state.connected ?? state.isConnected;
  const snapshot = server ? {
    ...server,
    isConnected: server.isConnected ?? server.IsConnected ?? server.connected ?? server.Connected,
    snapshotStale: server.snapshotStale ?? server.SnapshotStale,
  } : (typeof legacy === 'boolean' ? { isConnected: legacy } : undefined);
  return soulseekStatus(snapshot, state.connectionWatchdog ?? state.ConnectionWatchdog);
}
