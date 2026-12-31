#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
failed=0

release_workflows=(
  "$repo_root/.github/workflows/build-on-tag.yml"
  "$repo_root/.github/workflows/ci.yml"
  "$repo_root/.github/workflows/freebsd.yml"
)

for workflow in "${release_workflows[@]}"; do
  rel="${workflow#"$repo_root"/}"
  if [ ! -f "$workflow" ]; then
    printf '%s is missing\n' "$rel" >&2
    failed=1
    continue
  fi
done

if ! rg -q 'workflow_dispatch:' "$repo_root/.github/workflows/build-on-tag.yml" ||
  ! rg -q 'release_tag:' "$repo_root/.github/workflows/build-on-tag.yml"; then
  printf '.github/workflows/build-on-tag.yml must dispatch releases from an existing source tag\n' >&2
  failed=1
fi

if ! rg -q 'v\*' "$repo_root/docs/build.md"; then
  printf 'docs/build.md must document v* stable release tags\n' >&2
  failed=1
fi

if rg -n 'branches:\s*\[.*(master|main).*\]' "$repo_root/.github/workflows/build-on-tag.yml" >&2; then
  printf 'build-on-tag.yml must not run release builds on branch pushes\n' >&2
  failed=1
fi

if rg -n '\[0-9\]\+\.\[0-9\]\+\.\[0-9\]\+' "$repo_root/.github/workflows/ci.yml" "$repo_root/.github/workflows/ci-enhancements.yml" >&2; then
  printf 'GitHub tag filters are globs; do not use regex + quantifiers in release tag patterns\n' >&2
  failed=1
fi

while IFS= read -r workflow; do
  if rg -q '^\s*schedule:' "$workflow" && rg -q 'git (tag|push origin .*\$?NEW_VERSION|push origin .*\$?\{.*version.*\})' "$workflow"; then
    printf '%s must not create or push release tags from a scheduled workflow\n' "${workflow#"$repo_root"/}" >&2
    failed=1
  fi
done < <(find "$repo_root/.github/workflows" -maxdepth 1 -type f \( -name '*.yml' -o -name '*.yaml' \) | sort)

ci_workflow="$repo_root/.github/workflows/ci.yml"
ci_enhancements_workflow="$repo_root/.github/workflows/ci-enhancements.yml"
# Keep this script focused on event, release-tag, and recovery-target safety.
# The release gate and tag publisher workflows support public GitHub-hosted
# runners; private JIT routes remain available in the CI workflow when selected.

upstream_access_workflow="$repo_root/.github/workflows/check-upstream-access.yml"
if [ -e "$upstream_access_workflow" ]; then
  printf '.github/workflows/check-upstream-access.yml must remain retired; list-read access is not posting-access evidence\n' >&2
  failed=1
fi

if ! python3 - "$ci_workflow" <<'PYTHON'
import re
import sys
from pathlib import Path

text = Path(sys.argv[1]).read_text()
events = re.search(r"(?ms)^on:\n(.*?)(?=^concurrency:|\Z)", text)
if not events or not re.search(r"(?m)^  workflow_dispatch:\s*$", events.group(1)):
    raise SystemExit("CI must support guarded manual validation")
if not re.search(r"(?m)^  pull_request_target:\s*$", events.group(1)):
    raise SystemExit("CI must preserve the metadata-only owner-PR dispatcher")
if re.search(r"(?m)^  (push|pull_request|release):\s*$", events.group(1)):
    raise SystemExit("CI must not add automatic code or release-build triggers")
if not re.search(r"(?m)^    branches: \[main\]$", events.group(1)):
    raise SystemExit("the metadata-only PR dispatcher must remain restricted to main")
PYTHON
then
  printf '.github/workflows/ci.yml must keep guarded manual CI dispatch\n' >&2
  failed=1
fi

if ! awk '
  $0 == "      - name: Run Load Tests" { in_step = 1; next }
  in_step && /^      - name:/ { exit }
  in_step && $0 == "        env:" { has_env = 1 }
  in_step && $0 == "          BASE_URL: http://127.0.0.1:5099" { has_base_url = 1 }
  END { exit !(has_env && has_base_url) }
