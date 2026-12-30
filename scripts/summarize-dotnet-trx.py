#!/usr/bin/env python3
"""Print aggregate test totals from one or more .NET TRX files."""

from __future__ import annotations

import argparse
import sys
import xml.etree.ElementTree as ET
from pathlib import Path


def local_name(tag: str) -> str:
    return tag.rsplit("}", 1)[-1]


def read_report(path: Path) -> tuple[dict[str, int], set[str]]:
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
    passed_ids = {node.get("testId") for node in root.iter()
                  if local_name(node.tag) == "UnitTestResult" and node.get("outcome") == "Passed"}
    classes = {method.get("className", "").split(".")[-1]
               for test in root.iter() if local_name(test.tag) == "UnitTest" and test.get("id") in passed_ids
               for method in test if local_name(method.tag) == "TestMethod"}
    return values, classes


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("reports", nargs="+", help="TRX report paths; shell globs are supported")
    parser.add_argument("--fail-on-skipped", action="store_true", help="fail if any test was not executed or was inconclusive")
    parser.add_argument("--minimum-passed", type=int, default=1, help="Minimum number of passing tests required")
    parser.add_argument("--require-class", action="append", default=[], help="Require a passing test in this class")
    args = parser.parse_args()

    paths = [Path(item) for item in args.reports if Path(item).is_file()]
    if not paths:
        print("No .NET TRX reports were produced.", file=sys.stderr)
        return 2

    totals = {name: 0 for name in ("total", "passed", "failed", "error", "timeout", "aborted", "inconclusive", "notRunnable", "notExecuted", "pending")}
    observed = set()
    try:
        for path in paths:
            report, classes = read_report(path)
            observed.update(classes)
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
    missing = sorted(set(args.require_class) - observed)
    if missing:
        print("No passing cases for " + ", ".join(missing), file=sys.stderr)
        return 1
    if totals["passed"] < args.minimum_passed:
        print(f"Expected at least {args.minimum_passed} passing tests.", file=sys.stderr)
        return 1
    if args.fail_on_skipped and (skipped or totals["passed"] != totals["total"]):
        print("Skipped or inconclusive tests are not allowed in this regression lane.", file=sys.stderr)
        return 1
    return 0 if failures == 0 else 1


if __name__ == "__main__":
    raise SystemExit(main())
