# Release confidence on 2026-12-30

## Issue closures

The [tracker snapshot](closures-20261230.json) includes all 100 closed issues at collection time. Open issues and pull requests are outside the denominator. Labels describe the tracker at collection time. An issue with neither label may still report a bug.

| Labels | Issues | Median time to close | No comments | Linked closing PR | Neither comment nor closing PR |
| --- | ---: | ---: | ---: | ---: | ---: |
| Bug only | 12 | 6 min 32 s | 9 | 0 | 9 |
| Enhancement only | 30 | 98.9 days | 0 | 2 | 0 |
| Both | 0 | — | 0 | 0 | 0 |
| Neither | 58 | 31.8 h | 3 | 3 | 2 |

Of the 12 issues with no comments, [#449](https://github.com/snapetech-org/slskdN/issues/449) has a closing [pull request](https://github.com/snapetech-org/slskdN/pull/450). The remaining 11 are review candidates. A comment or PR alone cannot prove verification. The number of closures lacking verified fixes and the median time from reporting to verified resolution are unknown.

## Release and upgrade evidence

- **Repeat reports.** Four [symptom investigations](repeat-report-evidence.md) cover disconnects and blank status, policy persistence, inactive search processing and DHT recovery. These are selected cases. There is no complete denominator for recurrence.
- **Regression escapes.** Count only confirmed regressions first detected after shipment. No complete introduction and detection timeline is available across the cohort. The count is unknown.
- **Successful upgrades.** The [.362 checks](verification-362.json) cover archive identity and selected startup checks. They record no attempted in-place upgrades, so the success rate is undefined. Count only attempts with the previous version, target version and a post-upgrade state check.
- **Channel lag.** [GitHub release .362](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) was published at 20:15:18 UTC on December 16. [Docker Hub](https://hub.docker.com/v2/repositories/snapetech/slskdn/tags/2026121619-slskdn.362) recorded its last tag push at 20:24:47 UTC, 9 min 29 s later. The digest matches the [tested image](https://github.com/snapetech-org/slskdN/actions/runs/52780427248). This measures the last recorded push. First availability and GHCR publication time remain unknown.

## Repeat the measurement

Run `python3 scripts/closure-evidence.py` with an authenticated GitHub CLI. Save the JSON under a new date. The script checks page totals and rejects duplicate or incomplete records. For each release, compare registry digests with the test record before comparing timestamps. Preserve the original evidence when a channel moves.
