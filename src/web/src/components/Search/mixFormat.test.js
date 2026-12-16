import { makeMix, openMix, listened } from './mixFormat';
test('five-song mixes preserve audio order, Unicode and notes, and reject truncation and skipping', async () => {
  const items = Array.from({ length: 5 }, (_, i) => ({
    file: new File(['song ' + i], 'song.mp3'),
    name: '🌙 ' + i,
    note: 'For you ' + i,
  }));
  const mix = makeMix(items);
  const tracks = await openMix(mix);
  expect(await tracks[2].file.text()).toBe('song 2');
  expect(tracks[0].name).toBe('🌙 0');
  expect(tracks[4].note).toBe('For you 4');
  await expect(openMix(mix.slice(0, -1))).rejects.toThrow();
  expect(() => makeMix(items.slice(0, 4))).toThrow();
  const ranges = { length: 1, start: () => 95, end: () => 100 };
  expect(listened(ranges, 100)).toBe(false);
  expect(listened({ ...ranges, start: () => 0 }, 100)).toBe(true);
});
