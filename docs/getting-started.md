# Get started with slskdN

<!-- manual-nav -->
[Manual](README.md) · [Getting started](getting-started/README.md) · [A–Z](index.md)

[Before starting](#before-starting) · [Installation](#installation) · [First Run](#first-run) · [Essential Settings](#essential-settings) · [Basic Usage](#basic-usage) · [Optional: Share files with peers](#optional-share-files-with-peers) · [First-Run Ports](#first-run-ports) · [Advanced Features](#advanced-features) · [Troubleshooting](#troubleshooting)
<!-- /manual-nav -->

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

[Choose an installation](installation/README.md) · [Try alongside slskd](migration/trial.md) · [Upgrade](migration/upgrade.md) · [Fix a problem](troubleshooting.md)

<a id="getting-started-with-slskdn"></a><a id="security-best-practices"></a><a id="what-is-slskdn"></a>

## Before starting

1. Pick a private application directory. Keep downloads separate from any read-only library.
2. [Set a persistent Web UI password](getting-started/login.md). An existing YAML value overrides `SLSKD_PASSWORD`. Keep the Web UI private.
3. **Public BitTorrent discovery through a distributed hash table (DHT) is on by default on main.** Peers can learn your public IP address and port. To skip public discovery from the first start, [configure LAN-only mode or disable rendezvous](runtime-feature-gating.md#dht-controls) before launching. Ordinary Soulseek downloads still work.
4. [Check what other people can see](reference/glossary.md#what-other-people-can-see) before using mesh connections, groups, federation or multi-source transfers. Each has its own control.

<a id="building-from-source"></a><a id="docker"></a><a id="linux"></a><a id="macos"></a><a id="manual-installation"></a><a id="multi-source-rescue"></a><a id="quick-install-recommended"></a><a id="windows"></a>

## Installation

[Docker](docker.md) · [Linux, Windows and macOS archives](installation/archives.md) · [Linux service](installation/linux.md) · [NAS and packages](installation/README.md) · [Build from source](build.md)

<a id="1-set-a-persistent-web-ui-password"></a><a id="initial-configuration"></a>

## First Run

Open `http://127.0.0.1:5030` on the host, or port `5032` for the isolated Linux trial. Sign in as `slskd` unless you changed the username. This is the Web UI account.

**Locked out?** On `main` the temporary password, when generated, is in `data/security/initial-web-password.txt` under application data. The .362 release and Flatpak have different behaviour. [Recover your login by version and platform](getting-started/login.md#recover-access). Set a permanent password and update integrations before restarting.

<a id="2-configure-soulseek-credentials"></a><a id="3-configure-download-directory"></a><a id="configuration-file"></a>

## Essential Settings

1. Set `soulseek.username` and `soulseek.password` in the active `slskd.yml`. These are separate from `web.authentication.password`. Reconnect or restart when prompted and confirm the Soulseek connection.
2. Choose writable `directories.downloads` and `directories.incomplete` paths. For containers, use paths inside the container. [Choose among multiple destinations](user-guide/destinations.md) if needed.
3. Open **Search**, enter a query, review the results and choose **Download**. Check **Downloads** and verify that the finished file is in the expected directory.

<a id="4-search-and-download"></a><a id="advanced-search-filters"></a><a id="core-workflow"></a><a id="downloading-files"></a><a id="search-not-finding-results"></a><a id="searching-for-files"></a><a id="wishlist--background-search"></a>

## Basic Usage

The dashboard offers **Setup Health** on first use in this browser. Review
connection and authentication status, then open **Storage Review** as an
administrator to check your [download folders](docker-download-permissions.md#review-storage-before-changing-it).
**Options** opens configuration. **DHT · Visibility** opens Network, where
you can review discovery. **Dismiss** hides the prompt locally. Reopen the
checks at **System → Info → Setup Health**.

For fewer menu items, choose **Navigation** on the dashboard prompt or go
to **System → Experience**. Enable **Compact View** and select **Save Local
Preferences**. The menu shows Search, Browse, Transfers, Messages and
Settings. Open Transfers for Downloads or Uploads. To restore the full menu,
open **Settings**, turn off Compact View and save. Existing URLs still work.
Menu choices do not change public discovery, sharing or server settings.

[Search and browse](user-guide/search.md) · [Transfers](transfer-operations.md) · [Dashboard](dashboard.md) · [Visual tour](user-guide/tour.md)

## Optional: Share files with peers

Only add `shares.directories` if you want peers to browse those folders. Use **System → Shares** to check the scan. Never share the application directory. [Share setup](config.md#shares)

## First-Run Ports

| Purpose | Default | Notes |
|---------|---------|-------|
| Web UI / API | `5030/tcp` | Keep local or behind your own reverse proxy unless intentionally exposed. |
| HTTPS Web UI | `5031/tcp` | Configure certificate settings before forcing HTTPS. |
| Soulseek listen | `50300/tcp` | Forward or allow-list this when accepting inbound Soulseek transfers. Plain and type-1 obfuscated peer connections share this one port by default (`soulseek.obfuscation.listen_port: 0`). |
| Mesh TCP overlay rendezvous | `50300/tcp` | When DHT rendezvous is enabled, it shares the Soulseek listen port and is classified per connection by a TLS-vs-Soulseek byte sniff; no separate TCP overlay port is required. |
| Public DHT rendezvous / mesh overlay / QUIC | `50300/udp` | Enabled by default. Public discovery, mesh overlay control and QUIC share this UDP socket. |

For inbound peer connections, allow TCP and UDP separately through the
firewall or router. Omitting a UDP forward can limit inbound traffic while
outbound discovery continues. To stop public discovery, turn on **LAN-only
DHT** in **System → Security & Trust → Policies → Search and Network Policy**
and select **Save DHT**. This dedicated administrator action works while broad
remote YAML editing is disabled. Restart when the app reports a pending restart
to apply the saved policy. To stop rendezvous entirely, turn off **Enable DHT
rendezvous** and select **Save DHT**.

With the VPN agent, the provider's public forwarded port may differ from the
local listener port. The agent keeps the local socket bound and advertises
the public port to Soulseek.

<a id="collections--sharing"></a><a id="extended-features"></a><a id="job-management"></a><a id="next-steps"></a><a id="optional-add-integrations-and-network-features"></a><a id="pods-rooms-and-messages"></a><a id="scene--pod-bridging"></a><a id="streaming"></a><a id="system-administration-surfaces"></a>

## Advanced Features

[Wishlist](wishlist.md) · [Player](media/README.md) · [Lidarr](lidarr-integration.md) · [Pods](pods-and-rooms.md) · [Feature inventory](../FEATURE_INVENTORY.md)

<a id="cant-connect-to-soulseek"></a><a id="common-issues"></a><a id="downloads-stuck-or-slow"></a><a id="getting-help"></a><a id="high-cpu-or-memory-usage"></a><a id="web-interface-not-loading"></a>

## Troubleshooting

[Check your connection, password or permissions](troubleshooting.md).
