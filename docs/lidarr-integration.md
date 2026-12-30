# Lidarr Integration

<!-- manual-nav -->
[Manual](README.md) · [Automation](automation/README.md) · [A–Z](index.md)

[What It Does](#what-it-does) · [Setup Checklist](#setup-checklist) · [Configuration](#configuration) · [Wishlist Reconciliation](#wishlist-reconciliation) · [Edition Matching](#edition-matching) · [Duplicate-Download Prevention](#duplicate-download-prevention) · [Docker Volume Pattern](#docker-volume-pattern) · [API](#api) · [Import Behavior](#import-behavior) · [Recommended Rollout](#recommended-rollout) · [Manual Operation](#manual-operation)
<!-- /manual-nav -->

Lidarr support is built into slskdN as a first-class music acquisition workflow.
No Lidarr plugin is required. slskdN talks to Lidarr's supported HTTP API, pulls
Wanted/Missing albums and tracks into Wishlist, downloads through the normal
Soulseek queue, and can submit completed files back to Lidarr for safe import.

## What It Does

- Read Lidarr's wanted/missing album list from `/api/v1/wanted/missing`.
- Use each album's Lidarr quality profile to derive an entry-specific audio
  filter when the profile exposes recognizable formats such as MP3 or FLAC.
  Every allowed format/quality is emitted as its own Wishlist branch, so a
  profile can safely produce combinations such as
  `mp3 minbr:320 OR aac minbr:256 OR m4a minbr:256 OR flac`.
- Keep a genuinely empty album as one album-level Wishlist search. For a partial
  album, read `/api/v1/track?albumId=...` and create one Wishlist search per
  missing track instead of searching the complete album again.
- Optionally start those Wishlist searches in the normal slskdN download flow.
- Save completed files into a folder that Lidarr can also read.
- Use Lidarr's existing manual import and command APIs for safe post-download
  import automation.
- Expose operator endpoints under `/api/v0/integrations/lidarr/*` for status,
  wanted sync, wanted preview, and manual import.

This does not make slskdN appear as a native Lidarr download client in the
Lidarr UI. That would require either a Lidarr plugin or a compatibility layer
that impersonates a download client protocol Lidarr already supports. The
plugin-free design keeps the integration portable and avoids depending on
Lidarr internals.

## Setup Checklist

1. In Lidarr, copy the API key from Settings, General, Security.
2. Configure `integrations.lidarr.url` and `integrations.lidarr.api_key` in
   slskdN.
3. Make the slskdN completed-download directory readable by Lidarr. In Docker,
   this normally means mounting the same host path into both containers.
4. Enable `sync_wanted_to_wishlist` if Lidarr wanted albums should become
   slskdN Wishlist searches automatically.
5. Leave `auto_download` off until wanted sync produces the searches you expect.
6. Enable `auto_import_completed` only after Lidarr can see the same completed
   directory path, or after `import_path_from` / `import_path_to` is configured.

## Configuration

```yaml
integrations:
  lidarr:
    enabled: true
    url: "http://127.0.0.1:8686"
    api_key: "<lidarr-api-key>"
    sync_wanted_to_wishlist: true
    sync_interval_seconds: 3600
    max_items_per_sync: 100
    auto_download: false
    wishlist_filter: ""
    wishlist_max_results: 100
    edition_match_mode: "exclude"
    auto_import_completed: true
    import_mode: "move"
    import_replace_existing_files: false
    import_path_from: ""
    import_path_to: ""
```

The Lidarr API key is available in Lidarr under Settings, General, Security.
For Docker installs, use a shared volume layout so both apps see completed
downloads at the same path or configure Lidarr remote path mappings.

The conservative default is `auto_download: false` and
`auto_import_completed: false`. Turn them on separately. Wanted sync is the best
first test because it only creates Wishlist entries. After the synced searches
look right, enable `auto_download`; after Lidarr can see completed files, enable
`auto_import_completed`.

## Wishlist Reconciliation

Each Wishlist item created by the current Lidarr sync stores the Lidarr album
ID, and track-level items also store the Lidarr track ID. The IDs let later syncs
update the same item, disable stale targets, and stop searching for tracks that
Lidarr has acquired.

The `wishlist_filter` setting is the fallback for entries without a usable
quality profile mapping. When Lidarr's profile contains allowed recognizable
audio formats, those formats replace the fallback for that entry. Each allowed
quality remains an independent branch: `MP3-320KBPS` plus `AAC-256` produces
`mp3 minbr:320 OR aac minbr:256 OR m4a minbr:256`, so AAC's `.aac` and `.m4a`
containers have the same floor. 128-kbps MP3 and 192-kbps AAC hits cannot
satisfy the item. `FLAC 24-bit 96kHz`
produces `flac`, not a mistaken `minbr:96`; sample rate and bit depth are not
bitrate. Broad `Lossless` profiles expand to FLAC, ALAC/M4A, WAV, APE, and
AIFF variants. An allowed `Any` or `All` quality leaves the filter
unrestricted, including when `wishlist_filter` contains a fallback value.

For automatic downloads, Wishlist selection evaluates the matching branch and
then uses codec-aware quality ordering. Lossless files rank above lossy files;
within lossy formats, effective bitrate and codec preference are compared, and
unknown bitrate never beats known metadata. A peer directory is also
deduplicated by track name and ranked for coverage up to the remaining download
limit, preventing a high-bitrate duplicate from causing a second copy of the
same track to be queued.

Lidarr-created Wishlist searches also use the bounded low-result Soulseek
retry. The exact artist/album or artist/album/track query is sent first; only
when both peer responses and files remain below 10 does slskdN try up to two
sequential variants that omit the first or second leading artist term. This
helps recover albums such as Linkin Park Meteora when Soulseek suppresses one
artist term, while the existing format/bitrate branch still filters the
returned files. Explicit search syntax is not rewritten, and mesh results are
not subjected to Soulseek's operator filtering.

For a partial album, slskdN creates one track-level Wishlist item per missing
track and limits each one to a single automatic enqueue. A peer
directory may still contain other files in its search response, but the
track-level limit prevents the Wishlist item from enqueueing the complete
directory. Fully missing albums retain the existing album-level behavior so
one good peer can supply the album efficiently.

On the first sync after upgrading, an unmarked album row is claimed only when
its search text and filter match the configured legacy fallback. Other manually
created Wishlist rows are left alone.

The sync remains bounded by `max_items_per_sync`. It does not scan peers or
probe files beyond the Lidarr wanted list and the per-album track metadata
needed to identify missing tracks.

## Edition Matching

Lidarr rejects an auto-import when the downloaded files don't match the
release it actually wants — most commonly a track-count/track-listing
mismatch. This happens when a Soulseek result with a similar artist/album
name turns out to be a different edition, such as a "Sessions", live,
deluxe, or remix release instead of the studio album Lidarr is tracking.

For each Lidarr-synced Wishlist item, slskdN also fetches the album's
currently-monitored release (`GET api/v1/album/{id}`) and stores its track
count, duration, and disambiguation/title alongside the item. Wishlist
selection then checks each candidate peer directory against those facts
before it can be auto-downloaded:

- **Track count** (album-level items): the directory's matched track count
  must be within one of Lidarr's expected count.
- **Duration**: summed (album-level) or single-file (track-level) length
  must be within 5%, or 20 seconds, of what Lidarr expects — whichever
  tolerance is larger.
- **Edition markers**: a candidate directory named with terms like
  "session(s)", "live", "acoustic", "remix", "karaoke", "instrumental",
  "demo", "radio edit", or "bootleg" is flagged unless that same term
  already appears in Lidarr's own release title/disambiguation or in the
  Wishlist search text — so a release Lidarr genuinely wants (e.g. an actual
  live album) is never penalized.

The `integrations.lidarr.edition_match_mode` setting controls what happens
to a flagged candidate:

- `exclude` (default): flagged candidates are never auto-downloaded. If
  every candidate in a search is flagged, slskdN skips that cycle and tries
  again on the next sync rather than guessing.
- `prefer`: an unflagged candidate is chosen over a flagged one, but a
  flagged candidate can still be picked if nothing better is available.
- `off`: restores the previous behavior (coverage/quality ranking only, no
  edition awareness).

This only applies to Lidarr-created Wishlist items — manually created or
CSV-imported searches have no expected release to compare against and are
unaffected. Because it depends on the monitored-release lookup, edition
matching adds one Lidarr API call per album per sync cycle; this is a fixed
per-album cost bounded by the size of Lidarr's wanted/missing list.

## Duplicate-Download Prevention

Independently of edition matching, Wishlist auto-download also checks
recently completed downloads (any peer, any Wishlist item) before enqueuing
a new file. A candidate whose normalized title matches something already
downloaded — and whose duration, when known on both sides, is within a few
seconds — is skipped rather than downloaded again into a different local
folder. This is a backstop for cases like a rejected Lidarr import leaving a
track "missing" so a later sync re-searches and finds it on a different
peer; fixing the underlying import rejection (see Edition Matching above)
is the more direct fix. It only guards automatic Wishlist downloads —
manual downloads started from the Search tab are never silently skipped.

## Docker Volume Pattern

The simplest setup is to mount the same host directory into both containers at
the same path:

```yaml
services:
  slskdn:
    volumes:
      - /srv/media/downloads:/downloads

  lidarr:
    volumes:
      - /srv/media/downloads:/downloads
      - /srv/media/music:/music
```

With that layout, slskdN can complete downloads under `/downloads/music` and
Lidarr can import the same path without rewriting.

If slskdN and Lidarr see the completed directory under different paths, configure
the prefix rewrite in slskdN:

```yaml
integrations:
  lidarr:
    import_path_from: "/downloads/music"
    import_path_to: "/data/soulseek/music"
```

For example, a completed slskdN directory
`/downloads/music/Artist/Album` is sent to Lidarr as
`/data/soulseek/music/Artist/Album`.

For a Docker slskdN instance importing into native Windows Lidarr, the source
must be the path inside the slskdN container and the destination must be the
Windows path visible to Lidarr:

```yaml
directories:
  downloads: "/music/downloaded"

integrations:
  lidarr:
    auto_import_completed: true
    import_path_from: "/music/downloaded"
    import_path_to: 'D:\downloaded'
```

`import_path_from` does not change where slskdN stores files. It only rewrites
the folder sent to Lidarr's manual-import API. If both applications run on
Windows and see the same folder, leave both mapping values empty and configure
`directories.downloads` with the actual Windows path. Restart slskdN after
changing `directories.downloads` or the integration settings.

Use single quotes around Windows paths in YAML. A value such as
`"D:\downloaded"` is invalid YAML because the backslash begins an escape
sequence; `D:/downloaded` parses but Lidarr rejects it because its manual-import
API requires a full Windows path with backslashes.

## API

Use slskdN's API to verify and run the integration manually:

```bash
curl -H "X-API-Key: <slskdn-api-key>" \
  http://127.0.0.1:5030/api/v0/integrations/lidarr/status

curl -H "X-API-Key: <slskdn-api-key>" \
  http://127.0.0.1:5030/api/v0/integrations/lidarr/wanted/missing

curl -X POST -H "X-API-Key: <slskdn-api-key>" \
  http://127.0.0.1:5030/api/v0/integrations/lidarr/wanted/sync

curl -X POST -H "X-API-Key: <slskdn-api-key>" \
  -H "Content-Type: application/json" \
  -d '{"directory":"/downloads/music/Artist/Album"}' \
  http://127.0.0.1:5030/api/v0/integrations/lidarr/manualimport
```

## Import Behavior

When `auto_import_completed` is enabled, slskdN listens for completed download
directories and asks Lidarr for manual-import candidates for that directory.
The Web UI **Run Manual Import** button and the manual-import API endpoint are
separate operator actions: they bypass the automatic-import setting and the
normal recent-directory debounce, but still require the Lidarr integration to
be enabled and only submit clean, unambiguous candidates.
slskdN only submits candidates that Lidarr has already matched cleanly:

- no rejection reasons
- matched artist
- matched album
- matched album release
- at least one matched track
- parsed quality
- not an additional/non-track file

Rejected or ambiguous candidates are retained by default so the user can import
them interactively in Lidarr. Two independent, opt-in policies are available:

- `delete_rejected_downloads: true` deletes only the exact completed files that
  Lidarr rejected. It never recursively deletes the completed directory, which
  may be a shared root under flat download layouts.
- `blacklist_rejected_downloads: true` adds the exact Soulseek peer and remote
  release directory to the originating Wishlist item's ignored results. Future
  automatic searches skip that result without banning the peer. The rule is
  persistent and can be reviewed or removed through the Wishlist ignored-results
  controls/API.

These policies apply to automatic completed-directory events. Manual import API
calls do not delete files or add suppression rules because they lack the
originating transfer identity.

This is intentionally stricter than blindly accepting every manual-import
decision. A file is not auto-imported if Lidarr reports rejection reasons, cannot
match the artist/album/release/tracks, cannot parse quality, or marks the file
as an additional/non-track file.

## Recommended Rollout

1. Enable Lidarr with `sync_wanted_to_wishlist: false` and call `/status`.
2. Call `/wanted/missing` and confirm Lidarr returns the expected missing albums.
3. Run `/wanted/sync` with a low `max_items_per_sync`, such as `10`.
4. Review the created Wishlist searches.
5. Enable `sync_wanted_to_wishlist` for scheduled sync.
6. Enable `auto_download` if you want Lidarr-seeded Wishlist items to start
   downloading automatically.
7. Enable `auto_import_completed` after the completed-download path is visible
   to Lidarr and path mapping has been tested.

## Manual Operation

Run a one-time wanted sync:

```bash
curl -X POST -H "X-API-Key: <slskdn-api-key>" \
  http://127.0.0.1:5030/api/v0/integrations/lidarr/wanted/sync
```

Ask slskdN to import a completed directory through Lidarr. This manual action
is available while `auto_import_completed` is false, can be retried immediately,
and returns `candidateCount`, `safeCandidateCount`, `commandId`, and
`skippedReason` fields describing what happened:

```bash
curl -X POST -H "X-API-Key: <slskdn-api-key>" \
  -H "Content-Type: application/json" \
  -d '{"directory":"/downloads/music/Artist/Album"}' \
  http://127.0.0.1:5030/api/v0/integrations/lidarr/manualimport
```

Both Lidarr UI panels display the safe and rejected candidate counts. If the
integration is disabled, or if only automatic import is disabled, the response
states that explicitly instead of looking like an empty Lidarr result.

The manual fallback flow is:

1. Configure slskdN's completed download directory where Lidarr can read it.
2. Run the wanted sync or enable `sync_wanted_to_wishlist`.
3. Let Wishlist search and download the album or its missing tracks.
4. In Lidarr, use Wanted, Manual Import on the completed-download folder.
