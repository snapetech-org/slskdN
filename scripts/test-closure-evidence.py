#!/usr/bin/env python3
from pathlib import Path
import runpy
import unittest

summarize = runpy.run_path(str(Path(__file__).with_name("closure-evidence.py")))["summarize"]


def issue(number, labels=(), pulls=(), comments=0):
    return {
        "number": number,
        "createdAt": "2026-12-01T00:00:00Z",
        "closedAt": "2026-12-01T00:01:00Z",
        "labels": {"totalCount": len(labels), "nodes": [{"name": label} for label in labels]},
        "comments": {"totalCount": comments},
        "closedByPullRequestsReferences": {"totalCount": len(pulls), "nodes": [{"number": pr} for pr in pulls]},
    }


def page(total, *items):
    return {"data": {"repository": {"issues": {"totalCount": total, "nodes": items}}}}


class ClosureChecks(unittest.TestCase):
    def test_pages_and_distinct_labels(self):
        result = summarize([
            page(4, issue(1, ["bug"]), issue(2, ["enhancement"], comments=1)),
            page(4, issue(3, ["bug", "enhancement"]), issue(4, pulls=[5])),
        ])
        self.assertEqual([row["count"] for row in result.values()], [1] * 4)
        self.assertEqual(result["bug"]["medianSecondsToClose"], 60)
        self.assertEqual(result["bug"]["noCommentOrPR"], [1])
        self.assertEqual(result["neither"]["noComments"], 1)
        self.assertEqual(result["neither"]["noCommentOrPR"], [])
        self.assertEqual(result["neither"]["closingPRs"], {4: [5]})

    def test_incomplete_results(self):
        truncated = issue(1)
        truncated["closedByPullRequestsReferences"]["totalCount"] = 2
        for pages in ([], [page(1)], [page(2, issue(1), issue(1))], [page(1, truncated)]):
            with self.assertRaises(ValueError):
                summarize(pages)
        self.assertIsNone(summarize([page(0)])["bug"]["medianSecondsToClose"])


if __name__ == "__main__":
    unittest.main()
