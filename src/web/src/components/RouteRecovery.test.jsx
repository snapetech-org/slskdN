import React, { lazy, Suspense } from 'react';
import { fireEvent, render, screen } from '@testing-library/react';
import { Link, MemoryRouter, Route, Routes } from 'react-router-dom';
import RouteRecovery from './RouteRecovery';

describe('RouteRecovery', () => {
  it('keeps navigation and browser data usable when a stale chunk fails under a prefix', async () => {
    const BrokenPage = lazy(() => Promise.reject(new Error('stale chunk /private/file.js?value=hidden')));
    const error = vi.spyOn(console, 'error').mockImplementation(() => {});
    sessionStorage.setItem('recovery-test', 'saved');
    try {
      render(
        <MemoryRouter basename="/music" initialEntries={['/music/broken']}>
          <Link to="/healthy">Other page</Link>
          <Suspense fallback="Loading">
            <RouteRecovery>
              <Routes>
                <Route element={<BrokenPage />} path="/broken" />
                <Route element={<div>Working</div>} path="/healthy" />
              </Routes>
            </RouteRecovery>
          </Suspense>
        </MemoryRouter>,
      );
      expect(await screen.findByRole('alert')).toHaveTextContent('This page could not load.');
      expect(screen.queryByText(/private|hidden/)).not.toBeInTheDocument();
      expect(screen.getByRole('button', { name: 'Refresh' })).toBeEnabled();
      fireEvent.click(screen.getByRole('link', { name: 'Other page' }));
      expect(await screen.findByText('Working')).toBeVisible();
      expect(sessionStorage.getItem('recovery-test')).toBe('saved');
    } finally {
      error.mockRestore();
      sessionStorage.removeItem('recovery-test');
    }
  });
});
