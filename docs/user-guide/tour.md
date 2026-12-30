# A tour of the Web UI

<!-- manual-nav -->
[Manual](../README.md) · [Search and transfers](README.md) · [A–Z](../index.md)

[Compare results](#compare-results) · [Inspect one folder](#inspect-one-folder) · [Identify a track](#identify-a-track) · [Follow a connection](#follow-a-connection) · [Play a collection](#play-a-collection) · [Check connectivity](#check-connectivity) · [Identify your build](#identify-your-build)
<!-- /manual-nav -->

## Core tasks on desktop and mobile

Start with [first run](../getting-started.md). These images show [build 099eebd8f](https://github.com/snapetech-org/slskdN/commit/099eebd8f) in Chromium on December 30, 2026. [Audit 150](https://github.com/snapetech-org/slskdN/actions/runs/52837771334/job/163563354339) used two local peers, a generated file and a test conversation. Select an image to see it at full size.

The first four examples use Compact View. Messages shows the full menu after switching back. Both layouts use the same server configuration.

| Task | Desktop (1366 × 900) | Mobile (320 × 800) |
| --- | --- | --- |
| **Settings**. Open System → Experience, select Compact View and save local preferences. Repeat to restore the full menu. | [![Experience preferences with the language selector at 1366 pixels](../assets/core-099eebd8f/preferences-1366.png)](../assets/core-099eebd8f/preferences-1366.png) | [![Experience preferences with the language selector at 320 pixels](../assets/core-099eebd8f/preferences-320.png)](../assets/core-099eebd8f/preferences-320.png) |
| **Search**. Select a result, check its size and destination, then choose Download. | [![Selected test file from nodeA and the Download button at 1366 pixels](../assets/core-099eebd8f/search-1366.png)](../assets/core-099eebd8f/search-1366.png) | [![Selected test file from nodeA and the Download button at 320 pixels](../assets/core-099eebd8f/search-320.png)](../assets/core-099eebd8f/search-320.png) |
| **Downloads**. Open Transfers → Downloads. Turn off Hide Complete to see finished files. | [![Completed transfer from nodeA in the download queue at 1366 pixels](../assets/core-099eebd8f/downloads-1366.png)](../assets/core-099eebd8f/downloads-1366.png) | [![Completed transfer from nodeA in the download queue at 320 pixels](../assets/core-099eebd8f/downloads-320.png)](../assets/core-099eebd8f/downloads-320.png) |
| **Browse**. Choose a peer and expand a shared folder to see the files inside. | [![Shared Journey and Lifecycle folders on nodeA at 1366 pixels](../assets/core-099eebd8f/browse-1366.png)](../assets/core-099eebd8f/browse-1366.png) | [![Shared Journey and Lifecycle folders on nodeA at 320 pixels](../assets/core-099eebd8f/browse-320.png)](../assets/core-099eebd8f/browse-320.png) |
| **Messages**. Select a conversation and type in the message box below it. | [![Test conversation with nodeA at 1366 pixels](../assets/core-099eebd8f/messages-1366.png)](../assets/core-099eebd8f/messages-1366.png) | [![Test conversation with nodeA at 320 pixels](../assets/core-099eebd8f/messages-320.png)](../assets/core-099eebd8f/messages-320.png) |

## Earlier builds and optional tools

The following examples use older layouts. Discovery, media identification and mesh features are experimental.

### Compare results

[Search](search.md) for an artist and title. Compare the available formats, bitrate, remote queue and size before choosing a source.

![Two peers offering different audio formats](../assets/readme-showcase/search-cc-track-results.png)

### Inspect one folder

Open the folder to check individual tracks before queuing a download. [Destination selection](destinations.md) controls where the file goes.

![A peer folder with one MP3 and the directory search action](../assets/readme-showcase/search-cc-track-result-card.png)

### Identify a track

[SongID](../songid-discovery.md) presents candidates and confidence. Completion means the job finished. Review the evidence before searching.

![Completed identification with a low-confidence result](../assets/readme-showcase/songid-cc-youtube-result.png)

### Follow a connection

Try a seed in the [Discovery Graph](../songid-discovery.md#discovery-graph). Inspect the related items and recenter to explore a different branch.

![Discovery Graph seed and atlas controls](../assets/readme-showcase/songid-discovery-graph.png)

### Play a collection

Choose a local audio item, then use the transport controls. [Playback guide](../media/player.md)

![A collection with a play control and player footer](../assets/readme-showcase/player-commons-smoke.png)

### Check connectivity

Read the [public discovery notice](../networking/privacy.md) and check mesh peers separately from your Soulseek connection.

![Network health panel with DHT notice and mesh counters](../assets/readme-showcase/network-health-dashboard.png)

### Identify your build

Record the version before [reporting a problem](../troubleshooting.md#getting-additional-help). Remove account details and addresses from screenshots.

![An older system information screen showing a build identifier](../assets/readme-showcase/system-overview-version.png)
