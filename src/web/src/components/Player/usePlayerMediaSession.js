import { useEffect } from 'react';

export default function usePlayerMediaSession({
  clear,
  current,
  duration,
  next,
  pausePlayback,
  playbackRate,
  playing,
  position,
  previousTrack,
  seekBy,
  seekTo,
  tryPlay,
}) {
  // The browser session outlives the player, including after logout.
  useEffect(() => {
    const session = navigator.mediaSession;
    if (!session) return undefined;
    return () => {
      session.metadata = null;
      session.playbackState = 'none';
      session.setPositionState?.();
    };
  }, []);

  useEffect(() => {
    if (!navigator.mediaSession || !window.MediaMetadata) {
      return undefined;
    }
    if (!current) {
      navigator.mediaSession.metadata = null;
      return undefined;
    }

    navigator.mediaSession.metadata = new window.MediaMetadata({
      album: current.album || '',
      artist: current.artist || '',
      artwork: current.artworkUrl ? [{ src: current.artworkUrl }] : [],
      title: current.title || current.fileName || current.contentId,
    });

    const handlers = {
      nexttrack: next,
      pause: pausePlayback,
      play: tryPlay,
      previoustrack: previousTrack,
      seekbackward: (details) => seekBy(-(details?.seekOffset || 15)),
      seekforward: (details) => seekBy(details?.seekOffset || 30),
      seekto: (details) => seekTo(details?.seekTime),
      stop: clear,
    };

    Object.entries(handlers).forEach(([action, handler]) => {
      try {
        navigator.mediaSession.setActionHandler(action, handler);
      } catch {
        // Some browsers expose a partial Media Session implementation.
      }
    });

    return () => {
      Object.keys(handlers).forEach((action) => {
        try {
          navigator.mediaSession.setActionHandler(action, null);
        } catch {
          // Some browsers expose a partial Media Session implementation.
        }
      });
    };
  }, [clear, current, next, pausePlayback, previousTrack, seekBy, seekTo, tryPlay]);

  useEffect(() => {
    if (!navigator.mediaSession) return;
    navigator.mediaSession.playbackState = current ? (playing ? 'playing' : 'paused') : 'none';
    if (current && Number.isFinite(duration) && duration > 0 && navigator.mediaSession.setPositionState) {
      navigator.mediaSession.setPositionState({
        duration,
        playbackRate,
        position: Number.isFinite(position) ? Math.max(0, Math.min(position, duration)) : 0,
      });
    } else if (navigator.mediaSession.setPositionState) {
      navigator.mediaSession.setPositionState();
    }
  }, [current, duration, playbackRate, playing, position]);
}
