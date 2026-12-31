#!/usr/bin/env python3
"""Cross-check a historical release record against GitHub. Does not run downloaded files."""
import argparse
import json
from pathlib import Path
import re
import subprocess

REPO = "snapetech-org/slskdN"


def api(path):
    return json.loads(subprocess.check_output(["gh", "api", f"repos/{REPO}/{path}"]))


def checks(record, assets, jobs):
    expected = [a for a in record["artifacts"] if "sha256" in a]
    names = {a["name"]: "sha256:" + a["sha256"] for a in expected}
    actual = {a["name"]: a["digest"] for a in assets}
    if (not names or len(expected) != len(names) or len(assets) != len(actual) or names != actual
            or any(not re.fullmatch("sha256:[0-9a-f]{64}", value) for value in names.values())):
        raise ValueError("Missing, extra, duplicate or changed GitHub asset")
    for key, page in jobs.items():
        run = record[key]
        rows = page["jobs"]
        if (not rows or len(rows) != page["total_count"] or len({j["id"] for j in rows}) != len(rows)
                or any(j["head_sha"] != record["source"].split("/")[-1] or j["run_id"] != run["id"]
                       or j["run_attempt"] != run["attempt"] for j in rows)):
            raise ValueError("Incomplete or mismatched job set")
        exceptions = {str(j["id"]): [j["name"], j["conclusion"]] for j in rows if j["conclusion"] != "success"}
        if exceptions != run["exceptions"] or len(rows) != run["jobs"]:
            raise ValueError("Job outcomes changed")
    job = next((j for j in jobs["ci"]["jobs"] if j["id"] == record["ci"]["testJob"]), None)
    if not job or job["conclusion"] != "success" or job["name"] != "Build and Test":
        raise ValueError("Missing successful test job")
    if [s["name"] for s in job["steps"] if s["conclusion"] == "skipped"] != record["ci"]["skippedSteps"]:
        raise ValueError("Skipped step list changed")


def test_counts(log):
    """Read the successful Vitest and .NET console formats used for .362."""
    text = re.sub(r"\x1b\[[0-9;]*m", "", log)
    text = re.sub(r"^\S+Z +", "", text, flags=re.M)
    web = re.findall(r"^Tests +(\d+) passed \((\d+)\)\s*$", text, re.M)
    if len(web) != 1 or web[0][0] != web[0][1]:
        raise ValueError("Expected an unambiguous all-passing Web summary")
    results = [{"suite": "Web UI", "passed": int(web[0][0]), "skipped": 0}]
    for section in text.split("Test run for ")[1:]:
        name = section.partition("\n")[0].split("/")[-1].split(".dll ")[0]
        verbose = re.findall(r"^Total tests: (\d+)\s+Passed: (\d+)\s*$", section, re.M)
        brief = re.findall(r"^Passed! +[\-] Failed: +0, Passed: +(\d+), Skipped: +(\d+), Total: +(\d+),", section, re.M)
        if len(verbose) + len(brief) != 1:
            raise ValueError("Missing or ambiguous .NET test summary")
        if brief:
            passed, skipped, total = map(int, brief[0])
        else:
            total, passed = map(int, verbose[0])
            skipped = 0
        if passed < 1 or passed + skipped != total:
            raise ValueError("Nonpassing or incomplete test counts")
        results.append(dict(suite=name, passed=passed, skipped=skipped))
    if len(results) == 1:
        raise ValueError("Missing backend test runs")
    return results


def verify_rollback(record, lines):
    receipt = record["rollback"]
    versions, digests = receipt["versions"], receipt["digests"]
    images = [row["pullDigest"] for row in record["artifacts"] if row.get("pullDigest")]
    if (len(versions) != 3 or len(digests) != 3 or versions[0] != versions[2] or versions[0] == versions[1]
            or versions[1] != record["tag"].removeprefix("v") or digests[0] != digests[2]
            or digests[0] == digests[1] or set(images) != {digests[1]} or receipt["restoredFiles"] < 1):
        raise ValueError("Invalid rollback sequence")
    expected = [f"{version} {digest} ready and authenticated" for version, digest in zip(versions, digests)]
    expected.insert(2, f"Restored matching paths, modes and bytes for {receipt['restoredFiles']} files")
    if lines != expected:
        raise ValueError("Rollback log differs from the recorded replay")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("record", type=Path)
    parser.add_argument("--check-log", action="store_true", help="Requires unexpired GitHub test logs")
    parser.add_argument("--rollback-log", type=Path, help="Output of test-catalog-rollback.py")
    args = parser.parse_args()
    record = json.loads(args.record.read_text())
    tag = record["tag"]
    if not re.fullmatch(r"v\d{10}-slskdn\.\d+", tag):
        parser.error("Invalid stable tag")
    sha = api("commits/" + tag)["sha"]
    base = f"https://github.com/{REPO}"
    if (record["source"] != f"{base}/commit/{sha}" or record["maintainer"] != REPO
            or record["release"] != f"{base}/releases/tag/{tag}"):
        parser.error("Record does not match published tag")
    release = api("releases/tags/" + tag)
    if release["draft"] or release["tag_name"] != tag:
        parser.error("Expected a published release")
    pages = {}
    for key in ("ci", "publication"):
        run = record[key]
        path = f"actions/runs/{int(run['id'])}/attempts/{int(run['attempt'])}"
        pages[key] = api(path + "/jobs?per_page=100")
    checks(record, release["assets"], pages)
    print(f"{tag} assets and historical job outcomes match the record, including recorded failures.")
    if args.rollback_log:
        verify_rollback(record, args.rollback_log.read_text().splitlines())
        print("Rollback sequence and restored file count match the record.")
    if args.check_log:
        job = int(record["ci"]["testJob"])
        raw = subprocess.check_output(["gh", "api", "--allow-escape-sequences",
                                       f"repos/{REPO}/actions/jobs/{job}/logs"])
        if test_counts(raw.decode(errors="replace")) != record["ci"]["testRuns"]:
            parser.error("Test totals differ")
        print("Test summaries match the retained CI log.")


if __name__ == "__main__":
    main()
