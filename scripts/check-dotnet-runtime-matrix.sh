#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
failed=0

target_major="$(sed -n 's/.*<TargetFramework>net\([0-9][0-9]*\)\..*/\1/p' "$repo_root/src/slskd/slskd.csproj" | head -n1)"

if [ -z "$target_major" ]; then
  printf 'unable to read slskd target framework major version\n' >&2
  exit 1
fi

while IFS= read -r project; do
  project_path="${project#"$repo_root"/}"
  target_framework="$(sed -n 's/.*<TargetFramework>\([^<]*\)<\/TargetFramework>.*/\1/p' "$project" | head -n1)"
  if [ "$target_framework" != "net${target_major}.0" ]; then
    printf '%s targets %s; first-party projects under src/tests/tools must target net%s.0\n' \
      "$project_path" "${target_framework:-no single target framework}" "$target_major" >&2
    failed=1
  fi
done < <(find "$repo_root/src" "$repo_root/tests" "$repo_root/tools" -name '*.csproj' -print | sort)

pinned_sdk_major="$(sed -n 's/.*"version": "\([0-9][0-9]*\)\..*/\1/p' "$repo_root/global.json" | head -n1)"
if [ "$pinned_sdk_major" != "$target_major" ]; then
  printf 'global.json pins .NET %s but the application targets .NET %s\n' \
    "${pinned_sdk_major:-no SDK version}" "$target_major" >&2
  failed=1
fi

expect_literal() {
  local file="$1"
  local literal="$2"

  if ! grep -Fq -- "$literal" "$repo_root/$file"; then
    printf '%s is missing literal: %s\n' "$file" "$literal" >&2
    failed=1
  fi
}

expect_literal packaging/linux/install-from-release.sh "aspnetcore-runtime-${target_major}.0"
expect_literal packaging/flatpak/tech.snape.slskdN.yml "net${target_major}[.]0"
expect_literal packaging/flatpak/tech.snape.slskdN.yml "test -s /app/lib/slskdn/libcoreclr.so"
expect_literal packaging/flatpak/FLATHUB_SUBMISSION.md ".NET ${target_major}.0 runtime"
expect_literal docs/FEATURES.md ".NET ${target_major}.0 or later"
expect_literal docs/dev/e2e-testing-guide.md ".NET ${target_major}.0 SDK"
expect_literal CONTRIBUTING.md ".NET ${target_major}.0 SDK"
workflow=".github/workflows/e2e-tests.yml"
if ! rg -q "^  DOTNET_VERSION: '${target_major}\.0\.[0-9]+'$" "$repo_root/$workflow"; then
  printf '%s must pin the application .NET %s.0 runtime version\n' "$workflow" "$target_major" >&2
  failed=1
fi
expect_literal "$workflow" 'dotnet-version: ${{ env.DOTNET_VERSION }}'

