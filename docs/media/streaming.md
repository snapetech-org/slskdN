# Streaming

<!-- manual-nav -->
[Manual](../README.md) · [Playback and collections](README.md) · [A–Z](../index.md)

[How Streaming Works](#how-streaming-works) · [Web Player](#web-player) · [Enabling Streaming](#enabling-streaming) · [Browser Experience Preferences](#browser-experience-preferences) · [Streaming Limitations](#streaming-limitations)
<!-- /manual-nav -->

**Experimental.** Check the [feature inventory](../../FEATURE_INVENTORY.md) and your running version before relying on this workflow.

Stream shared, downloaded, and collection-backed audio through slskdN's integrated HTTP range endpoint.

## How Streaming Works

1. **Resolve Content**: slskdN resolves a `ContentId` from indexed content, a share grant, or configured local share/download roots.
2. **Serve Ranges**: The browser requests `GET /api/v0/streams/{contentId}` with standard HTTP range headers for playback and seeking.
3. **Enforce Boundaries**: Normal authentication, share tokens, stream caps, and path restrictions still apply.
4. **Play Locally**: The Web UI player owns browser audio output, so local mute and PWA controls stay device-local.

## Web Player

The persistent player sits above the footer and can collapse into a small drawer bar. It supports:

- Collection playback and a two-pane collection picker modal.
- Shared/downloaded local audio playback and a searchable file browser modal.
- Play/pause, stop, previous/next, rewind, fast-forward, browser-local mute, and Media Session controls.
- Optional MilkDrop visualizer, lightweight analyzer, equalizer, synced lyrics, crossfade, karaoke-style center-channel reduction, and ListenBrainz now-playing/scrobble submission.

See [Listening Party and Player](../listening-party.md) for the full protocol and UI behavior.

## Enabling Streaming

**Configuration:**
```yaml
feature:
  Streaming: true
  StreamingRelayFallback: true  # Use relay if direct unavailable
```

## Browser Experience Preferences

Open **System → Experience** to configure browser-local presentation choices.
These settings are saved in the current browser and do not change server
configuration or start new searches or downloads. Hiding the player stops
current playback and clears its local queue.

- **Show browser player** keeps or hides the persistent music player. Turning
  it off stops current local playback, clears the browser player queue, hides
  Search's Stream action, and prevents other Web UI play controls from starting
  playback. A small **Show player** control remains at the same bottom edge so
  the player can be restored without returning to System settings.
- **Show album candidates** keeps or hides the album-candidate review panel on
  song search pages. The panel only groups results already received; hiding it
  does not change the search request or contact additional peers.

Both preferences are enabled by default and take effect immediately after
clicking **Save Local Preferences**.

## Streaming Limitations

- **Configured Roots Only**: Local fallback resolution is limited to configured non-excluded shares and the configured downloads directory.
- **No New Rights**: Pod/listening-party metadata does not grant access to bytes.
- **Network Conditions**: Remote playback quality depends on the serving node and stream limits.
