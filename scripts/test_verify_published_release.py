import json
from pathlib import Path
import unittest

from verify_published_release import checks, test_counts as parse_counts, verify_rollback


class PublishedRecordTests(unittest.TestCase):
    def setUp(self):
        path = Path(__file__).resolve().parents[1] / "docs/dev/verification-362.json"
        self.record = json.loads(path.read_text())
        self.assets = [dict(name=a["name"], digest="sha256:" + a["sha256"])
                       for a in self.record["artifacts"] if "sha256" in a]
        self.pages = {}
        for key in ("ci", "publication"):
            run = self.record[key]
            jobs = [dict(id=int(i), name=label, conclusion=status) for i, (label, status) in run["exceptions"].items()]
            if key == "ci":
                jobs.append(dict(id=run["testJob"], name="Build and Test", conclusion="success",
                                 steps=[dict(name=name, conclusion="skipped") for name in run["skippedSteps"]]))
            jobs.extend(dict(id=i, name="fixture", conclusion="success") for i in range(run["jobs"] - len(jobs)))
            for item in jobs:
                item.update(head_sha=self.record["source"].split("/")[-1], run_id=run["id"], run_attempt=run["attempt"])
            self.pages[key] = dict(total_count=len(jobs), jobs=jobs)

    def test_missing_extra_and_duplicate_assets(self):
        self.assertEqual(len(self.assets), 13)
        checks(self.record, self.assets, self.pages)
        for rows in (self.assets[1:], self.assets + [self.assets[0]],
                     self.assets + [dict(name="extra", digest="sha256:" + "1" * 64)]):
            with self.assertRaises(ValueError):
                checks(self.record, rows, self.pages)

    def test_wrong_source_or_attempt_and_hidden_failure(self):
        for patch in (dict(head_sha="wrong"), dict(run_attempt=0), dict(conclusion="success")):
            job = self.pages["publication"]["jobs"][1]
            previous = job.copy()
            job.update(patch)
            with self.assertRaises(ValueError):
                checks(self.record, self.assets, self.pages)
            job.update(previous)

    def test_skips_and_incomplete_counts(self):
        sample = ("Tests  12 passed (12)\nTest run for /suite.dll (net11.0)\n"
                  "Passed! - Failed: 0, Passed: 4, Skipped: 1, Total: 5, Duration: 10 s\n")
        self.assertEqual(parse_counts(sample)[1]["skipped"], 1)
        for broken in (sample.replace("(12)", "(13)"), sample.replace("Total: 5", "Total: 4"), sample * 2):
            with self.assertRaises(ValueError):
                parse_counts(broken)

    def test_rollback_requires_authenticated_restoration(self):
        row = self.record["rollback"]
        lines = [f"{v} {d} ready and authenticated" for v, d in zip(row["versions"], row["digests"])]
        lines.insert(2, "Restored matching paths, modes and bytes for 22 files")
        verify_rollback(self.record, lines)
        with self.assertRaises(ValueError):
            verify_rollback(self.record, lines[:-1])
        self.record["rollback"]["digests"][2] = "different"
        with self.assertRaises(ValueError):
            verify_rollback(self.record, lines)


if __name__ == "__main__":
    unittest.main()
