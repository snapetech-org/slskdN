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

The [pinned glibc x64 transfer](../../docs/dev/archive-transfer-linux-x64-362.json) matched the paths, device numbers and inodes of mapped libcoreclr.so and libhostpolicy.so to the extracted archives. The .362 runtime configuration declares .NET and ASP.NET Core 11.0.1. These checks identify the runtime files used during the transfer. They do not establish whether a version has current security fixes.

For self-contained Linux archives, the release maintainer must rebuild and republish after runtime fixes. Operators must replace the archive and restart the application. Keep the previous release with an offline copy of its matching profile for recovery. Continue to patch native dependencies and the system host through the distribution package manager.

The [Linux installer](install-from-release.sh) still provisions ASP.NET Core and invokes the system `dotnet` host. This run left its package sources intact. Before removing that dependency, verify upgrades and rollback of existing services, confirm which runtime the installed service loads, repeat service tests on Mint and the other shipped architectures, and document who will deliver runtime patches for each supported release.

## Installer upgrades and recovery

On December 30, 2026 (Regina), four disposable x86-64 containers passed the following checks with the [APT changes](https://github.com/snapetech-org/slskdN/commit/48b6c64a0) and [standalone installer changes](https://github.com/snapetech-org/slskdN/commit/68a12309c).

| Base | Initial profile | Image digest (SHA-256) |
| --- | --- | --- |
| debian:12 | Upstream fixture | `b67460dbc208490b4a9bc304fbf64bdbba683ac535343686e2fe5639eeffd9e6` |
| debian:13 | Clean | `db311a288aef4e4e0a3c2c1de9a948150774c7a16ac449fc117c899faff8902c` |
| ubuntu:22.04 | Upstream fixture | `f8094bc50f643efc04935a4bc01e4050c7e117cfaefc6653c8215aa876f7762f` |
| ubuntu:24.04 | Clean | `541f4bc68ba6724c7bbf055e3f8e9fd1be134f690a5521a22e7904249ed82f09` |

1. Apply the runtime installer before and after the change. Check the Debian Microsoft feed or Ubuntu backports source and verify the administrator source and keyring against their original checksums. All four reported ASP.NET Core 11.0.1 and unchanged administrator files. [APT upgrade script](../../scripts/test-apt-upgrade.sh) covers this sequence. Mint mapping and mixed files were checked separately with [fixtures](../../scripts/test-linux-installer-dotnet-source.sh).
2. Disconnect external networking. Supply the published glibc x64 ZIP and checksum list from local storage. For the upstream fixture, preview and refuse replacement without opt-in. Verify the old unit, history and configuration hashes before and after an isolated trial. Run the trial command as its separate account, then explicitly migrate. On both profiles run the generated service command with the version flag as its service user after installing .361 and upgrading to .362.
3. Reinstall .361, log in with generated credentials and create real application databases. Stop the process. Interrupt the .362 installation with TERM after service stop, binary replacement, VPN helper installation, directory setup, configuration permissions and unit replacement. Each of the 24 interruptions returned 143. Compare sorted file hashes, owners and modes including configuration, databases, unit files, helper, application and read-only share, and check the helper link target. All matched. The service harness recorded restoration of the previously active state.
4. Run the restored .361 service command as its account, authenticate and browse a second peer. Download 262,144 random bytes and compare with the source. Repeat after installing .362 with the Proxmox script. All eight transfers matched. Both the system dotnet command on .361 and the direct launcher on .362 mapped `/opt/slskdn/libcoreclr.so`. Use a private loopback namespace for each pair with `ghcr.io/soulfind-dev/soulfind@sha256:82e3a88bd4c48ddf149bd2c3485c1586af5044e28a67969b934a29e34aca6228`.

The service harness simulated systemctl, reused installed dependencies and substituted local downloads. The daemon and peer traffic were real. This does not exercise systemd as PID 1, native Proxmox, native Mint, power loss or recovery from a later schema migration. The guarded installer remains unreleased. Run `bash scripts/check-linux-installer-safety.sh` for the offline regression tests.

## Active transfer migration

The [recovery build](https://github.com/snapetech-org/slskdN/commit/07f2db893) was published locally as a self-contained Linux x64 backend. The fixture supplied .362 Web assets and drove the API. It used the same four isolated systems and loopback peers as the installer checks. This is local packaging evidence. No public candidate was issued.

| System | Source profile | Saved length and verified resume offset |
| --- | --- | ---: |
| Debian 12 | upstream 0.26.2 | 209,712 |
| Debian 13 | fork .362 | 262,140 |
| Ubuntu 22.04 | upstream 0.26.2 | 157,284 |
| Ubuntu 24.04 | fork .362 | 209,712 |

1. Use random credentials and a private peer serving a generated 8 MiB file. Stop the receiver mid-transfer. Save the stopped profile with its single active row and partial. The upstream Linux x64 ZIP digest was `53102e91e0123f62d17627d5e02a24d9dcd08a165e75182c0f1d76d087510f37`. The fork digest was `6b3093b6fdfdc6ca31dba18d02858b4be5c3ce80a2370104980b27d99c307e4a`.
2. Upgrade a copy of each profile. The upstream schema lacked StartOffset. The first run downloaded from zero on these profiles because upstream included a peer directory. Keep the original stopped copy and the SQLite backups. Restore the stopped copy at the original path and use the original executable. Each rollback completed the exact source file.
3. Exercise the pending marker with the original four upstream databases. Withhold the second backup after staging the set. Restore stopped with the marker intact. Return the missing backup and restart. Both systems restored the whole set and applied 18 migrations. The fork already had the offset column.
4. Repeat migration from each saved profile with the corrected backend. Compare the old row ID, original bytes, retry offset, successful byte count, file contents, pre-migration upstream row and SQLite integrity. All four final runs retained one interrupted row and one successful retry. Each completed file matched all 8,388,608 bytes. The [fixture verifier](../../scripts/check-transfer-migration.py) takes the stopped original, upgraded and rollback profile directories followed by the source file. It expects the fixture's downloads and incomplete directories inside the profile.

The migration and download test selection passed 123 tests with no skips. Run `dotnet test tests/slskd.Tests.Unit -c Release --filter 'FullyQualifiedName~Migration|FullyQualifiedName~Transfers.Downloads'`.

## Ubuntu and Fedora packaging

These tests used the x86-64 .362 application ZIP identified above with
updated packaging. The local builds were unsigned and never published.
They do not qualify a newer daemon, a live init manager or a public feed.

### Public package checks

The [Launchpad record](https://api.launchpad.net/1.0/~keefshape/+archive/ubuntu/slskdn)
identified the owner as `keefshape` and the archive signing fingerprint as
`6B9FD538B227D626B25B962DFDE8A7CB0BA791D6`. The [isolated APT check](../smoke/ppa.sh)
accepted the Jammy index with that fingerprint and rejected the same
index with a different fingerprint. The Jammy DEB had SHA-256
`aa8c0db4c954aee1fc5b75cc135d942295c153cd63c972ee3ef71c2f500eab2c`.
The package lacked `libhostfxr.so`. Its generated post-install script also
enabled and started the daemon and VPN units on systemd hosts. The Noble
Release request returned HTTP 404. Neither package passed preflight.

### Local builds

The PPA workflows create an original tarball before adding Debian files
and use a revision such as `-1ppa202612162107~jammy`. Current dpkg-source
rejected that revision with the native format. The quilt format uses the
original tarball directly. The [offline regression](../../scripts/test-ppa-payload.sh)
recreates both source directory layouts, extracts the source packages and
compares the runtime files byte for byte.

On Fedora 44, RPM recorded a dependency on `liblttng-ust.so.1`. A bare
RPM install failed until DNF resolved that dependency from Fedora. The
RPM prompt showed the discovery opt-out, VPN limitation and password
instructions before the start command. The daemon reported the expected
version, reached readiness and accepted a synthetic login on loopback
under the service account. Its process mapped the bundled runtime.
Removal preserved the edited configuration in `slskd.yml.rpmsave`.
The local RPM SHA-256 was
`cd99f5132cd37e2567653db353f08425e13020f882b347b803a909b038443546`.

### Ubuntu installation and upgrade

The [offline installation check](../../scripts/test-ubuntu-deb.sh) used
fresh amd64 containers with the matching ICU package. Both builds used
`2026121619.slskdn.362-1ppa202612302155` with the corresponding series
suffix. Each was built after extracting its local source package.

| Series | Local DEB SHA-256 | Cases |
| --- | --- | --- |
| Jammy | `501061fc820ced4d2543a82ad7360b7a46e97fabb701f7a9b1d0b0df3404479c` | Fresh install and upgrade from the signed archive's broken .362 package |
| Noble | `e95670786b39ccd705dfcc26a0cf9e6eaab9c95d0ca7a293d00c67a8463c9257` | Fresh install |

All three cases preserved enabled-unit links and showed the discovery
choices. The service account reported the requested version, served
readiness and accepted a synthetic first login over loopback. Its process
mapped `/usr/lib/slskd/libcoreclr.so` without a system dotnet installation.
The configuration was mode 0600. Reinstallation and removal preserved
the modified configuration hash. The upgrade also retained an operator
edit made before installing the replacement. A recorder verified that the
removal hook requests a stop for the daemon and packaged VPN units only
on removal. No real systemd process was running.

The upgrade changed packaging around the same application version. A
future application release still needs version-to-version migration
checks, independent public installs and real service-manager coverage.

## Linux Mint profile upgrades on December 31

These tests used both supported Mint bases on x86-64. The
[profile test](../../scripts/test-profile-upgrade.py) launched a checksum-verified
.362 archive, a local self-contained build from
[c5b22cfc2](https://github.com/snapetech-org/slskdN/commit/c5b22cfc2962c8966caa71cb972cf4c51107237a)
with .362 web assets, then .362 with the restored offline profile. The custom,
legacy and blank-password cases passed on each system. All 18 starts checked
loopback, API key access and unchanged YAML. The process maps matched the
expected paths, device numbers and inodes for libcoreclr and libhostpolicy.
The guests had no system dotnet command.

| Mint Xfce | Kernel | Custom (ms) | Legacy (ms) | Blank (ms) |
| --- | --- | --- | --- | --- |
| 21.3 Virginia | 5.15.0-91 | 3650 / 2440 / 2161 | 2519 / 2374 / 2408 | 2171 / 2219 / 2128 |
| 22.3 Zena | 6.14.0-37 | 4131 / 2464 / 2601 | 2693 / 2354 / 2358 | 2141 / 2208 / 2318 |

Each cell gives baseline, replacement and restoration times to the first
successful authentication-enabled response, polled every 200 ms. These
single observations establish startup behavior only.

The [Mint verification procedure](https://linuxmint-installation-guide.readthedocs.io/en/latest/verify.html)
confirmed the signed checksums for the Xfce 64-bit ISOs. KVM booted the
distribution kernels and initramfs with a disposable test entry point,
four CPUs, 4 GiB RAM and no network adapter. Each guest used the ISO's
SquashFS with a RAM overlay, read-only test media and the nobody account.
Inside each guest, enable loopback and run
`python3 -B test-profile-upgrade.py old/slskd new/slskd` from the test media.

| Input | SHA-256 |
| --- | --- |
| Mint 21.3 ISO | `b284afcc298cc6f5da6ab4d483318c453b2074485974b71b16fdfc7256527cb1` |
| Mint 22.3 ISO | `45a835b5dddaf40e84d776549e0b19b3fbd49673b6cc6434ebddbfcd217df776` |
| .362 slskd.dll | `48f9033cd71907df4059da17c8f6c7b3a4f4005f624d9fa8e6e14402377284f0` |
| Replacement slskd.dll | `9adcfba2b4ed66cac5385105ba8e52e567905e134d3747790acef971f73d5d84` |

The Linux installer retains its system runtime and feeds. Operators patch
that runtime through APT. Archive installs require a patched build from
the release maintainer. These checks cover the archive path. A migration
of existing systemd services would still need independent service and
rollback testing on each architecture before removing a feed.
