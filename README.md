<div align="center">

![slskdN in pink and blue neon above the bins in a record shop window](docs/assets/brand/slskdn-shop-window.png)

# slskdN

**The batteries-included Soulseek web client** · An unofficial fork of [slskd](https://github.com/slskd/slskd)

[![Release build](https://github.com/snapetech-org/slskdN/actions/workflows/build-on-tag.yml/badge.svg)](https://github.com/snapetech-org/slskdN/actions/workflows/build-on-tag.yml)
[![Latest release](https://img.shields.io/github/v/release/snapetech-org/slskdN?sort=date&label=release&color=1967c8)](https://github.com/snapetech-org/slskdN/releases/latest)
[![Based on slskd 0.24.x](https://img.shields.io/badge/base-slskd%200.24.x-7846c5)](NOTICE)
[![License AGPL-3.0](https://img.shields.io/badge/license-AGPL--3.0-147a58)](LICENSE)
[![Discord](https://img.shields.io/badge/Discord-Join%20chat-5865f2?logo=discord&logoColor=white)](https://discord.gg/5PyXBfvS6T)
[![Ko-fi](https://img.shields.io/badge/Ko--fi-Support-c83b60?logo=kofi&logoColor=white)](https://ko-fi.com/snapetech)

[![Docker](https://img.shields.io/badge/Docker-GHCR-166ed7?logo=docker&logoColor=white)](docs/docker.md)
[![Linux](https://img.shields.io/badge/Linux-x64%20%2B%20arm64-674bbb?logo=linux&logoColor=white)](docs/installation/archives.md)
[![Windows](https://img.shields.io/badge/Windows-x64-0074ba)](docs/installation/archives.md)
[![macOS](https://img.shields.io/badge/macOS-Intel%20%2B%20Apple%20silicon-536075?logo=apple&logoColor=white)](docs/installation/archives.md)

**[Download](https://github.com/snapetech-org/slskdN/releases/latest) · [Quick start](#quick-start) · [Screenshots](#screenshots) · [Features](#features) · [Manual](docs/README.md) · [Index by task](docs/index.md)**

[Releases](https://github.com/snapetech-org/slskdN/releases) · [Issues](https://github.com/snapetech-org/slskdN/issues) · [Discord](https://discord.gg/5PyXBfvS6T) · [Test slskR](#rust) · [Support development](https://ko-fi.com/snapetech)

</div>

<a id="slskdnot"></a>
<a id="why-slskdn"></a>

## What is slskdN?

**slskdN(OT)**, as in *NOT slskd*, is a self-hosted Soulseek client. It started with a stuck download. You find the album, get eleven tracks, and the one person sharing track twelve logs off.

If you’ve ever read *“you can do that with a script”* and thought *“but I just want it to work”*, slskdN is for you. Our [first proposal to slskd](https://github.com/slskd/slskd/pull/1553) was a switch in **Downloads** that could go looking for another copy. We built it here.

> **The batteries are included.** Save a search, find the missing track and play the album in your browser. No scripts required.

Run the Soulseek daemon on a desktop, NAS or home server. Close the tab and the queue keeps moving. Open it on your phone to see what turned up. The Web UI and REST API share the same daemon, so you can still bring your own scripts.

## Contents

| Get going | Dig through the crates | Look after the server |
| --- | --- | --- |
| [Why slskdN?](#why-slskdn) | [All seven screenshots](docs/user-guide/tour.md) | [Installation options](#installation) |
| [Quick start](#quick-start) | [Search and browse](#features) | [Configuration](#configuration) |
| [First login](#first-run) | [Wishlist and Auto-Replace](#wishlist) | [Network and advanced features](#advanced-features) |
| [Compare with slskd](#comparison-with-slskd) | [SongID and Discovery Graph](#discovery) | [Privacy and security](#privacy-and-security) |
| [Try both clients](docs/migration/trial.md) | [Player and listening parties](#player) | [Troubleshooting](#troubleshooting) |
| [Upgrade or migrate](docs/migration/README.md) | [Rooms and messages](#community) | [Project status](#project-status) · [Help](#help-and-contributions) |

[All guides by topic](#documentation) · [Find a feature](docs/FEATURES.md) · [Look up a setting](docs/config.md) · [Browse the A–Z index](docs/index.md#manual-and-reference)

<a id="screenshots"></a>
<a id="use-the-main-workflows"></a>

## Features

Ordinary Soulseek searches, browsing and single-source transfers are the starting point. Extras such as smart ranking, automation, discovery and the player are **experimental**. These seven screenshots span several builds. Select any picture to open its full-size view in the [visual tour](docs/user-guide/tour.md).

<a id="-smart-search-result-ranking"></a><a id="-user-download-history-badges"></a><a id="-unified-smart-source-ranking"></a><a id="-user-score-badges-everywhere"></a>

### 🔎 Smart search and source ranking

Try searching for `Sneaky Snitch Kevin MacLeod`. In this session, two people have it. One has a 3.85 MB MP3. The other has a 9.78 MB FLAC buried in an album folder. Both show 2:16. Which one would you take?

[![Search results for Sneaky Snitch with the MP3 and FLAC offers, upload speeds and queue lengths](docs/assets/readme-showcase/search-cc-track-results.png)](docs/user-guide/tour.md#compare-results)

If you’re building a lossless collection, filter for FLAC. If you just want to hear the track, a free upload slot might matter more. [Smart Ranking](docs/user-guide/ranking.md) weighs speed, queue length and your past transfers with each peer. You can always sort the results yourself.

Look beside the username. The purple star is the ranking score. The [history badge](docs/user-guide/search.md#read-the-badges) tells you how previous downloads went. Hover to see the counts. To find a whole album, try **File Count** sorting and look for several tracks in one folder.

<a id="-multiple-download-destinations"></a><a id="-multi-select-folder-downloads"></a><a id="-tabbed-browsing"></a>

### 📂 Browse folders and choose a destination

[![An expanded result with the peer’s directory, track length, bitrate and Search for Additional Files in This Directory action](docs/assets/readme-showcase/search-cc-track-result-card.png)](docs/user-guide/tour.md#inspect-one-folder)

**Search for Additional Files in This Directory** is worth a click. A title search might find one song, but opening the folder can turn up a second disc, liner notes or a completely different recording. [Browse the share](docs/user-guide/search.md#browse-a-peer), select just the files you want and choose **Download to**.

Set up separate [destinations](docs/user-guide/destinations.md) for music, audiobooks and anything you want to sort later. Your browser remembers the last manual choice. Automatic downloads use the server default. Check [transfer history](docs/transfer-operations.md) for individual files or the [Dashboard](docs/dashboard.md) for a week of completed downloads and uploads.

<a id="-clear-all-searches"></a><a id="-block-users-from-search-results"></a><a id="-delete-files-on-disk"></a><a id="-save-search-filters"></a><a id="-advanced-search-filters--page-size"></a><a id="-user-notes--ratings"></a>

### 💾 Filters, tabs and user notes

- **Save your filters.** Try `islossless -live` for a studio recording, then save the filter under a name. Choose [a default filter](docs/user-guide/search.md#save-a-filter) if you want it on every search.
- **Browse several users at once.** Keep their tabs open, add a note or colour rating to a favourite source, and [download a folder with its subfolders](docs/user-guide/search.md#browse-a-peer).
- **Tidy up.** Hide a peer’s results in this browser, clear completed searches, or [remove completed rows](docs/user-guide/search.md#clean-up-without-losing-files) while keeping the files.

<a id="wishlist"></a>

<a id="-wishlist--background-search"></a><a id="-built-in-lidarr-integration"></a>

### ⭐ Wishlist and background search

Back to track twelve. Add the artist and title to [Wishlist](docs/wishlist.md), set the filter to `flac` and leave **Auto-download** off for a round. The red **new results** badge counts fresh visible matches. Open the history to see what was locked or filtered out. Once the results look right, enable automatic downloads and leave **Max Downloads** blank to stop after the first success.

Want a few choices? Try `mp3 minbr:320 OR aac minbr:256 OR m4a minbr:256`. Run a manual search to test it, or send the missing tracks from a [Discography Concierge coverage map](docs/discovery/discography.md) to Wishlist for later.

### 🔄 Auto-Replace stuck downloads

Downloads get stuck. Users go offline. Transfers time out. Turn on **Auto-Replace** in Downloads to look for alternatives. By default it looks for a matching extension and exact size, then weighs free slots, queue length and speed. If you care about a particular live take, check the folder too. Two recordings can be the same size.

[Automatic retry and replacement](docs/automation/recovery.md) have separate switches and attempt limits. The daemon remembers those limits across restarts. For a whole library, preview [Lidarr’s missing tracks](docs/lidarr-integration.md) and test [one album](docs/automation/acquisition.md) before turning on a full sync. No Lidarr plugin is required.

<a id="discovery"></a>

<a id="-discovery-graph--constellation"></a><a id="-songid"></a><a id="-discovery-surfaces"></a><a id="-soulseek-native-discovery"></a><a id="-musicbrainz-integration--library-health"></a>

### 🎧 SongID and the Discovery Graph

[SongID](docs/songid-discovery.md) can start with a few words, a YouTube or Spotify link, or a file on the server. It shows the evidence behind a possible match. The fun part comes after you’ve found the title.

| Identify the recording | Follow a connection |
| :---: | :---: |
| [![SongID result showing a complete analysis with confidence of 41](docs/assets/readme-showcase/songid-cc-youtube-result.png)](docs/user-guide/tour.md#identify-a-track) | [![Discovery Graph Atlas with a recording and its artist connected](docs/assets/readme-showcase/songid-discovery-graph.png)](docs/user-guide/tour.md#follow-a-connection) |
| The progress bar says **100%**. The confidence score says **41**. Check the suggested title before searching. | Open the **Discovery Graph**, move the centre to an artist or album, then save a branch to revisit later. |

The [Discovery Graph](docs/songid-discovery.md#discovery-graph), also called **Constellation**, opens from a search result or [MusicBrainz](docs/MUSICBRAINZ_INTEGRATION.md) release. Pin a recording, compare neighbouring albums and follow a collaborator to another project. For a different kind of recommendation, [Soulseek Discovery](docs/soulseek-native-discovery.md) can ask the server about your interests and show you listeners with similar tastes.

<a id="player"></a>

<a id="-now-playing--scrobble-integration"></a><a id="-integrated-web-player--listening-parties"></a><a id="-pwa--mobile-support"></a>

### 🎛️ Integrated Web player and listening parties

Open [Collections](docs/media/collections.md), pick a local track and press **Play**. Collapse the player and go back to browsing. The transport stays at the bottom of the page, so you can skip ahead without losing your place in a folder.

[![A playlist in Collections with the local audio player running along the bottom of the browser](docs/assets/readme-showcase/player-commons-smoke.png)](docs/user-guide/tour.md#play-a-collection)

There’s a ten-band EQ, a five-second crossfade and, for anyone who remembers losing an evening to a visualizer, **MilkDrop**. The [player guide](docs/media/player.md) also covers synced lyrics, ListenBrainz scrobbling and which features contact outside services.

Want to take turns playing DJ? Start a [listening party](docs/listening-party.md) in a pod. Friends who can access the track can follow the host. They keep their own volume control and can leave follow mode by choosing another track.

Want your profile to say what’s spinning? [Now Playing](docs/architecture/capabilities.md#now-playing--scrobble-integration) can update your Soulseek description from a Plex, Jellyfin or Emby webhook. On a phone, add the Web UI to the home screen and use lock-screen controls where the browser supports them.

<a id="community"></a>

<a id="-improved-chat-rooms"></a><a id="-ntfy--pushover-notifications"></a><a id="-pod-system-decentralized-communities"></a>

### 💬 The people behind the folders

Chat with someone whose collection you like or visit a Soulseek room. [Rooms and pods](docs/pods-and-rooms.md) explain where ordinary Soulseek conversations end and the separate mesh begins. Under [System → Integrations](docs/system-surfaces.md#integrations), you can set up ntfy or Pushover for a private message or a room mention.

The Web UI offers [34 languages](docs/localization-roadmap.md). Switch languages in **System → Experience Preferences**. Filenames, usernames and messages stay as their authors wrote them. Some translations are still drafts, and corrections from native speakers help.

[All features](docs/FEATURES.md) · [Automation](docs/automation/README.md) · [Playback](docs/media/README.md) · [Back to contents](#contents)

<a id="-advanced-features"></a>

## Advanced features

<a id="-multi-source-swarm-downloads"></a><a id="-swarm-analytics--insights"></a><a id="-dht-peer-discovery--mesh-networking"></a>

### 🌐 Peer discovery, mesh and multi-source downloads

The big **N** also stands for *network*. slskdN can find other instances, exchange capabilities and use a separate mesh connection. You can keep ordinary Soulseek transfers even if you never join a pod or run a mesh service.

**Public peer discovery is on by default** on `main`. The public BitTorrent DHT helps mesh peers find one another. Other nodes can see your public IP address and may learn your mesh port. File transfers use separate connections. [Choose LAN-only discovery or disable rendezvous](docs/runtime-feature-gating.md#dht-controls) before first launch if you prefer.

A normal download uses one source. [Accelerated downloads](docs/user-guide/swarm.md) can divide work among compatible mesh peers when content checks pass. Ordinary Soulseek peers take turns during failover. **System → Swarm Analytics** shows how those transfers went.

<a id="-cancel-transfers-on-ban"></a><a id="-file-type-restrictions-per-group"></a><a id="-prometheus-metrics-dashboard"></a><a id="-system-admin-surfaces"></a><a id="-soulseek-type-1-obfuscation-options"></a><a id="-vpn-binding--port-forward-agent"></a><a id="-solid-integration-webid--solid-oidc"></a><a id="-virtualsoulfind--shadow-index"></a><a id="-observability--telemetry"></a><a id="-service-fabric"></a>

### 🛠️ Inside System

| If you want to… | Open… |
| --- | --- |
| Find a missing release or check a suspected transcode | [Library Health](docs/system-surfaces.md#library-health) and [MusicBrainz](docs/MUSICBRAINZ_INTEGRATION.md). Review matches before tagging or replacing files. |
| Set upload slots and permitted file types | [Group rules](docs/reference/config-limits.md#user-defined-groups). Adding a username to the [server blacklist](docs/reference/config-limits.md#user-blacklist) triggers cancellation of unfinished transfers. |
| Check throughput or investigate a slow queue | [Prometheus metrics](docs/reference/config-runtime.md#metrics), [jobs](docs/automation/jobs.md) and [system diagnostics](docs/system-surfaces.md). |
| Reach peers through a VPN or behind CGNAT | [VPN Agent](src/slskdN.VpnAgent/README.md), [port forwarding](docs/networking/remote.md) or [self-hosted relay](src/slskdN.VpnAgent/self-hosted-relay.md). |
| Explore identity and community sharing | [Pods](docs/pods-and-rooms.md), [Solid WebID](docs/SOLID_USER_GUIDE.md) and [VirtualSoulfind](docs/VIRTUAL_SOULFIND_USER_GUIDE.md). |

For the technical side, see [advanced workflows](docs/advanced-features.md), [DHT and mesh architecture](docs/DHT_MESH_ARCHITECTURE.md), [Type-1 obfuscation](docs/soulseek-type1-obfuscation.md) and the [service fabric design](docs/architecture/services.md). Check [runtime controls](docs/runtime-feature-gating.md) for the features in your build.

[Back to contents](#contents) · [Browse all guides](docs/README.md)

## Comparison with slskd

Both clients give you a self-hosted Soulseek daemon, Web UI and REST API. Here’s where the fork’s built-in tools come in.

| Everyday task | What slskdN adds |
| --- | --- |
| Find a rare recording | Scheduled Wishlist searches, saved filters and optional automatic downloads. |
| Finish an incomplete album | Source ranking, Auto-Replace, Lidarr and a track-by-track coverage map. |
| Enjoy the result | A browser player, collections, lyrics, scrobbling and listening parties. |

[Compare the workflows](docs/project/comparison.md) · [What would let us retire the fork?](docs/FORK_RETIREMENT.md) · [Try both side by side](docs/migration/trial.md)

<a id="get-started"></a>
<a id="install-the-latest-stable-release-on-linux"></a>

<a id="installation"></a>

<a id="linux-release-zip"></a><a id="with-docker"></a><a id="with-docker-compose"></a><a id="from-source"></a>

## Quick start

**First time here?** [Get started](docs/getting-started.md) with Docker on a server, or download a [release archive](docs/installation/archives.md) for your computer. The archive lets you try the client without installing a system service.

**Before starting**, [set a unique Web UI password](docs/getting-started/login.md). Public discovery is on by default on `main`. Review [what peers can see](#advanced-features) and [set your DHT policy](docs/runtime-feature-gating.md#dht-controls) first.

**Existing slskd users** should [back up first](docs/migration/backup.md). The standard Linux service shares paths and a unit name with slskd. Older installers can stop an existing instance. [Check installer compatibility](docs/installation/linux.md) before running commands.

| Environment | Start here |
| --- | --- |
| Docker | [Docker Run](docs/docker.md) · [Compose](docs/installation/compose.md) · [Permissions](docs/docker-download-permissions.md) |
| Linux | [Release archives](docs/installation/archives.md) · [Verified service installer and isolated trial](docs/installation/linux.md) |
| Windows | [Windows x64 archive](docs/installation/archives.md) |
| macOS | [Apple silicon or Intel archive](docs/installation/archives.md) · [Homebrew formula](https://github.com/snapetech-org/homebrew-slskdn/blob/main/Formula/slskdn.rb) |
| Unraid, Synology, TrueNAS and other hosts | [Deployment and package matrix](docs/installation/README.md) |
| Existing installations | [Upgrade slskdN](docs/migration/upgrade.md) · [Migrate from slskd](docs/migration/README.md) |
| Source | [Build locally](docs/build.md) |

**Using [the .362 release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362)?** Choose a [standalone archive](docs/installation/archives.md) and set a unique password before starting. That release predates the temporary Web UI password and the isolated Linux installer. Use the [trial guide](docs/migration/trial.md) to keep an existing daemon running independently.

### 🐳 Docker Compose

Prepare the [host directories](docs/docker.md#prepare-the-host), export `SLSKD_PASSWORD` privately and save the [Compose example](docs/installation/compose.md) as `compose.yaml`. Run these commands from the same folder.

```sh
docker compose config --quiet && docker compose up -d
docker compose ps
```

The example keeps the Web UI on the Docker host and writes completed files to `/srv/slskdn/downloads`. If the daemon can see the folder but can’t write to it, check the [container user and bind mounts](docs/docker-download-permissions.md).

<a id="arch-linux-aur"></a><a id="homebrew-macoslinux"></a><a id="nix-flake"></a><a id="snap-linux"></a><a id="windows-winget"></a><a id="windows-chocolatey"></a>

### Package managers

<div align="center">

[![AUR](https://img.shields.io/badge/AUR-147da8?logo=archlinux&logoColor=white)](packaging/aur/README.md)
[![COPR](https://img.shields.io/badge/COPR-345991?logo=fedora&logoColor=white)](https://copr.fedorainfracloud.org/coprs/slskdn/slskdn/)
[![Ubuntu PPA](https://img.shields.io/badge/Ubuntu%20PPA-c53e11?logo=ubuntu&logoColor=white)](docs/installation/README.md#package-managers)
[![Homebrew](https://img.shields.io/badge/Homebrew-704419?logo=homebrew&logoColor=white)](packaging/homebrew/Formula/slskdn.rb)
[![Nix](https://img.shields.io/badge/Nix%20flake-445894?logo=nixos&logoColor=white)](flake.nix)
[![Snap](https://img.shields.io/badge/Snap-167667?logo=snapcraft&logoColor=white)](packaging/snap/snapcraft.yaml)
[![Chocolatey](https://img.shields.io/badge/Chocolatey-267198?logo=chocolatey&logoColor=white)](packaging/chocolatey/)
[![WinGet](https://img.shields.io/badge/WinGet-0264a8)](packaging/winget/)

</div>

Each channel has its own release schedule. Check [package availability and known issues](docs/installation/README.md#package-managers) before installing.

### First run

1. Open the [Web UI](docs/getting-started.md#first-run) on the host, normally at `http://127.0.0.1:5030`. Sign in as `slskd` unless you changed the Web UI username. Keep the UI private. [Password recovery](docs/getting-started/login.md) depends on the version and installation method.
2. Enter your **Soulseek** credentials separately. If you configure the daemon through the environment, `SLSKD_PASSWORD` is for the Web UI and `SLSKD_SLSK_PASSWORD` is for Soulseek. An existing password in YAML can override the environment.
3. Choose a [writable download directory](docs/user-guide/destinations.md). Sharing is optional. Mount existing libraries read-only and share only the folders you want peers to browse.
4. [Search for a file](docs/user-guide/search.md), compare the matching peers and queue one result. Check **Downloads** and open the finished file from the chosen directory before adding automation.

## Configuration

One setting worth trying early is **Download to**. Create both directories, give the daemon write access and merge this example into the active `slskd.yml`. In Docker, use the paths inside the container.

```yaml
destinations:
  folders:
    - name: "Music"
      path: "/downloads/music"
      default: true
    - name: "Audiobooks"
      path: "/downloads/audiobooks"
```

Restart after changing the file or mounts. **Music** is now the default for background downloads. Choose **Audiobooks** in Search or Browse to send a manual download there instead. See [destination rules](docs/advanced-features.md#multiple-download-destinations) for overrides and the fallback path.

[Settings by topic](docs/config.md) · [CLI and environment variables](docs/reference/options.md) · [Which value wins?](docs/reference/config-sources.md) · [Example YAML](config/slskd.example.yml)

## Documentation

[Find a task](docs/index.md#find-a-task) · [Manual home](docs/README.md) · [A–Z index](docs/index.md#manual-and-reference) · [FAQ](docs/user-guide/faq.md) · [Glossary](docs/reference/glossary.md) · [Search the manual offline](docs/project/manual.md)

| Looking for… | Go straight to… |
| --- | --- |
| Day-to-day use | [Search and transfers](docs/user-guide/README.md) · [Discovery](docs/discovery/README.md) · [Wishlist](docs/wishlist.md) · [Collections](docs/media/collections.md) |
| Running a server | [Administration](docs/administration/README.md) · [Networking and VPN](docs/networking/README.md) · [OpenID Connect](docs/oidc-authentication.md) · [Provider catalog](https://github.com/snapetech-org/seerrng/blob/main/docs/maintainers/oidc-provider-catalog.md) |
| Connecting an app | [Integrations](docs/integrations/README.md) · [REST API](docs/api-documentation.md) · [Webhooks](docs/reference/config-integrations.md#webhooks) · [SnapeTech MCP bridge](docs/integrations/snapetech-mcp.md) |
| How it works | [Architecture](docs/HOW-IT-WORKS.md) · [Runtime sync](docs/slsknet-runtime-sync.md) · [Design and research](docs/index.md#engineering-and-research) · [Development](docs/dev/README.md) |

## Troubleshooting

| What happened? | First check |
| --- | --- |
| The page will not open | Check the [Web UI listener and port](docs/troubleshooting/web.md). The standard UI uses 5030, while the isolated Linux trial uses 5032. |
| A password stopped working | Confirm the active configuration and [recover access](docs/getting-started/login.md#recover-access) without deleting the database. |
| Search works but the queue stalls | Check [peer connectivity](docs/troubleshooting/transfers.md), then verify [container write permissions](docs/docker-download-permissions.md). |
| An edit disappears after restart | Check [which setting takes precedence](docs/troubleshooting/settings.md) in the service, container and YAML file. |

| Check connectivity | Find your build |
| :---: | :---: |
| [![Network Health with the public discovery notice and mesh peer count](docs/assets/readme-showcase/network-health-dashboard.png)](docs/user-guide/tour.md#check-connectivity) | [![System Info showing where to read the build number on an older installation](docs/assets/readme-showcase/system-overview-version.png)](docs/user-guide/tour.md#identify-your-build) |
| Zero mesh peers? Check the Soulseek connection separately. You can still be online. | Copy the version from **System**. Remove addresses, keys and account details before sharing logs. |

<a id="-security-hardening"></a>

## Privacy and security

### Reverse proxy

For access from another computer, put the UI behind a [trusted reverse proxy](docs/reverse_proxy.md) or use a private tunnel. Check that sign-in and live transfer updates work before leaving the host. The UI port and the incoming Soulseek port serve different purposes.

### Discovery and sharing

To change discovery after setup, open **System → Security & Trust → Policies**, choose **LAN-only DHT** or turn off rendezvous, then select **Save DHT**. Restart and check **System → Overview → Network**. Ordinary Soulseek searches and transfers still work with public discovery off.

Keep application data, credentials and API keys outside shared folders. Review [network defaults](docs/networking/privacy.md) and [access controls](docs/security-configuration.md) before allowing remote access. Report vulnerabilities [privately](SECURITY.md).

<a id="feature-maturity"></a>
<a id="roadmap-only-security-claims"></a>
<a id="project-status-and-contribution"></a>

<a id="experimental-feature-status"></a><a id="versioning"></a><a id="use-of-ai-in-this-project"></a><a id="-development-statistics"></a>

## Project status

[Releases](https://github.com/snapetech-org/slskdN/releases) describe published builds. [Unreleased changes](docs/CHANGELOG.md#unreleased) describe work on `main`. Experimental features are not guaranteed stable, even when enabled by default. Check the [feature inventory](FEATURE_INVENTORY.md) and [implementation status](docs/status.md) for your workflow.

The [security guide](docs/security/README.md) separates [implemented controls](docs/security/implemented-security.md), [roadmap proposals](docs/security/security-roadmap.md) and [non-goals](docs/security/security-non-goals.md). For SongID, use the capabilities reported by your server. Enabling the unsupported `HashFromAudioFileEnabled` option fails startup validation.

<a id="local-security-scanning"></a>
<a id="contributing"></a>

## Help and contributions

**Found a bug?** [Check the troubleshooting guide](docs/troubleshooting.md), [look for an existing issue](https://github.com/snapetech-org/slskdN/issues) or [open a report](https://github.com/snapetech-org/slskdN/issues/new/choose). Include the build, platform, install method and the shortest steps that reproduce it. For setup help or a chat about music, [join us on Discord](https://discord.gg/5PyXBfvS6T).

**Want to pitch in?** [Contribute a fix](CONTRIBUTING.md), [verify a bug report](docs/dev/bugfix-verification-checklist.md), [run local security scans](docs/security-scanning.md) or [support development on Ko-fi](https://ko-fi.com/snapetech). You can also review [recent commits](https://github.com/snapetech-org/slskdN/commits/main/) and [security checks](https://github.com/snapetech-org/slskdN/actions/workflows/security-audit.yml).

<a id="rust"></a><a id="-rust-rewrite-testers-wanted"></a>

### 🦀 Test the Rust client

[slskR](https://github.com/snapetech-org/slskr) is a separate Soulseek client written in Rust. If you try the same search, peer browse or transfer over there, [report what you find to slskR](https://github.com/snapetech-org/slskr/issues).

### Upstream contributions

Have an idea that could help both projects? [Compare the clients](docs/project/comparison.md) and describe the shared behaviour in your report. Please bring fork-specific issues here. [Project history](docs/project/README.md) covers versioning, development statistics and [how AI tools have been used](docs/AI_DISCLAIMER.md).

<a id="upstream-project"></a><a id="protocol--network"></a><a id="metadata--discovery"></a>

## Acknowledgments

Thanks to jpdillingham and the [slskd contributors](https://github.com/slskd/slskd), Nir Arbel and the Soulseek community, and the people who test builds and translate the interface. [MusicBrainz](https://musicbrainz.org/), [Cover Art Archive](https://coverartarchive.org/) and [AcoustID](https://acoustid.org/) help put names and artwork to the music. See [NOTICE](NOTICE) and the [project background](docs/project/README.md).

## License

[GNU Affero General Public License v3.0](LICENSE). See [forking and attribution](docs/FORKING.md) and the [runtime dependency notes](docs/slsknet-runtime-sync.md).

---

<div align="center">

**slskdN** — For users who’d rather download music than learn Python.

*Built on the backs of giants* 🍦🤖✨

[Back to contents](#contents) · [Download](https://github.com/snapetech-org/slskdN/releases/latest) · [Open the manual](docs/README.md)

</div>
