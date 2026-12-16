const text = (v) =>
  typeof v === 'string' ? v.trim().normalize('NFC').toLowerCase() : '';
const position = (t) => t.disc + '/' + t.position;
const known = (t) =>
  Number.isInteger(t.disc) &&
  t.disc > 0 &&
  Number.isInteger(t.position) &&
  t.position > 0;
export function compareTracks(reference, actual) {
  const [r, a] = [reference, actual].map((raw) => {
    if (raw.length > 500000) throw Error();
    const value = JSON.parse(raw);
    if (
      value?.schema !== 'ng-tracks-v1' ||
      !Array.isArray(value.tracks) ||
      value.tracks.length > 500 ||
      !value.tracks.length ||
      value.tracks.some(
        (t) => !t || typeof t.title !== 'string' || t.title.length > 512,
      )
    )
      throw Error();
    return value;
  });
  if (
    !text(r.releaseId) ||
    !text(r.artist) ||
    r.tracks.some((t) => !known(t) || !text(t.title)) ||
    new Set(r.tracks.map(position)).size !== r.tracks.length
  )
    throw Error();
  const wrongRelease =
    a.tracks.some(
      (t) => text(t.releaseId) && text(t.releaseId) !== text(r.releaseId),
    ) ||
    (text(a.releaseId) && text(a.releaseId) !== text(r.releaseId));
  const unplaced = a.tracks.some((t) => !known(t));
  return r.tracks.map((t) => {
    const hits = a.tracks.filter((other) => position(t) === position(other));
    const h = hits[0];
    let state = 'matches tags';
    if (wrongRelease) state = 'different release';
    else if (hits.length > 1 || (!h && unplaced)) state = 'ambiguous tags';
    else if (!h) state = 'missing';
    else if (
      text(t.recordingId) &&
      text(h.recordingId) &&
      text(t.recordingId) !== text(h.recordingId)
    )
      state = 'different recording';
    else if (!text(h.title)) state = 'ambiguous tags';
    else if (text(t.title) !== text(h.title)) state = 'different title';
    else if (
      t.durationMs > 0 &&
      h.durationMs > 0 &&
      Math.abs(t.durationMs - h.durationMs) > 3000
    )
      state = 'different length';
    else if (
      !text(a.releaseId) ||
      !text(h.recordingId) ||
      !text(t.recordingId) ||
      !(t.durationMs > 0 && h.durationMs > 0)
    )
      state = 'unverified';
    return {
      slot: position(t),
      title: t.title,
      state,
      query: [
        'missing',
        'different length',
        'different title',
        'different recording',
      ].includes(state)
        ? [r.artist, r.album, t.title]
            .filter((v) => text(v))
            .join(' ')
            .slice(0, 240)
        : null,
    };
  });
}
