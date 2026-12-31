# Package Smoke Validation

`packaging/smoke/package-smoke` validates post-release package channels by installing from the public channel and writing evidence:

```bash
packaging/smoke/package-smoke slskdn container-ghcr 2026042900-slskdn.202 --require-install
```

The driver emits `evidence.json`, `junit.xml`, and logs under `artifacts/package-smoke/`.
The manual GitHub workflow requires install, first login and removal for both
container channels. For a GitHub archive it requires the exact platform's
launcher version and a matching entry in the release's `SHA256SUMS.txt`; an
extracted archive is reported as a metadata check, not an installed package.
Container checks run on a disposable internal Docker network with no
published ports. The driver verifies the version and starts the same image
ID with a one-run password. It checks HTTP 200 on `/health/ready` and a
successful local session without logging the token. To pin a container,
pass `--registry-tag sha256:…` with the complete pull digest.

Read `stages` in the JSON before making any support claim. Each of metadata,
build, install, first login, upgrade, transfer, uninstall and privacy reports
`passed`, `failed` or `not-run`. The top-level status covers only the
requested smoke depth. A successful uninstall means the cleanup commands
completed. Verify persistent data separately. A failed cleanup fails the
run. Helm uses a newly created namespace and Secret and will not reuse an
existing namespace. Run `bash scripts/test-package-smoke-stages.sh` for
offline checks of metadata, namespace collisions, cleanup and bad pins.

Use `--require-install` when assessing installation support. The command
fails unless the version matches, installation and first login succeed,
and cleanup confirms removal. Only this mode sets `install_verified` to
true. For other claims, repeat `--require-stage` with each required stage.
An unattempted stage fails the request and remains `not-run` in the receipt.
For example, use `--require-stage first_login --require-stage transfer`
when checking a pinned archive transfer. Running a metadata check without
a requirement only verifies the metadata.

