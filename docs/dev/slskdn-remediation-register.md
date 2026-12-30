# slskdN remediation register

[Execution plan](slskdn-remediation-plan.md) · [Audited commit](https://github.com/snapetech-org/slskdN/commit/22054faf9dc6fcf3bfd429fca105556b9f78e33f) · 2026-12-29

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
pass. Current count: **11 verified, 37 in progress, 36 open**. Do not count
source edits as runtime or release evidence.

### Local evidence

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

- The backend unit suite cannot run locally because the `dotnet` CLI is not
  installed. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`;
  container recreation and stored-integration behavior still need coverage.
  F35's isolated DHT validation and invalid-port tests passed in runs #95 and
  #97; fresh-install runtime evidence remains. F36's dedicated DHT save action
  and incomplete-draft UI regression passed the hosted Web UI stage in #97. The
  repeated live System Info reconnect journey passed in #97; duration-matched,
  reverse-proxy and reporter-environment verification remain for F44.
  F28's corrected smoke script passed in hosted run #100. It verifies existing
  JWT survival through password change, old/new password behavior, explicit
  logout revocation and invalidation on restart. Multi-tab/OIDC recovery and
  API-key boundary coverage remain. An earlier local restore attempt was
  stopped by approval review after it tried a cloud metadata endpoint.
- The full CI dispatch, dedicated private E2E lane, native Windows smoke,
  release notes and per-channel package smoke have not been run for the current
  candidate. The test reporter has now been exercised by run #102; its first
  result retained 656 passed tests and zero skipped tests.
- The local production Web build did not complete: this checkout's pnpm links
  resolve CSS packages under `/tmp/slskqa`, and the existing Vite Less path
  guard rejects imports outside the repository. Offline relinking could not
  proceed because the local pnpm store lacks the `math-intrinsics@1.1.0`
  tarball. The latest focused test attempt also hit `ENOSPC` while pnpm tried
  to restore dependencies; a normal hosted-runner build/test is required.
- The full remediation baseline did not complete in this pass. Checks before
  `check-slsknet-runtime-sync.sh` passed; that check stopped when its Git fetch
  hit the environment's self-signed certificate chain. Checks after it were
  not run by that command.
- No Kubernetes server-side dry-run, package installation, public package
  smoke run, multi-host exposure check, live two-peer transfer, or five-day DHT
  soak was performed.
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

## Find a task by priority

**P1** — [F01](#f01) · [F02](#f02) · [F03](#f03) · [F04](#f04) · [F05](#f05) · [F06](#f06) · [F07](#f07) · [F08](#f08) · [F09](#f09) · [F10](#f10) · [F11](#f11) · [F12](#f12) · [F13](#f13) · [F14](#f14) · [F15](#f15) · [F23](#f23) · [F24](#f24) · [F25](#f25) · [F26](#f26) · [F27](#f27) · [F28](#f28) · [F31](#f31) · [F35](#f35) · [F36](#f36) · [F37](#f37) · [F41](#f41) · [F42](#f42) · [F44](#f44) · [F45](#f45) · [F47](#f47) · [F48](#f48) · [F56](#f56) · [F57](#f57) · [F58](#f58) · [F71](#f71)

**P2** — [F16](#f16) · [F17](#f17) · [F18](#f18) · [F19](#f19) · [F20](#f20) · [F21](#f21) · [F22](#f22) · [F29](#f29) · [F30](#f30) · [F32](#f32) · [F33](#f33) · [F34](#f34) · [F38](#f38) · [F39](#f39) · [F40](#f40) · [F43](#f43) · [F46](#f46) · [F49](#f49) · [F50](#f50) · [F51](#f51) · [F52](#f52) · [F53](#f53) · [F54](#f54) · [F55](#f55) · [F59](#f59) · [F60](#f60) · [F61](#f61) · [F62](#f62) · [F63](#f63) · [F64](#f64) · [F65](#f65) · [F66](#f66) · [F67](#f67) · [F68](#f68) · [F70](#f70) · [F72](#f72) · [F73](#f73) · [F74](#f74) · [F75](#f75) · [F76](#f76) · [F77](#f77) · [F78](#f78) · [F79](#f79) · [F80](#f80) · [F81](#f81)

**P3** — [F69](#f69) · [F82](#f82) · [F83](#f83) · [F84](#f84)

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

- [ ] Open — the event/coverage matrix is documented, but exact-commit full CI, versioned notes and per-channel package evidence have not run · F56

### F59

**Direct-main work is hard to trace between releases** · P2 · Confirmed gap

The branch API reported main as unprotected. The Nov 30–Dec 29 sample has 109 reachable commits and 11 merges. The recent security commit spans 85 files. Merge count alone cannot identify every direct push.

**Work and acceptance** — Keep direct main. Group changes by concern with an issue or rationale, tests, migration impact and revert steps. Enforce checks at promotion and consider protecting against deletion and force pushes while allowing normal updates.

**Evidence** — [Main](https://api.github.com/repos/snapetech-org/slskdN/branches/main) · [85-file commit](https://github.com/snapetech-org/slskdN/commit/6bda2a346d1ebf19c9b9ee3873f13c83842566cd) · [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/)

- [ ] Open · F59

### F60

**Skipped or canceled checks create evidence gaps** · P2 · Confirmed gap

15 commit subjects in the sample contain skip ci, including release metadata and an album/mixtape merge. The main security workflow cancels superseded runs. This does not establish that any particular release lacked tests.

**Work and acceptance** — Generate a release-range report linking the verified final tree and showing which changes missed independent checks. Limit skip markers to explicitly recognized mechanical updates.

**Evidence** — [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/) · [`.github/workflows/security-audit.yml#L15`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml#L15)

- [ ] Open · F60

### F61

**Fork validation depends on a named maintainer** · P2 · Confirmed gap

The fork validation workflow requires a maintainer-applied action label and a pool label. The reusable workflow is restricted to an isolated public-fork JIT pool; the caller previously advertised `pool:public`, which did not select a public runner. The checkout also used the PR merge ref instead of naming the exact head SHA.

**Work and acceptance** — Document how contributors get validation, use an authorized maintainer role for manual approvals and verify the tested SHA after updates. Preserve isolation and read-only permissions.

**Evidence** — [`.github/workflows/public-fork-pr.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/public-fork-pr.yml) · [`.github/workflows/security-audit.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml)

- [ ] In progress — the caller requires `action:ci` plus the existing `pool:hybrid` label and accurately describes the isolated JIT runner. It pins the updated reusable workflow, which checks out `github.event.pull_request.head.sha`, verifies `HEAD` and records the SHA in the summary. Static policy and workflow syntax checks pass; a labeled fork run must confirm the summary · F61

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

- [ ] In progress — migration, lifecycle and alias regressions are in the trusted selection. Run #102 on `44f68c2057f8fd13e256532fb489810cfbe2309c` passed 656 backend tests with zero skips and retained TRX artifact [18209961824](https://github.com/snapetech-org/slskdN/actions/runs/52675868035/artifacts/18209961824); Web UI and all three reconnect journey cases passed. The [coverage matrix](ci-coverage-matrix.md) and count/skip gate are now verified on that SHA. Full CI and broader regression selection remain · F63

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

- [ ] In progress — the stale warning-clean statement is corrected; a fresh analyzer baseline and changed-code warning gate remain · F65


## W02

**Safer installs and private diagnostics** · [Execution steps](slskdn-remediation-plan.md#w02)

### F02

**Catalog exposes an older admin interface** · P1 · Confirmed gap

The catalog calls .325 current, binds the daemon to all interfaces, publishes 5030 without a host address and supplies no unique Web UI password. The pinned version predates generated credentials. Internet reachability depends on the host.

**Work and acceptance** — Require a unique secret or controlled bootstrap and bind the host port to loopback by default. Test the published interface from a separate test host and verify the peer ports independently.

**Evidence** — [`packaging/catalogs/compose.yaml#L3`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/compose.yaml#L3) · [`packaging/catalogs/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/README.md) · [Issue 325](https://github.com/snapetech-org/slskdN/issues/325) · [Docker ports](https://docs.docker.com/engine/network/port-publishing/)

- [ ] In progress — Compose now requires a unique `SLSKD_PASSWORD`, binds the Web UI to loopback and keeps TCP/UDP peer ports separate; a separate-host exposure test is pending · F02

### F09

**Upstream installation collision remains possible** · P1 · Confirmed gap

The README fetches the latest published Linux installer. The .362 script stops slskd and lacks the new migration guard. Main still intentionally shares the upstream unit and paths. Debian and RPM declare conflicts.

**Work and acceptance** — Offer an isolated trial installation and preview the exact service, account and paths affected. Test upstream present, migrated, clean and canceled installations. Put the warning beside every installer command.

**Evidence** — [`README.md#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L42) · [Released installer](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/packaging/linux/install-from-release.sh#L319) · [`packaging/linux/install-from-release.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh) · [`packaging/debian/control`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/debian/control) · [`packaging/rpm/slskdn.spec`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/rpm/slskdn.spec)

- [ ] In progress — the Linux release installer now has a no-write `--preview` and `--isolated-trial` profile with a separate `slskdn-trial.service`, account, config/data paths, loopback Web UI on 5032 and Soulseek/shared DHT on 50310. Trial mode skips the system-wide VPN helper; README, Proxmox and AUR docs now state the replacement/conflict behavior beside install instructions. `bash scripts/check-linux-installer-safety.sh` passes, including invalid-name/port rejection, isolated config generation, a simulated upstream unit and an isolated replacement fixture that stops only the trial unit. runs #107 and #108 passed package-integrity checks after the AUR checksum correction. Full clean-host install, interrupted-install recovery and a release containing this installer remain · F09

### F11

**Installer trust instructions are incomplete** · P1 · Confirmed gap

README asks users to verify the installer but the command block goes directly from download to sudo. The script checks the archive, which happens after the installer itself starts.

**Work and acceptance** — Show an exact pinned-version installer verification sequence before sudo. Distribute signed provenance or an independently verifiable release manifest. Test a mismatched checksum stops execution.

**Evidence** — [`README.md#L49`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L49) · [`packaging/linux/install-from-release.sh#L147`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L147) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545)

- [ ] In progress — installer instructions verify provenance and checksums, and the next release workflow emits attestations; `.362` is not retroactively attested and mismatch execution is not yet evidenced · F11

### F12

**APT trust differs across install branches** · P1 · Confirmed gap

One Linux path places a Microsoft key in trusted.gpg.d without a per-source signed-by restriction. The Ubuntu backports branch checks the fingerprint and uses a scoped keyring.

**Work and acceptance** — Apply a verified, scoped keyring to both branches. Test upgrades on supported distributions and preserve unrelated administrator-managed repository settings.

**Evidence** — [`packaging/linux/install-from-release.sh#L213`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L213)

- [ ] In progress — both Microsoft key paths are fingerprint-checked and scoped to `signed-by`; installer safety tests cover source behavior, while fresh distro upgrade qualification remains · F12

### F13

**Ubuntu instructions disagree** · P1 · Confirmed gap

Getting Started names ppa:snapetech/slskdn while the smoke configuration names ppa:keefshape/slskdn. A successful smoke against one would not establish the other works.

**Work and acceptance** — Verify the published owner and signing identity. Use one source of truth for the website, documentation, smoke and release jobs. Install from that source in a fresh test image.

**Evidence** — [`docs/getting-started.md#L50`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L50) · [`packaging/smoke/project.env#L18`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env#L18)

- [ ] In progress — docs and smoke metadata use one PPA source; fresh-image install and live signing identity verification remain · F13

### F14

**Manual archive instructions name the wrong launcher** · P1 · Confirmed gap

Getting Started says ./slskdn and slskdn.exe. The project, Linux archive and package smoke use slskd. The release job zips the publish output without a launcher rename.

**Work and acceptance** — Read archive entries from all six downloads, document exact case-sensitive launch commands per platform, and run each with --version in package smoke.

**Evidence** — [`docs/getting-started.md#L119`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L119) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`src/slskd/slskd.csproj`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/slskd.csproj)

- [ ] In progress — the release matrix now verifies each of six archives contains its exact-case `slskd`/`slskd.exe` launcher and that the executable reports the expected version before upload; hosted release-pipeline evidence remains · F14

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

- [ ] In progress — the security guide now describes implemented controls and non-goals; config drift validation passes, while runtime proof for every claimed control remains · F24

### F25

**Package privacy promises exceed the product guarantee** · P1 · Confirmed gap

Homebrew, Synology and TrueNAS copy advertises anonymous transports or enhanced anonymity. The security non-goals explicitly exclude end-to-end anonymity, and public DHT is on by default.

**Work and acceptance** — Describe each transport, exact traffic covered, dependencies and remaining disclosure. Apply the same copy review to package help, installer output and questions as to the main README.

**Evidence** — [`packaging/homebrew/README.md#L57`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/homebrew/README.md#L57) · [`packaging/synology-spk/scripts/postinst#L183`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L183) · [`packaging/truenas-scale/charts/slskdn/README.md#L63`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/README.md#L63) · [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md)

- [ ] In progress — obsolete Tor, I2P, privacy-layer and obfuscated-transport setup pages were withdrawn. The remaining 2025 Phase 12 and April hardening documents are labeled historical; package descriptions now identify the SnapeTech fork, and Synology translations no longer claim a private decentralized network. Installer prompts and external store listings still need review · F25

### F34

**Security intake lacks a single discoverable policy** · P2 · Confirmed gap

The issue template links private reporting. No standard SECURITY.md appears in the checkout. Logging guidance and historical key-rotation notes serve different purposes.

**Work and acceptance** — Add supported versions, private reporting route, response process and remediation publication policy. Verify the private form is enabled. Link prior incident closure evidence without reproducing secrets.

**Evidence** — [`.github/ISSUE_TEMPLATE/config.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/config.yml) · [`docs/SECURITY-GUIDELINES.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY-GUIDELINES.md) · [`docs/SECURITY_KEY_ROTATION.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY_KEY_ROTATION.md)

- [ ] In progress — `SECURITY.md` and a scan policy are present, and the contributor copyright terms were corrected; GitHub private reporting availability and response handling remain unverified · F34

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

- [ ] In progress — publisher/fork identity and support wording were corrected across core docs and several manifests; Cloudron raw links now target the canonical repository; every install channel still needs a final copy sweep · F75


## W03

**Credentials and collection permissions** · [Execution steps](slskdn-remediation-plan.md#w03)

### F26

**Users can reach login with no recovery directions** · P1 · Confirmed gap

The login form provides inputs and API errors without a pointer to the per-start password location. Debian and Linux completion text points to the Web UI without explaining the new credential.

**Work and acceptance** — Show static first-login help without revealing any live secret or local server path. Cover Docker, native service and Flatpak. Test a first-time user can sign in with only the installer output.

**Evidence** — [`src/web/src/components/LoginForm.jsx#L133`](https://github.com/snapetech-org/slskdN/blob/main/src/web/src/components/LoginForm.jsx) · [`packaging/debian/postinst`](https://github.com/snapetech-org/slskdN/blob/main/packaging/debian/postinst) · [`packaging/linux/install-from-release.sh#L410`](https://github.com/snapetech-org/slskdN/blob/main/packaging/linux/install-from-release.sh) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md)

- [ ] In progress — the login screen now links to the public first-run guide without exposing a secret or filesystem path. Docker/native recovery steps are in `docs/getting-started.md`; Flatpak password-file guidance is linked there. Linux, Debian and Proxmox completion output now explains password setup before service start and points to recovery help. The 8-test LoginForm/locale run and ESLint passed; an actual fresh-install sign-in using only installer output remains pending · F26

### F27

**Configuration precedence can surprise upgrades** · P1 · Verify behavior

YAML loads after environment variables. A pre-existing legacy YAML value can mask SLSKD_PASSWORD. The live login test changes the environment with no competing YAML password.

**Work and acceptance** — Add a non-secret source indicator and mixed-source tests for Docker recreation, CLI override, empty values, old YAML and stored integrations. Warn if a supplied password is being overridden.

**Evidence** — [`src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] In progress — startup identifies the effective Web UI password source without logging its value and warns when multiple providers supply one. Security/configuration docs state the real precedence. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`, including empty environment/YAML fallback. Container recreation and stored-integration behavior still need coverage · F27

### F28

**Existing credentials and sessions need lifecycle evidence** · P1 · Verify behavior

The daemon login test proves rejection of the old password and acceptance of the new one. It does not reuse a prior authenticated token after rotation or exercise OIDC and API-key clients.

**Work and acceptance** — Define the intended session policy for password change, restart, revocation and OIDC recovery. Test those boundaries with existing sessions, browser tabs and integrations.

**Evidence** — [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`src/slskd/Core/Security/SecurityService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/SecurityService.cs) · [`docs/oidc-authentication.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/oidc-authentication.md)

- [ ] In progress — docs now match the code: one-hour JWT default, 32–255-character signing key, password changes affect new sign-ins, logout revokes the current JWT, signing-key rotation plus restart invalidates JWT sessions, and API keys remain independent. Hosted run #100 passed the daemon smoke checks for existing JWT survival through password change, old-password rejection/new-password acceptance, logout revocation and invalidation after restart. Multi-tab/OIDC recovery and API-key boundary behavior still need runtime tests · F28

### F29

**An expired bootstrap file can remain** · P2 · Confirmed gap

InitialWebPassword returns early when a real password is configured. It does not retire its previous temporary file there. The old value is rejected in the restart test, but the file can mislead an operator.

**Work and acceptance** — Identify and retire only application-owned stale bootstrap material. Test temporary-to-permanent transition, existing files and restart. Keep credentials out of logs.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L16`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L16) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh)

- [x] Verified — startup retires the old temporary Web UI password only when its contents match the generated 48-character uppercase-hex format and the path is a regular file. Unknown contents and symlinks are preserved. Hosted run #94 passed the transition, preserved-file and symlink tests · F29

### F30

**Windows and container privacy vary by filesystem** · P2 · Verify behavior

Unix bootstrap creation requests 0600. Windows inherits directory permissions. The container uses umask 0022 and an optional strict directory policy. NAS ACL and bind-mount behavior need separate proof.

**Work and acceptance** — Run a non-owner access matrix against app state, config, temporary credential, backups and logs. Do not alter the ownership of an existing music collection.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L24) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md) · [`packaging/docker/slskdn-container-start`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/docker/slskdn-container-start) · [`Dockerfile#L112`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L112)

- [ ] Open · F30

### F31

**Collection immutability needs end-to-end proof** · P1 · Verify behavior

Share guards parse aliases and exclusions. The loopback test uses a fixture. Neither fact by itself establishes that every install leaves an existing collection unchanged.

**Work and acceptance** — Run browse, upload, scan, download replacement, cleanup and optional remediation with a read-only synthetic library. Compare paths, hashes and permissions before and after on each supported filesystem.

**Evidence** — [`src/slskd/Shares/SharePathGuard.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Shares/SharePathGuard.cs) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs) · [`scripts/test-core-soulseek-journeys.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-core-soulseek-journeys.sh)

- [ ] In progress — the E2E journey exercises browse, search, download and sender upload with the complete synthetic collection tree read-only, checks source bytes and write bits, restores permissions and compares the full tree snapshot. All three browser journeys passed in run #108. Share scan, upload and cleanup assertions are covered; supported-filesystem and remediation-path qualification remain · F31

### F32

**Separate read access from optional write features** · P2 · Improvement

Remote file management defaults off, but the product also contains file deletion, auto-tagging and library remediation. The inventory labels these workflows experimental.

**Work and acceptance** — Expose read-only status and destination overlap in setup. Offer a dry run and recovery path for deliberate changes. Test a read-only library plus writable incoming and staging folders.

**Evidence** — [`src/slskd/Core/Options.cs#L227`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L227) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/docker-download-permissions.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/docker-download-permissions.md)

- [ ] Open · F32


## W04

**Charts and configuration bindings** · [Execution steps](slskdn-remediation-plan.md#w04)

### F03

**TrueNAS generates invalid Service protocols** · P1 · Confirmed gap

The chart inserts HTTP and HTTPS directly into Service.spec.ports[].protocol. Kubernetes requires TCP, UDP or SCTP there. The default HTTP service alone triggers the mismatch.

**Work and acceptance** — Use TCP and keep application protocols separate. Render default and HTTPS-enabled variants and pass Kubernetes server-side dry-run before advertising this chart.

**Evidence** — [`packaging/truenas-scale/charts/slskdn/values.yaml#L19`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml#L19) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12) · [Kubernetes Service](https://kubernetes.io/docs/reference/kubernetes-api/core/service-v1/)

- [ ] In progress — both charts render TCP Service protocols and pass local lint/render checks; Kubernetes server-side validation is pending · F03

### F04

**23 advertised settings need runtime binding checks** · P1 · Verify behavior

Both chart values files list the same 32 SLSKD names. 23 have no matching literal or option attribute in the inspected daemon, Dockerfile or launcher. Mesh, privacy and API switches are among them. Dynamic mappings need a runtime check.

**Work and acceptance** — Bind or remove every unmatched key. Change one value at a time and assert the effective server option and observable behavior. Do not offer a privacy switch without that proof.

**Evidence** — [`packaging/helm/slskdn/values.yaml#L39`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L39) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101)

- [ ] In progress — chart environment names now have source binding checks and defaults align with the daemon; effective option behavior in a running deployment remains unverified · F04

### F05

**Credential handling varies by installer** · P1 · Confirmed gap

The Helm guide puts a Soulseek password in a command argument. Both deployment templates write literal environment values. Neither default values file offers a dedicated Web UI secret reference.

**Work and acceptance** — Offer existingSecret and secretKeyRef for both accounts. Verify rendered examples have no literal secret and a clean install has documented Web UI recovery.

**Evidence** — [`packaging/helm/slskdn/README.md#L20`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/README.md#L20) · [`packaging/helm/slskdn/templates/deployment.yaml#L37`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/deployment.yaml#L37) · [`packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35)

- [ ] In progress — Helm and TrueNAS render Web UI and Soulseek passwords as Secret references; package-wide credential lifecycle checks remain · F05

### F15

**Synology generated config does not match the main examples** · P1 · Verify behavior

The template and installer use soulseek.listen.port and directories.shared. The canonical settings are soulseek.listen_port and shares.directories. Its firewall script expects TCP 2234.

**Work and acceptance** — Generate from the current schema, confirm actual bound addresses and share list, check TCP and UDP separately, and test login after DSM restart. Label unsupported DSM versions.

**Evidence** — [`packaging/synology-spk/scripts/postinst#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L42) · [`packaging/synology-spk/conf/slskd.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/conf/slskd.yml) · [`packaging/synology-spk/scripts/common#L133`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/common#L133) · [`config/slskd.example.yml#L520`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/config/slskd.example.yml#L520)

- [ ] In progress — Synology YAML and TCP/UDP firewall rules use the daemon schema and port 50300; metadata validation passes, while DSM install/upgrade tests remain · F15

### F16

**Peer ports are not exposed by either chart Service** · P2 · Confirmed gap

Both Services publish web ports only. Chart defaults choose 2234 for Soulseek while the main Docker path uses 50300. A custom port can be valid, but incoming peers need a matching route.

**Work and acceptance** — Provide explicit optional TCP and UDP peer services and examples for NAT. Verify configured listener, service, forwarded port and advertised endpoint agree.

**Evidence** — [`packaging/helm/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/service.yaml) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml) · [`packaging/helm/slskdn/values.yaml#L52`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L52)

- [ ] In progress — both chart Services expose Soulseek TCP and DHT UDP at 50300 by default, and render checks pass; NAT/advertised endpoint verification remains · F16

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

- [ ] Open · F68


## W05

**DHT and configuration persistence** · [Execution steps](slskdn-remediation-plan.md#w05)

### F35

**Default administrators cannot save the in-app switch** · P1 · Confirmed gap

Public DHT is intentionally on. Remote configuration defaults off, and the Policies save button is disabled in that state. The shortcut and YAML examples help but do not meet the default in-app opt-out goal.

**Work and acceptance** — Keep public discovery on. Provide a narrowly authorized local admin control independent of full YAML editing, with restart guidance. For managed installs, explain which source controls the value. Verify a fresh install can opt out without exposing general config editing.

**Evidence** — [`src/slskd/Core/Options.cs#L219`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L219) · [`src/web/src/components/System/AdminPolicies/index.jsx#L1718`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L1718) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md)

- [ ] In progress — an admin-only, CSRF-filtered DHT route and in-app switches work independently of remote YAML editing. Runs #95 and #97 passed targeted route persistence and invalid-port no-write tests. Run #108 passed all 656 selected backend tests and 54 selected Web tests. Run #111 passed the new exact pending-DHT-policy state assertion and the Network active-versus-configured display regression within 656 backend and 55 Web tests; fresh-install runtime verification remains · F35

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

- [ ] In progress — general policy saves write changed paths only and focused UI tests pass; comments/defaults and restart round-trips still need runtime verification · F37

### F38

**Concurrent edits and alternate key spellings need round trips** · P2 · Verify behavior

The UI reads several DHT aliases, then writes canonical dht keys. It fetches current YAML before saving while using the displayed form as the comparison baseline.

**Work and acceptance** — Test dht, dhtRendezvous and supported casing styles, two tabs, stale forms and external edits. Surface conflicts and preserve the untouched settings.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.jsx#L191`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L191) · [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs)

- [ ] In progress — the UI fetches current YAML and writes canonical DHT keys; stale-tab conflict and casing/alias round-trip tests remain · F38

### F39

**Exposure notice depends on a running engine** · P2 · Confirmed gap

Network hides its public notice until stats show a running DHT. IsDhtRunning means Ready. The dismissal is stored under one browser-local key. Configuration intent, initial contact and healthy operation are different states.

**Work and acceptance** — Show configured public mode while bootstrapping and when unhealthy. Display saved versus active mode and pending restart. Scope acknowledgment to the node and material settings changes.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L316`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L316) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180)

- [ ] In progress — the public-mode notice is driven by configured policy rather than DHT readiness, and dismissal is scoped to host/path/configuration. The Network pane now surfaces the daemon's pending-restart state from application state; its test passed in run #108. When the dedicated DHT policy save needs a restart, application state now carries the exact saved values and the Network pane compares them with active DHT status. Backend and UI regression coverage passed in run #111; browser restart/lifecycle and external-configuration reload checks remain. The recurring DHT warning was corrected to describe slskdN rendezvous-key discovery and explicitly state that Soulseek file hashes are not published. · F39

### F40

**LAN-only wording overstates isolation** · P2 · Confirmed gap

The UI says LAN-only DHT is isolated and refers to trusted local peers. Documentation permits other transports and connections to known peers. Public DHT off does not imply total network isolation.

**Work and acceptance** — Rename the message to describe public discovery precisely. List enabled transports, known-peer behavior, STUN and local advertising independently. Verify each displayed state matches the daemon.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L371`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L371) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] In progress — public DHT and LAN-only wording was narrowed to discovery scope; each other transport and known-peer display still needs behavior verification · F40

### F41

**No browser proof of the complete switch lifecycle on main** · P1 · Verify behavior

The focused policy tests check the YAML change. The three hosted browser scenarios do not toggle public, LAN-only and off on a fresh instance, restart and check the result.

**Work and acceptance** — Add that workflow with controlled test routers and outbound counters. Assert no public bootstrap, lookup or announce in LAN-only and off modes, and successful ordinary transfers in both.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs)

- [ ] In progress — runs [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) through [#122](https://github.com/snapetech-org/slskdN/actions/runs/52711301089) exposed and resolved successive browser harness issues. Run [#121](https://github.com/snapetech-org/slskdN/actions/runs/52708447742) verified LAN-only configuration after restarting the daemon as a child process with the same data directory; #122 then exposed missing login in the transfer helper. Run [#123](https://github.com/snapetech-org/slskdN/actions/runs/52712861767) passed packaging, 660 backend tests (0 failed or skipped), 55 Web tests, policy checks, dependency audits and all container scans, but the DHT journey stopped because `getByLabel` matched both its checkbox and tooltip; one journey passed and two did not run. Checkbox-role selectors are corrected in the next run. Complete four-mode policy, router-traffic and ordinary-transfer coverage remains unverified · F41

### F42

**DHT stall fix needs evidence at the reported timescale** · P1 · Verify behavior

Issue 458 describes a 4.6-day stall. Main bounds announcement waits and has a stalled-bootstrap recovery test. The sole issue reply gives no build or duration. The three browser scenarios use a local fixture.

**Work and acceptance** — Run deterministic lost-response and restart tests, then a five-day controlled soak with periodic progress assertions. Record last successful announce, recovery count, sockets and memory. Link results to 209 and 458.

**Evidence** — [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 209](https://github.com/snapetech-org/slskdN/issues/209) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101)

- [ ] In progress — recovery state is now exposed as attempt count, reason, time, last-ready time and last successful contact; the DHT status endpoint carries those fields. A Linux soak collector writes fsynced JSONL with announces, recovery counts, RSS and socket FDs, and rejects disabled/LAN-only policy, missing beacon capability and stale announcements. Deterministic recovery assertions and collector guard tests are added to the hosted gate. The five-day run, controlled-outage restoration, and durable host evidence remain outstanding · F42

### F43

**Show network behavior at a glance** · P2 · Improvement

Multiple experimental feature gates default true. Individual services have additional requirements. Users cannot infer effective traffic from feature flags alone.

**Work and acceptance** — Add one screen showing configured, active, last contact and disable path for each network service. Offer a reversible Soulseek-only preset based on the documented reduction profile. Preserve the normal public-DHT default.

**Evidence** — [`src/slskd/Core/Options.cs#L1918`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L1918) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F43

### F33

**VPN and proxy coverage needs route-level evidence** · P2 · Verify behavior

VPN agent installation and activation are different steps. The network inventory includes DHT, STUN, mesh, peer traffic and external services with distinct controls.

**Work and acceptance** — Publish which paths each mode covers. Verify IPv4, IPv6, DNS, startup, disconnect, route change and recovery in an isolated lab. Show degraded status when expected routing is absent.

**Evidence** — [`src/slskdN.VpnAgent/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskdN.VpnAgent/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md) · [`tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs)

- [ ] Open · F33

### F73

**Network defaults conflict with policy prose** · P2 · Confirmed gap

The non-goals document says security-sensitive features must be opt-in and defaults should avoid unexpected publication. Runtime docs and the README explicitly describe public DHT as on.

**Work and acceptance** — Describe the intentional exception and exact data involved. Document how to opt out before first launch versus after startup. Carry the notice into all installation channels.

**Evidence** — [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md)

- [ ] In progress — the security non-goals now names public DHT as a default-on exception and identifies IP/port exposure. README, Docker, package guides and first-party metadata disclose the default and opt-out; the packaging validator checks the identity/disclosure markers, and the changelog announces the Save DHT restart notice. Installer prompts and externally published listing verification remain · F73


## W06

**Connection recovery and transfers** · [Execution steps](slskdn-remediation-plan.md#w06)

### F44

**Issue 201 still reports failures in the reporter's environment** · P1 · Verify behavior

The reporter's final update still described later disconnects and empty System Info. The browser journey now exercises two disconnect/reconnect cycles and checks that System Info updates live before reload. It does not yet match the reported duration, proxy and transfer conditions, or have reporter confirmation.

**Work and acceptance** — Simulate server loss, repeated reconnect, idle tabs, reverse proxy and delayed state while transfers run. Check live status before and after reload and collect a time series. Record build, environment and duration before closing the verification gap.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [`src/web/e2e/core-soulseek-journeys.spec.ts#L400`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts#L400) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] In progress — repeated disconnect/reconnect with live System Info assertions passed the core Soulseek browser journey in run #108 on the exact current source. Duration-matched, reverse-proxy and reporter-environment verification remain · F44

### F45

**UI can report transport connection before login** · P1 · Verify behavior

SystemOverview selects Connected when isConnected is true, before testing isLoggingIn. Setup Health similarly reports connected state. A socket and authenticated Soulseek session can differ.

**Work and acceptance** — Use explicit disconnected, connecting, authenticating, authenticated, stale and retry states. Exercise each with delayed events and prove search readiness matches the displayed status.

**Evidence** — [`src/web/src/components/System/Info/SystemOverview.jsx#L6`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SystemOverview.jsx#L6) · [`src/web/src/lib/setupHealthCheck.js#L105`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js#L105)

- [ ] In progress — overview and setup checks distinguish connecting and authenticated login; stale, retry and delayed-event paths still need end-to-end coverage · F45

### F46

**Blank and stale pages need recovery coverage** · P2 · Verify behavior

Issues 148, 200 and 223 describe browser or System failures. Current overview has fallback text, but a populated component in one successful run does not cover failed initial loads and recovery.

**Work and acceptance** — Test cold cache, stale PWA assets, background tab wake, service restart, lost state events, expired login and a URL prefix. Require useful error text and a recovery path without clearing browser data.

**Evidence** — [Issue 148](https://github.com/snapetech-org/slskdN/issues/148) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 223](https://github.com/snapetech-org/slskdN/issues/223) · [Issue 348](https://github.com/snapetech-org/slskdN/issues/348) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F46

### F47

**Real migration snapshots need a promotion test** · P1 · Verify behavior

Issue 436 concerned an upstream database missing StartOffset after migration. A focused migration test exists. It is outside the main push filter, and a clean database does not prove an in-place upgrade.

**Work and acceptance** — Use sanitized upstream and prior fork snapshots with active history. Verify backup, interrupted restore, second migration, row counts, resume and a working rollback on the packaged build.

**Evidence** — [Issue 436](https://github.com/snapetech-org/slskdN/issues/436) · [`tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md)

- [ ] In progress — migration tests are added to the trusted test selection; restore/test execution and packaged snapshot promotion remain · F47

### F48

**Aliased uploads need the same two-peer test as plain shares** · P1 · Verify behavior

The external patch for 449 and lifecycle tests cover alias resolution. The hosted journey shares a single plain fixture directory. The old bug was specific to aliases and nested exclusions.

**Work and acceptance** — Extend the journey to two aliases, nested exclusions, reindexing and a renamed folder. Verify successful permitted upload, unavailable excluded file and matching bytes on both ends.

**Evidence** — [Issue 449](https://github.com/snapetech-org/slskdN/issues/449) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts)

- [x] Verified — Security audit run [#115](https://github.com/snapetech-org/slskdN/actions/runs/52698005510) on `797078e7da13829730c0b2c3bd7ef32922a0b23e` completed all five jobs. The regression stage passed 660 backend tests (0 failed, 0 skipped), 55 Web tests, and all three browser journeys. The two-peer scenario exercised two aliases, a nested exclusion, a folder rename and share rescan; it confirmed the excluded file stayed out of browse results, downloaded the refreshed permitted file, compared received bytes with the source, and confirmed the sender recorded the exact upload bytes · F48

### F49

**Transfer fairness and recovery need sustained testing** · P2 · Verify behavior

Issue 438 and earlier network reports concern remote queues. A single successful transfer says little about fairness across busy peers.

**Work and acceptance** — Keep one peer remotely queued while another offers data. Assert per-user limits, useful progress, cancellation, retries, slot recovery and no duplicate finished files after restart.

**Evidence** — [Issue 438](https://github.com/snapetech-org/slskdN/issues/438) · [Issue 194](https://github.com/snapetech-org/slskdN/issues/194) · [`tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs)

- [ ] Open · F49

### F50

**Disk and database growth need a long-run budget** · P2 · Verify behavior

Issues 120 and 352 raise database size and transfer retention. Existing indexes and cleanup changes should be measured under realistic churn.

**Work and acceptance** — Replay large queues and search histories. Publish steady-state DB, WAL, cache, memory and I/O growth. Verify cleanup preserves active records and user-selected history.

**Evidence** — [Issue 120](https://github.com/snapetech-org/slskdN/issues/120) · [Issue 352](https://github.com/snapetech-org/slskdN/issues/352) · [`docs/transfer-operations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/transfer-operations.md)

- [ ] Open · F50

### F51

**Concurrent scans and idle resource use need a baseline** · P2 · Verify behavior

Historical cases include scan loops, cache crashes, excessive connections and long-open UI freezes. These are related workload tests, not proof of one current bug.

**Work and acceptance** — Run empty, typical and large synthetic libraries. Measure startup, scan, idle and active transfers with optional features on and off. Set regression limits for peak RAM, CPU, connections and UI response.

**Evidence** — [Issue 193](https://github.com/snapetech-org/slskdN/issues/193) · [Issue 199](https://github.com/snapetech-org/slskdN/issues/199) · [Issue 70](https://github.com/snapetech-org/slskdN/issues/70) · [Issue 35](https://github.com/snapetech-org/slskdN/issues/35) · [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs)

- [ ] Open · F51

### F52

**Rescue and multi-source claims require separate proof** · P2 · Verify behavior

The inventory separates automatic source replacement from experimental swarm downloads. A normal matched transfer does not establish either behavior.

**Work and acceptance** — Test stalled, mismatched and withdrawn sources with controlled fixtures. Preserve partial data, avoid duplicates and demonstrate safe fallback. Report which method actually completed each file.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/multipart-downloads.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/multipart-downloads.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs)

- [ ] Open · F52

### F53

**Resolve the open Wishlist request once** · P2 · Improvement

At audit time the only open issue asked for per-item search cooldown. PR 464 targeted it. Issue 437 concerns separate fallback behavior.

**Work and acceptance** — Review the existing contribution. Test persistence, default compatibility, scheduler restart, manual override and combined fallback searches. Publish a single decision and credit the contributor.

**Evidence** — [Issue 463](https://github.com/snapetech-org/slskdN/issues/463) · [PR 464](https://github.com/snapetech-org/slskdN/pull/464) · [Issue 437](https://github.com/snapetech-org/slskdN/issues/437)

- [ ] Open · F53


## W07

**Package qualification and rollback** · [Execution steps](slskdn-remediation-plan.md#w07)

### F06

**Smoke workflow is disabled** · P1 · Confirmed gap

The GitHub package-smoke job has a literal false condition. Its README points to internal GitLab execution. No current external installation receipts were established here.

**Work and acceptance** — Run isolated smoke jobs on release candidates and again on public packages. Publish evidence by version, channel, architecture and test depth. Mark unverified channels clearly.

**Evidence** — [`.github/workflows/package-smoke-disabled.yml#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/package-smoke-disabled.yml#L24) · [`packaging/smoke/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/README.md)

- [ ] In progress — a manual public package-smoke workflow replaces the disabled workflow; no published package run has completed · F06

### F07

**Metadata checks can end with “passed”** · P1 · Confirmed gap

The package driver labels Synology, Proxmox and Unraid metadata-only, Flatpak builds the manifest, and binary startup can be skipped. It still prints a common success result.

**Work and acceptance** — Separate metadata, build, install, first login, upgrade, transfer and uninstall outcomes. Require the appropriate completed stage before advertising a supported install.

**Evidence** — [`packaging/smoke/package-smoke#L188`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L188) · [`packaging/smoke/package-smoke#L353`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L353)

- [ ] In progress — smoke output distinguishes metadata, build, container startup and readiness depth. The new FreeBSD 15.2 amd64 workflow built and smoke-started the .NET 11 managed app successfully in hosted run [#1](https://github.com/snapetech-org/slskdN/actions/runs/52677333173); its short-retention artifact is not a public release asset. Other public package receipts remain pending · F07

### F08

**Stale channels and inconsistent pins** · P1 · Confirmed gap

StartOS instructions and Co-op Cloud reference .325, Cloudron builds on .359, TrueNAS selects latest over the chart appVersion, and Unraid uses latest. Those are repository pins. External availability is unverified.

**Work and acceptance** — Generate a channel manifest with version, digest, maintainer and last verified date. Test a pinned rollback. Clearly opt users into floating tags.

**Evidence** — [`packaging/startos/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/startos/README.md) · [`packaging/coop-cloud/slskdn/compose.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/coop-cloud/slskdn/compose.yml) · [`packaging/cloudron/Dockerfile`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/cloudron/Dockerfile) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`packaging/unraid/slskdn.xml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/unraid/slskdn.xml)

- [ ] In progress — repository pins now point to the latest observed stable release `.362`; a dated digest and channel qualification report is pending · F08

### F10

**Upgrade rollback covers more than binaries** · P1 · Verify behavior

The Linux installer retains previous binaries, then handles VPN units, directories, config ownership and service registration. The database migration guide has separate recovery steps. A single complete rollback was not demonstrated.

**Work and acceptance** — Fault-test interruption after each stage on disposable hosts. Restore service, previous version, owner and mode, database, shares and credentials together, then verify a transfer.

**Evidence** — [`packaging/linux/install-from-release.sh#L391`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L391) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md) · [`scripts/test-linux-installer-safety.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-linux-installer-safety.sh)

- [ ] Open · F10

### F18

**Health evidence is weak** · P2 · Confirmed gap

Docker permits a 60-minute startup grace period. The package smoke defaults to / while the daemon exposes /health. Web document availability alone says little about login, sharing or stalled workers.

**Work and acceptance** — Measure cold starts on large libraries. Split liveness, readiness and background progress. Detect a dead process promptly without treating loss of an external service as process failure.

**Evidence** — [`Dockerfile#L103`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L103) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401)

- [ ] In progress — anonymous `/health/live` and `/health/ready` routes are used by probes and smoke config; cold-start and large-library measurements remain · F18

### F19

**Flatpak needs native qualification** · P2 · Verify behavior

The launcher and pinned executable were exercised in temporary profiles. A native install, sandbox permissions, translated Downloads folder, user overrides and migration between IDs remain unverified.

**Work and acceptance** — On a real Flatpak host install, restart, migrate, complete a transfer, and verify an expendable library file remains immutable. Check both legacy and fresh overrides.

**Evidence** — [`packaging/flatpak/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/README.md) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml) · [`scripts/test-flatpak-launcher.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-flatpak-launcher.sh)

- [ ] Open · F19

### F20

**Simplify Linux runtime requirements** · P2 · Improvement

The release includes .NET and ASP.NET Core. The script also provisions a system runtime and starts the DLL via dotnet. Flatpak already eliminated a redundant runtime copy.

**Work and acceptance** — Measure a self-contained launch on supported distros and document the chosen servicing model. Remove extra package sources only after confirming upgrades and patch responsibility.

**Evidence** — [`packaging/linux/install-from-release.sh#L195`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L195) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml)

- [ ] Open · F20

### F21

**Asset matrix and package smoke disagree** · P2 · Confirmed gap

Current release assets include six ZIPs but no standalone DEB or RPM. The smoke driver looks for those files on the GitHub release. Its default archive selectors name x64 builds.

**Work and acceptance** — Separate repository installs from GitHub assets. Resolve the requested OS and architecture and fail clearly when a channel has no artifact. Validate ARM64, musl and both macOS variants.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`packaging/smoke/package-smoke#L225`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L225)

- [ ] Open · F21

### F22

**Expose artifact origin and component inventory** · P2 · Improvement

GitHub lists SHA-256 digests and a checksum file. The latest asset list shows no standalone SBOM or detached signatures. Registry-specific attestations were not assessed.

**Work and acceptance** — Link per-artifact provenance, SBOM, platform signing status and verification commands. Check that each digest identifies the tested build before promotion.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545) · [Build provenance](https://docs.github.com/en/actions/concepts/security/artifact-attestations)

- [ ] Open · F22

### F70

**Independent verification is difficult for users** · P2 · Improvement

The repository has multiple workflows, check scripts and status documents. A reader must reconstruct the evidence behind each release and feature manually.

**Work and acceptance** — Ship a small machine-readable verification manifest and human summary linking source SHA, artifacts, supported platforms, skipped tests, rollback and known limitations. Include reproducible local commands.

**Evidence** — [`docs/dev/release-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/release-checklist.md) · [`.github/workflows/build-on-tag.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml)

- [ ] Open · F70

### F76

**Make attribution auditable across releases** · P2 · Improvement

The project retains attribution and contributor rules. Issue 221 raised licensing and notice questions. A maintainer reply or closure alone cannot establish the contents of every distributed artifact.

**Work and acceptance** — Generate an inventory of upstream revisions, vendored patches, licenses and notices. Check extracted ZIPs, images, About and source links against it. Keep a dated record for each release.

**Evidence** — [Issue 221](https://github.com/snapetech-org/slskdN/issues/221) · [`NOTICE`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/NOTICE) · [`CONTRIBUTING.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/CONTRIBUTING.md) · [`docs/slsknet-runtime-sync.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/slsknet-runtime-sync.md)

- [ ] Open · F76


## W08

**Core experience and accessibility** · [Execution steps](slskdn-remediation-plan.md#w08)

### F77

**The language coverage page disagrees with itself** · P2 · Confirmed gap

It leads with 34 languages but later describes twelve catalogs and an older support scope. New translations are explicitly machine-drafted. Catalog key parity is a separate quality measure.

**Work and acceptance** — Generate the current language and key count from the shipping catalogs. Label human review status and publish a screenshot matrix for long strings, plurals and RTL on narrow screens.

**Evidence** — [`docs/localization-roadmap.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/localization-roadmap.md) · [`src/web/src/lib/interfaceLocaleCoverage.test.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/interfaceLocaleCoverage.test.js)

- [ ] In progress — the roadmap now reports 34 languages, 33 non-English catalogs and 5,740 source keys; the locale coverage test passes, including the new first-login help string. Native-speaker review and long-string/plural/RTL screenshot coverage remain · F77

### F78

**Give the core workflow a clear starting point** · P2 · Improvement

Navigation includes Discovery Graph, Playlist Intake, Lidarr, Solid and other optional tools. Their presence is a product choice. The current inventory puts most extensions in the experimental category.

**Work and acceptance** — Offer a reversible core navigation view with Search, Browse, Transfers, Messages and Settings. Keep existing services and public discovery unchanged when only hiding navigation. Measure first successful transfer and task completion.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md)

- [ ] Open · F78

### F79

**Build a first-run checklist before the dashboard** · P2 · Improvement

Setup health already covers useful connection and share checks. It is reached through System Info. Login, password source, DHT posture, writable downloads and optional library access span different surfaces.

**Work and acceptance** — Show the same checks on first use with safe destinations and a clear skip action. Verify a new operator can set credentials, inspect visibility and download without sharing an existing library.

**Evidence** — [`src/web/src/components/System/Info/SetupHealthCheckModal.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SetupHealthCheckModal.jsx) · [`src/web/src/lib/setupHealthCheck.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js) · [`docs/design/setup-experience-contract.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/design/setup-experience-contract.md)

- [ ] Open · F79

### F80

**Use current, purpose-driven screenshots** · P2 · Improvement

The main README is largely text and links. A claim about visual taste cannot be scored from source. No live visual usability study was performed in this pass.

**Work and acceptance** — Publish version-stamped screenshots of ordinary search, peer browse, queues, messages and settings at desktop and mobile widths using synthetic data. Separate optional experiments. Track task success with new users.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`scripts/live-ui-audit.mjs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/live-ui-audit.mjs) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F80

### F81

**Keyboard and assistive technology coverage is uneven** · P2 · Verify behavior

Primary navigation implements Enter and Space handling, and a 320px policy test exists. Those do not establish end-to-end focus order, return focus, announcements or screen reader behavior.

**Work and acceptance** — Test login, disclosure, search, cancellation, dialogs and DHT toggles with keyboard, zoom, high contrast and a screen reader. Include RTL and verify focus after reconnect.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx#L90`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx#L90) · [`src/web/e2e/ui-regressions.spec.ts#L1529`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts#L1529) · [`scripts/test-player-screen-reader.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-player-screen-reader.sh)

- [ ] Open · F81

### F82

**Reduce ambiguous labels and acronyms** · P3 · Improvement

README has to disambiguate two meanings of MCP. DHT, mesh, pods, federation and swarm names describe different services with different effects.

**Work and acceptance** — Use a plain-language explanation on first use, show which data each feature exchanges and give a direct link to its actual control. Check terminology across the UI, docs and packages.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F82


## W09

**Support and maintainability** · [Execution steps](slskdn-remediation-plan.md#w09)

### F54

**Close the loop on repeated issue reports** · P2 · Confirmed gap

The final response on 201 is from the reporter and reports failure. Issue 318 offers a prediction. Issue 458 states resolution without naming a version. Issue 336 later adds stronger verification.

**Work and acceptance** — Use one evidence entry with reported symptoms, affected version, failing scenario, fixed commit, shipped version, test result and limits. Distinguish reporter confirmation from maintainer reproduction.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [Issue 318](https://github.com/snapetech-org/slskdN/issues/318) · [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 336](https://github.com/snapetech-org/slskdN/issues/336) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F54

### F55

**Make support automation accountable** · P2 · Improvement

The existing bug form captures version, environment, symptoms and reproduction. It does not enforce elapsed time, last known good build or a verifiable outcome on closure.

**Work and acceptance** — Offer conditional fields for intermittent problems and a public-safe diagnostic summary. Consolidate automated replies, identify automated checks and require human review after one failed retest.

**Evidence** — [`.github/ISSUE_TEMPLATE/01-bug-report.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/01-bug-report.yml) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 201](https://github.com/snapetech-org/slskdN/issues/201)

- [ ] Open · F55

### F66

**Bug ledger status needs reconciliation** · P2 · Confirmed gap

Of 340 historical records, 329 say Verified, 10 Accepted and one Fixed. Six Accepted entries are rated High. Several represent ongoing guardrails whose scripts already pass.

**Work and acceptance** — Assign an owner and evidence date to the 11 residual rows. Move ongoing controls to a checks registry. Reproduce any open defect before assigning risk. Do not count all 340 as current bugs.

**Evidence** — [`docs/dev/bug-burndown-ledger.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bug-burndown-ledger.md) · [`scripts/check-remediation-baseline.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/check-remediation-baseline.sh)

- [ ] Open · F66

### F67

**Feature inventory is behind the test suite** · P2 · Confirmed gap

48 of 63 rows say unknown in Tests and five more say none/unknown. Some have test files, including auto-replace and share handling. Five rows are marked stable, including analyzer suppressions.

**Work and acceptance** — Replace placeholders with test paths, last run, actual platform and sign-off date. Move engineering controls out of user-feature counts. Require evidence for each stable claim.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs) · [`docs/status.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/status.md)

- [ ] Open · F67

### F69

**Large files concentrate unrelated responsibilities** · P3 · Improvement

24 backend and 22 UI source-tree files exceed 1,000 lines using the measured extensions. HashDbService is 6,243 lines and PlayerBar is 4,603. Size is a review signal only.

**Work and acceptance** — Extract bounded units when touching those paths. Start with policy serialization, transfer state and player lifecycle. Preserve characterization tests and compare startup, memory and bundle size.

**Evidence** — [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs) · [`src/web/src/components/Player/PlayerBar.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/Player/PlayerBar.jsx) · [`src/web/src/components/System/AdminPolicies/index.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx)

- [ ] Open · F69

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

- [ ] Open · F83

### F84

**Measure release confidence over time** · P3 · Improvement

Commit volume, user taste and bot attribution are poor substitutes for actual reliability metrics. The public tracker has 100 closed issues, 12 with zero comments, including items that may be linked to PRs.

**Work and acceptance** — Publish regression escapes, repeat reports, time to verified resolution, successful upgrades, channel lag and unverified closures. Separate feature requests from bugs. Link records to versions and checks.

**Evidence** — [Issues](https://github.com/snapetech-org/slskdN/issues?q=is%3Aissue+is%3Aclosed) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F84


## W10

**Release and channel verification** · [Execution steps](slskdn-remediation-plan.md#w10)

### F57

**Normal release-note validation still needs a version section** · P1 · Confirmed gap

The warning is in Unreleased and a new append-only fragment. The validator requires a dated version heading. The latest heading is still .362. This is expected before preparing a release.

**Work and acceptance** — At release preparation, move the relevant bullets, deduplicate overlapping security notes and validate the actual tag. Inspect GitHub, Discord and the Matrix link. Confirm the published announcement separately.

**Evidence** — [`docs/CHANGELOG.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md) · [`scripts/validate-release-notes.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/validate-release-notes.sh) · [`scripts/release_notes.py`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/release_notes.py) · [`.github/workflows/build-on-tag.yml#L551`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L551)

- [ ] In progress — the password change is announced in Unreleased; versioned release notes and external announcement are release-time work · F57

### F01

**Stable is behind the hardening** · P1 · Confirmed gap

The audited GitHub release was .362. Its source still supplies the shared Web UI fallback and listens for HTTPS on all interfaces when enabled. Main has the replacements. There are 21 intervening commits touching 176 files.

**Work and acceptance** — Qualify a corrected build. Test an upgrade from .362 with blank, legacy and custom credentials, an integration and a loopback bind. Publish a per-channel rollout table before claiming users are protected.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [Released login](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Core/Options.cs#L3616) · [Released HTTPS](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Bootstrap/WebHostConfigurationExtensions.cs#L75) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] Open · F01- [ ] In progress — runs [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) and [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) both passed install/package checks, 660 backend tests (0 failed or skipped), 55 Web tests, dependency audits and all container scans. #118 exposed a hidden-checkbox click failure; #119 fixed that and reached restart, then showed the test runner cannot rely on in-process application restart to restore the listener. Run [#120](https://github.com/snapetech-org/slskdN/actions/runs/52707927233) passed the same non-browser gates; the 15-second health retry correctly recorded that the process did not rebind after the application restart endpoint. The test now verifies the saved YAML policy and restarts the harness process with that persisted policy before checking live DHT mode and transfers. Exact-SHA browser rerun pending · F41
### Not established in this pass

- The backend unit suite cannot run locally because the `dotnet` CLI is not
  installed. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`;
  container recreation and stored-integration behavior still need coverage.
  F35's isolated DHT validation and invalid-port tests passed in runs #95 and
  #97; fresh-install runtime evidence remains. F36's dedicated DHT save action
  and incomplete-draft UI regression passed the hosted Web UI stage in #97. The
  repeated live System Info reconnect journey passed in #97; duration-matched,
  reverse-proxy and reporter-environment verification remain for F44.
  F28's corrected smoke script passed in hosted run #100. It verifies existing
  JWT survival through password change, old/new password behavior, explicit
  logout revocation and invalidation on restart. Multi-tab/OIDC recovery and
  API-key boundary coverage remain. An earlier local restore attempt was
  stopped by approval review after it tried a cloud metadata endpoint.
- The full CI dispatch, dedicated private E2E lane, native Windows smoke,
  release notes and per-channel package smoke have not been run for the current
  candidate. The test reporter has now been exercised by run #102; its first
  result retained 656 passed tests and zero skipped tests.
- The local production Web build did not complete: this checkout's pnpm links
  resolve CSS packages under `/tmp/slskqa`, and the existing Vite Less path
  guard rejects imports outside the repository. Offline relinking could not
  proceed because the local pnpm store lacks the `math-intrinsics@1.1.0`
  tarball. The latest focused test attempt also hit `ENOSPC` while pnpm tried
  to restore dependencies; a normal hosted-runner build/test is required.
- The full remediation baseline did not complete in this pass. Checks before
  `check-slsknet-runtime-sync.sh` passed; that check stopped when its Git fetch
  hit the environment's self-signed certificate chain. Checks after it were
  not run by that command.
- No Kubernetes server-side dry-run, package installation, public package
  smoke run, multi-host exposure check, live two-peer transfer, or five-day DHT
  soak was performed.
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

## Find a task by priority

**P1** — [F01](#f01) · [F02](#f02) · [F03](#f03) · [F04](#f04) · [F05](#f05) · [F06](#f06) · [F07](#f07) · [F08](#f08) · [F09](#f09) · [F10](#f10) · [F11](#f11) · [F12](#f12) · [F13](#f13) · [F14](#f14) · [F15](#f15) · [F23](#f23) · [F24](#f24) · [F25](#f25) · [F26](#f26) · [F27](#f27) · [F28](#f28) · [F31](#f31) · [F35](#f35) · [F36](#f36) · [F37](#f37) · [F41](#f41) · [F42](#f42) · [F44](#f44) · [F45](#f45) · [F47](#f47) · [F48](#f48) · [F56](#f56) · [F57](#f57) · [F58](#f58) · [F71](#f71)

**P2** — [F16](#f16) · [F17](#f17) · [F18](#f18) · [F19](#f19) · [F20](#f20) · [F21](#f21) · [F22](#f22) · [F29](#f29) · [F30](#f30) · [F32](#f32) · [F33](#f33) · [F34](#f34) · [F38](#f38) · [F39](#f39) · [F40](#f40) · [F43](#f43) · [F46](#f46) · [F49](#f49) · [F50](#f50) · [F51](#f51) · [F52](#f52) · [F53](#f53) · [F54](#f54) · [F55](#f55) · [F59](#f59) · [F60](#f60) · [F61](#f61) · [F62](#f62) · [F63](#f63) · [F64](#f64) · [F65](#f65) · [F66](#f66) · [F67](#f67) · [F68](#f68) · [F70](#f70) · [F72](#f72) · [F73](#f73) · [F74](#f74) · [F75](#f75) · [F76](#f76) · [F77](#f77) · [F78](#f78) · [F79](#f79) · [F80](#f80) · [F81](#f81)

**P3** — [F69](#f69) · [F82](#f82) · [F83](#f83) · [F84](#f84)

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

- [ ] Open — the event/coverage matrix is documented, but exact-commit full CI, versioned notes and per-channel package evidence have not run · F56

### F59

**Direct-main work is hard to trace between releases** · P2 · Confirmed gap

The branch API reported main as unprotected. The Nov 30–Dec 29 sample has 109 reachable commits and 11 merges. The recent security commit spans 85 files. Merge count alone cannot identify every direct push.

**Work and acceptance** — Keep direct main. Group changes by concern with an issue or rationale, tests, migration impact and revert steps. Enforce checks at promotion and consider protecting against deletion and force pushes while allowing normal updates.

**Evidence** — [Main](https://api.github.com/repos/snapetech-org/slskdN/branches/main) · [85-file commit](https://github.com/snapetech-org/slskdN/commit/6bda2a346d1ebf19c9b9ee3873f13c83842566cd) · [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/)

- [ ] Open · F59

### F60

**Skipped or canceled checks create evidence gaps** · P2 · Confirmed gap

15 commit subjects in the sample contain skip ci, including release metadata and an album/mixtape merge. The main security workflow cancels superseded runs. This does not establish that any particular release lacked tests.

**Work and acceptance** — Generate a release-range report linking the verified final tree and showing which changes missed independent checks. Limit skip markers to explicitly recognized mechanical updates.

**Evidence** — [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/) · [`.github/workflows/security-audit.yml#L15`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml#L15)

- [ ] Open · F60

### F61

**Fork validation depends on a named maintainer** · P2 · Confirmed gap

The fork validation workflow requires a maintainer-applied action label and a pool label. The reusable workflow is restricted to an isolated public-fork JIT pool; the caller previously advertised `pool:public`, which did not select a public runner. The checkout also used the PR merge ref instead of naming the exact head SHA.

**Work and acceptance** — Document how contributors get validation, use an authorized maintainer role for manual approvals and verify the tested SHA after updates. Preserve isolation and read-only permissions.

**Evidence** — [`.github/workflows/public-fork-pr.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/public-fork-pr.yml) · [`.github/workflows/security-audit.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml)

- [ ] In progress — the caller requires `action:ci` plus the existing `pool:hybrid` label and accurately describes the isolated JIT runner. It pins the updated reusable workflow, which checks out `github.event.pull_request.head.sha`, verifies `HEAD` and records the SHA in the summary. Static policy and workflow syntax checks pass; a labeled fork run must confirm the summary · F61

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

- [ ] In progress — migration, lifecycle and alias regressions are in the trusted selection. Run #102 on `44f68c2057f8fd13e256532fb489810cfbe2309c` passed 656 backend tests with zero skips and retained TRX artifact [18209961824](https://github.com/snapetech-org/slskdN/actions/runs/52675868035/artifacts/18209961824); Web UI and all three reconnect journey cases passed. The [coverage matrix](ci-coverage-matrix.md) and count/skip gate are now verified on that SHA. Full CI and broader regression selection remain · F63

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

- [ ] In progress — the stale warning-clean statement is corrected; a fresh analyzer baseline and changed-code warning gate remain · F65


## W02

**Safer installs and private diagnostics** · [Execution steps](slskdn-remediation-plan.md#w02)

### F02

**Catalog exposes an older admin interface** · P1 · Confirmed gap

The catalog calls .325 current, binds the daemon to all interfaces, publishes 5030 without a host address and supplies no unique Web UI password. The pinned version predates generated credentials. Internet reachability depends on the host.

**Work and acceptance** — Require a unique secret or controlled bootstrap and bind the host port to loopback by default. Test the published interface from a separate test host and verify the peer ports independently.

**Evidence** — [`packaging/catalogs/compose.yaml#L3`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/compose.yaml#L3) · [`packaging/catalogs/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/README.md) · [Issue 325](https://github.com/snapetech-org/slskdN/issues/325) · [Docker ports](https://docs.docker.com/engine/network/port-publishing/)

- [ ] In progress — Compose now requires a unique `SLSKD_PASSWORD`, binds the Web UI to loopback and keeps TCP/UDP peer ports separate; a separate-host exposure test is pending · F02

### F09

**Upstream installation collision remains possible** · P1 · Confirmed gap

The README fetches the latest published Linux installer. The .362 script stops slskd and lacks the new migration guard. Main still intentionally shares the upstream unit and paths. Debian and RPM declare conflicts.

**Work and acceptance** — Offer an isolated trial installation and preview the exact service, account and paths affected. Test upstream present, migrated, clean and canceled installations. Put the warning beside every installer command.

**Evidence** — [`README.md#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L42) · [Released installer](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/packaging/linux/install-from-release.sh#L319) · [`packaging/linux/install-from-release.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh) · [`packaging/debian/control`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/debian/control) · [`packaging/rpm/slskdn.spec`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/rpm/slskdn.spec)

- [ ] In progress — the Linux release installer now has a no-write `--preview` and `--isolated-trial` profile with a separate `slskdn-trial.service`, account, config/data paths, loopback Web UI on 5032 and Soulseek/shared DHT on 50310. Trial mode skips the system-wide VPN helper; README, Proxmox and AUR docs now state the replacement/conflict behavior beside install instructions. `bash scripts/check-linux-installer-safety.sh` passes, including invalid-name/port rejection, isolated config generation, a simulated upstream unit and an isolated replacement fixture that stops only the trial unit. runs #107 and #108 passed package-integrity checks after the AUR checksum correction. Full clean-host install, interrupted-install recovery and a release containing this installer remain · F09

### F11

**Installer trust instructions are incomplete** · P1 · Confirmed gap

README asks users to verify the installer but the command block goes directly from download to sudo. The script checks the archive, which happens after the installer itself starts.

**Work and acceptance** — Show an exact pinned-version installer verification sequence before sudo. Distribute signed provenance or an independently verifiable release manifest. Test a mismatched checksum stops execution.

**Evidence** — [`README.md#L49`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L49) · [`packaging/linux/install-from-release.sh#L147`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L147) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545)

- [ ] In progress — installer instructions verify provenance and checksums, and the next release workflow emits attestations; `.362` is not retroactively attested and mismatch execution is not yet evidenced · F11

### F12

**APT trust differs across install branches** · P1 · Confirmed gap

One Linux path places a Microsoft key in trusted.gpg.d without a per-source signed-by restriction. The Ubuntu backports branch checks the fingerprint and uses a scoped keyring.

**Work and acceptance** — Apply a verified, scoped keyring to both branches. Test upgrades on supported distributions and preserve unrelated administrator-managed repository settings.

**Evidence** — [`packaging/linux/install-from-release.sh#L213`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L213)

- [ ] In progress — both Microsoft key paths are fingerprint-checked and scoped to `signed-by`; installer safety tests cover source behavior, while fresh distro upgrade qualification remains · F12

### F13

**Ubuntu instructions disagree** · P1 · Confirmed gap

Getting Started names ppa:snapetech/slskdn while the smoke configuration names ppa:keefshape/slskdn. A successful smoke against one would not establish the other works.

**Work and acceptance** — Verify the published owner and signing identity. Use one source of truth for the website, documentation, smoke and release jobs. Install from that source in a fresh test image.

**Evidence** — [`docs/getting-started.md#L50`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L50) · [`packaging/smoke/project.env#L18`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env#L18)

- [ ] In progress — docs and smoke metadata use one PPA source; fresh-image install and live signing identity verification remain · F13

### F14

**Manual archive instructions name the wrong launcher** · P1 · Confirmed gap

Getting Started says ./slskdn and slskdn.exe. The project, Linux archive and package smoke use slskd. The release job zips the publish output without a launcher rename.

**Work and acceptance** — Read archive entries from all six downloads, document exact case-sensitive launch commands per platform, and run each with --version in package smoke.

**Evidence** — [`docs/getting-started.md#L119`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L119) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`src/slskd/slskd.csproj`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/slskd.csproj)

- [ ] In progress — the release matrix now verifies each of six archives contains its exact-case `slskd`/`slskd.exe` launcher and that the executable reports the expected version before upload; hosted release-pipeline evidence remains · F14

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

- [ ] In progress — the security guide now describes implemented controls and non-goals; config drift validation passes, while runtime proof for every claimed control remains · F24

### F25

**Package privacy promises exceed the product guarantee** · P1 · Confirmed gap

Homebrew, Synology and TrueNAS copy advertises anonymous transports or enhanced anonymity. The security non-goals explicitly exclude end-to-end anonymity, and public DHT is on by default.

**Work and acceptance** — Describe each transport, exact traffic covered, dependencies and remaining disclosure. Apply the same copy review to package help, installer output and questions as to the main README.

**Evidence** — [`packaging/homebrew/README.md#L57`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/homebrew/README.md#L57) · [`packaging/synology-spk/scripts/postinst#L183`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L183) · [`packaging/truenas-scale/charts/slskdn/README.md#L63`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/README.md#L63) · [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md)

- [ ] In progress — obsolete Tor, I2P, privacy-layer and obfuscated-transport setup pages were withdrawn. The remaining 2025 Phase 12 and April hardening documents are labeled historical; package descriptions now identify the SnapeTech fork, and Synology translations no longer claim a private decentralized network. Installer prompts and external store listings still need review · F25

### F34

**Security intake lacks a single discoverable policy** · P2 · Confirmed gap

The issue template links private reporting. No standard SECURITY.md appears in the checkout. Logging guidance and historical key-rotation notes serve different purposes.

**Work and acceptance** — Add supported versions, private reporting route, response process and remediation publication policy. Verify the private form is enabled. Link prior incident closure evidence without reproducing secrets.

**Evidence** — [`.github/ISSUE_TEMPLATE/config.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/config.yml) · [`docs/SECURITY-GUIDELINES.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY-GUIDELINES.md) · [`docs/SECURITY_KEY_ROTATION.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY_KEY_ROTATION.md)

- [ ] In progress — `SECURITY.md` and a scan policy are present, and the contributor copyright terms were corrected; GitHub private reporting availability and response handling remain unverified · F34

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

- [ ] In progress — publisher/fork identity and support wording were corrected across core docs and several manifests; Cloudron raw links now target the canonical repository; every install channel still needs a final copy sweep · F75


## W03

**Credentials and collection permissions** · [Execution steps](slskdn-remediation-plan.md#w03)

### F26

**Users can reach login with no recovery directions** · P1 · Confirmed gap

The login form provides inputs and API errors without a pointer to the per-start password location. Debian and Linux completion text points to the Web UI without explaining the new credential.

**Work and acceptance** — Show static first-login help without revealing any live secret or local server path. Cover Docker, native service and Flatpak. Test a first-time user can sign in with only the installer output.

**Evidence** — [`src/web/src/components/LoginForm.jsx#L133`](https://github.com/snapetech-org/slskdN/blob/main/src/web/src/components/LoginForm.jsx) · [`packaging/debian/postinst`](https://github.com/snapetech-org/slskdN/blob/main/packaging/debian/postinst) · [`packaging/linux/install-from-release.sh#L410`](https://github.com/snapetech-org/slskdN/blob/main/packaging/linux/install-from-release.sh) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md)

- [ ] In progress — the login screen now links to the public first-run guide without exposing a secret or filesystem path. Docker/native recovery steps are in `docs/getting-started.md`; Flatpak password-file guidance is linked there. Linux, Debian and Proxmox completion output now explains password setup before service start and points to recovery help. The 8-test LoginForm/locale run and ESLint passed; an actual fresh-install sign-in using only installer output remains pending · F26

### F27

**Configuration precedence can surprise upgrades** · P1 · Verify behavior

YAML loads after environment variables. A pre-existing legacy YAML value can mask SLSKD_PASSWORD. The live login test changes the environment with no competing YAML password.

**Work and acceptance** — Add a non-secret source indicator and mixed-source tests for Docker recreation, CLI override, empty values, old YAML and stored integrations. Warn if a supplied password is being overridden.

**Evidence** — [`src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] In progress — startup identifies the effective Web UI password source without logging its value and warns when multiple providers supply one. Security/configuration docs state the real precedence. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`, including empty environment/YAML fallback. Container recreation and stored-integration behavior still need coverage · F27

### F28

**Existing credentials and sessions need lifecycle evidence** · P1 · Verify behavior

The daemon login test proves rejection of the old password and acceptance of the new one. It does not reuse a prior authenticated token after rotation or exercise OIDC and API-key clients.

**Work and acceptance** — Define the intended session policy for password change, restart, revocation and OIDC recovery. Test those boundaries with existing sessions, browser tabs and integrations.

**Evidence** — [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`src/slskd/Core/Security/SecurityService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/SecurityService.cs) · [`docs/oidc-authentication.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/oidc-authentication.md)

- [ ] In progress — docs now match the code: one-hour JWT default, 32–255-character signing key, password changes affect new sign-ins, logout revokes the current JWT, signing-key rotation plus restart invalidates JWT sessions, and API keys remain independent. Hosted run #100 passed the daemon smoke checks for existing JWT survival through password change, old-password rejection/new-password acceptance, logout revocation and invalidation after restart. Multi-tab/OIDC recovery and API-key boundary behavior still need runtime tests · F28

### F29

**An expired bootstrap file can remain** · P2 · Confirmed gap

InitialWebPassword returns early when a real password is configured. It does not retire its previous temporary file there. The old value is rejected in the restart test, but the file can mislead an operator.

**Work and acceptance** — Identify and retire only application-owned stale bootstrap material. Test temporary-to-permanent transition, existing files and restart. Keep credentials out of logs.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L16`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L16) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh)

- [x] Verified — startup retires the old temporary Web UI password only when its contents match the generated 48-character uppercase-hex format and the path is a regular file. Unknown contents and symlinks are preserved. Hosted run #94 passed the transition, preserved-file and symlink tests · F29

### F30

**Windows and container privacy vary by filesystem** · P2 · Verify behavior

Unix bootstrap creation requests 0600. Windows inherits directory permissions. The container uses umask 0022 and an optional strict directory policy. NAS ACL and bind-mount behavior need separate proof.

**Work and acceptance** — Run a non-owner access matrix against app state, config, temporary credential, backups and logs. Do not alter the ownership of an existing music collection.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L24) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md) · [`packaging/docker/slskdn-container-start`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/docker/slskdn-container-start) · [`Dockerfile#L112`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L112)

- [ ] Open · F30

### F31

**Collection immutability needs end-to-end proof** · P1 · Verify behavior

Share guards parse aliases and exclusions. The loopback test uses a fixture. Neither fact by itself establishes that every install leaves an existing collection unchanged.

**Work and acceptance** — Run browse, upload, scan, download replacement, cleanup and optional remediation with a read-only synthetic library. Compare paths, hashes and permissions before and after on each supported filesystem.

**Evidence** — [`src/slskd/Shares/SharePathGuard.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Shares/SharePathGuard.cs) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs) · [`scripts/test-core-soulseek-journeys.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-core-soulseek-journeys.sh)

- [ ] In progress — the E2E journey exercises browse, search, download and sender upload with the complete synthetic collection tree read-only, checks source bytes and write bits, restores permissions and compares the full tree snapshot. All three browser journeys passed in run #108. Share scan, upload and cleanup assertions are covered; supported-filesystem and remediation-path qualification remain · F31

### F32

**Separate read access from optional write features** · P2 · Improvement

Remote file management defaults off, but the product also contains file deletion, auto-tagging and library remediation. The inventory labels these workflows experimental.

**Work and acceptance** — Expose read-only status and destination overlap in setup. Offer a dry run and recovery path for deliberate changes. Test a read-only library plus writable incoming and staging folders.

**Evidence** — [`src/slskd/Core/Options.cs#L227`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L227) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/docker-download-permissions.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/docker-download-permissions.md)

- [ ] Open · F32


## W04

**Charts and configuration bindings** · [Execution steps](slskdn-remediation-plan.md#w04)

### F03

**TrueNAS generates invalid Service protocols** · P1 · Confirmed gap

The chart inserts HTTP and HTTPS directly into Service.spec.ports[].protocol. Kubernetes requires TCP, UDP or SCTP there. The default HTTP service alone triggers the mismatch.

**Work and acceptance** — Use TCP and keep application protocols separate. Render default and HTTPS-enabled variants and pass Kubernetes server-side dry-run before advertising this chart.

**Evidence** — [`packaging/truenas-scale/charts/slskdn/values.yaml#L19`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml#L19) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12) · [Kubernetes Service](https://kubernetes.io/docs/reference/kubernetes-api/core/service-v1/)

- [ ] In progress — both charts render TCP Service protocols and pass local lint/render checks; Kubernetes server-side validation is pending · F03

### F04

**23 advertised settings need runtime binding checks** · P1 · Verify behavior

Both chart values files list the same 32 SLSKD names. 23 have no matching literal or option attribute in the inspected daemon, Dockerfile or launcher. Mesh, privacy and API switches are among them. Dynamic mappings need a runtime check.

**Work and acceptance** — Bind or remove every unmatched key. Change one value at a time and assert the effective server option and observable behavior. Do not offer a privacy switch without that proof.

**Evidence** — [`packaging/helm/slskdn/values.yaml#L39`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L39) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101)

- [ ] In progress — chart environment names now have source binding checks and defaults align with the daemon; effective option behavior in a running deployment remains unverified · F04

### F05

**Credential handling varies by installer** · P1 · Confirmed gap

The Helm guide puts a Soulseek password in a command argument. Both deployment templates write literal environment values. Neither default values file offers a dedicated Web UI secret reference.

**Work and acceptance** — Offer existingSecret and secretKeyRef for both accounts. Verify rendered examples have no literal secret and a clean install has documented Web UI recovery.

**Evidence** — [`packaging/helm/slskdn/README.md#L20`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/README.md#L20) · [`packaging/helm/slskdn/templates/deployment.yaml#L37`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/deployment.yaml#L37) · [`packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35)

- [ ] In progress — Helm and TrueNAS render Web UI and Soulseek passwords as Secret references; package-wide credential lifecycle checks remain · F05

### F15

**Synology generated config does not match the main examples** · P1 · Verify behavior

The template and installer use soulseek.listen.port and directories.shared. The canonical settings are soulseek.listen_port and shares.directories. Its firewall script expects TCP 2234.

**Work and acceptance** — Generate from the current schema, confirm actual bound addresses and share list, check TCP and UDP separately, and test login after DSM restart. Label unsupported DSM versions.

**Evidence** — [`packaging/synology-spk/scripts/postinst#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L42) · [`packaging/synology-spk/conf/slskd.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/conf/slskd.yml) · [`packaging/synology-spk/scripts/common#L133`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/common#L133) · [`config/slskd.example.yml#L520`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/config/slskd.example.yml#L520)

- [ ] In progress — Synology YAML and TCP/UDP firewall rules use the daemon schema and port 50300; metadata validation passes, while DSM install/upgrade tests remain · F15

### F16

**Peer ports are not exposed by either chart Service** · P2 · Confirmed gap

Both Services publish web ports only. Chart defaults choose 2234 for Soulseek while the main Docker path uses 50300. A custom port can be valid, but incoming peers need a matching route.

**Work and acceptance** — Provide explicit optional TCP and UDP peer services and examples for NAT. Verify configured listener, service, forwarded port and advertised endpoint agree.

**Evidence** — [`packaging/helm/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/service.yaml) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml) · [`packaging/helm/slskdn/values.yaml#L52`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L52)

- [ ] In progress — both chart Services expose Soulseek TCP and DHT UDP at 50300 by default, and render checks pass; NAT/advertised endpoint verification remains · F16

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

- [ ] Open · F68


## W05

**DHT and configuration persistence** · [Execution steps](slskdn-remediation-plan.md#w05)

### F35

**Default administrators cannot save the in-app switch** · P1 · Confirmed gap

Public DHT is intentionally on. Remote configuration defaults off, and the Policies save button is disabled in that state. The shortcut and YAML examples help but do not meet the default in-app opt-out goal.

**Work and acceptance** — Keep public discovery on. Provide a narrowly authorized local admin control independent of full YAML editing, with restart guidance. For managed installs, explain which source controls the value. Verify a fresh install can opt out without exposing general config editing.

**Evidence** — [`src/slskd/Core/Options.cs#L219`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L219) · [`src/web/src/components/System/AdminPolicies/index.jsx#L1718`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L1718) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md)

- [ ] In progress — an admin-only, CSRF-filtered DHT route and in-app switches work independently of remote YAML editing. Runs #95 and #97 passed targeted route persistence and invalid-port no-write tests. Run #108 passed all 656 selected backend tests and 54 selected Web tests. Run #111 passed the new exact pending-DHT-policy state assertion and the Network active-versus-configured display regression within 656 backend and 55 Web tests; fresh-install runtime verification remains · F35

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

- [ ] In progress — general policy saves write changed paths only and focused UI tests pass; comments/defaults and restart round-trips still need runtime verification · F37

### F38

**Concurrent edits and alternate key spellings need round trips** · P2 · Verify behavior

The UI reads several DHT aliases, then writes canonical dht keys. It fetches current YAML before saving while using the displayed form as the comparison baseline.

**Work and acceptance** — Test dht, dhtRendezvous and supported casing styles, two tabs, stale forms and external edits. Surface conflicts and preserve the untouched settings.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.jsx#L191`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L191) · [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs)

- [ ] In progress — the UI fetches current YAML and writes canonical DHT keys; stale-tab conflict and casing/alias round-trip tests remain · F38

### F39

**Exposure notice depends on a running engine** · P2 · Confirmed gap

Network hides its public notice until stats show a running DHT. IsDhtRunning means Ready. The dismissal is stored under one browser-local key. Configuration intent, initial contact and healthy operation are different states.

**Work and acceptance** — Show configured public mode while bootstrapping and when unhealthy. Display saved versus active mode and pending restart. Scope acknowledgment to the node and material settings changes.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L316`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L316) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180)

- [ ] In progress — the public-mode notice is driven by configured policy rather than DHT readiness, and dismissal is scoped to host/path/configuration. The Network pane now surfaces the daemon's pending-restart state from application state; its test passed in run #108. When the dedicated DHT policy save needs a restart, application state now carries the exact saved values and the Network pane compares them with active DHT status. Backend and UI regression coverage passed in run #111; browser restart/lifecycle and external-configuration reload checks remain. The recurring DHT warning was corrected to describe slskdN rendezvous-key discovery and explicitly state that Soulseek file hashes are not published. · F39

### F40

**LAN-only wording overstates isolation** · P2 · Confirmed gap

The UI says LAN-only DHT is isolated and refers to trusted local peers. Documentation permits other transports and connections to known peers. Public DHT off does not imply total network isolation.

**Work and acceptance** — Rename the message to describe public discovery precisely. List enabled transports, known-peer behavior, STUN and local advertising independently. Verify each displayed state matches the daemon.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L371`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L371) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] In progress — public DHT and LAN-only wording was narrowed to discovery scope; each other transport and known-peer display still needs behavior verification · F40

### F41

**No browser proof of the complete switch lifecycle on main** · P1 · Verify behavior

The focused policy tests check the YAML change. The three hosted browser scenarios do not toggle public, LAN-only and off on a fresh instance, restart and check the result.

**Work and acceptance** — Add that workflow with controlled test routers and outbound counters. Assert no public bootstrap, lookup or announce in LAN-only and off modes, and successful ordinary transfers in both.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs)

- [ ] In progress — run [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) on `e5922e3` passed install/package checks, 660 backend tests (0 failed or skipped), 55 Web tests, the security/discovery/reconnect policy step, dependency audits and all three container scans. The DHT browser journey failed on a hidden-checkbox click; one earlier journey passed and two did not run. Run [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) passed the same gates and the visible-label change advanced the DHT journey through policy save, then the helper failed on the expected brief `ECONNREFUSED` while the daemon restarted. The health poll now retries transient socket failures within a 15-second deadline; exact-SHA rerun pending · F41

### F42

**DHT stall fix needs evidence at the reported timescale** · P1 · Verify behavior

Issue 458 describes a 4.6-day stall. Main bounds announcement waits and has a stalled-bootstrap recovery test. The sole issue reply gives no build or duration. The three browser scenarios use a local fixture.

**Work and acceptance** — Run deterministic lost-response and restart tests, then a five-day controlled soak with periodic progress assertions. Record last successful announce, recovery count, sockets and memory. Link results to 209 and 458.

**Evidence** — [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 209](https://github.com/snapetech-org/slskdN/issues/209) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101)

- [ ] In progress — existing recovery code and test coverage remain; the selected hosted backend suite passed in run #111, but durable recovery telemetry and the five-day soak are still outstanding · F42

### F43

**Show network behavior at a glance** · P2 · Improvement

Multiple experimental feature gates default true. Individual services have additional requirements. Users cannot infer effective traffic from feature flags alone.

**Work and acceptance** — Add one screen showing configured, active, last contact and disable path for each network service. Offer a reversible Soulseek-only preset based on the documented reduction profile. Preserve the normal public-DHT default.

**Evidence** — [`src/slskd/Core/Options.cs#L1918`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L1918) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F43

### F33

**VPN and proxy coverage needs route-level evidence** · P2 · Verify behavior

VPN agent installation and activation are different steps. The network inventory includes DHT, STUN, mesh, peer traffic and external services with distinct controls.

**Work and acceptance** — Publish which paths each mode covers. Verify IPv4, IPv6, DNS, startup, disconnect, route change and recovery in an isolated lab. Show degraded status when expected routing is absent.

**Evidence** — [`src/slskdN.VpnAgent/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskdN.VpnAgent/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md) · [`tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs)

- [ ] Open · F33

### F73

**Network defaults conflict with policy prose** · P2 · Confirmed gap

The non-goals document says security-sensitive features must be opt-in and defaults should avoid unexpected publication. Runtime docs and the README explicitly describe public DHT as on.

**Work and acceptance** — Describe the intentional exception and exact data involved. Document how to opt out before first launch versus after startup. Carry the notice into all installation channels.

**Evidence** — [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md)

- [ ] In progress — the security non-goals now names public DHT as a default-on exception and identifies IP/port exposure. README, Docker, package guides and first-party metadata disclose the default and opt-out; the packaging validator checks the identity/disclosure markers, and the changelog announces the Save DHT restart notice. Installer prompts and externally published listing verification remain · F73


## W06

**Connection recovery and transfers** · [Execution steps](slskdn-remediation-plan.md#w06)

### F44

**Issue 201 still reports failures in the reporter's environment** · P1 · Verify behavior

The reporter's final update still described later disconnects and empty System Info. The browser journey now exercises two disconnect/reconnect cycles and checks that System Info updates live before reload. It does not yet match the reported duration, proxy and transfer conditions, or have reporter confirmation.

**Work and acceptance** — Simulate server loss, repeated reconnect, idle tabs, reverse proxy and delayed state while transfers run. Check live status before and after reload and collect a time series. Record build, environment and duration before closing the verification gap.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [`src/web/e2e/core-soulseek-journeys.spec.ts#L400`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts#L400) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] In progress — repeated disconnect/reconnect with live System Info assertions passed the core Soulseek browser journey in run #108 on the exact current source. Duration-matched, reverse-proxy and reporter-environment verification remain · F44

### F45

**UI can report transport connection before login** · P1 · Verify behavior

SystemOverview selects Connected when isConnected is true, before testing isLoggingIn. Setup Health similarly reports connected state. A socket and authenticated Soulseek session can differ.

**Work and acceptance** — Use explicit disconnected, connecting, authenticating, authenticated, stale and retry states. Exercise each with delayed events and prove search readiness matches the displayed status.

**Evidence** — [`src/web/src/components/System/Info/SystemOverview.jsx#L6`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SystemOverview.jsx#L6) · [`src/web/src/lib/setupHealthCheck.js#L105`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js#L105)

- [ ] In progress — overview and setup checks distinguish connecting and authenticated login; stale, retry and delayed-event paths still need end-to-end coverage · F45

### F46

**Blank and stale pages need recovery coverage** · P2 · Verify behavior

Issues 148, 200 and 223 describe browser or System failures. Current overview has fallback text, but a populated component in one successful run does not cover failed initial loads and recovery.

**Work and acceptance** — Test cold cache, stale PWA assets, background tab wake, service restart, lost state events, expired login and a URL prefix. Require useful error text and a recovery path without clearing browser data.

**Evidence** — [Issue 148](https://github.com/snapetech-org/slskdN/issues/148) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 223](https://github.com/snapetech-org/slskdN/issues/223) · [Issue 348](https://github.com/snapetech-org/slskdN/issues/348) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F46

### F47

**Real migration snapshots need a promotion test** · P1 · Verify behavior

Issue 436 concerned an upstream database missing StartOffset after migration. A focused migration test exists. It is outside the main push filter, and a clean database does not prove an in-place upgrade.

**Work and acceptance** — Use sanitized upstream and prior fork snapshots with active history. Verify backup, interrupted restore, second migration, row counts, resume and a working rollback on the packaged build.

**Evidence** — [Issue 436](https://github.com/snapetech-org/slskdN/issues/436) · [`tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md)

- [ ] In progress — migration tests are added to the trusted test selection; restore/test execution and packaged snapshot promotion remain · F47

### F48

**Aliased uploads need the same two-peer test as plain shares** · P1 · Verify behavior

The external patch for 449 and lifecycle tests cover alias resolution. The hosted journey shares a single plain fixture directory. The old bug was specific to aliases and nested exclusions.

**Work and acceptance** — Extend the journey to two aliases, nested exclusions, reindexing and a renamed folder. Verify successful permitted upload, unavailable excluded file and matching bytes on both ends.

**Evidence** — [Issue 449](https://github.com/snapetech-org/slskdN/issues/449) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts)

- [x] Verified — Security audit run [#115](https://github.com/snapetech-org/slskdN/actions/runs/52698005510) on `797078e7da13829730c0b2c3bd7ef32922a0b23e` completed all five jobs. The regression stage passed 660 backend tests (0 failed, 0 skipped), 55 Web tests, and all three browser journeys. The two-peer scenario exercised two aliases, a nested exclusion, a folder rename and share rescan; it confirmed the excluded file stayed out of browse results, downloaded the refreshed permitted file, compared received bytes with the source, and confirmed the sender recorded the exact upload bytes · F48

### F49

**Transfer fairness and recovery need sustained testing** · P2 · Verify behavior

Issue 438 and earlier network reports concern remote queues. A single successful transfer says little about fairness across busy peers.

**Work and acceptance** — Keep one peer remotely queued while another offers data. Assert per-user limits, useful progress, cancellation, retries, slot recovery and no duplicate finished files after restart.

**Evidence** — [Issue 438](https://github.com/snapetech-org/slskdN/issues/438) · [Issue 194](https://github.com/snapetech-org/slskdN/issues/194) · [`tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs)

- [ ] Open · F49

### F50

**Disk and database growth need a long-run budget** · P2 · Verify behavior

Issues 120 and 352 raise database size and transfer retention. Existing indexes and cleanup changes should be measured under realistic churn.

**Work and acceptance** — Replay large queues and search histories. Publish steady-state DB, WAL, cache, memory and I/O growth. Verify cleanup preserves active records and user-selected history.

**Evidence** — [Issue 120](https://github.com/snapetech-org/slskdN/issues/120) · [Issue 352](https://github.com/snapetech-org/slskdN/issues/352) · [`docs/transfer-operations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/transfer-operations.md)

- [ ] Open · F50

### F51

**Concurrent scans and idle resource use need a baseline** · P2 · Verify behavior

Historical cases include scan loops, cache crashes, excessive connections and long-open UI freezes. These are related workload tests, not proof of one current bug.

**Work and acceptance** — Run empty, typical and large synthetic libraries. Measure startup, scan, idle and active transfers with optional features on and off. Set regression limits for peak RAM, CPU, connections and UI response.

**Evidence** — [Issue 193](https://github.com/snapetech-org/slskdN/issues/193) · [Issue 199](https://github.com/snapetech-org/slskdN/issues/199) · [Issue 70](https://github.com/snapetech-org/slskdN/issues/70) · [Issue 35](https://github.com/snapetech-org/slskdN/issues/35) · [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs)

- [ ] Open · F51

### F52

**Rescue and multi-source claims require separate proof** · P2 · Verify behavior

The inventory separates automatic source replacement from experimental swarm downloads. A normal matched transfer does not establish either behavior.

**Work and acceptance** — Test stalled, mismatched and withdrawn sources with controlled fixtures. Preserve partial data, avoid duplicates and demonstrate safe fallback. Report which method actually completed each file.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/multipart-downloads.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/multipart-downloads.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs)

- [ ] Open · F52

### F53

**Resolve the open Wishlist request once** · P2 · Improvement

At audit time the only open issue asked for per-item search cooldown. PR 464 targeted it. Issue 437 concerns separate fallback behavior.

**Work and acceptance** — Review the existing contribution. Test persistence, default compatibility, scheduler restart, manual override and combined fallback searches. Publish a single decision and credit the contributor.

**Evidence** — [Issue 463](https://github.com/snapetech-org/slskdN/issues/463) · [PR 464](https://github.com/snapetech-org/slskdN/pull/464) · [Issue 437](https://github.com/snapetech-org/slskdN/issues/437)

- [ ] Open · F53


## W07

**Package qualification and rollback** · [Execution steps](slskdn-remediation-plan.md#w07)

### F06

**Smoke workflow is disabled** · P1 · Confirmed gap

The GitHub package-smoke job has a literal false condition. Its README points to internal GitLab execution. No current external installation receipts were established here.

**Work and acceptance** — Run isolated smoke jobs on release candidates and again on public packages. Publish evidence by version, channel, architecture and test depth. Mark unverified channels clearly.

**Evidence** — [`.github/workflows/package-smoke-disabled.yml#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/package-smoke-disabled.yml#L24) · [`packaging/smoke/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/README.md)

- [ ] In progress — a manual public package-smoke workflow replaces the disabled workflow; no published package run has completed · F06

### F07

**Metadata checks can end with “passed”** · P1 · Confirmed gap

The package driver labels Synology, Proxmox and Unraid metadata-only, Flatpak builds the manifest, and binary startup can be skipped. It still prints a common success result.

**Work and acceptance** — Separate metadata, build, install, first login, upgrade, transfer and uninstall outcomes. Require the appropriate completed stage before advertising a supported install.

**Evidence** — [`packaging/smoke/package-smoke#L188`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L188) · [`packaging/smoke/package-smoke#L353`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L353)

- [ ] In progress — smoke output distinguishes metadata, build, container startup and readiness depth. The new FreeBSD 15.2 amd64 workflow built and smoke-started the .NET 11 managed app successfully in hosted run [#1](https://github.com/snapetech-org/slskdN/actions/runs/52677333173); its short-retention artifact is not a public release asset. Other public package receipts remain pending · F07

### F08

**Stale channels and inconsistent pins** · P1 · Confirmed gap

StartOS instructions and Co-op Cloud reference .325, Cloudron builds on .359, TrueNAS selects latest over the chart appVersion, and Unraid uses latest. Those are repository pins. External availability is unverified.

**Work and acceptance** — Generate a channel manifest with version, digest, maintainer and last verified date. Test a pinned rollback. Clearly opt users into floating tags.

**Evidence** — [`packaging/startos/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/startos/README.md) · [`packaging/coop-cloud/slskdn/compose.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/coop-cloud/slskdn/compose.yml) · [`packaging/cloudron/Dockerfile`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/cloudron/Dockerfile) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`packaging/unraid/slskdn.xml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/unraid/slskdn.xml)

- [ ] In progress — repository pins now point to the latest observed stable release `.362`; a dated digest and channel qualification report is pending · F08

### F10

**Upgrade rollback covers more than binaries** · P1 · Verify behavior

The Linux installer retains previous binaries, then handles VPN units, directories, config ownership and service registration. The database migration guide has separate recovery steps. A single complete rollback was not demonstrated.

**Work and acceptance** — Fault-test interruption after each stage on disposable hosts. Restore service, previous version, owner and mode, database, shares and credentials together, then verify a transfer.

**Evidence** — [`packaging/linux/install-from-release.sh#L391`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L391) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md) · [`scripts/test-linux-installer-safety.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-linux-installer-safety.sh)

- [ ] Open · F10

### F18

**Health evidence is weak** · P2 · Confirmed gap

Docker permits a 60-minute startup grace period. The package smoke defaults to / while the daemon exposes /health. Web document availability alone says little about login, sharing or stalled workers.

**Work and acceptance** — Measure cold starts on large libraries. Split liveness, readiness and background progress. Detect a dead process promptly without treating loss of an external service as process failure.

**Evidence** — [`Dockerfile#L103`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L103) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401)

- [ ] In progress — anonymous `/health/live` and `/health/ready` routes are used by probes and smoke config; cold-start and large-library measurements remain · F18

### F19

**Flatpak needs native qualification** · P2 · Verify behavior

The launcher and pinned executable were exercised in temporary profiles. A native install, sandbox permissions, translated Downloads folder, user overrides and migration between IDs remain unverified.

**Work and acceptance** — On a real Flatpak host install, restart, migrate, complete a transfer, and verify an expendable library file remains immutable. Check both legacy and fresh overrides.

**Evidence** — [`packaging/flatpak/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/README.md) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml) · [`scripts/test-flatpak-launcher.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-flatpak-launcher.sh)

- [ ] Open · F19

### F20

**Simplify Linux runtime requirements** · P2 · Improvement

The release includes .NET and ASP.NET Core. The script also provisions a system runtime and starts the DLL via dotnet. Flatpak already eliminated a redundant runtime copy.

**Work and acceptance** — Measure a self-contained launch on supported distros and document the chosen servicing model. Remove extra package sources only after confirming upgrades and patch responsibility.

**Evidence** — [`packaging/linux/install-from-release.sh#L195`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L195) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml)

- [ ] Open · F20

### F21

**Asset matrix and package smoke disagree** · P2 · Confirmed gap

Current release assets include six ZIPs but no standalone DEB or RPM. The smoke driver looks for those files on the GitHub release. Its default archive selectors name x64 builds.

**Work and acceptance** — Separate repository installs from GitHub assets. Resolve the requested OS and architecture and fail clearly when a channel has no artifact. Validate ARM64, musl and both macOS variants.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`packaging/smoke/package-smoke#L225`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L225)

- [ ] Open · F21

### F22

**Expose artifact origin and component inventory** · P2 · Improvement

GitHub lists SHA-256 digests and a checksum file. The latest asset list shows no standalone SBOM or detached signatures. Registry-specific attestations were not assessed.

**Work and acceptance** — Link per-artifact provenance, SBOM, platform signing status and verification commands. Check that each digest identifies the tested build before promotion.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545) · [Build provenance](https://docs.github.com/en/actions/concepts/security/artifact-attestations)

- [ ] Open · F22

### F70

**Independent verification is difficult for users** · P2 · Improvement

The repository has multiple workflows, check scripts and status documents. A reader must reconstruct the evidence behind each release and feature manually.

**Work and acceptance** — Ship a small machine-readable verification manifest and human summary linking source SHA, artifacts, supported platforms, skipped tests, rollback and known limitations. Include reproducible local commands.

**Evidence** — [`docs/dev/release-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/release-checklist.md) · [`.github/workflows/build-on-tag.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml)

- [ ] Open · F70

### F76

**Make attribution auditable across releases** · P2 · Improvement

The project retains attribution and contributor rules. Issue 221 raised licensing and notice questions. A maintainer reply or closure alone cannot establish the contents of every distributed artifact.

**Work and acceptance** — Generate an inventory of upstream revisions, vendored patches, licenses and notices. Check extracted ZIPs, images, About and source links against it. Keep a dated record for each release.

**Evidence** — [Issue 221](https://github.com/snapetech-org/slskdN/issues/221) · [`NOTICE`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/NOTICE) · [`CONTRIBUTING.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/CONTRIBUTING.md) · [`docs/slsknet-runtime-sync.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/slsknet-runtime-sync.md)

- [ ] Open · F76


## W08

**Core experience and accessibility** · [Execution steps](slskdn-remediation-plan.md#w08)

### F77

**The language coverage page disagrees with itself** · P2 · Confirmed gap

It leads with 34 languages but later describes twelve catalogs and an older support scope. New translations are explicitly machine-drafted. Catalog key parity is a separate quality measure.

**Work and acceptance** — Generate the current language and key count from the shipping catalogs. Label human review status and publish a screenshot matrix for long strings, plurals and RTL on narrow screens.

**Evidence** — [`docs/localization-roadmap.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/localization-roadmap.md) · [`src/web/src/lib/interfaceLocaleCoverage.test.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/interfaceLocaleCoverage.test.js)

- [ ] In progress — the roadmap now reports 34 languages, 33 non-English catalogs and 5,740 source keys; the locale coverage test passes, including the new first-login help string. Native-speaker review and long-string/plural/RTL screenshot coverage remain · F77

### F78

**Give the core workflow a clear starting point** · P2 · Improvement

Navigation includes Discovery Graph, Playlist Intake, Lidarr, Solid and other optional tools. Their presence is a product choice. The current inventory puts most extensions in the experimental category.

**Work and acceptance** — Offer a reversible core navigation view with Search, Browse, Transfers, Messages and Settings. Keep existing services and public discovery unchanged when only hiding navigation. Measure first successful transfer and task completion.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md)

- [ ] Open · F78

### F79

**Build a first-run checklist before the dashboard** · P2 · Improvement

Setup health already covers useful connection and share checks. It is reached through System Info. Login, password source, DHT posture, writable downloads and optional library access span different surfaces.

**Work and acceptance** — Show the same checks on first use with safe destinations and a clear skip action. Verify a new operator can set credentials, inspect visibility and download without sharing an existing library.

**Evidence** — [`src/web/src/components/System/Info/SetupHealthCheckModal.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SetupHealthCheckModal.jsx) · [`src/web/src/lib/setupHealthCheck.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js) · [`docs/design/setup-experience-contract.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/design/setup-experience-contract.md)

- [ ] Open · F79

### F80

**Use current, purpose-driven screenshots** · P2 · Improvement

The main README is largely text and links. A claim about visual taste cannot be scored from source. No live visual usability study was performed in this pass.

**Work and acceptance** — Publish version-stamped screenshots of ordinary search, peer browse, queues, messages and settings at desktop and mobile widths using synthetic data. Separate optional experiments. Track task success with new users.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`scripts/live-ui-audit.mjs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/live-ui-audit.mjs) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F80

### F81

**Keyboard and assistive technology coverage is uneven** · P2 · Verify behavior

Primary navigation implements Enter and Space handling, and a 320px policy test exists. Those do not establish end-to-end focus order, return focus, announcements or screen reader behavior.

**Work and acceptance** — Test login, disclosure, search, cancellation, dialogs and DHT toggles with keyboard, zoom, high contrast and a screen reader. Include RTL and verify focus after reconnect.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx#L90`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx#L90) · [`src/web/e2e/ui-regressions.spec.ts#L1529`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts#L1529) · [`scripts/test-player-screen-reader.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-player-screen-reader.sh)

- [ ] Open · F81

### F82

**Reduce ambiguous labels and acronyms** · P3 · Improvement

README has to disambiguate two meanings of MCP. DHT, mesh, pods, federation and swarm names describe different services with different effects.

**Work and acceptance** — Use a plain-language explanation on first use, show which data each feature exchanges and give a direct link to its actual control. Check terminology across the UI, docs and packages.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F82


## W09

**Support and maintainability** · [Execution steps](slskdn-remediation-plan.md#w09)

### F54

**Close the loop on repeated issue reports** · P2 · Confirmed gap

The final response on 201 is from the reporter and reports failure. Issue 318 offers a prediction. Issue 458 states resolution without naming a version. Issue 336 later adds stronger verification.

**Work and acceptance** — Use one evidence entry with reported symptoms, affected version, failing scenario, fixed commit, shipped version, test result and limits. Distinguish reporter confirmation from maintainer reproduction.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [Issue 318](https://github.com/snapetech-org/slskdN/issues/318) · [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 336](https://github.com/snapetech-org/slskdN/issues/336) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F54

### F55

**Make support automation accountable** · P2 · Improvement

The existing bug form captures version, environment, symptoms and reproduction. It does not enforce elapsed time, last known good build or a verifiable outcome on closure.

**Work and acceptance** — Offer conditional fields for intermittent problems and a public-safe diagnostic summary. Consolidate automated replies, identify automated checks and require human review after one failed retest.

**Evidence** — [`.github/ISSUE_TEMPLATE/01-bug-report.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/01-bug-report.yml) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 201](https://github.com/snapetech-org/slskdN/issues/201)

- [ ] Open · F55

### F66

**Bug ledger status needs reconciliation** · P2 · Confirmed gap

Of 340 historical records, 329 say Verified, 10 Accepted and one Fixed. Six Accepted entries are rated High. Several represent ongoing guardrails whose scripts already pass.

**Work and acceptance** — Assign an owner and evidence date to the 11 residual rows. Move ongoing controls to a checks registry. Reproduce any open defect before assigning risk. Do not count all 340 as current bugs.

**Evidence** — [`docs/dev/bug-burndown-ledger.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bug-burndown-ledger.md) · [`scripts/check-remediation-baseline.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/check-remediation-baseline.sh)

- [ ] Open · F66

### F67

**Feature inventory is behind the test suite** · P2 · Confirmed gap

48 of 63 rows say unknown in Tests and five more say none/unknown. Some have test files, including auto-replace and share handling. Five rows are marked stable, including analyzer suppressions.

**Work and acceptance** — Replace placeholders with test paths, last run, actual platform and sign-off date. Move engineering controls out of user-feature counts. Require evidence for each stable claim.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs) · [`docs/status.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/status.md)

- [ ] Open · F67

### F69

**Large files concentrate unrelated responsibilities** · P3 · Improvement

24 backend and 22 UI source-tree files exceed 1,000 lines using the measured extensions. HashDbService is 6,243 lines and PlayerBar is 4,603. Size is a review signal only.

**Work and acceptance** — Extract bounded units when touching those paths. Start with policy serialization, transfer state and player lifecycle. Preserve characterization tests and compare startup, memory and bundle size.

**Evidence** — [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs) · [`src/web/src/components/Player/PlayerBar.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/Player/PlayerBar.jsx) · [`src/web/src/components/System/AdminPolicies/index.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx)

- [ ] Open · F69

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

- [ ] Open · F83

### F84

**Measure release confidence over time** · P3 · Improvement

Commit volume, user taste and bot attribution are poor substitutes for actual reliability metrics. The public tracker has 100 closed issues, 12 with zero comments, including items that may be linked to PRs.

**Work and acceptance** — Publish regression escapes, repeat reports, time to verified resolution, successful upgrades, channel lag and unverified closures. Separate feature requests from bugs. Link records to versions and checks.

**Evidence** — [Issues](https://github.com/snapetech-org/slskdN/issues?q=is%3Aissue+is%3Aclosed) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F84


## W10

**Release and channel verification** · [Execution steps](slskdn-remediation-plan.md#w10)

### F57

**Normal release-note validation still needs a version section** · P1 · Confirmed gap

The warning is in Unreleased and a new append-only fragment. The validator requires a dated version heading. The latest heading is still .362. This is expected before preparing a release.

**Work and acceptance** — At release preparation, move the relevant bullets, deduplicate overlapping security notes and validate the actual tag. Inspect GitHub, Discord and the Matrix link. Confirm the published announcement separately.

**Evidence** — [`docs/CHANGELOG.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md) · [`scripts/validate-release-notes.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/validate-release-notes.sh) · [`scripts/release_notes.py`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/release_notes.py) · [`.github/workflows/build-on-tag.yml#L551`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L551)

- [ ] In progress — the password change is announced in Unreleased; versioned release notes and external announcement are release-time work · F57

### F01

**Stable is behind the hardening** · P1 · Confirmed gap

The audited GitHub release was .362. Its source still supplies the shared Web UI fallback and listens for HTTPS on all interfaces when enabled. Main has the replacements. There are 21 intervening commits touching 176 files.

**Work and acceptance** — Qualify a corrected build. Test an upgrade from .362 with blank, legacy and custom credentials, an integration and a loopback bind. Publish a per-channel rollout table before claiming users are protected.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [Released login](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Core/Options.cs#L3616) · [Released HTTPS](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Bootstrap/WebHostConfigurationExtensions.cs#L75) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] Open · F01- [ ] In progress — runs [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134), [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978), and [#120](https://github.com/snapetech-org/slskdN/actions/runs/52707927233) passed install/package checks, 660 backend tests (0 failed or skipped), 55 Web tests, dependency audits and all container scans. Run [#121](https://github.com/snapetech-org/slskdN/actions/runs/52709813287) passed those non-browser gates, saved and verified the YAML policy, restarted the test child in its existing data directory, and observed the requested LAN-only state after restart. It then failed before transfer because the preceding alias-rename journey left the DHT fixture paths pointing at the old folder name; the two later browser journeys did not run. The transfer paths now derive from the renamed fixture directory. F41 remains in progress pending another exact-SHA run · F41
- Security audit run [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) on `e5922e36846d4fe7aa46b93174072ced96e69d46` passed install/package checks, **660 backend tests (0 failed, 0 skipped)**, **55 Web tests**, dependency audits and amd64, arm64 and VPN-relay scans. The browser suite passed its first journey but the new DHT journey timed out clicking a visually hidden Semantic UI checkbox because the visible label intercepted pointer events; the following two journeys did not run. Run [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) passed the same non-browser gates and the visible-label change reached daemon restart, but the existing health helper surfaced the expected transient connection refusal as a test failure; the remaining browser journeys did not run. Both failures are recorded against F41, which remains in progress.
### Not established in this pass

- The backend unit suite cannot run locally because the `dotnet` CLI is not
  installed. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`;
  container recreation and stored-integration behavior still need coverage.
  F35's isolated DHT validation and invalid-port tests passed in runs #95 and
  #97; fresh-install runtime evidence remains. F36's dedicated DHT save action
  and incomplete-draft UI regression passed the hosted Web UI stage in #97. The
  repeated live System Info reconnect journey passed in #97; duration-matched,
  reverse-proxy and reporter-environment verification remain for F44.
  F28's corrected smoke script passed in hosted run #100. It verifies existing
  JWT survival through password change, old/new password behavior, explicit
  logout revocation and invalidation on restart. Multi-tab/OIDC recovery and
  API-key boundary coverage remain. An earlier local restore attempt was
  stopped by approval review after it tried a cloud metadata endpoint.
- The full CI dispatch, dedicated private E2E lane, native Windows smoke,
  release notes and per-channel package smoke have not been run for the current
  candidate. The test reporter has now been exercised by run #102; its first
  result retained 656 passed tests and zero skipped tests.
- The local production Web build did not complete: this checkout's pnpm links
  resolve CSS packages under `/tmp/slskqa`, and the existing Vite Less path
  guard rejects imports outside the repository. Offline relinking could not
  proceed because the local pnpm store lacks the `math-intrinsics@1.1.0`
  tarball. The latest focused test attempt also hit `ENOSPC` while pnpm tried
  to restore dependencies; a normal hosted-runner build/test is required.
- The full remediation baseline did not complete in this pass. Checks before
  `check-slsknet-runtime-sync.sh` passed; that check stopped when its Git fetch
  hit the environment's self-signed certificate chain. Checks after it were
  not run by that command.
- No Kubernetes server-side dry-run, package installation, public package
  smoke run, multi-host exposure check, live two-peer transfer, or five-day DHT
  soak was performed.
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

## Find a task by priority

**P1** — [F01](#f01) · [F02](#f02) · [F03](#f03) · [F04](#f04) · [F05](#f05) · [F06](#f06) · [F07](#f07) · [F08](#f08) · [F09](#f09) · [F10](#f10) · [F11](#f11) · [F12](#f12) · [F13](#f13) · [F14](#f14) · [F15](#f15) · [F23](#f23) · [F24](#f24) · [F25](#f25) · [F26](#f26) · [F27](#f27) · [F28](#f28) · [F31](#f31) · [F35](#f35) · [F36](#f36) · [F37](#f37) · [F41](#f41) · [F42](#f42) · [F44](#f44) · [F45](#f45) · [F47](#f47) · [F48](#f48) · [F56](#f56) · [F57](#f57) · [F58](#f58) · [F71](#f71)

**P2** — [F16](#f16) · [F17](#f17) · [F18](#f18) · [F19](#f19) · [F20](#f20) · [F21](#f21) · [F22](#f22) · [F29](#f29) · [F30](#f30) · [F32](#f32) · [F33](#f33) · [F34](#f34) · [F38](#f38) · [F39](#f39) · [F40](#f40) · [F43](#f43) · [F46](#f46) · [F49](#f49) · [F50](#f50) · [F51](#f51) · [F52](#f52) · [F53](#f53) · [F54](#f54) · [F55](#f55) · [F59](#f59) · [F60](#f60) · [F61](#f61) · [F62](#f62) · [F63](#f63) · [F64](#f64) · [F65](#f65) · [F66](#f66) · [F67](#f67) · [F68](#f68) · [F70](#f70) · [F72](#f72) · [F73](#f73) · [F74](#f74) · [F75](#f75) · [F76](#f76) · [F77](#f77) · [F78](#f78) · [F79](#f79) · [F80](#f80) · [F81](#f81)

**P3** — [F69](#f69) · [F82](#f82) · [F83](#f83) · [F84](#f84)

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

- [ ] Open — the event/coverage matrix is documented, but exact-commit full CI, versioned notes and per-channel package evidence have not run · F56

### F59

**Direct-main work is hard to trace between releases** · P2 · Confirmed gap

The branch API reported main as unprotected. The Nov 30–Dec 29 sample has 109 reachable commits and 11 merges. The recent security commit spans 85 files. Merge count alone cannot identify every direct push.

**Work and acceptance** — Keep direct main. Group changes by concern with an issue or rationale, tests, migration impact and revert steps. Enforce checks at promotion and consider protecting against deletion and force pushes while allowing normal updates.

**Evidence** — [Main](https://api.github.com/repos/snapetech-org/slskdN/branches/main) · [85-file commit](https://github.com/snapetech-org/slskdN/commit/6bda2a346d1ebf19c9b9ee3873f13c83842566cd) · [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/)

- [ ] Open · F59

### F60

**Skipped or canceled checks create evidence gaps** · P2 · Confirmed gap

15 commit subjects in the sample contain skip ci, including release metadata and an album/mixtape merge. The main security workflow cancels superseded runs. This does not establish that any particular release lacked tests.

**Work and acceptance** — Generate a release-range report linking the verified final tree and showing which changes missed independent checks. Limit skip markers to explicitly recognized mechanical updates.

**Evidence** — [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/) · [`.github/workflows/security-audit.yml#L15`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml#L15)

- [ ] Open · F60

### F61

**Fork validation depends on a named maintainer** · P2 · Confirmed gap

The fork validation workflow requires a maintainer-applied action label and a pool label. The reusable workflow is restricted to an isolated public-fork JIT pool; the caller previously advertised `pool:public`, which did not select a public runner. The checkout also used the PR merge ref instead of naming the exact head SHA.

**Work and acceptance** — Document how contributors get validation, use an authorized maintainer role for manual approvals and verify the tested SHA after updates. Preserve isolation and read-only permissions.

**Evidence** — [`.github/workflows/public-fork-pr.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/public-fork-pr.yml) · [`.github/workflows/security-audit.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml)

- [ ] In progress — the caller requires `action:ci` plus the existing `pool:hybrid` label and accurately describes the isolated JIT runner. It pins the updated reusable workflow, which checks out `github.event.pull_request.head.sha`, verifies `HEAD` and records the SHA in the summary. Static policy and workflow syntax checks pass; a labeled fork run must confirm the summary · F61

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

- [ ] In progress — migration, lifecycle and alias regressions are in the trusted selection. Run #102 on `44f68c2057f8fd13e256532fb489810cfbe2309c` passed 656 backend tests with zero skips and retained TRX artifact [18209961824](https://github.com/snapetech-org/slskdN/actions/runs/52675868035/artifacts/18209961824); Web UI and all three reconnect journey cases passed. The [coverage matrix](ci-coverage-matrix.md) and count/skip gate are now verified on that SHA. Full CI and broader regression selection remain · F63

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

- [ ] In progress — the stale warning-clean statement is corrected; a fresh analyzer baseline and changed-code warning gate remain · F65


## W02

**Safer installs and private diagnostics** · [Execution steps](slskdn-remediation-plan.md#w02)

### F02

**Catalog exposes an older admin interface** · P1 · Confirmed gap

The catalog calls .325 current, binds the daemon to all interfaces, publishes 5030 without a host address and supplies no unique Web UI password. The pinned version predates generated credentials. Internet reachability depends on the host.

**Work and acceptance** — Require a unique secret or controlled bootstrap and bind the host port to loopback by default. Test the published interface from a separate test host and verify the peer ports independently.

**Evidence** — [`packaging/catalogs/compose.yaml#L3`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/compose.yaml#L3) · [`packaging/catalogs/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/README.md) · [Issue 325](https://github.com/snapetech-org/slskdN/issues/325) · [Docker ports](https://docs.docker.com/engine/network/port-publishing/)

- [ ] In progress — Compose now requires a unique `SLSKD_PASSWORD`, binds the Web UI to loopback and keeps TCP/UDP peer ports separate; a separate-host exposure test is pending · F02

### F09

**Upstream installation collision remains possible** · P1 · Confirmed gap

The README fetches the latest published Linux installer. The .362 script stops slskd and lacks the new migration guard. Main still intentionally shares the upstream unit and paths. Debian and RPM declare conflicts.

**Work and acceptance** — Offer an isolated trial installation and preview the exact service, account and paths affected. Test upstream present, migrated, clean and canceled installations. Put the warning beside every installer command.

**Evidence** — [`README.md#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L42) · [Released installer](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/packaging/linux/install-from-release.sh#L319) · [`packaging/linux/install-from-release.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh) · [`packaging/debian/control`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/debian/control) · [`packaging/rpm/slskdn.spec`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/rpm/slskdn.spec)

- [ ] In progress — the Linux release installer now has a no-write `--preview` and `--isolated-trial` profile with a separate `slskdn-trial.service`, account, config/data paths, loopback Web UI on 5032 and Soulseek/shared DHT on 50310. Trial mode skips the system-wide VPN helper; README, Proxmox and AUR docs now state the replacement/conflict behavior beside install instructions. `bash scripts/check-linux-installer-safety.sh` passes, including invalid-name/port rejection, isolated config generation, a simulated upstream unit and an isolated replacement fixture that stops only the trial unit. runs #107 and #108 passed package-integrity checks after the AUR checksum correction. Full clean-host install, interrupted-install recovery and a release containing this installer remain · F09

### F11

**Installer trust instructions are incomplete** · P1 · Confirmed gap

README asks users to verify the installer but the command block goes directly from download to sudo. The script checks the archive, which happens after the installer itself starts.

**Work and acceptance** — Show an exact pinned-version installer verification sequence before sudo. Distribute signed provenance or an independently verifiable release manifest. Test a mismatched checksum stops execution.

**Evidence** — [`README.md#L49`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L49) · [`packaging/linux/install-from-release.sh#L147`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L147) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545)

- [ ] In progress — installer instructions verify provenance and checksums, and the next release workflow emits attestations; `.362` is not retroactively attested and mismatch execution is not yet evidenced · F11

### F12

**APT trust differs across install branches** · P1 · Confirmed gap

One Linux path places a Microsoft key in trusted.gpg.d without a per-source signed-by restriction. The Ubuntu backports branch checks the fingerprint and uses a scoped keyring.

**Work and acceptance** — Apply a verified, scoped keyring to both branches. Test upgrades on supported distributions and preserve unrelated administrator-managed repository settings.

**Evidence** — [`packaging/linux/install-from-release.sh#L213`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L213)

- [ ] In progress — both Microsoft key paths are fingerprint-checked and scoped to `signed-by`; installer safety tests cover source behavior, while fresh distro upgrade qualification remains · F12

### F13

**Ubuntu instructions disagree** · P1 · Confirmed gap

Getting Started names ppa:snapetech/slskdn while the smoke configuration names ppa:keefshape/slskdn. A successful smoke against one would not establish the other works.

**Work and acceptance** — Verify the published owner and signing identity. Use one source of truth for the website, documentation, smoke and release jobs. Install from that source in a fresh test image.

**Evidence** — [`docs/getting-started.md#L50`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L50) · [`packaging/smoke/project.env#L18`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env#L18)

- [ ] In progress — docs and smoke metadata use one PPA source; fresh-image install and live signing identity verification remain · F13

### F14

**Manual archive instructions name the wrong launcher** · P1 · Confirmed gap

Getting Started says ./slskdn and slskdn.exe. The project, Linux archive and package smoke use slskd. The release job zips the publish output without a launcher rename.

**Work and acceptance** — Read archive entries from all six downloads, document exact case-sensitive launch commands per platform, and run each with --version in package smoke.

**Evidence** — [`docs/getting-started.md#L119`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L119) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`src/slskd/slskd.csproj`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/slskd.csproj)

- [ ] In progress — the release matrix now verifies each of six archives contains its exact-case `slskd`/`slskd.exe` launcher and that the executable reports the expected version before upload; hosted release-pipeline evidence remains · F14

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

- [ ] In progress — the security guide now describes implemented controls and non-goals; config drift validation passes, while runtime proof for every claimed control remains · F24

### F25

**Package privacy promises exceed the product guarantee** · P1 · Confirmed gap

Homebrew, Synology and TrueNAS copy advertises anonymous transports or enhanced anonymity. The security non-goals explicitly exclude end-to-end anonymity, and public DHT is on by default.

**Work and acceptance** — Describe each transport, exact traffic covered, dependencies and remaining disclosure. Apply the same copy review to package help, installer output and questions as to the main README.

**Evidence** — [`packaging/homebrew/README.md#L57`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/homebrew/README.md#L57) · [`packaging/synology-spk/scripts/postinst#L183`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L183) · [`packaging/truenas-scale/charts/slskdn/README.md#L63`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/README.md#L63) · [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md)

- [ ] In progress — obsolete Tor, I2P, privacy-layer and obfuscated-transport setup pages were withdrawn. The remaining 2025 Phase 12 and April hardening documents are labeled historical; package descriptions now identify the SnapeTech fork, and Synology translations no longer claim a private decentralized network. Installer prompts and external store listings still need review · F25

### F34

**Security intake lacks a single discoverable policy** · P2 · Confirmed gap

The issue template links private reporting. No standard SECURITY.md appears in the checkout. Logging guidance and historical key-rotation notes serve different purposes.

**Work and acceptance** — Add supported versions, private reporting route, response process and remediation publication policy. Verify the private form is enabled. Link prior incident closure evidence without reproducing secrets.

**Evidence** — [`.github/ISSUE_TEMPLATE/config.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/config.yml) · [`docs/SECURITY-GUIDELINES.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY-GUIDELINES.md) · [`docs/SECURITY_KEY_ROTATION.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY_KEY_ROTATION.md)

- [ ] In progress — `SECURITY.md` and a scan policy are present, and the contributor copyright terms were corrected; GitHub private reporting availability and response handling remain unverified · F34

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

- [ ] In progress — publisher/fork identity and support wording were corrected across core docs and several manifests; Cloudron raw links now target the canonical repository; every install channel still needs a final copy sweep · F75


## W03

**Credentials and collection permissions** · [Execution steps](slskdn-remediation-plan.md#w03)

### F26

**Users can reach login with no recovery directions** · P1 · Confirmed gap

The login form provides inputs and API errors without a pointer to the per-start password location. Debian and Linux completion text points to the Web UI without explaining the new credential.

**Work and acceptance** — Show static first-login help without revealing any live secret or local server path. Cover Docker, native service and Flatpak. Test a first-time user can sign in with only the installer output.

**Evidence** — [`src/web/src/components/LoginForm.jsx#L133`](https://github.com/snapetech-org/slskdN/blob/main/src/web/src/components/LoginForm.jsx) · [`packaging/debian/postinst`](https://github.com/snapetech-org/slskdN/blob/main/packaging/debian/postinst) · [`packaging/linux/install-from-release.sh#L410`](https://github.com/snapetech-org/slskdN/blob/main/packaging/linux/install-from-release.sh) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md)

- [ ] In progress — the login screen now links to the public first-run guide without exposing a secret or filesystem path. Docker/native recovery steps are in `docs/getting-started.md`; Flatpak password-file guidance is linked there. Linux, Debian and Proxmox completion output now explains password setup before service start and points to recovery help. The 8-test LoginForm/locale run and ESLint passed; an actual fresh-install sign-in using only installer output remains pending · F26

### F27

**Configuration precedence can surprise upgrades** · P1 · Verify behavior

YAML loads after environment variables. A pre-existing legacy YAML value can mask SLSKD_PASSWORD. The live login test changes the environment with no competing YAML password.

**Work and acceptance** — Add a non-secret source indicator and mixed-source tests for Docker recreation, CLI override, empty values, old YAML and stored integrations. Warn if a supplied password is being overridden.

**Evidence** — [`src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] In progress — startup identifies the effective Web UI password source without logging its value and warns when multiple providers supply one. Security/configuration docs state the real precedence. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`, including empty environment/YAML fallback. Container recreation and stored-integration behavior still need coverage · F27

### F28

**Existing credentials and sessions need lifecycle evidence** · P1 · Verify behavior

The daemon login test proves rejection of the old password and acceptance of the new one. It does not reuse a prior authenticated token after rotation or exercise OIDC and API-key clients.

**Work and acceptance** — Define the intended session policy for password change, restart, revocation and OIDC recovery. Test those boundaries with existing sessions, browser tabs and integrations.

**Evidence** — [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`src/slskd/Core/Security/SecurityService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/SecurityService.cs) · [`docs/oidc-authentication.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/oidc-authentication.md)

- [ ] In progress — docs now match the code: one-hour JWT default, 32–255-character signing key, password changes affect new sign-ins, logout revokes the current JWT, signing-key rotation plus restart invalidates JWT sessions, and API keys remain independent. Hosted run #100 passed the daemon smoke checks for existing JWT survival through password change, old-password rejection/new-password acceptance, logout revocation and invalidation after restart. Multi-tab/OIDC recovery and API-key boundary behavior still need runtime tests · F28

### F29

**An expired bootstrap file can remain** · P2 · Confirmed gap

InitialWebPassword returns early when a real password is configured. It does not retire its previous temporary file there. The old value is rejected in the restart test, but the file can mislead an operator.

**Work and acceptance** — Identify and retire only application-owned stale bootstrap material. Test temporary-to-permanent transition, existing files and restart. Keep credentials out of logs.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L16`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L16) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh)

- [x] Verified — startup retires the old temporary Web UI password only when its contents match the generated 48-character uppercase-hex format and the path is a regular file. Unknown contents and symlinks are preserved. Hosted run #94 passed the transition, preserved-file and symlink tests · F29

### F30

**Windows and container privacy vary by filesystem** · P2 · Verify behavior

Unix bootstrap creation requests 0600. Windows inherits directory permissions. The container uses umask 0022 and an optional strict directory policy. NAS ACL and bind-mount behavior need separate proof.

**Work and acceptance** — Run a non-owner access matrix against app state, config, temporary credential, backups and logs. Do not alter the ownership of an existing music collection.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L24) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md) · [`packaging/docker/slskdn-container-start`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/docker/slskdn-container-start) · [`Dockerfile#L112`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L112)

- [ ] Open · F30

### F31

**Collection immutability needs end-to-end proof** · P1 · Verify behavior

Share guards parse aliases and exclusions. The loopback test uses a fixture. Neither fact by itself establishes that every install leaves an existing collection unchanged.

**Work and acceptance** — Run browse, upload, scan, download replacement, cleanup and optional remediation with a read-only synthetic library. Compare paths, hashes and permissions before and after on each supported filesystem.

**Evidence** — [`src/slskd/Shares/SharePathGuard.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Shares/SharePathGuard.cs) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs) · [`scripts/test-core-soulseek-journeys.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-core-soulseek-journeys.sh)

- [ ] In progress — the E2E journey exercises browse, search, download and sender upload with the complete synthetic collection tree read-only, checks source bytes and write bits, restores permissions and compares the full tree snapshot. All three browser journeys passed in run #108. Share scan, upload and cleanup assertions are covered; supported-filesystem and remediation-path qualification remain · F31

### F32

**Separate read access from optional write features** · P2 · Improvement

Remote file management defaults off, but the product also contains file deletion, auto-tagging and library remediation. The inventory labels these workflows experimental.

**Work and acceptance** — Expose read-only status and destination overlap in setup. Offer a dry run and recovery path for deliberate changes. Test a read-only library plus writable incoming and staging folders.

**Evidence** — [`src/slskd/Core/Options.cs#L227`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L227) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/docker-download-permissions.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/docker-download-permissions.md)

- [ ] Open · F32


## W04

**Charts and configuration bindings** · [Execution steps](slskdn-remediation-plan.md#w04)

### F03

**TrueNAS generates invalid Service protocols** · P1 · Confirmed gap

The chart inserts HTTP and HTTPS directly into Service.spec.ports[].protocol. Kubernetes requires TCP, UDP or SCTP there. The default HTTP service alone triggers the mismatch.

**Work and acceptance** — Use TCP and keep application protocols separate. Render default and HTTPS-enabled variants and pass Kubernetes server-side dry-run before advertising this chart.

**Evidence** — [`packaging/truenas-scale/charts/slskdn/values.yaml#L19`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml#L19) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12) · [Kubernetes Service](https://kubernetes.io/docs/reference/kubernetes-api/core/service-v1/)

- [ ] In progress — both charts render TCP Service protocols and pass local lint/render checks; Kubernetes server-side validation is pending · F03

### F04

**23 advertised settings need runtime binding checks** · P1 · Verify behavior

Both chart values files list the same 32 SLSKD names. 23 have no matching literal or option attribute in the inspected daemon, Dockerfile or launcher. Mesh, privacy and API switches are among them. Dynamic mappings need a runtime check.

**Work and acceptance** — Bind or remove every unmatched key. Change one value at a time and assert the effective server option and observable behavior. Do not offer a privacy switch without that proof.

**Evidence** — [`packaging/helm/slskdn/values.yaml#L39`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L39) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101)

- [ ] In progress — chart environment names now have source binding checks and defaults align with the daemon; effective option behavior in a running deployment remains unverified · F04

### F05

**Credential handling varies by installer** · P1 · Confirmed gap

The Helm guide puts a Soulseek password in a command argument. Both deployment templates write literal environment values. Neither default values file offers a dedicated Web UI secret reference.

**Work and acceptance** — Offer existingSecret and secretKeyRef for both accounts. Verify rendered examples have no literal secret and a clean install has documented Web UI recovery.

**Evidence** — [`packaging/helm/slskdn/README.md#L20`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/README.md#L20) · [`packaging/helm/slskdn/templates/deployment.yaml#L37`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/deployment.yaml#L37) · [`packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35)

- [ ] In progress — Helm and TrueNAS render Web UI and Soulseek passwords as Secret references; package-wide credential lifecycle checks remain · F05

### F15

**Synology generated config does not match the main examples** · P1 · Verify behavior

The template and installer use soulseek.listen.port and directories.shared. The canonical settings are soulseek.listen_port and shares.directories. Its firewall script expects TCP 2234.

**Work and acceptance** — Generate from the current schema, confirm actual bound addresses and share list, check TCP and UDP separately, and test login after DSM restart. Label unsupported DSM versions.

**Evidence** — [`packaging/synology-spk/scripts/postinst#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L42) · [`packaging/synology-spk/conf/slskd.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/conf/slskd.yml) · [`packaging/synology-spk/scripts/common#L133`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/common#L133) · [`config/slskd.example.yml#L520`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/config/slskd.example.yml#L520)

- [ ] In progress — Synology YAML and TCP/UDP firewall rules use the daemon schema and port 50300; metadata validation passes, while DSM install/upgrade tests remain · F15

### F16

**Peer ports are not exposed by either chart Service** · P2 · Confirmed gap

Both Services publish web ports only. Chart defaults choose 2234 for Soulseek while the main Docker path uses 50300. A custom port can be valid, but incoming peers need a matching route.

**Work and acceptance** — Provide explicit optional TCP and UDP peer services and examples for NAT. Verify configured listener, service, forwarded port and advertised endpoint agree.

**Evidence** — [`packaging/helm/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/service.yaml) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml) · [`packaging/helm/slskdn/values.yaml#L52`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L52)

- [ ] In progress — both chart Services expose Soulseek TCP and DHT UDP at 50300 by default, and render checks pass; NAT/advertised endpoint verification remains · F16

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

- [ ] Open · F68


## W05

**DHT and configuration persistence** · [Execution steps](slskdn-remediation-plan.md#w05)

### F35

**Default administrators cannot save the in-app switch** · P1 · Confirmed gap

Public DHT is intentionally on. Remote configuration defaults off, and the Policies save button is disabled in that state. The shortcut and YAML examples help but do not meet the default in-app opt-out goal.

**Work and acceptance** — Keep public discovery on. Provide a narrowly authorized local admin control independent of full YAML editing, with restart guidance. For managed installs, explain which source controls the value. Verify a fresh install can opt out without exposing general config editing.

**Evidence** — [`src/slskd/Core/Options.cs#L219`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L219) · [`src/web/src/components/System/AdminPolicies/index.jsx#L1718`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L1718) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md)

- [ ] In progress — an admin-only, CSRF-filtered DHT route and in-app switches work independently of remote YAML editing. Runs #95 and #97 passed targeted route persistence and invalid-port no-write tests. Run #108 passed all 656 selected backend tests and 54 selected Web tests. Run #111 passed the new exact pending-DHT-policy state assertion and the Network active-versus-configured display regression within 656 backend and 55 Web tests; fresh-install runtime verification remains · F35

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

- [ ] In progress — general policy saves write changed paths only and focused UI tests pass; comments/defaults and restart round-trips still need runtime verification · F37

### F38

**Concurrent edits and alternate key spellings need round trips** · P2 · Verify behavior

The UI reads several DHT aliases, then writes canonical dht keys. It fetches current YAML before saving while using the displayed form as the comparison baseline.

**Work and acceptance** — Test dht, dhtRendezvous and supported casing styles, two tabs, stale forms and external edits. Surface conflicts and preserve the untouched settings.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.jsx#L191`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L191) · [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs)

- [ ] In progress — the UI fetches current YAML and writes canonical DHT keys; stale-tab conflict and casing/alias round-trip tests remain · F38

### F39

**Exposure notice depends on a running engine** · P2 · Confirmed gap

Network hides its public notice until stats show a running DHT. IsDhtRunning means Ready. The dismissal is stored under one browser-local key. Configuration intent, initial contact and healthy operation are different states.

**Work and acceptance** — Show configured public mode while bootstrapping and when unhealthy. Display saved versus active mode and pending restart. Scope acknowledgment to the node and material settings changes.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L316`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L316) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180)

- [ ] In progress — the public-mode notice is driven by configured policy rather than DHT readiness, and dismissal is scoped to host/path/configuration. The Network pane now surfaces the daemon's pending-restart state from application state; its test passed in run #108. When the dedicated DHT policy save needs a restart, application state now carries the exact saved values and the Network pane compares them with active DHT status. Backend and UI regression coverage passed in run #111; browser restart/lifecycle and external-configuration reload checks remain. The recurring DHT warning was corrected to describe slskdN rendezvous-key discovery and explicitly state that Soulseek file hashes are not published. · F39

### F40

**LAN-only wording overstates isolation** · P2 · Confirmed gap

The UI says LAN-only DHT is isolated and refers to trusted local peers. Documentation permits other transports and connections to known peers. Public DHT off does not imply total network isolation.

**Work and acceptance** — Rename the message to describe public discovery precisely. List enabled transports, known-peer behavior, STUN and local advertising independently. Verify each displayed state matches the daemon.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L371`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L371) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] In progress — public DHT and LAN-only wording was narrowed to discovery scope; each other transport and known-peer display still needs behavior verification · F40

### F41

**No browser proof of the complete switch lifecycle on main** · P1 · Verify behavior

The focused policy tests check the YAML change. The three hosted browser scenarios do not toggle public, LAN-only and off on a fresh instance, restart and check the result.

**Work and acceptance** — Add that workflow with controlled test routers and outbound counters. Assert no public bootstrap, lookup or announce in LAN-only and off modes, and successful ordinary transfers in both.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs)

- [ ] In progress — run [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) on `e5922e3` passed install/package checks, 660 backend tests (0 failed or skipped), 55 Web tests, the security/discovery/reconnect policy step, dependency audits and all three container scans. The DHT browser journey failed on a hidden-checkbox click; one earlier journey passed and two did not run. Run [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) passed the same gates and the visible-label change advanced the DHT journey through policy save, then the helper failed on the expected brief `ECONNREFUSED` while the daemon restarted. The health poll now retries transient socket failures within a 15-second deadline; exact-SHA rerun pending · F41

### F42

**DHT stall fix needs evidence at the reported timescale** · P1 · Verify behavior

Issue 458 describes a 4.6-day stall. Main bounds announcement waits and has a stalled-bootstrap recovery test. The sole issue reply gives no build or duration. The three browser scenarios use a local fixture.

**Work and acceptance** — Run deterministic lost-response and restart tests, then a five-day controlled soak with periodic progress assertions. Record last successful announce, recovery count, sockets and memory. Link results to 209 and 458.

**Evidence** — [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 209](https://github.com/snapetech-org/slskdN/issues/209) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101)

- [ ] In progress — existing recovery code and test coverage remain; the selected hosted backend suite passed in run #111, but durable recovery telemetry and the five-day soak are still outstanding · F42

### F43

**Show network behavior at a glance** · P2 · Improvement

Multiple experimental feature gates default true. Individual services have additional requirements. Users cannot infer effective traffic from feature flags alone.

**Work and acceptance** — Add one screen showing configured, active, last contact and disable path for each network service. Offer a reversible Soulseek-only preset based on the documented reduction profile. Preserve the normal public-DHT default.

**Evidence** — [`src/slskd/Core/Options.cs#L1918`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L1918) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F43

### F33

**VPN and proxy coverage needs route-level evidence** · P2 · Verify behavior

VPN agent installation and activation are different steps. The network inventory includes DHT, STUN, mesh, peer traffic and external services with distinct controls.

**Work and acceptance** — Publish which paths each mode covers. Verify IPv4, IPv6, DNS, startup, disconnect, route change and recovery in an isolated lab. Show degraded status when expected routing is absent.

**Evidence** — [`src/slskdN.VpnAgent/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskdN.VpnAgent/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md) · [`tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs)

- [ ] Open · F33

### F73

**Network defaults conflict with policy prose** · P2 · Confirmed gap

The non-goals document says security-sensitive features must be opt-in and defaults should avoid unexpected publication. Runtime docs and the README explicitly describe public DHT as on.

**Work and acceptance** — Describe the intentional exception and exact data involved. Document how to opt out before first launch versus after startup. Carry the notice into all installation channels.

**Evidence** — [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md)

- [ ] In progress — the security non-goals now names public DHT as a default-on exception and identifies IP/port exposure. README, Docker, package guides and first-party metadata disclose the default and opt-out; the packaging validator checks the identity/disclosure markers, and the changelog announces the Save DHT restart notice. Installer prompts and externally published listing verification remain · F73


## W06

**Connection recovery and transfers** · [Execution steps](slskdn-remediation-plan.md#w06)

### F44

**Issue 201 still reports failures in the reporter's environment** · P1 · Verify behavior

The reporter's final update still described later disconnects and empty System Info. The browser journey now exercises two disconnect/reconnect cycles and checks that System Info updates live before reload. It does not yet match the reported duration, proxy and transfer conditions, or have reporter confirmation.

**Work and acceptance** — Simulate server loss, repeated reconnect, idle tabs, reverse proxy and delayed state while transfers run. Check live status before and after reload and collect a time series. Record build, environment and duration before closing the verification gap.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [`src/web/e2e/core-soulseek-journeys.spec.ts#L400`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts#L400) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] In progress — repeated disconnect/reconnect with live System Info assertions passed the core Soulseek browser journey in run #108 on the exact current source. Duration-matched, reverse-proxy and reporter-environment verification remain · F44

### F45

**UI can report transport connection before login** · P1 · Verify behavior

SystemOverview selects Connected when isConnected is true, before testing isLoggingIn. Setup Health similarly reports connected state. A socket and authenticated Soulseek session can differ.

**Work and acceptance** — Use explicit disconnected, connecting, authenticating, authenticated, stale and retry states. Exercise each with delayed events and prove search readiness matches the displayed status.

**Evidence** — [`src/web/src/components/System/Info/SystemOverview.jsx#L6`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SystemOverview.jsx#L6) · [`src/web/src/lib/setupHealthCheck.js#L105`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js#L105)

- [ ] In progress — overview and setup checks distinguish connecting and authenticated login; stale, retry and delayed-event paths still need end-to-end coverage · F45

### F46

**Blank and stale pages need recovery coverage** · P2 · Verify behavior

Issues 148, 200 and 223 describe browser or System failures. Current overview has fallback text, but a populated component in one successful run does not cover failed initial loads and recovery.

**Work and acceptance** — Test cold cache, stale PWA assets, background tab wake, service restart, lost state events, expired login and a URL prefix. Require useful error text and a recovery path without clearing browser data.

**Evidence** — [Issue 148](https://github.com/snapetech-org/slskdN/issues/148) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 223](https://github.com/snapetech-org/slskdN/issues/223) · [Issue 348](https://github.com/snapetech-org/slskdN/issues/348) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F46

### F47

**Real migration snapshots need a promotion test** · P1 · Verify behavior

Issue 436 concerned an upstream database missing StartOffset after migration. A focused migration test exists. It is outside the main push filter, and a clean database does not prove an in-place upgrade.

**Work and acceptance** — Use sanitized upstream and prior fork snapshots with active history. Verify backup, interrupted restore, second migration, row counts, resume and a working rollback on the packaged build.

**Evidence** — [Issue 436](https://github.com/snapetech-org/slskdN/issues/436) · [`tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md)

- [ ] In progress — migration tests are added to the trusted test selection; restore/test execution and packaged snapshot promotion remain · F47

### F48

**Aliased uploads need the same two-peer test as plain shares** · P1 · Verify behavior

The external patch for 449 and lifecycle tests cover alias resolution. The hosted journey shares a single plain fixture directory. The old bug was specific to aliases and nested exclusions.

**Work and acceptance** — Extend the journey to two aliases, nested exclusions, reindexing and a renamed folder. Verify successful permitted upload, unavailable excluded file and matching bytes on both ends.

**Evidence** — [Issue 449](https://github.com/snapetech-org/slskdN/issues/449) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts)

- [x] Verified — Security audit run [#115](https://github.com/snapetech-org/slskdN/actions/runs/52698005510) on `797078e7da13829730c0b2c3bd7ef32922a0b23e` completed all five jobs. The regression stage passed 660 backend tests (0 failed, 0 skipped), 55 Web tests, and all three browser journeys. The two-peer scenario exercised two aliases, a nested exclusion, a folder rename and share rescan; it confirmed the excluded file stayed out of browse results, downloaded the refreshed permitted file, compared received bytes with the source, and confirmed the sender recorded the exact upload bytes · F48

### F49

**Transfer fairness and recovery need sustained testing** · P2 · Verify behavior

Issue 438 and earlier network reports concern remote queues. A single successful transfer says little about fairness across busy peers.

**Work and acceptance** — Keep one peer remotely queued while another offers data. Assert per-user limits, useful progress, cancellation, retries, slot recovery and no duplicate finished files after restart.

**Evidence** — [Issue 438](https://github.com/snapetech-org/slskdN/issues/438) · [Issue 194](https://github.com/snapetech-org/slskdN/issues/194) · [`tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs)

- [ ] Open · F49

### F50

**Disk and database growth need a long-run budget** · P2 · Verify behavior

Issues 120 and 352 raise database size and transfer retention. Existing indexes and cleanup changes should be measured under realistic churn.

**Work and acceptance** — Replay large queues and search histories. Publish steady-state DB, WAL, cache, memory and I/O growth. Verify cleanup preserves active records and user-selected history.

**Evidence** — [Issue 120](https://github.com/snapetech-org/slskdN/issues/120) · [Issue 352](https://github.com/snapetech-org/slskdN/issues/352) · [`docs/transfer-operations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/transfer-operations.md)

- [ ] Open · F50

### F51

**Concurrent scans and idle resource use need a baseline** · P2 · Verify behavior

Historical cases include scan loops, cache crashes, excessive connections and long-open UI freezes. These are related workload tests, not proof of one current bug.

**Work and acceptance** — Run empty, typical and large synthetic libraries. Measure startup, scan, idle and active transfers with optional features on and off. Set regression limits for peak RAM, CPU, connections and UI response.

**Evidence** — [Issue 193](https://github.com/snapetech-org/slskdN/issues/193) · [Issue 199](https://github.com/snapetech-org/slskdN/issues/199) · [Issue 70](https://github.com/snapetech-org/slskdN/issues/70) · [Issue 35](https://github.com/snapetech-org/slskdN/issues/35) · [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs)

- [ ] Open · F51

### F52

**Rescue and multi-source claims require separate proof** · P2 · Verify behavior

The inventory separates automatic source replacement from experimental swarm downloads. A normal matched transfer does not establish either behavior.

**Work and acceptance** — Test stalled, mismatched and withdrawn sources with controlled fixtures. Preserve partial data, avoid duplicates and demonstrate safe fallback. Report which method actually completed each file.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/multipart-downloads.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/multipart-downloads.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs)

- [ ] Open · F52

### F53

**Resolve the open Wishlist request once** · P2 · Improvement

At audit time the only open issue asked for per-item search cooldown. PR 464 targeted it. Issue 437 concerns separate fallback behavior.

**Work and acceptance** — Review the existing contribution. Test persistence, default compatibility, scheduler restart, manual override and combined fallback searches. Publish a single decision and credit the contributor.

**Evidence** — [Issue 463](https://github.com/snapetech-org/slskdN/issues/463) · [PR 464](https://github.com/snapetech-org/slskdN/pull/464) · [Issue 437](https://github.com/snapetech-org/slskdN/issues/437)

- [ ] Open · F53


## W07

**Package qualification and rollback** · [Execution steps](slskdn-remediation-plan.md#w07)

### F06

**Smoke workflow is disabled** · P1 · Confirmed gap

The GitHub package-smoke job has a literal false condition. Its README points to internal GitLab execution. No current external installation receipts were established here.

**Work and acceptance** — Run isolated smoke jobs on release candidates and again on public packages. Publish evidence by version, channel, architecture and test depth. Mark unverified channels clearly.

**Evidence** — [`.github/workflows/package-smoke-disabled.yml#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/package-smoke-disabled.yml#L24) · [`packaging/smoke/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/README.md)

- [ ] In progress — a manual public package-smoke workflow replaces the disabled workflow; no published package run has completed · F06

### F07

**Metadata checks can end with “passed”** · P1 · Confirmed gap

The package driver labels Synology, Proxmox and Unraid metadata-only, Flatpak builds the manifest, and binary startup can be skipped. It still prints a common success result.

**Work and acceptance** — Separate metadata, build, install, first login, upgrade, transfer and uninstall outcomes. Require the appropriate completed stage before advertising a supported install.

**Evidence** — [`packaging/smoke/package-smoke#L188`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L188) · [`packaging/smoke/package-smoke#L353`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L353)

- [ ] In progress — smoke output distinguishes metadata, build, container startup and readiness depth. The new FreeBSD 15.2 amd64 workflow built and smoke-started the .NET 11 managed app successfully in hosted run [#1](https://github.com/snapetech-org/slskdN/actions/runs/52677333173); its short-retention artifact is not a public release asset. Other public package receipts remain pending · F07

### F08

**Stale channels and inconsistent pins** · P1 · Confirmed gap

StartOS instructions and Co-op Cloud reference .325, Cloudron builds on .359, TrueNAS selects latest over the chart appVersion, and Unraid uses latest. Those are repository pins. External availability is unverified.

**Work and acceptance** — Generate a channel manifest with version, digest, maintainer and last verified date. Test a pinned rollback. Clearly opt users into floating tags.

**Evidence** — [`packaging/startos/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/startos/README.md) · [`packaging/coop-cloud/slskdn/compose.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/coop-cloud/slskdn/compose.yml) · [`packaging/cloudron/Dockerfile`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/cloudron/Dockerfile) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`packaging/unraid/slskdn.xml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/unraid/slskdn.xml)

- [ ] In progress — repository pins now point to the latest observed stable release `.362`; a dated digest and channel qualification report is pending · F08

### F10

**Upgrade rollback covers more than binaries** · P1 · Verify behavior

The Linux installer retains previous binaries, then handles VPN units, directories, config ownership and service registration. The database migration guide has separate recovery steps. A single complete rollback was not demonstrated.

**Work and acceptance** — Fault-test interruption after each stage on disposable hosts. Restore service, previous version, owner and mode, database, shares and credentials together, then verify a transfer.

**Evidence** — [`packaging/linux/install-from-release.sh#L391`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L391) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md) · [`scripts/test-linux-installer-safety.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-linux-installer-safety.sh)

- [ ] Open · F10

### F18

**Health evidence is weak** · P2 · Confirmed gap

Docker permits a 60-minute startup grace period. The package smoke defaults to / while the daemon exposes /health. Web document availability alone says little about login, sharing or stalled workers.

**Work and acceptance** — Measure cold starts on large libraries. Split liveness, readiness and background progress. Detect a dead process promptly without treating loss of an external service as process failure.

**Evidence** — [`Dockerfile#L103`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L103) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401)

- [ ] In progress — anonymous `/health/live` and `/health/ready` routes are used by probes and smoke config; cold-start and large-library measurements remain · F18

### F19

**Flatpak needs native qualification** · P2 · Verify behavior

The launcher and pinned executable were exercised in temporary profiles. A native install, sandbox permissions, translated Downloads folder, user overrides and migration between IDs remain unverified.

**Work and acceptance** — On a real Flatpak host install, restart, migrate, complete a transfer, and verify an expendable library file remains immutable. Check both legacy and fresh overrides.

**Evidence** — [`packaging/flatpak/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/README.md) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml) · [`scripts/test-flatpak-launcher.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-flatpak-launcher.sh)

- [ ] Open · F19

### F20

**Simplify Linux runtime requirements** · P2 · Improvement

The release includes .NET and ASP.NET Core. The script also provisions a system runtime and starts the DLL via dotnet. Flatpak already eliminated a redundant runtime copy.

**Work and acceptance** — Measure a self-contained launch on supported distros and document the chosen servicing model. Remove extra package sources only after confirming upgrades and patch responsibility.

**Evidence** — [`packaging/linux/install-from-release.sh#L195`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L195) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml)

- [ ] Open · F20

### F21

**Asset matrix and package smoke disagree** · P2 · Confirmed gap

Current release assets include six ZIPs but no standalone DEB or RPM. The smoke driver looks for those files on the GitHub release. Its default archive selectors name x64 builds.

**Work and acceptance** — Separate repository installs from GitHub assets. Resolve the requested OS and architecture and fail clearly when a channel has no artifact. Validate ARM64, musl and both macOS variants.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`packaging/smoke/package-smoke#L225`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L225)

- [ ] Open · F21

### F22

**Expose artifact origin and component inventory** · P2 · Improvement

GitHub lists SHA-256 digests and a checksum file. The latest asset list shows no standalone SBOM or detached signatures. Registry-specific attestations were not assessed.

**Work and acceptance** — Link per-artifact provenance, SBOM, platform signing status and verification commands. Check that each digest identifies the tested build before promotion.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545) · [Build provenance](https://docs.github.com/en/actions/concepts/security/artifact-attestations)

- [ ] Open · F22

### F70

**Independent verification is difficult for users** · P2 · Improvement

The repository has multiple workflows, check scripts and status documents. A reader must reconstruct the evidence behind each release and feature manually.

**Work and acceptance** — Ship a small machine-readable verification manifest and human summary linking source SHA, artifacts, supported platforms, skipped tests, rollback and known limitations. Include reproducible local commands.

**Evidence** — [`docs/dev/release-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/release-checklist.md) · [`.github/workflows/build-on-tag.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml)

- [ ] Open · F70

### F76

**Make attribution auditable across releases** · P2 · Improvement

The project retains attribution and contributor rules. Issue 221 raised licensing and notice questions. A maintainer reply or closure alone cannot establish the contents of every distributed artifact.

**Work and acceptance** — Generate an inventory of upstream revisions, vendored patches, licenses and notices. Check extracted ZIPs, images, About and source links against it. Keep a dated record for each release.

**Evidence** — [Issue 221](https://github.com/snapetech-org/slskdN/issues/221) · [`NOTICE`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/NOTICE) · [`CONTRIBUTING.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/CONTRIBUTING.md) · [`docs/slsknet-runtime-sync.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/slsknet-runtime-sync.md)

- [ ] Open · F76


## W08

**Core experience and accessibility** · [Execution steps](slskdn-remediation-plan.md#w08)

### F77

**The language coverage page disagrees with itself** · P2 · Confirmed gap

It leads with 34 languages but later describes twelve catalogs and an older support scope. New translations are explicitly machine-drafted. Catalog key parity is a separate quality measure.

**Work and acceptance** — Generate the current language and key count from the shipping catalogs. Label human review status and publish a screenshot matrix for long strings, plurals and RTL on narrow screens.

**Evidence** — [`docs/localization-roadmap.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/localization-roadmap.md) · [`src/web/src/lib/interfaceLocaleCoverage.test.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/interfaceLocaleCoverage.test.js)

- [ ] In progress — the roadmap now reports 34 languages, 33 non-English catalogs and 5,740 source keys; the locale coverage test passes, including the new first-login help string. Native-speaker review and long-string/plural/RTL screenshot coverage remain · F77

### F78

**Give the core workflow a clear starting point** · P2 · Improvement

Navigation includes Discovery Graph, Playlist Intake, Lidarr, Solid and other optional tools. Their presence is a product choice. The current inventory puts most extensions in the experimental category.

**Work and acceptance** — Offer a reversible core navigation view with Search, Browse, Transfers, Messages and Settings. Keep existing services and public discovery unchanged when only hiding navigation. Measure first successful transfer and task completion.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md)

- [ ] Open · F78

### F79

**Build a first-run checklist before the dashboard** · P2 · Improvement

Setup health already covers useful connection and share checks. It is reached through System Info. Login, password source, DHT posture, writable downloads and optional library access span different surfaces.

**Work and acceptance** — Show the same checks on first use with safe destinations and a clear skip action. Verify a new operator can set credentials, inspect visibility and download without sharing an existing library.

**Evidence** — [`src/web/src/components/System/Info/SetupHealthCheckModal.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SetupHealthCheckModal.jsx) · [`src/web/src/lib/setupHealthCheck.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js) · [`docs/design/setup-experience-contract.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/design/setup-experience-contract.md)

- [ ] Open · F79

### F80

**Use current, purpose-driven screenshots** · P2 · Improvement

The main README is largely text and links. A claim about visual taste cannot be scored from source. No live visual usability study was performed in this pass.

**Work and acceptance** — Publish version-stamped screenshots of ordinary search, peer browse, queues, messages and settings at desktop and mobile widths using synthetic data. Separate optional experiments. Track task success with new users.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`scripts/live-ui-audit.mjs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/live-ui-audit.mjs) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F80

### F81

**Keyboard and assistive technology coverage is uneven** · P2 · Verify behavior

Primary navigation implements Enter and Space handling, and a 320px policy test exists. Those do not establish end-to-end focus order, return focus, announcements or screen reader behavior.

**Work and acceptance** — Test login, disclosure, search, cancellation, dialogs and DHT toggles with keyboard, zoom, high contrast and a screen reader. Include RTL and verify focus after reconnect.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx#L90`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx#L90) · [`src/web/e2e/ui-regressions.spec.ts#L1529`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts#L1529) · [`scripts/test-player-screen-reader.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-player-screen-reader.sh)

- [ ] Open · F81

### F82

**Reduce ambiguous labels and acronyms** · P3 · Improvement

README has to disambiguate two meanings of MCP. DHT, mesh, pods, federation and swarm names describe different services with different effects.

**Work and acceptance** — Use a plain-language explanation on first use, show which data each feature exchanges and give a direct link to its actual control. Check terminology across the UI, docs and packages.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F82


## W09

**Support and maintainability** · [Execution steps](slskdn-remediation-plan.md#w09)

### F54

**Close the loop on repeated issue reports** · P2 · Confirmed gap

The final response on 201 is from the reporter and reports failure. Issue 318 offers a prediction. Issue 458 states resolution without naming a version. Issue 336 later adds stronger verification.

**Work and acceptance** — Use one evidence entry with reported symptoms, affected version, failing scenario, fixed commit, shipped version, test result and limits. Distinguish reporter confirmation from maintainer reproduction.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [Issue 318](https://github.com/snapetech-org/slskdN/issues/318) · [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 336](https://github.com/snapetech-org/slskdN/issues/336) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F54

### F55

**Make support automation accountable** · P2 · Improvement

The existing bug form captures version, environment, symptoms and reproduction. It does not enforce elapsed time, last known good build or a verifiable outcome on closure.

**Work and acceptance** — Offer conditional fields for intermittent problems and a public-safe diagnostic summary. Consolidate automated replies, identify automated checks and require human review after one failed retest.

**Evidence** — [`.github/ISSUE_TEMPLATE/01-bug-report.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/01-bug-report.yml) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 201](https://github.com/snapetech-org/slskdN/issues/201)

- [ ] Open · F55

### F66

**Bug ledger status needs reconciliation** · P2 · Confirmed gap

Of 340 historical records, 329 say Verified, 10 Accepted and one Fixed. Six Accepted entries are rated High. Several represent ongoing guardrails whose scripts already pass.

**Work and acceptance** — Assign an owner and evidence date to the 11 residual rows. Move ongoing controls to a checks registry. Reproduce any open defect before assigning risk. Do not count all 340 as current bugs.

**Evidence** — [`docs/dev/bug-burndown-ledger.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bug-burndown-ledger.md) · [`scripts/check-remediation-baseline.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/check-remediation-baseline.sh)

- [ ] Open · F66

### F67

**Feature inventory is behind the test suite** · P2 · Confirmed gap

48 of 63 rows say unknown in Tests and five more say none/unknown. Some have test files, including auto-replace and share handling. Five rows are marked stable, including analyzer suppressions.

**Work and acceptance** — Replace placeholders with test paths, last run, actual platform and sign-off date. Move engineering controls out of user-feature counts. Require evidence for each stable claim.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs) · [`docs/status.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/status.md)

- [ ] Open · F67

### F69

**Large files concentrate unrelated responsibilities** · P3 · Improvement

24 backend and 22 UI source-tree files exceed 1,000 lines using the measured extensions. HashDbService is 6,243 lines and PlayerBar is 4,603. Size is a review signal only.

**Work and acceptance** — Extract bounded units when touching those paths. Start with policy serialization, transfer state and player lifecycle. Preserve characterization tests and compare startup, memory and bundle size.

**Evidence** — [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs) · [`src/web/src/components/Player/PlayerBar.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/Player/PlayerBar.jsx) · [`src/web/src/components/System/AdminPolicies/index.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx)

- [ ] Open · F69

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

- [ ] Open · F83

### F84

**Measure release confidence over time** · P3 · Improvement

Commit volume, user taste and bot attribution are poor substitutes for actual reliability metrics. The public tracker has 100 closed issues, 12 with zero comments, including items that may be linked to PRs.

**Work and acceptance** — Publish regression escapes, repeat reports, time to verified resolution, successful upgrades, channel lag and unverified closures. Separate feature requests from bugs. Link records to versions and checks.

**Evidence** — [Issues](https://github.com/snapetech-org/slskdN/issues?q=is%3Aissue+is%3Aclosed) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F84


## W10

**Release and channel verification** · [Execution steps](slskdn-remediation-plan.md#w10)

### F57

**Normal release-note validation still needs a version section** · P1 · Confirmed gap

The warning is in Unreleased and a new append-only fragment. The validator requires a dated version heading. The latest heading is still .362. This is expected before preparing a release.

**Work and acceptance** — At release preparation, move the relevant bullets, deduplicate overlapping security notes and validate the actual tag. Inspect GitHub, Discord and the Matrix link. Confirm the published announcement separately.

**Evidence** — [`docs/CHANGELOG.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md) · [`scripts/validate-release-notes.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/validate-release-notes.sh) · [`scripts/release_notes.py`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/release_notes.py) · [`.github/workflows/build-on-tag.yml#L551`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L551)

- [ ] In progress — the password change is announced in Unreleased; versioned release notes and external announcement are release-time work · F57

### F01

**Stable is behind the hardening** · P1 · Confirmed gap

The audited GitHub release was .362. Its source still supplies the shared Web UI fallback and listens for HTTPS on all interfaces when enabled. Main has the replacements. There are 21 intervening commits touching 176 files.

**Work and acceptance** — Qualify a corrected build. Test an upgrade from .362 with blank, legacy and custom credentials, an integration and a loopback bind. Publish a per-channel rollout table before claiming users are protected.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [Released login](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Core/Options.cs#L3616) · [Released HTTPS](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Bootstrap/WebHostConfigurationExtensions.cs#L75) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] Open · F01- [ ] In progress — runs [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) and [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) both passed install/package checks, 660 backend tests (0 failed or skipped), 55 Web tests, dependency audits and all container scans. #118 exposed a hidden-checkbox click failure; #119 fixed that and reached restart, then showed the test runner cannot rely on in-process application restart to restore the listener. Run [#120](https://github.com/snapetech-org/slskdN/actions/runs/52707927233) passed the same non-browser gates; the 15-second health retry correctly recorded that the process did not rebind after the application restart endpoint. The test now verifies the saved YAML policy and restarts the harness process with that persisted policy before checking live DHT mode and transfers. Exact-SHA browser rerun pending · F41
### Not established in this pass

- The backend unit suite cannot run locally because the `dotnet` CLI is not
  installed. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`;
  container recreation and stored-integration behavior still need coverage.
  F35's isolated DHT validation and invalid-port tests passed in runs #95 and
  #97; fresh-install runtime evidence remains. F36's dedicated DHT save action
  and incomplete-draft UI regression passed the hosted Web UI stage in #97. The
  repeated live System Info reconnect journey passed in #97; duration-matched,
  reverse-proxy and reporter-environment verification remain for F44.
  F28's corrected smoke script passed in hosted run #100. It verifies existing
  JWT survival through password change, old/new password behavior, explicit
  logout revocation and invalidation on restart. Multi-tab/OIDC recovery and
  API-key boundary coverage remain. An earlier local restore attempt was
  stopped by approval review after it tried a cloud metadata endpoint.
- The full CI dispatch, dedicated private E2E lane, native Windows smoke,
  release notes and per-channel package smoke have not been run for the current
  candidate. The test reporter has now been exercised by run #102; its first
  result retained 656 passed tests and zero skipped tests.
- The local production Web build did not complete: this checkout's pnpm links
  resolve CSS packages under `/tmp/slskqa`, and the existing Vite Less path
  guard rejects imports outside the repository. Offline relinking could not
  proceed because the local pnpm store lacks the `math-intrinsics@1.1.0`
  tarball. The latest focused test attempt also hit `ENOSPC` while pnpm tried
  to restore dependencies; a normal hosted-runner build/test is required.
- The full remediation baseline did not complete in this pass. Checks before
  `check-slsknet-runtime-sync.sh` passed; that check stopped when its Git fetch
  hit the environment's self-signed certificate chain. Checks after it were
  not run by that command.
- No Kubernetes server-side dry-run, package installation, public package
  smoke run, multi-host exposure check, live two-peer transfer, or five-day DHT
  soak was performed.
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

## Find a task by priority

**P1** — [F01](#f01) · [F02](#f02) · [F03](#f03) · [F04](#f04) · [F05](#f05) · [F06](#f06) · [F07](#f07) · [F08](#f08) · [F09](#f09) · [F10](#f10) · [F11](#f11) · [F12](#f12) · [F13](#f13) · [F14](#f14) · [F15](#f15) · [F23](#f23) · [F24](#f24) · [F25](#f25) · [F26](#f26) · [F27](#f27) · [F28](#f28) · [F31](#f31) · [F35](#f35) · [F36](#f36) · [F37](#f37) · [F41](#f41) · [F42](#f42) · [F44](#f44) · [F45](#f45) · [F47](#f47) · [F48](#f48) · [F56](#f56) · [F57](#f57) · [F58](#f58) · [F71](#f71)

**P2** — [F16](#f16) · [F17](#f17) · [F18](#f18) · [F19](#f19) · [F20](#f20) · [F21](#f21) · [F22](#f22) · [F29](#f29) · [F30](#f30) · [F32](#f32) · [F33](#f33) · [F34](#f34) · [F38](#f38) · [F39](#f39) · [F40](#f40) · [F43](#f43) · [F46](#f46) · [F49](#f49) · [F50](#f50) · [F51](#f51) · [F52](#f52) · [F53](#f53) · [F54](#f54) · [F55](#f55) · [F59](#f59) · [F60](#f60) · [F61](#f61) · [F62](#f62) · [F63](#f63) · [F64](#f64) · [F65](#f65) · [F66](#f66) · [F67](#f67) · [F68](#f68) · [F70](#f70) · [F72](#f72) · [F73](#f73) · [F74](#f74) · [F75](#f75) · [F76](#f76) · [F77](#f77) · [F78](#f78) · [F79](#f79) · [F80](#f80) · [F81](#f81)

**P3** — [F69](#f69) · [F82](#f82) · [F83](#f83) · [F84](#f84)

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

- [ ] Open — the event/coverage matrix is documented, but exact-commit full CI, versioned notes and per-channel package evidence have not run · F56

### F59

**Direct-main work is hard to trace between releases** · P2 · Confirmed gap

The branch API reported main as unprotected. The Nov 30–Dec 29 sample has 109 reachable commits and 11 merges. The recent security commit spans 85 files. Merge count alone cannot identify every direct push.

**Work and acceptance** — Keep direct main. Group changes by concern with an issue or rationale, tests, migration impact and revert steps. Enforce checks at promotion and consider protecting against deletion and force pushes while allowing normal updates.

**Evidence** — [Main](https://api.github.com/repos/snapetech-org/slskdN/branches/main) · [85-file commit](https://github.com/snapetech-org/slskdN/commit/6bda2a346d1ebf19c9b9ee3873f13c83842566cd) · [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/)

- [ ] Open · F59

### F60

**Skipped or canceled checks create evidence gaps** · P2 · Confirmed gap

15 commit subjects in the sample contain skip ci, including release metadata and an album/mixtape merge. The main security workflow cancels superseded runs. This does not establish that any particular release lacked tests.

**Work and acceptance** — Generate a release-range report linking the verified final tree and showing which changes missed independent checks. Limit skip markers to explicitly recognized mechanical updates.

**Evidence** — [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/) · [`.github/workflows/security-audit.yml#L15`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml#L15)

- [ ] Open · F60

### F61

**Fork validation depends on a named maintainer** · P2 · Confirmed gap

The fork validation workflow requires a maintainer-applied action label and a pool label. The reusable workflow is restricted to an isolated public-fork JIT pool; the caller previously advertised `pool:public`, which did not select a public runner. The checkout also used the PR merge ref instead of naming the exact head SHA.

**Work and acceptance** — Document how contributors get validation, use an authorized maintainer role for manual approvals and verify the tested SHA after updates. Preserve isolation and read-only permissions.

**Evidence** — [`.github/workflows/public-fork-pr.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/public-fork-pr.yml) · [`.github/workflows/security-audit.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml)

- [ ] In progress — the caller requires `action:ci` plus the existing `pool:hybrid` label and accurately describes the isolated JIT runner. It pins the updated reusable workflow, which checks out `github.event.pull_request.head.sha`, verifies `HEAD` and records the SHA in the summary. Static policy and workflow syntax checks pass; a labeled fork run must confirm the summary · F61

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

- [ ] In progress — migration, lifecycle and alias regressions are in the trusted selection. Run #102 on `44f68c2057f8fd13e256532fb489810cfbe2309c` passed 656 backend tests with zero skips and retained TRX artifact [18209961824](https://github.com/snapetech-org/slskdN/actions/runs/52675868035/artifacts/18209961824); Web UI and all three reconnect journey cases passed. The [coverage matrix](ci-coverage-matrix.md) and count/skip gate are now verified on that SHA. Full CI and broader regression selection remain · F63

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

- [ ] In progress — the stale warning-clean statement is corrected; a fresh analyzer baseline and changed-code warning gate remain · F65


## W02

**Safer installs and private diagnostics** · [Execution steps](slskdn-remediation-plan.md#w02)

### F02

**Catalog exposes an older admin interface** · P1 · Confirmed gap

The catalog calls .325 current, binds the daemon to all interfaces, publishes 5030 without a host address and supplies no unique Web UI password. The pinned version predates generated credentials. Internet reachability depends on the host.

**Work and acceptance** — Require a unique secret or controlled bootstrap and bind the host port to loopback by default. Test the published interface from a separate test host and verify the peer ports independently.

**Evidence** — [`packaging/catalogs/compose.yaml#L3`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/compose.yaml#L3) · [`packaging/catalogs/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/README.md) · [Issue 325](https://github.com/snapetech-org/slskdN/issues/325) · [Docker ports](https://docs.docker.com/engine/network/port-publishing/)

- [ ] In progress — Compose now requires a unique `SLSKD_PASSWORD`, binds the Web UI to loopback and keeps TCP/UDP peer ports separate; a separate-host exposure test is pending · F02

### F09

**Upstream installation collision remains possible** · P1 · Confirmed gap

The README fetches the latest published Linux installer. The .362 script stops slskd and lacks the new migration guard. Main still intentionally shares the upstream unit and paths. Debian and RPM declare conflicts.

**Work and acceptance** — Offer an isolated trial installation and preview the exact service, account and paths affected. Test upstream present, migrated, clean and canceled installations. Put the warning beside every installer command.

**Evidence** — [`README.md#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L42) · [Released installer](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/packaging/linux/install-from-release.sh#L319) · [`packaging/linux/install-from-release.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh) · [`packaging/debian/control`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/debian/control) · [`packaging/rpm/slskdn.spec`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/rpm/slskdn.spec)

- [ ] In progress — the Linux release installer now has a no-write `--preview` and `--isolated-trial` profile with a separate `slskdn-trial.service`, account, config/data paths, loopback Web UI on 5032 and Soulseek/shared DHT on 50310. Trial mode skips the system-wide VPN helper; README, Proxmox and AUR docs now state the replacement/conflict behavior beside install instructions. `bash scripts/check-linux-installer-safety.sh` passes, including invalid-name/port rejection, isolated config generation, a simulated upstream unit and an isolated replacement fixture that stops only the trial unit. runs #107 and #108 passed package-integrity checks after the AUR checksum correction. Full clean-host install, interrupted-install recovery and a release containing this installer remain · F09

### F11

**Installer trust instructions are incomplete** · P1 · Confirmed gap

README asks users to verify the installer but the command block goes directly from download to sudo. The script checks the archive, which happens after the installer itself starts.

**Work and acceptance** — Show an exact pinned-version installer verification sequence before sudo. Distribute signed provenance or an independently verifiable release manifest. Test a mismatched checksum stops execution.

**Evidence** — [`README.md#L49`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L49) · [`packaging/linux/install-from-release.sh#L147`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L147) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545)

- [ ] In progress — installer instructions verify provenance and checksums, and the next release workflow emits attestations; `.362` is not retroactively attested and mismatch execution is not yet evidenced · F11

### F12

**APT trust differs across install branches** · P1 · Confirmed gap

One Linux path places a Microsoft key in trusted.gpg.d without a per-source signed-by restriction. The Ubuntu backports branch checks the fingerprint and uses a scoped keyring.

**Work and acceptance** — Apply a verified, scoped keyring to both branches. Test upgrades on supported distributions and preserve unrelated administrator-managed repository settings.

**Evidence** — [`packaging/linux/install-from-release.sh#L213`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L213)

- [ ] In progress — both Microsoft key paths are fingerprint-checked and scoped to `signed-by`; installer safety tests cover source behavior, while fresh distro upgrade qualification remains · F12

### F13

**Ubuntu instructions disagree** · P1 · Confirmed gap

Getting Started names ppa:snapetech/slskdn while the smoke configuration names ppa:keefshape/slskdn. A successful smoke against one would not establish the other works.

**Work and acceptance** — Verify the published owner and signing identity. Use one source of truth for the website, documentation, smoke and release jobs. Install from that source in a fresh test image.

**Evidence** — [`docs/getting-started.md#L50`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L50) · [`packaging/smoke/project.env#L18`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env#L18)

- [ ] In progress — docs and smoke metadata use one PPA source; fresh-image install and live signing identity verification remain · F13

### F14

**Manual archive instructions name the wrong launcher** · P1 · Confirmed gap

Getting Started says ./slskdn and slskdn.exe. The project, Linux archive and package smoke use slskd. The release job zips the publish output without a launcher rename.

**Work and acceptance** — Read archive entries from all six downloads, document exact case-sensitive launch commands per platform, and run each with --version in package smoke.

**Evidence** — [`docs/getting-started.md#L119`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L119) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`src/slskd/slskd.csproj`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/slskd.csproj)

- [ ] In progress — the release matrix now verifies each of six archives contains its exact-case `slskd`/`slskd.exe` launcher and that the executable reports the expected version before upload; hosted release-pipeline evidence remains · F14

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

- [ ] In progress — the security guide now describes implemented controls and non-goals; config drift validation passes, while runtime proof for every claimed control remains · F24

### F25

**Package privacy promises exceed the product guarantee** · P1 · Confirmed gap

Homebrew, Synology and TrueNAS copy advertises anonymous transports or enhanced anonymity. The security non-goals explicitly exclude end-to-end anonymity, and public DHT is on by default.

**Work and acceptance** — Describe each transport, exact traffic covered, dependencies and remaining disclosure. Apply the same copy review to package help, installer output and questions as to the main README.

**Evidence** — [`packaging/homebrew/README.md#L57`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/homebrew/README.md#L57) · [`packaging/synology-spk/scripts/postinst#L183`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L183) · [`packaging/truenas-scale/charts/slskdn/README.md#L63`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/README.md#L63) · [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md)

- [ ] In progress — obsolete Tor, I2P, privacy-layer and obfuscated-transport setup pages were withdrawn. The remaining 2025 Phase 12 and April hardening documents are labeled historical; package descriptions now identify the SnapeTech fork, and Synology translations no longer claim a private decentralized network. Installer prompts and external store listings still need review · F25

### F34

**Security intake lacks a single discoverable policy** · P2 · Confirmed gap

The issue template links private reporting. No standard SECURITY.md appears in the checkout. Logging guidance and historical key-rotation notes serve different purposes.

**Work and acceptance** — Add supported versions, private reporting route, response process and remediation publication policy. Verify the private form is enabled. Link prior incident closure evidence without reproducing secrets.

**Evidence** — [`.github/ISSUE_TEMPLATE/config.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/config.yml) · [`docs/SECURITY-GUIDELINES.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY-GUIDELINES.md) · [`docs/SECURITY_KEY_ROTATION.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY_KEY_ROTATION.md)

- [ ] In progress — `SECURITY.md` and a scan policy are present, and the contributor copyright terms were corrected; GitHub private reporting availability and response handling remain unverified · F34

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

- [ ] In progress — publisher/fork identity and support wording were corrected across core docs and several manifests; Cloudron raw links now target the canonical repository; every install channel still needs a final copy sweep · F75


## W03

**Credentials and collection permissions** · [Execution steps](slskdn-remediation-plan.md#w03)

### F26

**Users can reach login with no recovery directions** · P1 · Confirmed gap

The login form provides inputs and API errors without a pointer to the per-start password location. Debian and Linux completion text points to the Web UI without explaining the new credential.

**Work and acceptance** — Show static first-login help without revealing any live secret or local server path. Cover Docker, native service and Flatpak. Test a first-time user can sign in with only the installer output.

**Evidence** — [`src/web/src/components/LoginForm.jsx#L133`](https://github.com/snapetech-org/slskdN/blob/main/src/web/src/components/LoginForm.jsx) · [`packaging/debian/postinst`](https://github.com/snapetech-org/slskdN/blob/main/packaging/debian/postinst) · [`packaging/linux/install-from-release.sh#L410`](https://github.com/snapetech-org/slskdN/blob/main/packaging/linux/install-from-release.sh) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md)

- [ ] In progress — the login screen now links to the public first-run guide without exposing a secret or filesystem path. Docker/native recovery steps are in `docs/getting-started.md`; Flatpak password-file guidance is linked there. Linux, Debian and Proxmox completion output now explains password setup before service start and points to recovery help. The 8-test LoginForm/locale run and ESLint passed; an actual fresh-install sign-in using only installer output remains pending · F26

### F27

**Configuration precedence can surprise upgrades** · P1 · Verify behavior

YAML loads after environment variables. A pre-existing legacy YAML value can mask SLSKD_PASSWORD. The live login test changes the environment with no competing YAML password.

**Work and acceptance** — Add a non-secret source indicator and mixed-source tests for Docker recreation, CLI override, empty values, old YAML and stored integrations. Warn if a supplied password is being overridden.

**Evidence** — [`src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] In progress — startup identifies the effective Web UI password source without logging its value and warns when multiple providers supply one. Security/configuration docs state the real precedence. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`, including empty environment/YAML fallback. Container recreation and stored-integration behavior still need coverage · F27

### F28

**Existing credentials and sessions need lifecycle evidence** · P1 · Verify behavior

The daemon login test proves rejection of the old password and acceptance of the new one. It does not reuse a prior authenticated token after rotation or exercise OIDC and API-key clients.

**Work and acceptance** — Define the intended session policy for password change, restart, revocation and OIDC recovery. Test those boundaries with existing sessions, browser tabs and integrations.

**Evidence** — [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`src/slskd/Core/Security/SecurityService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/SecurityService.cs) · [`docs/oidc-authentication.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/oidc-authentication.md)

- [ ] In progress — docs now match the code: one-hour JWT default, 32–255-character signing key, password changes affect new sign-ins, logout revokes the current JWT, signing-key rotation plus restart invalidates JWT sessions, and API keys remain independent. Hosted run #100 passed the daemon smoke checks for existing JWT survival through password change, old-password rejection/new-password acceptance, logout revocation and invalidation after restart. Multi-tab/OIDC recovery and API-key boundary behavior still need runtime tests · F28

### F29

**An expired bootstrap file can remain** · P2 · Confirmed gap

InitialWebPassword returns early when a real password is configured. It does not retire its previous temporary file there. The old value is rejected in the restart test, but the file can mislead an operator.

**Work and acceptance** — Identify and retire only application-owned stale bootstrap material. Test temporary-to-permanent transition, existing files and restart. Keep credentials out of logs.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L16`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L16) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh)

- [x] Verified — startup retires the old temporary Web UI password only when its contents match the generated 48-character uppercase-hex format and the path is a regular file. Unknown contents and symlinks are preserved. Hosted run #94 passed the transition, preserved-file and symlink tests · F29

### F30

**Windows and container privacy vary by filesystem** · P2 · Verify behavior

Unix bootstrap creation requests 0600. Windows inherits directory permissions. The container uses umask 0022 and an optional strict directory policy. NAS ACL and bind-mount behavior need separate proof.

**Work and acceptance** — Run a non-owner access matrix against app state, config, temporary credential, backups and logs. Do not alter the ownership of an existing music collection.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L24) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md) · [`packaging/docker/slskdn-container-start`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/docker/slskdn-container-start) · [`Dockerfile#L112`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L112)

- [ ] Open · F30

### F31

**Collection immutability needs end-to-end proof** · P1 · Verify behavior

Share guards parse aliases and exclusions. The loopback test uses a fixture. Neither fact by itself establishes that every install leaves an existing collection unchanged.

**Work and acceptance** — Run browse, upload, scan, download replacement, cleanup and optional remediation with a read-only synthetic library. Compare paths, hashes and permissions before and after on each supported filesystem.

**Evidence** — [`src/slskd/Shares/SharePathGuard.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Shares/SharePathGuard.cs) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs) · [`scripts/test-core-soulseek-journeys.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-core-soulseek-journeys.sh)

- [ ] In progress — the E2E journey exercises browse, search, download and sender upload with the complete synthetic collection tree read-only, checks source bytes and write bits, restores permissions and compares the full tree snapshot. All three browser journeys passed in run #108. Share scan, upload and cleanup assertions are covered; supported-filesystem and remediation-path qualification remain · F31

### F32

**Separate read access from optional write features** · P2 · Improvement

Remote file management defaults off, but the product also contains file deletion, auto-tagging and library remediation. The inventory labels these workflows experimental.

**Work and acceptance** — Expose read-only status and destination overlap in setup. Offer a dry run and recovery path for deliberate changes. Test a read-only library plus writable incoming and staging folders.

**Evidence** — [`src/slskd/Core/Options.cs#L227`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L227) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/docker-download-permissions.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/docker-download-permissions.md)

- [ ] Open · F32


## W04

**Charts and configuration bindings** · [Execution steps](slskdn-remediation-plan.md#w04)

### F03

**TrueNAS generates invalid Service protocols** · P1 · Confirmed gap

The chart inserts HTTP and HTTPS directly into Service.spec.ports[].protocol. Kubernetes requires TCP, UDP or SCTP there. The default HTTP service alone triggers the mismatch.

**Work and acceptance** — Use TCP and keep application protocols separate. Render default and HTTPS-enabled variants and pass Kubernetes server-side dry-run before advertising this chart.

**Evidence** — [`packaging/truenas-scale/charts/slskdn/values.yaml#L19`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml#L19) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12) · [Kubernetes Service](https://kubernetes.io/docs/reference/kubernetes-api/core/service-v1/)

- [ ] In progress — both charts render TCP Service protocols and pass local lint/render checks; Kubernetes server-side validation is pending · F03

### F04

**23 advertised settings need runtime binding checks** · P1 · Verify behavior

Both chart values files list the same 32 SLSKD names. 23 have no matching literal or option attribute in the inspected daemon, Dockerfile or launcher. Mesh, privacy and API switches are among them. Dynamic mappings need a runtime check.

**Work and acceptance** — Bind or remove every unmatched key. Change one value at a time and assert the effective server option and observable behavior. Do not offer a privacy switch without that proof.

**Evidence** — [`packaging/helm/slskdn/values.yaml#L39`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L39) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101)

- [ ] In progress — chart environment names now have source binding checks and defaults align with the daemon; effective option behavior in a running deployment remains unverified · F04

### F05

**Credential handling varies by installer** · P1 · Confirmed gap

The Helm guide puts a Soulseek password in a command argument. Both deployment templates write literal environment values. Neither default values file offers a dedicated Web UI secret reference.

**Work and acceptance** — Offer existingSecret and secretKeyRef for both accounts. Verify rendered examples have no literal secret and a clean install has documented Web UI recovery.

**Evidence** — [`packaging/helm/slskdn/README.md#L20`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/README.md#L20) · [`packaging/helm/slskdn/templates/deployment.yaml#L37`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/deployment.yaml#L37) · [`packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35)

- [ ] In progress — Helm and TrueNAS render Web UI and Soulseek passwords as Secret references; package-wide credential lifecycle checks remain · F05

### F15

**Synology generated config does not match the main examples** · P1 · Verify behavior

The template and installer use soulseek.listen.port and directories.shared. The canonical settings are soulseek.listen_port and shares.directories. Its firewall script expects TCP 2234.

**Work and acceptance** — Generate from the current schema, confirm actual bound addresses and share list, check TCP and UDP separately, and test login after DSM restart. Label unsupported DSM versions.

**Evidence** — [`packaging/synology-spk/scripts/postinst#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L42) · [`packaging/synology-spk/conf/slskd.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/conf/slskd.yml) · [`packaging/synology-spk/scripts/common#L133`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/common#L133) · [`config/slskd.example.yml#L520`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/config/slskd.example.yml#L520)

- [ ] In progress — Synology YAML and TCP/UDP firewall rules use the daemon schema and port 50300; metadata validation passes, while DSM install/upgrade tests remain · F15

### F16

**Peer ports are not exposed by either chart Service** · P2 · Confirmed gap

Both Services publish web ports only. Chart defaults choose 2234 for Soulseek while the main Docker path uses 50300. A custom port can be valid, but incoming peers need a matching route.

**Work and acceptance** — Provide explicit optional TCP and UDP peer services and examples for NAT. Verify configured listener, service, forwarded port and advertised endpoint agree.

**Evidence** — [`packaging/helm/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/service.yaml) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml) · [`packaging/helm/slskdn/values.yaml#L52`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L52)

- [ ] In progress — both chart Services expose Soulseek TCP and DHT UDP at 50300 by default, and render checks pass; NAT/advertised endpoint verification remains · F16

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

- [ ] Open · F68


## W05

**DHT and configuration persistence** · [Execution steps](slskdn-remediation-plan.md#w05)

### F35

**Default administrators cannot save the in-app switch** · P1 · Confirmed gap

Public DHT is intentionally on. Remote configuration defaults off, and the Policies save button is disabled in that state. The shortcut and YAML examples help but do not meet the default in-app opt-out goal.

**Work and acceptance** — Keep public discovery on. Provide a narrowly authorized local admin control independent of full YAML editing, with restart guidance. For managed installs, explain which source controls the value. Verify a fresh install can opt out without exposing general config editing.

**Evidence** — [`src/slskd/Core/Options.cs#L219`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L219) · [`src/web/src/components/System/AdminPolicies/index.jsx#L1718`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L1718) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md)

- [ ] In progress — an admin-only, CSRF-filtered DHT route and in-app switches work independently of remote YAML editing. Runs #95 and #97 passed targeted route persistence and invalid-port no-write tests. Run #108 passed all 656 selected backend tests and 54 selected Web tests. Run #111 passed the new exact pending-DHT-policy state assertion and the Network active-versus-configured display regression within 656 backend and 55 Web tests; fresh-install runtime verification remains · F35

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

- [ ] In progress — general policy saves write changed paths only and focused UI tests pass; comments/defaults and restart round-trips still need runtime verification · F37

### F38

**Concurrent edits and alternate key spellings need round trips** · P2 · Verify behavior

The UI reads several DHT aliases, then writes canonical dht keys. It fetches current YAML before saving while using the displayed form as the comparison baseline.

**Work and acceptance** — Test dht, dhtRendezvous and supported casing styles, two tabs, stale forms and external edits. Surface conflicts and preserve the untouched settings.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.jsx#L191`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L191) · [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs)

- [ ] In progress — the UI fetches current YAML and writes canonical DHT keys; stale-tab conflict and casing/alias round-trip tests remain · F38

### F39

**Exposure notice depends on a running engine** · P2 · Confirmed gap

Network hides its public notice until stats show a running DHT. IsDhtRunning means Ready. The dismissal is stored under one browser-local key. Configuration intent, initial contact and healthy operation are different states.

**Work and acceptance** — Show configured public mode while bootstrapping and when unhealthy. Display saved versus active mode and pending restart. Scope acknowledgment to the node and material settings changes.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L316`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L316) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180)

- [ ] In progress — the public-mode notice is driven by configured policy rather than DHT readiness, and dismissal is scoped to host/path/configuration. The Network pane now surfaces the daemon's pending-restart state from application state; its test passed in run #108. When the dedicated DHT policy save needs a restart, application state now carries the exact saved values and the Network pane compares them with active DHT status. Backend and UI regression coverage passed in run #111; browser restart/lifecycle and external-configuration reload checks remain. The recurring DHT warning was corrected to describe slskdN rendezvous-key discovery and explicitly state that Soulseek file hashes are not published. · F39

### F40

**LAN-only wording overstates isolation** · P2 · Confirmed gap

The UI says LAN-only DHT is isolated and refers to trusted local peers. Documentation permits other transports and connections to known peers. Public DHT off does not imply total network isolation.

**Work and acceptance** — Rename the message to describe public discovery precisely. List enabled transports, known-peer behavior, STUN and local advertising independently. Verify each displayed state matches the daemon.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L371`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L371) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] In progress — public DHT and LAN-only wording was narrowed to discovery scope; each other transport and known-peer display still needs behavior verification · F40

### F41

**No browser proof of the complete switch lifecycle on main** · P1 · Verify behavior

The focused policy tests check the YAML change. The three hosted browser scenarios do not toggle public, LAN-only and off on a fresh instance, restart and check the result.

**Work and acceptance** — Add that workflow with controlled test routers and outbound counters. Assert no public bootstrap, lookup or announce in LAN-only and off modes, and successful ordinary transfers in both.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs)

- [ ] In progress — run [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) on `e5922e3` passed install/package checks, 660 backend tests (0 failed or skipped), 55 Web tests, the security/discovery/reconnect policy step, dependency audits and all three container scans. The DHT browser journey failed on a hidden-checkbox click; one earlier journey passed and two did not run. Run [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) passed the same gates and the visible-label change advanced the DHT journey through policy save, then the helper failed on the expected brief `ECONNREFUSED` while the daemon restarted. The health poll now retries transient socket failures within a 15-second deadline; exact-SHA rerun pending · F41

### F42

**DHT stall fix needs evidence at the reported timescale** · P1 · Verify behavior

Issue 458 describes a 4.6-day stall. Main bounds announcement waits and has a stalled-bootstrap recovery test. The sole issue reply gives no build or duration. The three browser scenarios use a local fixture.

**Work and acceptance** — Run deterministic lost-response and restart tests, then a five-day controlled soak with periodic progress assertions. Record last successful announce, recovery count, sockets and memory. Link results to 209 and 458.

**Evidence** — [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 209](https://github.com/snapetech-org/slskdN/issues/209) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101)

- [ ] In progress — existing recovery code and test coverage remain; the selected hosted backend suite passed in run #111, but durable recovery telemetry and the five-day soak are still outstanding · F42

### F43

**Show network behavior at a glance** · P2 · Improvement

Multiple experimental feature gates default true. Individual services have additional requirements. Users cannot infer effective traffic from feature flags alone.

**Work and acceptance** — Add one screen showing configured, active, last contact and disable path for each network service. Offer a reversible Soulseek-only preset based on the documented reduction profile. Preserve the normal public-DHT default.

**Evidence** — [`src/slskd/Core/Options.cs#L1918`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L1918) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F43

### F33

**VPN and proxy coverage needs route-level evidence** · P2 · Verify behavior

VPN agent installation and activation are different steps. The network inventory includes DHT, STUN, mesh, peer traffic and external services with distinct controls.

**Work and acceptance** — Publish which paths each mode covers. Verify IPv4, IPv6, DNS, startup, disconnect, route change and recovery in an isolated lab. Show degraded status when expected routing is absent.

**Evidence** — [`src/slskdN.VpnAgent/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskdN.VpnAgent/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md) · [`tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs)

- [ ] Open · F33

### F73

**Network defaults conflict with policy prose** · P2 · Confirmed gap

The non-goals document says security-sensitive features must be opt-in and defaults should avoid unexpected publication. Runtime docs and the README explicitly describe public DHT as on.

**Work and acceptance** — Describe the intentional exception and exact data involved. Document how to opt out before first launch versus after startup. Carry the notice into all installation channels.

**Evidence** — [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md)

- [ ] In progress — the security non-goals now names public DHT as a default-on exception and identifies IP/port exposure. README, Docker, package guides and first-party metadata disclose the default and opt-out; the packaging validator checks the identity/disclosure markers, and the changelog announces the Save DHT restart notice. Installer prompts and externally published listing verification remain · F73


## W06

**Connection recovery and transfers** · [Execution steps](slskdn-remediation-plan.md#w06)

### F44

**Issue 201 still reports failures in the reporter's environment** · P1 · Verify behavior

The reporter's final update still described later disconnects and empty System Info. The browser journey now exercises two disconnect/reconnect cycles and checks that System Info updates live before reload. It does not yet match the reported duration, proxy and transfer conditions, or have reporter confirmation.

**Work and acceptance** — Simulate server loss, repeated reconnect, idle tabs, reverse proxy and delayed state while transfers run. Check live status before and after reload and collect a time series. Record build, environment and duration before closing the verification gap.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [`src/web/e2e/core-soulseek-journeys.spec.ts#L400`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts#L400) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] In progress — repeated disconnect/reconnect with live System Info assertions passed the core Soulseek browser journey in run #108 on the exact current source. Duration-matched, reverse-proxy and reporter-environment verification remain · F44

### F45

**UI can report transport connection before login** · P1 · Verify behavior

SystemOverview selects Connected when isConnected is true, before testing isLoggingIn. Setup Health similarly reports connected state. A socket and authenticated Soulseek session can differ.

**Work and acceptance** — Use explicit disconnected, connecting, authenticating, authenticated, stale and retry states. Exercise each with delayed events and prove search readiness matches the displayed status.

**Evidence** — [`src/web/src/components/System/Info/SystemOverview.jsx#L6`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SystemOverview.jsx#L6) · [`src/web/src/lib/setupHealthCheck.js#L105`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js#L105)

- [ ] In progress — overview and setup checks distinguish connecting and authenticated login; stale, retry and delayed-event paths still need end-to-end coverage · F45

### F46

**Blank and stale pages need recovery coverage** · P2 · Verify behavior

Issues 148, 200 and 223 describe browser or System failures. Current overview has fallback text, but a populated component in one successful run does not cover failed initial loads and recovery.

**Work and acceptance** — Test cold cache, stale PWA assets, background tab wake, service restart, lost state events, expired login and a URL prefix. Require useful error text and a recovery path without clearing browser data.

**Evidence** — [Issue 148](https://github.com/snapetech-org/slskdN/issues/148) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 223](https://github.com/snapetech-org/slskdN/issues/223) · [Issue 348](https://github.com/snapetech-org/slskdN/issues/348) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F46

### F47

**Real migration snapshots need a promotion test** · P1 · Verify behavior

Issue 436 concerned an upstream database missing StartOffset after migration. A focused migration test exists. It is outside the main push filter, and a clean database does not prove an in-place upgrade.

**Work and acceptance** — Use sanitized upstream and prior fork snapshots with active history. Verify backup, interrupted restore, second migration, row counts, resume and a working rollback on the packaged build.

**Evidence** — [Issue 436](https://github.com/snapetech-org/slskdN/issues/436) · [`tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md)

- [ ] In progress — migration tests are added to the trusted test selection; restore/test execution and packaged snapshot promotion remain · F47

### F48

**Aliased uploads need the same two-peer test as plain shares** · P1 · Verify behavior

The external patch for 449 and lifecycle tests cover alias resolution. The hosted journey shares a single plain fixture directory. The old bug was specific to aliases and nested exclusions.

**Work and acceptance** — Extend the journey to two aliases, nested exclusions, reindexing and a renamed folder. Verify successful permitted upload, unavailable excluded file and matching bytes on both ends.

**Evidence** — [Issue 449](https://github.com/snapetech-org/slskdN/issues/449) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts)

- [x] Verified — Security audit run [#115](https://github.com/snapetech-org/slskdN/actions/runs/52698005510) on `797078e7da13829730c0b2c3bd7ef32922a0b23e` completed all five jobs. The regression stage passed 660 backend tests (0 failed, 0 skipped), 55 Web tests, and all three browser journeys. The two-peer scenario exercised two aliases, a nested exclusion, a folder rename and share rescan; it confirmed the excluded file stayed out of browse results, downloaded the refreshed permitted file, compared received bytes with the source, and confirmed the sender recorded the exact upload bytes · F48

### F49

**Transfer fairness and recovery need sustained testing** · P2 · Verify behavior

Issue 438 and earlier network reports concern remote queues. A single successful transfer says little about fairness across busy peers.

**Work and acceptance** — Keep one peer remotely queued while another offers data. Assert per-user limits, useful progress, cancellation, retries, slot recovery and no duplicate finished files after restart.

**Evidence** — [Issue 438](https://github.com/snapetech-org/slskdN/issues/438) · [Issue 194](https://github.com/snapetech-org/slskdN/issues/194) · [`tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs)

- [ ] Open · F49

### F50

**Disk and database growth need a long-run budget** · P2 · Verify behavior

Issues 120 and 352 raise database size and transfer retention. Existing indexes and cleanup changes should be measured under realistic churn.

**Work and acceptance** — Replay large queues and search histories. Publish steady-state DB, WAL, cache, memory and I/O growth. Verify cleanup preserves active records and user-selected history.

**Evidence** — [Issue 120](https://github.com/snapetech-org/slskdN/issues/120) · [Issue 352](https://github.com/snapetech-org/slskdN/issues/352) · [`docs/transfer-operations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/transfer-operations.md)

- [ ] Open · F50

### F51

**Concurrent scans and idle resource use need a baseline** · P2 · Verify behavior

Historical cases include scan loops, cache crashes, excessive connections and long-open UI freezes. These are related workload tests, not proof of one current bug.

**Work and acceptance** — Run empty, typical and large synthetic libraries. Measure startup, scan, idle and active transfers with optional features on and off. Set regression limits for peak RAM, CPU, connections and UI response.

**Evidence** — [Issue 193](https://github.com/snapetech-org/slskdN/issues/193) · [Issue 199](https://github.com/snapetech-org/slskdN/issues/199) · [Issue 70](https://github.com/snapetech-org/slskdN/issues/70) · [Issue 35](https://github.com/snapetech-org/slskdN/issues/35) · [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs)

- [ ] Open · F51

### F52

**Rescue and multi-source claims require separate proof** · P2 · Verify behavior

The inventory separates automatic source replacement from experimental swarm downloads. A normal matched transfer does not establish either behavior.

**Work and acceptance** — Test stalled, mismatched and withdrawn sources with controlled fixtures. Preserve partial data, avoid duplicates and demonstrate safe fallback. Report which method actually completed each file.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/multipart-downloads.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/multipart-downloads.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs)

- [ ] Open · F52

### F53

**Resolve the open Wishlist request once** · P2 · Improvement

At audit time the only open issue asked for per-item search cooldown. PR 464 targeted it. Issue 437 concerns separate fallback behavior.

**Work and acceptance** — Review the existing contribution. Test persistence, default compatibility, scheduler restart, manual override and combined fallback searches. Publish a single decision and credit the contributor.

**Evidence** — [Issue 463](https://github.com/snapetech-org/slskdN/issues/463) · [PR 464](https://github.com/snapetech-org/slskdN/pull/464) · [Issue 437](https://github.com/snapetech-org/slskdN/issues/437)

- [ ] Open · F53


## W07

**Package qualification and rollback** · [Execution steps](slskdn-remediation-plan.md#w07)

### F06

**Smoke workflow is disabled** · P1 · Confirmed gap

The GitHub package-smoke job has a literal false condition. Its README points to internal GitLab execution. No current external installation receipts were established here.

**Work and acceptance** — Run isolated smoke jobs on release candidates and again on public packages. Publish evidence by version, channel, architecture and test depth. Mark unverified channels clearly.

**Evidence** — [`.github/workflows/package-smoke-disabled.yml#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/package-smoke-disabled.yml#L24) · [`packaging/smoke/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/README.md)

- [ ] In progress — a manual public package-smoke workflow replaces the disabled workflow; no published package run has completed · F06

### F07

**Metadata checks can end with “passed”** · P1 · Confirmed gap

The package driver labels Synology, Proxmox and Unraid metadata-only, Flatpak builds the manifest, and binary startup can be skipped. It still prints a common success result.

**Work and acceptance** — Separate metadata, build, install, first login, upgrade, transfer and uninstall outcomes. Require the appropriate completed stage before advertising a supported install.

**Evidence** — [`packaging/smoke/package-smoke#L188`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L188) · [`packaging/smoke/package-smoke#L353`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L353)

- [ ] In progress — smoke output distinguishes metadata, build, container startup and readiness depth. The new FreeBSD 15.2 amd64 workflow built and smoke-started the .NET 11 managed app successfully in hosted run [#1](https://github.com/snapetech-org/slskdN/actions/runs/52677333173); its short-retention artifact is not a public release asset. Other public package receipts remain pending · F07

### F08

**Stale channels and inconsistent pins** · P1 · Confirmed gap

StartOS instructions and Co-op Cloud reference .325, Cloudron builds on .359, TrueNAS selects latest over the chart appVersion, and Unraid uses latest. Those are repository pins. External availability is unverified.

**Work and acceptance** — Generate a channel manifest with version, digest, maintainer and last verified date. Test a pinned rollback. Clearly opt users into floating tags.

**Evidence** — [`packaging/startos/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/startos/README.md) · [`packaging/coop-cloud/slskdn/compose.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/coop-cloud/slskdn/compose.yml) · [`packaging/cloudron/Dockerfile`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/cloudron/Dockerfile) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`packaging/unraid/slskdn.xml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/unraid/slskdn.xml)

- [ ] In progress — repository pins now point to the latest observed stable release `.362`; a dated digest and channel qualification report is pending · F08

### F10

**Upgrade rollback covers more than binaries** · P1 · Verify behavior

The Linux installer retains previous binaries, then handles VPN units, directories, config ownership and service registration. The database migration guide has separate recovery steps. A single complete rollback was not demonstrated.

**Work and acceptance** — Fault-test interruption after each stage on disposable hosts. Restore service, previous version, owner and mode, database, shares and credentials together, then verify a transfer.

**Evidence** — [`packaging/linux/install-from-release.sh#L391`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L391) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md) · [`scripts/test-linux-installer-safety.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-linux-installer-safety.sh)

- [ ] Open · F10

### F18

**Health evidence is weak** · P2 · Confirmed gap

Docker permits a 60-minute startup grace period. The package smoke defaults to / while the daemon exposes /health. Web document availability alone says little about login, sharing or stalled workers.

**Work and acceptance** — Measure cold starts on large libraries. Split liveness, readiness and background progress. Detect a dead process promptly without treating loss of an external service as process failure.

**Evidence** — [`Dockerfile#L103`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L103) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401)

- [ ] In progress — anonymous `/health/live` and `/health/ready` routes are used by probes and smoke config; cold-start and large-library measurements remain · F18

### F19

**Flatpak needs native qualification** · P2 · Verify behavior

The launcher and pinned executable were exercised in temporary profiles. A native install, sandbox permissions, translated Downloads folder, user overrides and migration between IDs remain unverified.

**Work and acceptance** — On a real Flatpak host install, restart, migrate, complete a transfer, and verify an expendable library file remains immutable. Check both legacy and fresh overrides.

**Evidence** — [`packaging/flatpak/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/README.md) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml) · [`scripts/test-flatpak-launcher.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-flatpak-launcher.sh)

- [ ] Open · F19

### F20

**Simplify Linux runtime requirements** · P2 · Improvement

The release includes .NET and ASP.NET Core. The script also provisions a system runtime and starts the DLL via dotnet. Flatpak already eliminated a redundant runtime copy.

**Work and acceptance** — Measure a self-contained launch on supported distros and document the chosen servicing model. Remove extra package sources only after confirming upgrades and patch responsibility.

**Evidence** — [`packaging/linux/install-from-release.sh#L195`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L195) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml)

- [ ] Open · F20

### F21

**Asset matrix and package smoke disagree** · P2 · Confirmed gap

Current release assets include six ZIPs but no standalone DEB or RPM. The smoke driver looks for those files on the GitHub release. Its default archive selectors name x64 builds.

**Work and acceptance** — Separate repository installs from GitHub assets. Resolve the requested OS and architecture and fail clearly when a channel has no artifact. Validate ARM64, musl and both macOS variants.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`packaging/smoke/package-smoke#L225`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L225)

- [ ] Open · F21

### F22

**Expose artifact origin and component inventory** · P2 · Improvement

GitHub lists SHA-256 digests and a checksum file. The latest asset list shows no standalone SBOM or detached signatures. Registry-specific attestations were not assessed.

**Work and acceptance** — Link per-artifact provenance, SBOM, platform signing status and verification commands. Check that each digest identifies the tested build before promotion.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545) · [Build provenance](https://docs.github.com/en/actions/concepts/security/artifact-attestations)

- [ ] Open · F22

### F70

**Independent verification is difficult for users** · P2 · Improvement

The repository has multiple workflows, check scripts and status documents. A reader must reconstruct the evidence behind each release and feature manually.

**Work and acceptance** — Ship a small machine-readable verification manifest and human summary linking source SHA, artifacts, supported platforms, skipped tests, rollback and known limitations. Include reproducible local commands.

**Evidence** — [`docs/dev/release-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/release-checklist.md) · [`.github/workflows/build-on-tag.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml)

- [ ] Open · F70

### F76

**Make attribution auditable across releases** · P2 · Improvement

The project retains attribution and contributor rules. Issue 221 raised licensing and notice questions. A maintainer reply or closure alone cannot establish the contents of every distributed artifact.

**Work and acceptance** — Generate an inventory of upstream revisions, vendored patches, licenses and notices. Check extracted ZIPs, images, About and source links against it. Keep a dated record for each release.

**Evidence** — [Issue 221](https://github.com/snapetech-org/slskdN/issues/221) · [`NOTICE`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/NOTICE) · [`CONTRIBUTING.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/CONTRIBUTING.md) · [`docs/slsknet-runtime-sync.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/slsknet-runtime-sync.md)

- [ ] Open · F76


## W08

**Core experience and accessibility** · [Execution steps](slskdn-remediation-plan.md#w08)

### F77

**The language coverage page disagrees with itself** · P2 · Confirmed gap

It leads with 34 languages but later describes twelve catalogs and an older support scope. New translations are explicitly machine-drafted. Catalog key parity is a separate quality measure.

**Work and acceptance** — Generate the current language and key count from the shipping catalogs. Label human review status and publish a screenshot matrix for long strings, plurals and RTL on narrow screens.

**Evidence** — [`docs/localization-roadmap.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/localization-roadmap.md) · [`src/web/src/lib/interfaceLocaleCoverage.test.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/interfaceLocaleCoverage.test.js)

- [ ] In progress — the roadmap now reports 34 languages, 33 non-English catalogs and 5,740 source keys; the locale coverage test passes, including the new first-login help string. Native-speaker review and long-string/plural/RTL screenshot coverage remain · F77

### F78

**Give the core workflow a clear starting point** · P2 · Improvement

Navigation includes Discovery Graph, Playlist Intake, Lidarr, Solid and other optional tools. Their presence is a product choice. The current inventory puts most extensions in the experimental category.

**Work and acceptance** — Offer a reversible core navigation view with Search, Browse, Transfers, Messages and Settings. Keep existing services and public discovery unchanged when only hiding navigation. Measure first successful transfer and task completion.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md)

- [ ] Open · F78

### F79

**Build a first-run checklist before the dashboard** · P2 · Improvement

Setup health already covers useful connection and share checks. It is reached through System Info. Login, password source, DHT posture, writable downloads and optional library access span different surfaces.

**Work and acceptance** — Show the same checks on first use with safe destinations and a clear skip action. Verify a new operator can set credentials, inspect visibility and download without sharing an existing library.

**Evidence** — [`src/web/src/components/System/Info/SetupHealthCheckModal.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SetupHealthCheckModal.jsx) · [`src/web/src/lib/setupHealthCheck.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js) · [`docs/design/setup-experience-contract.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/design/setup-experience-contract.md)

- [ ] Open · F79

### F80

**Use current, purpose-driven screenshots** · P2 · Improvement

The main README is largely text and links. A claim about visual taste cannot be scored from source. No live visual usability study was performed in this pass.

**Work and acceptance** — Publish version-stamped screenshots of ordinary search, peer browse, queues, messages and settings at desktop and mobile widths using synthetic data. Separate optional experiments. Track task success with new users.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`scripts/live-ui-audit.mjs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/live-ui-audit.mjs) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F80

### F81

**Keyboard and assistive technology coverage is uneven** · P2 · Verify behavior

Primary navigation implements Enter and Space handling, and a 320px policy test exists. Those do not establish end-to-end focus order, return focus, announcements or screen reader behavior.

**Work and acceptance** — Test login, disclosure, search, cancellation, dialogs and DHT toggles with keyboard, zoom, high contrast and a screen reader. Include RTL and verify focus after reconnect.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx#L90`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx#L90) · [`src/web/e2e/ui-regressions.spec.ts#L1529`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts#L1529) · [`scripts/test-player-screen-reader.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-player-screen-reader.sh)

- [ ] Open · F81

### F82

**Reduce ambiguous labels and acronyms** · P3 · Improvement

README has to disambiguate two meanings of MCP. DHT, mesh, pods, federation and swarm names describe different services with different effects.

**Work and acceptance** — Use a plain-language explanation on first use, show which data each feature exchanges and give a direct link to its actual control. Check terminology across the UI, docs and packages.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F82


## W09

**Support and maintainability** · [Execution steps](slskdn-remediation-plan.md#w09)

### F54

**Close the loop on repeated issue reports** · P2 · Confirmed gap

The final response on 201 is from the reporter and reports failure. Issue 318 offers a prediction. Issue 458 states resolution without naming a version. Issue 336 later adds stronger verification.

**Work and acceptance** — Use one evidence entry with reported symptoms, affected version, failing scenario, fixed commit, shipped version, test result and limits. Distinguish reporter confirmation from maintainer reproduction.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [Issue 318](https://github.com/snapetech-org/slskdN/issues/318) · [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 336](https://github.com/snapetech-org/slskdN/issues/336) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F54

### F55

**Make support automation accountable** · P2 · Improvement

The existing bug form captures version, environment, symptoms and reproduction. It does not enforce elapsed time, last known good build or a verifiable outcome on closure.

**Work and acceptance** — Offer conditional fields for intermittent problems and a public-safe diagnostic summary. Consolidate automated replies, identify automated checks and require human review after one failed retest.

**Evidence** — [`.github/ISSUE_TEMPLATE/01-bug-report.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/01-bug-report.yml) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 201](https://github.com/snapetech-org/slskdN/issues/201)

- [ ] Open · F55

### F66

**Bug ledger status needs reconciliation** · P2 · Confirmed gap

Of 340 historical records, 329 say Verified, 10 Accepted and one Fixed. Six Accepted entries are rated High. Several represent ongoing guardrails whose scripts already pass.

**Work and acceptance** — Assign an owner and evidence date to the 11 residual rows. Move ongoing controls to a checks registry. Reproduce any open defect before assigning risk. Do not count all 340 as current bugs.

**Evidence** — [`docs/dev/bug-burndown-ledger.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bug-burndown-ledger.md) · [`scripts/check-remediation-baseline.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/check-remediation-baseline.sh)

- [ ] Open · F66

### F67

**Feature inventory is behind the test suite** · P2 · Confirmed gap

48 of 63 rows say unknown in Tests and five more say none/unknown. Some have test files, including auto-replace and share handling. Five rows are marked stable, including analyzer suppressions.

**Work and acceptance** — Replace placeholders with test paths, last run, actual platform and sign-off date. Move engineering controls out of user-feature counts. Require evidence for each stable claim.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs) · [`docs/status.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/status.md)

- [ ] Open · F67

### F69

**Large files concentrate unrelated responsibilities** · P3 · Improvement

24 backend and 22 UI source-tree files exceed 1,000 lines using the measured extensions. HashDbService is 6,243 lines and PlayerBar is 4,603. Size is a review signal only.

**Work and acceptance** — Extract bounded units when touching those paths. Start with policy serialization, transfer state and player lifecycle. Preserve characterization tests and compare startup, memory and bundle size.

**Evidence** — [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs) · [`src/web/src/components/Player/PlayerBar.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/Player/PlayerBar.jsx) · [`src/web/src/components/System/AdminPolicies/index.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx)

- [ ] Open · F69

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

- [ ] Open · F83

### F84

**Measure release confidence over time** · P3 · Improvement

Commit volume, user taste and bot attribution are poor substitutes for actual reliability metrics. The public tracker has 100 closed issues, 12 with zero comments, including items that may be linked to PRs.

**Work and acceptance** — Publish regression escapes, repeat reports, time to verified resolution, successful upgrades, channel lag and unverified closures. Separate feature requests from bugs. Link records to versions and checks.

**Evidence** — [Issues](https://github.com/snapetech-org/slskdN/issues?q=is%3Aissue+is%3Aclosed) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F84


## W10

**Release and channel verification** · [Execution steps](slskdn-remediation-plan.md#w10)

### F57

**Normal release-note validation still needs a version section** · P1 · Confirmed gap

The warning is in Unreleased and a new append-only fragment. The validator requires a dated version heading. The latest heading is still .362. This is expected before preparing a release.

**Work and acceptance** — At release preparation, move the relevant bullets, deduplicate overlapping security notes and validate the actual tag. Inspect GitHub, Discord and the Matrix link. Confirm the published announcement separately.

**Evidence** — [`docs/CHANGELOG.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md) · [`scripts/validate-release-notes.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/validate-release-notes.sh) · [`scripts/release_notes.py`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/release_notes.py) · [`.github/workflows/build-on-tag.yml#L551`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L551)

- [ ] In progress — the password change is announced in Unreleased; versioned release notes and external announcement are release-time work · F57

### F01

**Stable is behind the hardening** · P1 · Confirmed gap

The audited GitHub release was .362. Its source still supplies the shared Web UI fallback and listens for HTTPS on all interfaces when enabled. Main has the replacements. There are 21 intervening commits touching 176 files.

**Work and acceptance** — Qualify a corrected build. Test an upgrade from .362 with blank, legacy and custom credentials, an integration and a loopback bind. Publish a per-channel rollout table before claiming users are protected.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [Released login](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Core/Options.cs#L3616) · [Released HTTPS](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Bootstrap/WebHostConfigurationExtensions.cs#L75) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] Open · F01- [ ] In progress — runs [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134), [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978), and [#120](https://github.com/snapetech-org/slskdN/actions/runs/52707927233) passed install/package checks, 660 backend tests (0 failed or skipped), 55 Web tests, dependency audits and all container scans. Run [#121](https://github.com/snapetech-org/slskdN/actions/runs/52709813287) passed those non-browser gates, saved and verified the YAML policy, restarted the test child in its existing data directory, and observed the requested LAN-only state after restart, then hit a stale path after the previous folder rename. Run [#122](https://github.com/snapetech-org/slskdN/actions/runs/52711301089) fixed the path and again verified restart and LAN-only state; the transfer UI then navigated to the client origin without authenticating there. It now logs into the client before each transfer. F41 remains in progress until the full lifecycle and transfers pass · F41
- Security audit run [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) on `e5922e36846d4fe7aa46b93174072ced96e69d46` passed install/package checks, **660 backend tests (0 failed, 0 skipped)**, **55 Web tests**, dependency audits and amd64, arm64 and VPN-relay scans. The browser suite passed its first journey but the new DHT journey timed out clicking a visually hidden Semantic UI checkbox because the visible label intercepted pointer events; the following two journeys did not run. Run [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) passed the same non-browser gates and the visible-label change reached daemon restart, but the existing health helper surfaced the expected transient connection refusal as a test failure; the remaining browser journeys did not run. Both failures are recorded against F41, which remains in progress.
### Not established in this pass

- The backend unit suite cannot run locally because the `dotnet` CLI is not
  installed. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`;
  container recreation and stored-integration behavior still need coverage.
  F35's isolated DHT validation and invalid-port tests passed in runs #95 and
  #97; fresh-install runtime evidence remains. F36's dedicated DHT save action
  and incomplete-draft UI regression passed the hosted Web UI stage in #97. The
  repeated live System Info reconnect journey passed in #97; duration-matched,
  reverse-proxy and reporter-environment verification remain for F44.
  F28's corrected smoke script passed in hosted run #100. It verifies existing
  JWT survival through password change, old/new password behavior, explicit
  logout revocation and invalidation on restart. Multi-tab/OIDC recovery and
  API-key boundary coverage remain. An earlier local restore attempt was
  stopped by approval review after it tried a cloud metadata endpoint.
- The full CI dispatch, dedicated private E2E lane, native Windows smoke,
  release notes and per-channel package smoke have not been run for the current
  candidate. The test reporter has now been exercised by run #102; its first
  result retained 656 passed tests and zero skipped tests.
- The local production Web build did not complete: this checkout's pnpm links
  resolve CSS packages under `/tmp/slskqa`, and the existing Vite Less path
  guard rejects imports outside the repository. Offline relinking could not
  proceed because the local pnpm store lacks the `math-intrinsics@1.1.0`
  tarball. The latest focused test attempt also hit `ENOSPC` while pnpm tried
  to restore dependencies; a normal hosted-runner build/test is required.
- The full remediation baseline did not complete in this pass. Checks before
  `check-slsknet-runtime-sync.sh` passed; that check stopped when its Git fetch
  hit the environment's self-signed certificate chain. Checks after it were
  not run by that command.
- No Kubernetes server-side dry-run, package installation, public package
  smoke run, multi-host exposure check, live two-peer transfer, or five-day DHT
  soak was performed.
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

## Find a task by priority

**P1** — [F01](#f01) · [F02](#f02) · [F03](#f03) · [F04](#f04) · [F05](#f05) · [F06](#f06) · [F07](#f07) · [F08](#f08) · [F09](#f09) · [F10](#f10) · [F11](#f11) · [F12](#f12) · [F13](#f13) · [F14](#f14) · [F15](#f15) · [F23](#f23) · [F24](#f24) · [F25](#f25) · [F26](#f26) · [F27](#f27) · [F28](#f28) · [F31](#f31) · [F35](#f35) · [F36](#f36) · [F37](#f37) · [F41](#f41) · [F42](#f42) · [F44](#f44) · [F45](#f45) · [F47](#f47) · [F48](#f48) · [F56](#f56) · [F57](#f57) · [F58](#f58) · [F71](#f71)

**P2** — [F16](#f16) · [F17](#f17) · [F18](#f18) · [F19](#f19) · [F20](#f20) · [F21](#f21) · [F22](#f22) · [F29](#f29) · [F30](#f30) · [F32](#f32) · [F33](#f33) · [F34](#f34) · [F38](#f38) · [F39](#f39) · [F40](#f40) · [F43](#f43) · [F46](#f46) · [F49](#f49) · [F50](#f50) · [F51](#f51) · [F52](#f52) · [F53](#f53) · [F54](#f54) · [F55](#f55) · [F59](#f59) · [F60](#f60) · [F61](#f61) · [F62](#f62) · [F63](#f63) · [F64](#f64) · [F65](#f65) · [F66](#f66) · [F67](#f67) · [F68](#f68) · [F70](#f70) · [F72](#f72) · [F73](#f73) · [F74](#f74) · [F75](#f75) · [F76](#f76) · [F77](#f77) · [F78](#f78) · [F79](#f79) · [F80](#f80) · [F81](#f81)

**P3** — [F69](#f69) · [F82](#f82) · [F83](#f83) · [F84](#f84)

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

- [ ] Open — the event/coverage matrix is documented, but exact-commit full CI, versioned notes and per-channel package evidence have not run · F56

### F59

**Direct-main work is hard to trace between releases** · P2 · Confirmed gap

The branch API reported main as unprotected. The Nov 30–Dec 29 sample has 109 reachable commits and 11 merges. The recent security commit spans 85 files. Merge count alone cannot identify every direct push.

**Work and acceptance** — Keep direct main. Group changes by concern with an issue or rationale, tests, migration impact and revert steps. Enforce checks at promotion and consider protecting against deletion and force pushes while allowing normal updates.

**Evidence** — [Main](https://api.github.com/repos/snapetech-org/slskdN/branches/main) · [85-file commit](https://github.com/snapetech-org/slskdN/commit/6bda2a346d1ebf19c9b9ee3873f13c83842566cd) · [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/)

- [ ] Open · F59

### F60

**Skipped or canceled checks create evidence gaps** · P2 · Confirmed gap

15 commit subjects in the sample contain skip ci, including release metadata and an album/mixtape merge. The main security workflow cancels superseded runs. This does not establish that any particular release lacked tests.

**Work and acceptance** — Generate a release-range report linking the verified final tree and showing which changes missed independent checks. Limit skip markers to explicitly recognized mechanical updates.

**Evidence** — [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/) · [`.github/workflows/security-audit.yml#L15`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml#L15)

- [ ] Open · F60

### F61

**Fork validation depends on a named maintainer** · P2 · Confirmed gap

The fork validation workflow requires a maintainer-applied action label and a pool label. The reusable workflow is restricted to an isolated public-fork JIT pool; the caller previously advertised `pool:public`, which did not select a public runner. The checkout also used the PR merge ref instead of naming the exact head SHA.

**Work and acceptance** — Document how contributors get validation, use an authorized maintainer role for manual approvals and verify the tested SHA after updates. Preserve isolation and read-only permissions.

**Evidence** — [`.github/workflows/public-fork-pr.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/public-fork-pr.yml) · [`.github/workflows/security-audit.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml)

- [ ] In progress — the caller requires `action:ci` plus the existing `pool:hybrid` label and accurately describes the isolated JIT runner. It pins the updated reusable workflow, which checks out `github.event.pull_request.head.sha`, verifies `HEAD` and records the SHA in the summary. Static policy and workflow syntax checks pass; a labeled fork run must confirm the summary · F61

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

- [ ] In progress — migration, lifecycle and alias regressions are in the trusted selection. Run #102 on `44f68c2057f8fd13e256532fb489810cfbe2309c` passed 656 backend tests with zero skips and retained TRX artifact [18209961824](https://github.com/snapetech-org/slskdN/actions/runs/52675868035/artifacts/18209961824); Web UI and all three reconnect journey cases passed. The [coverage matrix](ci-coverage-matrix.md) and count/skip gate are now verified on that SHA. Full CI and broader regression selection remain · F63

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

- [ ] In progress — the stale warning-clean statement is corrected; a fresh analyzer baseline and changed-code warning gate remain · F65


## W02

**Safer installs and private diagnostics** · [Execution steps](slskdn-remediation-plan.md#w02)

### F02

**Catalog exposes an older admin interface** · P1 · Confirmed gap

The catalog calls .325 current, binds the daemon to all interfaces, publishes 5030 without a host address and supplies no unique Web UI password. The pinned version predates generated credentials. Internet reachability depends on the host.

**Work and acceptance** — Require a unique secret or controlled bootstrap and bind the host port to loopback by default. Test the published interface from a separate test host and verify the peer ports independently.

**Evidence** — [`packaging/catalogs/compose.yaml#L3`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/compose.yaml#L3) · [`packaging/catalogs/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/README.md) · [Issue 325](https://github.com/snapetech-org/slskdN/issues/325) · [Docker ports](https://docs.docker.com/engine/network/port-publishing/)

- [ ] In progress — Compose now requires a unique `SLSKD_PASSWORD`, binds the Web UI to loopback and keeps TCP/UDP peer ports separate; a separate-host exposure test is pending · F02

### F09

**Upstream installation collision remains possible** · P1 · Confirmed gap

The README fetches the latest published Linux installer. The .362 script stops slskd and lacks the new migration guard. Main still intentionally shares the upstream unit and paths. Debian and RPM declare conflicts.

**Work and acceptance** — Offer an isolated trial installation and preview the exact service, account and paths affected. Test upstream present, migrated, clean and canceled installations. Put the warning beside every installer command.

**Evidence** — [`README.md#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L42) · [Released installer](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/packaging/linux/install-from-release.sh#L319) · [`packaging/linux/install-from-release.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh) · [`packaging/debian/control`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/debian/control) · [`packaging/rpm/slskdn.spec`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/rpm/slskdn.spec)

- [ ] In progress — the Linux release installer now has a no-write `--preview` and `--isolated-trial` profile with a separate `slskdn-trial.service`, account, config/data paths, loopback Web UI on 5032 and Soulseek/shared DHT on 50310. Trial mode skips the system-wide VPN helper; README, Proxmox and AUR docs now state the replacement/conflict behavior beside install instructions. `bash scripts/check-linux-installer-safety.sh` passes, including invalid-name/port rejection, isolated config generation, a simulated upstream unit and an isolated replacement fixture that stops only the trial unit. runs #107 and #108 passed package-integrity checks after the AUR checksum correction. Full clean-host install, interrupted-install recovery and a release containing this installer remain · F09

### F11

**Installer trust instructions are incomplete** · P1 · Confirmed gap

README asks users to verify the installer but the command block goes directly from download to sudo. The script checks the archive, which happens after the installer itself starts.

**Work and acceptance** — Show an exact pinned-version installer verification sequence before sudo. Distribute signed provenance or an independently verifiable release manifest. Test a mismatched checksum stops execution.

**Evidence** — [`README.md#L49`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L49) · [`packaging/linux/install-from-release.sh#L147`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L147) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545)

- [ ] In progress — installer instructions verify provenance and checksums, and the next release workflow emits attestations; `.362` is not retroactively attested and mismatch execution is not yet evidenced · F11

### F12

**APT trust differs across install branches** · P1 · Confirmed gap

One Linux path places a Microsoft key in trusted.gpg.d without a per-source signed-by restriction. The Ubuntu backports branch checks the fingerprint and uses a scoped keyring.

**Work and acceptance** — Apply a verified, scoped keyring to both branches. Test upgrades on supported distributions and preserve unrelated administrator-managed repository settings.

**Evidence** — [`packaging/linux/install-from-release.sh#L213`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L213)

- [ ] In progress — both Microsoft key paths are fingerprint-checked and scoped to `signed-by`; installer safety tests cover source behavior, while fresh distro upgrade qualification remains · F12

### F13

**Ubuntu instructions disagree** · P1 · Confirmed gap

Getting Started names ppa:snapetech/slskdn while the smoke configuration names ppa:keefshape/slskdn. A successful smoke against one would not establish the other works.

**Work and acceptance** — Verify the published owner and signing identity. Use one source of truth for the website, documentation, smoke and release jobs. Install from that source in a fresh test image.

**Evidence** — [`docs/getting-started.md#L50`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L50) · [`packaging/smoke/project.env#L18`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env#L18)

- [ ] In progress — docs and smoke metadata use one PPA source; fresh-image install and live signing identity verification remain · F13

### F14

**Manual archive instructions name the wrong launcher** · P1 · Confirmed gap

Getting Started says ./slskdn and slskdn.exe. The project, Linux archive and package smoke use slskd. The release job zips the publish output without a launcher rename.

**Work and acceptance** — Read archive entries from all six downloads, document exact case-sensitive launch commands per platform, and run each with --version in package smoke.

**Evidence** — [`docs/getting-started.md#L119`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L119) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`src/slskd/slskd.csproj`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/slskd.csproj)

- [ ] In progress — the release matrix now verifies each of six archives contains its exact-case `slskd`/`slskd.exe` launcher and that the executable reports the expected version before upload; hosted release-pipeline evidence remains · F14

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

- [ ] In progress — the security guide now describes implemented controls and non-goals; config drift validation passes, while runtime proof for every claimed control remains · F24

### F25

**Package privacy promises exceed the product guarantee** · P1 · Confirmed gap

Homebrew, Synology and TrueNAS copy advertises anonymous transports or enhanced anonymity. The security non-goals explicitly exclude end-to-end anonymity, and public DHT is on by default.

**Work and acceptance** — Describe each transport, exact traffic covered, dependencies and remaining disclosure. Apply the same copy review to package help, installer output and questions as to the main README.

**Evidence** — [`packaging/homebrew/README.md#L57`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/homebrew/README.md#L57) · [`packaging/synology-spk/scripts/postinst#L183`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L183) · [`packaging/truenas-scale/charts/slskdn/README.md#L63`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/README.md#L63) · [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md)

- [ ] In progress — obsolete Tor, I2P, privacy-layer and obfuscated-transport setup pages were withdrawn. The remaining 2025 Phase 12 and April hardening documents are labeled historical; package descriptions now identify the SnapeTech fork, and Synology translations no longer claim a private decentralized network. Installer prompts and external store listings still need review · F25

### F34

**Security intake lacks a single discoverable policy** · P2 · Confirmed gap

The issue template links private reporting. No standard SECURITY.md appears in the checkout. Logging guidance and historical key-rotation notes serve different purposes.

**Work and acceptance** — Add supported versions, private reporting route, response process and remediation publication policy. Verify the private form is enabled. Link prior incident closure evidence without reproducing secrets.

**Evidence** — [`.github/ISSUE_TEMPLATE/config.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/config.yml) · [`docs/SECURITY-GUIDELINES.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY-GUIDELINES.md) · [`docs/SECURITY_KEY_ROTATION.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY_KEY_ROTATION.md)

- [ ] In progress — `SECURITY.md` and a scan policy are present, and the contributor copyright terms were corrected; GitHub private reporting availability and response handling remain unverified · F34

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

- [ ] In progress — publisher/fork identity and support wording were corrected across core docs and several manifests; Cloudron raw links now target the canonical repository; every install channel still needs a final copy sweep · F75


## W03

**Credentials and collection permissions** · [Execution steps](slskdn-remediation-plan.md#w03)

### F26

**Users can reach login with no recovery directions** · P1 · Confirmed gap

The login form provides inputs and API errors without a pointer to the per-start password location. Debian and Linux completion text points to the Web UI without explaining the new credential.

**Work and acceptance** — Show static first-login help without revealing any live secret or local server path. Cover Docker, native service and Flatpak. Test a first-time user can sign in with only the installer output.

**Evidence** — [`src/web/src/components/LoginForm.jsx#L133`](https://github.com/snapetech-org/slskdN/blob/main/src/web/src/components/LoginForm.jsx) · [`packaging/debian/postinst`](https://github.com/snapetech-org/slskdN/blob/main/packaging/debian/postinst) · [`packaging/linux/install-from-release.sh#L410`](https://github.com/snapetech-org/slskdN/blob/main/packaging/linux/install-from-release.sh) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md)

- [ ] In progress — the login screen now links to the public first-run guide without exposing a secret or filesystem path. Docker/native recovery steps are in `docs/getting-started.md`; Flatpak password-file guidance is linked there. Linux, Debian and Proxmox completion output now explains password setup before service start and points to recovery help. The 8-test LoginForm/locale run and ESLint passed; an actual fresh-install sign-in using only installer output remains pending · F26

### F27

**Configuration precedence can surprise upgrades** · P1 · Verify behavior

YAML loads after environment variables. A pre-existing legacy YAML value can mask SLSKD_PASSWORD. The live login test changes the environment with no competing YAML password.

**Work and acceptance** — Add a non-secret source indicator and mixed-source tests for Docker recreation, CLI override, empty values, old YAML and stored integrations. Warn if a supplied password is being overridden.

**Evidence** — [`src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] In progress — startup identifies the effective Web UI password source without logging its value and warns when multiple providers supply one. Security/configuration docs state the real precedence. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`, including empty environment/YAML fallback. Container recreation and stored-integration behavior still need coverage · F27

### F28

**Existing credentials and sessions need lifecycle evidence** · P1 · Verify behavior

The daemon login test proves rejection of the old password and acceptance of the new one. It does not reuse a prior authenticated token after rotation or exercise OIDC and API-key clients.

**Work and acceptance** — Define the intended session policy for password change, restart, revocation and OIDC recovery. Test those boundaries with existing sessions, browser tabs and integrations.

**Evidence** — [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`src/slskd/Core/Security/SecurityService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/SecurityService.cs) · [`docs/oidc-authentication.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/oidc-authentication.md)

- [ ] In progress — docs now match the code: one-hour JWT default, 32–255-character signing key, password changes affect new sign-ins, logout revokes the current JWT, signing-key rotation plus restart invalidates JWT sessions, and API keys remain independent. Hosted run #100 passed the daemon smoke checks for existing JWT survival through password change, old-password rejection/new-password acceptance, logout revocation and invalidation after restart. Multi-tab/OIDC recovery and API-key boundary behavior still need runtime tests · F28

### F29

**An expired bootstrap file can remain** · P2 · Confirmed gap

InitialWebPassword returns early when a real password is configured. It does not retire its previous temporary file there. The old value is rejected in the restart test, but the file can mislead an operator.

**Work and acceptance** — Identify and retire only application-owned stale bootstrap material. Test temporary-to-permanent transition, existing files and restart. Keep credentials out of logs.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L16`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L16) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh)

- [x] Verified — startup retires the old temporary Web UI password only when its contents match the generated 48-character uppercase-hex format and the path is a regular file. Unknown contents and symlinks are preserved. Hosted run #94 passed the transition, preserved-file and symlink tests · F29

### F30

**Windows and container privacy vary by filesystem** · P2 · Verify behavior

Unix bootstrap creation requests 0600. Windows inherits directory permissions. The container uses umask 0022 and an optional strict directory policy. NAS ACL and bind-mount behavior need separate proof.

**Work and acceptance** — Run a non-owner access matrix against app state, config, temporary credential, backups and logs. Do not alter the ownership of an existing music collection.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L24) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md) · [`packaging/docker/slskdn-container-start`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/docker/slskdn-container-start) · [`Dockerfile#L112`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L112)

- [ ] Open · F30

### F31

**Collection immutability needs end-to-end proof** · P1 · Verify behavior

Share guards parse aliases and exclusions. The loopback test uses a fixture. Neither fact by itself establishes that every install leaves an existing collection unchanged.

**Work and acceptance** — Run browse, upload, scan, download replacement, cleanup and optional remediation with a read-only synthetic library. Compare paths, hashes and permissions before and after on each supported filesystem.

**Evidence** — [`src/slskd/Shares/SharePathGuard.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Shares/SharePathGuard.cs) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs) · [`scripts/test-core-soulseek-journeys.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-core-soulseek-journeys.sh)

- [ ] In progress — the E2E journey exercises browse, search, download and sender upload with the complete synthetic collection tree read-only, checks source bytes and write bits, restores permissions and compares the full tree snapshot. All three browser journeys passed in run #108. Share scan, upload and cleanup assertions are covered; supported-filesystem and remediation-path qualification remain · F31

### F32

**Separate read access from optional write features** · P2 · Improvement

Remote file management defaults off, but the product also contains file deletion, auto-tagging and library remediation. The inventory labels these workflows experimental.

**Work and acceptance** — Expose read-only status and destination overlap in setup. Offer a dry run and recovery path for deliberate changes. Test a read-only library plus writable incoming and staging folders.

**Evidence** — [`src/slskd/Core/Options.cs#L227`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L227) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/docker-download-permissions.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/docker-download-permissions.md)

- [ ] Open · F32


## W04

**Charts and configuration bindings** · [Execution steps](slskdn-remediation-plan.md#w04)

### F03

**TrueNAS generates invalid Service protocols** · P1 · Confirmed gap

The chart inserts HTTP and HTTPS directly into Service.spec.ports[].protocol. Kubernetes requires TCP, UDP or SCTP there. The default HTTP service alone triggers the mismatch.

**Work and acceptance** — Use TCP and keep application protocols separate. Render default and HTTPS-enabled variants and pass Kubernetes server-side dry-run before advertising this chart.

**Evidence** — [`packaging/truenas-scale/charts/slskdn/values.yaml#L19`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml#L19) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12) · [Kubernetes Service](https://kubernetes.io/docs/reference/kubernetes-api/core/service-v1/)

- [ ] In progress — both charts render TCP Service protocols and pass local lint/render checks; Kubernetes server-side validation is pending · F03

### F04

**23 advertised settings need runtime binding checks** · P1 · Verify behavior

Both chart values files list the same 32 SLSKD names. 23 have no matching literal or option attribute in the inspected daemon, Dockerfile or launcher. Mesh, privacy and API switches are among them. Dynamic mappings need a runtime check.

**Work and acceptance** — Bind or remove every unmatched key. Change one value at a time and assert the effective server option and observable behavior. Do not offer a privacy switch without that proof.

**Evidence** — [`packaging/helm/slskdn/values.yaml#L39`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L39) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101)

- [ ] In progress — chart environment names now have source binding checks and defaults align with the daemon; effective option behavior in a running deployment remains unverified · F04

### F05

**Credential handling varies by installer** · P1 · Confirmed gap

The Helm guide puts a Soulseek password in a command argument. Both deployment templates write literal environment values. Neither default values file offers a dedicated Web UI secret reference.

**Work and acceptance** — Offer existingSecret and secretKeyRef for both accounts. Verify rendered examples have no literal secret and a clean install has documented Web UI recovery.

**Evidence** — [`packaging/helm/slskdn/README.md#L20`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/README.md#L20) · [`packaging/helm/slskdn/templates/deployment.yaml#L37`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/deployment.yaml#L37) · [`packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35)

- [ ] In progress — Helm and TrueNAS render Web UI and Soulseek passwords as Secret references; package-wide credential lifecycle checks remain · F05

### F15

**Synology generated config does not match the main examples** · P1 · Verify behavior

The template and installer use soulseek.listen.port and directories.shared. The canonical settings are soulseek.listen_port and shares.directories. Its firewall script expects TCP 2234.

**Work and acceptance** — Generate from the current schema, confirm actual bound addresses and share list, check TCP and UDP separately, and test login after DSM restart. Label unsupported DSM versions.

**Evidence** — [`packaging/synology-spk/scripts/postinst#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L42) · [`packaging/synology-spk/conf/slskd.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/conf/slskd.yml) · [`packaging/synology-spk/scripts/common#L133`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/common#L133) · [`config/slskd.example.yml#L520`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/config/slskd.example.yml#L520)

- [ ] In progress — Synology YAML and TCP/UDP firewall rules use the daemon schema and port 50300; metadata validation passes, while DSM install/upgrade tests remain · F15

### F16

**Peer ports are not exposed by either chart Service** · P2 · Confirmed gap

Both Services publish web ports only. Chart defaults choose 2234 for Soulseek while the main Docker path uses 50300. A custom port can be valid, but incoming peers need a matching route.

**Work and acceptance** — Provide explicit optional TCP and UDP peer services and examples for NAT. Verify configured listener, service, forwarded port and advertised endpoint agree.

**Evidence** — [`packaging/helm/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/service.yaml) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml) · [`packaging/helm/slskdn/values.yaml#L52`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L52)

- [ ] In progress — both chart Services expose Soulseek TCP and DHT UDP at 50300 by default, and render checks pass; NAT/advertised endpoint verification remains · F16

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

- [ ] Open · F68


## W05

**DHT and configuration persistence** · [Execution steps](slskdn-remediation-plan.md#w05)

### F35

**Default administrators cannot save the in-app switch** · P1 · Confirmed gap

Public DHT is intentionally on. Remote configuration defaults off, and the Policies save button is disabled in that state. The shortcut and YAML examples help but do not meet the default in-app opt-out goal.

**Work and acceptance** — Keep public discovery on. Provide a narrowly authorized local admin control independent of full YAML editing, with restart guidance. For managed installs, explain which source controls the value. Verify a fresh install can opt out without exposing general config editing.

**Evidence** — [`src/slskd/Core/Options.cs#L219`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L219) · [`src/web/src/components/System/AdminPolicies/index.jsx#L1718`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L1718) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md)

- [ ] In progress — an admin-only, CSRF-filtered DHT route and in-app switches work independently of remote YAML editing. Runs #95 and #97 passed targeted route persistence and invalid-port no-write tests. Run #108 passed all 656 selected backend tests and 54 selected Web tests. Run #111 passed the new exact pending-DHT-policy state assertion and the Network active-versus-configured display regression within 656 backend and 55 Web tests; fresh-install runtime verification remains · F35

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

- [ ] In progress — general policy saves write changed paths only and focused UI tests pass; comments/defaults and restart round-trips still need runtime verification · F37

### F38

**Concurrent edits and alternate key spellings need round trips** · P2 · Verify behavior

The UI reads several DHT aliases, then writes canonical dht keys. It fetches current YAML before saving while using the displayed form as the comparison baseline.

**Work and acceptance** — Test dht, dhtRendezvous and supported casing styles, two tabs, stale forms and external edits. Surface conflicts and preserve the untouched settings.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.jsx#L191`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L191) · [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs)

- [ ] In progress — the UI fetches current YAML and writes canonical DHT keys; stale-tab conflict and casing/alias round-trip tests remain · F38

### F39

**Exposure notice depends on a running engine** · P2 · Confirmed gap

Network hides its public notice until stats show a running DHT. IsDhtRunning means Ready. The dismissal is stored under one browser-local key. Configuration intent, initial contact and healthy operation are different states.

**Work and acceptance** — Show configured public mode while bootstrapping and when unhealthy. Display saved versus active mode and pending restart. Scope acknowledgment to the node and material settings changes.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L316`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L316) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180)

- [ ] In progress — the public-mode notice is driven by configured policy rather than DHT readiness, and dismissal is scoped to host/path/configuration. The Network pane now surfaces the daemon's pending-restart state from application state; its test passed in run #108. When the dedicated DHT policy save needs a restart, application state now carries the exact saved values and the Network pane compares them with active DHT status. Backend and UI regression coverage passed in run #111; browser restart/lifecycle and external-configuration reload checks remain. The recurring DHT warning was corrected to describe slskdN rendezvous-key discovery and explicitly state that Soulseek file hashes are not published. · F39

### F40

**LAN-only wording overstates isolation** · P2 · Confirmed gap

The UI says LAN-only DHT is isolated and refers to trusted local peers. Documentation permits other transports and connections to known peers. Public DHT off does not imply total network isolation.

**Work and acceptance** — Rename the message to describe public discovery precisely. List enabled transports, known-peer behavior, STUN and local advertising independently. Verify each displayed state matches the daemon.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L371`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L371) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] In progress — public DHT and LAN-only wording was narrowed to discovery scope; each other transport and known-peer display still needs behavior verification · F40

### F41

**No browser proof of the complete switch lifecycle on main** · P1 · Verify behavior

The focused policy tests check the YAML change. The three hosted browser scenarios do not toggle public, LAN-only and off on a fresh instance, restart and check the result.

**Work and acceptance** — Add that workflow with controlled test routers and outbound counters. Assert no public bootstrap, lookup or announce in LAN-only and off modes, and successful ordinary transfers in both.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs)

- [ ] In progress — run [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) on `e5922e3` passed install/package checks, 660 backend tests (0 failed or skipped), 55 Web tests, the security/discovery/reconnect policy step, dependency audits and all three container scans. The DHT browser journey failed on a hidden-checkbox click; one earlier journey passed and two did not run. Run [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) passed the same gates and the visible-label change advanced the DHT journey through policy save, then the helper failed on the expected brief `ECONNREFUSED` while the daemon restarted. The health poll now retries transient socket failures within a 15-second deadline; exact-SHA rerun pending · F41

### F42

**DHT stall fix needs evidence at the reported timescale** · P1 · Verify behavior

Issue 458 describes a 4.6-day stall. Main bounds announcement waits and has a stalled-bootstrap recovery test. The sole issue reply gives no build or duration. The three browser scenarios use a local fixture.

**Work and acceptance** — Run deterministic lost-response and restart tests, then a five-day controlled soak with periodic progress assertions. Record last successful announce, recovery count, sockets and memory. Link results to 209 and 458.

**Evidence** — [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 209](https://github.com/snapetech-org/slskdN/issues/209) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101)

- [ ] In progress — existing recovery code and test coverage remain; the selected hosted backend suite passed in run #111, but durable recovery telemetry and the five-day soak are still outstanding · F42

### F43

**Show network behavior at a glance** · P2 · Improvement

Multiple experimental feature gates default true. Individual services have additional requirements. Users cannot infer effective traffic from feature flags alone.

**Work and acceptance** — Add one screen showing configured, active, last contact and disable path for each network service. Offer a reversible Soulseek-only preset based on the documented reduction profile. Preserve the normal public-DHT default.

**Evidence** — [`src/slskd/Core/Options.cs#L1918`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L1918) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F43

### F33

**VPN and proxy coverage needs route-level evidence** · P2 · Verify behavior

VPN agent installation and activation are different steps. The network inventory includes DHT, STUN, mesh, peer traffic and external services with distinct controls.

**Work and acceptance** — Publish which paths each mode covers. Verify IPv4, IPv6, DNS, startup, disconnect, route change and recovery in an isolated lab. Show degraded status when expected routing is absent.

**Evidence** — [`src/slskdN.VpnAgent/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskdN.VpnAgent/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md) · [`tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs)

- [ ] Open · F33

### F73

**Network defaults conflict with policy prose** · P2 · Confirmed gap

The non-goals document says security-sensitive features must be opt-in and defaults should avoid unexpected publication. Runtime docs and the README explicitly describe public DHT as on.

**Work and acceptance** — Describe the intentional exception and exact data involved. Document how to opt out before first launch versus after startup. Carry the notice into all installation channels.

**Evidence** — [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md)

- [ ] In progress — the security non-goals now names public DHT as a default-on exception and identifies IP/port exposure. README, Docker, package guides and first-party metadata disclose the default and opt-out; the packaging validator checks the identity/disclosure markers, and the changelog announces the Save DHT restart notice. Installer prompts and externally published listing verification remain · F73


## W06

**Connection recovery and transfers** · [Execution steps](slskdn-remediation-plan.md#w06)

### F44

**Issue 201 still reports failures in the reporter's environment** · P1 · Verify behavior

The reporter's final update still described later disconnects and empty System Info. The browser journey now exercises two disconnect/reconnect cycles and checks that System Info updates live before reload. It does not yet match the reported duration, proxy and transfer conditions, or have reporter confirmation.

**Work and acceptance** — Simulate server loss, repeated reconnect, idle tabs, reverse proxy and delayed state while transfers run. Check live status before and after reload and collect a time series. Record build, environment and duration before closing the verification gap.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [`src/web/e2e/core-soulseek-journeys.spec.ts#L400`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts#L400) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] In progress — repeated disconnect/reconnect with live System Info assertions passed the core Soulseek browser journey in run #108 on the exact current source. Duration-matched, reverse-proxy and reporter-environment verification remain · F44

### F45

**UI can report transport connection before login** · P1 · Verify behavior

SystemOverview selects Connected when isConnected is true, before testing isLoggingIn. Setup Health similarly reports connected state. A socket and authenticated Soulseek session can differ.

**Work and acceptance** — Use explicit disconnected, connecting, authenticating, authenticated, stale and retry states. Exercise each with delayed events and prove search readiness matches the displayed status.

**Evidence** — [`src/web/src/components/System/Info/SystemOverview.jsx#L6`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SystemOverview.jsx#L6) · [`src/web/src/lib/setupHealthCheck.js#L105`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js#L105)

- [ ] In progress — overview and setup checks distinguish connecting and authenticated login; stale, retry and delayed-event paths still need end-to-end coverage · F45

### F46

**Blank and stale pages need recovery coverage** · P2 · Verify behavior

Issues 148, 200 and 223 describe browser or System failures. Current overview has fallback text, but a populated component in one successful run does not cover failed initial loads and recovery.

**Work and acceptance** — Test cold cache, stale PWA assets, background tab wake, service restart, lost state events, expired login and a URL prefix. Require useful error text and a recovery path without clearing browser data.

**Evidence** — [Issue 148](https://github.com/snapetech-org/slskdN/issues/148) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 223](https://github.com/snapetech-org/slskdN/issues/223) · [Issue 348](https://github.com/snapetech-org/slskdN/issues/348) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F46

### F47

**Real migration snapshots need a promotion test** · P1 · Verify behavior

Issue 436 concerned an upstream database missing StartOffset after migration. A focused migration test exists. It is outside the main push filter, and a clean database does not prove an in-place upgrade.

**Work and acceptance** — Use sanitized upstream and prior fork snapshots with active history. Verify backup, interrupted restore, second migration, row counts, resume and a working rollback on the packaged build.

**Evidence** — [Issue 436](https://github.com/snapetech-org/slskdN/issues/436) · [`tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md)

- [ ] In progress — migration tests are added to the trusted test selection; restore/test execution and packaged snapshot promotion remain · F47

### F48

**Aliased uploads need the same two-peer test as plain shares** · P1 · Verify behavior

The external patch for 449 and lifecycle tests cover alias resolution. The hosted journey shares a single plain fixture directory. The old bug was specific to aliases and nested exclusions.

**Work and acceptance** — Extend the journey to two aliases, nested exclusions, reindexing and a renamed folder. Verify successful permitted upload, unavailable excluded file and matching bytes on both ends.

**Evidence** — [Issue 449](https://github.com/snapetech-org/slskdN/issues/449) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts)

- [x] Verified — Security audit run [#115](https://github.com/snapetech-org/slskdN/actions/runs/52698005510) on `797078e7da13829730c0b2c3bd7ef32922a0b23e` completed all five jobs. The regression stage passed 660 backend tests (0 failed, 0 skipped), 55 Web tests, and all three browser journeys. The two-peer scenario exercised two aliases, a nested exclusion, a folder rename and share rescan; it confirmed the excluded file stayed out of browse results, downloaded the refreshed permitted file, compared received bytes with the source, and confirmed the sender recorded the exact upload bytes · F48

### F49

**Transfer fairness and recovery need sustained testing** · P2 · Verify behavior

Issue 438 and earlier network reports concern remote queues. A single successful transfer says little about fairness across busy peers.

**Work and acceptance** — Keep one peer remotely queued while another offers data. Assert per-user limits, useful progress, cancellation, retries, slot recovery and no duplicate finished files after restart.

**Evidence** — [Issue 438](https://github.com/snapetech-org/slskdN/issues/438) · [Issue 194](https://github.com/snapetech-org/slskdN/issues/194) · [`tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs)

- [ ] Open · F49

### F50

**Disk and database growth need a long-run budget** · P2 · Verify behavior

Issues 120 and 352 raise database size and transfer retention. Existing indexes and cleanup changes should be measured under realistic churn.

**Work and acceptance** — Replay large queues and search histories. Publish steady-state DB, WAL, cache, memory and I/O growth. Verify cleanup preserves active records and user-selected history.

**Evidence** — [Issue 120](https://github.com/snapetech-org/slskdN/issues/120) · [Issue 352](https://github.com/snapetech-org/slskdN/issues/352) · [`docs/transfer-operations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/transfer-operations.md)

- [ ] Open · F50

### F51

**Concurrent scans and idle resource use need a baseline** · P2 · Verify behavior

Historical cases include scan loops, cache crashes, excessive connections and long-open UI freezes. These are related workload tests, not proof of one current bug.

**Work and acceptance** — Run empty, typical and large synthetic libraries. Measure startup, scan, idle and active transfers with optional features on and off. Set regression limits for peak RAM, CPU, connections and UI response.

**Evidence** — [Issue 193](https://github.com/snapetech-org/slskdN/issues/193) · [Issue 199](https://github.com/snapetech-org/slskdN/issues/199) · [Issue 70](https://github.com/snapetech-org/slskdN/issues/70) · [Issue 35](https://github.com/snapetech-org/slskdN/issues/35) · [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs)

- [ ] Open · F51

### F52

**Rescue and multi-source claims require separate proof** · P2 · Verify behavior

The inventory separates automatic source replacement from experimental swarm downloads. A normal matched transfer does not establish either behavior.

**Work and acceptance** — Test stalled, mismatched and withdrawn sources with controlled fixtures. Preserve partial data, avoid duplicates and demonstrate safe fallback. Report which method actually completed each file.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/multipart-downloads.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/multipart-downloads.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs)

- [ ] Open · F52

### F53

**Resolve the open Wishlist request once** · P2 · Improvement

At audit time the only open issue asked for per-item search cooldown. PR 464 targeted it. Issue 437 concerns separate fallback behavior.

**Work and acceptance** — Review the existing contribution. Test persistence, default compatibility, scheduler restart, manual override and combined fallback searches. Publish a single decision and credit the contributor.

**Evidence** — [Issue 463](https://github.com/snapetech-org/slskdN/issues/463) · [PR 464](https://github.com/snapetech-org/slskdN/pull/464) · [Issue 437](https://github.com/snapetech-org/slskdN/issues/437)

- [ ] Open · F53


## W07

**Package qualification and rollback** · [Execution steps](slskdn-remediation-plan.md#w07)

### F06

**Smoke workflow is disabled** · P1 · Confirmed gap

The GitHub package-smoke job has a literal false condition. Its README points to internal GitLab execution. No current external installation receipts were established here.

**Work and acceptance** — Run isolated smoke jobs on release candidates and again on public packages. Publish evidence by version, channel, architecture and test depth. Mark unverified channels clearly.

**Evidence** — [`.github/workflows/package-smoke-disabled.yml#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/package-smoke-disabled.yml#L24) · [`packaging/smoke/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/README.md)

- [ ] In progress — a manual public package-smoke workflow replaces the disabled workflow; no published package run has completed · F06

### F07

**Metadata checks can end with “passed”** · P1 · Confirmed gap

The package driver labels Synology, Proxmox and Unraid metadata-only, Flatpak builds the manifest, and binary startup can be skipped. It still prints a common success result.

**Work and acceptance** — Separate metadata, build, install, first login, upgrade, transfer and uninstall outcomes. Require the appropriate completed stage before advertising a supported install.

**Evidence** — [`packaging/smoke/package-smoke#L188`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L188) · [`packaging/smoke/package-smoke#L353`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L353)

- [ ] In progress — smoke output distinguishes metadata, build, container startup and readiness depth. The new FreeBSD 15.2 amd64 workflow built and smoke-started the .NET 11 managed app successfully in hosted run [#1](https://github.com/snapetech-org/slskdN/actions/runs/52677333173); its short-retention artifact is not a public release asset. Other public package receipts remain pending · F07

### F08

**Stale channels and inconsistent pins** · P1 · Confirmed gap

StartOS instructions and Co-op Cloud reference .325, Cloudron builds on .359, TrueNAS selects latest over the chart appVersion, and Unraid uses latest. Those are repository pins. External availability is unverified.

**Work and acceptance** — Generate a channel manifest with version, digest, maintainer and last verified date. Test a pinned rollback. Clearly opt users into floating tags.

**Evidence** — [`packaging/startos/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/startos/README.md) · [`packaging/coop-cloud/slskdn/compose.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/coop-cloud/slskdn/compose.yml) · [`packaging/cloudron/Dockerfile`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/cloudron/Dockerfile) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`packaging/unraid/slskdn.xml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/unraid/slskdn.xml)

- [ ] In progress — repository pins now point to the latest observed stable release `.362`; a dated digest and channel qualification report is pending · F08

### F10

**Upgrade rollback covers more than binaries** · P1 · Verify behavior

The Linux installer retains previous binaries, then handles VPN units, directories, config ownership and service registration. The database migration guide has separate recovery steps. A single complete rollback was not demonstrated.

**Work and acceptance** — Fault-test interruption after each stage on disposable hosts. Restore service, previous version, owner and mode, database, shares and credentials together, then verify a transfer.

**Evidence** — [`packaging/linux/install-from-release.sh#L391`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L391) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md) · [`scripts/test-linux-installer-safety.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-linux-installer-safety.sh)

- [ ] Open · F10

### F18

**Health evidence is weak** · P2 · Confirmed gap

Docker permits a 60-minute startup grace period. The package smoke defaults to / while the daemon exposes /health. Web document availability alone says little about login, sharing or stalled workers.

**Work and acceptance** — Measure cold starts on large libraries. Split liveness, readiness and background progress. Detect a dead process promptly without treating loss of an external service as process failure.

**Evidence** — [`Dockerfile#L103`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L103) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401)

- [ ] In progress — anonymous `/health/live` and `/health/ready` routes are used by probes and smoke config; cold-start and large-library measurements remain · F18

### F19

**Flatpak needs native qualification** · P2 · Verify behavior

The launcher and pinned executable were exercised in temporary profiles. A native install, sandbox permissions, translated Downloads folder, user overrides and migration between IDs remain unverified.

**Work and acceptance** — On a real Flatpak host install, restart, migrate, complete a transfer, and verify an expendable library file remains immutable. Check both legacy and fresh overrides.

**Evidence** — [`packaging/flatpak/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/README.md) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml) · [`scripts/test-flatpak-launcher.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-flatpak-launcher.sh)

- [ ] Open · F19

### F20

**Simplify Linux runtime requirements** · P2 · Improvement

The release includes .NET and ASP.NET Core. The script also provisions a system runtime and starts the DLL via dotnet. Flatpak already eliminated a redundant runtime copy.

**Work and acceptance** — Measure a self-contained launch on supported distros and document the chosen servicing model. Remove extra package sources only after confirming upgrades and patch responsibility.

**Evidence** — [`packaging/linux/install-from-release.sh#L195`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L195) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml)

- [ ] Open · F20

### F21

**Asset matrix and package smoke disagree** · P2 · Confirmed gap

Current release assets include six ZIPs but no standalone DEB or RPM. The smoke driver looks for those files on the GitHub release. Its default archive selectors name x64 builds.

**Work and acceptance** — Separate repository installs from GitHub assets. Resolve the requested OS and architecture and fail clearly when a channel has no artifact. Validate ARM64, musl and both macOS variants.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`packaging/smoke/package-smoke#L225`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L225)

- [ ] Open · F21

### F22

**Expose artifact origin and component inventory** · P2 · Improvement

GitHub lists SHA-256 digests and a checksum file. The latest asset list shows no standalone SBOM or detached signatures. Registry-specific attestations were not assessed.

**Work and acceptance** — Link per-artifact provenance, SBOM, platform signing status and verification commands. Check that each digest identifies the tested build before promotion.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545) · [Build provenance](https://docs.github.com/en/actions/concepts/security/artifact-attestations)

- [ ] Open · F22

### F70

**Independent verification is difficult for users** · P2 · Improvement

The repository has multiple workflows, check scripts and status documents. A reader must reconstruct the evidence behind each release and feature manually.

**Work and acceptance** — Ship a small machine-readable verification manifest and human summary linking source SHA, artifacts, supported platforms, skipped tests, rollback and known limitations. Include reproducible local commands.

**Evidence** — [`docs/dev/release-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/release-checklist.md) · [`.github/workflows/build-on-tag.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml)

- [ ] Open · F70

### F76

**Make attribution auditable across releases** · P2 · Improvement

The project retains attribution and contributor rules. Issue 221 raised licensing and notice questions. A maintainer reply or closure alone cannot establish the contents of every distributed artifact.

**Work and acceptance** — Generate an inventory of upstream revisions, vendored patches, licenses and notices. Check extracted ZIPs, images, About and source links against it. Keep a dated record for each release.

**Evidence** — [Issue 221](https://github.com/snapetech-org/slskdN/issues/221) · [`NOTICE`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/NOTICE) · [`CONTRIBUTING.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/CONTRIBUTING.md) · [`docs/slsknet-runtime-sync.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/slsknet-runtime-sync.md)

- [ ] Open · F76


## W08

**Core experience and accessibility** · [Execution steps](slskdn-remediation-plan.md#w08)

### F77

**The language coverage page disagrees with itself** · P2 · Confirmed gap

It leads with 34 languages but later describes twelve catalogs and an older support scope. New translations are explicitly machine-drafted. Catalog key parity is a separate quality measure.

**Work and acceptance** — Generate the current language and key count from the shipping catalogs. Label human review status and publish a screenshot matrix for long strings, plurals and RTL on narrow screens.

**Evidence** — [`docs/localization-roadmap.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/localization-roadmap.md) · [`src/web/src/lib/interfaceLocaleCoverage.test.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/interfaceLocaleCoverage.test.js)

- [ ] In progress — the roadmap now reports 34 languages, 33 non-English catalogs and 5,740 source keys; the locale coverage test passes, including the new first-login help string. Native-speaker review and long-string/plural/RTL screenshot coverage remain · F77

### F78

**Give the core workflow a clear starting point** · P2 · Improvement

Navigation includes Discovery Graph, Playlist Intake, Lidarr, Solid and other optional tools. Their presence is a product choice. The current inventory puts most extensions in the experimental category.

**Work and acceptance** — Offer a reversible core navigation view with Search, Browse, Transfers, Messages and Settings. Keep existing services and public discovery unchanged when only hiding navigation. Measure first successful transfer and task completion.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md)

- [ ] Open · F78

### F79

**Build a first-run checklist before the dashboard** · P2 · Improvement

Setup health already covers useful connection and share checks. It is reached through System Info. Login, password source, DHT posture, writable downloads and optional library access span different surfaces.

**Work and acceptance** — Show the same checks on first use with safe destinations and a clear skip action. Verify a new operator can set credentials, inspect visibility and download without sharing an existing library.

**Evidence** — [`src/web/src/components/System/Info/SetupHealthCheckModal.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SetupHealthCheckModal.jsx) · [`src/web/src/lib/setupHealthCheck.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js) · [`docs/design/setup-experience-contract.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/design/setup-experience-contract.md)

- [ ] Open · F79

### F80

**Use current, purpose-driven screenshots** · P2 · Improvement

The main README is largely text and links. A claim about visual taste cannot be scored from source. No live visual usability study was performed in this pass.

**Work and acceptance** — Publish version-stamped screenshots of ordinary search, peer browse, queues, messages and settings at desktop and mobile widths using synthetic data. Separate optional experiments. Track task success with new users.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`scripts/live-ui-audit.mjs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/live-ui-audit.mjs) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F80

### F81

**Keyboard and assistive technology coverage is uneven** · P2 · Verify behavior

Primary navigation implements Enter and Space handling, and a 320px policy test exists. Those do not establish end-to-end focus order, return focus, announcements or screen reader behavior.

**Work and acceptance** — Test login, disclosure, search, cancellation, dialogs and DHT toggles with keyboard, zoom, high contrast and a screen reader. Include RTL and verify focus after reconnect.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx#L90`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx#L90) · [`src/web/e2e/ui-regressions.spec.ts#L1529`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts#L1529) · [`scripts/test-player-screen-reader.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-player-screen-reader.sh)

- [ ] Open · F81

### F82

**Reduce ambiguous labels and acronyms** · P3 · Improvement

README has to disambiguate two meanings of MCP. DHT, mesh, pods, federation and swarm names describe different services with different effects.

**Work and acceptance** — Use a plain-language explanation on first use, show which data each feature exchanges and give a direct link to its actual control. Check terminology across the UI, docs and packages.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F82


## W09

**Support and maintainability** · [Execution steps](slskdn-remediation-plan.md#w09)

### F54

**Close the loop on repeated issue reports** · P2 · Confirmed gap

The final response on 201 is from the reporter and reports failure. Issue 318 offers a prediction. Issue 458 states resolution without naming a version. Issue 336 later adds stronger verification.

**Work and acceptance** — Use one evidence entry with reported symptoms, affected version, failing scenario, fixed commit, shipped version, test result and limits. Distinguish reporter confirmation from maintainer reproduction.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [Issue 318](https://github.com/snapetech-org/slskdN/issues/318) · [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 336](https://github.com/snapetech-org/slskdN/issues/336) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F54

### F55

**Make support automation accountable** · P2 · Improvement

The existing bug form captures version, environment, symptoms and reproduction. It does not enforce elapsed time, last known good build or a verifiable outcome on closure.

**Work and acceptance** — Offer conditional fields for intermittent problems and a public-safe diagnostic summary. Consolidate automated replies, identify automated checks and require human review after one failed retest.

**Evidence** — [`.github/ISSUE_TEMPLATE/01-bug-report.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/01-bug-report.yml) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 201](https://github.com/snapetech-org/slskdN/issues/201)

- [ ] Open · F55

### F66

**Bug ledger status needs reconciliation** · P2 · Confirmed gap

Of 340 historical records, 329 say Verified, 10 Accepted and one Fixed. Six Accepted entries are rated High. Several represent ongoing guardrails whose scripts already pass.

**Work and acceptance** — Assign an owner and evidence date to the 11 residual rows. Move ongoing controls to a checks registry. Reproduce any open defect before assigning risk. Do not count all 340 as current bugs.

**Evidence** — [`docs/dev/bug-burndown-ledger.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bug-burndown-ledger.md) · [`scripts/check-remediation-baseline.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/check-remediation-baseline.sh)

- [ ] Open · F66

### F67

**Feature inventory is behind the test suite** · P2 · Confirmed gap

48 of 63 rows say unknown in Tests and five more say none/unknown. Some have test files, including auto-replace and share handling. Five rows are marked stable, including analyzer suppressions.

**Work and acceptance** — Replace placeholders with test paths, last run, actual platform and sign-off date. Move engineering controls out of user-feature counts. Require evidence for each stable claim.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs) · [`docs/status.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/status.md)

- [ ] Open · F67

### F69

**Large files concentrate unrelated responsibilities** · P3 · Improvement

24 backend and 22 UI source-tree files exceed 1,000 lines using the measured extensions. HashDbService is 6,243 lines and PlayerBar is 4,603. Size is a review signal only.

**Work and acceptance** — Extract bounded units when touching those paths. Start with policy serialization, transfer state and player lifecycle. Preserve characterization tests and compare startup, memory and bundle size.

**Evidence** — [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs) · [`src/web/src/components/Player/PlayerBar.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/Player/PlayerBar.jsx) · [`src/web/src/components/System/AdminPolicies/index.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx)

- [ ] Open · F69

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

- [ ] Open · F83

### F84

**Measure release confidence over time** · P3 · Improvement

Commit volume, user taste and bot attribution are poor substitutes for actual reliability metrics. The public tracker has 100 closed issues, 12 with zero comments, including items that may be linked to PRs.

**Work and acceptance** — Publish regression escapes, repeat reports, time to verified resolution, successful upgrades, channel lag and unverified closures. Separate feature requests from bugs. Link records to versions and checks.

**Evidence** — [Issues](https://github.com/snapetech-org/slskdN/issues?q=is%3Aissue+is%3Aclosed) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F84


## W10

**Release and channel verification** · [Execution steps](slskdn-remediation-plan.md#w10)

### F57

**Normal release-note validation still needs a version section** · P1 · Confirmed gap

The warning is in Unreleased and a new append-only fragment. The validator requires a dated version heading. The latest heading is still .362. This is expected before preparing a release.

**Work and acceptance** — At release preparation, move the relevant bullets, deduplicate overlapping security notes and validate the actual tag. Inspect GitHub, Discord and the Matrix link. Confirm the published announcement separately.

**Evidence** — [`docs/CHANGELOG.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md) · [`scripts/validate-release-notes.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/validate-release-notes.sh) · [`scripts/release_notes.py`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/release_notes.py) · [`.github/workflows/build-on-tag.yml#L551`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L551)

- [ ] In progress — the password change is announced in Unreleased; versioned release notes and external announcement are release-time work · F57

### F01

**Stable is behind the hardening** · P1 · Confirmed gap

The audited GitHub release was .362. Its source still supplies the shared Web UI fallback and listens for HTTPS on all interfaces when enabled. Main has the replacements. There are 21 intervening commits touching 176 files.

**Work and acceptance** — Qualify a corrected build. Test an upgrade from .362 with blank, legacy and custom credentials, an integration and a loopback bind. Publish a per-channel rollout table before claiming users are protected.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [Released login](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Core/Options.cs#L3616) · [Released HTTPS](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Bootstrap/WebHostConfigurationExtensions.cs#L75) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] Open · F01- [ ] In progress — runs [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) and [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) both passed install/package checks, 660 backend tests (0 failed or skipped), 55 Web tests, dependency audits and all container scans. #118 exposed a hidden-checkbox click failure; #119 fixed that and reached restart, then showed the test runner cannot rely on in-process application restart to restore the listener. Run [#120](https://github.com/snapetech-org/slskdN/actions/runs/52707927233) passed the same non-browser gates; the 15-second health retry correctly recorded that the process did not rebind after the application restart endpoint. The test now verifies the saved YAML policy and restarts the harness process with that persisted policy before checking live DHT mode and transfers. Exact-SHA browser rerun pending · F41
### Not established in this pass

- The backend unit suite cannot run locally because the `dotnet` CLI is not
  installed. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`;
  container recreation and stored-integration behavior still need coverage.
  F35's isolated DHT validation and invalid-port tests passed in runs #95 and
  #97; fresh-install runtime evidence remains. F36's dedicated DHT save action
  and incomplete-draft UI regression passed the hosted Web UI stage in #97. The
  repeated live System Info reconnect journey passed in #97; duration-matched,
  reverse-proxy and reporter-environment verification remain for F44.
  F28's corrected smoke script passed in hosted run #100. It verifies existing
  JWT survival through password change, old/new password behavior, explicit
  logout revocation and invalidation on restart. Multi-tab/OIDC recovery and
  API-key boundary coverage remain. An earlier local restore attempt was
  stopped by approval review after it tried a cloud metadata endpoint.
- The full CI dispatch, dedicated private E2E lane, native Windows smoke,
  release notes and per-channel package smoke have not been run for the current
  candidate. The test reporter has now been exercised by run #102; its first
  result retained 656 passed tests and zero skipped tests.
- The local production Web build did not complete: this checkout's pnpm links
  resolve CSS packages under `/tmp/slskqa`, and the existing Vite Less path
  guard rejects imports outside the repository. Offline relinking could not
  proceed because the local pnpm store lacks the `math-intrinsics@1.1.0`
  tarball. The latest focused test attempt also hit `ENOSPC` while pnpm tried
  to restore dependencies; a normal hosted-runner build/test is required.
- The full remediation baseline did not complete in this pass. Checks before
  `check-slsknet-runtime-sync.sh` passed; that check stopped when its Git fetch
  hit the environment's self-signed certificate chain. Checks after it were
  not run by that command.
- No Kubernetes server-side dry-run, package installation, public package
  smoke run, multi-host exposure check, live two-peer transfer, or five-day DHT
  soak was performed.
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

## Find a task by priority

**P1** — [F01](#f01) · [F02](#f02) · [F03](#f03) · [F04](#f04) · [F05](#f05) · [F06](#f06) · [F07](#f07) · [F08](#f08) · [F09](#f09) · [F10](#f10) · [F11](#f11) · [F12](#f12) · [F13](#f13) · [F14](#f14) · [F15](#f15) · [F23](#f23) · [F24](#f24) · [F25](#f25) · [F26](#f26) · [F27](#f27) · [F28](#f28) · [F31](#f31) · [F35](#f35) · [F36](#f36) · [F37](#f37) · [F41](#f41) · [F42](#f42) · [F44](#f44) · [F45](#f45) · [F47](#f47) · [F48](#f48) · [F56](#f56) · [F57](#f57) · [F58](#f58) · [F71](#f71)

**P2** — [F16](#f16) · [F17](#f17) · [F18](#f18) · [F19](#f19) · [F20](#f20) · [F21](#f21) · [F22](#f22) · [F29](#f29) · [F30](#f30) · [F32](#f32) · [F33](#f33) · [F34](#f34) · [F38](#f38) · [F39](#f39) · [F40](#f40) · [F43](#f43) · [F46](#f46) · [F49](#f49) · [F50](#f50) · [F51](#f51) · [F52](#f52) · [F53](#f53) · [F54](#f54) · [F55](#f55) · [F59](#f59) · [F60](#f60) · [F61](#f61) · [F62](#f62) · [F63](#f63) · [F64](#f64) · [F65](#f65) · [F66](#f66) · [F67](#f67) · [F68](#f68) · [F70](#f70) · [F72](#f72) · [F73](#f73) · [F74](#f74) · [F75](#f75) · [F76](#f76) · [F77](#f77) · [F78](#f78) · [F79](#f79) · [F80](#f80) · [F81](#f81)

**P3** — [F69](#f69) · [F82](#f82) · [F83](#f83) · [F84](#f84)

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

- [ ] Open — the event/coverage matrix is documented, but exact-commit full CI, versioned notes and per-channel package evidence have not run · F56

### F59

**Direct-main work is hard to trace between releases** · P2 · Confirmed gap

The branch API reported main as unprotected. The Nov 30–Dec 29 sample has 109 reachable commits and 11 merges. The recent security commit spans 85 files. Merge count alone cannot identify every direct push.

**Work and acceptance** — Keep direct main. Group changes by concern with an issue or rationale, tests, migration impact and revert steps. Enforce checks at promotion and consider protecting against deletion and force pushes while allowing normal updates.

**Evidence** — [Main](https://api.github.com/repos/snapetech-org/slskdN/branches/main) · [85-file commit](https://github.com/snapetech-org/slskdN/commit/6bda2a346d1ebf19c9b9ee3873f13c83842566cd) · [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/)

- [ ] Open · F59

### F60

**Skipped or canceled checks create evidence gaps** · P2 · Confirmed gap

15 commit subjects in the sample contain skip ci, including release metadata and an album/mixtape merge. The main security workflow cancels superseded runs. This does not establish that any particular release lacked tests.

**Work and acceptance** — Generate a release-range report linking the verified final tree and showing which changes missed independent checks. Limit skip markers to explicitly recognized mechanical updates.

**Evidence** — [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/) · [`.github/workflows/security-audit.yml#L15`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml#L15)

- [ ] Open · F60

### F61

**Fork validation depends on a named maintainer** · P2 · Confirmed gap

The fork validation workflow requires a maintainer-applied action label and a pool label. The reusable workflow is restricted to an isolated public-fork JIT pool; the caller previously advertised `pool:public`, which did not select a public runner. The checkout also used the PR merge ref instead of naming the exact head SHA.

**Work and acceptance** — Document how contributors get validation, use an authorized maintainer role for manual approvals and verify the tested SHA after updates. Preserve isolation and read-only permissions.

**Evidence** — [`.github/workflows/public-fork-pr.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/public-fork-pr.yml) · [`.github/workflows/security-audit.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml)

- [ ] In progress — the caller requires `action:ci` plus the existing `pool:hybrid` label and accurately describes the isolated JIT runner. It pins the updated reusable workflow, which checks out `github.event.pull_request.head.sha`, verifies `HEAD` and records the SHA in the summary. Static policy and workflow syntax checks pass; a labeled fork run must confirm the summary · F61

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

- [ ] In progress — migration, lifecycle and alias regressions are in the trusted selection. Run #102 on `44f68c2057f8fd13e256532fb489810cfbe2309c` passed 656 backend tests with zero skips and retained TRX artifact [18209961824](https://github.com/snapetech-org/slskdN/actions/runs/52675868035/artifacts/18209961824); Web UI and all three reconnect journey cases passed. The [coverage matrix](ci-coverage-matrix.md) and count/skip gate are now verified on that SHA. Full CI and broader regression selection remain · F63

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

- [ ] In progress — the stale warning-clean statement is corrected; a fresh analyzer baseline and changed-code warning gate remain · F65


## W02

**Safer installs and private diagnostics** · [Execution steps](slskdn-remediation-plan.md#w02)

### F02

**Catalog exposes an older admin interface** · P1 · Confirmed gap

The catalog calls .325 current, binds the daemon to all interfaces, publishes 5030 without a host address and supplies no unique Web UI password. The pinned version predates generated credentials. Internet reachability depends on the host.

**Work and acceptance** — Require a unique secret or controlled bootstrap and bind the host port to loopback by default. Test the published interface from a separate test host and verify the peer ports independently.

**Evidence** — [`packaging/catalogs/compose.yaml#L3`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/compose.yaml#L3) · [`packaging/catalogs/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/README.md) · [Issue 325](https://github.com/snapetech-org/slskdN/issues/325) · [Docker ports](https://docs.docker.com/engine/network/port-publishing/)

- [ ] In progress — Compose now requires a unique `SLSKD_PASSWORD`, binds the Web UI to loopback and keeps TCP/UDP peer ports separate; a separate-host exposure test is pending · F02

### F09

**Upstream installation collision remains possible** · P1 · Confirmed gap

The README fetches the latest published Linux installer. The .362 script stops slskd and lacks the new migration guard. Main still intentionally shares the upstream unit and paths. Debian and RPM declare conflicts.

**Work and acceptance** — Offer an isolated trial installation and preview the exact service, account and paths affected. Test upstream present, migrated, clean and canceled installations. Put the warning beside every installer command.

**Evidence** — [`README.md#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L42) · [Released installer](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/packaging/linux/install-from-release.sh#L319) · [`packaging/linux/install-from-release.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh) · [`packaging/debian/control`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/debian/control) · [`packaging/rpm/slskdn.spec`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/rpm/slskdn.spec)

- [ ] In progress — the Linux release installer now has a no-write `--preview` and `--isolated-trial` profile with a separate `slskdn-trial.service`, account, config/data paths, loopback Web UI on 5032 and Soulseek/shared DHT on 50310. Trial mode skips the system-wide VPN helper; README, Proxmox and AUR docs now state the replacement/conflict behavior beside install instructions. `bash scripts/check-linux-installer-safety.sh` passes, including invalid-name/port rejection, isolated config generation, a simulated upstream unit and an isolated replacement fixture that stops only the trial unit. runs #107 and #108 passed package-integrity checks after the AUR checksum correction. Full clean-host install, interrupted-install recovery and a release containing this installer remain · F09

### F11

**Installer trust instructions are incomplete** · P1 · Confirmed gap

README asks users to verify the installer but the command block goes directly from download to sudo. The script checks the archive, which happens after the installer itself starts.

**Work and acceptance** — Show an exact pinned-version installer verification sequence before sudo. Distribute signed provenance or an independently verifiable release manifest. Test a mismatched checksum stops execution.

**Evidence** — [`README.md#L49`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L49) · [`packaging/linux/install-from-release.sh#L147`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L147) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545)

- [ ] In progress — installer instructions verify provenance and checksums, and the next release workflow emits attestations; `.362` is not retroactively attested and mismatch execution is not yet evidenced · F11

### F12

**APT trust differs across install branches** · P1 · Confirmed gap

One Linux path places a Microsoft key in trusted.gpg.d without a per-source signed-by restriction. The Ubuntu backports branch checks the fingerprint and uses a scoped keyring.

**Work and acceptance** — Apply a verified, scoped keyring to both branches. Test upgrades on supported distributions and preserve unrelated administrator-managed repository settings.

**Evidence** — [`packaging/linux/install-from-release.sh#L213`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L213)

- [ ] In progress — both Microsoft key paths are fingerprint-checked and scoped to `signed-by`; installer safety tests cover source behavior, while fresh distro upgrade qualification remains · F12

### F13

**Ubuntu instructions disagree** · P1 · Confirmed gap

Getting Started names ppa:snapetech/slskdn while the smoke configuration names ppa:keefshape/slskdn. A successful smoke against one would not establish the other works.

**Work and acceptance** — Verify the published owner and signing identity. Use one source of truth for the website, documentation, smoke and release jobs. Install from that source in a fresh test image.

**Evidence** — [`docs/getting-started.md#L50`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L50) · [`packaging/smoke/project.env#L18`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env#L18)

- [ ] In progress — docs and smoke metadata use one PPA source; fresh-image install and live signing identity verification remain · F13

### F14

**Manual archive instructions name the wrong launcher** · P1 · Confirmed gap

Getting Started says ./slskdn and slskdn.exe. The project, Linux archive and package smoke use slskd. The release job zips the publish output without a launcher rename.

**Work and acceptance** — Read archive entries from all six downloads, document exact case-sensitive launch commands per platform, and run each with --version in package smoke.

**Evidence** — [`docs/getting-started.md#L119`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L119) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`src/slskd/slskd.csproj`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/slskd.csproj)

- [ ] In progress — the release matrix now verifies each of six archives contains its exact-case `slskd`/`slskd.exe` launcher and that the executable reports the expected version before upload; hosted release-pipeline evidence remains · F14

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

- [ ] In progress — the security guide now describes implemented controls and non-goals; config drift validation passes, while runtime proof for every claimed control remains · F24

### F25

**Package privacy promises exceed the product guarantee** · P1 · Confirmed gap

Homebrew, Synology and TrueNAS copy advertises anonymous transports or enhanced anonymity. The security non-goals explicitly exclude end-to-end anonymity, and public DHT is on by default.

**Work and acceptance** — Describe each transport, exact traffic covered, dependencies and remaining disclosure. Apply the same copy review to package help, installer output and questions as to the main README.

**Evidence** — [`packaging/homebrew/README.md#L57`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/homebrew/README.md#L57) · [`packaging/synology-spk/scripts/postinst#L183`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L183) · [`packaging/truenas-scale/charts/slskdn/README.md#L63`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/README.md#L63) · [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md)

- [ ] In progress — obsolete Tor, I2P, privacy-layer and obfuscated-transport setup pages were withdrawn. The remaining 2025 Phase 12 and April hardening documents are labeled historical; package descriptions now identify the SnapeTech fork, and Synology translations no longer claim a private decentralized network. Installer prompts and external store listings still need review · F25

### F34

**Security intake lacks a single discoverable policy** · P2 · Confirmed gap

The issue template links private reporting. No standard SECURITY.md appears in the checkout. Logging guidance and historical key-rotation notes serve different purposes.

**Work and acceptance** — Add supported versions, private reporting route, response process and remediation publication policy. Verify the private form is enabled. Link prior incident closure evidence without reproducing secrets.

**Evidence** — [`.github/ISSUE_TEMPLATE/config.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/config.yml) · [`docs/SECURITY-GUIDELINES.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY-GUIDELINES.md) · [`docs/SECURITY_KEY_ROTATION.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY_KEY_ROTATION.md)

- [ ] In progress — `SECURITY.md` and a scan policy are present, and the contributor copyright terms were corrected; GitHub private reporting availability and response handling remain unverified · F34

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

- [ ] In progress — publisher/fork identity and support wording were corrected across core docs and several manifests; Cloudron raw links now target the canonical repository; every install channel still needs a final copy sweep · F75


## W03

**Credentials and collection permissions** · [Execution steps](slskdn-remediation-plan.md#w03)

### F26

**Users can reach login with no recovery directions** · P1 · Confirmed gap

The login form provides inputs and API errors without a pointer to the per-start password location. Debian and Linux completion text points to the Web UI without explaining the new credential.

**Work and acceptance** — Show static first-login help without revealing any live secret or local server path. Cover Docker, native service and Flatpak. Test a first-time user can sign in with only the installer output.

**Evidence** — [`src/web/src/components/LoginForm.jsx#L133`](https://github.com/snapetech-org/slskdN/blob/main/src/web/src/components/LoginForm.jsx) · [`packaging/debian/postinst`](https://github.com/snapetech-org/slskdN/blob/main/packaging/debian/postinst) · [`packaging/linux/install-from-release.sh#L410`](https://github.com/snapetech-org/slskdN/blob/main/packaging/linux/install-from-release.sh) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md)

- [ ] In progress — the login screen now links to the public first-run guide without exposing a secret or filesystem path. Docker/native recovery steps are in `docs/getting-started.md`; Flatpak password-file guidance is linked there. Linux, Debian and Proxmox completion output now explains password setup before service start and points to recovery help. The 8-test LoginForm/locale run and ESLint passed; an actual fresh-install sign-in using only installer output remains pending · F26

### F27

**Configuration precedence can surprise upgrades** · P1 · Verify behavior

YAML loads after environment variables. A pre-existing legacy YAML value can mask SLSKD_PASSWORD. The live login test changes the environment with no competing YAML password.

**Work and acceptance** — Add a non-secret source indicator and mixed-source tests for Docker recreation, CLI override, empty values, old YAML and stored integrations. Warn if a supplied password is being overridden.

**Evidence** — [`src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] In progress — startup identifies the effective Web UI password source without logging its value and warns when multiple providers supply one. Security/configuration docs state the real precedence. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`, including empty environment/YAML fallback. Container recreation and stored-integration behavior still need coverage · F27

### F28

**Existing credentials and sessions need lifecycle evidence** · P1 · Verify behavior

The daemon login test proves rejection of the old password and acceptance of the new one. It does not reuse a prior authenticated token after rotation or exercise OIDC and API-key clients.

**Work and acceptance** — Define the intended session policy for password change, restart, revocation and OIDC recovery. Test those boundaries with existing sessions, browser tabs and integrations.

**Evidence** — [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`src/slskd/Core/Security/SecurityService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/SecurityService.cs) · [`docs/oidc-authentication.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/oidc-authentication.md)

- [ ] In progress — docs now match the code: one-hour JWT default, 32–255-character signing key, password changes affect new sign-ins, logout revokes the current JWT, signing-key rotation plus restart invalidates JWT sessions, and API keys remain independent. Hosted run #100 passed the daemon smoke checks for existing JWT survival through password change, old-password rejection/new-password acceptance, logout revocation and invalidation after restart. Multi-tab/OIDC recovery and API-key boundary behavior still need runtime tests · F28

### F29

**An expired bootstrap file can remain** · P2 · Confirmed gap

InitialWebPassword returns early when a real password is configured. It does not retire its previous temporary file there. The old value is rejected in the restart test, but the file can mislead an operator.

**Work and acceptance** — Identify and retire only application-owned stale bootstrap material. Test temporary-to-permanent transition, existing files and restart. Keep credentials out of logs.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L16`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L16) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh)

- [x] Verified — startup retires the old temporary Web UI password only when its contents match the generated 48-character uppercase-hex format and the path is a regular file. Unknown contents and symlinks are preserved. Hosted run #94 passed the transition, preserved-file and symlink tests · F29

### F30

**Windows and container privacy vary by filesystem** · P2 · Verify behavior

Unix bootstrap creation requests 0600. Windows inherits directory permissions. The container uses umask 0022 and an optional strict directory policy. NAS ACL and bind-mount behavior need separate proof.

**Work and acceptance** — Run a non-owner access matrix against app state, config, temporary credential, backups and logs. Do not alter the ownership of an existing music collection.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L24) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md) · [`packaging/docker/slskdn-container-start`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/docker/slskdn-container-start) · [`Dockerfile#L112`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L112)

- [ ] Open · F30

### F31

**Collection immutability needs end-to-end proof** · P1 · Verify behavior

Share guards parse aliases and exclusions. The loopback test uses a fixture. Neither fact by itself establishes that every install leaves an existing collection unchanged.

**Work and acceptance** — Run browse, upload, scan, download replacement, cleanup and optional remediation with a read-only synthetic library. Compare paths, hashes and permissions before and after on each supported filesystem.

**Evidence** — [`src/slskd/Shares/SharePathGuard.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Shares/SharePathGuard.cs) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs) · [`scripts/test-core-soulseek-journeys.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-core-soulseek-journeys.sh)

- [ ] In progress — the E2E journey exercises browse, search, download and sender upload with the complete synthetic collection tree read-only, checks source bytes and write bits, restores permissions and compares the full tree snapshot. All three browser journeys passed in run #108. Share scan, upload and cleanup assertions are covered; supported-filesystem and remediation-path qualification remain · F31

### F32

**Separate read access from optional write features** · P2 · Improvement

Remote file management defaults off, but the product also contains file deletion, auto-tagging and library remediation. The inventory labels these workflows experimental.

**Work and acceptance** — Expose read-only status and destination overlap in setup. Offer a dry run and recovery path for deliberate changes. Test a read-only library plus writable incoming and staging folders.

**Evidence** — [`src/slskd/Core/Options.cs#L227`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L227) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/docker-download-permissions.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/docker-download-permissions.md)

- [ ] Open · F32


## W04

**Charts and configuration bindings** · [Execution steps](slskdn-remediation-plan.md#w04)

### F03

**TrueNAS generates invalid Service protocols** · P1 · Confirmed gap

The chart inserts HTTP and HTTPS directly into Service.spec.ports[].protocol. Kubernetes requires TCP, UDP or SCTP there. The default HTTP service alone triggers the mismatch.

**Work and acceptance** — Use TCP and keep application protocols separate. Render default and HTTPS-enabled variants and pass Kubernetes server-side dry-run before advertising this chart.

**Evidence** — [`packaging/truenas-scale/charts/slskdn/values.yaml#L19`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml#L19) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12) · [Kubernetes Service](https://kubernetes.io/docs/reference/kubernetes-api/core/service-v1/)

- [ ] In progress — both charts render TCP Service protocols and pass local lint/render checks; Kubernetes server-side validation is pending · F03

### F04

**23 advertised settings need runtime binding checks** · P1 · Verify behavior

Both chart values files list the same 32 SLSKD names. 23 have no matching literal or option attribute in the inspected daemon, Dockerfile or launcher. Mesh, privacy and API switches are among them. Dynamic mappings need a runtime check.

**Work and acceptance** — Bind or remove every unmatched key. Change one value at a time and assert the effective server option and observable behavior. Do not offer a privacy switch without that proof.

**Evidence** — [`packaging/helm/slskdn/values.yaml#L39`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L39) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101)

- [ ] In progress — chart environment names now have source binding checks and defaults align with the daemon; effective option behavior in a running deployment remains unverified · F04

### F05

**Credential handling varies by installer** · P1 · Confirmed gap

The Helm guide puts a Soulseek password in a command argument. Both deployment templates write literal environment values. Neither default values file offers a dedicated Web UI secret reference.

**Work and acceptance** — Offer existingSecret and secretKeyRef for both accounts. Verify rendered examples have no literal secret and a clean install has documented Web UI recovery.

**Evidence** — [`packaging/helm/slskdn/README.md#L20`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/README.md#L20) · [`packaging/helm/slskdn/templates/deployment.yaml#L37`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/deployment.yaml#L37) · [`packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35)

- [ ] In progress — Helm and TrueNAS render Web UI and Soulseek passwords as Secret references; package-wide credential lifecycle checks remain · F05

### F15

**Synology generated config does not match the main examples** · P1 · Verify behavior

The template and installer use soulseek.listen.port and directories.shared. The canonical settings are soulseek.listen_port and shares.directories. Its firewall script expects TCP 2234.

**Work and acceptance** — Generate from the current schema, confirm actual bound addresses and share list, check TCP and UDP separately, and test login after DSM restart. Label unsupported DSM versions.

**Evidence** — [`packaging/synology-spk/scripts/postinst#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L42) · [`packaging/synology-spk/conf/slskd.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/conf/slskd.yml) · [`packaging/synology-spk/scripts/common#L133`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/common#L133) · [`config/slskd.example.yml#L520`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/config/slskd.example.yml#L520)

- [ ] In progress — Synology YAML and TCP/UDP firewall rules use the daemon schema and port 50300; metadata validation passes, while DSM install/upgrade tests remain · F15

### F16

**Peer ports are not exposed by either chart Service** · P2 · Confirmed gap

Both Services publish web ports only. Chart defaults choose 2234 for Soulseek while the main Docker path uses 50300. A custom port can be valid, but incoming peers need a matching route.

**Work and acceptance** — Provide explicit optional TCP and UDP peer services and examples for NAT. Verify configured listener, service, forwarded port and advertised endpoint agree.

**Evidence** — [`packaging/helm/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/service.yaml) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml) · [`packaging/helm/slskdn/values.yaml#L52`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L52)

- [ ] In progress — both chart Services expose Soulseek TCP and DHT UDP at 50300 by default, and render checks pass; NAT/advertised endpoint verification remains · F16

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

- [ ] Open · F68


## W05

**DHT and configuration persistence** · [Execution steps](slskdn-remediation-plan.md#w05)

### F35

**Default administrators cannot save the in-app switch** · P1 · Confirmed gap

Public DHT is intentionally on. Remote configuration defaults off, and the Policies save button is disabled in that state. The shortcut and YAML examples help but do not meet the default in-app opt-out goal.

**Work and acceptance** — Keep public discovery on. Provide a narrowly authorized local admin control independent of full YAML editing, with restart guidance. For managed installs, explain which source controls the value. Verify a fresh install can opt out without exposing general config editing.

**Evidence** — [`src/slskd/Core/Options.cs#L219`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L219) · [`src/web/src/components/System/AdminPolicies/index.jsx#L1718`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L1718) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md)

- [ ] In progress — an admin-only, CSRF-filtered DHT route and in-app switches work independently of remote YAML editing. Runs #95 and #97 passed targeted route persistence and invalid-port no-write tests. Run #108 passed all 656 selected backend tests and 54 selected Web tests. Run #111 passed the new exact pending-DHT-policy state assertion and the Network active-versus-configured display regression within 656 backend and 55 Web tests; fresh-install runtime verification remains · F35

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

- [ ] In progress — general policy saves write changed paths only and focused UI tests pass; comments/defaults and restart round-trips still need runtime verification · F37

### F38

**Concurrent edits and alternate key spellings need round trips** · P2 · Verify behavior

The UI reads several DHT aliases, then writes canonical dht keys. It fetches current YAML before saving while using the displayed form as the comparison baseline.

**Work and acceptance** — Test dht, dhtRendezvous and supported casing styles, two tabs, stale forms and external edits. Surface conflicts and preserve the untouched settings.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.jsx#L191`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L191) · [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs)

- [ ] In progress — the UI fetches current YAML and writes canonical DHT keys; stale-tab conflict and casing/alias round-trip tests remain · F38

### F39

**Exposure notice depends on a running engine** · P2 · Confirmed gap

Network hides its public notice until stats show a running DHT. IsDhtRunning means Ready. The dismissal is stored under one browser-local key. Configuration intent, initial contact and healthy operation are different states.

**Work and acceptance** — Show configured public mode while bootstrapping and when unhealthy. Display saved versus active mode and pending restart. Scope acknowledgment to the node and material settings changes.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L316`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L316) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180)

- [ ] In progress — the public-mode notice is driven by configured policy rather than DHT readiness, and dismissal is scoped to host/path/configuration. The Network pane now surfaces the daemon's pending-restart state from application state; its test passed in run #108. When the dedicated DHT policy save needs a restart, application state now carries the exact saved values and the Network pane compares them with active DHT status. Backend and UI regression coverage passed in run #111; browser restart/lifecycle and external-configuration reload checks remain. The recurring DHT warning was corrected to describe slskdN rendezvous-key discovery and explicitly state that Soulseek file hashes are not published. · F39

### F40

**LAN-only wording overstates isolation** · P2 · Confirmed gap

The UI says LAN-only DHT is isolated and refers to trusted local peers. Documentation permits other transports and connections to known peers. Public DHT off does not imply total network isolation.

**Work and acceptance** — Rename the message to describe public discovery precisely. List enabled transports, known-peer behavior, STUN and local advertising independently. Verify each displayed state matches the daemon.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L371`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L371) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] In progress — public DHT and LAN-only wording was narrowed to discovery scope; each other transport and known-peer display still needs behavior verification · F40

### F41

**No browser proof of the complete switch lifecycle on main** · P1 · Verify behavior

The focused policy tests check the YAML change. The three hosted browser scenarios do not toggle public, LAN-only and off on a fresh instance, restart and check the result.

**Work and acceptance** — Add that workflow with controlled test routers and outbound counters. Assert no public bootstrap, lookup or announce in LAN-only and off modes, and successful ordinary transfers in both.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs)

- [ ] In progress — run [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) on `e5922e3` passed install/package checks, 660 backend tests (0 failed or skipped), 55 Web tests, the security/discovery/reconnect policy step, dependency audits and all three container scans. The DHT browser journey failed on a hidden-checkbox click; one earlier journey passed and two did not run. Run [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) passed the same gates and the visible-label change advanced the DHT journey through policy save, then the helper failed on the expected brief `ECONNREFUSED` while the daemon restarted. The health poll now retries transient socket failures within a 15-second deadline; exact-SHA rerun pending · F41

### F42

**DHT stall fix needs evidence at the reported timescale** · P1 · Verify behavior

Issue 458 describes a 4.6-day stall. Main bounds announcement waits and has a stalled-bootstrap recovery test. The sole issue reply gives no build or duration. The three browser scenarios use a local fixture.

**Work and acceptance** — Run deterministic lost-response and restart tests, then a five-day controlled soak with periodic progress assertions. Record last successful announce, recovery count, sockets and memory. Link results to 209 and 458.

**Evidence** — [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 209](https://github.com/snapetech-org/slskdN/issues/209) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101)

- [ ] In progress — existing recovery code and test coverage remain; the selected hosted backend suite passed in run #111, but durable recovery telemetry and the five-day soak are still outstanding · F42

### F43

**Show network behavior at a glance** · P2 · Improvement

Multiple experimental feature gates default true. Individual services have additional requirements. Users cannot infer effective traffic from feature flags alone.

**Work and acceptance** — Add one screen showing configured, active, last contact and disable path for each network service. Offer a reversible Soulseek-only preset based on the documented reduction profile. Preserve the normal public-DHT default.

**Evidence** — [`src/slskd/Core/Options.cs#L1918`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L1918) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F43

### F33

**VPN and proxy coverage needs route-level evidence** · P2 · Verify behavior

VPN agent installation and activation are different steps. The network inventory includes DHT, STUN, mesh, peer traffic and external services with distinct controls.

**Work and acceptance** — Publish which paths each mode covers. Verify IPv4, IPv6, DNS, startup, disconnect, route change and recovery in an isolated lab. Show degraded status when expected routing is absent.

**Evidence** — [`src/slskdN.VpnAgent/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskdN.VpnAgent/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md) · [`tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs)

- [ ] Open · F33

### F73

**Network defaults conflict with policy prose** · P2 · Confirmed gap

The non-goals document says security-sensitive features must be opt-in and defaults should avoid unexpected publication. Runtime docs and the README explicitly describe public DHT as on.

**Work and acceptance** — Describe the intentional exception and exact data involved. Document how to opt out before first launch versus after startup. Carry the notice into all installation channels.

**Evidence** — [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md)

- [ ] In progress — the security non-goals now names public DHT as a default-on exception and identifies IP/port exposure. README, Docker, package guides and first-party metadata disclose the default and opt-out; the packaging validator checks the identity/disclosure markers, and the changelog announces the Save DHT restart notice. Installer prompts and externally published listing verification remain · F73


## W06

**Connection recovery and transfers** · [Execution steps](slskdn-remediation-plan.md#w06)

### F44

**Issue 201 still reports failures in the reporter's environment** · P1 · Verify behavior

The reporter's final update still described later disconnects and empty System Info. The browser journey now exercises two disconnect/reconnect cycles and checks that System Info updates live before reload. It does not yet match the reported duration, proxy and transfer conditions, or have reporter confirmation.

**Work and acceptance** — Simulate server loss, repeated reconnect, idle tabs, reverse proxy and delayed state while transfers run. Check live status before and after reload and collect a time series. Record build, environment and duration before closing the verification gap.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [`src/web/e2e/core-soulseek-journeys.spec.ts#L400`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts#L400) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] In progress — repeated disconnect/reconnect with live System Info assertions passed the core Soulseek browser journey in run #108 on the exact current source. Duration-matched, reverse-proxy and reporter-environment verification remain · F44

### F45

**UI can report transport connection before login** · P1 · Verify behavior

SystemOverview selects Connected when isConnected is true, before testing isLoggingIn. Setup Health similarly reports connected state. A socket and authenticated Soulseek session can differ.

**Work and acceptance** — Use explicit disconnected, connecting, authenticating, authenticated, stale and retry states. Exercise each with delayed events and prove search readiness matches the displayed status.

**Evidence** — [`src/web/src/components/System/Info/SystemOverview.jsx#L6`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SystemOverview.jsx#L6) · [`src/web/src/lib/setupHealthCheck.js#L105`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js#L105)

- [ ] In progress — overview and setup checks distinguish connecting and authenticated login; stale, retry and delayed-event paths still need end-to-end coverage · F45

### F46

**Blank and stale pages need recovery coverage** · P2 · Verify behavior

Issues 148, 200 and 223 describe browser or System failures. Current overview has fallback text, but a populated component in one successful run does not cover failed initial loads and recovery.

**Work and acceptance** — Test cold cache, stale PWA assets, background tab wake, service restart, lost state events, expired login and a URL prefix. Require useful error text and a recovery path without clearing browser data.

**Evidence** — [Issue 148](https://github.com/snapetech-org/slskdN/issues/148) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 223](https://github.com/snapetech-org/slskdN/issues/223) · [Issue 348](https://github.com/snapetech-org/slskdN/issues/348) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F46

### F47

**Real migration snapshots need a promotion test** · P1 · Verify behavior

Issue 436 concerned an upstream database missing StartOffset after migration. A focused migration test exists. It is outside the main push filter, and a clean database does not prove an in-place upgrade.

**Work and acceptance** — Use sanitized upstream and prior fork snapshots with active history. Verify backup, interrupted restore, second migration, row counts, resume and a working rollback on the packaged build.

**Evidence** — [Issue 436](https://github.com/snapetech-org/slskdN/issues/436) · [`tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md)

- [ ] In progress — migration tests are added to the trusted test selection; restore/test execution and packaged snapshot promotion remain · F47

### F48

**Aliased uploads need the same two-peer test as plain shares** · P1 · Verify behavior

The external patch for 449 and lifecycle tests cover alias resolution. The hosted journey shares a single plain fixture directory. The old bug was specific to aliases and nested exclusions.

**Work and acceptance** — Extend the journey to two aliases, nested exclusions, reindexing and a renamed folder. Verify successful permitted upload, unavailable excluded file and matching bytes on both ends.

**Evidence** — [Issue 449](https://github.com/snapetech-org/slskdN/issues/449) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts)

- [x] Verified — Security audit run [#115](https://github.com/snapetech-org/slskdN/actions/runs/52698005510) on `797078e7da13829730c0b2c3bd7ef32922a0b23e` completed all five jobs. The regression stage passed 660 backend tests (0 failed, 0 skipped), 55 Web tests, and all three browser journeys. The two-peer scenario exercised two aliases, a nested exclusion, a folder rename and share rescan; it confirmed the excluded file stayed out of browse results, downloaded the refreshed permitted file, compared received bytes with the source, and confirmed the sender recorded the exact upload bytes · F48

### F49

**Transfer fairness and recovery need sustained testing** · P2 · Verify behavior

Issue 438 and earlier network reports concern remote queues. A single successful transfer says little about fairness across busy peers.

**Work and acceptance** — Keep one peer remotely queued while another offers data. Assert per-user limits, useful progress, cancellation, retries, slot recovery and no duplicate finished files after restart.

**Evidence** — [Issue 438](https://github.com/snapetech-org/slskdN/issues/438) · [Issue 194](https://github.com/snapetech-org/slskdN/issues/194) · [`tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs)

- [ ] Open · F49

### F50

**Disk and database growth need a long-run budget** · P2 · Verify behavior

Issues 120 and 352 raise database size and transfer retention. Existing indexes and cleanup changes should be measured under realistic churn.

**Work and acceptance** — Replay large queues and search histories. Publish steady-state DB, WAL, cache, memory and I/O growth. Verify cleanup preserves active records and user-selected history.

**Evidence** — [Issue 120](https://github.com/snapetech-org/slskdN/issues/120) · [Issue 352](https://github.com/snapetech-org/slskdN/issues/352) · [`docs/transfer-operations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/transfer-operations.md)

- [ ] Open · F50

### F51

**Concurrent scans and idle resource use need a baseline** · P2 · Verify behavior

Historical cases include scan loops, cache crashes, excessive connections and long-open UI freezes. These are related workload tests, not proof of one current bug.

**Work and acceptance** — Run empty, typical and large synthetic libraries. Measure startup, scan, idle and active transfers with optional features on and off. Set regression limits for peak RAM, CPU, connections and UI response.

**Evidence** — [Issue 193](https://github.com/snapetech-org/slskdN/issues/193) · [Issue 199](https://github.com/snapetech-org/slskdN/issues/199) · [Issue 70](https://github.com/snapetech-org/slskdN/issues/70) · [Issue 35](https://github.com/snapetech-org/slskdN/issues/35) · [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs)

- [ ] Open · F51

### F52

**Rescue and multi-source claims require separate proof** · P2 · Verify behavior

The inventory separates automatic source replacement from experimental swarm downloads. A normal matched transfer does not establish either behavior.

**Work and acceptance** — Test stalled, mismatched and withdrawn sources with controlled fixtures. Preserve partial data, avoid duplicates and demonstrate safe fallback. Report which method actually completed each file.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/multipart-downloads.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/multipart-downloads.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs)

- [ ] Open · F52

### F53

**Resolve the open Wishlist request once** · P2 · Improvement

At audit time the only open issue asked for per-item search cooldown. PR 464 targeted it. Issue 437 concerns separate fallback behavior.

**Work and acceptance** — Review the existing contribution. Test persistence, default compatibility, scheduler restart, manual override and combined fallback searches. Publish a single decision and credit the contributor.

**Evidence** — [Issue 463](https://github.com/snapetech-org/slskdN/issues/463) · [PR 464](https://github.com/snapetech-org/slskdN/pull/464) · [Issue 437](https://github.com/snapetech-org/slskdN/issues/437)

- [ ] Open · F53


## W07

**Package qualification and rollback** · [Execution steps](slskdn-remediation-plan.md#w07)

### F06

**Smoke workflow is disabled** · P1 · Confirmed gap

The GitHub package-smoke job has a literal false condition. Its README points to internal GitLab execution. No current external installation receipts were established here.

**Work and acceptance** — Run isolated smoke jobs on release candidates and again on public packages. Publish evidence by version, channel, architecture and test depth. Mark unverified channels clearly.

**Evidence** — [`.github/workflows/package-smoke-disabled.yml#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/package-smoke-disabled.yml#L24) · [`packaging/smoke/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/README.md)

- [ ] In progress — a manual public package-smoke workflow replaces the disabled workflow; no published package run has completed · F06

### F07

**Metadata checks can end with “passed”** · P1 · Confirmed gap

The package driver labels Synology, Proxmox and Unraid metadata-only, Flatpak builds the manifest, and binary startup can be skipped. It still prints a common success result.

**Work and acceptance** — Separate metadata, build, install, first login, upgrade, transfer and uninstall outcomes. Require the appropriate completed stage before advertising a supported install.

**Evidence** — [`packaging/smoke/package-smoke#L188`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L188) · [`packaging/smoke/package-smoke#L353`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L353)

- [ ] In progress — smoke output distinguishes metadata, build, container startup and readiness depth. The new FreeBSD 15.2 amd64 workflow built and smoke-started the .NET 11 managed app successfully in hosted run [#1](https://github.com/snapetech-org/slskdN/actions/runs/52677333173); its short-retention artifact is not a public release asset. Other public package receipts remain pending · F07

### F08

**Stale channels and inconsistent pins** · P1 · Confirmed gap

StartOS instructions and Co-op Cloud reference .325, Cloudron builds on .359, TrueNAS selects latest over the chart appVersion, and Unraid uses latest. Those are repository pins. External availability is unverified.

**Work and acceptance** — Generate a channel manifest with version, digest, maintainer and last verified date. Test a pinned rollback. Clearly opt users into floating tags.

**Evidence** — [`packaging/startos/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/startos/README.md) · [`packaging/coop-cloud/slskdn/compose.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/coop-cloud/slskdn/compose.yml) · [`packaging/cloudron/Dockerfile`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/cloudron/Dockerfile) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`packaging/unraid/slskdn.xml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/unraid/slskdn.xml)

- [ ] In progress — repository pins now point to the latest observed stable release `.362`; a dated digest and channel qualification report is pending · F08

### F10

**Upgrade rollback covers more than binaries** · P1 · Verify behavior

The Linux installer retains previous binaries, then handles VPN units, directories, config ownership and service registration. The database migration guide has separate recovery steps. A single complete rollback was not demonstrated.

**Work and acceptance** — Fault-test interruption after each stage on disposable hosts. Restore service, previous version, owner and mode, database, shares and credentials together, then verify a transfer.

**Evidence** — [`packaging/linux/install-from-release.sh#L391`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L391) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md) · [`scripts/test-linux-installer-safety.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-linux-installer-safety.sh)

- [ ] Open · F10

### F18

**Health evidence is weak** · P2 · Confirmed gap

Docker permits a 60-minute startup grace period. The package smoke defaults to / while the daemon exposes /health. Web document availability alone says little about login, sharing or stalled workers.

**Work and acceptance** — Measure cold starts on large libraries. Split liveness, readiness and background progress. Detect a dead process promptly without treating loss of an external service as process failure.

**Evidence** — [`Dockerfile#L103`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L103) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401)

- [ ] In progress — anonymous `/health/live` and `/health/ready` routes are used by probes and smoke config; cold-start and large-library measurements remain · F18

### F19

**Flatpak needs native qualification** · P2 · Verify behavior

The launcher and pinned executable were exercised in temporary profiles. A native install, sandbox permissions, translated Downloads folder, user overrides and migration between IDs remain unverified.

**Work and acceptance** — On a real Flatpak host install, restart, migrate, complete a transfer, and verify an expendable library file remains immutable. Check both legacy and fresh overrides.

**Evidence** — [`packaging/flatpak/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/README.md) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml) · [`scripts/test-flatpak-launcher.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-flatpak-launcher.sh)

- [ ] Open · F19

### F20

**Simplify Linux runtime requirements** · P2 · Improvement

The release includes .NET and ASP.NET Core. The script also provisions a system runtime and starts the DLL via dotnet. Flatpak already eliminated a redundant runtime copy.

**Work and acceptance** — Measure a self-contained launch on supported distros and document the chosen servicing model. Remove extra package sources only after confirming upgrades and patch responsibility.

**Evidence** — [`packaging/linux/install-from-release.sh#L195`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L195) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml)

- [ ] Open · F20

### F21

**Asset matrix and package smoke disagree** · P2 · Confirmed gap

Current release assets include six ZIPs but no standalone DEB or RPM. The smoke driver looks for those files on the GitHub release. Its default archive selectors name x64 builds.

**Work and acceptance** — Separate repository installs from GitHub assets. Resolve the requested OS and architecture and fail clearly when a channel has no artifact. Validate ARM64, musl and both macOS variants.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`packaging/smoke/package-smoke#L225`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L225)

- [ ] Open · F21

### F22

**Expose artifact origin and component inventory** · P2 · Improvement

GitHub lists SHA-256 digests and a checksum file. The latest asset list shows no standalone SBOM or detached signatures. Registry-specific attestations were not assessed.

**Work and acceptance** — Link per-artifact provenance, SBOM, platform signing status and verification commands. Check that each digest identifies the tested build before promotion.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545) · [Build provenance](https://docs.github.com/en/actions/concepts/security/artifact-attestations)

- [ ] Open · F22

### F70

**Independent verification is difficult for users** · P2 · Improvement

The repository has multiple workflows, check scripts and status documents. A reader must reconstruct the evidence behind each release and feature manually.

**Work and acceptance** — Ship a small machine-readable verification manifest and human summary linking source SHA, artifacts, supported platforms, skipped tests, rollback and known limitations. Include reproducible local commands.

**Evidence** — [`docs/dev/release-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/release-checklist.md) · [`.github/workflows/build-on-tag.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml)

- [ ] Open · F70

### F76

**Make attribution auditable across releases** · P2 · Improvement

The project retains attribution and contributor rules. Issue 221 raised licensing and notice questions. A maintainer reply or closure alone cannot establish the contents of every distributed artifact.

**Work and acceptance** — Generate an inventory of upstream revisions, vendored patches, licenses and notices. Check extracted ZIPs, images, About and source links against it. Keep a dated record for each release.

**Evidence** — [Issue 221](https://github.com/snapetech-org/slskdN/issues/221) · [`NOTICE`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/NOTICE) · [`CONTRIBUTING.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/CONTRIBUTING.md) · [`docs/slsknet-runtime-sync.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/slsknet-runtime-sync.md)

- [ ] Open · F76


## W08

**Core experience and accessibility** · [Execution steps](slskdn-remediation-plan.md#w08)

### F77

**The language coverage page disagrees with itself** · P2 · Confirmed gap

It leads with 34 languages but later describes twelve catalogs and an older support scope. New translations are explicitly machine-drafted. Catalog key parity is a separate quality measure.

**Work and acceptance** — Generate the current language and key count from the shipping catalogs. Label human review status and publish a screenshot matrix for long strings, plurals and RTL on narrow screens.

**Evidence** — [`docs/localization-roadmap.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/localization-roadmap.md) · [`src/web/src/lib/interfaceLocaleCoverage.test.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/interfaceLocaleCoverage.test.js)

- [ ] In progress — the roadmap now reports 34 languages, 33 non-English catalogs and 5,740 source keys; the locale coverage test passes, including the new first-login help string. Native-speaker review and long-string/plural/RTL screenshot coverage remain · F77

### F78

**Give the core workflow a clear starting point** · P2 · Improvement

Navigation includes Discovery Graph, Playlist Intake, Lidarr, Solid and other optional tools. Their presence is a product choice. The current inventory puts most extensions in the experimental category.

**Work and acceptance** — Offer a reversible core navigation view with Search, Browse, Transfers, Messages and Settings. Keep existing services and public discovery unchanged when only hiding navigation. Measure first successful transfer and task completion.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md)

- [ ] Open · F78

### F79

**Build a first-run checklist before the dashboard** · P2 · Improvement

Setup health already covers useful connection and share checks. It is reached through System Info. Login, password source, DHT posture, writable downloads and optional library access span different surfaces.

**Work and acceptance** — Show the same checks on first use with safe destinations and a clear skip action. Verify a new operator can set credentials, inspect visibility and download without sharing an existing library.

**Evidence** — [`src/web/src/components/System/Info/SetupHealthCheckModal.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SetupHealthCheckModal.jsx) · [`src/web/src/lib/setupHealthCheck.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js) · [`docs/design/setup-experience-contract.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/design/setup-experience-contract.md)

- [ ] Open · F79

### F80

**Use current, purpose-driven screenshots** · P2 · Improvement

The main README is largely text and links. A claim about visual taste cannot be scored from source. No live visual usability study was performed in this pass.

**Work and acceptance** — Publish version-stamped screenshots of ordinary search, peer browse, queues, messages and settings at desktop and mobile widths using synthetic data. Separate optional experiments. Track task success with new users.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`scripts/live-ui-audit.mjs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/live-ui-audit.mjs) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F80

### F81

**Keyboard and assistive technology coverage is uneven** · P2 · Verify behavior

Primary navigation implements Enter and Space handling, and a 320px policy test exists. Those do not establish end-to-end focus order, return focus, announcements or screen reader behavior.

**Work and acceptance** — Test login, disclosure, search, cancellation, dialogs and DHT toggles with keyboard, zoom, high contrast and a screen reader. Include RTL and verify focus after reconnect.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx#L90`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx#L90) · [`src/web/e2e/ui-regressions.spec.ts#L1529`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts#L1529) · [`scripts/test-player-screen-reader.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-player-screen-reader.sh)

- [ ] Open · F81

### F82

**Reduce ambiguous labels and acronyms** · P3 · Improvement

README has to disambiguate two meanings of MCP. DHT, mesh, pods, federation and swarm names describe different services with different effects.

**Work and acceptance** — Use a plain-language explanation on first use, show which data each feature exchanges and give a direct link to its actual control. Check terminology across the UI, docs and packages.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F82


## W09

**Support and maintainability** · [Execution steps](slskdn-remediation-plan.md#w09)

### F54

**Close the loop on repeated issue reports** · P2 · Confirmed gap

The final response on 201 is from the reporter and reports failure. Issue 318 offers a prediction. Issue 458 states resolution without naming a version. Issue 336 later adds stronger verification.

**Work and acceptance** — Use one evidence entry with reported symptoms, affected version, failing scenario, fixed commit, shipped version, test result and limits. Distinguish reporter confirmation from maintainer reproduction.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [Issue 318](https://github.com/snapetech-org/slskdN/issues/318) · [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 336](https://github.com/snapetech-org/slskdN/issues/336) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F54

### F55

**Make support automation accountable** · P2 · Improvement

The existing bug form captures version, environment, symptoms and reproduction. It does not enforce elapsed time, last known good build or a verifiable outcome on closure.

**Work and acceptance** — Offer conditional fields for intermittent problems and a public-safe diagnostic summary. Consolidate automated replies, identify automated checks and require human review after one failed retest.

**Evidence** — [`.github/ISSUE_TEMPLATE/01-bug-report.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/01-bug-report.yml) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 201](https://github.com/snapetech-org/slskdN/issues/201)

- [ ] Open · F55

### F66

**Bug ledger status needs reconciliation** · P2 · Confirmed gap

Of 340 historical records, 329 say Verified, 10 Accepted and one Fixed. Six Accepted entries are rated High. Several represent ongoing guardrails whose scripts already pass.

**Work and acceptance** — Assign an owner and evidence date to the 11 residual rows. Move ongoing controls to a checks registry. Reproduce any open defect before assigning risk. Do not count all 340 as current bugs.

**Evidence** — [`docs/dev/bug-burndown-ledger.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bug-burndown-ledger.md) · [`scripts/check-remediation-baseline.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/check-remediation-baseline.sh)

- [ ] Open · F66

### F67

**Feature inventory is behind the test suite** · P2 · Confirmed gap

48 of 63 rows say unknown in Tests and five more say none/unknown. Some have test files, including auto-replace and share handling. Five rows are marked stable, including analyzer suppressions.

**Work and acceptance** — Replace placeholders with test paths, last run, actual platform and sign-off date. Move engineering controls out of user-feature counts. Require evidence for each stable claim.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs) · [`docs/status.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/status.md)

- [ ] Open · F67

### F69

**Large files concentrate unrelated responsibilities** · P3 · Improvement

24 backend and 22 UI source-tree files exceed 1,000 lines using the measured extensions. HashDbService is 6,243 lines and PlayerBar is 4,603. Size is a review signal only.

**Work and acceptance** — Extract bounded units when touching those paths. Start with policy serialization, transfer state and player lifecycle. Preserve characterization tests and compare startup, memory and bundle size.

**Evidence** — [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs) · [`src/web/src/components/Player/PlayerBar.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/Player/PlayerBar.jsx) · [`src/web/src/components/System/AdminPolicies/index.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx)

- [ ] Open · F69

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

- [ ] Open · F83

### F84

**Measure release confidence over time** · P3 · Improvement

Commit volume, user taste and bot attribution are poor substitutes for actual reliability metrics. The public tracker has 100 closed issues, 12 with zero comments, including items that may be linked to PRs.

**Work and acceptance** — Publish regression escapes, repeat reports, time to verified resolution, successful upgrades, channel lag and unverified closures. Separate feature requests from bugs. Link records to versions and checks.

**Evidence** — [Issues](https://github.com/snapetech-org/slskdN/issues?q=is%3Aissue+is%3Aclosed) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F84


## W10

**Release and channel verification** · [Execution steps](slskdn-remediation-plan.md#w10)

### F57

**Normal release-note validation still needs a version section** · P1 · Confirmed gap

The warning is in Unreleased and a new append-only fragment. The validator requires a dated version heading. The latest heading is still .362. This is expected before preparing a release.

**Work and acceptance** — At release preparation, move the relevant bullets, deduplicate overlapping security notes and validate the actual tag. Inspect GitHub, Discord and the Matrix link. Confirm the published announcement separately.

**Evidence** — [`docs/CHANGELOG.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md) · [`scripts/validate-release-notes.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/validate-release-notes.sh) · [`scripts/release_notes.py`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/release_notes.py) · [`.github/workflows/build-on-tag.yml#L551`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L551)

- [ ] In progress — the password change is announced in Unreleased; versioned release notes and external announcement are release-time work · F57

### F01

**Stable is behind the hardening** · P1 · Confirmed gap

The audited GitHub release was .362. Its source still supplies the shared Web UI fallback and listens for HTTPS on all interfaces when enabled. Main has the replacements. There are 21 intervening commits touching 176 files.

**Work and acceptance** — Qualify a corrected build. Test an upgrade from .362 with blank, legacy and custom credentials, an integration and a loopback bind. Publish a per-channel rollout table before claiming users are protected.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [Released login](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Core/Options.cs#L3616) · [Released HTTPS](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Bootstrap/WebHostConfigurationExtensions.cs#L75) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] Open · F01- [ ] In progress — runs [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134), [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978), and [#120](https://github.com/snapetech-org/slskdN/actions/runs/52707927233) passed install/package checks, 660 backend tests (0 failed or skipped), 55 Web tests, dependency audits and all container scans. Run [#121](https://github.com/snapetech-org/slskdN/actions/runs/52709813287) passed those non-browser gates, saved and verified the YAML policy, restarted the test child in its existing data directory, and observed the requested LAN-only state after restart. It then failed before transfer because the preceding alias-rename journey left the DHT fixture paths pointing at the old folder name; the two later browser journeys did not run. The transfer paths now derive from the renamed fixture directory. F41 remains in progress pending another exact-SHA run · F41
- Security audit run [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) on `e5922e36846d4fe7aa46b93174072ced96e69d46` passed install/package checks, **660 backend tests (0 failed, 0 skipped)**, **55 Web tests**, dependency audits and amd64, arm64 and VPN-relay scans. The browser suite passed its first journey but the new DHT journey timed out clicking a visually hidden Semantic UI checkbox because the visible label intercepted pointer events; the following two journeys did not run. Run [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) passed the same non-browser gates and the visible-label change reached daemon restart, but the existing health helper surfaced the expected transient connection refusal as a test failure; the remaining browser journeys did not run. Both failures are recorded against F41, which remains in progress.
### Not established in this pass

- The backend unit suite cannot run locally because the `dotnet` CLI is not
  installed. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`;
  container recreation and stored-integration behavior still need coverage.
  F35's isolated DHT validation and invalid-port tests passed in runs #95 and
  #97; fresh-install runtime evidence remains. F36's dedicated DHT save action
  and incomplete-draft UI regression passed the hosted Web UI stage in #97. The
  repeated live System Info reconnect journey passed in #97; duration-matched,
  reverse-proxy and reporter-environment verification remain for F44.
  F28's corrected smoke script passed in hosted run #100. It verifies existing
  JWT survival through password change, old/new password behavior, explicit
  logout revocation and invalidation on restart. Multi-tab/OIDC recovery and
  API-key boundary coverage remain. An earlier local restore attempt was
  stopped by approval review after it tried a cloud metadata endpoint.
- The full CI dispatch, dedicated private E2E lane, native Windows smoke,
  release notes and per-channel package smoke have not been run for the current
  candidate. The test reporter has now been exercised by run #102; its first
  result retained 656 passed tests and zero skipped tests.
- The local production Web build did not complete: this checkout's pnpm links
  resolve CSS packages under `/tmp/slskqa`, and the existing Vite Less path
  guard rejects imports outside the repository. Offline relinking could not
  proceed because the local pnpm store lacks the `math-intrinsics@1.1.0`
  tarball. The latest focused test attempt also hit `ENOSPC` while pnpm tried
  to restore dependencies; a normal hosted-runner build/test is required.
- The full remediation baseline did not complete in this pass. Checks before
  `check-slsknet-runtime-sync.sh` passed; that check stopped when its Git fetch
  hit the environment's self-signed certificate chain. Checks after it were
  not run by that command.
- No Kubernetes server-side dry-run, package installation, public package
  smoke run, multi-host exposure check, live two-peer transfer, or five-day DHT
  soak was performed.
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

## Find a task by priority

**P1** — [F01](#f01) · [F02](#f02) · [F03](#f03) · [F04](#f04) · [F05](#f05) · [F06](#f06) · [F07](#f07) · [F08](#f08) · [F09](#f09) · [F10](#f10) · [F11](#f11) · [F12](#f12) · [F13](#f13) · [F14](#f14) · [F15](#f15) · [F23](#f23) · [F24](#f24) · [F25](#f25) · [F26](#f26) · [F27](#f27) · [F28](#f28) · [F31](#f31) · [F35](#f35) · [F36](#f36) · [F37](#f37) · [F41](#f41) · [F42](#f42) · [F44](#f44) · [F45](#f45) · [F47](#f47) · [F48](#f48) · [F56](#f56) · [F57](#f57) · [F58](#f58) · [F71](#f71)

**P2** — [F16](#f16) · [F17](#f17) · [F18](#f18) · [F19](#f19) · [F20](#f20) · [F21](#f21) · [F22](#f22) · [F29](#f29) · [F30](#f30) · [F32](#f32) · [F33](#f33) · [F34](#f34) · [F38](#f38) · [F39](#f39) · [F40](#f40) · [F43](#f43) · [F46](#f46) · [F49](#f49) · [F50](#f50) · [F51](#f51) · [F52](#f52) · [F53](#f53) · [F54](#f54) · [F55](#f55) · [F59](#f59) · [F60](#f60) · [F61](#f61) · [F62](#f62) · [F63](#f63) · [F64](#f64) · [F65](#f65) · [F66](#f66) · [F67](#f67) · [F68](#f68) · [F70](#f70) · [F72](#f72) · [F73](#f73) · [F74](#f74) · [F75](#f75) · [F76](#f76) · [F77](#f77) · [F78](#f78) · [F79](#f79) · [F80](#f80) · [F81](#f81)

**P3** — [F69](#f69) · [F82](#f82) · [F83](#f83) · [F84](#f84)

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

- [ ] Open — the event/coverage matrix is documented, but exact-commit full CI, versioned notes and per-channel package evidence have not run · F56

### F59

**Direct-main work is hard to trace between releases** · P2 · Confirmed gap

The branch API reported main as unprotected. The Nov 30–Dec 29 sample has 109 reachable commits and 11 merges. The recent security commit spans 85 files. Merge count alone cannot identify every direct push.

**Work and acceptance** — Keep direct main. Group changes by concern with an issue or rationale, tests, migration impact and revert steps. Enforce checks at promotion and consider protecting against deletion and force pushes while allowing normal updates.

**Evidence** — [Main](https://api.github.com/repos/snapetech-org/slskdN/branches/main) · [85-file commit](https://github.com/snapetech-org/slskdN/commit/6bda2a346d1ebf19c9b9ee3873f13c83842566cd) · [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/)

- [ ] Open · F59

### F60

**Skipped or canceled checks create evidence gaps** · P2 · Confirmed gap

15 commit subjects in the sample contain skip ci, including release metadata and an album/mixtape merge. The main security workflow cancels superseded runs. This does not establish that any particular release lacked tests.

**Work and acceptance** — Generate a release-range report linking the verified final tree and showing which changes missed independent checks. Limit skip markers to explicitly recognized mechanical updates.

**Evidence** — [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/) · [`.github/workflows/security-audit.yml#L15`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml#L15)

- [ ] Open · F60

### F61

**Fork validation depends on a named maintainer** · P2 · Confirmed gap

The fork validation workflow requires a maintainer-applied action label and a pool label. The reusable workflow is restricted to an isolated public-fork JIT pool; the caller previously advertised `pool:public`, which did not select a public runner. The checkout also used the PR merge ref instead of naming the exact head SHA.

**Work and acceptance** — Document how contributors get validation, use an authorized maintainer role for manual approvals and verify the tested SHA after updates. Preserve isolation and read-only permissions.

**Evidence** — [`.github/workflows/public-fork-pr.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/public-fork-pr.yml) · [`.github/workflows/security-audit.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml)

- [ ] In progress — the caller requires `action:ci` plus the existing `pool:hybrid` label and accurately describes the isolated JIT runner. It pins the updated reusable workflow, which checks out `github.event.pull_request.head.sha`, verifies `HEAD` and records the SHA in the summary. Static policy and workflow syntax checks pass; a labeled fork run must confirm the summary · F61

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

- [ ] In progress — migration, lifecycle and alias regressions are in the trusted selection. Run #102 on `44f68c2057f8fd13e256532fb489810cfbe2309c` passed 656 backend tests with zero skips and retained TRX artifact [18209961824](https://github.com/snapetech-org/slskdN/actions/runs/52675868035/artifacts/18209961824); Web UI and all three reconnect journey cases passed. The [coverage matrix](ci-coverage-matrix.md) and count/skip gate are now verified on that SHA. Full CI and broader regression selection remain · F63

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

- [ ] In progress — the stale warning-clean statement is corrected; a fresh analyzer baseline and changed-code warning gate remain · F65


## W02

**Safer installs and private diagnostics** · [Execution steps](slskdn-remediation-plan.md#w02)

### F02

**Catalog exposes an older admin interface** · P1 · Confirmed gap

The catalog calls .325 current, binds the daemon to all interfaces, publishes 5030 without a host address and supplies no unique Web UI password. The pinned version predates generated credentials. Internet reachability depends on the host.

**Work and acceptance** — Require a unique secret or controlled bootstrap and bind the host port to loopback by default. Test the published interface from a separate test host and verify the peer ports independently.

**Evidence** — [`packaging/catalogs/compose.yaml#L3`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/compose.yaml#L3) · [`packaging/catalogs/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/README.md) · [Issue 325](https://github.com/snapetech-org/slskdN/issues/325) · [Docker ports](https://docs.docker.com/engine/network/port-publishing/)

- [ ] In progress — Compose now requires a unique `SLSKD_PASSWORD`, binds the Web UI to loopback and keeps TCP/UDP peer ports separate; a separate-host exposure test is pending · F02

### F09

**Upstream installation collision remains possible** · P1 · Confirmed gap

The README fetches the latest published Linux installer. The .362 script stops slskd and lacks the new migration guard. Main still intentionally shares the upstream unit and paths. Debian and RPM declare conflicts.

**Work and acceptance** — Offer an isolated trial installation and preview the exact service, account and paths affected. Test upstream present, migrated, clean and canceled installations. Put the warning beside every installer command.

**Evidence** — [`README.md#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L42) · [Released installer](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/packaging/linux/install-from-release.sh#L319) · [`packaging/linux/install-from-release.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh) · [`packaging/debian/control`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/debian/control) · [`packaging/rpm/slskdn.spec`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/rpm/slskdn.spec)

- [ ] In progress — the Linux release installer now has a no-write `--preview` and `--isolated-trial` profile with a separate `slskdn-trial.service`, account, config/data paths, loopback Web UI on 5032 and Soulseek/shared DHT on 50310. Trial mode skips the system-wide VPN helper; README, Proxmox and AUR docs now state the replacement/conflict behavior beside install instructions. `bash scripts/check-linux-installer-safety.sh` passes, including invalid-name/port rejection, isolated config generation, a simulated upstream unit and an isolated replacement fixture that stops only the trial unit. runs #107 and #108 passed package-integrity checks after the AUR checksum correction. Full clean-host install, interrupted-install recovery and a release containing this installer remain · F09

### F11

**Installer trust instructions are incomplete** · P1 · Confirmed gap

README asks users to verify the installer but the command block goes directly from download to sudo. The script checks the archive, which happens after the installer itself starts.

**Work and acceptance** — Show an exact pinned-version installer verification sequence before sudo. Distribute signed provenance or an independently verifiable release manifest. Test a mismatched checksum stops execution.

**Evidence** — [`README.md#L49`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L49) · [`packaging/linux/install-from-release.sh#L147`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L147) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545)

- [ ] In progress — installer instructions verify provenance and checksums, and the next release workflow emits attestations; `.362` is not retroactively attested and mismatch execution is not yet evidenced · F11

### F12

**APT trust differs across install branches** · P1 · Confirmed gap

One Linux path places a Microsoft key in trusted.gpg.d without a per-source signed-by restriction. The Ubuntu backports branch checks the fingerprint and uses a scoped keyring.

**Work and acceptance** — Apply a verified, scoped keyring to both branches. Test upgrades on supported distributions and preserve unrelated administrator-managed repository settings.

**Evidence** — [`packaging/linux/install-from-release.sh#L213`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L213)

- [ ] In progress — both Microsoft key paths are fingerprint-checked and scoped to `signed-by`; installer safety tests cover source behavior, while fresh distro upgrade qualification remains · F12

### F13

**Ubuntu instructions disagree** · P1 · Confirmed gap

Getting Started names ppa:snapetech/slskdn while the smoke configuration names ppa:keefshape/slskdn. A successful smoke against one would not establish the other works.

**Work and acceptance** — Verify the published owner and signing identity. Use one source of truth for the website, documentation, smoke and release jobs. Install from that source in a fresh test image.

**Evidence** — [`docs/getting-started.md#L50`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L50) · [`packaging/smoke/project.env#L18`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env#L18)

- [ ] In progress — docs and smoke metadata use one PPA source; fresh-image install and live signing identity verification remain · F13

### F14

**Manual archive instructions name the wrong launcher** · P1 · Confirmed gap

Getting Started says ./slskdn and slskdn.exe. The project, Linux archive and package smoke use slskd. The release job zips the publish output without a launcher rename.

**Work and acceptance** — Read archive entries from all six downloads, document exact case-sensitive launch commands per platform, and run each with --version in package smoke.

**Evidence** — [`docs/getting-started.md#L119`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L119) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`src/slskd/slskd.csproj`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/slskd.csproj)

- [ ] In progress — the release matrix now verifies each of six archives contains its exact-case `slskd`/`slskd.exe` launcher and that the executable reports the expected version before upload; hosted release-pipeline evidence remains · F14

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

- [ ] In progress — the security guide now describes implemented controls and non-goals; config drift validation passes, while runtime proof for every claimed control remains · F24

### F25

**Package privacy promises exceed the product guarantee** · P1 · Confirmed gap

Homebrew, Synology and TrueNAS copy advertises anonymous transports or enhanced anonymity. The security non-goals explicitly exclude end-to-end anonymity, and public DHT is on by default.

**Work and acceptance** — Describe each transport, exact traffic covered, dependencies and remaining disclosure. Apply the same copy review to package help, installer output and questions as to the main README.

**Evidence** — [`packaging/homebrew/README.md#L57`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/homebrew/README.md#L57) · [`packaging/synology-spk/scripts/postinst#L183`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L183) · [`packaging/truenas-scale/charts/slskdn/README.md#L63`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/README.md#L63) · [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md)

- [ ] In progress — obsolete Tor, I2P, privacy-layer and obfuscated-transport setup pages were withdrawn. The remaining 2025 Phase 12 and April hardening documents are labeled historical; package descriptions now identify the SnapeTech fork, and Synology translations no longer claim a private decentralized network. Installer prompts and external store listings still need review · F25

### F34

**Security intake lacks a single discoverable policy** · P2 · Confirmed gap

The issue template links private reporting. No standard SECURITY.md appears in the checkout. Logging guidance and historical key-rotation notes serve different purposes.

**Work and acceptance** — Add supported versions, private reporting route, response process and remediation publication policy. Verify the private form is enabled. Link prior incident closure evidence without reproducing secrets.

**Evidence** — [`.github/ISSUE_TEMPLATE/config.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/config.yml) · [`docs/SECURITY-GUIDELINES.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY-GUIDELINES.md) · [`docs/SECURITY_KEY_ROTATION.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY_KEY_ROTATION.md)

- [ ] In progress — `SECURITY.md` and a scan policy are present, and the contributor copyright terms were corrected; GitHub private reporting availability and response handling remain unverified · F34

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

- [ ] In progress — publisher/fork identity and support wording were corrected across core docs and several manifests; Cloudron raw links now target the canonical repository; every install channel still needs a final copy sweep · F75


## W03

**Credentials and collection permissions** · [Execution steps](slskdn-remediation-plan.md#w03)

### F26

**Users can reach login with no recovery directions** · P1 · Confirmed gap

The login form provides inputs and API errors without a pointer to the per-start password location. Debian and Linux completion text points to the Web UI without explaining the new credential.

**Work and acceptance** — Show static first-login help without revealing any live secret or local server path. Cover Docker, native service and Flatpak. Test a first-time user can sign in with only the installer output.

**Evidence** — [`src/web/src/components/LoginForm.jsx#L133`](https://github.com/snapetech-org/slskdN/blob/main/src/web/src/components/LoginForm.jsx) · [`packaging/debian/postinst`](https://github.com/snapetech-org/slskdN/blob/main/packaging/debian/postinst) · [`packaging/linux/install-from-release.sh#L410`](https://github.com/snapetech-org/slskdN/blob/main/packaging/linux/install-from-release.sh) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md)

- [ ] In progress — the login screen now links to the public first-run guide without exposing a secret or filesystem path. Docker/native recovery steps are in `docs/getting-started.md`; Flatpak password-file guidance is linked there. Linux, Debian and Proxmox completion output now explains password setup before service start and points to recovery help. The 8-test LoginForm/locale run and ESLint passed; an actual fresh-install sign-in using only installer output remains pending · F26

### F27

**Configuration precedence can surprise upgrades** · P1 · Verify behavior

YAML loads after environment variables. A pre-existing legacy YAML value can mask SLSKD_PASSWORD. The live login test changes the environment with no competing YAML password.

**Work and acceptance** — Add a non-secret source indicator and mixed-source tests for Docker recreation, CLI override, empty values, old YAML and stored integrations. Warn if a supplied password is being overridden.

**Evidence** — [`src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] In progress — startup identifies the effective Web UI password source without logging its value and warns when multiple providers supply one. Security/configuration docs state the real precedence. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`, including empty environment/YAML fallback. Container recreation and stored-integration behavior still need coverage · F27

### F28

**Existing credentials and sessions need lifecycle evidence** · P1 · Verify behavior

The daemon login test proves rejection of the old password and acceptance of the new one. It does not reuse a prior authenticated token after rotation or exercise OIDC and API-key clients.

**Work and acceptance** — Define the intended session policy for password change, restart, revocation and OIDC recovery. Test those boundaries with existing sessions, browser tabs and integrations.

**Evidence** — [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`src/slskd/Core/Security/SecurityService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/SecurityService.cs) · [`docs/oidc-authentication.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/oidc-authentication.md)

- [ ] In progress — docs now match the code: one-hour JWT default, 32–255-character signing key, password changes affect new sign-ins, logout revokes the current JWT, signing-key rotation plus restart invalidates JWT sessions, and API keys remain independent. Hosted run #100 passed the daemon smoke checks for existing JWT survival through password change, old-password rejection/new-password acceptance, logout revocation and invalidation after restart. Multi-tab/OIDC recovery and API-key boundary behavior still need runtime tests · F28

### F29

**An expired bootstrap file can remain** · P2 · Confirmed gap

InitialWebPassword returns early when a real password is configured. It does not retire its previous temporary file there. The old value is rejected in the restart test, but the file can mislead an operator.

**Work and acceptance** — Identify and retire only application-owned stale bootstrap material. Test temporary-to-permanent transition, existing files and restart. Keep credentials out of logs.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L16`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L16) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh)

- [x] Verified — startup retires the old temporary Web UI password only when its contents match the generated 48-character uppercase-hex format and the path is a regular file. Unknown contents and symlinks are preserved. Hosted run #94 passed the transition, preserved-file and symlink tests · F29

### F30

**Windows and container privacy vary by filesystem** · P2 · Verify behavior

Unix bootstrap creation requests 0600. Windows inherits directory permissions. The container uses umask 0022 and an optional strict directory policy. NAS ACL and bind-mount behavior need separate proof.

**Work and acceptance** — Run a non-owner access matrix against app state, config, temporary credential, backups and logs. Do not alter the ownership of an existing music collection.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L24) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md) · [`packaging/docker/slskdn-container-start`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/docker/slskdn-container-start) · [`Dockerfile#L112`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L112)

- [ ] Open · F30

### F31

**Collection immutability needs end-to-end proof** · P1 · Verify behavior

Share guards parse aliases and exclusions. The loopback test uses a fixture. Neither fact by itself establishes that every install leaves an existing collection unchanged.

**Work and acceptance** — Run browse, upload, scan, download replacement, cleanup and optional remediation with a read-only synthetic library. Compare paths, hashes and permissions before and after on each supported filesystem.

**Evidence** — [`src/slskd/Shares/SharePathGuard.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Shares/SharePathGuard.cs) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs) · [`scripts/test-core-soulseek-journeys.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-core-soulseek-journeys.sh)

- [ ] In progress — the E2E journey exercises browse, search, download and sender upload with the complete synthetic collection tree read-only, checks source bytes and write bits, restores permissions and compares the full tree snapshot. All three browser journeys passed in run #108. Share scan, upload and cleanup assertions are covered; supported-filesystem and remediation-path qualification remain · F31

### F32

**Separate read access from optional write features** · P2 · Improvement

Remote file management defaults off, but the product also contains file deletion, auto-tagging and library remediation. The inventory labels these workflows experimental.

**Work and acceptance** — Expose read-only status and destination overlap in setup. Offer a dry run and recovery path for deliberate changes. Test a read-only library plus writable incoming and staging folders.

**Evidence** — [`src/slskd/Core/Options.cs#L227`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L227) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/docker-download-permissions.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/docker-download-permissions.md)

- [ ] Open · F32


## W04

**Charts and configuration bindings** · [Execution steps](slskdn-remediation-plan.md#w04)

### F03

**TrueNAS generates invalid Service protocols** · P1 · Confirmed gap

The chart inserts HTTP and HTTPS directly into Service.spec.ports[].protocol. Kubernetes requires TCP, UDP or SCTP there. The default HTTP service alone triggers the mismatch.

**Work and acceptance** — Use TCP and keep application protocols separate. Render default and HTTPS-enabled variants and pass Kubernetes server-side dry-run before advertising this chart.

**Evidence** — [`packaging/truenas-scale/charts/slskdn/values.yaml#L19`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml#L19) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12) · [Kubernetes Service](https://kubernetes.io/docs/reference/kubernetes-api/core/service-v1/)

- [ ] In progress — both charts render TCP Service protocols and pass local lint/render checks; Kubernetes server-side validation is pending · F03

### F04

**23 advertised settings need runtime binding checks** · P1 · Verify behavior

Both chart values files list the same 32 SLSKD names. 23 have no matching literal or option attribute in the inspected daemon, Dockerfile or launcher. Mesh, privacy and API switches are among them. Dynamic mappings need a runtime check.

**Work and acceptance** — Bind or remove every unmatched key. Change one value at a time and assert the effective server option and observable behavior. Do not offer a privacy switch without that proof.

**Evidence** — [`packaging/helm/slskdn/values.yaml#L39`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L39) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101)

- [ ] In progress — chart environment names now have source binding checks and defaults align with the daemon; effective option behavior in a running deployment remains unverified · F04

### F05

**Credential handling varies by installer** · P1 · Confirmed gap

The Helm guide puts a Soulseek password in a command argument. Both deployment templates write literal environment values. Neither default values file offers a dedicated Web UI secret reference.

**Work and acceptance** — Offer existingSecret and secretKeyRef for both accounts. Verify rendered examples have no literal secret and a clean install has documented Web UI recovery.

**Evidence** — [`packaging/helm/slskdn/README.md#L20`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/README.md#L20) · [`packaging/helm/slskdn/templates/deployment.yaml#L37`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/deployment.yaml#L37) · [`packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35)

- [ ] In progress — Helm and TrueNAS render Web UI and Soulseek passwords as Secret references; package-wide credential lifecycle checks remain · F05

### F15

**Synology generated config does not match the main examples** · P1 · Verify behavior

The template and installer use soulseek.listen.port and directories.shared. The canonical settings are soulseek.listen_port and shares.directories. Its firewall script expects TCP 2234.

**Work and acceptance** — Generate from the current schema, confirm actual bound addresses and share list, check TCP and UDP separately, and test login after DSM restart. Label unsupported DSM versions.

**Evidence** — [`packaging/synology-spk/scripts/postinst#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L42) · [`packaging/synology-spk/conf/slskd.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/conf/slskd.yml) · [`packaging/synology-spk/scripts/common#L133`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/common#L133) · [`config/slskd.example.yml#L520`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/config/slskd.example.yml#L520)

- [ ] In progress — Synology YAML and TCP/UDP firewall rules use the daemon schema and port 50300; metadata validation passes, while DSM install/upgrade tests remain · F15

### F16

**Peer ports are not exposed by either chart Service** · P2 · Confirmed gap

Both Services publish web ports only. Chart defaults choose 2234 for Soulseek while the main Docker path uses 50300. A custom port can be valid, but incoming peers need a matching route.

**Work and acceptance** — Provide explicit optional TCP and UDP peer services and examples for NAT. Verify configured listener, service, forwarded port and advertised endpoint agree.

**Evidence** — [`packaging/helm/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/service.yaml) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml) · [`packaging/helm/slskdn/values.yaml#L52`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L52)

- [ ] In progress — both chart Services expose Soulseek TCP and DHT UDP at 50300 by default, and render checks pass; NAT/advertised endpoint verification remains · F16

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

- [ ] Open · F68


## W05

**DHT and configuration persistence** · [Execution steps](slskdn-remediation-plan.md#w05)

### F35

**Default administrators cannot save the in-app switch** · P1 · Confirmed gap

Public DHT is intentionally on. Remote configuration defaults off, and the Policies save button is disabled in that state. The shortcut and YAML examples help but do not meet the default in-app opt-out goal.

**Work and acceptance** — Keep public discovery on. Provide a narrowly authorized local admin control independent of full YAML editing, with restart guidance. For managed installs, explain which source controls the value. Verify a fresh install can opt out without exposing general config editing.

**Evidence** — [`src/slskd/Core/Options.cs#L219`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L219) · [`src/web/src/components/System/AdminPolicies/index.jsx#L1718`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L1718) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md)

- [ ] In progress — an admin-only, CSRF-filtered DHT route and in-app switches work independently of remote YAML editing. Runs #95 and #97 passed targeted route persistence and invalid-port no-write tests. Run #108 passed all 656 selected backend tests and 54 selected Web tests. Run #111 passed the new exact pending-DHT-policy state assertion and the Network active-versus-configured display regression within 656 backend and 55 Web tests; fresh-install runtime verification remains · F35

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

- [ ] In progress — general policy saves write changed paths only and focused UI tests pass; comments/defaults and restart round-trips still need runtime verification · F37

### F38

**Concurrent edits and alternate key spellings need round trips** · P2 · Verify behavior

The UI reads several DHT aliases, then writes canonical dht keys. It fetches current YAML before saving while using the displayed form as the comparison baseline.

**Work and acceptance** — Test dht, dhtRendezvous and supported casing styles, two tabs, stale forms and external edits. Surface conflicts and preserve the untouched settings.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.jsx#L191`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L191) · [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs)

- [ ] In progress — the UI fetches current YAML and writes canonical DHT keys; stale-tab conflict and casing/alias round-trip tests remain · F38

### F39

**Exposure notice depends on a running engine** · P2 · Confirmed gap

Network hides its public notice until stats show a running DHT. IsDhtRunning means Ready. The dismissal is stored under one browser-local key. Configuration intent, initial contact and healthy operation are different states.

**Work and acceptance** — Show configured public mode while bootstrapping and when unhealthy. Display saved versus active mode and pending restart. Scope acknowledgment to the node and material settings changes.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L316`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L316) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180)

- [ ] In progress — the public-mode notice is driven by configured policy rather than DHT readiness, and dismissal is scoped to host/path/configuration. The Network pane now surfaces the daemon's pending-restart state from application state; its test passed in run #108. When the dedicated DHT policy save needs a restart, application state now carries the exact saved values and the Network pane compares them with active DHT status. Backend and UI regression coverage passed in run #111; browser restart/lifecycle and external-configuration reload checks remain. The recurring DHT warning was corrected to describe slskdN rendezvous-key discovery and explicitly state that Soulseek file hashes are not published. · F39

### F40

**LAN-only wording overstates isolation** · P2 · Confirmed gap

The UI says LAN-only DHT is isolated and refers to trusted local peers. Documentation permits other transports and connections to known peers. Public DHT off does not imply total network isolation.

**Work and acceptance** — Rename the message to describe public discovery precisely. List enabled transports, known-peer behavior, STUN and local advertising independently. Verify each displayed state matches the daemon.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L371`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L371) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] In progress — public DHT and LAN-only wording was narrowed to discovery scope; each other transport and known-peer display still needs behavior verification · F40

### F41

**No browser proof of the complete switch lifecycle on main** · P1 · Verify behavior

The focused policy tests check the YAML change. The three hosted browser scenarios do not toggle public, LAN-only and off on a fresh instance, restart and check the result.

**Work and acceptance** — Add that workflow with controlled test routers and outbound counters. Assert no public bootstrap, lookup or announce in LAN-only and off modes, and successful ordinary transfers in both.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs)

- [ ] In progress — run [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) on `e5922e3` passed install/package checks, 660 backend tests (0 failed or skipped), 55 Web tests, the security/discovery/reconnect policy step, dependency audits and all three container scans. The DHT browser journey failed on a hidden-checkbox click; one earlier journey passed and two did not run. Run [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) passed the same gates and the visible-label change advanced the DHT journey through policy save, then the helper failed on the expected brief `ECONNREFUSED` while the daemon restarted. The health poll now retries transient socket failures within a 15-second deadline; exact-SHA rerun pending · F41

### F42

**DHT stall fix needs evidence at the reported timescale** · P1 · Verify behavior

Issue 458 describes a 4.6-day stall. Main bounds announcement waits and has a stalled-bootstrap recovery test. The sole issue reply gives no build or duration. The three browser scenarios use a local fixture.

**Work and acceptance** — Run deterministic lost-response and restart tests, then a five-day controlled soak with periodic progress assertions. Record last successful announce, recovery count, sockets and memory. Link results to 209 and 458.

**Evidence** — [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 209](https://github.com/snapetech-org/slskdN/issues/209) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101)

- [ ] In progress — existing recovery code and test coverage remain; the selected hosted backend suite passed in run #111, but durable recovery telemetry and the five-day soak are still outstanding · F42

### F43

**Show network behavior at a glance** · P2 · Improvement

Multiple experimental feature gates default true. Individual services have additional requirements. Users cannot infer effective traffic from feature flags alone.

**Work and acceptance** — Add one screen showing configured, active, last contact and disable path for each network service. Offer a reversible Soulseek-only preset based on the documented reduction profile. Preserve the normal public-DHT default.

**Evidence** — [`src/slskd/Core/Options.cs#L1918`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L1918) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F43

### F33

**VPN and proxy coverage needs route-level evidence** · P2 · Verify behavior

VPN agent installation and activation are different steps. The network inventory includes DHT, STUN, mesh, peer traffic and external services with distinct controls.

**Work and acceptance** — Publish which paths each mode covers. Verify IPv4, IPv6, DNS, startup, disconnect, route change and recovery in an isolated lab. Show degraded status when expected routing is absent.

**Evidence** — [`src/slskdN.VpnAgent/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskdN.VpnAgent/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md) · [`tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs)

- [ ] Open · F33

### F73

**Network defaults conflict with policy prose** · P2 · Confirmed gap

The non-goals document says security-sensitive features must be opt-in and defaults should avoid unexpected publication. Runtime docs and the README explicitly describe public DHT as on.

**Work and acceptance** — Describe the intentional exception and exact data involved. Document how to opt out before first launch versus after startup. Carry the notice into all installation channels.

**Evidence** — [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md)

- [ ] In progress — the security non-goals now names public DHT as a default-on exception and identifies IP/port exposure. README, Docker, package guides and first-party metadata disclose the default and opt-out; the packaging validator checks the identity/disclosure markers, and the changelog announces the Save DHT restart notice. Installer prompts and externally published listing verification remain · F73


## W06

**Connection recovery and transfers** · [Execution steps](slskdn-remediation-plan.md#w06)

### F44

**Issue 201 still reports failures in the reporter's environment** · P1 · Verify behavior

The reporter's final update still described later disconnects and empty System Info. The browser journey now exercises two disconnect/reconnect cycles and checks that System Info updates live before reload. It does not yet match the reported duration, proxy and transfer conditions, or have reporter confirmation.

**Work and acceptance** — Simulate server loss, repeated reconnect, idle tabs, reverse proxy and delayed state while transfers run. Check live status before and after reload and collect a time series. Record build, environment and duration before closing the verification gap.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [`src/web/e2e/core-soulseek-journeys.spec.ts#L400`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts#L400) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] In progress — repeated disconnect/reconnect with live System Info assertions passed the core Soulseek browser journey in run #108 on the exact current source. Duration-matched, reverse-proxy and reporter-environment verification remain · F44

### F45

**UI can report transport connection before login** · P1 · Verify behavior

SystemOverview selects Connected when isConnected is true, before testing isLoggingIn. Setup Health similarly reports connected state. A socket and authenticated Soulseek session can differ.

**Work and acceptance** — Use explicit disconnected, connecting, authenticating, authenticated, stale and retry states. Exercise each with delayed events and prove search readiness matches the displayed status.

**Evidence** — [`src/web/src/components/System/Info/SystemOverview.jsx#L6`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SystemOverview.jsx#L6) · [`src/web/src/lib/setupHealthCheck.js#L105`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js#L105)

- [ ] In progress — overview and setup checks distinguish connecting and authenticated login; stale, retry and delayed-event paths still need end-to-end coverage · F45

### F46

**Blank and stale pages need recovery coverage** · P2 · Verify behavior

Issues 148, 200 and 223 describe browser or System failures. Current overview has fallback text, but a populated component in one successful run does not cover failed initial loads and recovery.

**Work and acceptance** — Test cold cache, stale PWA assets, background tab wake, service restart, lost state events, expired login and a URL prefix. Require useful error text and a recovery path without clearing browser data.

**Evidence** — [Issue 148](https://github.com/snapetech-org/slskdN/issues/148) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 223](https://github.com/snapetech-org/slskdN/issues/223) · [Issue 348](https://github.com/snapetech-org/slskdN/issues/348) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F46

### F47

**Real migration snapshots need a promotion test** · P1 · Verify behavior

Issue 436 concerned an upstream database missing StartOffset after migration. A focused migration test exists. It is outside the main push filter, and a clean database does not prove an in-place upgrade.

**Work and acceptance** — Use sanitized upstream and prior fork snapshots with active history. Verify backup, interrupted restore, second migration, row counts, resume and a working rollback on the packaged build.

**Evidence** — [Issue 436](https://github.com/snapetech-org/slskdN/issues/436) · [`tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md)

- [ ] In progress — migration tests are added to the trusted test selection; restore/test execution and packaged snapshot promotion remain · F47

### F48

**Aliased uploads need the same two-peer test as plain shares** · P1 · Verify behavior

The external patch for 449 and lifecycle tests cover alias resolution. The hosted journey shares a single plain fixture directory. The old bug was specific to aliases and nested exclusions.

**Work and acceptance** — Extend the journey to two aliases, nested exclusions, reindexing and a renamed folder. Verify successful permitted upload, unavailable excluded file and matching bytes on both ends.

**Evidence** — [Issue 449](https://github.com/snapetech-org/slskdN/issues/449) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts)

- [x] Verified — Security audit run [#115](https://github.com/snapetech-org/slskdN/actions/runs/52698005510) on `797078e7da13829730c0b2c3bd7ef32922a0b23e` completed all five jobs. The regression stage passed 660 backend tests (0 failed, 0 skipped), 55 Web tests, and all three browser journeys. The two-peer scenario exercised two aliases, a nested exclusion, a folder rename and share rescan; it confirmed the excluded file stayed out of browse results, downloaded the refreshed permitted file, compared received bytes with the source, and confirmed the sender recorded the exact upload bytes · F48

### F49

**Transfer fairness and recovery need sustained testing** · P2 · Verify behavior

Issue 438 and earlier network reports concern remote queues. A single successful transfer says little about fairness across busy peers.

**Work and acceptance** — Keep one peer remotely queued while another offers data. Assert per-user limits, useful progress, cancellation, retries, slot recovery and no duplicate finished files after restart.

**Evidence** — [Issue 438](https://github.com/snapetech-org/slskdN/issues/438) · [Issue 194](https://github.com/snapetech-org/slskdN/issues/194) · [`tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs)

- [ ] Open · F49

### F50

**Disk and database growth need a long-run budget** · P2 · Verify behavior

Issues 120 and 352 raise database size and transfer retention. Existing indexes and cleanup changes should be measured under realistic churn.

**Work and acceptance** — Replay large queues and search histories. Publish steady-state DB, WAL, cache, memory and I/O growth. Verify cleanup preserves active records and user-selected history.

**Evidence** — [Issue 120](https://github.com/snapetech-org/slskdN/issues/120) · [Issue 352](https://github.com/snapetech-org/slskdN/issues/352) · [`docs/transfer-operations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/transfer-operations.md)

- [ ] Open · F50

### F51

**Concurrent scans and idle resource use need a baseline** · P2 · Verify behavior

Historical cases include scan loops, cache crashes, excessive connections and long-open UI freezes. These are related workload tests, not proof of one current bug.

**Work and acceptance** — Run empty, typical and large synthetic libraries. Measure startup, scan, idle and active transfers with optional features on and off. Set regression limits for peak RAM, CPU, connections and UI response.

**Evidence** — [Issue 193](https://github.com/snapetech-org/slskdN/issues/193) · [Issue 199](https://github.com/snapetech-org/slskdN/issues/199) · [Issue 70](https://github.com/snapetech-org/slskdN/issues/70) · [Issue 35](https://github.com/snapetech-org/slskdN/issues/35) · [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs)

- [ ] Open · F51

### F52

**Rescue and multi-source claims require separate proof** · P2 · Verify behavior

The inventory separates automatic source replacement from experimental swarm downloads. A normal matched transfer does not establish either behavior.

**Work and acceptance** — Test stalled, mismatched and withdrawn sources with controlled fixtures. Preserve partial data, avoid duplicates and demonstrate safe fallback. Report which method actually completed each file.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/multipart-downloads.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/multipart-downloads.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs)

- [ ] Open · F52

### F53

**Resolve the open Wishlist request once** · P2 · Improvement

At audit time the only open issue asked for per-item search cooldown. PR 464 targeted it. Issue 437 concerns separate fallback behavior.

**Work and acceptance** — Review the existing contribution. Test persistence, default compatibility, scheduler restart, manual override and combined fallback searches. Publish a single decision and credit the contributor.

**Evidence** — [Issue 463](https://github.com/snapetech-org/slskdN/issues/463) · [PR 464](https://github.com/snapetech-org/slskdN/pull/464) · [Issue 437](https://github.com/snapetech-org/slskdN/issues/437)

- [ ] Open · F53


## W07

**Package qualification and rollback** · [Execution steps](slskdn-remediation-plan.md#w07)

### F06

**Smoke workflow is disabled** · P1 · Confirmed gap

The GitHub package-smoke job has a literal false condition. Its README points to internal GitLab execution. No current external installation receipts were established here.

**Work and acceptance** — Run isolated smoke jobs on release candidates and again on public packages. Publish evidence by version, channel, architecture and test depth. Mark unverified channels clearly.

**Evidence** — [`.github/workflows/package-smoke-disabled.yml#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/package-smoke-disabled.yml#L24) · [`packaging/smoke/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/README.md)

- [ ] In progress — a manual public package-smoke workflow replaces the disabled workflow; no published package run has completed · F06

### F07

**Metadata checks can end with “passed”** · P1 · Confirmed gap

The package driver labels Synology, Proxmox and Unraid metadata-only, Flatpak builds the manifest, and binary startup can be skipped. It still prints a common success result.

**Work and acceptance** — Separate metadata, build, install, first login, upgrade, transfer and uninstall outcomes. Require the appropriate completed stage before advertising a supported install.

**Evidence** — [`packaging/smoke/package-smoke#L188`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L188) · [`packaging/smoke/package-smoke#L353`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L353)

- [ ] In progress — smoke output distinguishes metadata, build, container startup and readiness depth. The new FreeBSD 15.2 amd64 workflow built and smoke-started the .NET 11 managed app successfully in hosted run [#1](https://github.com/snapetech-org/slskdN/actions/runs/52677333173); its short-retention artifact is not a public release asset. Other public package receipts remain pending · F07

### F08

**Stale channels and inconsistent pins** · P1 · Confirmed gap

StartOS instructions and Co-op Cloud reference .325, Cloudron builds on .359, TrueNAS selects latest over the chart appVersion, and Unraid uses latest. Those are repository pins. External availability is unverified.

**Work and acceptance** — Generate a channel manifest with version, digest, maintainer and last verified date. Test a pinned rollback. Clearly opt users into floating tags.

**Evidence** — [`packaging/startos/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/startos/README.md) · [`packaging/coop-cloud/slskdn/compose.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/coop-cloud/slskdn/compose.yml) · [`packaging/cloudron/Dockerfile`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/cloudron/Dockerfile) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`packaging/unraid/slskdn.xml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/unraid/slskdn.xml)

- [ ] In progress — repository pins now point to the latest observed stable release `.362`; a dated digest and channel qualification report is pending · F08

### F10

**Upgrade rollback covers more than binaries** · P1 · Verify behavior

The Linux installer retains previous binaries, then handles VPN units, directories, config ownership and service registration. The database migration guide has separate recovery steps. A single complete rollback was not demonstrated.

**Work and acceptance** — Fault-test interruption after each stage on disposable hosts. Restore service, previous version, owner and mode, database, shares and credentials together, then verify a transfer.

**Evidence** — [`packaging/linux/install-from-release.sh#L391`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L391) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md) · [`scripts/test-linux-installer-safety.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-linux-installer-safety.sh)

- [ ] Open · F10

### F18

**Health evidence is weak** · P2 · Confirmed gap

Docker permits a 60-minute startup grace period. The package smoke defaults to / while the daemon exposes /health. Web document availability alone says little about login, sharing or stalled workers.

**Work and acceptance** — Measure cold starts on large libraries. Split liveness, readiness and background progress. Detect a dead process promptly without treating loss of an external service as process failure.

**Evidence** — [`Dockerfile#L103`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L103) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401)

- [ ] In progress — anonymous `/health/live` and `/health/ready` routes are used by probes and smoke config; cold-start and large-library measurements remain · F18

### F19

**Flatpak needs native qualification** · P2 · Verify behavior

The launcher and pinned executable were exercised in temporary profiles. A native install, sandbox permissions, translated Downloads folder, user overrides and migration between IDs remain unverified.

**Work and acceptance** — On a real Flatpak host install, restart, migrate, complete a transfer, and verify an expendable library file remains immutable. Check both legacy and fresh overrides.

**Evidence** — [`packaging/flatpak/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/README.md) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml) · [`scripts/test-flatpak-launcher.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-flatpak-launcher.sh)

- [ ] Open · F19

### F20

**Simplify Linux runtime requirements** · P2 · Improvement

The release includes .NET and ASP.NET Core. The script also provisions a system runtime and starts the DLL via dotnet. Flatpak already eliminated a redundant runtime copy.

**Work and acceptance** — Measure a self-contained launch on supported distros and document the chosen servicing model. Remove extra package sources only after confirming upgrades and patch responsibility.

**Evidence** — [`packaging/linux/install-from-release.sh#L195`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L195) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml)

- [ ] Open · F20

### F21

**Asset matrix and package smoke disagree** · P2 · Confirmed gap

Current release assets include six ZIPs but no standalone DEB or RPM. The smoke driver looks for those files on the GitHub release. Its default archive selectors name x64 builds.

**Work and acceptance** — Separate repository installs from GitHub assets. Resolve the requested OS and architecture and fail clearly when a channel has no artifact. Validate ARM64, musl and both macOS variants.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`packaging/smoke/package-smoke#L225`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L225)

- [ ] Open · F21

### F22

**Expose artifact origin and component inventory** · P2 · Improvement

GitHub lists SHA-256 digests and a checksum file. The latest asset list shows no standalone SBOM or detached signatures. Registry-specific attestations were not assessed.

**Work and acceptance** — Link per-artifact provenance, SBOM, platform signing status and verification commands. Check that each digest identifies the tested build before promotion.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545) · [Build provenance](https://docs.github.com/en/actions/concepts/security/artifact-attestations)

- [ ] Open · F22

### F70

**Independent verification is difficult for users** · P2 · Improvement

The repository has multiple workflows, check scripts and status documents. A reader must reconstruct the evidence behind each release and feature manually.

**Work and acceptance** — Ship a small machine-readable verification manifest and human summary linking source SHA, artifacts, supported platforms, skipped tests, rollback and known limitations. Include reproducible local commands.

**Evidence** — [`docs/dev/release-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/release-checklist.md) · [`.github/workflows/build-on-tag.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml)

- [ ] Open · F70

### F76

**Make attribution auditable across releases** · P2 · Improvement

The project retains attribution and contributor rules. Issue 221 raised licensing and notice questions. A maintainer reply or closure alone cannot establish the contents of every distributed artifact.

**Work and acceptance** — Generate an inventory of upstream revisions, vendored patches, licenses and notices. Check extracted ZIPs, images, About and source links against it. Keep a dated record for each release.

**Evidence** — [Issue 221](https://github.com/snapetech-org/slskdN/issues/221) · [`NOTICE`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/NOTICE) · [`CONTRIBUTING.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/CONTRIBUTING.md) · [`docs/slsknet-runtime-sync.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/slsknet-runtime-sync.md)

- [ ] Open · F76


## W08

**Core experience and accessibility** · [Execution steps](slskdn-remediation-plan.md#w08)

### F77

**The language coverage page disagrees with itself** · P2 · Confirmed gap

It leads with 34 languages but later describes twelve catalogs and an older support scope. New translations are explicitly machine-drafted. Catalog key parity is a separate quality measure.

**Work and acceptance** — Generate the current language and key count from the shipping catalogs. Label human review status and publish a screenshot matrix for long strings, plurals and RTL on narrow screens.

**Evidence** — [`docs/localization-roadmap.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/localization-roadmap.md) · [`src/web/src/lib/interfaceLocaleCoverage.test.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/interfaceLocaleCoverage.test.js)

- [ ] In progress — the roadmap now reports 34 languages, 33 non-English catalogs and 5,740 source keys; the locale coverage test passes, including the new first-login help string. Native-speaker review and long-string/plural/RTL screenshot coverage remain · F77

### F78

**Give the core workflow a clear starting point** · P2 · Improvement

Navigation includes Discovery Graph, Playlist Intake, Lidarr, Solid and other optional tools. Their presence is a product choice. The current inventory puts most extensions in the experimental category.

**Work and acceptance** — Offer a reversible core navigation view with Search, Browse, Transfers, Messages and Settings. Keep existing services and public discovery unchanged when only hiding navigation. Measure first successful transfer and task completion.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md)

- [ ] Open · F78

### F79

**Build a first-run checklist before the dashboard** · P2 · Improvement

Setup health already covers useful connection and share checks. It is reached through System Info. Login, password source, DHT posture, writable downloads and optional library access span different surfaces.

**Work and acceptance** — Show the same checks on first use with safe destinations and a clear skip action. Verify a new operator can set credentials, inspect visibility and download without sharing an existing library.

**Evidence** — [`src/web/src/components/System/Info/SetupHealthCheckModal.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SetupHealthCheckModal.jsx) · [`src/web/src/lib/setupHealthCheck.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js) · [`docs/design/setup-experience-contract.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/design/setup-experience-contract.md)

- [ ] Open · F79

### F80

**Use current, purpose-driven screenshots** · P2 · Improvement

The main README is largely text and links. A claim about visual taste cannot be scored from source. No live visual usability study was performed in this pass.

**Work and acceptance** — Publish version-stamped screenshots of ordinary search, peer browse, queues, messages and settings at desktop and mobile widths using synthetic data. Separate optional experiments. Track task success with new users.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`scripts/live-ui-audit.mjs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/live-ui-audit.mjs) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F80

### F81

**Keyboard and assistive technology coverage is uneven** · P2 · Verify behavior

Primary navigation implements Enter and Space handling, and a 320px policy test exists. Those do not establish end-to-end focus order, return focus, announcements or screen reader behavior.

**Work and acceptance** — Test login, disclosure, search, cancellation, dialogs and DHT toggles with keyboard, zoom, high contrast and a screen reader. Include RTL and verify focus after reconnect.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx#L90`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx#L90) · [`src/web/e2e/ui-regressions.spec.ts#L1529`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts#L1529) · [`scripts/test-player-screen-reader.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-player-screen-reader.sh)

- [ ] Open · F81

### F82

**Reduce ambiguous labels and acronyms** · P3 · Improvement

README has to disambiguate two meanings of MCP. DHT, mesh, pods, federation and swarm names describe different services with different effects.

**Work and acceptance** — Use a plain-language explanation on first use, show which data each feature exchanges and give a direct link to its actual control. Check terminology across the UI, docs and packages.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F82


## W09

**Support and maintainability** · [Execution steps](slskdn-remediation-plan.md#w09)

### F54

**Close the loop on repeated issue reports** · P2 · Confirmed gap

The final response on 201 is from the reporter and reports failure. Issue 318 offers a prediction. Issue 458 states resolution without naming a version. Issue 336 later adds stronger verification.

**Work and acceptance** — Use one evidence entry with reported symptoms, affected version, failing scenario, fixed commit, shipped version, test result and limits. Distinguish reporter confirmation from maintainer reproduction.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [Issue 318](https://github.com/snapetech-org/slskdN/issues/318) · [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 336](https://github.com/snapetech-org/slskdN/issues/336) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F54

### F55

**Make support automation accountable** · P2 · Improvement

The existing bug form captures version, environment, symptoms and reproduction. It does not enforce elapsed time, last known good build or a verifiable outcome on closure.

**Work and acceptance** — Offer conditional fields for intermittent problems and a public-safe diagnostic summary. Consolidate automated replies, identify automated checks and require human review after one failed retest.

**Evidence** — [`.github/ISSUE_TEMPLATE/01-bug-report.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/01-bug-report.yml) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 201](https://github.com/snapetech-org/slskdN/issues/201)

- [ ] Open · F55

### F66

**Bug ledger status needs reconciliation** · P2 · Confirmed gap

Of 340 historical records, 329 say Verified, 10 Accepted and one Fixed. Six Accepted entries are rated High. Several represent ongoing guardrails whose scripts already pass.

**Work and acceptance** — Assign an owner and evidence date to the 11 residual rows. Move ongoing controls to a checks registry. Reproduce any open defect before assigning risk. Do not count all 340 as current bugs.

**Evidence** — [`docs/dev/bug-burndown-ledger.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bug-burndown-ledger.md) · [`scripts/check-remediation-baseline.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/check-remediation-baseline.sh)

- [ ] Open · F66

### F67

**Feature inventory is behind the test suite** · P2 · Confirmed gap

48 of 63 rows say unknown in Tests and five more say none/unknown. Some have test files, including auto-replace and share handling. Five rows are marked stable, including analyzer suppressions.

**Work and acceptance** — Replace placeholders with test paths, last run, actual platform and sign-off date. Move engineering controls out of user-feature counts. Require evidence for each stable claim.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs) · [`docs/status.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/status.md)

- [ ] Open · F67

### F69

**Large files concentrate unrelated responsibilities** · P3 · Improvement

24 backend and 22 UI source-tree files exceed 1,000 lines using the measured extensions. HashDbService is 6,243 lines and PlayerBar is 4,603. Size is a review signal only.

**Work and acceptance** — Extract bounded units when touching those paths. Start with policy serialization, transfer state and player lifecycle. Preserve characterization tests and compare startup, memory and bundle size.

**Evidence** — [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs) · [`src/web/src/components/Player/PlayerBar.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/Player/PlayerBar.jsx) · [`src/web/src/components/System/AdminPolicies/index.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx)

- [ ] Open · F69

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

- [ ] Open · F83

### F84

**Measure release confidence over time** · P3 · Improvement

Commit volume, user taste and bot attribution are poor substitutes for actual reliability metrics. The public tracker has 100 closed issues, 12 with zero comments, including items that may be linked to PRs.

**Work and acceptance** — Publish regression escapes, repeat reports, time to verified resolution, successful upgrades, channel lag and unverified closures. Separate feature requests from bugs. Link records to versions and checks.

**Evidence** — [Issues](https://github.com/snapetech-org/slskdN/issues?q=is%3Aissue+is%3Aclosed) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F84


## W10

**Release and channel verification** · [Execution steps](slskdn-remediation-plan.md#w10)

### F57

**Normal release-note validation still needs a version section** · P1 · Confirmed gap

The warning is in Unreleased and a new append-only fragment. The validator requires a dated version heading. The latest heading is still .362. This is expected before preparing a release.

**Work and acceptance** — At release preparation, move the relevant bullets, deduplicate overlapping security notes and validate the actual tag. Inspect GitHub, Discord and the Matrix link. Confirm the published announcement separately.

**Evidence** — [`docs/CHANGELOG.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md) · [`scripts/validate-release-notes.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/validate-release-notes.sh) · [`scripts/release_notes.py`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/release_notes.py) · [`.github/workflows/build-on-tag.yml#L551`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L551)

- [ ] In progress — the password change is announced in Unreleased; versioned release notes and external announcement are release-time work · F57

### F01

**Stable is behind the hardening** · P1 · Confirmed gap

The audited GitHub release was .362. Its source still supplies the shared Web UI fallback and listens for HTTPS on all interfaces when enabled. Main has the replacements. There are 21 intervening commits touching 176 files.

**Work and acceptance** — Qualify a corrected build. Test an upgrade from .362 with blank, legacy and custom credentials, an integration and a loopback bind. Publish a per-channel rollout table before claiming users are protected.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [Released login](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Core/Options.cs#L3616) · [Released HTTPS](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Bootstrap/WebHostConfigurationExtensions.cs#L75) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] Open · F01- [ ] In progress — runs [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) and [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) both passed install/package checks, 660 backend tests (0 failed or skipped), 55 Web tests, dependency audits and all container scans. #118 exposed a hidden-checkbox click failure; #119 fixed that and reached restart, then showed the test runner cannot rely on in-process application restart to restore the listener. Run [#120](https://github.com/snapetech-org/slskdN/actions/runs/52707927233) passed the same non-browser gates; the 15-second health retry correctly recorded that the process did not rebind after the application restart endpoint. The test now verifies the saved YAML policy and restarts the harness process with that persisted policy before checking live DHT mode and transfers. Exact-SHA browser rerun pending · F41
### Not established in this pass

- The backend unit suite cannot run locally because the `dotnet` CLI is not
  installed. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`;
  container recreation and stored-integration behavior still need coverage.
  F35's isolated DHT validation and invalid-port tests passed in runs #95 and
  #97; fresh-install runtime evidence remains. F36's dedicated DHT save action
  and incomplete-draft UI regression passed the hosted Web UI stage in #97. The
  repeated live System Info reconnect journey passed in #97; duration-matched,
  reverse-proxy and reporter-environment verification remain for F44.
  F28's corrected smoke script passed in hosted run #100. It verifies existing
  JWT survival through password change, old/new password behavior, explicit
  logout revocation and invalidation on restart. Multi-tab/OIDC recovery and
  API-key boundary coverage remain. An earlier local restore attempt was
  stopped by approval review after it tried a cloud metadata endpoint.
- The full CI dispatch, dedicated private E2E lane, native Windows smoke,
  release notes and per-channel package smoke have not been run for the current
  candidate. The test reporter has now been exercised by run #102; its first
  result retained 656 passed tests and zero skipped tests.
- The local production Web build did not complete: this checkout's pnpm links
  resolve CSS packages under `/tmp/slskqa`, and the existing Vite Less path
  guard rejects imports outside the repository. Offline relinking could not
  proceed because the local pnpm store lacks the `math-intrinsics@1.1.0`
  tarball. The latest focused test attempt also hit `ENOSPC` while pnpm tried
  to restore dependencies; a normal hosted-runner build/test is required.
- The full remediation baseline did not complete in this pass. Checks before
  `check-slsknet-runtime-sync.sh` passed; that check stopped when its Git fetch
  hit the environment's self-signed certificate chain. Checks after it were
  not run by that command.
- No Kubernetes server-side dry-run, package installation, public package
  smoke run, multi-host exposure check, live two-peer transfer, or five-day DHT
  soak was performed.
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

## Find a task by priority

**P1** — [F01](#f01) · [F02](#f02) · [F03](#f03) · [F04](#f04) · [F05](#f05) · [F06](#f06) · [F07](#f07) · [F08](#f08) · [F09](#f09) · [F10](#f10) · [F11](#f11) · [F12](#f12) · [F13](#f13) · [F14](#f14) · [F15](#f15) · [F23](#f23) · [F24](#f24) · [F25](#f25) · [F26](#f26) · [F27](#f27) · [F28](#f28) · [F31](#f31) · [F35](#f35) · [F36](#f36) · [F37](#f37) · [F41](#f41) · [F42](#f42) · [F44](#f44) · [F45](#f45) · [F47](#f47) · [F48](#f48) · [F56](#f56) · [F57](#f57) · [F58](#f58) · [F71](#f71)

**P2** — [F16](#f16) · [F17](#f17) · [F18](#f18) · [F19](#f19) · [F20](#f20) · [F21](#f21) · [F22](#f22) · [F29](#f29) · [F30](#f30) · [F32](#f32) · [F33](#f33) · [F34](#f34) · [F38](#f38) · [F39](#f39) · [F40](#f40) · [F43](#f43) · [F46](#f46) · [F49](#f49) · [F50](#f50) · [F51](#f51) · [F52](#f52) · [F53](#f53) · [F54](#f54) · [F55](#f55) · [F59](#f59) · [F60](#f60) · [F61](#f61) · [F62](#f62) · [F63](#f63) · [F64](#f64) · [F65](#f65) · [F66](#f66) · [F67](#f67) · [F68](#f68) · [F70](#f70) · [F72](#f72) · [F73](#f73) · [F74](#f74) · [F75](#f75) · [F76](#f76) · [F77](#f77) · [F78](#f78) · [F79](#f79) · [F80](#f80) · [F81](#f81)

**P3** — [F69](#f69) · [F82](#f82) · [F83](#f83) · [F84](#f84)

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

- [ ] Open — the event/coverage matrix is documented, but exact-commit full CI, versioned notes and per-channel package evidence have not run · F56

### F59

**Direct-main work is hard to trace between releases** · P2 · Confirmed gap

The branch API reported main as unprotected. The Nov 30–Dec 29 sample has 109 reachable commits and 11 merges. The recent security commit spans 85 files. Merge count alone cannot identify every direct push.

**Work and acceptance** — Keep direct main. Group changes by concern with an issue or rationale, tests, migration impact and revert steps. Enforce checks at promotion and consider protecting against deletion and force pushes while allowing normal updates.

**Evidence** — [Main](https://api.github.com/repos/snapetech-org/slskdN/branches/main) · [85-file commit](https://github.com/snapetech-org/slskdN/commit/6bda2a346d1ebf19c9b9ee3873f13c83842566cd) · [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/)

- [ ] Open · F59

### F60

**Skipped or canceled checks create evidence gaps** · P2 · Confirmed gap

15 commit subjects in the sample contain skip ci, including release metadata and an album/mixtape merge. The main security workflow cancels superseded runs. This does not establish that any particular release lacked tests.

**Work and acceptance** — Generate a release-range report linking the verified final tree and showing which changes missed independent checks. Limit skip markers to explicitly recognized mechanical updates.

**Evidence** — [Commit history](https://github.com/snapetech-org/slskdN/commits/22054faf9dc6fcf3bfd429fca105556b9f78e33f/) · [`.github/workflows/security-audit.yml#L15`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml#L15)

- [ ] Open · F60

### F61

**Fork validation depends on a named maintainer** · P2 · Confirmed gap

The fork validation workflow requires a maintainer-applied action label and a pool label. The reusable workflow is restricted to an isolated public-fork JIT pool; the caller previously advertised `pool:public`, which did not select a public runner. The checkout also used the PR merge ref instead of naming the exact head SHA.

**Work and acceptance** — Document how contributors get validation, use an authorized maintainer role for manual approvals and verify the tested SHA after updates. Preserve isolation and read-only permissions.

**Evidence** — [`.github/workflows/public-fork-pr.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/public-fork-pr.yml) · [`.github/workflows/security-audit.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/security-audit.yml)

- [ ] In progress — the caller requires `action:ci` plus the existing `pool:hybrid` label and accurately describes the isolated JIT runner. It pins the updated reusable workflow, which checks out `github.event.pull_request.head.sha`, verifies `HEAD` and records the SHA in the summary. Static policy and workflow syntax checks pass; a labeled fork run must confirm the summary · F61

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

- [ ] In progress — migration, lifecycle and alias regressions are in the trusted selection. Run #102 on `44f68c2057f8fd13e256532fb489810cfbe2309c` passed 656 backend tests with zero skips and retained TRX artifact [18209961824](https://github.com/snapetech-org/slskdN/actions/runs/52675868035/artifacts/18209961824); Web UI and all three reconnect journey cases passed. The [coverage matrix](ci-coverage-matrix.md) and count/skip gate are now verified on that SHA. Full CI and broader regression selection remain · F63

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

- [ ] In progress — the stale warning-clean statement is corrected; a fresh analyzer baseline and changed-code warning gate remain · F65


## W02

**Safer installs and private diagnostics** · [Execution steps](slskdn-remediation-plan.md#w02)

### F02

**Catalog exposes an older admin interface** · P1 · Confirmed gap

The catalog calls .325 current, binds the daemon to all interfaces, publishes 5030 without a host address and supplies no unique Web UI password. The pinned version predates generated credentials. Internet reachability depends on the host.

**Work and acceptance** — Require a unique secret or controlled bootstrap and bind the host port to loopback by default. Test the published interface from a separate test host and verify the peer ports independently.

**Evidence** — [`packaging/catalogs/compose.yaml#L3`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/compose.yaml#L3) · [`packaging/catalogs/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/catalogs/README.md) · [Issue 325](https://github.com/snapetech-org/slskdN/issues/325) · [Docker ports](https://docs.docker.com/engine/network/port-publishing/)

- [ ] In progress — Compose now requires a unique `SLSKD_PASSWORD`, binds the Web UI to loopback and keeps TCP/UDP peer ports separate; a separate-host exposure test is pending · F02

### F09

**Upstream installation collision remains possible** · P1 · Confirmed gap

The README fetches the latest published Linux installer. The .362 script stops slskd and lacks the new migration guard. Main still intentionally shares the upstream unit and paths. Debian and RPM declare conflicts.

**Work and acceptance** — Offer an isolated trial installation and preview the exact service, account and paths affected. Test upstream present, migrated, clean and canceled installations. Put the warning beside every installer command.

**Evidence** — [`README.md#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L42) · [Released installer](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/packaging/linux/install-from-release.sh#L319) · [`packaging/linux/install-from-release.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh) · [`packaging/debian/control`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/debian/control) · [`packaging/rpm/slskdn.spec`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/rpm/slskdn.spec)

- [ ] In progress — the Linux release installer now has a no-write `--preview` and `--isolated-trial` profile with a separate `slskdn-trial.service`, account, config/data paths, loopback Web UI on 5032 and Soulseek/shared DHT on 50310. Trial mode skips the system-wide VPN helper; README, Proxmox and AUR docs now state the replacement/conflict behavior beside install instructions. `bash scripts/check-linux-installer-safety.sh` passes, including invalid-name/port rejection, isolated config generation, a simulated upstream unit and an isolated replacement fixture that stops only the trial unit. runs #107 and #108 passed package-integrity checks after the AUR checksum correction. Full clean-host install, interrupted-install recovery and a release containing this installer remain · F09

### F11

**Installer trust instructions are incomplete** · P1 · Confirmed gap

README asks users to verify the installer but the command block goes directly from download to sudo. The script checks the archive, which happens after the installer itself starts.

**Work and acceptance** — Show an exact pinned-version installer verification sequence before sudo. Distribute signed provenance or an independently verifiable release manifest. Test a mismatched checksum stops execution.

**Evidence** — [`README.md#L49`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md#L49) · [`packaging/linux/install-from-release.sh#L147`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L147) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545)

- [ ] In progress — installer instructions verify provenance and checksums, and the next release workflow emits attestations; `.362` is not retroactively attested and mismatch execution is not yet evidenced · F11

### F12

**APT trust differs across install branches** · P1 · Confirmed gap

One Linux path places a Microsoft key in trusted.gpg.d without a per-source signed-by restriction. The Ubuntu backports branch checks the fingerprint and uses a scoped keyring.

**Work and acceptance** — Apply a verified, scoped keyring to both branches. Test upgrades on supported distributions and preserve unrelated administrator-managed repository settings.

**Evidence** — [`packaging/linux/install-from-release.sh#L213`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L213)

- [ ] In progress — both Microsoft key paths are fingerprint-checked and scoped to `signed-by`; installer safety tests cover source behavior, while fresh distro upgrade qualification remains · F12

### F13

**Ubuntu instructions disagree** · P1 · Confirmed gap

Getting Started names ppa:snapetech/slskdn while the smoke configuration names ppa:keefshape/slskdn. A successful smoke against one would not establish the other works.

**Work and acceptance** — Verify the published owner and signing identity. Use one source of truth for the website, documentation, smoke and release jobs. Install from that source in a fresh test image.

**Evidence** — [`docs/getting-started.md#L50`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L50) · [`packaging/smoke/project.env#L18`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env#L18)

- [ ] In progress — docs and smoke metadata use one PPA source; fresh-image install and live signing identity verification remain · F13

### F14

**Manual archive instructions name the wrong launcher** · P1 · Confirmed gap

Getting Started says ./slskdn and slskdn.exe. The project, Linux archive and package smoke use slskd. The release job zips the publish output without a launcher rename.

**Work and acceptance** — Read archive entries from all six downloads, document exact case-sensitive launch commands per platform, and run each with --version in package smoke.

**Evidence** — [`docs/getting-started.md#L119`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#L119) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`src/slskd/slskd.csproj`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/slskd.csproj)

- [ ] In progress — the release matrix now verifies each of six archives contains its exact-case `slskd`/`slskd.exe` launcher and that the executable reports the expected version before upload; hosted release-pipeline evidence remains · F14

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

- [ ] In progress — the security guide now describes implemented controls and non-goals; config drift validation passes, while runtime proof for every claimed control remains · F24

### F25

**Package privacy promises exceed the product guarantee** · P1 · Confirmed gap

Homebrew, Synology and TrueNAS copy advertises anonymous transports or enhanced anonymity. The security non-goals explicitly exclude end-to-end anonymity, and public DHT is on by default.

**Work and acceptance** — Describe each transport, exact traffic covered, dependencies and remaining disclosure. Apply the same copy review to package help, installer output and questions as to the main README.

**Evidence** — [`packaging/homebrew/README.md#L57`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/homebrew/README.md#L57) · [`packaging/synology-spk/scripts/postinst#L183`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L183) · [`packaging/truenas-scale/charts/slskdn/README.md#L63`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/README.md#L63) · [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md)

- [ ] In progress — obsolete Tor, I2P, privacy-layer and obfuscated-transport setup pages were withdrawn. The remaining 2025 Phase 12 and April hardening documents are labeled historical; package descriptions now identify the SnapeTech fork, and Synology translations no longer claim a private decentralized network. Installer prompts and external store listings still need review · F25

### F34

**Security intake lacks a single discoverable policy** · P2 · Confirmed gap

The issue template links private reporting. No standard SECURITY.md appears in the checkout. Logging guidance and historical key-rotation notes serve different purposes.

**Work and acceptance** — Add supported versions, private reporting route, response process and remediation publication policy. Verify the private form is enabled. Link prior incident closure evidence without reproducing secrets.

**Evidence** — [`.github/ISSUE_TEMPLATE/config.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/config.yml) · [`docs/SECURITY-GUIDELINES.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY-GUIDELINES.md) · [`docs/SECURITY_KEY_ROTATION.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/SECURITY_KEY_ROTATION.md)

- [ ] In progress — `SECURITY.md` and a scan policy are present, and the contributor copyright terms were corrected; GitHub private reporting availability and response handling remain unverified · F34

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

- [ ] In progress — publisher/fork identity and support wording were corrected across core docs and several manifests; Cloudron raw links now target the canonical repository; every install channel still needs a final copy sweep · F75


## W03

**Credentials and collection permissions** · [Execution steps](slskdn-remediation-plan.md#w03)

### F26

**Users can reach login with no recovery directions** · P1 · Confirmed gap

The login form provides inputs and API errors without a pointer to the per-start password location. Debian and Linux completion text points to the Web UI without explaining the new credential.

**Work and acceptance** — Show static first-login help without revealing any live secret or local server path. Cover Docker, native service and Flatpak. Test a first-time user can sign in with only the installer output.

**Evidence** — [`src/web/src/components/LoginForm.jsx#L133`](https://github.com/snapetech-org/slskdN/blob/main/src/web/src/components/LoginForm.jsx) · [`packaging/debian/postinst`](https://github.com/snapetech-org/slskdN/blob/main/packaging/debian/postinst) · [`packaging/linux/install-from-release.sh#L410`](https://github.com/snapetech-org/slskdN/blob/main/packaging/linux/install-from-release.sh) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md)

- [ ] In progress — the login screen now links to the public first-run guide without exposing a secret or filesystem path. Docker/native recovery steps are in `docs/getting-started.md`; Flatpak password-file guidance is linked there. Linux, Debian and Proxmox completion output now explains password setup before service start and points to recovery help. The 8-test LoginForm/locale run and ESLint passed; an actual fresh-install sign-in using only installer output remains pending · F26

### F27

**Configuration precedence can surprise upgrades** · P1 · Verify behavior

YAML loads after environment variables. A pre-existing legacy YAML value can mask SLSKD_PASSWORD. The live login test changes the environment with no competing YAML password.

**Work and acceptance** — Add a non-secret source indicator and mixed-source tests for Docker recreation, CLI override, empty values, old YAML and stored integrations. Warn if a supplied password is being overridden.

**Evidence** — [`src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Configuration/SlskdConfigurationBuilderExtensions.cs#L53) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] In progress — startup identifies the effective Web UI password source without logging its value and warns when multiple providers supply one. Security/configuration docs state the real precedence. Hosted run #97 selected and passed `WebPasswordConfigurationSourceTests`, including empty environment/YAML fallback. Container recreation and stored-integration behavior still need coverage · F27

### F28

**Existing credentials and sessions need lifecycle evidence** · P1 · Verify behavior

The daemon login test proves rejection of the old password and acceptance of the new one. It does not reuse a prior authenticated token after rotation or exercise OIDC and API-key clients.

**Work and acceptance** — Define the intended session policy for password change, restart, revocation and OIDC recovery. Test those boundaries with existing sessions, browser tabs and integrations.

**Evidence** — [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh) · [`src/slskd/Core/Security/SecurityService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/SecurityService.cs) · [`docs/oidc-authentication.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/oidc-authentication.md)

- [ ] In progress — docs now match the code: one-hour JWT default, 32–255-character signing key, password changes affect new sign-ins, logout revokes the current JWT, signing-key rotation plus restart invalidates JWT sessions, and API keys remain independent. Hosted run #100 passed the daemon smoke checks for existing JWT survival through password change, old-password rejection/new-password acceptance, logout revocation and invalidation after restart. Multi-tab/OIDC recovery and API-key boundary behavior still need runtime tests · F28

### F29

**An expired bootstrap file can remain** · P2 · Confirmed gap

InitialWebPassword returns early when a real password is configured. It does not retire its previous temporary file there. The old value is rejected in the restart test, but the file can mislead an operator.

**Work and acceptance** — Identify and retire only application-owned stale bootstrap material. Test temporary-to-permanent transition, existing files and restart. Keep credentials out of logs.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L16`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L16) · [`scripts/test-web-login.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-web-login.sh)

- [x] Verified — startup retires the old temporary Web UI password only when its contents match the generated 48-character uppercase-hex format and the path is a regular file. Unknown contents and symlinks are preserved. Hosted run #94 passed the transition, preserved-file and symlink tests · F29

### F30

**Windows and container privacy vary by filesystem** · P2 · Verify behavior

Unix bootstrap creation requests 0600. Windows inherits directory permissions. The container uses umask 0022 and an optional strict directory policy. NAS ACL and bind-mount behavior need separate proof.

**Work and acceptance** — Run a non-owner access matrix against app state, config, temporary credential, backups and logs. Do not alter the ownership of an existing music collection.

**Evidence** — [`src/slskd/Core/Security/InitialWebPassword.cs#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Security/InitialWebPassword.cs#L24) · [`docs/getting-started.md`](https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md) · [`packaging/docker/slskdn-container-start`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/docker/slskdn-container-start) · [`Dockerfile#L112`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L112)

- [ ] Open · F30

### F31

**Collection immutability needs end-to-end proof** · P1 · Verify behavior

Share guards parse aliases and exclusions. The loopback test uses a fixture. Neither fact by itself establishes that every install leaves an existing collection unchanged.

**Work and acceptance** — Run browse, upload, scan, download replacement, cleanup and optional remediation with a read-only synthetic library. Compare paths, hashes and permissions before and after on each supported filesystem.

**Evidence** — [`src/slskd/Shares/SharePathGuard.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Shares/SharePathGuard.cs) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs) · [`scripts/test-core-soulseek-journeys.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-core-soulseek-journeys.sh)

- [ ] In progress — the E2E journey exercises browse, search, download and sender upload with the complete synthetic collection tree read-only, checks source bytes and write bits, restores permissions and compares the full tree snapshot. All three browser journeys passed in run #108. Share scan, upload and cleanup assertions are covered; supported-filesystem and remediation-path qualification remain · F31

### F32

**Separate read access from optional write features** · P2 · Improvement

Remote file management defaults off, but the product also contains file deletion, auto-tagging and library remediation. The inventory labels these workflows experimental.

**Work and acceptance** — Expose read-only status and destination overlap in setup. Offer a dry run and recovery path for deliberate changes. Test a read-only library plus writable incoming and staging folders.

**Evidence** — [`src/slskd/Core/Options.cs#L227`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L227) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/docker-download-permissions.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/docker-download-permissions.md)

- [ ] Open · F32


## W04

**Charts and configuration bindings** · [Execution steps](slskdn-remediation-plan.md#w04)

### F03

**TrueNAS generates invalid Service protocols** · P1 · Confirmed gap

The chart inserts HTTP and HTTPS directly into Service.spec.ports[].protocol. Kubernetes requires TCP, UDP or SCTP there. The default HTTP service alone triggers the mismatch.

**Work and acceptance** — Use TCP and keep application protocols separate. Render default and HTTPS-enabled variants and pass Kubernetes server-side dry-run before advertising this chart.

**Evidence** — [`packaging/truenas-scale/charts/slskdn/values.yaml#L19`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml#L19) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml#L12) · [Kubernetes Service](https://kubernetes.io/docs/reference/kubernetes-api/core/service-v1/)

- [ ] In progress — both charts render TCP Service protocols and pass local lint/render checks; Kubernetes server-side validation is pending · F03

### F04

**23 advertised settings need runtime binding checks** · P1 · Verify behavior

Both chart values files list the same 32 SLSKD names. 23 have no matching literal or option attribute in the inspected daemon, Dockerfile or launcher. Mesh, privacy and API switches are among them. Dynamic mappings need a runtime check.

**Work and acceptance** — Bind or remove every unmatched key. Change one value at a time and assert the effective server option and observable behavior. Do not offer a privacy switch without that proof.

**Evidence** — [`packaging/helm/slskdn/values.yaml#L39`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L39) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Common/Configuration/EnvironmentVariableConfigurationSource.cs#L101)

- [ ] In progress — chart environment names now have source binding checks and defaults align with the daemon; effective option behavior in a running deployment remains unverified · F04

### F05

**Credential handling varies by installer** · P1 · Confirmed gap

The Helm guide puts a Soulseek password in a command argument. Both deployment templates write literal environment values. Neither default values file offers a dedicated Web UI secret reference.

**Work and acceptance** — Offer existingSecret and secretKeyRef for both accounts. Verify rendered examples have no literal secret and a clean install has documented Web UI recovery.

**Evidence** — [`packaging/helm/slskdn/README.md#L20`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/README.md#L20) · [`packaging/helm/slskdn/templates/deployment.yaml#L37`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/deployment.yaml#L37) · [`packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/deployment.yaml#L35)

- [ ] In progress — Helm and TrueNAS render Web UI and Soulseek passwords as Secret references; package-wide credential lifecycle checks remain · F05

### F15

**Synology generated config does not match the main examples** · P1 · Verify behavior

The template and installer use soulseek.listen.port and directories.shared. The canonical settings are soulseek.listen_port and shares.directories. Its firewall script expects TCP 2234.

**Work and acceptance** — Generate from the current schema, confirm actual bound addresses and share list, check TCP and UDP separately, and test login after DSM restart. Label unsupported DSM versions.

**Evidence** — [`packaging/synology-spk/scripts/postinst#L42`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/postinst#L42) · [`packaging/synology-spk/conf/slskd.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/conf/slskd.yml) · [`packaging/synology-spk/scripts/common#L133`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/synology-spk/scripts/common#L133) · [`config/slskd.example.yml#L520`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/config/slskd.example.yml#L520)

- [ ] In progress — Synology YAML and TCP/UDP firewall rules use the daemon schema and port 50300; metadata validation passes, while DSM install/upgrade tests remain · F15

### F16

**Peer ports are not exposed by either chart Service** · P2 · Confirmed gap

Both Services publish web ports only. Chart defaults choose 2234 for Soulseek while the main Docker path uses 50300. A custom port can be valid, but incoming peers need a matching route.

**Work and acceptance** — Provide explicit optional TCP and UDP peer services and examples for NAT. Verify configured listener, service, forwarded port and advertised endpoint agree.

**Evidence** — [`packaging/helm/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/templates/service.yaml) · [`packaging/truenas-scale/charts/slskdn/templates/service.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/templates/service.yaml) · [`packaging/helm/slskdn/values.yaml#L52`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/helm/slskdn/values.yaml#L52)

- [ ] In progress — both chart Services expose Soulseek TCP and DHT UDP at 50300 by default, and render checks pass; NAT/advertised endpoint verification remains · F16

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

- [ ] Open · F68


## W05

**DHT and configuration persistence** · [Execution steps](slskdn-remediation-plan.md#w05)

### F35

**Default administrators cannot save the in-app switch** · P1 · Confirmed gap

Public DHT is intentionally on. Remote configuration defaults off, and the Policies save button is disabled in that state. The shortcut and YAML examples help but do not meet the default in-app opt-out goal.

**Work and acceptance** — Keep public discovery on. Provide a narrowly authorized local admin control independent of full YAML editing, with restart guidance. For managed installs, explain which source controls the value. Verify a fresh install can opt out without exposing general config editing.

**Evidence** — [`src/slskd/Core/Options.cs#L219`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L219) · [`src/web/src/components/System/AdminPolicies/index.jsx#L1718`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L1718) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md)

- [ ] In progress — an admin-only, CSRF-filtered DHT route and in-app switches work independently of remote YAML editing. Runs #95 and #97 passed targeted route persistence and invalid-port no-write tests. Run #108 passed all 656 selected backend tests and 54 selected Web tests. Run #111 passed the new exact pending-DHT-policy state assertion and the Network active-versus-configured display regression within 656 backend and 55 Web tests; fresh-install runtime verification remains · F35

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

- [ ] In progress — general policy saves write changed paths only and focused UI tests pass; comments/defaults and restart round-trips still need runtime verification · F37

### F38

**Concurrent edits and alternate key spellings need round trips** · P2 · Verify behavior

The UI reads several DHT aliases, then writes canonical dht keys. It fetches current YAML before saving while using the displayed form as the comparison baseline.

**Work and acceptance** — Test dht, dhtRendezvous and supported casing styles, two tabs, stale forms and external edits. Surface conflicts and preserve the untouched settings.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.jsx#L191`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx#L191) · [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Configuration/YamlConfigurationSourceTests.cs)

- [ ] In progress — the UI fetches current YAML and writes canonical DHT keys; stale-tab conflict and casing/alias round-trip tests remain · F38

### F39

**Exposure notice depends on a running engine** · P2 · Confirmed gap

Network hides its public notice until stats show a running DHT. IsDhtRunning means Ready. The dismissal is stored under one browser-local key. Configuration intent, initial contact and healthy operation are different states.

**Work and acceptance** — Show configured public mode while bootstrapping and when unhealthy. Display saved versus active mode and pending restart. Scope acknowledgment to the node and material settings changes.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L316`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L316) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L180)

- [ ] In progress — the public-mode notice is driven by configured policy rather than DHT readiness, and dismissal is scoped to host/path/configuration. The Network pane now surfaces the daemon's pending-restart state from application state; its test passed in run #108. When the dedicated DHT policy save needs a restart, application state now carries the exact saved values and the Network pane compares them with active DHT status. Backend and UI regression coverage passed in run #111; browser restart/lifecycle and external-configuration reload checks remain. The recurring DHT warning was corrected to describe slskdN rendezvous-key discovery and explicitly state that Soulseek file hashes are not published. · F39

### F40

**LAN-only wording overstates isolation** · P2 · Confirmed gap

The UI says LAN-only DHT is isolated and refers to trusted local peers. Documentation permits other transports and connections to known peers. Public DHT off does not imply total network isolation.

**Work and acceptance** — Rename the message to describe public discovery precisely. List enabled transports, known-peer behavior, STUN and local advertising independently. Verify each displayed state matches the daemon.

**Evidence** — [`src/web/src/components/System/Network/index.jsx#L371`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Network/index.jsx#L371) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] In progress — public DHT and LAN-only wording was narrowed to discovery scope; each other transport and known-peer display still needs behavior verification · F40

### F41

**No browser proof of the complete switch lifecycle on main** · P1 · Verify behavior

The focused policy tests check the YAML change. The three hosted browser scenarios do not toggle public, LAN-only and off on a fresh instance, restart and check the result.

**Work and acceptance** — Add that workflow with controlled test routers and outbound counters. Assert no public bootstrap, lookup or announce in LAN-only and off modes, and successful ordinary transfers in both.

**Evidence** — [`src/web/src/components/System/AdminPolicies/index.test.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.test.jsx) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs)

- [ ] In progress — run [#118](https://github.com/snapetech-org/slskdN/actions/runs/52704559134) on `e5922e3` passed install/package checks, 660 backend tests (0 failed or skipped), 55 Web tests, the security/discovery/reconnect policy step, dependency audits and all three container scans. The DHT browser journey failed on a hidden-checkbox click; one earlier journey passed and two did not run. Run [#119](https://github.com/snapetech-org/slskdN/actions/runs/52706609978) passed the same gates and the visible-label change advanced the DHT journey through policy save, then the helper failed on the expected brief `ECONNREFUSED` while the daemon restarted. The health poll now retries transient socket failures within a 15-second deadline; exact-SHA rerun pending · F41

### F42

**DHT stall fix needs evidence at the reported timescale** · P1 · Verify behavior

Issue 458 describes a 4.6-day stall. Main bounds announcement waits and has a stalled-bootstrap recovery test. The sole issue reply gives no build or duration. The three browser scenarios use a local fixture.

**Work and acceptance** — Run deterministic lost-response and restart tests, then a five-day controlled soak with periodic progress assertions. Record last successful announce, recovery count, sockets and memory. Link results to 209 and 458.

**Evidence** — [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 209](https://github.com/snapetech-org/slskdN/issues/209) · [`src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/DhtRendezvous/DhtRendezvousService.cs#L58) · [`tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs#L101)

- [ ] In progress — existing recovery code and test coverage remain; the selected hosted backend suite passed in run #111, but durable recovery telemetry and the five-day soak are still outstanding · F42

### F43

**Show network behavior at a glance** · P2 · Improvement

Multiple experimental feature gates default true. Individual services have additional requirements. Users cannot infer effective traffic from feature flags alone.

**Work and acceptance** — Add one screen showing configured, active, last contact and disable path for each network service. Offer a reversible Soulseek-only preset based on the documented reduction profile. Preserve the normal public-DHT default.

**Evidence** — [`src/slskd/Core/Options.cs#L1918`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Core/Options.cs#L1918) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F43

### F33

**VPN and proxy coverage needs route-level evidence** · P2 · Verify behavior

VPN agent installation and activation are different steps. The network inventory includes DHT, STUN, mesh, peer traffic and external services with distinct controls.

**Work and acceptance** — Publish which paths each mode covers. Verify IPv4, IPv6, DNS, startup, disconnect, route change and recovery in an isolated lab. Show degraded status when expected routing is absent.

**Evidence** — [`src/slskdN.VpnAgent/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskdN.VpnAgent/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md) · [`tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs)

- [ ] Open · F33

### F73

**Network defaults conflict with policy prose** · P2 · Confirmed gap

The non-goals document says security-sensitive features must be opt-in and defaults should avoid unexpected publication. Runtime docs and the README explicitly describe public DHT as on.

**Work and acceptance** — Describe the intentional exception and exact data involved. Document how to opt out before first launch versus after startup. Carry the notice into all installation channels.

**Evidence** — [`docs/security/security-non-goals.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/security/security-non-goals.md) · [`docs/runtime-feature-gating.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/runtime-feature-gating.md) · [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md)

- [ ] In progress — the security non-goals now names public DHT as a default-on exception and identifies IP/port exposure. README, Docker, package guides and first-party metadata disclose the default and opt-out; the packaging validator checks the identity/disclosure markers, and the changelog announces the Save DHT restart notice. Installer prompts and externally published listing verification remain · F73


## W06

**Connection recovery and transfers** · [Execution steps](slskdn-remediation-plan.md#w06)

### F44

**Issue 201 still reports failures in the reporter's environment** · P1 · Verify behavior

The reporter's final update still described later disconnects and empty System Info. The browser journey now exercises two disconnect/reconnect cycles and checks that System Info updates live before reload. It does not yet match the reported duration, proxy and transfer conditions, or have reporter confirmation.

**Work and acceptance** — Simulate server loss, repeated reconnect, idle tabs, reverse proxy and delayed state while transfers run. Check live status before and after reload and collect a time series. Record build, environment and duration before closing the verification gap.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [`src/web/e2e/core-soulseek-journeys.spec.ts#L400`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts#L400) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] In progress — repeated disconnect/reconnect with live System Info assertions passed the core Soulseek browser journey in run #108 on the exact current source. Duration-matched, reverse-proxy and reporter-environment verification remain · F44

### F45

**UI can report transport connection before login** · P1 · Verify behavior

SystemOverview selects Connected when isConnected is true, before testing isLoggingIn. Setup Health similarly reports connected state. A socket and authenticated Soulseek session can differ.

**Work and acceptance** — Use explicit disconnected, connecting, authenticating, authenticated, stale and retry states. Exercise each with delayed events and prove search readiness matches the displayed status.

**Evidence** — [`src/web/src/components/System/Info/SystemOverview.jsx#L6`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SystemOverview.jsx#L6) · [`src/web/src/lib/setupHealthCheck.js#L105`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js#L105)

- [ ] In progress — overview and setup checks distinguish connecting and authenticated login; stale, retry and delayed-event paths still need end-to-end coverage · F45

### F46

**Blank and stale pages need recovery coverage** · P2 · Verify behavior

Issues 148, 200 and 223 describe browser or System failures. Current overview has fallback text, but a populated component in one successful run does not cover failed initial loads and recovery.

**Work and acceptance** — Test cold cache, stale PWA assets, background tab wake, service restart, lost state events, expired login and a URL prefix. Require useful error text and a recovery path without clearing browser data.

**Evidence** — [Issue 148](https://github.com/snapetech-org/slskdN/issues/148) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 223](https://github.com/snapetech-org/slskdN/issues/223) · [Issue 348](https://github.com/snapetech-org/slskdN/issues/348) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F46

### F47

**Real migration snapshots need a promotion test** · P1 · Verify behavior

Issue 436 concerned an upstream database missing StartOffset after migration. A focused migration test exists. It is outside the main push filter, and a clean database does not prove an in-place upgrade.

**Work and acceptance** — Use sanitized upstream and prior fork snapshots with active history. Verify backup, interrupted restore, second migration, row counts, resume and a working rollback on the packaged build.

**Evidence** — [Issue 436](https://github.com/snapetech-org/slskdN/issues/436) · [`tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/TransferStartOffsetMigrationTests.cs) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md)

- [ ] In progress — migration tests are added to the trusted test selection; restore/test execution and packaged snapshot promotion remain · F47

### F48

**Aliased uploads need the same two-peer test as plain shares** · P1 · Verify behavior

The external patch for 449 and lifecycle tests cover alias resolution. The hosted journey shares a single plain fixture directory. The old bug was specific to aliases and nested exclusions.

**Work and acceptance** — Extend the journey to two aliases, nested exclusions, reindexing and a renamed folder. Verify successful permitted upload, unavailable excluded file and matching bytes on both ends.

**Evidence** — [Issue 449](https://github.com/snapetech-org/slskdN/issues/449) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Shares/ShareServiceLifecycleTests.cs#L255) · [`src/web/e2e/core-soulseek-journeys.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/core-soulseek-journeys.spec.ts)

- [x] Verified — Security audit run [#115](https://github.com/snapetech-org/slskdN/actions/runs/52698005510) on `797078e7da13829730c0b2c3bd7ef32922a0b23e` completed all five jobs. The regression stage passed 660 backend tests (0 failed, 0 skipped), 55 Web tests, and all three browser journeys. The two-peer scenario exercised two aliases, a nested exclusion, a folder rename and share rescan; it confirmed the excluded file stayed out of browse results, downloaded the refreshed permitted file, compared received bytes with the source, and confirmed the sender recorded the exact upload bytes · F48

### F49

**Transfer fairness and recovery need sustained testing** · P2 · Verify behavior

Issue 438 and earlier network reports concern remote queues. A single successful transfer says little about fairness across busy peers.

**Work and acceptance** — Keep one peer remotely queued while another offers data. Assert per-user limits, useful progress, cancellation, retries, slot recovery and no duplicate finished files after restart.

**Evidence** — [Issue 438](https://github.com/snapetech-org/slskdN/issues/438) · [Issue 194](https://github.com/snapetech-org/slskdN/issues/194) · [`tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs)

- [ ] Open · F49

### F50

**Disk and database growth need a long-run budget** · P2 · Verify behavior

Issues 120 and 352 raise database size and transfer retention. Existing indexes and cleanup changes should be measured under realistic churn.

**Work and acceptance** — Replay large queues and search histories. Publish steady-state DB, WAL, cache, memory and I/O growth. Verify cleanup preserves active records and user-selected history.

**Evidence** — [Issue 120](https://github.com/snapetech-org/slskdN/issues/120) · [Issue 352](https://github.com/snapetech-org/slskdN/issues/352) · [`docs/transfer-operations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/transfer-operations.md)

- [ ] Open · F50

### F51

**Concurrent scans and idle resource use need a baseline** · P2 · Verify behavior

Historical cases include scan loops, cache crashes, excessive connections and long-open UI freezes. These are related workload tests, not proof of one current bug.

**Work and acceptance** — Run empty, typical and large synthetic libraries. Measure startup, scan, idle and active transfers with optional features on and off. Set regression limits for peak RAM, CPU, connections and UI response.

**Evidence** — [Issue 193](https://github.com/snapetech-org/slskdN/issues/193) · [Issue 199](https://github.com/snapetech-org/slskdN/issues/199) · [Issue 70](https://github.com/snapetech-org/slskdN/issues/70) · [Issue 35](https://github.com/snapetech-org/slskdN/issues/35) · [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs)

- [ ] Open · F51

### F52

**Rescue and multi-source claims require separate proof** · P2 · Verify behavior

The inventory separates automatic source replacement from experimental swarm downloads. A normal matched transfer does not establish either behavior.

**Work and acceptance** — Test stalled, mismatched and withdrawn sources with controlled fixtures. Preserve partial data, avoid duplicates and demonstrate safe fallback. Report which method actually completed each file.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`docs/multipart-downloads.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/multipart-downloads.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs)

- [ ] Open · F52

### F53

**Resolve the open Wishlist request once** · P2 · Improvement

At audit time the only open issue asked for per-item search cooldown. PR 464 targeted it. Issue 437 concerns separate fallback behavior.

**Work and acceptance** — Review the existing contribution. Test persistence, default compatibility, scheduler restart, manual override and combined fallback searches. Publish a single decision and credit the contributor.

**Evidence** — [Issue 463](https://github.com/snapetech-org/slskdN/issues/463) · [PR 464](https://github.com/snapetech-org/slskdN/pull/464) · [Issue 437](https://github.com/snapetech-org/slskdN/issues/437)

- [ ] Open · F53


## W07

**Package qualification and rollback** · [Execution steps](slskdn-remediation-plan.md#w07)

### F06

**Smoke workflow is disabled** · P1 · Confirmed gap

The GitHub package-smoke job has a literal false condition. Its README points to internal GitLab execution. No current external installation receipts were established here.

**Work and acceptance** — Run isolated smoke jobs on release candidates and again on public packages. Publish evidence by version, channel, architecture and test depth. Mark unverified channels clearly.

**Evidence** — [`.github/workflows/package-smoke-disabled.yml#L24`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/package-smoke-disabled.yml#L24) · [`packaging/smoke/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/README.md)

- [ ] In progress — a manual public package-smoke workflow replaces the disabled workflow; no published package run has completed · F06

### F07

**Metadata checks can end with “passed”** · P1 · Confirmed gap

The package driver labels Synology, Proxmox and Unraid metadata-only, Flatpak builds the manifest, and binary startup can be skipped. It still prints a common success result.

**Work and acceptance** — Separate metadata, build, install, first login, upgrade, transfer and uninstall outcomes. Require the appropriate completed stage before advertising a supported install.

**Evidence** — [`packaging/smoke/package-smoke#L188`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L188) · [`packaging/smoke/package-smoke#L353`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L353)

- [ ] In progress — smoke output distinguishes metadata, build, container startup and readiness depth. The new FreeBSD 15.2 amd64 workflow built and smoke-started the .NET 11 managed app successfully in hosted run [#1](https://github.com/snapetech-org/slskdN/actions/runs/52677333173); its short-retention artifact is not a public release asset. Other public package receipts remain pending · F07

### F08

**Stale channels and inconsistent pins** · P1 · Confirmed gap

StartOS instructions and Co-op Cloud reference .325, Cloudron builds on .359, TrueNAS selects latest over the chart appVersion, and Unraid uses latest. Those are repository pins. External availability is unverified.

**Work and acceptance** — Generate a channel manifest with version, digest, maintainer and last verified date. Test a pinned rollback. Clearly opt users into floating tags.

**Evidence** — [`packaging/startos/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/startos/README.md) · [`packaging/coop-cloud/slskdn/compose.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/coop-cloud/slskdn/compose.yml) · [`packaging/cloudron/Dockerfile`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/cloudron/Dockerfile) · [`packaging/truenas-scale/charts/slskdn/values.yaml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/truenas-scale/charts/slskdn/values.yaml) · [`packaging/unraid/slskdn.xml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/unraid/slskdn.xml)

- [ ] In progress — repository pins now point to the latest observed stable release `.362`; a dated digest and channel qualification report is pending · F08

### F10

**Upgrade rollback covers more than binaries** · P1 · Verify behavior

The Linux installer retains previous binaries, then handles VPN units, directories, config ownership and service registration. The database migration guide has separate recovery steps. A single complete rollback was not demonstrated.

**Work and acceptance** — Fault-test interruption after each stage on disposable hosts. Restore service, previous version, owner and mode, database, shares and credentials together, then verify a transfer.

**Evidence** — [`packaging/linux/install-from-release.sh#L391`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L391) · [`docs/migrations.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/migrations.md) · [`scripts/test-linux-installer-safety.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-linux-installer-safety.sh)

- [ ] Open · F10

### F18

**Health evidence is weak** · P2 · Confirmed gap

Docker permits a 60-minute startup grace period. The package smoke defaults to / while the daemon exposes /health. Web document availability alone says little about login, sharing or stalled workers.

**Work and acceptance** — Measure cold starts on large libraries. Split liveness, readiness and background progress. Detect a dead process promptly without treating loss of an external service as process failure.

**Evidence** — [`Dockerfile#L103`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/Dockerfile#L103) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/Bootstrap/WebApplicationPipelineExtensions.cs#L401)

- [ ] In progress — anonymous `/health/live` and `/health/ready` routes are used by probes and smoke config; cold-start and large-library measurements remain · F18

### F19

**Flatpak needs native qualification** · P2 · Verify behavior

The launcher and pinned executable were exercised in temporary profiles. A native install, sandbox permissions, translated Downloads folder, user overrides and migration between IDs remain unverified.

**Work and acceptance** — On a real Flatpak host install, restart, migrate, complete a transfer, and verify an expendable library file remains immutable. Check both legacy and fresh overrides.

**Evidence** — [`packaging/flatpak/README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/README.md) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml) · [`scripts/test-flatpak-launcher.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-flatpak-launcher.sh)

- [ ] Open · F19

### F20

**Simplify Linux runtime requirements** · P2 · Improvement

The release includes .NET and ASP.NET Core. The script also provisions a system runtime and starts the DLL via dotnet. Flatpak already eliminated a redundant runtime copy.

**Work and acceptance** — Measure a self-contained launch on supported distros and document the chosen servicing model. Remove extra package sources only after confirming upgrades and patch responsibility.

**Evidence** — [`packaging/linux/install-from-release.sh#L195`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/linux/install-from-release.sh#L195) · [`.github/workflows/build-on-tag.yml#L432`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L432) · [`packaging/flatpak/tech.snape.slskdN.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/flatpak/tech.snape.slskdN.yml)

- [ ] Open · F20

### F21

**Asset matrix and package smoke disagree** · P2 · Confirmed gap

Current release assets include six ZIPs but no standalone DEB or RPM. The smoke driver looks for those files on the GitHub release. Its default archive selectors name x64 builds.

**Work and acceptance** — Separate repository installs from GitHub assets. Resolve the requested OS and architecture and fail clearly when a channel has no artifact. Validate ARM64, musl and both macOS variants.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`packaging/smoke/project.env`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/project.env) · [`packaging/smoke/package-smoke#L225`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/packaging/smoke/package-smoke#L225)

- [ ] Open · F21

### F22

**Expose artifact origin and component inventory** · P2 · Improvement

GitHub lists SHA-256 digests and a checksum file. The latest asset list shows no standalone SBOM or detached signatures. Registry-specific attestations were not assessed.

**Work and acceptance** — Link per-artifact provenance, SBOM, platform signing status and verification commands. Check that each digest identifies the tested build before promotion.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [`.github/workflows/build-on-tag.yml#L545`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L545) · [Build provenance](https://docs.github.com/en/actions/concepts/security/artifact-attestations)

- [ ] Open · F22

### F70

**Independent verification is difficult for users** · P2 · Improvement

The repository has multiple workflows, check scripts and status documents. A reader must reconstruct the evidence behind each release and feature manually.

**Work and acceptance** — Ship a small machine-readable verification manifest and human summary linking source SHA, artifacts, supported platforms, skipped tests, rollback and known limitations. Include reproducible local commands.

**Evidence** — [`docs/dev/release-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/release-checklist.md) · [`.github/workflows/build-on-tag.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml)

- [ ] Open · F70

### F76

**Make attribution auditable across releases** · P2 · Improvement

The project retains attribution and contributor rules. Issue 221 raised licensing and notice questions. A maintainer reply or closure alone cannot establish the contents of every distributed artifact.

**Work and acceptance** — Generate an inventory of upstream revisions, vendored patches, licenses and notices. Check extracted ZIPs, images, About and source links against it. Keep a dated record for each release.

**Evidence** — [Issue 221](https://github.com/snapetech-org/slskdN/issues/221) · [`NOTICE`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/NOTICE) · [`CONTRIBUTING.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/CONTRIBUTING.md) · [`docs/slsknet-runtime-sync.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/slsknet-runtime-sync.md)

- [ ] Open · F76


## W08

**Core experience and accessibility** · [Execution steps](slskdn-remediation-plan.md#w08)

### F77

**The language coverage page disagrees with itself** · P2 · Confirmed gap

It leads with 34 languages but later describes twelve catalogs and an older support scope. New translations are explicitly machine-drafted. Catalog key parity is a separate quality measure.

**Work and acceptance** — Generate the current language and key count from the shipping catalogs. Label human review status and publish a screenshot matrix for long strings, plurals and RTL on narrow screens.

**Evidence** — [`docs/localization-roadmap.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/localization-roadmap.md) · [`src/web/src/lib/interfaceLocaleCoverage.test.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/interfaceLocaleCoverage.test.js)

- [ ] In progress — the roadmap now reports 34 languages, 33 non-English catalogs and 5,740 source keys; the locale coverage test passes, including the new first-login help string. Native-speaker review and long-string/plural/RTL screenshot coverage remain · F77

### F78

**Give the core workflow a clear starting point** · P2 · Improvement

Navigation includes Discovery Graph, Playlist Intake, Lidarr, Solid and other optional tools. Their presence is a product choice. The current inventory puts most extensions in the experimental category.

**Work and acceptance** — Offer a reversible core navigation view with Search, Browse, Transfers, Messages and Settings. Keep existing services and public discovery unchanged when only hiding navigation. Measure first successful transfer and task completion.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx) · [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md)

- [ ] Open · F78

### F79

**Build a first-run checklist before the dashboard** · P2 · Improvement

Setup health already covers useful connection and share checks. It is reached through System Info. Login, password source, DHT posture, writable downloads and optional library access span different surfaces.

**Work and acceptance** — Show the same checks on first use with safe destinations and a clear skip action. Verify a new operator can set credentials, inspect visibility and download without sharing an existing library.

**Evidence** — [`src/web/src/components/System/Info/SetupHealthCheckModal.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/Info/SetupHealthCheckModal.jsx) · [`src/web/src/lib/setupHealthCheck.js`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/lib/setupHealthCheck.js) · [`docs/design/setup-experience-contract.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/design/setup-experience-contract.md)

- [ ] Open · F79

### F80

**Use current, purpose-driven screenshots** · P2 · Improvement

The main README is largely text and links. A claim about visual taste cannot be scored from source. No live visual usability study was performed in this pass.

**Work and acceptance** — Publish version-stamped screenshots of ordinary search, peer browse, queues, messages and settings at desktop and mobile widths using synthetic data. Separate optional experiments. Track task success with new users.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`scripts/live-ui-audit.mjs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/live-ui-audit.mjs) · [`src/web/e2e/ui-regressions.spec.ts`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts)

- [ ] Open · F80

### F81

**Keyboard and assistive technology coverage is uneven** · P2 · Verify behavior

Primary navigation implements Enter and Space handling, and a 320px policy test exists. Those do not establish end-to-end focus order, return focus, announcements or screen reader behavior.

**Work and acceptance** — Test login, disclosure, search, cancellation, dialogs and DHT toggles with keyboard, zoom, high contrast and a screen reader. Include RTL and verify focus after reconnect.

**Evidence** — [`src/web/src/components/PrimaryNavigation.jsx#L90`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/PrimaryNavigation.jsx#L90) · [`src/web/e2e/ui-regressions.spec.ts#L1529`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/e2e/ui-regressions.spec.ts#L1529) · [`scripts/test-player-screen-reader.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/test-player-screen-reader.sh)

- [ ] Open · F81

### F82

**Reduce ambiguous labels and acronyms** · P3 · Improvement

README has to disambiguate two meanings of MCP. DHT, mesh, pods, federation and swarm names describe different services with different effects.

**Work and acceptance** — Use a plain-language explanation on first use, show which data each feature exchanges and give a direct link to its actual control. Check terminology across the UI, docs and packages.

**Evidence** — [`README.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/README.md) · [`docs/network-privacy-security-surfaces.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/network-privacy-security-surfaces.md)

- [ ] Open · F82


## W09

**Support and maintainability** · [Execution steps](slskdn-remediation-plan.md#w09)

### F54

**Close the loop on repeated issue reports** · P2 · Confirmed gap

The final response on 201 is from the reporter and reports failure. Issue 318 offers a prediction. Issue 458 states resolution without naming a version. Issue 336 later adds stronger verification.

**Work and acceptance** — Use one evidence entry with reported symptoms, affected version, failing scenario, fixed commit, shipped version, test result and limits. Distinguish reporter confirmation from maintainer reproduction.

**Evidence** — [Issue 201](https://github.com/snapetech-org/slskdN/issues/201) · [Issue 318](https://github.com/snapetech-org/slskdN/issues/318) · [Issue 458](https://github.com/snapetech-org/slskdN/issues/458) · [Issue 336](https://github.com/snapetech-org/slskdN/issues/336) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F54

### F55

**Make support automation accountable** · P2 · Improvement

The existing bug form captures version, environment, symptoms and reproduction. It does not enforce elapsed time, last known good build or a verifiable outcome on closure.

**Work and acceptance** — Offer conditional fields for intermittent problems and a public-safe diagnostic summary. Consolidate automated replies, identify automated checks and require human review after one failed retest.

**Evidence** — [`.github/ISSUE_TEMPLATE/01-bug-report.yml`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/ISSUE_TEMPLATE/01-bug-report.yml) · [Issue 200](https://github.com/snapetech-org/slskdN/issues/200) · [Issue 201](https://github.com/snapetech-org/slskdN/issues/201)

- [ ] Open · F55

### F66

**Bug ledger status needs reconciliation** · P2 · Confirmed gap

Of 340 historical records, 329 say Verified, 10 Accepted and one Fixed. Six Accepted entries are rated High. Several represent ongoing guardrails whose scripts already pass.

**Work and acceptance** — Assign an owner and evidence date to the 11 residual rows. Move ongoing controls to a checks registry. Reproduce any open defect before assigning risk. Do not count all 340 as current bugs.

**Evidence** — [`docs/dev/bug-burndown-ledger.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bug-burndown-ledger.md) · [`scripts/check-remediation-baseline.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/check-remediation-baseline.sh)

- [ ] Open · F66

### F67

**Feature inventory is behind the test suite** · P2 · Confirmed gap

48 of 63 rows say unknown in Tests and five more say none/unknown. Some have test files, including auto-replace and share handling. Five rows are marked stable, including analyzer suppressions.

**Work and acceptance** — Replace placeholders with test paths, last run, actual platform and sign-off date. Move engineering controls out of user-feature counts. Require evidence for each stable claim.

**Evidence** — [`FEATURE_INVENTORY.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/FEATURE_INVENTORY.md) · [`tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs) · [`docs/status.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/status.md)

- [ ] Open · F67

### F69

**Large files concentrate unrelated responsibilities** · P3 · Improvement

24 backend and 22 UI source-tree files exceed 1,000 lines using the measured extensions. HashDbService is 6,243 lines and PlayerBar is 4,603. Size is a review signal only.

**Work and acceptance** — Extract bounded units when touching those paths. Start with policy serialization, transfer state and player lifecycle. Preserve characterization tests and compare startup, memory and bundle size.

**Evidence** — [`src/slskd/HashDb/HashDbService.cs`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/slskd/HashDb/HashDbService.cs) · [`src/web/src/components/Player/PlayerBar.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/Player/PlayerBar.jsx) · [`src/web/src/components/System/AdminPolicies/index.jsx`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/src/web/src/components/System/AdminPolicies/index.jsx)

- [ ] Open · F69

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

- [ ] Open · F83

### F84

**Measure release confidence over time** · P3 · Improvement

Commit volume, user taste and bot attribution are poor substitutes for actual reliability metrics. The public tracker has 100 closed issues, 12 with zero comments, including items that may be linked to PRs.

**Work and acceptance** — Publish regression escapes, repeat reports, time to verified resolution, successful upgrades, channel lag and unverified closures. Separate feature requests from bugs. Link records to versions and checks.

**Evidence** — [Issues](https://github.com/snapetech-org/slskdN/issues?q=is%3Aissue+is%3Aclosed) · [PR 450](https://github.com/snapetech-org/slskdN/pull/450) · [`docs/dev/bugfix-verification-checklist.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/dev/bugfix-verification-checklist.md)

- [ ] Open · F84


## W10

**Release and channel verification** · [Execution steps](slskdn-remediation-plan.md#w10)

### F57

**Normal release-note validation still needs a version section** · P1 · Confirmed gap

The warning is in Unreleased and a new append-only fragment. The validator requires a dated version heading. The latest heading is still .362. This is expected before preparing a release.

**Work and acceptance** — At release preparation, move the relevant bullets, deduplicate overlapping security notes and validate the actual tag. Inspect GitHub, Discord and the Matrix link. Confirm the published announcement separately.

**Evidence** — [`docs/CHANGELOG.md`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md) · [`scripts/validate-release-notes.sh`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/validate-release-notes.sh) · [`scripts/release_notes.py`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/scripts/release_notes.py) · [`.github/workflows/build-on-tag.yml#L551`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/.github/workflows/build-on-tag.yml#L551)

- [ ] In progress — the password change is announced in Unreleased; versioned release notes and external announcement are release-time work · F57

### F01

**Stable is behind the hardening** · P1 · Confirmed gap

The audited GitHub release was .362. Its source still supplies the shared Web UI fallback and listens for HTTPS on all interfaces when enabled. Main has the replacements. There are 21 intervening commits touching 176 files.

**Work and acceptance** — Qualify a corrected build. Test an upgrade from .362 with blank, legacy and custom credentials, an integration and a loopback bind. Publish a per-channel rollout table before claiming users are protected.

**Evidence** — [Latest release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) · [Released login](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Core/Options.cs#L3616) · [Released HTTPS](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/src/slskd/Bootstrap/WebHostConfigurationExtensions.cs#L75) · [`docs/CHANGELOG.md#L11`](https://github.com/snapetech-org/slskdN/blob/22054faf9dc6fcf3bfd429fca105556b9f78e33f/docs/CHANGELOG.md#L11)

- [ ] Open · F01
