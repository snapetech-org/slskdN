# slskdN

**A self-hosted Soulseek client with a Web UI, REST API and built-in music discovery.**

[Download](https://github.com/snapetech-org/slskdN/releases/latest) · [Get started](docs/getting-started.md) · [Documentation](docs/README.md) · [Troubleshooting](docs/troubleshooting.md) · [Discord](https://discord.gg/5PyXBfvS6T)

Run the daemon on a computer or home server. Search from a browser, browse a peer’s folders, queue files and come back later to check the transfers. The daemon keeps working when you close the tab.

[![Search results grouped by peer, showing bitrate, file size and queue information](docs/assets/readme-showcase/search-cc-track-results.png)](docs/user-guide/tour.md)

[Take the visual tour](docs/user-guide/tour.md) · [See all features](docs/FEATURES.md) · [Look up a setting](docs/config.md)

## Contents

[Why slskdN](#why-slskdn) · [Features](#features) · [Installation](#installation) · [First run](#first-run) · [Documentation](#documentation) · [Troubleshooting](#troubleshooting) · [Privacy and security](#privacy-and-security) · [Project status](#project-status) · [Help and contributions](#help-and-contributions)

## Why slskdN?

slskdN is an unofficial fork of [slskd](https://github.com/slskd/slskd). It brings discovery, background searches and playback into the same interface as transfers. For example, you can look up a track, compare sources, save a search for a better copy and listen to the result without setting up a separate automation service.

Already using slskd? [Compare the workflows](docs/project/comparison.md) or [plan a side-by-side trial](docs/migration/trial.md). Treat the two installations as separate applications with independent data.

<a id="use-the-main-workflows"></a>

## Features

Ordinary searches, browsing and single-source transfers are the starting point. The extensions below are experimental. Availability depends on the build, configuration, installed tools and sometimes other peers.

| Workflow | What you can do |
| --- | --- |
| [Search and browse](docs/user-guide/search.md) | Compare file quality, inspect a peer’s folder and choose the files to queue. |
| [Manage transfers](docs/transfer-operations.md) | Choose a destination, handle duplicate filenames and review [recent activity](docs/dashboard.md). |
| [Automate searches](docs/automation/README.md) | Save a [Wishlist](docs/wishlist.md) search or bring missing albums in from [Lidarr](docs/lidarr-integration.md). |
| [Discover music](docs/songid-discovery.md) | Identify a track with SongID and follow related artists through the Discovery Graph. |
| [Play music](docs/media/README.md) | Organize collections, play local tracks and try a listening party. |
| [Talk to people](docs/pods-and-rooms.md) | Use Soulseek chat and rooms or explore separate mesh conversations. |
| [Manage connections](docs/networking/README.md) | Check incoming ports, public discovery, VPN forwarding and relay options. |
| [Administer a server](docs/administration/README.md) | Manage storage, review diagnostics and configure [OpenID Connect](docs/oidc-authentication.md). |
| [Connect another app](docs/integrations/README.md) | Use the [REST API](docs/api-documentation.md), webhooks or the external [SnapeTech MCP bridge](docs/integrations/snapetech-mcp.md). |

[![SongID result with suggested searches](docs/assets/readme-showcase/songid-cc-youtube-result.png)](docs/songid-discovery.md) | [![A collection with playback controls](docs/assets/readme-showcase/player-commons-smoke.png)](docs/listening-party.md) | [![Network health and public discovery notice](docs/assets/readme-showcase/network-health-dashboard.png)](docs/runtime-feature-gating.md#dht-controls)
--- | --- | ---
SongID | Collections | Network health

<a id="get-started"></a>
<a id="install-the-latest-stable-release-on-linux"></a>

## Installation

**Before starting**, set a unique Web UI password and decide whether to participate in public discovery. **Public peer discovery is on by default** on `main`. Other DHT nodes can see your public IP address and may learn your mesh port. [Turn off public discovery before first launch](docs/runtime-feature-gating.md#dht-controls) to keep using ordinary Soulseek search and transfers without it.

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

## First run

1. Open the [Web UI](docs/getting-started.md#first-run) on the host, normally at `http://127.0.0.1:5030`. Keep it private. [Password recovery](docs/getting-started/login.md) depends on the version and installation method.
2. Enter your **Soulseek** credentials separately. If you configure the daemon through the environment, `SLSKD_PASSWORD` is for the Web UI and `SLSKD_SLSK_PASSWORD` is for Soulseek.
3. Choose a [writable download directory](docs/user-guide/destinations.md). Sharing is optional. Mount existing libraries read-only and share only the folders you want peers to browse.
4. [Search for a file](docs/user-guide/search.md), compare the matching peers and queue one result. Check **Downloads** and open the finished file from the chosen directory before adding automation.

## Documentation

[Manual home](docs/README.md) · [A–Z index](docs/index.md) · [FAQ](docs/user-guide/faq.md) · [Glossary](docs/reference/glossary.md) · [Configuration](docs/config.md) · [Offline manual](docs/project/manual.md)

## Troubleshooting

| What happened? | First check |
| --- | --- |
| The page will not open | Check the [Web UI listener and port](docs/troubleshooting/web.md). The standard UI uses 5030, while the isolated Linux trial uses 5032. |
| A password stopped working | Confirm the active configuration and [recover access](docs/getting-started/login.md#recover-access) without deleting the database. |
| Search works but the queue stalls | Check [peer connectivity](docs/troubleshooting/transfers.md), then verify [container write permissions](docs/docker-download-permissions.md). |
| An edit disappears after restart | Check [which setting takes precedence](docs/troubleshooting/settings.md) in the service, container and YAML file. |

## Privacy and security

To change discovery after setup, open **System → Security & Trust → Policies**, choose **LAN-only DHT** or turn off rendezvous, then select **Save DHT**. Restart and check **System → Overview → Network**. Ordinary Soulseek searches and transfers still work with public discovery off.

Keep application data, credentials and API keys outside shared folders. Review [network defaults](docs/networking/privacy.md) and [access controls](docs/security-configuration.md) before allowing remote access. Report vulnerabilities [privately](SECURITY.md).

<a id="feature-maturity"></a>
<a id="roadmap-only-security-claims"></a>
<a id="project-status-and-contribution"></a>

## Project status

[Releases](https://github.com/snapetech-org/slskdN/releases) describe published builds. [Unreleased changes](docs/CHANGELOG.md#unreleased) describe work on `main`. Experimental features are not guaranteed stable, even when enabled by default. See the [feature inventory](FEATURE_INVENTORY.md), [implementation status](docs/status.md) and [security boundaries](docs/security/README.md).

<a id="local-security-scanning"></a>

## Help and contributions

[Diagnose a problem](docs/troubleshooting.md) · [Report a bug](https://github.com/snapetech-org/slskdN/issues/new/choose) · [Contribute](CONTRIBUTING.md) · [Run security scans](docs/security-scanning.md) · [Support maintenance](https://ko-fi.com/snapetech)

## Acknowledgments

Thanks to the upstream slskd team and everyone who contributes fixes, translations and testing. See [NOTICE](NOTICE) for attribution and [project background](docs/project/README.md) for related work.

## License

[GNU Affero General Public License v3.0](LICENSE).
