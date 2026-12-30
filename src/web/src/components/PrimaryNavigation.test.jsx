// <copyright file="PrimaryNavigation.test.jsx" company="slskdN Team">
// Copyright (c) slskdN Team. All rights reserved.
// </copyright>

import ExperienceSettings from './System/ExperienceSettings';
import { EXPERIENCE_PREFERENCES_STORAGE_KEY, setExperiencePreferencesSnapshot } from '../lib/experiencePreferences';
import PrimaryNavigation from './PrimaryNavigation';
import React from 'react';
import { fireEvent, render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';

describe('PrimaryNavigation', () => {
  it('links the Overview entry to the default dashboard route', () => {
    render(
      <MemoryRouter>
        <PrimaryNavigation
          isAgent={false}
          navActivity={{ chat: false, rooms: false }}
          version={{ isCanary: false }}
        />
      </MemoryRouter>,
    );

    expect(screen.getByTestId('nav-dashboard')).toHaveTextContent('Overview');
    expect(screen.getByTestId('nav-dashboard').closest('a')).toHaveAttribute(
      'href',
      '/dashboard',
    );
    expect(screen.getByTestId('nav-dashboard').closest('a')).toHaveAttribute(
      'aria-label',
      'Overview',
    );
    expect(screen.getByTestId('nav-uploads').closest('a')).toHaveAttribute(
      'aria-label',
      'Uploads',
    );
    expect(screen.getByTestId('nav-group-discover')).toHaveAttribute(
      'aria-label',
      'Discover',
    );
  });

  afterEach(() => {
    localStorage.removeItem(EXPERIENCE_PREFERENCES_STORAGE_KEY);
    setExperiencePreferencesSnapshot({});
  });

  it('switches between compact and full navigation without changing routes or unrelated preferences', async () => {
    localStorage.setItem(EXPERIENCE_PREFERENCES_STORAGE_KEY, JSON.stringify({ playerVisible: false }));
    render(
      <MemoryRouter initialEntries={['/lidarr']}>
        <PrimaryNavigation isAgent={false} navActivity={{ chat: true }} version={{ isCanary: false }} />
        <ExperienceSettings />
      </MemoryRouter>,
    );
    const save = screen.getByRole('button', { name: 'Save Local Preferences' });
    const toggle = screen.getByLabelText('Compact View');
    fireEvent.click(toggle);
    expect(screen.getByTestId('nav-group-discover')).toBeInTheDocument();
    fireEvent.click(save);
    expect(screen.queryByTestId('nav-group-discover')).not.toBeInTheDocument();
    expect(screen.getByTestId('nav-chat-alert')).toBeInTheDocument();
    expect(screen.getByTestId('nav-browse').closest('a')).toHaveAttribute('href', '/browse');
    expect(screen.getByTestId('nav-settings').closest('a')).toHaveAttribute('href', '/system/experience');
    expect(JSON.parse(localStorage.getItem(EXPERIENCE_PREFERENCES_STORAGE_KEY))).toMatchObject({
      compactNavigation: true, playerVisible: false,
    });
    const transfers = screen.getByTestId('nav-group-transfers');
    fireEvent.keyDown(transfers, { key: 'Enter' });
    const first = (await screen.findByTestId('nav-downloads')).closest('a');
    expect(first).toHaveFocus();
    expect(screen.getByTestId('nav-uploads').closest('a')).toHaveAttribute('href', '/uploads');
    fireEvent.keyDown(first, { key: 'Escape' });
    expect(transfers).toHaveFocus();
    expect(transfers).toHaveAttribute('aria-expanded', 'false');
    fireEvent.click(toggle);
    fireEvent.click(save);
    fireEvent.click(screen.getByTestId('nav-group-discover'));
    expect((await screen.findByTestId('nav-lidarr')).closest('a')).toHaveAttribute('aria-current', 'page');
  });
});
