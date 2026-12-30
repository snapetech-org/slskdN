"""Reconcile the December audit, priority index and remaining handoff checks."""
import argparse
from collections import Counter
import json
from pathlib import Path
import re

DOCS = Path(__file__).resolve().parents[1] / "docs/dev"
REGISTER = DOCS / "slskdn-remediation-register.md"
HANDOFF = DOCS / "slskdn-handoff.md"
EXPECTED = {f"F{i:02}" for i in range(1, 85)}


def require(ok, message):
    if not ok:
        raise ValueError(message)


def reconcile(register, handoff):
    records = {}
    sections = re.split(r"^## (W\d+)\n", register, flags=re.M)
    require(sections[1::2] == [f"W{i:02}" for i in range(1, 11)], "Expected W01 through W10 in order")
    for area, section in zip(sections[1::2], sections[2::2]):
        entries = re.split(r"^### (F\d+)\n", section, flags=re.M)
        priorities = Counter()
        for key, body in zip(entries[1::2], entries[2::2]):
            require(key in EXPECTED and key not in records, f"Unknown or repeated finding {key}")
            title = re.search(r"^\*\*(.*?)\*\* · (P[123]) · (.+)$", body, re.M)
            acceptance = re.search(r"^\*\*Work and acceptance\*\* — (.+)$", body, re.M)
            evidence = re.findall(r"^- \[([x ])\] (Verified|In progress|Open) — (.+) · (F\d+)$", body, re.M)
            require(title and acceptance and len(evidence) == 1, f"Missing or duplicate evidence for {key}")
            tick, state, note, label = evidence[0]
            require(label == key and (tick == "x") == (state == "Verified"), f"Inconsistent state for {key}")
            priorities[title[2]] += 1
            records[key] = dict(area=area, title=title[1], priority=title[2], category=title[3],
                                acceptance=acceptance[1], state=state, evidence=note)
        counts = [sum(priorities.values()), *(priorities[f"P{i}"] for i in range(1, 4))]
        totals = " | ".join(map(str, counts))
        require(re.search(rf"^\| \[{area}\]\(#{area.lower()}\) [^|]+\| {re.escape(totals)} \|$",
                          sections[0], re.M), f"Incorrect totals for {area}")
    require(set(records) == EXPECTED, f"Missing findings {sorted(EXPECTED - records.keys())}")
    for priority in ("P1", "P2", "P3"):
        expected = sorted(k for k, r in records.items() if r["priority"] == priority)
        index = " · ".join(f"[{key}](#{key.lower()})" for key in expected)
        require(f"**{priority}** — {index}" in register.splitlines(), f"Incorrect priority index for {priority}")

    for line in handoff.splitlines():
        if not line.startswith("| [F"):
            continue
        link, area, condition, task = (value.strip() for value in line.strip("|").split("|"))
        key = link[1:4]
        require(key in records and link == f"[{key}](slskdn-remediation-register.md#{key.lower()})",
                f"Bad handoff link {link}")
        record = records[key]
        require(record["area"] == area and record["state"] != "Verified" and "next" not in record
                and condition and task, f"Invalid or repeated handoff row for {key}")
        record.update(condition=condition, next=task)
    missing = [key for key, r in records.items() if r["state"] != "Verified" and "next" not in r]
    require(not missing, f"Missing next checks for {missing}")
    count = Counter(r["state"] for r in records.values())
    summary = f"{count['Verified']} verified, {count['In progress']} in progress, {count['Open']} open"
    for text in (register.partition(" current register")[2].split("###")[0], handoff):
        require(f"**{summary}**" in text, f"Expected {summary}")
    return dict(counts=dict(count), findings=records)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--json", action="store_true", help="Print the complete reconciled register")
    args = parser.parse_args()
    try:
        report = reconcile(REGISTER.read_text(encoding="utf-8"), HANDOFF.read_text(encoding="utf-8"))
    except ValueError as exc:
        raise SystemExit(str(exc)) from exc
    if args.json:
        print(json.dumps(report, ensure_ascii=False, indent=2))
    else:
        print(f"{len(report['findings'])} findings reconciled. {report['counts']}")
