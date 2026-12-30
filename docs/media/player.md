# Integrated Web player

<!-- manual-nav -->
[Manual](../README.md) · [Playback and collections](README.md) · [A–Z](../index.md)

[Starting Playback](#starting-playback) · [Player Controls](#player-controls) · [Audio Tools](#audio-tools) · [Lyrics and Scrobbling](#lyrics-and-scrobbling) · [Privacy and Network Impact](#privacy-and-network-impact) · [Review States](#review-states) · [Network Impact](#network-impact)
<!-- /manual-nav -->

**Experimental.** Check the [feature inventory](../../FEATURE_INVENTORY.md) and your running version before relying on this workflow.

The Web UI includes a persistent player drawer for local shared/downloaded audio and collection items. Playback uses slskdN's integrated stream endpoint rather than an external media server.

## Starting Playback

1. Open **Collections** and play an item, or use the player empty state to browse collections and shared/downloaded local audio.
2. The player streams the selected `ContentId` through `/api/v0/streams/{contentId}` with HTTP range support.
3. Browser Media Session controls are populated with title, artist, and album when metadata is available.

## Player Controls

- **Transport**: play/pause, stop, previous, next, rewind 15 seconds, fast-forward 30 seconds
- **Drawer**: collapse/expand above the fixed footer
- **Local mute**: mutes only this browser's audio element without clearing now-playing state
- **Crossfade**: optional five-second fade between queue items

## Audio Tools

- **Equalizer**: 10-band Web Audio EQ with Flat, Classical, Dance, Metal, Rock, and Vocal presets. Settings persist in browser localStorage.
- **Spectrum / Oscilloscope**: lightweight canvas analyzer modes for visual feedback without loading MilkDrop.
- **MilkDrop**: Butterchurn plus experimental native WebGL2/WebGPU backend selection with inline, full-window, and fullscreen modes.
- **External visualizer launcher**: optional configured-only host-side launcher for MilkDrop3 or a compatible wrapper script. The browser can launch only the configured executable and cannot supply paths or arguments.
- **MilkDrop3-compatible engine plan**: slskdN is tracking a browser-native WebGL2-first visualizer engine so MilkDrop3-style features can run in-app without a Windows desktop process. See [WebGL MilkDrop3 Port Plan](../design/webgl-milkdrop3-port.md).
- **Document Picture-in-Picture**: opens a tiny always-on-top spectrum window on browsers that support `documentPictureInPicture` (currently Chromium-family browsers).
- **Karaoke**: center-channel reduction using channel split/invert/merge. Results vary by mix and are intentionally a local playback effect only.

## Lyrics and Scrobbling

- **Synced lyrics**: the lyrics pane queries LRCLIB with the current artist/title and scrolls LRC lines from the audio clock.
- **ListenBrainz**: paste a ListenBrainz user token in the player to submit `playing_now` updates and completed listens. The token stays in browser localStorage and is not added to daemon configuration.

## Privacy and Network Impact

- EQ, analyzer, MilkDrop, crossfade, karaoke, local mute, and Picture-in-Picture are browser-local.
- The external visualizer launcher is disabled by default and runs only on the slskdN host when explicitly configured.
- Lyrics contact LRCLIB only when the lyrics pane is opened for a track with artist/title metadata.
- ListenBrainz is opt-in and only submits when a token is present.
- These player features do not browse remote Soulseek peers or add background network scanning.


## Review States

- **Suggested**: visible but not yet accepted.
- **Approved**: ready for later acquisition planning.
- **Snoozed**: hidden until the local due date.
- **Rejected**: kept out of active review.

The queue is browser-local unless a backend workflow explicitly persists or
consumes an approved candidate.

## Network Impact

Reviewing, filtering, approving, snoozing, rejecting, or exporting candidates
does not contact peers, browse users, queue downloads, or mutate files. Network
activity starts only from explicit follow-up actions.
