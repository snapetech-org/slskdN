import '@testing-library/jest-dom';
import * as federationDiagnostics from '../../../lib/federationDiagnostics';
import * as lidarr from '../../../lib/lidarr';
import * as optionsApi from '../../../lib/options';
import * as slskdn from '../../../lib/slskdn';
import Integrations from './index';
import React from 'react';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { beforeEach, describe, expect, it, vi } from 'vitest';

vi.mock('../../../lib/slskdn', () => ({
  getCapabilities: vi.fn(),
  getMetadataProcessingStatus: vi.fn().mockResolvedValue({ active: [], history: [] }),
}));

vi.mock('../../../lib/lidarr', () => ({
  getStatus: vi.fn(),
  getWantedMissing: vi.fn(),
  importCompletedDirectory: vi.fn(),
  syncWanted: vi.fn(),
}));

vi.mock('../../../lib/federationDiagnostics', () => ({
  getDiagnostics: vi.fn(),
}));

vi.mock('../../../lib/options', () => ({
  applyOverlay: vi.fn(),
  getYaml: vi.fn(),
  updateYaml: vi.fn(),
}));
describe('Integrations', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    slskdn.getCapabilities.mockResolvedValue({ featureGates: { socialFederation: { enabled: true } } });
    Object.assign(navigator, {
      clipboard: {
        writeText: vi.fn().mockResolvedValue(undefined),
      },
    });
    federationDiagnostics.getDiagnostics.mockResolvedValue({
      data: {
        federation: {
          baseUrlConfigured: false,
          domainConfigured: true,
          enabled: true,
          exposure: 'Public',
          verifySignatures: false,
        },
        mesh: {
          selfPeerIdConfigured: true,
          soulseekRendezvousEnabled: false,
        },
        pods: {
          joinSignatureMode: 'Off',
          messageSignatureMode: 'Warn',
        },
        publishing: {
          defaultVisibility: 'public',
          enabled: true,
          publishableDomains: ['music'],
        },
        warnings: ['Public federation is enabled while HTTP signature verification is disabled.'],
      },
    });
  });

  it('surfaces VPN and Lidarr settings without exposing secrets', () => {
    render(
      <Integrations
        options={{
          integration: {
            lidarr: {
              apiKey: 'secret-key',
              autoImportCompleted: true,
              enabled: true,
              importMode: 'move',
              syncWantedToWishlist: true,
              url: 'http://lidarr.local:8686',
            },
            vpn: {
              enabled: true,
              gluetun: {
                url: 'http://127.0.0.1:8000',
              },
              pollingInterval: 2500,
              portForwarding: true,
              selfHostedRelay: true,
            },
          },
        }}
        state={{
          vpn: {
            forwardedPort: 50300,
            isConnected: true,
            isReady: true,
            publicIPAddress: '203.0.113.7',
            relay: {
              activeConnections: 4,
              bandwidthLimitMbit: 100,
              connected: true,
              connectionLimit: 128,
              latestHandshakeAt: '2026-07-30T15:00:00Z',
              latencyMs: 12.5,
              path: 'pong from home via DERP(tor) in 12.5ms',
              rxBytes: 1048576,
              transport: 'tailscale',
              txBytes: 2097152,
            },
          },
        }}
      />,
    );

    expect(screen.getByText('VPN')).toBeInTheDocument();
    expect(screen.getByText('203.0.113.7')).toBeInTheDocument();
    expect(screen.getAllByText('Self-hosted relay')).toHaveLength(2);
    expect(screen.getByText('12.5 ms')).toBeInTheDocument();
    expect(screen.getByText('1.0 MiB received / 2.0 MiB sent')).toBeInTheDocument();
    expect(screen.getByText('tailscale')).toBeInTheDocument();
    expect(screen.getByText('Latest Peer Activity')).toBeInTheDocument();
    expect(screen.getByText('pong from home via DERP(tor) in 12.5ms')).toBeInTheDocument();
    expect(screen.getAllByText('Lidarr').length).toBeGreaterThan(0);
    expect(screen.getByText('http://lidarr.local:8686')).toBeInTheDocument();
    expect(screen.getByText('API Key Configured')).toBeInTheDocument();
    expect(screen.queryByText('secret-key')).not.toBeInTheDocument();
  });

  it('skips federation diagnostics when the daemon cannot report capabilities', async () => {
    slskdn.getCapabilities.mockResolvedValue(null);
    render(<Integrations />);
    await waitFor(() => expect(slskdn.getCapabilities).toHaveBeenCalled());
    expect(screen.getByText('Checking feature availability…')).toBeInTheDocument();
    expect(federationDiagnostics.getDiagnostics).not.toHaveBeenCalled();
  });

  it('shows read-only federation and pod diagnostics', async () => {
    render(<Integrations />);

    expect(screen.getByText('Federation and Pod Diagnostics')).toBeInTheDocument();
    expect(await screen.findByText('Exposure: Public')).toBeInTheDocument();
    expect(screen.getByText('HTTP Signatures Off')).toBeInTheDocument();
    expect(screen.getByText('Pod join signatures')).toBeInTheDocument();
    expect(screen.getByText('Off')).toBeInTheDocument();
    expect(
      screen.getByText(
        'Public federation is enabled while HTTP signature verification is disabled.',
      ),
    ).toBeInTheDocument();
  });

  it('runs Lidarr admin actions', async () => {
    lidarr.getStatus.mockResolvedValue({
      appName: 'Lidarr',
      version: '2.0.0',
    });
    lidarr.syncWanted.mockResolvedValue({
      createdCount: 1,
      duplicateCount: 2,
      skippedCount: 3,
    });

    const view = render(<Integrations />);
    expect(screen.queryByText('Check Status')).not.toBeInTheDocument();
    expect(screen.queryByText('Sync Wanted')).not.toBeInTheDocument();
    expect(screen.queryByText('VPN')).not.toBeInTheDocument();
    view.rerender(<Integrations options={{ integration: { lidarr: { enabled: false } } }} />);
    expect(screen.queryByText('Check Status')).not.toBeInTheDocument();
    view.rerender(<Integrations options={{ integration: { lidarr: { enabled: true } } }} />);

    fireEvent.click(screen.getByText('Check Status'));
    expect(await screen.findByText(/Lidarr responded: Lidarr 2.0.0/)).toBeInTheDocument();

    fireEvent.click(screen.getByText('Sync Wanted'));
    await waitFor(() => {
      expect(lidarr.syncWanted).toHaveBeenCalled();
    });
    expect(screen.getByText(/Wanted sync: 1 created/)).toBeInTheDocument();
  });

  it('shows media-server adapter controls', () => {
    render(<Integrations />);

    expect(screen.getByText('Media Servers')).toBeInTheDocument();
    expect(
      screen.getByRole('button', { name: 'Review Plex sync readiness' }),
    ).toBeInTheDocument();
    expect(
      screen.getByRole('button', { name: 'Review Jellyfin / Emby sync readiness' }),
    ).toBeInTheDocument();
    expect(
      screen.getByRole('button', { name: 'Review Navidrome sync readiness' }),
    ).toBeInTheDocument();
    expect(
      screen.getByRole('button', { name: 'Preview Sync' }),
    ).toBeInTheDocument();
    expect(
      screen.getByRole('button', { name: 'Path Diagnostic' }),
    ).toBeInTheDocument();
    expect(
      screen.getByRole('button', { name: 'Review Contract' }),
    ).toBeInTheDocument();
  });

  it('shows Servarr setup readiness without running actions', () => {
    render(
      <Integrations
        options={{
          integration: {
            lidarr: {
              apiKey: 'fixture-key',
              autoImportCompleted: true,
              enabled: true,
              importPathFrom: '/downloads',
              importPathTo: '/library',
              syncWantedToWishlist: true,
              url: 'http://example.invalid:8686',
            },
          },
        }}
      />,
    );

    expect(screen.getByText('Servarr Setup')).toBeInTheDocument();
    expect(screen.getByText('Compatibility Review')).toBeInTheDocument();
    expect(screen.getByText('5/5 checks ready')).toBeInTheDocument();
    expect(screen.getAllByText('Base URL configured').length).toBeGreaterThan(0);
    expect(screen.getByText('Wanted pull enabled')).toBeInTheDocument();
    expect(screen.getByText('Wanted Pull Ready')).toBeInTheDocument();
    expect(screen.getByText('Import Ready')).toBeInTheDocument();
    expect(screen.queryByText('fixture-key')).not.toBeInTheDocument();
  });

  it('copies a Servarr compatibility review without running actions', async () => {
    render(<Integrations />);

    fireEvent.click(screen.getByRole('button', { name: 'Copy Servarr compatibility review' }));

    await waitFor(() => {
      expect(navigator.clipboard.writeText).toHaveBeenCalledWith(
        expect.stringContaining('slskdN Servarr compatibility review'),
      );
    });
    expect(lidarr.getStatus).not.toHaveBeenCalled();
    expect(lidarr.syncWanted).not.toHaveBeenCalled();
  });

  it('runs ready Servarr wanted sync from compatibility review', async () => {
    lidarr.syncWanted.mockResolvedValue({
      createdCount: 2,
      duplicateCount: 1,
      skippedCount: 0,
    });

    render(
      <Integrations
        options={{
          integration: {
            lidarr: {
              apiKey: 'fixture-key',
              autoImportCompleted: true,
              enabled: true,
              importPathFrom: '/downloads',
              importPathTo: '/library',
              syncWantedToWishlist: true,
              url: 'http://example.invalid:8686',
            },
          },
        }}
      />,
    );

    fireEvent.click(screen.getByRole('button', { name: 'Run ready Servarr actions' }));

    await waitFor(() => {
      expect(lidarr.syncWanted).toHaveBeenCalled();
    });
    expect(screen.getByText(/Wanted sync ran: 2 created/)).toBeInTheDocument();
  });

  it('persists metadata and Servarr settings to YAML without exposing secrets', async () => {
    optionsApi.getYaml.mockResolvedValue('integrations: {}\n');
    optionsApi.updateYaml.mockResolvedValue({});

    render(
      <Integrations
        options={{
          integration: {
            acoustid: {
              clientId: '*****',
              enabled: false,
            },
            chromaprint: {
              enabled: false,
            },
            lidarr: {
              apiKey: '*****',
              enabled: false,
            },
            musicbrainz: {
              baseUrl: 'https://musicbrainz.org/ws/2',
            },
          },
          remoteConfiguration: true,
        }}
      />,
    );

    expect(screen.getByText('Metadata and Servarr Settings')).toBeInTheDocument();
    expect(screen.getByText('AcoustID Client Configured')).toBeInTheDocument();
    expect(screen.getByText('Lidarr API Key Configured')).toBeInTheDocument();
    expect(screen.queryByText('*****')).not.toBeInTheDocument();

    fireEvent.click(screen.getByLabelText('Enable Chromaprint fingerprinting'));
    fireEvent.change(screen.getByLabelText('Chromaprint ffmpeg path'), {
      target: { value: '/usr/bin/ffmpeg' },
    });
    fireEvent.click(screen.getByLabelText('Enable AcoustID lookup'));
    fireEvent.change(screen.getByLabelText('AcoustID base URL'), {
      target: { value: 'https://api.acoustid.org/v2' },
    });
    fireEvent.change(screen.getByLabelText('MusicBrainz user agent'), {
      target: { value: 'slskdN-test/1.0' },
    });
    fireEvent.click(screen.getByLabelText('Enable Lidarr integration settings'));
    fireEvent.change(screen.getByLabelText('Lidarr base URL setting'), {
      target: { value: 'http://lidarr.local:8686' },
    });
    fireEvent.click(screen.getByLabelText('Enable Lidarr wanted sync setting'));
    fireEvent.change(screen.getByLabelText('Lidarr import path from setting'), {
      target: { value: '/downloads' },
    });
    fireEvent.change(screen.getByLabelText('Lidarr import path to setting'), {
      target: { value: '/library' },
    });
    fireEvent.click(screen.getByText('Save YAML'));

    await waitFor(() => {
      expect(optionsApi.updateYaml).toHaveBeenCalled();
    });

    const yaml = optionsApi.updateYaml.mock.calls[0][0].yaml;
    expect(yaml).toContain('chromaprint');
    expect(yaml).toContain('ffmpeg_path: /usr/bin/ffmpeg');
    expect(yaml).toContain('acoustid');
    expect(yaml).toContain('musicbrainz');
    expect(yaml).toContain('user_agent: slskdN-test/1.0');
    expect(yaml).toContain('lidarr');
    expect(yaml).toContain('url: http://lidarr.local:8686');
    expect(yaml).toContain('sync_wanted_to_wishlist: true');
    expect(yaml).not.toContain('*****');
    expect(
      screen.getByText('Metadata and Servarr integration settings saved to YAML.'),
    ).toBeInTheDocument();
  });

  it('does not write an empty required MusicBrainz user agent', async () => {
    optionsApi.getYaml.mockResolvedValue('integrations: {}\n');
    optionsApi.updateYaml.mockResolvedValue({});

    render(
      <Integrations
        options={{
          integration: {
            musicbrainz: {
              baseUrl: 'https://musicbrainz.org/ws/2',
            },
          },
          remoteConfiguration: true,
        }}
      />,
    );

    fireEvent.click(screen.getByText('Save YAML'));

    await waitFor(() => {
      expect(optionsApi.updateYaml).toHaveBeenCalled();
    });

    const yaml = optionsApi.updateYaml.mock.calls[0][0].yaml;
    expect(yaml).not.toMatch(/user_agent:/i);
    expect(
      screen.getByText('Metadata and Servarr integration settings saved to YAML.'),
    ).toBeInTheDocument();
  });

  it('applies source-feed integration toggles without exposing secrets', async () => {
    optionsApi.applyOverlay.mockResolvedValue({});

    render(
      <Integrations
        options={{
          integration: {
            lastfm: {
              apiKey: '*****',
              enabled: false,
            },
            spotify: {
              clientId: '*****',
              clientSecret: '*****',
              enabled: false,
              maxItemsPerImport: 500,
              market: 'US',
              timeoutSeconds: 20,
            },
            youtube: {
              apiKey: '*****',
              enabled: false,
            },
          },
          remoteConfiguration: true,
        }}
      />,
    );

    expect(screen.getByText('Source Feed Imports')).toBeInTheDocument();
    expect(screen.getByText('Spotify Client ID Configured')).toBeInTheDocument();
    expect(screen.queryByText('*****')).not.toBeInTheDocument();

    fireEvent.click(screen.getByLabelText('Enable Spotify source-feed imports'));
    fireEvent.click(screen.getByLabelText('Enable YouTube playlist source-feed imports'));
    fireEvent.click(screen.getByLabelText('Enable Last.fm source-feed imports'));
    fireEvent.change(screen.getByLabelText('Spotify client ID'), {
      target: { value: 'spotify-client' },
    });
    fireEvent.change(screen.getByLabelText('YouTube Data API key'), {
      target: { value: 'youtube-key' },
    });
    fireEvent.change(screen.getByLabelText('Last.fm API key'), {
      target: { value: 'lastfm-key' },
    });
    fireEvent.click(screen.getByText('Apply Runtime'));

    await waitFor(() => {
      expect(optionsApi.applyOverlay).toHaveBeenCalledWith({
        integration: {
          lastFm: {
            apiKey: 'lastfm-key',
            enabled: true,
          },
          spotify: {
            clientId: 'spotify-client',
            enabled: true,
            market: 'US',
            maxItemsPerImport: 500,
            redirectUri: '',
            timeoutSeconds: 20,
          },
          youTube: {
            apiKey: 'youtube-key',
            enabled: true,
          },
        },
      });
    });
    expect(
      screen.getByText('Source-feed integration settings applied for this running daemon.'),
    ).toBeInTheDocument();
  });

  it('persists source-feed settings to YAML from the web UI', async () => {
    optionsApi.getYaml.mockResolvedValue('integrations: {}\n');
    optionsApi.updateYaml.mockResolvedValue({});

    render(
      <Integrations
        options={{
          integration: {
            lastfm: {},
            spotify: {},
            youtube: {},
          },
          remoteConfiguration: true,
        }}
      />,
    );

    fireEvent.click(screen.getByLabelText('Enable YouTube playlist source-feed imports'));
    fireEvent.change(screen.getByLabelText('YouTube Data API key'), {
      target: { value: 'youtube-key' },
    });
    fireEvent.click(screen.getByText('Save YAML'));

    await waitFor(() => {
      expect(optionsApi.updateYaml).toHaveBeenCalled();
    });
    expect(optionsApi.updateYaml.mock.calls[0][0].yaml).toContain('youtube');
    expect(optionsApi.updateYaml.mock.calls[0][0].yaml).toContain('api_key: youtube-key');
    expect(
      screen.getByText('Source-feed integration settings saved to YAML.'),
    ).toBeInTheDocument();
  });

  it('only edits provider sections the host exposes', async () => {
    optionsApi.applyOverlay.mockResolvedValue({});
    optionsApi.getYaml.mockResolvedValue('integrations: { pushover: { enabled: true } }\n');
    optionsApi.updateYaml.mockResolvedValue({});
    const view = render(<Integrations options={{ remoteConfiguration: true }} />);
    expect(screen.queryByText('Notifications')).not.toBeInTheDocument();
    expect(screen.queryByText('Apply Runtime')).not.toBeInTheDocument();

    view.rerender(<Integrations options={{
      integration: { ntfy: { enabled: false }, pushover: null, pushbullet: [] },
      remoteConfiguration: true,
    }} />);
    expect(screen.queryByLabelText('Enable Pushover notifications')).not.toBeInTheDocument();
    expect(screen.queryByLabelText('Enable Pushbullet notifications')).not.toBeInTheDocument();
    fireEvent.click(screen.getByLabelText('Enable Ntfy notifications'));
    fireEvent.change(screen.getByLabelText('Ntfy topic URL'), {
      target: { value: 'https://example.invalid/topic' },
    });
    fireEvent.click(screen.getByText('Apply Runtime'));
    await waitFor(() => expect(optionsApi.applyOverlay).toHaveBeenCalledTimes(1));
    const patch = optionsApi.applyOverlay.mock.calls[0][0].integration;
    expect(Object.keys(patch)).toEqual(['ntfy']);
    expect(patch.ntfy.enabled).toBe(true);

    fireEvent.click(screen.getByText('Save YAML'));
    await waitFor(() => expect(optionsApi.updateYaml).toHaveBeenCalledTimes(1));
    const { yaml } = optionsApi.updateYaml.mock.calls[0][0];
    expect(yaml).toContain('pushover: { enabled: true }');
    expect(yaml).not.toContain('pushbullet');
    expect(yaml).not.toContain('user_key');
  });

  it('reads native provider names without replacing configured values with defaults', () => {
    render(<Integrations options={{ integration: {
      musicBrainz: { baseUrl: 'https://metadata.invalid/' },
      youTube: { apiKey: '*****' },
      lastFm: { apiKey: '*****' },
    } }} />);
    expect(screen.getByLabelText('MusicBrainz base URL')).toHaveValue('https://metadata.invalid/');
    expect(screen.getByText('YouTube API Key Configured')).toBeInTheDocument();
    expect(screen.getByText('Last.fm API Key Configured')).toBeInTheDocument();
    expect(screen.queryByText('Spotify Client ID Missing')).not.toBeInTheDocument();
    expect(screen.queryByText('AcoustID Client Missing')).not.toBeInTheDocument();
  });

  it('applies notification integration settings without exposing secrets', async () => {
    optionsApi.applyOverlay.mockResolvedValue({});

    render(
      <Integrations
        options={{
          integration: {
            ntfy: {
              enabled: false,
              notificationPrefix: 'slskdN',
            },
            pushbullet: {
              accessToken: '*****',
              cooldownTime: 900000,
              enabled: false,
              notificationPrefix: 'From slskdN:',
              retryAttempts: 3,
            },
            pushover: {
              token: '*****',
              userKey: '*****',
            },
          },
          remoteConfiguration: true,
        }}
      />,
    );

    expect(screen.getByText('Notifications')).toBeInTheDocument();
    expect(screen.getByText('Pushbullet Token Configured')).toBeInTheDocument();
    expect(screen.getByText('Pushover Secrets Configured')).toBeInTheDocument();
    expect(screen.queryByText('*****')).not.toBeInTheDocument();

    fireEvent.click(screen.getByLabelText('Enable Pushbullet notifications'));
    fireEvent.click(screen.getByLabelText('Enable Ntfy notifications'));
    fireEvent.change(screen.getByLabelText('Ntfy topic URL'), {
      target: { value: 'https://ntfy.sh/slskdn' },
    });
    fireEvent.click(screen.getByText('Apply Runtime'));

    await waitFor(() => {
      expect(optionsApi.applyOverlay).toHaveBeenCalledWith({
        integration: {
          ntfy: {
            enabled: true,
            notificationPrefix: 'slskdN',
            notifyOnPrivateMessage: true,
            notifyOnRoomMention: true,
            url: 'https://ntfy.sh/slskdn',
          },
          pushbullet: {
            cooldownTime: 900000,
            enabled: true,
            notificationPrefix: 'From slskdN:',
            notifyOnPrivateMessage: true,
            notifyOnRoomMention: true,
            retryAttempts: 3,
          },
          pushover: {
            enabled: false,
            notificationPrefix: 'slskdN',
            notifyOnPrivateMessage: true,
            notifyOnRoomMention: true,
          },
        },
      });
    });
    expect(
      screen.getByText(
        'Notification integration settings applied for this running daemon.',
      ),
    ).toBeInTheDocument();
  });

  it('persists notification settings to YAML from the web UI', async () => {
    optionsApi.getYaml.mockResolvedValue('integrations: {}\n');
    optionsApi.updateYaml.mockResolvedValue({});

    render(
      <Integrations
        options={{
          integration: {
            ntfy: {},
            pushbullet: {},
            pushover: {},
          },
          remoteConfiguration: true,
        }}
      />,
    );

    fireEvent.click(screen.getByLabelText('Enable Pushover notifications'));
    fireEvent.change(screen.getByLabelText('Pushover user key'), {
      target: { value: 'pushover-user' },
    });
    fireEvent.change(screen.getByLabelText('Pushover API token'), {
      target: { value: 'pushover-token' },
    });
    fireEvent.click(screen.getByText('Save YAML'));

    await waitFor(() => {
      expect(optionsApi.updateYaml).toHaveBeenCalled();
    });
    expect(optionsApi.updateYaml.mock.calls[0][0].yaml).toContain('pushover');
    expect(optionsApi.updateYaml.mock.calls[0][0].yaml).toContain(
      'user_key: pushover-user',
    );
    expect(optionsApi.updateYaml.mock.calls[0][0].yaml).toContain(
      'token: pushover-token',
    );
    expect(
      screen.getByText('Notification integration settings saved to YAML.'),
    ).toBeInTheDocument();
  });

  it('applies FTP integration settings without exposing secrets', async () => {
    optionsApi.applyOverlay.mockResolvedValue({});

    render(
      <Integrations
        options={{
          integration: {
            ftp: {
              address: 'ftp.old.invalid',
              enabled: false,
              password: '*****',
              port: 21,
              remotePath: '/',
            },
          },
          remoteConfiguration: true,
        }}
      />,
    );

    expect(screen.getByText('FTP Uploads')).toBeInTheDocument();
    expect(screen.getByText('Password Configured')).toBeInTheDocument();
    expect(screen.queryByText('*****')).not.toBeInTheDocument();

    fireEvent.click(screen.getByLabelText('Enable FTP completed-download uploads'));
    fireEvent.change(screen.getByLabelText('FTP server address'), {
      target: { value: 'ftp.example.net' },
    });
    fireEvent.change(screen.getByLabelText('FTP username'), {
      target: { value: 'slskdn' },
    });
    fireEvent.change(screen.getByLabelText('FTP password'), {
      target: { value: 'ftp-secret' },
    });
    fireEvent.change(screen.getByLabelText('FTP remote upload path'), {
      target: { value: '/incoming' },
    });
    fireEvent.click(screen.getByText('Apply Runtime'));

    await waitFor(() => {
      expect(optionsApi.applyOverlay).toHaveBeenCalledWith({
        integration: {
          ftp: {
            address: 'ftp.example.net',
            connectionTimeout: 5000,
            enabled: true,
            encryptionMode: 'auto',
            ignoreCertificateErrors: false,
            overwriteExisting: true,
            password: 'ftp-secret',
            port: 21,
            remotePath: '/incoming',
            retryAttempts: 3,
            username: 'slskdn',
          },
        },
      });
    });
    expect(
      screen.getByText('FTP integration settings applied for this running daemon.'),
    ).toBeInTheDocument();
  });

  it('persists FTP settings to YAML from the web UI', async () => {
    optionsApi.getYaml.mockResolvedValue('integrations: {}\n');
    optionsApi.updateYaml.mockResolvedValue({});

    render(
      <Integrations
        options={{
          integration: {
            ftp: {},
          },
          remoteConfiguration: true,
        }}
      />,
    );

    fireEvent.click(screen.getByLabelText('Enable FTP completed-download uploads'));
    fireEvent.change(screen.getByLabelText('FTP server address'), {
      target: { value: 'ftp.example.net' },
    });
    fireEvent.change(screen.getByLabelText('FTP password'), {
      target: { value: 'ftp-secret' },
    });
    fireEvent.click(screen.getByText('Save YAML'));

    await waitFor(() => {
      expect(optionsApi.updateYaml).toHaveBeenCalled();
    });
    expect(optionsApi.updateYaml.mock.calls[0][0].yaml).toContain('ftp');
    expect(optionsApi.updateYaml.mock.calls[0][0].yaml).toContain(
      'address: ftp.example.net',
    );
    expect(optionsApi.updateYaml.mock.calls[0][0].yaml).toContain(
      'password: ftp-secret',
    );
    expect(
      screen.getByText('FTP integration settings saved to YAML.'),
    ).toBeInTheDocument();
  });
});
