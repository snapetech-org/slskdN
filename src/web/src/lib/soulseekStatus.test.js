import { soulseekStatus } from './soulseekStatus';

describe('Soulseek readiness', () => {
  it.each([
    [undefined, 'stale'],
    [{ snapshotStale: true, isConnected: true, isLoggedIn: true }, 'stale'],
    [{ isConnected: false, isLoggedIn: true }, 'disconnected'],
    [{ isConnecting: true }, 'connecting'],
    [{ isConnected: true, isLoggingIn: true }, 'authenticating'],
    [{ IsConnected: true, IsLoggedIn: false }, 'authenticating'],
    [{ isConnected: true, isLoggedIn: true, isTransitioning: true }, 'disconnecting'],
    [{ isConnected: true, isLoggedIn: true }, 'authenticated'],
    [{ IsConnected: true }, 'authenticated'],
  ])('uses the same readiness and presentation for %j', (server, phase) => {
    expect(soulseekStatus(server)).toMatchObject({ phase, ready: phase === 'authenticated' });
  });

  it('only announces scheduled retries when the watchdog is enabled', () => {
    const server = { isConnected: false };
    const watchdog = { isEnabled: true, nextAttemptAt: '2026-12-31T12:00:00Z' };
    expect(soulseekStatus(server, watchdog)).toMatchObject({ phase: 'retrying', ready: false });
    expect(soulseekStatus(server, { ...watchdog, isEnabled: false }).phase).toBe('disconnected');
  });
});
