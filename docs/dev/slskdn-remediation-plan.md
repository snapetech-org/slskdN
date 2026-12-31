# slskdN remediation plan for Luna

**Start with the [current handoff](slskdn-handoff.md).** Work from the latest `snapetech-org/slskdN` main. Use the [84-item register](slskdn-remediation-register.md) to track implementation, verification and rollout. This plan was prepared on 2026-12-29; implementation is now underway in the shared checkout. The register records changes and evidence from this pass. Checkboxes stay open until each finding's full acceptance criteria are met.

The [audit baseline](https://github.com/snapetech-org/slskdN/commit/22054faf9dc6fcf3bfd429fca105556b9f78e33f) contains the password and network hardening. The [release examined](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) predates that work. Compare against the latest release and channel digests again before recommending an upgrade. The audit recorded 45 confirmed gaps or limitations, 23 behaviors to verify and 16 opportunities. Confirmed gaps have high confidence at the audited revision. The value of the proposed follow-up tests and product changes has moderate confidence. Runtime impact remains unknown wherever the register asks for proof.

## First session

1. Read [the runner policy](../../AGENTS.md), [testing policy](testing-policy.md), [bug verification checklist](bugfix-verification-checklist.md) and [release checklist](release-checklist.md). Inspect the working tree, active runs and any later fixes. Preserve other work. Reconcile existing fixes with the same acceptance test before starting a replacement.
2. Capture W01 baseline results. Address F58 first so the API check can catch a real route change in W05. Add the missing negative tests. Establish a clean reference for W02 and W03.
3. Prioritize the exposed catalog configuration, login recovery and support bundle in W02–W03. Add a failing fixture for each concrete problem, implement the fix, then rerun the fixture and its neighboring checks. Start the local peer and network harness once the baseline is recorded.
4. Resolve W04 and W05, including the default administrator opt-out. Start the long-running W05 and W06 tests early, pinned to an identifiable build. Keep doing independent work during the soak. Restart affected tests when their code or configuration changes. A short simulation cannot satisfy the elapsed-time test. The five-day interval is specific to F42. It is not a recurring condition for every release.
5. Use one coherent change per commit on main. Include the finding IDs, test results, migration effect and rollback path. Fetch before pushing, integrate concurrent changes and rerun affected checks. Preserve normal push validation. Direct pushes do not authorize publishing releases, changing repository settings or posting support messages.

## Work order

Each register item has one primary package. The order below allows independent work while long tests run. **P1** items must be resolved before relying on the affected feature or channel. **P2** covers reliability and usability. **P3** covers ongoing improvements. All three remain in scope. A release for unaffected channels can proceed separately under the existing release policy if outstanding limitations are disclosed.

| Package | Focus | Depends on | Exit evidence |
| --- | --- | --- | --- |
| [W01](#w01) | Baseline, CI and checks | Current main | Reproducible failures, test coverage map and reliable promotion checks |
| [W02](#w02) | Install safety, claims and support | Baseline | Private admin defaults, tested instructions and sanitized diagnostics |
| [W03](#w03) | Credentials and collections | Baseline | Upgrade, session and filesystem test results |
| [W04](#w04) | Deployment charts | W02 and W03 contracts | Rendered manifests, schema validation and observed settings |
| [W05](#w05) | DHT, routing and persistence | W01 route check and W03 roles | Browser, network and restart evidence |
| [W06](#w06) | Connections, migrations and transfers | Baseline and W03 fixtures | Paired clients, migration results and sustained measurements |
| [W07](#w07) | Package qualification | W02–W06 behavior | Per-channel install, upgrade, recovery and rollback records |
| [W08](#w08) | Navigation, onboarding and accessibility | W03, W05 and W06 states | Tested flows, accessibility results and current screenshots |
| [W09](#w09) | Support, evidence and maintenance | Start with W01, reconcile after W08 | Accurate inventory, issue evidence and dated quality measures |
| [W10](#w10) | Candidate and rollout | Applicable checks and package evidence | Exact commit validation, versioned warning and separately verified publication |

## W01

**Build a trustworthy baseline** · [9 tasks](slskdn-remediation-register.md#w01)

At the audit SHA the [security workflow](https://github.com/snapetech-org/slskdN/actions/runs/52609186678) and [CodeQL](https://github.com/snapetech-org/slskdN/actions/runs/52609186068) passed. That included 541 backend, 50 UI and mapper tests and three browser scenarios. Of 62 local scripts, 61 passed after the runtime sync retry with the workspace CA. The one failure was the route inventory. Refresh these counts for the new SHA. Keep the full CI workflow and package tests separate.

The current event-to-coverage map is in [ci-coverage-matrix.md](ci-coverage-matrix.md). The Security audit backend regression writes a TRX report, prints total/passed/failed/skipped counts, fails on skipped tests, and retains the report artifact. Security audit run [#105](https://github.com/snapetech-org/slskdN/actions/runs/52679181526) verified the gate with 656 passed, 0 failed and 0 skipped on `ab71f4f`. Run [#107](https://github.com/snapetech-org/slskdN/actions/runs/52685847043) passed the selected backend suite and packaging gate but exposed a missing locale key and skipped the browser journey. Run [#108](https://github.com/snapetech-org/slskdN/actions/runs/52687370362) then passed all five Security audit jobs on `6bf774ae7cbb588e773737b482bdc80bdef46032`, including the corrected locale branch, Network pending-restart indicator, 656 backend tests, 54 Web tests, all three browser journeys and container scans. The separate full-CI dispatch remains outstanding.

- Check the working tree and tool versions first. Use the SDK in `global.json` and pnpm version in `package.json`. Run the baseline commands below from the repository root on a disposable test runner with Docker and the project dependencies. Save individual exits, logs and skip reasons. Use the same runner class before and after.
- Make the route generator deterministic. Compare ordered verb, path, authorization, controller and action data. Preserve useful navigational source references separately. Use fixtures for line shifts, changed analyzer comments, added and removed endpoints, changed auth, anonymous access and changed verbs. The first two should yield no semantic diff. The latter changes must fail until explicitly accepted.
- Keep the [CI coverage matrix](ci-coverage-matrix.md) aligned with workflow triggers, runners and actual coverage. Add migration, aliased shares, login precedence, reconnect and DHT persistence to the trusted selection. Require a case count and flag missing or unexpectedly skipped tests. A rerun on an older revision cannot satisfy a new commit.
- Exercise trusted and untrusted workflows with disposable, secret-free fixtures. Check label authorization and exact head SHA after updates. Keep untrusted code off privileged runners. Retire the inference that read access proves posting rights. Keep any repository settings proposal separate from changes to the tree.
- Track warnings by rule, project and file against a fixed baseline, with build flags. Make new actionable warnings visible. Evaluate dependency and container findings across severities and keep the blocking policy explicit. Date and review exceptions. Verify no new blanket suppressions.

```bash
git status --short --branch
git fetch origin main --tags
git rev-parse HEAD origin/main
git log --oneline 22054faf9dc6fcf3bfd429fca105556b9f78e33f..HEAD
dotnet --version
pnpm --version
pnpm install --frozen-lockfile
bash scripts/check-route-inventory.sh
bash scripts/check-config-option-drift.sh
bash scripts/check-controller-csrf.sh
bash scripts/check-slsknet-runtime-sync.sh
bash packaging/scripts/validate-packaging-metadata.sh
dotnet test tests/slskd.Tests.Unit/slskd.Tests.Unit.csproj -c Release
bash scripts/test-web-login.sh
pnpm --filter @slskdn/web exec vitest run src/components/System/Network src/components/System/AdminPolicies src/components/System/Info src/lib/interfaceLocaleCoverage.test.js
bash scripts/test-core-soulseek-journeys.sh --prepare
```

## W02

**Protect users before installation and before sharing diagnostics** · [13 tasks](slskdn-remediation-register.md#w02)

1. Start with the catalog Compose file. Separate the container listener from the published host address. Bind administration to loopback by default and require deliberate private proxy or LAN setup for remote clients. Require a unique Web UI secret on older images or a proven secure bootstrap on newer ones. Keep TCP and UDP peer ports separate. Verify published addresses, authenticated access and persistent credentials in a disposable deployment. Preserve a read-only music mount.
2. Resolve each channel's actual published tag, digest and supported architectures before changing pins. Never point a recipe at an image inferred from a source tag. Update the generator and fixtures so the next release keeps the fix. Flag unverifiable channels in documentation while continuing the others.
3. Preview service, user, directories and package conflicts before mutation. Test a clean machine, upstream service present, earlier fork, canceled migration and isolated trial. Confirm a canceled install leaves service state, owners, data and configuration unchanged. Verify installer bytes before elevation, including a deliberately mismatched copy. Scope APT signing authority and test both provider paths. Compare clean install and upgrade with existing administrator-managed sources.
4. Replace security recommendations for unavailable features with examples the daemon accepts. Reconcile the two changelogs, restore the missing security cross-reference, document the real publisher and upstream attribution, and provide a private security reporting route. Verify each support destination without posting a report.
5. Make public diagnostic export an allowlist with preview. Seed fake names, endpoints, paths, tokens, query strings, hashes and nested error messages. Parse the final downloaded file and assert none of those markers survives. Keep detailed operator-only diagnostics distinct. Require a deliberate user action before any sharing.

Run `scripts/test-linux-installer-safety.sh`, `scripts/test-linux-installer-dotnet-source.sh`, `scripts/check-systemd-permission-matrix.sh` and the diagnostic bundle unit tests. Capture the before/after filesystem diff and command exit statuses.

## W03

**Test authentication and data safety together** · [7 tasks](slskdn-remediation-register.md#w03)

Build a table-driven fixture around `scripts/test-web-login.sh`. For every row, exercise both the session API and a browser. Record the effective source by name only. Distinguish Web UI credentials from Soulseek credentials.

| Case | Required result |
| --- | --- |
| Missing, blank or legacy `slskd` Web UI password | Shared default rejected. Private generated password works. Restart rotates temporary credentials. |
| Custom `SLSKD_PASSWORD` or `web.authentication.password` | Persistent login survives restart and container recreation. A conflicting YAML value follows the documented precedence and produces a safe explanation. |
| CLI, YAML and environment combinations | Reconcile with the actual configuration builder. Log only the chosen source, including empty and inherited values. |
| Bootstrap to persistent password | Old secret stops working. Retire only a file owned by the bootstrap process. Preserve unrelated files and symlinks. |
| Password rotation, logout, session revocation, API keys and OIDC | Document expected token lifetimes. Exercise already-open tabs and old and new tokens. Preserve legitimate recovery access. |
| Flatpak, native services, Windows and containers | Test profile migration, non-owner access and restart. Show the correct recovery procedure for that package. |

Give login and installer output safe, static recovery instructions. The daemon bootstrap file is `data/security/initial-web-password.txt` relative to the application directory. The usual Docker path is `/app/data/security/initial-web-password.txt`. Flatpak has its own persistent YAML flow. Preserve this distinction.

Mount a synthetic library read-only beside writable downloads, incomplete state and configuration. Include aliases, exclusions, a symlink or junction reaching another fixture, duplicate filenames and an overlapping destination. Snapshot relative names, content hashes, ownership, ACLs, permissions and modification times. Scan, browse, upload, download, resume, clean up and attempt optional write features. A successful read-only run leaves the library intact. Denied operations must produce a useful explanation. Verify opt-in writes separately on a disposable copy with preview and recovery.

## W04

**Make the deployment configuration match the daemon** · [7 tasks](slskdn-remediation-register.md#w04)

### Repeat the chart checks

Build the daemon with `dotnet build src/slskd/slskd.csproj -c Release`.
On Linux with Helm, PyYAML, iproute2 and unprivileged user namespaces, run

```bash
python3 scripts/check-helm-config-bindings.py
unshare --map-current-user --keep-caps -n sh -c 'ip link set lo up && python3 scripts/test-helm-runtime.py'
```

The second check uses the container launcher with disposable directories
and generated passwords. It changes one setting per start and reads
`/api/v0/options/startup`, process umask or the data directory.
It does not connect to Soulseek or measure transfer rates.

For each chart, run the following against a disposable Kubernetes API server.
Repeat with `--set service.https.enabled=true` before the pipe.

```bash
for chart in packaging/helm/slskdn packaging/truenas-scale/charts/slskdn; do
  helm template check "$chart" --set webUiPassword.secretName=check-web,soulseekPassword.secretName=check-peer |
    kubectl apply --dry-run=server --validate=strict -f -
done
```

### Original findings

At handoff, Helm 3.17.3 reproduced the generic chart rendering `readOnly: true` for an explicit false value. The TrueNAS chart references `common` version 16.2.7. A clean dependency fetch returned HTTP 503. Resolve the dependency from a verified source and lock it, or replace the helpers with tested local templates. Preserve release names, selectors, storage paths and upgrade behavior. No TrueNAS render or native install was established by that attempt.

- Check nested host paths under `persistence.*.hostPath` and `hostPath`. The current defaults contain template expressions, and the volume template interpolates them directly. Compute absolute paths using the namespace and validated base directory. Keep literal overrides working, guard against unresolved braces and avoid evaluating arbitrary input as a template. Test old values on an existing volume before changing defaults.
- Derive Service and container targets from a single port contract. Select TCP for HTTP and HTTPS transport, expose optional peer listeners separately and reconcile the NetworkPolicy. Do not publish admin ports through a peer service. Test custom ports, disabled HTTPS, enabled HTTPS, ingress, empty settings and disabled persistence. Reject invalid values with actionable feedback.
- Prefer read-only by default. Decide explicitly whether deliberate writable shares are supported. If supported, honor false with a clear warning. Otherwise reject false during validation. Avoid a silent override. Check writable mounts for configuration, temporary data and downloads under the actual runtime UID and GID.
- Update both charts' values, templates, TrueNAS questions, examples and schema together. Use Secret references for both accounts. Render with synthetic values. Check the output and release history for literal credentials. Include missing Secret and key rotation cases.
- Build a test that loads actual daemon options through the production binder and exercises launcher-only values separately. For each setting in the [binding inventory](#binding-inventory), compare defaults and two distinctive supported values, show how an operator can observe the result, and validate invalid values. Map or retire unsupported knobs with migration guidance. Add a negative fixture containing an unknown setting.

Run in temporary copies so dependencies and generated files stay out of the source tree. Once the dependency is available, validate each manifest against a disposable target cluster and test upgrade from the previous chart.

```bash
set -eu
work=$(mktemp -d)
for chart in packaging/helm/slskdn packaging/truenas-scale/charts/slskdn
do
  name=$(basename "$(dirname "$(dirname "$chart")")")
  dir="$work/$name"
  cp -R "$chart" "$dir"
  helm dependency build "$dir"
  helm lint "$dir"
  helm template audit "$dir" > "$dir-default.yaml"
  helm template audit "$dir" --set service.https.enabled=true > "$dir-https.yaml"
  helm template audit "$dir" --set persistence.shares.readOnly=true > "$dir-ro.yaml"
done
```

Create an additional explicit-false test according to the selected policy. Parse the YAML. Assert each mount, selector, Secret reference, protocol and port. Run `kubectl apply --dry-run=server` on the resulting manifests in a disposable cluster. A successful Helm render alone cannot verify application behavior.

### Binding inventory

The audit compared both values files with the daemon, Dockerfile and launcher. A missing literal can still have a dynamic mapping. These are verification targets.

| Static result | Environment names |
| --- | --- |
| Matching source | `SLSKD_APP_DIR`, `SLSKD_DOWNLOADS_DIR`, `SLSKD_HTTP_PORT`, `SLSKD_INCOMPLETE_DIR`, `SLSKD_SHARED_DIR`, `SLSKD_SLSK_LISTEN_PORT`, `SLSKD_SLSK_PASSWORD`, `SLSKD_SLSK_USERNAME` |
| Launcher | `SLSKD_UMASK` |
| Unmatched · Web and API | `SLSKD_API_KEYS`, `SLSKD_API_REQUIRE_KEYS`, `SLSKD_WEBUI`, `SLSKD_WEBUI_HTTPS` |
| Unmatched · Mesh and PodCore | `SLSKD_MESH_ENABLED`, `SLSKD_MESH_NETWORK_NAME`, `SLSKD_MESH_NETWORK_PASSWORD`, `SLSKD_MESH_PARENT`, `SLSKD_MESH_PEER_ID`, `SLSKD_PODCORE_ENABLED`, `SLSKD_PODCORE_NETWORK_NAME`, `SLSKD_PODCORE_PEER_ID` |
| Unmatched · Network and privacy | `SLSKD_PRIVACY_ENABLED`, `SLSKD_PRIVACY_MESSAGE_BATCHING`, `SLSKD_PRIVACY_MESSAGE_PADDING`, `SLSKD_PRIVACY_TIMING_OBFUSCATION`, `SLSKD_TRANSPORTS_I2P_ENABLED`, `SLSKD_TRANSPORTS_RELAY_ENABLED`, `SLSKD_TRANSPORTS_TOR_ENABLED` |
| Unmatched · Limits and logging | `SLSKD_GLOBAL_DOWNLOAD_SPEED_LIMIT`, `SLSKD_GLOBAL_UPLOAD_SPEED_LIMIT`, `SLSKD_LOG_FILTER`, `SLSKD_LOG_LEVEL` |

Check the Synology generation path separately. Compare the installed YAML against the canonical `soulseek.listen_port` and `shares.directories` schema. Verify the service and firewall agree with the selected port after a DSM restart.

## W05

**Keep public DHT enabled and make opt-out reliable** · [11 tasks](slskdn-remediation-register.md#w05)

Public DHT remains on by default. A fresh administrator must be able to turn it off from the app while general remote configuration remains disabled. Retain a documented pre-launch opt-out. Keep the privacy implications visible during bootstrap and degraded operation.

1. Trace the current Policies save guard and effective configuration provider. Prefer a dedicated, narrowly scoped operation for the two DHT options. Use existing authenticated administrator authorization, existing CSRF protections, strict field validation and the normal configuration writer. Never enable arbitrary YAML writes to support this switch. Respect explicit deployment locks. When locked, show the controlling source and exact remediation.
2. Preserve untouched values, keys, comments and casing. Save only changed paths. Validate those paths independently of unrelated drafts. Handle concurrent edits with a revision check, clear conflict response and reload or retry. Test read-only storage, interrupted writes, invalid YAML and an external editor. Reopen the file and reload effective options after restart.
3. Exercise public → LAN-only → off → public in a clean profile, an upgraded profile and a profile with general remote editing disabled. Test unauthorized and read-only users. Verify saved mode, running mode, pending restart, boot failures and the state after a browser reload. Scope dismissals to the instance and mode. Keep a direct route back to the controls.
4. Use controlled local routers, counters and isolated egress. Prove a positive lookup and announcement in the public-mode fixture. After the selected mode takes effect, require zero public discovery traffic in LAN-only and off modes, including cold start and retry. Check ordinary two-peer transfers in both modes. Test local advertising, known peers, DNS, STUN, proxy and VPN paths independently on IPv4 and IPv6. Publish observed behavior by mode.
5. For [#458](https://github.com/snapetech-org/slskdN/issues/458), inject delayed, dropped and stalled bootstrap or announcement replies. Verify cancellation releases resources, recovery resumes progress and retries stay bounded. Run at least five continuous days on a durable isolated host to exceed the reported 4.6-day interval. Persist time-stamped progress, last successful contact, retries, socket count and memory. Include restoration after a controlled outage. A gap in telemetry invalidates the affected interval. Keep the short regression in CI.

The five-day run is specific to the reported DHT stall in F42. Routine releases do not require a new five-day run.

Use [`scripts/soak-dht-rendezvous.py`](../../scripts/soak-dht-rendezvous.py) on the isolated Linux host. Store the bearer token in a protected file and use a PID file updated by the service manager. The collector requires enabled public DHT and beacon capability, rejects stale or missing announcements after its startup grace, and fsyncs a JSONL sample with recovery counters, announce/contact timestamps, RSS and socket FD count. Example:

```bash
python3 scripts/test-soak-dht-rendezvous.py
python3 scripts/soak-dht-rendezvous.py \
  --base-url http://127.0.0.1:5030 \
  --token-file /run/slskdn/dht-soak.token \
  --pid-file /run/slskdn/slskdn.pid \
  --output /var/log/slskdn/dht-soak.jsonl \
  --duration-hours 120 \
  --interval-seconds 60
```

Use a fresh output file for each attempt. Keep the host's journal and outage/recovery timestamps alongside the JSONL. Any missing sample or collector failure invalidates that attempt.

## W06

**Prove recovery with real clients and data** · [10 tasks](slskdn-remediation-register.md#w06)

Extend the existing [two-peer journey](../../src/web/e2e/core-soulseek-journeys.spec.ts) and pinned Soulfind harness. Use synthetic libraries and generated accounts. Run short deterministic failures on every relevant change and longer scenarios on a durable host. Keep test timestamps and correlation IDs free of user data.

| Scenario | Exercise | Pass criteria |
| --- | --- | --- |
| [#201](https://github.com/snapetech-org/slskdN/issues/201) | Idle and active sessions, server restart, reverse proxy, dropped events and sleeping tabs. Match the reported duration and configuration where available. | Check actual server login, live System Info fields and a real search or transfer before and after reload. Recover without browser data deletion. Record elapsed time and limits. |
| Connection state | Delay login after socket connection. Expire a session, reconnect with a stale frontend and use a URL prefix. | The UI distinguishes connection, authentication and stale state. A blank screen or false connected status fails. |
| [#436](https://github.com/snapetech-org/slskdN/issues/436) | Upgrade sanitized upstream and older fork databases including missing StartOffset, history and active transfers. Interrupt migration, restore, then rerun. | Verify schema, counts, offsets, resumed file bytes, idempotent second startup and rollback with the matching old binary and data. |
| [#449](https://github.com/snapetech-org/slskdN/issues/449) | Two share aliases, nested exclusions, rename, rescan and cache reload. | Permitted bytes match at both peers. Excluded files remain unavailable. No writes to the source library. |
| Queues, recovery and multi-source | One queued and one available peer, mismatch, withdrawal, cancellation, disk pressure and restart. | Progress continues where possible, slots and limits recover, partials remain usable, invalid data is rejected and exactly one correct file finishes. |
| [#463](https://github.com/snapetech-org/slskdN/issues/463) | Inspect [PR 464](https://github.com/snapetech-org/slskdN/pull/464) first. Combine per-item cooldown, restart, manual search and fallback. | Preserve existing behavior for unset entries and avoid duplicate scheduled searches. Record the decision, implementation source and attribution. |

For #201 preserve the unconfirmed status if only the controlled reconnect passes. Correlate browser events, daemon state, connection transitions and transfer progress. Document a mitigation if the original symptom cannot be reproduced. Keep the evidence distinct from any reporter confirmation.

For performance tests, record hardware, runtime, fixture size, configuration and warm-up. Measure startup, scan duration, steady idle CPU, peak RSS, disk I/O, DB and WAL size, socket count, transfer throughput and p95 UI latency. Repeat the empty, representative and large fixtures with optional services enabled and disabled. Compare the baseline and candidate on identical hardware for at least three runs. Set tolerances from measured variation before evaluating the candidate. Include cleanup, restart and history retention. Investigate unbounded growth even if a short run is within budget.

## W07

**Turn package smoke into installation evidence** · [11 tasks](slskdn-remediation-register.md#w07)

Replace the disabled workflow with explicit, isolated candidate and post-publication checks. Inspect the existing driver first. The archive path currently stops at a binary version check, process startup can be skipped and a container can be reported as started after reading logs. Verify arguments against the actual daemon. Collect evidence separately for each phase. Require version and digest matches. Keep metadata-only checks useful and clearly labeled.

| Delivery family | Required verification |
| --- | --- |
| GitHub archives | Enumerate actual release assets. Match OS, architecture and libc. Check digests, executable name, permissions, startup, login, transfer and shutdown. Include both macOS variants and Windows on native runners. |
| Linux packages | Resolve actual DEB/RPM repositories separately from ZIPs. Include APT, PPA, COPR, AUR, Nix, Snap and service ownership. Inspect package hooks, upgrades and removal on disposable systems. |
| Desktop packages | Exercise Flatpak sandbox access and old application ID migration, Homebrew, Windows installers, Chocolatey and WinGet. Include localized Downloads and permission overrides. |
| Containers and catalogs | Exercise GHCR and Docker Hub independently, then Compose, Co-op Cloud, Cloudron, StartOS, Unraid and remaining catalog adapters. Verify platform manifests, private admin binding, actual UID, mounted state, restart and rollback. |
| NAS, cluster and appliance | Verify generic Helm, TrueNAS, Synology, Proxmox and YunoHost on applicable targets. Record supported versions. A template or manifest check only qualifies that phase. |

- Reconcile this matrix against all current package directories and publishers. For each channel record version, immutable digest, source SHA, platform, owner, test depth, date, logs and rollback target. Use explicit outcomes for passed, failed, blocked, skipped and inapplicable. Missing required evidence blocks that channel's verified status.
- Use isolated profiles, dynamically allocated loopback ports and process ownership checks. Wait for the expected listener with a deadline and bounded retries. Separate liveness, readiness, authenticated sessions and worker progress. Test early exit, unrelated listeners, large-library startup and an unavailable external peer. A successful HTML response proves little about background work.
- Test interruption after staging, service stop, file replacement, migration and registration. Restore service definition, ACLs, configuration, credentials, binary and consistent database backup together. Confirm previous login, history and transfer. Exercise clean uninstall with retained user data. Never downgrade a database in place without a proven migration path.
- Compare self-contained and system-runtime startup on the supported Linux matrix. Remove redundant provisioning only after the chosen build passes. Generate a component and license inventory, checksums, available signing or provenance evidence and a human-readable summary from the tested artifacts. Verify the digest on download.

Run candidate checks against locally staged packages before promotion. After a separately authorized release, rerun using actual public assets. The current driver interface is `packaging/smoke/package-smoke slskdn <channel> <version> --arch <arch>`. Use it on disposable targets only. Check its JSON, JUnit and log outputs against observed behavior, including a negative test with a missing executable.

## W08

**Give the core experience a short path** · [6 tasks](slskdn-remediation-register.md#w08)

Reuse the existing setup health model, navigation and interface locale tests. Offer a reversible core view with Search, Browse, Transfers, Messages and Settings. Preserve deep links and keyboard access. Changing navigation must leave network services and public DHT untouched. A separate, explicit network preset may change those settings with preview and undo.

- First-run flow should cover credential recovery, public discovery, writable downloads and optional read-only shares. Allow skip and resume. Test a successful first download without sharing a library and a successful first upload from a read-only folder.
- Recalculate catalog and translation key counts from shipping data. Separate machine drafts from reviewed translations. Audit long strings, pluralization, RTL and translated errors. Expand acronyms on first use. Link each network description to its control.
- Exercise keyboard-only login, search, modal dismissal, transfer cancellation, DHT changes and focus after reconnect. Check zoom, high contrast, mobile widths, reduced motion and native screen readers. Record OS, browser, assistive technology and any manual gaps. Keep automated accessibility results separate.
- Generate screenshots from the tested build with synthetic content. Include desktop and narrow layouts, show optional features separately and remove stale assets. Measure first-transfer success and task time with new users when available. Leave user-study claims open without observations.

## W09

**Keep the public record accurate** · [8 tasks](slskdn-remediation-register.md#w09)

1. Use one reproducible case per symptom. Record the reported version, last known good version, duration, test environment, failing evidence, change SHA, verification result and first shipped version. Keep automated checks identifiable. After a failed retest, consolidate follow-up and get human review before another closure claim. Prepare external replies separately.
2. Reconcile the historical 340-row ledger, beginning with ten Accepted and one Fixed entries. Verify current relevance. Link recurring controls to their tests. Rebuild the 63-entry feature inventory from implemented behavior, fixture paths, last successful checks and platform scope. Separate unavailable and experimental UI, engineering controls and moved features. Assign an owner and retirement criterion.
3. Update current project links and generators together. Keep deliberate upstream, historical and registry identifiers intact. Validate relative links, anchors, footer, attribution, package listings and release output. Remove stale claims from active docs. Preserve historical records.
4. Add characterization tests before extracting policy serialization, transfer state or player lifecycle code. Use small changes with observable behavior contracts. Compare output, startup, bundle size and peak memory against W06. Defer unrelated file churn.
5. Produce dated release metrics. Define regression escapes as confirmed regressions first found after shipment. Track repeat reports by symptom, median time to verified resolution, successful upgrades over attempted upgrades, channel lag and closures lacking verification. Separate requests and unknown outcomes. Preserve denominators and link underlying evidence.

## W10

**Verify the exact candidate and the actual rollout** · [2 tasks](slskdn-remediation-register.md#w10)

- Use [docs/CHANGELOG.md](../CHANGELOG.md) as the release source. Keep the breaking Web UI password warning visible from the root changelog. During release preparation, move the relevant entries to the exact dated version heading and deduplicate fragments. Include `SLSKD_PASSWORD`, `web.authentication.password`, YAML precedence, temporary password rotation, Docker recreation, Flatpak recovery, unchanged Soulseek password and integration updates. Preserve public DHT default and disable instructions.
- Run the existing gate on a compatible disposable runner. Capture both successful full CI jobs for the exact candidate using the existing CI dispatch with `action=ci` and `runner_pool=public` when supported. Preserve native targets and runner restrictions. Verify the exact source SHA after any metadata changes. Repeat affected work if the candidate changes.
- Inspect generated release text, package manifest, upgrade and rollback evidence and preview announcement formatting. This plan creates no release tag. Publishing and sending announcements are separate actions. After an authorized publication, inspect the actual release body, package downloads, announcement destinations and newly installed behavior. Record channels that lag or fail, then roll back or hold only the affected channel where safe.
- For a failed rollout, preserve diagnostics, pause promotion, identify affected digests and restore the last qualified artifact and matching backed-up state. Reverify private binding, authentication, file integrity and basic transfers before resuming. Never withdraw the password warning during rollback.

Run the following at release preparation with `VERSION` set to the actual logical version from the dated changelog section. These commands validate the notes without creating a tag.

```bash
set -eu
notes=$(mktemp)
bash scripts/generate-release-notes.sh "${VERSION:?Set the logical version}" "$notes" HEAD
bash scripts/validate-release-notes.sh "$VERSION" "$notes"
python3 scripts/test_release_notes.py
python3 scripts/test_release_gate_run.py
bash packaging/scripts/run-release-gate.sh
```

## Evidence and completion

Use **Open → In progress → Implemented → Verified**. Record **Shipped** separately per channel. Use **Blocked** with a precise unmet requirement, last attempt and next runnable step. For risks disproved by a test, record the test and conclusion. Do not convert a missing environment, a skipped case or a closed issue into a pass. A product decision to decline an opportunity needs a rationale and must remain distinguishable from implementation.

For each register entry, link a durable, sanitized record with the following fields. Keep private paths, credentials, raw support data and production identifiers out of the repository.

| Field | Required content |
| --- | --- |
| Identity | Finding ID, owner, date, state, baseline and tested SHA |
| Case | Platform, version, test data, setup, trigger and expected result |
| Proof | Prior failure or reason for verification, test path, command, run URL, duration, pass/fail/skip counts and observed result |
| Delivery | Package, architecture, digest and first verified shipped version where applicable |
| Recovery | Migration impact, rollback steps, evidence of restoration, residual risk and next action |

Before handing back, account for F01 through F84 exactly once. Report implemented, verified, disproved, deferred, blocked and shipped states separately. Link the commit range, current test runs, remaining platform checks, unresolved long-running cases and publication status. Each promotion claim must be traceable to the tested artifact.
