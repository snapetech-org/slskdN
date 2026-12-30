# Feature implementation notes

<!-- manual-nav -->
[Manual](../README.md) · [Architecture and design](README.md) · [A–Z](../index.md)

[Soulseek Client](#soulseek-client) · [Now Playing / Scrobble Integration](#now-playing--scrobble-integration) · [Integrated Web Player](#integrated-web-player) · [SongID](#songid) · [Discovery Graph / Constellation](#discovery-graph--constellation) · [Soulseek Type-1 Message Obfuscation](#soulseek-type-1-message-obfuscation) · [Soulseek Native Discovery](#soulseek-native-discovery) · [System Admin Surfaces](#system-admin-surfaces) · [Discography Concierge](#discography-concierge) · [Built-in Lidarr Integration](#built-in-lidarr-integration) · [Cancel Transfers on Blacklist](#cancel-transfers-on-blacklist) · [Per-Group File Type Restrictions](#per-group-file-type-restrictions) · [Prometheus Metrics UI](#prometheus-metrics-ui) · [UserCard Score Badges](#usercard-score-badges) · [Unified Messages](#unified-messages) · [Mesh Overlay Network](#mesh-overlay-network) · [Multi-Source Downloads](#multi-source-downloads)
<!-- /manual-nav -->

These technical notes describe extensions under development. Use the [inventory](../../FEATURE_INVENTORY.md) to determine maturity, [current settings](../config.md) for configuration and the [feature catalogue](../FEATURES.md) for user instructions. Behaviour can differ across builds.

## Soulseek Client
- Full Soulseek protocol support
- Search, browse, download, upload
- Chat rooms and private messages
- Shares management and indexing

## Now Playing / Scrobble Integration
- **Webhook receiver** at `POST /api/v0/nowplaying/webhook` — auto-detects Plex, Jellyfin/Emby, and generic JSON payloads
- **REST API** `GET/PUT/DELETE /api/v0/nowplaying` for programmatic control
- **User description update** — when playing, appends `🎵 Listening to: Artist – Title` to the Soulseek peer description
- Supported sources: Plex Media Server (multipart), Jellyfin/Emby (NotificationType JSON), Tautulli / generic JSON

## Integrated Web Player
- Persistent footer-safe player drawer for Collections and shared/downloaded local audio
- Streams local audio through the integrated `/api/v0/streams/{contentId}` range endpoint
- Transport controls: previous, next, rewind, fast-forward, play/pause, stop, local mute, collapse/expand
- Browser Media Session metadata/actions for PWA/mobile lock-screen controls where supported
- MilkDrop visualizer with inline, full-window, and native fullscreen modes
- 10-band Web Audio equalizer with localStorage-backed presets
- Lightweight spectrum analyzer and oscilloscope canvas
- Synced LRCLIB lyrics pane keyed by current artist/title
- Optional ListenBrainz `playing_now` and scrobble submission with browser-local token storage
- Optional five-second crossfade between queue items
- Document Picture-in-Picture spectrum window on supported Chromium browsers
- Karaoke-style center-channel vocal reduction toggle
- Browser-local listening history, stats, ratings, smart-radio seed handoffs,
  queue manager, similar-track auto-fill, and keyboard shortcuts
- Native MilkDrop3-compatible WebGL2/WebGPU backends are selectable for testing;
  Butterchurn remains available and device/preset parity is still experimental

## SongID
- Native source-identification workflow beside MusicBrainz in Search
- Accepts YouTube URLs, Spotify URLs, direct text queries, and server-side local file paths
- Fuses recognizers and context signals:
  - MusicBrainz / AcoustID / SongRec
  - transcript excerpts, OCR, comments, chapter clues
  - provenance and synthetic-signal heuristics
  - Panako, Audfprint, Demucs-backed evidence where available
- **Forensic + identity context** — lane-level forensic matrix, split identity/synthetic assessments, `topEvidenceFor`/`topEvidenceAgainst`, `knownFamilyScore`, `perturbationStability`, and C2PA provenance hints keep the evidence transparent without blocking catalog matches
- Runs in a durable background queue with fixed concurrent workers and live progress updates
- **Queue and workers** — SongID accepts queued runs, persists queue position/worker slot in SQLite, recovers after restarts, and honors `--songid-max-concurrent-runs` / `SONGID_MAX_CONCURRENT_RUNS` so exactly `X` slots process work at a time
- Produces ranked actions for song search, album preparation, album jobs, and artist discography planning
- **Ranked acquisition & mix planning** — track/album/discography plans rely on identity-first scoring, mix decomposition generates `Split Into Track Plans`, and `Search Top Candidates` fan-outs handle ambiguous segments while ranking by quality
- Keeps synthetic / AI-origin signals informational rather than letting them override strong identity matches

## Discovery Graph / Constellation
- Navigable similarity topology rather than flat related-artist lists
- Typed, weighted, explainable edges with provenance and score components
- Current summon points:
  - SongID run mini-map and modal
  - MusicBrainz lookup
  - Search list rows and search detail headers
  - search result cards
  - persistent in-page atlas panel
  - dedicated Discovery Graph route
- Current actions:
  - recenter
  - queue nearby
  - pin
  - compare
  - save branch
- Current graph seed types:
  - SongID runs
  - tracks
  - albums
  - artists
  - fallback metadata seeds from search and MusicBrainz context
- Semantic zoom stack (mini-map, drawer modal, atlas) lets SongID/MusicBrainz/search seeds share state while provenance/score-component overlays keep closeness explainable and actionable

## Soulseek Type-1 Message Obfuscation
- Runtime-backed type-1 obfuscated peer-message, distributed-message, and file-transfer listener support through the vendored `slskNet.Runtime`
- Default compatibility posture keeps regular peer, distributed, and transfer outbound dials first for legacy clients
- Prefer mode can prioritize compatible obfuscated outbound peer, distributed, and transfer dials while keeping regular direct and indirect fallback
- System → Network reports enablement, configured mode, effective obfuscated port, fallback posture, and runtime activation state
- Scope includes peer-message, distributed-message, and file-transfer streams while regular Soulseek fallback remains available

## Soulseek Native Discovery
- Search-page **Soulseek Discovery** panel for native liked/hated interests, personal/global recommendations, item recommendation branches, similar users, and user-interest lookup
- Native discovery API under `/api/v0/soulseek/*` for authenticated operators and clients
- Recommendation rows can start a normal Soulseek search or create a disabled review-only Wishlist item with auto-download off
- Federated Taste can explicitly include native Soulseek recommendation strings as low-trust discovery seeds
- Taste recommendations from followed sources are available to integrations: `POST /api/v0/taste-recommendations` returns releases several trusted collectors share with the reasons, `POST /api/v0/taste-recommendations/release-radar` follows an artist, and `GET /api/v0/taste-recommendations/capabilities` reports which of these exist. SeerrNG shows them as **Collector Picks** with the reason each appeared
- User cards expose lazy native-interest lookup so large lists do not trigger background request fan-out
- Messages workspace exposes batch private-message sending through the native Soulseek multi-recipient server command
- Discovery calls use separate Soulseek safety limiter buckets from manual search and browse requests
- All native discovery commands are opt-in; normal search, browse, transfer, room, and one-to-one private-message behavior remains unchanged

## System Admin Surfaces
- **Policies**: guided YAML for webhooks/scripts, transfer policy, security and
  access, search/network/DHT/rescue settings, retention, and share scan pressure
- **Experience**: browser-local preferences for Search, Player, and Messages
- **Integrations**: VPN, Lidarr, metadata providers, notifications, source feeds,
  FTP, Servarr readiness, and media-server execution contracts
- **Source Providers**: read-only acquisition provider capabilities and
  acquisition-profile priority chains
- **Automation Center**: visible recipes, impact labels, local enablement, and
  dry-run history
- **Setup Health / Diagnostic Bundles**: readiness scoring and redacted support
  snapshots

## Discography Concierge
- Search-page coverage map for a MusicBrainz artist MBID
- Uses the existing MusicBrainz release graph and cached release targets to build release/track rows
- Marks each track as:
  - available through verified HashDb evidence
  - already seeded in Wishlist
  - ambiguous because catalog identity is incomplete
  - missing
- Missing tracks can be promoted to Wishlist searches manually
- Does not browse Soulseek peers, start immediate searches, auto-download, mirror files, or manage backups

## Built-in Lidarr Integration
- First-class Lidarr workflow without installing a Lidarr plugin
- Uses Lidarr's supported HTTP API for status, Wanted/Missing reads, manual-import decisions, and import commands
- Syncs Lidarr Wanted/Missing albums into slskdN Wishlist searches
- Edition matching: validates each candidate's track count, duration, and edition against the release Lidarr actually monitors before auto-download; `integrations.lidarr.edition_match_mode` controls whether mismatches are excluded (default), down-ranked, or ignored
- Duplicate-download prevention: skips candidates matching a recently completed download elsewhere by normalized title/duration
- Optional auto-download for Lidarr-created Wishlist items through the normal slskdN queue
- Safe post-download import: slskdN only asks Lidarr to import candidates with clean artist, album, release, track, and quality matches
- Leaves rejected or ambiguous candidates for Lidarr's Manual Import screen
- Supports Docker, host, and split-volume deployments through `import_path_from` / `import_path_to` path mapping
- Operator API under `/api/v0/integrations/lidarr/*` for status checks, wanted preview, one-time sync, and manual import

## Cancel Transfers on Blacklist
- Users added to `groups.blacklisted.members` at runtime have all active uploads and downloads immediately cancelled
- Detected automatically via options monitor — no restart required

## Per-Group File Type Restrictions
- `groups.<name>.upload.allowed_file_types` — whitelist of extensions (e.g. `[".mp3", ".flac"]`)
- Applied at enqueue time; rejects disallowed file types with an appropriate Soulseek error response
- Applies to user-defined groups, Default, and Leechers groups
- Empty list (default) = no restriction

## Prometheus Metrics UI
- **System → Metrics** tab in web UI
- Displays KPI stats (Transfers, Search, Process, Network) fetched from `/api/v0/telemetry/metrics/kpi`
- Full `slskd_*` metrics table with name, type, value, and description
- Refresh button with last-updated timestamp

## UserCard Score Badges
- Reputation/stats badges shown next to usernames in:
  - Stable identity surfaces such as panel headers and member rails
  - Room user list sidebar (RoomSession)
  - Search results, Browse view, Transfers (existing)

## Unified Messages
- Direct messages, joined rooms, and pod room channels share a persistent
  multi-panel workspace
- Panel state can collapse/restore without taking over the full page
- Pod direct channels are hidden from the normal list so they do not duplicate
  Soulseek DMs
- Listen Along controls are scoped to pod room/broadcast channels, not direct
  messages

## Mesh Overlay Network
- Public BitTorrent DHT rendezvous is enabled by default and discovers mesh endpoints. [Change discovery in Policies or YAML](../runtime-feature-gating.md#dht-controls).
- The separate mesh DHT stores metadata and service records over mesh connections.
- QUIC/UDP with TLS encryption
- Certificate pinning for security
- Rendezvous and relay capabilities
- **Fault-tolerant operation**: Mesh continues functioning behind firewalls when UDP port cannot be opened, using DHT rendezvous, relay, and hole punching for connectivity

## Multi-Source Downloads
- Chunked downloads from multiple sources
- Rescue mode for failed downloads
- Source fallback and retry logic
- Experimental BitTorrent acquisition is disabled by default. When enabled,
  `PrivateOnly` removes tracker and web-seed URLs and disables BitTorrent DHT
  and PEX; peer connections come only from the configured overlay and invite
  list. See [VirtualSoulfind v2 BitTorrent](../config.md#virtualsoulfind-v2-bittorrent).
- **Chunk Reassignment**: Automatic reassignment of chunks from degraded peers to better-performing peers. When a peer's performance degrades (high error rate, slow throughput), the system automatically identifies all chunks assigned to that peer and re-queues them for reassignment to better peers. Integrated with cost-based and content-aware scheduling for optimal download performance.
