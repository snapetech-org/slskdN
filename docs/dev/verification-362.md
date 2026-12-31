# Verification for slskdN .362

[Machine-readable record](verification-362.json) · [Published files](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [Source c44b7688a](https://github.com/snapetech-org/slskdN/tree/c44b7688ae046a7e4db75304dd93886d2c41d5db)

Checked December 30, 2026. GitHub published the release and the main
container job succeeded. The [publication run](https://github.com/snapetech-org/slskdN/actions/runs/49882734974/attempts/2)
**failed overall**. The [PPA](https://github.com/snapetech-org/slskdN/actions/runs/49882734974/job/153764217217)
and [Omnibus Testers](https://github.com/snapetech-org/slskdN/actions/runs/49882734974/job/153775552345)
jobs failed. The separate Apple silicon recovery job was skipped.

## What ran

All 13 GitHub asset digests matched the release API. The [ZIP inventory](attribution-362.json)
and [image inventory](image-attribution-362.json) show missing project NOTICE
and runtime LICENSE and NOTICE files. The main Docker Hub and GHCR indexes
matched. No complete SBOM or independent signature verification is claimed.

| Platform | Evidence |
| --- | --- |
| Linux x64, glibc and musl | Root launcher and native version output, including a [pinned glibc receipt](archive-linux-x64-362.json) and a separate [glibc login, transfer and profile upgrade](archive-transfer-linux-x64-362.json) |
| Linux arm64, glibc | Version on Apple silicon in a Linux guest with hardware virtualization |
| macOS arm64 and x64 | Version on Apple silicon, x64 via Rosetta |
| Windows x64 | Version via Wine 11.23 on Linux x64 |
| Linux amd64 containers | Version, readiness, configured login and default rejection, [network isolation](../../packaging/catalogs/README.md#catalog-isolation-check-on-2026-12-30) |
| Linux arm64 containers | Offline notice, source link and launcher architecture checks only |

The [CI test job](https://github.com/snapetech-org/slskdN/actions/runs/49880418888/job/153714206661)
reported the following results. The 130 unit smoke cases overlap the larger
suite. Avoid adding the rows together as a count of unique tests.

| Suite | Passed | Skipped |
| --- | ---: | ---: |
| Web UI across 209 files | 1,362 | 0 |
| slskd.Tests.Unit | 5,927 | 0 |
| slskd.Tests | 74 | 0 |
| Unit smoke selection | 130 | 0 |
| Integration smoke selection | 44 | 0 |

Two trusted-owner PR jobs and the changelog discipline step were skipped.
The counts cover the five test summaries only. See the [tagged gate](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/packaging/scripts/run-release-gate.sh)
for suite selection.

## Archive and provenance replay

The December 30 [archive report](archive-evidence-362.json) pairs six
[Syft CycloneDX inventories](sbom-362/) with the ZIP digests above.
Both launchers matched each advertised architecture. Both source links
from the tagged footer appeared in each compiled UI. All six ZIPs failed
the notice check. The [local comparison](archive-evidence-256c062ae.json)
at `256c062ae` passed both link checks and all 30 notice comparisons.
Those archives were cross-published on Linux with a local version. After
extraction, both Linux x64 daemons reported `0.0.0-local.256c062ae` on
their respective platforms (glibc on the host and musl on Alpine 3.25.1).
The [local amd64 Dockerfile build](image-attribution-256c062ae.json) reported
the same version, reached readiness and accepted first login with networking
disabled. It contained both links and all five notices.

The Linux [amd64](sbom-362/linux-amd64.cdx.json.gz) and
[arm64](sbom-362/linux-arm64.cdx.json.gz) CycloneDX inventories came from
separate scans of the immutable GHCR child manifests. Their subject digests
match the [two registry indexes](image-attribution-362.json) at the platform
level. Syft identified 448 library entries on amd64 and 441 on arm64. These
are independent scans, distinct from publisher attestations.

Neither Windows launcher had an embedded certificate table. All four
macOS launchers had a signature load command. Signer trust and notarization
remain unverified. The [GitHub provenance check](provenance-362.json)
matched all 13 local files to recorded digests, then received HTTP 404
for every attestation lookup. The tagged workflow had no attestation step.
The lookup result alone cannot distinguish missing evidence from restricted
access. The [repeat instructions](release-checklist.md#archive-inventories-and-provenance)
include native signature checks. These scans may miss dependencies inside
bundled JavaScript and single-file applications.

## Verify the record

Run these commands from the checkout containing this report. The first
command needs GitHub CLI access to historical jobs. Add `--check-log` to
recount the test summaries while GitHub retains the log.

```bash
python3 scripts/verify_published_release.py docs/dev/verification-362.json
python3 scripts/test_verify_published_release.py
```

To compare downloaded bytes, save all six ZIPs in a fresh folder, set
`downloads` to its path and run the following commands. The notice command
returns a failure for this historical release because three files are absent.

```bash
python3 scripts/release-components.py docs/dev/verification-362.json "$downloads"/*.zip
python3 scripts/verify-attribution.py --revision v2026121619-slskdn.362 "$downloads"/*.zip
```

## Rollback

On a disposable Linux amd64 Docker host, the [replay](../../scripts/test-catalog-rollback.py)
started .359, upgraded the profile to .362 and restored the original .359
snapshot. All three starts passed readiness and authenticated login. All
22 restored files matched by path, mode and bytes. This covers a clean
test profile. Keep a separate offline copy of your data before upgrading.

Run as a non-root user with Docker access. The replay uses a temporary
profile without external networking. Save the log to a new file.

```bash
set -eo pipefail
record=docs/dev/verification-362.json
for digest in $(jq -r '.rollback.digests | unique[]' "$record"); do
  docker pull --platform linux/amd64 "docker.io/snapetech/slskdn@$digest"
done
log=$(mktemp)
python3 scripts/test-catalog-rollback.py | tee "$log"
python3 scripts/verify_published_release.py "$record" --rollback-log "$log"
```

## Native checks on December 31

The [published ZIP digests](archive-evidence-362.json) matched before
extraction. The root `./slskd --version` reported
`2026121619-slskdn.362 (2026121619-slskdn.362)` on macOS 27.0 arm64,
macOS x64 through Rosetta and Linux arm64. The Linux guest used QEMU 11.2
with HVF, the host CPU, kernel 6.18.60 and Ubuntu 26.04 runtime libraries.
It had no network adapter.

### Windows launcher and storage checks

The native guest remained locked. In a separate Linux namespace with
only loopback, Wine 11.23 ran the unmodified root `slskd.exe --version`
from `slskdn-main-win-x64.zip`. The archive SHA-256 matched
`671656dda85f31da13af380536b7cdc68ced8e24a22a050c506db258c99bcf8a`.
The launcher exited 0 and the [package version check](../../packaging/smoke/version-match.sh)
accepted `2026121619-slskdn.362 (2026121619-slskdn.362)`. That establishes
the filename and version. Wine and Rosetta results do not qualify as
native receipts for release promotion.

The post-.362 [private state change](https://github.com/snapetech-org/slskdN/commit/4b168e4a82bf00eb1a3abcf1243ff80d4ab0a438)
was tested separately. Wine accepted the requested security descriptor
but reported unprotected access rules. The helper rejected that directory
and refused a private write under an existing parent. No temporary file
or data remained. The Windows-only test in
[AtomicFileWriterTests](../../tests/slskd.Tests.Unit/Common/IO/AtomicFileWriterTests.cs)
still needs native NTFS coverage, including the successful save path.
Repeat the owner and non-owner checks for the actual service account.

The same change passed both [container privacy checks](../../scripts/test-container-privacy.py)
on Linux, including the public control and five protected files. The
[Mint tests](../../packaging/linux/qualification-20261230.md#linux-mint-profile-upgrades-on-december-31)
also passed again on both systems with replacement DLL SHA-256
`c5e6c540814b366e0daecc571428c409f88a5983d26e6faf2edfeec87919330b`.

### Local upgrade and rollback

Run `python3 scripts/test-profile-upgrade.py /previous/slskd /candidate/slskd`
with separate extracted builds. On Linux use a namespace with only loopback
enabled. On macOS the fixture restricts the daemon with sandbox-exec and
checks listeners with lsof. Custom, legacy and blank-password profiles passed
on all three systems. Each case checked the baseline, upgrade and restored
baseline, including login, API key, loopback binding and unchanged YAML.

| System | Local replacement slskd.dll SHA-256 |
| --- | --- |
| EndeavourOS x64 | `91771633bb0e75ff362c953bc8e3520def65ddfa4d4d8edf35ae2401c4ef12a9` |
| Linux arm64 guest | `1aa777310651fb1abb222995c7baf9c416e9117a5a52b14bcd0978fdd3b30c4b` |
| macOS arm64 | `a62050136d87c9ac613441be0dd78bc927c44f607f8c8e673ca3dfe68888330a` |

These were local development builds during work on
[0761217c3](https://github.com/snapetech-org/slskdN/commit/0761217c3a81ef9cca0fd2099c0f42fe155b0719).
The Mac build preceded the metadata changes. Repeat on published replacements.

### Storage and repair

On macOS, run `python3 scripts/test-storage-review.py --native /candidate/slskd --volume /writable/parent`
with OpenSSL 3 available. Repeat on an SMB mount. Before the fix every
permission was unknown. On APFS and SMB the sandbox-protected collection
reported write denied, both working directories reported read and write,
and the overlapping destination was identified. Both rejected repairs
returned HTTP 400. The collection fingerprint stayed unchanged. The Linux
read-only bind test also passed.

The container privacy fixture ran on a NAS NFSv4.2 directory with mode
0755 and umask 0022. The owner logged in and saved settings. Both non-owner
identities read a public control but could not read the configuration, backup,
temporary credential, database or log. Vendor ACLs still need a separate test.

The backend suite passed 6,058 tests with zero skips. Batch repair tests
used recorded metadata for [one recording](https://musicbrainz.org/recording/5e1609ce-e24e-4433-bd74-53ff6784155e)
and [another with the same title](https://musicbrainz.org/recording/9305ee40-ee26-4360-9320-278dbce76852).
The HTTP responses and downloads were simulated. A live end-to-end repair
remains outstanding.
