import '@testing-library/jest-dom';
import LoginForm, { getHttpsHintUrl } from './LoginForm';
import { expireToken, sessionEnded } from '../lib/token';
import React from 'react';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { vi } from 'vitest';

vi.mock('./Shared/Footer', () => ({ default: () => <div>Footer</div> }));

describe('LoginForm', () => {
  afterEach(() => {
    vi.clearAllMocks();
  });

  it('submits once from the form or button and guards incomplete and pending logins', () => {
    const attempt = vi.fn();
    const view = render(<LoginForm loading={false} onLoginAttempt={attempt} />);
    const submit = screen.getByTestId('login-submit');
    expect(submit).toHaveAttribute('type', 'submit');
    const form = submit.closest('form');
    fireEvent.submit(form);
    expect(attempt).not.toHaveBeenCalled();
    fireEvent.change(screen.getByLabelText('Username'), { target: { value: 'fixture' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'example' } });
    fireEvent.submit(form);
    expect(attempt).toHaveBeenCalledWith('fixture', 'example', true);
    expect(attempt).toHaveBeenCalledTimes(1);
    fireEvent.click(screen.getByTestId('login-submit'));
    expect(attempt).toHaveBeenCalledTimes(2);
    view.rerender(<LoginForm loading onLoginAttempt={attempt} />);
    fireEvent.submit(form);
    expect(attempt).toHaveBeenCalledTimes(2);
  });

  it('explains a rejected session only on the first login screen', () => {
    expireToken();
    const first = render(<LoginForm loading={false} onLoginAttempt={vi.fn()} />);
    expect(screen.getByRole('status')).toHaveTextContent('Your session ended. Sign in again.');
    expect(sessionEnded()).toBe(false);
    first.unmount();
    render(<LoginForm loading={false} onLoginAttempt={vi.fn()} />);
    expect(screen.queryByRole('status')).not.toBeInTheDocument();
  });

  it('builds an HTTPS hint when the page is loaded over HTTP', () => {
    expect(getHttpsHintUrl(new URL('http://slskdn.local:5030/'))).toBe(
      'https://slskdn.local:5031',
    );
  });

  it('returns no HTTPS hint when the page is already loaded over HTTPS', () => {
    expect(getHttpsHintUrl(new URL('https://slskdn.local:5031/'))).toBeNull();
  });

  it('renders the HTTPS hint in the login form when served over HTTP', () => {
    window.history.pushState({}, '', '/');

    render(
      <LoginForm
        loading={false}
        onLoginAttempt={vi.fn()}
      />,
    );

    const link = screen.getByRole('link', { name: 'https://localhost:5031' });
    expect(link).toHaveAttribute('href', 'https://localhost:5031');
    expect(screen.getByText('HTTPS Option')).toBeInTheDocument();
  });

  it('links first-time users to password setup and recovery guidance', () => {
    render(<LoginForm loading={false} onLoginAttempt={vi.fn()} />);

    const link = screen.getByRole('link', { name: 'First login and password recovery' });
    expect(link).toHaveAttribute(
      'href',
      'https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#first-run',
    );
    expect(link).toHaveAttribute('target', '_blank');
    expect(link).toHaveAttribute('rel', 'noopener noreferrer');
  });

  it('explains why sign-in is unavailable before credentials are entered', async () => {
    const onLoginAttempt = vi.fn();
    render(<LoginForm loading={false} onLoginAttempt={onLoginAttempt} />);

    const submit = screen.getByRole('button', { name: 'Login' });
    expect(submit).toBeDisabled();
    fireEvent.mouseEnter(submit.parentElement);

    await waitFor(() => {
      expect(screen.getByText(
        'Sign in with these credentials to open your authenticated dashboard.',
      )).toBeInTheDocument();
    });
    expect(onLoginAttempt).not.toHaveBeenCalled();
  });
});
