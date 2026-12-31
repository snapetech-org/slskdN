import YAML from 'yaml';
import {
  buildDiagnosticBundle,
  redactDiagnosticValue,
} from './diagnosticBundle';

describe('diagnosticBundle', () => {
  it('redacts sensitive nested keys', () => {
    expect(
      redactDiagnosticValue({
        apiKey: 'abc',
        nested: {
          password: 'secret',
          username: 'fixture_user',
        },
        tokenValue: 'tok',
      }),
    ).toEqual({
      apiKey: '[redacted]',
      nested: {
        password: '[redacted]',
        username: 'fixture_user',
      },
      tokenValue: '[redacted]',
    });
  });

  it('redacts sensitive query-like string values', () => {
    expect(
      redactDiagnosticValue(
        'https://example.test/callback?token=abc123&safe=yes secret=bad',
      ),
    ).toBe('https://example.test/callback?token=[redacted]&safe=yes secret=[redacted]');
  });

  it.each([
    [{ server: { isConnected: true, isLoggedIn: true } }, 'authenticated', true],
    [{ server: { isConnected: false, isLoggedIn: true } }, 'disconnected', false],
    [{ server: { snapshotStale: true, isLoggedIn: true }, connected: true }, 'stale', false],
    [{ Server: { IsConnected: true, IsLoggedIn: false } }, 'authenticating', false],
    [{ server: { isConnected: false }, connectionWatchdog: { isAttemptingConnection: true } }, 'retrying', false],
    [{ connected: true }, 'authenticated', true],
    [{}, 'stale', false],
  ])('reports only the session phase and readiness for %j', (state, phase, connected) => {
    const report = YAML.parse(buildDiagnosticBundle({ state: {
      ...state,
      error: 'private connection error',
      server: state.server && { ...state.server, state: 'private peer address' },
    } }));
    expect(report.state).toEqual({ connected, phase });
    expect(report.setupHealth.checks.find(({ area }) => area === 'Soulseek session').status)
      .toBe(connected ? 'pass' : 'fail');
    expect(JSON.stringify(report)).not.toContain('private');
  });

  it('builds a copyable diagnostic bundle without secrets', () => {
    const bundle = buildDiagnosticBundle({
      browser: {
        language: 'en-US',
        platform: 'Linux',
        userAgent: 'Vitest',
      },
      generatedAt: '2026-04-30T20:10:00.000Z',
      location: {
        hash: '#mesh',
        host: 'UNIQUE_PRIVATE_HOST_8a4377:5030',
        pathname: '/UNIQUE_PRIVATE_ROUTE_8a4377',
        protocol: 'http:',
      },
      options: {
        directories: {
          downloads: '/home/UNIQUE_LOCAL_PATH_8a4377/downloads',
        },
        shares: {
          directories: ['/home/UNIQUE_LOCAL_PATH_8a4377/music'],
        },
        soulseek: {
          username: 'UNIQUE_SOULSEEK_USERNAME_8a4377',
          password: 'plaintext',
        },
        web: {
          authentication: {
            apiKey: 'secret-api-key',
          },
        },
      },
      state: {
        apiToken: 'abc',
        connected: true,
        user: {
          username: 'UNIQUE_SOULSEEK_USERNAME_8a4377',
        },
      },
    });

    expect(bundle).toContain('generatedAt: 2026-04-30T20:10:00.000Z');
    expect(bundle).not.toContain('UNIQUE_SOULSEEK_USERNAME_8a4377');
    expect(bundle).not.toContain('UNIQUE_LOCAL_PATH_8a4377');
    expect(bundle).not.toContain('UNIQUE_PRIVATE_HOST_8a4377');
    expect(bundle).not.toContain('UNIQUE_PRIVATE_ROUTE_8a4377');
    expect(bundle).toContain('setupHealth:');
    expect(bundle).toContain('readiness: Ready');
    expect(bundle).toContain('score: 100');
    expect(bundle).not.toContain('password:');
    expect(bundle).not.toContain('apiToken:');
    expect(bundle).not.toContain('plaintext');
    expect(bundle).not.toContain('secret-api-key');
  });
});