[Both .362 registry checks](../../docs/dev/container-install-362.json)
passed `--require-install` on Linux amd64 using anonymous pulls by digest.
The container is the installed unit in this check. Transfer and upgrade
have [separate evidence](#container-transfers-and-upgrades).

Other channels in the driver still need a dedicated runner and post-install
acceptance path. A metadata parse or successful `--version` command does not
count as a full install or service smoke test.

Channels currently wired: `github-archive`, `container-ghcr`, `container-dockerhub`, `aur`, `aur-bin`, `copr`, `ppa`, `snap`, `chocolatey`, `winget`, `homebrew`, `nix`, `flatpak`, `helm`, `unraid`, `proxmox-lxc`, and `synology-spk`.

## Local candidate archive checks

The optional `local-archive` channel reads a ZIP from a local directory and
requires its SHA-256 before running the version check. It is for unpublished
candidate rehearsal. The release evidence parser does not accept this channel
as a public package receipt.

`PACKAGE_SMOKE_PROFILES=1` requires distinct, pinned current and previous
archives and runs custom, legacy and blank password upgrade, login, integration,
loopback and rollback cases. `PACKAGE_SMOKE_ARCHIVE_TRANSFER=1` runs the
two-peer file transfer and upgrade. `PACKAGE_SMOKE_CONTAINER_PRIVACY=1`
runs the bind and volume non-owner read matrix against a native Linux glibc
x64 ZIP. Each mode writes an explicit pass or not-run value to the JSON receipt.
A failed check exits with a failed receipt. Require the stages that support
the claim in the command line.

For a disposable Linux x64 checkout with the candidate ZIP, use the recorded
digest for that exact ZIP and the independently verified .362 digest:

```bash
export PACKAGE_SMOKE_LOCAL_DIR="$PWD/artifacts/candidate"
export PACKAGE_SMOKE_ARCHIVE_SHA256="<candidate ZIP SHA-256>"
export PACKAGE_SMOKE_PREVIOUS_TAG=v2026121619-slskdn.362
export PACKAGE_SMOKE_PREVIOUS_SHA256="<published .362 ZIP SHA-256>"
export PACKAGE_SMOKE_PROFILES=1
export PACKAGE_SMOKE_ARCHIVE_TRANSFER=1
export PACKAGE_SMOKE_CONTAINER_PRIVACY=1
packaging/smoke/package-smoke slskdn local-archive vYYYYMMDDHH-slskdn.N \
  --require-stage first_login --require-stage upgrade \
  --require-stage transfer --require-stage privacy
```

The profile fixture needs an unprivileged account and an isolated loopback
network. Container privacy also needs Docker. A successful local rehearsal
cannot establish publication, provenance, signing or native Windows and
macOS results.

## Public release 2026121619-slskdn.362

On 2026-12-30 all 11 files matched the release checksum list. The
[verification manifest](../../docs/dev/verification-362.json) records source,
digests, commands and test depth. The six ZIPs contain the expected launcher
at the root. Use `./slskd --version` on Linux and macOS or
`.\slskd.exe --version` in Windows PowerShell. All six [.362 launchers](../../docs/dev/verification-362.md#native-checks-on-december-31)
reported the expected version. Windows x64 ran under Wine and macOS x64
under Rosetta. The [local rehearsal](../../docs/dev/slskdn-handoff.md#six-archive-rehearsal)
repeated all six checks. These results verify launcher names and versions.
Release promotion still requires native receipts for every target.

Both amd64 container pulls reported the same digest
and passed readiness. This release predates the new installer checks.
The published Jammy package has missing native libraries. The Docker Hub [catalog check](../catalogs/README.md#catalog-isolation-check-on-2026-12-30)
verified login with explicit credentials.

### Linux archive transfer and profile upgrade

The [glibc x64 receipt](../../docs/dev/archive-transfer-linux-x64-362.json)
covers two fresh .362 peers, login, browsing, a random 2 MiB download and
byte comparison. A second pair ran .361. After that download the .362
launcher reopened the receiver profile. Login, the completed transfer ID,
status and contents all survived. Only the extracted application was
replaced. Package installation, removal and downgrades have separate tests.

Run from the checkout on a disposable native Linux host as a non-root user
with user namespaces, mount support, iproute2, util-linux, jq, Helm, Python
and PyYAML. Put the Soulfind binary from the [pinned fixture](../../scripts/test-core-soulseek-journeys.sh)
on PATH. Use trusted pins for both versions. The harness downloads the
archives before running peers in a loopback-only namespace. Omit both
previous release settings for a fresh-profile check only.

```bash
PACKAGE_SMOKE_ARCHIVE_TRANSFER=1 \
PACKAGE_SMOKE_ARCHIVE_SHA256=6b3093b6fdfdc6ca31dba18d02858b4be5c3ce80a2370104980b27d99c307e4a \
PACKAGE_SMOKE_PREVIOUS_TAG=v2026121618-slskdn.361 \
PACKAGE_SMOKE_PREVIOUS_SHA256=27d893b123faa74e42f207488b490deefac05e5474b18934a2eda440d531b6f9 \
packaging/smoke/package-smoke slskdn github-archive v2026121619-slskdn.362 --arch amd64
```

### Version and container checks

To repeat from a disposable native Linux x64 host, run

```bash
tag=v2026121619-slskdn.362
# For Linux glibc x64 only. Change the digest to match your exact target.
PACKAGE_SMOKE_ARCHIVE_SHA256=6b3093b6fdfdc6ca31dba18d02858b4be5c3ce80a2370104980b27d99c307e4a \
packaging/smoke/package-smoke slskdn github-archive "$tag" --arch amd64 --require-stage metadata
packaging/smoke/package-smoke slskdn container-ghcr "${tag#v}" --arch amd64
packaging/smoke/package-smoke slskdn container-dockerhub "${tag#v}" --arch amd64
```

Archive checks use the host OS, libc and CPU. Supported selectors are
Linux glibc and macOS on x64 or arm64, plus Linux musl and Windows on x64.
Use a matching runner. Each receipt includes the detected `archive_host` separately from the requested `arch`. The collector rejects missing or contradictory values. The launcher rejects detected Rosetta and Windows ARM64 translation. Confirm native hardware in the runner inventory because a guest can present an emulated CPU. To check the selector without executing binaries, run
`bash scripts/test-package-targets.sh /absolute/path/to/downloaded-zips`.
Use the PPA or COPR channel for repository testing on disposable hosts.
Before any upgrade, retain the previous immutable package and a matching
offline copy of configuration and databases. Restore them together on an
isolated host before reconnecting. No downgrade of migrated databases has
been established.

## Ubuntu packages

Use a clean, disposable Ubuntu 22.04 or 24.04 host for the PPA channel.
The smoke test reads the archive and signing fingerprint from
[project.env](project.env). APT verifies the series index using the
[public archive key](launchpad-slskdn.asc) in a temporary source list.
It downloads only from that archive, checks the version, architecture and
bundled runtime files, then installs the local package with APT. The host
sources still supply ordinary dependencies. No PPA is added to host trust.

For key rotation, compare the archive owner's [Launchpad record](https://api.launchpad.net/1.0/~keefshape/+archive/ubuntu/slskdn)
with the expected publisher before replacing the public key and fingerprint
together. A mismatched fingerprint, unavailable series or incomplete payload
must fail before installation. Inspect the signed index and package log
before retrying.

Run the offline source tests from the repository root with
`bash scripts/test-ppa-payload.sh`. The [container test](../../scripts/test-ubuntu-deb.sh)
takes a local Ubuntu image ID, a locally built DEB, the matching distro ICU
DEB and an expected release version. An optional fifth argument exercises
upgrade from an older DEB. Supply verified inputs. Installation and first
login run without external networking. The test compares enabled service
links, the running runtime path and the configuration digest across reinstall
and removal. It does not exercise a running systemd manager.

## Container transfers and upgrades

The [GHCR](../../docs/dev/container-ghcr-362.json) and
[Docker Hub](../../docs/dev/container-dockerhub-362.json) receipts cover
the published Linux amd64 images. Each test uses a new internal Docker network
and a private Soulfind service. No host ports are published. Both Web APIs
listen on container loopback. Peers use random credentials, temporary profiles
and read-only share mounts.

The first pair transfers a random 2 MiB file on .362. A separate pair
transfers another file on .359. A .362 receiver then opens the .359 profile.
The test checks login, download ID, completed status, number of files and
exact contents. After removing the containers it compares the mounted
configuration and file contents again. Only then does it write the receipt.
Removal covers the test containers, their anonymous volumes and the network.
It does not remove the pre-pulled images or test an external catalog.

Use a non-root Linux account and a local Docker daemon. Verify the current
and older registry digests independently and record both in the manifest.
Each image entry needs a platform, a pullDigest and an upgradeFrom object
with version and pullDigest. To repeat the published amd64 check, run the
following commands from the repository root with a fresh output directory.

```bash
set -euo pipefail
manifest=docs/dev/verification-362.json
out=$(mktemp -d)
echo "Receipts in $out"
docker pull ghcr.io/soulfind-dev/soulfind@sha256:82e3a88bd4c48ddf149bd2c3485c1586af5044e28a67969b934a29e34aca6228
for channel in ghcr dockerhub; do
  repo=ghcr.io/snapetech-org/slskdn
  if [[ $channel == dockerhub ]]; then repo=docker.io/snapetech/slskdn; fi
  for field in pullDigest upgradeFrom.pullDigest; do
    digest=$(jq -er --arg repo "$repo" '.artifacts[] | select(.platform == "linux/amd64" and (.name | startswith($repo + ":"))) | .'"$field" "$manifest")
    docker pull --platform linux/amd64 "$repo@$digest"
  done
  python3 -B scripts/container_transfer.py "$manifest" "container-$channel" "$out/$channel.json"
done
```

## Flatpak bundle login

Use a trusted local x86-64 bundle with Flatpak, OSTree and the matching
Freedesktop runtime. Run from a clean checkout. The build script writes
`packaging/flatpak/slskdn.flatpak` and replaces any previous file there.

```bash
bash packaging/flatpak/build.sh
PACKAGE_SMOKE_FLATPAK_BUNDLE="$PWD/packaging/flatpak/slskdn.flatpak" \
  bash packaging/smoke/package-smoke slskdn flatpak 2026121619-slskdn.362
```

The [local .362 receipt](../../docs/dev/flatpak-362.json) records the
bundle digest, version and login stage. The smoke test imports the
bundle into a disposable repository, runs the wrapper with a temporary
profile and checks readiness and login over isolated loopback. It checks
that the launcher reports the account and configuration location and
keeps the generated password private. The build was a separate command.
Desktop installation, upgrades, transfers and removal remain untested.
Without the bundle variable, the Flatpak channel only builds the manifest.
