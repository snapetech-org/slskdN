// <copyright file="index.test.jsx" company="slskdN Team">
// Copyright (c) slskdN Team. All rights reserved.
// </copyright>

import * as slskdnAPI from '../../../lib/slskdn';
import Network from '.';
import useFeatureGates from '../../Shared/useFeatureGates';
import { act, fireEvent, render, screen, waitFor } from '@testing-library/react';
import React from 'react';
import userEvent from '@testing-library/user-event';
import { toast } from 'react-toastify';

vi.mock('../../../lib/slskdn');
vi.mock('../../Shared/useFeatureGates', () => ({
  default: vi.fn(),
  isFeatureEnabled: (featureGates, featureId) =>
    featureGates?.[featureId]?.enabled !== false,
}));
vi.mock('../../Shared', () => ({
  LoaderSegment: () => <div>Loading...</div>,
  ShrinkableButton: ({ children, tooltip, ...props }) => (
    <button
      title={tooltip}
      {...props}
    >
      {children}
    </button>
  ),
}));
vi.mock('react-toastify', () => ({
  toast: {
    error: vi.fn(),
    info: vi.fn(),
    success: vi.fn(),
  },
}));

describe('Network', () => {
  beforeEach(() => {
    jest.clearAllMocks();
    useFeatureGates.mockReturnValue({ featureGates: {}, ready: true });
    Object.defineProperty(navigator, 'clipboard', {
      configurable: true,
      value: {
        writeText: vi.fn().mockResolvedValue(undefined),
      },
    });
    window.localStorage.clear();
    slskdnAPI.getSlskdnStats.mockResolvedValue({
      backfill: {
        completedToday: 0,
        discoveryRate: 0,
        isActive: false,
        pendingCount: 0,
      },
      capabilities: { features: [], version: 'slskdn' },
      dht: {
        dhtNodeCount: 0,
        isEnabled: true,
        isLanOnly: false,
        isDhtRunning: true,
      },
      discoveredPeers: [],
      hashDb: { currentSeqId: 0, totalEntries: 0 },
      mesh: {
        connectedPeerCount: 0,
        warnings: [],
      },
      meshPeers: [],
      swarmJobs: [],
    });
  });

  afterEach(() => {
    vi.useRealTimers();
    Object.defineProperty(document, 'hidden', {
      configurable: true,
      value: false,
    });
  });

  it('separates configured switches from current traffic without fetching more data', async () => {
    slskdnAPI.getSlskdnStats.mockResolvedValue({
      dht: {
        isEnabled: true,
        isDhtRunning: true,
        lastSuccessfulDhtContactAt: '2026-12-30T21:00:00Z',
        activeMeshConnections: 0,
      },
      meshPolicy: { direct: true, i2P: false, overlay: true, quicSupported: false, stun: false, tor: true },
      lanAdvertisement: { active: false, lastSentAt: '2026-12-30T20:00:00Z' },
      swarmJobs: [],
    });
    render(<Network
      options={{ feature: { mesh: true, pods: true }, lanDiscovery: { advertise: true } }}
      state={{ pendingDhtPolicy: { enabled: false, lanOnly: true } }}
    />);
    await userEvent.click(await screen.findByText('Network Configuration'));
    const dht = (await screen.findByText('dht.enabled')).closest('tr');
    expect(dht.cells[1]).toHaveTextContent('Off');
    expect(dht.cells[2]).toHaveTextContent('On');
    expect(dht.querySelector('time')).toHaveAttribute('datetime', '2026-12-30T21:00:00.000Z');
    expect(dht.querySelector('a')).toHaveAttribute('href', '/system/policies#dht');
    const table = dht.closest('table');
    const row = (key) => [...table.rows].find((entry) => entry.cells[0].textContent === key);
    expect(row('feature.Mesh').cells[2]).toHaveTextContent('Off');
    expect(row('mesh.enable_stun').cells[1]).toHaveTextContent('Off');
    expect(row('mesh.transport.enable_direct').cells[1]).toHaveTextContent('On');
    expect(row('mesh.transport.tor.enabled').cells[1]).toHaveTextContent('On');
    expect(row('mesh.transport.i2p.enabled').cells[1]).toHaveTextContent('Off');
    expect(row('overlay.enable_quic').cells[1]).toHaveTextContent('Unknown');
    expect(row('mesh.transport.tor.enabled').cells[2]).toHaveTextContent('Unknown');
    const advertisement = row('lan_discovery.advertise');
    expect(advertisement.cells[1]).toHaveTextContent('On');
    expect(advertisement.cells[2]).toHaveTextContent('Off');
    expect(advertisement.cells[3]).toHaveTextContent(/sent/i);
    expect(advertisement.querySelector('time')).toHaveAttribute('datetime', '2026-12-30T20:00:00.000Z');
    expect(row('feature.Pods').cells[2]).toHaveTextContent('Unknown');
    expect(row('feature.Pods').querySelector('a')).toHaveAttribute('href', '/system/options');
    expect(slskdnAPI.getSlskdnStats).toHaveBeenCalledTimes(1);
  });

  it('shows observed service activity even when the configured switch differs', async () => {
    const at = '2026-12-30T21:00:00Z';
    slskdnAPI.getSlskdnStats.mockResolvedValue({
      activity: {
        pods: { at, recent: true, sent: true },
        federation: { at, recent: false },
        signals: { at: 'invalid', recent: true },
        virtualSoulfind: { at, recent: true },
        swarm: { at, recent: true },
      },
      swarmJobs: [],
    });
    render(<Network options={{ feature: { pods: false } }} state={{}} />);
    await userEvent.click(await screen.findByText('Network Configuration'));
    const table = (await screen.findByText('dht.enabled')).closest('table');
    const row = (key) => [...table.rows].find((entry) => entry.cells[0].textContent === key);
    expect(row('feature.Pods').cells[1]).toHaveTextContent('Off');
    expect(row('feature.Pods').cells[2]).toHaveTextContent('On');
    expect(row('feature.Pods').cells[3]).toHaveTextContent(/sent/i);
    expect(row('feature.SocialFederation').cells[2]).toHaveTextContent('Off');
    expect(row('feature.SocialFederation').querySelector('time')).toBeInTheDocument();
    expect(row('signalSystem.enabled').cells[2]).toHaveTextContent('Unknown');
    expect(row('feature.VirtualSoulfind').cells[2]).toHaveTextContent('On');
    expect(row('feature.MultiSourceDownloads').cells[2]).toHaveTextContent('Off');
    expect(row('feature.MultiSourceDownloads').querySelector('time')).toBeInTheDocument();
  });

  it.each([
    [undefined, 'Unknown'],
    [[], 'Off'],
    [[{ activeSources: 0 }], 'Off'],
    [[{ activeSources: 0 }, {}], 'Unknown'],
    [[{ activeSources: -1 }], 'Unknown'],
    [[{}, { activeSources: 2 }], 'On'],
  ])('uses measured sources for multi-source activity (%j)', async (swarmJobs, expected) => {
    slskdnAPI.getSlskdnStats.mockResolvedValue({ swarmJobs });
    render(<Network options={{}} state={{}} />);
    await userEvent.click(await screen.findByText('Network Configuration'));
    const row = (await screen.findByText('feature.MultiSourceDownloads')).closest('tr');
    expect(row.cells[2]).toHaveTextContent(expected);
  });

  it('disables mesh actions and labels gated network features when unavailable', async () => {
    useFeatureGates.mockReturnValue({
      featureGates: {
        dht: { enabled: false, message: 'Experimental feature is disabled.' },
        mesh: { enabled: false, message: 'Experimental feature is disabled.' },
        multiSourceDownloads: {
          enabled: false,
          message: 'Experimental feature is disabled.',
        },
      },
      ready: true,
    });
    slskdnAPI.getSlskdnStats.mockResolvedValue({
      capabilities: { features: [], version: 'slskdn' },
      dht: { dhtNodeCount: 0, isDhtRunning: false },
      discoveredPeers: [],
      hashDb: { currentSeqId: 0, totalEntries: 0 },
      mesh: { connectedPeerCount: 1, warnings: [] },
      meshPeers: [{ username: 'mesh-peer' }],
      swarmJobs: [{ filename: '/tmp/file.flac', jobId: 'swarm-disabled' }],
    });

    render(<Network theme="light" />);

    expect(await screen.findByText('Mesh is disabled')).toBeInTheDocument();
    expect(screen.getByText('DHT rendezvous is disabled')).toBeInTheDocument();
    expect(screen.getByText('Multi-source downloads is disabled')).toBeInTheDocument();
    expect(screen.getByText('Disabled')).toBeInTheDocument();
    expect(screen.queryByText('swarm-disabled')).not.toBeInTheDocument();
    expect(
      screen.getByRole('button', { name: 'Sync' }),
    ).toBeDisabled();
    fireEvent.click(screen.getByRole('button', { name: 'Sync' }));
    expect(slskdnAPI.triggerMeshSync).not.toHaveBeenCalled();
  });
  it('shows the connectivity diagnostics warning when no peers are reachable', async () => {
    render(<Network theme="light" />);

    await waitFor(() => {
      expect(screen.getByText('Connectivity diagnostics')).toBeInTheDocument();
    });

    expect(
      screen.getByText(/configured Soulseek listen port is reachable/i),
    ).toBeInTheDocument();
    expect(screen.getByText('Network Health')).toBeInTheDocument();
    expect(screen.getByText('Needs attention')).toBeInTheDocument();
  });

  it('shows the daemon restart requirement on the Network page', async () => {
    render(<Network state={{ pendingRestart: true }} theme="light" />);

    expect(await screen.findByText('Restart required')).toBeInTheDocument();
  });

  it('shows active and configured DHT values when a saved policy needs a restart', async () => {
    render((
      <Network
        state={{
          pendingDhtPolicy: { enabled: false, lanOnly: true },
          pendingRestart: true,
        }}
        theme="light"
      />
    ));

    const values = await screen.findByTestId('dht-restart-values');

    expect(values).toHaveTextContent(/Active/);
    expect(values).toHaveTextContent('DHT: Enabled');
    expect(values).toHaveTextContent('Skip public DHT discovery: Disabled');
    expect(values).toHaveTextContent(/Configured/);
    expect(values).toHaveTextContent('DHT: Disabled');
    expect(values).toHaveTextContent('Skip public DHT discovery: Enabled');
  });

  it('copies a network health report', async () => {
    render(<Network theme="light" />);

    await waitFor(() => {
      expect(screen.getByText('Network Health')).toBeInTheDocument();
    });

    fireEvent.click(screen.getByRole('button', { name: 'Copy network health report' }));

    await waitFor(() => {
      expect(navigator.clipboard.writeText).toHaveBeenCalledWith(
        expect.stringContaining('slskdN network health report'),
      );
    });
  });

  it('reports a mesh sync error instead of showing a success toast', async () => {
    slskdnAPI.getSlskdnStats.mockResolvedValueOnce({
      capabilities: { features: [], version: 'slskdN' },
      dht: {},
      hashDb: {},
      mesh: { connectedPeerCount: 1, warnings: [] },
      meshPeers: [{ username: 'mesh-peer' }],
      swarmJobs: [],
    });
    slskdnAPI.triggerMeshSync.mockResolvedValueOnce({
      error: 'Peer does not support mesh sync',
      success: false,
    });

    render(<Network theme="light" />);

    fireEvent.click(await screen.findByRole('button', { name: 'Sync' }));

    await waitFor(() => {
      expect(toast.error).toHaveBeenCalledWith('Peer does not support mesh sync');
    });
    expect(toast.success).not.toHaveBeenCalledWith('Sync initiated with mesh-peer');
  });

  it('shows success only when the mesh sync result reports success', async () => {
    slskdnAPI.getSlskdnStats.mockResolvedValueOnce({
      capabilities: { features: [], version: 'slskdN' },
      dht: {},
      hashDb: {},
      mesh: { connectedPeerCount: 1, warnings: [] },
      meshPeers: [{ username: 'mesh-peer' }],
      swarmJobs: [],
    });
    slskdnAPI.triggerMeshSync.mockResolvedValueOnce({ success: true });

    render(<Network theme="light" />);

    fireEvent.click(await screen.findByRole('button', { name: 'Sync' }));

    await waitFor(() => {
      expect(toast.success).toHaveBeenCalledWith('Sync initiated with mesh-peer');
    });
  });

  it('explains the public discovery opt-out even with a connected peer and links to the in-app policy controls', async () => {
    slskdnAPI.getSlskdnStats.mockResolvedValueOnce({
      backfill: {
        completedToday: 0,
        discoveryRate: 0,
        isActive: false,
        pendingCount: 0,
      },
      capabilities: { features: [], version: 'slskdn' },
      dht: {
        dhtNodeCount: 0,
        isEnabled: true,
        isLanOnly: true,
        activeMeshConnections: 1,
        isDhtRunning: false,
      },
      hashDb: { currentSeqId: 0, totalEntries: 0 },
      mesh: {
        connectedPeerCount: 0,
        warnings: [],
      },
      swarmJobs: [],
    });

    render(<Network theme="light" />);

    await waitFor(() => {
      expect(screen.getByText('Public DHT discovery is off')).toBeInTheDocument();
    });

    expect(screen.queryByText('Connectivity diagnostics')).not.toBeInTheDocument();
    expect(
      screen.getByText('This setting skips public DHT discovery. Known peers can still connect. Mesh transports, STUN and local advertising have separate settings.'),
    ).toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'Policies' })).toHaveAttribute('href', '/system/policies#dht');
  });

  it('dismisses the public DHT notice with the keyboard and remembers the choice', async () => {
    const user = userEvent.setup();
    render(<Network theme="light" />);

    await waitFor(() => {
      expect(
        screen.getByText('Public DHT exposure notice'),
      ).toBeInTheDocument();
    });

    expect(screen.getByRole('link', { name: /Skip public DHT discovery.*Policies/ })).toHaveAttribute('href', '/system/policies#dht');
    const dismissButton = screen.getByRole('button', {
      name: 'Dismiss public DHT exposure notice',
    });
    dismissButton.focus();
    await user.keyboard('{Enter}');

    await waitFor(() => {
      expect(
        screen.queryByText('Public DHT exposure notice'),
      ).not.toBeInTheDocument();
    });

    const consentKey = Array.from({ length: window.localStorage.length }, (_, index) =>
      window.localStorage.key(index),
    ).find((key) => key?.startsWith('slskdn:ui:dht-public-exposure:consent-v1:'));
    expect(consentKey).toBeDefined();
    expect(window.localStorage.getItem(consentKey)).toBe('true:false');
  });

  it('shows the public DHT notice before the DHT engine is ready', async () => {
    slskdnAPI.getSlskdnStats.mockResolvedValueOnce({
      dht: {
        dhtNodeCount: 0,
        isEnabled: true,
        isLanOnly: false,
        isDhtRunning: false,
      },
      mesh: { connectedPeerCount: 0, warnings: [] },
    });

    render(<Network theme="light" />);

    await waitFor(() => {
      expect(screen.getByText('Public DHT exposure notice')).toBeInTheDocument();
    });
  });

  it.each([
    ['', 'current', false],
    ['', 'previous', true],
    ['other', 'current', true],
  ])('scopes DHT acknowledgment to %s and configuration %s', async (node, saved, visible) => {
    const scope = encodeURIComponent(window.location.host + window.location.pathname + node);
    window.localStorage.setItem(
      `slskdn:ui:dht-public-exposure:consent-v1:${scope}`,
      `true:false:${saved}`,
    );
    slskdnAPI.getSlskdnStats.mockResolvedValueOnce({
      dht: {
        dhtNodeCount: 0,
        exposureConfigurationId: 'current',
        isDhtRunning: true,
        isEnabled: true,
        isLanOnly: false,
      },
      mesh: { connectedPeerCount: 0, warnings: [] },
    });

    render(<Network theme="light" />);

    await screen.findByText('Mesh Sync Security');
    await waitFor(() => {
      expect(Boolean(screen.queryByText('Public DHT exposure notice'))).toBe(visible);
    });
  });

  it('does not show connectivity diagnostics when DHT status has peers', async () => {
    window.localStorage.setItem('slskdn:ui:dht-public-exposure:consent-v1:localhost%2F', 'true:false');
    slskdnAPI.getSlskdnStats.mockResolvedValueOnce({
      backfill: {
        completedToday: 0,
        discoveryRate: 0,
        isActive: false,
        pendingCount: 0,
      },
      capabilities: { features: [], version: 'slskdn' },
      dht: {
        activeMeshConnections: 1,
        dhtNodeCount: 155,
        discoveredPeerCount: 37,
        isEnabled: true,
        isLanOnly: false,
        isDhtRunning: true,
      },
      hashDb: { currentSeqId: 0, totalEntries: 0 },
      mesh: {
        connectedPeerCount: 0,
        warnings: [],
      },
      swarmJobs: [],
    });

    render(<Network theme="light" />);

    await waitFor(() => {
      expect(screen.getByText('Mesh Sync Security')).toBeInTheDocument();
    });

    expect(screen.queryByText('Connectivity diagnostics')).not.toBeInTheDocument();
    expect(screen.getByText('Healthy')).toBeInTheDocument();
  });

  it('does not show the DHT exposure notice when DHT is LAN-only', async () => {
    slskdnAPI.getSlskdnStats.mockResolvedValueOnce({
      backfill: {
        completedToday: 0,
        discoveryRate: 0,
        isActive: false,
        pendingCount: 0,
      },
      capabilities: { features: [], version: 'slskdn' },
      dht: {
        dhtNodeCount: 3,
        isEnabled: true,
        isLanOnly: true,
        isDhtRunning: true,
      },
      hashDb: { currentSeqId: 0, totalEntries: 0 },
      mesh: {
        connectedPeerCount: 0,
        warnings: [],
      },
      swarmJobs: [],
    });

    render(<Network theme="light" />);

    await waitFor(() => {
      expect(screen.queryByText('Public DHT exposure notice')).not.toBeInTheDocument();
    });
  });

  it('does not show the DHT exposure notice when the backend reports lanOnly', async () => {
    slskdnAPI.getSlskdnStats.mockResolvedValueOnce({
      backfill: {
        completedToday: 0,
        discoveryRate: 0,
        isActive: false,
        pendingCount: 0,
      },
      capabilities: { features: [], version: 'slskdn' },
      dht: {
        dhtNodeCount: 3,
        isEnabled: true,
        lanOnly: true,
        isDhtRunning: true,
      },
      hashDb: { currentSeqId: 0, totalEntries: 0 },
      mesh: {
        connectedPeerCount: 0,
        warnings: [],
      },
      swarmJobs: [],
    });

    render(<Network theme="light" />);

    await waitFor(() => {
      expect(screen.queryByText('Public DHT exposure notice')).not.toBeInTheDocument();
    });
  });

  it('renders inverted statistics in dark theme', async () => {
    const { container } = render(<Network theme="dark" />);

    await waitFor(() => {
      expect(screen.getByText('Mesh Sync Security')).toBeInTheDocument();
    });

    expect(container.querySelector('.ui.inverted.statistics')).not.toBeNull();
  });

  it('loads the dashboard and peer lists through one combined request', async () => {
    slskdnAPI.getSlskdnStats.mockResolvedValueOnce({
      capabilities: { features: [], version: 'slskdn' },
      dht: {},
      discoveredPeers: [{ username: 'discovered-peer' }],
      hashDb: {},
      mesh: { warnings: [] },
      meshPeers: [{ username: 'mesh-peer' }],
      swarmJobs: [],
    });

    render(<Network theme="light" />);

    expect(await screen.findByText('mesh-peer')).toBeInTheDocument();
    expect(screen.getByText('discovered-peer')).toBeInTheDocument();
    expect(slskdnAPI.getSlskdnStats).toHaveBeenCalledWith({
      includePeers: true,
    });
    expect(slskdnAPI.getMeshPeers).not.toHaveBeenCalled();
    expect(slskdnAPI.getDiscoveredPeers).not.toHaveBeenCalled();
  });

  it('does not overlap slow dashboard polls', async () => {
    vi.useFakeTimers();
    let resolveStats;
    slskdnAPI.getSlskdnStats.mockReturnValue(
      new Promise((resolve) => {
        resolveStats = resolve;
      }),
    );

    render(<Network theme="light" />);

    await act(async () => {
      await vi.advanceTimersByTimeAsync(30_000);
    });

    expect(slskdnAPI.getSlskdnStats).toHaveBeenCalledTimes(1);

    resolveStats({
      discoveredPeers: [],
      meshPeers: [],
    });
    await act(async () => {
      await Promise.resolve();
      await vi.advanceTimersByTimeAsync(10_000);
    });

    expect(slskdnAPI.getSlskdnStats).toHaveBeenCalledTimes(2);
  });

  it('pauses polling while the browser document is hidden', async () => {
    vi.useFakeTimers();
    Object.defineProperty(document, 'hidden', {
      configurable: true,
      value: true,
    });

    render(<Network theme="light" />);

    await act(async () => {
      await vi.advanceTimersByTimeAsync(30_000);
    });
    expect(slskdnAPI.getSlskdnStats).not.toHaveBeenCalled();

    Object.defineProperty(document, 'hidden', {
      configurable: true,
      value: false,
    });
    await act(async () => {
      document.dispatchEvent(new Event('visibilitychange'));
      await Promise.resolve();
    });

    expect(slskdnAPI.getSlskdnStats).toHaveBeenCalledTimes(1);
  });
});
