# CI coverage and evidence matrix

This matrix describes the current GitHub Actions lanes, their trust boundary,
and what a green result proves. A skipped job is not a pass. Every release
candidate still needs full CI for the exact source commit and channel-specific
package evidence. Hardware and long-duration checks remain separate.

## Automated and manually dispatched lanes

| Lane | Event and source | Runner and trust | Coverage | Evidence and limits |
| --- | --- | --- | --- | --- |
| CodeQL | Main pushes and Wednesday schedule | Private Linux JIT | Actions, C#, JavaScript/TypeScript, Python and Ruby | Verify all five analysis categories on the exact commit. Labeled public forks use the pinned read-only workflow with one matrix job at a time. The isolated group must approve that pin. Same-repository PRs have no isolated route. |
| Security audit, pull request | PR to the repository | Disposable, isolated `public-fork-jit` pool only | Dependency audit and container scans | Requires an approved immutable workflow in the isolated pool. No trusted main access or secrets. |
| Security audit, main push | Push to main | Private Linux JIT | Release warnings, 825 selected backend tests locally, focused Web tests and eight browser journeys | Backend TRX must contain at least 825 passes, zero skips and passes in all nine required classes. Upload retains TRX for 14 days. |
| Scheduled checks | Monday or manual Security audit | Private JIT | Dependencies and containers | No nightly full regression lane. A scheduled run omits the push-only regression job. |
| Full CI | Manual main dispatch with `action=ci` and `runner_pool=private` | Private Linux JIT | Full Web and unit tests, selected integration cases, package metadata and Nix smoke | Both required jobs must match the exact run and commit. |
| Windows smoke | Manual main dispatch with `action=smoke` and `runner_pool=private` | Private Windows x64 JIT | Restore, Release build and solution tests | Separate from Linux CI. |
| E2E and feature coherence | Separate manual workflows | Private Linux JIT | Extended Playwright and feature checks | Both workflows were disabled on December 30. No current result. |
| Release | Dispatch for an existing stable tag | Private JIT only, preserving native OS and architecture | Channel builds and publication | Check routing before dispatch. A configured hosted route is unavailable under the current policy. |
| Package smoke | Separate version, channel and architecture inputs | Requires a private route | Checks selected published packages | A workflow SHA cannot prove which artifact was tested. Match version and digest. |
| Hardware and long-duration work | Separate operator runs | Required target device or isolated lab | Storage permissions, audio devices, VPN and DHT behavior | Record platform and limitations separately. The five-day soak is specific to F42. |

### What the push selection protects

The regression job requires passing results in `TransferStartOffsetMigrationTests`, `YamlConfigurationSourceTests`, `ApplicationLifecycleTests`, `ConnectionWatchdogTests`, `StartupFileSystemTests`, `FileServiceTests`, `DownloadJobTrackerTests`, `PodMessageRouterTests` and `RelayClientTests`. This covers offset migration, YAML aliases, startup options, reconnect, permission and file handling, download tracking, routing deadlines and relay cleanup. The [warning inventory](build-warnings.md) uses the same clean build.

Before migrating a repository, check both broker admission and GitHub group restrictions. Disable standard CodeQL setup only when the advanced main workflow is ready to run. The isolated group also needs a separately approved immutable PR workflow. Keep untrusted work outside the trusted groups.

## Recording a verification result

For each run, record the workflow URL, source SHA, event, runner pool, job
conclusions, selected test counts, skipped counts, and artifact links. For a
release candidate, also record the generated version and the digest/source SHA
for every package tested. If a job is skipped, canceled, or absent, list it as
such. Rerun the affected lane after any source change.

Earlier successful Security audit baseline reference: run
[#105](https://github.com/snapetech-org/slskdN/actions/runs/52679181526) on
`ab71f4f019df9f3d8c7c895aceb73ce4187529f8`; all five jobs passed, including
656 backend tests with zero skips, 52 focused Web tests, and three browser
journeys. Run [#106](https://github.com/snapetech-org/slskdN/actions/runs/52683421412)
on `d4739d8ca00a439849afd31787fc0660adab625c` completed with its regression
job failing at the package-integrity step before backend/Web regression. The
dependency audit, amd64 and arm64 release-container scans, and VPN-relay scan
all passed. That exposed stale AUR config checksums; both recipe hashes and the
standard packaging gate are corrected in the next candidate.
Full CI for the current candidate remains a separate required result. Security audit run [#107](https://github.com/snapetech-org/slskdN/actions/runs/52685847043) on `2f2045d63bdac4e99ca7e49c75d7d87b02351bbe` passed package integrity, 656 backend tests (zero failures/skips), dependency audits, and amd64/arm64/relay scans. Its Web suite had 52 passes and one missing-locale failure; the reconnect journey was skipped. The locale source is corrected in the next candidate, which needs a fresh exact-SHA run.

Security audit run [#108](https://github.com/snapetech-org/slskdN/actions/runs/52687370362) on `6bf774ae7cbb588e773737b482bdc80bdef46032` completed all five jobs successfully: 656 backend tests, zero failures/skips; 54 Web tests, zero failures; three loopback browser journeys; package checks; NuGet/npm audits; and amd64, arm64 and VPN-relay scans. The TRX artifact is [18214666814](https://github.com/snapetech-org/slskdN/actions/runs/52687370362/artifacts/18214666814). Full CI remains separately required for the exact candidate.
