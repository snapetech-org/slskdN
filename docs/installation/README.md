# Choose an installation

<!-- manual-nav -->
[Manual](../README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

Start with the [system requirements](../system_requirements.md). [Already using slskd?](../migration/README.md) Keep the original data and services separate until you have tested the replacement.

**Before first launch** prepare a [private Web UI login](../getting-started/login.md) and [choose public or local discovery](../networking/privacy.md). A release tag, a container tag and a package manager can represent different builds.

## Platform matrix

| Platform | Where to begin | Evidence and limitations |
| --- | --- | --- |
| Linux | [Standalone zip](archives.md) | .362 ships glibc x64, glibc arm64 and musl x64. |
| Linux systemd | [Installer verification, preview and trial](linux.md) | Requires a newer, attested installer. The .362 installer can replace slskd. |
| Windows | [Standalone zip](archives.md) | .362 ships x64. |
| macOS | [Standalone zip](archives.md) | .362 ships Intel and Apple silicon. |
| Containers | [Docker Run](../docker.md) or [Compose](compose.md) | Check the image tag and supported architecture before deployment. |
| NAS | [Unraid](../../packaging/unraid/README.md), [Synology](../../packaging/synology-spk/README.md), [TrueNAS SCALE](../../packaging/truenas-scale/charts/slskdn/README.md) | Repository templates and packaging instructions. Check catalog availability and host paths. |
| Other hosts | [Proxmox LXC](../../packaging/proxmox-lxc/README.md), [Helm](../../packaging/helm/slskdn/README.md), [YunoHost](../../packaging/yunohost/README.md), [Cloudron](../../packaging/cloudron/README.md), [StartOS](../../packaging/startos/README.md), [Co-op Cloud](../../packaging/coop-cloud/slskdn/README.md) | Review each package’s deployment assumptions and maintenance status. |
| Source | [Build instructions](../build.md) | The source tree can be ahead of all released builds. |

## Package managers

Publication varies by channel. Check the publisher, version, conflicts and dependencies in your package manager before installing. A recipe in the repository alone does not establish that a package is available.

- Linux recipes include [AUR](../../packaging/aur/README.md), [Flatpak](../../packaging/flatpak/README.md), [Snap](../../packaging/snap/), [Debian](../../packaging/debian/) and [RPM](../../packaging/rpm/). Back up before resolving any upstream package conflict.
- Ubuntu 22.04 amd64 users should avoid the [PPA](https://launchpad.net/~keefshape/+archive/ubuntu/slskdn) build `2026121619.slskdn.362-1ppa202612162107~jammy`. It lacks the bundled runtime on a clean system. On December 30 the same PPA had no Ubuntu 24.04 (Noble) index. Use the [glibc archive](archives.md) on either release until a corrected package passes fresh installation.
- Windows has [WinGet](../../packaging/winget/) and [Chocolatey](../../packaging/chocolatey/) manifests. macOS has a [Homebrew formula](../../packaging/homebrew/Formula/slskdn.rb). Prefer the archive if you cannot verify a published package.
- [Nix flake](../../flake.nix) and [Fedora COPR](https://copr.fedorainfracloud.org/coprs/slskdn/slskdn/) are separate channels. Check the available revision before choosing a package.
- If a Homebrew download fails, compare the tag in the [tap formula](https://github.com/snapetech-org/homebrew-slskdn/blob/main/Formula/slskdn.rb) with the [published asset](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362). The .362 tag starts with `v`. If the formula omits it, use the [standalone archive](archives.md).
- For other app catalogs see [self-hosting templates](../../packaging/catalogs/README.md).

Continue to [first run](../getting-started.md#first-run).
