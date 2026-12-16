import { compareTracks } from './compareTracks';
test('disc-aware repair respects wrong releases, unplaced and duplicate tags and duration tolerance', () => {
  const t = {
    disc: 1,
    position: 2,
    title: 'One',
    recordingId: 'rec',
    durationMs: 60000,
  };
  const album = (tracks, releaseId = 'r') =>
    JSON.stringify({
      schema: 'ng-tracks-v1',
      artist: 'Band',
      album: 'Record',
      releaseId,
      tracks,
    });
  const r = album([t, { ...t, disc: 2, title: 'Two' }]);
  expect(compareTracks(r, album([t])).map((i) => i.query)).toEqual([
    null,
    'Band Record Two',
  ]);
  expect(compareTracks(r, album([t], 'other')).every((i) => !i.query)).toBe(
    true,
  );
  expect(compareTracks(r, album([t, t]))[0].state).toBe('ambiguous tags');
  expect(compareTracks(r, album([{ ...t, position: 0 }]))[0].query).toBeNull();
  expect(compareTracks(r, album([{ ...t, durationMs: 66000 }]))[0].state).toBe(
    'different length',
  );
});
