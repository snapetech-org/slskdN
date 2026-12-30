import { reviewStorage } from '../../../lib/options';
import SetupHealthCheckModal from './SetupHealthCheckModal';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import React from 'react';

vi.mock('../../../lib/options', () => ({ reviewStorage: vi.fn() }));

describe('SetupHealthCheckModal', () => {
  beforeEach(() => {
    reviewStorage.mockReset();
    Object.assign(navigator, {
      clipboard: {
        writeText: vi.fn().mockResolvedValue(undefined),
      },
    });
  });

  it('runs a separate storage check on request and clears stale results on failure', async () => {
    reviewStorage.mockResolvedValueOnce([
      { setting: 'shares.directories[0]', access: 'readOnly', conflicts: ['directories.downloads'] },
      { setting: 'directories.downloads', access: 'readWrite', conflicts: ['shares.directories[0]'] },
      { setting: 'directories.incomplete', access: 'writeDenied', conflicts: [], incomplete: true },
    ]).mockRejectedValueOnce(new Error('/private/storage'));
    render(<SetupHealthCheckModal />);
    fireEvent.click(screen.getByRole('button', { name: 'Open setup health check' }));
    expect(reviewStorage).not.toHaveBeenCalled();
    const check = screen.getByRole('button', { name: 'Storage Review' });
    fireEvent.click(check);
    expect(await screen.findByText('Read only')).toBeInTheDocument();
    expect(screen.getByText('Read and write')).toBeInTheDocument();
    expect(screen.getByText('Write denied')).toBeInTheDocument();
    expect(screen.getAllByText('directories.downloads')).toHaveLength(2);
    fireEvent.click(check);
    expect(await screen.findByText(/Unavailable/)).toBeInTheDocument();
    expect(screen.queryByText('Read only')).not.toBeInTheDocument();
    expect(screen.queryByText('/private/storage')).not.toBeInTheDocument();
  });

  it('opens a setup health checklist from local state', () => {
    render(
      <SetupHealthCheckModal
        options={{
          directories: {
            downloads: '/fixture/downloads',
          },
          web: {
            authentication: {
              apiKey: 'fixture-api-key',
            },
          },
          shares: {
            directories: ['/fixture/music'],
          },
        }}
        state={{
          automation: {
            recipes: [{ id: 'local-diagnostics' }],
          },
          connected: true,
          downloads: [],
          jobs: [],
          user: {
            username: 'fixture_user',
          },
        }}
      />,
    );

    fireEvent.click(screen.getByRole('button', { name: 'Open setup health check' }));

    expect(screen.getByText('Ready')).toBeInTheDocument();
    expect(screen.getByText('Score')).toBeInTheDocument();
    expect(screen.getByText('Soulseek session')).toBeInTheDocument();
    expect(screen.getByText('Downloads')).toBeInTheDocument();
    expect(screen.getByText('Shares configured')).toBeInTheDocument();
  });

  it('filters setup health checks by diagnostic group', () => {
    render(
      <SetupHealthCheckModal
        options={{
          shares: {
            directories: [],
          },
        }}
        state={{
          connected: false,
        }}
      />,
    );

    fireEvent.click(screen.getByRole('button', { name: 'Open setup health check' }));
    expect(screen.getByText('Next Steps')).toBeInTheDocument();

    fireEvent.click(
      screen.getByRole('button', { name: 'Show Network setup health checks' }),
    );

    expect(screen.getByText('Soulseek session')).toBeInTheDocument();
    expect(screen.queryByText('Downloads')).not.toBeInTheDocument();

    fireEvent.click(
      screen.getByRole('button', { name: 'Show Storage setup health checks' }),
    );

    expect(screen.getByText('Downloads')).toBeInTheDocument();
    expect(screen.getByText('Shares')).toBeInTheDocument();
  });

  it('copies the setup health report', async () => {
    render(
      <SetupHealthCheckModal
        state={{
          connected: false,
        }}
      />,
    );

    fireEvent.click(screen.getByRole('button', { name: 'Open setup health check' }));
    fireEvent.click(screen.getByRole('button', { name: 'Copy setup health report' }));

    await waitFor(() => {
      expect(navigator.clipboard.writeText).toHaveBeenCalledWith(
        expect.stringContaining('slskdN setup health check'),
      );
    });
  });
});
