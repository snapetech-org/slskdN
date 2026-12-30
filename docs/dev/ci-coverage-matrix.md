# CI coverage and evidence matrix

This matrix describes the current GitHub Actions lanes, their trust boundary,
and what a green result proves. A skipped job is not a pass. Every release
candidate still needs full CI for the exact source commit and channel-specific
package evidence. Hardware and long-duration checks remain separate.

## Automated and manually dispatched lanes

| Lane | Event and source | Runner and trust | Coverage | Evidence and limits |
| --- | --- | --- | --- | --- |
| Security audit, pull request | `pull_request`, including forks | Ephemeral GitHub-hosted Linux; fork source is untrusted; read-only repository token; checkout credentials are not persisted | NuGet/npm dependency audits and amd64, arm64, and VPN-relay container build/scans | Does not run the backend/UI regression job. Container build executes the proposed Dockerfiles on a disposable public runner. |
| Security audit, main push | Push to `main` | Ephemeral GitHub-hosted Linux; trusted main source; read-only token | Dependency audits; selected backend security/discovery/reconnect tests; Web UI controls/localization; Web login/session lifecycle smoke; transfer/message/System Info reconnect browser journey; amd64, arm64, and VPN-relay scans | Backend TRX totals and skipped count are printed and the TRX is retained for 14 days. The selection is intentionally narrower than full unit/integration coverage. |
| Security audit, weekly/manual | Monday schedule or manual dispatch | Ephemeral GitHub-hosted Linux | Dependency audits and container scans; the backend regression job is gated to a push on `main` and is skipped for these events | A green workflow does not imply the regression job ran. Inspect job conclusions, not just workflow conclusion. |
| Full CI | Maintainer dispatch on `main`, `action=ci`, `runner_pool=public` or `private` | Public dispatch uses GitHub-hosted Linux. Private dispatch uses an isolated one-run JIT runner. Fork code is not admitted to this general build job. | Web build/bundle budget; complete release gate (unit, integration, packaging checks); Nix package smoke | Required exact-SHA release-readiness lane. Verify both `Build and Test` and `Nix Package Smoke` completed for the candidate SHA. This lane does not publish a release. |
| Dedicated E2E | Manual dispatch on `main`, `action=ci`, `runner_pool=private` | One-run private JIT runner | Playwright end-to-end suite against the built daemon and web app | Separate from public full CI. Save the run URL, tested SHA, and reports; physical client and long-duration tests are not covered. |
| Feature coherence | Manual dispatch on `main`, `action=ci`, `runner_pool=private` | One-run private JIT runner | Feature coherence, README maturity, and roadmap claim audits | Documentation/product-claim checks only; not an application regression suite. |
| Public fork validation | Fork PR maintainer labels: `action:ci` plus `pool:hybrid` | Isolated, disposable public-fork JIT pool; read-only permissions; no trusted secrets | Feature coherence, README maturity, and roadmap claim audits from the exact PR head SHA | The reusable workflow checks out and verifies the event's head SHA, then records it in the run summary. A later push to the PR needs a new labeled validation. The label does not select a GitHub-hosted runner. This is not the full release gate. |
| Package smoke | Manual dispatch with version, channel, and architecture | Ephemeral GitHub-hosted Linux | Installed artifact smoke for supported archive/container channels | Tests an already published version. It is not candidate staging or proof for unlisted registries and platforms. |
| Native Windows smoke | Manual dispatch on `main`, `action=smoke`, `runner_pool=private` | Isolated Windows JIT runner | Windows restore, solution build, and unit tests | Windows qualification only; it does not cover macOS, Linux packages, or hardware. |
| Release build and publication | Separate dispatch from an existing source tag | Public/private runners and publisher-specific jobs | Artifact generation and selected registry publishing | Release publication is a separate operation. A successful CI dispatch is not a release, and registry status must be checked per channel. |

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