' "$repo_root/.github/workflows/ci-enhancements.yml"; then
  printf '.github/workflows/ci-enhancements.yml load test must receive its local BASE_URL through step environment\n' >&2
  failed=1
fi

if ! awk '
  $0 == "      - name: Start Application" { in_step = 1; next }
  in_step && /^      - name:/ { exit }
  in_step && /--no-connect/ { no_connect = 1 }
  in_step && /--no-auth/ { no_auth = 1 }
  in_step && /--no-https/ { no_https = 1 }
  in_step && /--http-address 127\.0\.0\.1/ { loopback = 1 }
  in_step && /--http-port 5099/ { port = 1 }
  END { exit !(no_connect && no_auth && no_https && loopback && port) }
' "$repo_root/.github/workflows/ci-enhancements.yml"; then
  printf '.github/workflows/ci-enhancements.yml must keep the API load-test instance offline, unauthenticated, and loopback-only\n' >&2
  failed=1
fi

if ! awk '
  $0 == "      - name: Start Application" { in_step = 1; next }
  in_step && /^      - name:/ { exit }
  in_step && /content_path: wwwroot/ { configured = 1 }
  in_step && /mkdir -p .*wwwroot/ { created = 1 }
  END { exit !(configured && created) }
' "$repo_root/.github/workflows/ci-enhancements.yml"; then
  printf '.github/workflows/ci-enhancements.yml must create the configured web root for its API-only process\n' >&2
  failed=1
fi

if ! python3 - "$repo_root/.github/workflows" <<'PYTHON'
import re
import sys
from pathlib import Path

workflow_dir = Path(sys.argv[1])
workflow_paths = [*workflow_dir.glob("*.yml"), *workflow_dir.glob("*.yaml")]
texts = {path.name: path.read_text() for path in workflow_paths}
for name, text in texts.items():
    for line_number, line in enumerate(text.splitlines(), 1):
        match = re.match(r"^\s*uses:\s*([^\s#]+)", line)
        if not match:
            continue
        action = match.group(1)
        if action.startswith("./"):
            continue
        if "@" not in action or not re.fullmatch(r"[0-9a-f]{40}", action.rsplit("@", 1)[1]):
            raise SystemExit(f"{name}:{line_number} must pin its action to a full commit SHA")

ci = texts["ci.yml"]
enhancements = texts["ci-enhancements.yml"]
tag_workflow = texts["build-on-tag.yml"]
package_smoke = texts["package-smoke.yml"]
if "github-archive) required=(--require-stage metadata)" not in package_smoke or \
        "container-ghcr|container-dockerhub) required=(--require-install)" not in package_smoke:
    raise SystemExit("package smoke dispatches must require the full stage supported by each channel")

def job_block(workflow, job):
    match = re.search(rf"(?ms)^  {re.escape(job)}:\n(.*?)(?=^  [A-Za-z0-9_-]+:\n|\Z)", workflow)
    if not match:
        raise SystemExit(f"build-on-tag.yml is missing {job}")
    return match.group(1)

parse_job = job_block(tag_workflow, "parse")
if "Manual release requires an existing v* or build-main-* tag" not in parse_job:
    raise SystemExit("manual releases must accept only stable build tags")
if not re.search(r"(?m)^    permissions:\n      contents: read$", parse_job):
    raise SystemExit("manual publisher recovery must use a read-only token to verify the release")
if "GH_TOKEN: ${{ secrets.GITHUB_TOKEN }}" not in parse_job:
    raise SystemExit("manual publisher recovery must authenticate its release lookup")
if 'gh release view "$RELEASE_TAG" --repo "$GITHUB_REPOSITORY"' not in parse_job:
    raise SystemExit("manual publisher recovery must verify the existing release before publishing")
if "Select at least one publisher to retry" in parse_job:
    raise SystemExit("fresh manual releases must not require a publisher-recovery selection")
if not re.search(
    r'if \[\[ "\$GITHUB_EVENT_NAME" == "workflow_dispatch" \]\] && \\\s*'
    r'\[\[ "\$RETRY_CHOCOLATEY" == true.*?! gh release view',
    parse_job,
    re.S,
):
    raise SystemExit("only selected publisher recovery must require an existing release")
if 'if [[ "$GITHUB_REF" != "refs/heads/main" ]]' not in parse_job:
    raise SystemExit("manual releases and publisher recovery must use the main workflow")
