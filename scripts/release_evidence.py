#!/usr/bin/env python3
"""Report main-branch checks in a release range. This command never publishes."""
import argparse
import datetime as dt
import json
import os
import re
import subprocess
import tempfile
from pathlib import Path

from container_transfer import IMAGES, SERVER, SIZE

REPO = "snapetech-org/slskdN"
URL = f"https://github.com/{REPO}"
LANES = {
    "Audit": (".github/workflows/security-audit.yml", "push"),
    "CodeQL": (".github/workflows/codeql.yml", "push"),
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


# Check the actual blobs. Some metadata files are executable package recipes.
VERSION_TOKEN = re.compile(rb"(?<![0-9])([0-9]{10})(-slskdn\.|\.slskdn\.|\.)([0-9]+)(?![0-9])")
HASH_FIELD = re.compile(
    rb"""^(?:sha256[ :=]+|source-checksum: sha256/|InstallerSha256: |\$checksum\s*= |sha256sums=\()"""
    rb"""["']?([a-fA-F0-9]{64}|sha256-[A-Za-z0-9+/]{43}=)(?![a-zA-Z0-9])""")


def mechanical_update(before, after, target):
    """Require matching line structure, including line endings, and the announced version."""
    old, new = before.splitlines(keepends=True), after.splitlines(keepends=True)
    if len(old) != len(new) or b"\0" in before + after:
        return False
    stamp, build = target.split(b"-slskdn.")
    for left, right in zip(old, new):
        if left == right:
            continue
        if VERSION_TOKEN.sub(lambda m: stamp + m[2] + build, left) == right:
            continue
        a, b = (HASH_FIELD.match(line.lstrip()) for line in (left, right))
        if not a or not b or len(a[1]) != len(b[1]) or left.replace(a[1], b[1], 1) != right:
            return False
    return True


def classify_commit(sha, message):
    """Apply the same metadata exception in the range report, hooks and full CI."""
    if not SKIP.search(message):
        return "—"
    parents = output("git", "show", "-s", "--format=%P", sha).split()
    if len(parents) != 1:
        return "**review skip**"
    raw = subprocess.check_output(["git", "diff", "--raw", "--no-abbrev", "--no-renames", "-z", parents[0], sha])
    fields = raw.split(b"\0")[:-1]
    paths = [os.fsdecode(name) for name in fields[1::2]]
    reason = skip_reason(message, paths)
    if reason != "metadata paths":
        return reason
    target = message.split()[-3].encode()
    version_changed = False
    for header in fields[::2]:
        mode, new_mode, old_id, new_id, status = header[1:].split()
        if mode != new_mode or mode not in (b"100644", b"100755") or status != b"M":
            return "**review skip**"
        old, new = (subprocess.check_output(["git", "cat-file", "blob", oid]) for oid in (old_id, new_id))
        if not mechanical_update(old, new, target):
            return "**review skip**"
        version_changed |= VERSION_TOKEN.findall(old) != VERSION_TOKEN.findall(new)
    return reason if version_changed else "**review skip**"


def skip_impact(sha, head):
    """Report first-parent scope without treating a later green check as independent coverage."""
    parents = output("git", "show", "-s", "--format=%P", sha).split()
    command = (["git", "diff", "--no-renames", "--name-only", "-z", parents[0], sha]
               if parents else ["git", "ls-tree", "-r", "--name-only", "-z", sha])
    paths = subprocess.check_output(command).decode("utf-8", errors="replace").split("\0")
    changed = subprocess.check_output(
        ["git", "diff", "--no-renames", "--name-only", "-z", sha, head]
    ).decode("utf-8", errors="replace").split("\0")
    scope = sorted(set(paths) - {""})
    return {"first_parent_paths": scope, "different_at_head": sorted(set(scope).intersection(changed))}


def checks(runs):
    result = {}
    for run in runs:
        if run["head_branch"] != "main" or run["repository"]["full_name"].lower() != REPO.lower():
            continue
        for name, lane in LANES.items():
            source = (run["path"], run["event"])
            legacy = name == "CodeQL" and source == ("dynamic/github-code-scanning/codeql", "dynamic")
            if source != lane and not legacy:
                continue
            key = (run["head_sha"], name)
            if key not in result or run["id"] > result[key]["id"]:
                result[key] = run
    return result


def attempt_url(run):
    attempt = run.get("run_attempt")
    if type(attempt) is not int or attempt < 1:
        raise ValueError(f"Missing or invalid attempt for run {run['id']}")
    return f"{URL}/actions/runs/{run['id']}/attempts/{attempt}"


def link(run):
    if not run:
        return "missing"
    status = run["conclusion"] or run["status"]
    return f"[{status}]({attempt_url(run)})"


def lane_evidence(run):
    """Keep skipped and cancelled jobs separate from the workflow conclusion."""
    if not run:
        return {"status": "missing", "jobs": []}
    run_id = run["id"]
    url = attempt_url(run)
    endpoint = f"repos/{REPO}/actions/runs/{run_id}/jobs?filter=latest&per_page=100"
    pages = json.loads(output("gh", "api", "--paginate", "--slurp", endpoint))
    jobs = [job for page in pages for job in page["jobs"]]
    if (not pages or len({job["id"] for job in jobs}) != len(jobs)
            or any(page["total_count"] != len(jobs) for page in pages)):
        raise ValueError(f"Incomplete jobs for run {run_id}")
    if any(job["head_sha"] != run["head_sha"] or job["run_id"] != run_id for job in jobs):
        raise ValueError(f"Job revision mismatch for run {run_id}")
    if any(type(job.get("run_attempt")) is not int or not 1 <= job["run_attempt"] <= run["run_attempt"]
           for job in jobs):
        raise ValueError(f"Invalid or newer job attempt for run {run_id}")
    # A partial rerun can retain successful jobs from an older attempt.
    mixed = any(job["run_attempt"] != run["run_attempt"] for job in jobs)
    return {
        "status": "mixed attempts" if mixed else run["conclusion"] or run["status"],
        "url": url, "attempt": run["run_attempt"],
        "jobs": [{"name": job["name"], "attempt": job["run_attempt"],
                  "status": job["conclusion"] or job["status"],
                  "url": f"{URL}/actions/runs/{run_id}/job/{job['id']}"} for job in jobs],
    }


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
        env = dict(os.environ, RELEASE_NOTES_BASE_COMMIT=base, CHANGELOG_PATH="docs/CHANGELOG.md",
                   RELEASE_NOTES_PRODUCT_NAME="slskdN")
        for cmd in (["bash", "scripts/generate-release-notes.sh", version, notes, head],
                    ["bash", "scripts/validate-release-notes.sh", version, notes]):
            if subprocess.run(cmd, stdout=subprocess.DEVNULL, env=env).returncode:
                return "validation failed"
    return f"validated for {version}"


ARCHIVE_CPUS = {"x86_64": "x64", "x64": "x64", "amd64": "x64", "arm64": "arm64", "aarch64": "arm64"}
ARCHIVE_TARGETS = {"linux-glibc-x64", "linux-glibc-arm64", "linux-musl-x64", "osx-x64", "osx-arm64", "win-x64"}


STAGES = ("metadata", "build", "install", "first_login", "transfer", "upgrade", "uninstall")


def expected_stages(*passed):
    return {key: "passed" if key in passed else "not-run" for key in STAGES}


def container_receipts(manifest, receipts, head, version):
    """Accept completed two-peer tests only for the named public registry and platform."""
    if not receipts:
        return []
    if (not version or not manifest or manifest.get("source") != f"{URL}/commit/{head}"
            or manifest.get("tag") != "v" + version or manifest.get("maintainer") != REPO):
        raise ValueError("Supply the matching version and package manifest for container receipts")
    results = {}
    for row in receipts:
        channel = row["channel"]
        repo = IMAGES[channel]
        platform = row["platform"]
        key = (channel, platform)
        artifact, = [a for a in manifest["artifacts"]
                     if a["name"] == f"{repo}:{version}" and a.get("platform") == platform]
        digest = artifact["pullDigest"]
        old = row["previous_version"]
        start = dt.datetime.fromisoformat(row["started_at"])
        finish = dt.datetime.fromisoformat(row["finished_at"])
        if (key in results or platform not in ("linux/amd64", "linux/arm64")
                or row["source"] != manifest["source"] or row["requested_version"] != version
                or row["project"] != "slskdn" or row["status"] != "passed" or row.get("failure")
                or row["verification_depth"] != "container-transfer-upgrade"
                or row["image"] != f"{repo}@{digest}" or not re.fullmatch("sha256:[a-f0-9]{64}", digest)
                or old != artifact["upgradeFrom"]["version"]
                or row["previous_image"] != repo + "@" + artifact["upgradeFrom"]["pullDigest"]
                or row["previous_image"] == row["image"]
                or not re.fullmatch(re.escape(repo) + "@sha256:[a-f0-9]{64}", row["previous_image"])
                or not re.fullmatch(r"[0-9]{10}-slskdn\.[0-9]+", old)
                or tuple(map(int, re.findall("[0-9]+", old))) >= tuple(map(int, re.findall("[0-9]+", version)))
                or row["stages"] != expected_stages("install", "first_login", "transfer", "upgrade", "uninstall")
                or not start.tzinfo or not finish.tzinfo or start >= finish or row["server"] != SERVER
                or row["bytes_each"] != SIZE or row["mounted_files_preserved"] is not True
                or row["fresh_sha256"] == row["upgraded_sha256"]
                or not all(re.fullmatch("[0-9a-f]{64}", row[k]) for k in ("fresh_sha256", "upgraded_sha256"))):
            raise ValueError("Inconsistent or duplicate container transfer receipt")
        results[key] = row
    return [results[k] for k in sorted(results)]


def archive_receipts(manifest, receipts, head, version):
    """Match supplied smoke evidence to the operator's independent release manifest."""
    if manifest is None and not receipts:
        return []
    if not version or not manifest or not receipts:
        raise ValueError("Supply --version, --package-manifest and at least one --archive-receipt together")
    if (manifest.get("source") != f"{URL}/commit/{head}" or manifest.get("tag") != f"v{version}"
            or manifest.get("maintainer") != REPO):
        raise ValueError("Package manifest does not identify this repository, source and version")
    archives = [a for a in manifest["artifacts"] if a["name"].endswith(".zip")]
    expected = {a["name"]: a["sha256"] for a in archives}
    if len(archives) != len(expected):
        raise ValueError("Ambiguous archive manifest")
    seen = {}
    for receipt in receipts:
        name = receipt.get("archive_name")
        digest = receipt.get("archive_sha256")
        reported = receipt.get("resolved_version", "")
        host = receipt.get("archive_host")
        depth = receipt.get("verification_depth")
        stages = receipt.get("stages")
        privacy_stage = stages.get("privacy", "not-run") if isinstance(stages, dict) else None
        if isinstance(stages, dict) and "privacy" in stages:
            stages = {key: value for key, value in stages.items() if key != "privacy"}
        if privacy_stage not in ("not-run", "passed"):
            raise ValueError("Invalid privacy stage")
        if receipt.get("failure"):
            raise ValueError("Contradictory success and failure")
        profile = receipt.get("profile_upgrade")
        privacy = receipt.get("container_privacy")
        profile_ok = profile == dict(restored=["custom", "legacy", "blank"], loopback=True,
                                     integration=True, yaml_preserved=True)
        privacy_ok = privacy == dict(bind="passed", volume="passed")
        if depth == "installed-binary-version":
            if (stages != expected_stages() or receipt.get("upgrade_source") is not None
                    or receipt.get("bundled_runtime") is not None or profile is not None or privacy is not None):
                raise ValueError("Version check cannot claim other stages")
        if depth == "archive-container-privacy":
            if (stages != expected_stages() or receipt.get("upgrade_source") is not None
                    or receipt.get("bundled_runtime") is not None or profile is not None
                    or privacy_stage != "passed" or not privacy_ok):
                raise ValueError("Incomplete isolated container privacy evidence")
        if depth == "archive-profile-upgrade":
            if (not profile_ok or not isinstance(stages, dict)
                    or stages != expected_stages("first_login", "upgrade")
                    or receipt.get("bundled_runtime") is not None):
                raise ValueError("Incomplete isolated profile upgrade evidence")
            source = receipt.get("upgrade_source")
            if (not isinstance(source, dict) or not isinstance(source.get("tag"), str)
                    or not re.fullmatch(r"v[0-9]{10}-slskdn\.[0-9]+", source["tag"])
                    or not isinstance(source.get("sha256"), str)
                    or not re.fullmatch("[a-f0-9]{64}", source["sha256"]) or source["sha256"] == digest
                    or tuple(map(int, re.findall("[0-9]+", source["tag"]))) >=
                       tuple(map(int, re.findall("[0-9]+", version)))):
                raise ValueError("Invalid previous archive identity")
        if depth == "archive-first-login-transfer":
            runtime = receipt.get("bundled_runtime")
            allowed = [
                expected_stages("first_login", "transfer"),
                expected_stages("first_login", "transfer", "upgrade"),
            ]
            if profile_ok:
                allowed.append(expected_stages("first_login", "transfer", "upgrade"))
            if (not isinstance(host, str) or not host.startswith("linux-")
                    or not isinstance(stages, dict) or not isinstance(runtime, dict)
                    or stages not in allowed
                    or runtime.get("bytes") != 2097152
                    or any(not isinstance(runtime.get(key), str) or not runtime[key].strip()
                           for key in ("coreclr", "aspnet"))
                    or (profile is not None and not profile_ok)
                    or (privacy is not None and not privacy_ok)):
                raise ValueError("Incomplete Linux archive transfer evidence")
            source = receipt.get("upgrade_source")
            if stages.get("upgrade") == "passed":
                if (not isinstance(source, dict) or not isinstance(source.get("tag"), str)
                        or not re.fullmatch(r"v[0-9]{10}-slskdn\.[0-9]+", source["tag"])
                        or not isinstance(source.get("sha256"), str)
                        or not re.fullmatch("[a-f0-9]{64}", source["sha256"]) or source["sha256"] == digest
                        or tuple(map(int, re.findall("[0-9]+", source["tag"]))) >=
                           tuple(map(int, re.findall("[0-9]+", version)))):
                    raise ValueError("Invalid previous archive identity")
            elif source is not None or stages.get("upgrade") != "not-run":
                raise ValueError("Inconsistent archive upgrade stage")
        if profile is not None and not profile_ok:
            raise ValueError("Invalid profile upgrade evidence")
        if (privacy is None and privacy_stage != "not-run") or (privacy is not None and
                (not privacy_ok or privacy_stage != "passed")):
            raise ValueError("Invalid container privacy evidence")
        if (host not in ARCHIVE_TARGETS or name != f"slskdn-main-{host}.zip" or name in seen
                or ARCHIVE_CPUS.get(receipt.get("arch")) != host.rsplit("-", 1)[1]
                or not re.fullmatch(r"[a-f0-9]{64}", digest or "") or expected.get(name) != digest
                or receipt.get("archive_pin_checked") is not True or receipt.get("channel") != "github-archive"
                or receipt.get("status") != "passed" or receipt.get("project") != "slskdn"
                or depth not in ("installed-binary-version", "archive-first-login-transfer",
                                 "archive-profile-upgrade", "archive-container-privacy")
                or receipt.get("requested_version") != f"v{version}"
                or not re.search(r"(?<![\w.+-])v?" + re.escape(version) + r"(?![\w.+-])", reported)):
            raise ValueError("Unmatched, duplicate or insufficient archive receipt")
        seen[name] = dict(archive_host=host, stages=stages, verification_depth=depth,
                          upgrade_source=receipt.get("upgrade_source"), bundled_runtime=receipt.get("bundled_runtime"),
                          profile_upgrade=profile, container_privacy=privacy, privacy_stage=privacy_stage)
    return [{"name": name, "sha256": expected[name], "version_checked": name in seen,
             **seen.get(name, {"archive_host": None, "stages": expected_stages()})} for name in sorted(expected)]


def change_reviews(index, base, messages):
    """Attach review instructions to exact commits. Never infer passing tests."""
    concerns = index["concerns"]
    for key, rules in concerns.items():
        if not re.fullmatch(r"[a-z][a-z0-9-]*", key) or any(
                not isinstance(rules.get(field), str) or not rules[field].strip()
                for field in ("rationale", "checks", "upgrade", "recovery")):
            raise ValueError(f"Incomplete review instructions for {key}")
    historical = index["commits"] if index["base"] == base else {}
    results = {}
    for sha, message in messages.items():
        value = historical.get(sha)
        if value is None:
            # Only accept one explicit selector in the final trailer paragraph.
            _, sep, paragraph = message.rstrip().rpartition("\n\n")
            matches = re.findall(r"^Release-Review:[ \t]*(.*)$", paragraph, re.MULTILINE)
            value = matches[0] if sep and len(matches) == 1 else ""
        names = [key.strip() for key in value.split(",")]
        results[sha] = names if len(set(names)) == len(names) and all(key in concerns for key in names) else []
    return results


def table_text(value):
    return re.sub(r"([^\w\s])", r"\\\1", " ".join(value.split()))


def skip_reviews(number, head, exceptions):
    """Read explicit skip decisions from independent reviews of this candidate."""
    if not number:
        return {}
    if number < 1:
        raise ValueError("Expected a positive pull request number")

    def api(path):
        return json.loads(output("gh", "api", f"repos/{REPO}/{path}"))

    pr = api(f"pulls/{number}")
    if (pr["base"]["repo"]["full_name"].lower() != REPO.lower() or pr["base"]["ref"] != "main"
            or pr["head"]["sha"] != head or pr["draft"] or (pr["state"] != "open" and not pr["merged"])):
        raise ValueError("Review PR must target main and match the exact candidate")
    pages = json.loads(output("gh", "api", "--paginate", "--slurp",
                              f"repos/{REPO}/pulls/{number}/reviews?per_page=100"))
    # GitHub returns reviews in chronological order. A comment is not a new
    # decision. Never revive an older approval after dismissal or rejection.
    decisions = {}
    for page in pages:
        for review in page:
            user = review.get("user")
            if user and review["state"] not in ("COMMENTED", "PENDING"):
                decisions[user["id"]] = review

    approved = {}
    owners = {}
    for uid, review in decisions.items():
        user = review["user"]
        if (review["state"] != "APPROVED" or review["commit_id"] != head or user["type"] != "User"
                or uid == pr["user"]["id"] or not review.get("submitted_at")):
            continue
        lines = (review.get("body") or "").splitlines()
        covered = [sha for sha in exceptions if f"Reviewed-CI-Skip: {sha}" in lines]
        if not covered:
            continue
        role = api(f"collaborators/{user['login']}/permission")
        if role["user"]["id"] != uid or role["permission"] not in ("admin", "maintain", "write"):
            continue
        for sha in covered:
            if sha not in owners:
                commit = api(f"commits/{sha}")
                owners[sha] = {(commit[key] or {}).get("id") for key in ("author", "committer")}
            if None in owners[sha] or uid in owners[sha]:
                continue
            approved[sha] = {"reviewer": user["login"], "candidate": head,
                             "submitted_at": review["submitted_at"],
                             "url": f"{URL}/pull/{number}#pullrequestreview-{review['id']}"}
    return approved


def readiness(lanes, verified, notes, version, archives, unreviewed=(), containers=(), package=None, skipped=()):
    gaps = []
    if skipped:
        gaps.append(f"independent review of {len(skipped)} non-metadata CI skips")
    if unreviewed:
        gaps.append(f"change review for {len(unreviewed)} commits")
    for name in LANES:
        lane = lanes[name]
        if lane["status"] != "success" or not lane["jobs"] or any(
                job["status"] != "success" for job in lane["jobs"]):
            gaps.append(name)
    if not verified:
        gaps.append("exact CI gate")
    if not version or notes != f"validated for {version}":
        gaps.append("versioned notes")
    expected = {f"slskdn-main-{target}.zip" for target in ARCHIVE_TARGETS}
    if len(archives) != len(expected) or {a["name"] for a in archives if a["version_checked"]} != expected:
        gaps.append("six pinned native archive version checks")
    # The release workflow publishes both platforms to both registries. A
    # partial manifest must never narrow the checks needed for a release.
    covered = {(row["channel"], row["platform"]) for row in containers}
    for channel, repo in IMAGES.items():
        for platform in ("linux/amd64", "linux/arm64"):
            matches = [item for item in (package or {}).get("artifacts", [])
                       if item["name"] == f"{repo}:{version}" and item.get("platform") == platform]
            if len(matches) != 1 or (channel, platform) not in covered:
                gaps.append(f"{channel} {platform} transfer and upgrade")
    return {"status": "incomplete" if gaps else "manual review required", "missing_or_unsuccessful": gaps}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("base", help="previous release tag, excluded")
    parser.add_argument("--version", help="logical stable version without the v prefix")
    parser.add_argument("--json-out", type=Path, help="Write the same candidate evidence for automation")
    parser.add_argument("--package-manifest", type=Path, help="Independent version and source digest manifest")
    parser.add_argument("--container-receipt", type=Path, action="append", default=[], help="Pinned image transfer receipt")
    parser.add_argument("--archive-receipt", type=Path, action="append", default=[], help="Pinned archive smoke evidence.json")
    parser.add_argument("--review-pr", type=int, help="Verify independent CI skip reviews on a candidate PR")
    args = parser.parse_args()
    if args.version and not re.fullmatch(r"\d{10}-slskdn\.\d+", args.version):
        parser.error("expected YYYYMMDDHH-slskdn.N")
    base = output("git", "rev-parse", "--verify", "--end-of-options", args.base + "^{commit}")
    head = output("git", "rev-parse", "HEAD")
    try:
        package = json.loads(args.package_manifest.read_text()) if args.package_manifest else None
        containers = container_receipts(package, [json.loads(p.read_text()) for p in args.container_receipt],
                                       head, args.version)
        archives = archive_receipts(package, [json.loads(p.read_text()) for p in args.archive_receipt],
                                    head, args.version) if args.archive_receipt or not containers else []
    except (OSError, ValueError, KeyError, TypeError, AttributeError) as error:
        parser.error(f"Invalid package evidence: {error}")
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
    lanes = {}
    for lane in LANES:
        run = latest.get((head, lane))
        lanes[lane] = lane_evidence(run)
        print(f"- {lane} — {link(run)}")
        if lanes[lane]["status"] == "mixed attempts":
            print("  - Incomplete evidence. Jobs span multiple attempts.")
        for job in lanes[lane]["jobs"]:
            name = job["name"].replace("\n", " ").replace("`", "'")
            print(f"  - `{name}` (attempt {job['attempt']}) — [{job['status']}]({job['url']})")
    ci = latest.get((head, "CI"))
    verified = False
    if ci and lanes["CI"]["status"] == "success":
        verifier = Path(__file__).with_name("verify-release-gate-run.sh")
        verified = subprocess.run(["bash", str(verifier), str(ci["id"]), "main", head],
                                  stdout=subprocess.DEVNULL).returncode == 0
    print("- Exact CI gate — " + ("verified" if verified else "unverified"))
    notes = notes_status(base, head, args.version)
    print("- Versioned notes — " + notes)
    index = json.loads(output("git", "show", head + ":docs/dev/change-review.json"))
    messages = {sha: output("git", "show", "-s", "--format=%B", sha) for sha in commits}
    mapped = change_reviews(index, base, messages)
    unreviewed = [sha for sha in commits if not mapped[sha]]
    skips = {sha: classify_commit(sha, messages[sha]) for sha in commits}
    exceptions = [sha for sha in commits if skips[sha] == "**review skip**"]
    try:
        approvals = skip_reviews(args.review_pr, head, exceptions)
    except (ValueError, KeyError, TypeError, subprocess.CalledProcessError) as error:
        parser.error(f"Cannot verify CI skip reviews: {error}")
    outstanding = [sha for sha in exceptions if sha not in approvals]
    verdict = readiness(lanes, verified, notes, args.version, archives, unreviewed, containers, package, outstanding)
    print(f"- **Release readiness — {verdict['status']}**")
    for gap in verdict["missing_or_unsuccessful"]:
        print(f"  - Missing or unsuccessful — {gap}")
    for archive in archives:
        state = "matched version receipt" if archive["version_checked"] else "unverified"
        completed = [stage for stage, result in archive["stages"].items() if result == "passed"]
        detail = " · " + ", ".join(completed) if completed else ""
        print(f"  - `{archive['name']}` — {state}{detail}")
    for container in containers:
        print(f"  - `{container['image']}` ({container['platform']}) — install, first login, transfer, "
              f"upgrade from {container['previous_version']} and removal passed")
    rows = []
    print("- Channel coverage — match each tested digest to its version and source before promotion\n")
    print("## Change review")
    print("The checks below are required procedures. See the job results for execution evidence.\n")
    print("| Concern | Purpose | Checks | Upgrade impact | Recovery |")
    print("| --- | --- | --- | --- | --- |")
    for name in sorted(set().union(*mapped.values())):
        rules = index["concerns"][name]
        details = " | ".join(table_text(rules[k]) for k in ("rationale", "checks", "upgrade", "recovery"))
        print(f"| {name} | {details} |")
    print("\n| Commit | Subject | Concerns | Audit | CodeQL | Skip marker |")
    print("| --- | --- | --- | --- | --- | --- |")
    for sha in commits:
        message = messages[sha]
        skip = skips[sha]
        subject = message.partition("\n")[0]
        row = {"sha": sha, "subject": subject, "concerns": mapped[sha], "skip": skip}
        if skip == "**review skip**":
            row["review"] = skip_impact(sha, head)
        for lane in ("Audit", "CodeQL"):
            run = latest.get((sha, lane))
            row[lane] = {"id": run["id"], "attempt": run["run_attempt"], "status": run["conclusion"] or run["status"]} if run else None
        rows.append(row)
        audit, code = (link(latest.get((sha, lane))) for lane in ("Audit", "CodeQL"))
        groups = ", ".join(mapped[sha]) or "**needs review**"
        print(f"| [{sha[:10]}]({URL}/commit/{sha}) | {table_text(subject)} | {groups} | {audit} | {code} | {skip} |")

    reviews = [row for row in rows if "review" in row]
    if reviews:
        print("\n## Non-metadata CI skips\n")
        print("Scope compares each commit with its first parent. Later changes do not establish test coverage.\n")
        print("| Commit | Paths | Different at candidate | Missing or unsuccessful checks | Independent review |")
        print("| --- | ---: | ---: | --- | --- |")
        for row in reviews:
            sha = row["sha"]
            missing = [lane for lane in ("Audit", "CodeQL") if (row[lane] or {}).get("status") != "success"]
            scope = row["review"]
            approval = approvals.get(sha)
            decision = f"[{approval['reviewer']}]({approval['url']})" if approval else "missing"
            print(f"| [{sha[:10]}]({URL}/commit/{sha}) | {len(scope['first_parent_paths'])} | "
                  f"{len(scope['different_at_head'])} | {', '.join(missing) or '—'} | {decision} |")

    if args.json_out:
        manifest = {
            "schema": 1, "repository": REPO, "base": base, "source": head,
            "version": args.version, "notes": notes, "exact_ci_verified": verified,
            "checks": lanes, "commits": rows, "readiness": verdict, "archives": archives, "containers": containers,
            "concerns": index["concerns"], "unreviewed": unreviewed, "skip_exceptions": exceptions,
            "skip_reviews": approvals, "outstanding_skips": outstanding,
            "package_digests_verified": False, "rollback_verified": False,
            "limitations": [
                "Package smoke identifies the workflow revision. Verify each tested artifact digest separately.",
                "A successful job can include skipped tests. Inspect the corresponding test reports.",
            ],
        }
        with args.json_out.open("x", encoding="utf-8") as stream:
            json.dump(manifest, stream, indent=2)
            stream.write("\n")


if __name__ == "__main__":
    main()
