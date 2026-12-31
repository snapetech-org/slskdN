#!/usr/bin/env python3
"""Reconcile manually reviewed outcomes with a frozen issue cohort. Emit no free text."""

import json
from collections import Counter
from datetime import datetime
from pathlib import Path
from statistics import median
import subprocess

# Issue, reporter comment, observed build, result for the specific task.
REVIEWS = (
    (148, 4105423612, ".89-1", "confirmed"),
    (193, 4213150750, ".119", "confirmed"),
    (200, 4243367758, None, "repeat"),
    (201, 4279016462, None, "repeat"),
)


def collect(endpoint):
    raw = subprocess.check_output([
        "gh", "api", "--paginate", "--slurp",
        "repos/snapetech-org/slskdN/issues" + endpoint,
    ])
    return [item for page in json.loads(raw) for item in page]


def summarize(snapshot, issues, comments, reviews=REVIEWS):
    expected = {n for group in snapshot["cohorts"].values() for n in group["issues"]}
    cohort = {}
    for issue in issues:
        n = issue["number"]
        if "pull_request" in issue or n not in expected:
            continue
        if n in cohort or issue["state"] != "closed":
            raise ValueError("Duplicate or reopened issue")
        cohort[n] = issue
    if set(cohort) != expected:
        raise ValueError("Incomplete issue snapshot")
    counts = Counter()
    indexed = {}
    bots = []
    for comment in comments:
        n = int(comment["issue_url"].rsplit("/", 1)[1])
        if n not in cohort:
            continue
        cid = comment["id"]
        if cid in indexed:
            raise ValueError("Duplicate comment")
        indexed[cid] = (n, comment)
        counts[n] += 1
        if comment["user"]["type"] == "Bot":
            bots.append([n, cid])
    if any(counts[n] != issue["comments"] for n, issue in cohort.items()):
        raise ValueError("Incomplete comment snapshot")

    outcomes = {}
    durations = []
    for n, cid, build, status in reviews:
        if n in outcomes or status not in ("confirmed", "repeat"):
            raise ValueError("Ambiguous outcome")
        number, comment = indexed[cid]
        issue = cohort[n]
        if number != n or comment["user"]["id"] != issue["user"]["id"]:
            raise ValueError("Wrong thread or reporter")
        start = datetime.fromisoformat(issue["created_at"].replace("Z", "+00:00"))
        end = datetime.fromisoformat(comment["created_at"].replace("Z", "+00:00"))
        if end < start or (build and build not in comment["body"]):
            raise ValueError("Inconsistent review evidence")
        if status == "confirmed":
            if not build:
                raise ValueError("Missing tested version")
            durations.append(int((end - start).total_seconds()))
        outcomes[n] = dict(comment=cid, reported=issue["created_at"],
                           observed=comment["created_at"], build=build, outcome=status)
    return dict(issues=len(cohort), comments=len(indexed), botComments=sorted(bots),
                reviewed=outcomes, confirmations=len(durations),
                unverifiedInReview=len(outcomes) - len(durations),
                medianSecondsToConfirmation=median(durations) if durations else None)


if __name__ == "__main__":
    source = Path(__file__).resolve().parents[1] / "docs/dev/closures-20261230.json"
    print(json.dumps(summarize(json.loads(source.read_text()),
                               collect("?state=closed&per_page=100"),
                               collect("/comments?per_page=100")), indent=2))
