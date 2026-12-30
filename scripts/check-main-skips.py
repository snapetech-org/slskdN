#!/usr/bin/env python3
"""Check a main push range before GitHub has a chance to suppress workflows."""
import re
import sys

from release_evidence import SKIP, output, skip_reason


def main(base, head):
    if not all(re.fullmatch(r"[0-9a-f]{40}(?:[0-9a-f]{24})?", ref) for ref in (base, head)):
        raise SystemExit("Expected two full commit IDs")
    rejected = []
    for sha in output("git", "rev-list", f"{base}..{head}").splitlines():
        message = output("git", "show", "-s", "--format=%B", sha)
        if not SKIP.search(message):
            continue
        parents = output("git", "show", "-s", "--format=%P", sha).split()
        if len(parents) == 1:
            # Include both sides of renames. Only edits of existing metadata
            # qualify, so a path change cannot mask deletion of another file.
            diff = output("git", "diff", "--no-renames", "--name-status", parents[0], sha)
            entries = [line.partition("\t") for line in diff.splitlines()]
            if entries and all(status == "M" for status, _, _ in entries):
                paths = [path for _, _, path in entries]
                if skip_reason(message, paths) == "metadata paths":
                    continue
        rejected.append(sha)
    if rejected:
        raise SystemExit("CI skip outside a stable metadata update on main: " + ", ".join(rejected))


if __name__ == "__main__":
    main(*sys.argv[1:])
