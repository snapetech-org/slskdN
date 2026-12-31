// <copyright file="session.test.js" company="slskdN Team">
// Copyright (c) slskdN Team. All rights reserved.
// </copyright>

import * as session from './session';
import api from './api';
import { getToken, setToken } from './token';

vi.mock('./api', async () => {
  const actual = await vi.importActual('./api');
  return {
    ...actual,
    default: {
      get: vi.fn(),
      post: vi.fn(),
    },
  };
});

describe('session', () => {
  beforeEach(() => {
    localStorage.clear();
    sessionStorage.clear();
    Object.defineProperty(document, 'cookie', {
      configurable: true,
      value: 'XSRF-TOKEN=csrf-token',
      writable: true,
    });
  });

  it('adds Authorization when a bearer token is stored', () => {
    setToken(sessionStorage, 'jwt-token');

    expect(session.authHeaders()).toEqual({
      Authorization: 'Bearer jwt-token',
    });
  });

  it('adds CSRF only when requested for direct fetch mutations', () => {
    expect(session.authHeaders()).toEqual({});
    expect(session.authHeaders({ csrf: true })).toEqual({
      'X-CSRF-TOKEN': 'csrf-token',
    });
  });

  afterEach(() => {
    vi.unstubAllGlobals();
    localStorage.clear();
    sessionStorage.clear();
  });

  it('revokes the current JWT and clears local state even when offline', async () => {
    const revoke = vi.fn().mockRejectedValue(new Error('offline'));
    vi.stubGlobal('fetch', revoke);
    setToken(localStorage, 'remembered');
    setToken(sessionStorage, 'current');
    const result = session.logout();
    expect(getToken()).toBeNull();
    await expect(result).resolves.toBe(false);
    expect(revoke).toHaveBeenCalledWith('/api/v0/session', expect.objectContaining({
      headers: expect.objectContaining({ Authorization: 'Bearer current' }),
      method: 'DELETE',
    }));
  });

  it('keeps a newer login when an old session check returns 401', async () => {
    setToken(localStorage, 'old');
    api.get.mockRejectedValueOnce({ response: { status: 401 } });
    const pending = session.check();
    setToken(localStorage, 'new');
    await pending;
    expect(getToken()).toBe('new');
  });

  it('consumes the OIDC callback once and recovers after JWT expiration', async () => {
    vi.resetModules();
    window.history.replaceState({}, '', '/system/info?x=1#oidc_token=callback');
    const callback = await import('./session');
    expect(getToken()).toBe('callback');
    expect(localStorage.getItem('slskd-token')).toBeNull();
    expect(window.location.hash).toBe('');
    expect(window.location.search).toBe('?x=1');
    const { default: client } = await import('./api');
    client.get.mockRejectedValueOnce({ response: { status: 401 } });
    await expect(callback.check()).resolves.toBe(false);
    const { sessionEnded } = await import('./token');
    expect(sessionEnded()).toBe(true);
    expect(getToken()).toBeNull();
    client.post.mockResolvedValueOnce({ data: { token: 'replacement' } });
    await callback.login({ username: 'user', password: 'fixture' });
    expect(getToken()).toBe('replacement');
    expect(sessionEnded()).toBe(false);
    window.history.replaceState({}, '', '/');
  });
});
