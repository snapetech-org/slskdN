import React from 'react';
import { cleanup, fireEvent, render, screen } from '@testing-library/react';
import { afterEach, expect, it, vi } from 'vitest';
import BlindMix from './BlindMix';
import TrackRepair from './TrackRepair';
import { makeMix } from './mixFormat';

afterEach(() => {
  cleanup();
  vi.restoreAllMocks();
});

it('only searches for a missing track on request and clears stale results on edit', () => {
  const onSearch = vi.fn();
  render(<TrackRepair onSearch={onSearch} />);
  fireEvent.click(screen.getByText('Check one album'));
  const reference = {
    schema: 'ng-tracks-v1',
    releaseId: 'release',
    artist: 'Artist',
    album: 'Album',
    tracks: [
      { title: 'First', position: 1, disc: 1 },
      { title: 'Second', position: 2, disc: 1 },
    ],
  };
  const edit = (field, value) =>
    fireEvent.change(screen.getByLabelText(field), {
      target: { value: JSON.stringify(value) },
    });
  edit('Reference', reference);
  edit('Local tracks', { ...reference, tracks: reference.tracks.slice(0, 1) });
  fireEvent.click(screen.getByText('Compare tracks'));
  expect(onSearch).not.toHaveBeenCalled();
  expect(screen.queryByText('Search for Artist Album First')).toBeNull();
  fireEvent.click(screen.getByText('Search for Artist Album Second'));
  expect(onSearch).toHaveBeenCalledExactlyOnceWith('Artist Album Second');
  edit('Local tracks', reference);
  expect(screen.queryByText('Search for Artist Album Second')).toBeNull();
});

it('requires listen-through, advances one song and releases audio on a bad replacement', async () => {
  vi.spyOn(HTMLMediaElement.prototype, 'pause').mockImplementation(() => {});
  const create = vi.spyOn(URL, 'createObjectURL').mockReturnValue('blob:fixture');
  const revoke = vi.spyOn(URL, 'revokeObjectURL').mockImplementation(() => {});
  const mix = makeMix(
    Array.from({ length: 5 }, (_, i) => ({
      file: new File(['fixture'], 'audio.wav'),
      name: 'Title ' + i,
      note: 'Note ' + i,
    })),
  );
  render(<BlindMix />);
  fireEvent.click(screen.getByText(/Blind mixtape/));
  const open = (file) => fireEvent.change(screen.getByLabelText('Open a mixtape'), {
    target: { files: [file] },
  });
  open(mix);
  const player = await screen.findByLabelText('Mixtape song 1');
  const played = { length: 1, start: () => 95, end: () => 100 };
  Object.defineProperties(player, {
    duration: { value: 100 },
    played: { value: played },
  });
  fireEvent.ended(player);
  expect(screen.queryByText('Note 0')).toBeNull();
  expect(screen.queryByText('Next song')).toBeNull();
  played.start = () => 10;
  fireEvent.ended(player);
  expect(screen.getByText('Note 0')).toBeVisible();
  fireEvent.click(screen.getByText('Next song'));
  expect(screen.getByLabelText('Mixtape song 2')).toBeVisible();
  expect(screen.queryByText('Note 1')).toBeNull();
  open(mix.slice(0, -1));
  await screen.findByText('This mixtape is incomplete or unsupported.');
  expect(screen.queryByText('Note 0')).toBeNull();
  expect(create).toHaveBeenCalledTimes(2);
  expect(revoke).toHaveBeenCalledTimes(2);
});
