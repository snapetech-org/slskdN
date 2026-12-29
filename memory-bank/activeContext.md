Y��x-���jם��i��+��j[h��ܢ���7�^��ͼo+^����ם## Current directive — Council scan retirement — 2026-10-26

Semgrep and Trivy own broad source, dependency, secret, and configuration
scans. The Council candidate scanner, generated active-bughunt reports, and
candidate backlog/count gates are retired. Keep the focused remediation,
boundary, and behavior-regression checks for confirmed findings. Older backlog
and scanner notes below are historical records, not current work instructions.

## Current work — November 2026 .NET security servicing — 2026-11-12

The current `main` head is `c5629f268`. Microsoft's November 10 advisories
require .NET 10.0.15 runtime and package updates, SDK 10.0.404, and patched
VSTest packages. The working branch is `codex/cve-remediation-20261112` and
contains synchronized app, test, container, Flatpak, workflow, validator, and
release-note updates. GitHub currently reports no open Dependabot,
code-scanning, or secret-scanning alerts; the new Microsoft advisories appeared
after the previous dependency scan. Release and exact-head validation remain
pending on private ephemeral JIT runners. Do not create a stable tag before
the pushed `main` head passes the current release gate.

## Historical snapshot — Localization PR #360 — 2026-10-15

PR #360 contains the 12-locale UI coverage and Arabic rendering fixes. The
follow-up closes the remaining identified Network display gaps: per-label
translations, regionalized peer and sequence counts, relative timestamps,
stable mesh security warnings, and localized backfill progress. All twelve
catalogs now have 5,475 matching keys (65,700 translated values), with nonempty
entries and matching placeholders. The README and maturity draft are identical.

Follow-up validation passed the focused Network suite (15/15), ESLint for the
changed Network component, the Web UI production build, catalog key/value and
placeholder parity, and the README maturity audit. Fresh exact-head hosted CI
must be checked after the PR branch is updated. The broad Web UI suite and .NET
suite were not rerun for this JavaScript-only follow-up.

Broader raw API-error flows and fluent-speaker review remained open and were
tracked in `docs/localization-roadmap.md`. The earlier Agent VM review covered
Arabic metrics and downloads at mobile and desktop widths; that follow-up had
not had a fresh browser pass and did not claim app-wide RTL support. This
snapshot predates the current November 2026 security and release work.

## Historical snapshot — Stable `.351` release validation — 2026-10-14 01:28 UTC

The `.351` feature and documentation work is on `main`, including the README
and feature/API/configuration guides. Exact-head CI and Nix smoke run
`38493466154` passed on SHA `03c352d32f7a31581dc29b8f34d33bffb0977405`.
The release verifier initially rejected this valid run because GitHub returned
the canonical `snapetech-org/slskdN` name while the checkout uses the
`snapetech/slskdN` alias. The verifier now checks the fork's pinned repository
ID, confirms the alias resolves to it, and validates the run against that ID.
Regression coverage passes 8/8, release-note preview passes, and `./bin/lint`
completed. The remediation baseline stopped at the expected branch-sync guard
because the two verifier-fix commits are not pushed yet.

At that snapshot, the feature tree was untagged, exact-head CI and Playwright
E2E were still required, and no live DHT/VPN credentials or profile were
available. Those release instructions were specific to October 14 and are
superseded by the current November 2026 release work above.

## Prior state — Stable `.351` security release candidate — 2026-10-13 22:13 UTC

The SignalR denial-of-service advisory is fixed by updating the complete
first-party .NET dependency graph and bundled Flatpak runtime to .NET 10.0.13.
Workflow SDK pins use 10.0.402; the supported global SDK floor remains
10.0.100. The new scanner inspects every `.csproj` under `src`, `tests`, and
`tools` and was proven to fail on a vulnerable transitive dependency.

The full local Release build and 6,227 tests pass; performance and VPN-agent
builds, formatting lint, packaging metadata, release-note validation, and local
identity checks also pass. The candidate is locally six commits ahead of
`origin/main`. Next: push to `snapetech/slskdN`, run exact-head hosted CI and
Playwright E2E, then use the guarded `.351` release-tag flow and verify assets.
No public DHT/VPN test credentials are configured; any live network test must
remain out of scope unless suitable credentials/profile are available.

### Next Steps

- Push the validated `.351` candidate after verifying the GitHub target.
- Require successful hosted CI and browser E2E for the exact pushed SHA.
- Create the authorized stable tag and verify all published assets.
- Update the Flatpak application asset reference once the `.351` asset is
  published and its checksum is available.

## Current state — Stable `.350` publication follow-through — 2026-10-13 08:51 UTC

Stable release `2026101222-slskdn.350` is published with 13 assets; all six
platform archives and checksums verify. Publisher recovery succeeded for AUR
source and binary packages, COPR, container registries, and Nix metadata/smoke.

Hosted `workflow_dispatch` run `38365844172` passed on branch head
`62f2f95f67bb11e8fc62571d5e137b3b74af5a38`: 15/15 selected release-gate tasks,
7,344 active cases, zero failures or blockers, three browser E2E exclusions,
and successful Nix package smoke. The prior branch-sync failure was caused by
`main` advancing after checkout. The refreshed local remediation baseline
passes with 12,811 review candidates.

The exact `.350` Jammy source is `Published` and its build log completed, but
Launchpad's build API still says `Uploading build`; the exact binary is absent
from all 331 published-binary records and the current Jammy amd64 apt index.
The release waiter timed out after repeated API SSL timeouts. Do not resubmit
the accepted source while publication is unresolved.

### Next Steps

- Recheck Launchpad's exact binary publication state and apt index read-only.
- Keep PR-specific runner routing and main manual-dispatch validation as a
  separate follow-up.

## Prior state — Runner trust and scan gates — retired 2026-10-16

This describes the retired configuration. All workflows now use GitHub-hosted
runners, and the private GitHub Actions runners have been removed from
`kspls0` and `kspld0`. The routing and runner-group plans below are historical.

PR #357 already isolates runner-owned temporary storage in Linux self-hosted
jobs and scopes release write permissions to the publisher. This follow-up
removes blanket failure suppression from the test and scan workflow, pins its
external actions across workflows, and makes high/critical dependency and image
findings fail their scan jobs. The repository's default workflow token is now
read-only. The standalone load harness remains on hosted Linux after the prior
local SIGBUS.

The merged `68b36d3` validation run executed 15/15 tasks and failed two checks
because `main` advanced during the run; the release-branch-sync check and the
remediation baseline's nested copy both saw the checkout behind origin/main.
A fresh full run for `252e92f` is pending. Earlier Web unit-test failures and
the load-test SIGBUS still require exact-head hosted verification. Focused
workflow policy, runtime matrix, YAML, and diff checks pass on the PR branch.

### Next Steps

- Verify non-`snapetech` pull requests select hosted runners and all external
  contributors remain approval-gated.
- Verify trusted pull requests and main pushes can use either local host where
  their workflow labels match.
- Rerun exact-head CI and report actual task counts, skips, exclusions, and
  scanner findings separately.
- Keep the future Free-organization migration plan current and check billing
  remains $0 before any transfer.

## Current state — Stable `.349` released; issue and release-gate follow-up complete — 2026-10-11 23:30 UTC

Issue #352 is fixed and closed. Active transfer lookups use matching SQLite
partial indexes, completed transfer retention is bounded, and event/search
history is capped. Every first-party project targets `net10.0`; MonoTorrent's
`net8.0` and Mono.Nat's compatible `net6.0` selections are dependency assets.

Stable release `2026101120-slskdn.349` completed successfully. All six platform
archives and checksums verified; Linux binary, bundled Web marker, VPN helper,
Docker publishers, and exact Jammy PPA package checks passed. The release run is
green: https://github.com/snapetech-org/slskdN/actions/runs/38177352194. Issue #352
is closed. There are no open issues or PRs and zero open CodeQL, Dependabot, or
secret-scanning alerts.

The Launchpad publication waiter now queries by binary package name, then
matches exact version, Published status, and Ubuntu series locally. The mock
regression and live `.349` check pass. The refreshed red-team backlog count is
12,564; four new matches from mock API response fixtures are classified as
test data. Gotchas `0z1759` and `0z1760` document the Launchpad query and
test-only count pitfalls.

The synchronized tree passes the full release gate (14/14; zero failures or
blockers), including 5,752 Release unit tests, 74 backend regressions, 40
integration smoke tests, web tests/build, and `./bin/lint`. Web browser E2E
phases remain excluded by the release-gate plan. All code, release-note, and
memory updates are pushed; the worktree is clean.

## Next Steps

- No active work remains for issue #352 or stable `.349` release remediation.
- Keep broad discovery queues and evidence/design-gated product follow-ups
  tracked separately; candidate counts are not confirmed defect counts.

## Prior state — Continue search control and UI affordance remediation — 2026-10-06 00:53 UTC

The .NET 10 audit remains complete: all first-party app, test, and build-tool
projects under `src`, `tests`, and `tools` target `net10.0`. MonoTorrent's
upstream project/package asset is `net8.0`, which the app can consume. Its
Mono.Nat 3.0.4 dependency has `net6.0` and .NET Standard assets; the `net10.0`
restore selects its compatible `net6.0` asset. This does not change the app's
target. The vendored slskNet.Runtime mirror remains at its pinned upstream
target under its source-sync contract.

TransferTable's selected Retry, Cancel, and Remove actions now have Semantic UI
popups describing their effect and selection scope. The request-details modal
Save, Cancel request, and Close controls now use tooltip-backed buttons,
including hover help while Save is disabled. The focused tests pass 6/6; the
full web suite passes 1,234 tests; web lint, production build, full .NET Release
tests (6,109), and `./bin/lint` pass. Release-note preview from `.344` includes
the transfer UX fragment. Commits `ca517a3ba`, `660e9f847`, and `2b99f92c0`
are pushed to `snapetech/slskdn`; the complete post-push remediation baseline
passes with review counts at 215 callback/event, 426 remote-text, 12,414
red-team, and 834 mutable-ownership candidates.

The follow-on search UI pass adds explanations to Advanced Search presets and
Apply/Cancel, all Soulseek Native Discovery profile/recommendation actions, and
album completion Refresh. Focused UI tests pass 10/10; the full web suite passes
1,238 tests, web lint/build, `./bin/lint`, and `git diff --check` pass. Release-
note preview, product commit/push, and the post-push baseline remain for this
batch. A broad JSX scan found 179 `Button` candidates without a same-file
`Popup` ancestor or `TooltipButton` alias; composed/caller-wrapped controls
create false positives, so this is a triage queue rather than a confirmed
defect count.

The shared policy collection fix and prior diagnostic hardening are pushed and
the post-push baseline passed. Stable `.344` is immutable and its six platform
archives/support assets pass checksum and version verification. Its exact
Launchpad source is Published, but Jammy AMD64 remains `Needs building`. The
`.344` PPA job failed after timing out at 10,800 seconds; its exact binary has
not been built or published. Do not submit `.345` until that artifact is
published, then run the guarded stable release gate and verify hosted
publishers/artifacts. Continue classifying confirmed code-backed findings;
broad scanner counts remain review queues, while T-908 lifecycle, global Party
ID authority, accessibility, WAN/resource measurements, hidden-tab throttling,
and the original frontend network-change cause remain evidence-gated.

## Prior state — Freeze shared policy collections — 2026-10-06 00:22 UTC

The .NET 10 audit is complete: every first-party app, test, and build-tool
project under `src`, `tests`, and `tools` targets `net10.0`. MonoTorrent's
upstream project and selected package asset target `net8.0`, which the .NET 10
consumer supports. No active first-party `.NET 6` target was found. The
vendored slskNet.Runtime projects remain at their pinned upstream `net8.0`
targets under the repository's source-sync contract.

The DHT/mesh, HTTP middleware, and startup diagnostic fixes with gotchas
`0z1697`–`0z1702`, release notes, and inventories are pushed through
`d438b47cb`; the post-push remediation baseline passes. This batch closes a
public-ownership finding: 13 shared static policy collections could be
mutated through exposed arrays. Path/file filters, honeypot/capability lists,
FLAC recognition, privacy bucket sizes, Soulseek metadata, VPN ingress CIDRs
and prefixes, coverage policy, and `Database.List` now use read-only wrappers
or isolated snapshots. Mutation and preservation regressions pass 3/3; the
complete Release suite passes 6,109 tests (74 application, 5,746 unit, 289
integration), `./bin/lint` passes, and the .NET 10 VPN agent builds with zero
warnings. The first full-suite run had one allocation-budget failure that
passed six isolated runs and the complete suite rerun.

The latest council report has 215 callback/event, 426 remote-text, 12,414
red-team, and 834 mutable-ownership candidates. These are review queues, not
confirmed bugs. The policy fix, regressions, security release fragment, and
source guard are pushed at `08b080cd1`; the `.344` to `HEAD` release-note
preview and full post-push remediation baseline pass. Continue classifying
confirmed code-backed findings.

Stable `.344` is immutable and its six platform archives/support assets pass
checksum and version verification. The exact Launchpad source is Published,
but its Jammy AMD64 build remains `Needs building`; the hosted workflow has
only its PPA publisher job outstanding. Do not submit `.345` until that exact
binary is built and published. Then run the guarded stable release gate and
verify all hosted publishers and artifacts. Continue confirmed code-backed
remediation; T-908 lifecycle, global Party ID authority, accessibility,
WAN/resource measurements, hidden-tab throttling, the original frontend
network-change cause, and broad review queues remain open or evidence-gated.

## Prior state — Harden Pod storage and content API diagnostics — 2026-10-05 22:50 UTC

First-party application, test, and build-tool projects target `net10.0`.
MonoTorrent supplies the compatible `lib/net8.0` package asset; no active
project or selected MonoTorrent asset needs retargeting. The vendored
slskNet.Runtime tree must remain synchronized with its pinned source and
declared patch set.

Pod content validation, metadata lookup, and recording search propagate caller
cancellation. Provider errors retain their best-effort fallback behavior;
remote exception text, content IDs, and unsupported search-domain log values
are escaped. SQLite Pod persistence and DHT publish failures now log escaped
exception text without attaching raw exception objects. Pod, peer, and channel
identifiers are escaped at the log boundary. Content-linked Pod creation uses
the same safe exception format while keeping API responses and rollback
behavior unchanged. Pod reads, creates, updates, deletes, and joins propagate
caller cancellation; transaction rollback remains possible after caller
cancellation, and post-commit publication no longer triggers rollback
handling. Focused Pod tests pass 22/22, including storage cancellation,
publish cancellation, and escaped publish failures. The complete Release
solution passes 6,101 tests (74 application, 5,738 unit, 289 integration),
`./bin/lint`, the active-council count gate, and the Pod logging safety guard.
The first run had two load-sensitive background DHT test timeouts; both passed
in isolation, and raising their test-only startup budgets made the full suite
pass. Gotcha `0z1691` records that failure mode. The latest discovery queues
are 215 callback/event, 426 remote-text, 12,362 red-team, and 828
mutable-ownership candidates; those are review queues, not confirmed bug
counts. The first full run hit a full `/tmp`; the isolated `/dev/shm` rerun
passed.

Product, test, changelog, and release-note commits are pushed to
`snapetech/slskdN` at `769d97da3`. The full remediation baseline passed its
substantive checks after push but found the active backlog count stale at
12,358; the latest scanner reports 12,362. The post-`.344` release-note
preview passes with three user-facing bullets. `.344`'s release and all
platform assets are published; every hosted job except `Publish to PPA (Main)`
has succeeded. The local artifact verifier confirmed all six archives,
published checksums, and required support files. Stable `.344` is immutable.

### Next steps at 22:50 UTC

Commit and push the backlog count correction, rerun the full remediation
baseline, and verify `.344` PPA publication. Then run the release helper for
stable `.345` and verify its hosted publishers and artifacts. Continue
classifying confirmed code-backed findings. T-908 lifecycle, global Party ID
authority, accessibility, WAN/resource measurements, hidden-tab throttling,
frontend network-change root cause, and broad candidate queues remain open or
evidence-gated.

## Previous state — Preserve cancellation across Pod APIs — 2026-10-05 21:29 UTC

The .NET 10 review is complete: first-party `src`, `tests`, and `tools`
projects target `net10.0`; the application selects MonoTorrent's compatible
`lib/net8.0` package asset. Existing `.NET 6` references belong to compatible
transitive dependency assets or historical notes. Retargeting the vendored
slskNet.Runtime tree is rejected by its upstream-sync baseline and was fully
reverted; no relevant TFM change remains.

Preserved caller cancellation across all 13 native Pod actions, four Pod
content-linking actions, and shadow-index lookup. Added three controller
regressions and `check-pod-controller-cancellation.sh`; the focused Release
controller suites pass 41/41 and the source guard passes. The full Release
suite passes 6,088 tests (74 application, 5,725 unit, 289 integration),
`./bin/lint`, the remediation baseline, and release-note preview pass. The
active review queues are 215 callback/event, 426 remote-text, 12,355 red-team,
and 828 mutable-ownership candidates; those counts describe review work, not
confirmed bug totals.

The gotcha, Pod fix, release documentation, and memory records are committed
and pushed; local `main` matches `origin/main`. Stable `.344` tag
`build-main-2026100520-slskdn.344` points to its earlier pre-Pod-fix commit.
After hosted-runner assignment delays, tag parsing succeeded and its Release
Gate is running; no artifacts or release publication are available yet.

## Next steps

Verify every required `.344` publisher and artifact, then continue classifying
and fixing confirmed source candidates for the next stable release. T-908
lifecycle, global Party ID
authority, accessibility, WAN/resource measurements, hidden-tab throttling,
frontend network-change root cause, and broad discovery queues remain open or
evidence-gated.

## Current state — Prepare stable `.343` release — 2026-10-05 19:12 UTC

Stable `.342` remains published. Framework alignment is already complete:
first-party projects under `src`, `tests`, and `tools` target `net10.0`, and
MonoTorrent resolves its compatible `net8.0` package asset. The `.NET 6`
reference is historical; no relevant active project or selected MonoTorrent
asset needs a target-framework upgrade.

The next confirmed mesh-search defect is implemented locally. Inbound mesh
search now preserves caller cancellation before work, while awaiting the
search task, and during result ordering/content mapping. Mesh request IDs,
local filenames, and exception details are escaped at diagnostic boundaries;
wire correlation values remain unchanged. The focused handler suite passes
14/14, and `scripts/check-mesh-search-safety.sh` is registered in the
remediation baseline. I2P SAM's five-second deadline now covers connect and
the full HELLO write/flush/read sequence; the stalled-bridge regression passes.
Rescue service and guardrail logs now escape caller filenames and IDs, and
exception text is written as escaped fields rather than attached exception
objects; its CR/LF regression passes. These three fixes have Unreleased
fragments and changelog entries. Startup logger callback failures now escape
both rendered log text and exception messages before writing stderr; its
callback-failure regression passes. Pod routing now escapes router IDs/errors
and exception text, and its four asynchronous actions rethrow caller
cancellation; captured-log and cancellation regressions pass (12/12 focused
suite). Kademlia FIND_NODE, FIND_VALUE, PING, and STORE diagnostics now escape
remote addresses, error replies, and exceptions; the focused suite passes
19/19. The initial fixes cover mesh search, I2P probe timeouts, rescue logs,
startup log fallback, Pod routing, Kademlia RPCs, Pod backfill, mesh signature
failures, user-block usernames, cover-traffic failures, and NAT probes. Focused
test suites pass 14, 1, 1, 1, 12, 19, 4, 2, 3, 30, and 2 tests respectively.
Each fix has a release-note fragment and Unreleased changelog entry.
NAT detection now rethrows caller cancellation through STUN and HTTP probes,
and writes network exceptions as escaped strings; mocked regressions pass.
The full Release suite passes 6,075 tests (74 application, 289 integration,
5,712 unit), and `./bin/lint` passes. Active backlog and council sweep checks
pass. The remediation baseline passed every substantive check and stopped only
at its final branch-sync guard because these changes have not been pushed yet.
The Unreleased notes are now grouped under the `.343` changelog heading.
Commits, push, the guarded release gate, tag build, and artifact verification
remain pending; broader candidate queues and evidence-dependent work stay open.

Current discovery counts are 215 callback/event, 426 remote-text, 12,328
red-team, and 828 mutable-ownership candidates. These are review queues, not
confirmed bug counts. T-908, global Party ID authority, device and browser
accessibility, WAN/resource measurements, hidden-tab throttling, and the
original startup network-change cause remain gated on their documented
implementation or external evidence.

## Next steps

Commit the validated fixes and release notes, verify the GitHub target, push
all repository changes, run the guarded `.343` release helper, and verify the
published release artifacts and required platform publication jobs. Continue
the broader discovery queues and evidence-dependent work after release.

## Current state — Publish and verify stable `.342` — 2026-10-05 17:28 UTC

Stable `.342` is published at
https://github.com/snapetech-org/slskdN/releases/tag/2026100514-slskdn.342 from
tag `build-main-2026100514-slskdn.342`. The ten mesh and Pod findings are
committed and pushed. Full Release tests pass 6,043 (74 application, 289
integration, 5,680 unit); `./bin/lint`, the .NET runtime/package matrix,
active-council check, and local identity check pass. All first-party projects
under `src`, `tests`, and `tools` target `net10.0`; MonoTorrent contributes a
compatible `net8.0` package asset, with no active .NET 6 target.

The release gate, six platform archive checks, SHA256 manifest, required
support files, Linux binary version, VPN helper, Web marker, package metadata,
and container publication were verified. Docker Hub and GHCR expose the same
multi-architecture image index; GHCR's versioned omnibus image is published
for linux/amd64. Launchpad's Jammy amd64 package
`2026100514.slskdn.342-1ppa202610051459~jammy` is built and published; both its
Launchpad binary record and public apt index show the exact version.

The tagged workflow's PPA wait is a false negative: Launchpad's
`getPublishedBinaries` returns the exact published package when filtered by
version, while the `exact_match=true` query lagged the public apt index. Gotcha
`0z1659` was committed before fixing
`scripts/wait-for-launchpad-ppa-publication.sh` to perform the exact-version
comparison locally. The corrected waiter passes against the published `.342`
package. The fix and an Unreleased operational note are pushed to `main`. The
immutable tag run later completed successfully after Launchpad's exact-match
query caught up; all hosted jobs are green.

T-908 remains fail-closed: the backend fetches but does not seed, the BitTorrent
path does not authenticate allowed peers, and the prototype orchestrator is
not the production transfer owner. Keep activation deferred until the
protocol, peer authorization, production lifecycle owner, and two-peer proof
exist. Other evidence-dependent follow-ups remain tracked.

## Next steps

Continue the whole-product remediation from tracked work; do not claim T-908
or external evidence tasks complete without their required implementation and
proof.
 — 2026-10-05 12:57 UTC

Stable `.341` is complete. Build tag
`build-main-2026100511-slskdn.341` and release
`2026100511-slskdn.341` point to commit `68a7cf846`; the public release is
[available on GitHub](https://github.com/snapetech-org/slskdN/releases/tag/2026100511-slskdn.341).
The guarded release gate passed. Its hosted workflow and every package publisher
completed successfully, including Docker, package metadata, and the published
Jammy PPA binary. The release artifact verifier passed checksums for all six
platform ZIPs plus required support files, version output, VPN helper, and Web
marker. The Docker image index contains linux/amd64 and linux/arm64. The
workflow-generated `.341` package metadata commit is fast-forwarded into `main`.

The full Release .NET suite passes 6,015 tests (74 application, 289 integration,
5,652 unit); Web tests pass 1,232/1,232. `./bin/lint`, the .NET runtime matrix,
packaging metadata, remediation baseline, local identity checks, release notes,
and published artifact checks pass. All first-party projects target `net10.0`;
MonoTorrent resolves to its compatible `lib/net8.0` asset. No active .NET 6
project or selected package asset remains.

The cancellation audit continued through signal handling, Mesh RPC/DHT/sync,
routing/transport, discovery, scenes, health checks, MediaCore/music lookups,
and multi-source HTTP request cancellation. Request cancellation now stays out
of ordinary errors/fallback paths while existing partial-result behavior is
preserved where intended.

Remaining evidence-dependent work stays open: T-908 needs a real production
swarm-job owner and end-to-end sender/cancel/manager lifecycle; global Party ID
authority, physical/browser assistive-technology coverage, representative
WAN/resource behavior, the frontend network-change root cause, and broad
discovery queues need their documented code or external evidence.

## Current state — Refresh remediation inventory and resume stable `.341` — 2026-10-05 11:29 UTC

The complete 82-commit remediation branch was pushed to `snapetech/slskdN` and
branch sync passed. The first guarded `.341` attempt validated the target,
branch, release notes, and packaging, then stopped before product tests because
the durable candidate counts were stale. The active backlog now records 214
callback/event and 12,309 red-team candidates; the dedicated check passes all
six counts. Only backlog and status documentation changed in this refresh.

Full Release .NET tests pass 6,015 (74 application, 289 integration, 5,652
unit), lint passes, and the .NET runtime/package matrix confirms the app and
first-party projects use .NET 10 while MonoTorrent selects its compatible
.NET 8 asset. Release notes for `2026100511-slskdn.341` validate with 50
highlights/bullets assembled from the versioned changelog and 26 fragments.

Next: commit and push the backlog refresh, rerun the guarded `.341` release
gate, and create/publish the stable tag only if the complete frontend, backend,
packaging, and integration gates pass. T-908 production job ownership, global
Party ID authority, assistive-technology device/browser coverage, WAN/resource
evidence, and broad discovery queues remain open until their prerequisites are
met.

## Current state — Validate cancellation remediation and prepare stable `.341` — 2026-10-05 11:22 UTC

Stable `.340` is published. The post-release work continues whole-product
reliability remediation, with cancellation now preserved through signal
senders/receivers and subscribers, mesh routing/RPC/DHT/sync/health/publishing,
overlay and privacy transports, discovery and scene lookup, descriptor/music
metadata operations, Soulseek health, and multi-source HTTP request handling.
Focused regressions cover the changed boundaries. Full Release `dotnet test`
passes 6,015 tests (74 application, 289 integration, 5,652 unit); `./bin/lint`,
the .NET runtime matrix, packaging metadata validation, and the active
remediation checks pass. The baseline's final branch-sync assertion is pending
the authorized push.

The MonoTorrent framework question is settled: all first-party projects under
`src`, `tests`, and `tools` target `net10.0`; MonoTorrent supplies a compatible
`lib/net8.0` asset, and no active project or selected MonoTorrent asset targets
.NET 6. No dependency upgrade is needed. The `.340` to candidate release-note
preview is valid, and the `.341` version section is prepared in
`docs/CHANGELOG.md`.

Next: commit release and memory records, reverify `snapetech/slskdN`, push all
committed local `main` work, run the guarded stable `.341` release gate, create
the tag, and verify published artifacts. Keep T-908's missing production job
lifecycle, global Party ID authority, physical/browser assistive-technology
speech, WAN/resource evidence, and broad discovery queues open until their
code or evidence prerequisites are met.

## Current state — Commit remediation records; prepare `.340` release — 2026-10-05 05:43 UTC

Stable `.339` remains the latest release. The current code batch fixes a
shared-origin service-worker cleanup bug, preserves constrained multi-source
planner capacity, aligns .NET 10 source-build instructions, and escapes
caller, peer, protocol, path, hash, and exception diagnostics across Search,
Mesh, signals, Swarm, streaming, transfers, MediaCore, and VirtualSoulfind.
Sanitization is restricted to log arguments; searches, routing, verification,
transfers, and filesystem inputs retain their original values. Focused protocol
and privacy log tests pass 9/9.

Every first-party project under `src`, `tests`, and `tools` targets `net10.0`.
MonoTorrent `3.9.0-alpha.unstable.rev0000` resolves its compatible
`lib/net8.0` package asset; the `.NET 6` reference in ADR-0001 is historical
and describes the older package. The vendored slskNet.Runtime library remains
on .NET Standard targets for compatibility; its standalone examples and test
suite are separate from the slskd solution.

Validation passes: full Release .NET suite 5,938 tests (74 application,
5,575 unit, 289 integration); full Web suite 1,232 tests across 187 files;
Web lint and production build; `./bin/lint`; .NET runtime matrix; active
backlog, local-identity, and whitespace checks. A full-suite-only 15-second
overlay listener timeout was reproduced as load-sensitive; after increasing
the bounded harness budget to 30 seconds, the focused case and complete suite
passed.

The service-worker change, historical MonoTorrent status clarification,
integration-listener test budget, and backend diagnostics/planner batch are
committed locally. The `.339` to `.340` release-note preview includes the
release fragments for these changes and the earlier local remediation work.
The documentation status update and changelog cut remain before the guarded
release gate. Next: commit the records, cut the `.340` changelog section,
verify the GitHub target, push `main`, run the authorized tag flow, and verify
published artifacts.

The full-product initiative remains active. T-908 sender/job lifecycle,
cross-node Party ID arbitration, actual hidden-tab throttling, physical
assistive-technology speech, representative WAN/resource evidence, the
original frontend `ERR_NETWORK_CHANGED` cause, and broad discovery queues stay
tracked as follow-ups.

## Current state — Continue whole-product remediation; prepare `.340` — 2026-10-05 02:27 UTC

Stable `.339` remains the latest published release. The transfer diagnostics
batch is committed locally in `81af65cbd`, and Pod membership/message routing
and chat bridge diagnostics are committed locally in `d3090faa1`. The current
batch extends Pod log hygiene into message signing, SQLite message
storage/search, and SQLite messaging: external IDs, validation reasons, route
errors, and full exception text are sanitized only when logged. Regression
tests verify escaped message and pod IDs while preserving their source values.
Full Release tests pass 5,923 (74 application, 5,560 unit, 289 integration);
`./bin/lint`, active-backlog, local-identity, and whitespace checks pass. The
current implementation, two Pod tests, release note/changelog, and backlog
refresh are validated but not yet committed or pushed. Gotcha `0z1578` is
committed separately.

All first-party projects under `src`, `tests`, and `tools` target `net10.0`.
MonoTorrent `3.9.0-alpha.unstable.rev0000` resolves to its compatible
`lib/net8.0` asset; no project TFM or selected MonoTorrent asset targets
`.NET 6`. No framework change is needed.

Next: commit this Pod signer/storage batch, then continue auditing
VirtualSoulfind search/download diagnostics and other remaining
remote-text boundaries. Keep T-908 fallback lifecycle, global Party ID
ownership across disjoint DHT views, actual background-tab timer throttling,
WebKit/Orca and physical assistive-technology speech, representative
WAN/resource evidence, the original frontend `ERR_NETWORK_CHANGED` cause, and
broad discovery queues open until their required code or external evidence
exists. Do not cut `.340` yet.

## Previous state — Continue whole-product remediation; prepare `.340` — 2026-10-05 02:14 UTC

Stable `.339` remains the latest published release. Transfer diagnostics are
committed locally in `81af65cbd` with a regression that checks escaped peer
fields while preserving the original request filename. The next batch hardens
Pod membership, message verification/routing, signature, and Soulseek chat
bridge logs. It preserves message contents and routing inputs and includes a
captured structured-log regression for Pod/channel ID escaping. Focused Pod
coverage passes 1/1; full Release tests pass 5,922 (74 application, 5,559
unit, 289 integration), `./bin/lint`, active-backlog, local-identity, and
whitespace checks pass. The Pod code, release note, changelog, task/progress
updates, and backlog refresh are validated but not yet committed or pushed.
Gotchas `0z1576` and `0z1577` are committed separately.

All first-party projects under `src`, `tests`, and `tools` target `net10.0`.
MonoTorrent `3.9.0-alpha.unstable.rev0000` resolves to its compatible
`lib/net8.0` asset; no project TFM or selected MonoTorrent asset targets
`.NET 6`. No framework change is needed.

Next: commit this validated Pod batch and continue the remote-text audit with
message signing, SQLite Pod storage, and VirtualSoulfind search/download
diagnostics. Keep T-908 fallback lifecycle, global Party ID ownership across
disjoint DHT views, actual background-tab timer throttling, WebKit/Orca and
physical assistive-technology speech, representative WAN/resource evidence,
the original frontend `ERR_NETWORK_CHANGED` cause, and broad discovery queues
open until their required code or external evidence exists. Do not cut `.340`
yet.

## Previous state — Continue whole-product remediation; prepare `.340` — 2026-10-05 02:01 UTC

Stable `.339` remains the latest published release. The transfer diagnostics
batch now escapes usernames, remote filenames, paths, policy text, and full
exception details across download/upload enqueue, retry, completion,
auto-replace, content verification, multi-source APIs, and Pod/Scene download
actions. Sanitization is applied only to log arguments; transfer behavior and
returned values retain the original input. A captured-log regression verifies
CR/LF escaping and unchanged failed-filename output. Full Release tests pass
5,921 (74 application, 5,558 unit, 289 integration); `./bin/lint`, active
backlog, local-identity, and whitespace checks pass. The transfer code, test,
release note, changelog, and backlog refresh are validated but not yet
committed or pushed. Gotchas `0z1573`–`0z1575` record the boundary and two
implementation review failures.

Every first-party project under `src`, `tests`, and `tools` targets
`net10.0`. MonoTorrent `3.9.0-alpha.unstable.rev0000` resolves to its
compatible `lib/net8.0` asset; no project TFM or selected MonoTorrent asset
targets `.NET 6`. No framework change is needed.

Next: commit this validated transfer batch, then continue the remote-text audit
with PodMessaging and ChatBridge diagnostics. Keep T-908 fallback lifecycle,
global Party ID ownership across disjoint DHT views, actual background-tab
timer throttling, WebKit/Orca and physical assistive-technology speech,
representative WAN/resource evidence, the original frontend
`ERR_NETWORK_CHANGED` cause, and the broad discovery queues open until their
required code or external evidence exists. Do not cut `.340` yet.

## Previous state — Continue whole-product remediation; prepare `.340` — 2026-10-05 01:25 UTC

Stable `.339` remains the latest published release. The provider and
persisted-search diagnostics batch now escapes caller-supplied search text,
pod identifiers, and exception details in bridged, Scene, Pod, pod-message
FTS, pod-discovery, content-lookup, and local shared-file log paths. Original
search values still drive provider behavior and results. Gotcha `0z1571`
records the search-boundary sweep; `0z1572` records preserving full stack
context when sanitizing exception details.

Focused Scene provider and pod-message tests pass 10/10. Full Release tests
pass 5,920 (74 application, 5,557 unit, 289 integration); lint, active-backlog,
local-identity, and whitespace checks pass. The implementation and release
note are ready to commit; the work is not yet pushed.

Every first-party project under `src`, `tests`, and `tools` targets
`net10.0`. MonoTorrent `3.9.0-alpha.unstable.rev0000` resolves to
`lib/net8.0` for the application, and no `.NET 6` project TFM or selected
MonoTorrent asset exists. Other compatible dependencies can still ship lower
TFM assets.

Next: commit this validated batch and continue the remaining transfer
diagnostic sweep and code-backed product remediation. Keep T-908 fallback
sender/receiver lifecycle, global Party ID ownership across disjoint DHT
views, actual background-tab timer throttling, WebKit/Orca and physical
assistive-technology speech, WAN/resource evidence, the original frontend
`ERR_NETWORK_CHANGED` cause, and broad discovery queues open until their
required code or external evidence exists.

## Previous state — Continue whole-product remediation; prepare `.340` — 2026-10-05 01:05 UTC

Stable `.339` remains the latest published release. The search-diagnostics
batch is committed and pushed at `63a95c1bf`; no `.340` tag exists. The current
post-`.339` batch hardens application-level Soulseek event, transfer, browse,
and Pod-message diagnostics and adds a captured-log regression for download
denial events.

Every first-party project under `src`, `tests`, and `tools` targets
`net10.0`. MonoTorrent `3.9.0-alpha.unstable.rev0000` resolves to
`lib/net8.0` for the application. There is no `.NET 6` project TFM or selected
MonoTorrent `.NET 6` asset; the old gotcha reference records the package's
previous target before it was upgraded. Other compatible dependencies may
still ship lower-TFM assets.

Focused lifecycle tests pass 17/17; full Release tests pass 5,919 (74
application, 5,555 unit, 289 integration). `./bin/lint` and the active backlog
gate pass. Current queues: 210 callback/event, 479 remote-text, 12,230
red-team, and 822 mutable-ownership candidates. The current implementation,
release note, changelog, backlog, and memory updates are not yet committed or
pushed.

Next: commit and push this batch, then continue remaining code-backed fixes
and the whole-product review. Keep T-908 fallback sender/receiver lifecycle,
global Party ID ownership across disjoint DHT views, actual background-tab
timer throttling, WebKit Orca and physical assistive-technology speech,
representative WAN and sustained-resource measurements, the original
frontend `ERR_NETWORK_CHANGED` cause, and the broad discovery queues open.

## Previous state — Continue whole-product remediation; prepare `.340` — 2026-10-05 00:40 UTC

Stable `.339` is published as
[`2026100423-slskdn.339`](https://github.com/snapetech-org/slskdN/releases/tag/2026100423-slskdn.339).
Its release verifier passed for all six archives, checksums, support assets,
VPN helper, Linux version, and bundled Web marker. Post-`.339` changes remain
unreleased; do not tag `.340` until the continuing remediation is complete.

Every first-party project under `src`, `tests`, and `tools` targets
`net10.0`. MonoTorrent `3.9.0-alpha.unstable.rev0000` resolves to
`lib/net8.0` for the `net10.0` application. There is no `net6.0` project TFM or
selected MonoTorrent `net6.0` asset. Other compatible dependencies can still
ship `net6.0` assets, and the gotcha note describes the earlier MonoTorrent
upgrade from that older asset to `net8.0`.

The current logging batch escapes request search text and related identifiers
in compatibility/native APIs, the search lifecycle, mesh search, and HashDb.
The log-only search snapshot uses the escaped text; application behavior and
returned search values retain the input. Focused tests pass 185/185. Full
Release tests pass 5,917 (74 application, 5,554 unit, 289 integration),
`./bin/lint` passes, and the active backlog gate matches 479 remote-text,
12,230 red-team, 210 callback/event, and 821 mutable-ownership candidates.
Release note, changelog, backlog, and memory records are prepared with the
implementation; changes are not yet committed or pushed.

Next: commit and push this validated batch, then continue the remaining
code-backed fixes and product remediation. T-908 cross-peer fallback sender
and receiver lifecycle, global Party ID claims across disjoint DHT views,
actual background-tab timer throttling, WebKit Orca and physical
assistive-technology speech, representative WAN and sustained-resource
measurements, the original frontend `ERR_NETWORK_CHANGED` cause, and broad
bug-council queues remain open until their required code or evidence exists.

## Previous state — Verify .337; prepare .338 transcode cleanup — 2026-10-04 21:22 UTC

Stable release `.337` is tagged as
[`2026100420-slskdn.337`](https://github.com/snapetech-org/slskdN/releases/tag/2026100420-slskdn.337)
from validated commit `e4c7ab4fa`. Its hosted Release Gate passed, and the
release assets are published. `scripts/verify-release-artifacts.sh` verified
all six archives, support assets, checksums, Linux version output, VPN helper,
and bundled Web marker. Docker and PPA publisher jobs are still running.

The MonoTorrent question is resolved by the active project files: every
first-party project under `src`, `tests`, and `tools` targets `net10.0`.
MonoTorrent `3.9.0-alpha.unstable.rev0000` supplies a compatible `net8.0`
package asset. No active `.NET 6` project target or package asset remains, so
there is no framework upgrade to make.

The next release change fixes Player transcode cleanup. FFmpeg stderr now
drains with `CancellationToken.None`; a `finally` path kills the process tree
when needed and awaits both process exit and stderr completion before the
stream-slot limiters are released. A Linux process-backed test writes 65,536
diagnostic lines before streaming, then cancels and verifies the process has
exited. Focused coverage passes 1/1. Full `dotnet test` passes 5,906 tests
(74 application, 5,543 unit, 289 integration), and `./bin/lint` passes.

The `.338` release fragment and exact changelog section are prepared and
validated with one meaningful highlight. Next: commit and push the transcode
fix and records, wait for the `.337` Docker publisher to finish, run the
guarded `.338` release gate, then verify its published assets.

The broader remediation remains open: T-908 cross-peer fallback sender and
receiver lifecycle; global Party ID claims across disjoint DHT views; actual
background-tab timer throttling; WebKit Orca and physical assistive-technology
speech; representative WAN and sustained-resource measurements; the original
frontend `ERR_NETWORK_CHANGED` cause; and broad bug-council candidate queues.
Do not claim these are solved by local, browser, or release checks.

## Previous state — Post-.336 reliability fixes and .337 release prep — 2026-10-04 20:55 UTC

The guarded stable release is published as
[`2026100417-slskdn.336`](https://github.com/snapetech-org/slskdN/releases/tag/2026100417-slskdn.336),
from validated commit `b479e62a1`; the tag-triggered build is
`build-main-2026100417-slskdn.336`. The hosted release gate passed, all six
platform archives and support files were published, and
`scripts/verify-release-artifacts.sh` verified the checksums and release
contents. The GitHub release workflow has passed its build, archive, Docker,
Chocolatey, AUR, COPR, Nix metadata, Homebrew, and announcement jobs. Nix
automation advanced `main` to `295798647`; this checkout has since accumulated
the post-release reliability fixes described below.

Launchpad published source version
`2026100417.slskdn.336-1ppa202610041807~jammy`; its exact Jammy amd64 binary is
now Published. The GitHub PPA job timed out at 19:42 UTC after the original
5,400-second wait, roughly two minutes before the package appeared. The shared
publication wait now allows three hours so the workflow does not report this
observed late publication as a PPA failure.

Post-release work fixes redirected subprocess output handling in SongID,
AudioSketch, Chromaprint fingerprints, perceptual hashing, the Soulfind bridge,
and obfs4 startup/check paths. Both pipes are drained concurrently; canceled
or failed operations terminate the child process tree, with process-backed
regressions for full pipes and cancellation. The optional Roslyn analyzer now
binds blocking-call and
dangerous-API checks to the actual application compilation; 6,902 app types
produce 88 advisory findings (11 blocking, 17 dangerous API, 60 empty catch),
and source review has not confirmed a defect. Analyzer findings remain
non-gating.

Every first-party project under `src`, `tests`, and `tools` targets `net10.0`.
MonoTorrent `3.9.0-alpha.unstable.rev0000` supplies a compatible `net8.0`
asset; the application remains `net10.0`. Experimental torrent features stay
opt-in and private. Cross-peer fallback checks exact variant ownership and
remains fail-closed because there is no production sender/receiver job path
that owns acknowledgement activation, cancellation, and manager cleanup.

The `.336` release gate passed: Web 1,232 tests; .NET 74 application, 5,530
unit, and 289 integration tests; focused fallback integration; lint, builds,
release-note validation, and release-facing identity checks. One allocation
assertion failed on the first full gate attempt, passed in isolation, then
passed on the unchanged full rerun; no source change was made for that
transient result. The current full `dotnet test` run passes 74 application,
5,542 unit, and 289 integration tests (5,905 total).

Outstanding remediation remains open: T-908 cross-peer fallback sender and
receiver lifecycle; atomic global Party ID claims across disjoint DHT views;
actual background-tab timer throttling; WebKit Orca and physical
assistive-technology speech; representative WAN and sustained-resource
measurements; the original frontend `ERR_NETWORK_CHANGED` cause; and the broad
bug-council candidate queues. Do not claim these are solved by the current
local, browser, or release checks. Current full `dotnet test` passes 5,905
tests; `./bin/lint`, shell syntax, whitespace, changelog range validation,
release-note preview, and release-facing identity checks pass. The first
guarded release attempt stopped on stale active bug-council counts; the second
passed the refreshed baseline, all Web tests, and frontend builds. Its Release
unit run exposed one five-second startup-test timeout; the isolated test passed
in 74 ms, and the Release unit suite now passes all 5,542 tests with a
load-tolerant 30-second bound. Next: push the timeout correction and rerun the
guarded release gate; cut `.337` only after it passes. Continue remaining
code-backed remediation and evidence work after this release batch.

## Previous state — Continue whole-product remediation — 2026-10-04 14:12 UTC

The web document now retains an accessible loading status and manual reload
link inside `#root` until React mounts. The production build includes this
fallback. Shared Playwright login diagnostics now record sanitized failed
resource details before credentials are submitted and report only storage
counts/token presence on login failure. Gotchas `0z1539`–`0z1541` were
recorded in their required ADR-only commits. A final review corrected the mount
diagnostic to distinguish the static shell; gotcha `0z1542` is also committed
alone. The user-facing fallback has a release-note fragment; runner diagnostics
are internal-only. The original `ERR_NETWORK_CHANGED` cause remains unknown
and open. No release, tag, push, or deployment was created.

The stale React Router advisory blocker is now closed: the lock resolves
`react-router-dom` and `react-router` to `7.18.4`, above the official patched
v7 minimum of `7.18.2`. The app has no unstable RSC usage, so no v8 migration or
lockfile override is needed.

Continue the whole-product remediation and review remaining code-backed issues.
Physical assistive technology, WebKit Player speech, representative WAN
behavior, actual background-tab throttling, sustained resource measurements,
global DHT Party ID ownership, and the original bootstrap network cause remain
open until their required evidence or distributed ownership contract exists.
Do not tag, push, release, or deploy.

## Previous state — Continue whole-product remediation — 2026-10-04 11:25 UTC

Closed cancellation and shutdown races in optional source planning, private
gateway requests, profile loading, SignalBus, response-stream lease release,
and local port forwarding. Forwarder startup and late tunnel registration are
fenced against disposal; mesh calls carry connection cancellation; mapping
completion joins both workers; asynchronous disposal awaits active tunnel
cleanup. The validation evidence and 109-finding analyzer record from that
batch are retained in `memory-bank/progress.md` and the task history.
## Previous state — Continue whole-product remediation — 2026-10-04 06:50 UTC

Music ActivityPub outbox reads now propagate HashDb failures and cancellation
instead of returning a successful empty collection. The provider no longer
converts storage failures to `[]`; the actor logs and skips only malformed
individual items. Gotcha `0z1486` is committed as `fc0ebeec4`. Focused tests
pass 20/20; full .NET passes 74 application, 5,447 unit, and 285 integration;
`./bin/lint`, release-note tests, identity scanning, and `git diff --check`
pass. The analyzer reports 6,887 types and 126 advisory findings (14/5/107).

The broad whole-product initiative remains active. Continue code-backed fixes
and keep physical assistive technology, WebKit Player speech, representative
WAN behavior, sustained resource measurements, and global DHT Party ID
ownership open until their evidence requirements are met. Do not tag, push,
or deploy.

## Previous state — Continue whole-product remediation — 2026-10-04 06:34 UTC

Removed sync-over-async friend-code resolution. `IProfileService` now exposes
`DecodeFriendCodeAsync` with cancellation, and unexpected profile/contact-store
failures reach the caller instead of being hidden as a no-match. The design
note and tests are updated; gotcha `0z1485` was committed separately. Focused
identity tests pass 14/14; full .NET passes 74 application, 5,443 unit, and
285 integration; `./bin/lint`, identity scanning, and `git diff --check` pass.

The latest opt-in analyzer run loads 6,887 types and reports 128 advisory
findings (14 blocking-call, 5 dangerous-API, 109 empty-catch). The SQL matches
reviewed so far are fixed schema DDL or parameterized. Semantic review remains
open and analysis remains non-gating.

The broad whole-product initiative remains active. Continue with actionable
code-backed fixes. Keep physical assistive technology, WebKit Player speech,
representative WAN behavior, sustained resource measurements, and global DHT
Party ID ownership open until their required evidence exists. Do not tag, push,
or deploy.

## Previous state — Continue whole-product remediation — 2026-10-04 06:24 UTC

Fixed the cancellation audit helper's false positive: operations that already
finished before cancellation and tasks that fault outside cancellation now
return false, while timely cancellation remains true. Gotcha `0z1484` was
committed separately. Focused coverage passes 17/17; full .NET tests pass 74
application, 5,442 unit, and 285 integration; `./bin/lint` passes.

The latest opt-in analyzer run loads 6,886 types and reports 129 advisory
findings (15 blocking-call, 5 dangerous-API, 109 empty-catch). The helper fix
removed one empty-catch finding. SQL matches reviewed so far are fixed schema
DDL or parameterized. Full semantic review remains open; analysis is still
non-gating.

The broad whole-product initiative remains active. Continue with actionable
code-backed fixes. Keep physical assistive technology, WebKit Player speech,
representative WAN behavior, sustained resource measurements, and global DHT
Party ID ownership open until their required evidence exists. Do not tag, push,
or deploy.

## Previous state — Continue whole-product remediation — 2026-10-04 06:13 UTC

Fixed the private-gateway cleanup worker's bounded-disposal race. The service
now releases its cancellation source only after cleanup completes; late worker
faults are observed. Gotcha `0z1483` was committed separately. The full .NET
suite passes 74 application, 5,439 unit, and 285 integration tests;
`./bin/lint`, release-fragment parsing, local-identity scanning, and
`git diff --check` pass.

The latest opt-in static-analysis run finds 6,886 application types and 130
advisory findings (15 blocking-call, 5 dangerous-API, 110 empty-catch).
Manual review confirms the SQL matches are fixed schema DDL or a parameterized
share query. Semantic review of the remaining findings is still open; the
analyzer is diagnostic-only.

The broad whole-product initiative remains active. Continue with actionable
code-backed fixes. Keep physical assistive technology, WebKit Player speech,
representative WAN behavior, sustained resource measurements, and global DHT
Party ID ownership open until their required evidence exists. Do not tag, push,
or deploy.

## Previous state — Continue whole-product remediation — 2026-10-04 05:47 UTC

Fixed two cover-traffic lifetime bugs. Common generator disposal now uses the
bounded worker-stop path and keeps cancellation resources alive after a timeout
until the in-flight send completes. Mesh generator disposal now cancels active
async enumerators, including when `PrivacyLayer.UpdateConfiguration()` replaces
the old generator; cryptographic random generation no longer races disposal of
an owned RNG object. Gotchas `0z1481` and `0z1482` were committed separately.
Focused lifecycle tests pass 23/23; full .NET tests pass 74 application, 5,438
unit, and 285 integration; `./bin/lint` passes with the known excluded-vendor
workspace warning. Separate append-only release fragments and changelog entries
cover the two fixes.

The broad product initiative remains active. Next: continue the documented
remediation and review actionable analyzer findings. Keep physical-device and
assistive-technology behavior, representative WAN behavior, sustained resource
measurements, WebKit Player speech, and global DHT Party ID ownership open until
their required evidence exists. Do not tag, push, or deploy.

## Previous state — Continue whole-product remediation — 2026-10-04 05:16 UTC

Startup LAN mDNS advertising now requires `lan_discovery.advertise: true` in
addition to `feature.IdentityFriends`; the new setting defaults off, while
nearby-peer browsing remains user-triggered. Added YAML-binding and service
guard regressions, updated the example/config/network/privacy/feature docs,
recorded ADR-0030, and validated the breaking-change release fragment. Focused
coverage passes 27/27; the full .NET suite passes 74 application, 5,434 unit,
and 285 integration tests. `./bin/lint` passes; its workspace warning is the
known excluded vendor project metadata warning. Config drift, route inventory,
release-facing identity scan, `git diff --check`, and the council count,
registry, negative-space, and active-backlog checks pass.

The remediation baseline passed all checks through Linux installer safety, then
stopped at its release-branch guard because local `main` and `origin/main` have
diverged. Its final council checks were run separately and pass. The active
bughunt runner now filters deleted tracked paths before invoking `rg`; current
candidate counts are recorded in `docs/dev/bug-council-active-backlog.md`.
Gotchas `0z1479` and `0z1480` were committed separately as `9f7df5f17` and
`1b1a0f707`.

The 2026-10-04 03:50 UTC WebKit/Orca retest still has no captured Player speech;
WebKit speech remains unverified. The global Party ID claim also remains open:
per-node compare-and-swap cannot establish a winner across disjoint DHT views
without shared authority or quorum semantics.

Next: continue the active whole-product plan with high-confidence code-backed
defects, while keeping physical-device, assistive-technology, WAN, and global
DHT guarantees open until their required evidence exists. Do not tag, push, or
deploy.

## Previous state — Calibrate static-analysis validation — 2026-10-04 04:49 UTC

The clean `RunStaticAnalysis=true` build analyzes 6,865 application types and
completes with 131 advisory warnings and zero errors: 16 syntactically
identified Task/ValueTask blocking calls, 5 dangerous-API call-site warnings,
and 110 empty-catch findings. The rule now filters MVC `Result` properties
and zero-timeout waits, and ignores filtered empty catches; name-only
reflection no longer reports generated `Deserialize` formatters or inherited
`DangerousGetHandle`. This optional analyzer remains diagnostic-only pending
semantic review. Use
`--disable-build-servers` when validating custom MSBuild task changes so the
build does not reuse a stale task assembly. Focused CodeQuality tests pass
53/53; full tests and lint need to be rerun after the catch-filter change.
The previous full suite passed 74 application, 5,430 unit, and 285 integration
tests. `./bin/lint` previously passed with no formatting diagnostics. Its verbose trace
explains the workspace warning: the vendored `Soulseek.csproj` project
reference has no matching solution metadata because the vendor tree is
excluded from formatting. The warning does not fail the lint command.

The 2026-10-04 03:50 UTC WebKit/Orca retest passes browser interaction but
Orca's WebKitGTK page objects are `[DEAD]`, its AT-SPI root is unavailable, and
no Player speech is captured. WebKit speech remains unverified. The global
Party ID claim task also remains open: DHT nodes can hold disjoint routing
views, so per-replica compare-and-swap cannot establish a global winner without
shared authority or quorum semantics.

Next: continue reviewing remaining high-confidence product findings and run
the full gates after subsequent changes. Do not tag or deploy.

## Previous state — Retain administrator-only visualizer status — 2026-10-04 03:12 UTC

Reviewed the open API-key access question for `/api/v0/player/external-visualizer`.
The status response includes the resolved executable path, working directory,
and configured launch arguments; the companion route starts a local process.
Both routes are administrator-only, which is the right boundary for read-only
API keys. No access change was made. Continue whole-product remediation; do not
tag or deploy.

## Previous state — Finish Web test-runner migration — 2026-10-04 03:11 UTC

Migrated the last Web `node:test` suite for the Soulseek private-message ID
mapper to Vitest. The Vitest test lives in the included `src/web/scripts/`
tree because `src/web/e2e/` is deliberately excluded. Updated the core
Soulseek journey runner and its documentation to use Vitest. No legacy
`node:test`, `node:assert`, or `node --test` references remain in the Web test
paths. The full Web suite passes 1,232/1,232 across 187 files; Web lint and
strict E2E TypeScript pass. The backend full gate and `./bin/lint` passed in
the preceding analyzer batch. Continue whole-product remediation; do not tag
or deploy.

## Previous state — Gate keyword-only SQL interpolation findings — 2026-10-04 03:00 UTC

The SQL-injection diagnostic is now disabled by default because its
keyword-only syntax heuristic reported parameter-placeholder composition
without resolving execution sinks or value flow. The real MSBuild analysis
loads all 6,885 app types and completes with 335 advisory findings, zero
errors, and no loader failures. Focused analyzer tests pass 20/20. Full
`dotnet test` passes 74 application, 5,421 unit, and 285 integration tests;
`./bin/lint` passes. The analyzer remains diagnostic-only; semantic review of
the remaining rules is still open. Continue whole-product remediation; do not
tag or deploy.

## Previous state — Calibrate blocking-call diagnostics — 2026-10-04 02:41 UTC

The source analyzer excludes generic task-producing `Wait<T>` helpers from the
blocking-call rule; ordinary `.Wait()` remains reported. This removes two
false positives and left 412 advisory warnings across 6,885 application types.
Focused CodeQuality tests passed 12/12; the Web suite passed 1,229/1,229 and
Web lint passed. Full repository validation was pending at that point.

## Previous state — Player visible-resume position sync — 2026-10-04 02:32 UTC

An active host now publishes one current Play/Pause position when its document
reports visible again, through the bounded writer with no periodic polling.
Web tests pass 1,229/1,229, Player E2E passes against Chromium and an isolated
backend with follower drift below 350 ms, E2E types pass, and focused Player
lint passes. The E2E runner could not produce a real hidden document in
headless or Xvfb modes; actual background-tab throttling remains open, along
with WAN, sustained resources, and physical-device checks. Full `dotnet test`
and `./bin/lint` remain due. Continue the broader remediation; do not tag or
deploy.

## Previous state — Static-analysis task diagnostics — 2026-10-04 02:14 UTC

The opt-in static-analysis target now resolves application dependencies in its
own load context and successfully analyzes all 6,885 app types. The false
missing-null-check rule is removed; low-confidence cancellation-token,
parameter-name, syntax-only string-loop and design-count rules are disabled by
default. The current report completes with 414 advisory warnings, zero errors,
and no loader failures. It remains diagnostic-only while semantic rule
validation is open. Focused analyzer tests pass 24/24. Full `dotnet test` and
`./bin/lint` remain due after this batch; continue the broader code-backed
remediation and do not create release tags or deploy.

## Previous state — Player publication delay and position sync — 2026-10-04 01:35 UTC

Active Play/Seek updates now carry the client position-observation time. The
server adds positive age up to ten seconds and strips the client-only timestamp
before fan-out; listeners project active positions by server-time age while
paused positions stay exact. Hook and service tests cover late updates and
bounded correction. The rebuilt Chromium host E2E injects 500 ms request delay
and confirms host/follower drift below 350 ms. Actual hidden-tab throttling,
WAN playback, long-session resources and physical-device/assistive-technology
evidence remain open. Full `dotnet test` and `./bin/lint` are due after the
current batch. Continue the code-backed remediation; do not create release tags
or deploy.

## Previous state — Player host lease cleanup — 2026-10-04 01:11 UTC

Closing the Player document sends a best-effort authenticated keepalive Stop.
The server schedules one deadline timer for each active host lease; expiration
runs the room-serialized Stop path, removes room state, routes Stop, withdraws
the DHT index entry, and retries transient cleanup failures. Deterministic
backend coverage verifies lease expiry and retry; Player and API tests cover the
pagehide request. Focused backend and complete Web suite pass. Full `dotnet
test` and `./bin/lint` are due after this batch.

The rebuilt host/listener browser journey now verifies media-error Pause and
follower synchronization, and covers directory unlist/relist/replacement while
preserving a neighbor listing. Next: measure host publication delay and
listener drift under slow responses and background scheduling; continue
sustained CPU/memory/throughput and physical/WAN/accessibility evidence. Full
`dotnet test` and `./bin/lint` remain due after the active batch. Do not create
release tags or deploy.

## Previous state — Listed Party ID ownership — 2026-10-04 00:44 UTC

Local and observed remote active listed Party IDs are now reserved before
message storage. Initial listing/relist checks the DHT key and rejects a
different room/host owner; API conflicts return 409 `party_id_in_use`, and the
Player offers a new-ID retry. Unlisted playback is independent and
GetStateByPartyIdAsync only returns listed state. Unlisting retains the room's
accepted PartyId. The 48 focused backend tests, 1,221 Web tests and focused
Player ESLint pass. Full `dotnet test` and `./bin/lint` are still due.

Next: rerun complete repository gates; then continue the open code-backed
remediation items. Cross-node first-claim races remain because Mesh DHT has no
compare-and-swap; do not report a global uniqueness guarantee. Do not create a
release tag or deploy.

## Current state — MSBuild task compatibility and output contract — 2026-10-04 00:13 UTC

The build-tools package references now align with the pinned SDK's MSBuild
18.9 line: `Microsoft.Build.Framework` and `Microsoft.Build.Utilities.Core`
are 18.9.6. The tooling project builds with zero warnings/errors. Fixed the
app's three optional task targets to use `Execute()` success instead of a
nonexistent `ExitCode` output, and changed task warnings to safe interpolated
messages. The focused CodeQuality tests pass 10/10, including a captured
assembly-load warning. The MSBuild static-analysis target now reaches the
actual analysis result without `MSB4131` or formatting `FormatException`, but
still fails because it reports 7,240 findings and cannot reflect some ASP.NET
types from the task host. This analyzer baseline is now tracked as deferred
§9 work. Continue with remaining code-backed product tasks, then rerun full
tests/lint. Do not use the opt-in analyzer as a release gate yet.

## Current state — Build-time Roslyn packaging boundary — 2026-10-03 23:54 UTC

Build-time source inspection is now owned by `tools/slskd.BuildTasks`, and the
unused/unregistered `SlskdnAnalyzer` was removed. Unit coverage references the
tooling assembly through a C# alias and asserts that the runtime app assembly
has no `Microsoft.CodeAnalysis` references. The focused analyzer suite passes
9/9. A clean Release publish contains no Roslyn compiler DLLs and its
`slskd.deps.json` has no CodeAnalysis entry; the runtime package is about
10 MB smaller than the previous output. The release fragment is schema-valid.
Build-tools package compatibility warnings surfaced during the clean build and
remain for follow-up. Continue the whole-product work; the full repository
validation has not yet been rerun after this change.

## Current state — Player process census retry accounting — 2026-10-03 23:34 UTC

The Player resource collector now retries `/proc` reads once for `EINTR` and
`EAGAIN` and records retries, recovered reads and final unavailable reads for
both process enumeration and PSS sampling. Vanished PIDs, persistent failures,
malformed records and changed PID identities remain unavailable. Focused
collector coverage passes 15/15. Updated the resource audit, E2E runner docs,
and task record; this is internal measurement tooling and does not rewrite
prior captures. Broader sustained workload and renderer-PSS attribution remain
open. Continue the whole-product remediation, including remaining Player,
physical-device and assistive-technology gaps. Launchpad acceptance remains
pending the next explicitly authorized stable release; no release was started.

## Current state — PPA signing workflow repaired — 2026-10-03 23:21 UTC

The `.335` Launchpad failure was caused by a stale fingerprint literal in both
PPA workflows, not by key import or Launchpad availability. A shared helper
now derives the primary fingerprint from the imported secret, proves it can
sign and verify in unattended mode, and supplies it to `debuild`. The isolated
key smoke test and shell checks pass, and the test is registered in the
remediation baseline. ADR-0001 gotcha `0z1446` was committed before correcting
the helper executable mode. BUG-20261003-186 is verified as a repository fix;
actual Launchpad acceptance remains an open follow-up for the next authorized
stable release because `.335` is immutable. Continue the whole-product
remediation after this slice; do not create a tag or deploy without an explicit
request.

## Current state — Player focus contrast verified across themes — 2026-10-03 23:10 UTC

The 21 custom dark palettes used focus colors below 3:1 on Player surfaces;
Ember measured 1.67:1. The shared focus token now uses the lightest primary
shade, and redundant component-specific translucent outlines were removed.
All 21 palettes now meet 3:1 against all four Player surface levels (minimum
3.28:1). Chromium measured the opaque three-pixel ring in Iris Dark, Ember,
Classic Dark and Light. Web validation passed: 1,215/1,215 tests, lint, strict
E2E types, production build/output verification, and the focus workflow (1/1).
The release fragment was schema-validated and the identity scan passed.

Continue the whole-product remediation. Open work includes WebKit/Orca speech,
other screen-reader/browser pairs, physical assistive devices, representative
WAN playback/fairness, long-session Player resource budgets, populated journeys,
and verifying Launchpad acceptance on the next authorized stable release. No
release tag or deployment was created.

## Current state — single-owner bootstrap descriptors verified — 2026-10-03 22:49 UTC

Removed duplicate registrations for `TransportPolicyManager`,
`INatTraversalService`, `IIpldMapper`, and `IFuzzyMatcher` from the composed
experimental service graph. Added descriptor-count coverage against the real
graph and recorded `BUG-20261003-184`; ADR-0001 gotcha `0z1442` was committed
before the code change. Validation passed: focused test 1/1, full .NET 74
application / 5,405 unit / 285 integration, and `./bin/lint`.

The Player EQ key behavior is also fixed and validated. Continue the whole
product remediation through populated multi-step journeys. Open evidence gaps
remain WebKit/Orca page speech, additional screen-reader/browser pairs,
physical assistive devices, representative WAN playback/fairness, long-session
Player resource budgets, and the stable `.335` PPA signing follow-up. No
release tag or deployment was created in this work.

## Current state — equalizer keyboard accessibility normalized — 2026-10-03 22:20 UTC

The native vertical EQ slider mapped arrow keys differently in Chromium,
Firefox and WebKit. Its keyboard handler now applies one rule across engines:
Up/Right raises gain and Down/Left lowers it. Values stay within -12/+12, and
each slider exposes its vertical orientation. Component coverage checks all
four keys and both bounds. The controls Playwright workflow passes in all
three browsers; actual Orca volume/gain speech passes in Chromium and Firefox.

The pinned WebKit/Orca profile still cannot resolve WebKit's AT-SPI page root:
the debug log reports `[DEAD]` page objects and contains no page speech. Its
Playwright assertions pass before the runner reports Orca did not stop cleanly.
Do not count this as WebKit speech validation. WebKit Orca, physical assistive
technology, WAN playback, physical media/output controls, and long-session
resource budgets remain open.

Validation passed: Web 1,215/1,215, Web lint, strict E2E types, headless WebKit
controls (1/1), and Orca controls in Chromium (1/1) and Firefox (1/1). One
earlier full Web run failed a Messaging `/leave` assertion; it passed alone and
the complete rerun passed. Release fragment and Unreleased changelog entry are
present. Continue the broad remediation; no release tag or deployment was
created.

## Current state — reciprocal Player radio transfer workload verified — 2026-10-03 15:57 UTC

The isolated Player radio E2E passes against two loopback nodes and the pinned
Soulfind fixture. Both peers upload and download 16 MiB under 128 KiB/s caps;
the browser's listed-radio playback remains active through transfer completion.
The test checks a fairness denial during transfer, then releases playback
before validating a new 206 ranged response under the one-active-stream limit.
The first run attempted that second stream while playback still held the slot;
gotcha `0z1433` was committed separately as `c2f35dc01` before correcting the
test order.

Updated the Player audit, E2E runner documentation and task notes. Validation
passed: the radio E2E (1/1), strict E2E type checking, all 1,215 Web tests, Web
lint, `./bin/lint`, release-note tests and whitespace checks. This closes the
capped local reciprocal-transfer gap only. Representative WAN behavior,
physical-device checks and long-session resource evidence remain open. The
test and audit work is committed as `97ae02f75`; it changes test coverage and
internal documentation only, so no release or deployment action was part of
this batch.

## Current state — Issue #348 fixed, released and deployed — 2026-10-03 16:00 UTC

Stable release `2026100314-slskdn.335` is published at
https://github.com/snapetech-org/slskdN/releases/tag/2026100314-slskdn.335. The
hosted release gate passed on the same-tag retry after one non-repeating
allocation assertion; the full local release gate passed. All six platform
archives and checksums, support assets, VPN helper, Web marker and Linux
version passed `scripts/verify-release-artifacts.sh`. Main and Omnibus Testers
Docker publishing succeeded. AUR, COPR, Chocolatey, Nix and Homebrew succeeded.
PPA source-package signing failed: `debuild` could not find the configured
secret key after the import step reported success.

The issue #348 fix is deployed in the live service on `.335`; its container is
running and healthy, and the public app shell returns HTTP 200 with the updated
hashed Web bundle. An unauthenticated API probe still returns 401 as designed;
the client regression coverage verifies passthrough mode preserves its state
instead of entering a reload loop, while JWT expiry still clears and reloads.
The login URL was supplied directly in the task response.

Post-tag Player radio audit and E2E test edits were committed with the user's
explicit request to publish all dirty work. Continue the broader Player audit
and track the failed PPA source-package build separately.

## Current state — Firefox/Orca Player announcements verified — 2026-10-03 15:21 UTC

The Firefox/Orca playback failure is resolved. Gecko was exposing rapid
Loading, Buffering and Now playing updates within about 30 ms, and Orca dropped
them as duplicate live-region events. Player status announcements now coalesce
transient changes and wait briefly for transport/focus updates to settle. The
Firefox and Chromium full Orca profiles each pass 2/2 workflows and capture
speech for playback status, volume and equalizer. Firefox's focused playback
profile passes 1/1 as well.

The screen-reader runner keeps the host PulseAudio address explicit while
overriding `XDG_RUNTIME_DIR`, caps Speech Dispatcher preflight at 20 seconds,
and uses an 8-window PCM floor for the shorter playback-only suite (15 for the
combined and controls suites). WebKit speech and physical assistive technology
remain open. The broad product-remediation goal remains active; continue with
the remaining UX, network, sustained-resource and physical-device work. No
tag, release or deployment was created.

## Current state — Issue #348 fix and replacement release candidate — 2026-10-03 14:53 UTC

Issue #348's no-auth 401 reload loop is fixed and pushed in the release tree.
The `.334` build tag is immutable; three hosted attempts failed in backend
tests and published no release or assets. The repeatable SQLite failure came
from a cancellation test sharing one open in-memory connection across concurrent
EF contexts. That test now uses a temporary file database; allocation tests are
serialized; the real mesh listener test has a 30-second bind wait and a
60-second cancellation budget. Six focused tests pass, and the fragmented
SOCKS case passed ten consecutive local runs.

Replacement candidate: `build-main-2026100314-slskdn.335`. The full release
gate, push/tag build, and artifact verification remain pending. Commit the
current test and documentation changes, push `main`, run the local gate, create
`.335`, then verify every published artifact. Continue the Player audit's open
Firefox/Orca playback, WebKit runtime, physical accessibility, WAN, and
long-session work after the release.

## Current state — Expanded Orca Player speech coverage — 2026-10-03 14:22 UTC

Added browser and suite selection to the isolated Orca runner. Its full
Chromium profile passes both tagged workflows and captures playback, pause,
seek, compact-mode, stop, 99% volume, and 1 dB equalizer speech (37 active PCM
windows over 29.7 seconds). The Firefox controls-only profile passes and
captures both slider values (18 active windows over 8.9 seconds).

The full Firefox profile remains unresolved: its generated WAV does not advance
with Orca active, while the same headed Firefox playback test passes without
Orca, including with an isolated PulseAudio sink. WebKit could not launch on
this host because Playwright runtime dependencies are missing. The current
audit and E2E README state these limits; no user-facing behavior changed.
Gotcha `0z1425` is committed separately as `aafcda46f`.

Validation passed: Chromium full Orca profile (2/2), Firefox controls profile
(1/1), strict E2E types, Web lint, `./bin/lint`, ShellCheck, and
`git diff --check`. The exploratory Firefox full profile failed one audio
playback case and passed the controls case; the WebKit attempt failed at
browser startup. Do not mark these pairs validated.

Next: continue the whole-product remediation and Player audit. Resolve or
bound the Firefox/Orca playback interaction, exercise WebKit in its supported
container, and retain the open physical assistive-technology, device routing,
WAN radio, reciprocal-transfer, and long-session resource work.

## Current state — Orca Player control speech evidence — 2026-10-03 14:01 UTC

The isolated Linux screen-reader runner now reaches its AT-SPI bus, starts
Orca with a resolvable container identity and the required XKB helper, and
captures screen-reader audio separately from browser playback. Two tagged
Player workflows pass. Captured Orca output verifies the existing playback,
pause, seek, compact-mode and stop updates plus the volume slider's 99% value
(spoken as “99 percent”) and the 31 Hz equalizer's 1 dB value. The PCM capture
has 27 active 100 ms windows over 24.6 seconds.

The runner's AT-SPI daemon probe now uses `dbus-send --bus`; its Chromium
window-title check matches the stable frame name within Orca's page-title
speech. Gotchas `0z1423` and `0z1424` are committed separately as `81c278342`
and `4cdaba6c8`.

Validation passed: `pnpm --filter @slskdn/web run test:player:screen-reader`
(2/2 workflows, including the production build), strict E2E types, full Web
lint, ShellCheck, `./bin/lint`, and `git diff --check`. Updated the internal
Player audit and task record; no user-facing behavior changed and no release
fragment, tag, release, or deployment was needed.

Next: continue the whole-product remediation and Player audit. Other
screen-reader/browser pairings, physical assistive technology, physical media
controls/routing, representative WAN radio, reciprocal transfers, and the
long-session resource plateau remain open.

## Current state — Discovery/Mesh registration ownership and transfer cancellation — 2026-10-03 13:26 UTC

Discovery and Mesh registration ownership is now reconciled to the existing
domain modules, with no new umbrella wrapper. Added descriptor-count coverage
for transfer discovery and SongID, plus assertions for the documented Mesh/DHT
defaults and the multi-source rescue-worker gate. The plan now records
`AddExperimentalDiscovery`, `AddExperimentalMesh`, and `AddSlskdSongId` as
implemented through those owners.

The previous download cancellation fix closes the retained-token race after
terminal state; `BUG-20261003-182` is Verified and the user-facing change has a
validated release-note fragment and changelog entry. ADR-0001 `0z1416` was
committed separately before the code fix.

Validation passed: focused registration tests (8/8), full `dotnet test` (74
application, 5,404 unit, 285 integration), `./bin/lint`, release-note tests
and preview, and `git diff --check`. Product changes remain uncommitted; no
tag, release, or deployment was created.

Next: continue populated multi-step journeys and the broad whole-product plan.
Keep physical-device accessibility, additional assistive-technology speech,
long-session resource evidence, WAN radio, and reciprocal Soulseek transfers
open in the Player audit.

## Current state — integration service ownership — 2026-10-03 12:45 UTC

Lidarr, scripts, VPN, webhooks, now-playing, and listening-party services now
register through `Bootstrap/IntegrationsServiceCollectionExtensions.cs`. The
core graph calls it at the original location, keeping both Lidarr hosted
workers in their existing order. The feature-coherence plan now marks this
target implemented.

Final validation passed: full `dotnet test` (74 application, 5,398 unit, 285
integration), focused transfer/telemetry/integration registration tests (4/4),
`./bin/lint`, and `git diff --check`. The namespace collision in the new test
was fixed and documented as ADR-0001 `0z1415`, committed as `b0c23d8f9`. The
duplicate transfer descriptor gotcha remains documented in commit
`fa18b089c`. Product changes remain uncommitted; no tag, release, or deployment
was created.

The configurable application-security graph already belongs to
`Common.Security.SecurityStartup.AddSlskdnSecurity(...)`, with unit coverage
for options binding and integration coverage for middleware. ASP.NET
authentication and authorization remain part of Web registration.

Next: continue experimental Discovery/Mesh registration ownership and populated
multi-step journeys. Keep WAN radio/reciprocal-transfer, physical-device
accessibility, assistive-technology speech, and long-session resource evidence
open in the Player audit. The whole-product initiative remains active.

## Current state — bootstrap service registration modules — 2026-10-03 12:36 UTC

Transfer and telemetry registrations now each have dedicated bootstrap
extensions. Core delegates transfer, Prometheus, reports, and telemetry
aggregation registrations to their owning modules. Hosted transfer workers
remain at their previous integration-graph position. Duplicate
`IAutoReplaceService` registration is removed and covered by descriptor-count
tests (`BUG-20261003-181`).

Final backend validation passed: 74 application, 5,397 unit, and 285
integration tests; focused registration tests passed 3/3, `./bin/lint` passed,
and `git diff --check` is clean. The bootstrap plan, task list, progress log,
and bug ledger are updated. Product changes remain uncommitted; the gotcha is
in docs-only commit `fa18b089c`. No tag, release, or deployment was created.

Next: continue reviewing the remaining security/integration bootstrap targets
and populated multi-step journeys. Keep WAN radio/reciprocal-transfer,
physical-device accessibility, assistive-technology speech, and long-session
resource evidence open in the Player audit. The whole-product initiative
remains active.

## Current state — transfer registration ownership — 2026-10-03 12:28 UTC

Transfer registrations now have a dedicated
`Bootstrap/TransfersServiceCollectionExtensions.cs` owner. Core transfer
services delegate to it; the integration graph adds hosted workers at their
previous registration point, preserving startup order. Duplicate
`IAutoReplaceService` registration is removed and descriptor-count coverage
verifies the combined registrations (`BUG-20261003-181`).

Validation passed: full `dotnet test` (74 application, 5,396 unit, 285
integration), focused registration tests (2/2), `./bin/lint`, and
`git diff --check`. The bootstrap ownership plan and bug ledger are updated.
Product changes remain uncommitted; the required gotcha is in docs-only commit
`fa18b089c`. No tag, release, or deployment was created.

Next: continue the remaining bootstrap-module ownership review and populated
multi-step journeys. Keep WAN radio/reciprocal-transfer, physical-device
accessibility, assistive-technology speech, and long-session resource evidence
open in the Player audit. The whole-product initiative remains active.

## Current state — whole-product remediation validation — 2026-10-03 12:08 UTC

The effective feature-gate UI batch now has full validation. Web passed
1,211/1,211 tests across 186 files, Web lint, strict E2E type checking, the
production build, bundle-size check (97 assets, 3.87 MB), and build-output
verification. Backend passed 74 application, 5,394 unit, and 285 integration
tests; `./bin/lint` passed. Feature-coherence, README-maturity, roadmap-claim,
path-containment, local-identity, API route-inventory, route-segment-encoding,
MediaCore route, and whitespace checks passed.

The loopback core Soulseek suite passed both journeys. Inbound private-message
delivery now appears in the recipient's Messages UI. A loopback-only E2E proxy
translates the pinned fixture's negative ID for the protocol client and maps
the acknowledgement back; production ID validation remains intact.
`BUG-20261003-168` is Verified. Three direct frame-mapper tests cover
fragmented frames, valid IDs, acknowledgement mapping, malformed frames, and
incomplete shutdown.

The updated runner executes those mapper tests before starting the fixture and
passed both browser journeys again. Release-note preview and final whitespace
validation passed. Vite continues to report its existing native-config-loader
and large lazy visualizer-chunk warnings; the bundle-size policy recognizes
the preset chunk as a lazy visualizer exception.

The route inventory and maturity claims are reconciled; retain the current 51
experimental classifications until evidence justifies a change. WAN radio and
reciprocal-transfer evidence, physical-device accessibility,
assistive-technology speech, and long-session resource evidence remain open in
the separate Player audit. Keep the broad initiative active. No product commit,
tag, release, or deployment was created.

## Current state — close DownloadService lifecycle test gaps — 2026-10-03 11:14 UTC

The DownloadService plan item now has terminal-state cleanup assertions after
cancel, failure, and successful completion. Existing shutdown coverage confirms
active transfers are cancelled and `ShutdownAsync` waits for drain completion;
the 10,000-record duplicate-history test and explicit query comment preserve
the `AsNoTracking()` requirement. Focused DownloadService tests passed 46/46.

The plan's CI test requirement is already met: `.github/workflows/ci.yml`
invokes `packaging/scripts/run-release-gate.sh`, which runs the scoped unit
test project on PRs, version tags, and manual dispatch. No redundant workflow
job or trigger change was added. The prior full Web/.NET suites and repo audits
remain green; rerun the full gate after the next implementation batch.

Next: continue whole-product remediation with the remaining gated UI consumers
and moved/design-only behavior, then resume populated multi-step journeys and
architecture/product-maturity work. Keep WAN and physical-device evidence open.
The broader initiative remains active.

## Current state — expose feature-gate status to Messaging — 2026-10-03 11:08 UTC

`GET /api/slskdn/capabilities` and its versioned alias now report the
effective status for every `FeatureId` through `featureGates`. The response
uses the same runtime `IFeatureGate` as controller enforcement. Messaging
consumes the Pods status, hides disabled pod controls and persisted pod tabs,
skips Pods API hydration, and explains the disabled state on the existing
`/pods` routes. Feature-gate status refreshes on foreground and every minute.

Validation passed: full Web suite (1,199 tests), full .NET solution (74 app,
5,392 unit, 285 integration), Web lint, `./bin/lint`, route inventory,
feature-coherence, README-maturity, roadmap-claim, path-containment,
local-identity, release-note preview, and whitespace checks. ADR-0001 gotchas
`0z1409`–`0z1410` are committed separately. Product code/docs remain
uncommitted; no tag, release, or deployment was created.

Next: continue whole-product remediation. Audit UI consumers of the remaining
feature gates and moved/design-only behaviors; continue the Program.cs
responsibility split and populated multi-step journeys. Keep WAN and physical
device evidence open. The broader initiative is not complete.

## Current state — atomic content-safety receive disposition — 2026-10-03 10:10 UTC

Alternate pod/mesh, HTTP backfill, relay, multi-source, and VirtualSoulfind
receivers now write to unique private staging paths that preserve the target
extension. After closing the stream, each path applies the shared
`ContentSafety` policy; accepted files are published and rejected files are
quarantined or removed. Quarantine failures remove the rejected staging file
before surfacing an error. Ordinary Soulseek downloads keep their existing
incomplete-to-completed flow and now use the same policy decision.

Focused validation passed: 77 unit tests across ContentSafety, sharing, relay,
multi-source, and mesh receiver classes; all 13 Search integration tests pass.
Full `dotnet test`, `./bin/lint`, release preview, path-containment and
coherence checks remain. ADR-0001 gotchas `0z1398`–`0z1404` are committed
separately. No product code, tag, release, or deployment has been committed or
created.

Next: run the full validation gate, then continue the active whole-product
remediation with populated browser journeys and architecture/product-maturity
work. Keep WAN and physical-device evidence open; the initiative is not done.

## Current state — content safety across receive paths — 2026-10-03 09:57 UTC

The shared content-safety disposition now covers ordinary Soulseek downloads,
pod/mesh search downloads, HTTP collection backfills, relay imports,
multi-source output, and VirtualSoulfind transfers. It inspects only after the
receiver closes its write stream, rejects dangerous signatures, quarantines
mismatch warnings by default, and removes rejected output when quarantine is
disabled. Backfills preserve a supplied manifest filename and use `.bin` when
no true extension is known. Multi-source sequential output is closed before
final checks.

Focused validation passed: 76 unit tests across ContentSafety, sharing, relay,
multi-source, and mesh receiver classes; all 13 Search integration tests pass.
Full `dotnet test`, `./bin/lint`, release-note preview, path-containment and
coherence checks remain. ADR-0001 gotchas `0z1398`–`0z1402` are committed
separately. No product code, tag, release, or deployment has been committed or
created.

Next: finish the full validation and update this context, then continue the
whole-product remediation with the remaining populated browser journeys and
architecture/product-maturity work. Keep WAN and physical-device evidence
open. The broader initiative is not complete.

## Current state — wire content safety into completed downloads — 2026-10-03 09:29 UTC

Standard Soulseek downloads now inspect the completed file after the output
stream closes and before moving it into the normal download destination.
Dangerous executable signatures are rejected even with ordinary magic-byte
matching disabled; mismatches are quarantined by default. Rejected transfers
and requests are marked failed, and quarantine paths remain deletable through
transfer cleanup. ADR-0001 gotcha `0z1397` is committed separately.

Validation passed: `./bin/lint`; full `dotnet test` (74 application, 5,383
unit, 284 integration); release-note preview; filesystem containment, local
identity, feature-coherence, README-maturity, and roadmap-claim audits; and
`git diff --check`. The new release fragment is present. Product code and
release notes remain uncommitted; no tag, release, or deployment was created.

Known scope: the new signature policy covers the standard Soulseek
`DownloadService` path. Mesh/pod downloads, collection backfills, relay imports,
and multi-source output are tracked in `memory-bank/tasks.md`. Continue those
receiver paths, then resume the broader UX/engineering remediation and Player
audit. Keep WAN/physical-device evidence and populated Discovery/Messaging/
Settings journeys open.

## Current state — cross-node collection sharing recovery — 2026-10-03 07:24 UTC

The multi-node **Shared with Me** backfill failure came from share announcements
advertising `127.0.0.1` as the owner URL. Owners now advertise a configured
`sharing.externalEndpoint`; public backfills retain the guarded outbound
connection path, and private backfills require a recipient's exact private or
loopback IP origin. Incoming manifests omit unusable stream URLs when no owner
endpoint is published, and the UI explains the setup. No generic SSRF guard was
weakened.

The latest three-node suite passed 6/6, including two verified downloads. A
contacts diagnostic timeout exposed a late Playwright response subscription;
the listener now starts before route navigation, and the focused invite journey
passes. Build/test/lint gates passed: Web 1,196/1,196, .NET 74 smoke / 5,368
unit / 284 integration, Web lint, `./bin/lint`, strict E2E types, Release
backend build, production Web build, release-note preview, identity scan,
route inventory, and `git diff --check`. Vite reports config-loader and
large-chunk warnings. The remediation baseline passed its policy checks but
stopped at the final branch-sync guard because local `main` is 80 commits ahead
of `origin/main`; no push or release was requested.

Next Steps: continue the active whole-product and Player audits. Remaining work
includes broader populated Discovery/Messaging/Settings journeys, the inbound
PM fixture blocked by its negative message ID, concurrent room publication and
repeat-fairness coverage, and WAN/physical-device evidence. No release,
deployment, or tag was created; product changes remain uncommitted. Two
standalone ADR gotcha commits record newly found validation and response-timing
pitfalls.

## Current state — Player radio and cross-node browser regressions — 2026-10-03 06:33 UTC

The remote radio throughput/seek failure and the cross-node follow failure
from the earlier broad browser run have now both passed focused end-to-end
checks. The 96 kHz two-backend workflow advanced 176 seconds, sought to 373
seconds, observed one ticket and only HTTP 206 responses. The full Player
follow spec passed 2/2, including routed reconnect catch-up and authenticated
cross-node Play/Pause/Seek/Stop updates plus membership revocation.

The final controller also caps a remote ticket below the shared 15-minute host
announcement TTL and before the directory expiry; local direct tickets remain
two minutes. Twenty focused radio backend tests, 77 PlayerBar tests, strict
E2E types, production Web/Release build, and the isolated workflows pass.
User-facing docs, changelog, release note, tasks and progress are updated. No
tag, release or deployment was created.

Next Steps: finish validation against the full current worktree, then continue
the open whole-product/Player inventory. Pending items include concurrent room
publication ordering, repeated radio fairness behavior, WAN/physical-device
evidence and remaining route/maturity work. The broad remediation is active;
do not treat these focused passes as a full end-to-end or release gate.

## Current state — whole-product UX and engineering remediation — 2026-10-03 06:24 UTC

The active remediation batch now includes a verified fix for sustained remote
listed-radio playback and seeking. Remote tickets expire before the host's
published capability, seeks reuse the existing fairness admission, and local
direct ticket expiry remains two minutes. The isolated two-backend 96 kHz
browser workflow advanced 176 seconds, sought beyond read-ahead to 373 seconds,
and observed one ticket plus only HTTP 206 mesh responses.

Focused backend and PlayerBar tests, strict browser-spec TypeScript, and the
production Web/Release build pass. User-facing documentation, changelog,
release fragment, task record and progress log are updated. No tag, release or
deployment was created. Product changes remain uncommitted; the immediate
gotchas are recorded in ADR-0001 commits.

Next Steps: continue the whole-product remediation from its open inventory.
Prioritize the remaining cross-node room-state/browser failure, then close the
remaining Player evidence gaps and validate accumulated frontend/backend
changes with the full repo gates. Keep repeated fairness admissions, WAN radio,
physical devices and other assistive-technology combinations open until
directly verified.

## Current state — React 19 web compatibility and `.333` release — 2026-09-30 23:01 UTC

React 19.3.0 is validated with the Fomantic UI React 3 beta.5 package patched
from upstream PR #49. Repo PRs #343 and #344 are merged. The Fomantic Portal
now cancels delayed hover timers on unmount; the
fake-timer regression passes in the full 1,115-test Web suite. Vite routes the
React19 `react-fomantic-ui` alias into the component chunk; its generic vendor
chunk is 584.13 KB and the 600 KB bundle budget passes. The guarded release
gate also passed packaging/remediation checks, output/subpath smoke, 5,346 .NET
unit tests, 74 smoke tests, and 40 integration smoke tests.

The migration source is tagged at `6f13371c0`; `main` is synced through
`38ccd3c5b`, including the release automation's stable metadata commit. GitHub
confirms PRs #343 and #344 merged at 21:02 UTC, and the fork has no open issues
or PRs. Stable release `2026093022-slskdn.333` was published at 22:41 UTC.
`scripts/verify-release-artifacts.sh build-main-2026093022-slskdn.333` passed
all six platform ZIP checksums, supporting assets, Linux version, VPN helper,
and bundled Web marker. The guarded gate passed on the second run of the same
immutable tag; its first run had one non-reproducing socket-listener readiness
timeout in the unrelated backend suite.

The release range from `.332` includes React 19 compatibility and Portal timer
cleanup. COPR, Nix, Chocolatey, AUR, Homebrew, and the main `.333` Docker image
job succeeded. The optional Omnibus Testers Docker job is running; the `.333`
PPA job is pending in run `36783137317`. `.332` PPA publication is still
waiting on Launchpad in run `36768526931`. Next: monitor these remaining jobs
and close the follow-up when they complete.

## Current state — Player reduced-motion and Orca speech validation — 2026-09-30 05:14 UTC

The Player pauses analyzer sampling and MilkDrop rendering under the browser's
reduced-motion setting while audio continues. A session-only “Animate anyway”
control is visible at 320 px and works with the keyboard. The full Web suite
passed 1,114 tests across 173 files; all 34 Chromium Player workflows passed.
The generated-PCM reduced-motion workflow verified that analyzer reads stop,
then resume, without pausing audio.

Actual spoken playback status is now verified in one Linux Orca/Chromium
workflow. Playwright keeps the page open while Orca speaks “Now playing,”
“Paused,” and “Playback stopped.” The browser's generated player tone uses a
separate private PulseAudio null sink; only Orca's speech sink is captured. The
1/1 runtime workflow captured 167 active 100 ms windows over 23.6 seconds after
speech-engine preflight, with no Speech Dispatcher connection errors. Runner
shell syntax, strict Player E2E TypeScript and the production Web build pass.
Other screen-reader/browser pairs, spoken volume/equalizer values, physical
assistive technology, the long-session resource plateau, WAN playback and
reciprocal transfers remain open.

Gotchas 0z1299–0z1304 cover Orca service startup, app-list timing, nested shell
quoting, speech socket length and audio-sink isolation. The `.331` PPA workflow
`36660736959` remains in progress; no `.332` tag was created for this internal
test and documentation batch.

Next Steps: continue the remaining Player audit. Keep other assistive-
technology combinations, physical devices, long-session resources, WAN playback
and reciprocal transfers open until directly verified.

## YunoHost catalog follow-up — 2026-09-30 16:53 UTC

YunoHost/apps PR #3627 was merged by a maintainer as `0b1cfc1a6`. Its catalog
entry points to `YunoHost-Apps/slskdn_ynh` on `testing` and remains
`inprogress`. The reviewer assigned level 6 after the repository transfer.
The separate CI-gauge PR #1 is intentionally phony and must remain unmerged;
its level-0 status is expected while unmerged, so do not infer lifecycle test
results or promote the catalog state from that status. Check case-level CI
results before changing `inprogress` or the `testing` branch.

## Historical state — Player pause-time rendering runtime validation (superseded 2026-09-30 03:17 UTC)

The three-hour Chromium resource capture stopped after 132/180 windows (60
idle, 60 playing, 12 paused); it remains incomplete diagnostic data, not
acceptance evidence. The new analyzer/MilkDrop playback gating and stable
renderer tuning now have runtime coverage: all 22 Visualizer component tests,
all 73 PlayerBar component tests, and all 33 Chromium player browser workflows
pass. The generated-PCM browser check observes analyzer reads stop on Pause and
Stop, AudioContexts suspend, and reads resume on Play. FPS/debug changes keep
the same native renderer instance.

The PiP browser workflow opens a real window, checks focus and rendering, and
verifies Stop/hide cleanup. Chromium headless and Xvfb report the virtual
display's 1280x720 dimensions instead of the requested 360x220; a component
assertion now verifies the requested dimensions. Gotcha `0z1290` records why
the browser test must not treat virtual display bounds as physical sizing.
Commit `b643d60ec` is pushed to `snapetech/slskdN/main`; `3cc732d0a` is
committed locally and awaits the release-preparation docs commit. The versioned
`.330` changelog and audit/task records are prepared; the guarded
release helper still needs to run its full release gate before creating a tag.

Next Steps: run the guarded `build-main-2026093001-slskdn.330` release path and
verify the published artifacts if the gate passes. Keep the Player goal active:
the long resource plateau, real assistive-technology speech, physical device
behavior, representative WAN playback, and reciprocal Soulseek transfers
remain unfinished.

## Historical state — Player `.330` release gate: Cloudron metadata correction (superseded 2026-09-30 03:17 UTC)

The first guarded `.330` release attempt stopped before frontend/backend tests
or tag creation. Packaging validation found Cloudron still pinned to `.328`
while `.329` was the published stable image. The `.329` registry image is
available for Linux amd64 and arm64. Cloudron manifest, immutable versions
catalog and Dockerfile now point to `.329`; packaging metadata validation
passes. Added a release fragment, versioned changelog line and a release
checklist step to sync Cloudron after each new stable image. Gotcha `0z1291`
was committed and pushed as `15df96b6a`.

The next helper run passed packaging and release-note checks, then found the
generated API route index and two active candidate counts stale. The route
inventory and backlog counts were refreshed and committed before the `.330`
release gate. That release tag is now published.

Next Steps: commit/push the refreshed validation documents and rerun the guarded
`.330` helper. If the release build publishes `.330`, advance Cloudron to that
published image afterward. Continue the broader player audit; the resource
plateau, actual screen-reader speech, physical-device behavior, representative
WAN playback and reciprocal transfers remain open.

## Player listed-radio recovery and cross-engine media audit — 2026-09-29 15:07 UTC

An active listed-radio stream now reports actionable retry/refresh guidance
when its host replaces or withdraws the published content. A real two-backend
browser workflow verifies stream cancellation during both changes, refreshed
directory state, replacement playback and the visible recovery copy. The full
radio network spec passes five workflows; its opt-in 15-minute soak is skipped
by default. Immediate gotcha `0z1265` was committed separately as
`b9d475c2d` after the updated message exposed a stale generic-error assertion.

The complete Player media suite passes 32/32 in Chromium and host Firefox. The
matching WebKit container passes 30 and capability-skips its two unsupported
Media Session transport and Document PiP cases. All 1,105 Web tests, strict E2E
TypeScript, Web lint, production build, `./bin/lint`, and `dotnet test` pass
(5,346 unit, 74 smoke, 284 integration). The player copy, browser regression,
audit and release note are updated. Exact release preview, target/identity
checks, and commit/push remain for this batch.

Next Steps: publish the validated player batch without creating a tag. Keep the
broader Player initiative active: get real spoken live-region output through a
disposable screen-reader setup if available, run a long-session resource
plateau, and connect the browser fixture to the local Soulfind simulator for
radio plus actual reciprocal file-transfer validation. Continue to record
physical-device, deployment-WAN and target-hardware requirements with evidence;
do not mark the initiative complete while local work or unresolved gaps remain.

## Player FFmpeg decode failure published — 2026-09-29 07:49 UTC

Commits `5b365ef51` (immediate gotcha 0z1258) and `ec758fa1e` (controller,
Chromium regression, release note and audit/task updates) are published to
`snapetech/slskdN/main`. The actual malformed-audio FFmpeg process previously
returned empty HTTP 200; it now returns 503 before response headers commit.
The 31-case PlayerBar suite, all 1,105 Web tests, Web lint, strict E2E
TypeScript, repository lint and all .NET suites (5,346 unit, 74 smoke, 284
integration) pass. Release preview, target and identity checks pass; remote and
local SHAs match and the worktree is clean. No tag was created.

Next Steps: test FFmpeg's post-output failure abort path and run the current
server-decode failure cases in functioning Firefox/WebKit runtimes. Continue
actual screen-reader speech, physical media controls and output routing,
multi-hour resource plateau, WAN radio behavior and reciprocal-transfer
admission validation. The player goal remains active.

## Player codec-retry batch published — 2026-09-29 04:07 UTC

Gotcha `55bd897e6` and test/audit commit `20de6ec67` are published to
`snapetech/slskdN/main`. Post-push fetch shows exact SHA parity and a clean
worktree. The 29-case PlayerBar suite and three FLAC/MP3/Ogg recovery workflows
pass in Chromium; all 1,098 Web tests, both frontend lint/type gates, repository
lint, and `dotnet test` (5,346 unit, 74 smoke, 284 integration) pass. No
product behavior, release note, tag, or deployment changed.

Next Steps: pursue actual assistive-technology speech, cross-engine and real
FFmpeg failure cases, physical device controls/routing, sustained resource
plateau, WAN radio behavior, and reciprocal-transfer admission. The player goal
remains active.

## Player compressed-format retry validation — 2026-09-29 04:04 UTC

- Added three generated-format browser regressions: FLAC, MP3 and Ogg each
  recover from a controlled transcode-stream 503 through an actual successful
  server FFmpeg retry. The native stream failure and first 503 are injected at
  the browser route; they are not evidence of FFmpeg itself failing.
- Full PlayerBar Chromium suite: 29/29. Web: 1,098 tests / 170 files, lint and
  strict browser TypeScript pass. `./bin/lint` and full `dotnet test` pass
  (5,346 unit, 74 smoke, 284 integration).
- New cases could not run in Firefox/WebKit in this shell: Playwright Firefox
  timed out at navigation, installed Firefox exits on `-juggler-pipe`, and
  WebKit lacks host libraries. The earlier 26-case cross-engine results do not
  include these cases. Audit and tasks now preserve that boundary.
- Gotcha `55bd897e6` is committed locally. The test and evidence updates are
  uncommitted; exact range is internal-only with no release note or tag.

Next Steps: finish diff and publication checks, commit and push this batch, then
continue assistive-technology speech, cross-engine/real decoder failure,
physical device, resource plateau, WAN and reciprocal-transfer validation.

## Player keyboard Tab-order batch published — 2026-09-29 03:46 UTC

Commits `282e14e6b` (immediate Tab-order gotcha) and `86badd421` (browser
regression plus audit/task records) are published to `snapetech/slskdN/main`.
Fetch confirms the local and remote SHA match and the worktree is clean. The
26-workflow PlayerBar suites pass in Chromium and host Firefox; WebKit passes
24 and capability-skips Media Session transport and Document PiP. All 1,098
Web tests, strict browser TypeScript, Web lint and repository lint passed.
This batch changes browser validation and internal audit records only.

Next Steps: pursue actual assistive-technology speech, per-format server-decode
failure/retry, physical device controls/routing, long-session resource plateau,
WAN radio playback and real reciprocal-transfer admission. The player goal
remains active; no release tag or deployment was created.

## Player keyboard Tab order verified — 2026-09-29 03:38 UTC

- Added a browser workflow that walks every visible player focus stop with
  actual Tab input in the expanded layout, advanced-tools layout and compact
  layout. It asserts primary transport order and includes the asynchronous
  output selector deterministically where supported.
- Chromium and host Firefox pass 26/26; WebKit passes 24 with two unsupported
  API skips. All 1,098 Web tests, Web lint, strict browser TypeScript and
  `./bin/lint` pass. Actual screen-reader speech and physical controls remain
  open. This validation/docs batch is internal-only; no release fragment or tag.

## Player decode setup cancellation — 2026-09-29 03:16 UTC

- Pending stream-ticket and playback-info requests now receive an abort signal.
  New seeks cancel the previous metadata request and coalesce to the latest
  target; track replacement and unmount abort setup too. Request-generation
  fencing remains because canceled adapters may still settle.
- Focused streaming/player regressions pass 74/74; full Web tests pass 1,098
  across 170 files. Web lint, strict browser TypeScript, production build,
  repository lint and full backend tests pass. Full PlayerBar browsers pass
  Chromium 25/25, Firefox 25/25, WebKit 24/25 with one unsupported-API skip.
  The exact release preview passed and commit `7c51ff0e8` (plus gotcha
  `113236404`) is pushed to `snapetech/slskdN/main`. No tag was created.
- Player quality audit records actual screen-reader speech, format-specific
  server-decode failure/retry, physical devices, sustained resources, and WAN
  reciprocal-transfer evidence as remaining gaps.

## Player equalizer accessibility published — 2026-09-29 02:56 UTC

- Equalizer range sliders now announce their gain in dB. Component coverage
  verifies the default 0 dB and a changed -3 dB value while retaining the
  native range. The browser case opens EQ, adjusts the vertical slider from the
  keyboard, and checks that its dB text matches the native value.
- The targeted announcement check passes in Chromium, Firefox and WebKit.
  Browser engines map physical arrow directions differently for this vertical
  range, so coverage does not assume which direction increases the value.
- Updated the quality audit, Unreleased changelog and release fragment. The
  complete Web suite (1,095 tests / 170 files), full PlayerBar browser suites
  (Chromium 25, Firefox 25, WebKit 24 with one capability skip), browser type
  check, web lint/build, `./bin/lint`, and `dotnet test` all pass. Exact release
  preview passed and commit `35811a6f3` (plus required gotcha records) is pushed
  to `snapetech/slskdN/main`. No tag was created. Actual screen-reader speech
  and the broader player audit remain open.

## Player volume accessibility published — 2026-09-29 02:40 UTC

The compact and expanded volume sliders now expose rounded percentage values.
The exact post-`.329` release preview passed, identity and fork checks passed,
and commits `4b448ff95` (gotcha) and `db11fa812` (code/docs) were pushed to
`snapetech/slskdN/main`. No tag was created. The overall player audit remains
active.

## Player volume accessibility — 2026-09-29 02:22 UTC

- Both compact and expanded volume sliders now expose a rounded percentage
  through `aria-valuetext`; unit tests cover initial/change values, and the
  cross-browser keyboard case verifies ArrowLeft/ArrowRight announcements.
- Chromium, Firefox and WebKit targeted regressions pass. All 1,094 Web tests,
  Web lint, strict player E2E TypeScript and repository `./bin/lint` pass.
- The audit records that actual screen-reader speech remains unverified. Release
  fragment and Unreleased changelog are prepared; exact-range preview, identity
  and fork checks, commit and push remain. No tag is authorized or created.

Next Steps: validate and publish this accessibility improvement, then continue
the remaining player accessibility, codec cancellation, device, sustained
resource, WAN and reciprocal-transfer audit.

## Player button tooltip audit — 2026-09-29 01:21 UTC

- The ListenBrainz token-clear button now explains that it removes the saved
  browser-session token. Its existing regression checks hover content and
  clearing behavior.
- Repeated AST audit: all 104 Button/button declarations across 23 player
  source files have Popup content. Full Web tests pass (1,094), Web lint and
  production build pass. The prior full browser and .NET/repository lint gates
  cover the modal change; this follow-up only changes a player tooltip/test.
- The `.329` follow-up preview must contain both the dialog-accessibility and
  tooltip fragments. Commit and push this follow-up after final gates; no tag.

Next Steps: validate the two-fragment release preview, commit/push the tooltip
fix, then continue the remaining player device, focus-order, codec-cancellation,
resource and WAN audit.

## Player control tooltip coverage — 2026-09-29 01:18 UTC

- A JSX scan found 103/104 player button declarations wrapped in a `Popup` with
  content. Added an explanation to the ListenBrainz token-clear button and
  extended its autosave/clear unit test to verify hover content.
- Release fragment and Unreleased changelog bullet are prepared. Validate Web
  tests/lint, rerun the source scan and range preview, then commit and push.
  The overall player audit remains open.

## Player dialog accessibility follow-up — 2026-09-29 01:09 UTC

- All eight player modal entrypoints now provide a named dialog, initial focus,
  bidirectional Tab wrapping, and opener restoration. The queue dialog proves
  the entire keyboard entry/exit path; Listed Radio has a semantic role/name
  regression assertion.
- The visual-but-unnamed queue modal reproduced in Chromium before the fix.
  Full player suites pass in Chromium and host Firefox (23/23) and WebKit
  (21 passed, two unsupported-capability skips). The strengthened focus-wrap
  case passes individually in all three. Strict standalone E2E TypeScript,
  Web lint, 1,094 Web tests, production build, `./bin/lint`, and all 5,704
  backend tests pass. ADR-0001 gotchas 0z1226 and 0z1227 record modal semantics
  and strict DOM typing; 0z1227 was committed separately.
- A user-facing player accessibility fragment is prepared. No tag was created.

Next Steps: validate the release-note range, finish the audit/memory updates,
commit and push the change, then continue the wider player audit. Full control
Tab order and screen-reader output, codec cancellation, physical devices,
sustained resources, WAN behavior and reciprocal-transfer admission remain open.

## Post-tag Soulseek download fairness follow-up — 2026-09-28 22:30 UTC

- Download accounting is committed as `ce5245fec`; frontmatter gotcha `623b259d8` records the release-fragment delimiter requirement. Stable `.328` metadata was reconciled in merge `943b7a2f6`; latest pushed head is `0abbd44a0`.
- Focused accounting and Application lifecycle tests pass 21/21. Full `dotnet test` passes 5,346 unit, 74 smoke and 284 integration tests; `./bin/lint` passes. Exact preview from `.328` validates the single new post-tag player fragment.
- The new change remains after immutable `.328`; no new tag or release was created. The broader player audit remains active.

Next Steps: continue with direct radio-admission validation during actual Soulseek reciprocal transfers, WAN/throughput and source replacement checks, then remaining player browser, format, device, accessibility and sustained-resource work.

## Post-tag Soulseek download fairness — 2026-09-28 22:12 UTC

- `.328` is published, and `scripts/verify-release-artifacts.sh` passed for all six archives, checksums, Linux payload and embedded version. Package-channel jobs for Docker/COPR/PPA continue after the release entry.
- New Soulseek-download accounting work landed after the immutable `.328` tag: active payload is counted above the resume offset, terminal attempts are coalesced for persistence, and shutdown drains pending commits. The dedicated accounting and application lifecycle tests pass 20/20; a new fixed release-note fragment is present.
- This work cannot change `.328`. Commit and push it, then assess a separate stable follow-up after `.328` package publishing completes.

Next Steps: commit/push all current download-accounting edits; monitor `.328` packaging; prepare a separately versioned release if the finalized change merits it.

## Final tag-gate count refresh — 2026-09-28 21:44 UTC

- The guarded tag helper validated target, branch sync and all five release-note fragments, then stopped before tagging because new fairness documentation changed the active red-team candidate count to 11,449. Refreshed the durable backlog count; rerun its focused check before pushing. No `.328` tag was created.
- Current source and release notes remain committed; after this documentation update is pushed, rerun the guarded helper on the same release candidate.

Next Steps: pass the active backlog check, commit/push the count refresh, and rerun the full tag helper.

## Final `.328` candidate prepared — 2026-09-28 21:41 UTC

- `.327` published successfully. `.328` now includes authenticated cross-node listen-along and the completed Soulseek fairness accounting updates. The `.327` to `HEAD` range has five append-only product fragments: three cross-node player changes and two fairness changes.
- The focused traffic-accounting and upload lifecycle tests pass 6/6. The earlier full gate predates the fairness follow-up; the exact final pushed head still needs the guarded full gate.
- Stable tag `build-main-2026092820-slskdn.328` remains authorized.

Next Steps: commit and push the versioned changelog, run the guarded tag helper on the clean synced branch, monitor its build, and verify the published assets.

## `.328` scope expanded with live upload accounting — 2026-09-28 21:39 UTC

- After `.327` completed, `origin/main` received the radio-fairness accounting fix. The local follow-up exposes actual socket-written bytes to live fairness totals, serializes the persistence/read boundary to prevent double counting, and adds a regression for evaluation during commit. The existing upload-accounting fragment and new live-fairness fragment are in the `.327` to `.328` range; the final preview will contain five product release-note fragments.
- The focused upload/accounting tests pass 6/6. The earlier full release gate predates this fairness change and is not final validation for the current tree.

Next Steps: commit and push the fairness follow-up, promote its changelog bullet into `.328`, rerun the full release gate on the final pushed head, and use the guarded tag helper.

## `.327` publication complete — 2026-09-28 21:31 UTC

- Hosted run `36470924868` completed successfully, including Launchpad PPA publication. The overlapping-package wait is clear.
- The pushed `.328` candidate has three validated release-note fragments, a passing local full release gate, clean identity and packaging checks, and no unpushed source changes.
- The user authorized stable tag `build-main-2026092820-slskdn.328`; run the guarded helper now, then verify published artifacts and stable metadata.

Next Steps: create the `.328` tag through `scripts/create-release-tag.sh`, monitor its build and publish workflow, and verify release assets.

## Stable release gate passed — 2026-09-28 21:07 UTC

- The complete release gate passes on the pushed `.328` candidate: packaging metadata, remediation and active-bughunt baselines, frontend tests/build/bundle/subpath smoke, 5,337 backend unit tests, 74 backend smoke tests, and release smoke (104 unit plus 40 integration tests). Existing MSBuild target-framework compatibility warnings remain; there are no gate failures.
- `.327` still has one hosted Launchpad PPA publication wait active. Wait for that workflow to complete before running `scripts/create-release-tag.sh build-main-2026092820-slskdn.328`; the helper will repeat the full gate against the exact pushed head.

Next Steps: confirm `.327` PPA publication, create the guarded `.328` tag, verify the published release assets, then update stable metadata.

## Release gate baseline refresh — 2026-09-28 21:01 UTC

- The first full gate passed branch sync, packaging validation, and the other remediation checks, then stopped at the active council backlog because two counts lagged the current scan. Refreshed the two stale counts (474 remote/user-text candidates; 11,446 red-team candidates); the focused backlog check now passes. This changed documentation only.
- `.328` release notes still validate with one concise changelog summary plus three curated user-facing fragments. `.327` PPA publication is the only remaining hosted job before `.328` tagging.

Next Steps: commit and push the baseline refresh, rerun the full release gate, wait for `.327` PPA completion, then use the guarded release tag helper.

## Stable release validation — 2026-09-28 20:55 UTC

- The user authorized stable `.328` (`build-main-2026092820-slskdn.328`). The `.327` release and its six archives passed artifact verification; its hosted workflow has completed all jobs except Launchpad PPA publication wait, which is still active. Hold `.328` tagging until that publisher finishes.
- Release-note preview from `.327` to `HEAD` contains three validated fragments: cross-node room state, local responsiveness, and room delivery before optional directory publication. The versioned `.328` changelog is prepared.
- `main` is clean and synchronized with `origin/main`. Issue #340's numeric-position fix shipped in `.326`; `.328` is warranted for authenticated cross-node room following and its responsiveness fixes.

Next Steps: wait for `.327` PPA publication, run the guarded full release gate and tag `.328`, then verify the published assets and update stable metadata.

## Cross-node room-state responsiveness — 2026-09-28 20:53 UTC

- Host publication now commits and notifies local listeners first, then sends
  authenticated state to active mesh members before optional radio-directory
  work. Fan-out is limited to eight concurrent peers, one second per peer and
  two seconds total. Remote delivery rechecks identity/membership, stores and
  applies state without re-routing; ADR-0025 records the architecture and its
  process-local cache/reconnect limits.
- Verification on this exact tree: 5,337 unit, 74 smoke and 284 integration
  tests; both PlayerBar follow browser workflows including real two-node
  playback; repository format gate, Web ESLint and strict browser-spec TS pass.
  Release build has zero errors and two existing package TFM warnings.
- The exact `.327` to `.328` preview validates three user-facing fragments.
  Local-identity and fork-target checks pass. The validated 17-commit source
  range is pushed to `snapetech/slskdN/main`; post-push fetch confirms a clean
  0/0 parity. No release tag was created.

Next Steps: continue the player audit: publication fairness, sustained resource
and radio throughput, supported formats/devices, accessibility and
focus/contrast. The overall player objective remains active.

## Stable releases and cross-node room state — 2026-09-28 20:27 UTC

- Issue #340's numeric-position regression shipped in `.326`; the `.325`
  baseline reproduces its numeric-token `JsonException`, and current code
  passes the same numeric/string cases.
- `.327` is published and its six platform archives, support files, checksums,
  Linux payload and embedded version passed `verify-release-artifacts.sh`.
  Remaining Docker/PPA workflow jobs are still running.
- Authenticated cross-node listen-along now routes room state to active mesh
  members and applies remote snapshots locally without re-routing. Local
  followers are notified before fan-out, which has a two-second total budget.
  The old camelCase payload reproduced as a 204 on the listener; default wire
  casing now produces a 200 snapshot. Focused backend tests pass 6/6 and the
  two-node Playwright playback/update/revocation scenario passes 1/1.
- Candidate `.328` release notes and changelog are prepared. Next: preview the
  `.327` to candidate range, commit/push the complete tree, pass lint and the
  guarded full release gate, then create the requested stable tag.

## PlayerBar follow-up — 2026-09-28 19:12 UTC

- The complete standard `player-radio-network.spec.ts` run passes all three
  non-soak cases; the 15-minute test stays opt-in and passed separately. Web
  lint passes when run after Playwright cleanup. The real Chromium PlayerBar
  follow/recovery case also passes automatic SignalR reconnect, room rejoin and
  latest-snapshot catch-up on one backend.
- The remaining distributed-state gap is confirmed in source:
  `PodMessageRouter` sends `pod_message` control envelopes, but the control
  dispatcher has no handler for that type; the UDP/QUIC adapters use the legacy
  no-peer overload. The separate `PODMSG:` receiver is a Soulseek path. Next:
  add authenticated mesh-service delivery, current membership checks, local
  subscriber application, ordering and loop prevention, then test two live
  nodes. No release tag or deployment in this player task.

## Update 2026-09-28 19:07 UTC

- Current release work: issue #340's numeric-position fix is already included
  in stable `.326`. A regression test copied to the `.325` baseline reproduces
  the reported `JsonException` for numeric track positions; current source
  passes all three string/numeric cases.
- Candidate `.327` contains the later player audio-intent and host-renewal fixes.
  The 15-minute two-node loopback soak passed with three renewals and four
  tickets; expired-ticket and current-ticket requests returned 401 and 206.
- The exact `.326` to `main` release preview contains those two player fixes.
  Cloudron metadata and Dockerfile now match the currently published `.326`
  stable image.
- Next: run the full release gate, create the guarded `.327` tag as requested,
  and verify the published artifacts. WAN latency, throughput and broader
  PlayerBar follow-ups remain open.

## Update 2026-09-28 18:53 UTC

- Current batch: host renewal and tab fencing are published. The opt-in
  15-minute real two-node browser soak passes: three 204 renewals, four distinct
  remote tickets, 911 seconds of host playback and 909 seconds of listener
  playback. The original 900-second ticket returns 401 after expiry; the latest
  scoped ticket still serves a byte range (206).
- The soak is a loopback test, not a WAN throughput result. Automatic room-state
  cleanup, restart/multi-instance ownership, DHT index contention, repeated
  admissions, sustained throughput and device/accessibility audit remain open.
- Next: finish the other radio-network browser workflows and investigate the
  pending authenticated cross-node room-state application gap. The full
  PlayerBar goal remains active; no tag or deployment.

## Update 2026-09-28 18:19 UTC

## Update 2026-09-28 18:37 CST

The player media browser suite now has 22 workflows: all pass in Chromium and
host Firefox; WebKit passes 20 and skips its unsupported Media Session transport
actions and Document PiP. Generated WAV/AIFF/FLAC/MP3/Ogg playback, absolute
decoded seeks and keyboard transport/paused seek in expanded and compact modes
are covered. Full Tab order and assistive technology are not established.

Strict E2E TypeScript, Web lint and 1,094 Web tests/170 files pass. Full
`dotnet test` and `./bin/lint` pass. Gotchas 0z1224/0z1225 document and prevent
the two strict-typing mistakes fixed during this work. The tagged `.329` codec
test commit was already on origin before this turn; no tag was created here.

Current changes are test/audit/memory only. Before push, rerun whitespace and
identity gates and verify the `snapetech/slskdN` target. After publication,
continue full keyboard-focus/dialog and screen-reader checks, decoder
cancellation, physical hardware, long-session resource, WAN and distributed
state work. Keep the player goal open.

## Update 2026-09-28 21:19 UTC — Player fairness accounting

Production Soulseek uploads now contribute only payload bytes confirmed written by the transfer reporter, batched once per upload attempt and retained on partial failure. Accounting persistence failure does not change the upload result. The focused upload lifecycle suite passes; full validation, release-fragment preview, commit and push remain for this batch. No release tag or deployment was created.

Next: run full backend and lint gates, validate the release fragment and fork target, then commit and push. Keep real-node repeated admission during an active/sustained Soulseek upload open; continue accessibility, browser format, device and long-session resource coverage. The overall player goal remains active.

- Current batch: listed host renewal and browser-session fencing are
  implemented. A five-minute request renews the 30-minute host lease and, while
  listed, refreshes the announcement, DHT index and 900-second stream ticket
  without room position traffic. A fresh explicit Broadcast takes over with a
  new party ID; stale tabs receive 409 and cannot update or Stop the new host.
- Verified: full solution tests pass (5,328 unit, 74 smoke, 284 integration),
  full Web suite (1,094), targeted two-node radio renewal Playwright test,
  player-hook tests, browser-spec TypeScript, Web/Release builds, Web and
  repository lint, role/CSRF/anonymous/route inventory, bundle and output checks.
- Exact release-range preview, GitHub fork target, local-identity scan and
  whitespace checks passed. The implementation and gotcha commits are pushed;
  fetch confirms `main` and `origin/main` both at `bd0c95fd3048f57bde419fe9ffcbfccd1e6a1eee` with a clean tree. No tag or deployment.
- Next: run a 15-minute live host/listener soak, then continue
  automatic cleanup and restart/multi-instance semantics, DHT index contention,
  sustained throughput, format/browser/device and accessibility validation.
  The overall PlayerBar goal remains active.

## Update 2026-09-28 18:20 UTC

- Current task: assess the stable `.327` release candidate, including serialized
  audio-graph intent and five-minute listed-host renewal with browser-session
  fencing. Focused Listening Party unit tests (62), host hook tests (30), and
  the cross-node renewal/fencing Playwright case pass. Repository lint, route
  inventory and release-facing identity checks pass.
- Next: finish the exact-range release preview and guarded stable-release gate,
  then verify published artifacts. No release tag has been created yet.
- Open follow-up work remains: the 15-minute live host/listener soak, room-state
  cleanup after document close/lease expiry, and host media-error synchronization.
  The broader player inspection also remains active.

## Update 2026-09-28 17:16 UTC

- Current task: fix the PlayerBar AudioContext suspend/resume race. Each graph
  serializes native transitions against the latest Play/Pause intent; every
  player-owned pause and cleanup uses that synchronizer. Gotcha 0z1184 was
  documented and committed before implementation.
- Verified: four deterministic audio-graph tests; 1,090 Web; all 25 player
  browser cases; 5,324 unit, 74 smoke and 284 integration; Web/repository lint,
  frontend/Release builds and browser-spec TypeScript.
- The isolated resource sample passes six 60-second windows with 130 frozen
  source/build inputs unchanged after rebuilding the rebased Release server. It
  records 0.608/2.140/0.658% OS-tree CPU and 279.54/315.94/309.90 MiB OS-tree
  PSS for idle/play/paused. Nine proc-stat reads had unknown ancestry; no process
  churn or missing PSS occurred. PSS remained 30 MiB above idle after pause, so
  repeat-cycle retention is open.
- Source/docs are committed locally in the gotcha and player implementation
  commits. The branch is two commits ahead of the verified fork; final-tree
  tests and resource samples pass. Next: refresh the exact-range release preview,
  verify identity/fork targeting, push and confirm clean origin parity. No tag,
  release or deployment.
- Full player goal remains open: 900-second host-capability renewal and tab
  ownership, distributed state/index contention, graph-enabled and broader
  resource budgets, formats, browsers, devices and accessibility.

## Update 2026-09-28 17:10:00Z

- Current task: issue #340 is fixed and released as `2026092816-slskdn.326`.
  The pre-fix numeric-position regression was reproduced; string, number and
  dotted-position tests pass with the fix. Full solution tests, lint, guarded
  release gate and published artifact verification passed. Docker image and PPA
  jobs were still running in the hosted tag workflow at this timestamp.
- Next: confirm those hosted publishing jobs reach a terminal result, then
  resume the open player inspection on real desktop/mobile audio. Physical
  mobile, output switching, Media Session, room reconnect, radio,
  Picture-in-Picture and idle resource measurements remained pending.

## Update 2026-09-28 00:24:15Z

- Current task: cleared. The validated download registration, decoded-seek and
  queued metadata batch is committed and pushed as 9c3168965. The working tree
  is clean. No release tag or deployment was created.
- Next: saved playlist/duplicate browser workflows; resumed restored queues
  through Next/Previous; Media Session/output routing; room reconnect/radio;
  Picture-in-Picture and analyzer idle behavior. Physical mobile and total-process
  measurements remain unverified. The broader player goal stays active.
- Final evidence: nine Chromium workflows, Web 965, backend smoke 74/unit
  5,185/integration 284, builds, lint, build-output, release-preview, whitespace
  and identity checks passed. Latest native renderer sample: 0.43% playing /
  0.51% paused, 10.79 / 9.93 MiB JS heap, zero AudioContexts. These are headless
  renderer observations, not full-process or physical-device results.

## Update 2026-09-28 00:23:09Z

- Current task: download registration, decoded seeking/discovery and queue
  metadata batch is complete and verified. Nine browser workflows, Web 965,
  backend smoke 74/unit 5,185/integration 284, builds and lint all pass. Commit
  and push this validated batch to the verified fork with its release fragments.
- Next: playlist/duplicate browser workflows, Media Session/output routing,
  listen-along reconnect/radio, Picture-in-Picture and analyzer idle work.
  Physical mobile and total-process measurements remain unverified. The overall
  goal stays active; no release tag or deployment is authorized.

## Update 2026-09-28 00:16:59Z

- Current task: finish the download-page registration, discoverable decoded
  formats and decode seek replacement batch. Full solution tests pass: smoke
  74, unit 5,185 and integration 284. Web tests 961 and both lint gates pass.
  Real AIFF paused/playing seeking passes without 429s. The complete browser
  suite is rerunning serially after a transient pre-login network failure;
  await that result before committing source and pushing.
- Next: saved playlist/browser queue scenarios, Media Session actions, output
  routing, room reconnect/radio, Picture-in-Picture and analyzer idle behavior.
  Physical mobile and total-process resource use remain unverified. No release
  tag or deployment is authorized; the overall player goal stays active.

## Update 2026-09-28 00:05:03Z

- Current task: player source batch c9bec1078 is pushed. Six browser workflows
  pass, including a measured native resource baseline with zero AudioContexts.
  Web lint passes. Solution-wide dotnet test is still running integration
  coverage; smoke 74 and unit 5,178 passed. Resume the live validation handle
  before starting another solution run.
- Next: rapid selection between distinct unindexed local downloads, decoded
  seeking, playlist browser workflows, output/Media Session, room reconnect,
  radio, Picture-in-Picture, and analyzer/resource coverage. The full goal stays
  active; physical-device and total-process measurements remain unverified.

## Update 2026-09-28 00:01:23Z

- Current task: validate and push the player Files identity/recovery and mobile
  controls batch. Five real Chromium workflows pass, including indexed shares,
  unindexed downloads, queue reload without autoplay and native playback without
  Web Audio allocation. The web suite passes 960 tests; focused backend tests
  pass 136. All 5,178 backend unit tests pass; solution-wide validation is
  running.
- Next: decoded seeking, queue/playlist browser scenarios, output and Media
  Session actions, room reconnect/radio, Picture-in-Picture, and idle resource
  measurements. Physical mobile validation remains open. No release tag or
  deployment is authorized.

## Update 2026-09-27 21:58:00Z

- Current task: expanded transport no longer fetches Collections on mount. The list loads when its browser opens and shows a loading state while the request is pending.
- Next: finish source/release validation, commit and push to the verified fork, then continue resource review. No release tag or deployment is authorized.

## Update 2026-09-27 21:48:00Z

- Current task: canceled local file searches no longer leave the picker stuck on Loading when the query becomes too short or the modal closes.
- Next: finish source/release validation, commit and push to the verified fork, then continue reviewing picker and playback paths. No release tag or deployment is authorized.

## Update 2026-09-27 21:40:00Z

- Current task: the player Collection picker now clears old rows and ignores delayed item responses for earlier selections.
- Next: finish source/release validation, commit and push to the verified fork, then continue reviewing picker and transport paths. No release tag or deployment is authorized.

## Update 2026-09-27 21:30:00Z

- Current task: listen-along icon actions now have accessible names; file-browser navigation and queue preview controls use helpful Semantic UI Popup tooltips.
- Next: finish source/release validation, commit and push to the verified fork, then continue reviewing player control behavior. No release tag or deployment is authorized.

## Update 2026-09-27 21:20:00Z

- Current task: persisted volume and playback speed are normalized before player state initializes, keeping controls and Media Session on valid values.
- Next: finish source/release validation, commit and push to the verified fork, then continue high-impact player review. No release tag or deployment is authorized.

## Update 2026-09-27 21:12:00Z

- Current task: hiding the browser player now exits follow mode for active and idle rooms. Follow controls remain disabled until the player is shown again.
- Next: validate source and release notes, then commit and push to the verified fork. Continue player interaction review. No release tag or deployment is authorized.

## Update 2026-09-27 21:02:00Z

- Current task: Clear Upcoming now preserves played history, keeping Previous and repeat-all available. Existing visualizer assertions await the lazy canvas in the same user-facing batch.
- Next: finish source and release validation, commit and push to the verified fork. No release tag or deployment is authorized.

## Update 2026-09-27 20:50:00Z

- Current task: existing player UI assertions have been aligned with deferred visualizer loading. They now await the canvas after activation or shortcut input.
- Next: finish repository lint and push the internal-only assertion correction to the verified fork. Continue source review afterward. No release tag or deployment is authorized.

## Update 2026-09-27 20:42:00Z

- Current task: volume, local mute, and playback speed now update both audio elements during crossfade, keeping outgoing audio aligned with the transport controls.
- Next: finish repository checks, commit and push to the verified fork, then continue reviewing playback lifecycle edges. No release tag or deployment is authorized.

## Update 2026-09-27 20:35:00Z

- Current task: audio output switching is single-flight. The selector waits for both elements, rolls both back on failure, and reapplies a late-resolving device choice after player remount.
- Next: finish repository validation, commit and push to the verified fork, then continue the player controls review. No release tag or deployment is authorized.

## Update 2026-09-27 20:25:00Z

- Current task: playback error and buffering status pass implemented locally. Incoming crossfade errors stop outgoing audio, paused seeks do not show Buffering, and late Pause events preserve Error.
- Next: complete source and release validation, commit and push to the verified fork, then continue the remaining transport review. No release tag or deployment is authorized.

## Update 2026-09-27 20:15:00Z

- Current task: async Now Playing write ordering is implemented locally. Browser Play, Pause, and Stop requests now reach the server in event order even when one request responds slowly.
- Next: finish repository validation, commit and push to the verified fork, then continue the player status audit. No release tag or deployment is authorized.

## Update 2026-09-27 20:02:00Z

- Current task: player source audit and broad implementation pass complete and pushed to fork `main` through `fe5a04889`. The working tree is clean.
- Next: perform the tracked live desktop/mobile audio inspection before claiming parity with native desktop players. No release tag or deployment was created.

## Update 2026-09-27 19:55:00Z

- Current task: lightweight analyzer frame work reduced. Spectrum and scope canvases now draw near 30 fps and reuse typed audio sample buffers, retaining hidden-document suspension.
- Next: finish repository checks, commit and push to the verified fork. Continue targeted lifecycle review. No release tag or deployment is authorized.

## Update 2026-09-27 19:48:00Z

- Current task: local Stop and explicit local track selection now exit listen-along follow mode, preventing a later host update from restarting or replacing playback. Host-driven selections preserve follow state.
- Next: complete repository validation and push to the verified fork; review remaining high-impact player paths. No release tag or deployment is authorized.

## Update 2026-09-27 19:40:00Z

- Current task: visualizer Off now unmounts a persisted heavy visualizer tile and shows album art, preserving the chosen engine for reactivation. This closes a lifecycle defect that could load and render the module despite the Off setting.
- Next: validate and push to the verified fork, then review remaining player controls. No release tag or deployment is authorized.

## Update 2026-09-27 19:35:00Z

- Current task: resource review deferred the full visualizer import until its tile activates. The initial Web entry chunk fell from 279.06 KB (80.37 KB gzip) to 171.51 KB (50.60 KB gzip) in the local production build; the visualizer moved to its own 107.99 KB lazy chunk.
- Next: finish repository validation, commit and push to the verified fork. Continue checking player resource and control paths. No release tag or deployment is authorized.

## Update 2026-09-27 19:30:00Z

- Current task: player queue consistency pass implemented locally. Current track, upcoming queue, and history now update in a single pure state transition, including repeat-all and shuffle.
- Next: validate source and release note, then commit and push to the verified fork. Continue auditing player paths afterward. No release tag or deployment is authorized.

## Update 2026-09-27 19:23:00Z

- Current task: broad player lifecycle and listen-along follow hardening is implemented locally. Paused room joins, Stop cleanup, reconnect group membership, stale snapshots, truthful listed-radio tune-in, Picture-in-Picture teardown and active-graph binding, and local Stop cleanup are addressed.
- Next: finish source and repository validation, commit and push to the verified fork, then continue auditing remaining player behavior. No release tag or deployment is authorized.

## Update 2026-09-27 18:36:06Z

- Current task: broad player controls and listen-along reliability pass completed and pushed to fork `main` through `4d383d254`.
- Next: live playback and mobile inspection of queue startup, focused controls, buffering recovery, pod position sync, listed radio join, and browser-only broadcast restrictions on a controlled dev instance. No release tag or deployment was created.

## Update 2026-09-27 18:35:04Z

- Current task: broad player control and listen-along reliability pass implemented. Play Next from an empty queue, restricted session storage, resumed buffering state, focused keyboard controls, live host position, directory join offset and pause state, and browser-only broadcast rejection are addressed.
- Backend build, Web lint/build, bundle budget, repository lint, release-note validation, whitespace, and identity checks passed. Next: commit and push to the verified fork. Live desktop/mobile playback remains a separate pending inspection; no tag or deployment is authorized.

## Update 2026-09-27 18:24:05Z

- Current task: broader player hardening completed and pushed to the verified fork `main` at `d77bafb94`. The push included the full player overhaul and follow-up local commits.
- Next: live desktop/mobile playback inspection on a controlled dev instance, including crossfade interruption, local duplicate files, scrobble thresholds, decoded audio, and tag editing. No release tag or deployment was created.

## Update 2026-09-27 18:23:15Z

- Current task: broader player lifecycle hardening implemented. Crossfade interruption, seek-based scrobble inflation, duplicate local-file queue IDs, stale decode metadata, and remount audio-context cleanup are addressed. Pending playback requests are canceled on Pause, source change, and track change.
- Web lint/build, bundle budget, repository lint, release-note validation, whitespace, and identity checks passed. Next: commit and push to the verified fork origin. Live audio and mobile inspection remains pending on a controlled dev instance; no release tag or deployment is authorized.

## Update 2026-09-27 18:13:17Z

- Current task: player steady-state resource polish complete. Playback now updates top-level position state at visible whole-second boundaries while keeping direct seeks, track resets, and crossfade checks responsive.
- Web lint/build, bundle budget, release-note fragment validation, whitespace check, and identity check passed. Next: live playback/mobile inspection on a controlled dev instance when browser control is available; local port 3000 is an authenticated app instance. No tag or deployment is authorized.

## Update 2026-09-27 18:04:29Z

- Current task: player resource polish completed in commit `b47ff9d60`. Closed player dialogs now mount only when opened, avoiding repeated suggestion and stats work on position updates.
- Web lint/build, bundle budget, release-note validation, and identity check passed. Next: perform live playback/mobile inspection in a controlled dev instance when browser control is available. The local port 3000 is an authenticated app instance, not this checkout's Vite target. No tag or deployment is authorized.

## Update 2026-09-27 18:02:22Z

- Current task: continued player resource polish after seek/tag hardening. Pause/resume no longer repeats ListenBrainz playing-now calls, while repeat-one resets the scrobble marker for each play.
- Web lint/build, release-note fragment validation, and identity check passed. Next: commit the fix, then perform live audio and mobile smoke checks when browser workspace control is available. No tag or deployment is authorized.

## Update 2026-09-27 17:58:41Z

- Current task: further player hardening completed after commit `15875440b`. The changes route all seek/restart controls through the absolute track timeline and isolate tag-edit copies from concurrent scans on Windows. Backend build, repository lint, Web build/lint, bundle budget, and identity check passed.
- Next: perform live browser/audio smoke checks when a supported browser control surface is available, then review before release. No tag or deployment is authorized.

## Update 2026-09-27 17:51:28Z

- Current task: player suite implementation and follow-up hardening completed in the working tree. Repeat-all, seek behavior, layout remounts, output devices, playlist rollback, file URL cleanup, and tag/stream reference consistency received another review pass.
- Backend build, repository lint, Web lint/build, and bundle budget passed after the follow-up edits. The earlier focused player and Collections tests preceded the follow-up edits.
- Next: perform live desktop/mobile playback, fallback decoding, and tag-edit smoke checks when browser workspace control is available; review the code diff before a release. Continue YunoHost catalog PR #3627 separately.

## Update 2026-09-27 17:25:00Z

- Current task: player suite overhaul implemented in the working tree. Compact playback, queue and Collection playlists, browser-local file playback, on-demand FFmpeg fallback, Iris styling, and collection metadata/tag editing are in place.
- Backend build, Web build, Web lint, repository lint, and release-note fragment validation passed. Focused player and Collections tests passed earlier in the implementation.
- Next: review and commit the player changes; perform live playback and tag editing smoke checks before release. Continue YunoHost catalog PR #3627 review separately.

## Update 2026-09-26 00:12:50Z

- Current task: complete. The YunoHost package and catalog submission are
  published; root commit 729bb171e and package-repository commit 4a2c89d are
  pushed. Package branches main and testing both point to the fixed manifest.
- Full YunoHost package_check on YunoHost 12.1.41.2 (Bookworm) passed all seven
  cases: linter, root/subpath/multi-instance installs, backup/restore, upgrade,
  and URL changes. The overall catalog level stays 0 because the app is not yet
  merged into catalog metadata; all lifecycle case summaries are OK. The
  checker reports one linter warning and three possible improvements.
- PR #3627 is open and its body now includes the full validation. Keep the
  catalog entry testing/inprogress until maintainers finish review.
- Temporary test containers, extra bridge, and firewall exceptions are
  removed. LXD service/socket are stopped and disabled; its configured default
  pool and Bookworm test image remain for a future rerun.
- Next: await YunoHost maintainer review and any requested changes.

## Update 2026-09-25 22:27:22Z

- Completed the VPN-agent onboarding request and pushed it to `main` in merge
  commit `bfba634b6`, together with the active `packaging/yunohost` branch.
- Added first-use VPN-agent instructions to the release archives for Linux,
  Windows, and macOS. Fixed the bundled Linux installer to use its prebuilt
  helper, persist settings, order external tunnels before routing, and enable
  the ingress unit. Windows and macOS now reject missing VPN interfaces before
  applying firewall rules.
- Validation passed: `dotnet test` (74 smoke, 5,161 unit, 284 integration),
  `./bin/lint`, packaging metadata validation, shell syntax, release-note
  preview, target verification, and the local-identity leak check. No release
  tag was created.
- Other local refs were reviewed: historical PR refs are already integrated or
  contain stale dependency snapshots; the React 19 refs remain incompatible.
  The separate YunoHost subtree-export branch has no shared Git history and was
  not merged.
- Next: continue with YunoHost catalog PR #3627 review and package CI when
  maintainers report back; keep the catalog on `testing` and `inprogress`.

## Update 2026-09-25 22:21:00Z

- Current task: complete. Prepared the YunoHost v2 package, committed it to
  the slskdN workspace, published `snapetech/slskdn_ynh` with `main` and
  `testing` branches, and opened YunoHost/apps PR #3627. The catalog points to
  `testing` and remains `inprogress` while maintainers review the package.
- Added checksum-pinned amd64/arm64 assets from stable release
  `2026092517-slskdn.325`, subpath-aware NGINX configuration, a generated web
  password, and one exposed shared Soulseek TCP/UDP listener. Added the
  `non-free-network` antifeature and removed the fulfilled `slskd` wishlist
  item from the catalog PR.
- Validation: package manifest/scripts/general checks pass in package_linter;
  catalog_linter passes with existing unrelated warnings; logo and shell checks
  pass; systemd-analyze verify passes with package placeholders resolved;
  `./bin/lint` passes; `dotnet test` passes 74 application, 5,161 unit, and
  284 integration tests.
- Limitation: full YunoHost package_check could not run locally because no
  LXD runtime is available. The YunoHost PR currently has no reported status
  checks. Unrelated concurrent VPN/packaging edits remain unstaged.
- Next steps: await YunoHost maintainer review and package CI for install, URL
  changes, upgrade, backup, and restore. Keep the catalog on `testing` and
  `inprogress` until those checks pass.

## Update 2026-09-25 18:04:00Z

- Completed the requested commit/push of valid repository work and published
  stable releases `2026092516-slskdn.324` and
  `2026092517-slskdn.325`. The `.324` source included the Linux Mint 22.3
  installer correction and the other validated pending repository changes;
  `.325` fixes the missing pnpm bootstrap found by the `.324` Docker build.
- Validation passed locally and on the hosted release gate: Web (948 tests),
  .NET (5,161 unit, 74 smoke, 40 integration), all six platform archives, and
  the multi-platform Docker image. The `.325` installer asset checksum matches
  its release manifest, `bash -n` passes, and the latest-download URL returns
  HTTP 200. Local Docker web-stage and full-image builds also passed.
- The original `0.24.5-slskdn.133` download URL was not a published release
  asset; the separate repository bug was using Linux Mint 22.3's identity as
  the Microsoft APT distribution instead of its Ubuntu 24.04 base. README now
  uses GitHub's latest installer URL, and the installer uses Ubuntu Noble's
  native .NET feed for Mint 22.3 while removing the stale invalid Mint source.
- Next steps: monitor the still-running `.324` Launchpad publication wait and
  the `.325` PPA job queued behind it. Do not resubmit either source version
  while Launchpad is processing the existing uploads.

## Update 2026-09-25 16:37:34Z

- Current task: commit and push the validated pending work, then cut stable
  release 2026092516-slskdn.324 with the Linux Mint installer fix.
- The installer now maps Linux Mint 22.3 to Ubuntu 24.04's native .NET feed,
  removes the stale invalid Mint-specific Microsoft source before APT refresh,
  and rejects unknown Mint bases. README install instructions now fetch the
  latest installer asset with a success guard before execution.
- Integrated the pending Unraid listener correction, performance and Wishlist
  ranking refactor, root pnpm workspace migration across local/AUR/CI/release
  entry points, bundle-size checks, and WireGuard ingress endpoint routing.
  Hostname endpoints continue to work when they resolve to IPv4; Vitest
  migration remains deferred.
- Local validation passed: .NET tests (74 smoke, 5,161 unit, 284 integration),
  Web tests (948), Web lint/build, bundle budget, build-output and subpath
  checks, repository lint, pnpm frozen install, packaging metadata, workflow
  YAML, and Linux installer mapping/safety checks.
- Next: commit and push the tree, run the guarded .324 release helper, then
  verify the hosted release assets and package jobs.

## Update 2026-09-24 21:11:00Z

- Published `2026092420-slskdn.323` using guarded tag
  `build-main-2026092420-slskdn.323`. The GitHub release is latest; all six
  platform archives, their SHA256 checksums, required assets, Linux version,
  VPN helper, and Web marker passed `scripts/verify-release-artifacts.sh`.
- The first hosted gate attempt failed one fragmented SOCKS handshake test.
  The immutable-tag rerun passed the complete release gate; the focused local
  test passed 10/10 repetitions. No source workaround was added.
- Main Docker, COPR, Homebrew, Nix metadata, AUR, Chocolatey, and release
  announcements succeeded. The PPA publication wait and optional Omnibus
  Testers image were still running at 21:11Z; tasks track both plus the
  unresolved `.322` Launchpad publication.
- Security status remains clear: zero open GitHub CodeQL, Dependabot, and
  secret-scanning alerts, zero npm audit vulnerabilities, and no vulnerable
  NuGet packages. PRs #326/#327 remain open because React 19 is unsupported by
  Semantic UI React's current peer contract and the combined beta migration
  still fails frontend checks.
- Next: check whether Launchpad published `.322` and `.323`, and whether the
  optional Omnibus Testers image finished. Do not retry a same-version PPA
  upload while Launchpad is processing it.

## Update 2026-09-24 20:13:00Z

- Preparing the requested follow-up stable release as
  `2026092420-slskdn.323`, the next date-and-sequence version after `.322`.
  The public version is the normal stable format; the tag-only build trigger
  uses the required `build-main-` prefix and guarded release helper.
- Investigated Dependabot PRs #326/#327 against current official React and
  Semantic UI React documentation and tested React 19.3 with the Semantic UI
  React v3 beta in an isolated worktree. The probe still has 3 frontend test
  failures and an uncaught event-handler exception; keep the production tree
  on React 18 and leave these incompatible PRs unmerged.
- Current security checks are clear: zero open GitHub CodeQL, Dependabot, or
  secret-scanning alerts, zero npm audit vulnerabilities, and no vulnerable
  NuGet packages. `dotnet test` passes 5,519 tests and `./bin/lint` passes.
- The `.322` release assets were verified. Its PPA wait timed out while
  Launchpad kept the Jammy source Pending; the build later succeeded, but its
  exact binary is still awaiting publication. Track this separately from the
  `.323` release.
- Next: validate the new release note and changelog, commit and push the
  release preparation, create the guarded `.323` tag, then verify hosted
  artifacts and publication jobs.

## Update 2026-09-24 18:13:00Z

- PR #338 is merged to `main` at `6dc9ecc08`. The fork has zero open issues
  and zero open CodeQL, Dependabot, or secret-scanning alerts. Hosted build,
  CodeQL, dependency/container, E2E, Nix, load, performance, release-note, and
  identity checks passed; Windows Smoke remains queued because no matching
  runner is available.
- Prepared changelog version `2026092418-slskdn.322` with the merged
  dependency and upstream parity changes. The full audit and final GitHub
  status are in `docs/dev/upstream-parity-audit-2026-09.md`.
- Next: push the release bookkeeping to `main`, run the guarded release gate
  through `scripts/create-release-tag.sh`, then verify the hosted release and
  published artifacts.

## Update 2026-09-24 17:54:00Z

- Current task: audit and apply compatible upstream slskd fixes from the
  preceding six months, then push and cut the authorized stable release.
- Audited all 77 upstream PRs merged between 2026-03-24 and 2026-09-24; the
  complete decision list is in `docs/dev/upstream-parity-audit-2026-09.md`.
  Seven gaps were implemented: lazy share enumeration, WAL checkpoints,
  bounded default disk logs, HTML cache revalidation, virtualized Browse rows,
  share alias parsing with `]` paths, and Relay URL normalization. The missing
  upstream #1699 audit row was checked and is already supported here.
- GitHub currently has no open issues and zero CodeQL, Dependabot, or
  secret-scanning alerts. PRs #326/#327 remain open because their React 19
  updates fail against the current Semantic UI React compatibility boundary.
- Full Web tests passed (948), full .NET tests passed (5,519), Web lint/build
  passed, and `./bin/lint` passed. The API-only process test harness now runs
  headless; its integration suite passed all 284 tests.
- Next: finish the release gate, push the parity branch and merge its PR after
  required checks pass, then run the final `main` gate and create the
  explicitly authorized stable tag.

## Update 2026-09-24 16:42:00Z

- Current task: complete issue #336's stale peer search response fix and finish
  the open PR/security audit.
- Root cause fixed: the handler used to inflate and parse the entire compressed
  result list before discovering that its search had ended. It now reads the
  bounded token prefix first, drops stale responses, and rechecks active
  search registration after parsing.
- Local validation passes: full .NET tests (5,514), ./bin/lint, release-note
  preview, and vendored runtime sync against its pinned source.
- Merged compatible PRs #333, #328, #329, #334, and #335. PRs #326 and #327
  remain open because React 19 is incompatible with the current Semantic UI
  React ref path; migration and revalidation are follow-up work. The current
  CodeQL, Dependabot, and secret-scanning alert counts are zero. Windows Smoke
  lacks a matching repository runner.
- The issue's connection-count rise from 13 to 2,259 is outside the parser
  root cause and needs separate measurement before any lifecycle change.
- Next steps: open the fix PR, wait for its hosted checks, merge once required
  checks pass, and refresh the GitHub issue, PR, and security-alert audit.

## Update 2026-09-21 18:48:16-06:00

- Corrected the Unraid template and copy-ready support documents to match the
  consolidated listener layout: 50300/tcp carries Soulseek and mesh TCP,
  while 50300/udp carries DHT, mesh, and QUIC traffic. Removed stale
  50305 and 50401 mappings; loopback QUIC backends remain unpublished.
- Updated packaging metadata validation, added release-note fragment
  20260921-unraid-consolidated-ports.md, and recorded gotcha 0z905.
- The prior focused validation passed XML parsing, packaging metadata checks,
  release-note validation, ./bin/lint, and dotnet test (74 application,
  5,156 unit, 284 integration tests).

## Update 2026-09-15 Performance Refactoring Follow-up

- Completed the root pnpm workspace migration across CI, E2E, release, and
  packaging workflows; added Vite bundle size and growth checks.
- Updated RateLimiter tests for atomic execution-slot accounting. The pending
  work still needs validation against the current main branch and dependency
  versions before it can be included in the next release.
- The full Vitest migration remains deferred because legacy tests use
  node:test mocks and process-wide SQLite fixtures.

## Update 2026-09-14 Performance Refactoring

- Replaced blocking semaphore coordination in transfer, relay, share,
  rate-limiter, and blacklist-validation paths; cached Wishlist quality keys.
- Added a pnpm workspace for Web and E2E packages and removed their nested npm
  lockfiles. Pending work needs current-main integration validation.

## Update 2026-09-06 20:40:06-06:00

- Released the Wishlist, blocked-user, navigation, System-tab, transfer-table,
  and transfer-preference fixes as `build-main-2026090620-slskdn.321`.
- The pushed branch passed the full release gate, including 947 Web tests,
  5,156 .NET unit tests, 74 backend smoke tests, 144 integration smoke tests,
  and the authenticated API/Playwright regression suite (6/6).
- Next steps: monitor the hosted tag build and verify its published artifacts.

## Update 2026-09-06 20:26:17-06:00

- Current task: fix the tester-reported Wishlist, blocked-user, navigation,
  System-tab, transfer-table, and transfer-preference regressions.
- Implementation is complete. Exact Wishlist matching is enforced across
  direct Soulseek, mesh, bridged, persisted, and automatic-download boundaries;
  blocked users are durable through the authenticated API; grouped menus and
  dark-theme tab surfaces are readable; and transfer headers, rows, columns,
  and per-direction view preferences share one state contract.
- Reproduction/fix coverage passes: full Web tests (`947/947`), Web lint and
  production build, full .NET tests (`5514/5514`), `./bin/lint`, authenticated
  API checks, and six selected Playwright regressions.
- Next steps: commit the implementation and release metadata, push `main`, run
  the guarded release gate, rerun the authenticated API/Playwright checks, and
  create the authorized `build-main-2026090620-slskdn.321` tag only after all
  checks pass.

## Update 2026-09-03 22:42:25Z

- The `.320` stable runtime image remains healthy and published, but its
  optional omnibus tester image failed independently while building
  `c2patool 0.27.17`: unlocked Cargo resolution selected `tinyvec 1.13.0`,
  whose no-std build does not compile because `vec!` is not in scope.
- Added `cargo install --locked` to
  `packaging/docker/install-optional-media-tools`. A local locked install of
  `c2patool 0.27.17` completed successfully and selected the upstream lockfile's
  `tinyvec 1.12.0`; gotcha `0z893`, the release note, and the Unreleased
  changelog entry are recorded. The immutable `.320` tag predates this
  follow-up; no additional release tag has been created yet.
- Next step for this follow-up is an explicitly authorized tag/build if the
  omnibus tester image is required. The `.320` core release, Chocolatey CCR
  moderation blocker, Launchpad build, and live media-mount blocker remain as
  recorded below.

## Update 2026-09-03 22:36:17Z

- Stable release `2026090321-slskdn.320` is published. The first hosted release
  attempt had one transient SOCKS-fragmentation test failure; its rerun passed
  the full gate and all six platform archive jobs. The GitHub Release has 13
  verified assets, the post-release artifact verifier passes, and the main
  multi-architecture Docker image is published at
  `sha256:1fafd65f2af5aca20da4da99dc653f5aad37b3813fdebd77361dde06b8bb7262`.
- AUR, Homebrew, COPR, Nix, Discord, and Docker publication succeeded. The
  Chocolatey tag job returned HTTP 403; the exact `.319` package endpoint is
  reachable but its package metadata remains `Submitted` with no approval
  date, so `.320` must be retried after Community Repository moderation.
- Launchpad accepted the `.320` Jammy source and is building it. The older
  `.318` rejection in the attached message is now explained by that source
  being superseded by `.319`; `.319` is currently published for Jammy.
- The live validation host has the `.320` image pulled and the stopped service
  override pinned to it. Exact `slskdn`/`slskr` processes and containers are
  absent. Deployment cannot start because the configured media paths are absent
  while the existing `resize2fs` operation holds the media block device. Do not
  interrupt it or create replacement mount directories.
- Repository audit remains clean: only `main` exists remotely, there are no
  open pull requests, and open Dependabot, CodeQL, and secret-scanning alerts
  are all zero. The local checkout is synchronized at the workflow-generated
  stable metadata commit.
- Next steps: monitor the Launchpad build and CCR moderation; retry the
  existing `.320` Chocolatey publication after approval; start the service only
  after the configured media mount is available.

## Update 2026-09-03 21:42:27Z

- Current repository audit: complete. PRs `#319` through `#324` are merged to
  `main`; the fork has no other remote branch, no open pull requests, and zero
  open Dependabot, CodeQL, or secret-scanning alerts. The local worktree is
  clean and has only the `main` branch.
- The final Web dependency fix keeps React and React DOM on 18.3.1 because the
  current Semantic UI ref package calls the React 18-only `findDOMNode` API.
  React 19 reproduced all 10 Admin Policies render failures; the corrected
  tree passes the full Web suite (`939` tests), lint, and production build.
- The next stable tag is authorized and prepared as
  `build-main-2026090321-slskdn.320`, including the validated compatibility
  release note. The prior `.319` live deployment remains blocked by the
  existing media-volume filesystem operation; do not interrupt it or create
  replacement mount directories.
- Next steps: run the guarded `.320` release tag gate, verify hosted artifacts,
  then update the live validation service only when its configured media volume
  is safely available.

## Update 2026-09-03 20:47:00Z

- Current repository and corrective-release task: complete. Stable release
  `2026090318-slskdn.319` is published from `main`; the hosted build gate,
  platform artifacts, Docker main image, and Chocolatey publication passed.
  The PPA job is still waiting for Launchpad's asynchronous publication.
- The Chocolatey control experiment succeeded with package version
  `2026090318.0.0.319`; the exact public package endpoint returns HTTP 200 and
  the package page is in normal validation/verification review.
- The live validation host has the `.319` image pulled at digest
  `sha256:5a162be070b824d8b1e13dd067a7d412691b226cb7ac8dc094a35d4eba3c5ae7`,
  and its service override points to that tag. The application service is
  stopped, with no matching application container or exact `slskdn`/`slskr`
  process present.
- Deployment remains blocked before Docker launch because the configured media
  directories are absent while the existing media LV is held by a long-running
  `resize2fs` operation. Do not interrupt that operation or create substitute
  mount directories. After the LV is available, start the service and verify
  health/version.

## Update 2026-09-03 20:09:19Z

- Current task: correct the stable Chocolatey publication and prove the fix
  through a fresh package upload.
- Root cause: stable package versions were generated as
  `YYYYMMDDHH.0.0-slskdn.N`, a dotted SemVer 2 prerelease unsupported by the
  Chocolatey Community Repository. The older green `.193`/`.197` jobs were
  false greens because their exhausted 504 retry path exited successfully.
- Both publish workflows now map stable tags to four numeric components,
  avoid passing a package path to Chocolatey v2, validate the generated nupkg
  name, and check the exact public package endpoint after upload. The nuspec
  has the repository metadata needed for review.
- Local YAML/PowerShell, package metadata, lint, full .NET tests, and release
  note preview passed. Commits `c4431a2a7` and `e8853cee6` are pushed to
  `main`.
- Next steps: cut `2026090318-slskdn.319`, verify the Chocolatey package is
  present at `2026090318.0.0.319`, then update the release/deployment status.

## Update 2026-09-03 18:30:28Z

- Current task: complete. Issue #318 was fixed, tested, committed, pushed to
  `main`, and released as `2026090318-slskdn.318`.
- Evidence: the pre-fix focused regression reproduced the invalid legacy
  threshold serialization (`8/9` passed); the fixed focused suite passed
  `10/10`; the full local release gate passed; the hosted release gate and all
  six platform jobs passed; and published artifact verification passed.
- The GitHub Release is published with 13 verified assets. AUR, Nix, Discord,
  COPR, and Homebrew jobs passed; Docker, Chocolatey, and PPA jobs were still
  asynchronous when recorded.
- Next steps: none for this task.

## Update 2026-09-03 18:04:56Z

- Current task: fix and release issue #318, “Policies tab changes do not
  persist.”
- Reproduction: the current Admin Policies save path emits
  `transfers.download.auto_replace_threshold: 0` and a fallback empty
  `web.authentication.api_keys.automation` entry when the canonical config
  has no API key; backend whole-document validation rejects those values.
- Fix: preserve canonical auto-replace values, omit incompatible legacy
  threshold/interval fields, skip absent API-key mappings, and preserve an
  existing key when its replacement input is blank. Focused Web regression
  coverage passes (`10/10`) after failing (`8/9`) before the implementation.
- Next steps: run full validation, push `main`, prepare the versioned changelog,
  and create the authorized stable tag.

## Update 2026-08-21 20:20:49Z

- Current task: complete. Published the Docker permissions documentation for
  multiple download destinations on branch
  `docs/docker-download-permissions` at commit `31be42380`.
- Validation passed: release-note parsing and preview, local identity checks,
  `git diff --check`, backend application tests (`74/74`), unit tests
  (`5143/5143`), integration tests (`284/284`), and `./bin/lint`.
- Next steps: none for this task; the documentation branch is pushed to the
  verified `snapetech/slskdN` fork.

## Update 2026-08-21

- Current task: document and publish the Docker permissions workflow for
  multiple download destinations.
- Added the canonical Docker Download Permissions guide and cross-linked it
  from all relevant user/configuration documentation. The guide explains why
  `:rw` alone is insufficient, how to match host ownership to `PUID`/`PGID`,
  when to use `user:`, and how to verify or troubleshoot local and NAS mounts.
- Next steps: validate the documentation and release-note fragment, commit the
  confirmed files on the documentation branch, and push it to the fork.

## Update 2026-08-21 15:35:00Z

- Current task: prepare the authorized stable release after the Web/toolchain
  and Integrations cleanup.
- Fixed the TypeScript/`typescript-eslint` incompatibility, removed the unused
  vulnerable lint dependency tree, updated nanoid, and made every flat ESLint
  config import direct. Clean install, `npm audit`, and Web lint pass.
- Repaired the extracted Servarr readiness panel and restored its four skipped
  Integrations tests; the focused suite passes `15/15`. Added release-note
  fragments and the `2026082115-slskdn.316` changelog section.
- Next steps: merge the current remote stable-metadata commit, run the full
  release gates, commit/push the final tree, and create the authorized
  `build-main-2026082115-slskdn.316` tag.

## Update 2026-08-21 15:19:55Z

- Follow-up correction complete: the browser player now retains a direct
  Hide/Show control at its bottom-edge location. The hidden state is a small
  restore strip rather than a settings-only dead end; expanded and collapsed
  player surfaces both expose Hide player.
- Focused tests pass (`29/29`); full Web tests pass (`924` passed, `4` skipped),
  and the Web production build passes. The required gotcha is recorded as
  `0z874` in ADR-0001 and committed separately.
- Next steps: none for this follow-up; do not create a build or release tag
  unless explicitly requested.

## Update 2026-08-21 15:11:13Z

- Current task: complete. Added browser-local System → Experience controls for
  hiding the persistent player and album-candidate panel, with immediate
  same-browser updates, playback gating/cleanup, and focused regression tests.
- Corrected stale feature YAML examples and documented existing multiple
  download-directory support, the explicit mesh/DHT reduction profile, and the
  independent Streaming, Wishlist, auto-retry, and Backfill controls.
- Validation passed focused/full Web tests (`37/37`; `922` passed, `4` skipped),
  Web production build, application (`74/74`), unit (`5143/5143`), integration
  (`284/284`), `./bin/lint`, release-note checks, and diff checks. Standalone
  Web ESLint remains blocked before source analysis by the existing TypeScript
  7 / `typescript-eslint` parser incompatibility.
- Next steps: none for this task; do not create a build or release tag unless
  explicitly requested.

## Update 2026-08-20 16:22:58Z

- Current task: complete. Built the Search page multi-select workflow with
  filtered select-all, per-row selection, serialized rerun/stop/delete actions,
  and acquisition-profile/provider propagation for replayed searches.
- Added focused regression coverage, the user-facing release-note fragment,
  and the Unreleased changelog bullet. Full Web, backend, lint, build, release
  note, and identity checks are passing.
- Next steps: none for this task; do not create a release tag unless explicitly
  requested.

## Update 2026-08-20 15:43:26Z

- Release `build-main-2026082015-slskdn.313` failed in hosted CI because
  `VerifySocksConfiguration_HandlesFragmentedHandshakeResponse` timed out on
  the unnecessary second SOCKS probe.
- Fixed `expectedLeakPrevention: false` to skip the optional DNS audit probe,
  added a one-connection regression assertion, and recorded gotcha `0z870`.
- Release `build-main-2026082015-slskdn.314` is pushed after the full guarded
  release gate passed. Main is synchronized with origin and the worktree is
  clean.
- Next steps: monitor the `.314` tag-only hosted build and verify artifacts.

## Update 2026-08-20 15:18:44Z

- Release `build-main-2026082015-slskdn.313` is complete. The release gate
  passed and the tag is pushed to `snapetech/slskdN`.
- The release includes the tester fixes for transfer-column resizing and the
  Unraid `/music` shared-directory default. Main is synchronized with origin,
  and the worktree is clean.
- Validation passed: 160 Web test files (`913` passed, `4` skipped), `5143`
  unit tests, application `74/74`, integration smoke `40/40`, frontend build,
  packaging metadata, remediation, and release-note checks.
- Next steps: monitor the tag-only hosted build and verify published assets.

## Update 2026-08-17 21:12:42Z

- Current task: complete. The YAML save compatibility fix and the authorized
  concurrent VPN/runtime changes are committed and pushed to `snapetech/slskdN`.
- Full release validation passed: frontend `911 passed / 4 skipped`, release
  unit `5138/5138`, application `74/74`, smoke unit `104/104`, integration
  smoke `40/40`, packaging metadata, remediation, and release-note gates.
- Stable hotfix tag `build-main-2026081719-slskdn.310` is created and pushed.
- The release note covers supported legacy YAML layouts; no user action is
  required. The external same-ISP hairpin limitation remains documented as an
  infrastructure boundary, not an application success claim.
- Next steps: monitor the tag-only hosted build and verify published artifacts.

## Update 2026-08-17 21:03:59Z

- Validation candidate is release-ready pending the final commit, push, and
  stable tag. The current tree includes the public-peer listener hardening, the
  per-ingress WireGuard/NAT-PMP watchdog recovery, and the Web UI YAML save
  compatibility fix.
- The validation host is running the final self-contained VPN agent build; the
  application health endpoint, headless login UI, malformed-frame probe, live
  Soulseek traffic, and independent VPN-origin public probes are clean.
- Same-provider/ISP hairpin behavior remains intermittent before host ingress;
  packet captures show failed attempts never reach the application. Treat that
  as an external path limitation, not a product success claim.
- Next steps: rerun final gates, commit and push all worktree changes, then cut
  the authorized stable hotfix tag.

## Update 2026-08-17 21:01:16Z

- Current task: hotfix the Web UI's whole-document YAML save failure and publish
  it after the required gates pass.
- Root cause: `OptionsController` used direct `YamlDotNet` deserialization for
  save validation while the runtime YAML provider accepted legacy `global`,
  `integration`, sequence-valued `shares`, and nested upload-limit layouts.
- Fix: normalize those compatibility shapes, preserve canonical values when old
  and new keys coexist, and retain the existing `transfers.groups` handling.
- Validation so far: focused OptionsController backend tests pass `18/18`; a
  live PUT of the exact legacy filter-save document returned HTTP 200; gotcha
  `0z860` and release-note fragment are recorded.
- Next steps: run full tests/lint/release checks, commit and push all current
  tracked and untracked worktree changes as authorized, then create and push a
  stable hotfix tag through `scripts/create-release-tag.sh`.

## Update 2026-08-20 15:09:23Z

- Current task: complete. Fixed tester feedback for the Downloads/Uploads
  column resizing affordance and the Unraid shared-directory default.
- Implemented stable drag-start-based width updates, always-visible resize
  handles, an accessible reset-width control with Popup help, focused
  regression tests, and `SLSKD_SHARED_DIR=/music` in the Unraid template.
- Recorded gotchas `0z861` and `0z862` immediately after the implementation
  fixes and committed those documentation entries separately as required.
- Validation passes: focused Web tests (`3/3`), full Web tests (`913` passed,
  `4` skipped), application (`74/74`), unit (`5143/5143`), integration
  (`284/284`), `./bin/lint`, Web production build, packaging metadata, Unraid
  XML parsing, and diff checks. Standalone ESLint remains blocked before
  source analysis by the existing TypeScript 7 / `typescript-eslint` parser
  incompatibility.
- Next steps: none for this task; do not create a build tag.

## Update 2026-08-17 19:26:00Z

- Current task: final validation and release of the public VPN ingress fix;
  release tagging is authorized after the gates pass.
- Built and deployed the exact `107c2bb6e` tree to the validation service. The
  container reports the matching revision, remains healthy, keeps the existing
  local Soulseek TCP/UDP listeners, and logs VPN readiness, public-port
  advertisement, Soulseek login, and DHT readiness.
- Headless HTTP/Chromium inspection rendered the current `slskdN` login UI and
  current hashed assets. Four independent VPN profiles completed direct public
  Soulseek `UserInfo` exchanges. Manual NAT-PMP renewal preserved the mapping,
  ingress veth, nftables chain, and application listeners; one immediate
  post-renew probe timed out once and passed on retry.
- Release documentation covers the one shared TCP forward, optional shared
  UDP forward, public/local port separation, native nftables handling, and
  non-disruptive renewal.
- Next steps: run the final release gates, commit and push all work, then cut
  `build-main-2026081719-slskdn.309`.

## Update 2026-08-17 17:41:34Z

- Current task: live port/interop validation complete; release remains paused
  while port merging is being tested.
- Validation: the current build passed the full `61/61` cross-client matrix
  locally and through a second isolated VPN profile, plus raw Soulseek.NET,
  upstream slskd, and two full-instance mesh/search checks. Offline validation
  passed application `74`, unit `5135`, integration `284`, vendor Connect
  `57`, `./bin/lint`, and diff checks.
- Deployment: the validation service is healthy and listening on the existing
  shared TCP/mesh target `44508`. No switch to `50305` was made; that is a
  separate mapping, not the current TCP listener.
- Known boundary: external public-forward reachability is not proven from the
  available test paths; one reverse VPN transfer hit the provider's public
  endpoint hairpin/ACL limitation. The local application and VPN-side paths
  passed.
- Next steps:
  1. Preserve the two dirty vendor runtime source/test files for review.
  2. Add and validate the required release-note fragment, then preview the
     release range when release work is authorized.
  3. Only after explicit authorization, commit/push the intended work and
     create a release tag.

## Update 2026-08-17 15:20:52Z

- Current task: complete. Added Lidarr manual/automatic import history with
  persistent status, candidate counts, command tracking, skipped/failed
  reasons, and a dashboard retry action. The manual-import payload fix now
  also prevents Lidarr's `Artist with ID 0` command failure.
- Live validation: built and deployed a temporary validation image to the
  live validation host; the migration completed, the authenticated history
  endpoint returned 200, a no-file import persisted as `Skipped`, and retry
  created a linked second history row through `retryOfId`. The service is
  healthy on the validation image.
- Validation: focused backend Lidarr `38/38`, focused frontend Lidarr `7/7`,
  full backend application `74/74`, unit `5123/5123`, integration `284/284`,
  full frontend `911 passed / 4 skipped`, `./bin/lint`, Docker build, and
  `git diff --check` pass. Standalone frontend ESLint remains blocked by the
  existing TypeScript 7/typescript-eslint parser compatibility error before
  source analysis.
- Next steps:
  1. Commit all current tracked and untracked worktree changes as requested.
  2. Push the verified `snapetech/slskdN` branch and cut the authorized main
     release tag.

## Update 2026-08-17 14:40:03Z

- Current task: complete. Fixed Lidarr manual-import commands failing after
  queuing with `Artist with ID 0 does not exist`.
- Last activity: projected Lidarr's nested manual-import GET resources into
  the flat command payload required by Lidarr, added captured-JSON regression
  coverage, recorded gotchas `0z853` and `0z854`, and added the release-note and
  changelog entries.
- Validation: focused Lidarr tests `35/35`, full application tests `74/74`,
  unit tests `5112/5112`, integration tests `284/284`, `./bin/lint`, and
  `git diff --check` pass.
- Next steps:
  1. Publish through the normal release workflow when explicitly authorized;
     no release tag was created for this fix.

## Update 2026-08-12

- Current task: complete. Release-note and changelog publication enforcement
  is implemented for slskdN.
- Last activity: added append-only structured fragments, PR validation and
  capture metadata, grouped release previews, shared GitHub/Discord release
  bodies, and repository-local tests and documentation.
- Next steps:
  1. Add one new validated `release-notes/*.md` fragment for each future
     user-facing, security, operational, or user-facing documentation change.
  2. Use `python3 scripts/release_notes.py preview --base <base> --head <head>`
     before cutting a release.

## Update 2026-08-05 02:53:32Z

- Current task: stable release `2026080501-slskdn.302` is published and its
  core artifacts are verified. The bounded recovery retry has now completed.
- Final package-channel status:
  - AUR failed again because the AUR service reported maintenance during all
    five push attempts.
  - Chocolatey rebuilt `slskdn.2026080501.0.0-slskdn.302.nupkg`, but all five
    pushes to its public endpoint returned HTTP 504. A public package lookup
    still returns 404, so it was not published.
  - Docker multi-architecture publication and Launchpad PPA publication
    completed successfully; Nix, COPR, Homebrew, Discord/Matrix, and the core
    GitHub release assets are also complete.
- No repository or security finding was muted. AUR and Chocolatey are blocked
  by confirmed external service failures; retry them after service recovery.
- Remaining blockers are unchanged: Windows Smoke has no matching registered
  runner, and npm audit retains the tracked React Router RSC advisory pending a
  compatible patched DOM release or the React Router 8/React 19 migration.
- Next steps:
  1. Retry AUR and Chocolatey after their services recover; do not create a
     replacement release tag for this package-publication retry.
  2. Register a matching Windows runner and rerun Windows Smoke.
  3. Revisit the React Router migration when a compatible patched DOM release
     exists.

## Update 2026-08-05 02:02:32Z

- Current task: release `2026080501-slskdn.302` is published and its core
  artifacts are verified.
- Last activity:
  - Local release gate passed after making the fragmented SOCKS handshake test
    startup deterministic and recording gotcha `0z852`.
  - GitHub Build on Tag run `30966790609` passed the hosted release gate, all
    six runtime publishes, release creation, and artifact publication.
  - `scripts/verify-release-artifacts.sh` passed all six archive checksums,
    package metadata checks, binary version checks, VPN helper presence, and
    bundled Web asset checks.
  - The Nix release metadata workflow fast-forwarded `main` to its generated
    stable metadata commit.
- Package-channel status:
  - Nix, COPR, Homebrew, Discord/Matrix, and core GitHub release assets passed.
  - AUR failed because the AUR service reported maintenance during all five
    push attempts.
  - Chocolatey built the package but its public push endpoint returned HTTP 504
    on all five retries.
  - Docker multi-architecture publishing and Launchpad PPA publication are
    still running in the hosted workflow.
- Remaining blockers:
  - Retry AUR and Chocolatey only after the external services recover; no
    repository defect was found in either job.
  - Windows Smoke remains unvalidated because no runner has the required
    `Windows`, `X64`, and `packer-windows` labels; no check was dismissed.
  - npm audit retains only the React Router RSC advisory. The app does not use
    unstable RSC/server-action APIs; the supported patched core requires a
    React Router 8/React 19 migration, and no matching patched DOM package is
    published. The existing P2 task tracks this explicitly.
- Next steps:
  1. Let Docker and Launchpad finish, then retry failed AUR/Chocolatey jobs if
     their services are available.
  2. Register a matching Windows runner and rerun Windows Smoke.
  3. Revisit the React Router migration when a compatible patched DOM release
     exists.

## Update 2026-08-05 01:09:26Z

- Current task: complete. The open Dependabot PR and security remediation
  sweep is merged and validated on `main`.
- Last activity:
  - Rebased and merged PRs `#284`, `#285`, `#288`-`#291`, and security PR
    `#292`; PR `#286` was already merged before this sweep.
  - Fixed the Wishlist enqueue state race and clarified Auto-Replace versus
    independent Auto-Retry behavior, including the exact
    `transfers.download.auto_retry.enabled: false` setting for users who want
    failed-download retries disabled.
  - Stabilized shared-runner allocation assertions and synchronous mock-server
    teardown, recording the new gotchas in ADR-0001.
  - Patched every locked `brace-expansion` path to `1.1.18` or `5.0.9`.
- Validation:
  - `dotnet test`: application `74`, unit `5081`, integration `284`, all pass.
  - Web: `157` test files, `904` passed, `4` skipped; `./bin/lint` passes.
  - Active backlog, runtime sync, workflow YAML, and local-identity checks
    pass.
  - GitHub reports zero open PRs, Dependabot alerts, CodeQL alerts, and
    secret-scanning alerts.
- Remaining blockers:
  - Windows Smoke was not executable because no runner has the required
    `Windows`, `X64`, and `packer-windows` labels; no check was dismissed.
  - npm audit retains only the React Router RSC advisory. The app does not use
    unstable RSC/server-action APIs; the supported patched core requires a
    React Router 8/React 19 migration, and no matching patched DOM package is
    published. The existing P2 task tracks this explicitly.
- Next steps:
  1. Register a matching Windows runner and rerun Windows Smoke.
  2. Revisit the React Router migration when a compatible patched DOM release
     exists; do not create a tag or release without explicit authorization.

## Update 2026-08-04 20:35:00Z

- Current task: complete. Fixed tester-reported Chromaprint fingerprint failures
  and improved decoder diagnostics.
- Last activity:
  - Corrected `FingerprintExtractionService` to start ffmpeg before reading its
    redirected stderr stream, added child cleanup on bounded-read cancellation,
    and retained useful ffmpeg diagnostics.
  - Preserved exception detail in HashDb metadata activity and made SongID
    capability checks honor custom absolute ffmpeg paths.
  - Added configuration/troubleshooting documentation, focused regression tests,
    changelog/task/progress updates, and ADR-0001 gotcha `0z835`.
- Validation:
  - Focused Chromaprint and SongID tests pass: `9` passed.
  - `git diff --check` passes.
- Next steps:
  1. Run the full repository lint and test gates before merging this work with
     the concurrent Docker/Unraid configuration changes.
  2. Deploy/retest a failed audio file; the previous `StandardError` message
     should be replaced by any real ffmpeg diagnostic or a successful fingerprint.

## Update 2026-08-04 20:45:00Z

- Current task: paused release commit to fix tester-reported HTTPS login errors.
- Last activity:
  - Confirmed Firefox/LibreWolf was rejecting HTTP's non-secure replacement of
    the HTTPS `XSRF-COOKIE-{port}` because cookies are host-scoped rather than
    port- or scheme-scoped.
  - Changed antiforgery cookie issuance and cleanup to use `Secure` consistently
    for mixed HTTP/HTTPS deployments, suppressing HTTP minting while preserving
    HTTP-only behavior, added a regression test, and documented clearing old
    site data plus trusting/configuring the HTTPS certificate.
- Next steps:
  1. Run focused/full tests and lint.
  2. Resume the requested all-files commit/push after validation.

## Update 2026-08-01 17:09:04Z

- Current task: complete repository-side remediation for the Unraid Community
  Applications scan.
- Last activity:
  - Traced `not_unraid_application: 1` to the unrelated Flatpak AppStream XML
    file being recursively scanned as a second Unraid template candidate.
  - Renamed that source to `slskdn.metainfo.xml.in`, updated the Flatpak
    manifest/checker/docs, and recorded the scanner behavior in ADR-0001.
- Validation:
  - The only `.xml` candidates are now `ca_profile.xml` and the Unraid
    template.
  - Flatpak manifest structure, XML parsing, packaging metadata, Unraid smoke,
    shell syntax, and diff checks pass.
- Next steps:
  1. Re-scan the public repository in the Community Applications portal.
  2. Submit for review once the template warning is gone.

## Update 2026-08-01 16:52:00Z

- Current task: complete. Vendored `slskNet.Runtime` now has an enforced
  current-head and content-drift policy.
- Last activity:
  - Added the full fork revision manifest, reproducible local patch, strict
    remote-head/source-plus-patch checker, guarded updater, remediation-gate
    registration, and scheduled/PR GitHub workflow.
  - Corrected active documentation and the listener-rebind release note to
    name `slskNet.Runtime` instead of implying the upstream Soulseek.NET
    package is consumed.
  - Documented the portable `git cat-file -e` existence-check gotcha in ADR-
    0001 and committed that documentation immediately after fixing it.
- Validation:
  - Runtime sync check passes against the live fork head
    `af73ff3f84fda7ba890bb5aea3adf712e5400cf6`.
  - `./bin/lint` passes; `dotnet test` passes application `74`, unit `4985`,
    and integration `284`; vendored runtime unit tests pass `2908/2908`.
- The full remediation baseline passes all checks through runtime sync and
  stops only at the expected local-main-ahead release-branch guard.
- Next steps:
  1. Push the user-requested full current-worktree commit to `origin/main`.
  2. Do not create a tag or release without explicit authorization.

## Update 2026-08-01 16:43:57Z

- Current task: complete the repository-side preparation for the slskdN
  Community Applications listing and Unraid support thread.
- Last activity:
  - Added the required root `ca_profile.xml` with a non-empty profile and
    fork-owned icon/project links.
  - Added all current public Unraid listeners, including DHT/mesh TCP and UDP
    ports plus optional QUIC data UDP, and exposed documented Docker overrides
    as blank advanced fields while preserving safe core defaults.
  - Added `packaging/unraid/SUPPORT_POST.md` and documented the community
    request for discoverable blank environment-variable fields.
  - Passed XML validation, packaging metadata validation, support-post checks,
    `./bin/lint`, `dotnet test`, and diff checks.
- Next steps:
  1. Create the maintainer support thread on the Unraid forum and replace the
     temporary GitHub Issues support link if desired.
  2. Sign in to the Community Applications portal, validate/scan the public
     repository, and submit it for review.
  3. Keep the repository-side task open until the portal accepts the listing.

## Update 2026-08-01 15:09:53Z

- Current task: complete. Gold Star Club is strictly opt-in for every node;
  the live validation deployment is explicitly opted in.
- Last activity:
  - Required exact `true` opt-in for Gold Star reserved-pod creation, DHT
    publication, and automatic enrollment.
  - Updated focused tests and all relevant documentation/configuration
    references.
  - Passed full tests, lint, publish, and diff validation; verified the live
    deployment is healthy and running the current payload with both opt-ins.
- The worker was still waiting for Soulseek login during the bounded
  post-restart sample, so membership was not asserted as an observed result.
- Next steps:
  1. Have a tester exercise the explicit opt-in path after Soulseek login.
  2. Keep the local implementation/documentation changes separate from
     unrelated concurrent worktree edits; no release tag was created.

## Update 2026-08-01 15:45:00Z

- Current task: complete. All established features remain enabled by default;
  explicit disable settings now stop their runtime services correctly.
- Last activity:
  - Restored public DHT and all other feature/transport defaults to enabled.
  - Kept lifecycle gates, the immediate disabled-DHT return, consistent bound
    DHT API options, pod enrollment gating, and safe YAML uncommenting.
  - Passed full application, unit, integration, lint, configuration, and diff
    validation.
- Next steps:
  1. Tester can verify `feature.Dht: false` plus `dht.enabled: false` produces
     no DHT startup wait while default installations continue using DHT.

## Update 2026-08-01 15:05:00Z

- Current task: complete. Experimental network features are dormant when their
  feature flags are false, and fresh installs use privacy-safe defaults.
- Last activity:
  - Completed hosted-service, router-registration, pod-enrollment, disabled-DHT
    wait, default-value, and YAML-template fixes.
  - Corrected the DHT API gate to read the bound root options and made test
    scenarios opt in explicitly to the experimental graph they exercise.
  - Passed application, unit, integration, lint, configuration, link, privacy,
    and diff validation.
- Next steps:
  1. Obtain tester confirmation with an upgraded image and the reduction
     profile in `docs/runtime-feature-gating.md`.

## Update 2026-08-01 14:00:16Z

- Current task: finish validation for tester-reported configuration, feature-
  lifecycle, Gold Star, defaults, and disabled-DHT corrections.
- Last activity:
  - Gated mesh/DHT/pod/VirtualSoulfind hosted services and service-router
    registration with their feature and transport settings.
  - Made network-visible experimental defaults dormant and removed the default
    identifying Soulseek description.
  - Made the commented YAML template safe when one `#` is removed and added
    parser plus hosted-service regression coverage.
- Next steps:
  1. Run complete tests, lint, configuration/package checks, and a disabled-
     feature startup probe.
  2. Update final task state, commit the implementation, and preserve unrelated
     concurrent documentation edits outside this change.

## Update 2026-08-01 13:34:11Z

- Current task: complete. Public documentation now describes experimental API
  gates and network/service lifecycle according to the current runtime.
- Last activity:
  - Added `docs/runtime-feature-gating.md` with current defaults and a bounded
    reduction profile.
  - Corrected the README and example configuration to remove the nonexistent
    `mesh.enabled` option and disclose API-only flags, Gold Star behavior, and
    independent runtime controls.
  - Updated the privacy/security surface table so false API flags are not
    represented as process-dormancy guarantees.
- Next steps:
  1. Decide separately whether to change the runtime defaults or service gates;
     this documentation-only task intentionally preserves current behavior.

## Update 2026-07-31 18:05:00Z

- Current task: complete. Stable self-hosted Tailscale relay release
  `2026073117-slskdn.293` is published and its downloadable artifacts are
  verified.
- Last activity:
  - Published the documentation and tester runbook in commits `b372f2a54` and
    `6def57b15`, then created guarded tag
    `build-main-2026073117-slskdn.293`.
  - Passed the complete hosted Release Gate on retry after an inactive-host
    timeout; the named test passed `50` consecutive local Release-mode runs.
  - Verified all six published archives, checksums, required payloads, bundled
    Web marker, VPN helper payload, embedded version, and the amd64/arm64 GHCR
    manifest.
- Next steps:
  1. Collect tester feedback from the OCI/home Tailscale deployment runbook.
  2. Retry Chocolatey publication after its HTTP 504 service failure.

## Update 2026-07-31 17:20:00Z

- Current task: publish and verify stable self-hosted Tailscale relay release
  `2026073117-slskdn.293`.
- Last activity:
  - Added top-level README and documentation-index links for the CGNAT relay.
  - Added a release-based tester guide covering OCI, the home Tailscale Docker
    sidecar, slskdN configuration, acceptance checks, fail-closed validation,
    and redacted evidence collection.
  - Corrected the sidecar examples to require kernel-mode Tailscale with
    `TS_USERSPACE=false`; documented gotcha `0z798` in standalone commit
    `7fe851167`.
- Next steps:
  1. Validate, commit, and push the documentation release candidate.
  2. Run the guarded release helper for `.293`, monitor hosted workflows, and
     verify published artifacts.

## Update 2026-07-31 17:15:00Z

- Current task: complete. Native Tailscale transport support for the self-hosted
  CGNAT relay is published to `snapetech/slskdN` main.
- Last activity:
  - Generalized the VPS companion from WireGuard-only to validated Tailscale or
    WireGuard transport ownership.
  - Added exact-home-node forwarding, tailnet API-address discovery, peer JSON
    status, bounded Tailscale ping diagnostics, and direct/DERP path display.
  - Added the Tailscale environment example and a Docker sidecar deployment
    guide that routes only slskdN through the OCI exit node.
  - Added lifecycle coverage for broad-CIDR rejection and bounded HTTP 500
    behavior on malformed Tailscale status.
  - Published implementation commit `94e5e7291` plus its standalone gotcha
    commits and verified the GitHub main branch resolves to the same object.
- Next steps:
  1. Await operator deployment feedback. No tag, release, or deployment was
     created.

## Update 2026-07-27 18:00:00Z

- Current task: complete the historical release-note audit and permanent gate.
- Last activity:
  - Updated all 67 published GitHub releases in `snapetech/slskdN` with
    chronological, informative notes while preserving release assets and tags.
  - Fixed backward historical compare selection and replaced empty-release
    output with explicit maintenance/republish boundaries.
  - Added local pre-tag and hosted pre-publication note validation requiring an
    exact versioned changelog section and meaningful highlights.
  - Documented gotcha `0z790` in standalone commit `6d027720e`.
- Validation:
  - All 67 historical bodies generated successfully; current `.292` notes pass
    exact generator/validator coverage with two bullets and 407 non-space
    highlight characters.
- Next steps:
  1. Verify all remote release bodies match the audited files.
  2. Run repository lint/remediation checks.
  3. Rebase the release-generated metadata update, commit, and push.

## Update 2026-07-27 16:57:35Z

- Current task: validate and publish Lidarr rejection policies and visible
  metadata-processing activity as a new stable release.
- Last activity:
  - Added opt-in exact-file cleanup and persistent exact Wishlist
    item/peer/remote-directory suppression for Lidarr-rejected candidates.
  - Restored Wishlist origin IDs on automatic download enqueue so completed
    transfers can be attributed safely.
  - Added a bounded in-memory metadata stage feed, read-only API, and polling
    System Integrations panel for HashDb, Chromaprint, AcoustID, MusicBrainz,
    and auto-tagging.
  - Documented origin-linkage and shared-completed-root gotchas as `0z788` and
    `0z789` in standalone commits.
- Validation:
  - Full Web passes `901` with `4` skipped, zero lint errors, and a successful
    production build. Full .NET passes application `74`, unit `4966`, and
    integration `284`; repository lint passes.
- Next steps:
  1. Run the full backend and Web suites and production build.
  2. Finalize versioned release notes and state documents.
  3. Commit, push, run the guarded release gate, tag the next stable release,
     and verify hosted publication and artifacts.

## Update 2026-07-27 16:00:00Z

- Current task: publish and verify stable `2026072716-slskdn.291` with the
  Docker-to-Windows Lidarr auto-import path fix.
- Last activity:
  - Reclassified the tester report as a released cross-OS path-formatting bug:
    Linux `Path.Combine` emitted mixed separators for a native Windows Lidarr
    destination, while forward-slash drive paths were also rejected by Lidarr.
  - Added Windows destination joining independent of the slskdN host OS and
    changed the regression to the exact reported `/music/downloaded` to
    `D:\downloaded` contract.
  - Documented single-quoted Windows YAML paths and added critical gotcha
    `0z787`.
- Validation:
  - Focused Lidarr import tests pass `10/10`, including the exact tester path.
- Next steps:
  1. Commit and push the release-candidate documentation/context.
  2. Run repository lint and the guarded local release gate.
  3. Create `build-main-2026072716-slskdn.291`, monitor hosted publication,
     and verify the released artifacts.

## Update 2026-07-24 19:46:00Z

- Current task: repository remediation complete; Launchpad is still processing
  the already-built `.290` Jammy binary externally.
- Last activity:
  - Confirmed `.289` compiled successfully but Launchpad rejected the binary
    upload after the `.290` source superseded its exact source publication.
  - Added a shared exact-version publication gate that waits through source
    acceptance, binary build, and binary publication, while failing terminal
    source/build states.
  - Serialized Jammy uploads across both PPA workflows and independently
    serialized each standalone Ubuntu series so a later source cannot overtake
    an active publication.
- Validation:
  - Shell syntax, workflow YAML syntax, packaging metadata, repository lint,
    diff checks, and the synchronized remediation baseline pass.
  - The live gate rejects the superseded `.289` source as expected. The `.290`
    package build log reports a successful binary build. After a bounded
    30-minute observation, Launchpad still reports `Uploading build`, exposes no
    published binary or upload log, and marks the build non-retryable.
- Publication:
  - Gotcha commit `b5a435047`, implementation commit `bda14516b`, and generated
    council-count commit `cde92e314` are pushed to both writable remotes.
  - No additional tag or release was created.
- Next steps:
  1. Recheck Launchpad build `33439006`; retry it only if Launchpad reaches a
     retryable failed state.
  2. Do not submit another PPA source while that exact build remains active.
  3. Do not create another tag or release without explicit authorization.

## Update 2026-07-24 19:16:47Z

- Current task: complete. Stable `2026072418-slskdn.290` is published,
  independently verified, deployed by immutable digest, and healthy on the live
  validation host.
- Last activity:
  - Cleared every open GitHub security and quality record with exact technical
    rationale, committed and pushed bounded release-test hang diagnostics, and
    synchronized workflow-generated stable metadata to both writable remotes.
  - Verified all `.290` archives/checksums and the amd64/arm64 main image at
    `sha256:15e0f62a1991d61a48aaa192b0f12b6296a97628bfec10551f51ff3183b505da`.
  - Preserved the `.287` service definition for rollback, deployed `.290`, and
    confirmed version, HTTP health, DHT readiness, VPN forwarding, Soulseek
    connection/login, zero restarts/OOM, and clean severe/risk logs.
- Validation:
  - Local and hosted release gates pass: Web `900` with `4` skipped, complete
    unit `4964`, application `74`, focused unit smoke, and integration `40`.
  - GitHub reports zero open CodeQL, Dependabot, secret-scanning, issue, and
    pull-request records.
  - Chocolatey's external endpoint returned HTTP 504 on all five bounded
    retries. This did not affect the stable release, verified artifacts, main
    image, or deployment.
- Next steps:
  1. Monitor tester feedback and the live validation service; retain `.287` as
     the immediate rollback image/unit.
  2. Upgrade React Router when a compatible patched DOM release exists.
  3. Do not create another tag or release without explicit authorization.

## Update 2026-07-24 18:26:28Z

- Current task: publish the security/quality and release-diagnostics follow-up,
  then deploy and validate the final immutable release on the live validation
  host.
- Last activity:
  - Dismissed CodeQL alerts `2554`--`2557` as false positives with the exact
    fail-fast authorization rationale, and Dependabot alert `104` as unused
    because this client-only SPA has no React Router RSC/server-action path.
  - Confirmed zero open CodeQL, Dependabot, secret-scanning, normal issue, and
    pull-request records.
  - Reproduced the hosted `.289` unit-test timeout under two-CPU affinity; all
    `4964` tests passed in 40.7 seconds, so the first hosted stall is not
    reproducible. A fresh `.289` hosted attempt is running.
  - Added bounded hang-sequence capture to all .NET release-test commands and
    documented gotcha `0z784` in standalone commit `5a7aa0436`.
- Validation:
  - Shell syntax and packaging metadata pass.
  - Application (`74/74`), complete unit (`4964/4964`), focused unit-smoke, and
    integration-smoke (`40/40`) paths pass with the new hang diagnostics.
- Next steps:
  1. Commit and push the release-diagnostic and context updates to both writable
     remotes after the `.289` rerun establishes hosted-runner behavior.
  2. Cut the explicitly authorized subsequent stable release through the
     guarded helper and verify all artifacts plus the immutable main image.
  3. Deploy only the final follow-up release, retain rollback, and verify
     service, version, connectivity, health, and fresh logs.

## Update 2026-07-24 17:37:08Z

- Current task: complete. The local repository and both writable remotes now
  contain only the `main` branch.
- Last activity:
  - Audited all non-main tips against the defect-specific implementations and
    consolidated regression coverage already on `main`; nothing needed merging.
  - Removed `13` GitHub topic branches, `11` internal topic branches, `16`
    local branches, and every obsolete linked or prunable worktree.
  - Confirmed the one dirty legacy donation worktree was an older, reformatted
    copy of the donation feature already merged and tested on `main` before
    purging it.
- Validation:
  - Direct `ls-remote` checks show only `refs/heads/main` on both writable
    remotes; the local head list and worktree list each contain only `main`.
  - GitHub reports zero open pull requests.
- Next steps:
  1. Keep new work on short-lived branches and delete them when merged.
  2. Upgrade React Router after a compatible patched upstream release.
  3. Do not create another tag or release without explicit authorization.

## Update 2026-07-24 17:31:30Z

- Current task: complete. GitHub reports zero open issues and zero open pull
  requests for the fork repository.
- Last activity:
  - Pushed all PR completions, issue fixes, tests, changelog, and dependency
    remediation to both configured remotes.
  - Posted root-cause and validation evidence on issue `#277`, then closed it
    as completed. PRs `#278`--`#282` are recorded as merged.
  - Investigated the remaining Dependabot record: React Router's RSC/server-
    action advisory does not affect the client-only APIs used here. Patched core
    `8.3.0` requires React `19.2.7` and Node `22.22`, and matching Router DOM is
    not published, so a compatible upstream release remains the only blocker.
- Validation:
  - Complete .NET passed (`74` application, `4964` unit, `284` integration).
  - Complete Web passed (`900` with `4` skipped), production build passed,
    ESLint has zero errors, and repository lint passed.
  - GitHub inventory returned empty open-issue and open-PR lists.
- Next steps:
  1. Upgrade the React Router stack after a compatible patched upstream release.
  2. Let the already-running `.288` omnibus package job finish; Chocolatey is
     still blocked by its previously documented external publishing failure.
  3. Do not create another tag or release without explicit authorization.

## Update 2026-07-24 17:27:37Z

- Current task: the open issue and pull-request backlog is resolved locally;
  final push, issue comment/closure, and zero-open-item verification remain.
- Last activity:
  - Reviewed issue `#277` and PRs `#278`--`#282`; all five PRs are merged with
    their incomplete dependency and disaster-mode fixes completed on `main`.
  - Corrected guided configuration YAML aliases/paths and the Setup Health
    reader's stale Soulseek connection, integration, and API-key field shapes.
  - Kept TypeScript on compatible `6.0.3` after a clean install proved `7.0.2`
    incompatible with the current lint parser. Updated Less and Vite remain.
  - Removed the patched `brace-expansion` audit graph. React Router `7.18.1`
    retains one RSC/server-action advisory with no clean published upgrade;
    the client-only app does not use the affected mode.
- Validation:
  - Full .NET passed (`74` application, `4964` unit, `284` integration).
  - Full Web passed (`900` with `4` skipped), production build passed, ESLint
    has zero errors, repository lint passed, and release `.288` archives passed
    independent checksum, payload, Web-marker, and embedded-version checks.
- Next steps:
  1. Push the final source and documentation commits to both configured remotes.
  2. Comment on and close issue `#277`, then confirm zero open issues or PRs.
  3. Upgrade React Router when a patched upstream release becomes available.
  4. Do not create another tag or release without explicit authorization.

## Update 2026-07-24 16:23:00Z

- Current task: multiple download destinations are implemented end to end and
  locally validated; stable release publication is authorized and pending.
- Last activity:
  - Made the configured destination marked `default` authoritative for
    destination-less, wishlist, and automatic downloads while retaining
    explicit API/UI precedence and configured-root validation.
  - Added a persistent **Download to** selector to Search Results and Browse,
    including ordinary transfers and bridged scene/Pod result actions.
  - Added exact README, getting-started, advanced-feature, and example-config
    instructions for writable paths, container mounts, one default, restart,
    UI selection, and automatic routing.
  - Headless startup found a singleton mesh adapter consuming scoped Pod
    messaging; it now opens an operation scope. The Browser fixture now seeds
    the indexed transfer-changes contract used by the current UI.
- Validation:
  - Focused backend passed `63/63`; complete Web passed `898` with `4` skipped;
    the first complete .NET run passed `5316/5316`; Release build completed with
    zero warnings/errors; ESLint has zero errors; repository format lint passes.
  - Authenticated Chromium started a real Release-mode node, followed Downloads
    to Browse, loaded the configured default, persisted a manual selection, and
    observed that selection on the enqueue request.
- Next steps:
  1. Finish the repeated complete .NET run.
  2. Commit and push the entire repository worktree.
  3. Run the guarded local release gate, create `.288`, and verify hosted CI,
     release assets, and container publication. Do not deploy unless requested.

## Update 2026-07-20 17:53:05Z

- Current task: stable release `2026072016-slskdn.287` is published, deployed,
  and live-validated; two additional adversarial-status defects are fixed on
  `main` only.
- Last activity:
  - Corrected a shutdown race by transferring exclusive ownership of active
    download cancellation sources before cancellation and disposal, then
    published `.287` after `.286` exposed the race in its hosted gate.
  - Verified all release archives and the multi-architecture main image, then
    deployed the immutable image digest with the prior service definition and
    image retained for rollback.
  - Audited `43` authenticated route shapes and five external links with zero
    route or browser observations, visually reviewed every screenshot, passed
    ten focused persistent-pane interactions, and completed a two-minute
    authenticated realtime hold without HTTP, console, page, request, or socket
    failures.
  - The repeated audit found that the disabled adversarial screen
    unconditionally probed optional endpoints and that its controller requested
    an unregistered concrete selector type. The UI now gates those probes and
    the controller resolves the registered selector interface.
- Validation:
  - `.287` remains healthy after more than 20 minutes with zero systemd or
    container restarts, zero OOM events, and no error/fatal, traversal, ban,
    unhandled-task, or upload-storm log entries. Routine samples were about
    446--513 MiB under the 4 GiB limit. One 735 MiB/3.2-core sample coincided
    with a ten-item auto-retry/search batch and fell to 513 MiB/0.46 core on the
    next sample without a restart or health change.
  - Post-release source fixes pass repository lint, complete Web (`894` passed,
    `4` skipped), application (`74/74`), unit (`4954/4954`), and integration
    (`284/284`) suites.
- Next steps:
  1. Include the adversarial optional-status fixes in a future explicitly
     authorized release; `.287` does not contain them.
  2. Retry Chocolatey only after its external push service recovers.
  3. Do not create another release or tag without explicit authorization.

## Update 2026-07-20 16:01:09Z

- Current task: post-deployment log and headless-browser validation is complete; five silently blank persistent-tab screens are corrected on `main` only.
- Last activity:
  - Audited `43` authenticated route shapes, `230` unique resolved links, `2,924` visible controls, and `1,330` link occurrences with screenshots and interaction checks.
  - Passed all seven live core/auth browser tests and a two-minute realtime hold with two open sockets and no console, page, request, HTTP, or socket failures.
  - Found that Semantic UI ignores `render` callbacks when `renderActiveOnly={false}`; replaced the affected panes with `pane` shorthand in Chat, Rooms, System Files, adversarial settings, and VPN gateway settings.
- Validation:
  - The deployed `.285` service remains healthy with zero restarts/OOM events and no error, fatal, traversal, ban, unhandled-task, or upload-storm entries. Active downloads continue successfully.
  - Focused persistent-tab coverage passed (`17/17`), followed by the complete Web suite (`892` passed, `4` skipped), full .NET (`5311/5311`: `74` application, `4953` unit, `284` integration), zero-error ESLint, the production Web build, and repository lint.
- Next steps:
  1. Include the persistent-tab correction in a future explicitly authorized release; the deployed `.285` bundle still contains the blank-pane defect.
  2. Continue normal operational monitoring; duplicate wishlist enqueue and bounded alternative-search warnings currently reflect controlled work, not a server fault.
  3. Do not create another release or tag without explicit authorization.

## Update 2026-07-20 15:35:00Z

- Current task: stable release `2026072013-slskdn.285` is deployed and validated on the live validation host.
- Last activity:
  - Pulled the published main image and verified its registry digest before changing the service.
  - Saved the complete prior `.283` service definition for rollback, retained its local image, and replaced it with the readable version-plus-digest reference for `.285`.
  - The one outstanding transfer-history index migration backed up every application database and completed successfully in about 1.3 seconds before normal startup.
- Validation:
  - Application CLI version and image version both report `2026072013-slskdn.285`; the running image is pinned to `sha256:c0f3dd38b8e92a2e2a3034711b0036ee4b36b6a3c04ce9c7abd500623a1bedc1`.
  - Systemd and Docker are active/healthy with zero restarts; Web and `/health` return HTTP 200 and `Healthy`.
  - VPN forwarding is ready, Soulseek connected and logged in, and DHT reached `Ready`.
  - Three stability samples plus a follow-up held memory between about 346 and 401 MiB under the 4 GiB cap. Post-readiness logs contained zero warnings, errors, fatal events, OOM indicators, unhandled-task failures, or repeated upload-failure/cooldown churn.
- Next steps:
  1. Exercise the tester-reported wishlist-download and ignore-folder workflows against `.285` under normal traffic.
  2. Continue normal log monitoring; the prior `.283` unit and image remain available for rollback.
  3. Do not create another release or tag without explicit authorization.

## Update 2026-07-20 15:13:30Z

- Current task: stable release `2026072013-slskdn.285` publication and verification are complete; no deployment was requested or performed.
- Last activity:
  - Committed and pushed the complete source baseline, refreshed the deterministic release-council counts, and created `.285` through the guarded release helper from `854f4ac7b`.
  - Passed the complete local and hosted release gates. All six platform archives and ancillary assets passed published SHA-256, required-payload, VPN-helper, bundled-Web-marker, and embedded-version verification.
  - Fast-forwarded the workflow-generated stable package metadata commit and verified the released main image independently from GHCR and Docker Hub.
- Release status:
  - GitHub release, AUR source/binary, COPR, PPA, Homebrew, Nix, announcements, amd64/arm64 main Docker, and amd64 omnibus Docker all passed.
  - Main image digest: `sha256:c0f3dd38b8e92a2e2a3034711b0036ee4b36b6a3c04ce9c7abd500623a1bedc1`; omnibus digest: `sha256:2266404ba8a43ca89d6ca2ddfb4fcd7add7885b7344698efcf4b01de7b4b9cb7`.
- External package status:
  - Chocolatey package creation succeeded, but `push.chocolatey.org` returned HTTP 504 on all five bounded attempts. This is the same external-service outage seen on prior releases; no repository defect was found.
- Next steps:
  1. Retry Chocolatey through the existing manual workflow only after the external service recovers.
  2. Deploy `.285` to a validation host only if explicitly requested.
  3. Do not create another release or tag without explicit authorization.

## Update 2026-07-20 13:23:50Z

- Current task: tester-reported search-ignore, self-ban, migration-loop, and upload-storm defects are fixed locally; no release or deployment was requested.
- Last activity:
  - Added visible Search Detail guidance explaining that folder ignores belong to one wishlist item and live below each folder only for wishlist-linked searches.
  - Restricted traversal detection to exact decoded `..` path components and removed query strings from request-path security checks, eliminating false violations from valid Soulseek usernames containing adjacent dots.
  - Made transfer-index migrations converge instead of alternately recreating and dropping the legacy direction-only index on successive starts.
  - Classified expected wrapped upload disconnects, removed duplicate error-stack logging, and added a 30-second peer retry cooldown without downgrading local file-access failures.
  - Added an owned cleanup timer that evicts expired cooldown entries with key-and-expiry matching, bounding retained peer state without racing newer failures.
- Validation:
  - Full .NET passed (`5311/5311`: `74` application, `4953` unit, `284` integration).
  - Full Web passed (`889` passed, `4` skipped), together with repository lint and `git diff --check`.
- Next steps:
  1. Publish the committed fixes when requested.
  2. Include them in a release and live validation deployment only when explicitly authorized.
  3. Do not create a release or tag without explicit authorization.

## Update 2026-07-17 23:34:00Z

- Current task: stable release `2026071723-slskdn.284` publication and verification are complete; no deployment was requested or performed.
- Last activity:
  - Refreshed the deterministic release-council backlog counts, committed and pushed the baseline, and created `.284` through the guarded release helper.
  - Passed the complete local and hosted release gates. All six platform archives and ancillary assets passed published SHA-256 checks, required-payload checks, the bundled Web marker, and embedded version verification.
  - Published the amd64/arm64 main GHCR image at digest `sha256:91b4694900c90ccb14a0ba89e5278f88cab58f7661a3cd707714dccbdfa1010e` and amd64 omnibus image at digest `sha256:cc0974d38d10dc1149ade1ab681612176195b462b840ea309b1064ba54a458a9`; AUR, COPR, PPA, Homebrew, Nix, and announcements passed.
- External package status:
  - Chocolatey package creation succeeded, but `push.chocolatey.org` returned HTTP 504 on all five bounded attempts. This is the same external-service failure already tracked for `.283`; no repository defect was found.
- Next steps:
  1. Retry Chocolatey through the existing manual workflow only after the external service recovers.
  2. Deploy `.284` to the live validation host only if explicitly requested.
  3. Do not create another release or tag without explicit authorization.

## Update 2026-07-17 22:55:00Z

- Current task: post-release live monitoring and authenticated browser validation are complete; one MediaCore navigation defect is fixed on `main` only.
- Last activity:
  - Sampled the deployed `.283` container and HTTP health `20` times over `9.5` minutes. Every sample stayed healthy on the expected image with zero restarts or OOM events; the window contained `320` informational events and no warning, error, or fatal logs.
  - Re-audited `43` authenticated route shapes, `252` unique resolved links, `2,900` visible controls, and `1,333` link occurrences with screenshots. The only deployed accessibility finding remains the two Wishlist buttons already corrected on `main`; all five external links resolve successfully when the Ko-fi bot-resistant endpoint is checked with a browser user agent.
  - Passed seven live core/auth browser tests and a two-minute SignalR hold with two open sockets and no browser/network/WebSocket observations.
  - Fixed MediaCore workflow anchors that incorrectly resolved from `/system/mediacore` to the document base. Focused MediaCore tests (`9/9`), Web build, complete .NET (`5303/5303`), and repository lint pass.
- Operational watch items:
  - The media pool is `89%` used with about `31 TB` free; this is not current application pressure but should remain monitored.
  - Public DHT discovery is ready, while no compatible mesh-overlay peer is currently connected. Periodic Kademlia store warnings reflect that empty overlay routing table; no application failure is established.
- Next steps:
  1. Include the Wishlist accessibility, AngleSharp security floor, and MediaCore anchor fixes in the next explicitly authorized release.
  2. Retry Chocolatey through the existing manual workflow only after the external service recovers.
  3. Do not create another release or tag without explicit authorization.

## Update 2026-07-17 22:17:00Z

- Current task: stable release `2026071721-slskdn.283` publication, deployment, validation, and recoverable package-channel remediation are complete.
- Last activity:
  - Fixed loaded-suite allocation gates, release timeout masking, and timed stream cleanup before publishing and verifying `.283`.
  - Deployed the immutable `.283` GHCR image with rollback preserved. The service remains healthy with zero restarts/OOM events and no severe or warning log entries while searches and downloads run normally.
  - Audited `43` authenticated routes and all discovered internal links with zero browser/network observations; the live core-page Playwright suite passed `4/4`.
  - Corrected two unnamed Wishlist view-mode buttons, horizontal System-tab audit geometry, COPR retry behavior, and unattended COPR authentication selection on `main` without creating another tag.
  - Pinned transitive AngleSharp to patched version `1.5.0`; focused Solid coverage, full .NET (`5303/5303`), lint, and the NuGet vulnerability scan pass.
- Release status:
  - The complete tag workflow passed, including build, platform archives, GitHub release, AUR, PPA, Nix, Homebrew, main and omnibus Docker, and announcement jobs. Artifact verification passed for every archive, required payload, checksum, footer marker, and embedded version.
  - COPR API-token recovery build `10739201` succeeded for Fedora 43 and Rawhide. Chocolatey package creation passed but its external push service returned 504 on all five release and recovery attempts.
- Next steps:
  1. Retry Chocolatey through the existing manual workflow only after the external service recovers.
  2. Include the Wishlist accessibility and AngleSharp security fixes in the next explicitly authorized release.
  3. Do not create another release or tag without explicit authorization.

## Update 2026-07-17 18:20:49Z

- Current task: finite performance-improvement goal complete; stable release `2026071717-slskdn.279` is published and running on the live validation host.
- Last activity:
  - Verified release artifacts/checksums and deployed immutable GHCR digest `sha256:526888828663239c2ccbfa63a75766ea06b64700db45c8432bea0e70c7f28458` with the prior unit/image retained for rollback.
  - Confirmed application/image version alignment, active service, healthy container and HTTP endpoint, VPN forwarding, Soulseek readiness, and 15 stable monitoring samples with zero restarts or severe log indicators.
- Release status:
  - Core build, platform archives, GitHub release, AUR, PPA, Nix, Homebrew, Docker, and announcement jobs passed.
  - COPR and Chocolatey external publishing failed independently of the verified release and deployment.
- Next steps:
  1. Exercise the newly deployed mesh, Pod, shadow-index, and gateway paths during normal validation.
  2. Track external COPR/Chocolatey channel remediation separately if those packages are required.
  3. Do not open another optimization or release slice unless explicitly requested.

## Update 2026-07-17 17:44:00Z

- Current task: correct the clean-checkout release gate, publish the next stable release, deploy it to the live validation host, and monitor the replacement.
- Last activity:
  - Release `2026071717-slskdn.278` passed locally but failed on GitHub because the active backlog gate reused ignored local report data and scanned non-repository paths.
  - Restricted the scan to Git-tracked repository roots, forced report regeneration on every gate run, updated deterministic counts, and documented gotcha `0z760` (`eb16d5a50`).
- Next steps:
  1. Validate the correction in the current checkout and a clean worktree, then commit and push it.
  2. Create stable release `2026071717-slskdn.279` through the mandatory helper and verify its artifacts/image.
  3. Replace the prior live validation build, verify service health, and monitor without creating another release.

## Update 2026-07-17 17:35:00Z

- Current task: publish the complete worktree, create one stable release, deploy it to the live validation host, and monitor the replacement.
- Last activity:
  - Completed distributed mesh DHT lookup/identity interoperability, service-router registration, shadow-index distributed routing hints, private-gateway identity and DNS binding, and durable Pod-send semantics.
  - Committed the final Base64 performance slice as `12a7c2656` and documented mesh gotchas `0z755`–`0z759` separately as `8ffeffadf`.
- Validation:
  - Complete backend validation passed (`5282/5282`: `69` application, `4933` unit, `280` integration), plus repository lint.
  - All substantive remediation checks passed; release sync remains pending because local `main` must incorporate three remote commits before publication.
- Next steps:
  1. Commit the remaining complete worktree and merge the three remote main commits without dropping either side.
  2. Run the full release gate, push main, and create stable release `2026071717-slskdn.278` if still available.
  3. Verify published artifacts, replace the prior live validation build, and monitor health without creating another release.

## Update 2026-07-17 17:22:00Z

- Current task: finite performance and efficiency improvement goal complete locally; allocation-bounded UTF-8 Base64 conversion is the final slice.
- Last activity:
  - Replaced encode/decode byte-array intermediates with bounded stack storage for common values and cleared pooled storage for oversized values.
  - Across 100,000 calls, encode allocation falls from 15,200,040 to 9,600,040 bytes (36.8%) while remaining at 7 ms; decode allocation falls from 12,800,608 to 7,200,608 bytes (43.8%) while remaining at 6 ms.
- Validation:
  - Passed focused (`4/4`), broader Common (`631/631`), and backend validation (`5282/5282`: `69` application, `4933` unit, `280` integration), plus repository lint.
  - Framework-compatible output, whitespace, invalid UTF-8 replacement, malformed Base64/null exceptions, empty/Unicode/malformed-surrogate/long-input behavior, remediation through the expected divergent-branch release-sync stop, and scoped diff checks passed. Extended gotcha `0z754` (`c3e87fa3e`) and committed its Taste Recommendation bound correction separately (`4e8932069`); concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the Base64 optimization, regression coverage, and completion docs.
  2. Close the finite performance-improvement goal; do not open another optimization slice.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 17:06:55Z

- Current task: performance and efficiency improvements in progress; allocation-bounded shared security hashing complete locally.
- Last activity:
  - Replaced disposable SHA, stack-input arrays, first-digest arrays, and boolean-verification result arrays with static SHA-256 over combined stack/cleared-pool storage and fixed destination spans.
  - Across 100,000 calls, public salted-hash allocation falls from 29,601,072 to 5,600,848 bytes (81.1%) and elapsed time falls from 58 to 30 ms (48.3%); double-hash allocation falls from 40,800,416 to 5,600,192 bytes (86.3%) and elapsed time falls from 87 to 60 ms (31.0%). Boolean verification removes its remaining 5,600,632 allocated bytes down to 64 while remaining effectively flat at 46–47 ms.
- Validation:
  - Passed complete SecurityUtils (`56/56`), broader Common (`627/627`), and backend validation (`5278/5278`: `69` application, `4929` unit, `280` integration), plus repository lint.
  - Exact salted/double hash, constant-time/mismatched-length/empty/oversized behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Documented gotcha `0z754` (`8ee44f3a3`) and committed its Taste Recommendation test fix separately (`ed1db48b5`); concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the shared security-hash optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 16:50:07Z

- Current task: performance and efficiency improvements in progress; allocation-bounded Tor isolation credentials complete locally.
- Last activity:
  - Replaced password concatenation, disposable SHA, input/digest arrays, full dashed hex strings, replacement, substring, lowercase, and username concatenation intermediates with bounded stack/cleared-pool encoding, fixed-span hashing, and exact lowercase output formatting.
  - Across 100,000 calls, username allocation falls from 84,001,056 to 6,400,608 bytes (92.4%) and elapsed time falls from 106 to 43 ms (59.4%); password allocation falls from 86,400,488 to 5,600,040 bytes (93.5%) and elapsed time falls from 106 to 42 ms (60.4%).
- Validation:
  - Passed complete Tor transport (`27/27`), broader Mesh transport (`263/263`), and backend validation (`5274/5274`: `69` application, `4925` unit, `280` integration), plus repository lint.
  - Exact hash/prefix/suffix/case/empty/Unicode/long-input behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Network and circuit selection are unchanged; concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the Tor credential optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 16:38:09Z

- Current task: performance and efficiency improvements in progress; allocation-bounded shared SHA string hashing complete locally.
- Last activity:
  - Replaced disposable SHA algorithms, UTF-8/digest arrays, dashed hex strings, and replacement strings with bounded stack/cleared-pool encoding, static span hashing, and direct uppercase hexadecimal output.
  - Across 100,000 calls, SHA-1 allocation falls from 52,800,488 to 10,400,040 bytes (80.3%) and elapsed time falls from 86 to 42 ms (51.2%); SHA-256 allocation falls from 68,001,056 to 15,200,608 bytes (77.6%) and elapsed time falls from 108 to 49 ms (54.6%).
- Validation:
  - Passed complete `Compute` (`11/11`), broader Common (`623/623`), and backend validation (`5271/5271`: `69` application, `4922` unit, `280` integration), plus repository lint.
  - Exact vector/UTF-8/case/empty/Unicode/malformed-surrogate/long-input behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. One unrelated Taste Recommendation allocation test passed exact and complete-unit reruns. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the shared-hash optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 16:25:52Z

- Current task: performance and efficiency improvements in progress; allocation-bounded legacy bridge room/scene mapping complete locally.
- Last activity:
  - Replaced duplicate lowercase strings, replacement/interpolation intermediates, keyword arrays/LINQ, complete split arrays, and segment substrings with bounded span/pool normalization, direct keyword/separator scans, and exact final-string construction.
  - Across 100,000 calls, forward allocation falls from 36,000,608 to 7,200,608 bytes (80.0%) and elapsed time falls from 11 to 8 ms (27.3%); reverse allocation falls from 20,800,608 to 4,800,040 bytes (76.9%) and elapsed time falls from 9 to 5 ms (44.4%).
- Validation:
  - Passed focused bridge helpers (`14/14`), Virtual Soulfind (`434/434`), and backend validation (`5267/5267`: `69` application, `4918` unit, `280` integration), plus repository lint.
  - Exact keyword/case/space/hyphen/empty/malformed/extra-segment/Unicode/long-input behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. One unrelated Taste Recommendation allocation test passed exact and complete-unit reruns. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the bridge room/scene mapper optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 16:04:06Z

- Current task: performance and efficiency improvements in progress; allocation-bounded legacy bridge filename generation complete locally.
- Last activity:
  - Replaced interpolation and lowercase-extension intermediates with exact bounded stack/pool character formatting, a cached platform invalid-character set, a no-sanitize fast path, and a disabled-debug logging guard.
  - Across 100,000 common filenames, allocation falls from 29,600,040 to 16,800,040 bytes (43.2%) and elapsed time falls from 17 to 14 ms (17.6%).
- Validation:
  - Passed focused bridge helpers (`9/9`), Virtual Soulfind (`429/429`), and backend validation (`5262/5262`: `69` application, `4913` unit, `280` integration), plus repository lint.
  - Exact format/case/current-culture bitrate/Unicode/long-input/invalid-character behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Extended gotcha `0z712` in standalone commit `feeab21f7`; concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the bridge filename optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 15:52:34Z

- Current task: performance and efficiency improvements in progress; allocation-bounded legacy bridge peer anonymization complete locally.
- Last activity:
  - Replaced disposable SHA, input/digest arrays, full uppercase hex, substring, lowercase copy, short-hash string, and interpolation with bounded stack/pool encoding, a fixed digest span, and exact final character-span formatting.
  - Across 10,000 uncached peer IDs, allocation falls from 10,685,688 to 5,429,224 bytes (49.2%) and elapsed time falls from 13 to 8 ms (38.5%).
- Validation:
  - Passed focused bridge helpers (`4/4`), Virtual Soulfind (`424/424`), and backend validation (`5257/5257`: `69` application, `4908` unit, `280` integration), plus repository lint.
  - Exact hash/case/cache/reverse/unknown/Unicode/format behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the bridge anonymizer optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 15:42:40Z

- Current task: performance and efficiency improvements in progress; allocation-free typical MusicBrainz UUID-v5 mapping complete locally.
- Last activity:
  - Replaced namespace/name/combined/digest/UUID arrays, disposable SHA, and byte-order reversal passes with network-order Guid spans, bounded stack/pool UTF-8 input, fixed SHA-1/UUID spans, and the big-endian Guid constructor.
  - Across 100,000 typical release mappings, allocation falls from 45,600,264 to 40 bytes and elapsed time falls from 80 to 45 ms (43.8%).
- Validation:
  - Passed complete mapping (`15/15`), Virtual Soulfind (`420/420`), and backend validation (`5253/5253`: `69` application, `4904` unit, `280` integration), plus repository lint.
  - Exact vectors/case/RFC bits/text forms/whitespace/validation/namespaces, remediation through the expected divergent-branch release-sync stop, and diff checks passed. The known mesh-stream timeout (`0z557`) passed exact and complete-unit reruns. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the UUID-v5 mapping optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 15:18:40Z

- Current task: performance and efficiency improvements in progress; allocation-bounded Virtual Soulfind username pseudonymization complete locally.
- Last activity:
  - Replaced username/salted/digest/prefix arrays, disposable SHA, uppercase/lowercase hex copies, and interpolation with bounded stack/pool encoding, a fixed digest span, and exact final character-span formatting.
  - Across 10,000 uncached usernames, allocation falls from 12,123,064 to 5,882,840 bytes (51.5%) and elapsed time falls from 14 to 10 ms (28.6%).
- Validation:
  - Passed focused pseudonymizer (`5/5`), Virtual Soulfind (`416/416`), and backend validation (`5249/5249`: `69` application, `4900` unit, `280` integration), plus repository lint.
  - Exact salt/hash/case/cache/reverse/validation/Unicode/format behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Documented gotcha `0z753` in standalone commit `8ec1ec58f`. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the pseudonymization optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 15:08:25Z

- Current task: performance and efficiency improvements in progress; allocation-bounded Virtual Soulfind DHT key derivation complete locally.
- Last activity:
  - Replaced interpolated namespace/ID strings and UTF-8 arrays with a shared two-part SHA-1 helper over bounded stack or cleared pooled storage; lower-hex output now formats directly.
  - Across 100,000 recording-key derivations, allocation falls from 29,600,040 to 4,800,040 bytes (83.8%) while elapsed time remains 34 ms.
- Validation:
  - Passed focused DHT derivation (`8/8`), Virtual Soulfind (`411/411`), and backend validation (`5244/5244`: `69` application, `4895` unit, `280` integration), plus repository lint.
  - Exact namespace/SHA-1/case/Unicode/hex behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and other Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the DHT key-derivation optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 14:36:03Z

- Current task: performance and efficiency improvements in progress; allocation-bounded bridge identity sanitization complete locally.
- Last activity:
  - Replaced bridge-ID input/digest arrays, full uppercase hex, substring, lowercase copy, and interpolation with bounded stack/pool storage plus exact final character-span formatting.
  - Across 100,000 repeated bridge identities, allocation falls from 42,400,328 to 6,400,240 bytes (84.9%).
- Validation:
  - Passed complete identity enforcer (`32/32`), Common Security (`376/376`), and backend validation (`5236/5236`: `69` application, `4887` unit, `280` integration), plus repository lint.
  - Exact SHA/input-case/format/passthrough/Unicode behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the bridge identity optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 14:27:46Z

- Current task: performance and efficiency improvements in progress; pooled probabilistic file spot-check hashing complete locally.
- Last activity:
  - Replaced per-selected-chunk file, digest, and uppercase/lowercase hexadecimal buffers with one lazily rented, reused, cleared chunk buffer plus a synchronous fixed-span hash helper.
  - A maximum 50-chunk sample at 4 KiB falls from 276,144 to 65,056 allocated bytes (76.4%) while remaining at 9 ms.
- Validation:
  - Passed focused probabilistic verification (`1/1`), Common Security (`374/374`), and backend validation (`5234/5234`: `69` application, `4885` unit, `280` integration), plus repository lint.
  - Exact sample/offset/hash/result/cancellation/network behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the probabilistic spot-check optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 14:18:54Z

- Current task: performance and efficiency improvements in progress; allocation-bounded cryptographic commitment revealed/content comparisons complete locally.
- Last activity:
  - Reused one normalized revealed hash and replaced per-call UTF-8 comparison arrays with a constant-time bounded span/pool helper.
  - Successful one-time verification allocation falls from 3,680,000 to 1,920,000 bytes per 10,000 calls (47.8%); uppercase verified-content allocation falls from 32,800,000 to 15,200,000 bytes per 100,000 calls (53.7%).
- Validation:
  - Passed complete commitment (`6/6`), Common Security (`373/373`), and backend validation (`5233/5233`: `69` application, `4884` unit, `280` integration), plus repository lint.
  - Exact normalization/fixed-time/length/Unicode/state behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the commitment comparison optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 14:10:43Z

- Current task: performance and efficiency improvements in progress; pooled proof-of-storage response generation complete locally.
- Last activity:
  - Replaced separate nonce, file-chunk, concatenation, digest, and uppercase/lowercase hexadecimal buffers with one cleared pooled input plus a synchronous fixed-span hash helper.
  - Across 1,000 4 KiB responses, allocation falls from 9,795,368 to 1,258,336 bytes (87.2%) and median elapsed ticks fall from 12,738,111 to 10,635,940 (16.5%).
- Validation:
  - Passed complete proof-of-storage (`7/7`), Common Security (`372/372`), and backend validation (`5232/5232`: `69` application, `4883` unit, `280` integration), plus repository lint.
  - Exact offset/chunk/Unicode/hash/output/bounds/cancellation behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Extended C# 12 async-span gotcha `0z720` in standalone commit `d4649d8b9`. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the proof-of-storage response optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 13:57:30Z

- Current task: performance and efficiency improvements in progress; allocation-bounded proof-of-storage challenge creation and verification complete locally.
- Last activity:
  - Replaced nonce uppercase/lowercase conversion, full GUID string formatting, and two verification byte arrays with fixed spans plus cleared pooled storage for large values.
  - Across 1,000 challenges, creation allocation falls from 799,832 to 578,656 bytes (27.7%) and successful verification allocation falls from 360,040 to 184,000 bytes (48.9%).
- Validation:
  - Passed focused proof-of-storage (`6/6`), Common Security (`371/371`), and backend validation (`5231/5231`: `69` application, `4882` unit, `280` integration), plus repository lint.
  - Exact ID/nonce/bounds/case/constant-time/Unicode/state behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the proof-of-storage optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 13:44:10Z

- Current task: performance and efficiency improvements in progress; allocation-bounded cryptographic commitment verification complete locally.
- Last activity:
  - Replaced the two per-attempt UTF-8 digest arrays with fixed spans feeding the existing constant-time comparison.
  - Across 10,000 successful verifications, allocation falls from 5,440,040 to 3,680,040 bytes (32.4%) and elapsed time from 14 to 13 ms (7.1%).
- Validation:
  - Passed complete commitment (`5/5`), Common Security (`365/365`), and backend validation (`5225/5225`: `69` application, `4876` unit, `280` integration), plus repository lint.
  - Exact fixed-time success/failure/state behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the commitment verification optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 13:34:50Z

- Current task: performance and efficiency improvements in progress; allocation-bounded cryptographic commitment creation complete locally.
- Last activity:
  - Reused one normalized file hash, replaced nonce/hash binary and uppercase/lowercase copies with fixed spans, and encoded the hash/nonce pair through bounded stack or cleared pooled storage without concatenation.
  - Across 10,000 retained commitments, allocation falls from 19,563,808 to 9,545,760 bytes (51.2%) and median elapsed time from 148 to 139 ms (6.1%).
- Validation:
  - Passed focused commitment (`4/4`), Common Security (`363/363`), and backend validation (`5223/5223`: `69` application, `4874` unit, `280` integration), plus repository lint.
  - Exact digest/normalization/verification/Unicode/format behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. The known mesh-stream timeout passed its exact and complete-unit reruns. Documented gotchas `0z751` (`38ef8c96c`) and `0z752` (`e959a3840`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the commitment optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 13:17:58Z

- Current task: performance and efficiency improvements in progress; allocation-bounded pod ID generation complete locally.
- Last activity:
  - Replaced two-peer array sorting, disposable SHA objects, and full hex/lowercase/substring pipelines with direct ordinal comparison, static/span hashing, and exact final-string filling.
  - Across 100,000 conversation IDs, allocation falls from 100,800,712 to 32,000,040 bytes (68.3%) and elapsed time from 105 to 46 ms (56.2%).
- Validation:
  - Passed complete pod ID factory (`12/12`) and backend validation (`5219/5219`: `69` application, `4870` unit, `280` integration), plus repository lint.
  - Exact SHA vectors, timestamp/order/format/error behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the pod ID optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 13:08:41Z

- Current task: performance and efficiency improvements in progress; allocation-bounded canary watermark expansion complete locally.
- Last activity:
  - Replaced initial/per-block digest, counter, and concatenation arrays with fixed spans and one reusable HMAC while preserving platform-endian counter bytes.
  - Across 1,000 4 KiB watermarks, allocation falls from 38,504,264 to 4,600,264 bytes (88.1%) and elapsed time from 65 to 49 ms (24.6%).
- Validation:
  - Passed complete canary (`24/24`) and backend validation (`5216/5216`: `69` application, `4867` unit, `280` integration), plus repository lint.
  - Exact length/uniqueness/endian/partial/negative behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Documented gotcha `0z750` (`fc9c38ad8`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the watermark expansion optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 12:56:07Z

- Current task: performance and efficiency improvements in progress; allocation-bounded canary registration complete locally.
- Last activity:
  - Replaced disposable HMAC construction and uppercase-then-lowercase hex formatting with static HMAC-SHA256 and direct lowercase span formatting.
  - Across 100,000 repeated registrations, allocation falls from 116,800,712 to 61,600,040 bytes (47.3%) and median elapsed time from 209 to 173 ms (17.2%).
- Validation:
  - Passed complete canary (`15/15`) and backend validation (`5207/5207`: `69` application, `4858` unit, `280` integration), plus repository lint.
  - Exact daily ID/hash/lookup/secret behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. The known mesh-stream timeout (`0z557`) passed its exact and complete-unit reruns. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the canary registration optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 12:43:53Z

- Current task: performance and efficiency improvements in progress; allocation-bounded canary suffix encoding/decoding complete locally.
- Last activity:
  - Replaced per-nibble generation strings and growing builders with exact final-string filling; replaced decoding's filtered bit list and formatted nibbles with one direct scan.
  - Across 100,000 16-nibble operations, generation improves from 88,000,040 to 15,200,040 allocated bytes (82.7%) and 40 to 18 ms (55.0%); decoding improves from 81,600,040 to 16,000,040 bytes (80.4%) and 97 to 29 ms (70.1%).
- Validation:
  - Passed complete canary (`13/13`) and backend validation (`5205/5205`: `69` application, `4856` unit, `280` integration), plus repository lint.
  - Exact case/noise/invalid/incomplete/empty behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. The known mesh-stream timeout passed its exact and complete-unit reruns. Documented gotchas `0z746` (`ce908197c`), `0z747` (`5f8d36245`), and `0z748` (`2880cf71a`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the canary suffix optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 12:22:05Z

- Current task: performance and efficiency improvements in progress; allocation-bounded auto-replace filename filtering complete locally.
- Last activity:
  - Prepared expected filename tokens once per completed search and replaced candidate token sets/intersections with direct token-range scans and early overlap decisions.
  - Across 10,000 complete misses, allocation falls from 52,641,656 to 4,880,848 bytes (90.7%) and elapsed time from 102 to 37 ms (63.7%).
- Validation:
  - Passed complete auto-replace (`11/11`) and backend validation (`5193/5193`: `69` application, `4844` unit, `280` integration), plus repository lint.
  - Exact filename cleaning, ignored/case/distinct/short-name/threshold/Unicode behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. One unrelated streaming timeout passed its exact rerun and the complete unit rerun. Documented gotcha `0z745` (`768f87bf2`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the auto-replace filename matching optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 11:55:57Z

- Current task: performance and efficiency improvements in progress; allocation-free common-ASCII multi-source filename matching complete locally.
- Last activity:
  - Hoisted basename extraction out of the variant loop and replaced common ASCII `Intersect` sets with a two-word stack bitset while preserving the Unicode fallback.
  - Across 10,000 complete 50-variant misses, allocation falls from 438,080,048 to 1,920,040 bytes (99.6%) and elapsed time from 497 to 85 ms (82.9%).
- Validation:
  - Passed new multi-source variant matching (`7/7`) and backend validation (`5187/5187`: `69` application, `4838` unit, `280` integration), plus repository lint.
  - Exact case/distinct/Unicode/empty/denominator/basename/size/threshold behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed after the initialization fix. Documented gotcha `0z744` (`52a6b06f2`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the filename-variant matching optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 11:44:15Z

- Current task: performance and efficiency improvements in progress; allocation-bounded MediaCore swarm capability prediction complete locally.
- Last activity:
  - Reused one caller peer materialization, replaced compatible/grouping buffers with direct aggregation plus a compact compatibility bitmap, and cached the most recent exact ContentID compatibility result.
  - Across 100 predictions over 10,000 repeated-ID peers, allocation falls from 940,953,880 to 93,407,112 bytes (90.1%) and elapsed time from 346 to 149 ms (56.9%).
- Validation:
  - Passed new MediaCore swarm intelligence (`2/2`) and backend validation (`5180/5180`: `69` application, `4831` unit, `280` integration), plus repository lint.
  - Exact enumeration, compatibility, speed/distribution/counts, strategy, optimal peer count, recommendation behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the MediaCore capability analysis, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 11:29:29Z

- Current task: performance and efficiency improvements in progress; one-pass adaptive factor correlation complete locally.
- Last activity:
  - Replaced the completion snapshot, six factor/outcome lists, and repeated correlation passes with online moments and covariances for all three adaptive factors in one queue enumeration.
  - Across 10,000 full-window adaptations, allocation falls from 95,631,384 to 3,360,040 bytes (96.5%) and elapsed time from 305 to 46 ms (84.9%).
- Validation:
  - Passed complete adaptive scheduler (`16/16`) and backend validation (`5178/5178`: `69` application, `4829` unit, `280` integration), plus repository lint.
  - Exact sample threshold, factor scoring, zero-variance handling, smoothing, normalization, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the adaptive correlation optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 11:18:02Z

- Current task: performance and efficiency improvements in progress; one-pass swarm efficiency aggregation complete locally.
- Last activity:
  - Retained the point-in-time active-download value snapshot while replacing its copied/filtered lists and repeated download/peer/sample scans with direct accumulators.
  - Across 100 reads with 10,000 active downloads and 3,000 recent samples, allocation falls from 26,947,344 to 8,103,768 bytes (69.9%) and elapsed time from 797 to 400 ms (49.8%).
- Validation:
  - Passed complete swarm analytics (`19/19`) and backend validation (`5177/5177`: `69` application, `4828` unit, `280` integration), plus repository lint.
  - Exact eligibility, zero-worker fallback, averaging, utilization, positive-duration filtering, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Rejected a lower-allocation but slower direct concurrent-map scan per gotcha `0z741`. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the swarm efficiency aggregation, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 11:05:44Z

- Current task: performance and efficiency improvements in progress; one-pass adaptive recent-peer scoring complete locally.
- Last activity:
  - Replaced filtered completion/duration lists and repeated scans with one queue traversal that aggregates the selected peer's recent success and duration values.
  - Across 100,000 full 100-completion evaluations, allocation falls from 173,600,752 to 12,800,040 bytes (92.6%) and elapsed time from 586 to 174 ms (70.3%).
- Validation:
  - Passed complete adaptive scheduler (`15/15`) and backend validation (`5176/5176`: `69` application, `4827` unit, `280` integration), plus repository lint.
  - Exact peer/time filtering, success and duration weighting, all-failure and empty-history behavior, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the adaptive scoring optimization, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 10:55:02Z

- Current task: performance and efficiency improvements in progress; allocation-free peer-metrics standard-deviation calculation complete locally.
- Last activity:
  - Replaced per-sample LINQ projection/list materialization and two-pass population-standard-deviation calculation with one online scan of each concrete 30-sample queue.
  - Across 100,000 full-window calculations, allocation falls from 47,022,080 to 6,400,040 bytes (86.4%) and elapsed time from 156 to 46 ms (70.5%).
- Validation:
  - Passed complete peer metrics service (`6/6`) and backend validation (`5175/5175`: `69` application, `4826` unit, `280` integration), plus repository lint.
  - Exact population deviation, oldest-sample eviction, RTT/throughput handling, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Rejected an adjacent slower zero-copy hashing candidate and documented gotcha `0z743` (`f38f303e7`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the peer metrics calculation, regression coverage, and completion docs.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 10:39:00Z

- Current task: performance and efficiency improvements in progress; zero-copy ASCII search response deduplication complete locally.
- Last activity:
  - Replaced per-file ASCII lowercase/path/trim strings in `SearchResponseMerger` with exact comparison and hashing over the source filename; retained the legacy Unicode fallback.
  - A warmed 10,000-file merge falls from 4,513,824 to 1,473,824 allocated bytes (67.3%) and from 15 to 5 ms (66.7%).
- Validation:
  - Passed complete merger (`10/10`), Search (`75/75`), and backend validation (`5174/5174`: `69` application, `4825` unit, `280` integration), plus repository lint.
  - ASCII case/slash/trim equivalence, exact username and size identity, Unicode lowercase behavior and distinctions, cross-Unicode-to-ASCII keys, response contents, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the search response normalization optimization and regression coverage.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 10:24:30Z

- Current task: performance and efficiency improvements in progress; filename-bounded download enqueue history complete locally.
- Last activity:
  - Restricted download enqueue history reads to the requested filenames and indexed the matching records once for duplicate, inheritance, and supersession checks.
  - A cold-process 10,000-unrelated/one-matching fixture falls from 10,001 to one materialized transfer, from 105,121,288 to 3,226,088 allocated bytes (96.9%), and from 453 to 144 ms (68.2%).
- Validation:
  - Passed complete download service (`38/38`), broader Downloads (`39/39`), and backend validation (`5169/5169`: `69` application, `4820` unit, `280` integration), plus repository lint.
  - Exact filename matching, active duplicate rejection, newest request identity inheritance, matching-history supersession, unrelated-history isolation, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the filename-bounded download enqueue optimization and regression coverage.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 10:07:28Z

- Current task: performance and efficiency improvements in progress; one-pass upload scheduling complete locally.
- Last activity:
  - Replaced per-decision ready-upload grouping/list buffering and group/upload sorting with one scan retaining the best eligible upload.
  - A warmed 10,000-ready FIFO decision falls from 265,480 to 320 allocated bytes (99.9%); 20 decisions fall from 8 to 3 ms (62.5%).
- Validation:
  - Passed complete queue (`32/32`), upload subsystem (`50/50`), and backend validation (`5168/5168`: `69` application, `4819` unit, `280` integration), plus repository lint.
  - Global/group slot limits, priority/name order, FIFO/round-robin selection, exact ties, group pinning, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Documented gotcha `0z742` (`551f93910`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the upload scheduling optimization and regression coverage.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 09:54:17Z

- Current task: performance and efficiency improvements in progress; full-capacity security challenge/session eviction optimization complete locally.
- Last activity:
  - Replaced copied-value ordered eviction with direct oldest-item scans for the 1,000-entry storage challenge, consensus, and probabilistic-verification caches.
  - Overflow allocation falls by 92.4%, 94.6%, and 91.7%; 1,000-overflow elapsed time falls by 54.0%, 53.5%, and 40.6%, respectively.
- Validation:
  - Passed focused (`6/6`), Common Security (`336/336`), and backend validation (`5165/5165`: `69` application, `4816` unit, `280` integration), plus repository lint.
  - Capacity and oldest-entry semantics, remediation through the expected divergent-branch release-sync stop, and diff checks passed. The 10,000-entry commitment scan was reverted after a repeatable CPU regression and documented as gotcha `0z741` (`5632adb49`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the three proven security eviction paths and their regression coverage.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 09:36:51Z

- Current task: performance and efficiency improvements in progress; snapshot-free commitment and storage-challenge statistics complete locally.
- Last activity:
  - Replaced full concurrent-value snapshots plus four state-count passes with one direct state-map enumeration in both security collectors.
  - A full 10,000-commitment call falls from 160,144 to 104 allocated bytes (99.9%); a full 1,000-challenge call falls from 16,144 to 104 bytes (99.4%).
- Validation:
  - Passed collector (`5/5`), Common Security (`335/335`), and backend validation (`5164/5164`: `69` application, `4815` unit, `280` integration), plus repository lint.
  - Exact state totals, cancelled-item treatment, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Rejected a mesh-search heap after measuring a 20x CPU regression and documented gotcha `0z740` (`f5a106758`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the security collector statistics slice.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 09:16:44Z

- Current task: performance and efficiency improvements in progress; bounded in-memory intent selection and snapshot-free status counting complete locally.
- Last activity:
  - Replaced whole-map pending intent snapshot/sort with a stable priority queue capped at the requested batch and direct map enumeration for status counts.
  - A warmed 50-result batch over 10,000 pending tracks falls from 401,120 to 5,688 allocated bytes (98.6%); status counting falls from 80,240 to 136 bytes (99.8%).
- Validation:
  - Passed complete intent queue (`11/11`) and backend validation (`5162/5162`: `69` application, `4813` unit, `280` integration).
  - Exact pending/priority/creation/tie/identity/limit/count semantics, repository lint, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Documented gotcha `0z739` (`6ea759972`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the bounded in-memory intent queue slice.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 08:57:19Z

- Current task: performance and efficiency improvements in progress; bounded network guard ranking and snapshot-free statistics complete locally.
- Last activity:
  - Replaced eager top-connector DTO projection/full sorting with a stable priority queue capped at the requested limit and final-page-only DTO creation.
  - A warmed 50-result ranking over 10,000 tracked IPs falls from 641,032 to 8,608 allocated bytes (98.7%); statistics fall from 80,144 to 192 bytes (99.8%).
- Validation:
  - Passed complete network guard (`20/20`) and backend validation (`5159/5159`: `69` application, `4810` unit, `280` integration).
  - Exact active/total/tie/limit/pending/statistic semantics, repository lint, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the bounded network guard ranking/statistics slice.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 08:43:20Z

- Current task: performance and efficiency improvements in progress; remaining reverse-buffered security event pages complete locally.
- Last activity:
  - Added one concrete concurrent-queue reader that retains only the requested newest page and migrated honeypot, fingerprint-reconnaissance, and paranoid-mode event queries to it.
  - Warmed 50-result full-retention pages fall from 80,656/40,656/8,656 to 496 allocated bytes each (99.4%/98.8%/94.3%).
- Validation:
  - Passed focused recent-event (`4/4`), broader Common Security (`333/333`), and backend validation (`5156/5156`: `69` application, `4807` unit, `280` integration).
  - Exact empty/partial/newest/count/retention/concurrent-snapshot semantics, repository lint, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the page-bounded security recent-event family.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 08:29:57Z

- Current task: performance and efficiency improvements in progress; bounded peer-reputation rankings and snapshot-free statistics complete locally.
- Last activity:
  - Replaced complete suspicious/trusted profile sorts with stable worst-first priority queues capped at the requested limit and direct concurrent-map enumeration.
  - A warmed 50-result suspicious page over 10,000 matches falls from 240,880 to 2,640 allocated bytes (98.9%); 10,000-profile statistics fall from 80,144 to 128 bytes (99.8%).
- Validation:
  - Passed complete peer-reputation tests (`23/23`) and backend validation (`5152/5152`: `69` application, `4803` unit, `280` integration).
  - Exact thresholds/order/ties/limits/profile identity/statistic semantics, repository lint, remediation through the expected divergent-branch release-sync stop, and diff checks passed. A forced one-thread unit run was canceled after 53 minutes without a runner summary; the supported four-thread configuration passed all `4803` unit tests in 30 seconds. Documented gotchas `0z737` (`61acd61c4`) and `0z738` (`6c2666a36`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the bounded peer-reputation ranking/statistics slice.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 07:21:25Z

- Current task: performance and efficiency improvements in progress; page-bounded security-event queries complete locally.
- Last activity:
  - Replaced complete reverse buffers for severity/IP/user event queries with a lazy requested-page ring and in-place newest-first rotation.
  - A warmed 50-result query over 10,000 retained matches falls from 80,800 to 496 allocated bytes (99.4%).
- Validation:
  - Passed focused aggregator (`2/2`), broader common security (`329/329`), and backend validation (`5150/5150`: `69` application, `4801` unit, `280` integration).
  - Exact filters/order/count/empty/retention/concurrency semantics, repository lint, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the page-bounded security-event query slice.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 07:08:50Z

- Current task: performance and efficiency improvements in progress; allocation-bounded Library Bloom snapshots complete locally.
- Last activity:
  - Replaced per-item objects/formatted dedup keys, the final distinct copy, and namespace grouping with value-type items, direct release deduplication, and insertion-time counts.
  - A warmed 10,000-recording snapshot falls from 4,757,336 to 2,182,464 allocated bytes (54.1%).
- Validation:
  - Passed complete service (`11/11`), broader MusicBrainz integrations (`69/69`), and backend validation (`5148/5148`: `69` application, `4799` unit, `280` integration).
  - Exact identity/filter/order/membership/sizing/metadata/privacy/batching/cancellation semantics, repository lint, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Documented gotcha `0z736` (`14526b5a5`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the Library Bloom snapshot slice.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 06:57:49Z

- Current task: performance and efficiency improvements in progress; early-deduplicated Library Bloom candidates complete locally.
- Last activity:
  - Moved normalized recording deduplication ahead of candidate projection and replaced post-dedup LINQ ordering with an explicitly stable in-place sort.
  - A 10,000-track/100-recording fixture falls from 10,000 to 100 candidate objects (99.0%) and from 1,128,208 to 309,256 warmed allocated bytes (72.6%).
- Validation:
  - Passed complete service (`9/9`), broader MusicBrainz integrations (`67/67`), and backend validation (`5146/5146`: `69` application, `4797` unit, `280` integration).
  - Exact normalization/deduplication/first-metadata/order/tie/held/Bloom/limit/confidence/wishlist semantics, repository lint, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the Library Bloom candidate slice.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 06:45:59Z

- Current task: performance and efficiency improvements in progress; prepared advanced filename matching complete locally.
- Last activity:
  - Prepared the invariant request base name, query word count, and distinct query words once, then replaced per-candidate split/intersection state with direct token-range scans.
  - A warmed 10,000-peer call falls from 14,665,056 to 2,025,808 allocated bytes (86.2%).
- Validation:
  - Passed complete discovery service (`15/15`), MultiSource (`128/128`), and backend validation (`5144/5144`: `69` application, `4795` unit, `280` integration).
  - Exact normalization/token/distinct/denominator/size/threshold/match/order/variant/empty semantics, repository lint, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Documented gotcha `0z735` (`5dd34b861`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the prepared advanced filename-matching slice.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 06:34:06Z

- Current task: performance and efficiency improvements in progress; one-pass advanced content-variant aggregation complete locally.
- Last activity:
  - Replaced `GroupBy`, per-group `Distinct`, eager projection, and LINQ sorting with one structural group index, lazy peer sets, pre-projection filtering, and an explicitly stable in-place sort.
  - A warmed 10,000-source/10,000-result fixture falls from 6,184,960 to 3,986,016 allocated bytes (35.6%).
- Validation:
  - Passed complete discovery service (`13/13`), MultiSource (`126/126`), and backend validation (`5142/5142`: `69` application, `4793` unit, `280` integration).
  - Exact source precedence/fallback, path filtering, structural identity, peer deduplication, recording fallback, similarity, ordering/ties, size, and cancellation semantics, repository lint, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the advanced content-variant aggregation slice.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 06:13:42Z

- Current task: performance and efficiency improvements in progress; bounded concurrent MediaCore descriptor discovery complete locally.
- Last activity:
  - Replaced up to 50 serial descriptor reads with a fixed ten-worker pool and index-aligned results, retaining original registry order for scoring and output.
  - Coalesced exact trimmed descriptor keys before reads so parallel cache misses do not duplicate retrieval while duplicate variants retain their original IDs and positions.
- Validation:
  - Passed service (`6/6`), broader MultiSource/MediaCore (`396/396`), and backend validation (`5140/5140`: `69` application, `4791` unit, `280` integration).
  - Exact request cap, order, duplicate output, similarity, missing-result, stable-tie, empty, and completed-result cancellation semantics, repository lint, remediation through the expected divergent-branch release-sync stop, and diff checks passed. The known unrelated MeshStream cancellation flake passed exact (`1/1`) and complete serial unit (`4791/4791`) reruns. Documented gotchas `0z733` (`fdf4f5a75`) and `0z734` (`1bce158fd`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the bounded MediaCore descriptor-discovery slice.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 06:01:37Z

- Current task: performance and efficiency improvements in progress; one-pass MediaCore swarm discovery complete locally.
- Last activity:
  - Hoisted invariant filename/size content discovery out of verified hash-group iteration while retaining the empty-input zero-I/O fallback.
  - A 100-group request falls from 200 registry scans to 2 (99.0%); descriptor reads are likewise no longer multiplied by group count.
- Validation:
  - Passed service (`3/3`), MultiSource (`121/121`), broader MultiSource/MediaCore (`393/393`), and backend validation (`5137/5137`: `69` application, `4788` unit, `280` integration).
  - Exact discovered grouping/quality/recommendation/first-group/fallback/empty/cancellation semantics, repository lint, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Documented gotcha `0z732` (`1285d62fa`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the one-pass MediaCore swarm-discovery slice.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 05:50:19Z

- Current task: performance and efficiency improvements in progress; bounded source ranking and history lookup complete locally.
- Last activity:
  - Replaced EF local-collection expansion and unseen-peer history placeholders with one narrow SQLite JSON-table lookup of stored success/failure counter tuples.
  - A 10,000-unseen-source ranking falls from 17,691,760 to 3,072,360 warmed allocated bytes (82.6%); public batch history falls from 15,057,752 to 1,974,288 bytes (86.9%).
- Validation:
  - Passed service (`5/5`), ranking consumers (`32/32`), broader Transfers/Wishlist (`303/303`), and backend validation (`5134/5134`: `69` application, `4785` unit, `280` integration).
  - Exact ordinal/escaped-Unicode usernames, stored and missing history, duplicate order, score components/ties, allocation, repository lint, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the source-ranking and batch-history allocation slice.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 05:34:14Z

- Current task: performance and efficiency improvements in progress; database-filtered profile-specific HashDb variants complete locally.
- Last activity:
  - Grouped raw codec profiles in SQLite, invoked the exact managed matcher once per distinct profile, joined only matching profiles back to source rows, and ranked structural identities before hydration.
  - A 10,000-row/1,000-winner recording falls from 41,819,208 to 4,198,280 warmed allocated bytes (90.0%) and hydrates 90.0% fewer rows.
- Validation:
  - Passed focused (`13/13`), HashDb service (`106/106`), broader HashDb/Audio/caller (`176/176`), and backend validation (`5131/5131`: `69` application, `4782` unit, `280` integration).
  - Exact filter-before-dedupe, culture/ordinal profile key, quality/recency/identity/whitespace/winner/order semantics, allocation, repository lint, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Extended gotcha `0z729` (`c63e938d0`) and documented gotcha `0z731` (`7afbebc6f`). Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the database-filtered profile-specific HashDb variant slice.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 05:13:20Z

- Current task: performance and efficiency improvements in progress; database-ranked scalar HashDb variants complete locally.
- Last activity:
  - Moved single-recording structural identity ranking ahead of hydration while preserving the method's existing raw SQLite quality/recency sequence; shared the exact .NET whitespace SQL set with batched reads.
  - A 10,000-row/1,000-winner recording falls from 41,366,248 to 4,091,440 warmed allocated bytes (90.1%) and hydrates 90.0% fewer rows.
- Validation:
  - Passed focused scalar/batched (`5/5`), HashDb service (`104/104`), broader HashDb/Audio/direct caller (`174/174`), and backend validation (`5129/5129`: `69` application, `4780` unit, `280` integration).
  - Exact raw-null/quality/recency/identity/whitespace/winner/order/tie/cancellation semantics, allocation, repository lint, remediation through the expected divergent-branch release-sync stop, and diff checks passed. Concurrent Application, Mesh, Pod, and Shadow Index implementation edits remain untouched.
- Next steps:
  1. Commit only the database-ranked scalar HashDb variant slice.
  2. Continue the broader performance goal outside the dirty Application/Mesh/Pod/Shadow Index implementation scope.
  3. Do not create a release tag unless explicitly requested.

## Update 2026-07-17 05:02:26Z

- Current task: performance and efficiency improvements in progress; database-ranked batched HashDb v�my��$z{-���jםer and found a real cleanup bug in the installer's `EXIT` trap
  - fixed the installer trap so cleanup no longer references an out-of-scope function-local `work_dir`, then reran the published-release smoke successfully and verified `/usr/bin/dotnet /opt/slskdn/slskd.dll --version` plus the generated `slskd.service`
  - confirmed this machine still lacks `flatpak-builder`, `snapcraft`, and `brew`, so those package-manager paths remain un-smoked here
- Next steps:
  1. Push the installer trap fix if you want it included in the next release.
  2. Use a machine with `flatpak-builder`, `snapcraft`, or `brew` available to add real install-smokes for those remaining ship methods.


## Update 2026-04-18 14:55:00Z

- Current task: None. The Jammy PPA / standalone packaging drift fix is implemented locally and validated.
- Last activity:
  - pulled the real Launchpad Jammy build log for `0.24.5.slskdn.144` and confirmed the build was failing in `debian/rules` because the standalone PPA path had drifted behind the main release flow: stale `.NET 8` workflow pin plus a hard-coded `libcoreclrtraceptprovider.so` patch path
  - updated `release-ppa.yml`, `release-copr.yml`, and `release-linux.yml` to use `.NET 10` and added publish-output verification steps so those workflows validate the staged Linux app bundle before packaging it
  - hardened the DEB/RPM `liblttng-ust` SONAME patching to discover `libcoreclrtraceptprovider.so` dynamically inside the staged package tree instead of assuming one flat path
  - validated the Debian staging logic locally with a real self-contained publish and confirmed the staged trace-provider library now depends on `liblttng-ust.so.1`
- Next steps:
  1. Push the packaging/workflow fix and cut a new stable build so Launchpad retries with the corrected PPA path.
  2. Watch the next Jammy build specifically; if it still fails, the next problem will be in the PPA source-package assembly or Launchpad environment rather than this runtime-path drift.

## Update 2026-04-21 08:00:00Z

- Current task: None. The current `local test host` 172 log/UI sweep is triaged and the remaining fixable warning noise is patched locally.
- Last activity:
  - confirmed `local test host` is still running `0.24.5-slskdn.172`, systemd is active with zero restarts, Soulseek is logged in, DHT is running, overlay TCP is listening on `50305`, and no fresh fatal/error/exception/502/coredump/protocol noise appeared
  - reran focused Playwright checks with the corrected Web UI credentials; Library Health and Files nested tabs work, and a steady `/searches` hold produced no SongID hub console errors
  - documented and fixed the repeated entropy false-warning gotcha by increasing the RNG sample size to reduce finite-sample bias, and moved expected auto-replace no-result searches down to debug
  - fixed the flaky hosted-service unit test wait exposed by the full unit suite
  - validation passed so far: focused security event tests, focused circuit maintenance test, full unit suite, Release build, lint, changelog validation, and diff check
- Next steps:
  1. Commit and push the log-polish/test fix set.
  2. Do not create another build tag unless explicitly requested.

## Update 2026-04-22 18:20:00Z

- Current task: None. The latest issue `#209` live follow-up is implemented, committed locally, and deployed to `local test host` for validation.
- Last activity:
  - confirmed the current `local test host` build is `0.24.5-slskdn.174+manual.6fce6575c` from `/usr/lib/slskd/releases/manual-6fce6575c`, with systemd active and `NRestarts=0`
  - fixed mesh self-descriptor endpoint publication so automatic detection only advertises public-routable interfaces and configured self endpoints are not silently supplemented with private/container/VPN addresses
  - added info-level mesh-search fanout diagnostics when active overlay peers are queried
  - live validation showed DHT discovery and overlay connectivity are not stuck at zero: the host reconnected to one outbound `mesh_search` peer (`minimus7`), and a live `radiohead` search logged `peers=1 peersWithResults=0 emptyPeers=1 failedPeers=0` while core Soulseek returned `252` responses / `16686` files
- Next steps:
  1. Push the local issue `#209` commits if you want them on `origin/main`.
  2. If testers still expect non-zero mesh search results, collect runs with more than one active mesh peer or a known shared probe query; the current single connected peer is reachable but simply returned no files for `radiohead`.

## Update 2026-04-18 11:20:00Z

- Current task: None. The latest issue `#209` root-cause follow-up is implemented locally and validated.
- Last activity:
  - traced the newest `#209` tester state past successful DHT bootstrap into a real inventory split: `DhtRendezvousService` discovered peers and attempted overlay connects, but never populated `IMeshPeerManager`, leaving `CircuitMaintenanceService` and `MeshCircuitBuilder` at `0 total peers` even when DHT had already found candidates
  - fixed that split by publishing DHT-discovered overlay endpoints into `IMeshPeerManager` immediately as onion-capable peer candidates and recording connection success/failure back onto the same peer records
  - broadened stale antiforgery token recovery so key-ring/decryption mismatches surfaced as raw `CryptographicException` (or other wrapped exception shapes) still clear the known cookies and retry token minting once
  - added focused unit coverage for both regressions and reran the DHT/circuit/hosted-service/security slices plus `./bin/lint`
- Next steps:
  1. Push the current fix set and cut a new build if you want the latest `#209` root fix in a tester-facing release.
  2. If the tester still reports trouble after this build, inspect live overlay connection success/failure rates and remote peer compatibility rather than DHT bootstrap or peer inventory wiring.

## Update 2026-04-18 10:05:00Z

- Current task: None. The Jammy PPA packaging regression is fixed locally and validated.
- Last activity:
  - inspected the Launchpad Jammy build log for `slskdn 0.24.5.slskdn.141-1ppa...` and confirmed the failure was `patchelf: No such file or directory` during `override_dh_auto_install`
  - added the missing Debian source-package dependency (`patchelf`) to `packaging/debian/control` so Launchpad installs the tool required by `debian/rules`
  - reproduced the PPA source-package build locally in a clean `ubuntu:22.04` container using the same source-tree shape as `release-ppa.yml`, and verified `dpkg-buildpackage -b` now completes successfully
- Next steps:
  1. Push the Debian packaging fix if you want the next PPA/release build to pick it up.
  2. Monitor the next Jammy PPA build for any second-stage Launchpad-only issues after this missing `Build-Depends` fix.


## Update 2026-04-18 17:35:00Z

- Current task: None. The next issue `#209` root fix is implemented locally and validated on `local test host`.
- Last activity:
  - stepped back from the earlier tester reports and revalidated the live overlay path on `local test host` instead of trusting the synthetic release gates
  - proved the current blocker was stale overlay TOFU pinning rather than version-locking: `minimus7` was a real reachable slskdn overlay peer, but a stale stored thumbprint caused our side to self-partition
  - changed inbound and outbound overlay handshakes to rotate stored certificate pins on mismatch instead of auto-blocking the peer, added focused `CertificatePinStoreTests`, and validated on `local test host` that the host now logs the mismatch, rotates the pin, and still registers/connects the neighbor in the same DHT cycle
- Next steps:
  1. Commit the pin-rotation fix set if the worktree stays clean.
  2. If another `#209` symptom appears, reproduce it on `local test host` first and add the missing host-backed smoke before cutting another build.


## Update 2026-04-18 17:55:00Z

- Current task: None. The next issue `#209` cleanup pass is implemented locally and validated on `local test host`.
- Last activity:
  - proved the live node was still overstating peer health after DHT discovery by counting raw DHT endpoints as onion-capable peers before overlay verification
  - changed DHT rendezvous publishing so discovered endpoints stay as `dht-discovered` candidates until a real overlay connect succeeds, and updated focused DHT rendezvous tests to cover candidate, failed-connect, and verified-connect states
  - redeployed the cleanup build to `local test host` and verified that `/api/v0/security/peers/stats` now reports `onionRoutingPeers: 0` while `/api/v0/dht/status` still shows the raw discovered candidate count separately
- Next steps:
  1. Push this peer-stats cleanup if you want it in the next release.
  2. If `#209` continues, the next investigation should focus on why the discovered candidates are not handshaking, not on inflated peer counters.

## Update 2026-04-18 18:10:00Z

- Current task: None. The latest DHT/overlay investigation and concurrent security hardening are committed locally and ready to push.
- Last activity:
  - continued the live `#209` investigation past the peer-count cleanup and confirmed the next real gap is handshake success for raw DHT candidates, not inflated counters
  - folded in the concurrent `CertificatePinStore` durability hardening so pin-store writes are now atomic and cannot silently corrupt `cert_pins.json` on partial write
  - added a DHT / mesh overlay audit note under `docs/security/` capturing the current threat-surface review and security decisions
- Next steps:
  1. Push the latest commits if you want the peer-stat cleanup and pin-store durability fix on `origin/main`.
  2. If `#209` still persists after that, focus on why the discovered candidates fail TLS/HELLO rather than on DHT discovery, pin rotation, or peer-count reporting.


## Update 2026-04-18 19:05:00Z

- Current task: None. The live DHT rendezvous retry/backoff fix is implemented and host-validated on `local test host`.
- Last activity:
  - traced the active mesh issue back to `DhtRendezvousService` using `_discoveredPeers.TryAdd(...)` as a once-ever outbound connect trigger, which meant the host never retried already-seen endpoints after a single timeout/refusal
  - split discovery caching from retry scheduling by adding explicit attempt timestamps and in-flight tracking with a 5-minute backoff for unverified peers
  - validated the change on `local test host` by forcing a post-backoff discovery cycle and observing `totalConnectionsAttempted` rise from `26` to `31` while `discoveredPeerCount` stayed at `26`, proving rediscovered candidates now re-enter the connector instead of staying stranded
- Next steps:
  1. Commit/push the retry/backoff fix if the worktree stays clean.
  2. Continue narrowing the live peer pool by filtering or deprioritizing clearly bad/non-overlay endpoints before they dominate mesh retries.

## Update 2026-04-29 22:35:00Z

- Current task: README screenshot showcase gallery is implemented locally.
- Last activity:
  - captured a varied open-license screenshot set and copied selected PNGs into `docs/assets/readme-showcase/`
  - added a clickable thumbnail gallery to `README.md`
  - patched Discovery Graph candidate filtering so manual-review SongID runs can render useful track-candidate atlas neighborhoods instead of collapsing to a single node
  - fixed the dirty `RegexUsernameMatcher` options type reference enough for the main project to compile past that file
- Next steps:
  1. Resolve the existing dirty `YamlConfigurationSourceTests` / `MusicBrainz.Enabled` compile mismatch before relying on full unit-test status.
  2. Review the README gallery layout in GitHub-rendered markdown and adjust captions/order if desired.

## Update 2026-04-29 22:54:04Z

- Current task: Web UI footer redesign is implemented locally.
- Last activity:
  - reorganized the footer into clearer brand/support, transfer speed, network/index, transport-health, and fork-note groups
  - added responsive footer behavior so lower-priority labels and the quote do not crowd the operational counters on narrower screens
  - browser-checked mocked logged-in footer states at `1920`, `1366`, and `390` pixel widths with no detected footer overflow
- Next steps:
  1. Review the footer against a real logged-in instance if you want to tune exact spacing/colors further.
  2. Commit/push the footer redesign once the surrounding dirty worktree state is ready.

## Update 2026-04-29 23:01:14Z

- Current task: Web UI footer live-rendering correction is implemented locally.
- Last activity:
  - inspected the live `local test host` footer and confirmed the first redesign still had brittle spacing in real light-theme rendering
  - changed the footer from rigid grid columns to a flex dock with wrapping network/status content and tighter icon alignment
  - injected the fixed CSS into the live `local test host` page and rechecked desktop, mid-width, and mobile footer captures with no visible-element overflow
- Next steps:
  1. Commit/push the footer CSS/JSX and memory-bank updates when ready.
  2. Deploy or release so `local test host` gets the fixed CSS without local injection.

## Update 2026-04-29 23:39:14Z

- Current task: Search page collapsible section persistence is implemented locally.
- Last activity:
  - made SongID, MusicBrainz Lookup, Discovery Graph Atlas, and Album Completion default collapsed
  - added stable local-storage keys so Search page panels remember the user's last open/collapsed state
  - added focused Search page tests for default collapsed secondary panels and stored collapsed primary-panel state
- Next steps:
  1. Commit and push the full workspace.
  2. Release/deploy when the UI behavior should land on `local test host`.

## Update 2026-04-30 01:40:00Z

- Current task: Player/listening-party smoke test with an open Commons file is complete locally.
- Last activity:
  - used Wikimedia Commons `Sample2.ogg` as the audio fixture and did not use Soulseek network credentials
  - verified the integrated stream endpoint returns ranged `audio/ogg` responses for the local `sha256:` content id
  - verified browser playback through two Vite dev servers, `localhost:3001` and `localhost:3002`
  - fixed and documented Gold Star Club pod/channel validation startup crashes found while bringing up the isolated backend
  - added the player smoke screenshot to the README showcase
- Next steps:
  1. Decide whether to make `library/items` automatically register local `sha256:` ids as advertisable stream mappings instead of needing a content-items seed.
  2. If desired, improve collection item display metadata so playlist rows show filenames/titles instead of raw content ids.

## Update 2026-04-30 01:47:00Z

- Current task: Browser-local player mute and mobile/PWA player support are implemented locally.
- Last activity:
  - added a persisted local mute toggle to the Web UI player that mutes only the current browser/PWA audio element
  - kept stream playback browser-owned via the existing integrated `/api/v0/streams/{contentId}` endpoint
  - added mobile/PWA player safe-area handling, inline audio playback, metadata preload, and larger touch targets
  - validated the player in a 390px mobile browser viewport against the live dev instance
- Next steps:
  1. Consider adding richer lock-screen media-session metadata once collection items resolve titles/artists reliably.
  2. Keep the content-id stream registration follow-up open so local library rows are consistently playable without manual seeding.

## Update 2026-04-30 04:10:00Z

- Current task: `2026042900-slskdn.204` release handoff is ready.
- Last activity:
  - verified GitHub writes target `snapetech/slskdn`
  - promoted the release notes out of `Unreleased`
  - added release prep notes for the external visualizer launcher and player/streaming work
  - made Winget release-version metadata validation opt-in because Winget is not part of this release
- Next steps:
  1. Monitor the `build-main-2026042900-slskdn.204` tag workflow after push.
  2. Triage any release workflow failure before cutting another tag.

## Update 2026-04-30 19:20:03Z

- Current task: Feature-expansion burn-down is continuing.
- Last activity:
  - wired the Search page acquisition profile selector into search-create API requests
  - added backend DTO/controller trimming and validation for known acquisition profile ids
  - covered default, selected, and invalid acquisition-profile request behavior with focused frontend/backend tests
- Next steps:
  1. Implement the profile policy layer that maps acquisition profiles to ranking, source selection, retry, and network-impact defaults.
  2. Promote more Automation Center recipes from visible local toggles into backend-backed job definitions.

## Update 2026-04-30 19:25:59Z

- Current task: Feature-expansion burn-down is continuing.
- Last activity:
  - mapped known acquisition profiles to bounded backend search option defaults
  - kept explicit request options as overrides for all mapped profile values
  - added controller coverage for profile default application and explicit override behavior
- Next steps:
  1. Extend profile policy beyond `SearchOptions` into result ranking and source preference.
  2. Move Automation Center recipe state from browser storage into backend-backed configuration/jobs.

## Update 2026-04-30 19:36:09Z

- Current task: Feature-expansion burn-down is continuing from the top of the list.
- Last activity:
  - added a read-only native source-provider catalog API
  - added System -> Source Providers with provider enablement, registration, capabilities, risk, network policy, and disabled reasons
  - kept the provider catalog non-invasive with no peer contact or credential checks
- Next steps:
  1. Continue down the beginning of the expansion list into provider ordering/profile policy.
  2. Avoid Discovery Inbox, Taste Recommendations, and MilkDrop files while parallel agents are actively editing them.

## Update 2026-04-30 19:41:54Z

- Current task: Feature-expansion burn-down is continuing from the top of the list.
- Last activity:
  - added per-profile provider priority policies to the source-provider catalog
  - surfaced those routing policies in System -> Source Providers
  - kept every profile policy manual-only with auto-download disabled
- Next steps:
  1. Continue into candidate ranking/explanation surfaces from the start of the feature-expansion list.
  2. Keep backend execution changes explicit, rate-limited, and review-first.

## Update 2026-04-30 19:50:33Z

- Current task: Feature-expansion burn-down is continuing from the top of the list.
- Last activity:
  - added reusable browser-side ranking for returned search candidates
  - wired Search detail smart ranking to acquisition-profile-aware candidate scores
  - surfaced score reasons in result-card tooltips without adding new network activity
- Next steps:
  1. Continue from the beginning into richer candidate actions, such as shortlist/review flows or album-picker integration.
  2. Avoid Import Staging, Discovery Inbox, Transfers, and MilkDrop files while parallel agents have active edits there.

## Update 2026-04-30 19:58:42Z

- Current task: Feature-expansion burn-down is continuing from the top of the list.
- Last activity:
  - added local album candidate grouping for already-returned search results
  - surfaced Album candidates in Search detail with score, completeness, source count, evidence labels, and representative paths
  - kept the only action as a local result-filter focus with no peer or metadata activity
- Next steps:
  1. Continue from the beginning into search-result shortlist/review actions or the next album-picker refinement.
  2. Avoid Import Staging, Discovery Inbox, MusicBrainz radar, Transfers, Footer, and MilkDrop files while parallel agents have active edits there.

## Update 2026-04-30 20:08:00Z

- Current task: Documentation overstatement cleanup is complete locally.
- Last activity:
  - replaced blanket production-ready language in the README with per-feature maturity guidance
  - downgraded DHT, security hardening, multi-source, MusicBrainz, and Service Fabric status wording where appropriate
  - marked stale January status/test reports as historical snapshots
  - changed universal SSRF, guarantee, and prevention wording to scoped guardrail wording
  - recorded the findings in `docs/archive/dev-audits/documentation-audit-2026-04-30.md`
- Next steps:
  1. Review the documentation diff for release-copy tone.
  2. Continue feature-expansion work only after deciding whether these documentation changes should be committed separately.

## Update 2026-04-30 20:02:58Z

- Current task: Feature-expansion burn-down is continuing from the top of the list.
- Last activity:
  - added selected-file download action previews to Search results
  - exposed source, providers, file count, total size, candidate score, warnings, selected paths, and copyable text export
  - kept previews local and non-mutating with no network or transfer calls
- Next steps:
  1. Continue from the beginning into stricter/preferred file condition controls or result deduplication.
  2. Avoid Import Staging, Discovery Inbox, MusicBrainz radar, Transfers, Footer, broad docs, and MilkDrop files while parallel agents have active edits there.

## Update 2026-04-30 20:09:42Z

- Current task: Feature-expansion burn-down is continuing from the top of the list.
- Last activity:
  - added ranking-only preferred conditions for extensions, lossless files, and minimum bitrate
  - wired those preferences into Search candidate scores and reasons
  - surfaced preference controls in Advanced Search Filters without turning them into hard filters
- Next steps:
  1. Continue from the beginning into search result deduplication or richer album-picker warnings.
  2. Avoid Import Staging, Discovery Inbox, MusicBrainz radar, source-feed imports, diagnostic bundle, mesh policy, broad docs, and MilkDrop files while parallel agents have active edits there.

## Update 2026-04-30 20:41:14Z

- Current task: Source-feed import provider expansion is complete locally.
- Last activity:
  - added optional YouTube Data API playlist expansion for source-feed imports
  - added optional Last.fm loved/recent/top track imports
  - documented the new `integrations.youtube.api_key` and `integrations.lastfm.api_key` options
- Next steps:
  1. Review and merge the source-feed provider import changes.
  2. Keep any further private-provider imports behind explicit account connection/OAuth flows.

## Update 2026-04-30 20:53:19Z

- Current task: Source-feed provider Web UI settings are complete locally.
- Last activity:
  - added runtime overlay support for source-feed integration settings
  - added YouTube and Last.fm enabled toggles alongside their API keys
  - added System Integrations controls for Spotify, YouTube, and Last.fm settings with masked secrets, warnings, and tooltip-backed runtime apply, YAML save, and reset actions
- Next steps:
  1. Review and merge the source-feed provider settings changes.
  2. Keep private-library provider imports behind explicit OAuth/account connection work.

## Update 2026-04-30 21:06:41Z

- Current task: Web UI surface audit and first Messages redesign slice are implemented locally.
- Last activity:
  - added `docs/dev/webui-surface-audit-2026-04-30.md` with admin/general UI gaps and recommended follow-up order
  - added a unified Messages workspace for chats and rooms
  - kept `/chat` and `/rooms` as compatibility entry points into the new workspace
  - added multi-panel message windows, compact workspace layout, collapse-all, per-panel collapse, close, and restore dock affordances
- Next steps:
  1. Validate focused Messages/App tests, frontend lint/build, whitespace, and relevant backend gates.
  2. Start the next admin settings surface with Notifications or Transfer Policy.

## Update 2026-04-30 21:20:39Z

- Current task: Web UI notification provider settings are implemented locally.
- Last activity:
  - added System Integrations controls for Pushbullet, Ntfy, and Pushover
  - exposed enable toggles, private-message and room-mention trigger toggles, masked secret replacement, validation warnings, runtime apply, YAML save, and reset actions
  - extended `OptionsOverlay` so notification provider settings can be applied at runtime when remote configuration is enabled
  - updated `config/slskd.example.yml`, changelog, the Web UI audit, task list, and progress notes
- Next steps:
  1. Continue the audit burn-down into webhooks/scripts/FTP or Transfer Policy.
  2. Keep additional admin settings surfaces redacted, tooltip-backed, and explicit about runtime versus YAML persistence.

## Update 2026-04-30 21:27:05Z

- Current task: Web UI FTP integration settings are implemented locally.
- Last activity:
  - added System Integrations controls for FTP completed-download uploads
  - exposed enablement, address, port, username/password replacement, remote path, encryption mode, certificate handling, overwrite policy, timeout, retry attempts, runtime apply, YAML save, and reset actions
  - extended `OptionsOverlay` so FTP integration settings can be applied at runtime when remote configuration is enabled
  - updated changelog, the Web UI audit, task list, and progress notes
- Next steps:
  1. Continue the audit burn-down into webhooks/scripts or Transfer Policy.
  2. Keep runtime-editable surfaces paired with YAML persistence and clear validation warnings.

## Update 2026-04-30 22:04:33Z

- Current task: Subpath Web UI release-regression hardening is complete locally.
- Last activity:
  - changed the Vite build to emit relative asset references
  - tightened build-output verification against root-relative `/assets/...` regressions
  - expanded the subpath smoke script to serve `/slskd/system/info`, inject a mounted base href, and fetch JS/CSS assets from the mounted path
  - updated backend HTML rewrite rules and focused unit coverage for non-root `web.url_base` base-tag injection
  - closed the tracked frontend Vite/Vitest peer-alignment follow-up
- Next steps:
  1. Continue burning down the expansion list with another self-contained phase that avoids the concurrent MusicBrainz radar, Playlist Intake, and MilkDrop/native visualizer lanes.
  2. Prefer changes with deterministic smoke coverage so future release regressions fail before tagging.

## Update 2026-04-30 22:08:00Z

- Current task: Mobile setup-health diagnostics are complete locally.
- Last activity:
  - added a browser-local setup health evaluator and copyable report formatter
  - added System Info setup-health modal cards for connection, identity, shares, downloads, restart, URL base, and remote-configuration readiness
  - styled the modal for narrow screens and dark mode while keeping actions tooltip-backed
  - kept the feature observational with no peer contact, credential validation, scans, config writes, downloads, or file mutation
- Next steps:
  1. Continue tail-side feature-expansion work into more E23 mobile workflows or E22/E21 evidence surfaces, avoiding concurrent MusicBrainz radar, Playlist Intake, and MilkDrop/native visualizer files.
  2. Add deterministic focused tests for each slice before moving on.

## Update 2026-04-30 22:55:36Z

- Current task: App-facing slskd branding rename is implemented locally.
- Last activity:
  - audited remaining `slskd` references and avoided blanket replacement
  - updated visible Web UI labels/tooltips/errors to use `slskdN`
  - updated notification default prefixes, config examples, docs, and related tests
  - intentionally left compatibility-sensitive identifiers and upstream attribution unchanged
- Next steps:
  1. Run focused frontend tests and diff/grep validation.
  2. Keep future branding edits scoped to user-visible slskdN-owned copy unless compatibility migration is explicitly planned.

## Update 2026-05-01 00:11:29Z

- Current task: Tail-side E23/E22 feature-expansion slice is complete locally.
- Last activity:
  - added a Discovery Inbox mobile review tray with previous/next navigation and local approve, snooze, and reject actions
  - added per-card handoff into the mobile review tray
  - added browser-local community quality trust/caution/ignore overrides with reviewer notes
  - wired quality overrides into candidate ranking reasons and action-preview warnings while retaining the underlying evidence
  - avoided concurrent Import Staging, native MilkDrop, SubjectIndex, and Playlist Intake dirty lanes
- Next steps:
  1. Continue tail-side work into more E23 mobile review surfaces or E21/E22 evidence controls that do not overlap active dirty files.
  2. Keep each slice local/review-first unless backend confirmation, rate limit, and mutation contracts already exist.

## Update 2026-05-01 00:15:13Z

- Current task: Tail-side E21 mesh evidence review sandbox is complete locally.
- Last activity:
  - added mesh evidence confidence and witness/k-anonymity review thresholds
  - added local evidence parsing/evaluation/report formatting for provenance, trust tier, privacy blockers, confidence, and witnesses
  - added a System -> Mesh Evidence Review Sandbox with sample loading, local review, accepted/rejected results, and copyable report
  - kept the feature review-only with no peer query, backend submit, publication, ranking mutation, or file/network action
- Next steps:
  1. Continue tail-side work into E20 diagnostics or remaining E23 mobile workflows that avoid current dirty Import Staging, Playlist Intake, SubjectIndex, and native MilkDrop lanes.
  2. Keep mesh evidence publication disabled by default and require explicit backend contracts before any outbound action exists.

## Update 2026-05-01 00:21:03Z

- Current task: Tail-side E20 diagnostic wizard expansion is complete locally.
- Last activity:
  - expanded setup health with readiness scoring, grouped checks, group filters, and top next steps
  - added checks for API access, provider credential gaps, queue pressure, failed jobs, and automation visibility
  - embedded setup-health readiness into the redacted diagnostic bundle
  - kept diagnostics browser-local and observational with no peer contact, credential validation, scans, retries, config writes, or server calls for bundle generation
- Next steps:
  1. Continue tail-side work into remaining E20 operational visibility or E23 mobile workflows that avoid current dirty Import Staging, Playlist Intake, SubjectIndex, audio verification, and native MilkDrop lanes.
  2. Prefer review/report surfaces until backend mutation and rate-limit contracts are explicit.

## Update 2026-05-01 00:26:06Z

- Current task: Tail-side E20 Network Health visibility slice is complete locally.
- Last activity:
  - added browser-local DHT, mesh, discovered-peer, HashDb, backfill, swarm, and mesh security-signal scoring
  - added a System -> Network health panel with score, status, findings, action guidance, and a tooltip-backed copy report action
  - kept the panel observational, using already-loaded local state only with no peer contact, discovery start, publication, search, browse, download, or file mutation
- Next steps:
  1. Continue burning down the tail-side expansion list in larger phases while avoiding active dirty Import Staging, Playlist Intake, SubjectIndex, audio verification, and native MilkDrop lanes.
  2. Prefer operational review/reporting surfaces until backend mutation, rate-limit, and trust contracts are explicit.

## Update 2026-05-01 00:32:18Z

- Current task: Tail-side E19 media-server sync review planning is complete locally.
- Last activity:
  - added browser-local Plex, Jellyfin/Emby, and Navidrome sync readiness previews
  - added explicit adapter review actions, base URL/token/path-map checks, and copyable media-server sync reports in System Integrations
  - kept the planner non-mutating with no media-server call, scan trigger, playlist sync, play-history import, rating write, Soulseek search, peer browse, download, or file move
- Next steps:
  1. Continue burning down tail-side E18/E17/E16 follow-ups in larger self-contained phases where they avoid active dirty Import Staging, Playlist Intake, SubjectIndex, audio verification, and native MilkDrop lanes.
  2. Keep live external integrations behind explicit configuration, rate limits, and visible operator confirmation.

## Update 2026-05-01 00:38:24Z

- Current task: Front-of-list listening/radar/federated taste UI expansion batch is complete locally.
- Last activity:
  - added Listening Stats recommendation seed handoffs into Discovery Inbox with mesh-preferred acquisition review metadata
  - added Search-page Artist Release Radar controls for subscriptions, notification review, Discovery Inbox handoff, and explicit route attempts
  - added Search-page Federated Taste recommendation review with source reveal controls, Discovery Inbox, Wishlist, Release Radar, and graph preview handoffs
  - kept the batch review-first with no automatic search, peer browse, download, scrobble, media-server call, graph mutation, or file mutation
- Next steps:
  1. Continue from the next unchecked front-of-list feature-expansion item that avoids the active middle/end dirty lanes.
  2. Implement live listening/media-server execution only after backend credential, rate-limit, dedupe, and confirmation contracts are explicit and visible in the Web UI.

## Update 2026-05-01 00:53:49Z

- Current task: Front-of-list media-server contract and realm subject-index UI batch is complete locally.
- Last activity:
  - added visible live media-server execution contracts in System Integrations for play-history import, scrobble/rating export, acquisition queue handoff, completed-file scan, and confirmed file actions
  - exposed adapter readiness, user mapping, confirmation, rate limit, dedupe, blockers, and copyable contract reporting without calling external media servers or mutating files
  - added System -> Mesh realm subject-index conflict review with provenance, local authority disable/re-enable state, and report export
  - verified the stale broad `dotnet test -v minimal` hang no longer reproduces in this workspace
- Next steps:
  1. Continue front-of-list burn-down after the active visualizer lane, or take the next bug only if it avoids the DHT/share-scan transfer lanes other agents may be editing.
  2. Keep live media-server execution disabled until a backend adapter explicitly consumes the visible contract and its rate-limit/confirmation gates.

## Update 2026-05-01 00:39:04Z

- Current task: Tail-side E18/E17/E16 review/reporting batch is complete locally.
- Last activity:
  - added Servarr compatibility review reports for wanted-pull and completed-import readiness
  - added Wishlist request review packets for quota, state, enabled/manual/automatic posture, and Discovery Inbox decision review
  - added Automation Center history reports for enabled recipes and dry-run checkpoints
  - kept the batch non-mutating with no Lidarr call, download-client creation, wanted pull, import trigger, automation execution, Soulseek search, peer browse, download, or file move
- Next steps:
  1. Continue tail-side burn-down into E15/E14 follow-ups or another self-contained E18/E17/E16 phase that avoids active dirty Import Staging, Playlist Intake, SubjectIndex, audio verification, native MilkDrop, and front-of-list lanes.
  2. Keep any live external integration or automation execution behind explicit configuration, rate limits, and visible operator confirmation.

## Update 2026-05-01 00:43:07Z

- Current task: Tail-side Servarr/Wishlist live execution follow-up is complete locally.
- Last activity:
  - added Servarr compatibility Run Ready to call the configured Lidarr wanted-sync endpoint when wanted pull is ready
  - added Wishlist Run Enabled to run up to three enabled backend Wishlist searches from the request portal summary
  - kept both live actions explicit and bounded with no auto result selection, direct peer browse, download, completed import trigger, automation recipe execution, or policy bypass
- Next steps:
  1. Continue tail-side burn-down into E15/E14 live follow-ups or another self-contained E18/E17/E16 execution phase where backend APIs already exist.
  2. Do not fake live automation/media-server features client-side; wire only real APIs with visible confirmation and limits.

## Update 2026-05-01 00:49:40Z

- Current task: Port migration banner correction is complete and deployed to `kspls0`.
- Last activity:
  - replaced raw VPN/endpoint copy with a slskdN ingress-port reduction reminder
  - rendered each current mapping as service purpose, protocol/public endpoint, local destination, and related config option
  - bumped the dismissal storage key so the corrected reminder appears even if the previous unclear banner was dismissed
  - documented the gotcha in ADR-0001 and committed that doc-only entry as `d3c2dd923`
- Next steps:
  1. Add a real backend reachability probe before showing open/closed status in this banner; do not infer public reachability from VPN assignment alone.
  2. Hard-refresh `kspls0:5030` if a browser still has the older service-worker asset cached.

## Update 2026-05-01 00:55:00Z

- Current task: Pods channel chat visibility fix is complete and deployed to `kspls0`.
- Last activity:
  - clarified that `dm` is a pod channel label, not a separate unread user-message inbox
  - wired pod channel tab selection to `activeChannelId`, URL navigation, and message refresh
  - added a visible channel chat panel with history, message count, and composer below Listen Along
  - documented the gotcha in ADR-0001 and committed that doc-only entry as `9d0d66b2d`
- Next steps:
  1. Consider renaming generated/default direct pod channels from terse `dm` to `DM` or `Direct` at creation/display time.
  2. Add focused Pods component tests when this area gets another behavior change; current validation was lint/build plus live asset deployment.

## Update 2026-05-01 01:05:17Z

- Current task: Unified Messages/Pods messaging surface is complete and deployed to `kspls0`.
- Last activity:
  - added Pod Channels to the Messages sidebar
  - added pod-channel message panels with Listen Along, message history, composer, and send action
  - removed the top-level Pods nav item and routed `/pods` into Messages pod-channel mode
  - added focused Messaging test coverage for opening a pod channel in the unified workspace
- Next steps:
  1. If pod administration is still needed, expose it as a secondary panel inside Messages/System instead of a top-level Pods tab.
  2. Consider renaming `dm` display labels to `DM` or `Direct` for clarity.

## Update 2026-05-01 00:51:11Z

- Current task: Tail-side Automation Center live execution follow-up is complete locally.
- Last activity:
  - added executable Automation Center actions for Wishlist Retry and Library Health Scan
  - Wishlist Retry runs up to three enabled backend Wishlist searches and records execution history
  - Library Health Scan requires an explicit operator-entered path and starts the real read-only scan
  - unsupported recipes remain visible but disabled for execution instead of simulating backend work
- Next steps:
  1. Continue tail-side burn-down into the next feature-expansion phase with real backend actions where APIs already exist.
  2. Keep media-server and remaining automation execution gated behind explicit credentials/configuration, limits, and operator confirmation before wiring live calls.

## Update 2026-05-01 00:59:01Z

- Current task: Tail-side Library Health and Discovery Shelf handoff phase is complete locally.
- Last activity:
  - added selected Library Health replacement searches through the real Search batch API, capped at three deduped queries
  - constrained selected remediation jobs to auto-fixable issue IDs only
  - added Library Health quarantine-review handoff into Discovery Inbox
  - added Discovery Shelf promote-preview handoffs into Discovery Inbox at row and batch levels
- Next steps:
  1. Continue tail-side burn-down into the next E14/E13/E12 live handoff with existing backend APIs only.
  2. Leave destructive archive/expiry/quarantine/file actions review-gated until backend preview/confirmation contracts exist.

## Update 2026-05-01 01:04:11Z

- Current task: Tail-side Listening Stats live handoff phase is complete locally.
- Last activity:
  - added top-track recommendation seeds to listening intelligence
  - added bounded live Search API execution from listening seeds
  - added enabled manual Wishlist creation from listening seeds with auto-download disabled
  - added ListenBrainz recent-history submission for up to ten browser-local plays when a token is saved
- Next steps:
  1. Continue tail-side burn-down into the next phase that can use existing APIs without implicit background work.
  2. Keep direct downloads, peer browse, media-server calls, and destructive file actions behind explicit preview/confirmation contracts.

## Update 2026-05-01 01:09:07Z

- Current task: Tail-side E15 Smart Radio and queue handoff phase is complete locally.
- Last activity:
  - added Smart Radio batch search, Wishlist, and Discovery Inbox actions
  - added Playback Queue similar-candidate search and Wishlist actions
  - kept these actions bounded and explicit, with Wishlist auto-download disabled
  - preserved local queue behavior while adding acquisition handoffs
- Next steps:
  1. Continue tail-side burn-down into remaining E15/E14 gaps or move earlier only where existing APIs can be wired directly.
  2. Keep direct download/browse/file actions out until the UI has explicit preview and confirmation contracts.

## Update 2026-05-01 01:19:43Z

- Current task: Discovery Inbox acquisition-plan Wishlist handoff phase is complete locally.
- Last activity:
  - added a `Wishlist Ready` action beside `Execute Ready` in Acquisition Plans
  - creates bounded manual Wishlist requests with auto-download disabled
  - records the Wishlist request id on the plan and displays it in the plan card
  - skips plans that already have a Wishlist request so repeated clicks do not duplicate entries
- Next steps:
  1. Continue tail-side burn-down into adjacent acquisition/import phases, but avoid Import Staging files while another lane has active dirty edits.
  2. Keep direct download, peer browse, and file mutation behind explicit preview and confirmation contracts.

## Update 2026-05-01 01:24:58Z

- Current task: E11 Playlist Intake tag/organization dry-run phase is complete locally.
- Last activity:
  - added organization template, album title, multi-artist, cover-art, and ReplayGain controls to Playlist Intake
  - generated persisted dry-run plans with changed fields, destination paths, skipped rows, and explicit no-write impact
  - kept this phase review-only because the safe tag-write/file-move backend contract is not wired here
- Next steps:
  1. Continue into remaining E11/E10/E9 work only where it can avoid active dirty Import Staging/audio-verification lanes or where those lanes have settled.
  2. Do not add tag writes, file moves, cover writes, or ReplayGain execution until there is an explicit backend preview/confirmation and rollback contract.

## Update 2026-05-01 03:08:11Z

- Current task: Remaining middle/backlog completion pass is complete locally.
- Last activity:
  - reconciled completed QR invite display/scanning, DHT adaptive bootstrap diagnostics, native MilkDrop3 T-938, SongID parity notes, analyzer cleanup, and production placeholder burn-down tasks
  - confirmed the old dev package channel was stale; the later cleanup removed it from active release automation
  - replaced production placeholder/TODO wording with explicit capability-gate or unavailable-path language and updated the placeholder completion plan
  - verified focused Contacts QR tests, focused DHT tests, touched Contacts ESLint, and `dotnet format --verify-no-changes --no-restore --verbosity minimal`
- Next steps:
  1. Continue normal validation before merge because concurrent agents have been committing adjacent player and docs work.

## Update 2026-05-01 02:52:32Z

- Current task: MilkDrop/Butterchurn player tile deployment to `kspls0` is complete.
- Last activity:
  - moved the small tile mode/fullscreen controls out of the visualizer canvas area in the current frontend bundle
  - kept explicit player tile modes for spectrum, signal scope, Butterchurn, MilkDrop3 WebGL2, and MilkDrop3 WebGPU
  - synced the rebuilt `wwwroot` to `/usr/lib/slskd/current/wwwroot` on `kspls0` and restarted the live `slskd` service
  - verified `http://kspls0:5030` serves `index-CaQ2HqYt.js` and `index-6lV9-732.css`
  - fixed the bad restart state where the process briefly ran without `/etc/slskd/slskd.yml` and only listened on `127.0.0.1:5030`; verified it now listens on `0.0.0.0:5030`
- Next steps:
  1. If the browser still shows the old visualizer tile, hard-refresh once or unregister the old service worker; the server endpoint is now serving the new bundle.
  2. Continue debugging any runtime browser-console errors from Butterchurn or native MilkDrop after confirming the new bundle is loaded.

## Update 2026-05-01 03:02:00Z

- Current task: Player visual tile one-row controls and native visualizer retry fix are complete and deployed to `kspls0`.
- Last activity:
  - changed the visual tile buttons from wrapping flex controls to a fixed seven-column icon row
  - remount the compact visualizer when a tile visualizer mode button is clicked, including same-mode retry clicks
  - key the visualizer canvas by engine type so WebGPU/WebGL2 context changes get a fresh canvas
  - dispose partially initialized native engines when setup fails
  - verified `kspls0:5030` serves `index-BGGUa318.js` and `index-DwvOKuMB.css`
- Next steps:
  1. WebGPU on `http://kspls0:5030` may still be browser-blocked if the browser requires a secure context for `navigator.gpu`; WebGL2 should now be retryable after switching away and back.
  2. If WebGL2 still fails, capture the browser console error from the compact tile after loading `index-BGGUa318.js`.

## Update 2026-05-01 09:18:00Z

- Current task: PPA upload retry investigation is in progress.
- Last activity:
  - confirmed the `.215` PPA source package built and signed correctly before upload
  - confirmed historical `.197` PPA success used anonymous FTP with passive mode, not SFTP
  - reverted the incorrect SFTP/Launchpad SSH secret change
  - fixed standalone PPA web asset staging after the manual retry failed on a missing `publish-linux-x64/wwwroot`
- Next steps:
  1. Retry the original tag workflow's failed PPA job with the known-good FTP configuration.
  2. If FTP still fails, inspect whether this is a transient GitHub/Launchpad network issue or a changed runner/network policy.

## Update 2026-05-05 01:57:00Z

- Current task: Manual deployment follow-up and live mesh login diagnosis.
- Last activity:
  - deployed the dirty manual build to `kspls0` and verified the service is active, reporting the new build info, and logged in to Soulseek as the configured live service account
  - investigated the failed publish integration smoke; it used local Debug child processes without VPN/proxy egress
  - confirmed a single-account local probe can connect TCP to Soulseek but is closed/reset before login completes, so the failure is the local egress/server path rather than the deployed service
  - added ignored local account-pool support for the optional live mesh smoke and loaded four extra local test accounts into the private pool file
- Next steps:
  1. If live mesh smoke should remain in publish validation, route its two spawned processes through documented VPN/proxy egress or make it opt-in so external Soulseek policy does not fail local builds.
  2. Preserve child process logs in `SlskdnFullInstanceRunner` failure output so future live-account failures include the actual disconnect reason.

## Update 2026-05-05 02:47:00Z

- Current task: VPN-backed live mesh login matrix.
- Last activity:
  - found and used the four local Proton WireGuard configs from the private credential pool
  - added an opt-in full-instance VPN wrapper path for integration children
  - verified Proton config 1 fails Soulseek login for accounts A-D while configs 2, 3, and 4 all log in
  - confirmed the full live mesh smoke gets past alpha/beta login when using configs 2 and 3, then stalls later with no overlay peers
- Next steps:
  1. Exclude Proton config 1 from live Soulseek test runs unless it recovers.
  2. Debug the post-login live mesh stall separately from login/IP throttling; login is no longer the blocker on configs 2/3/4.

## Update 2026-05-05 03:12:00Z

- Current task: VPN-backed overlay peer fix.
- Last activity:
  - changed overlay connect tests to use the target runner's reachable overlay address instead of `127.0.0.1`
  - routed wrapped VPN test namespaces across the local veth test fabric so alpha can reach beta's overlay listener while retaining VPN default egress
  - confirmed live alpha/beta overlay peers now appear on both nodes with Proton configs 2 and 3
  - found the next blocker: the probe file reaches alpha's incomplete directory, but the download API call did not complete
- Next steps:
  1. Debug live mesh download finalization after successful overlay/search.
  2. Keep Proton config 1 out of live smoke runs; configs 2/3/4 are viable for login.

## Update 2026-05-05 03:37:00Z

- Current task: VPN-backed live mesh download finalization fix.
- Last activity:
  - narrowed the VPN namespace test-fabric route to `10.224.0.0/11` so peer namespaces can reach each other without capturing Proton/private DNS routes
  - host-resolved the Soulseek server address for VPN-wrapped full-instance children so namespace DNS does not block login
  - preserved full child stdout/stderr logs under each temp app directory for failed full-instance runs
  - fixed wrapper cleanup to kill the whole process tree and remove the VPN namespace explicitly
  - confirmed the live smoke now completes login, overlay, search, pod download, HTTP response, and cleanup
- Next steps:
  1. Keep Proton config 1 out of live smoke runs unless it recovers.
  2. Use configs 2/3/4 for optional live-account mesh validation.

## Update 2026-05-05 05:49:00Z

- Current task: Adjacent rewrite evaluation for portable Web UI and integration fixes is complete.
- Last activity:
  - ported the applicable Spotify redirect URI panel guidance and authorization navigation behavior
  - changed media-server and Servarr readiness reports from `TODO` to `PENDING` for blocked checks
  - added focused Spotify integration helper tests and updated media-server report tests
  - verified existing slskdN backend controllers already cover the comparable Spotify, Lidarr, and library-health API surfaces
- Next steps:
  1. Commit these frontend integration polish changes when ready.
  2. If broader endpoint parity is desired, run a dedicated route inventory comparison against the Web UI API client calls rather than importing placeholder/stub endpoints.

## Update 2026-05-05 06:54:55Z

- Current task: Web UI logo replacement from local PNG handoff is complete.
- Last activity:
  - selected the dark square lockup/cube assets from the local PNG batch and ignored flattened production-sheet/checkerboard mockups
  - generated favicon/PWA PNGs plus importable React assets under `src/web/src/assets/brand/`
  - replaced the login ASCII mark with the lockup image and added a footer GitHub logo link
  - verified focused login/footer tests, web lint, and web production build
- Next steps:
  1. Push the branding change after final repository lint passes.
  2. For future refinements, request a transparent-background icon/lockup export if the footer or light-mode treatment needs less dark-box framing.

## Update 2026-05-05 07:00:33Z

- Current task: Replacement release after the stuck tag gate is in progress.
- Last activity:
  - cancelled the stuck `.222` GitHub Actions release run
  - documented the gotcha for opaque release-gate hangs
  - added per-command release-gate timeouts and workflow-level build job timeouts
  - confirmed the release-gate shell script parses cleanly and the full bounded release gate passes locally
- Next steps:
  1. Commit/push the logo and release-gate changes.
  2. Push a new build-main tag and monitor the replacement release run.

## Update 2026-05-05 07:37:55Z

- Current task: Logo asset correction and kspls0 redeploy is in progress.
- Last activity:
  - replaced the dark square app-icon derivatives with transparent icon assets
  - added a wire-style transparent icon for favicon/footer use
  - enlarged the login lockup and widened the login column
  - documented the branding placement gotcha separately
- Next steps:
  1. Re-run web tests/lint/build.
  2. Commit and push the branding correction.
  3. Publish and redeploy the corrected manual build to `kspls0`.

## Update 2026-05-05 21:55:00Z

- Current task: Broad bug council burn-down cycle is validated and ready to push.
- Last activity:
  - fixed MediaCore primitive timestamp request bodies and pod/channel/content route encoding
  - restored descriptor verification result rendering to the descriptor panel
  - guarded remaining nested list render paths in Shares, Search, Network, and MediaCore
  - included vendor runtime RT-058 DTO collection validation work
- Next steps:
  1. Commit implementation/docs batch.
  2. Verify GitHub target and push `main`.

## Update 2026-05-05 22:05:00Z

- Current task: Broad route-boundary and MediaCore result-panel burn-down is validated and ready to push.
- Last activity:
  - encoded dynamic route segments across slskdN, library-health, collections/share grants, identity, wishlist, and bridge helpers
  - added focused helper tests for slash-bearing IDs
  - guarded additional MediaCore result-panel list counts and renders
- Next steps:
  1. Commit implementation/docs batch.
  2. Verify GitHub target and push `main`.

## Update 2026-05-05 22:58:00Z

- Current task: Bug council loop fix and second scanner pass are in validation.
- Last activity:
  - re-ran the runtime council scanner
  - recorded 28/28 constructor candidates, 221/221 protocol count/length candidates, and countable protocol loop/length/compression subgroups as classified in sweep registers
  - fixed the accepted rotated-obfuscation null-input allocation candidate
  - added the remaining candidate class queue and baseline assertions for whole-section closure
- Next steps:
  1. Run remediation baseline and focused runtime tests.
  2. Commit and push the council-loop follow-up.

## Update 2026-05-05 23:24:00Z

- Current task: Runtime protocol scalar emission sweep is in validation.
- Last activity:
  - classified 145/145 protocol scalar emission candidates
  - fixed accepted outbound token/id/version/day-count constructor guards before `WriteInteger`
  - added focused scalar-emission regression tests and ledger row `RT-071`
- Next steps:
  1. Run runtime remediation baseline, focused runtime tests, and repo checks.
  2. Commit and push the scalar-emission sweep.

## Update 2026-05-06 02:24:55Z

- Current task: Stable release `2026050600-slskdn.227` is published.
- Last activity:
  - created and pushed replacement tag `build-main-2026050600-slskdn.227`
  - verified GitHub release publication with 13 release assets
  - watched the release workflow to completion; Docker, PPA, COPR, AUR, Nix metadata/smoke, Homebrew, and announcements completed
  - noted Chocolatey push as a non-blocking external 504 timeout after successful package creation
- Next steps:
  1. Optionally rerun or manually retry only the Chocolatey publish for `slskdn.2026050600.0.0-slskdn.227.nupkg`.
  2. Address warning backlog for nullable annotations and CA2000 outbound handler analyzer warnings in a normal bug cycle.

## Update 2026-05-06 16:49:51Z

- Current task: Non-runtime council scan follow-up is in broad validation.
- Last activity:
  - skipped runtime-specific scanning/fixes because another agent owns that lane
  - recorded `BUG-20260506-014` through `BUG-20260506-022`
  - hardened ActivityPub/share backfill outbound clients, share-grant sender binding, recursive file listing reparse-point handling, Discovery Graph query refresh, SearchHub list payloads, Messaging panel persistence, and Web media/search map/list guards
  - focused backend tests, focused Web tests, outbound/path/Web-list scanners, packaging metadata, and release-copy checks passed
- Next steps:
  1. Run broad remediation/lint/diff gates.
  2. Commit and push the non-runtime council follow-up.

## Update 2026-05-06 17:21:40Z

- Current task: Attribution audit is complete.
- Last activity:
  - audited fork-only files and upstream-derived changed files against `upstream/master`
  - treated vendored Soulseek.NET runtime files as third-party exceptions that should retain JP Dillingham attribution
  - fixed the missing slskdN co-attribution block on `Z12282025_AdditionalTransferIndexesMigration.cs`
  - focused attribution checks, `git diff --check`, and `dotnet format --verify-no-changes --no-restore --severity error src/slskd/slskd.csproj` passed
- Next steps:
  1. Keep the same attribution rule for future files: fork-only slskdN code uses slskdN attribution; upstream-derived changed code preserves upstream and adds slskdN co-attribution.

## 2026-05-07 02:39:03Z

Current task: kspls0 Messages V2 resource/flicker hotfix deployed.
Next steps: User live-tests Messages pane sizing, flicker, and resource use; investigate any remaining panel-specific churn with browser profiler if visible.

## 2026-05-07 02:56:47Z

Current task: Downloads-to-Browse empty tab hotfix deployed.
Next steps: User validates live kspls0 by clicking the new folder browse button from Downloads; investigate only if a real peer browse returns an actual empty share response.

## 2026-05-07T03:10:33Z Session update

Completed live hotfix for Messaging V2 room/pod controls, Browse tree performance, and distributed-token log spam. Deployed custom build to kspls0. Next steps: user live-tests room/pod controls and large Browse behavior.

## 2026-05-07T03:15:46Z Session update

Completed Browse frontend performance follow-up. Worker tree construction and flattened/capped visible directory rendering are deployed to kspls0 for live testing.

## 2026-05-07T03:18:52Z Session update

Completed Browse folder action fix. Checkbox descendant selection was removed because it froze large browse tabs; folder rows now expose direct download buttons and keep drilldown/preview behavior.

## 2026-05-07T03:21:15Z Session update

Completed Browse UI cleanup after live feedback. Root/user tree row no longer has a download button; selected folder files remain available through the integrated file panel.

## 2026-05-07T19:37:00Z Session update

Completed kspls0 mesh/VPN diagnosis and hotfix. DHT now announces the VPN-assigned public overlay port separately from the local listener, Soulseek rendezvous is enabled, and kspls0 has a verified active mesh overlay peer.

Next steps: package the mesh advertised-port fix in the next normal release; remove the live hotfix directory after kspls0 is upgraded to a release containing this change.

## 2026-05-12T23:49:22Z Session update

Completed the next feature-coherence hardening slice on `main`: wired real web bind exposure into startup hardening, and made the unavailable hash-from-audio option hidden from public CLI/env toggles and fail-fast if enabled.

## 2026-05-12T23:57:46Z Session update

Completed the hardening startup matrix at the validator/analyzer boundary for loopback, localhost, Unix socket, wildcard, private IPv4, IPv6 wildcard, unknown bind address, and remote no-auth CIDR behavior.

## 2026-05-13T00:04:31Z Session update

Added the initial runtime feature-gate foundation and gated SongID, mesh, DHT, pods, social federation, VirtualSoulfind, and multi-source APIs behind enabled-by-default `feature.*` switches.

## 2026-05-13T00:17:13Z Session update

Updated dependency ownership inventory with concrete call-site classifications and explicit prune/relocation follow-ups for `dotNetRDF`, `MathNet.Numerics`, Microsoft.Build, and Microsoft.CodeAnalysis packages.

## 2026-05-13T00:28:00Z Session update

Completed the analyzer suppression audit slice. `docs/analyzer-suppressions.md` now matches the app-project `NoWarn` set and records the remaining CA2000 transport warnings as code follow-up, while feature gates remain enabled by default.

## 2026-05-13T00:42:00Z Session update

Completed the build-task relocation slice. The runtime app no longer compiles `CodeAnalysisBuildTask`, `TestCoverageBuildTask`, or `RegressionBuildTask`, and no longer references `Microsoft.Build.*`; those tasks now build from linked CodeQuality sources in `tools/slskd.BuildTasks`.

## 2026-05-13T00:50:00Z Session update

Cleaned up the remaining app build warnings with local CA2000 scopes in the two guarded transport constructors. The app project now builds cleanly with zero warnings.

## 2026-05-13T01:05:00Z Session update

Added the next DownloadService regression slice covering in-progress duplicate protection, completed-transfer supersession, and terminal failed cleanup when background download startup fails. Focused DownloadService unit tests passed.

## 2026-05-13T01:24:00Z Session update

Added SongID runtime capability reporting and the `/api/v0/songid/capabilities` endpoint. Optional recognition/provider lanes now report based on runtime config and tool availability, and `HashFromAudioFileEnabled` is explicitly broken/unavailable.

## 2026-05-13T01:35:00Z Session update

Added DownloadService per-user semaphore regression coverage. Same-user enqueue requests serialize at the critical section, while different users can enter concurrently.

## 2026-05-13T01:43:00Z Session update

Expanded Program.cs service-module decomposition by moving top-level runtime service composition into `Bootstrap/RuntimeServiceCollectionExtensions`, ASP.NET service registration into `Bootstrap/WebServiceCollectionExtensions`, ASP.NET request-pipeline registration into `Bootstrap/WebApplicationPipelineExtensions`, application-host wiring into `Bootstrap/ApplicationHostServiceCollectionExtensions`, core app services into `Bootstrap/CoreApplicationServiceCollectionExtensions`, integration/media registrations into `Bootstrap/IntegrationAndMediaServiceCollectionExtensions`, the large experimental feature graph into `Bootstrap/ExperimentalFeatureGraphServiceCollectionExtensions`, and user-data persistence registration into `Bootstrap/UserDataServiceCollectionExtensions` after the earlier SongID bootstrap extraction.

Next steps: subdivide `ExperimentalFeatureGraphServiceCollectionExtensions` into smaller bounded modules, continue remaining DownloadService CTS cleanup cases, and resolve the runtime-vs-tooling decision for Roslyn CodeQuality helpers.

## 2026-05-13T16:38:00Z Session update

Completed the Arch build/download-timeout/Snap hotfix and kspls0 manual deployment. Current live build on kspls0 is `0.0.0-manual.20260513163650.c07c237919e0`; service is active/running, web root returns 200, application API reports connected/logged-in, shares are loaded, and fresh logs after the corrected deployment show no timeout-related `ERR` lines. No release tag was created.

Next steps: create the requested release tag only after explicit tag/release confirmation; continue monitoring live download behavior for remote-peer failures that are separate from the aggregate timeout logging bug.

## 2026-05-13T16:44:00Z Session update

Completed post-deploy test pass. Full `dotnet test --no-restore` passed across smoke, unit, and integration suites, and `./bin/lint` passed. Live kspls0 reproduced the tester timeout signature only as warning/`Completed, TimedOut`; remaining download failures appear to be peer-side rejection, remote size mismatch, offline peers, and connection failures rather than the aggregate timeout bug.

## 2026-05-13T17:20:00Z Session update

Continued Program.cs decomposition after the production wrapper unwiring. Focused tests now call extracted startup/path/network helpers directly, and redundant test-only Program wrappers were removed. `dotnet build src/slskd/slskd.csproj --no-restore` and focused Program/ProfileService tests passed.

Next steps: keep reducing Program static startup state where it still owns private runtime configuration, then continue the remaining MediaCore reconciliation forms.

## 2026-05-13T17:35:00Z Session update

Continued Program.cs decomposition by removing stale Program dead code left by earlier helper extractions while keeping command-line argument population in `Program` for correct `[Argument]` binding. Build and focused Program/controller/log tests passed.

Next steps: run lint, commit the startup-input cleanup, then continue either the remaining Program static-state split or the MediaCore reconciliation forms.

## 2026-05-13T17:48:00Z Session update

Continued Program.cs decomposition by moving startup directory preparation, single-instance mutex acquisition, configuration-file defaulting, and default directory validation into `Bootstrap/StartupApplicationDirectories`. `Program.cs` is now 466 lines. Build and focused Program/application-controller tests passed.

Next steps: run lint, commit missing status docs, then continue with the remaining Program runtime-state wrappers or the MediaCore reconciliation forms.

## 2026-05-13T17:56:00Z Session update

Removed the remaining antiforgery Program wrappers. The MVC CSRF filter now gets `OptionsAtStartup` from request services and calls `AntiforgeryCookieRecovery` directly, and focused tests call the helper directly with an explicit port. `Program.cs` is now 449 lines. Build and focused Program/CSRF/controller tests passed.

Next steps: run lint and commit this wrapper cleanup, then continue reducing remaining Program startup/logging wrappers or move back to the MediaCore reconciliation forms.

## 2026-05-13T18:05:00Z Session update

Moved startup configuration load/validation exception handling into `Bootstrap/StartupConfiguration.TryLoadAndValidate`, leaving `Program` to publish the resulting configuration state. `Program.cs` is now 445 lines. Build and focused Program/config/hardening tests passed.

Next steps: run lint and commit this configuration split, then continue with remaining Program startup/logging wrappers or the MediaCore reconciliation forms.

## 2026-05-13T18:15:00Z Session update

Continued the reconciliation plan in MediaCore by keeping similarity review/statistics as the default perceptual-hash path and grouping raw audio/image hash computation behind advanced disclosure. Focused MediaCore component tests and focused Web lint passed.

Next steps: commit the MediaCore perceptual-hash cleanup, then continue with remaining non-pod MediaCore forms or another small Program startup wrapper split.

## 2026-05-13T18:25:00Z Session update

Continued Program.cs decomposition by moving startup command-mode console output, certificate generation, and startup logo rendering calls into extracted bootstrap helpers directly. `Program.cs` is now 424 lines. Build and focused Program/log lifecycle tests passed.

Next steps: run lint, commit the console/certificate wrapper cleanup, then continue with remaining Program startup/logging wrappers or non-pod MediaCore forms.

## 2026-05-13T18:35:00Z Session update

Continued Program.cs decomposition by moving startup SQLite initialization and missing-configuration recreation calls to extracted bootstrap helpers directly. `Program.cs` is now 414 lines. Build and focused Program/log lifecycle tests passed.

Next steps: run lint, commit this startup helper wrapper cleanup, then continue with the last Program logging/shutdown wrapper cluster or non-pod MediaCore forms.

## 2026-05-13T17:50:33Z Session update

Continued Program.cs decomposition by moving startup logging configuration and shutdown telemetry installation calls to extracted bootstrap helpers directly. `Program.cs` is now 404 lines. Build and focused Program/log lifecycle tests passed.

Next steps: run lint, commit this logging/shutdown wrapper cleanup, then re-scan for any remaining Program-owned startup wrappers or continue the remaining non-pod MediaCore reconciliation forms.

## 2026-05-13T17:54:03Z Session update

Continued the parity/reconciliation list by fixing MediaCore ContentID examples after the advanced registration split. Example buttons now fill read-first resolve/validation fields and the advanced registration fields, and the focused component test covers that path. Focused MediaCore component tests and focused Web lint passed.

Next steps: commit the MediaCore example cleanup, then re-scan remaining non-pod MediaCore forms or reassess whether Program.cs has any remaining practical decomposition beyond static state/orchestration.

## 2026-05-13T18:25:58Z Session update

Reconciled the remaining stale parity plan wording. Soulseek mesh rendezvous is now described as having System UI, privacy language, a disabled-by-default gate, and tests; security/privacy now points at the completed route audit artifacts while preserving future threat-model upkeep.

Next steps: commit this doc cleanup, then leave the remaining reconciliation scope to release coordination, live/E2E checks for the target release, adverse-network validation, and any prioritized G5 guided-flow work.

## 2026-05-13T18:33:19Z Session update

Added top-level Web route smoke coverage in `App.test.jsx` for the G4 stale/orphan UI reconciliation item. The table covers the primary routes plus parameterized search, pod, channel, and System paths using page mocks so route wiring is checked without loading every page's data dependencies.

Next steps: run focused Web lint, commit this route-smoke reconciliation slice, then continue only with broader G5 guided-flow work or release/live validation if requested.

## 2026-05-13T18:34:38Z Session update

Strengthened System label validation so the test now verifies each expected admin and experimental panel carries the correct navigation label instead of only checking that some labels exist.

Next steps: commit this label-validation slice, then the remaining local reconciliation scope is broader G5 guided-flow productization. Release/live validation still waits on push/release coordination.

## 2026-05-13T18:36:36Z Session update

Mapped the G5 guided-flow tracks to current UI entry points in `docs/system-surfaces.md`: Network, Swarm Analytics, Source Providers, Search/Wishlist/Discovery Graph, Collections, Shares, Library Health, Messages/pods, and the player. The feature parity plan now treats future G5 work as new workflow pages only when current surfaces are insufficient.

Next steps: commit this doc reconciliation slice. Remaining reconciliation work is release/live validation after push coordination, adverse-network testing, and any explicitly prioritized new guided-flow build.

## 2026-05-13T18:37:49Z Session update

Closed the local G4/G5 reconciliation wording: stale/orphan UI and advanced-feature UX are complete for this pass, while future work is limited to periodic compatibility/experimental visibility review or explicitly prioritized new guided-flow pages.

Next steps: commit this closeout wording. Remaining items are release/live validation after push coordination and adverse-network testing.

## 2026-05-13T18:42:45Z Session update

Ran the remaining locally actionable validation slice. `npm run check:soulseek-network-health` passed. The first focused E2E run exposed only a missing Playwright Chromium cache, so `npx playwright install chromium` was run; then `SLSKDN_TEST_NO_CONNECT=true npm run test:e2e:ci -- e2e/core-pages.spec.ts` passed all 4 tests against an isolated harness node.

Next steps: commit the validation documentation. Remaining reconciliation scope is push/release coordination, target-specific live/E2E validation, live/stub Soulseek interop, and adverse-network mesh/DHT testing.

## 2026-05-13T18:44:14Z Session update

Ran the focused deterministic mesh/adverse integration slice: `MeshSearchLoopbackTests` and `MeshOnlyTests` passed (`5/5`). This covers mesh search loopback and mesh-only partition behavior without requiring live Soulseek credentials.

Next steps: commit the validation documentation. Remaining reconciliation scope is push/release coordination plus any target-specific live-account or external-network validation the release owner wants.

## 2026-05-13T18:47:32Z Session update

Ran the optional live Soulseek-account mesh smoke with `SLSKDN_RUN_LIVE_MESH_ACCOUNT_TESTS=1`; `OptionalLiveAccounts_CanSearchAndDownloadHostedProbeOverOverlayMesh` passed (`1/1`). This closes the locally runnable live interop validation gap.

Next steps: commit the validation documentation. Remaining reconciliation scope is branch sync/release coordination and any additional release-owner-specific checks.

## 2026-05-13T18:48:39Z Session update

Updated the core Soulseek risk wording so it reflects the passed optional live mesh smoke. Broader downstream compatibility checks remain release-owner scope instead of local reconciliation cleanup.

Next steps: commit this wording cleanup. Remaining reconciliation work is branch sync/release coordination and any release-owner-specific checks.

## 2026-05-13T19:05:00Z Session update

Answered the live-test coverage gap by adding an optional slskdN/Soulseek.NET runtime native transfer smoke. The test starts a full slskdN instance, exposes its Soulseek listen port to the harness, uses a deterministic test endpoint override for the raw runtime client, then verifies raw `SoulseekClient` browse and download against a tiny slskdN-hosted probe. Both the flag-unset and live-flag test runs passed.

Next steps: upstream `slskd/slskd` daemon compatibility still needs an external upstream binary/container harness if release owners want that specific app-to-app check; local reconciliation coverage now includes slskdN mesh live transfer and raw Soulseek.NET runtime native transfer.

## 2026-05-13T19:15:00Z Session update

Added the upstream `slskd/slskd` compatibility harness. The runner can use `SLSKDN_UPSTREAM_SLSKD_BINARY_PATH` or clone/build upstream into `/tmp/slskdn-upstream-compat/slskd`; the test starts upstream plus slskdN, scans an upstream-hosted probe, and has slskdN enqueue the native Soulseek download. Upstream built successfully, and the default opt-in-off integration path passed.

Live same-host validation currently reaches login, share scan, enqueue, and upstream upload request, then fails because upstream tries to connect back to slskdN through the public Soulseek endpoint reported by the server. That local endpoint is not routable here. The test is useful for a two-host or port-forwarded release environment; same-host NAT/firewall runs need routable listen ports or they will fail at the upstream upload callback stage.

## 2026-05-13T19:30:03Z Session update

Extended the upstream compatibility harness for per-credential VPN isolation. Full-instance runners now lease VPN configs through a shared allocator, so an upstream daemon and a slskdN daemon can run through different WireGuard namespaces in the same test. The runner also has an opt-in namespace entrypoint that runs `natpmpc` before daemon startup to claim the daemon's Soulseek listen port when the provider supports it.

Validation: the inert `SlskdnSoulseekRuntimeInteropTests` integration filter passed (`2/2`). Live VPN runs with Proton configs 2/3 reached login, share scan, API control, and slskdN enqueue across separate namespaces, but transfer completion still requires inbound VPN port forwarding. With NAT-PMP claiming enabled, the provider gateway `10.2.0.1` returned `the gateway does not support nat-pmp`, so this local VPN stack cannot complete upstream app-to-app native transfers until working forwarded-port configs/static forwards are available.

Correction: config 2 is marked `NAT-PMP (Port Forwarding) = off`; configs 3 and 4 are NAT-PMP capable. The harness now skips NAT-PMP-off configs when port-forward claiming is enabled. It also follows the Proton behavior documented and used by slskR: accept a random public port, rewrite `soulseek.listen_port` before daemon login, and redirect the provider-mapped private port to the rewritten listener inside the namespace. Live upstream `slskd` -> slskdN native transfer passed with separate Proton configs 3/4.

## 2026-05-13T20:10:00Z Session update

Implemented the upstream PR idea pass in slskdN style without copying upstream code. Current changes include group overlap validation, safe completed-download destination routing with migration, derived download batch summaries, named browser-local search filters, shift-range file selection, configured native Soulseek liked/disliked interest publishing, and Lidarr/Wishlist acquisition hardening.

Validation so far: focused backend unit tests passed (`36/36`), `dotnet build src/slskd/slskd.csproj -c Release --no-restore` passed, `cd src/web && npm run lint` passed, and `cd src/web && npm run build` passed.

Next steps: run repo lint/full backend tests after final formatting cleanup, then decide whether to deploy this build to kspls0 for live validation.

## 2026-05-13T19:58:55Z Session update

Integrated the other agent's mesh streaming work into main instead of treating it as discardable scratch. The slice adds mesh stream ticket/service/controller files, wires the services into core DI, and changes pod search stream actions to return local stream URLs for already-local content or short-lived mesh stream URLs for remote mesh content. Added focused unit coverage for mesh tickets/controller plus the updated SearchActions constructor path.

Validation: `dotnet build src/slskd/slskd.csproj --no-restore` passed with zero warnings, and focused backend unit tests passed (`36/36`) for mesh streams, peer streams, and SearchActions.

Next steps: commit and push this mesh streaming merge slice, then re-check branch cleanliness before deleting any obsolete branch refs.

## 2026-05-14T16:42:00Z Session update

Continued kspls0 log cleanup after the manual release build. Classified Soulseek `File read error` transfer rejections as expected peer denials, then reduced Lidarr wanted-sync HTTP status failures to concise one-line warnings instead of stack traces while keeping unexpected Lidarr exceptions fully logged.

Validation: focused classifier/Program path tests passed (`41/41`), focused Lidarr sync tests passed (`4/4`), `dotnet build src/slskd/slskd.csproj --no-restore` passed after rerunning serially to avoid a transient SDK file lock, and manual build `0.0.0-manual.20260514164010.60039cee8323` is running on kspls0 with `NRestarts=0`.

Next steps: keep watching PID-scoped kspls0 logs for fresh warning/error signatures. Current post-deploy sample from PID `614254` has no warnings, errors, exceptions, or fatal entries.

## 2026-05-15T21:18:36Z Session update

Added Docker optional heavyweight SongID tool installation support. The default
image now carries `install-optional-media-tools`, a root-only helper with
explicit profiles for distro prerequisites, Whisper/Demucs Python tooling, C2PA
via Cargo, Audfprint, and Panako jar download. Docker and SongID docs now show
post-start and derived-image workflows, and explain why UI feature toggles do
not auto-install heavyweight toolchains.

Validation: script syntax passed, focused `SongIdCapabilityReporterTests`
passed, packaging metadata validation passed, `git diff --check` passed, local
Docker build `slskdn:optional-tools-test` passed, container smoke confirmed the
installer, core media tools, QUIC library visibility, and setuid/setgid
stripping, and `./bin/lint` passed.

Next steps: push this packaging/docs slice, then cut a release tag only if
explicitly requested.

## 2026-05-15T22:25:53Z Session update

Completed the live Docker headless validation pass and deployed the fixed
manual all-tools image from revision `c39a604ac3`. The post-deploy crawl covered
25 top-level Web routes and 72 API probes with no route failures, browser
console errors, page errors, bad responses, or failed browser requests.

Current live logs are materially clean for the UI/API fixes: no fresh backend
errors, fatal entries, route ambiguity, API 404s, permission denials, or
read-only filesystem failures. The remaining item to burn down first is noisy
mesh-health warning output when mesh/DHT has no reachable healthy peers; the
other open follow-ups are documented in `memory-bank/tasks.md`.

## 2026-05-15T22:35:00Z Session update

Fixed the negative completed-transfer speed display found in the latest live
logs. This is ready to include in the next manual image/release pass; the live
container has not been rebuilt again for this last cosmetic log fix yet.

## 2026-05-15T22:48:00Z Session update

The live Docker host is now running the all-tools manual image from revision
`b2ebabc43e` after a verified tar reload. Docker health is healthy, restart
count is zero, optional tools are present, and the post-deploy crawl is clean
for routes and browser behavior.

Known remaining follow-ups are unchanged: admin-only debug/visualizer API
semantics, direct uncapped `/api/v0/searches`, noisy mesh-health warnings when
no mesh peers are reachable, Lidarr 500s, and the host unit bypassing the image
entrypoint so live `umask` remains `0022`.

## 2026-05-15T23:50:00Z Session update

The live Docker host is running the cached all-tools manual image from revision
`983466e9cf`. Docker health is healthy, restart count is zero, the optional
media/tooling stack is present, and authenticated headless checks confirmed the
Browse and Search routes render without stale asset failures.

Fresh logs revealed an unsafe auto-retry local HashDb candidate path: same-size
same-extension files could be treated as alternates even when their filenames
were unrelated. The fix now requires local HashDb retry alternates to have the
same leaf filename as the failed transfer, and ADR-0001 documents this gotcha.

Next steps: commit and push the HashDb auto-retry fix, then build/deploy a
manual image from current HEAD if we want this auto-retry safety patch live
before the next tagged release.

## 2026-05-16T00:05:00Z Session update

The current-HEAD all-tools manual image was deployed to the live Docker host and
reports `0.0.0-manual.20260515235056.cb9940d973`. Container health is healthy,
restart count is zero, optional tools are present, and Soulseek returned to
Healthy after startup reconnect.

The post-deploy crawl exposed that direct `/api/v0/searches` still timed out.
The cap was present, but the database still needed to sort a large search table
by `StartedAt`. A live `IDX_Searches_StartedAt` index was applied manually and
made `limit=1`, `limit=50`, and default search-list calls return in
milliseconds. Local code now has the matching EF model index and migration.

Next steps: validate, commit, push, and rebuild/deploy once more if we want the
search-index migration baked into the manual image before release.

## 2026-05-18T00:00:00Z Session update

Added the reusable post-release package-channel validation scaffold. The new
`packaging/smoke/package-smoke` driver installs from public channels, records
evidence JSON/JUnit/logs, checks requested-version reporting, and exposes
adapters for release archives, direct packages, containers, package managers,
and slskdN packaging metadata surfaces.

GitLab now has a tag-only `post_release_validate` stage after promote for
container, Ubuntu, Fedora, AUR, Snap, and metadata surfaces; GitHub has a
disabled `workflow_dispatch` workflow that reuses the same driver when the
project intentionally enables it.

Next steps: run the GitLab validation stage against the next release tag and
tighten delayed/manual channel `allow_failure` settings after observing real
channel propagation.

## 2026-05-20T22:44:00Z Session update

The live Docker host is now running manual image
`slskdn:0.0.0-manual.20260520223825.98f7c84fff0c`, built from the local rescue
cooldown and Wishlist/Search UX changes without creating a release tag. The
container reports the matching version, Docker health is healthy, restart count
is zero, and `/health` remains in the existing degraded operational state.

The rescue retry storm found in the earlier log sample is quiet after the
startup pass. A 150-second post-restart sample contained no `[RESCUE]`, warning,
error, or fatal log entries.

## 2026-05-20T23:05:00Z Session update

Implemented the next rescue/matching cleanup locally. Rescue activation now
returns a concrete outcome, allowing the detector to use different retry
cooldowns for missing recording IDs, no overlay peers, guardrail denials,
multi-source unavailability, and unexpected failures. Expected no-job rescue
outcomes no longer emit warning-level logs.

Auto-replace network alternatives now require plausible filename token overlap
before ranking, so same-extension and similar-size unrelated tracks are not
accepted as replacement candidates. This local patch has not been deployed to
the live Docker host yet.

## 2026-05-20T23:07:00Z Session update

The rescue/matching cleanup is now deployed to the live Docker host as
`slskdn:0.0.0-manual.20260520230151.febcda05dbee`. The container reports the
matching version, Docker health is healthy, restart count is zero, and `/health`
continues to report the existing degraded operational state.

Fresh post-restart logs are clean after the initial rescue trigger. The latest
90-second sample showed no rescue repeats and no warning, error, or fatal log
entries.

## 2026-06-16T20:57:24Z Session update

The first main release tag for the current live-validated build published the
GitHub release assets and most primary channels, but the overall tag workflow
failed because the omnibus testers Docker image could not compile SongRec:
`bindgen` could not find `libclang.so`. COPR also failed at upload with a
non-JSON API response, and Chocolatey failed after repeated 504 Gateway Timeout
responses; public checks did not show those downstream packages accepted the
271 version.

The actionable release-blocking Docker issue is fixed locally: the optional
media-tools installer now installs `libclang-dev`, packaging metadata validation
guards that dependency, and a full local all-tools Docker build against the
published 271 base image completed successfully. Smoke checks inside the image
found `songrec`, `c2patool`, `audfprint.py`, and `panako.jar`.

Next steps: finish repo validation, commit/push the omnibus fix, then create a
replacement main release tag. Treat COPR and Chocolatey as external publisher
failures unless a retry or service recovery succeeds.

## 2026-06-16T21:54:13Z Session update

Replacement release `build-main-2026061621-slskdn.272` is cut and the GitHub
tag workflow completed with overall `success`. Release artifacts, main Docker,
omnibus testers Docker, PPA, AUR, Nix metadata, Homebrew, and Discord
announcement succeeded. Artifact verification passed for
`build-main-2026061621-slskdn.272`, including SHA256 checks and the Linux x64
binary version check.

COPR and Chocolatey are the remaining downstream publication gaps. COPR failed
during upload with a non-JSON API response from `copr-cli`; Chocolatey failed
after five 504 Gateway Timeout responses, and the public feed did not list the
272 package at verification time.

Next steps: retry or repair COPR and Chocolatey publishing separately when
those services/credentials are ready. No code release blocker remains from the
live-log or omnibus Docker validation work.

## 2026-07-11T18:34:00Z Session update

Manual validation deploy completed. The live validation host now runs
`0.0.0-manual.20260711182800.34113e245`; service, container, VPN, and Soulseek
connectivity are healthy with zero restarts. Authenticated headless validation
passed the 7-test core suite and a 19-route application sweep with no page
errors or HTTP 5xx responses. Rapid navigation exposed client-aborted requests
being reported as server failures; the cancellation handling fix and regression
tests were committed and deployed, and the final post-test log scan was clean.
No release tag was created.

Next steps: continue operator testing on the manual build and monitor normal
workload logs; the prior service definition and image remain available for
rollback.
## Update 2026-07-15 01:00:00Z

- Current task: GitHub maintenance and dependency PR integration in progress.
- Last activity:
  - Confirmed no open CodeQL, Dependabot security, or secret-scanning alerts.
  - Repaired scheduled browse/policy E2E failures and the Servarr readiness API import.
  - Preserved production web/network identity separation while making the guarded E2E announce path explicit.
- Validation:
  - Passed focused share-announcement unit tests, Web build/lint, and concurrent browse/policy Playwright tests (`4/4`).
- Next steps:
  1. Run full repository tests and lint, then commit and push the baseline repair.
  2. Validate and integrate the open dependency PRs, then close the answered roadmap issue.
  3. Do not create a release/build tag without explicit user authorization.
## Update 2026-07-15 01:15:00Z

- Current task: GitHub security and dependency maintenance complete.
- Last activity:
  - Integrated Dependabot PRs #257, #263, and #264 with required NuGet direct-reference and analyzer compatibility corrections.
  - Confirmed zero npm/NuGet vulnerabilities and zero open GitHub security alerts.
- Validation:
  - Passed full backend tests (`4675/4675`), Web tests (`765` passed, `4` skipped), Web build/lint, repository lint, warning-free Release build, and concurrent browse/policy E2E (`4/4`).
- Next steps:
  1. No security, CodeQL, dependency PR, or roadmap-issue maintenance remains.
  2. No release/build tag was created.
## Update 2026-07-15 01:30:00Z

- Current task: GitHub/GitLab main reconciliation complete.
- Last activity:
  - Merged the duplicate GitLab libclang history without replacing newer main content.
  - Hardened Prometheus HELP/TYPE metadata parsing against malformed collector output.
- Validation:
  - Passed focused Prometheus parsing tests (`6/6`) and diff checks.
- Next steps:
  1. Push the unified main tip to GitHub and GitLab.
  2. No release/build tag was created.

## Update 2026-07-15 22:55:00Z

- Current task: CI remediation complete.
- Last activity:
  - Regenerated the API route inventory for the Streams share-ticket route.
  - Corrected E2E Web content placement to use isolated executable-relative directories.
- Validation:
  - Passed backend and Web production builds plus focused core-page Playwright coverage (`4/4`).
- Next steps:
  1. Push the CI fixes to `main` without creating a release/build tag.

## Update 2026-07-17 03:15:00Z

- Current task: fatal startup exit-status fix ready for draft PR.
- Last activity:
  - Changed unexpected startup termination to return process status `1` after logging the fatal exception.
  - Added focused regression coverage and documented gotcha `0z562`.
- Validation:
  - Passed the focused unit test and a live occupied-HTTP-port process check (`exit=1`).
- Next steps:
  1. Review and merge the draft PR.
  2. No release/build tag was created.
## Update 2026-07-31 00:04:00Z

- Current task: complete. First-class self-hosted relay mode is implemented,
  documented, validated, committed, and pushed to the fork `main` branch.
- Last activity:
  - Added the bounded WireGuard VPS companion, authenticated two-key status API,
    automatic public endpoint reporting, fail-closed handshake signal,
    connection/bandwidth controls, application status mapping, and System VPN
    relay diagnostics.
  - Added systemd/container packaging and a complete home/VPS WireGuard,
    security-boundary, rotation, and verification guide.
  - Fixed and documented cached-public-IP readiness gotcha `0z791` before full
    validation.
- Validation:
  - Full .NET passes `74` application, `4969` isolated unit, and `284`
    integration; the exact load-sensitive allocation test also passes alone.
  - Full Web passes `901` with `4` existing skips; production build passes.
  - Relay API lifecycle test, container build, packaging validation, repository
    lint, identity leak scan, and GitHub target gate pass.
- Next steps:
  1. Help the reporting user test a home/VPS deployment and capture provider-
     specific interface or firewall differences.
  2. Do not create a tag or release without explicit authorization.
## Update 2026-08-01 14:10:51Z

- Current task: complete. Clarify DHT and mesh terminology in the README and
  current documentation for tester-facing accuracy.
- Last activity:
  - Added `docs/DHT_MESH_ARCHITECTURE.md` as the canonical distinction between
    public BitTorrent DHT rendezvous, slskdN mesh-DHT metadata, mesh overlay
    control/data paths, and optional native Soulseek rendezvous.
  - Updated related guides, architecture/design documents, research notes,
    configuration/package comments, and privacy/feature references; removed
    the inaccurate user-agent discovery wording.
  - Preserved the separate concurrent runtime/defaults work and its existing
    dirty files.
- Next steps:
  1. No further documentation work is required for this request.
  2. The earlier runtime/defaults task still has its own pending full-suite
     validation and should be handled separately.
## Update 2026-08-01 14:17:50Z

- Final validation for the documentation task is complete: `./bin/lint` passed;
  `dotnet test` passed application `74/74` and unit `4977/4977`.
- Two integration tests failed in the concurrent overlay-instance slice because
  the runtime now rejects DHT-gated requests with `feature=Dht disabled` when
  the test does not explicitly enable DHT. This is outside the documentation
  task and remains part of the earlier runtime/defaults validation work.
## Update 2026-08-03 14:55:04Z

- Current task: complete. Lidarr Wanted/Missing sync now honors recognizable
  per-album quality-profile formats and reconciles partial albums at track
  level.
- Last activity:
  - Added Lidarr quality-profile and album-track API reads, per-entry Wishlist
    filters, durable album/track origin IDs, and an idempotent Wishlist schema
    migration.
  - Reconciled partial albums into one bounded Wishlist target per missing
    track, disabled stale album/track targets, capped each track item at one
    automatic enqueue, and claimed matching legacy album rows so old global
    filters do not remain active.
  - Added focused regressions and updated Lidarr/configuration documentation.
- Validation:
  - `dotnet test --no-restore`: application `74`, unit `4992`, integration `284`.
  - `./bin/lint` and `git diff --check` pass; application build is warning-free.
- Next steps:
  1. Tester can verify an MP3-only and partial-album Lidarr profile against a
     fresh sync and an existing legacy Wishlist row.
  2. Do not create a release tag unless explicitly requested.

## Update 2026-08-03 15:30:00Z

- Current task: lock in operator-independent mesh search behavior after tester
  reported zero direct results for Linkin Park/Meteora.
- Added regression coverage at the mesh RPC and response-merger boundaries and
  documented that Soulseek term suppression, incoming-request filters, and
  excluded phrases do not filter mesh results. No runtime behavior change was
  required because the existing pipeline already had this separation.
- Next steps:
  1. Run focused mesh/search tests, full `dotnet test`, and `./bin/lint`.
  2. Commit and push this post-release documentation/test update if validation
     remains clean; do not create another release tag without explicit request.

## Update 2026-08-03 16:25:30Z

- Current task: complete tester remediation for integration-save validation and
  downloads that resume old failed work after restart.
- Root causes confirmed: the Integrations editor wrote an empty required
  MusicBrainz user-agent into otherwise valid YAML; auto-replace retained failed
  rows while ignoring its configured retry budget; and download auto-retry
  reset its in-memory budget at every process restart.
- Implemented the fixes: omit/delete the empty MusicBrainz key; persist
  auto-replace cycle counts on transfers with an idempotent migration; carry
  request identity and retry history across auto-retry source changes; and
  enforce both retry budgets from persisted records. Added focused regressions,
  configuration docs, and the required gotchas `0z816`--`0z818`.
- Validation so far: frontend Integrations test `11 passed, 4 skipped`; focused
  AutoReplace tests `15/15`; download/database tests `52/52`.
- Next steps: run the full backend and lint gates, inspect the final diff,
  commit/push the implementation and documentation, and leave release tagging
  to an explicit follow-up because the prior stable tag predates these fixes.

## Update 2026-08-03 16:40:00Z

- Tester remediation is complete and published on `main`. The release gate
  passed the application suite (`74/74`), unit suite (`5001/5001`), release
  integration smoke suite (`40/40`), frontend checks, lint, and release smoke.
- Created and pushed stable tag `build-main-2026080316-slskdn.297` to the
  fork target `snapetech/slskdN`. GitHub `Build on Tag` run `30833134388` is
  queued and will publish the platform packages.
- Next steps: monitor the hosted tag build and inspect any package-channel
  failures, especially AUR, if the workflow reports one.

## Update 2026-08-03 18:54:14Z

- Current task: complete. The tester follow-up for bitrate-aware Wishlist and
  Lidarr behavior is implemented, documented, validated, committed, and pushed.
- Last activity:
  - Added `minbr:`/`minbitrate:` metadata filtering for live and persisted
    search files, Lidarr quality-profile bitrate mapping, and highest-known-
    bitrate auto-download ordering.
  - Added selected-item Wishlist bulk filter editing, including clearing an
    existing filter, and made the Lidarr manual import UI/API path independent
    of automatic-import gating and retry debounce while preserving safe-candidate
    checks and accurate result reporting.
  - Updated the README, Wishlist/Lidarr guides, configuration example, and
    Unreleased changelog; added backend and frontend regression coverage.
- Validation so far: focused backend `44/44`; focused Web `17/17`.
- Next steps: tester validation of an MP3-320 profile, bulk filter editing, and
  manual import reporting. Do not create another tag unless explicitly
  requested; the existing `.297` tag predates this follow-up.
## Update 2026-08-03 13:45:00Z

- Current task: complete. Finished the tester follow-up implementation for
  multi-format Wishlist/Lidarr quality handling.
- Last activity:
  - Replaced flattened Wishlist `OR` parsing with branch-local bitrate floors,
    added fail-closed unknown-metadata behavior, and made auto-download
    selection codec-aware, coverage-aware, and duplicate-track safe.
  - Propagated optional truthful bitrate metadata through mesh descriptors,
    DHT/IPLD, MBID search, and stored search results; removed the hard-coded
    320-kbps mesh default and fabricated duration.
  - Added atomic bulk filter updates and completed both Lidarr manual-import UI
    paths with tooltips, clear success/skipped counts, and explicit disabled
    reasons.
  - Recorded gotchas `0z822` through `0z824` in ADR-0001 and committed each
    documentation correction before continuing source changes.
- Validation so far: focused backend `63/63` and focused Web `11/11` pass.
- Next steps:
  1. Run full backend/Web tests, lint, release/remediation checks, and identity
     gates.
  2. Commit and push the implementation. Do not create a release tag unless
     the user explicitly requests this follow-up release.

## Update 2026-08-03 20:20:00Z

- Final implementation review found and fixed three multi-format ranking/parser
  edges: same-branch alternatives now rank by the candidate's actual extension,
  lossy quality names such as `OGG 24-bit` cannot turn bit depth into a
  bitrate floor, and explicit `Any`/`All` profiles override the fallback.
  Added gotchas `0z826` through `0z828` with focused regressions.
- Validation is complete: application `74/74`, unit `5035/5035`, integration
  `284/284`, Web `904` passed with `4` skipped, `./bin/lint`, Web lint (zero
  errors; four existing disabled-test warnings), target/identity/config gates,
  and diff checks all pass.
- The implementation and documentation are ready to commit and push. The
  existing stable `.297` release tag remains unchanged; no new tag is created
  in this follow-up.

## Update 2026-08-03 20:21:00Z

- Published the implementation and documentation to the verified
  `snapetech/slskdN` `main` branch. Refreshed the generated API inventory and
  active council candidate counts after the post-push remediation gate found
  their expected drift from the new route/source shapes.
- Final post-push remediation baseline, route inventory, active backlog,
  target, identity, remote-tip, and clean-worktree checks all pass.
- Next steps: none for this follow-up. The existing `.297` stable tag remains
  the latest release; a new tag/build requires an explicit release decision.
## Update 2026-08-04 14:39:46Z

- Current task: complete. Implemented the tester-requested bounded
  low-result Soulseek fallback for Wishlist/Lidarr searches.
- Exact queries run first; only searches with fewer than 10 peer responses and
  fewer than 10 files may try the first or second leading-term variant,
  sequentially and through the existing safety limiter. Manual,
  auto-replace, explicit query syntax, and mesh searches remain unchanged.
- Added regression coverage for direct SearchService execution, bridged Scene
  provider execution, candidate generation, search timeout copying, and
  synchronous launch failure preservation. Updated README, Wishlist/Lidarr
  guides, changelog, task list, progress log, and gotchas.
- Next steps:
  1. Run full backend/frontend validation and lint.
  2. Commit and push the implementation if validation remains clean.
  3. Cut a release only if the release action is still desired for this
     tester follow-up.

## Update 2026-08-04 14:59:21Z

- Current task: complete. The bounded Wishlist/Lidarr low-result fallback now
  preserves exact-first behavior, respects configured result caps, counts
  locked files consistently, and defers a low-result terminal state until all
  eligible retries finish. Mesh/Pod searches retain the raw original query.
- Validation: focused fallback/lifecycle suite `17/17`; full backend
  application `74/74`, unit `5052/5052`, integration `284/284`; `./bin/lint`;
  Web lint with zero errors and four existing disabled-test warnings; target,
  identity, diff, and active-backlog gates pass.
- Next steps:
  1. Commit and push the current implementation and documentation.
  2. Do not create a new build/release tag without explicit authorization for
     this follow-up.
## Update 2026-08-04 20:15:00Z

- Current task: complete. Fixed the reported Docker/Unraid startup loop caused
  by blank optional environment variables overriding Boolean configuration.
- Empty `SLSKD_*` values are now omitted by the custom environment provider;
  non-empty values still override YAML/defaults. Added focused regression tests,
  Docker/Unraid/configuration docs, and ADR-0001 gotchas `0z836` through `0z837`.
- Next steps:
  1. No release/tag is part of this bug-fix request unless separately
     authorized.
## Update 2026-08-04 21:30:00Z

- Current task: fix tester-reported auto-replace and Wishlist over-downloads
  before release.
- Last activity:
  - Excluded explicit cancelled transfer states from auto-replace and made the
    background cycle cancellable when the feature is disabled.
  - Tightened alternative filename matching, retained meaningful path context,
    and skipped ambiguous one-token searches.
  - Collapsed numeric duplicate suffixes in Wishlist track identity, bounded
    automatic peer-directory downloads at 50 unique tracks, and rechecked
    persisted Wishlist state before enqueueing.
  - Added regression coverage and updated docs/task/progress plus ADR-0001
    gotchas `0z839` through `0z842`.
- Validation:
  - Focused safety tests pass: `63`; Wishlist race tests pass: `40`.
  - Full repository gates still required before commit, push, and release.
- Next steps:
  1. Run full tests, lint, and diff review.
  2. Commit/push all repository changes.
  3. Create and verify the new build release tag only after the release gate.
## Update 2026-08-05 18:45:00Z

- Current task: fix live API-key SignalR authentication before publishing a
  patch release.
- Last activity:
  - Deployed release `2026080501-slskdn.302` to kspls0 and verified health,
    migration completion, and runtime version.
  - Ran headless route/link/control sweeps. Found API-key REST auth worked but
    SignalR hub query tokens returned 401, leaving the UI disconnected.
  - Fixed hub `access_token` API-key promotion, added regression tests,
    documentation, and ADR-0001 gotchas `0z843` through `0z845`.
  - Built/deployed temporary image `slskdn:live-signalr-fix-0.0.1.302` and
    validated all 24 routes, 143 links, SignalR negotiation, and safe controls.
- Validation:
  - Backend unit tests: 5082 passed.
  - Frontend tests: 904 passed, 4 skipped.
  - Lint and diff checks pass.
  - Post-fix kspls0 logs have no hub 401s or application fatal errors.
- Next steps:
  1. Commit/push the SignalR fix and cut the next stable release.
  2. Replace the temporary kspls0 image with the published patch image.

## Update 2026-08-05 19:05:00Z

- SignalR API-key fix committed/pushed and release gate passed.
- Stable tag `build-main-2026080512-slskdn.303` was created and pushed at
  commit `4b6920040`. Hosted Build on Tag run `31036765754` is still in
  progress; GitHub release and GHCR image are not available yet.
- kspls0 remains healthy on temporary image
  `slskdn:live-signalr-fix-0.0.1.302`, which contains the exact source fix and
  passed the live headless route/link/SignalR/control validation. Replace it
  with the published `303` image once the hosted build publishes GHCR assets.

## Update 2026-08-13 22:35:00Z

- Current task: completed the global outbound download exclusion feature.
- Implemented `filters.download.exclude` with a shared matcher, bounded
  validation, live option-change cancellation, structured API responses, and
  System > Policies editing. Covered normal, retry/resume, wishlist,
  auto-replace, search/pod, multi-source/swarm, probes, bridge, peer-preview,
  and filename-bearing VirtualSoulfind v2 transfers.
- Validation: production build passed; `dotnet test` passed with 5,091 unit,
  74 application, and 284 integration tests; `./bin/lint`, diff checks, and
  904 frontend tests (4 skipped) passed. `npm run lint` is blocked before
  analysis by the existing TypeScript 7 / typescript-eslint incompatibility.
- Next steps: create the explicitly requested stable release tag
  `build-main-2026081323-slskdn.304`; do not create additional tags.
## Update 2026-08-13 23:00:00Z

- Current task: complete the user-facing placement correction for global
  download exclusions.
- Last activity: added an always-visible **Download filters** control to the
  Downloads header, a modal editor with remote-configuration handling and
  backend-aligned validation, shared the field and YAML helpers with System >
  Policies, and updated user/admin documentation plus release notes.
- Validation so far: focused frontend tests and the production frontend build
  pass. The standalone frontend ESLint command remains blocked before source
  analysis by the existing TypeScript 7 / typescript-eslint parser mismatch.
- Next steps: run the full relevant test/release-note checks, commit and push
  the UI correction on `main`, and leave tag creation for an explicit release
  request.
## Update 2026-08-21 15:52:00Z

- Current task: finish the authorized stable release after closing the Web,
  Integrations, and API-versioning findings.
- API-versioning analyzer findings are fixed: Search and Transfers have
  `[ApiController]`, application/test registrations include `.AddMvc()`, and
  Swagger discovers version descriptions from the endpoint model.
- Recorded gotchas `0z883` and `0z884`; added the API release-note fragment and
  Unreleased changelog entry.
- Next steps: rerun lint and full tests, push the final commits, move shipped
  changelog bullets into the `2026082115-slskdn.316` section, and create the
  authorized stable tag.
## Update 2026-08-21 16:43:00Z

- Core release complete: `build-main-2026082115-slskdn.316` is tagged and
  published from the validated `main` tree. The hosted release gate, six
  platform archives, SHA256 verification, Linux payload/version checks, and
  CodeQL analysis all pass.
- The release workflow also completed main Docker, AUR, Nix metadata,
  Homebrew, COPR, Discord, and identity checks. Chocolatey failed only at its
  external `Pack and Push` step; PPA publication and the omnibus tester image
  are still running.
- The local checkout includes the generated stable metadata commit and is
  ready for the final documentation sync after the remaining package jobs
  close.
## Update 2026-08-21 16:54:00Z

- Final core-release checks remain green: the local checkout and `origin/main`
  are synchronized at `8a07fed97`, the published release has 13 assets, and
  artifact verification passed.
- The tag workflow's omnibus tester image finished successfully. The only
  active job is Launchpad PPA publication; Chocolatey failed in both the tag
  workflow and one guarded manual retry with HTTP 504 after five attempts.
- GitHub currently reports zero open PRs, Dependabot alerts, CodeQL alerts,
  and secret-scanning alerts. CodeQL and identity checks for the API fix and
  final main push are green.
- Next steps: leave the PPA publication poll running externally; retry
  Chocolatey only after its service recovers.

## Update 2026-08-24 16:24:43Z

- Current task: complete. Investigated a Caddy reverse-proxy login failure and
  confirmed it is an upstream transport configuration issue, not a slskdN
  runtime defect: Caddy treats an address-only `:5031` upstream as plaintext
  unless an HTTPS scheme/transport is configured.
- Added Caddy guidance recommending the normal TLS-termination path through
  slskd's HTTP port `5030`, plus the explicit port-`5031` TLS alternative and
  its self-signed-certificate warning. Added the required release-note
  fragment; no runtime code change was necessary.
- Next steps: none for this task. Do not create a release tag unless
  explicitly requested.
## Update 2026-08-25 15:51:54Z

- Current task: complete the proactive Admin Policies validation audit related
  to issue #314, then finish the open fork PR queue.
- Confirmed and fixed two related mismatches: loopback-only no-auth accepts an
  empty passthrough CIDR list, and empty webhook/script policy drafts must not
  invent names or serialize invalid configuration.
- Focused Admin Policies tests pass (`8/8`). Gotcha `0z888` is committed
  separately as required; release-note and Unreleased changelog updates are
  staged in the working tree with the implementation.
- Next steps: full Web/backend/lint/remediation validation, commit and push,
  then merge only all-green valid Dependabot PRs into `snapetech/slskdN/main`.

## Update 2026-08-25 19:22:58Z

- Current task: complete. The verified fork Dependabot queue is empty after
  merging PRs `#307`, `#309`, `#311`, `#312`, `#315`, and `#317` into
  `snapetech/slskdN/main`; local `main` was synchronized at `b070a7064` before
  this documentation update.
- All runnable hosted checks passed. PR `#317` needed one failed-job retry
  after a transient `Messaging.test.jsx` timeout; the retry passed. Windows
  Smoke remains queued because no runner matches its required labels.
- No release tag was created. The dependency-only merges did not require a
  new release-note fragment; existing release-note checks were skipped for
  these Dependabot PRs.
- Next steps: none for this queue. Do not create a release tag unless the user
  explicitly requests one.

## Update 2026-08-25 20:06:30Z

- Current task: complete for the stable release core. No dirty or untracked
  files were present when the release request began; the release-prep changelog
  commit `6d80f6978` was pushed before tagging.
- Pushed `build-main-2026082519-slskdn.317` at `6d80f6978`. The guarded local
  release gate passed, the hosted Build gate and all six platform archive jobs
  passed, and the GitHub Release `2026082519-slskdn.317` published 13 assets.
  `scripts/verify-release-artifacts.sh` passed checksums, version, VPN helper,
  and bundled Web marker validation.
- Discord, Homebrew, and AUR publication succeeded. Docker, COPR, Chocolatey,
  Nix, and PPA publication are still running asynchronously.
- Next steps: monitor the remaining downstream package jobs; do not create
  another release tag for this release.

## Update 2026-09-24 18:38:48Z

- Core release complete: `build-main-2026092418-slskdn.322` was cut from the
  validated implementation commit, and the GitHub Release published six
  platform archives plus support files. Hosted Release Gate and all six
  platform builds passed; `scripts/verify-release-artifacts.sh` passed
  checksum, required-asset, VPN helper, Web marker, and Linux version checks.
- The release workflow passed for COPR, Nix metadata, Homebrew, AUR,
  Chocolatey, and release announcements. Docker and Launchpad PPA publication
  were still running at this update. Nix pushed generated stable package
  metadata to `main`, and the release-finalization checkout includes it.
- GitHub reports no open issues and zero open CodeQL, Dependabot, or
  secret-scanning alerts. PRs #326 and #327 remain open because their React 19
  updates fail against the current Semantic UI React stack; keep React 18 until
  a compatible UI stack is validated. Windows Smoke remains unavailable
  because no repository runner matches its required labels.
- Next steps: check the two remaining package jobs; do not create another tag
  for this release. Track React 19 compatibility as separate follow-up work.

## Update 2026-09-26 03:19:40Z

- Current task: complete. PR #339 is merged to `main` at `efa3805a3`.
- Hosted Build and Test, E2E (including the new TypeScript check), CodeQL,
  package/scanning/performance/load checks, release-note validation, and
  identity checks passed. Windows Smoke remains unavailable because its
  matching runner is not online. No release tag was created.
- Cleanup: there were no stashes; the YunoHost export matches the package
  subtree on `main` and needs no merge; GitLab `main` contains no commits absent
  from GitHub `main`; the merged PR branch is deleted. React PRs #326/#327
  remain closed and unmerged, with React 19 as a compatibility follow-up.
- Next steps: await maintainers on YunoHost catalog PR #3627. No further work
  is required for this task.

## Update 2026-09-27 20:33:28Z

- Current task: player suite source hardening is implemented and pushed to the
  fork's `main` through `4bbb9f2c7`. This pass covered crossfade processing and
  repeat behavior, playback speed, native volume fallback, idle audio graph
  allocation, saved EQ and lyrics state, Media Session Play, and ordered
  listen-along host commands scoped to their pod channel.
- Validation: Web lint and production build, bundle budget, repository lint,
  release fragment preview, identity check, and whitespace check passed for the
  final batch. Automated tests and interactive playback checks were not run in
  this continuation. No release tag was created.
- Next steps: inspect real audio playback on desktop and mobile, including
  listen-along reconnect, as tracked in `memory-bank/tasks.md`. This source
  review and build validation do not establish audible or visual parity with
  desktop media players.

## Update 2026-09-27 20:43:35Z

- Current task: correct browser output selection at the Web Audio graph boundary.
  Source and documentation are updated locally; validation and push remain.
- Next steps: run Web/repository lint and build checks, validate the release
  fragment, preview the release range, and push to the verified fork. Continue
  reviewing player persistence and lifecycle afterward.

## Update 2026-09-27 20:48:37Z

- Completed Web Audio output routing and permission-based speaker discovery.
  Web lint, production build, bundle budget, repository lint, whitespace, and
  local identity checks passed. Release preview and fork push remain.
- Next steps: preview the release range, push to the verified fork, then keep
  auditing player persistence and lifecycle.

## Update 2026-09-27 20:53:52Z

- Current task: finish the native playback resource pass. Source changes and
  gotchas 0z1001 through 0z1005 are local. Validation, release fragment,
  range preview, and push remain.
- Next steps: complete repository gates and push to the verified fork, then
  continue player lifecycle review.

## Update 2026-09-27 20:56:54Z

- Native playback resource pass is implemented. Web lint, production build,
  bundle budget, repository lint, whitespace, and local identity checks pass.
  The append-only release fragment is ready for range preview and push.
- Next steps: push to the verified fork and continue the source audit; real
  desktop and mobile audio behavior still needs interactive observation.

## Update 2026-09-27 20:58:18Z

- Current task: remove expired radio tickets from player session restoration.
  Source, docs, gotcha 0z1006, and a release fragment are in progress.
- Next steps: run the repository gates, preview, and push to the verified fork.

## Update 2026-09-27 20:59:24Z

- Expired radio ticket session fix is implemented. Web lint, production build,
  bundle budget, repository lint, whitespace, and local identity checks passed.
  Release preview and fork push remain.
- Next steps: push this batch, then continue auditing queue and player state.

## Update 2026-09-27 21:00:31Z

- Current task: prevent Save queue from writing expiring radio streams into
  Collection playlists. Source, docs, gotcha 0z1007, and release fragment are
  local; validation and push remain.
- Next steps: complete repository gates and push to the verified fork.

## Update 2026-09-27 21:01:36Z

- Save queue filtering is implemented. Web lint, production build, bundle
  budget, repository lint, whitespace, and local identity checks passed.
  Release preview and fork push remain.
- Next steps: push this batch, then continue reviewing queue edge cases.

## Update 2026-09-27 21:02:49Z

- Current task: migrate the old analyzer default in browser storage so the
  native playback resource reduction reaches existing installations. Source,
  docs, and gotcha 0z1008 are local; validation and release fragment remain.
- Next steps: validate the migration, preview release notes, and push.

## Update 2026-09-27 21:03:56Z

- Analyzer preference migration is implemented. Web lint, production build,
  bundle budget, repository lint, whitespace, and local identity checks passed.
  Release preview and fork push remain.
- Next steps: push this batch and continue reviewing the player state model.

## Update 2026-09-27 21:24:54Z

- Current task: finish source ownership and pending transport hardening for the
  player. Source and gotchas 0z1009 through 0z1015 are local; lint, build,
  release fragment, range preview, and push remain.
- Next steps: complete repository gates and push to the verified fork, then
  continue reviewing crossfade and queue transitions.

## Update 2026-09-27 21:26:24Z

- Source ownership and pending transport changes are implemented. Web lint,
  production build, bundle budget, repository lint, whitespace, and local
  identity checks passed. Release preview and fork push remain.
- Next steps: push this batch, then inspect remaining crossfade transition
  failure paths and keep real audio validation on the task ledger.

## Update 2026-09-27 21:27:51Z

- Current task: harden batched same-URL player source selection. Source, docs,
  and gotcha 0z1016 are local; validation and append-only release fragment
  remain.
- Next steps: run repository gates, preview the release range, and push.

## Update 2026-09-27 21:28:58Z

- Batched same-URL source ownership is implemented. Web lint, production
  build, bundle budget, repository lint, whitespace, and local identity
  checks passed. Release preview and fork push remain.
- Next steps: push this batch, then continue static source review while real
  desktop and mobile playback observation remains on the task ledger.

## Update 2026-09-27 21:30:51Z

- Current task: align listen-along Pause with the player's pending transport
  state. Source, docs, and gotcha 0z1017 are local; validation and release
  fragment remain.
- Next steps: complete repository gates, preview, and push to the fork.

## Update 2026-09-27 21:31:59Z

- Listen-along Pause routing is implemented. Web lint, production build,
  bundle budget, repository lint, whitespace, and local identity checks
  passed. Release preview and fork push remain.
- Next steps: push and continue source review of room and queue transitions.

## Update 2026-09-27 21:32:53Z

- Current player source and listen-along Pause hardening is committed and
  pushed to the fork's `main` through `239c42a5f`. The working tree is clean
  and synchronized. Source review found no further high-confidence defect in
  the inspected transition paths.
- Next steps: the P1 real-audio desktop and mobile review in `memory-bank/tasks.md`
  remains necessary to establish audible behavior, device switching, room
  reconnect, and layout quality. No release tag was created.
## Update 2026-09-27 22:23:50Z

- Current task: player selection audio boundary fixed locally. The previous
  stream now stops immediately when the next track cannot crossfade, including
  a selected paused room track. Validation and release fragment are complete;
  range preview, commit, and push remain.
- Next steps: push to the verified fork, then perform the tracked real-audio
  desktop and mobile review when authorized. No release tag is authorized.
## Update 2026-09-27 22:27:07Z

- Current task: the previous track-selection audio fix is pushed through
  `08743153e`. Listen-along reconnect replay prevention is implemented
  locally with a new release fragment and gotcha 0z1019.
- Next steps: run static validation and release preview, commit and push the
  reconnect fix, then continue the player review. Real-audio desktop/mobile
  inspection remains P1; no release tag is authorized.
## Update 2026-09-27 22:29:02Z

- Current task: two further player source fixes are committed and pushed to
  the verified fork through `c51054386`; the working tree is clean and synced.
  The source pass found no further high-confidence transport defect.
- Next steps: inspect the overhauled player with real audio on desktop and
  mobile, as tracked in `memory-bank/tasks.md`. Static lint/build checks do not
  establish audible behavior or layout quality. No release tag was created.
## Update 2026-09-27 22:32:22Z

- Current task: queue dialog playlist-load cancellation is implemented locally
  with a new release fragment and gotchas 0z1020/0z1021 committed separately.
- Next steps: run static checks, preview release notes, commit and push to the
  verified fork. Interactive real-audio browser inspection remains open; no
  release tag is authorized.
## Update 2026-09-27 22:34:45Z

- Current task: queue playlist-load cancellation is pushed through `3f05f7be5`.
  Listening Stats import file-read ordering is implemented locally with a new
  release fragment and gotcha 0z1022 committed separately.
- Next steps: validate, commit, and push to the verified fork. The tracked
  desktop/mobile real-audio inspection remains open; no release tag is
  authorized.
## Update 2026-09-27 22:36:10Z

- Current task: queue playlist-load and Listening Stats file-read races are
  committed and pushed to the verified fork through `3662abb47`. The source
  pass found no further high-confidence async playback mutation in the
  remaining player dialogs.
- Next steps: the P1 real-audio desktop/mobile inspection in
  `memory-bank/tasks.md` remains open. No release tag was created.
## Update 2026-09-27 22:42:48Z

- Current task: player Collection picker keyboard access, Listening Stats
  range help, and picker-close request invalidation are implemented locally.
  Gotchas 0z1023 and 0z1024 are committed separately; two new release-note
  fragments are ready.
- Next steps: run static checks, preview the release range, commit and push to
  the verified fork. Desktop/mobile real-audio inspection remains P1; no
  release tag is authorized.
## Update 2026-09-27 22:44:39Z

- Current task: player Collection picker and Listening Stats control polish is
  committed and pushed to the verified fork through `46e434934`. The working
  tree is clean and synchronized. The final source pass found no further
  high-confidence keyboard or focus defect in the inspected transport.
- Next steps: perform the P1 desktop/mobile real-audio inspection tracked in
  `memory-bank/tasks.md`. Static checks do not establish audible behavior or
  layout quality. No release tag was created.
## Update 2026-09-27 22:47:53Z

- Current task: saved-playlist repeat support and per-occurrence queue removal
  are implemented locally with a new release fragment and gotcha 0z1025
  committed separately.
- Next steps: run static checks, preview release notes, commit and push to the
  verified fork. Interactive real-audio browser inspection remains P1; no
  release tag is authorized.
## Update 2026-09-27 22:49:43Z

- Current task: repeated-track playlist queue behavior is committed and pushed
  to the verified fork through `34d8eb907`. Collection storage permits
  repeated content IDs and returns items in ordinal order, so the player fix
  covers saved playlists end to end. The working tree is clean and synced.
- Next steps: perform the P1 desktop/mobile real-audio inspection in
  `memory-bank/tasks.md`. No release tag was created.

## Player failure recovery — 2026-09-27T23:15:16Z

Implemented source setup retry and pending playback Pause. Failed decode setup retains its requested seek target; media errors reload native playback or restart decoded playback at its timeline position. Failure state clears on track changes and Stop. Web lint, production build, bundle budget, repository lint, whitespace and identity checks passed. Commit and push are the remaining completion steps. Real-audio desktop/mobile P1 remains open; no release tag requested.

Explicit native server retries now renew the two-minute stream ticket through the cancellable source effect, preserving position and pending Pause intent.

## Player recovery completion — 2026-09-27T23:17:29Z

Committed and pushed `15e3f7159` to fork `main` with both gotcha records. Release-note preview passed; tree was clean and synced after push. Source recovery batch complete. Next Steps: continue player review; real-audio desktop/mobile P1 remains open. No automated tests, interactive playback checks, or release tags in this batch.

## Player pending transport lifecycle — 2026-09-27T23:27:34Z

Current task: pending seek/remount intent and Picture-in-Picture fixes, with focused regression coverage. Next Steps: finish checks, release preview, commit/push; continue runtime desktop/mobile and performance completion audit. Full player goal remains active.

## Player lifecycle completion — 2026-09-27T23:30:37Z

Pushed `25a058f3f` to fork `main`. Final full Web rerun: 959/959 tests across 164 files; eight new regression cases cover pending seeks, Pause, remount, source retry, ticket renewal, Media Session clear, and Picture-in-Picture lifecycle/error handling. Web/repository lint, build, bundle budget, release preview, whitespace and identity checks passed. Source batch complete; overall player goal remains active. Next Steps: establish isolated real-browser playback evidence for desktop/mobile layouts, native/decoded audio, crossfade, outputs, session/playlist workflows and idle resource use. In-app browser execution tool is unavailable; evaluate supported browser fallback. No release tag created.

## Player playlists, recovery and browser controls — 2026-09-28 00:44:55Z

Current task: complete and push the verified playlist/session/Media Session batch. Twelve real-browser workflows and 969 Web regressions pass; backend solution and lint/build gates pass. Final browser rerun includes all Chromium-process CPU recording. Separate gotcha commits document every reproduced fix.

Next Steps: finish release preview and push this batch to the verified fork, then continue output routing, listen-along reconnect/radio, actual Picture-in-Picture, analyzer idle behavior, total-process memory and physical mobile coverage. The broader player overhaul remains active; no release tag or deployment is authorized.

### Final runtime evidence — 2026-09-28 00:45:16Z

Final browser rerun: 12/12 workflows pass. Chromium CPU sample across five surviving processes: 2.80% of one core playing and 4.00% paused over five seconds each. One process exited during the playing interval, so its CPU delta is excluded; the paused sample retained all five processes. Renderer work was 0.50% / 0.86%, JS heap 10.32 / 9.36 MiB, and native playback created zero AudioContexts. These short headless samples do not establish physical-device behavior or total-process memory. Investigate longer idle measurements in the remaining resource audit.

## Player batch pushed — 2026-09-28 00:45:49Z

Source batch `f5930b2fa` and all separate gotcha records are pushed to fork main. Final release preview includes both new fragments; identity and whitespace gates pass. Completed batch is cleared. The full player goal remains active. Next Steps: longer idle/resource sampling, analyzer and actual Picture-in-Picture runtime coverage, output routing and listen-along/radio recovery. Physical-device checks and total-process memory remain unverified. No release tag was created.

## Player idle work and floating windows — 2026-09-28 01:00:07Z

Current task: finish and push Stop/idle Web Audio/crossfade cleanup, real Picture-in-Picture coverage, output-switch ordering and expanded CPU/memory records. Web tests and backend solution pass; final browser rerun and lint are in progress. Each reproduced defect has a separate immediate gotcha commit.

Next Steps: verify final runtime artifacts, release preview, commit/push to the fork, then continue listen-along reconnect/radio, physical mobile/output checks and sustained-session resource measurement. Full player scope remains active.

### Final player runtime audit — 2026-09-28 01:01:40Z

Final build passes all 15 browser workflows and 972 Web tests. Repository lint and all backend tests pass. `docs/dev/player-quality-audit.md` consolidates evidence and remaining completion work. Native resource sample: 2.80% of one core playing / 2.50% paused; Linux PSS 300.44 MiB idle, 315.18 MiB playing and 309.18 MiB paused across five processes, with no unavailable memory readings. Idle CPU excludes one exited process. These are headless application/browser totals, not player-only or physical-device measurements. Source batch is ready for release preview and commit/push; overall goal remains active.

## Player batch push and release metadata correction — 2026-09-28 01:03:13Z

Source `a669f1a2a` is pushed with 15 real-browser workflows, 972 Web tests and all backend/build/lint gates passing. Release preview rejected an unsupported contributors audience, and the shell continued to push after that failure. The unshipped fragment audience is corrected to users; gotcha 0z1059 records schema and command-ordering prevention. The full original-base release preview must pass before the corrective push. No release or tag was created.

Completed implementation batch is cleared. Next Steps: continue the open rows in `docs/dev/player-quality-audit.md`: listen-along/radio runtime recovery, browser/format coverage, physical mobile/output/window behavior, sustained-session resources and accessibility. Overall goal remains active.

## Player listening recovery and listed radio — 2026-09-28 01:19:22Z

Implemented retry and pending/error feedback for initial hub failure, exhausted/closed connections, failed rejoin and state refresh; disposed callbacks cannot join stale rooms. Added a reachable listed-radio picker with manual refresh and capability labels. Controlled HTTP audio verifies stream failure/retry and no temporary session restore; radio failures no longer probe local decoding.

Evidence: 16 browser workflows, 982 Web tests across 165 files; backend 74 smoke, 5,185 unit, 284 integration passed. Final label/tooltip build and lint gates are being completed before commit/push. Separate gotchas record every fix and test harness correction.

Open priority work: remote directory announcements carry relative stream paths, while radio endpoints look up in-process party state and locally signed tickets. Remote routing is not implemented by those paths. Repair through existing mesh transport with manual/permission-scoped streaming and isolated host tests; then verify dual-participant listen-along reconnect, remaining browser/format, physical and sustained-resource work in `docs/dev/player-quality-audit.md`. Overall goal stays active; no tag/deployment authorized.

### Final listening batch gates — 2026-09-28 01:22:02Z

Latest build: 16/16 browser workflows, 982/982 Web tests across 165 files, backend 74 smoke / 5,185 unit / 284 integration, all lint/build/bundle/build-output/identity/whitespace checks pass. The controlled radio case verifies zero local playback-info probes after failure, two explicit directory requests and no restored temporary stream. Source is ready to commit/push. Next task remains real remote-host routing and dual-participant recovery, not another controlled-stream-only check.

## Listening batch pushed — 2026-09-28 01:22:37Z

`4e4d1ab34` and its separate gotcha records are pushed to fork main. Full-range release preview passes with both fragments; the tree was clean and synced after the source push. Current implementation batch is cleared. Next Steps: repair the open remote-radio routing/ticket boundary through established mesh streaming and verify isolated host/room recovery. Overall player goal remains active; no release tag was created.

## Mesh playback transport prerequisites — 2026-09-28

Current task: finish validation and push mesh preview tail, EOF and error propagation fixes. The real host range handler, fetcher and reader pass controlled RPC tests; no remote radio gateway has been implemented in this batch.

Next Steps: add host-scoped listed-radio transport with active permission/content validation and separate transport identity, verify isolated hosts and dual-participant recovery, then continue remaining rows in the player quality audit. Full player goal remains active; no release tag or deployment is authorized.

### Mesh transport final gates — 2026-09-28

All 26 focused regressions pass, including controlled RPC through the real host range handler, fetcher and reader. Final-source unit rerun: 5,198 passed; solution smoke: 74 passed; integration: 284 passed. Repository lint, whitespace and local-identity checks pass. Remote listed-radio routing remains open.


## Host-scoped radio implementation — 2026-09-28 02:04 UTC

Current task: finish the live integration gate, preview the exact release range,
commit and push the validated radio batch. Source now routes by actual overlay
username and checks host permission on every bounded read, with fresh local
tickets and single-range playback. Final Web/browser/unit/smoke gates pass.

Next Steps: sustained two-backend browser radio including seek and capability
expiry, dual-participant room recovery, then remaining format/browser,
accessibility, physical-device and sustained-resource rows in the player audit.
The full player goal remains active; no release tag or deployment is authorized.

## Final radio implementation gates — 2026-09-28 02:07 UTC

Final source passes 5,215 unit, 74 smoke and 284 integration tests; 986 Web
tests and 16 browser workflows pass. Real loopback TLS covers production
server/connector/client delivery and revocation. Repository/Web lint,
Release/frontend builds, bundle/output, CSRF/anonymous-endpoint, whitespace
and identity checks pass.

Completed implementation batch is cleared. Next Steps: verify sustained
two-backend browser radio, HTTP seek and capability expiry, dual-participant
room recovery, and remaining player audit rows. The full goal remains active;
no release tag or deployment was created.

## Connected radio runtime validation — 2026-09-28

Current task: finish real two-backend browser seek/recovery and validation of mesh DHT bootstrap, radio lease handoff and pod membership authorization. The isolated nodes use loopback-only rendezvous with no public bootstrap. Initial production playback and cross-node directory lookup are verified; interior seek rerun is pending after a reproduced 429.

Next Steps: resolve runtime findings, run final solution/lint/browser/release gates and commit/push; then continue expiry, source replacement, participant recovery and remaining player audit requirements. Overall goal stays active; no tag/deployment.

## Connected radio final gates — 2026-09-28

Final source passes 5,224 unit, 74 smoke and 284 integration tests; 986 Web
tests and 17 browser workflows pass. Repository/Web lint, Release build, CSRF,
anonymous endpoint, whitespace and identity checks pass. The real two-node
browser case verifies remote directory discovery and decoded seek progression
with two successful byte ranges, without intercepted discovery or playback.

Completed source batch is cleared after commit/push. Next Steps: expiry/renewal,
reciprocal upload accounting and repeated admissions, source replacement, room
reconnect/revocation and the remaining player quality audit. Overall goal stays
active; no release tag or deployment is authorized.

## Radio accounting and recovery validated — 2026-09-28

Completed TLS payload accounting, explicit buffering retry, first-read failure
503, bounded manual directory refresh, withdrawal pruning and DHT receipt
ordering. Real two-node Chromium verifies decoded seek, reciprocal counters,
permission revocation and changed directory capability. All 5,233 unit / 74
smoke / 284 integration / 989 Web / 17 browser tests and lint/build/security
gates pass. Separate immediate gotcha commits record each reproduced defect.

Next Steps: commit/push this verified batch, then audit host identity casing,
bidirectional service routing, expiry renewal and live participant recovery.
The full player goal remains active; no tag or deployment is authorized.

## Next player lifecycle coverage — 2026-09-28

- Verify elapsed local ticket expiry followed by explicit renewal, separately
  from already covered expired-token denial. Fresh tickets still evaluate
  fairness; do not disable policy to manufacture successful renewal.
- Verify long snapshots against the fifteen-minute host capability lifetime;
  the current manual publication does not establish background renewal.
- Verify two active room participants against actual SignalR disconnect/rejoin
  and membership revocation after a subscription already joined. Joining is
  authorized; continuing fan-out after revocation remains unverified.
- Continue sustained resource, format/browser and keyboard/assistive coverage
  in the player quality audit. Overall goal remains active.

## Player transport identities final gates — 2026-09-28

Completed mixed-case host and peer limits, existing inbound service routing and
bounded discovery, and signed-store transport addresses. Negative regressions
failed before fixes; all 34 focused tests now pass. Production TLS verifies
reverse radio delivery, empty-table inbound bootstrap, ten held mixed-case
calls and reservation release. Two-backend Chromium verifies reverse directory
publication over the original connection.

Final gates: 5,234 unit, 74 smoke, 284 integration and 17 browser workflows pass.
Repository/Web lint, Release build, bundle/output, CSRF, anonymous endpoints,
identity and whitespace pass. Web implementation is unchanged from its 989-test
validated build. Completed batch is ready for commit/push with a new release
fragment; no tag or deployment.

Next Steps: elapsed renewal and fairness feedback; real room participant
disconnect/rejoin and continuous membership authorization; then sustained
resources, browser/format, accessibility and physical-device coverage. Inspect
remote message reception before claiming cross-node room state propagation.
The complete player goal remains active.

## Room subscription lifecycle validation — 2026-09-28

Implemented bounded live subscription tracking and delivery-time membership
checks, explicit leave/disconnect cleanup and access-revoked feedback. Web
revocation ordering now covers queued events and in-flight initial/reconnect
joins. ADR-0015 records the architecture and concurrency limits.

Real two-client Long Polling validates same-node publication, leave/rejoin,
explicit disconnect/snapshot recovery and live ban. Combined runtime suite:
18 passed (17 Chromium plus one actual-client case); 992 Web, 5,238 final unit
and 74 smoke pass. Final integration process is still live; lint/build and
security/bundle/output/identity/whitespace gates pass. Each defect/fixture
correction has a separate immediate gotcha commit.

Next Steps: finish integration, exact-range release preview and commit/push;
then elapsed ticket/capability renewal and useful fairness feedback, automatic
transport recovery, browser follow behavior and cross-node room state. Keep
remaining resource, browser/format, accessibility and physical-device audit
requirements open. The full player goal remains active; no release/tag/deploy.

## Room subscription final gates — 2026-09-28

Final source passes 5,238 unit, 74 smoke and 284 integration tests, 992 Web tests
and 18 runtime cases (17 Chromium workflows plus two-client SignalR). All
lint/build/bundle/output/endpoint/identity/whitespace gates pass. The live case
proves same-node membership revocation and explicit reconnect/snapshot recovery;
automatic transport and cross-node room propagation remain unverified.

Completed implementation batch is cleared after commit/push. Next Steps:
elapsed radio renewal and fairness feedback, concurrent room publication
ordering, automatic transport recovery and authenticated distributed state
delivery; continue remaining player quality audit rows. Overall goal remains
active. No release tag or deployment is authorized.

## Player publication and radio reliability final gates — 2026-09-28

Complete publication is ordered per room with bounded pending work and overload
feedback. Fresh remote radio acquisition explains fairness before playback,
while host permission priority and stream admission remain enforced. Retained
browser fixture directories now resolve consistently before node startup.

Final source passes 5,244 unit, 74 smoke and 284 integration tests; 996 Web
tests across 165 files; 19 runtime cases (18 Chromium plus two-client SignalR).
The runtime suite includes actual elapsed local ticket expiry and successful
manual reselection. Repository/Web lint, Release/frontend builds, bundle/output,
endpoint, identity and whitespace gates pass. The initial intermittent reverse
directory failure remains an explicit follow-up despite the clean final run and
four diagnostic passes.

Completed implementation batch is cleared. Next Steps: validate room existence
and storage outcomes; implement authenticated cross-node room state application;
verify automatic recovery, remote and long host-capability renewal; continue
browser/format, sustained resource, accessibility and physical-device audit.
The full player goal remains active; no tag or deployment is authorized.

## Player room integrity and mesh quota validation — 2026-09-28

Missing rooms and rejected writes now fail before visible publication effects;
failed Play/Stop retains prior state and exposes useful retry feedback. SQLite
accepts only equivalent timestamp duplicates and preserves signature versions.
Real TLS proves received-frame quota permits ten frames and rejects eleven;
pending idle reads no longer consume quota. Each reproduced defect has an
immediate separate gotcha record. Runtime fixtures use actual unlisted rooms
and verify storage acceptance.

Final gates: 5,256 unit / 74 smoke / 284 integration; 998 Web tests in 165 files;
19 runtime checks (18 Chromium plus actual two-client SignalR). Repository/Web
lint, Release/frontend builds, bundle/output, controller/fetch CSRF, anonymous
endpoint, identity and whitespace pass. The final bidirectional radio check
passes; the earlier intermittent reverse-directory failure remains unexplained.

This implementation batch is complete after commit/push. Next Steps: repair
mesh pod admission roles and private/approval/read authorization with negative
proof before authenticated distributed room state; verify automatic recovery,
remote and long host-capability renewal, sustained resources, browser/format,
accessibility and physical-device workflows. Full goal remains active. No tag
or deployment is authorized.

## Remote room permission repair final gates — 2026-09-28

Mesh pod calls require transport identity, fresh joins grant member only,
private/approval admission requires existing membership, and approved roles and
keys are retained. Active membership protects private metadata, history/posting
and stream history. In-memory and SQLite services preserve banned records on
leave. Twenty-three adapter failures and two direct banned-leave failures were
reproduced before repair; ordinary active leave/rejoin and real-service adapter
checks remain successful. Separate gotchas record defects and style/doc fixes.

Final source: 5,292 unit / 74 smoke / 284 integration pass; repository lint and
Release build pass without new style warnings. Web lint and endpoint/identity/
whitespace gates pass. The unchanged Web source retains 998 full-suite tests
and frontend/bundle/output validation from the preceding batch. The updated
actual two-client runtime passes: banned leave/rejoin cannot restore access,
and the other participant retains delivery. Prior batch's 19-case runtime
evidence is retained with its tested scope; cross-node state is still absent.

This batch is complete after commit/push and exact-range release preview.
Next Steps: two actual authenticated mesh endpoint permission calls; remote
state application with current membership, ordering and no republishing loop;
automatic recovery and browser follow, remote/long capability renewal, retained
reverse-directory diagnostics, sustained resources, format/browser, accessibility
and physical-device workflows. The full player goal remains active. No tag
or deployment is authorized.

## Routed room follow and recovery — 2026-09-28

Listen-along controls now appear on the actual Messaging V2 pod-channel routes,
with direct messages and Soulseek rooms excluded. Compact and expanded Follow
buttons expose pressed state; directory and mesh-streaming opt-ins do likewise.
Mobile controls have 44-pixel minimum targets and supported visible glyphs.
Paused snapshots align to within an explicit 50-millisecond tolerance instead
of retaining the playing drift allowance.

A real Chromium workflow verifies local audio progress, Pause and Seek, a held
SignalR negotiation outage, automatic rejoin plus fresh snapshot, keyboard
follow changes and Stop. It checks 320/390-pixel controls and screenshots.
The actual two-client subscription case also passes. Two real TLS endpoints
verify pod identity, private admission, approved membership, revocation and ban
retention in both call directions. The messaging collaborator is a spy, so that
test establishes dispatch permissions, not signed message persistence.

Offline browser fixtures now explicitly disable DHT; radio mesh fixtures keep
LAN-only discovery with no public bootstrap routers. Prior no_connect isolation
claims were wrong: retained startup logs proved public DHT activity. Generated
configuration and actual startup logs are now asserted by the browser case.

Retained radio logs connect the failed reverse-directory lookup to a message-rate
disconnect. The exact burst sequence and production pacing repair remain open;
the interrupted combined runtime run is not a passing gate. Keep the inbound
quota intact when repairing legitimate outgoing traffic. Confidence is high for
the reproduced UI, pause, isolation and permission boundaries, and moderate for
the radio failure explanation until a focused reproduction proves its sequence.

Remaining work includes player-owned follow continuity across navigation,
host playback-event publication, authenticated cross-node state application,
remote/long capability renewal, sustained resource and browser/format/device
validation. This batch does not establish those requirements.

Current validation: 1,005 Web tests and targeted real browser follow/recovery pass; the actual two-client room case also passes. Full backend and repository lint subsequently passed, as recorded below. Next Steps: outgoing mesh burst repair, then shared follow ownership and cross-node application. Full goal remains active; no tag or deployment is authorized.

### Additional LAN-only boundary finding — 2026-09-28

Retained radio-node startup logs report LanOnly=true, then dozens of DHT nodes
and public peer discovery. The current offline fixture disables DHT entirely
and passes; explicit LAN-only settings alone do not prove radio isolation.
Further radio runtime runs remain stopped until the installed engine's bootstrap
boundary is repaired and directly verified. This may also contribute unrelated
traffic to the observed message-rate disconnect. Confidence is high for the
recorded public discovery and unknown for its precise dependency-level cause.

### Routed room final gates — 2026-09-28

Final source passes 5,293 unit / 74 smoke / 284 integration tests, 1,005 Web
tests across 165 files, and 18 runtime cases: 16 ordinary player cases, one
routed browser follow/recovery workflow and one actual two-client room case.
Repository/Web lint, frontend build, bundle/output, controller/fetch CSRF,
anonymous endpoint, identity and whitespace gates pass. Mobile screenshots
were inspected at 320 and 390 pixels. Radio cases are excluded from this gate
because LAN-only discovery requires repair; the interrupted combined run is
not counted. The previous Release executable has unchanged production C#.

This implementation batch is complete after commit/push and exact-range release
preview. Next Steps: repair LAN-only DHT bootstrap, preserve mesh quota while
pacing legitimate bursts, then follow ownership across navigation and distributed
state delivery. Full player goal remains active. No tag or deployment is authorized.

## LAN-only radio isolation and diagnostics — 2026-09-28

Decompiling the exact installed MonoTorrent assembly established the leak's
cause: its initialization replaces an empty router list with three public
bootstrap defaults and caches bootstrap nodes statically. LAN-only now skips
constructing/starting the public engine and saved public node tables. Shared
UDP overlay/QUIC routing is initialized independently when configured; known
peer transport and connection maintenance remain available. Explicit public
announce/discovery requests and DHT peer callbacks honor the same boundary.
Ordinary public-mode defaults remain unchanged. ADR-0016 records this decision.

A negative lifecycle regression held overlay startup through Stop and reproduced
a stale completed-start marker. Cancellation is rechecked and startup/beacon
state is cleared after awaiting initialization. Five LAN-only regressions cover
engine absence, shared listener initialization, peer callback rejection,
idempotent start and stop during initialization. The focused suite passes 37.

The full-instance integration runner also configured public routers for local
workflows. It now uses LAN-only rendezvous and no bootstrap routers. All 5,298
unit / 74 smoke / 284 integration tests pass with that configuration. Real
radio playback, seeking, permission revocation, reverse-directory delivery and
elapsed ticket expiry/manual reselection pass. Both actual nodes expose zero
public DHT nodes with a live mesh connection; retained logs show no public
engine startup, bootstrap, discovery or announcements.

Three negative Web regressions reproduced a false DHT-not-running health penalty
and a missing LAN-only explanation. Diagnostics now treat the absent public
engine as expected in LAN-only mode while retaining public-mode warnings.
Both field spellings are covered. All 1,007 Web tests in 165 files pass.
Repository/Web lint, Release/frontend builds, bundle/output, endpoint and
identity/whitespace gates pass. A complete 20-case runtime run is still live
and must finish before source commit/push; its network page also checks the
actual LAN-only snapshot and absence of a false public-engine warning.

Confidence is high for the observed isolation, lifecycle and diagnostic fixes.
The earlier reverse-directory failure coincided with a message-rate disconnect;
a passing repaired radio run does not establish burst handling under sustained
or concurrent legitimate calls. Keep the inbound quota unchanged and reproduce
that traffic separately. The full player goal remains active, with follow
continuity across navigation, host event publication, authenticated distributed
room state, capability renewal and sustained/device/browser/format work due.

### Final ownership validation — 2026-09-28

The first complete runtime run passed all 20 cases and its actual network-health
page verified a connected LAN-only mesh without the false public-engine warning.
A subsequent ownership review moved resource detachment after canceling and
awaiting initialization, closing a possible late listener assignment outside the
cleanup set. The final Release build passes with only its two existing dependency
support warnings. Full backend and 20-case runtime validation now run against
this final ownership ordering before source commit/push.

### Retained bootstrap interruption — 2026-09-28

The final-ownership complete runtime attempt passed 19 cases and failed one
queue-switch case during shared login setup, before any player action. Six
ERR_NETWORK_CHANGED resource errors left an empty React root and blank retained
screenshot. This does not establish a queue defect. The originating network
change remains unknown. All preceding runtime/backend processes are terminal;
the unchanged complete suite is rerunning with traces enabled. No test retries,
product code, timeout or assertions were changed to conceal the failure.

### Final LAN-only gates — 2026-09-28

The final ownership ordering passes 5,298 unit / 74 smoke / 284 integration
tests, 1,007 Web tests in 165 files and all 20 runtime cases in the unchanged
complete rerun with traces retained. The earlier 19-pass bootstrap-interrupted
attempt remains documented; its originating network change is unknown and is
not claimed fixed. The previously blocked login/queue workflow passes in the
complete rerun. No assertion, timeout, product code or retry policy was weakened.

Actual radio nodes retain live mesh connections with zero public DHT nodes;
no public engine startup, bootstrap/discovery/announce or message-rate disconnect
appears in the final retained node logs. The actual network-health page reports
that connected LAN-only state without a false engine warning. A direct scoring
check also verifies public-mode absence still warns. Trace-enabled timing is
correctness evidence, not a new player performance measurement.

Repository/Web lint, final Release/frontend builds, bundle/output,
controller/fetch CSRF, anonymous endpoint, identity and whitespace gates pass.
This implementation batch is complete after exact-range release preview and
commit/push. Next Steps: bounded legitimate mesh RPC bursts preserving inbound
quota behavior; player-owned follow across navigation; ongoing host control
publication; authenticated distributed state, capability renewal and remaining
resource/browser/format/accessibility/device requirements. Full goal remains
active. No tag or deployment is authorized.

### Persistent room follow ownership — 2026-09-28

The new real-browser regression failed on the prior build: following from the
room, navigating through the Downloads link, and publishing Pause at 16 seconds
never aligned the audio. Player-owned room leases now preserve that subscription
across navigation. The returning panel reuses the existing hub and derives its
pressed state from room identity. Focused runtime passes this regression without
opening another connection. No directory polling or peer discovery was added.

The owner keeps one connection per distinct room, bounded to two, and isolates
revocation without changing the backend notification contract. Tests cover
unrelated-room revocation, reconnect deduplication, offscreen host Stop, provider
cleanup and the connection bound. A separate negative regression reproduced
stale-render detection clearing a newly followed empty room; lifecycle now uses
its owned previous snapshot. Waiting and connection feedback remain visible in
the player. Final Web gate: 1,016 passing tests in 166 files. Backend gate:
5,298 unit / 74 smoke / 284 integration tests pass. Final Release rebuild and
complete runtime gate remain required before source commit/push.

Next Steps remain broad: outgoing legitimate mesh bursts with inbound quota
preserved, ongoing host controls, authenticated distributed room state, renewal,
resource/format/browser/accessibility/device validation and fixture cleanup.
The earlier startup network-change origin remains unknown. Full goal active.

### Final persistent-follow gates — 2026-09-28

The final rebuilt complete suite passes all 20 cases in 4.8 minutes with traces
retained. Actual SPA navigation preserves host Pause and returning Follow state
without another connection. Local Stop while offscreen clears playback; a later
host Play and returning room snapshot do not restart it. Automatic transport
recovery, two-participant membership, radio playback/seek/revocation/reverse
publication, elapsed ticket expiry, queue/format/crossfade and layout cases pass.

Final Web gate: 1,016 tests in 166 files. Backend: 5,298 unit / 74 smoke / 284
integration tests. Repository/Web lint, Release/frontend builds, bundle/output,
CSRF/anonymous endpoint, identity and whitespace gates pass. Release build keeps
its two existing dependency support warnings. Retained runtime logs show no
public DHT startup or message-rate disconnect. Fixture file-handle GC warnings
remain visible and tracked; they are not claimed fixed. Trace-enabled timing is
not a new performance baseline. Earlier unrelated bootstrap failure remains
unexplained. Source publication requires exact-range release preview and fork
verification; no tag or deployment is part of this batch.

Next Steps: repair legitimate outgoing mesh RPC bursts while preserving inbound
quota behavior, publish ongoing host controls, implement authenticated cross-node
room state and renewal, and complete sustained/browser/format/physical-device/
assistive-technology work, responsive auxiliary controls and fixture cleanup.
The full player goal remains active.

## Responsive player controls — 2026-09-28

Negative real-browser regressions reproduced a 24-pixel mobile rating button,
a hidden track header after closing Tools, and a 36-pixel playback button in a
touch-enabled 768-pixel context. Rating and visual controls now use responsive
rows; touch layouts activate for narrow width or a coarse primary pointer.
Rating text no longer truncates, selected controls expose pressed state, and
closing Tools returns scroll/focus to the main deck. Optional visual controls
remain under the existing Tools toggle on touch layouts. Desktop visual buttons
have at least 24-pixel targets; touch controls have at least 44 pixels.

Focused layout evidence covers 1440/768/390/320 widths, auxiliary/compact bounds,
keyboard rating and focus outline. An initial measurement test incorrectly
queried an intentionally hidden compact button; it now measures rendered
accessible controls and retains explicit hidden-state checks. Complete final
browser evidence remains pending against the rebuilt source, including a new
touch-enabled tablet case. All 1,018 Web tests and 5,298 unit / 74 smoke / 284
integration tests pass. This work does not establish physical-device or
assistive-technology completion, and trace timing is not performance evidence.

The full player goal remains active: mesh burst handling, ongoing host controls,
authenticated distributed room state, renewal, sustained resources, supported
browser/format/device/accessibility work and fixture cleanup remain open.

### Final responsive-control gates — 2026-09-28

The final complete rebuilt suite passes all 21 cases in 4.7 minutes, including
the new touch-enabled tablet workflow and broader compact/expanded controls.
Actual browser evidence verifies 44-pixel rating/visual/visible compact controls
on narrow screens, coarse-pointer tablet control sizing, complete rating text,
pressed state, keyboard rating without pausing audio, visible track title and
actual playback focus after closing Tools. Final screenshots were inspected
without hover popups obscuring the controls. Outline presence does not establish
contrast or assistive-technology completion; those remain explicit follow-ups.

All 1,018 Web tests in 166 files and 5,298 unit / 74 smoke / 284 integration
tests pass. Repository/Web lint, final Release/frontend builds, bundle/output,
CSRF/anonymous endpoint, identity and whitespace gates pass. The two existing
Release dependency warnings remain. Retained logs show no public DHT startup
or message-rate disconnect. Fixture file-handle GC warnings remain tracked.
Trace-enabled timing is not a new performance baseline. This batch is ready
for exact-range release preview and fork-verified source publication.

Next Steps remain broad: legitimate mesh bursts, ongoing host control events,
authenticated distributed room state, renewal, sustained resources, supported
browser/format/device/accessibility work and fixture cleanup. Full player goal
remains active; no release tag or deployment is included.

## Listed-radio mesh RPC pacing — 2026-09-28

Ordinary sequential radio metadata requests reproduced a quota disconnect on a
real TLS connection before the fix. Calls and replies now share a bounded
connection-owned writer with a 140-millisecond interval. Receive loops enqueue
replies without delaying ingress checks; controls bypass pacing. Actual sent
radio payloads trigger upload accounting, and cancellation, overflow, failure
and shutdown release owned work. ADR-0018 records the design.

Ten focused real TLS cases pass, covering forward/reverse metadata bursts,
raw ten/eleven-frame boundaries, canceled entry skipping, control progress,
queue overflow and observed writer failure. The first full backend gate exposed
eleven constructor-bypassing fixture disposal failures; registry/router/peer-sync
fixtures now invoke the real constructor. Gotchas 0z1146 and 0z1147 record both
failures. All 1,018 Web tests and Web lint pass. Frontend build and bundle/output
gates pass. Final backend, Release and complete runtime gates remain pending.

This proves focused burst handling, not sustained high-rate radio formats or
arbitrary control bursts. Ongoing host publication, authenticated cross-node
room state, renewal, sustained resources, browser/format/device/accessibility
coverage and fixture cleanup remain open. Full player goal remains active.

### Final mesh unit gate — 2026-09-28

The final corrected source passes all 5,304 unit tests and 74 smoke tests,
including eleven real TLS transport cases. Caller cancellation now skips
waiting entries while allowing a committed frame to finish under connection
ownership. Active write timeouts remain failures even when the caller canceled.
Integration, final Release and rebuilt runtime gates remain pending.

### Final mesh pacing gates — 2026-09-28

All 5,304 unit / 74 smoke / 284 integration tests and 1,018 Web tests in 166
files pass. Eleven actual TLS cases cover forward/reverse RPC bursts, raw
ten/eleven-frame boundaries, queued/committed cancellation, control progress,
overflow, writer failure and shutdown. Repository/Web lint, frontend and final
Release builds, bundle/output, controller/fetch CSRF, anonymous endpoint and
identity/whitespace gates pass. Final Release retains its two existing dependency
support warnings. A newly introduced comment-spacing warning was corrected
before the final rebuilt browser run; the interrupted run is not counted.

The complete final browser suite passes all 21 cases in 4.9 minutes, including
real two-node radio playback/seeking, reverse directory delivery, revocation,
elapsed ticket expiry/manual reselection, room following/recovery, media controls,
queue/format/crossfade/analyzer/PiP and responsive/touch cases. Final browser
metadata reports passed with no failed tests; a final expanded screenshot was
inspected. Retained node logs contain no message-rate disconnect or public DHT
engine startup. Fixture file-handle GC warnings remain tracked, and trace-enabled
resource samples do not establish sustained performance.

This batch is complete for source publication after exact-range release preview
and fork verification. Next Steps: persistent ongoing host publication,
authenticated distributed room state and renewal; sustained resources and
throughput; supported browser/format/device/assistive-technology and focus
contrast validation; fixture cleanup. The full player goal remains active.
No tag, release or deployment is included.

## Persistent room host controls — 2026-09-28

PlayerProvider now owns an explicitly started host session through a dedicated
React hook. The panel delegates publication; Play/Pause/Seek and loaded-track
events publish mapped positions across navigation. Paused seeks preserve Pause.
One active request and one coalesced pending update bound work; a monotonic
250-millisecond interval limits publication without periodic position polling.
Stop follows in-flight work, failed queued requests reject, and Follow requires
a confirmed host Stop. Existing room connections and server authorization are
reused. Revocation, replacement, ended broadcast, local Stop, hide and unshareable
source selection release ownership. Persistent Retry/Stop controls expose failure.

All 1,036 Web tests in 167 files and 5,304 unit / 74 smoke / 284 integration
tests pass. Repository/Web lint, frontend/Release builds and bundle/output gates
pass before the new real two-browser workflow. Focused and complete browser
evidence remains pending. ADR-0019 and gotchas 0z1149–0z1151 record ownership,
Stop acknowledgment and publication-frequency decisions.

This does not establish authenticated cross-node delivery, long capability or
server lease renewal/cleanup, sustained resources, browser/format/device/assistive
coverage, focus contrast or fixture cleanup. Those remain open; full player goal
remains active. No release tag or deployment is included.

### Host publication identity and compact-mode checks — 2026-09-28

The complete pre-polish gate passed all 22 cases. Strengthened actual host
workflows then passed compact broadcasting feedback, collapse/expand ownership,
Tools closure and full title/Stop bounds at 320 pixels. A clean screenshot was
inspected without popups. The listed-radio workflow also verifies directory
removal after both retained-host Stop and reload/manual Stop.

Review repaired lost observed party identity: new host sessions seed from the
room snapshot, and unknown explicit Stop identity uses one abortable snapshot
inside the owned writer. Manual Stop of an unowned room no longer detaches a
different followed room. Gotchas 0z1152–0z1154 record these corrections. Final
rebuilt complete runtime and updated Web gates are running before publication.
The full player goal remains active; remaining scope is unchanged.

### Final persistent-host gates — 2026-09-28

The final source passes all 1,040 Web tests in 167 files and the rebuilt complete
22-case runtime suite in 5.2 minutes. Actual two-browser hosting covers SPA
navigation, Pause, paused/playing Seek, steady playback without extra
publications, track replacement with stable party identity, compact ownership
text fitting at 320 pixels, title/44-pixel Stop bounds with Tools closed, and
Stop that leaves host audio available while ending listener following. Listed
directory entries are removed by retained-host Stop and reload/manual Stop.
Clean compact and expanded screenshots were inspected. Final runtime metadata
reports passed with no failed tests.

The backend gate passes 5,304 unit / 74 smoke / 284 integration tests. Repository
and Web lint, frontend/Release builds, bundle/output, controller/fetch CSRF,
anonymous endpoint, local identity and whitespace gates pass. The final bundle
remains 94 assets / 3.68 MB with its lazy visualizer exception. Release retains
two existing dependency support warnings. Retained nodes show no quota
disconnect or public DHT startup. Fixture file-handle GC warnings remain open;
trace-enabled samples do not establish sustained resource performance.

This host-control batch is complete for validated source publication. Next Steps:
media-error/auth/lease/renewal behavior, authenticated distributed room state,
radio unlisting/replacement cleanup, publication delay/drift and sustained
resources, supported browser/format/device/assistive-technology/focus contrast
coverage and fixture cleanup. Full player goal remains active. No tag, release
or deployment is included.

## Room radio directory withdrawal — 2026-09-28

Reproduced stale entries on unlisting, party replacement and Stop with a
mismatched ID. The service now retracts prior room ownership, guards stale DHT
refreshes for the announcement lifetime, supports failed-index retries and
relisting, and serializes same-server index writes. Never-listed playback stays
independent of directory reads. Gotchas 0z1155 and 0z1156 were committed immediately.
Full validation and real browser/cross-node directory checks are in progress.

Next Steps remain authenticated distributed room state, host error/auth/lease
and renewal behavior, sustained resource and throughput evidence, supported
browser/format/device/accessibility/focus contrast checks, and fixture cleanup.
Cross-node index conflict resolution is still open. Full player goal is active.

### Final backend and build gates — 2026-09-28

The corrected source passes all 5,316 unit / 74 smoke / 284 integration tests,
including 29 listening-party service cases. The 12 new cases cover withdrawal,
stale reads, failed-index retries, same-ID renewal/relisting, unrelated private
rooms and concurrent room index updates. All 1,040 Web tests in 167 files and
repository/Web lint pass. Final Release has zero errors and the two existing
build-task dependency support warnings. Controller/fetch CSRF, anonymous endpoint,
identity, whitespace and fragment validation pass. The first browser run passed
all 22 cases in 4.9 minutes; the complete run against the final rebuilt source
is now active. Browser TypeScript fixtures are exercised by Playwright; they
are excluded by the Web ESLint configuration.

The full player goal remains active. Source publication awaits the final rebuilt
runtime results and exact-range release preview.

### Cross-room withdrawal correction — 2026-09-28

Two stronger negative cases reproduced collateral deletion when a Stop/unlist
request supplied another active room's ID. Stop now uses current room identity;
withdrawal removes only the prior listed state, and pending index work belongs
to the room separately from the 15-minute stale-read guard. Confirmed private
playback avoids repeated index writes after cleanup. Both concurrent room cases
preserve the other listing, including repeated Stop. ADR-0020 and gotcha 0z1157
record the correction. All 30 focused service cases pass; final rebuilt gates
are required again before source publication.

### Final room-directory withdrawal evidence — 2026-09-28

The final corrected source passes all 5,317 unit / 74 smoke / 284 integration
tests and 1,040 Web tests in 167 files. Thirteen added service cases cover
withdrawal, stale refreshes, failed-index retry, renewal/relisting, private
playback after confirmed cleanup, concurrent rooms and preservation of another
room's listing on mismatched/repeated Stop or unlist.

The complete final rebuilt browser suite passes all 22 cases in 5.3 minutes.
Actual host API actions unlist/relist/replace/Stop while preserving a second
listed room. Actual two-node TLS directory reads observe unlisting, relisting,
replacement and Stop without a party ID. Final browser metadata reports passed
with no failed tests; the expanded 320-pixel host screenshot was inspected.
Retained node logs contain no quota disconnect or public DHT startup.

Repository/Web lint, final Release, controller/fetch CSRF, anonymous endpoint,
identity and whitespace gates pass. Both new release fragments validate. One
terminal MSBuild worker failure was retried successfully with one worker;
its cause remains unknown. Release retains the two existing support warnings.
Fixture file-handle warnings remain tracked, and short trace-enabled browser
samples do not establish sustained performance.

The room-directory task is complete. Next Steps: active-host settings application,
fixture lifecycle cleanup, authenticated distributed room state and index
conflict handling, host error/auth/lease/renewal behavior, sustained resources
and throughput, supported browser/format/device/accessibility/focus contrast
coverage. The full player goal remains active.

## Live browser-owned broadcast settings — 2026-09-28

Compact and expanded controls now apply listing/streaming changes through the
persistent host writer, preserving mapped playback state and identity. Requested
and confirmed settings are separate; pending feedback, failure Retry and queued
Stop behavior are explicit. Unlisting clears streaming opt-in. Staged choices
reset per room, and returning to a retained host restores acknowledged settings.
Expanded checkbox IDs associate labels with their inputs. Gotchas 0z1158 and
0z1159 were committed immediately; ADR-0021 records the design.

All 60 focused tests pass, including 13 added paths for staged/active choices,
paused/playing state, queued/coalesced acknowledgment, failed preceding writes,
Retry, Stop ordering and room navigation. Full gates and the strengthened real
host permission workflow are running before source publication. Full player
goal remains active; fixture cleanup, distributed state/index ownership,
error/auth/lease/renewal, sustained resources and compatibility/accessibility
coverage remain open.

### Live settings and mobile control verification — 2026-09-28

All 63 focused panel/writer cases pass, including 16 added paths, and all 1,056
Web tests pass in 167 files. The rebuilt host workflow verifies live settings
while playing and paused, explicit Retry after storage failure, anonymous stream
capability revocation, fresh streaming opt-in after relisting and preservation
of playback. At a 320-pixel viewport, all five room actions measure 44 by 44
pixels and remain visible; Stop ends at 261 pixels. The failure/Retry screenshot
and expanded player screenshot were inspected.

The mobile conversation grid now spans its columns and allocates a separate
playback row. HTTP 403 and canceled publications retain access-revocation
feedback. Gotchas 0z1160 and 0z1161 document the reproduced failures. Final
Release, repository/Web lint, bundle/output, CSRF/anonymous endpoint and identity
gates pass; Release retains two existing build-task support warnings. The
unchanged backend source has passing 5,317 unit / 74 smoke / 284 integration
evidence. Full browser validation is still running. Fixture log-handle warnings
remain open and prevent treating this short runtime suite as sustained resource
evidence. The full player goal remains active.

### Final live-settings batch evidence — 2026-09-28

The complete final rebuilt browser suite passes all 22 cases in 5.5 minutes;
terminal exit is zero and browser metadata reports passed with no failed tests.
The real two-minute ticket-expiry test passed. Retained node logs contain no
quota-exceeded or public-bootstrap match. Both release fragments validate.
All 63 focused / 1,056 total Web tests, final Release and repository/Web lint,
bundle/output, controller/fetch CSRF, anonymous endpoint and identity gates pass.
The backend is unchanged from the passing 5,317 unit / 74 smoke / 284 integration
run. Browser TypeScript executes in Playwright and is outside Web ESLint scope.

Live settings, ownership-loss feedback and mobile room-control repairs are
complete for source publication. Next Steps: clean up fixture log handles and
shutdown before sustained resource measurement; then address distributed state
and index ownership, host error/auth/lease/renewal, sustained throughput and
browser/format/device/assistive-technology/focus contrast coverage. Fixture GC
warnings remain reproduced; short trace-enabled runs do not prove low resource
use across a sustained session. The full player goal remains active.

## Isolated player fixture lifecycle — 2026-09-28

Ten focused Node-environment lifecycle tests pass. A negative timer regression
proved successful Stop left a hard-kill deadline alive, and a held-peer negative
regression proved cleanup returned before every node finished. File streams now
own complete disk logs and drain after child close; in-memory diagnostics retain
only the last 64 Ki characters per stream. Stderr is retained once. Spawn and
log failures surface through awaited startup/cleanup; failed starts clean up
before escaping registration. Concurrent/repeated Stop shares cleanup, force
kill waits for close, and every peer settles before aggregated failures return.
Exit diagnostics also have an awaited owner. Gotchas 0z1162 and 0z1163 were
committed immediately. The explicit Node TypeScript check passes.

This batch is internal-only validation infrastructure. Final rebuilt playback
assets remain frozen from the prior verified source. The full browser suite is
running with the corrected harness to check that the reproduced descriptor GC
warnings are gone. Sustained player resource use is still unproven; full player
goal remains active.

### Final fixture lifecycle evidence — 2026-09-28

All 10 focused lifecycle tests and all 1,066 Web tests in 168 files pass. The
explicit Node TypeScript check passes with Node types enabled, as do repository
and Web lint, bundle/output, identity and CSRF/anonymous endpoint gates. The
complete 22-case real browser suite passes in 6.0 minutes with terminal exit zero
and passed metadata. Its log contains zero descriptor-GC warnings and zero
unhandled-rejection markers. The earlier uncorrected run reproduced descriptor
warnings. Temporary media fixtures were cleaned up. Application assets and
backend source remain unchanged from the prior validated Release and backend
suite. The internal-only validation release fragment parses without errors.

Fixture lifecycle cleanup is complete for source publication. Next Steps:
establish sustained idle/native playback/paused CPU and memory samples without
tracing or concurrent builds, ensure playback remains active for the full sample,
and extend to queue/visualizer/radio throughput. Distributed room state/index
ownership, host error/auth/lease/renewal, compatibility/device/accessibility
and focus contrast remain open. Ten-second trace samples are diagnostic evidence
and do not prove sustained low resource use. The full player goal remains active.

## Isolated repeated native resource measurement — 2026-09-28

The resource probe now lives in its own spec with top-level video/trace off, a
page.video() assertion, configurable repeated windows and workload checks. A
shared generated PCM fixture keeps extended playback active for its entire
measured phase. Idle has no loaded source, playing must advance without ending,
and paused playback must retain source and position. Window reports retain CPU
process coverage, Linux PSS availability, renderer/script work, heap and audio
context count. Each window is saved before validation. A documented package
command runs the probe without recorded functional QA.

The explicit main-player/resource TypeScript gate now passes. Shared navigation
predicates use URL.pathname/href, nullable DOM diagnostics normalize text and
HTML audio boundaries are typed. Gotchas 0z1164 through 0z1167 record the browser
global type error, URL predicates, observed video encoder contamination and
Playwright's file-scope worker option requirement. The contaminated run was
stopped explicitly; it is not a resource baseline.

The corrected two-window-per-state measurement is live with frozen input hashes,
no video encoder and no concurrent build/test jobs. Both 60-second idle windows
pass with complete process/PSS coverage, zero AudioContexts, 0.50–0.62% of one
core and 271–272 MiB whole-browser PSS. Playing and paused evidence is pending.
This is a measurement batch, not proof that the full low-resource goal is met.

### Repeated native baseline results — 2026-09-28

One isolated headless Chrome for Testing 153.0.8010.12 run on Linux x86_64 /
AMD Ryzen 9 9950X3D passed all six 60-second windows, with 15-second warmup per
state. The terminal result is passed (6.8 minutes), metadata has no failed tests
and frozen probe/helper/tone hashes match. Video was absent, tracing was off
and no build, lint or other test jobs ran concurrently with these windows.

| State | CPU (% of one core, weighted mean) | Whole-browser PSS range (MiB) | JS heap endpoints (MiB) | Processes sampled |
| --- | ---: | ---: | ---: | ---: |
| Idle | 0.558 | 270.97–271.99 | 9.70 → 10.61 | 4 |
| Playing | 2.008 | 350.99–353.67 | 20.13 → 20.88 | 5 |
| Paused | 0.508 | 330.77–337.45 | 20.24 → 22.38 | 5 |

All windows have zero added/removed processes, zero unavailable PSS readings
and zero created AudioContexts. Playing advances continuously from about 15.5
to 135.6 seconds without ending. Paused windows retain their source and exactly
the same 135.640435-second position. CPU returns toward idle after pausing.

These are whole-browser results with a generated 195-second mono PCM source,
not incremental player-only or backend costs. Heap endpoints increase within
each phase, with a drop between the last playing and first paused reading;
this does not establish either a leak or a sustained memory plateau. Confidence
is high in this run's recorded evidence and moderate in its generality. Next:
longer natural-GC sessions and queue/analyzer/visualizer/radio workloads, plus
format/browser/device/accessibility/focus contrast coverage and distributed
state/index ownership, host error/auth/lease/renewal. The full goal stays active.

Final functional and repository gates are running separately from the benchmark.
Their short resource samples must not replace the isolated baseline above.

### Membership collision found by the final gate — 2026-09-28

The first backend full gate failed ordinary SQLite leave/rejoin (5,316 unit
passes / one failure). Two deterministic negative regressions reproduced a
rejected rejoin and a unique-constraint ban failure under frozen/backward clocks.
Membership history's key includes pod, peer and Unix milliseconds; timestamps
now use max(current time, prior persisted event plus one) within the membership
write transaction. Leave and ban follow join's transaction discipline. The
existing schema/API remains intact, and optional TimeProvider follows the
listening-party pattern. Gotcha 0z1168 was committed immediately; ADR-0022
records local event ordering and its distributed/clock boundaries.

All nine focused SQLite service cases pass, including four added cases for
frozen/backward clocks, restored instances, per-pod/peer history, ban retention
and eight concurrent joins. The first 22-case browser gate passed in 6.1 minutes
before the corrected backend Release; a final rebuilt gate is still required.
The isolated native benchmark completed before backend validation and remains
valid. Full corrected backend, lint and Release gates are running.

### Writer-control deadline boundary — 2026-09-28

The next full backend run passed corrected membership cases but canceled one
mesh writer-control setup at its ten-second handshake deadline. All four modes
passed separately. Cold server/client RSA preparation shared that deadline.
Certificates now prepare before the timed protocol scenario and have explicit
disposal; the same ten-second deadline and all handshake/control/writer checks
remain. Four corrected modes pass. Gotcha 0z1169 records the observed failure
and the unmeasured scheduling contribution. This is internal-only test setup;
no production transport timeout changed.

Corrected Release and lint pass. The complete rebuilt browser gate is live.
The earlier backend gate is terminal (5,320 unit / one handshake setup failure,
74 smoke and 284 integration passed), and the final backend gate has started
with the corrected test boundary. This is not yet final publication evidence.

### Final repeated-resource and membership batch evidence — 2026-09-28

Final corrected source passes 5,321 unit / 74 smoke / 284 integration tests,
1,066 Web tests in 168 files and all 22 rebuilt browser cases. Terminal backend
and browser results are zero; browser metadata is passed with no failed tests.
The browser run contains zero descriptor-GC and unhandled-rejection markers.
The explicit main-player/resource TypeScript gate, documented command discovery,
repository/Web lint, Release, bundle/output, CSRF/anonymous endpoint and identity
gates pass. Two release fragments parse without errors. Release retains the two
existing build-task support warnings. Application frontend source is unchanged;
backend Release includes the membership ordering correction.

The isolated six-window native benchmark completed before these gates, with
complete process/PSS coverage and frozen input hashes. It remains separate from
the short resource samples in functional QA. Membership ordering has four added
regressions and nine focused cases; four real writer-control modes pass with
certificate preparation outside their unchanged protocol deadline. No new
production transport timeout or database migration is introduced.

- [x] 2026-09-28: Establish reproducible repeated native idle/play/pause resource
  measurement without video/tracing, with workload and coverage evidence.
- [x] 2026-09-28: Fix rapid SQLite membership history collisions and clock rollback
  ordering across service instances while preserving bans and concurrent joins.
- [ ] Follow longer native sessions to distinguish heap allocation/GC cycles from
  retained growth; do not infer a plateau from two windows per state.
- [ ] Extend resource budgets to queue, analyzer, visualizer, Picture in Picture,
  remote radio/high-rate formats and backend cost under sustained workloads.

Next Steps also retain distributed room state/index ownership, host media
error/auth/lease/renewal and browser/format/device/accessibility/focus contrast
coverage. The full player goal remains active; this batch does not establish
whole-session resource completion.


## Disk-file native resource observation in progress — 2026-09-28

The probe now generates a private disk fixture before measurement and selects
its path, matching normal native file selection. It records actual CDP browser
version, input kind/bytes/duration and DOM node/document/listener counters.
Temporary files are removed after browser teardown. Gotcha 0z1170 was committed
immediately as 76c3380d3; prior RAM-buffer evidence remains valid for its stated
workload. The resource protocol now explains input backing and longer sessions.

The explicit TypeScript gate, discovery, Web lint and real three-state smoke
check pass (one browser case, 35 seconds, terminal zero). The smoke counters
are present; the short run is not stability evidence.

A frozen ten-window-per-state run is LIVE, owned by shell session 4542. Use
write_stdin to poll that same session; do not restart on an observation timeout.
Artifacts: `.local/player-disk-resource-long.log`,
`.local/player-disk-resource-long-browser`, and
`.local/player-disk-resource-long-inputs.sha256`. Window length is 60 seconds,
warmup is 15 seconds per state and the disk input is 675-second mono PCM
(29,767,544 bytes). No video encoder or concurrent test/build job was observed.
The first idle window passes with full process/PSS coverage: 0.65% of one core,
273.44 MiB PSS and 9.70 MiB JS heap. This is provisional window evidence, not a
terminal result or memory plateau. Probe/helper/tone hashes still match.

Next: keep runtime inputs frozen, follow all idle/playing/paused windows to a
terminal result, inspect natural heap/DOM/listener/PSS trends and retain a plot
if useful. Run publication gates after measurement, update task/audit/changelog
and validated fragment, commit and push. The full player goal remains active.


### Disk-file playback checkpoint — 2026-09-28

Live session 4542 has ten passing idle windows and three passing playing
windows. Idle weighted CPU is 0.542% of one core; PSS 266.84–277.50 MiB and
heap 8.22–11.13 MiB. Playing weighted CPU is 2.005% so far; PSS
299.28–307.93 MiB and heap 8.99–9.85 MiB. Playback advances continuously
through 195.605827 seconds, with no created AudioContexts or coverage gaps.
Probe/helper/tone hashes still match. Final playing and paused windows and
terminal validation are pending. These are whole-browser values for the
675-second disk fixture; do not compare input-backing costs directly to the
older smaller RAM-backed fixture. No gates ran concurrently.

Renewal review: server directory announcements and stream capabilities have
900-second lifetimes, and publication renews them. Directory refresh reads
announcements; it does not renew a local host. The browser writer is event
driven. Add an elapsed-time regression and define bounded ownership/renewal
before resolving the existing long-track lease task. Do not infer valid remote
renewal from a manual same-ID publication test.


### Corrected resource coverage boundary — 2026-09-28

Live OS descendant inspection found seven browser processes while CDP reported
five. Two omitted zygotes had about 18 MiB combined PSS in the inspected snapshot.
Previous whole-browser wording was too broad. All retained window totals and
coverage checks apply to CDP-reported browser processes, not the entire OS tree.
Gotcha 0z1171 was committed immediately as 1d93d569b; the audit/protocol and
Hindsight correction now disclose the boundary. No numeric result was changed.
The supplemental instantaneous snapshot is retained in
`.local/player-disk-resource-long-os-snapshot.json`; do not add its omitted
memory to earlier measured windows. Full-tree enumeration/CPU/memory coverage
must be a separate verified measurement after this frozen run finishes.

Session 4542 remains verified live with ten idle and seven playing windows
saved. Probe/helper/tone hashes match. Production source and assets remain
unchanged; the four host-error test cases are still unrun. No concurrent gates.
Next: finish the existing measurement, analyze it under the corrected scope,
then run negative host-error cases, repair reproduced failures, document
immediately, add full-tree measurement and complete publication gates.


### Prepared independent OS-tree collector — 2026-09-28

Added untracked `src/web/e2e/harness/browser-process-resources.ts` and
`src/web/scripts/browser-process-resources.test.ts`. The collector scans numeric
proc entries with 32-read concurrency, parses stat names using their final
closing parenthesis, follows root/descendant parentage including zygotes,
retains start-time identity for CPU ticks and records unavailable enumeration
and memory reads. Its comparison discloses churn and uses an explicit clock
frequency. No native process error is silently reported as zero PSS.

Pending Node cases cover difficult stat names, malformed input,
zygote-descendant inclusion, unrelated processes, missing reads, missing root,
PID reuse/CPU churn and invalid tick frequencies. Neither collector nor tests
has run; the running probe does not import them. Explicit type/lint/test gates
and a real owned-browser-tree comparison are required before connecting it.
After current session 4542 terminates: run these cases and host-error negative
cases, then integrate full-tree fields separately from retained CDP totals,
record scope/tick frequency/availability and establish clean runtime evidence.

Current isolated run has ten idle and ten playing windows plus three paused
windows saved. Pause retains exactly 615.697574 seconds. CPU is near idle,
CDP coverage is complete and frozen input hashes match. Final seven paused
windows and terminal validation remain pending; no gates run concurrently.


### Terminal resource run and reproduced host-error repair — 2026-09-28

Shell session 4542 is TERMINAL ZERO: 30 windows pass in 30.8 minutes, passed
metadata, frozen hashes match. The native CDP-process results and limitations
are appended to the quality audit/progress; a visually inspected plot is at
`.local/player-disk-resource-long-trends.png`. Do not poll/restart session 4542.

The first post-run Web lint gate rejected conditional expectations. They now
assert a parameter-derived callback trace outside setup branches. Gotcha
0z1172 was committed immediately as ad844371d (repeat of the existing rule).
Corrected Web lint and explicit types pass. The negative test run is terminal
with two active-media failures, two standby passes and 11 collector passes;
its log is `.local/player-host-error-negative.log`.

Active native/decoded errors failed to publish stopped playback. The corrected
handler pauses the failed active element and reports source offset plus time;
standby errors remain ignored. Gotcha 0z1173 was committed immediately as
3d00c5bc9. Corrected Web lint and all 101 tests across PlayerBar, host writer and
collector pass in `.local/player-host-error-corrected-focused.log` (terminal
zero). No full gates, rebuilt browser QA or publication have completed yet.

Next: cover collector PID reuse during PSS sampling and bounded reads, integrate
explicit OS-tree fields after validation, rebuild final runtime, verify host
error/recovery with a real browser, establish clean full-tree resource evidence,
then full gates, release fragments/changelog/tasks/docs and commit/push. Source
is currently uncommitted beyond immediate gotcha commits; no live jobs remain.
The full player goal is active. Renewal/lease, distributed room state/index,
formats/devices/accessibility and broader resource workloads remain required.


### OS-tree integration and host-error runtime gates — 2026-09-28

The PID-reuse negative case failed as intended (one failed / 11 passed), then
all 12 collector cases passed after PSS identity rechecking and bounded memory
reads. Gotcha 0z1174 was committed immediately as 145e6bf55. The resource probe
now retains CDP scope and separately records Linux OS-tree CPU/PSS, tick
frequency, process churn, unavailable enumeration/memory and interval duration.
The real smoke case passes, enumerating six idle / seven playing/paused OS
processes against CDP four/five. One transient proc enumeration failure is
reported. This concurrent-gate smoke is functional evidence, not a baseline.

The injected-error browser negative against old assets reproduced audio still
playing after the visible error. The corrected run reached follower assertions
but exposed a test closure ReferenceError. Its Node position now passes as an
explicit evaluateAll argument (gotcha 0z1176, committed 3547e9a34). The final
rebuilt host workflow passes in 19 seconds: host pause, acknowledged position,
follower pause, explicit recovery and all prior navigation/seek/track/Stop
checks. The media error is injected; do not claim a new decoder-format test.

Host audio callbacks now pass explicit types (gotcha 0z1175, 93fc898de).
Expanded types, Web lint, all 1,082 Web tests / 169 files, frontend and Release
builds pass. Release keeps its two existing dependency support warnings. All
5,321 unit / 74 smoke / 284 integration tests pass. Bundle/output, controller
CSRF, anonymous endpoints, fetch CSRF and identity gates pass. Repository lint
is still owned by live shell session 2914 after backend completion; verify its
terminal status. Full 22-case browser QA is live in session 72297, with retained
`.local/player-native-final-suite.log` and browser/nodes artifacts. Do not
restart either on observation timeout. Session 85152 is terminal zero.

Two new append-only release fragments and canonical changelog/user-guide updates
are ready but uncommitted. Full-tree baseline and source publication remain
pending. Frozen inputs (127 entries, including final application assets and
Release DLL) are in `.local/player-native-os-frozen-inputs.json`; verify them
before/after the next isolated run. Finish every gate first, then run two
60-second windows per state without concurrent gates, analyze scope/coverage,
update audit/tasks/progress/context, commit, exact-range fragment preview and
privacy check, fork verification and push main. No tag/release/deployment.


Repository lint session 2914 is now confirmed TERMINAL ZERO. Only full browser
session 72297 remains live. Full OS-tree baseline waits for that run to finish.


### Full rebuilt gates complete; isolated OS-tree baseline live — 2026-09-28

Full browser session 72297 is TERMINAL ZERO: all 22 cases pass in 4.5 minutes,
passed metadata with no failed tests and zero descriptor-GC/unhandled markers.
The updated injected host-error pause/follower/recovery case is included.
Repository lint session 2914 and ancillary gate session 85152 are terminal zero.
All 1,082 Web tests / 169 files, expanded explicit types, frontend/Release,
5,321 unit / 74 smoke / 284 integration, lint and bundle/output/CSRF/anonymous/
fetch/identity gates pass. Release keeps two existing support warnings.

The separate clean OS-tree baseline is LIVE in shell session 3641. It uses two
60-second windows per state, 15-second warmups, a 195-second disk-file fixture,
video/trace off, and the final rebuilt application assets. All 127 frozen
input hashes matched before launch; no other validation jobs remain live.
Artifacts: `.local/player-native-os-clean.log`,
`.local/player-native-os-clean-browser`, `.local/player-native-os-clean-nodes`;
manifest: `.local/player-native-os-frozen-inputs.json`. Poll session 3641 and
keep probe/harness/application/build inputs fixed. Do not restart because an
observation timeout expires and do not run tests/build/lint concurrently.

After terminal result: verify manifest and workload/coverage/metadata, summarize
separate OS-tree/CDP values without claiming multi-hour/format/backend budgets,
finish audit/tasks/progress/context, commit explicit current batch paths,
validate both new fragments with exact range preview and privacy checks,
verify GitHub fork target, push main and verify clean/origin state. Hindsight
should receive the final pushed durable evidence. No tag, release or deployment.
The complete player goal remains active beyond this batch.


### Final OS measurement complete; publication gates next — 2026-09-28

Session 3641 is TERMINAL ZERO: six windows pass in 6.8 minutes, passed metadata
and all 127 frozen hashes match. No live jobs remain. Observed OS-tree CPU
averages 0.566% idle / 1.865% playing / 0.541% paused of one core; PSS ranges
288.97–289.94 / 321.77–325.38 / 314.52–320.45 MiB. All observed process PSS
reads succeed and identities remain stable. Three global stat reads fail with
unknown ancestry, so complete enumeration is unproven. This boundary is now
explicit in the audit/progress and follow-up task. Scope/workload/video/trace,
paused continuity and GC diagnostics pass. The broader resource goal stays open.

All functional/publication prerequisite gates pass. Commit current explicit
batch paths, preview release fragments over base 4b7eb651c through final HEAD,
check that range for privacy/whitespace and fork target, push main and verify
clean origin parity. Source publication is still pending. No tags/releases.
After push, record durable evidence in Hindsight and continue playback setup,
lease/renewal, distributed state/index and broader compatibility/resource/a11y
work. Active/standby error fix and resource instrumentation are this batch's
completed work; the full player goal is not complete.


### Native resources and host-error batch published — 2026-09-28

Source is committed in d93fba1d3; the validated batch, including immediate
gotchas and the shortened unpublished release-note draft, was pushed through
e8f57fe73 to origin/main. Fetch/push completed with terminal zero, clean
worktree and origin parity 0–0. Both release fragments validate over base
4b7eb651c; privacy, whitespace and fork targeting pass. No tag, release,
deployment or workflow change was made. All jobs are terminal.

This batch is complete: active native/decoded host failures pause and share
the full stopped position; standby isolation and explicit recovery pass in
regressions and the rebuilt browser. Disk-file native measurements retain
browser/input/DOM metadata, separate CDP and observed OS-tree scope, guard
PID reuse and disclose unknown proc-read gaps. All 1,082 Web / 5,321 unit /
74 smoke / 284 integration tests and 22 final browser cases pass, with builds,
types, lint and ancillary gates. The clean six-window OS run and 30-window
CDP run are retained with their stated coverage/workload limitations.

Next Steps: failed playback/decode/crossfade setup and recovery; host
lease/renewal and multi-tab ownership; authenticated distributed room state
and directory conflict ownership; broader queue/analyzer/visualizer/radio/
format/device/accessibility/resource validation. Improve transient proc
census coverage without hiding endpoint limitations. Current batch is
finished; the full player goal remains active and is not proven complete.


## Failed playback setup and crossfade batch — 2026-09-28

Three negative cases reproduce missing paused host intent after native Play
rejection, decoded seek setup failure and crossfade start rejection. A combined
native assertion also proves the resumed processing context remains running
when playing never changes from false. Negative artifacts:
`.local/player-setup-negative.log` and `.local/player-setup-graph-negative.log`.

Decoded source replacement now reports the paused requested absolute target.
Owned native Play failure pauses active audio and reports its full position;
stale selected-item/element completions are ignored. Crossfade rejection reports
a paused replacement. Existing context quiescence also reconciles terminal
playback status, while loading graphs remain available. Gotcha 0z1178 was
committed immediately as abe79d867. Production source is not committed/pushed.

All 68 PlayerBar cases and 26 host-writer cases pass (94 total), as does Web
lint. Four added cases cover the three failures, crossfade recovery, loading
availability and a late rejected Play from a replaced track. Rendering uses
the existing helper with context overrides for callback traces. No new runtime
dependency or periodic network work is introduced.

Next: extend the actual host browser workflow to rejected crossfade/start and
decoded setup failure, verify followers retain paused positions and explicit
recovery, then full gates, release fragment/docs and commit/push. Pending native
suspend/resume ordering and late resume after Pause still require independent
negative tests and a shared lifecycle solution; do not claim this batch resolves
those races. Host lease/renewal/multi-tab ownership, distributed state/index,
resource/format/device/accessibility scope remain open. Full player goal active.


### Rebuilt failed-setup recovery verified; login readiness corrected — 2026-09-28

All 1,086 Web regressions / 169 files, expanded types, Web lint, frontend and
Release builds pass. Release retains two support warnings. All 5,321 unit,
74 smoke and 284 integration tests and repository lint pass; backend/lint
session 8547 is terminal zero. Bundle/output/controller-CSRF/anonymous/fetch-CSRF/
identity gates pass, session 88462 terminal zero. Rebuilt host browser and initial
Play fault cases pass, sessions 63097/11258 terminal zero. Host/follower decoding
uses actual FFmpeg, HTTP ticket failure at absolute 25 seconds, paused follower
state and explicit recovery. Crossfade promise faults verify replacement pause
and context suspension, followed by retry. Controlled faults are not new format
compatibility evidence.

The first 22-case full browser run is terminal one with 21 passes: login setup
awaited network idleness despite a visible form. A held unrelated request
reproduces the timeout. The helper now uses DOM readiness with the same deadline
and retains all visible-control/session/authenticated-navigation checks. Its
focused corrected case passes. Route cleanup type mismatch and browser-before-
backend teardown are fixed and immediately documented/committed along with the
readiness contract (0z1179–0z1181). No runtime asset change follows these helper
fixes.

The complete corrected 23-case browser suite is LIVE in shell session 26765.
Retain `.local/player-setup-corrected-suite.log`, browser/nodes artifacts and
negative `.local/player-readiness-negative.log`; do not restart on observation
timeout. Resource measurement must wait for terminal completion of this suite.
All 129 frozen hashes match in `.local/player-setup-frozen-inputs.json`, including
current PlayerBar/assets/Release DLL/probe/helper inputs. After the suite passes,
run the isolated native resource check with no concurrent gates, verify the same
hashes and coverage/workload, finish docs/fragment/gates, commit explicit batch
paths, preview base 167ad7982 through final HEAD, verify privacy and fork target,
push main and confirm clean origin parity. No tags/releases/deployment.

Next after publication: independently reproduce pending native resume after
Pause and overlapping suspend/resume intent. Verify sustained 900-second listed
host/capability expiry and multi-tab ownership before choosing conservative
renewal. Distributed state/index, broader resources/formats/devices/a11y stay
unfinished. The full player objective remains active.


Repeated resource samples are TERMINAL PASS: two 60-second windows per idle,
playing and paused state, 15-second warmups, isolated disk-file PCM, current
assets. Six samples show OS/CDP CPU means 0.600% idle, 2.057% playing, 0.616%
paused; OS-tree PSS means 289/325/314 MiB and CDP PSS means 268/305/295 MiB.
There is no AudioContext, sampled process churn or missing PSS reading. One proc
stat is unclassifiable at the first idle and second paused endpoints; disclose
incomplete ancestry. All 129 source/build inputs match. Repeat has no process/job
left live. The functional 23-case browser suite, 1,086 Web tests, 5,321 unit,
74 smoke and 284 integration tests, build/types/lint/security gates all pass.
Next, exact-range release preview, identity/fork checks, explicit commit/push and
origin parity; then continue the broader goal. Do not mark player complete.


### Player recovery and readiness batch pushed — 2026-09-28

Commit `edf255ad2 fix(player): Recover failed startup and authenticate at DOM readiness`
plus immediately documented gotchas `aebcc551d`, `a84b4fd59` and `63c0a0992` are
pushed to `origin/main`. Exact-range release fragment preview, local identity,
whitespace and fork-target checks pass. Post-push fetch confirms clean tree,
HEAD/origin SHA `edf255ad2db589c46ad2f92880abfea07f3b507a`, parity 0/0. No tag,
release, deployment or workflow change. Hindsight durable evidence is pending.

Batch evidence: 1,086 Web tests, 23 full player browser cases, 5,321 unit /
74 smoke / 284 integration; browser TypeScript, Web/repository lint, frontend/
Release build, bundle/output/CSRF/anonymous/identity gates pass. Two existing
Release support warnings remain. Controlled actual-browser host/follower native
rejection and decoded 503 recovery pass. Six current-source OS/CDP resource
windows pass; their workload and unknown ancestry boundary are documented.

Full player goal remains active. Next: force native graph resume/pause races with
negative tests and make shared lifecycle ordering follow current playback intent;
verify 900-second listed-host/capability expiry and tab ownership; then proceed
to distributed-state/index, resource/format/device/accessibility validation.
## Update 2026-09-28 18:19 UTC
## Player Light-theme focus contrast — 2026-09-29 01:45 UTC

Added visible keyboard focus to player-dialog form fields and a brighter focus
outline for dark player surfaces under the Light theme. Chromium, host Firefox
and WebKit each pass the real queue-modal contrast regression at 3:1 or higher.
The full 24-case suite passes in Chromium and Firefox; WebKit passes 22 with its
two unsupported APIs skipped. Strict E2E TypeScript and the Web production build
pass. The 1,094 Web unit tests, Web lint, `./bin/lint`, and `dotnet test` (5,346
unit, 74 smoke, 284 integration) also pass. The release fragment, changelog,
quality audit and task record are updated; exact-range release preview and
publication checks remain.

Next Steps: validate the release-note range from `.329`, verify fork and
identity checks, commit and push the complete player batch including its
separately committed gotchas. Continue full player
Tab order/screen-reader validation, codec cancellation, physical device checks,
sustained resource budgets, WAN behavior and reciprocal-transfer admission. No
tag or deployment was created.

## Main player focus controls — 2026-09-29 02:10 UTC

The Light-theme dialog field fix now includes the main player's visible form
controls. Volume, playback speed and seek had a one-pixel black browser-native
outline on charcoal surfaces; they now render an opaque three-pixel ring from
the player theme token. The browser test measures at least 3:1 on the modal and
main control surfaces in Chromium, Firefox and WebKit. Full Chromium and Firefox
player suites pass 24/24; WebKit's focused regression passes, and its complete
suite previously passed 22 with two capability skips. Strict E2E TypeScript and
Web production build pass. All 1,094 Web unit tests, Web lint, and `./bin/lint`
pass. Full `dotnet test` (5,346 unit, 74 smoke, 284 integration) passed before
this frontend-only follow-up; backend files did not change.

Next Steps: validate both post-`.329` fragments, verify GitHub target and
identity, commit and push the control-focus follow-up plus separately committed
gotchas. Continue full Tab order/screen-reader, device, codec cancellation,
resource, WAN and reciprocal-transfer audits. No tag or deployment.

## Player resource cycle and visualizer teardown — 2026-09-29

The current batch adds the opt-in queue/analyzer/output/PiP/navigation/
Butterchurn resource cycle soak and explicitly releases Butterchurn audio and
WebGL resources on teardown or initial preset failure. Browser verification
checks all 51 context-loss events and the actual low-resource context attributes.
The 50-cycle run passes with a 60-second natural settle. JS heap is below the
warmed sample afterward, but renderer PSS is still about 156 MiB above warmup;
connected player DOM is stable while CDP node/listener counters remain elevated.
The 20-cycle visualizer-only profile settles below its warmed heap/PSS values.
These measurements do not close lifetime resource validation.

Current files: `src/web/src/components/Player/visualizers/butterchurnEngine.js`,
its focused test, `src/web/e2e/player-resources.spec.ts`, and
`docs/dev/player-resource-measurement.md`. Raw reports remain ignored under
`.local/player-resource-evidence/`.

Final gates pass: 1,102 Web tests / 171 files, Web lint, `./bin/lint`, all .NET
tests (5,346 unit, 74 smoke, 284 integration), strict resource-spec TypeScript,
the 29-case Chromium PlayerBar browser suite and 50-cycle full resource soak.
Fork-target and local-identity checks pass. Next Steps: preview the exact release
range from `.329`, commit/push after review, then continue retained renderer-PSS
attribution, screen-reader and cross-engine/device/WAN/reciprocal-transfer audit
items. No tag, release or deployment is authorized.

## Player playback status announcements — 2026-09-29

The player now renders one polite, atomic screen-reader status in hidden,
expanded and compact layouts for track selection, play, pause, sustained
buffering, finish, Stop and playback error. Buffering waits 1.2 seconds;
ordinary position updates never change the region. Full Web tests pass 1,103/171,
PlayerBar Chromium browser tests pass 29/29, strict E2E TypeScript, Web lint,
repository lint and all .NET tests (5,346 unit, 74 smoke, 284 integration) pass.
Actual assistive-technology speech has not been measured. Next: finalize exact
release preview, commit and push this batch, then continue cross-engine speech,
physical devices, WAN/radio and lifetime-resource attribution. The player goal
remains active; no tag or deployment is authorized.

## Player radio network and native resource evidence — 2026-09-29

This batch adds a 60 ms per-stream-chunk delay in each direction on the real
loopback mesh TCP path while preserving the browser bandwidth/latency profile.
It verifies bidirectional traffic, buffering, seek recovery, listener snapshot
replacement and host-session fencing. The four non-soak radio network workflows
pass together in Linux Chromium. Test assertions now scope the visible radio
error separately from the mirrored live announcement and tolerate additional
live connections in the reused multi-peer harness. Temporary proxy peers are
closed; host-session fencing uses an isolated E/F pair. Gotcha `0z1260` records
the fixture-lifetime rule.

The 15-minute native PCM resource sample is documented in the player quality
audit. Its per-state CPU/PSS/renderer/heap values are a browser-specific
baseline; portable limits and a multi-hour plateau remain unfinished. Strict
E2E TypeScript, all 1,105 Web tests, Web lint, repository formatting lint, the
radio network suite and backend test gate pass. The local proxy is not a WAN
emulator.

Next Steps: continue the open player audit in `docs/dev/player-quality-audit.md`:
actual assistive-technology speech, supported cross-engine codec retry,
physical media controls/output routing, portable CPU/memory budgets, a
multi-hour resource plateau, WAN testing and reciprocal transfer admission.
The Player initiative remains active. Do not create a tag or deployment.
## Current task — Whole-product UX and engineering remediation — 2026-10-02

The user approved a whole-product, staged remediation: preserve supported
features, routes and API behavior; retain Iris; redesign core journeys; keep
changes reviewable. Initiative recorded in Hindsight as
`kp-476b076044154fcabbdd1590d0286de7`.

Phase 0 / first batch: the root README had regrown into a large feature
catalogue after an earlier maturity-first cleanup. Reconciled README and
Getting Started around the core Soulseek workflow, experimental feature
maturity, and canonical inventory/status docs. Fixed stale bind-exposure wording
in the README source draft, updated the feature maturity recount, and adjusted
coherence audits/backlog to catch future drift. Release note added. Search now
groups eight optional music discovery panels under one collapsed section while
respecting their existing saved-open state. Collections no longer runs stale
debug side effects during route rendering.

Search now explains the disconnected state and links to System -> Options;
connection progress gets separate copy. Its 375 px layout has no horizontal
overflow and its settings link works by keyboard. A 15-case isolated E2E
walkthrough covers Search state, Search page grouping, Downloads -> Browse
destination/queue handoff, Messages v2 surface, System pages, Library and player
readiness. A second, local-only Soulseek journey now proves a live mesh search
result appears in Search, a selected file completes through the peer transfer
path, and messages send and arrive between two loopback nodes. It uses a pinned
local Soulfind simulator; no public peers are contacted.

Mesh results now identify their source and route per-file downloads according
to available content IDs. The E2E harness can pin peer endpoints for the life
of the test, avoiding expiry of the ordinary 60-second address cache during a
long browser transfer. The core journey exercises the connected Search flow at
320 px, submits with Enter, selects the share-relative file checkbox with
Space, completes the transfer, and verifies both Messaging views fit without
horizontal scrolling. Shared Search/Browse file checkboxes expose accessible
names for the file path and directory-wide selection scope. The top navigation
uses a full-width primary row and a full-width utility row at 480 px and below;
the four core route links and System action fit at 320 px, and the other grouped
destinations remain horizontally reachable.

Gotchas `0z1316`–`0z1325` were committed separately, including the address
override lifetime, preserved stream error contract, release-note slug,
accessible file-selection names, browser locator path matching, and waiting
for settled route content before layout measurements, navigation link targeting,
and utility item bounds. Gotcha `0z1326` records that route-changing System
section items must expose keyboard link semantics. Gotcha `0z1327` records that
populated transfer grids need a scrollable, focusable mobile container. Both
entries were committed separately. Gotcha `0z1328` records the validated
30–400-character release-note body limit; it was committed separately.

System section navigation now renders as router links with the existing active
menu treatment. Enter moves from System Info to Network & Mesh. Focused E2E also
confirms System overview/options and the Downloads-to-Browse handoff fit a
320 px viewport without page-level horizontal overflow. The Downloads and
Uploads transfer roots also fit at 320 px and their route links work by
keyboard.

The populated Transfers grid previously clipped its 920 px minimum-width
columns on mobile. Its table wrapper now provides labeled horizontal scrolling
with focus and Left/Right Arrow support; the Playwright regression covers a real
transfer row and verifies that the page itself remains within 320 px.
The 320 px Browse check also opens the Network and Sharing grouped popups and
checks that all destination links remain within the viewport.

The primary core routes and grouped Discover/Network/Sharing navigation now
live in `src/web/src/components/PrimaryNavigation.jsx`; App retains the
connection, theme and utility-menu state. The grouped-navigation browser check
and App component tests pass after extraction. This is internal-only work.

The 320 px route sweep now checks visible content markers for 13 additional
primary routes; every empty/disconnected state rendered without page-level
overflow. The unknown-route fallback no longer writes browser globals, schedules
a DOM probe, logs an error, or briefly renders a red debug banner. Its E2E now
waits for the actual Collections root rather than reading window flags. Gotcha
`0z1329` records why runtime route components must stay free of test diagnostics
and was committed separately as `dcf9f8db4`.

Current validation: Web suite 1,120/1,120; App tests 39/39; responsive UI E2E
6/6; strict E2E TypeScript; full Web lint; production build and bundle check;
`./bin/lint`; local identity check; whitespace check; and exact release-note
preview for all four user-facing fragments. The initial combined .NET test run
had 14 transient DNS/socket failures in its unit stage; a full unit rerun passed
5,349/5,349, while the same run's smoke and integration suites passed 74/74 and
284/284. The targeted rerun also passed all 17 matching cases. Vite's existing
config-loader and large-chunk warnings remain. Product edits remain in the
worktree; only the gotcha documentation has been committed.

Next: test populated table/card states at narrow widths on Collections, Share
Groups, Shared with Me, and Wishlist, then extract the next frontend boundary
in a behavior-preserving batch. Player gaps remain in
`docs/dev/player-quality-audit.md`. Do not create tags/releases/deployments.
The whole-product initiative remains active.

## Current state — Product UX remediation — 2026-10-02 21:58 UTC

Populated Collections, Share Groups, Shared with Me, and Wishlist states fit at
320 px; any table wider than the viewport stays in a labeled, keyboard-
focusable horizontal scroll area. Connection actions have explanatory tooltips
and accessible names. Pending Action now links over its full row to System Info.

App's primary navigation, endpoint migration notice, connection status item,
and route definitions now live in separate components. Removed the no-op
`withTokenCheck`; session gating still happens in App. Release preview includes
the five current fragments. Validation passed: 1,125 Web tests, App tests
40/40, responsive UI E2E 8/8, strict E2E TypeScript, Web lint, production
build, repository lint, identity audit, and diff checks. No product commit,
tag, release, or deployment was created.

Next: check remaining top-row utility actions (theme/palette, update notice,
logout) and populated System states for keyboard access, useful labels and
narrow-screen behavior. Continue the broader product maturity and accessibility
audit; the goal is still active.

## Current state — System Info and utility actions — 2026-10-02 22:32 UTC

Theme/palette controls are extracted and described. Update notices now announce
the available version and expose readable release details; logout has an
explained trigger and cancelable confirmation. System Info opens with a
responsive overview of Soulseek connection, version, and pending actions, with
the raw state snapshot tucked into an advanced disclosure. The diagnostic YAML
wait no longer disables unrelated actions. Recorded gotcha `0z1330` in a
standalone docs-only commit.

Validation passed: all 1,135 Web tests, all 10 UI regression E2E tests, strict
E2E TypeScript, full Web lint/build, `./bin/lint`, and `dotnet test` (74
application, 5,349 unit, 284 integration). The seven-fragment release preview,
local-identity scan, and whitespace check passed. The optional live UI audit
could not log in to the already-running local instance (HTTP 400); no further
credentials were guessed. Product edits remain uncommitted. No release, tag, or
deployment was created.

Next: audit populated System panels beyond Info and continue the shared
control/keyboard review across core discovery, messaging, sharing, and settings
routes. Keep the whole-product initiative active.
## Current state — System Shares keyboard and mobile behavior — 2026-10-02 22:43 UTC

Configured share contents now open from a named button, without placeholder
fragment navigation. The six-column table is in a labeled, keyboard-focusable
horizontal scroll region. At 320 px, the new populated-route browser check
confirms that the region contains overflow, the page does not overflow, and
Enter opens the contents modal while leaving the route unchanged. Gotcha
`0z1331` is recorded in a standalone docs-only commit; `BUG-20261002-105` is
Verified.

Validation passed: 1,136 Web tests, 11 UI regression browser tests, strict E2E
TypeScript, Web lint, local-identity scan, whitespace check, and an exact
eight-fragment release preview. The whole-product goal remains active.

Next: audit populated System Network and other operational panels, then continue
the shared keyboard/control review across discovery, messaging, sharing, and
settings routes. Product edits remain uncommitted; no release, tag, or
deployment was created.
## Current state — System Network dashboard actions — 2026-10-02 23:01 UTC

Mesh sync now distinguishes success from the helper's resolved error result and
preserves the server reason. Compact Sync controls expose a descriptive name
and tooltip. The first-run public DHT exposure notice uses a real dismiss
button; Enter activation persists the user's existing consent choice. A
populated route check confirms these actions and data remain usable at 320 px
without page-level overflow. Gotchas `0z1332` and `0z1333` are committed alone;
`0z1334` records the user-event clipboard test setup. Network bugs 106–108 are
Verified.

Validation passed: 1,139 Web tests, 12 responsive UI E2E tests, strict E2E
TypeScript, Web lint/build, `./bin/lint`, and .NET tests (74 application,
5,349 unit, 284 integration). Exact nine-fragment release preview, identity
scan, and diff checks passed. Product changes remain uncommitted. No release,
tag, or deployment was created.

Next: continue the populated System-panel audit, with Jobs/Security and other
operational routes, then continue keyboard/control coverage across remaining
discovery, messaging, sharing, and settings flows. The whole-product goal stays
active.

## Current state — System Jobs keyboard and mobile behavior — 2026-10-02 23:19 UTC

System Jobs actions now have descriptive names and tooltip guidance. The swarm
visualization has an explicit keyboard close button. Analytics and swarm cards
stack on narrow screens, filters wrap, and the job list is a focusable,
horizontal scroll region. Populated 320 px browser coverage verifies no page
overflow, tooltips, keyboard dialog dismissal, and table scrolling. Jobs bugs
109 and 110 are Verified.

Validation passed: all 1,139 Web tests, all 13 UI regression browser tests,
strict E2E TypeScript, Web lint/build, `./bin/lint`, and .NET tests (74
application, 5,349 unit, 284 integration). Exact preview for ten post-`.333`
fragments, local identity scan, diff check, and index-clean check passed.
Continue with the populated System Security and operational panels, then
remaining discovery, messaging, sharing, and settings controls. Product edits
remain uncommitted; no tag, release, or deployment was created.

## Current state — System Security responsive status and controls — 2026-10-02 23:44 UTC

System Security now lays out four populated metrics in a readable 2×2 grid at
320 px. Status refresh, adversarial settings refresh, transport/Tor tests,
settings save, and padding/bridge list controls have descriptive names and
tooltips; browser coverage activates refresh and list actions with Enter and
checks button bounds, label geometry, and page overflow. Existing opt-in
defaults remain intact. Bugs 111 and 112 are Verified; gotchas 1335 and 1336
are in the known-gotchas record.

Validation passed: 1,139 Web tests; 14 UI regression browser tests; strict E2E
TypeScript; Web lint/build; `./bin/lint`; and serial .NET suites (74
application, 5,349 unit, 284 integration). The parallel .NET run had one
load-sensitive router test failure; isolated and serial reruns passed. Exact
11-fragment release preview, identity scan, and whitespace check passed, and
the index is clean. Continue the populated operational-panel audit and
remaining discovery, messaging, sharing, and settings controls. Product edits
remain uncommitted; no release, tag, or deployment was created.

## Current state — System Mesh and Bridge narrow-screen controls — 2026-10-03 00:05 UTC

System Mesh's manually activated rendezvous actions now explain their public
and network effects and expand to full-width touch targets on narrow screens.
The existing server opt-in gate remains unchanged, and visible button text
continues to supply accessible names. Populated 320 px browser coverage checks
all three Popups, keyboard candidate lookup through mocked APIs, and action
bounds. The populated Bridge route also has a no-overflow guard for its six
metrics and a long connected-client row; inspection confirmed its existing
actions already had helpful Popups. Bug 113 is Verified; gotchas 1337 and 1338
are recorded.

Validation passed: 1,139 Web tests; 16/16 responsive UI browser tests; strict
E2E TypeScript; Web lint/build; `./bin/lint`; and `dotnet test` (74 application,
5,349 unit, 284 integration). The 12-fragment release preview, identity scan,
whitespace check, and clean-index check passed. Existing Vite chunk/config
warnings and .NET tooling framework-support warnings remain. Product changes
remain uncommitted; no tag, release, or deployment was created.

Next: continue with remaining populated System operational and diagnostic
panels, then continue keyboard/control review across discovery, messaging,
sharing, and settings. The whole-product goal remains active.

## Current state — System Logs recovery and mobile controls — 2026-10-03 00:54 UTC

System Logs now owns its SignalR connection and stops it on route unmount.
Startup and terminal failures have a retry action; reconnecting retains buffered
records. Severity controls have Popup guidance, descriptive names, Fomantic
toggle semantics, and a wrapping mobile grid. Long records use a labeled,
keyboard-scrollable table with preserved whitespace. System Info's delayed YAML
serialization timer now clears on unmount. Bugs 118–122 are Verified; gotchas
`0z1339`–`0z1341` are recorded.

Validation passed: 1,149 Web tests; 19/19 responsive UI browser tests; strict
E2E TypeScript; Web lint/build; `./bin/lint`; and `dotnet test` (74 application,
5,349 unit, 284 integration). The exact 15-fragment preview, identity scan, and
whitespace check passed. Existing Vite config/chunk and .NET tooling warnings
remain. Gotchas `0z1339`, `0z1340`, and `0z1341` were committed in separate
docs-only commits `718bb1470`, `5aea74de0`, and `ff8f999ad`. Product changes
remain uncommitted; no release, tag, or deployment was created.

Next: audit populated System Data, Files, Library Health, and Admin Policies,
then continue shared action, state, and keyboard review across discovery,
messaging, sharing, and settings. The whole-product goal remains active.

## Prior state — System Events diagnostics and responsive table — 2026-10-03 00:31 UTC

System Events now keeps wide records in a labeled keyboard-scrollable region,
preserves formatted JSON payloads, and exposes event IDs as focusable controls
with Popup guidance. Failed pages have an in-view Retry action, and stale page
requests cannot replace the selected page. Bugs 115–117 are Verified.

Validation passed: 1,143 Web tests; 18/18 responsive UI browser tests; strict
E2E TypeScript; Web lint/build; `./bin/lint`; and `dotnet test` (74 application,
5,349 unit, 284 integration). The 14-fragment release preview, local-identity
scan, and whitespace check passed. Existing Vite config/chunk and .NET tooling
warnings remain. No product files are committed; no tag, release, or deployment
was created.

Next: audit populated System Logs and remaining operational/diagnostic pages,
then continue keyboard/control review across discovery, messaging, sharing, and
settings. The whole-product goal remains active.

## Prior state — System Metrics recovery and responsive table — 2026-10-03 00:15 UTC

System Metrics refresh is now a guided button, and a failed request keeps an
in-page guided Retry action. KPI metrics use a wrapping grid, and the Prometheus
details table lives in a labeled keyboard-scrollable region instead of expanding
the page. Bug 114 is Verified. The populated 320 px E2E recovers from a mocked
503 with Enter, checks metric label geometry, scrolls the details table with
ArrowRight, and uses refresh with keyboard activation.

Validation passed: 1,141 Web tests; 17/17 UI regression browser tests; strict
E2E TypeScript; Web lint/build; `./bin/lint`; and `dotnet test` (74 application,
5,349 unit, 284 integration). The exact 13-fragment release preview, identity
scan, whitespace check, and index-clean check passed. Existing Vite and .NET
tooling warnings remain. Product changes remain uncommitted; no release, tag,
or deployment was created.

Next: continue with populated System operational/diagnostic pages, then shared
keyboard/control review across discovery, messaging, sharing, and settings.
The whole-product goal remains active.

## Current state — System Data and System Files recovery — 2026-10-03 01:27 UTC

System Data now explains completed-transfer cleanup scope, restores its action
after API errors, and keeps cleanup available for retry. System Files now has
keyboard-operated directory navigation, Popup guidance for delete and
navigation actions, retryable listing and delete errors, refresh after a
successful delete, guarded async listing results, and a labeled mobile table
scroll region. The mount-time root reset no longer cancels the first listing;
gotcha `0z1343` is recorded in ADR-0001 and committed as `75b53c2ed`.

The MediaCore workflow-focus test now uses awaited `userEvent`, and the Player
rejection test waits for the asynchronous audio-graph suspension. Bugs
`BUG-20261003-123` through `BUG-20261003-130` are Verified; gotchas `0z1343` to
`0z1345` were committed as `75b53c2ed`, `f230899dc`, and `cdf52826a`.

Validation passed: 1,156 Web tests; 21/21 responsive UI browser tests; strict
E2E TypeScript; Web lint/build; `./bin/lint`; and `dotnet test` (74 application,
5,349 unit, 284 integration). The exact 17-fragment release preview from
`2026093022-slskdn.333`, local-identity scan, whitespace check, and clean-index
check passed. Existing Vite config/chunk and .NET tooling warnings remain.
Product changes remain uncommitted; no tag, release, or deployment was created.

Next: audit populated System Library Health and Admin Policies, then continue
shared keyboard/control review across discovery, messaging, sharing, and
settings. The whole-product goal remains active.

## Current state — System Library Health and Admin Policies — 2026-10-03 02:48 UTC

Library Health now separates loading saved results from starting a recursive
scan, invalidates report state when the path changes, retains the active scan
after polling errors/timeouts, and surfaces terminal failure details. Bounded
remediation reports its 25-issue cap, preserves later selections, and keeps
action feedback visible in the active pane. Admin Policies now uses a named
keyboard-scroll region for transfer-retention fields and blocks incomplete new
API-key or required-number drafts before serialization. Both pages explain
actions with Popup guidance and have populated 320 px browser coverage.

Bugs `BUG-20261003-131` through `BUG-20261003-141` are Verified. Gotchas
`0z1346` through `0z1350` were added to ADR-0001 and committed in ADR-only
commits `9b1a60b0f`, `b10ba6f53`, `a79e71d51`, `ded34e8d8`, and `c130b51fd`.
Full Web tests passed (1,166); responsive UI browser coverage passed (23/23);
strict E2E TypeScript, Web lint/build, bundle check, build-output check,
`./bin/lint`, and `dotnet test` passed (74 application, 5,349 unit, 284
integration). The 19-fragment release-note preview, local-identity scan, and
whitespace check passed. Existing Vite configuration/chunk and .NET tooling
framework-support warnings remain. Product changes are uncommitted; no tag,
release, or deployment was created.

Next: review shared action feedback, state recovery, and keyboard behavior in
Discovery, Messaging, Sharing, and Settings against populated user journeys.
The whole-product goal remains active.

## Current state — Discovery, Messaging, Sharing, and Settings recovery — 2026-10-03 04:29 UTC

This workflow batch is implemented. It adds visible request and action errors,
in-place retry, preserved drafts and prior data, correct empty/error/loading
states, accessible in-app forms, stale-request cancellation, guided controls,
and tooltip access for disabled buttons. Strict TypeScript validation now runs
before Playwright; the fixture path fix restores the real three-node share
stream case. BUG-143–164 are Verified; BUG-142 and BUG-165 are also Verified.

Validation passed: 1,193 Web tests (183 files), 23/23 responsive UI browser
regressions, the targeted three-node share-stream browser test, strict E2E
types, Web lint/build, bundle and build-output checks, repository lint, and all
.NET tests (74 application, 5,349 unit, 284 integration). Release-note preview,
identity scan, and whitespace check passed. A broad Playwright invocation was
stopped after unrelated Player host synchronization and 96 kHz radio stress
failures; one more radio scenario was interrupted. These are not counted as a
passing full E2E suite and remain with the separate Player audit. Existing Vite
and .NET tooling warnings remain. Product changes are uncommitted; only the
required ADR-0001 gotcha records were committed. No tag, release, or deployment
was created.

Next: execute populated multi-step Discovery, Messaging, Sharing, and Settings
journeys and reconcile the remaining route inventory/product-maturity work.
Keep the whole-product initiative and Player audit active.

## Current state — Loopback core journeys and Messaging fixture boundary — 2026-10-03 04:51 UTC

Core E2E now fails closed to a local Soulfind server: the test validates
`127.0.0.1` and the dynamic port, and the harness writes that endpoint directly
into each node's config. This prevents the old environment-variable mismatch
from falling back to the public Soulseek server. The 320 px Search-to-download
flow verifies the downloaded bytes; the Messages flow verifies an outbound
send and its local history. Strict E2E types and both loopback tests pass
(2/2, 29.4 seconds). The separate three-node share-stream test also passes.

Inbound private-message delivery is not verified by the pinned Soulfind
fixture: it sends a negative message ID that the protocol library rejects
before app persistence. `BUG-20261003-168` is Deferred until a valid fixture is
available; protocol validation remains intact. Bugs 166 and 167 are Verified.
The 1,193 Web tests, responsive browser cases, build/lint, and .NET suites from
the previous batch remain green. A broad Player E2E attempt still has separate
host-sync and 96 kHz radio failures; the Player audit remains open. Product
changes are uncommitted; only ADR-0001 gotchas were committed. No tag, release,
or deployment was created.

Next: exercise populated multi-step Discovery, Messaging, Sharing, and Settings
journeys; reconcile remaining routes and maturity work; source a protocol-valid
fixture for inbound PM validation. Keep the whole-product and Player audits
active.

## Current state — Experience settings behavior contract — 2026-10-03 05:12 UTC

The System Experience route previously showed 20+ saved preference choices,
but source usage found only `playerVisible` and
`searchAlbumCandidatesVisible` had runtime consumers. The UI and copied report
now expose only those two. Saving merges them into the existing browser object
so older keys survive; reset still clears browser-local experience preferences.
The explanatory copy and `docs/advanced-features.md` now state that hiding the
player stops current playback and clears its local queue. `BUG-20261003-169` is
Verified; ADR-0001 `0z1377` was committed separately in `286da456d` and updated
for the Semantic UI label interaction in `96e5867d6`.

Evidence: targeted Experience Settings and Search Detail suites pass (18 tests),
and the full Web suite passes (1,193 tests). The 320 px local no-connect browser
workflow passes (1/1): it saves the Player preference, reloads with the Player
hidden, restores it, and confirms the preference is checked in Settings. The
final strict E2E typecheck, Web lint/build/bundle/build-output checks, `./bin/lint`,
and all .NET tests (74 application, 5,349 unit, 284 integration) pass. Release
preview includes 21 fragments; local-identity, whitespace, and clean-index
checks pass. Existing Vite config/chunk and .NET tooling compatibility warnings
remain. Product changes remain uncommitted; ADR-only gotcha commits are
`286da456d` and `96e5867d6`. No release, tag, or deployment was created.

Next: run populated workflows for remaining Settings actions and the broader
Discovery, Messaging, and Sharing paths; reconcile route inventory and feature
maturity; then continue the separate Player quality audit. Inbound PM delivery
still needs a protocol-valid local server fixture.

## Route and maturity reconciliation — 2026-10-03 05:23 UTC

The generated API route inventory is current. Feature-coherence, README
maturity, roadmap-claim, and README-copy checks pass. These are consistency
checks; the canonical inventory still labels 51 features experimental, so they
do not prove those capabilities are release-ready.

Next: continue populated Discovery, Messaging, Sharing, and remaining Settings
journeys; continue the separate Player quality audit; find a protocol-valid
loopback fixture for inbound private-message delivery.

## Current state — Filesystem path-containment audit — 2026-10-03 08:46 UTC

The PathGuard call-site audit is complete for the current scope. Browsing and
file management, streaming and tag edits, local share resolution, mesh/relay
reads, regular and pod downloads, backfill writes, and transfer removal now
validate current paths against configured roots. Symlink regressions confirmed
and closed seven issues (`BUG-20261003-171`–`177`).

Validation passed: `dotnet test` (74 application, 5,380 unit, 284 integration),
`./bin/lint`, `scripts/check-path-containment.sh`, the release-note preview,
local-identity scan, and whitespace check. ADR-0001 gotchas `0z1393`–`0z1395`
are committed in docs-only commits. Product code and release notes remain
uncommitted; no tag, release, or deployment was created.

Next: continue the active whole-product plan with populated Discovery,
Messaging, Sharing, and Settings journeys, reconcile remaining route and
feature-maturity work, and continue the Player quality audit. Inbound PM
delivery still needs a protocol-valid local fixture.

## Current state — Mesh chunk path guard — 2026-10-03 09:00 UTC

The final path audit found that a peer mesh chunk request could read through a
stale cached FLAC-key path after its parent share directory was replaced by a
symlink. `MeshSyncService` now validates the current target against configured
share roots before opening it. The regression proved the prior read and now
verifies a rejected response. `BUG-20261003-178` is Verified.

Validation passed: full `dotnet test` (74 application, 5,381 unit, 284
integration), `./bin/lint`, `scripts/check-path-containment.sh`, and
`git diff --check`. ADR-0001 gotcha `0z1396` is committed separately.

Next: continue the active whole-product plan across populated Discovery,
Messaging, Sharing, and Settings journeys; reconcile remaining route and
feature-maturity work; continue the Player quality audit. Inbound PM delivery
still needs a protocol-valid local fixture. Product changes remain uncommitted;
no tag, release, or deployment was created.

## Current state — Content safety across receive paths — 2026-10-03 10:32 UTC

The shared content-safety policy now covers completed Soulseek downloads and
the pod/mesh search, HTTP collection backfill, relay, multi-source, and
VirtualSoulfind receive paths. Alternate receives stay in a private `.partial`
directory until verification accepts them; rejected data is quarantined or
removed. Full-instance testing caught a missing nested final directory during
publication; `PublishStagedFile` now creates and revalidates that destination,
with unit and two-node mesh regressions.

Validation passed: `dotnet test` (74 application, 5,391 unit, 285 integration),
`./bin/lint`, path containment, release-note preview, local-identity,
feature-coherence, README-maturity, roadmap-claim, `git diff --check`, and
README copy parity. The path-containment audit was updated for secure staging
and guarded publication. Gotchas `0z1398`–`0z1408` were committed in separate
docs-only commits. Product changes remain in the worktree; no product commit,
tag, release, or deployment was created.

Next: continue the active whole-product plan with populated Discovery,
Messaging, Sharing, and Settings journeys; reconcile remaining route and
feature-maturity work; continue the separate Player audit. Inbound private
message delivery still needs a protocol-valid local fixture.

## Current state — Populated journey browser regressions — 2026-10-03 10:40 UTC

The local-only core Soulseek browser script passed Search-to-download and
outbound private-message workflows across two nodes. Five focused browser
regressions also passed for Search discovery grouping, the Messaging v2 route,
populated Security and Admin Policies views, and populated Sharing/Wishlist
views at 320 px. All peer traffic used the pinned loopback Soulfind fixture.

The content-safety receive-path batch and its .NET validation remain verified.
Continue the whole-product plan through the remaining populated workflow and
feature-maturity review. Inbound private-message delivery remains deferred
until the local fixture uses a protocol-valid non-negative message ID.
## Current state — Issue #348 no-auth reload loop — 2026-10-03 14:00 UTC

The passthrough response interceptor no longer treats a 401 as an expired
session. Reproduced the original behavior against all three reported endpoint
families before the patch; the regression suite now passes 9/9 and still checks
that an expired JWT clears and reloads. Remote passthrough continues to require
an explicitly matching client CIDR; configuration docs now explain this.

Release candidate: `2026100314-slskdn.334`. The full release gate, tag build,
and published artifact verification remain pending. Continue the whole-product
UX and engineering remediation and Player quality audit after release; retain
the inbound private-message fixture follow-up.

## Continuation — 2026-10-04 03:24 UTC

The fail-closed loopback Soulseek journey was rerun from its repository script:
3/3 mapper tests and both rebuilt browser journeys pass, including recipient
private-message delivery through the Messages UI. The first run only exposed a
root-owned ignored Playwright result directory; the generated artifact was
repaired and the full rerun passed with fixture cleanup.

The Player audit already had final evidence for the reverse-directory
message-rate diagnosis, outbound RPC burst pacing, inbound quota boundaries,
and ongoing host-control publication. The matching open checkboxes in
`memory-bank/tasks.md` are now closed with those evidence references. The whole
Player audit remains active for real background timer throttling, WAN use,
physical devices, assistive-technology speech, sustained resource plateaus, and
the unexplained bootstrap interruption. Cross-node atomic party-ID claims also
remain unresolved; the current DHT has no compare-and-swap protocol.

Next: continue with an actionable product defect or validation gap from the
active remediation backlog. No release, tag, deployment, or product commit was
created.

## Vite config compatibility cleanup — 2026-10-04 03:38 UTC

The Vite config now uses the `.mjs` extension, and the ESLint ignore entry
matches. The build's advisory chunk threshold accounts for the existing lazy
MilkDrop preset bundle; the separate bundle guard still limits ordinary chunks
to 600 KB. The production build is clean, the lazy chunk remains excluded from
the initial player path, and the full Web suite passes 1,232/1,232. Bundle,
build-output, E2E type, Web lint and repository lint checks also pass.

The real hidden-tab timer-throttling requirement remains open. Neither isolated
desktop controls nor the in-app browser execution controls are exposed in this
session, so current visibility-event coverage is not being upgraded to a claim
about actual tab throttling.

Next: continue the whole-product remediation through code-backed issues and
validation gaps. Cross-node atomic Party ID claims remain unresolved; no
consensus/claim protocol has been implemented yet.

## 2026-10-04 — Peer connection follow-up

The #336 connection-count issue remains open. Static review found a default
60-second peer inactivity timeout and existing Debug lifecycle diagnostics;
the report captured only the first six seconds with diagnostics disabled.
Next measurement must sample baseline, one search, and expiry through at least
120 seconds before lifecycle behavior is changed. Continue other code-backed
remediation while that live-network evidence is unavailable.

## Current state — Publish `.338` and continue remediation — 2026-10-04 22:07 UTC

Stable release `.338` is published as
[`2026100421-slskdn.338`](https://github.com/snapetech-org/slskdN/releases/tag/2026100421-slskdn.338).
The hosted Release Gate passed on attempt 2 after one unrelated TLS overlay
test returned no connection on attempt 1; the exact test passed locally. The
release artifact verifier passed for all six archives, checksums, support
files, VPN helper, and bundled Web marker. Automated stable package metadata is
on `main`. Docker Main is still publishing and Launchpad is pending for `.338`;
the `.337` PPA job is also still in progress.

Confirmed the MonoTorrent framework question again: all first-party projects
under `src`, `tests`, and `tools` target `net10.0`, and MonoTorrent supplies a
compatible `net8.0` asset. No `.NET 6` project or selected package asset is
active, so no target-framework change is needed.

Ran the opt-in static-analysis target against the current Release compilation:
6,880 application types, 88 advisory findings, complete analysis, zero errors.
The 11 blocking calls, 17 process/SQL call sites, and 60 empty catches have
been classified in source context; review confirmed intentional sync
boundaries, configured process invocation, parameterized or fixed SQL, and
best-effort fallback/cleanup/telemetry paths. No source defect was confirmed.
The empty-catch rule remains syntax-only and the analyzer stays non-gating.

Next: verify the `.338` Docker manifest and complete Cloudron stable-image
metadata after Docker publication, monitor both PPA jobs, then continue the
whole-product work. Open items remain the T-908 sender/receiver fallback job
lifecycle, global Party ID claim semantics across disjoint DHT views, actual
background-tab throttling, WebKit Orca/physical assistive-technology evidence,
representative WAN and sustained-resource measurements, the originating
frontend `ERR_NETWORK_CHANGED` failure, and broad bug-council discovery queues.

### 2026-10-04 22:15 UTC — Verify `.338` image and Cloudron metadata

The published `.338` Docker manifest is an OCI index with both `linux/amd64`
and `linux/arm64` images. The guarded Cloudron update now records stable image
`2026100421-slskdn.338` as `2026.10.0421`; packaging metadata validation passes.
The GitHub Docker Main job is still reporting in progress, and the `.338` PPA
is pending. No service deployment was performed.

Next: continue the code-backed whole-product backlog while the `.337` and
`.338` Launchpad jobs finish. The remaining work is listed above and stays
open where it requires a new distributed ownership design or external browser,
WAN, device, or long-duration evidence.

## Current state — RateLimiter callback concurrency and next stable release — 2026-10-04 22:37 UTC

The MonoTorrent question is resolved: every first-party project under `src`,
`tests`, and `tools` targets `net10.0`; MonoTorrent `3.9.0-alpha.unstable.rev0000`
provides a compatible `net8.0` package asset, and no active `.NET 6` target or
selected asset exists. No framework change is required.

Fixed the callback concurrency defect in `Common/RateLimiter.cs`. Immediate,
timer, and flush-on-dispose callbacks now share the configured gate, and staged
delegate access is synchronized. Gotcha `0z1557` is already committed and
pushed separately. Focused callback coverage passes 8/8; full .NET passes
5,907 (74 application, 5,544 unit, 289 integration); `./bin/lint` passes.
The release fragment and changelog entry are committed and pushed. The staged
release check confirmed `docs/CHANGELOG.md` is authoritative; gotcha `0z1558`
is committed and pushed, and the changelog check passes.

Active discovery is not complete: callback/event candidates now total 210 and
red-team candidates 12,222; both remain open. Stable `.338` is published, its
Docker Omnibus Testers job completed, and its Launchpad PPA job is still
in progress. Continue code-backed remediation while publication runs; then
validate and cut `.339` through `scripts/create-release-tag.sh` after rechecking
the GitHub target. Remaining evidence/design work includes T-908 sender/receiver
fallback lifecycle, global Party ID ownership across disjoint DHT views, real
background-tab timer throttling, WebKit Orca/physical assistive-technology
validation, representative WAN/resource measurements, and the original
frontend `ERR_NETWORK_CHANGED` cause.

## Current state — Retry notification boundary and `.339` preparation — 2026-10-04 22:54 UTC

Fixed the second confirmed callback defect: `Retry.Do` now invokes `onRetry`
outside the operation failure handler, so a notification exception is not
counted as an operation failure or attempt. Gotcha `0z1559` is committed and
pushed. `RetryTests` passes 4/4, the full .NET suite passes 5,908 tests (74
application, 5,545 unit, 289 integration), and `./bin/lint` passes. Its release
fragment and changelog bullet are ready with the limiter fix.

Stable `.338` has published its core artifacts and both Docker images; its
Launchpad PPA job is the only release job still running. Keep `.339` untagged
until that source publication completes. Recheck GitHub target and branch sync,
move the shipped Unreleased bullets into a dated `.339` section, validate the
release note range, and then run the guarded tag helper. Continue the open
whole-product backlog after release; the 210 callback and 12,222 red-team
candidates are discovery queues, not closed inventories.

## Current state — Sanitize request and security-event diagnostics — 2026-10-04 23:37 UTC

Removed query-bearing `RawTarget` from static-file and security-middleware
logging, escaped request paths at web diagnostic call sites, and sanitized
security-event message/IP/user fields at the logging boundary while retaining
the original event for the feed. The full .NET suite passes 5,910 tests and
`./bin/lint`, active-backlog, local-identity, and whitespace checks pass.
Remaining broad discovery queues are open at 210 callback/event, 487
remote-text, 12,222 red-team, and 821 mutable-ownership candidates. Stable
`.338` core artifacts, Docker images, and Launchpad PPA publication are all
complete. Prepare `.339` from the three post-`.338` release notes after pushing
the validated security-event log change.

## Current state — External diagnostic escaping and `.339` verification — 2026-10-04 18:12 CST

Extended diagnostic escaping to user and peer filenames, FTP paths/errors,
share-grant sender IDs, peer/pod/channel identifiers in PodCore, decoder
stderr, staged paths, and swarm output paths. Regressions cover filename,
peer-ID, and decoder CR/LF input. Corrected a stale integration-test comment
from `net8.0` to `net10.0`. The MonoTorrent package resolves `lib/net8.0` for
the app's `net10.0` target; all first-party projects under `src`, `tests`, and
`tools` already target `net10.0`.

Focused logging tests pass 31/31; full Release tests pass 5,913 (74 app,
5,550 unit, 289 integration); lint, active backlog, identity, and whitespace
checks pass. `.339` is published, and all six release archives, published
checksums, VPN helper, and bundled Web marker pass artifact verification. Its
Docker Main and PPA jobs are still running. Gotcha `0z1564` was committed and
pushed separately; the remaining implementation, release note, and updated
backlog counts are not yet committed. Current queues are 210 callback/event,
486 remote-text, 12,229 red-team, and 821 mutable-ownership candidates.

Next: commit and push the validated external-log batch, preview its release
note range from `.339`, then continue narrowing code-backed remediation queues
before cutting the next stable release. T-908 sender/receiver lifecycle,
cross-DHT Party ID ownership semantics, background-tab throttling, WebKit and
physical assistive-technology evidence, representative WAN/resource evidence,
and the original frontend `ERR_NETWORK_CHANGED` cause remain open.
## Current state — Continue remediation after `.340`; capability diagnostics complete — 2026-10-05 06:22 UTC

Stable `.340` is published as
[`2026100505-slskdn.340`](https://github.com/snapetech-org/slskdN/releases/tag/2026100505-slskdn.340).
Its six application archives and checksums, support assets, VPN helper,
bundled Web marker, and Linux version were verified. The hosted Docker Main
publisher and Launchpad PPA publication are still running.

Capability discovery diagnostics now escape peer usernames, remote paths,
client/version metadata, and full exception details only at log boundaries.
Requests, parsed content, and peer-cache values retain their original input.
The regression suite covers successful discovery, download failure, global
policy rejection, and the capability cache. Commit `be3e51245` contains this
implementation, tests, release fragment, changelog, task status, and active
backlog refresh. Focused capability tests pass 32/32; the full Release .NET
suite passes 5,942 (74 application, 5,579 unit, 289 integration). Repository
format lint, active-backlog, local-identity, and whitespace checks pass.

Every first-party project under `src`, `tests`, and `tools` targets `net10.0`.
MonoTorrent `3.9.0-alpha.unstable.rev0000` resolves its compatible
`lib/net8.0` assets; no MonoTorrent `.NET 6` asset is selected. The old ADR
reference was historical. Other dependencies may expose compatible lower-TFM
assets without changing the application target.

Current active discovery queues are 25 async-void examples, 0 silent catches,
211 callback/event candidates, 435 remote-text candidates, 12,257 red-team
candidates, and 826 mutable-ownership candidates. These are review queues, not
confirmed bug totals. T-908 fallback lifecycle, distributed Party ID claims,
actual hidden-tab throttling, physical assistive-technology use, representative
WAN/resource evidence, and the original frontend `ERR_NETWORK_CHANGED` cause
remain open. The local gotcha and capability commits have not yet been pushed.

Next: continue the subsystem-by-subsystem diagnostic review and code-backed
product fixes, refresh queue classifications and release documentation, then
push the complete validated tree and cut the next stable release. Do not mark
the whole-product initiative complete while implementation or required
external evidence remains open.

## Current state — Commit remediation records; prepare `.340` release — 2026-10-05 05:43 UTC
## Current state — Continue remediation after `.340`; Pod diagnostics complete — 2026-10-05 06:40 UTC

Stable `.340` is published as
[`2026100505-slskdn.340`](https://github.com/snapetech-org/slskdN/releases/tag/2026100505-slskdn.340).
The six application archives/checksums, Docker Main image, support assets,
VPN helper, bundled Web marker, and Linux version were verified. All release
jobs have completed except Launchpad PPA publication, which is still waiting
for Launchpad.

The capability discovery log fix is committed as `be3e51245`; the Pod native
API, storage, signing, and router diagnostics fix is `2fc2d82a5`. Pod route and
message IDs are escaped at log boundaries. Exception output keeps escaped
stack details, but redacts request search text, message bodies, and private
keys if present. Requests, routing values, cache values, and parsed capability
metadata remain unchanged. The `.340`-to-HEAD release-note preview contains
both new security bullets.

Validation passes: focused capability suite 32/32; focused Pod controller and
router suites 52/52; full Release .NET suite 5,946 (74 application, 5,583
unit, 289 integration); `./bin/lint`; active-backlog, local-identity, and
whitespace checks. Discovery queues remain open at 211 callback/event, 434
remote-text, 12,260 red-team, and 826 mutable-ownership candidates.

Every first-party project under `src`, `tests`, and `tools` targets `net10.0`.
MonoTorrent `3.9.0-alpha.unstable.rev0000` resolves `lib/net8.0` assets that
are compatible with the .NET 10 app. No selected MonoTorrent asset or project
targets `.NET 6`; the old ADR reference was historical. Lower-TFM assets from
other compatible dependencies do not change the application target.

The whole-product initiative remains open. Continue classifying and fixing
confirmed log boundaries, then the remaining code-backed product issues.
T-908 fallback lifecycle, cross-node Party ID claims, actual hidden-tab
throttling, physical assistive-technology use, representative WAN/resource
evidence, and the original frontend `ERR_NETWORK_CHANGED` cause remain
tracked. Local remediation commits are not yet pushed. After the work
and release gates are complete, push the full branch and cut the next stable
release; do not retag immutable `.340`.

## Current state — Continue remediation after `.340`; capability diagnostics complete — 2026-10-05 06:22 UTC

## Current state — Continue whole-product remediation after `.340`; mesh and security diagnostics complete — 2026-10-05 07:06 UTC

Commit `a0ad7b060` sanitizes mesh sync, Pod verification, ban tracking, and
metadata search diagnostics; five regressions cover escaped log output and
unchanged behavior inputs. Separate gotchas `0z1608` and `0z1609` document the
cross-boundary log review and generated route-inventory update. Full Release
.NET tests pass 5,951 (74 application, 5,588 unit, 289 integration); focused
coverage passes 61/61. `./bin/lint`, .NET runtime matrix, active backlog,
local-identity, and whitespace checks pass. The `.340` to HEAD release-note
preview contains three validated security fragments.

The route inventory is current. The remediation baseline passes all local
static checks and intentionally stops at its final branch-sync guard: local
`main` is 13 commits ahead of `origin/main`, including `.340` release metadata
integration and unpushed remediation commits. Rebase completed without dropped
changes. Do not push until the user's broader remediation work is complete.

Stable `.340` artifacts and Docker Main are verified. Its Launchpad PPA job is
still waiting on publication (last checked 07:05 UTC). Do not create the next
tag yet. First-party projects under `src`, `tests`, and `tools` target
`net10.0`; the app resolves MonoTorrent's compatible `net8.0` asset. The
remaining `net6.0` mention describes the older, already-upgraded dependency.
Vendored slskNet.Runtime source retains .NET Standard targets for compatibility;
its separate tests/examples target .NET 8 and are not part of the slskd
solution.

Next: continue the confirmed diagnostic sweep, then the code-backed product
work. T-908 fallback job lifecycle, cross-node Party ID ownership, actual
timer throttling in hidden tabs, WebKit and physical assistive-technology
evidence, representative WAN/resource evidence, the original frontend
`ERR_NETWORK_CHANGED` cause, and broad discovery queues remain open. Push all
local commits and dirty/unrelated work, rerun the branch-sync release gate,
then cut and verify the next stable release when implementation is complete.
## Current state — Continue whole-product remediation; prepare next stable release — 2026-10-05 07:39 UTC

Stable `.340` is published and its hosted workflow completed successfully.
The mesh overlay batch in `a679706c8` fixes numeric mesh message dispatch in
both connection directions and escapes remote overlay diagnostics. Focused
loopback coverage passes 1/1, SecureMessageFramer tests pass 7/7, and full
Release .NET tests pass 5,952 (74 application, 5,589 unit, 289 integration).
`./bin/lint`, the .NET runtime/package matrix, active backlog, local identity,
whitespace, and `.340`-to-HEAD release-note preview all pass. Current queues:
211 callback/event, 431 remote-text, 12,263 red-team, and 827 mutable ownership.

Every first-party project under `src`, `tests`, and `tools` targets `net10.0`.
MonoTorrent `3.9.0-alpha.unstable.rev0000` selects the compatible
`lib/net8.0` NuGet asset. The `.NET 6` reference is historical, not an active
project or selected package target; vendored slskNet.Runtime remains on
.NET Standard for compatibility.

Continue the full-product initiative before pushing or cutting the next stable
release. Start with T-908 sender/job lifetime and cancellation integration,
then distributed Party ID ownership. Keep actual hidden-tab throttling,
WebKit/physical assistive-technology speech, WAN/resource evidence, the
frontend `ERR_NETWORK_CHANGED` root cause, and broad candidate queues open
until their code or evidence exists. Final push/tag remains authorized by the
user, but run the complete release gate on the final tree before publishing.

## Previous state — Commit remediation records; prepare `.340` release — 2026-10-05 05:43 UTC
## Current state — Continue remediation after `.340`; preserve signal cancellation — 2026-10-05 07:55 UTC

Stable `.340` completed its hosted workflow, including Launchpad publication.
The current SignalBus change propagates caller-requested cancellation instead
of logging it as a failed transport and attempting fallback. The focused
SignalBus suite passes 18/18; the full Release .NET suite passes 5,953 (74
application, 5,590 unit, 289 integration), and `./bin/lint` passes. The
implementation, regression, release fragment, changelogs, and task/progress
records are ready to commit; ADR-0001 gotcha `0z1613` is already committed.

All first-party app, test, and build-tool projects target `net10.0`.
MonoTorrent selects its compatible `lib/net8.0` package asset. Historical
`.NET 6` references do not describe the current dependency graph.

Continue the code-backed whole-product remediation. T-908 still lacks a
production sender/job lifecycle and safe end-to-end cross-peer fallback;
cross-node Party ID uniqueness lacks a shared atomic authority; hidden-tab
throttling, WebKit/physical assistive-technology speech, representative
WAN/resource behavior, the original frontend `ERR_NETWORK_CHANGED` cause,
and broad discovery queues remain open. Next: inspect T-908's production
registration and cancellation boundaries, then take the next confirmed fix.
Push and cut the authorized next release after the remaining fix/evidence
work and final release gate.
## Current state — Continue remediation; keep transport cancellation out of error logs — 2026-10-05 08:00 UTC

Stable `.340` completed its hosted workflow, including Launchpad publication.
SignalBus now propagates caller cancellation without trying a later transport.
The Mesh and BitTorrent signal channel handlers now propagate the same
cancellation without logging it as a send failure. Focused coverage passes:
SignalBus 18/18, handler suite 10/10, and the full Release .NET suite for the
first fix 5,953 (74 application, 5,590 unit, 289 integration); handler-change
full-suite validation and lint remain to run. ADR-0001 gotcha `0z1614` is
committed.

All first-party app, test, and build-tool projects target `net10.0`.
MonoTorrent selects its compatible `lib/net8.0` package asset. Historical
`.NET 6` references do not describe the current dependency graph.

Continue the code-backed whole-product remediation. T-908 still lacks a
production sender/job lifecycle and safe end-to-end cross-peer fallback;
cross-node Party ID uniqueness lacks a shared atomic authority; hidden-tab
throttling, WebKit/physical assistive-technology speech, representative
WAN/resource behavior, the original frontend `ERR_NETWORK_CHANGED` cause,
and broad discovery queues remain open. Next: finish validation and commit
the transport fix, then inspect the next confirmed code defect. Push and cut
the authorized next release after remaining fix/evidence work and the final
release gate.

## Current state — Continue remediation after signal cancellation fixes — 2026-10-05 08:07 UTC

The SignalBus fix and its Mesh/BitTorrent transport follow-up now preserve
caller cancellation without falling through to another channel or logging
ordinary cancellation as transport failure. SignalBus focused coverage passes
18/18 and handler coverage passes 10/10. Full Release .NET tests pass 5,955
(74 application, 5,592 unit, 289 integration); `./bin/lint` passes. The
transport code, two regressions, changelog entries, release fragment, and
task/progress updates are ready to commit; ADR-0001 gotcha `0z1614` is already
committed.

The .NET 10 check remains confirmed: first-party app, test, and build-tool
projects target `net10.0`, and MonoTorrent selects its compatible `net8.0`
asset. Stable `.340`'s hosted workflow completed, including Launchpad.

Continue the code-backed whole-product remediation. T-908 sender/job
lifecycle, globally atomic Party ID ownership, actual hidden-tab throttling,
WebKit/physical assistive-technology speech, representative WAN/resource
behavior, the original frontend `ERR_NETWORK_CHANGED` cause, and discovery
queues remain open. The isolated desktop/browser tool family is unavailable
in this session, so no new operating-system throttling evidence was produced.
Next: commit this adapter fix and inspect the next confirmed code issue. Push
and cut the authorized next stable release after remaining work and the final
release gate.

## Current state — Continue whole-product remediation after signal lifecycle fixes — 2026-10-05 08:23 UTC

Mesh and BitTorrent signal receive handlers now propagate caller cancellation
from subscriber callbacks without logging it as a processing error. Focused
handler tests pass 12/12. The full Release .NET suite passes 5,957 (74
application, 5,594 unit, 289 integration), and `./bin/lint` passes. The full
run initially exposed a 1 KiB allocation measurement racing because
`MusicDomainMappingTests` was outside the disabled-parallelism allocation
test collection. It passed alone; after adding the established collection
attribute the full unit suite passed. Gotchas `0z1615` and `0z1616` were
committed before implementation changes.

Signal cancellation changes include focused tests, release fragments, and
root/docs changelogs. The .NET 10 status remains confirmed: first-party app,
test and build-tool projects target `net10.0`; MonoTorrent selects a compatible
`net8.0` asset. Stable `.340`'s hosted workflow completed, including Launchpad.

Continue the code-backed whole-product remediation. T-908 sender/job
lifecycle, globally atomic Party ID ownership, actual hidden-tab throttling,
WebKit/physical assistive-technology speech, representative WAN/resource
behavior, the original frontend `ERR_NETWORK_CHANGED` cause, and discovery
queues remain open. The isolated desktop/browser tool family is unavailable
in this session, so no new operating-system throttling evidence was produced.
Next: commit the receive fix, then continue reviewing remaining confirmed
cancellation/event boundaries. Push and cut the authorized next stable release
after remaining work and the final release gate.

## Current state — Continue remediation after SignalBus subscriber cancellation — 2026-10-05 08:33 UTC

SignalBus now propagates caller cancellation from subscriber callbacks instead
of swallowing it as an ordinary subscriber failure. Ordinary subscriber
exceptions remain isolated and logged. The focused SignalBus suite passes
19/19; the full Release .NET suite passes 5,958 (74 application, 5,595 unit,
289 integration), and `./bin/lint` passes. ADR-0001 gotcha `0z1617` is already
committed. The code, regression, release fragment, changelogs, and task/progress
records are ready to commit.

The .NET 10 review remains confirmed: first-party projects target `net10.0`,
and MonoTorrent selects its compatible `lib/net8.0` package asset. Stable
`.340`'s hosted workflow, including Launchpad, completed.

Continue the broader engineering and UX remediation. T-908 sender/job
lifecycle, globally atomic Party ID ownership, actual background-tab
throttling, WebKit/physical assistive-technology speech, representative
WAN/resource behavior, the original frontend `ERR_NETWORK_CHANGED` cause,
and discovery queues remain open. The isolated desktop/browser tool family is
unavailable in this session, so no actual OS timer-throttling evidence was
produced. Next: commit this fix and continue the callback/event audit. Push and
cut the authorized next stable release after remaining fixes and final gates.

## Current state — Continue network cancellation audit — 2026-10-05 08:44 UTC

Mesh hash-consensus lookup now propagates caller cancellation through its
parallel peer fan-out instead of reporting canceled peers as ordinary misses.
The focused public-lookup regression passes 1/1. Full Release .NET tests pass
5,959 (74 application, 5,596 unit, 289 integration), and `./bin/lint` passes.
ADR-0001 gotcha `0z1618` is already committed. Implementation, regression,
release fragment, changelog, and task/backlog/progress records are ready to
commit.

The app/tests/build tools target `net10.0`; MonoTorrent selects its compatible
`net8.0` package asset. Stable `.340`'s hosted workflow, including Launchpad,
completed.

Continue the whole-product remediation. T-908 sender/job lifecycle,
globally atomic Party ID ownership, actual background-tab throttling,
WebKit/physical assistive-technology speech, representative WAN/resource
behavior, the original frontend `ERR_NETWORK_CHANGED` cause, and discovery
queues remain open. The isolated desktop/browser tool family is unavailable
in this session, so OS timer-throttling evidence remains absent. Next: commit
the mesh cancellation fix and continue reviewing remaining cancellation and
callback boundaries. Push and cut the authorized next release after remaining
fixes and final gates.

## Current state — Preserve mesh routing cancellation — 2026-10-05

`MeshServiceRouter` now propagates caller cancellation instead of converting
it into an unknown-error reply, circuit-breaker failure, or router error.
Focused router coverage passes 12/12. The full Release .NET suite passes
5,960 tests (74 application, 5,597 unit, 289 integration), and repository lint
passes.

That full run exposed a test-fixture dependency on stale temp state: the shared
integration host configured download/incomplete roots without creating them.
Both are now created during fixture setup. SearchActions integration coverage
passes 13/13 and the full suite passes with a new isolated `TMPDIR`. Gotchas
`0z1619` and `0z1620` were committed before the respective changes.

The MonoTorrent concern is closed: first-party application, test, and build
projects target .NET 10, and package restore selects MonoTorrent's compatible
`lib/net8.0` asset. The old `.NET 6` mention is historical.

Next: continue MeshSync cancellation review, including caller cancellation
during sync-lock acquisition and inbound chunk reads. T-908 sender/job
lifecycle, globally authoritative Party ID ownership, hidden-tab throttling,
physical/WebKit assistive-technology evidence, representative WAN/resource
behavior, the original frontend `ERR_NETWORK_CHANGED` cause, and broad
discovery queues remain open. Push and cut the authorized stable release only
after remaining code fixes and final release gates.

## Current state — Preserve cancellation through MeshSync boundaries — 2026-10-05

`TrySyncWithPeerAsync` now propagates caller cancellation while waiting for
the sync semaphore, rather than incrementing failed-sync stats and returning a
normal failure result. `HandleReqChunkAsync` now propagates canceled file reads
instead of reporting a peer miss. Both focused regressions pass; the full
Release solution passes 5,962 tests (74 application, 5,599 unit, 289
integration). Gotchas `0z1621` and `0z1622` preceded the fixes; `0z1623`
records the explicit `System.IO` names needed in Soulseek-importing tests.

The mesh-sync release note and changelog entries are ready. The .NET 10 target
matrix remains confirmed; MonoTorrent's compatible `lib/net8.0` package is
selected for the net10 application.

Next: run repository lint and the full release gate, commit this batch, then
continue the MeshSync/callback cancellation audit. T-908 active job ownership,
globally authoritative Party IDs, real hidden-tab behavior, physical/WebKit
accessibility, representative WAN/resource evidence, the original frontend
network-change cause, and broad discovery queues remain open. Push and cut the
authorized stable release only after remaining implementation and validation.

## Current state — Preserve Mesh health and publisher cancellation — 2026-10-05

`MeshHealthCheck` now rethrows caller cancellation but retains its degraded
result for the health check's own five-second timeout; the existing behavior
has separate tests for both paths. `MeshServicePublisher` now propagates
cancellation at both nested error boundaries, so DHT cancellation stops the
current publication pass without being logged as a failure. Focused health and
publisher coverage passes 6/6. Gotchas `0z1624` and `0z1625` were committed
before implementation.

The user-facing release fragment and changelog entries are ready. The .NET 10
matrix is confirmed; first-party projects target `net10.0`, and MonoTorrent's
compatible `lib/net8.0` asset is selected.

The full Release .NET suite passes 5,965 tests (74 application, 5,602 unit,
289 integration). Next: run repository lint and release gates, commit this
batch, and continue the cancellation and remaining whole-product audit.
T-908 active-job lifecycle, global Party ID authority, real hidden-tab
behavior, physical/WebKit accessibility, representative WAN/resource
evidence, frontend network-change root cause, and discovery queues remain
open. Push and cut the authorized stable release after implementation and
validation are complete.

## Current state — Validate mDNS and federation diagnostic fixes — 2026-10-05 20:07 UTC

LAN discovery and Social Federation now escape peer-controlled diagnostic text
and redact URL paths/credentials at log boundaries. Raw exception objects were
removed from the touched remote-facing log paths; protocol and discovery values
remain unchanged. Captured-log regressions and two registered source checks
cover these boundaries. The focused federation suite passes 95/95, sanitizer
tests pass 18/18, the full .NET Release suite passes 6,085 (74 application,
289 integration, 5,722 unit), and `./bin/lint` passes.

The active discovery inventory is current at 25 async-void examples, 0 silent
catches, 215 callback/event, 426 remote-text, 12,347 red-team, and 828
mutable-ownership candidates. These counts describe review queues, not confirmed
bugs. The `.343` tag workflow was cancelled before release creation; use a new
stable `.344` tag after the complete baseline and release-note gates pass.

Next: run `check-remediation-baseline.sh`, preview release notes, verify the
GitHub target and local identity scan, commit and push every validated local
change, then create and verify stable `.344` and all required hosted publisher
jobs. Continue the evidence-gated T-908 sender lifecycle, global Party ID
authority, accessibility, WAN/resource measurements, hidden-tab throttling,
frontend network-change root cause, and the broad discovery queues afterward.
## Current state — Pod and MediaCore action guidance; `.344` PPA confirmed — 2026-10-06 02:28 UTC

The first-party .NET audit remains complete: application, test, and build-tool
projects under `src`, `tests`, and `tools` target `net10.0`. MonoTorrent
3.9.0-alpha.unstable.rev0000 provides a compatible `net8.0` asset; its
Mono.Nat 3.0.4 dependency provides `net6.0` and .NET Standard assets. NuGet
selects a compatible dependency asset for the `net10.0` app. There is no
first-party `net6.0` project to retarget and no Mono.Nat release with a newer
target to move to.

Stable `.344` remains immutable. Launchpad's Published Binaries API and the
public Jammy AMD64 apt index now both contain
`2026100520.slskdn.344-1ppa202610052137~jammy` (SHA-256
`69ab5a70b26fb7670827fc7a51ba7a13cc6f0ae4f80d3fca789607cb2271f5e0`). The
prior-release PPA prerequisite is clear; create `.345` only after the broader
remediation and final release gate are complete.

The Pod workspace, VPN Gateway, and Port Forwarding controls now have
purpose-specific Popup guidance and accessible names. Discovery explains its
service request, saving a discovery result clarifies that it does not join,
and port forwarding states that it creates a loopback-only listener through a
selected VPN pod. MediaCore's Pod panel has action-specific guidance on all 64
buttons, and the ContentID screen has guidance on all 27 actions. The custom
MediaCore button wrapper now keeps disabled-action tooltips hoverable.

Focused Pod/VPN/Port Forwarding regressions pass (13 tests across three files).
Focused MediaCore/index regressions pass (13 tests across four files), and
ESLint passes on all changed UI files. `git diff --check` passes. Full Web
suite/build, full .NET suite, repository lint, release-note preview, identity
scan, and remediation baseline remain for the final validated tree.

Gotchas `0z1716`–`0z1722` were added in local documentation commits. The Pod
and MediaCore source/tests, changelog, tasks, and release fragments are still
uncommitted. Continue the UI audit at the player controls and other confirmed
action surfaces; then run the full gate, commit/push the final tree, create the
authorized stable `.345` release, and verify its hosted artifacts.

## Previous state — Collections and Wishlist guidance validated; continue UI audit — 2026-10-06 02:13 UTC

## Current state — Cross-product action audit validated; stable `.345` release pending — 2026-10-06 03:07 UTC

The repository-wide project-file scan found no `net6.0` project target. All
first-party application, test, and build-tool projects under `src`, `tests`,
and `tools` target `net10.0`. MonoTorrent 3.9.0 provides a `net8.0` package
asset compatible with the application. Its transitive Mono.Nat 3.0.4 package
provides `net6.0` and .NET Standard assets; NuGet selects a compatible asset
for `net10.0`. Other `net8.0` test/example projects are in the pinned
`vendor/slskNet.Runtime` source mirror and remain unchanged by its sync
contract.

The cross-product action-guidance pass now covers Browse, Chat, Rooms,
Contacts, Messages, search, shared files, transfers, player actions, traffic
activity, Pods, VPN gateway, port forwarding, and MediaCore. Message-tab close
actions are separate keyboard-focusable buttons. The room sort comparator now
matches its ascending/descending label for strings and numbers. `TooltipButton`
preserves Semantic UI's short `content` label when tooltip copy is longer.
Source scans found no unwrapped standalone native/Semantic UI action buttons
or interactive Icon elements after composed wrappers were inspected.

Validation passes: Web `vitest` 1,292/1,292 across 199 files, Web lint/build,
full .NET Release suite 6,109 (74 app, 5,746 unit, 289 integration),
`./bin/lint`, packaging metadata validation, release-note validator tests,
local identity scan, and `git diff --check`. Runtime live-route inspection was
unavailable because its environment credentials are unset.

Stable `.344` is immutable and its exact Jammy AMD64 PPA package is published.
The `.345` candidate is `2026100521-slskdn.345`. The changelog section and
release fragments are prepared. Remaining steps: preview release notes from
`.344`, run the full post-push remediation/release gates, commit and push all
local commits and worktree changes to `snapetech/slskdN`, create the guarded
stable tag, and verify the hosted release artifacts and publishers.

Physical-device and assistive-technology evidence, WAN/resource measurement,
actual hidden-tab throttling, T-908 sender lifecycle, cross-node Party ID
authority, the original frontend network-change cause, and broad untriaged
scanner queues remain open or evidence-gated.

## Current state — Post-push backlog inventory refresh — 2026-10-06 03:13 UTC

The validated UI batch, release fragments, and .NET target audit have been
pushed to `snapetech/slskdN` at `17e9cea89`. A post-push remediation baseline
found the active red-team candidate count stale. The refreshed count is
12,448; six new matches are false positives from test `sessionRef` names,
local filename fixtures, and private-key tooltip copy. The remainder is an
open source-review queue, not a confirmed defect count. Run the full baseline
again after this inventory update, then continue confirmed code-backed
remediation. Do not create `.345` until the complete remediation/release gate
passes and all current release notes validate.

## Current state — Observe log broadcast failures — 2026-10-06 03:29 UTC

The callback-boundary review found a concrete defect: `Application` discarded
the `Task` from SignalR log broadcasts invoked by `Program.LogEmitted`.
Failures now go through `TaskObservation` and are reported with sanitized
exception text. Added a failed-send regression, a source guard, changelog text,
and an operator-facing release-note fragment. Gotchas `0z1737` and `0z1738`
have their required separate local documentation commits. Application
lifecycle tests pass 18/18, and the .NET Release solution passes 6,110 tests
(74 application, 5,747 unit, 289 integration). `./bin/lint` passes. Commit the
fix and inventory update are ready. The callback/event candidate count is now
216; its one new match is the regression's reflection call to the private log
event raiser. Push this batch and rerun release-note and full remediation
gates before continuing the remaining evidence-gated audit.

## Current state — Observe configuration callback failures — 2026-10-06 03:43 UTC

The options-change subscription no longer converts its task-returning update
method into an `async void` callback. It now observes the task and logs
sanitized exceptions that escape before the method's own handler. The
failure-injection regression passes; the Application lifecycle suite passes
19/19; the full .NET Release suite passes 6,111 tests (74 application, 5,748
unit, 289 integration); repository lint passes. Gotcha `0z1739` is committed
locally before the fix. The changelog and operator release fragment are
prepared. Commit and push this batch, rerun the release preview and full
remediation baseline, then continue remaining evidence-gated work.

## Current state — Callback fixes validated on pushed branch — 2026-10-06 03:46 UTC

The SignalR log-broadcast task and the async-void options-change callback are
now observed through `TaskObservation`, with failure-injection regressions and
permanent source guards. Both release fragments are in the validated `.344`
to `HEAD` preview. The full .NET Release suite passes 6,111 tests (74
application, 5,748 unit, 289 integration), `./bin/lint` passes, and the
post-push remediation baseline passes with 216 callback/event, 429 remote-text,
12,448 red-team, 834 mutable-ownership, 25 async-void, and 0 silent-catch
candidates. Continue only confirmed code-actionable remediation; T-908's
sender/authentication design, a shared cross-node Party ID authority, live
device/assistive-tech checks, WAN/background-tab measurements, and the
original bootstrap network-change cause remain explicitly gated. Then prepare
the `.345` changelog section, run the release gate, tag, and verify publishers.

## Current state — Stable `.345` notes prepared — 2026-10-06 03:48 UTC

The `.345` changelog section is prepared at
`2026100521-slskdn.345`; `Unreleased` is empty. The `.344`-to-`HEAD` preview
passes and the generated stable notes validate with 41 bullets from 18
curated fragments. The full .NET Release suite (6,111 tests), repository lint,
and post-push remediation baseline pass. Remaining release steps are to push
this changelog-preparation commit, run the guarded release gate, create the
authorized `build-main-2026100521-slskdn.345` tag, and verify the hosted release
artifacts and publishers. Design/evidence-gated follow-ups remain tracked.

## Current state — Stable `.345` released; .NET 10 audit complete — 2026-10-06 06:32 UTC

All first-party app, test, VPN-agent, and build-task projects target
`net10.0`. MonoTorrent's compatible `net8.0` package asset and Mono.Nat's
`net6.0` asset are NuGet-selected library binaries, not first-party project
targets. The vendored `slskNet.Runtime` source retains its upstream
`netstandard2.0/2.1` library and `net8.0` tests/examples.

Stable `.345` is published under `2026100521-slskdn.345` from trigger tag
`build-main-2026100521-slskdn.345`. GitHub run `37413215709` completed
successfully across all jobs. All six platform archives and published checksums
passed `scripts/verify-release-artifacts.sh`; VPN helper assets and the Web
bundle marker are present. AUR, COPR, Chocolatey, Nix, Homebrew, Docker main,
Docker Omnibus Testers, Discord announcement, and the Launchpad PPA all
completed. Launchpad and the public Jammy amd64 apt index contain
`2026100521.slskdn.345-1ppa202610060437~jammy`. Workflow-generated stable
package metadata commit `f8adf91ff` is included on local `main`.

The local gate passed with 1,292 Web tests, 5,748 .NET unit tests, 74
application smoke tests, 115 filtered unit smoke tests, and 40 integration
smoke tests. Repository lint, release-note preview, and the remediation
baseline also pass. The currently confirmed code-actionable remediation is
complete. Keep T-908's sender trust and serving lifecycle, cross-node Party ID
authority, real assistive-tech and device validation, WAN/resource and
hidden-tab measurements, the original frontend network-change cause, and
unconfirmed scanner candidates in the evidence/design-gated follow-up list.

## Current state — Credential and federation corrections complete — 2026-10-12

Narrow credentials are denied before SignalR snapshots or invocations. Signed
relationship removal is bound to the verified sender, including case-sensitive
actor paths. Public-key import and standard inbox JSON field handling are
corrected. The 123 focused regressions, full .NET suite (6,128 tests), repository
lint, release-note validation, identity scan, and diff checks pass.

### Next Steps

No active implementation or validation work remains for these corrections.
Unrelated validation-tool branch commits remain separate. Release tagging
requires a separate explicit instruction.

## Current state — Validation child-process environment isolation — 2026-10-12

The local validation engine now filters runtime probes and task children
through an explicit platform/toolchain allowlist, creates private task user,
temporary, XDG, and NuGet paths, and limits passEnv to declared task settings.
The remediation-baseline task retains only its four approved identity-denylist
inputs. The focused engine suite passes 13/13.

The complete default local engine gate passed on the current worktree: 14/14
selected tasks, 7,303 active test cases, zero failures or blocked tasks, and
three documented browser E2E tasks excluded. The plan discovered 910 test
files, found all 8 command prerequisites, and matched Node 24.21.0, pnpm
12.4.1, .NET 10.0.401, and Python 3.14.8. The first attempt hit a full `/tmp`
tmpfs; the successful run used disk-backed temporary storage. The code, policy
docs, task record, and release-note fragment remain on the
codex/validation-environment-isolation-20261012 branch and have not been
pushed.

### Next Steps

Run repository lint, validate and preview the release note after committing,
then integrate this branch carefully with the existing validation-progress PR.
No publication has been performed.
## Current state — Trusted local validation sandbox — 2026-10-12

The validation engine now requires the trusted outer bubblewrap marker before
local test tasks execute. The launcher creates a disposable source snapshot,
filters secret and local configuration files, hides host home/service/network
surfaces, and mounts dependencies read-only. Tests verify marker matching and
host file/TCP/Unix socket isolation. The existing environment-isolation branch
changes are included. The sandbox changes and release-note fragment are
committed and pushed to `main` at `ec97d781d`; release-note preview, focused
engine contracts, and GitHub target verification pass.

Focused validation-engine and sandbox tests pass. The full local gate is not
verified because this host's package managers, SDKs, and caches are installed
under the operator home, which the launcher deliberately hides. No release tag
was created.

## Current state — Stable `.350` release validation — 2026-10-12

Upload queue cancellation and capacity forecasts are consistent by transfer
ID. System Logs exposes retained daily files, retention is bounded at two days,
and the optional server MTU cap remains disabled by default. Docker version
changes reuse the web and system-package layers; public pull requests use
GitHub-hosted runners. Codec matching is allocation-free across supported SDKs,
and full-instance tests reserve distinct ports.

The full .NET suite passes 6,145 tests, the Web suite passes 1,295 tests, and
`./bin/lint` passes. The Release build has zero warnings and errors. The
retained-log Playwright regression passes against that build. The no-`.git`
Docker build, container version smoke, and version-change cache check pass.
Release-note preview, local identity scan, route inventory, and GitHub target
verification pass.

### Next Steps

Fetch and verify current `origin/main`, push the validated tree to
`snapetech/slskdN/main`, create the authorized stable `.350` tag, verify hosted
release publishers and artifacts, then remove task-scoped scratch data.

## Current state — System file management release validation — 2026-10-13 12:50 UTC

System file browsing supports on-demand subtree sizes and validated mixed-item
deletion with per-item results. Responsive browser coverage exercises folder
sizes, keyboard navigation, deletion recovery, selection, and partial success.
Room queries retain slash-containing names, and watched-user state is
published after registration.

The full .NET suite passes 6,180 tests; the web suite passes 1,300 tests; and
the selected headless browser suite passes 97 tests with seven opt-in network
and soak scenarios skipped. Repository lint and the Release build pass with
zero compiler warnings and errors. Local Soulseek/DHT and VPN validation was
not run because no credentials or VPN profile were available.

### Next Steps

- Commit and push the validated branch to `snapetech/slskdN`.
- Create the authorized stable build tag and verify the hosted release gate and
  artifacts.

## Current state — Trusted browser cache and E2E follow-up — 2026-10-13

The validation engine keeps the browser cache from its trusted read-only mount
and falls back to an isolated task cache for all other values. Local test
guidance and a validation release-note fragment are updated. The transfer
column fixture explicitly hides `requested`, whose product default is visible.

The validation-engine suite passes 16 tests; the full headless Web suite passes
89 with 16 expected skips; the dedicated 15-minute loopback radio-renewal soak
passes. The Release build and repository lint pass. The trusted local backend
unit task stalled before test execution and is not counted as passing. Public
DHT/VPN behavior was not exercised in the network-isolated runner.

### Next Steps

- Commit the browser-cache implementation, release fragment, and documentation.
- Complete the backend unit suite and exact-head hosted release gate before
  publication.

## Current state — Unraid configuration coverage and release follow-up — 2026-10-13

The packaging validator exposed missing advanced Unraid fields for documented
download destination, retry, and retention environment options. The template
now exposes all documented `SLSKD_*` settings with blank values, and its README
and support text explain that these fields retain image and YAML defaults. A
release-note fragment and Unreleased changelog bullet document the operator
impact. The shared omission pattern is recorded in gotcha `0z1847`.

Packaging metadata validation passes, the Unraid XML parses, and a direct
coverage scan finds no documented environment settings missing from the
template. Hosted CI run `38470254893` was dispatched on commit
`f2b9256d48eca1eaddac3cdd85b9fa4f8bca7f2e`; subsequent release, gotcha, and
Unraid-template changes still require validation on the final default-branch
commit. The stable versioned changelog section and tag remain pending.

### Next Steps

- Commit and push the complete Unraid template and release-note follow-up.
- Complete the backend test suite and exact-head hosted release gate on `main`.
- Prepare versioned `.351` notes after the validated changes reach `main`, then
  cut the explicitly requested stable release and verify published artifacts.

## Current state — Main release candidate — 2026-10-13

The 154-commit candidate was fast-forwarded to the fork's `main` at
`043111a66abd92913f3f8cf539486d5ec1a424db`; the feature branch remains pushed
and tracks its corresponding remote branch. The exact dated `.351` changelog
section is now prepared for this candidate. Local Release build, formatting
lint, the recorded 6,180-test backend suite, 89 passing headless browser tests,
the 15-minute loopback player-renewal soak, validation-engine tests, and
packaging metadata checks are green. Live public-network DHT/VPN behavior was
not exercised because the isolated runner has no live profile or credentials.

Two feature-branch manual CI runs were superseded while the fork's workflow
queue was backed up. Neither is release evidence. The next step is to dispatch
the hosted CI release gate against the final `main` commit after the versioned
changelog/memory update, then tag only if the exact-head gate passes.

### Next Steps

- Commit and push the `.351` versioned changelog plus final progress records.
- Run `ci.yml` manually on `main` with the GitHub-hosted runner and verify the
  run against the exact commit.
- Run the guarded stable-tag helper, watch publication, and verify all assets.
