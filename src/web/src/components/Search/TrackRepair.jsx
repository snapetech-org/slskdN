import React, { useState } from 'react';
import { compareTracks } from '../../lib/compareTracks';
import TooltipButton from '../Shared/TooltipButton';
export default function TrackRepair({ disabled, onSearch }) {
  const [reference, setReference] = useState('');
  const [actual, setActual] = useState('');
  const [rows, show] = useState(null);
  return (
    <details>
      <summary>Check one album</summary>
      <p>
        Paste the reference from SeerrNG or a tagged release. Run{' '}
        <code>python3 scripts/album_tracks.py /path/to/album</code> with FFprobe
        and paste the result. Comparison stays in this tab.
      </p>
      <label>
        Reference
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
        Local tracks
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
        Compare tracks
      </TooltipButton>
      {rows === false && (
        <p role="alert">
          Check the release ID, disc, track numbers and titles in both lists.
        </p>
      )}
      {rows && (
        <ol>
          {rows.map((row) => (
            <li key={row.slot}>
              {row.slot} · {row.title} · {row.state}{' '}
              {row.query && (
                <TooltipButton
                  type="button"
                  disabled={disabled || !onSearch}
                  onClick={() => onSearch(row.query)}
                >
                  Search for {row.query}
                </TooltipButton>
              )}
            </li>
          ))}
        </ol>
      )}
    </details>
  );
}
