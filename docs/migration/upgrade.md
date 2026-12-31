# Upgrade slskdN

<!-- manual-nav -->
[Manual](../README.md) · [Migrate from upstream slskd](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

1. Compare your running tag with the [published release notes](https://github.com/snapetech-org/slskdN/releases). [Unreleased changes](../CHANGELOG.md#unreleased) apply only when included in your build.
2. Before leaving older builds, set a unique `SLSKD_PASSWORD` or `web.authentication.password`. Remove conflicting values. Update Web UI integrations and leave the separate Soulseek account alone. [Recovery by version](../getting-started/login.md)
3. Check HTTP and HTTPS binding, public DHT policy and writable directories. [Stop and back up](backup.md) before changing binaries.
4. Replace the [archive](../installation/archives.md) in a fresh directory, or recreate the [container](../installation/compose.md) with the intended image and existing mounts. Review [Linux service conflicts](../installation/linux.md) for service installs.
5. Check migration logs, sign in locally, verify the Soulseek connection and check for pending restarts. Test an ordinary download before enabling automation. If anything fails, [roll back the matching software and data](backup.md#test-restoration-and-roll-back).

## Web login rollout after .362

The corrected daemon was tested locally at
[8bcfce549](https://github.com/snapetech-org/slskdN/commit/8bcfce549c40df662813620bda3352733730ed9a).
No corrected public release is established by these checks. Keep using a
unique persistent password. See the [login guide](../getting-started/login.md)
before upgrading.

| Channel | Completed | Still needed |
| --- | --- | --- |
| Linux x64 glibc archive | Three .362 profiles upgraded and restored on EndeavourOS and [Mint 21.3 and 22.3](../../packaging/linux/qualification-20261230.md#linux-mint-profile-upgrades-on-december-31). | Repeat on the signed or checksum-verified public replacement. |
| Linux x64 musl archive | Three .362 profiles upgraded and restored in Alpine 3.25.1. | Repeat on the public replacement. |
| GHCR Linux amd64 | Ran the .362 image’s daemon and a mounted local replacement in its Ubuntu 26.04.1 environment. All three profiles passed. | Replace the whole image and verify the published digest, startup settings and mounts. |
| Docker Hub, ARM64 images and derived catalogs | [Public .362 checks](../dev/container-install-362.json) cover the two amd64 registries. | Verify new images, catalog pins, persistent settings and rollback. |
| Linux arm64 glibc and macOS arm64 archives | [All three profiles](../dev/verification-362.md#native-checks-on-december-31) upgraded and restored on each platform. | Repeat with public replacements. |
| Windows and macOS x64 archives | [Previous asset inventory](../dev/verification-362.json). The launchers reported .362 under Wine and Rosetta respectively. | Run the upgrade and restoration on each native target. |
| Native packages and Flatpak | [Public listing review](../dev/package-listings.md) and [local Flatpak login](../dev/flatpak-362.json). | Verify corrected packages, service defaults and migrated profiles. |
| NAS, appliance and orchestrated deployments | [Channel-specific checks](../dev/slskdn-handoff.md). | Check real persistent volumes, service identities and integration access during replacement and rollback. |

### Repeat the Linux profile check

Use trusted, extracted, self-contained builds. On Linux with unprivileged
network namespaces, run from the repository root with the previous and
replacement executable paths. Keep both paths outside the application data
directory. Use the matching libc and architecture for both builds.

```sh
unshare -Urn sh -ec 'ip link set lo up
  python3 -B scripts/test-profile-upgrade.py "$1" "$2"' sh /path/to/old/slskd /path/to/new/slskd
```

The [fixture](../../scripts/test-profile-upgrade.py) refuses interfaces other
than loopback. It creates separate synthetic profiles with blank, legacy and
custom password settings. It starts the previous daemon, saves the stopped
profile, upgrades and restores the saved copy for the original binary. Each
start checks the listening socket and a read-only API integration. It
compares YAML bytes after shutdown. The replacement must reject the legacy
login, create a private recovery file for blank or legacy credentials and
accept the existing custom password. It never prints credentials. Blank
profiles on the previous build are setup fixtures without a password-login
claim. See the [local component record](../dev/linux-components-8bcfce549.json)
for the two local archive digests and dependency lists.
