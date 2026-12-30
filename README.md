<h1 align="center">slskdN</h1>
<p align="center"><strong>A web interface and daemon for Soulseek file sharing</strong></p>
<p align="center">
  <a href="https://github.com/snapetech-org/slskdN/releases">Releases</a> ·
  <a href="https://github.com/snapetech-org/slskdN/issues">Issues</a> ·
  <a href="https://discord.gg/5PyXBfvS6T">Community</a>
</p>

slskdN is an unofficial fork of [slskd](https://github.com/slskd/slskd). It
provides a web UI, REST API, and Soulseek client. It also includes extended
search, automation, media, and networking features at different levels of
maturity.

> **Check feature maturity before relying on an extension.** The
> [feature inventory](FEATURE_INVENTORY.md) is the canonical per-feature
> status. [Implementation status](docs/status.md) summarizes the main groups.
> Experimental features are not guaranteed stable, and feature gates have
> feature-specific defaults.

For local MCP access, see the [SnapeTech MCP integration guide](docs/integrations/snapetech-mcp.md). This is separate from slskdN's Moderation / Control Plane (MCP) documentation.

**Public peer discovery is on by default.** slskdN uses the public BitTorrent
DHT to find mesh peers. Other peers can learn your public IP address and port.
File transfers use separate connections. You can [turn off public discovery](docs/runtime-feature-gating.md#dht-controls)
and keep using Soulseek search and transfers.

## Get started

- [Install and configure slskdN](docs/getting-started.md)
- [Configuration reference](docs/config.md)
- [Docker deployment](docs/docker.md)
- [Troubleshooting](docs/troubleshooting.md)
- [OIDC authentication setup and recovery](docs/oidc-authentication.md) · [shared provider catalog](https://github.com/snapetech-org/seerrng/blob/main/docs/maintainers/oidc-provider-catalog.md)
- [Build from source](docs/build.md)

**Before upgrading**, read the [unreleased changes](docs/CHANGELOG.md#unreleased)
and [first login instructions](docs/getting-started.md#first-run). Set a unique
Web UI password before starting the daemon. Current source builds generate a
temporary password when the old default is used. Keep the UI private and mount
existing libraries read-only with separate writable download directories.

### Install the latest stable release on Linux

**Already running slskd?** The standard Linux installer targets
`slskd.service`, `/etc/slskd` and `/var/lib/slskd`. It stops before changing an
unrecognized installation unless you explicitly set
`SLSKDN_MIGRATE_FROM_SLSKD=1`; back up the service, configuration and data
before choosing that migration. For a separate trial, use the installer’s
isolated profile below. Its preview prints the
service, account, config/data paths and ports before any files or packages are
changed. The isolated trial does not stop or replace `slskd.service`, reuse its
configuration or data, or install the optional system-wide VPN helper. Use a
separate Soulseek login if the existing instance is currently connected.
The installers on `main` stop before migrating unrecognized installations unless
you set `SLSKDN_MIGRATE_FROM_SLSKD=1`. Older release installers may skip that check.
New release assets are attested by the guarded `Build on Tag` workflow. These
commands select the latest release, download the installer and checksum list,
verify the installer against the workflow attestation and then check its
release checksum before running it. If the release has no attestation, stop
here. The older `.362` installer predates these checks and the isolated trial.

```bash
set -euo pipefail
RELEASE_TAG="$(gh release view --repo snapetech-org/slskdN --json tagName --jq .tagName)"
gh release download "$RELEASE_TAG" \
  --repo snapetech-org/slskdN \
  --pattern install-linux-release.sh \
  --pattern SHA256SUMS.txt
gh attestation verify ./install-linux-release.sh \
  --repo snapetech-org/slskdN \
  --source-ref refs/heads/main \
  --signer-workflow snapetech-org/slskdN/.github/workflows/build-on-tag.yml
awk '$2 == "install-linux-release.sh" { print; n++ } END { if (n != 1) exit 1 }' SHA256SUMS.txt |
  sha256sum --check --strict -
bash ./install-linux-release.sh --preview --isolated-trial
```

Check the paths printed above. For a separate trial, install that same profile
in the shell where verification succeeded.

```bash
sudo env SLSKDN_VERSION="$RELEASE_TAG" bash ./install-linux-release.sh --isolated-trial
```

The trial uses `slskdn-trial.service`, the `slskdn-trial` account,
`/opt/slskdn-trial`, `/etc/slskdn-trial`, `/var/lib/slskdn-trial`, Web UI port
5032 and Soulseek/shared DHT port 50310 by default. The service is installed
but not started. Set its persistent Web UI password and Soulseek credentials,
then start it with `sudo systemctl enable --now slskdn-trial.service`. The
.NET runtime and prerequisites are system-wide package changes even in trial
mode.

For a standard installation, skip the trial installation command. Back up your
existing configuration and data, then review the standard paths before proceeding.

```bash
bash ./install-linux-release.sh --preview
sudo env SLSKDN_VERSION="$RELEASE_TAG" bash ./install-linux-release.sh
```

Releases published before this workflow change do not have an attestation and
will fail the verification command. Do not run those installer assets based
only on a checksum file downloaded from the same release.

The installer configures the system service. See the [setup guide](docs/getting-started.md)
for configuration and first-login steps.

## Use the main workflows
See the [UI localization roadmap](docs/localization-roadmap.md) for supported languages, translated workflows, and remaining gaps.


- [Dashboard](docs/dashboard.md) — review successful transfers from the last
  seven days and open the corresponding download or upload list.
- [Search and discovery](docs/soulseek-native-discovery.md) — search peers and
  review optional discovery tools.
- [Browse and download](docs/advanced-features.md) — select files and folders,
  choose a destination, and follow transfer progress. [Transfer Operations](docs/transfer-operations.md)
  explains path templates, file-name collisions, permissions, request history
  retention, API timestamp format, and paging through long transfer lists.
- [Wishlist and Lidarr](docs/lidarr-integration.md) — configure background
  acquisition workflows and their safeguards.
- [Messages, rooms, and pods](docs/pods-and-rooms.md) — review the distinct
  Soulseek and mesh messaging surfaces.
- [Player and listening parties](docs/listening-party.md) — configure local
  playback and optional shared listening.
- [System settings](docs/system-surfaces.md) — manage policies, integrations,
  metrics, diagnostics, and local experience preferences.

## Feature maturity

The stable baseline is slskd-compatible daemon behavior, the Web UI and REST
API, and standard single-source Soulseek transfers. The project also ships
experimental features; their maturity, gates, tests, and smoke coverage vary.
Consult the inventory and feature-specific guide before enabling an extension.

DHT rendezvous, mesh networking, pods, federation, VirtualSoulfind, and
multi-source downloads are distinct experimental systems. Their presence in
the UI, API, configuration, or documentation does not mean they are enabled,
interoperable, or suitable for production in every setup.

## Roadmap-only security claims

Some proposed security systems remain design-only. See the separate documents
for [implemented security controls](docs/security/implemented-security.md),
the [security roadmap](docs/security/security-roadmap.md), and
[security non-goals](docs/security/security-non-goals.md).

`HashFromAudioFileEnabled` is unavailable in this build; enabling it causes
startup validation to fail. Runtime SongID capabilities are reported by the
application and may differ with configuration and installed tools.

## Project status and contribution

Maintainers can commit directly to `main`. Use [the commit history](https://github.com/snapetech-org/slskdN/commits/main/),
[security checks](https://github.com/snapetech-org/slskdN/actions/workflows/security-audit.yml)
and [release notes](https://github.com/snapetech-org/slskdN/releases) to review
an upgrade. A green automated run covers the scenarios it exercised. See
[how bug reports are verified](docs/dev/bugfix-verification-checklist.md).

- [Feature inventory](FEATURE_INVENTORY.md) — canonical maturity and coverage
  table.
- [Implementation status](docs/status.md) — user- and contributor-facing
  summary.
- [Feature overview](docs/FEATURES.md) — detailed capability descriptions.
- [Contributing](CONTRIBUTING.md) — development and contribution guidance.
- [API documentation](docs/api-documentation.md) — HTTP API reference.

slskdN is an unofficial fork. See [what slskd would need before it could
retire](docs/FORK_RETIREMENT.md). The separate [slskr project](https://github.com/snapetech/slskr)
is a Rust implementation; consult that repository for its own status and
compatibility claims.

- Support maintenance: [Ko-fi](https://ko-fi.com/snapetech).

## Acknowledgments

slskdN is an unofficial fork of slskd. See [NOTICE](NOTICE) for attribution,
project relationship, and license information.

## License

GNU Affero General Public License v3.0. See [LICENSE](LICENSE).

## Local security scanning

Run `./scripts/security-scan-local.sh` for local Semgrep CE and the Trivy scanners that fit this repository. The installed pre-commit hook runs Semgrep on staged source/config files only; Trivy runs on demand or in CI. This public repository also runs Semgrep CE in GitHub Actions on changes and weekly. See [security-scanning.md](docs/security-scanning.md). Use `./scripts/update-security-tools.sh` to refresh local scanner data and the Trivy database.
