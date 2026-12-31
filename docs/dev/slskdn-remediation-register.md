# slskdN remediation register

[Current handoff](slskdn-handoff.md) · [Execution plan](slskdn-remediation-plan.md) · [Audited commit](https://github.com/snapetech-org/slskdN/commit/22054faf9dc6fcf3bfd429fca105556b9f78e33f) · 2026-12-29

Each ID matches the December audit. Source links use the audited tree so later line changes do not erase the starting evidence. Follow the same paths in the current checkout before editing. Tracker and branch links are live. Each item has one primary work package. Its evidence may also support other items.

Use the checkboxes below only after meeting the acceptance criteria. Replace “Open” with the state and a link to the evidence. A finding may close with evidence of correct existing behavior. Record any deferred product decision separately and keep unfinished work visible.

| Work package | Items | P1 | P2 | P3 |
| --- | --- | --- | --- | --- |
| [W01](#w01) Baseline and release checks | 9 | 2 | 7 | 0 |
| [W02](#w02) Safer installs and private diagnostics | 13 | 10 | 3 | 0 |
| [W03](#w03) Credentials and collection permissions | 7 | 4 | 3 | 0 |
| [W04](#w04) Charts and configuration bindings | 7 | 4 | 3 | 0 |
| [W05](#w05) DHT and configuration persistence | 11 | 5 | 6 | 0 |
| [W06](#w06) Connection recovery and transfers | 10 | 4 | 6 | 0 |
| [W07](#w07) Package qualification and rollback | 11 | 4 | 7 | 0 |
| [W08](#w08) Core experience and accessibility | 6 | 0 | 5 | 1 |
| [W09](#w09) Support and maintainability | 8 | 0 | 5 | 3 |
| [W10](#w10) Release and channel verification | 2 | 2 | 0 | 0 |
| **Total** | **84** | **35** | **45** | **4** |

## Current implementation pass — 2026-12-29

The states below reflect the current implementation pass. A checked item met
its full register acceptance criteria. “In progress” means code or docs are in
the tree but at least one stated acceptance check is still outstanding. Items
still marked “Open” have not received a substantive implementation in this
pass. The December 29 count was **17 verified, 38 in progress, 26 open**. Do not count
source edits as runtime or release evidence.

### 2026-12-31 current register

**63 verified, 21 in progress, 0 open**. The [current handoff](slskdn-handoff.md) lists the remaining checks, local test scope and publication status. The latest local checks verified F70, F59, F84, F11, F50, F08, F83, F40, F33, F02, F04, F05, F24, F32, F45, F49, F16, F51, F77, F46, F14 and F81. No candidate or package was promoted.

[Audit 150](https://github.com/snapetech-org/slskdN/actions/runs/52837771334/job/163563354339) passed 738 selected backend tests, 103 UI tests, three additional checks and eight Chromium journeys on 099eebd8f. A fresh browser with no client shares completed the 287,069-byte transfer in 19.377 seconds from Search, including 2.891 seconds from Download. The automated journey also recovered from a missing route script. New-user studies remain separate.

### 2026-12-30 verification on 6e25a709d

- [Linux CI](https://github.com/snapetech-org/slskdN/actions/runs/52784248251) passed the exact release gate, Nix, 1,380 Web tests, 5,954 unit tests and 74 additional backend tests. The smoke subsets are counted separately.
- [Windows x64](https://github.com/snapetech-org/slskdN/actions/runs/52784199813) passed 5,954 unit, 295 integration and 74 other backend tests with zero skips. This is historical evidence for that commit.
- [Audit #131](https://github.com/snapetech-org/slskdN/actions/runs/52784101747) passed all five jobs including seven browser checks. [CodeQL](https://github.com/snapetech-org/slskdN/actions/runs/52784100272) passed.
- Public .362 validation passed the [glibc x64 archive](https://github.com/snapetech-org/slskdN/actions/runs/52784305820), [GHCR](https://github.com/snapetech-org/slskdN/actions/runs/52784311433) and [Docker Hub](https://github.com/snapetech-org/slskdN/actions/runs/52784316605). These results do not qualify a new release.

### 2026-12-30 follow-up

- The Web lint dependency update for [CVE-2026-162207](https://github.com/advisories/GHSA-p9q2-3w37-w9wr)
  moved minimatch from 11.0.10 to 11.0.25. On 2026-12-30 pnpm 12.30.1
  reported one advisory before and zero after. The frozen install, lint,
  production bundle checks and 1,380 Web tests passed locally. This check
  covers the workspace dependency graph only.
- [Run #129](https://github.com/snapetech-org/slskdN/actions/runs/52780377968)
  passed 680 backend tests with zero skips, 55 Web tests, dependency checks,
  all three scans and five browser journeys. The delayed proxy lost the
  final HTTP response on close. A local reproducer passed after correcting
  the proxy. Hosted confirmation remains.
- [Full CI](https://github.com/snapetech-org/slskdN/actions/runs/52780417808)
  passed Nix and 5,952 unit tests. One integration test incorrectly assumed
  remote binding by default. With an explicit TEST-NET address and exact
  rule assertion all 74 integration tests passed locally with no skips.
- [Run #127](https://github.com/snapetech-org/slskdN/actions/runs/52776707271)
  reached the second DHT transfer and failed trying to sign the client in twice.
  [Run #128](https://github.com/snapetech-org/slskdN/actions/runs/52778389802)
  passed both transfers and all three container scans. The new tab test
  received HTTP 204 on logout but missed the login form. A component test
  reproduced a late hub close replacing the form with a connection error.
  All 59 focused session, API and App tests passed after the correction.
- The full local Web suite passed 1,380 tests before the hub callback fix.
  The local remediation baseline passed, including the vendored runtime sync.
  Branch sync was skipped in detached HEAD. The production Web build and
  E2E type check passed.
- A controlled DHT outage dropped 72 requests while the old daemon advanced
  its announcement timestamp. Discard that interval. The corrected engine
  counts replies and excludes empty traversals and error packets. A new
  120-hour isolated test started on `975fe6a35`. Completion is pending.

### Local evidence

- On 2026-12-30 the regression filter passed **679 tests with zero skips**
  on .NET 11.0.101 after correcting the missing MVC routing import from
  [run #126](https://github.com/snapetech-org/slskdN/actions/runs/52717951210)
  and including the DHT controller tests. Both daemon smoke modes passed.
  To repeat the fresh-install check after the Release build, run
  `unshare -Urn sh -c 'ip link set lo up && bash scripts/test-web-login.sh --fresh-dht'`
  on Linux with user namespaces enabled. The daemon has only loopback access.

- Web focused suite: the prior **61 tests passed** across Network,
  AdminPolicies, Info, diagnostic bundle, setup-health and locale coverage.
  The login-help and locale delta passed **8 tests across 2 files** in its
  initial focused run; the latest repeat attempt was killed by the host before
  reporting test results while the workspace had 71 MiB free. Do not infer a
  pass from that repeat. All 33 locale catalogs include the new key. ESLint
  passed for the changed UI components.
- Earlier full Web unit suite: **211 files and 1,371 tests passed** with one
  worker before the latest login-help addition.
  The first parallel attempt lost a worker to `SIGKILL`; the serial run passed.
- Chart render checks: both Helm charts pass lint and default, HTTPS, Secret,
  read-only, custom-port and DHT-disabled assertions. The generic chart also
  passes the public-DHT NetworkPolicy assertion.
- Packaging metadata and release-copy validator passed.
- AUR checksum validators previously passed locally and in hosted package checks.
  Run #106 exposed a later stale `slskd.yml` hash in both recipes; the hashes
  are corrected and the standard package validator now runs this check. A new
  hosted exact-SHA pass is pending.
- Hosted run #94 on `4889fe2297bc04c7bf31f9421411d9c1b759c091` passed 651 of
  652 unit tests and all image scans; its one failure exposed F35's whole-config
  validation blocking a DHT-only update on an unrelated YAML key. Run #95 on
  `2225c8718f50557f0f0d8d8e68afe906bcabc599` passed the focused backend suite,
  package checks, dependency audits and all three container scans. Its Web UI
  suite passed 51/52 tests; the F36 regression failed because the general Save
  YAML button still rejects a changed incomplete webhook draft. A dedicated
  Save DHT action now preserves that draft and passed its regression in run #97;
  run #96 was canceled by the newer push. The DHT route's valid-save and
  invalid-port no-write tests passed in runs #95 and #97. A local focused
  UI rerun did not start: pnpm tried to reinstall dependencies and failed with
  `ENOSPC`; generated `node_modules` were removed to reclaim workspace space.
- Hosted run #97 on `1b5c32724b47866c0aa0504208558c1d8c9c78dc` passed its
  backend security/discovery/reconnect test stage, Web UI controls and
  localization stage, dependency audit, packaging checks, amd64 and arm64
  container scans, VPN relay scan and full local-transfer/reconnect browser
  journey. This run includes the F27 password-source tests, F35 DHT route
  tests, F36 invalid-draft UI regression and F44 live reconnect journey. Runs
  #98 and #99 caught invalid PascalCase feature keys in the new F28 smoke
  fixture. After switching to canonical underscored keys, run #100 passed all
  656 selected backend tests, the password/session lifecycle smoke checks, Web
  UI controls, the reconnect browser journey, dependency audits and all three
  container scans.
- Hosted Security audit run [#101](https://github.com/snapetech-org/slskdN/actions/runs/52663766630) on `e3ff7cc874deb9ba5b87026a5d8a0a0509e465ac` completed all five jobs successfully: regression, dependency audit, amd64 and arm64 release-container scans, and VPN-relay scan. The run predates TRX reporting, so the new retained-count artifact still needs its first hosted result.
- Hosted Security audit run [#102](https://github.com/snapetech-org/slskdN/actions/runs/52675868035) on `44f68c2057f8fd13e256532fb489810cfbe2309c` passed all five jobs. The selected backend suite reported **656 passed, 0 failed, 0 skipped**; the TRX report was retained as artifact [18209961824](https://github.com/snapetech-org/slskdN/actions/runs/52675868035/artifacts/18209961824). The Web UI and reconnect browser journey also passed; all three browser scenarios passed.
- Security audit run [#103](https://github.com/snapetech-org/slskdN/actions/runs/52677062110) on `553a4ef028a2f715cbf62aced8d6aee82142113a` was canceled when the later FreeBSD release commit advanced `main`; only its dependency audit completed. Run [#104](https://github.com/snapetech-org/slskdN/actions/runs/52677333108) was also canceled after its regression stage rejected the new FreeBSD workflow as an unapproved hosted-runner route. Its dependency audit, VPN relay scan and amd64 scan passed; it did not provide passing backend/Web regression evidence.
- Security audit run [#105](https://github.com/snapetech-org/slskdN/actions/runs/52679181526) on `ab71f4f019df9f3d8c7c895aceb73ce4187529f8` completed all five jobs successfully. It reported **656 backend tests passed, 0 failed, 0 skipped**, retained TRX artifact [18209979302](https://github.com/snapetech-org/slskdN/actions/runs/52679181526/artifacts/18209979302), passed 52 focused Web tests and all three loopback browser journeys, passed NuGet/npm audits and amd64/arm64/relay container scans, and retained full and blocking scan reports. FreeBSD archive run [#2](https://github.com/snapetech-org/slskdN/actions/runs/52679181613) also succeeded, including managed startup smoke. Run #107 subsequently passed all 656 selected backend tests, including the DHT restart-state tests; its Web gate exposed a missing locale entry described below.
- Security audit run [#106](https://github.com/snapetech-org/slskdN/actions/runs/52683421412) on `d4739d8ca00a439849afd31787fc0660adab625c` completed with a regression-job failure at package validation, before backend or Web tests, because both AUR recipes had a stale `slskd.yml` checksum. Its dependency audit, amd64 and arm64 release-container scans, and VPN-relay scan all passed. Both recipe checksums now match the shipped config, and the standard packaging validator runs both AUR checksum checks; the corrected source still requires a new exact-SHA run.
- Security audit run [#107](https://github.com/snapetech-org/slskdN/actions/runs/52685847043) on `2f2045d63bdac4e99ca7e49c75d7d87b02351bbe` completed with a Web regression failure. Package-integrity checks passed, including both AUR checksums. The selected backend suite reported **656 passed, 0 failed, 0 skipped** and retained TRX artifact [18212524988](https://github.com/snapetech-org/slskdN/actions/runs/52685847043/artifacts/18212524988). The Web stage reported **52 passed, 1 failed** because `Policy settings saved to YAML.` was missing from all 33 locale catalogs. The code now uses the already translated `Configuration Updated` key for that no-restart success branch; the restart-specific message already exists in all 33 catalogs. NuGet/npm audits and amd64, arm64 and VPN-relay scans passed. The reconnect browser journey was skipped after the Web gate failed; rerun on the corrected candidate is required.
- Security audit run [#108](https://github.com/snapetech-org/slskdN/actions/runs/52687370362) on `6bf774ae7cbb588e773737b482bdc80bdef46032` completed all five jobs successfully. Package integrity and metadata checks passed; the selected backend suite reported **656 passed, 0 failed, 0 skipped**, retained TRX artifact [18214666814](https://github.com/snapetech-org/slskdN/actions/runs/52687370362/artifacts/18214666814), and the Web stage reported **54 passed, 0 failed**. All three loopback browser journeys passed, including read-only browse/download with sender upload confirmation and repeated System Info reconnects. NuGet/npm dependency audits and amd64, arm64 and VPN-relay scans passed. These results are exact for `6bf774a`; full CI, the separate private E2E lane, native Windows smoke, and release/channel qualification remain.
- Hosted Security audit run [#109](https://github.com/snapetech-org/slskdN/actions/runs/52688965866) on `42bc07087901a1fddda6e8f1b7e69694f0b01ec6` completed all five jobs successfully. The package-integrity and regression job passed, as did NuGet/npm audits and amd64, arm64 and VPN-relay scans. The regression job also passed its local-transfer, messaging and System Info reconnect browser journeys. This docs-only commit revalidated the #108 implementation; it does not add feature-level evidence.
- Security audit run [#110](https://github.com/snapetech-org/slskdN/actions/runs/52690792458) on `2fbbfce3396e6046e9ef7a39abebb94fa53d73c9` passed regression tests, NuGet/npm audits, amd64 and VPN-relay scans, but its arm64 scan was canceled when the next main commit started. Run #111 provides complete exact-SHA coverage for the subsequent DHT state/UI change.
- Hosted Security audit run [#111](https://github.com/snapetech-org/slskdN/actions/runs/52692061568) on `a00307ce285fd5574920af0bca16382eb1921d90` completed all five jobs successfully. Package integrity passed; the selected backend suite reported **656 passed, 0 failed, 0 skipped** and retained TRX artifact [18217385166](https://github.com/snapetech-org/slskdN/actions/runs/52692061568/artifacts/18217385166). The Web suite reported **55 passed, 0 failed**, all three loopback browser journeys passed, and NuGet/npm audits plus amd64, arm64 and VPN-relay scans passed. This exact SHA verifies the active-versus-saved DHT policy state, API state serialization, and restart-status UI regression.
- F31's loopback journey now snapshots the synthetic music fixture, removes all write bits from the full tree, browses and downloads from the read-only source, checks source bytes and permissions, then restores permissions and compares the complete path/mode/size/SHA-256 snapshot before fixture cleanup. All three browser journeys passed in run #105. Upload, scan, cleanup/remediation coverage and supported-filesystem qualification remain open parts of F31's acceptance criteria.
- Linux installer safety, Microsoft .NET source mapping and systemd permission
  matrix passed. Installer safety now includes a no-write preview and a
  side-by-side trial profile; helper tests confirm trial upgrades target only
  `slskdn-trial.service` and config generation uses the isolated paths/ports.
- CSRF markers, configuration drift, release asset matrix, workflow YAML,
  workflow trigger policy, remediation commands and .NET runtime matrix passed.
- API route inventory passed after fixtures verified line-number-only changes
  normalize away while changed HTTP methods, route templates and authorization
  annotations remain visible.
- Markdown link validation passed for **580 local destinations across 642
  tracked current Markdown files**, including release-note fragments used for
  generated release text. Historical `docs/archive/` snapshots and
  `memory-bank/` are intentionally excluded from current-user guidance checks.
- The updated E2E TypeScript check passed locally after the read-only collection
  fixture change; the browser journeys, including repeated reconnect, passed in
  run #105.
- `git diff --check` passed.

- Hosted Security audit run [#114](https://github.com/snapetech-org/slskdN/actions/runs/52696635831) on `77272349de256269ad15f6fbbd302090d0e86305` passed install/package checks, **660 backend tests (0 failed, 0 skipped)**, **55 Web tests**, NuGet/npm dependency audits, and amd64, arm64 and VPN-relay container scans. The first E2E journey failed because the F48 test searched serialized browse JSON and matched the previous folder identifier inside the fixture filename; the response itself listed the renamed directory and omitted the excluded file. The other two browser journeys did not run. The assertion now parses directory and file entries; an exact-SHA rerun is pending.
- Hosted Security audit run [#115](https://github.com/snapetech-org/slskdN/actions/runs/52698005510) on `797078e7da13829730c0b2c3bd7ef32922a0b23e` completed all five jobs successfully. The selected backend suite reported **660 passed, 0 failed, 0 skipped** and retained TRX artifact [18218957889](https://github.com/snapetech-org/slskdN/actions/runs/52698005510/artifacts/18218957889). The Web suite reported **55 passed, 0 failed**; all three browser journeys passed, including F48's two-alias nested-exclusion, folder-rename, rescan and exact-byte transfer verification. NuGet/npm audits and amd64, arm64 and VPN-relay scans passed; full and blocking reports were retained.
- Security audit runs [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134), [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) and [#120](https://github.com/snapetech-org/slskdN/actions/runs/52707927233) each passed package checks, 660 backend tests (0 failed, 0 skipped), 55 Web tests, NuGet/npm audits and amd64/arm64/VPN-relay scans. Their browser job exposed successive E2E harness defects: hidden semantic checkbox targeting (#118), process shutdown without a supervising restart (#119), and confirmed absence of a listener rebind after the test's application restart endpoint (#120). F41 remains in progress. The browser journey now checks the saved DHT YAML then restarts the test child process using the persisted policy and app directory.
- Security audit run [#121](https://github.com/snapetech-org/slskdN/actions/runs/52709813287) on `0aa8b4ebdbef5ac67ae6208010b2e2785d2184cd` passed install/package checks, **660 backend tests (0 failed, 0 skipped)**, **55 Web tests**, dependency audits and amd64, arm64 and VPN-relay scans. The first browser journey passed. The DHT journey verified saved policy and the restarted process's LAN-only state, then failed before transfer because its fixture paths still referenced the pre-rename folder from the preceding F48 journey; two later journeys did not run. The test now resolves both transfer paths from the updated fixture folder, and F41 remains open pending a complete rerun.
- Security audit run [#122](https://github.com/snapetech-org/slskdN/actions/runs/52711301089) on `41bf4f8a8078bb8ccbb1d4f1be7da9c41358f9aa` passed install/package checks, **660 backend tests (0 failed, 0 skipped)**, **55 Web tests**, dependency audits and amd64, arm64 and VPN-relay scans. The first browser journey passed. The DHT journey passed persisted-YAML, real process restart and LAN-only state checks, then could not find the Search control because the page moved from the restarted host to the client origin without a client login; two later journeys did not run. The transfer helper now logs in to the client before opening Search.
- Security audit run [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) on `e5922e36846d4fe7aa46b93174072ced96e69d46` passed install/package checks, **660 backend tests (0 failed, 0 skipped)**, **55 Web tests**, dependency audits and amd64, arm64 and VPN-relay scans. The browser suite passed its first journey but the new DHT journey timed out clicking a visually hidden Semantic UI checkbox because the visible label intercepted pointer events; the following two journeys did not run. Run [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) passed the same non-browser gates and the visible-label change reached daemon restart, but the existing health helper surfaced the expected transient connection refusal as a test failure; the remaining browser journeys did not run. Both failures are recorded against F41, which remains in progress.
### Not established in this pass

- External identity providers, reporter-environment reconnect behavior,
  container recreation, stored integration and multi-host exposure checks
  remain. The isolated DHT run cannot finish before 2027-01-04 15:24:47 UTC.
- A complete candidate qualification and per-channel
  upgrade and rollback results remain outstanding.
- No full clean-host or upstream-present Linux installation was run. The
  installer fixture simulates an existing upstream unit and verifies that the
  isolated profile does not select it; preview checks confirm the canceled
  path writes no files. Mid-install interruption and recovery remain untested.
  The published `.362` installer is unchanged; the new preview/trial behavior
  requires a future release asset. Proxmox instructions now direct operators
  to a fresh dedicated CT or the attested Linux installer for an isolated
  side-by-side trial.
- No new release was published. The current `.362` release does not have the
  provenance attestation added for future release assets.

## W01

**Baseline and release checks** · [Execution steps](slskdn-remediation-plan.md#w01)

### F58

**Generated route inventory fails its own check** · P1 · Confirmed gap

The sole failing check generated a stale route inventory diff. Removing generated timestamp, attribute line numbers and trailing nosemgrep comments produced an exact match.

**Work and acceptance** — Regenerate the inventory and make the comparison ignore incidental formatting while still catching route, verb and auth annotation changes. Prove a real route change still fails.

**Evidence** — [`scripts/check-route-inventory.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/check-route-inventory.sh) · [`scripts/generate-route-inventory.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/generate-route-inventory.sh) · [`docs/system-surfaces-current.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/system-surfaces-current.md)

- [x] Verified — normalization fixtures ignore timestamp, line-number and nosemgrep noise while rejecting changed verb, route template and authorization annotations; `bash scripts/check-route-inventory.sh` passes · F58

### F56

**Green checks do not establish a release candidate** · P1 · Confirmed gap

The latest push has Security audit and CodeQL success. The release checklist separately requires CI for the exact commit. That CI workflow is dispatch-based. No matching completed full CI was observed at the snapshot.

**Work and acceptance** — Have one visible release-readiness check show full CI, smoke, versioned notes and package status for the exact SHA. Keep the existing tag guard. Never infer a qualified release from the two green workflows alone.

**Evidence** — [Security audit](https://github.com/snapetech-org/slskdN/actions/runs/52609186678) · [CodeQL](https://github.com/snapetech-org/slskdN/actions/runs/52609186068) · [`.github/workflows/ci.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/ci.yml) · [`docs/dev/release-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/release-checklist.md) · [`scripts/create-release-tag.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/create-release-tag.sh)

- [ ] In progress — A partial manifest cannot remove a required platform. Tests cover six distinct ZIPs, both architectures on both registries and outstanding CI skips. The report pins workflow attempts and flags mixed job attempts. The [candidate report](../../scripts/release_evidence.py) separates exact CI, Windows and package runs, and versioned notes. JSON and Markdown list skipped jobs. The collector rejects empty page sets, duplicate job IDs, inconsistent page totals and mismatched job revisions. Actual promotion and artifact checks remain. The candidate report now lists all missing lanes, unmatched archive receipts and versioned notes. Seven tests passed. One pinned .362 receipt matched and a bad pin failed before extraction. The report now retains archive stages and matches registry, platform and both image pins for container upgrades. One source revision produced six inspected archives and two local DEBs in the [December 31 rehearsal](slskdn-handoff.md#six-archive-rehearsal). · F56

### F59

**Direct-main work is hard to trace between releases** · P2 · Confirmed gap

The branch API reported main as unprotected. The Nov 30–Dec 29 sample has 109 reachable commits and 11 merges. The recent security commit spans 85 files. Merge count alone cannot identify every direct push.

**Work and acceptance** — Keep direct main. Group changes by concern with an issue or rationale, tests, migration impact and revert steps. Enforce checks at promotion and consider protecting against deletion and force pushes while allowing normal updates.

**Evidence** — [Main](https://api.github.com/repos/snapetech-org/slskdN/branches/main) · [85-file commit](https://github.com/snapetech-org/slskdN/commit/6bda2a346d1ebf19c9b9ee3873f13c83842566cd) · [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/)

- [x] Verified — The [review index](change-review.json) covers every SHA in the 218-commit range from .362 through `fae373d18`. The [report](../../scripts/release_evidence.py) links subjects to 12 concerns with rationale, required checks, migration impact and recovery. Missing selections keep readiness incomplete. The [tag helper](../../scripts/create-release-tag.sh) requires exact private CI and checks remote main again before tagging. Eleven release-report tests, eleven gate tests, branch movement and skip fixtures passed. The [branch policy recommendation](release-checklist.md#direct-changes-to-main) preserves direct pushes. Main remains unprotected. Release validation and historical skips remain under F56 and F60 · F59

### F60

**Skipped or canceled checks create evidence gaps** · P2 · Confirmed gap

15 commit subjects in the sample contain skip ci, including release metadata and an album/mixtape merge. The main security workflow cancels superseded runs. This does not establish that any particular release lacked tests.

**Work and acceptance** — Generate a release-range report linking the verified final tree and showing which changes missed independent checks. Limit skip markers to explicitly recognized mechanical updates.

**Evidence** — [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/) · [`.github/workflows/security-audit.yml#L15`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml#L15)

- [ ] In progress — The hook compares blob contents and modes. It rejects recipe edits under an allowed path, wrong versions and permission changes. The .362 metadata update still qualifies. The report surfaces all other skips as missing review. The [range report](../../scripts/release_evidence.py) identifies first-parent paths, subsequent changes and missing or unsuccessful checks for each skipped revision. The [review](release-checklist.md#historical-skips-after-362) groups all ten non-metadata skips after .362 by scope and outstanding evidence. The [checklist](release-checklist.md) requires review before promotion. The [pre-push check](../../scripts/check-main-skips.py) now rejects skips on updates to main except stable metadata edits. [Fixture pushes](../../scripts/test-main-skips.sh) exercise mixed ranges, trailers and renamed files. The .362 metadata commit passes. The private full CI workflow now checks the same rules after f9857f317 even without hooks. Three FFprobe checks and seven UI checks cover the skipped album and mixtape changes. The helper now retains Ogg and Opus stream tags. The [review option](release-checklist.md#historical-skips-after-362) checks GitHub approvals against each skipped commit and the exact candidate. No matching review PR was available. Independent review and private execution remain pending · F60

### F61

**Fork validation depends on a named maintainer** · P2 · Confirmed gap

The fork validation workflow requires a maintainer-applied action label and a pool label. The reusable workflow is restricted to an isolated public-fork JIT pool; the caller previously advertised `pool:public`, which did not select a public runner. The checkout also used the PR merge ref instead of naming the exact head SHA.

**Work and acceptance** — Document how contributors get validation, use an authorized maintainer role for manual approvals and verify the tested SHA after updates. Preserve isolation and read-only permissions.

**Evidence** — [`.github/workflows/public-fork-pr.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/public-fork-pr.yml) · [`.github/workflows/security-audit.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml)

- [ ] In progress — [Contributor instructions](../../CONTRIBUTING.md#validation-for-fork-pull-requests) now distinguish the named labeler from general write access. The role-based approval change and live validation remain pending. The caller requires `action:ci` plus the existing `pool:hybrid` label and accurately describes the isolated JIT runner. It pins the updated reusable workflow, which checks out `github.event.pull_request.head.sha`, verifies `HEAD` and records the SHA in the summary. Static policy and workflow syntax checks pass; a labeled fork run must confirm the summary · F61

### F62

**Upstream-access automation makes an invalid inference** · P2 · Confirmed gap

A scheduled workflow uses an issues list read to infer posting access, then searches for an obsolete comparison row in README. It requests repository write permissions for a branch and PR.

**Work and acceptance** — Retire the obsolete comparison workflow or make it read-only and report access as unknown unless authoritatively verified. Check that it cannot create inaccurate public claims.

**Evidence** — [`.github/workflows/check-upstream-access.yml#L35`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/check-upstream-access.yml#L35) · [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md)

- [x] Verified — the invalid inference workflow is retired and `bash scripts/check-workflow-trigger-policy.sh` fails if it returns · F62

### F63

**The main regression suite is deliberately narrow** · P2 · Confirmed gap

Latest logs report 541 selected backend tests, 47 UI tests, 3 message mapper tests and 3 browser cases. The checkout contains 21 browser spec files. The release job runs broader unit tests and selected integration cases.

**Work and acceptance** — Publish a matrix separating push, nightly, release and hardware results. Add high-value cases for migration, aliases, configuration, reconnect and file permissions to the main selection, with skips visible.

**Evidence** — [Regression log](https://github.com/snapetech-org/slskdN/actions/runs/52609186678/job/162794702803) · [`.github/workflows/security-audit.yml#L89`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml#L89) · [`packaging/scripts/run-release-gate.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/scripts/run-release-gate.sh) · [`packaging/scripts/run-release-integration-smoke.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/scripts/run-release-integration-smoke.sh)

- [x] Verified — migration, lifecycle and alias regressions are in the trusted selection. Run #102 on `44f68c2057f8fd13e256532fb489810cfbe2309c` passed 656 backend tests with zero skips and retained TRX artifact [18209961824](https://github.com/snapetech-org/slskdN/actions/runs/52675868035/artifacts/18209961824); Web UI and all three reconnect journey cases passed. The [coverage matrix](ci-coverage-matrix.md) and count/skip gate are now verified on that SHA. The [local run](slskdn-handoff.md#local-verification) passed all 825 selected cases without skips. The TRX check confirmed all nine classes. No remote run is claimed for the expanded selection · F63

### F64

**Security scans have a defined threshold** · P2 · Confirmed gap

The npm gate uses high severity. Container scans gate on high and critical findings with fixes available. The logs and success status cannot establish absence of lower-severity or unfixable issues.

**Work and acceptance** — Publish an informational full-severity report with owners, review dates and reasons for exceptions. Keep the blocking policy explicit. Record scanner and database versions for each release.

**Evidence** — [`.github/workflows/security-audit.yml#L47`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml#L47) · [`.github/workflows/security-audit.yml#L143`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml#L143)

- [x] Verified — hosted runs [#93](https://github.com/snapetech-org/slskdN/actions/runs/52653069278) and [#94](https://github.com/snapetech-org/slskdN/actions/runs/52654782967) retained full and blocking JSON reports plus `trivy --version` metadata for amd64, arm64 and VPN relay images. Run #93 used Trivy 0.77.0 and vulnerability DB v2, updated 2026-12-29 19:07:49 UTC. Both release images reported 564 medium and 11 low findings; no high or critical findings were present and blocking reports were empty. Runs #97, #100, #101 and #102 passed amd64, arm64 and VPN relay scans and retained their reports. · F64

### F65

**The warning-clean claim is stale** · P2 · Confirmed gap

Status says the app build is warning-clean. The latest regression log has 2,356 warning annotations, with 2,165 distinct warning lines referencing /src/slskd/. Annotations include style and analyzer output. Defect count is unknown.

**Work and acceptance** — Baseline warnings by analyzer, project and build flags. Correct the status statement, prioritize correctness rules and block new warnings in changed code. Avoid widening blanket suppressions.

**Evidence** — [`docs/status.md#L64`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/status.md#L64) · [Regression log](https://github.com/snapetech-org/slskdN/actions/runs/52609186678/job/162794702803) · [`src/slskd/slskd.csproj#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/slskd.csproj#L24)

- [x] Verified — the [clean Release comparison](build-warnings.md) records 2,365 distinct diagnostics after six fixes. It rejects added warnings and changed source diagnostics. The [clean rebuild](slskdn-handoff.md#local-verification) matched all 2,365 distinct diagnostics with zero additions. Negative fixtures passed. This verifies the local comparison only · F65


## W02

**Safer installs and private diagnostics** · [Execution steps](slskdn-remediation-plan.md#w02)

### F02

**Catalog exposes an older admin interface** · P1 · Confirmed gap

The catalog calls .325 current, binds the daemon to all interfaces, publishes 5030 without a host address and supplies no unique Web UI password. The pinned version predates generated credentials. Internet reachability depends on the host.

**Work and acceptance** — Require a unique secret or controlled bootstrap and bind the host port to loopback by default. Test the published interface from a separate test host and verify the peer ports independently.

**Evidence** — [`packaging/catalogs/compose.yaml#L3`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/compose.yaml#L3) · [`packaging/catalogs/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/README.md) · [Issue 325](https://github.com/snapetech-org/slskdN/issues/325) · [Docker ports](https://docs.docker.com/engine/network/port-publishing/)

- [x] Verified — The [published .362 catalog check](../../packaging/catalogs/README.md#catalog-isolation-check-on-2026-12-30) rejected missing and empty passwords. Default login returned 401 and configured login returned 200. From a separate client namespace the Web port refused connections, peer TCP connected and UDP returned a DHT reply. · F02

### F09

**Upstream installation collision remains possible** · P1 · Confirmed gap

The README fetches the latest published Linux installer. The .362 script stops slskd and lacks the new migration guard. Main still intentionally shares the upstream unit and paths. Debian and RPM declare conflicts.

**Work and acceptance** — Offer an isolated trial installation and preview the exact service, account and paths affected. Test upstream present, migrated, clean and canceled installations. Put the warning beside every installer command.

**Evidence** — [`README.md#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L42) · [Released installer](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/packaging/linux/install-from-release.sh#L319) · [`packaging/linux/install-from-release.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh) · [`packaging/debian/control`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/debian/control) · [`packaging/rpm/slskdn.spec`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/rpm/slskdn.spec)

- [x] Verified — Clean installs, preview, refusal, isolated trial alongside an upstream fixture, explicit migration and upgrade passed on Debian and Ubuntu x64. Service commands ran under the selected accounts. The guarded installer awaits publication. [Linux qualification](../../packaging/linux/qualification-20261230.md#installer-upgrades-and-recovery) · F09

### F11

**Installer trust instructions are incomplete** · P1 · Confirmed gap

README asks users to verify the installer but the command block goes directly from download to sudo. The script checks the archive, which happens after the installer itself starts.

**Work and acceptance** — Show an exact pinned-version installer verification sequence before sudo. Distribute signed provenance or an independently verifiable release manifest. Test a mismatched checksum stops execution.

**Evidence** — [`README.md#L49`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L49) · [`packaging/linux/install-from-release.sh#L147`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L147) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545)

- [x] Verified — The [pinned verification procedure](../installation/linux.md#releases-with-the-guarded-installer) checks an independent digest before elevation. The [verifier](../../scripts/verify_linux_installer.py) matched the public .362 installer against the [manifest](verification-362.json) and the Git blob at c44b7688a. A modified download and a matching replacement checksum list both failed. [Six tests](../../scripts/test_verify_linux_installer.py) passed. The .362 installer remains unsigned and was never run · F11

### F12

**APT trust differs across install branches** · P1 · Confirmed gap

One Linux path places a Microsoft key in trusted.gpg.d without a per-source signed-by restriction. The Ubuntu backports branch checks the fingerprint and uses a scoped keyring.

**Work and acceptance** — Apply a verified, scoped keyring to both branches. Test upgrades on supported distributions and preserve unrelated administrator-managed repository settings.

**Evidence** — [`packaging/linux/install-from-release.sh#L213`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L213)

- [x] Verified — Debian 12 and 13 and Ubuntu 22.04 and 24.04 passed scoped feed upgrades with administrator files intact. Mint mapping and refusal of mixed files passed fixture tests. [Linux qualification](../../packaging/linux/qualification-20261230.md#installer-upgrades-and-recovery) · F12

### F13

**Ubuntu instructions disagree** · P1 · Confirmed gap

Getting Started names ppa:snapetech/slskdn while the smoke configuration names ppa:keefshape/slskdn. A successful smoke against one would not establish the other works.

**Work and acceptance** — Verify the published owner and signing identity. Use one source of truth for the website, documentation, smoke and release jobs. Install from that source in a fresh test image.

**Evidence** — [`docs/getting-started.md#L50`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L50) · [`packaging/smoke/project.env#L18`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env#L18)

- [ ] In progress — The [live listing check](package-listings.md) found the same Jammy digest and absent Noble index. [Launchpad](https://launchpad.net/~keefshape/+archive/ubuntu/slskdn) owner keefshape and Jammy InRelease signature verified against 6B9FD538B227D626B25B962DFDE8A7CB0BA791D6. Public .362 installed but lacked libhostfxr.so. Reproduced the source archive exclusion. Rebuilding the .362 Linux payload through corrected native source packaging, unpacking, building and installing on Jammy amd64 passed slskd --version. The revision suffix used by both PPA workflows requires the [quilt source layout](../../packaging/debian/source/format). [Fresh APT checks](../../packaging/linux/qualification-20261230.md#ubuntu-and-fedora-packaging) rejected a wrong fingerprint, the incomplete Jammy package and the absent Noble index. Corrected public installations remain Both local Ubuntu builds passed install and removal, including an upgrade from the Jammy PPA in the [December 31 rehearsal](slskdn-handoff.md#six-archive-rehearsal). · F13

### F14

**Manual archive instructions name the wrong launcher** · P1 · Confirmed gap

Getting Started says ./slskdn and slskdn.exe. The project, Linux archive and package smoke use slskd. The release job zips the publish output without a launcher rename.

**Work and acceptance** — Read archive entries from all six downloads, document exact case-sensitive launch commands per platform, and run each with --version in package smoke.

**Evidence** — [`docs/getting-started.md#L119`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L119) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`src/slskd/slskd.csproj`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/slskd.csproj)

- [x] Verified — The [six .362 ZIPs](archive-evidence-362.json) contain the exact root names in the [launch instructions](../../packaging/smoke/README.md). All six [public launchers](verification-362.md#native-checks-on-december-31) and [rehearsal launchers](runtime-76eb980e1.json) reported their expected versions. The [regression test](../../scripts/test_staged_archives.py) compares both inventories with the documented commands. Wine and Rosetta verified the Windows and Intel macOS commands. Native promotion checks remain under [F56](#f56). · F14

### F23

**Public support exports retain identifying context** · P1 · Confirmed gap

The diagnostic bundle redacts sensitive keys, yet its test explicitly preserves a username. It exports host, route, hash, options and state. The issue form asks people to remove usernames, addresses and private paths.

**Work and acceptance** — Add a public-safe export with allowlisted fields and preview. Test with synthetic names, paths, hosts and URLs. Keep full operator diagnostics separate and explain what remains.

**Evidence** — [`src/web/src/lib/diagnosticBundle.js#L47`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/diagnosticBundle.js#L47) · [`src/web/src/lib/diagnosticBundle.test.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/diagnosticBundle.test.js) · [`.github/ISSUE_TEMPLATE/01-bug-report.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/01-bug-report.yml)

- [x] Verified — `buildDiagnosticBundle` emits an allowlisted support snapshot; synthetic user, path, host, route and secret markers are absent in the builder test. The Info modal previews the same output read-only and tests clipboard copy. There is no downloaded file in this flow to verify; full server logs and operational state are not included in the public support snapshot · F23

### F24

**Security quick start conflicts with actual maturity** · P1 · Confirmed gap

The security configuration guide directs operators to appsettings files and enables NetworkGuard and PeerReputation. The inventory marks both design-only. The documented daemon configuration uses slskd.yml.

**Work and acceptance** — Replace the quick start with a daemon-validated example. Label prototypes visibly and test each claimed effect before describing it as protection.

**Evidence** — [`docs/security-configuration.md#L7`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security-configuration.md#L7) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/config.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/config.md)

- [x] Verified — The [guide](../security-configuration.md) labels both designs and replaces the obsolete quick start. The [offline HTTPS test](../../scripts/test-security-guide.py) loads the actual example, checks loopback listeners and successful and rejected logins for three provider combinations, and verifies conflict warnings without printing passwords. · F24

### F25

**Package privacy promises exceed the product guarantee** · P1 · Confirmed gap

Homebrew, Synology and TrueNAS copy advertises anonymous transports or enhanced anonymity. The security non-goals explicitly exclude end-to-end anonymity, and public DHT is on by default.

**Work and acceptance** — Describe each transport, exact traffic covered, dependencies and remaining disclosure. Apply the same copy review to package help, installer output and questions as to the main README.

**Evidence** — [`packaging/homebrew/README.md#L57`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/homebrew/README.md#L57) · [`packaging/synology-spk/scripts/postinst#L183`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L183) · [`packaging/truenas-scale/charts/slskdn/README.md#L63`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/README.md#L63) · [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md)

- [ ] In progress — The [catalog review](package-listings.md) records Docker Hub, AUR, Homebrew, Launchpad, COPR and Chocolatey gaps. The Docker overview and Arch prompt distinguish TCP proxy coverage from UDP discovery. obsolete Tor, I2P, privacy-layer and obfuscated-transport setup pages were withdrawn. The remaining 2025 Phase 12 and April hardening documents are labeled historical; package descriptions now identify the SnapeTech fork, and Synology translations no longer claim a private decentralized network. [Installation checks](../../scripts/check_install_notices.py) cover package instructions and compare discovery scope. The public Homebrew tap still lacks the caveat and the YunoHost catalog has no entry. [Local Debian and RPM prompts](../../packaging/linux/qualification-20261230.md#ubuntu-and-fedora-packaging) explain VPN and public discovery limits. Other external store listings need review · F25

### F34

**Security intake lacks a single discoverable policy** · P2 · Confirmed gap

The issue template links private reporting. No standard SECURITY.md appears in the checkout. Logging guidance and historical key-rotation notes serve different purposes.

**Work and acceptance** — Add supported versions, private reporting route, response process and remediation publication policy. Verify the private form is enabled. Link prior incident closure evidence without reproducing secrets.

**Evidence** — [`.github/ISSUE_TEMPLATE/config.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/config.yml) · [`docs/SECURITY-GUIDELINES.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY-GUIDELINES.md) · [`docs/SECURITY_KEY_ROTATION.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY_KEY_ROTATION.md)

- [x] Verified — [security policy](../../SECURITY.md) covers supported versions, private intake, coordinated publication and historical remediation limits. The GitHub repository private-vulnerability-reporting endpoint returned enabled on 2026-12-30 · F34

### F71

**There are two incompatible changelogs** · P1 · Confirmed gap

The root CHANGELOG.md still describes .NET 10 and private-only runners as unreleased. docs/CHANGELOG.md has the actual password warning. The project targets .NET 11 and the trusted push job uses hosted runners.

**Work and acceptance** — Make the root file a short pointer or generate both from one source. Verify a user landing on either file sees the same migration warning and latest release.

**Evidence** — [`CHANGELOG.md#L9`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/CHANGELOG.md#L9) · [`docs/CHANGELOG.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md) · [`global.json`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/global.json) · [`.github/workflows/security-audit.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml)

- [x] Verified — both changelog entry points announce the Web UI password migration, the canonical history remains intact, and `bash packaging/scripts/validate-packaging-metadata.sh` passes · F71

### F72

**A security link points to a missing file** · P2 · Confirmed gap

A relative-link scan of 103 top-level documents and package READMEs found one missing target, the security-claims review linked from the documentation index.

**Work and acceptance** — Point the index to the current implemented controls and non-goals. Add relative-link and anchor validation including generated release-page links.

**Evidence** — [`docs/README.md#L52`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/README.md#L52) · [`docs/security/implemented-security.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/implemented-security.md) · [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md)

- [x] Verified — `scripts/check-markdown-links.py` validates local Markdown destinations and generated-heading anchors for all tracked current docs and release-note fragments. Its fixture covers missing targets, missing anchors, duplicate headings, custom IDs, and ignored code examples. The baseline invokes it, and the 572-destination/642-file scan passes · F72

### F75

**Make fork identity unmistakable at installation** · P2 · Improvement

NOTICE, README and several manifests already say unofficial fork. The similar name, shared executable and service identifiers, and uneven store copy still create understandable confusion.

**Work and acceptance** — Put the fork name, publisher, upstream link, service collision, default networking and support destination together on every install page. Keep existing identifiers as compatibility aliases where necessary.

**Evidence** — [`NOTICE`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/NOTICE) · [`packaging/winget/snapetech.slskdn.locale.en-US.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/winget/snapetech.slskdn.locale.en-US.yaml) · [`packaging/cloudron/CloudronManifest.json`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/cloudron/CloudronManifest.json) · [`packaging/debian/control`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/debian/control)

- [x] Verified — [26 maintained install sources](../../scripts/check_install_notices.py) put the fork, publisher, upstream, possible service and data collisions, public discovery defaults and support together. Metadata validation passed. External store publication is tracked separately under F73 · F75


## W03

**Credentials and collection permissions** · [Execution steps](slskdn-remediation-plan.md#w03)

### F26

**Users can reach login with no recovery directions** · P1 · Confirmed gap

The login form provides inputs and API errors without a pointer to the per-start password location. Debian and Linux completion text points to the Web UI without explaining the new credential.

**Work and acceptance** — Show static first-login help without revealing any live secret or local server path. Cover Docker, native service and Flatpak. Test a first-time user can sign in with only the installer output.

**Evidence** — [`src/web/src/components/LoginForm.jsx#L133`](https://github.com/snapetech-org/slskdN/blob/main/src/web/src/components/LoginForm.jsx) · [`packaging/debian/postinst`](https://github.com/snapetech-org/slskdN/blob/main/packaging/debian/postinst) · [`packaging/linux/install-from-release.sh#L410`](https://github.com/snapetech-org/slskdN/blob/main/packaging/linux/install-from-release.sh) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md)

- [ ] In progress — the login screen now links to the public first-run guide without exposing a secret or filesystem path. Docker/native recovery steps are in `docs/getting-started.md`; Flatpak password-file guidance is linked there. Linux, Debian and Proxmox completion output now explains password setup before service start and points to recovery help. The [Linux fixture](../../scripts/test-web-login.sh) used the printed account and URL with an operator-set YAML password on two starts. [Docker](../../scripts/test-container-privacy.py) passed on bind and managed storage. The [Flatpak bundle](flatpak-362.json) passed on isolated loopback. A first-time operator must still verify these instructions independently · F26

### F27

**Configuration precedence can surprise upgrades** · P1 · Verify behavior

YAML loads after environment variables. A pre-existing legacy YAML value can mask SLSKD_PASSWORD. The live login test changes the environment with no competing YAML password.

**Work and acceptance** — Add a non-secret source indicator and mixed-source tests for Docker recreation, CLI override, empty values, old YAML and stored integrations. Warn if a supplied password is being overridden.

**Evidence** — [`src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [x] Verified — [six isolated starts](../../scripts/test-password-recreation.sh) passed locally with an existing YAML password, CLI precedence, legacy slskd, blank YAML with a nonempty environment, both blank, and a replacement environment password. The suite checks source warnings, rejects obsolete credentials, checks logs for fixture secrets and confirms a stored API key still works. [Audit 137](https://github.com/snapetech-org/slskdN/actions/runs/52804431890) exposed a startup failure for unmapped Docker users. After the [launcher fix](../../packaging/docker/slskdn-container-start), UID 1001 started with authentication enabled and all six local amd64 release-image recreations passed with HOME=/ · F27

### F28

**Existing credentials and sessions need lifecycle evidence** · P1 · Verify behavior

The daemon login test proves rejection of the old password and acceptance of the new one. It does not reuse a prior authenticated token after rotation or exercise OIDC and API-key clients.

**Work and acceptance** — Define the intended session policy for password change, restart, revocation and OIDC recovery. Test those boundaries with existing sessions, browser tabs and integrations.

**Evidence** — [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`src/slskd/Core/Security/SecurityService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/SecurityService.cs) · [`docs/oidc-authentication.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/oidc-authentication.md)

- [x] Verified — docs now match the code: one-hour JWT default, 32–255-character signing key, password changes affect new sign-ins, logout revokes the current JWT, signing-key rotation plus restart invalidates JWT sessions, and API keys remain independent. Hosted run #100 passed the daemon smoke checks for existing JWT survival through password change, old-password rejection/new-password acceptance, logout revocation and invalidation after restart. The local daemon smoke also verified that logout leaves a separate JWT valid and a read-only API key cannot log out, survives password changes, logout and restart, and stops working after removal. Run #129 passed shared logout across tabs and independent callback-token survival. The [local provider exchange](../../scripts/test-oidc-recovery.py) reproduced a lost return path. After the callback fix, [run #132](https://github.com/snapetech-org/slskdN/actions/runs/52788169099/job/163394183619) passed the provider and browser tests. PKCE, signed ID tokens, cancelled and denied logins, independent local access, logout and fresh sign-in passed. This covers the standard code flow. Apple form-post and vendor-specific deployments were not exercised · F28

### F29

**An expired bootstrap file can remain** · P2 · Confirmed gap

InitialWebPassword returns early when a real password is configured. It does not retire its previous temporary file there. The old value is rejected in the restart test, but the file can mislead an operator.

**Work and acceptance** — Identify and retire only application-owned stale bootstrap material. Test temporary-to-permanent transition, existing files and restart. Keep credentials out of logs.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L16`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L16) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh)

- [x] Verified — startup retires the old temporary Web UI password only when its contents match the generated 48-character uppercase-hex format and the path is a regular file. Unknown contents and symlinks are preserved. Hosted run #94 passed the transition, preserved-file and symlink tests · F29

### F30

**Windows and container privacy vary by filesystem** · P2 · Verify behavior

Unix bootstrap creation requests 0600. Windows previously inherited directory permissions. The container uses umask 0022 and an optional strict directory policy. NAS ACL and bind-mount behavior need separate proof.

**Work and acceptance** — Run a non-owner access matrix against app state, config, temporary credential, backups and logs. Do not alter the ownership of an existing music collection.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L24) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md) · [`packaging/docker/slskdn-container-start`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/docker/slskdn-container-start) · [`Dockerfile#L112`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L112)

- [ ] In progress — the Linux launcher with a 0755 bind mount and 0022 mask previously left the configuration and backup at 0644. After [private first creation](../../src/slskd/Bootstrap/StartupFileSystem.cs) and [atomic API saves](../../src/slskd/Core/API/Controllers/OptionsController.cs), a fresh config, backup and temporary password were 0600. A second UID with and without group membership could read none of them. Existing files keep their modes. A 0755 parent previously exposed the sampled database and logs. New Unix state directories now request 0700. The [Docker check](../../scripts/test-container-privacy.py) passed on both a Linux bind mount and an anonymous local volume under a 0755 app root with umask 0022. Owner login and save succeeded. Same-group and unrelated-group non-owners could read the control file and none of the five sensitive targets, including the live database and log. See [directory guidance](../installation/container-security.md). The [bind fixture](../../scripts/test-container-privacy.py) keeps its host parent private while both test groups can read the public control. Both Docker storage modes passed again. [NAS NFSv4.2 mode checks](verification-362.md#native-checks-on-december-31) passed with both non-owner identities. The [Windows check](verification-362.md#windows-launcher-and-storage-checks) rejects unsupported ACLs before writing private data. Native non-owner access and NAS-specific ACLs remain unverified. The unpublished .363 Linux x64 payload passed bind and volume privacy tests in the [December 31 rehearsal](slskdn-handoff.md#six-archive-rehearsal); this does not establish Windows NTFS or NAS-specific ACL behavior. · F30

### F31

**Collection immutability needs end-to-end proof** · P1 · Verify behavior

Share guards parse aliases and exclusions. The loopback test uses a fixture. Neither fact by itself establishes that every install leaves an existing collection unchanged.

**Work and acceptance** — Run browse, upload, scan, download replacement, cleanup and optional remediation with a read-only synthetic library. Compare paths, hashes and permissions before and after on each supported filesystem.

**Evidence** — [`src/slskd/Shares/SharePathGuard.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Shares/SharePathGuard.cs) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs) · [`scripts/test-core-soulseek-journeys.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-core-soulseek-journeys.sh)

- [ ] In progress — the E2E journey exercises browse, search, download and sender upload with the complete synthetic collection tree read-only, checks source bytes and write bits, restores permissions and compares the full tree snapshot. All three browser journeys passed in run #108. Share scan, upload and cleanup assertions are covered; a separate Linux tmpfs test on c92c5083b used read-only bind mounts with private writable downloads and staging. Paths, contents and mode hashes matched before and after cold scans and concurrent rescans at 0, 2,000 and 50,000 files, with optional features disabled and enabled. The [storage replay](../../scripts/test-storage-review.py) on Linux tmpfs and Btrfs verified both APIs reject a metadata-free repair with HTTP 400 after a live scan. Issue state, paths, contents, modes, ownership and modification times matched afterward. [Service tests](../../tests/slskd.Tests.Unit/LibraryHealth/LibraryHealthRemediationServiceTests.cs) cover blocked shares, invalid batches and album completion outside shares. The [Linux filesystem matrix](slskdn-handoff.md#read-only-collections-and-repairs) passed real peer transfers, clean and rejected replacement, concurrent staging and simulated batch repairs on ext4, XFS, Btrfs, NTFS3, exFAT and tmpfs. [macOS APFS and SMB](verification-362.md#native-checks-on-december-31) passed. Recording lookup tests check artist credits and identity before download. Automatic repair now verifies the staged audio against the requested recording before replacement. FFmpeg and Chromaprint processed synthetic audio with simulated AcoustID responses. Missing and mismatched recordings preserved the destination. Native Windows and complete provider-backed repairs remain. The [active load test](../../scripts/test-library-load.py) verified the read-only tree fingerprint again after six real WAV uploads. · F31

### F32

**Separate read access from optional write features** · P2 · Improvement

Remote file management defaults off, but the product also contains file deletion, auto-tagging and library remediation. The inventory labels these workflows experimental.

**Work and acceptance** — Expose read-only status and destination overlap in setup. Offer a dry run and recovery path for deliberate changes. Test a read-only library plus writable incoming and staging folders.

**Evidence** — [`src/slskd/Core/Options.cs#L227`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L227) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/docker-download-permissions.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/docker-download-permissions.md)

- [x] Verified — Setup Health and the [Linux preview](../docker-download-permissions.md#review-storage-before-changing-it) expose access and overlap. The [mounted test](../../scripts/test-storage-review.py) passed read-only library, writable incoming and staging, bind aliases, file collisions, duplicates, missing and indirect paths, no-write preview and restoring an original file. Other platforms report unknown where access cannot be determined. · F32


## W04

**Charts and configuration bindings** · [Execution steps](slskdn-remediation-plan.md#w04)

### F03

**TrueNAS generates invalid Service protocols** · P1 · Confirmed gap

The chart inserts HTTP and HTTPS directly into Service.spec.ports[].protocol. Kubernetes requires TCP, UDP or SCTP there. The default HTTP service alone triggers the mismatch.

**Work and acceptance** — Use TCP and keep application protocols separate. Render default and HTTPS-enabled variants and pass Kubernetes server-side dry-run before advertising this chart.

**Evidence** — [`packaging/truenas-scale/charts/slskdn/values.yaml#L19`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml#L19) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12) · [Kubernetes Service](https://kubernetes.io/docs/reference/kubernetes-api/core/service-v1/)

- [x] Verified — both charts render TCP for Web traffic. Kubernetes 1.34.1 accepted all ten strict server dry runs covering defaults, HTTPS with writable shares, read-only shares, disabled DHT and custom ports. The first attempt exposed container-only fields on the TrueNAS pod. The templates now omit them at pod level even with previous values. See [repeat instructions](slskdn-remediation-plan.md#w04) · F03

### F04

**23 advertised settings need runtime binding checks** · P1 · Verify behavior

Both chart values files list the same 32 SLSKD names. 23 have no matching literal or option attribute in the inspected daemon, Dockerfile or launcher. Mesh, privacy and API switches are among them. Dynamic mappings need a runtime check.

**Work and acceptance** — Bind or remove every unmatched key. Change one value at a time and assert the effective server option and observable behavior. Do not offer a privacy switch without that proof.

**Evidence** — [`packaging/helm/slskdn/values.yaml#L39`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L39) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101)

- [x] Verified — Both charts omit invalid zero limits. [Rendered values](../../scripts/test-helm-runtime.py) passed 48 daemon starts with real bind mounts. [Eight transfers](slskdn-handoff.md#offline-checks-on-december-30) exercised both speed limits independently, peer sockets, read-only shares and writable destinations. No unsupported privacy switch is offered. · F04

### F05

**Credential handling varies by installer** · P1 · Confirmed gap

The Helm guide puts a Soulseek password in a command argument. Both deployment templates write literal environment values. Neither default values file offers a dedicated Web UI secret reference.

**Work and acceptance** — Offer existingSecret and secretKeyRef for both accounts. Verify rendered examples have no literal secret and a clean install has documented Web UI recovery.

**Evidence** — [`packaging/helm/slskdn/README.md#L20`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/README.md#L20) · [`packaging/helm/slskdn/templates/deployment.yaml#L37`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/deployment.yaml#L37) · [`packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35)

- [x] Verified — Both charts [reject empty keys and literal overrides](../../scripts/check-helm-config-bindings.py). The [retained-profile checks](../../scripts/test-helm-runtime.py) verified first login, restart, rotation and recovery with two separate custom Secret keys per chart. [Helm](../../packaging/helm/slskdn/README.md#first-login-and-recovery) and [TrueNAS](../../packaging/truenas-scale/charts/slskdn/README.md#first-login-and-recovery) document recovery. Scope is the rendered chart and daemon, without a live cluster. · F05

### F15

**Synology generated config does not match the main examples** · P1 · Verify behavior

The template and installer use soulseek.listen.port and directories.shared. The canonical settings are soulseek.listen_port and shares.directories. Its firewall script expects TCP 2234.

**Work and acceptance** — Generate from the current schema, confirm actual bound addresses and share list, check TCP and UDP separately, and test login after DSM restart. Label unsupported DSM versions.

**Evidence** — [`packaging/synology-spk/scripts/postinst#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L42) · [`packaging/synology-spk/conf/slskd.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/conf/slskd.yml) · [`packaging/synology-spk/scripts/common#L133`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/common#L133) · [`config/slskd.example.yml#L520`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/config/slskd.example.yml#L520)

- [ ] In progress — [Linux fixture](../../scripts/test-synology-runtime.py) reproduced wildcard HTTP and HTTPS listeners and the incorrect first-login path. Both SPK configurations now bind 5030/5031 to loopback, omit the automatic admin firewall opening and use config/data/security. Fresh login, exact shares and directories, separate TCP and UDP 50300 listeners and persistent login after daemon restart passed. The [guide](../../packaging/synology-spk/README.md) covers upgrades and unsupported versions. Native DSM installation, upgrade and reboot remain unverified · F15

### F16

**Peer ports are not exposed by either chart Service** · P2 · Confirmed gap

Both Services publish web ports only. Chart defaults choose 2234 for Soulseek while the main Docker path uses 50300. A custom port can be valid, but incoming peers need a matching route.

**Work and acceptance** — Provide explicit optional TCP and UDP peer services and examples for NAT. Verify configured listener, service, forwarded port and advertised endpoint agree.

**Evidence** — [`packaging/helm/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/service.yaml) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml) · [`packaging/helm/slskdn/values.yaml#L52`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L52)

- [x] Verified — Both charts passed the [isolated K3s test](slskdn-handoff.md#peer-forwarding). The advertised TCP endpoint accepted connections through NAT and the UDP listener returned matching DHT replies at both default and custom ports. · F16

### F17

**Read-only override is ambiguous** · P2 · Confirmed gap

Both deployment templates apply default true to a Boolean readOnly field. Helm treats false as empty, so an explicit false is silently converted to true. The safer default should remain.

**Work and acceptance** — Make the read-only rule explicit and immutable, or honor an intentional override with a warning and separate target. Test omitted, true and false renders.

**Evidence** — [`packaging/helm/slskdn/templates/deployment.yaml#L60`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/deployment.yaml#L60) · [`packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L54`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L54) · [Helm defaults](https://helm.sh/docs/chart_template_guide/function_list/)

- [x] Verified — both charts render omitted/default `true`, explicit `true`, and explicit `false`; the docs warn that `false` grants write access. `python3 scripts/check-helm-config-bindings.py` passed · F17

### F68

**String checks miss behavioral drift** · P2 · Confirmed gap

Feature coherence checks selected terms and files. Config drift checks representative examples. Both passed despite contradictory chart keys and deployment instructions.

**Work and acceptance** — Generate a schema from the actual binder. Validate examples and manifests against it. Add failed-fixture tests for unsupported settings and stale claims, then check effective state from a running daemon.

**Evidence** — [`scripts/audit-feature-coherence.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/audit-feature-coherence.sh) · [`scripts/check-config-option-drift.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/check-config-option-drift.sh) · [`packaging/scripts/validate-packaging-metadata.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/scripts/validate-packaging-metadata.sh)

- [x] Verified — the [daemon provider](../../src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs) supplies the [deployment schema](../../config/environment-bindings.json) with 282 names and 289 destinations. [Four negative fixtures](../../scripts/test_helm_bindings.py), shipped YAML binding tests, both chart defaults and rendered manifests, and [48 isolated daemon starts](slskdn-handoff.md#local-verification) passed · F68


## W05

**DHT and configuration persistence** · [Execution steps](slskdn-remediation-plan.md#w05)

### F35

**Default administrators cannot save the in-app switch** · P1 · Confirmed gap

Public DHT is intentionally on. Remote configuration defaults off, and the Policies save button is disabled in that state. The shortcut and YAML examples help but do not meet the default in-app opt-out goal.

**Work and acceptance** — Keep public discovery on. Provide a narrowly authorized local admin control independent of full YAML editing, with restart guidance. For managed installs, explain which source controls the value. Verify a fresh install can opt out without exposing general config editing.

**Evidence** — [`src/slskd/Core/Options.cs#L219`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L219) · [`src/web/src/components/System/AdminPolicies/index.jsx#L1718`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L1718) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md)

- [x] Verified — the shipped comments-only file reproduced HTTP 400. The [fresh daemon check](../../scripts/test-web-login.sh) now confirms public mode by default, an administrator save with a restart prompt, disabled mode after restart and HTTP 403 for broad YAML access before and after. Runs #97 and #111 cover the UI control and active versus saved state. [Managed install guidance](../runtime-feature-gating.md#for-managed-configuration) covers overrides and read-only files · F35

### F36

**Unrelated validation can block DHT-only changes** · P1 · Confirmed gap

The form computes a global missing-fields list. The save button checks that list before the two-key DHT-only path runs. Other sections can therefore prevent a valid privacy change.

**Work and acceptance** — Validate just the section being saved. Exercise a DHT-only change while a different section has an unfinished draft. Keep the draft intact and confirm the saved YAML diff.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.jsx#L350`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L350) · [`src/web/src/components/System/AdminPolicies/index.jsx#L422`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L422) · [`src/web/src/components/System/AdminPolicies/index.jsx#L1718`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L1718)

- [x] Verified — after run #95 exposed the disabled general Save YAML button, the dedicated Save DHT action was added. Hosted run #97 passed the Web UI regression that saves DHT while an incomplete webhook draft remains intact and confirms the general YAML endpoint is not called · F36

### F37

**Multi-setting saves still write unrelated values** · P1 · Verify behavior

The special case applies only to enabled and LAN-only. A combined edit follows a broad setIn path. That can turn inherited defaults into explicit settings even when the user touched two fields.

**Work and acceptance** — Track changed paths for all sections. Test mixed changes with custom keys, comments, omitted defaults and externally supplied values. Reopen and compare effective options after restart.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.jsx#L422`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L422) · [`src/web/src/components/System/AdminPolicies/index.jsx#L558`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L558) · [Issue 277](https://github.com/snapetech-org/slskdN/issues/277) · [Issue 314](https://github.com/snapetech-org/slskdN/issues/314) · [Issue 318](https://github.com/snapetech-org/slskdN/issues/318) · [Issue 427](https://github.com/snapetech-org/slskdN/issues/427)

- [x] Verified — [guided editor tests](../../src/web/src/components/System/AdminPolicies/index.test.jsx) cover mixed edits and retained custom keys. The [daemon round trip](../../scripts/test-web-login.sh) passed locally with DHT port 50421, 22 upload slots, an unchanged named API key and inline comment, and an inherited upload limit of 731 after restart. The saved file matched byte for byte and omitted the inherited setting · F37

### F38

**Concurrent edits and alternate key spellings need round trips** · P2 · Verify behavior

The UI reads several DHT aliases, then writes canonical dht keys. It fetches current YAML before saving while using the displayed form as the comparison baseline.

**Work and acceptance** — Test dht, dhtRendezvous and supported casing styles, two tabs, stale forms and external edits. Surface conflicts and preserve the untouched settings.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.jsx#L191`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L191) · [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs)

- [x] Verified — [controller tests](../../tests/slskd.Tests.Unit/Core/API/OptionsControllerTests.cs) cover four spelling styles, ambiguous aliases, external edits and unchanged backups. The daemon returned 409 for stale switches and 412 for stale YAML. The two-tab case in [#133](https://github.com/snapetech-org/slskdN/actions/runs/52790808026/job/163403241534) passed the conflict message, first save and restart assertions. A separate transfer test failed in that run · F38

### F39

**Exposure notice depends on a running engine** · P2 · Confirmed gap

Network hides its public notice until stats show a running DHT. IsDhtRunning means Ready. The dismissal is stored under one browser-local key. Configuration intent, initial contact and healthy operation are different states.

**Work and acceptance** — Show configured public mode while bootstrapping and when unhealthy. Display saved versus active mode and pending restart. Scope acknowledgment to the node and material settings changes.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L316`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L316) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180)

- [x] Verified — [Network tests](../../src/web/src/components/System/Network/index.test.jsx) cover startup, unhealthy status, active versus saved switches and acknowledgments scoped to the current host, path and exposure settings. [The daemon test](../../scripts/test-web-login.sh) reproduced a missing pending policy after an external edit. Edit, revert and restart now pass. [Controller tests](../../tests/slskd.Tests.Unit/Core/API/OptionsControllerTests.cs) verify that reverting a policy retains other restart reasons. [Run #135](https://github.com/snapetech-org/slskdN/actions/runs/52794872388/job/163417281335) passed the browser restart cycle · F39

### F40

**LAN-only wording overstates isolation** · P2 · Confirmed gap

The UI says LAN-only DHT is isolated and refers to trusted local peers. Documentation permits other transports and connections to known peers. Public DHT off does not imply total network isolation.

**Work and acceptance** — Rename the message to describe public discovery precisely. List enabled transports, known-peer behavior, STUN and local advertising independently. Verify each displayed state matches the daemon.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L371`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L371) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [x] Verified — The [network panel](../../src/web/src/components/System/Network/NetworkServices.jsx) reports discovery, transport settings, QUIC availability, STUN and local advertising separately. The [two-peer check](../../scripts/test-mesh-discovery.py) confirmed configured switches, a known-peer download and independent STUN traffic. [mDNS](../../scripts/test-lan-activity.py) passed three states. [DHT packet counts](../../scripts/test-dht-egress.py) were 1068, 0, 0 and 1308 for public, restricted, off and restored modes. Tor and I2P are reported only as configured · F40

### F41

**No browser proof of the complete switch lifecycle on main** · P1 · Verify behavior

The focused policy tests check the YAML change. The three hosted browser scenarios do not toggle public, LAN-only and off on a fresh instance, restart and check the result.

**Work and acceptance** — Add that workflow with controlled test routers and outbound counters. Assert no public bootstrap, lookup or announce in LAN-only and off modes, and successful ordinary transfers in both.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs)

- [x] Verified — [run #135](https://github.com/snapetech-org/slskdN/actions/runs/52794872388/job/163417281335) passed the browser policy cycle and real transfers in LAN-only and off modes. A separate [Linux network namespace test](../../scripts/test-dht-egress.py) reused the app directory across four 45-second observations with all routes terminating on loopback. Public controls counted 1,072 and 1,308 bencoded UDP packets including 96 get_peers and 48 announce_peer queries each. LAN-only and off each recorded zero packets and zero router queries. This measures DHT discovery only · F41

### F42

**DHT stall fix needs evidence at the reported timescale** · P1 · Verify behavior

Issue 458 describes a 4.6-day stall. Main bounds announcement waits and has a stalled-bootstrap recovery test. The sole issue reply gives no build or duration. The three browser scenarios use a local fixture.

**Work and acceptance** — Run deterministic lost-response and restart tests, then a five-day controlled soak with periodic progress assertions. Record last successful announce, recovery count, sockets and memory. Link results to 209 and 458.

**Evidence** — [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 209](https://github.com/snapetech-org/slskdN/issues/209) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101)

- [ ] In progress — recovery attempts, reason/time, last-ready time and last successful DHT contact are exposed by the status API. Contact time advances only after a completed DHT peer query or announce. The Linux collector fsyncs announce/contact timestamps, recovery count, RSS and socket FDs; all five collector guard tests and the stalled-router engine-replacement test passed in [#125](https://github.com/snapetech-org/slskdN/actions/runs/52715677745) within 660 backend tests with zero failures or skips. The corrected Linux run dropped 72 requests during a 90-second outage. Peer queries and successful announcements resumed by 15:31:47 UTC on Dec 30. The 120-hour interval remains pending · F42

### F43

**Show network behavior at a glance** · P2 · Improvement

Multiple experimental feature gates default true. Individual services have additional requirements. Users cannot infer effective traffic from feature flags alone.

**Work and acceptance** — Add one screen showing configured, active, last contact and disable path for each network service. Offer a reversible Soulseek-only preset based on the documented reduction profile. Preserve the normal public-DHT default.

**Evidence** — [`src/slskd/Core/Options.cs#L1918`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L1918) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [x] Verified — [Network Configuration](../../src/web/src/components/System/Network/NetworkServices.jsx) separates configured state, activity, time and disable controls for the eight listed services. The [daemon](../../src/slskd/Core/NetworkActivity.cs) timestamps observed operations for Pods, federation, Virtual Soulfind, signals and multi-source downloads. Recent means under five minutes for the four event-based indicators. Missing observations remain unknown. [Daemon](../../tests/slskd.Tests.Unit/Core/API/NetworkControllerTests.cs) and [UI](../../src/web/src/components/System/Network/index.test.jsx) tests cover expiry, missing data and conflicting switch values. [Profile tests](../../src/web/src/lib/networkProfile.test.js) cover safe restoration of the [documented reduction profile](../runtime-feature-gating.md#explicit-reduction-profile) without changing the public DHT default · F43

### F33

**VPN and proxy coverage needs route-level evidence** · P2 · Verify behavior

VPN agent installation and activation are different steps. The network inventory includes DHT, STUN, mesh, peer traffic and external services with distinct controls.

**Work and acceptance** — Publish which paths each mode covers. Verify IPv4, IPv6, DNS, startup, disconnect, route change and recovery in an isolated lab. Show degraded status when expected routing is absent.

**Evidence** — [`src/slskdN.VpnAgent/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskdN.VpnAgent/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md) · [`tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs)

- [x] Verified — The [routing matrix and measured results](../../src/slskdN.VpnAgent/README.md#check-linux-routes-locally) document each mode. The [isolated Linux lab](../../scripts/test-vpn-routes.py) passed eight IPv4, IPv6 and DNS checks across startup, route overrides, tunnel loss and recovery. The local diagnostic detected bypass and warned about resolver exceptions. This scope excludes provider and native firewall certification · F33

### F73

**Network defaults conflict with policy prose** · P2 · Confirmed gap

The non-goals document says security-sensitive features must be opt-in and defaults should avoid unexpected publication. Runtime docs and the README explicitly describe public DHT as on.

**Work and acceptance** — Describe the intentional exception and exact data involved. Document how to opt out before first launch versus after startup. Carry the notice into all installation channels.

**Evidence** — [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md)

- [ ] In progress — The [public descriptions](package-listings.md) still omit important notices. Both AUR recipe summaries and the Docker overview now include pre-launch guidance in source. the security non-goals now names public DHT as a default-on exception and identifies IP/port exposure. README, Docker, package guides and first-party metadata disclose the default and opt-out; the packaging validator checks the identity/disclosure markers, and the changelog announces the Save DHT restart notice. The [guarded installer](../../packaging/linux/install-from-release.sh) supports --skip-public-dht before startup. The [packet replay](../../scripts/test-dht-egress.py) observed zero public DHT dictionaries with its generated configuration and positive controls of 1,072 and 1,208. Both [YunoHost choices](../../scripts/test-yunohost-discovery.py) matched the running .362 policy. [Debian and RPM installation](../../packaging/linux/qualification-20261230.md#ubuntu-and-fedora-packaging) displayed the opt-out before the start command. External listings remain unverified · F73


## W06

**Connection recovery and transfers** · [Execution steps](slskdn-remediation-plan.md#w06)

### F44

**Issue 201 still reports failures in the reporter's environment** · P1 · Verify behavior

The reporter's final update still described later disconnects and empty System Info. The browser journey now exercises two disconnect/reconnect cycles and checks that System Info updates live before reload. It does not yet match the reported duration, proxy and transfer conditions, or have reporter confirmation.

**Work and acceptance** — Simulate server loss, repeated reconnect, idle tabs, reverse proxy and delayed state while transfers run. Check live status before and after reload and collect a time series. Record build, environment and duration before closing the verification gap.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [`src/web/e2e/core-soulseek-journeys.spec.ts#L400`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts#L400) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [x] Verified — Repeated reconnects with a delayed earlier response and malformed frames passed the component test. The [app regression](../../src/web/src/components/App.test.jsx) retains navigation focus through stale, authenticating and restored snapshots. [#132 on 1c1c1370a](https://github.com/snapetech-org/slskdN/actions/runs/52788169099/job/163394183619) passed two reconnect cycles each on direct (6.555 s) and delayed reverse-proxy (50.108 s) paths using hosted Linux, Chromium and local Soulfind. After both server sockets dropped, the resumed tab showed the outage at 4.148 s and both peers recovered automatically by 15.012 s. Downloads matched before and after reload. [#133](https://github.com/snapetech-org/slskdN/actions/runs/52790808026/job/163403241534) interrupted a 16 MiB download at 65,535 bytes. Both peers reconnected in 8.057 seconds, but no completed download was observed within the next 90 seconds. [#134](https://github.com/snapetech-org/slskdN/actions/runs/52792959729/job/163410693405) observed progress from 144,177 to 1,559,733 bytes across the outage. The transfer stayed active and timed out without triggering a retry. [#135 on 21cbf99c6](https://github.com/snapetech-org/slskdN/actions/runs/52794872388/job/163417281335) passed a 71.133-second proxied journey. The resumed tab showed the outage within 176 ms. Both peers reconnected in 11.053 seconds. The same transfer advanced from 65,535 to 1,520,412 bytes and finished at 4,194,304 bytes with an exact match without requeueing. A second transfer passed after reload. A [127.52-second transfer](browser-20261231/README.md#connection-recovery) survived five server interruptions and matched exactly. System Info recovered live and after reload. The [fixed-build idle replay](browser-20261231/README.md#proxy-interruptions-during-an-idle-session) verified proxy loss, delayed state, keyboard retry, live System Info and reload over a 36 MiB transfer. This verifies the simulation only. Reporter confirmation remains unavailable. · F44

### F45

**UI can report transport connection before login** · P1 · Verify behavior

SystemOverview selects Connected when isConnected is true, before testing isLoggingIn. Setup Health similarly reports connected state. A socket and authenticated Soulseek session can differ.

**Work and acceptance** — Use explicit disconnected, connecting, authenticating, authenticated, stale and retry states. Exercise each with delayed events and prove search readiness matches the displayed status.

**Evidence** — [`src/web/src/components/System/Info/SystemOverview.jsx#L6`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SystemOverview.jsx#L6) · [`src/web/src/lib/setupHealthCheck.js#L105`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js#L105)

- [x] Verified — The [overview and Search test](../../src/web/src/components/Search/Searches.test.jsx) verified eleven delayed updates spanning all six phases, including stale authenticated data, both retry conditions and repeated login. Only authenticated state enabled Search. The deferred URL submitted once. [Hub tests](../../src/web/src/components/App.test.jsx) cover reconnect and delayed snapshots. · F45

### F46

**Blank and stale pages need recovery coverage** · P2 · Verify behavior

Issues 148, 200 and 223 describe browser or System failures. Current overview has fallback text, but a populated component in one successful run does not cover failed initial loads and recovery.

**Work and acceptance** — Test cold cache, stale PWA assets, background tab wake, service restart, lost state events, expired login and a URL prefix. Require useful error text and a recovery path without clearing browser data.

**Evidence** — [Issue 148](https://github.com/snapetech-org/slskdN/issues/148) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 223](https://github.com/snapetech-org/slskdN/issues/223) · [Issue 348](https://github.com/snapetech-org/slskdN/issues/348) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [x] Verified — Invalid HTTP snapshots offer recovery and a later valid push clears the warning. [Connection controls](../../src/web/src/components/ConnectionStatusMenuItem.test.jsx) retain focus and ignore stale actions until a new snapshot enables them. [route recovery](../../src/web/src/components/RouteRecovery.jsx) keeps navigation and manual refresh available after a failed lazy import. [Prefix and session tests](../../src/web/src/components/RouteRecovery.test.jsx) and app-scoped worker retirement tests passed locally. [Browser fixture](../../src/web/e2e/core-soulseek-journeys.spec.ts) serves a missing chunk then restores it. [App tests](../../src/web/src/components/App.test.jsx) now exercise a missed first event, reconnect on a prefixed route, late wake responses, transport loss, recovery text and confirmed session expiry. The [Chrome replay](browser-20261231/README.md#connection-recovery) verified a direct URL prefix, missing chunk recovery, idle daemon restart and session rejection followed by login. The [cache and proxy replay](browser-20261231/README.md#proxy-interruptions-during-an-idle-session) verified stale worker cleanup. Wake tests cover an exhausted hub, late events and focus. The [passthrough replay](browser-20261231/README.md#connection-status-with-web-authentication-disabled) reproduced and fixed a missing initial connection. Chrome recovered the correct state after a daemon restart. Three [background wake trials](browser-20261231/README.md#background-wake-and-prefixed-search) recovered without reload after prolonged hub outages. Corrected lazy asset paths restored Search through a prefix at 200% zoom. · F46

### F47

**Real migration snapshots need a promotion test** · P1 · Verify behavior

Issue 436 concerned an upstream database missing StartOffset after migration. A focused migration test exists. It is outside the main push filter, and a clean database does not prove an in-place upgrade.

**Work and acceptance** — Use sanitized upstream and prior fork snapshots with active history. Verify backup, interrupted restore, second migration, row counts, resume and a working rollback on the packaged build.

**Evidence** — [Issue 436](https://github.com/snapetech-org/slskdN/issues/436) · [`tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md)

- [x] Verified — [Four active transfer migrations](../../packaging/linux/qualification-20261230.md#active-transfer-migration) from upstream 0.26.2 and fork .362 on Linux x64 preserved the original row, resumed at the exact saved length and verified the completed bytes on upgrade and rollback. Both interrupted upstream restores replayed successfully. The local backend package passed 123 migration and download tests · F47

### F48

**Aliased uploads need the same two-peer test as plain shares** · P1 · Verify behavior

The external patch for 449 and lifecycle tests cover alias resolution. The hosted journey shares a single plain fixture directory. The old bug was specific to aliases and nested exclusions.

**Work and acceptance** — Extend the journey to two aliases, nested exclusions, reindexing and a renamed folder. Verify successful permitted upload, unavailable excluded file and matching bytes on both ends.

**Evidence** — [Issue 449](https://github.com/snapetech-org/slskdN/issues/449) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts)

- [x] Verified — [#130](https://github.com/snapetech-org/slskdN/actions/runs/52782736438) observed a stale peer listing before cache publication. The reader now waits for active publication and uses the length of the open stream. [#131](https://github.com/snapetech-org/slskdN/actions/runs/52784101747/job/163380239732) passed the full rename and transfer journey after the fix. Security audit run [#115](https://github.com/snapetech-org/slskdN/actions/runs/52698005510) on `797078e7da13829730c0b2c3bd7ef32922a0b23e` completed all five jobs. The regression stage passed 660 backend tests (0 failed, 0 skipped), 55 Web tests, and all three browser journeys. The two-peer scenario exercised two aliases, a nested exclusion, a folder rename and share rescan; it confirmed the excluded file stayed out of browse results, downloaded the refreshed permitted file, compared received bytes with the source, and confirmed the sender recorded the exact upload bytes · F48

### F49

**Transfer fairness and recovery need sustained testing** · P2 · Verify behavior

Issue 438 and earlier network reports concern remote queues. A single successful transfer says little about fairness across busy peers.

**Work and acceptance** — Keep one peer remotely queued while another offers data. Assert per-user limits, useful progress, cancellation, retries, slot recovery and no duplicate finished files after restart.

**Evidence** — [Issue 438](https://github.com/snapetech-org/slskdN/issues/438) · [Issue 194](https://github.com/snapetech-org/slskdN/issues/194) · [`tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs)

- [x] Verified — The [four-peer test](../../scripts/test-chart-transfers.py) kept one download remotely queued while a second user sent data. A second file from that user stayed local until cancellation freed the slot. Retry succeeded after the 30-second cooldown. After receiver restart, three byte-identical outputs each had a single success record. [Download service tests](../../tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs) also cover late cancellation writes. · F49

### F50

**Disk and database growth need a long-run budget** · P2 · Verify behavior

Issues 120 and 352 raise database size and transfer retention. Existing indexes and cleanup changes should be measured under realistic churn.

**Work and acceptance** — Replay large queues and search histories. Publish steady-state DB, WAL, cache, memory and I/O growth. Verify cleanup preserves active records and user-selected history.

**Evidence** — [Issue 120](https://github.com/snapetech-org/slskdN/issues/120) · [Issue 352](https://github.com/snapetech-org/slskdN/issues/352) · [`docs/transfer-operations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/transfer-operations.md)

- [x] Verified — The [three-cycle Btrfs replay](slskdn-handoff.md#live-retention-across-three-sweeps) verified 111 live downloads byte for byte. Each sweep preserved 6,200 selected transfer identities and 200 recent searches while pruning old tombstones and searches. Both SQLite checks passed. The report includes DB, WAL, populated cache, RSS and receiver I/O across 180 samples. [Single-cycle churn](../../scripts/test-retention-runtime.py) separately exercised simultaneous history updates · F50

### F51

**Concurrent scans and idle resource use need a baseline** · P2 · Verify behavior

Historical cases include scan loops, cache crashes, excessive connections and long-open UI freezes. These are related workload tests, not proof of one current bug.

**Work and acceptance** — Run empty, typical and large synthetic libraries. Measure startup, scan, idle and active transfers with optional features on and off. Set regression limits for peak RAM, CPU, connections and UI response.

**Evidence** — [Issue 193](https://github.com/snapetech-org/slskdN/issues/193) · [Issue 199](https://github.com/snapetech-org/slskdN/issues/199) · [Issue 70](https://github.com/snapetech-org/slskdN/issues/70) · [Issue 35](https://github.com/snapetech-org/slskdN/issues/35) · [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs)

- [x] Verified — Linux x64 on 5dc8ca13e, .NET 11.0.1, isolated loopback, tmpfs and 0, 2,000 and 50,000 synthetic text files. With eleven optional features off and on, the first 50,000-file runs were ready in 3.348 and 3.637 seconds. Four simultaneous rescan requests previously all reported success. With [the controller fix](../../src/slskd/Shares/API/Controllers/SharesController.cs) on c92c5083b, [five tests](../../tests/slskd.Tests.Unit/Shares/API/Controllers/SharesControllerTests.cs) passed. The [offline runtime check](../../scripts/test-health-runtime.py) with `--require-overlap` observed HTTP 409 during the initial 50,000-file scan, then verified the final count and clean shutdown. The [active load test](../../scripts/test-library-load.py) passed all six cases with a 2 MiB WAV transfer and before/after directory, mode and content hashes. Peak RSS stayed below 373 MiB, CPU below 13 s, sampled sockets at or below 12 and authenticated API p95 below 6.1 ms. The [Chrome replay](browser-20261231/README.md#transfer-performance) measured all six active cases against explicit browser limits. First render took 6–21 ms and sort p95 was 41 ms. Both 10,000-transfer grids mounted 23 rows. · F51

### F52

**Rescue and multi-source claims require separate proof** · P2 · Verify behavior

The inventory separates automatic source replacement from experimental swarm downloads. A normal matched transfer does not establish either behavior.

**Work and acceptance** — Test stalled, mismatched and withdrawn sources with controlled fixtures. Preserve partial data, avoid duplicates and demonstrate safe fallback. Report which method actually completed each file.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/multipart-downloads.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/multipart-downloads.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs)

- [x] Verified — [Controlled worker tests](../../tests/slskd.Tests.Unit/Transfers/MultiSource/MultiSourceDownloadServiceFailoverTests.cs) cover stalled and withdrawn peers, offset continuation, overlapping ranges, duplicates, mismatched hashes and unavailable recording verification. They assert preserved originals and exact assembled bytes by [completion method](../multipart-downloads.md#checking-how-a-file-finished). [Rescue lifecycle tests](../../tests/slskd.Tests.Unit/Transfers/Rescue/RescueLifecycleTests.cs) cover duplicate suppression, provider absence, cancellation, withdrawal and slot release. All 198 selected tests passed with simulated peers. Rescue candidates remain separate from the normal download · F52

### F53

**Resolve the open Wishlist request once** · P2 · Improvement

At audit time the only open issue asked for per-item search cooldown. PR 464 targeted it. Issue 437 concerns separate fallback behavior.

**Work and acceptance** — Review the existing contribution. Test persistence, default compatibility, scheduler restart, manual override and combined fallback searches. Publish a single decision and credit the contributor.

**Evidence** — [Issue 463](https://github.com/snapetech-org/slskdN/issues/463) · [PR 464](https://github.com/snapetech-org/slskdN/pull/464) · [Issue 437](https://github.com/snapetech-org/slskdN/issues/437)

- [x] Verified — adopted [Antonzlo’s contribution](https://github.com/snapetech-org/slskdN/pull/464) in `1ded0e154`. The [SQLite tests](../../tests/slskd.Tests.Unit/Wishlist/WishlistServicePersistenceTests.cs) cover zero, expiry boundary, disabled and never-searched entries. The [lifecycle test](../../tests/slskd.Tests.Unit/Search/SearchServiceLifecycleTests.cs) runs a manual search inside the cooldown, holds fallback open, completes once and recreates the scheduler against the saved item. All 126 Wishlist and fallback tests passed locally. No migration. Reset to zero to restore the original schedule · F53


## W07

**Package qualification and rollback** · [Execution steps](slskdn-remediation-plan.md#w07)

### F06

**Smoke workflow is disabled** · P1 · Confirmed gap

The GitHub package-smoke job has a literal false condition. Its README points to internal GitLab execution. No current external installation receipts were established here.

**Work and acceptance** — Run isolated smoke jobs on release candidates and again on public packages. Publish evidence by version, channel, architecture and test depth. Mark unverified channels clearly.

**Evidence** — [`.github/workflows/package-smoke-disabled.yml#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/package-smoke-disabled.yml#L24) · [`packaging/smoke/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/README.md)

- [ ] In progress — [Both public images](container-install-362.json) passed the required install, login and removal stages by digest on Linux amd64. The driver fails a requested stage when it was skipped. A [local Flatpak .362 receipt](flatpak-362.json) covers x86-64 version, readiness and login from a disposable checkout. Public distribution and desktop lifecycle checks remain. public .362 [Linux glibc amd64](https://github.com/snapetech-org/slskdN/actions/runs/52779039238) version passed. After correcting the tini invocation, [GHCR](https://github.com/snapetech-org/slskdN/actions/runs/52780422406) and [Docker Hub](https://github.com/snapetech-org/slskdN/actions/runs/52780427248) passed version and readiness checks on amd64. The [pinned .362 archive receipt](archive-linux-x64-362.json) matched the manifest. The collector rejected modified host OS, libc and CPU values. Candidate coverage remains incomplete. The [artifact verifier](../../scripts/verify-release-artifacts.sh) passed on the downloaded .362 set and rejects missing checksum coverage, duplicate checksums, a missing Windows ZIP, wrong build numbers and unsuccessful launcher exits. The [two registry receipts](../../packaging/smoke/README.md#container-transfers-and-upgrades) cover .362 amd64 only. All six local ZIPs passed launcher and payload checks in the [December 31 rehearsal](slskdn-handoff.md#six-archive-rehearsal). · F06

### F07

**Metadata checks can end with “passed”** · P1 · Confirmed gap

The package driver labels Synology, Proxmox and Unraid metadata-only, Flatpak builds the manifest, and binary startup can be skipped. It still prints a common success result.

**Work and acceptance** — Separate metadata, build, install, first login, upgrade, transfer, uninstall and container privacy outcomes. Require the appropriate completed stage before advertising a supported install.

**Evidence** — [`packaging/smoke/package-smoke#L188`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L188) · [`packaging/smoke/package-smoke#L353`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L353)

- [ ] In progress — [Both public images](container-install-362.json) passed the required install, login and removal stages by digest on Linux amd64. The driver fails a requested stage when it was skipped. A [local Flatpak .362 receipt](flatpak-362.json) covers x86-64 version, readiness and login from a disposable checkout. Public distribution and desktop lifecycle checks remain. Smoke output distinguishes metadata, build, container startup and readiness depth. The new FreeBSD 15.2 amd64 workflow built and smoke-started the .NET 11 managed app successfully in hosted run [#1](https://github.com/snapetech-org/slskdN/actions/runs/52677333173); its short-retention artifact is not a public release asset. Other public package receipts remain pending. The [driver](../../packaging/smoke/package-smoke) separates metadata, build, install, first login, upgrade, transfer, uninstall and container privacy stages. The .362 Docker Hub digest passed first login and removal on an isolated network. [Fixtures](../../scripts/test-package-smoke-stages.sh) cover metadata-only results, namespace collisions and failed removal. The [glibc x64 receipt](archive-transfer-linux-x64-362.json) covers first login, a byte-checked download and .361 to .362 profile upgrade. Other channels still need equivalent receipts. [GHCR](container-ghcr-362.json) and [Docker Hub](container-dockerhub-362.json) passed fresh .362 amd64 transfer, .359 profile upgrade and removal with configuration and data intact. The local Linux archive and amd64 image passed fresh and upgraded transfers in the [December 31 rehearsal](slskdn-handoff.md#six-archive-rehearsal). The unpublished .363 Linux archive then passed digest-pinned first login, profile upgrade and two-peer transfer against .362; all three saved profile classes and the 2 MiB transfer were restored and verified. Its bind and volume privacy matrix also passed. The local channel is intentionally rejected by the public release evidence parser. Other public channels and published replacement artifacts still need equivalent receipts. · F07

### F08

**Stale channels and inconsistent pins** · P1 · Confirmed gap

StartOS instructions and Co-op Cloud reference .325, Cloudron builds on .359, TrueNAS selects latest over the chart appVersion, and Unraid uses latest. Those are repository pins. External availability is unverified.

**Work and acceptance** — Generate a channel manifest with version, digest, maintainer and last verified date. Test a pinned rollback. Clearly opt users into floating tags.

**Evidence** — [`packaging/startos/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/startos/README.md) · [`packaging/coop-cloud/slskdn/compose.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/coop-cloud/slskdn/compose.yml) · [`packaging/cloudron/Dockerfile`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/cloudron/Dockerfile) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`packaging/unraid/slskdn.xml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/unraid/slskdn.xml)

- [x] Verified — The [generated manifest](channels-362.json) covers nine repository image defaults and both registry digests. Cloudron, Co-op Cloud, Unraid and both optional build images now use .362. The [rollback replay](../../scripts/test-catalog-rollback.py) verified .359 → .362 → .359 readiness and login, restoring 22 files exactly. [Floating tags are opt-in](../../packaging/catalogs/README.md#pinned-channels-and-recovery). External catalog publication is separate · F08

### F10

**Upgrade rollback covers more than binaries** · P1 · Verify behavior

The Linux installer retains previous binaries, then handles VPN units, directories, config ownership and service registration. The database migration guide has separate recovery steps. A single complete rollback was not demonstrated.

**Work and acceptance** — Fault-test interruption after each stage on disposable hosts. Restore service, previous version, owner and mode, database, shares and credentials together, then verify a transfer.

**Evidence** — [`packaging/linux/install-from-release.sh#L391`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L391) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md) · [`scripts/test-linux-installer-safety.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-linux-installer-safety.sh)

- [x] Verified — All 24 installer interruptions restored tracked files, credentials, databases, shares and permissions. The systemctl harness confirmed restart requests and real restored .361 processes transferred identical bytes on four distributions. This covers pre-start installer failures. [Linux qualification](../../packaging/linux/qualification-20261230.md#installer-upgrades-and-recovery) · F10

### F18

**Health evidence is weak** · P2 · Confirmed gap

Docker permits a 60-minute startup grace period. The package smoke defaults to / while the daemon exposes /health. Web document availability alone says little about login, sharing or stalled workers.

**Work and acceptance** — Measure cold starts on large libraries. Split liveness, readiness and background progress. Detect a dead process promptly without treating loss of an external service as process failure.

**Evidence** — [`Dockerfile#L103`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L103) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401)

- [x] Verified — [host lifecycle tests](../../tests/slskd.Tests.Unit/Core/ApplicationLifecycleTests.cs) cover startup, running and stopping. On Linux x64 with .NET 11.0.1, [offline cold starts](../../scripts/test-health-runtime.py) on tmpfs with 0 and 50,000 synthetic files reached readiness in 5.840 and 8.310 seconds. The large run accepted login at 8.764 seconds while the authenticated share state showed background work. The scan finished at 12.364 seconds. Both probes refused connections within 1 ms after process exit. These are observed timings, not performance thresholds · F18

### F19

**Flatpak needs native qualification** · P2 · Verify behavior

The launcher and pinned executable were exercised in temporary profiles. A native install, sandbox permissions, translated Downloads folder, user overrides and migration between IDs remain unverified.

**Work and acceptance** — On a real Flatpak host install, restart, migrate, complete a transfer, and verify an expendable library file remains immutable. Check both legacy and fresh overrides.

**Evidence** — [`packaging/flatpak/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/README.md) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml) · [`scripts/test-flatpak-launcher.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-flatpak-launcher.sh)

- [x] Verified — [Native Flatpak qualification](../../packaging/linux/qualification-20261230.md#native-flatpak) on EndeavourOS with the pinned .362 archive passed manual old-ID configuration migration, translated XDG directories, legacy and current overrides, blocked library writes, a 165,403-byte loopback transfer and a confirmed daemon restart with fresh login and exact file match · F19

### F20

**Simplify Linux runtime requirements** · P2 · Improvement

The release includes .NET and ASP.NET Core. The script also provisions a system runtime and starts the DLL via dotnet. Flatpak already eliminated a redundant runtime copy.

**Work and acceptance** — Measure a self-contained launch on supported distros and document the chosen servicing model. Remove extra package sources only after confirming upgrades and patch responsibility.

**Evidence** — [`packaging/linux/install-from-release.sh#L195`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L195) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml)

- [x] Verified — EndeavourOS, Alpine 3.25.1 and Ubuntu 26.04.1 runtime tests now include [offline profile restoration](../migration/upgrade.md#web-login-rollout-after-362). [Self-contained .362 launch measurements](../../packaging/linux/qualification-20261230.md#self-contained-launch) passed on Ubuntu 22.04 and 24.04 and Debian 12 and 13 x86-64. [Installer recovery and transfer checks](../../packaging/linux/qualification-20261230.md#installer-upgrades-and-recovery) confirmed the bundled runtime on these systems. [Archive smoke](archive-transfer-linux-x64-362.json) checked bundled runtime mappings on both peers and the upgraded receiver. [Local packages](../../packaging/linux/qualification-20261230.md#ubuntu-and-fedora-packaging) loaded the bundled runtime under the service account. [Linux arm64 and macOS arm64](verification-362.md#native-checks-on-december-31) passed local profile restoration. [Mint 21.3 and 22.3](../../packaging/linux/qualification-20261230.md#linux-mint-profile-upgrades-on-december-31) passed self-contained startup and rollback with runtime mapping checks. Keep APT servicing for system installs and release-maintainer rebuilds for bundled archives. No feed was removed. · F20

### F21

**Asset matrix and package smoke disagree** · P2 · Confirmed gap

Current release assets include six ZIPs but no standalone DEB or RPM. The smoke driver looks for those files on the GitHub release. Its default archive selectors name x64 builds.

**Work and acceptance** — Separate repository installs from GitHub assets. Resolve the requested OS and architecture and fail clearly when a channel has no artifact. Validate ARM64, musl and both macOS variants.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`packaging/smoke/package-smoke#L225`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L225)

- [x] Verified — the [selector test](../../scripts/test-package-targets.sh) matched all six downloaded ZIPs including ARM64, musl and both macOS targets. It rejects four unsupported targets. The native Linux x64 check passed. A foreign CPU and standalone DEB and RPM requests failed before download with guidance to use native runners or repository channels · F21

### F22

**Expose artifact origin and component inventory** · P2 · Improvement

GitHub lists SHA-256 digests and a checksum file. The latest asset list shows no standalone SBOM or detached signatures. Registry-specific attestations were not assessed.

**Work and acceptance** — Link per-artifact provenance, SBOM, platform signing status and verification commands. Check that each digest identifies the tested build before promotion.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545) · [Build provenance](https://docs.github.com/en/actions/concepts/security/artifact-attestations)

- [ ] In progress — The [two local x64 ZIPs](linux-components-8bcfce549.json) each have 106 dependency entries. These inventories do not certify a release. the [.362 component inventory](components-362.json) matches all six downloaded ZIPs to [recorded hashes and checks](verification-362.json). Each daemon manifest declares 124 common entries and two target-specific runtime packs. [Repeat instructions](release-checklist.md) include exact-set and digest verification. The [amd64 and arm64 image report](image-attribution-362.json) matched both registry indexes and the supplied BuildKit source and workflow SHA to .362. Buildx returned no SBOM. [CycloneDX reports](verification-362.md#archive-and-provenance-replay) now bind all six ZIPs and both GHCR platform manifests to their digests. All 13 [GitHub attestation checks](provenance-362.json) returned HTTP 404. Platform trust and final promotion checks remain Six local CycloneDX inventories matched their ZIP digests in the [December 31 rehearsal](slskdn-handoff.md#six-archive-rehearsal). · F22

### F70

**Independent verification is difficult for users** · P2 · Improvement

The repository has multiple workflows, check scripts and status documents. A reader must reconstruct the evidence behind each release and feature manually.

**Work and acceptance** — Ship a small machine-readable verification manifest and human summary linking source SHA, artifacts, supported platforms, skipped tests, rollback and known limitations. Include reproducible local commands.

**Evidence** — [`docs/dev/release-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/release-checklist.md) · [`.github/workflows/build-on-tag.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml)

- [x] Verified — The public [.362 summary](verification-362.md) and [manifest](verification-362.json) link the exact tag, SHA, 13 GitHub assets, two registry references, platform limits, five test summaries, skipped steps and jobs, two failed publishers and pinned rollback. The [verifier](../../scripts/verify_published_release.py) matched the live digests, job attempts, test totals and an isolated .359 → .362 → .359 rollback with 22 restored files. Four offline tests passed. This historical record does not qualify a later candidate · F70

### F76

**Make attribution auditable across releases** · P2 · Improvement

The project retains attribution and contributor rules. Issue 221 raised licensing and notice questions. A maintainer reply or closure alone cannot establish the contents of every distributed artifact.

**Work and acceptance** — Generate an inventory of upstream revisions, vendored patches, licenses and notices. Check extracted ZIPs, images, About and source links against it. Keep a dated record for each release.

**Evidence** — [Issue 221](https://github.com/snapetech-org/slskdN/issues/221) · [`NOTICE`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/NOTICE) · [`CONTRIBUTING.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/CONTRIBUTING.md) · [`docs/slsknet-runtime-sync.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/slsknet-runtime-sync.md)

- [ ] In progress — Both local x64 ZIPs at 8bcfce549 matched all five attribution files and the tested publish directories. the [dated .362 inventory](attribution-362.json) covers all six ZIPs, runtime pins and patch hashes. Each ZIP lacked project NOTICE and slskNet.Runtime LICENSE and NOTICE. The updated Linux build, publish directory and local ZIP match all five files. Footer tests cover both source links before and after login. [Repeat the checks](release-checklist.md) on actual release archives and images. Both [public Linux images](image-attribution-362.json) lacked the same three notices. Both repository URLs appeared in each bundled UI. All six [local cross-published archives](archive-evidence-256c062ae.json) matched all five notice files, both source links and both launcher architectures per target. The [local amd64 image](image-attribution-256c062ae.json) also passed notice, link, startup and login checks. [Chrome](browser-20261231/README.md#keyboard-and-navigation) rendered both source links before and after login. Corrected public artifacts remain All six local ZIPs and the matching amd64 image included the five attribution files in the [December 31 rehearsal](slskdn-handoff.md#six-archive-rehearsal). · F76


## W08

**Core experience and accessibility** · [Execution steps](slskdn-remediation-plan.md#w08)

### F77

**The language coverage page disagrees with itself** · P2 · Confirmed gap

It leads with 34 languages but later describes twelve catalogs and an older support scope. New translations are explicitly machine-drafted. Catalog key parity is a separate quality measure.

**Work and acceptance** — Generate the current language and key count from the shipping catalogs. Label human review status and publish a screenshot matrix for long strings, plurals and RTL on narrow screens.

**Evidence** — [`docs/localization-roadmap.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/localization-roadmap.md) · [`src/web/src/lib/interfaceLocaleCoverage.test.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/interfaceLocaleCoverage.test.js)

- [x] Verified — [Runtime locale tests](../../src/web/src/lib/interfaceLocale.test.js) cover invalid values, missing or repeated placeholders, reordered RTL values and per-label English fallback. [Catalog totals](../localization-roadmap.md) are checked against the selector and shipping keys by [CI](../../scripts/check-locale-counts.py). Coverage tests include the storage review. The [six narrow captures](browser-20261231/README.md#narrow-layouts) show long strings, singular and plural counts and RTL labels. The selector and 33 catalogs agree on 34 languages and 5,764 keys per translated catalog. The review label identifies draft text. No fluent-speaker sign-off is claimed · F77

### F78

**Give the core workflow a clear starting point** · P2 · Improvement

Navigation includes Discovery Graph, Playlist Intake, Lidarr, Solid and other optional tools. Their presence is a product choice. The current inventory puts most extensions in the experimental category.

**Work and acceptance** — Offer a reversible core navigation view with Search, Browse, Transfers, Messages and Settings. Keep existing services and public discovery unchanged when only hiding navigation. Measure first successful transfer and task completion.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md)

- [ ] In progress — The [navigation regression](../../src/web/src/components/PrimaryNavigation.test.jsx) covers pointer opening, Escape, arrows, Home, End and Shift+Tab in Discover. The [compact menu](../../src/web/src/components/PrimaryNavigation.jsx) and [preference test](../../src/web/src/components/PrimaryNavigation.test.jsx) cover both layouts, direct links and restoring the full view. The [local-peer journey](../../src/web/e2e/core-soulseek-journeys.spec.ts) times setup and verified transfer separately and compares configuration bytes. [Audit 149](https://github.com/snapetech-org/slskdN/actions/runs/52835765331/job/163556585952) verified 287,069 bytes on a 320-pixel screen in 19.301 s from Search, including 2.866 s from Download. The menu persisted on reload and restored the full view. [Chrome](browser-20261231/README.md#keyboard-and-navigation) verified persistence and reversal of compact navigation after reload. New-user task completion remains unmeasured · F78

### F79

**Build a first-run checklist before the dashboard** · P2 · Improvement

Setup health already covers useful connection and share checks. It is reached through System Info. Login, password source, DHT posture, writable downloads and optional library access span different surfaces.

**Work and acceptance** — Show the same checks on first use with safe destinations and a clear skip action. Verify a new operator can set credentials, inspect visibility and download without sharing an existing library.

**Evidence** — [`src/web/src/components/System/Info/SetupHealthCheckModal.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SetupHealthCheckModal.jsx) · [`src/web/src/lib/setupHealthCheck.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js) · [`docs/design/setup-experience-contract.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/design/setup-experience-contract.md)

- [ ] In progress — Setup and support now use the same connection phase through stale and partial login states. [Route tests](../../src/web/src/components/AppRoutes.test.jsx) verify focus moves to Transfer overview after dismissal. The [dashboard prompt](../../src/web/src/components/Dashboard/SetupPrompt.jsx) reuses Setup Health with optional sharing, storage review, configuration and visibility links. [Route tests](../../src/web/src/components/AppRoutes.test.jsx) verify dismissal and subpath links. The transfer fixture uses a client without shares. [Chrome](browser-20261231/README.md#keyboard-and-navigation) reopened 12 setup checks from System Info after dismissal. First-use credential configuration by a new operator remains unverified · F79

### F80

**Use current, purpose-driven screenshots** · P2 · Improvement

The main README is largely text and links. A claim about visual taste cannot be scored from source. No live visual usability study was performed in this pass.

**Work and acceptance** — Publish version-stamped screenshots of ordinary search, peer browse, queues, messages and settings at desktop and mobile widths using synthetic data. Separate optional experiments. Track task success with new users.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`scripts/live-ui-audit.mjs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/live-ui-audit.mjs) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] In progress — The [browser journey](../../src/web/e2e/core-soulseek-journeys.spec.ts) captures synthetic search, downloads, browse, messages and preferences at 320 and 1366 pixels for the [hosted audit](../../.github/workflows/security-audit.yml). The [visual tour](../user-guide/tour.md#core-tasks-on-desktop-and-mobile) includes all ten images from [audit 150](https://github.com/snapetech-org/slskdN/actions/runs/52837771334/job/163563354339) on 099eebd8f. New-user measurements remain · F80

### F81

**Keyboard and assistive technology coverage is uneven** · P2 · Verify behavior

Primary navigation implements Enter and Space handling, and a 320px policy test exists. Those do not establish end-to-end focus order, return focus, announcements or screen reader behavior.

**Work and acceptance** — Test login, disclosure, search, cancellation, dialogs and DHT toggles with keyboard, zoom, high contrast and a screen reader. Include RTL and verify focus after reconnect.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx#L90`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx#L90) · [`src/web/e2e/ui-regressions.spec.ts#L1529`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts#L1529) · [`scripts/test-player-screen-reader.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-player-screen-reader.sh)

- [x] Verified — [Manual copy fallback](../../src/web/src/components/System/Info/DiagnosticBundleModal.test.jsx) focuses and selects the preview if clipboard permission is denied. The [menu](../../src/web/src/components/PrimaryNavigation.jsx) now identifies its link group and restores focus after pointer opening. CSS constrains menus and adds forced-color focus outlines. All 1,475 jsdom tests passed. [Menu tests](../../src/web/src/components/PrimaryNavigation.test.jsx) verify keyboard entry, first-link focus and Escape focus restoration for Transfers. [Chrome](browser-20261231/README.md#keyboard-and-navigation) verified Discover focus, setup dismissal, simulated recovery focus and English and Arabic keyboard sort and resize. [Chromium at 200% zoom](browser-20261231/README.md#background-wake-and-prefixed-search) retained Search focus across a background reconnect and opened the form with Enter. [English and Arabic Orca journeys](browser-20261231/README.md#keyboard-and-orca-journeys) passed login, disclosure, draft recovery, search cancellation, diagnostic dialog and both DHT controls in forced colors with 2× scaling. · F81

### F82

**Reduce ambiguous labels and acronyms** · P3 · Improvement

README has to disambiguate two meanings of MCP. DHT, mesh, pods, federation and swarm names describe different services with different effects.

**Work and acceptance** — Use a plain-language explanation on first use, show which data each feature exchanges and give a direct link to its actual control. Check terminology across the UI, docs and packages.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [x] Verified — [First-start guidance](../getting-started.md#before-starting) links [plain-language descriptions, data exchanged and controls](../reference/glossary.md#what-other-people-can-see). The [setup prompt](../../src/web/src/components/Dashboard/SetupPrompt.jsx) lists data visible through public DHT, mesh, pods, federation and multi-source requests with prefix-aware links. The setup prompt links the external Model Context Protocol bridge, its API key settings and the separate Moderation / Control Plane design. [Prefix-aware navigation tests](../../src/web/src/components/AppRoutes.test.jsx) passed. No conflicting MCP reference appeared in the tracked package text or README · F82


## W09

**Support and maintainability** · [Execution steps](slskdn-remediation-plan.md#w09)

### F54

**Close the loop on repeated issue reports** · P2 · Confirmed gap

The final response on 201 is from the reporter and reports failure. Issue 318 offers a prediction. Issue 458 states resolution without naming a version. Issue 336 later adds stronger verification.

**Work and acceptance** — Use one evidence entry with reported symptoms, affected version, failing scenario, fixed commit, shipped version, test result and limits. Distinguish reporter confirmation from maintainer reproduction.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [Issue 318](https://github.com/snapetech-org/slskdN/issues/318) · [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 336](https://github.com/snapetech-org/slskdN/issues/336) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [x] Verified — the [checklist](bugfix-verification-checklist.md) now requires one entry per repeat report. The [four entries](repeat-report-evidence.md) link the latest reports and published releases checked against commit ancestry. Reporter confirmation remains separate from local test outcomes. This closes the tracking gap only · F54

### F55

**Make support automation accountable** · P2 · Improvement

The existing bug form captures version, environment, symptoms and reproduction. It does not enforce elapsed time, last known good build or a verifiable outcome on closure.

**Work and acceptance** — Offer conditional fields for intermittent problems and a public-safe diagnostic summary. Consolidate automated replies, identify automated checks and require human review after one failed retest.

**Evidence** — [`.github/ISSUE_TEMPLATE/01-bug-report.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/01-bug-report.yml) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 201](https://github.com/snapetech-org/slskdN/issues/201)

- [ ] In progress — [Diagnostic tests](../../src/web/src/lib/diagnosticBundle.test.js) compare setup and connection states without copying raw errors or peer details. No support retest followed the December 30 form change. [separate intermittent reports](../../.github/ISSUE_TEMPLATE/01-intermittent.yml) require timing, last working version and recovery. Both forms use bounded diagnostic choices with privacy reminders. The [maintainer checklist](bugfix-verification-checklist.md) requires a single labeled update and human review after one failed retest. [Offline checks](../../scripts/test_issue_forms.py) passed. No issue-reply workflow was present to consolidate. The [209-comment review](release-confidence-20261230.md#support-automation) found only two Bot comments, both sync notices. External automation under user accounts and live escalation remain unverified · F55

### F66

**Bug ledger status needs reconciliation** · P2 · Confirmed gap

At audit time, 340 historical records included 329 Verified, 10 Accepted and one Fixed. Six Accepted entries had a High rating. Several described recurring checks.

**Work and acceptance** — Assign an owner and evidence date to the 11 residual rows. Move ongoing controls to a checks registry. Reproduce any open defect before assigning risk. Do not count all 340 as current bugs.

**Evidence** — [`docs/dev/bug-burndown-ledger.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bug-burndown-ledger.md) · [`scripts/check-remediation-baseline.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/check-remediation-baseline.sh)

- [x] Verified — the [registry](bug-burndown-ledger.md#recurring-checks-registry) retains the original ten control IDs with owner areas and evidence dates. All ten checks passed individually on Linux on 2026-12-30. The [remaining fix](bug-burndown-ledger.md#council-intake) passed 15 focused chat and room tests. All 340 IDs are accounted for, with 330 verified defect records and no unresolved defects in that snapshot · F66

### F67

**Feature inventory is behind the test suite** · P2 · Confirmed gap

48 of 63 rows say unknown in Tests and five more say none/unknown. Some have test files, including auto-replace and share handling. Five rows are marked stable, including analyzer suppressions.

**Work and acceptance** — Replace placeholders with test paths, last run, actual platform and sign-off date. Move engineering controls out of user-feature counts. Require evidence for each stable claim.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs) · [`docs/status.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/status.md)

- [x] Verified — [Inventory](../../FEATURE_INVENTORY.md) separates 51 user features from six engineering controls, six designs and one handoff. Its dated platform review links [CI 1117](https://github.com/snapetech-org/slskdN/actions/runs/52835767327/job/163556610833) and [audit 149](https://github.com/snapetech-org/slskdN/actions/runs/52835765331/job/163556585952) for both stable user paths. The [offline check](../../scripts/check-feature-inventory.py) validates file references, totals and job link format. Reviewers still verify the linked results and experimental coverage limits · F67

### F69

**Large files concentrate unrelated responsibilities** · P3 · Improvement

24 backend and 22 UI source-tree files exceed 1,000 lines using the measured extensions. HashDbService is 6,243 lines and PlayerBar is 4,603. Size is a review signal only.

**Work and acceptance** — Extract bounded units when touching those paths. Start with policy serialization, transfer state and player lifecycle. Preserve characterization tests and compare startup, memory and bundle size.

**Evidence** — [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs) · [`src/web/src/components/Player/PlayerBar.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/Player/PlayerBar.jsx) · [`src/web/src/components/System/AdminPolicies/index.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx)

- [x] Verified — [Download job tracking](../../src/slskd/Transfers/MultiSource/DownloadJobTracker.cs) is now independent of the transfer worker. [Tests](../../tests/slskd.Tests.Unit/Transfers/MultiSource/DownloadJobTrackerTests.cs) cover duplicates, retry, eviction and immutable snapshots. [Network profile serialization](../../src/web/src/lib/networkProfile.js) is isolated from the editor. [Browser media lifecycle](../../src/web/src/components/Player/usePlayerMediaSession.js) clears system controls, playback position and track metadata on unmount. [Admin policy writes](../../src/web/src/components/System/AdminPolicies/policyYaml.js) are also independent of the component. [Measurements and characterization](policy-extraction-checks.md) cover the three extractions · F69

### F74

**Old namespace still anchors project links** · P2 · Confirmed gap

34 tracked files under packaging and 24 under docs contain the exact lowercase github.com/snapetech/slskdn string. README and the in-app footer also use that namespace. Redirects may still work.

**Work and acceptance** — Use snapetech-org/slskdN for current project and support links. Preserve upstream attribution and intentional legacy registry names. Update metadata generators and validators together.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`src/web/src/components/Shared/Footer.jsx#L16`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/Shared/Footer.jsx#L16) · [`packaging/scripts/update-stable-release-metadata.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/scripts/update-stable-release-metadata.sh)

- [x] Verified — active slskdN links use `snapetech-org/slskdN`; current package metadata rejects old-owner Cloudron and Unraid links, `bash scripts/check-fork-main-branch-links.sh` passes, and remaining old-owner strings are separate wrapper repositories or historical/test fixtures · F74

### F83

**Make maintenance costs visible before adding more features** · P3 · Improvement

The inventory describes a separate Rust handoff, one broken capability and six design-only entries. These statuses can be mistaken for planned support in both products.

**Work and acceptance** — Assign a product owner, maintenance policy and exit criterion to each experimental or moved item. Hide unavailable controls behind capability checks and maintain a small, testable stable baseline.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/status.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/status.md)

- [x] Verified — The [maintenance policy](../../FEATURE_INVENTORY.md#maintenance-responsibility) assigns responsible roles, exit criteria and baseline evidence. [Four isolated daemon starts](../../scripts/test-network-profile.py) verified seven runtime switches and twelve provider sections. [UI tests](../../src/web/src/components/System/Integrations/index.test.jsx) cover absent, disabled and available providers, canonical host names and preserving unrelated settings on save. The [inventory test](../../scripts/test_feature_inventory.py) rejects missing policies. This verifies capability handling, not external service availability · F83

### F84

**Measure release confidence over time** · P3 · Improvement

Commit volume, user taste and bot attribution are poor substitutes for actual reliability metrics. The public tracker has 100 closed issues, 12 with zero comments, including items that may be linked to PRs.

**Work and acceptance** — Publish regression escapes, repeat reports, time to verified resolution, successful upgrades, channel lag and unverified closures. Separate feature requests from bugs. Link records to versions and checks.

**Evidence** — [Issues](https://github.com/snapetech-org/slskdN/issues?q=is%3Aissue+is%3Aclosed) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [x] Verified — The [December 30 report](release-confidence-20261230.md) publishes outcomes by cohort, two versioned confirmations, two repeat reports with unverified closures, two shipped parser regressions, upgrade and rollback checks and Docker Hub lag. The [collector](../../scripts/support_outcomes.py) reconciled 209 comments on 100 closed issues. The four reviewed reports are a selected sample · F84


## W10

**Release and channel verification** · [Execution steps](slskdn-remediation-plan.md#w10)

### F57

**Normal release-note validation still needs a version section** · P1 · Confirmed gap

The warning is in Unreleased and a new append-only fragment. The validator requires a dated version heading. The latest heading is still .362. This is expected before preparing a release.

**Work and acceptance** — At release preparation, move the relevant bullets, deduplicate overlapping security notes and validate the actual tag. Inspect GitHub, Discord and the Matrix link. Confirm the published announcement separately.

**Evidence** — [`docs/CHANGELOG.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md) · [`scripts/validate-release-notes.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/validate-release-notes.sh) · [`scripts/release_notes.py`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/release_notes.py) · [`.github/workflows/build-on-tag.yml#L551`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L551)

- [ ] In progress — the [offline rehearsal](release-checklist.md#release-note-rehearsal) assembled 19 fragments after shortening the DHT note and consolidating the password action. The first of six Discord preview pages carried password recovery instructions. Both Matrix link formats matched. The [validator](../../scripts/versioned_notes.py) rejects duplicate, empty and mismatched sections. The actual version, published notes and delivery remain unverified The local preview validated 94 entries and seven Discord pages in the [December 31 rehearsal](slskdn-handoff.md#six-archive-rehearsal). · F57

### F01

**Stable is behind the hardening** · P1 · Confirmed gap

The audited GitHub release was .362. Its source still supplies the shared Web UI fallback and listens for HTTPS on all interfaces when enabled. Main has the replacements. There are 21 intervening commits touching 176 files.

**Work and acceptance** — Qualify a corrected build. Test an upgrade from .362 with blank, legacy and custom credentials, an integration and a loopback bind. Publish a per-channel rollout table before claiming users are protected.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [Released login](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Core/Options.cs#L3616) · [Released HTTPS](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Bootstrap/WebHostConfigurationExtensions.cs#L75) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] In progress — The [rollout table](../migration/upgrade.md#web-login-rollout-after-362) covers all channels. On 8bcfce549, all nine local upgrade and rollback cases passed on Linux glibc, musl and the .362 container runtime. The [fixture](../../scripts/test-profile-upgrade.py) checks loopback from YAML without command-line binding overrides, login, API key access and unchanged configuration. [Local replays](verification-362.md#native-checks-on-december-31) passed on Linux x64, Linux arm64 and macOS arm64. Public replacements and other native targets remain. 15 upgrade and restore cases passed across five targets in the [December 31 rehearsal](slskdn-handoff.md#six-archive-rehearsal). · F01

## Find a task by priority

**P1** — [F01](#f01) · [F02](#f02) · [F03](#f03) · [F04](#f04) · [F05](#f05) · [F06](#f06) · [F07](#f07) · [F08](#f08) · [F09](#f09) · [F10](#f10) · [F11](#f11) · [F12](#f12) · [F13](#f13) · [F14](#f14) · [F15](#f15) · [F23](#f23) · [F24](#f24) · [F25](#f25) · [F26](#f26) · [F27](#f27) · [F28](#f28) · [F31](#f31) · [F35](#f35) · [F36](#f36) · [F37](#f37) · [F41](#f41) · [F42](#f42) · [F44](#f44) · [F45](#f45) · [F47](#f47) · [F48](#f48) · [F56](#f56) · [F57](#f57) · [F58](#f58) · [F71](#f71)

**P2** — [F16](#f16) · [F17](#f17) · [F18](#f18) · [F19](#f19) · [F20](#f20) · [F21](#f21) · [F22](#f22) · [F29](#f29) · [F30](#f30) · [F32](#f32) · [F33](#f33) · [F34](#f34) · [F38](#f38) · [F39](#f39) · [F40](#f40) · [F43](#f43) · [F46](#f46) · [F49](#f49) · [F50](#f50) · [F51](#f51) · [F52](#f52) · [F53](#f53) · [F54](#f54) · [F55](#f55) · [F59](#f59) · [F60](#f60) · [F61](#f61) · [F62](#f62) · [F63](#f63) · [F64](#f64) · [F65](#f65) · [F66](#f66) · [F67](#f67) · [F68](#f68) · [F70](#f70) · [F72](#f72) · [F73](#f73) · [F74](#f74) · [F75](#f75) · [F76](#f76) · [F77](#f77) · [F78](#f78) · [F79](#f79) · [F80](#f80) · [F81](#f81)

**P3** — [F69](#f69) · [F82](#f82) · [F83](#f83) · [F84](#f84)
