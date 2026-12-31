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

## Reporter follow-up

The [review data](support-outcomes-20261230.json) covers four deliberately selected, unlabeled bug reports with reporter follow-up. They belong to “Neither” above. They do not change the 12 labeled bugs or the 30 enhancements. The unit is one reported task per issue. Confirmation requires the original reporter to describe a successful retest on an identified build. A repeat means the reporter described the same symptom again after an attempted fix.

| Report | Retest evidence | Outcome |
| --- | --- | --- |
| [148](https://github.com/snapetech-org/slskdN/issues/148) | [Login after .77-1 → .89-1](https://github.com/snapetech-org/slskdN/issues/148#issuecomment-4105423612) | Confirmed after 21 h 47 min 14 s |
| [193](https://github.com/snapetech-org/slskdN/issues/193) | [Initial scan on .119](https://github.com/snapetech-org/slskdN/issues/193#issuecomment-4213150750) | Confirmed after 5 d 20 h 6 min 22 s |
| [200](https://github.com/snapetech-org/slskdN/issues/200) | [New tab still blank](https://github.com/snapetech-org/slskdN/issues/200#issuecomment-4243367758) | Repeat, tested build unknown |
| [201](https://github.com/snapetech-org/slskdN/issues/201) | [Disconnects persisted after closure](https://github.com/snapetech-org/slskdN/issues/201#issuecomment-4279016462) | Repeat, tested build unknown |

Two of four tasks had a confirmed resolution. Median time from issue creation to successful retest was **3 d 8 h 56 min 48 s** across those two. The other two were repeat reports and both closures remain unverified. The remaining 96 issues were outside this review. The [four deeper investigations](repeat-report-evidence.md) overlap here at #201 and are counted separately.

### Support automation

The collector reconciled all 209 comments on the 100 closed issues. Both comments by accounts marked Bot were [sync](https://github.com/snapetech-org/slskdN/issues/48#issuecomment-3625144193) [notices](https://github.com/snapetech-org/slskdN/issues/48#issuecomment-3626595244) on #48. No Bot account replied to the four reviewed reports. Account type cannot reveal automation behind a user account. The [follow-up on #200](https://github.com/snapetech-org/slskdN/issues/200#issuecomment-4244829635) and [#201](https://github.com/snapetech-org/slskdN/issues/201#issuecomment-4244832433) predates the new [human review procedure](bugfix-verification-checklist.md). Its use in live triage remains unverified.

A separate check of repository issue comments from December 16 through
December 30 found four entries. Three were Dependabot pull request updates
on [#459](https://github.com/snapetech-org/slskdN/pull/459#issuecomment-8150080020),
[#460](https://github.com/snapetech-org/slskdN/pull/460#issuecomment-8150081668)
and [#462](https://github.com/snapetech-org/slskdN/pull/462#issuecomment-8150251349).
The remaining entry was a user comment on
[#458](https://github.com/snapetech-org/slskdN/issues/458). No new comment
followed the December 30 form change. This sample provides no live test
of escalation after a failed retest.

## Release and upgrade evidence

### Regression escapes

We checked two runtime updates that changed the handling of invalid optional peer ports. Both reintroduced the previously fixed behavior into published source. Count each introduction once, even if several releases included it. This is a targeted source review, with no estimate of affected installations.

| Known good | Reintroduction and first affected release | Detection and correction |
| --- | --- | --- |
| [.257](https://github.com/snapetech-org/slskdN/releases/tag/2026051519-slskdn.257) | [ee04c5818](https://github.com/snapetech-org/slskdN/commit/ee04c5818) in [.271](https://github.com/snapetech-org/slskdN/releases/tag/2026061620-slskdn.271), June 16 | [July 14 recurrence](https://github.com/snapetech-org/slskdN/commit/d6cdd9c3b) corrected in [.274](https://github.com/snapetech-org/slskdN/releases/tag/2026071415-slskdn.274) |
| [.274](https://github.com/snapetech-org/slskdN/commit/e22877f25) | [1dff7f0a6](https://github.com/snapetech-org/slskdN/commit/1dff7f0a6) in [.353](https://github.com/snapetech-org/slskdN/releases/tag/2026111302-slskdn.353), November 13 | December 30 review found the same check in [.362 source](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/vendor/slskNet.Runtime/src/Messaging/Messages/Server/ConnectToPeerResponse.cs). [Local correction](https://github.com/snapetech-org/slskdN/commit/b7ae4d39c) awaits publication. |

The [runtime patch](../../vendor/slskNet.Runtime.patches/0001-slskdN-local-runtime-delta.patch) now preserves a valid regular address when an optional port is unusable. The offline sync check reproduced the tree from 7fb3c3dfb. The Release test filter covering ConnectToPeerResponseTests, PeerConnectionManagerTests and UserAddressResponseTests passed 150 of 150 cases.

### Upgrades and distribution

- **Controlled upgrades.** One of one [Linux Docker replays](../../scripts/test-catalog-rollback.py) passed readiness and login from .359 to .362. Restoring .359 recovered all 22 saved files. Rollback is a separate check. The [.362 archive inventory](verification-362.json) adds no upgrade attempts.
- **Reporter upgrades.** One of one explicitly paired package upgrades in the four reviewed reports restored login (#148). This measures just that task. No fleet success rate can be inferred.
- **Channel lag.** [GitHub release .362](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) was published at 20:15:18 UTC on December 16. [Docker Hub](https://hub.docker.com/v2/repositories/snapetech/slskdn/tags/2026121619-slskdn.362) recorded its last tag push at 20:24:47 UTC, 9 min 29 s later. The digest matches the [tested image](https://github.com/snapetech-org/slskdN/actions/runs/52780427248). This measures the last recorded push. First availability and GHCR publication time remain unknown.

## Repeat the measurement

Run `python3 scripts/closure-evidence.py` with an authenticated GitHub CLI. Save the JSON under a new date. The script checks page totals and rejects duplicate or incomplete records. For each release, compare registry digests with the test record before comparing timestamps. Preserve the original evidence when a channel moves.

Run `python3 scripts/support_outcomes.py` to refresh the selected review. It checks the reporter, thread, build text and timestamps against GitHub and emits only structured fields. Read the linked outcomes manually before adding a review or replacing a snapshot. The [tests](../../scripts/test_support_outcomes.py) cover mismatched evidence and incomplete pages.
