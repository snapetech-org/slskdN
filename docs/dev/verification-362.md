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
| Linux arm64, glibc | Root launcher and version via QEMU only |
| macOS x64 and arm64, Windows x64 | Archive and root launcher inspection only |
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
