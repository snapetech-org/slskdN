const types = {
  mp3: 'audio/mpeg',
  flac: 'audio/flac',
  ogg: 'audio/ogg',
  opus: 'audio/ogg',
  wav: 'audio/wav',
  m4a: 'audio/mp4',
  aac: 'audio/aac',
};
const maximum = 1500 * 1024 * 1024;
const signature = 'NGMIX1\n';
function valid(tracks) {
  return (
    Array.isArray(tracks) &&
    tracks.length === 5 &&
    tracks.every(
      (t) =>
        t &&
        Object.values(types).includes(t.type) &&
        Number.isSafeInteger(t.size) &&
        t.size > 0 &&
        t.size <= maximum &&
        typeof t.name === 'string' &&
        t.name.trim() &&
        t.name.length <= 200 &&
        typeof t.note === 'string' &&
        t.note.length <= 500,
    )
  );
}
export function makeMix(entries) {
  const tracks = entries.map((t) => ({
    name: t.name.trim(),
    note: t.note.trim(),
    size: t.file.size,
    type: types[t.file.name.split('.').pop().toLowerCase()],
  }));
  if (!valid(tracks))
    throw Error('Choose five supported audio files and give each a title.');
  const data = new TextEncoder().encode(JSON.stringify(tracks));
  const header = signature + String(data.length).padStart(6, '0') + '\n';
  const mix = new Blob([header, data, ...entries.map((t) => t.file)], {
    type: 'application/octet-stream',
  });
  if (mix.size > maximum)
    throw Error('Choose five songs under 1500 MiB combined.');
  return mix;
}
export async function openMix(blob) {
  if (blob.size > maximum) throw Error();
  const head = await blob.slice(0, 14).text();
  if (!/^NGMIX1\n\d{6}\n$/.test(head)) throw Error();
  const length = Number(head.slice(7, 13));
  if (length < 10 || length > 32000) throw Error();
  const tracks = JSON.parse(await blob.slice(14, 14 + length).text());
  if (!valid(tracks)) throw Error();
  let offset = 14 + length;
  const result = tracks.map((t) => {
    const file = blob.slice(offset, offset + t.size, t.type);
    offset += t.size;
    return { file, name: t.name, note: t.note };
  });
  if (offset !== blob.size) throw Error();
  return result;
}
export function listened(played, duration) {
  if (!Number.isFinite(duration) || duration <= 0) return false;
  let seconds = 0;
  for (let i = 0; i < played.length; i++)
    seconds += Math.max(0, Math.min(played.end(i), duration) - played.start(i));
  return seconds >= duration * 0.9;
}
