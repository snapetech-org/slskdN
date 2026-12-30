# Configuration reference

<!-- manual-nav -->
[Manual](README.md) · [Reference](reference/README.md) · [A–Z](index.md)
<!-- /manual-nav -->

[First run](getting-started.md#first-run) · [Password recovery](getting-started/login.md) · [Example YAML](../config/slskd.example.yml) · [CLI and environment variables](reference/options.md)

This reference follows `main`. Check the [change history](CHANGELOG.md#unreleased) if you run a release. The order of precedence, highest first, is **command line → YAML → environment → defaults**. Set `SLSKD_CONFIG` or `--config` for an alternate file. Keep the active file and application data private.

## Common settings

| Task | Section |
| --- | --- |
| Set a Web UI password | [Authentication](reference/config-web.md#authentication) |
| Connect to Soulseek | [Username and password](reference/config-soulseek.md#username-and-password) |
| Store completed files | [Directories](reference/config-storage.md#incomplete-and-downloads) · [Destinations](user-guide/destinations.md) |
| Choose what to share | [Share roots](reference/config-storage.md#shares) |
| Disable public discovery | [DHT controls](runtime-feature-gating.md#dht-controls) |
| Diagnose an override | [Configuration sources](reference/config-sources.md) |

## All settings by topic

<a id="configuration"></a><a id="filters-1"></a><a id="yaml-14"></a><a id="yaml-15"></a><a id="yaml-16"></a><a id="yaml-17"></a><a id="yaml-18"></a><a id="yaml-19"></a><a id="yaml-20"></a><a id="yaml-21"></a><a id="yaml-22"></a><a id="yaml-23"></a><a id="yaml-24"></a><a id="yaml-25"></a><a id="yaml-26"></a><a id="yaml-27"></a><a id="yaml-28"></a><a id="yaml-29"></a><a id="yaml-30"></a><a id="yaml-31"></a><a id="yaml-32"></a><a id="yaml-33"></a><a id="yaml-34"></a><a id="yaml-35"></a><a id="yaml-36"></a><a id="yaml-37"></a><a id="yaml-38"></a><a id="yaml-39"></a><a id="yaml-40"></a><a id="yaml-41"></a>

<a id="command-line-arguments"></a><a id="default-values"></a><a id="environment-variables"></a><a id="headless-mode"></a><a id="remote-configuration"></a><a id="sources"></a><a id="yaml"></a><a id="yaml-1"></a><a id="yaml-configuration-file"></a>

**[Configuration sources, overrides, remote editing and headless mode](reference/config-sources.md)**

<a id="application-directory-configuration"></a><a id="cache"></a><a id="collection-share-endpoints"></a><a id="directories"></a><a id="filters"></a><a id="incomplete-and-downloads"></a><a id="other-directory-configuration"></a><a id="permissions"></a><a id="remote-file-management"></a><a id="shares"></a><a id="yaml-2"></a><a id="yaml-3"></a><a id="yaml-4"></a>

**[Application data, downloads, shares and permissions](reference/config-storage.md)**

<a id="agents"></a><a id="controller"></a><a id="relay"></a>

**[Relay controller and agents](reference/config-relay.md)**

<a id="auto-replace-stuck-downloads"></a><a id="built-in-groups"></a><a id="example"></a><a id="global-slot-and-speed-limits"></a><a id="global-upload-limits"></a><a id="groups"></a><a id="limits-and-user-groups"></a><a id="managed-blacklist"></a><a id="user-blacklist"></a><a id="user-defined-groups"></a>

**[Limits, groups, queues and blacklists](reference/config-limits.md)**

<a id="auto-joining-rooms"></a><a id="buffers"></a><a id="chat-rooms-and-private-messaging"></a><a id="connection-options"></a><a id="diagnostic-level"></a><a id="distributed-network"></a><a id="listen-ip-address-and-port"></a><a id="native-interests"></a><a id="other"></a><a id="proxy"></a><a id="server-connection"></a><a id="server-mtu"></a><a id="soulseek-configuration"></a><a id="soulseek-mesh-rendezvous-and-capability-handshakes"></a><a id="timeouts"></a><a id="type-1-peer-distributed-and-file-transfer-obfuscation"></a><a id="username-and-password"></a><a id="yaml-10"></a><a id="yaml-11"></a><a id="yaml-12"></a><a id="yaml-13"></a><a id="yaml-5"></a><a id="yaml-6"></a><a id="yaml-7"></a><a id="yaml-8"></a><a id="yaml-9"></a>

**[Soulseek account, chat, listener and proxy](reference/config-soulseek.md)**

<a id="authentication"></a><a id="basic"></a><a id="https"></a><a id="web-configuration"></a>

**[Web access, HTTPS, login and API keys](reference/config-web.md)**

<a id="data-retention"></a><a id="download-exclusions"></a><a id="search-filters"></a>

**[Search filters, download exclusions and retention](reference/config-retention.md)**

<a id="chromaprint-and-acoustid"></a><a id="ftp"></a><a id="integrations"></a><a id="lidarr"></a><a id="pushbullet"></a><a id="scripts"></a><a id="system-defined"></a><a id="user-defined"></a><a id="webhooks"></a>

**[Webhooks, scripts, Lidarr and media services](reference/config-integrations.md)**

<a id="commands"></a><a id="development-flags"></a><a id="features"></a><a id="instance-name"></a><a id="legacy-virtual-soulfind-bridge"></a><a id="logging-options-and-configurable-loggers"></a><a id="metrics"></a><a id="other-configuration"></a><a id="public-dht-discovery"></a><a id="slskdn-experimental-feature-flags"></a><a id="virtualsoulfind-v2-bittorrent"></a>

**[Logging, metrics, feature flags and commands](reference/config-runtime.md)**
