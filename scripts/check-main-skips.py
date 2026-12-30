#!/usr/bin/env python3
"""Check a main push range before GitHub has a chance to suppress workflows."""
import re
import subprocess
import sys

from release_evidence import classify_commit


def main(base, head):
    if not all(re.fullmatch(r"[0-9a-f]{40}(?:[0-9a-f]{24})?", ref) for ref in (base, head)):
        raise SystemExit("Expected two full commit IDs")
    log = subprocess.check_output(["git", "log", "-z", "--format=%H%x00%B", f"{base}..{head}"])
    fields = log.decode("utf-8", errors="replace").split("\0")
    rejected = []
    for sha, message in zip(fields[::2], fields[1::2]):
        if classify_commit(sha, message.strip()) == "**review skip**":
            rejected.append(sha)
    if rejected:
        raise SystemExit("CI skip outside a stable metadata update on main: " + ", ".join(rejected))


if __name__ == "__main__":
    main(*sys.argv[1:])
