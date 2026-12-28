import React, { useEffect, useRef, useState } from 'react';
import { makeMix, openMix, listened } from './mixFormat';
import LocalizedText from '../Shared/LocalizedText';
import { useInterfaceLanguage } from '../../lib/interfaceLocale';
function makeSlots() {
  return Array.from({ length: 5 }, () => ({ name: '', note: '', file: null }));
}
export default function BlindMix() {
  const [slots, set] = useState(makeSlots);
  const [mix, load] = useState(null);
  const [notice, say] = useState('');
  const [working, wait] = useState(false);
  const { t } = useInterfaceLanguage();
  function change(i, patch) {
    set((old) =>
      old.map((entry, j) => (i === j ? { ...entry, ...patch } : entry)),
    );
    say('');
  }
  function pack() {
    try {
      const file = makeMix(slots);
      const a = document.createElement('a');
      a.href = URL.createObjectURL(file);
      a.download = 'blind-mixtape.ngmix';
      a.click();
      setTimeout(() => URL.revokeObjectURL(a.href), 60000);
      say('Send the downloaded .ngmix file to your listener.');
    } catch (e) {
      say(e instanceof Error ? e.message : 'Check the five files.');
    }
  }
  async function open(e) {
    const file = e.target.files?.[0];
    e.target.value = '';
    if (!file) return;
    wait(true);
    load(null);
    say('');
    try {
      load(await openMix(file));
    } catch {
      say('This mixtape is incomplete or unsupported.');
    } finally {
      wait(false);
    }
  }
  return (
    <details
      onToggle={(e) => {
        if (!e.currentTarget.open)
          e.currentTarget.querySelector('audio')?.pause();
      }}
    >
      <summary><LocalizedText source="Blind mixtape · five songs for a friend" /></summary>
      <p>
        <LocalizedText source="Pick a mix from a friend. Each dedication opens after you listen through the song. Playback stays on this device." />
      </p>
      <label>
        <LocalizedText source="Open a mixtape" />{' '}
        <input type="file" accept=".ngmix" disabled={working} onChange={open} />
      </label>
      {mix && <Player tracks={mix} />}
      <p role="status">{notice && t(notice)}</p>
      <details>
        <summary><LocalizedText source="Make a five-song mix" /></summary>
        <p>
          <LocalizedText source="The download includes the original audio, embedded tags, titles and notes. Review them before sharing. The reveal is a surprise in the player, not encryption." />
        </p>
        {slots.map((slot, i) => (
          <fieldset key={i}>
            <legend><LocalizedText source="Song {number}" values={{ number: i + 1 }} /></legend>
            <label>
              <LocalizedText source="Audio" />{' '}
              <input
                type="file"
                accept=".mp3,.flac,.ogg,.opus,.wav,.m4a,.aac"
                onChange={(e) => {
                  const file = e.target.files?.[0];
                  if (file)
                    change(i, {
                      file,
                      name: file.name.replace(/\.[^.]+$/, '').slice(0, 200),
                    });
                }}
              />
            </label>
            <label>
              <LocalizedText source="Title to reveal" />{' '}
              <input
                maxLength={200}
                value={slot.name}
                onChange={(e) => change(i, { name: e.target.value })}
              />
            </label>
            <label>
              <LocalizedText source="Why I chose it" />{' '}
              <textarea
                maxLength={500}
                value={slot.note}
                onChange={(e) => change(i, { note: e.target.value })}
              />
            </label>
          </fieldset>
        ))}
        <button
          type="button"
          disabled={slots.some((s) => !s.file || !s.name.trim())}
          onClick={pack}
        >
          <LocalizedText source="Download mixtape" />
        </button>
      </details>
    </details>
  );
}
function Player({ tracks }) {
  const [index, select] = useState(0);
  const [heard, mark] = useState(0);
  const [note, say] = useState('');
  const ref = useRef(null);
  const { t } = useInterfaceLanguage();
  const track = tracks[index];
  useEffect(() => {
    const el = ref.current;
    const url = URL.createObjectURL(track.file);
    el.src = url;
    say('');
    return () => {
      el.pause();
      el.removeAttribute('src');
      URL.revokeObjectURL(url);
    };
  }, [track]);
  return (
    <section>
      <h3><LocalizedText source="Song {number} of 5" values={{ number: index + 1 }} /></h3>
      <audio
        key={index}
        ref={ref}
        controls
        preload="metadata"
        aria-label={t('Mixtape song {number}', { number: index + 1 })}
        onError={() =>
          say(
            'Your browser cannot play this audio format. Try another browser.',
          )
        }
        onEnded={(e) => {
          const a = e.currentTarget;
          if (listened(a.played, a.duration)) {
            mark(Math.max(heard, index + 1));
            say('');
          } else
            say(
              'Play at least 90% of this song and reach the end to unlock its dedication.',
            );
        }}
      />
      <p role="status">{note && t(note)}</p>
      <div aria-live="polite">
        {tracks.slice(0, heard).map((track, i) => (
          <p key={i}>
            <button type="button" onClick={() => select(i)}>
              <LocalizedText source="Play {number} · {title}" values={{ number: i + 1, title: track.name }} />
            </button>{' '}
            {track.note}
          </p>
        ))}
      </div>
      {index < heard && index < 4 && (
        <button type="button" onClick={() => select(index + 1)}>
          <LocalizedText source="Next song" />
        </button>
      )}
      {heard === 5 && <p><LocalizedText source="All five dedications revealed." /></p>}
    </section>
  );
}
