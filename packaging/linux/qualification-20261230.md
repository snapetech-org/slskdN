# Linux package checks on December 30, 2026

These results apply to the x86-64 glibc archive from [release .362](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) and the [Flatpak manifest at d5803a6f1](https://github.com/snapetech-org/slskdN/blob/d5803a6f1/packaging/flatpak/tech.snape.slskdN.yml). The archive SHA-256 was `6b3093b6fdfdc6ca31dba18d02858b4be5c3ce80a2370104980b27d99c307e4a`. Newer daemon builds need their own checks.

## Native Flatpak

The native host ran EndeavourOS x86-64, Flatpak 1.18.6 and the Freedesktop 25.08 SDK and platform. The [build script](../flatpak/build.sh) produced an 89,712,040-byte bundle. The temporary user installation reported commit `272a34e33e90b0a60efe3d76e897bdf6f782e67b51289007b57b02084383bc2e`. Two temporary homes used separate app data and test accounts. Public discovery was disabled. The Soulfind container used the [journey harness image](../../scripts/test-core-soulseek-journeys.sh) on loopback.

| Check | Observed result |
| --- | --- |
| Fresh installation | The sandbox resolved the translated Downloads and Music directories to `Téléchargements` and `Musique`. The client signed in with no shares. |
| Manual migration | A synthetic server profile was copied from `io.github.slskd.slskdn/config/slskdn/slskd.yml` to the matching location under `tech.snape.slskdN` in the temporary home's `.var/app`. The host signed in, scanned the test share and served the file. Both configuration hashes stayed unchanged. |
| Library permissions | A shell inside the sandbox failed to append to a host-writable test file with a read-only filesystem error. Its contents still matched after the transfer. |
| Overrides | A writable Music override for the old ID gave the new ID no write access. An explicit writable grant for the new ID made the test file writable. Removing that grant restored read-only access. |
| Transfer | The client browsed the host, queued the generated file with HTTP 201 and verified all 165,403 bytes in `Téléchargements/slskdn`. |
| Application restart | The client daemon exited, its listening port closed, and a new daemon PID served a fresh successful login. The saved file still matched byte for byte. |

To repeat the check, follow the [installation and migration instructions](../flatpak/README.md) with disposable homes, unique accounts and a loopback test server. Verify the effective permissions from inside the sandbox. Check the actual daemon process and listener before starting a second instance. A launcher can exit while the daemon remains alive. Change overrides only in the disposable profile. This exercise covered manual configuration migration. It did not import a historical library database or install an old binary.

## Self-contained launch

Each container ran the installed bundle's unmodified `files/lib/slskdn/slskd` payload from a read-only mount as UID 10001 with no external network, no capabilities, no system `dotnet` command and a temporary writable profile. The runtime configuration lists .NET and ASP.NET Core 11.0.1. Each running process mapped `/release/libcoreclr.so` from the payload.

| Container userspace | New profile | Same profile after restart | Resident memory at first health check |
| --- | ---: | ---: | ---: |
| Ubuntu 22.04.5 | 1,911 ms | 1,962 ms | 277,840 KiB |
| Ubuntu 24.04.5 | 3,090 ms | 3,626 ms | 267,820 KiB |
| Debian 12 | 3,557 ms | 2,359 ms | 285,544 KiB |
| Debian 13 | 1,909 ms | 1,753 ms | 277,228 KiB |

Times cover process launch through the first HTTP 200 from `/health` over loopback, sampled about every 100 ms. Each cell represents one observation. The server had peer connections and version checks disabled. These numbers establish startup on the tested images only.

The first three images used Microsoft's native dependency packages from `mcr.microsoft.com/dotnet/runtime-deps`. The tag prefix identifies the base image, while the application loaded its own .NET 11 runtime.

| Image | Digest (SHA-256) |
| --- | --- |
| 8.0-jammy | `01e4e9b15b57a2e8012a872dfe52ca333e0ee8a18e5a9bbd16830c86b0b232b0` |
| 8.0-noble | `7745316518f2abec3e133889558c2e8d4b616d3ca138db4c5b8c0914a0af3919` |
| 8.0-bookworm-slim | `54c5e25d41d6df433e520750bacfa4eed1f664140cd36b37c189dd6c6df33d79` |
| debian:13-slim before installing libicu76, libssl3t64, libgssapi-krb5-2 and zlib1g | `faa19aad47c2bab02ff384beff2e98af8a452d6a089015a639b502e123d48979` |

## Runtime updates

Flatpak uses the bundled runtime. To ship a runtime fix, the release maintainer must rebuild the archive with patched runtime files, update the manifest pin and publish a new bundle. Operators must install the updated build. A host .NET package update leaves the files inside that bundle unchanged.

The [Linux installer](install-from-release.sh) still provisions ASP.NET Core and invokes the system `dotnet` host. This run left its package sources intact. Before removing that dependency, verify upgrades and rollback of existing services, confirm which runtime the installed service loads, repeat on Mint and the other shipped architectures, and document who will deliver runtime patches for each supported release.