if '"$tag_commit" != "$GITHUB_SHA"' not in parse_job or \
        "A fresh release tag must identify the exact validated main commit." not in parse_job:
    raise SystemExit("fresh releases must execute only the exact main commit named by the tag")
if "source_sha" in tag_workflow:
    raise SystemExit("manual tag inputs must not select the revision checked out by release jobs")

build_tag_pattern = r"^build-(main|dev)-([A-Za-z0-9][A-Za-z0-9._-]*)$"
if build_tag_pattern not in parse_job:
    raise SystemExit("build tags must restrict versions to shell-safe ASCII characters")
if "if (( ${#TAG} > 128 )); then" not in parse_job:
    raise SystemExit("release tags must be length-bounded before parsing or logging")
tag_validation = parse_job.find(build_tag_pattern)
tag_log = parse_job.find('echo "Tag: $TAG"')
if tag_log < 0 or tag_validation < 0 or tag_log < tag_validation:
    raise SystemExit("release tags must be validated before being logged")

shell_safe_version = re.compile(r"[A-Za-z0-9][A-Za-z0-9._-]*\Z")
for version in (
    "2026101818-slskdn.352",
    "0.24.3-slskdn.44",
    "0.24.3-dev.20260505",
    "0.24.1.dev.20251213.203634",
):
    if not shell_safe_version.fullmatch(version):
        raise SystemExit(f"valid release version rejected by shell-safe tag policy: {version}")
for version in (
    "0.24.3-$(id)",
    "0.24.3;id",
    "0.24.3-`id`",
    "0.24.3 with-space",
    "0.24.3/extra",
    "0.24.3\n::warning::injected",
):
    if shell_safe_version.fullmatch(version):
        raise SystemExit("unsafe release version accepted by shell-safe tag policy")

for job, retry_input in {
    "chocolatey-main": "retry_chocolatey",
    "aur-main": "retry_aur",
    "copr-main": "retry_copr",
    "ppa-main": "retry_ppa",
    "docker-main": "retry_docker",
    "nix-main": "retry_nix",
}.items():
    block = job_block(tag_workflow, job)
    if f"inputs.{retry_input}" not in block or "needs.release-main.result == 'success'" not in block:
        raise SystemExit(f"{job} must be selected explicitly for recovery and gated on the normal release")
    if job == "chocolatey-main":
        # Chocolatey packs the published release binary (downloaded by tag)
        # with the current revision's packaging and verifier scripts.
        if "ref:" in block or 'gh release download "${{ needs.parse.outputs.release_tag }}"' not in block:
            raise SystemExit(f"{job} must pack the selected release binary with current packaging")
    elif "ref: ${{ github.sha }}" not in block:
        raise SystemExit(f"{job} must run publisher code from the trusted workflow revision")

for retry in ("ANNOUNCE", "HOMEBREW", "AUR", "PPA", "COPR", "NIX", "CHOCOLATEY", "DOCKER", "DOCKER_OMNIBUS"):
    if f'"$RETRY_{retry}" == true' not in parse_job:
        raise SystemExit(f"Missing existing-release validation on {retry} recovery")
for required in ('git rev-parse "refs/tags/$TAG^{commit}"',
                 'git merge-base --is-ancestor "$tag_commit" "$GITHUB_SHA"',
                 '"$tag_commit" != "$GITHUB_SHA"', '--json isDraft'):
    if required not in parse_job:
        raise SystemExit(f"Missing release source validation: {required}")
for publisher in ("copr-main", "ppa-main", "docker-main", "docker-omnibus", "aur-main",
                  "nix-main", "chocolatey-main", "announce-main", "homebrew-main"):
    if "!cancelled() && needs.parse.result == 'success'" not in job_block(tag_workflow, publisher):
        raise SystemExit(f"{publisher} must stop after cancellation or failed source validation")
for job in ("build", "publish", "release-main"):
    if "ref: ${{ github.sha }}" not in job_block(tag_workflow, job):
        raise SystemExit(f"{job} must check out the qualified commit")

for job in ("build", "publish", "release-main"):
    block = job_block(tag_workflow, job)
    if "github.event_name != 'workflow_dispatch'" not in block:
        raise SystemExit(f"{job} must be skipped during selected publisher recovery")

