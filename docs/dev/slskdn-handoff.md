# slskdN handoff

[Register](slskdn-remediation-register.md) · [Execution plan](slskdn-remediation-plan.md) · [Changes since the previous handoff](https://github.com/snapetech-org/slskdN/compare/8ccffa4c430e49e526f931f6da3dd31e7db84a20...739c5b2383401ae0f7de31b91df88712e0a60460)

As of 2026-12-30, **33 verified, 51 in progress, 0 open**. All 84 findings have an implementation or investigation record. Each linked register entry gives its original evidence, priority and acceptance test. The table below gives the next observable result needed for each unfinished item.

## Delivery

The maintained source is on `remediation/slskdn-handoff`. The new application changes start after `8ccffa4c4`. Review that range separately from the earlier staging work. The latest published [stable release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) predates these changes. No new shipped, disproved or deferred findings are claimed. Unavailable environments and release evidence are recorded as outstanding work below. The historical [package manifest](verification-362.json) applies to .362 only.

The five-day interval belongs to F42 alone. It measures recovery during sustained operation on a specific build. It does not gate every release. The 479 samples from 15:24:47 to 23:23:03 UTC on December 30 all reported DHT running. The largest sampling gap was 68.02 s. This snapshot establishes neither sustained announcement progress nor completion of the 120-hour case.

### What the counts mean

- **Verified** covers the 33 checked acceptance cases. The register identifies the tested scope.
- **Implemented, awaiting independent evidence** includes interface and guide changes that require real operators, native platforms or published packages. These stay within the 51 in progress.
- **Still under development** includes missing service telemetry, per-file mutation previews and experimental capability handling. These also stay in progress.
- **Blocked evidence** includes the unpublished candidate, unavailable native targets and the unfinished observation interval. The register records the last evidence. The remaining checks table gives the next test and its prerequisite.
- **Shipped** is recorded by version and digest only. No item in this change set is counted as newly shipped. No finding has been reclassified as disproved or deferred in this pass.

Use `python3 scripts/check_handoff.py --json` for one record per ID with its acceptance criteria, evidence and remaining task. The check rejects mismatched priorities, work packages and states.

## Local verification

The slskdN maintainer can repeat the checks below on Linux x64. Test results cover the code in [021d5f0a8](https://github.com/snapetech-org/slskdN/commit/021d5f0a847118368a8adaaea97891bef30ce199) and [0282aab9a](https://github.com/snapetech-org/slskdN/commit/0282aab9ade4724a3d3de16b13e55b33729c9a78). The last Web run includes the [activity correction](https://github.com/snapetech-org/slskdN/commit/739c5b2383401ae0f7de31b91df88712e0a60460). These are local results without an Actions run or a published artifact.

| Check | Observed result |
| --- | --- |
| Web, Vitest, Node 26.15.0 | 1,446 passed across 215 files in 67.47 s. ESLint passed for the changed network files. Production build passed the size check for all 100 assets. |
| Release unit tests, .NET SDK 11.0.101 | 6,011 passed in 82 s, zero failed or skipped. |
| Regression selection | 825 passed in 32 s, zero failed or skipped. All nine required classes passed the [TRX check](../../scripts/summarize-dotnet-trx.py). This subset overlaps the full run. |
| Clean build | [2,365 distinct warnings](build-warnings.md), zero new diagnostics. Six warning and result-check fixtures passed. |
| Deployment | Four negative fixtures passed. Both charts rendered. All 48 starts passed in a loopback-only namespace using the launcher, twelve settings, two values each and two charts. No real cluster, mounted volume or NAT was involved. |
| Installation and maintenance | 26 install sources checked, including YunoHost generator inputs. Package metadata passed. The inventory covers 51 user features, six engineering controls, six designs and one separate handoff. |

```bash
pnpm install --frozen-lockfile
pnpm --filter @slskdn/web exec vitest run --maxWorkers=6
dotnet test tests/slskd.Tests.Unit -c Release
python3 -B scripts/test_helm_bindings.py
python3 scripts/check-helm-config-bindings.py
unshare --map-current-user --keep-caps -n sh -c 'ip link set lo up && python3 scripts/test-helm-runtime.py'
python3 scripts/check_install_notices.py
python3 scripts/check-feature-inventory.py
python3 scripts/check_handoff.py
bash scripts/check-remediation-baseline.sh
```

For an intentional environment binding change, run
`UPDATE_SLSKDN_BINDINGS=1 dotnet test tests/slskd.Tests.Unit -c Release --filter FullyQualifiedName~DeploymentBindingTests`.
Review the [schema diff](../../config/environment-bindings.json) before accepting it. Seven names bind multiple paths. The provider records no configuration values in the schema. The launcher applies the umask separately.

No database, package identity, service name or credential migration is required for this work. Revert the UI with its catalogs and the provider with its schema and tests. Recheck the previous configuration on a copy before reverting a deployed binary. See [restore guidance](../migration/backup.md).

## Release evidence

The [178-commit comparison](https://github.com/snapetech-org/slskdN/compare/c44b7688ae046a7e4db75304dd93886d2c41d5db...ce85cffa6c5e2803393fec28069e5d3fef854e09) from .362 through ce85cffa6 includes ten historical skip markers outside the stable metadata exception. Review these before promotion.

- Workflow changes at `8520c939a`, `d27531cef`, `8c3d4e268`, `c8d206e62` and `0600ec94e`.
- Documentation at `b4a0ddaa2` and `31e23a3f9`.
- Album review and mixtapes at `1ef56c784`, `500afffab` and `718fcffff`.

Run `python3 scripts/release_evidence.py v2026121619-slskdn.362` on the actual candidate for updated commit links and job results. The current branch has no main validation receipt. The [release checklist](release-checklist.md) still requires verification of the candidate and each promoted digest.

## Remaining checks

The work package identifies the responsible area. The slskdN maintainer coordinates review. The condition column identifies the evidence still needed. A check on one platform cannot qualify another.

| Finding | Area | Condition | Next check |
| --- | --- | --- | --- |
| [F56](slskdn-remediation-register.md#f56) | W01 | Candidate | Tie full validation, versioned notes and package receipts to one candidate SHA. |
| [F59](slskdn-remediation-register.md#f59) | W01 | Review | Audit the rationale, tests, upgrade impact and recovery instructions for each change in the release range. |
| [F60](slskdn-remediation-register.md#f60) | W01 | Candidate | Resolve the ten historical skip markers and attach the final candidate range report. |
| [F61](slskdn-remediation-register.md#f61) | W01 | Review | Confirm an authorized reviewer can verify an updated contribution against its actual head and read-only permissions. |
| [F02](slskdn-remediation-register.md#f02) | W02 | Deployment | Test the deployed catalog from another host, including failed logins and permitted peer traffic. |
| [F09](slskdn-remediation-register.md#f09) | W02 | Installation | Install beside upstream, migrate, interrupt and restore on clean systems. Compare accounts and paths. |
| [F11](slskdn-remediation-register.md#f11) | W02 | Publication | Verify the signed installer before elevation using an independently obtained digest. |
| [F12](slskdn-remediation-register.md#f12) | W02 | Platform | Upgrade both APT variants and preserve an unrelated administrator source and keyring. |
| [F13](slskdn-remediation-register.md#f13) | W02 | Platform | Install the corrected public Ubuntu package on clean Jammy and Noble guests and verify its publisher. |
| [F14](slskdn-remediation-register.md#f14) | W02 | Platform | Run each remaining Linux arm64, macOS and Windows archive launcher and record its version. |
| [F24](slskdn-remediation-register.md#f24) | W02 | Runtime | Start the documented security configuration and exercise each promised control and its failure case. |
| [F25](slskdn-remediation-register.md#f25) | W02 | Publication | Review the actual installer prompts and live listing for each transport and disclosure. |
| [F26](slskdn-remediation-register.md#f26) | W03 | Operator | Have a first-time user sign in from installer output alone on native, Docker and Flatpak builds. |
| [F30](slskdn-remediation-register.md#f30) | W03 | Platform | Try reading credentials, backups and logs as a non-owner on Windows, NAS and container volumes. |
| [F31](slskdn-remediation-register.md#f31) | W03 | Storage | Compare library contents and metadata across optional remediation, cleanup and replacement on additional filesystems. |
| [F32](slskdn-remediation-register.md#f32) | W03 | Storage | Check native permission reporting, mutation previews and recovery with overlapping destinations. |
| [F04](slskdn-remediation-register.md#f04) | W04 | Deployment | Measure rate limits during transfers and verify mounted paths on both deployed charts. |
| [F05](slskdn-remediation-register.md#f05) | W04 | Installation | Test first login, credential rotation, upgrade and removal across package formats without exposing secrets. |
| [F15](slskdn-remediation-register.md#f15) | W04 | Platform | Verify listeners, shares, login and upgrade on DSM, including a separately authorized reboot test. |
| [F16](slskdn-remediation-register.md#f16) | W04 | Network | Compare the advertised peer endpoint with TCP and UDP traffic through the deployed Service and NAT. |
| [F40](slskdn-remediation-register.md#f40) | W05 | Network | Observe known peers, STUN, discovery and advertising after disabling public rendezvous. |
| [F42](slskdn-remediation-register.md#f42) | W05 | Duration | Complete the corrected observation on 975fe6a35. Check contact, announcement progress and recovery across the full interval. |
| [F43](slskdn-remediation-register.md#f43) | W05 | Runtime | Add missing last-contact and active-state evidence per service and check profile restoration. |
| [F33](slskdn-remediation-register.md#f33) | W05 | Network | Exercise IPv4, IPv6 and DNS during startup, tunnel loss, route changes and recovery in an isolated lab. |
| [F73](slskdn-remediation-register.md#f73) | W05 | Publication | Check the discovery exception and opt-out in actual installer prompts and published listings. |
| [F44](slskdn-remediation-register.md#f44) | W06 | Duration | Reproduce long idle sessions with an active transfer through a delayed reverse proxy and repeated reconnects. |
| [F45](slskdn-remediation-register.md#f45) | W06 | Runtime | Delay authentication and retry events. Confirm the UI never reports a usable session prematurely. |
| [F46](slskdn-remediation-register.md#f46) | W06 | Runtime | Combine background wake, daemon restart, expired login, URL prefix and dropped state updates. |
| [F47](slskdn-remediation-register.md#f47) | W06 | Migration | Test packaged upgrade and interrupted restore with sanitized active histories, then migrate again. |
| [F49](slskdn-remediation-register.md#f49) | W06 | Duration | Keep one peer queued and another active. Measure slot reuse and deduplication after restart. |
| [F50](slskdn-remediation-register.md#f50) | W06 | Duration | Measure DB, WAL, cache and physical I/O under sustained churn. Verify active rows survive cleanup. |
| [F51](slskdn-remediation-register.md#f51) | W06 | Performance | Repeat the synthetic library runs with active transfers and browser latency. Establish regression thresholds. |
| [F52](slskdn-remediation-register.md#f52) | W06 | Runtime | Withdraw or mismatch sources during rescue and parallel downloads. Verify the preserved partial and final bytes. |
| [F06](slskdn-remediation-register.md#f06) | W07 | Candidate | Repeat smoke tests on each public artifact and match its candidate version, platform and digest. |
| [F07](slskdn-remediation-register.md#f07) | W07 | Publication | Publish stage receipts for install, login, transfer, upgrade and uninstall on each supported package. |
| [F08](slskdn-remediation-register.md#f08) | W07 | Publication | Extend the channel manifest and demonstrate rollback to a pinned, verified digest. |
| [F10](slskdn-remediation-register.md#f10) | W07 | Installation | Interrupt each installation stage. Restore permissions, shares, database and a working transfer. |
| [F20](slskdn-remediation-register.md#f20) | W07 | Platform | Verify self-contained servicing and rollback across the remaining distribution targets before changing feeds. |
| [F22](slskdn-remediation-register.md#f22) | W07 | Candidate | Match SBOM, provenance, signing status and verification commands to each final artifact. |
| [F70](slskdn-remediation-register.md#f70) | W07 | Candidate | Publish the machine-readable manifest and summary with skipped tests and rollback proof. |
| [F76](slskdn-remediation-register.md#f76) | W07 | Publication | Inspect shipped licenses, patches, notices and About information in each native package. |
| [F77](slskdn-remediation-register.md#f77) | W08 | Localization | Review translations with native speakers and record plural, long-string and RTL layouts. |
| [F78](slskdn-remediation-register.md#f78) | W08 | Operator | Measure first-download completion with new users in compact navigation and verify reversal. |
| [F79](slskdn-remediation-register.md#f79) | W08 | Operator | Have a new operator configure credentials, skip setup and return to the checklist. |
| [F80](slskdn-remediation-register.md#f80) | W08 | Operator | Record new-user task success against the versioned synthetic desktop and mobile tour. |
| [F81](slskdn-remediation-register.md#f81) | W08 | Accessibility | Test keyboard, zoom, high contrast, RTL and screen-reader navigation across all core tasks. |
| [F55](slskdn-remediation-register.md#f55) | W09 | Review | Verify live triage, identify external automation and check that public replies omit private data. |
| [F83](slskdn-remediation-register.md#f83) | W09 | Runtime | Exercise each remaining experimental control with its provider absent and present. |
| [F84](slskdn-remediation-register.md#f84) | W09 | Review | Collect confirmed resolutions, regression escapes, repeats and upgrade attempts with denominators. |
| [F57](slskdn-remediation-register.md#f57) | W10 | Candidate | Prepare and validate the actual version heading and inspect release notes before publication. |
| [F01](slskdn-remediation-register.md#f01) | W10 | Publication | Qualify the corrected upgrade, integration and loopback binding per channel and record rollout. |
