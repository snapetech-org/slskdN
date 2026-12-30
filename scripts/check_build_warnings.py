#!/usr/bin/env python3
"""Compare the clean Linux Release unit-test build with a reviewed warning inventory."""
import argparse
from collections import Counter, defaultdict
from functools import lru_cache
import hashlib
import json
from pathlib import Path
import re
import sys

ROOT = Path(__file__).resolve().parents[1]
BASELINE = ROOT / "docs/dev/build-warnings.json"
WARNING = re.compile(r": warning ([A-Za-z]+\d+): (.*)")
LOCATION = re.compile(r"(.+)\((\d+),(\d+)\)$")
PROJECT = re.compile(r" \[([^\]]+\.csproj(?:::[^\]]+)?)\]$")


def fingerprint(text):
    return hashlib.sha256(text.encode()).hexdigest()[:20]


def inventory(lines, root, prefix):
    """Match source text instead of line numbers so inserts do not renumber old debt."""
    @lru_cache(maxsize=32)
    def source(path):
        return (root / path).read_text(encoding="utf-8-sig").splitlines()

    prefix = prefix.rstrip("/") + "/"
    records = {}
    for raw in lines:
        match = WARNING.search(raw)
        if not match:
            continue
        rule, message = match.groups()
        origin = raw[:match.start()].strip()
        if prefix not in origin:
            raise ValueError(f"Unexpected diagnostic location for {rule}: {origin}")
        origin = origin.split(prefix, 1)[1]
        location = LOCATION.fullmatch(origin)
        project = PROJECT.search(message)
        message = PROJECT.sub("", message).replace(prefix, "")
        if location:
            path, row, column = location.groups()
            if not project or not project[1].startswith(prefix) or not (root / path).resolve().is_relative_to(root):
                raise ValueError(f"Unrecognized project or source for {origin}")
            owner = project[1][len(prefix):]
            if int(row) < 1:
                raise ValueError(f"Invalid line for {origin}")
            identity = column + ":" + source(path)[int(row) - 1]
        elif origin.endswith(".csproj"):
            owner = path = origin
            identity = ""
        else:
            raise ValueError(f"Unrecognized warning format for {origin}")
        # Restore and build can report the same project warning twice.
        records[owner, origin, rule, message] = (
            owner, path, rule, fingerprint(identity + "\n" + message))
    return records


def snapshot(records):
    grouped = defaultdict(lambda: defaultdict(list))
    for owner, path, rule, signature in sorted(records.values()):
        grouped[owner][path].append(f"{rule}:{signature}")
    return grouped


def additions(records, baseline):
    allowed = Counter((project, path, item) for project, files in baseline.items()
                      for path, items in files.items() for item in items)
    for (_, origin, rule, message), (project, path, _, signature) in records.items():
        key = project, path, f"{rule}:{signature}"
        if allowed[key] > 0:
            allowed[key] -= 1
        else:
            yield f"{origin}: warning {rule}: {message}"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("log", type=Path)
    parser.add_argument("--prefix", default=str(ROOT), help="Absolute checkout in a downloaded build log")
    parser.add_argument("--write", action="store_true", help="Regenerate for manual review only")
    parser.add_argument("--summary", type=Path)
    args = parser.parse_args()
    with args.log.open(encoding="utf-8-sig") as stream:
        records = inventory(stream, ROOT, args.prefix)
    if not any(project == "src/slskd/slskd.csproj" for project, *_ in records.values()):
        raise ValueError("No app diagnostics in log. Use a clean build and check the logger format.")
    counts = Counter((project, rule) for project, _, rule, _ in records.values())
    report = ["### Clean Release unit-test build", "", f"{len(records)} distinct diagnostics", "",
              "| Project | Rule | Count |", "| --- | --- | ---: |"]
    report.extend(f"| `{project}` | {rule} | {count} |" for (project, rule), count in sorted(counts.items()))
    print("\n".join(report))
    if args.summary:
        with args.summary.open("a", encoding="utf-8") as out:
            print("\n".join(report), file=out)
    if args.write:
        # One entry per source file keeps baseline changes reviewable.
        data = snapshot(records)
        BASELINE.write_text(json.dumps(data, indent=2, sort_keys=True) + "\n", encoding="utf-8")
        return 0
    new = list(additions(records, json.loads(BASELINE.read_text(encoding="utf-8"))))
    for line in new:
        print(line, file=sys.stderr)
    print(f"New warnings: {len(new)}")
    return int(bool(new))


if __name__ == "__main__":
    sys.exit(main())
