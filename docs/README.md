<a href="../README.md"><img align="right" src="assets/brand/slskdn-neon.png" width="150" alt="slskdN"></a>

# slskdN manual

[Project overview](../README.md) · [Find a task](index.md#find-a-task) · [A–Z](index.md#manual-and-reference) · [Features](FEATURES.md) · [Settings](config.md) · [FAQ](user-guide/faq.md) · [Search offline](project/manual.md)

These guides track `main`. For a published build, compare [release notes](https://github.com/snapetech-org/slskdN/releases) with [unreleased changes](CHANGELOG.md#unreleased). Use the [feature inventory](../FEATURE_INVENTORY.md) to check maturity.

<a id="-quick-start"></a><a id="documentation-index"></a>

## Start here

| I want to… | First step | Next |
| --- | --- | --- |
| Install a new server | [Choose a platform](installation/README.md) | [First login and download](getting-started.md) |
| Run a container | [Docker Run](docker.md) or [Compose](installation/compose.md) | [Permissions](docker-download-permissions.md) |
| Switch from slskd | [Compare workflows](project/comparison.md) | [Trial](migration/trial.md) or [migration](migration/README.md) |
| Upgrade safely | [Backup and restore](migration/backup.md) | [Upgrade](migration/upgrade.md) |
| Recover access | [Web UI password](getting-started/login.md) | [OIDC](oidc-authentication.md) |
| Control what leaves the server | [Network exposure](networking/privacy.md) | [Disable public DHT](runtime-feature-gating.md#dht-controls) or [reduce extensions](networking/soulseek-only.md) |
| Fix a problem | [Find a symptom](troubleshooting.md) | [Report a bug](troubleshooting.md#getting-additional-help) or [report privately](../SECURITY.md) |

<a id="-user-guides"></a>

## Use the application

- **[Getting started](getting-started/README.md)** — [visual tour](user-guide/tour.md), [first run](getting-started.md#first-run) and basic setup.
- **[User manual](user-guide/README.md)** — [search and browse](user-guide/search.md), [saved filters](user-guide/search.md#save-a-filter), [transfers](transfer-operations.md), [destinations](user-guide/destinations.md) and [dashboard](dashboard.md).
- **[Discovery](discovery/README.md)** — [SongID and the graph](songid-discovery.md), [recommendations](soulseek-native-discovery.md) and discographies.
- **[Automation](automation/README.md)** — [Wishlist](wishlist.md), [Lidarr](lidarr-integration.md), [jobs](automation/jobs.md) and [transfer recovery](automation/recovery.md).
- **[Music and playback](media/README.md)** — [collections](media/collections.md), [player](media/player.md) and [listening parties](listening-party.md).
- **[Community](community/README.md)** — [rooms and pods](pods-and-rooms.md), identity and federation.

<a id="-additional-resources"></a><a id="security"></a>

## Operate a server

[System administration](administration/README.md) · [Networking and VPN](networking/README.md) · [Security](security/README.md) · [Troubleshooting by topic](troubleshooting/README.md) · [Integrations](integrations/README.md)

[Configuration reference](reference/README.md) · [CLI and environment](reference/options.md) · [HTTP API](api-documentation.md) · [Glossary](reference/glossary.md)

<a id="-design-documents"></a><a id="-development-documentation"></a><a id="-implementation-guides"></a><a id="core-features"></a>

## Project and engineering

[Project background](project/README.md) · [Build and contribute](dev/README.md) · [Architecture](architecture/README.md) · [Implementation status](status.md) · [Changelog by version](project/versions.md) · [Licence](../LICENSE)

[Archived records](archive/) preserve earlier work. Use current guides for deployment.

## Acknowledgments

slskdN is an unofficial fork of [slskd](https://github.com/slskd/slskd). See [NOTICE](../NOTICE) for attribution.
