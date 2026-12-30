#!/usr/bin/env python3
"""Review public tracker metadata without treating issue closure as proof of a fix."""
import argparse
from datetime import datetime, timezone
import json
from pathlib import Path
from statistics import median
import subprocess

QUERY = """
query($endCursor: String) {
 repository(owner:"snapetech-org",name:"slskdN") {
  issues(states:CLOSED,first:100,after:$endCursor,orderBy:{field:CREATED_AT,direction:ASC}) {
   pageInfo {hasNextPage endCursor}
   totalCount
   nodes {
    number createdAt closedAt stateReason
    labels(first:100){totalCount nodes{name}}
    comments{totalCount}
    closedByPullRequestsReferences(first:20){totalCount nodes{number}}
   }
  }
 }
}
"""


def summarize(pages):
    cohorts = {"bug": [], "enhancement": [], "both": [], "neither": []}
    seen = set()
    for page in pages:
        if page.get("errors"):
            raise ValueError("Incomplete GitHub response")
        issues = page["data"]["repository"]["issues"]
        for item in issues["nodes"]:
            number = item["number"]
            if number in seen:
                raise ValueError("Issue repeated during pagination")
            seen.add(number)
            for field in ("labels", "closedByPullRequestsReferences"):
                if len(item[field]["nodes"]) != item[field]["totalCount"]:
                    raise ValueError(f"Incomplete {field} for #{number}")
            labels = {label["name"] for label in item["labels"]["nodes"]} & {"bug", "enhancement"}
            group = "both" if len(labels) == 2 else next(iter(labels), "neither")
            start, end = (datetime.fromisoformat(item[key].replace("Z", "+00:00"))
                          for key in ("createdAt", "closedAt"))
            if end < start:
                raise ValueError("Negative elapsed time")
            cohorts[group].append({
                "number": number,
                "seconds": int((end - start).total_seconds()),
                "comments": item["comments"]["totalCount"],
                "pulls": [pr["number"] for pr in item["closedByPullRequestsReferences"]["nodes"]],
            })
    if not pages or any(len(seen) != page["data"]["repository"]["issues"]["totalCount"] for page in pages):
        raise ValueError("Closed issue count changed or pages missing")
    return {key: {
        "count": len(rows),
        "medianSecondsToClose": median(row["seconds"] for row in rows) if rows else None,
        "noComments": sum(not row["comments"] for row in rows),
        "linkedPR": sum(bool(row["pulls"]) for row in rows),
        "noCommentOrPR": [row["number"] for row in rows if not row["comments"] and not row["pulls"]],
        "issues": [row["number"] for row in rows],
        "closingPRs": {row["number"]: row["pulls"] for row in rows if row["pulls"]},
    } for key, rows in cohorts.items()}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--input", type=Path, help="Offline gh api graphql --paginate --slurp response")
    args = parser.parse_args()
    raw = args.input.read_bytes() if args.input else subprocess.check_output(
        ["gh", "api", "graphql", "--paginate", "--slurp", "-f", "query=" + QUERY])
    print(json.dumps({"generated": datetime.now(timezone.utc).date().isoformat(),
                      "scope": "snapetech-org/slskdN closed issues, grouped by current labels",
                      "cohorts": summarize(json.loads(raw))}, indent=2))
