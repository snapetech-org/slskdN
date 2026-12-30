#!/usr/bin/env python3
"""Report main-branch checks in a release range. This command never publishes."""
import argparse
import datetime as dt
import json
import re
import subprocess
import tempfile
from pathlib import Path

REPO = "snapetech-org/slskdN"
URL = f"https://github.com/{REPO}"
LANES = {
    "Audit": (".github/workflows/security-audit.yml", "push"),
    "CodeQL": ("dynamic/github-code-scanning/codeql", "dynamic"),
    "CI": (".github/workflows/ci.yml", "workflow_dispatch"),
    "Windows smoke": (".github/workflows/windows-smoke.yml", "workflow_dispatch"),
    "Package smoke": (".github/workflows/package-smoke.yml", "workflow_dispatch"),
}
SKIP = re.compile(r"\[(?:skip ci|ci skip|no ci|skip actions|actions skip)\]|^skip-checks:\s*true\s*$",
                  re.IGNORECASE | re.MULTILINE)
METADATA = set("""
Formula/slskdn.rb flake.nix packaging/aur/PKGBUILD packaging/aur/PKGBUILD-bin
packaging/chocolatey/slskdn.nuspec packaging/chocolatey/tools/chocolateyinstall.ps1
packaging/debian/changelog packaging/flatpak/FLATHUB_SUBMISSION.md
packaging/flatpak/io.github.slskd.slskdn.yml packaging/flatpak/tech.snape.slskdN.yml
packaging/helm/slskdn/Chart.yaml packaging/helm/slskdn/README.md
packaging/homebrew/Formula/slskdn.rb packaging/proxmox-lxc/README.md
packaging/rpm/slskdn.spec packaging/snap/snapcraft.yaml
packaging/truenas-scale/charts/slskdn/Chart.yaml
packaging/winget/snapetech.slskdn.installer.yaml
packaging/winget/snapetech.slskdn.locale.en-US.yaml
packaging/winget/snapetech.slskdn.yaml
""".split())


def output(*args):
    return subprocess.check_output(args, text=True).strip()


def skip_reason(message, paths):
    if not SKIP.search(message):
        return "—"
    if (re.fullmatch(r"chore\(release\): update stable metadata to \d{10}-slskdn\.\d+ \[skip ci\]", message)
            and paths and set(paths) <= METADATA):
        return "metadata paths"
    return "**review skip**"


def checks(runs):
    result = {}
    for run in runs:
        if run["head_branch"] != "main" or run["repository"]["full_name"].lower() != REPO.lower():
            continue
        for name, lane in LANES.items():
            if (run["path"], run["event"]) != lane:
                continue
            key = (run["head_sha"], name)
            if key not in result or run["id"] > result[key]["id"]:
                result[key] = run
    return result


def link(run):
    if not run:
        return "missing"
    status = run["conclusion"] or run["status"]
    return f"[{status}]({URL}/actions/runs/{run['id']})"


def notes_status(base, head, version):
    if not version:
        return "unverified (supply --version)"
    heading = re.compile(r"^## \[" + re.escape(version) + r"\] — (\d{4}-\d{2}-\d{2})$", re.MULTILINE)
    matches = heading.findall(output("git", "show", head + ":docs/CHANGELOG.md"))
    if len(matches) != 1 or heading.search(output("git", "show", base + ":docs/CHANGELOG.md")):
        return "missing, duplicated or already released"
    try:
        dt.date.fromisoformat(matches[0])
    except ValueError:
        return "invalid date"
    if output("git", "status", "--porcelain", "--untracked-files=no"):
        return "unverified (tracked changes in checkout)"
    with tempfile.TemporaryDirectory() as directory:
        notes = str(Path(directory) / "notes.md")
        for cmd in (["bash", "scripts/generate-release-notes.sh", version, notes, head],
                    ["bash", "scripts/validate-release-notes.sh", version, notes]):
            if subprocess.run(cmd, stdout=subprocess.DEVNULL).returncode:
                return "validation failed"
    return f"validated for {version}"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("base", help="previous release tag, excluded")
    parser.add_argument("--version", help="logical stable version without the v prefix")
    args = parser.parse_args()
    if args.version and not re.fullmatch(r"\d{10}-slskdn\.\d+", args.version):
        parser.error("expected YYYYMMDDHH-slskdn.N")
    base = output("git", "rev-parse", "--verify", "--end-of-options", args.base + "^{commit}")
    head = output("git", "rev-parse", "HEAD")
    subprocess.run(["git", "merge-base", "--is-ancestor", base, head], check=True)
    commits = output("git", "rev-list", "--topo-order", f"{base}..{head}").splitlines()
    if not commits:
        parser.error("empty release range")
    earliest = min(map(int, output("git", "log", "--format=%ct", f"{base}..{head}").splitlines()))
    date = dt.datetime.fromtimestamp(earliest, dt.timezone.utc).date()
    endpoint = f"repos/{REPO}/actions/runs?branch=main&per_page=100&created=%3E%3D{date}"
    pages = json.loads(output("gh", "api", "--paginate", "--slurp", endpoint))
    runs = [run for page in pages for run in page["workflow_runs"]]
    if len({run["id"] for run in runs}) < pages[0]["total_count"]:
        parser.error("incomplete Actions history, query a shorter range")
    latest = checks(runs)
    print(f"# Release evidence for [{head}]({URL}/tree/{head})\n")
    print(f"[{len(commits)} commits since the base]({URL}/compare/{base}...{head})\n")
    print("Latest matching main runs only. Missing means no matching run was returned.")
    print("A workflow conclusion does not verify individual jobs or the artifact tested.\n")
    for lane in LANES:
        print(f"- {lane} — {link(latest.get((head, lane)))}")
    ci = latest.get((head, "CI"))
    verified = False
    if ci and ci["conclusion"] == "success":
        verifier = Path(__file__).with_name("verify-release-gate-run.sh")
        verified = subprocess.run(["bash", str(verifier), str(ci["id"]), "main", head],
                                  stdout=subprocess.DEVNULL).returncode == 0
    print("- Exact CI gate — " + ("verified" if verified else "unverified"))
    print("- Versioned notes — " + notes_status(base, head, args.version))
    print("- Channel coverage — match each tested digest to its version and source before promotion\n")
    print("| Commit | Audit | CodeQL | Skip marker |")
    print("| --- | --- | --- | --- |")
    for sha in commits:
        message = output("git", "show", "-s", "--format=%B", sha)
        paths = output("git", "diff", "--name-only", sha + "^", sha).splitlines() if SKIP.search(message) else []
        audit, code = (link(latest.get((sha, lane))) for lane in ("Audit", "CodeQL"))
        print(f"| [{sha[:10]}]({URL}/commit/{sha}) | {audit} | {code} | {skip_reason(message, paths)} |")


if __name__ == "__main__":
    main()