expect_private_workflows() {
  local workflow_directory="$repo_root/.github/workflows"
  local fork_workflow="$workflow_directory/feature-coherence-validation.yml"

  if [[ ! -f "$fork_workflow" || -L "$fork_workflow" ]] ||
    ! rg -q '^      group: public-fork-jit$' "$fork_workflow" ||
    ! rg -q 'ng-public-run-\$\{\{ github\.run_id \}\}' "$fork_workflow" ||
    ! rg -q '^permissions:$' "$fork_workflow" ||
    ! rg -q '^  contents: read$' "$fork_workflow" ||
    ! rg -q '^      contents: read$' "$fork_workflow" ||
    ! rg -q '^[[:space:]]+persist-credentials: false$' "$fork_workflow"; then
    printf 'public-fork validation must use its isolated run-scoped private JIT group, read-only permissions, and credential-free checkout\n' >&2
    failed=1
  fi

  if rg -n 'NG_HOSTED_FIRST|NG_FORCE_JIT' "$workflow_directory"; then
    printf 'workflows must not use implicit hosted fallback routing\n' >&2
    failed=1
  fi

  if ! python3 - "$workflow_directory" <<'PYTHON'
import re
import sys
from pathlib import Path

workflow_directory = Path(sys.argv[1])
ci_workflow = workflow_directory / "ci.yml"
tag_workflow = workflow_directory / "build-on-tag.yml"
ci_text = ci_workflow.read_text()
tag_text = tag_workflow.read_text()
ci_private_enabled = all(token in ci_text for token in (
    "options: [private]",
    "default: private",
    "github.ref == 'refs/heads/main'",
    "github.actor == 'snapetech'",
    "inputs.runner_pool == 'private'",
    '"group":"ng-shared-main-jit"',
    '"ng-main-run-{0}"',
    '"gha-{0}-',
)) and "inputs.runner_pool == 'public'" not in ci_text
tag_runner_labels = set(re.findall(r"(?m)^\s+public_runner: ([^\s]+)$", tag_text))
tag_events = re.search(r"(?ms)^on:\n(.*?)(?=^permissions:|\Z)", tag_text)
tag_dispatch_only = (
    tag_events is not None
    and re.search(r"(?m)^  workflow_dispatch:\s*$", tag_events.group(1)) is not None
    and re.search(r"(?m)^  (push|pull_request|pull_request_target|release|schedule):\s*$", tag_events.group(1)) is None
)
approved_tag_runner_labels = {
    "ubuntu-latest",
    "ubuntu-24.04-arm",
    "macos-15-intel",
    "macos-26",
    "windows-latest",
}
tag_public_enabled = (
    "options: [public, private]" in tag_text
    and "inputs.runner_pool == 'public'" in tag_text
    and "github.ref == 'refs/heads/main'" in tag_text
    and tag_dispatch_only
    and tag_runner_labels == approved_tag_runner_labels
)
if not ci_private_enabled:
    print("ci.yml must require scoped private JIT runners", file=sys.stderr)
    sys.exit(1)
if not tag_public_enabled:
    print("build-on-tag.yml must restrict public runners to guarded main releases and the native runtime matrix", file=sys.stderr)
    sys.exit(1)

apple_recovery = re.search(r"(?ms)^  recover-apple-arm64:\n(.*?)(?=^  [\w-]+:\n|\Z)", tag_text)
apple_selector = (
    """${{ fromJSON(format('{{"group":"private-apple-builds","labels":["self-hosted","macOS","ARM64","private-apple","ng-shared-main-slskdn","ng-main-run-{0}","gha-{0}-recover-apple-arm64"]}}', github.run_id)) }}"""
)
apple_guards = (
    "github.repository == 'snapetech-org/slskdN'",
    "github.event_name == 'workflow_dispatch'",
    "github.ref == 'refs/heads/main'",
    "github.actor == 'snapetech'",
    "inputs.action == 'release'",
    "inputs.runner_pool == 'private'",
    "inputs.recovery_run != ''",
)
if not apple_recovery or not all(guard in apple_recovery.group(1) for guard in apple_guards):
    print("Apple recovery requires a trusted main dispatch with a source run", file=sys.stderr)
    sys.exit(1)

allowed_groups = {
    "ng-shared-main-jit",
    "packer-windows",
    "gvisor-sandbox",
    "public-fork-jit",
}
public_hosted_workflows = {
    "semgrep-community.yml",
    "trivy-filesystem.yml",
}
hosted_runner = re.compile(r"(?:ubuntu|windows|macos)-[A-Za-z0-9._-]+")
errors = []

for workflow in sorted((*workflow_directory.glob("*.yml"), *workflow_directory.glob("*.yaml"))):
    lines = workflow.read_text().splitlines()
    for index, line in enumerate(lines):
        match = re.match(r"^(?P<indent> *)runs-on:(?P<value>.*)$", line)
        if match is None:
            continue

        block_lines = [line]
        parent_indent = len(match.group("indent"))
        for child in lines[index + 1 :]:
            if child.strip() and len(child) - len(child.lstrip()) <= parent_indent:
                break
            block_lines.append(child)
        block = "\n".join(block_lines)
        value = match.group("value").strip()
        # Pinned publisher jobs are separate from the native build matrix.
        job_index = next((i for i in range(index - 1, -1, -1) if re.fullmatch(r"  [\w-]+:", lines[i])), None)
        job_name = lines[job_index].strip()[:-1] if job_index is not None else ""
        if workflow.name in {"security-audit.yml", "windows-smoke.yml"}:
            text = "\n".join(lines)
            if (hosted_runner.search(block) or "pull_request_target:" in text
                    or not re.search(r"(?m)^permissions:\n  contents: read$", text)):
                errors.append(f"{workflow.name}:{index + 1} requires private runners and read-only permissions")
                continue
            if workflow.name == "windows-smoke.yml":
                if not all(guard in text for guard in (
                    "github.ref == 'refs/heads/main'", "inputs.runner_pool == 'private'",
                    '"group":"packer-windows"', '"Windows","X64"', '"gha-{0}-dotnet"'
                )):
                    errors.append("Windows smoke must use the private Windows x64 group on main")
            else:
                trusted = """fromJSON(format('{{"group":"ng-shared-main-jit","labels":["self-hosted","linux","x64","ng-shared-main-slskdn","ng-main-run-{0}","gha-{0}-JOB"]}}', github.run_id))""".replace("-JOB", "-" + job_name)
                if job_name == "container":
                    trusted = trusted.replace("gha-{0}-container", "gha-{0}-{1}-container").replace("github.run_id))", "github.run_id, strategy.job-index))")
                isolated = """fromJSON(format('{{"group":"public-fork-jit","labels":["self-hosted","linux","x64","public-pr-slskdn","ng-public-run-{0}"]}}', github.run_id))"""
                if job_name == "security-regression":
                    expected = "${{ " + trusted + " }}"
                    if "if: github.event_name == 'push' && github.ref == 'refs/heads/main'" not in lines[index-1]:
                        errors.append("Regression checks require a trusted main push")
                else:
                    expected = "${{ (github.event_name == 'pull_request' || github.ref != 'refs/heads/main') && " + isolated + " || " + trusted + " }}"
                selector = " ".join(block.split("runs-on:", 1)[1].strip().removeprefix(">-").split())
                if selector != expected:
                    errors.append(f"{workflow.name}:{index + 1} must isolate untrusted refs and scope trusted jobs to this run")
                continue
        publishers = {
            "release-copr.yml": {"build-and-upload"},
            "release-ppa.yml": {"build-and-upload"},
            "release-packages.yml": {"build-deb", "build-rpm"},
        }
        if workflow.name in publishers:
            events = re.search(r"(?ms)^on:\n(.*?)(?=^[^ \n]|\Z)", "\n".join(lines))
            guards = "\n".join(lines[job_index:index])
            if (value != "ubuntu-24.04" or job_name not in publishers[workflow.name]
                    or not events or re.findall(r"(?m)^  ([\w-]+):", events.group(1)) != ["workflow_dispatch"]
                    or not all(guard in guards for guard in (
                        "github.ref == 'refs/heads/main'", "inputs.action == 'publish'",
                        "inputs.runner_pool == 'public'", "inputs.release_tag != ''"))):
                errors.append(f"{workflow.name}:{index + 1} requires a guarded public Ubuntu publisher")
            continue
        if workflow.name == "build-on-tag.yml":
            pinned = {"reject-invalid-apple-recovery": "ubuntu-24.04", "ppa-main": "ubuntu-24.04",
                      "chocolatey-main": "windows-2025"}
            if job_name in pinned:
                if value != pinned[job_name]:
                    errors.append(f"{workflow.name}:{index + 1} requires {pinned[job_name]}")
                continue
            if value == apple_selector:
                job = next(line for line in reversed(lines[:index]) if re.fullmatch(r"  [\w-]+:", line))
                if job == "  recover-apple-arm64:":
                    continue
            if "self-hosted" in block or '"group"' in block:
                errors.append(f"{workflow.name}:{index + 1} must use GitHub-hosted public runners")
            elif value == "${{ matrix.public_runner }}" or value in approved_tag_runner_labels:
                continue
            else:
                errors.append(f"{workflow.name}:{index + 1} selects an unapproved public runner")
            continue

        if workflow.name == "publish-chocolatey.yml":
            workflow_text = "\n".join(lines)
            events = re.search(r"(?ms)^on:\n(.*?)(?=^[^ \n]|\Z)", workflow_text)
            if (value == "windows-latest"
                    and events is not None
                    and re.findall(r"(?m)^  ([a-z_]+):", events.group(1)) == ["workflow_dispatch"]
                    and "    if: github.ref == 'refs/heads/main'" in lines):
                continue
            errors.append(f"{workflow.name}:{index + 1} must use GitHub-hosted Windows for manual main-branch publication")
            continue

        if hosted_runner.search(value) or hosted_runner.search(block):
            if workflow.name == "freebsd.yml":
                workflow_text = "\n".join(lines)
                events = re.search(r"(?ms)^on:\n(.*?)(?=^permissions:|\Z)", workflow_text)
                attach = re.search(r"(?ms)^  attach:\n(.*?)(?=^  [A-Za-z0-9_-]+:\n|\Z)", workflow_text)
                if (
                    value == "ubuntu-24.04"
                    and "# ng-runner-policy: public-hosted-only-v1" in lines[:2]
                    and events is not None
                    and re.findall(r"(?m)^  ([a-z_]+):", events.group(1)) == ["workflow_call", "push", "workflow_dispatch"]
                    and re.search(r"(?m)^  push:\n    branches: \[main\]\n    paths: \['\.github/workflows/freebsd\.yml'\]$", events.group(1))
                    and re.search(r"(?m)^permissions:\n  contents: read$", workflow_text)
                    and "if: github.repository == 'snapetech-org/slskdN'" in workflow_text
                    and attach is not None
                    and re.search(r"(?m)^    if: github.ref == 'refs/heads/main' && \(inputs.freebsd_tag != '' \|\| github.event.release.tag_name != ''\)$", attach.group(1))
                    and re.search(r"(?m)^    permissions:\n      contents: write$", attach.group(1))
                ):
                    continue
                errors.append(f"{workflow.name}:{index + 1} must use the explicit read-only hosted route and main-only release writer")
                continue

            if workflow.name == "package-smoke.yml":
                workflow_text = "\n".join(lines)
                events = re.search(r"(?ms)^on:\n(.*?)(?=^permissions:|\Z)", workflow_text)
                if (
                    value == "ubuntu-latest"
                    and "# ng-runner-policy: public-hosted-only-v1" in lines[:2]
                    and events is not None
                    and re.findall(r"(?m)^  ([a-z_]+):", events.group(1)) == ["workflow_dispatch"]
                    and re.search(r"(?m)^permissions:\n  contents: read$", workflow_text)
                ):
                    continue
                errors.append(f"{workflow.name}:{index + 1} must keep smoke checks on a read-only manual public route")
                continue
            if workflow.name in {"runtime-sync.yml", "timeways-releases.yml", "sync-unraid-legacy-ghcr.yml"}:
                workflow_text = "\n".join(lines)
                events = re.search(r"(?ms)^on:\n(.*?)(?=^[^ \n]|\Z)", workflow_text)
                if (
                    value == "ubuntu-latest"
                    and "# ng-runner-policy: public-hosted-only-v1" in lines[:2]
                    and events is not None
                    and re.findall(r"(?m)^  ([a-z_]+):", events.group(1)) == ["schedule", "workflow_dispatch"]
                    and re.search(r"(?m)^permissions:\n  contents: read\n(?=\S|\n)", workflow_text)
                    and "github.ref == 'refs/heads/main'" in workflow_text
                ):
                    continue
                errors.append(f"{workflow.name}:{index + 1} must use the approved hosted Linux maintenance triggers and permissions")
                continue
            if workflow.name in public_hosted_workflows:
                workflow_text = "\n".join(lines)
                if (
                    "# ng-runner-policy: public-hosted-only-v1" in workflow_text.splitlines()[:2]
                    and re.search(r"(?m)^permissions:\n  contents: read$", workflow_text)
                    and re.search(r"(?m)^  pull_request:\s*$", workflow_text)
                    and re.search(r"(?m)^  push:\n    branches: \[main\]$", workflow_text)
                    and re.search(r"(?m)^  schedule:$", workflow_text)
                    and not re.search(r"(?m)^  pull_request_target:", workflow_text)
                ):
                    continue
                errors.append(f"{workflow.name}:{index + 1} violates its public hosted runner policy")
                continue
            errors.append(f"{workflow.name}:{index + 1} selects hosted capacity outside an explicit public route")
            continue

        group_match = re.search(r'"group"\s*:\s*"([^\"]+)"', block)
        if group_match is None:
            group_match = re.search(r"(?m)^\s+group:\s*([A-Za-z0-9_-]+)\s*$", block)
        if group_match is None:
            errors.append(f"{workflow.name}:{index + 1} has no approved private runner group")
            continue
        group = group_match.group(1)
        if group not in allowed_groups:
            errors.append(f"{workflow.name}:{index + 1} selects unapproved runner group {group}")
            continue

        if group == "ng-shared-main-jit":
            required = ('"self-hosted"', '"ng-main-run-{0}"', '"gha-{0}-', 'github.run_id')
        elif group == "packer-windows":
            required = ('"self-hosted"', '"gha-{0}-', 'github.run_id')
        elif group == "public-fork-jit":
            required = ('"self-hosted"', 'ng-public-run-${{ github.run_id }}')
        else:
            required = ('gvisor-sandbox',)
        missing = [token for token in required if token not in block]
        if missing:
            errors.append(f"{workflow.name}:{index + 1} lacks private JIT scope: {', '.join(missing)}")

if errors:
    print("\n".join(errors), file=sys.stderr)
    sys.exit(1)
PYTHON
  then
    printf 'workflow runner selectors must use explicit GitHub-hosted routes or compatible private JIT groups with run-scoped labels\n' >&2
    failed=1
  fi

  local gvisor_workflow="$workflow_directory/gvisor-runner-smoke.yml"
  if [[ ! -f "$gvisor_workflow" || -L "$gvisor_workflow" ]] ||
    ! rg -q '^  workflow_dispatch:$' "$gvisor_workflow" ||
    ! rg -q "^    if: github.ref == 'refs/heads/main'$" "$gvisor_workflow" ||
    ! rg -q '^permissions: \{\}$' "$gvisor_workflow" ||
    ! rg -q '^    timeout-minutes: 5$' "$gvisor_workflow"; then
    printf 'gVisor runner smoke must be dispatch-only, main-only, permissionless, and time-bounded\n' >&2
    failed=1
  fi
  if rg -n '^  (push|pull_request|pull_request_target|schedule):$|actions/checkout|secrets\.|github\.token' \
    "$gvisor_workflow"; then
    printf 'gVisor runner smoke must not run untrusted refs or access repository code/secrets\n' >&2
    failed=1
  fi
}

expect_private_workflows

if rg -n '\.NET 8\.0|\.NET 8|aspnetcore-runtime-8\.0|dotnet-runtime-8\.0|dotnet-version: .8\.0\.x.' \
  "$repo_root/packaging/flatpak" \
  "$repo_root/packaging/proxmox-lxc" \
  "$repo_root/docs/FEATURES.md" \
  "$repo_root/docs/dev/e2e-testing-guide.md" \
  "$repo_root/CONTRIBUTING.md" >&2; then
  printf 'Active package/docs runtime references must match net%s.0, not .NET 8.\n' "$target_major" >&2
  failed=1
fi

if [ "$failed" -ne 0 ]; then
  exit 1
fi

printf '.NET runtime/package matrix matches the application target framework.\n'
