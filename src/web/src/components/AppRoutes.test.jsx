// <copyright file="AppRoutes.test.jsx" company="slskdN Team">
// Copyright (c) slskdN Team. All rights reserved.
// </copyright>

import AppRoutes from './AppRoutes';
import { getTransferSummary } from '../lib/reports';
import React, { Suspense } from 'react';
import { fireEvent, render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';

vi.mock('../lib/reports', () => ({ getTransferSummary: vi.fn() }));
vi.mock('./System/System', () => ({
  default: () => <div data-testid="system-route">System</div>,
}));

const renderRoutes = (initialEntry, isAgent = false) =>
  render(
    <MemoryRouter initialEntries={[initialEntry]}>
      <Suspense fallback={<div>Loading route</div>}>
        <AppRoutes
          applicationOptions={{}}
          applicationState={{ server: { isConnected: true } }}
          isAgent={isAgent}
          theme="dark"
        />
      </Suspense>
    </MemoryRouter>,
  );

describe('AppRoutes', () => {
  beforeEach(() => {
    getTransferSummary.mockResolvedValue({ Download: {}, Upload: {} });
  });

  it('offers a nonblocking setup check, keeps the mount prefix and remembers dismissal', async () => {
    localStorage.clear();
    const { unmount } = render(
      <MemoryRouter basename="/music" initialEntries={['/music/dashboard']}>
        <Suspense fallback={null}>
          <AppRoutes applicationOptions={{}} applicationState={{}} isAgent={false} />
        </Suspense>
      </MemoryRouter>,
    );
    expect(await screen.findByTestId('dashboard-setup', {}, { timeout: 5000 })).toBeInTheDocument();
    expect(screen.getByRole('link', { name: /Visibility/ })).toHaveAttribute('href', '/music/system/network');
    expect(screen.getByRole('link', { name: 'Options' })).toHaveAttribute('href', '/music/system/options');
    fireEvent.click(screen.getByText('What others can see'));
    expect(screen.getByRole('link', { name: 'Public DHT' })).toHaveAttribute('href', '/music/system/policies#dht');
    expect(screen.getByText(/IP address and port/)).toBeVisible();
    expect(screen.getByRole('link', { name: /Model Context Protocol/ })).toHaveAttribute(
      'href', expect.stringContaining('/integrations/snapetech-mcp.md#tools-and-api-access'),
    );
    expect(screen.getByText(/An external assistant can read/)).toBeVisible();
    expect(screen.getByRole('link', { name: 'API Key' })).toHaveAttribute('href', '/music/system/policies#api-keys');
    expect(screen.getByRole('link', { name: /Moderation \/ Control Plane/ })).toHaveAttribute(
      'href', expect.stringContaining('/MCP-HARDENING.md'),
    );
    for (const name of ['Mesh', 'Pods', 'feature.SocialFederation', 'Multi-source downloads']) {
      expect(screen.getByRole('link', { name })).toHaveAttribute('href', '/music/system/options');
    }
    fireEvent.click(screen.getByRole('button', { name: 'Open setup health check' }));
    expect(await screen.findByRole('button', { name: 'Storage Review' })).toBeInTheDocument();
    fireEvent.keyDown(document, { key: 'Escape', keyCode: 27 });
    const dismiss = screen.getByRole('button', { name: 'Dismiss' });
    dismiss.focus();
    expect(dismiss).toHaveFocus();
    fireEvent.click(dismiss);
    expect(screen.getByRole('heading', { name: 'Transfer overview' })).toHaveFocus();
    expect(screen.queryByTestId('dashboard-setup')).not.toBeInTheDocument();
    unmount();
    renderRoutes('/');
    expect(await screen.findByRole('heading', { name: 'Transfer overview' })).toBeInTheDocument();
    expect(screen.queryByTestId('dashboard-setup')).not.toBeInTheDocument();
    localStorage.clear();
  });

  it('uses the dashboard as the normal home and unknown-route destination', async () => {
    const { unmount } = renderRoutes('/');
    expect(await screen.findByRole('heading', { name: 'Transfer overview' })).toBeInTheDocument();

    unmount();
    renderRoutes('/unknown-page');
    expect(await screen.findByRole('heading', { name: 'Transfer overview' })).toBeInTheDocument();
  });

  it('keeps agent mode in System when the home route is opened', async () => {
    renderRoutes('/', true);
    expect(await screen.findByTestId('system-route')).toBeInTheDocument();
  });
});
