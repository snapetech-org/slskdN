import React, { useState } from 'react';
import { compareTracks } from '../../lib/compareTracks';
import TooltipButton from '../Shared/TooltipButton';
import LocalizedText from '../Shared/LocalizedText';
import { useInterfaceLanguage } from '../../lib/interfaceLocale';
const command = 'python3 scripts/album_tracks.py /path/to/album';
const help =
  'Paste the reference from SeerrNG or a tagged release. Run {command} with FFprobe and paste the result. Comparison stays in this tab.';
export default function TrackRepair({ disabled, onSearch }) {
  const [reference, setReference] = useState('');
  const [actual, setActual] = useState('');
  const [rows, show] = useState(null);
  const { directionFor, languageFor, t } = useInterfaceLanguage();
  const [beforeCommand, afterCommand] = t(help).split('{command}');
  return (
    <details>
      <summary><LocalizedText source="Check one album" /></summary>
      <p dir={directionFor(help)} lang={languageFor(help)}>
        {beforeCommand}
        <code dir="ltr">{command}</code>
        {afterCommand}
      </p>
      <label>
        <LocalizedText source="Reference" />
        <textarea
          maxLength={500000}
          value={reference}
          onChange={(e) => {
            setReference(e.target.value);
            show(null);
          }}
        />
      </label>
      <label>
        <LocalizedText source="Local tracks" />
        <textarea
          maxLength={500000}
          value={actual}
          onChange={(e) => {
            setActual(e.target.value);
            show(null);
          }}
        />
      </label>
      <TooltipButton
        type="button"
        onClick={() => {
          try {
            show(compareTracks(reference, actual));
          } catch {
            show(false);
          }
        }}
      >
        <LocalizedText source="Compare tracks" />
      </TooltipButton>
      {rows === false && (
        <p role="alert">
          <LocalizedText source="Check the release ID, disc, track numbers and titles in both lists." />
        </p>
      )}
      {rows && (
        <ol>
          {rows.map((row) => (
            <li key={row.slot}>
              {row.slot} · {row.title} · {t(row.state)}{' '}
              {row.query && (
                <TooltipButton
                  type="button"
                  disabled={disabled || !onSearch}
                  onClick={() => onSearch(row.query)}
                >
                  <LocalizedText source="Search for {query}" values={{ query: row.query }} />
                </TooltipButton>
              )}
            </li>
          ))}
        </ol>
      )}
    </details>
  );
}