for job, retry_input in {
    "announce-main": "retry_announce",
    "homebrew-main": "retry_homebrew",
}.items():
    block = job_block(tag_workflow, job)
    if f"inputs.{retry_input} == true" not in block:
        raise SystemExit(f"{job} must support its explicit publisher-recovery input")
    if "needs.release-main.result == 'success'" not in block:
        raise SystemExit(f"{job} must run automatically after a successful release")

chocolatey_job = job_block(tag_workflow, "chocolatey-main")
if "inputs.retry_chocolatey" not in chocolatey_job or "always()" not in chocolatey_job:
    raise SystemExit("Chocolatey recovery must run when selected and release-main is skipped")

for job in ("performance-regression", "dependency-scanning"):
    match = re.search(rf"(?ms)^  {re.escape(job)}:\n(.*?)(?=^  [A-Za-z0-9_-]+:\n|\Z)", enhancements)
    if not match:
        raise SystemExit(f"ci-enhancements.yml is missing {job}")
    if re.search(r"(?m)^\s*continue-on-error:\s*true\s*$", match.group(1)):
        raise SystemExit(f"ci-enhancements.yml {job} must fail when its checks fail")

if "pnpm audit --prod --audit-level high || true" in enhancements:
    raise SystemExit("pnpm audit failures must not be suppressed")
security_audit = texts["security-audit.yml"]
if not re.search(r"uses: aquasecurity/setup-trivy@[0-9a-f]{40}", security_audit):
    raise SystemExit("Trivy setup must be pinned to a full commit SHA")
if "--exit-code 1" not in security_audit:
    raise SystemExit("the release container scan must fail on HIGH/CRITICAL findings")
fork_validation = texts["feature-coherence-validation.yml"]
codeql = texts["codeql.yml"]
languages = "actions, csharp, javascript-typescript, python, ruby"
if ("language: [" + languages + "]" not in codeql
        or "language: [coherence, " + languages + "]" not in fork_validation
        or "max-parallel: 1" not in fork_validation
        or "pull_request:" in codeql or "pull_request_target:" in codeql
        or '"group":"ng-shared-main-jit"' not in codeql
        or "security-events: write" in fork_validation):
    raise SystemExit("CodeQL must keep five main languages and serialize isolated fork jobs")
for action in ("init", "analyze"):
    pattern = r"uses: github/codeql-action/" + action + r"@([0-9a-f]{40})\b"
    pins = re.findall(pattern, codeql)
    if len(pins) != 1 or pins != re.findall(pattern, fork_validation):
        raise SystemExit("main and isolated fork CodeQL actions must share the same immutable pins")
checkout = re.search(r"(?ms)^      - uses: actions/checkout@.*?^      - name:", fork_validation)
if not checkout or "ref: ${{ github.event.pull_request.head.sha }}" not in checkout.group(0):
    raise SystemExit("fork validation must check out the exact pull request head SHA")
if "persist-credentials: false" not in checkout.group(0):
    raise SystemExit("fork validation must not persist checkout credentials")
if "EXPECTED_SHA: ${{ github.event.pull_request.head.sha }}" not in fork_validation:
    raise SystemExit("fork validation must compare the checkout to the event's exact head SHA")
if "printf 'Validated PR head SHA:" not in fork_validation:
    raise SystemExit("fork validation must record the tested head SHA in its job summary")
fork_caller = texts["public-fork-pr.yml"]
if "github.actor == 'snapetech'" not in fork_caller:
    raise SystemExit("the isolated caller must verify the labeler before dispatch")
if "pool:public" in fork_caller:
    raise SystemExit("fork validation must not advertise a GitHub-hosted pool when it only uses the isolated JIT runner")
if "contains(github.event.pull_request.labels.*.name, 'pool:hybrid')" not in fork_caller:
    raise SystemExit("fork validation must require its documented isolated-runner label")
PYTHON
then
  printf 'CI action pinning or security scan policy checks failed\n' >&2
  failed=1
fi

if [ "$failed" -ne 0 ]; then
  exit 1
fi

python3 -B "$repo_root/scripts/test_download_release_linux.py"

printf 'Workflow release dispatch and recovery policies are consistent.\n'
