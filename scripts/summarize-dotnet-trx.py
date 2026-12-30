#!/usr/bin/env python3
"""Print aggregate test totals from one or more .NET TRX files."""

from __future__ import annotations

import argparse
import sys
import xml.etree.ElementTree as ET
from pathlib import Path


def local_name(tag: str) -> str:
    return tag.rsplit("}", 1)[-1]


def read_counters(path: Path) -> dict[str, int]:
    root = ET.parse(path).getroot()
    counters = next((node for node in root.iter() if local_name(node.tag) == "Counters"), None)
    if counters is None:
        raise ValueError(f"{path}: TRX contains no ResultSummary Counters element")

    values: dict[str, int] = {}
    for name in ("total", "passed", "failed", "error", "timeout", "aborted", "inconclusive", "notRunnable", "notExecuted", "pending"):
        raw = counters.attrib.get(name, "0")
        try:
            values[name] = int(raw)
        except ValueError as error:
            raise ValueError(f"{path}: invalid {name} count {raw!r}") from error
    return values


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("reports", nargs="+", help="TRX report paths; shell globs are supported")
    parser.add_argument("--fail-on-skipped", action="store_true", help="fail if any test was not executed or was inconclusive")
    args = parser.parse_args()

    paths = [Path(item) for item in args.reports if Path(item).is_file()]
    if not paths:
        print("No .NET TRX reports were produced.", file=sys.stderr)
        return 2

    totals = {name: 0 for name in ("total", "passed", "failed", "error", "timeout", "aborted", "inconclusive", "notRunnable", "notExecuted", "pending")}
    try:
        for path in paths:
            report = read_counters(path)
            for name, value in report.items():
                totals[name] += value
            skipped = report["inconclusive"] + report["notRunnable"] + report["notExecuted"] + report["pending"]
            print(f"{path}: total={report['total']} passed={report['passed']} failed={report['failed']} skipped={skipped}")
    except (ET.ParseError, OSError, ValueError) as error:
        print(error, file=sys.stderr)
        return 2

    skipped = totals["inconclusive"] + totals["notRunnable"] + totals["notExecuted"] + totals["pending"]
    failures = totals["failed"] + totals["error"] + totals["timeout"] + totals["aborted"]
    print(f"TRX aggregate: total={totals['total']} passed={totals['passed']} failed={failures} skipped={skipped}")
    if args.fail_on_skipped and skipped:
        print("Skipped or inconclusive tests are not allowed in this regression lane.", file=sys.stderr)
        return 1
    return 0 if failures == 0 else 1


if __name__ == "__main__":
    raise SystemExit(main())
