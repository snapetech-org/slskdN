import DiagnosticBundleModal from './DiagnosticBundleModal';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import React from 'react';

describe('DiagnosticBundleModal', () => {
  beforeEach(() => {
    Object.assign(navigator, {
      clipboard: {
        writeText: vi.fn().mockResolvedValue(undefined),
      },
    });
  });

  it('opens a redacted diagnostic bundle', () => {
    render(
      <DiagnosticBundleModal
        options={{
          directories: {
            downloads: '/fixture/downloads',
          },
          integration: {
            apiKey: 'secret-key',
            label: 'fixture-provider',
          },
          shares: {
            directories: ['/fixture/music'],
          },
          web: {
            authentication: {
              apiKey: 'secret-api-key',
            },
          },
        }}
        state={{
          connected: true,
          sessionToken: 'secret-token',
          user: {
            username: 'fixture_user',
          },
        }}
      />,
    );

    fireEvent.click(screen.getByRole('button', { name: 'Open diagnostic bundle' }));

    expect(screen.getByText('Redacted support snapshot')).toBeInTheDocument();
    const bundle = screen.getByLabelText('Redacted diagnostic bundle');
    expect(bundle.value).toContain('setupHealth:');
    expect(bundle.value).toContain('readiness: Ready');
    expect(bundle.value).not.toContain('fixture-provider');
    expect(bundle.value).not.toContain('/fixture/downloads');
    expect(bundle.value).not.toContain('/fixture/music');
    expect(bundle.value).not.toContain('fixture_user');
    expect(bundle.value).not.toContain('apiKey');
    expect(bundle.value).not.toContain('sessionToken');
    expect(bundle.value).not.toContain('secret-key');
    expect(bundle.value).not.toContain('secret-api-key');
    expect(bundle.value).not.toContain('secret-token');
  });

  it('keeps keyboard focus in the dialog and returns it to the opener', () => {
    render(<DiagnosticBundleModal />);
    const opener = screen.getByRole('button', { name: 'Open diagnostic bundle' });
    fireEvent.click(opener);
    expect(screen.getByRole('dialog', { name: 'Diagnostic Bundle' })).toHaveAttribute('aria-modal', 'true');
    const preview = screen.getByRole('textbox');
    const close = screen.getByRole('button', { name: 'Close diagnostic bundle' });
    expect(preview).toHaveFocus();
    fireEvent.keyDown(preview, { key: 'Tab', shiftKey: true });
    expect(close).toHaveFocus();
    fireEvent.keyDown(close, { key: 'Tab' });
    expect(preview).toHaveFocus();
    fireEvent.click(close);
    expect(opener).toHaveFocus();
  });

  it('selects the report for manual copying when clipboard access is denied', async () => {
    navigator.clipboard.writeText.mockRejectedValueOnce(new Error('denied'));
    render(<DiagnosticBundleModal state={{ server: { snapshotStale: true } }} />);
    fireEvent.click(screen.getByRole('button', { name: 'Open diagnostic bundle' }));
    const text = screen.getByLabelText('Redacted diagnostic bundle');
    fireEvent.click(screen.getByRole('button', { name: 'Copy diagnostic bundle' }));
    await waitFor(() => expect(text).toHaveFocus());
    expect(text.selectionStart).toBe(0);
    expect(text.selectionEnd).toBe(text.value.length);
    expect(text.value).toContain('phase: stale');
  });

  it('copies the redacted diagnostic bundle', async () => {
    render(
      <DiagnosticBundleModal
        state={{
          connected: true,
        }}
      />,
    );

    fireEvent.click(screen.getByRole('button', { name: 'Open diagnostic bundle' }));
    fireEvent.click(screen.getByRole('button', { name: 'Copy diagnostic bundle' }));

    await waitFor(() => {
      expect(navigator.clipboard.writeText).toHaveBeenCalledWith(
        expect.stringContaining('connected: true'),
      );
    });
  });
});
