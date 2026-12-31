#!/usr/bin/env python3
"""Compare an unexecuted release installer against an independently trusted checkout."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import subprocess

ROOT = Path(__file__).resolve().parents[1]
REPO = "snapetech-org/slskdN"
NAME = "install-linux-release.sh"


def verify(receipt, directory, tag, source):
    if not re.fullmatch(r"v[0-9]{10}-slskdn\.[0-9]+", tag) or not re.fullmatch("[a-f0-9]{40}", source):
        raise ValueError("Supply the exact stable tag and full trusted commit ID")
    if (receipt.get("tag") != tag or receipt.get("maintainer") != REPO or
            receipt.get("source") != f"https://github.com/{REPO}/commit/{source}"):
        raise ValueError("Manifest does not match the selected release and source")

    def git(*args):
        return subprocess.check_output(["git", "--no-replace-objects", *args], cwd=ROOT)

    if git("rev-parse", "--verify", f"refs/tags/{tag}^{{commit}}").decode().strip() != source:
        raise ValueError("Local tag does not identify the trusted source")
    blob = git("show", source + ":packaging/linux/install-from-release.sh")
    expected = hashlib.sha256(blob).hexdigest()
    entries = [a.get("sha256") for a in receipt["artifacts"] if a.get("name") == NAME]
    if entries != [expected]:
        raise ValueError("Expected one installer digest matching the tagged source")
    installer = directory / NAME
    sums = directory / "SHA256SUMS.txt"
    for path in (installer, sums):
        if path.is_symlink() or not path.is_file():
            raise ValueError(f"Missing or non-regular file {path.name}")
    matches = [line for line in sums.read_text().splitlines() if line.endswith(NAME)]
    if matches != [f"{expected}  {NAME}"]:
        raise ValueError("Release checksum missing, duplicated or different from trusted source")
    if installer.read_bytes() != blob:
        raise ValueError("Installer differs from trusted source")
    return expected


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("manifest", type=Path)
    parser.add_argument("directory", type=Path)
    parser.add_argument("tag")
    parser.add_argument("source")
    args = parser.parse_args()
    try:
        digest = verify(json.loads(args.manifest.read_text()), args.directory, args.tag, args.source)
    except (OSError, ValueError, KeyError, TypeError, AttributeError, subprocess.CalledProcessError) as error:
        parser.error(str(error))
    print(f"{args.tag} source and installer match SHA-256 {digest}. No execution or attestation check performed.")
