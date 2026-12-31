#!/usr/bin/env python3
"""Verify GitHub release files against their recorded hashes, source and publishing workflow."""
import argparse
from hashlib import file_digest
import json
from pathlib import Path
import re
import shutil
import subprocess
import tempfile

from release_evidence import REPO, URL

WORKFLOW = REPO + "/.github/workflows/build-on-tag.yml"


def source_revision(record):
    tag = record["tag"]
    if not re.fullmatch(r"v[0-9]{10}-slskdn\.[0-9]+", tag):
        raise ValueError("Expected a stable release tag")
    revision = subprocess.check_output(
        ["git", "--no-replace-objects", "rev-parse", "--verify", f"refs/tags/{tag}^{{commit}}"],
        cwd=Path(__file__).resolve().parents[1], text=True).strip()
    if record["maintainer"] != REPO or record["source"] != f"{URL}/commit/{revision}":
        raise ValueError("Tag and release source disagree")
    return revision


def verify(record, folder):
    revision = source_revision(record)
    entries = [a for a in record["artifacts"] if "sha256" in a]
    names = [a["name"] for a in entries]
    if not names or sorted(names) != sorted(p.name for p in folder.iterdir()):
        raise ValueError("Supply exactly the recorded GitHub release files")
    results = []
    # Copy into a private directory and check the whole set before invoking gh.
    with tempfile.TemporaryDirectory() as work:
        for entry in entries:
            path = folder / entry["name"]
            if (not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9_.-]*", entry["name"])
                    or path.is_symlink() or not path.is_file()):
                raise ValueError("Invalid release file")
            copy = Path(work) / path.name
            shutil.copyfile(path, copy)
            with copy.open("rb") as stream:
                if file_digest(stream, "sha256").hexdigest() != entry["sha256"]:
                    raise ValueError(f"Digest mismatch for {path.name}")

        for entry in entries:
            command = ["gh", "attestation", "verify", str(Path(work) / entry["name"]), "--repo", REPO,
                       "--signer-workflow", WORKFLOW, "--source-digest", revision, "--format", "json"]
            result = subprocess.run(command, capture_output=True, timeout=120)
            status = "verified" if result.returncode == 0 else "unverified"
            if result.returncode and b"HTTP 404" in result.stderr:
                status = "unverified (HTTP 404)"
            results.append(dict(name=entry["name"], sha256=entry["sha256"], provenance=status))
    return dict(tag=record["tag"], source=record["source"], workflow=WORKFLOW, artifacts=results)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("record", type=Path)
    parser.add_argument("folder", type=Path)
    args = parser.parse_args()
    report = verify(json.loads(args.record.read_text()), args.folder)
    print(json.dumps(report, indent=2))
    if any(row["provenance"] != "verified" for row in report["artifacts"]):
        raise SystemExit("Unverified release provenance")
