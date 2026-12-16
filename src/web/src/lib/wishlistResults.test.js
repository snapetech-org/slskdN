import { visibleWishlistResponses } from './wishlistResults';

it('counts each matching file once and excludes ignored, locked, and filtered-only responses', () => {
  const files = [
    { filename: 'A\\song.mp3', bitRate: 320 },
    { filename: 'A\\low.mp3', bitRate: 128 },
    { filename: 'B/song.aac', bitRate: 256 },
    { filename: 'B/demo.aac', bitRate: 256 },
  ];
  const responses = [
    { username: 'alice', files, lockedFiles: files },
    { username: 'bob', files: [files[1]] },
    { username: 'eve', files: [], lockedFiles: files },
  ];
  const visible = visibleWishlistResponses(responses, 'mp3 minbr:320 OR aac minbr:256 OR song -demo', [
    { username: 'ALICE', directory: 'a' },
  ]);
  expect(visible).toEqual([{
    username: 'alice', files: [files[2]], fileCount: 1, lockedFiles: [], lockedFileCount: 0,
  }]);
  expect(responses[0].files).toHaveLength(4);
});
