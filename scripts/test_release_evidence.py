import json
import unittest
from unittest.mock import patch

from release_evidence import REPO, checks, lane_evidence, link, notes_status, skip_reason


class ReleaseEvidenceTests(unittest.TestCase):
    def test_codeql_transition_preserves_old_receipts(self):
        from release_evidence import checks, REPO
        old = dict(id=1, head_branch="main", head_sha="old", repository={"full_name": REPO},
                   path="dynamic/github-code-scanning/codeql", event="dynamic")
        new = dict(old, id=2, head_sha="new", path=".github/workflows/codeql.yml", event="push")
        self.assertEqual({("old", "CodeQL"): old, ("new", "CodeQL"): new},
                         checks([old, new, dict(new, id=3, event="pull_request")]))


    @patch("release_evidence.output")
    def test_job_results_belong_to_candidate_and_skips_survive(self, output):
        run = dict(id=3, head_sha="candidate", conclusion="success")
        job = dict(id=9, name="Package", run_id=3, head_sha="candidate", conclusion="skipped")
        output.return_value = json.dumps([{"jobs": [job], "total_count": 1}])
        self.assertEqual("skipped", lane_evidence(run)["jobs"][0]["status"])
        self.assertEqual("missing", lane_evidence(None)["status"])
        for invalid in (dict(job, run_id=4), dict(job, head_sha="previous")):
            output.return_value = json.dumps([{"jobs": [invalid], "total_count": 1}])
            with self.assertRaises(ValueError):
                lane_evidence(run)
        output.return_value = json.dumps([{"jobs": [job], "total_count": 2}])
        with self.assertRaises(ValueError):
            lane_evidence(run)

    def test_only_expected_metadata_paths_match(self):
        subject = "chore(release): update stable metadata to 2026121619-slskdn.362 [skip ci]"
        self.assertEqual(skip_reason(subject, ["flake.nix"]), "metadata paths")
        for files in ([], ["flake.nix", "src/example.cs"], ["packaging/unknown"]):
            self.assertIn("review", skip_reason(subject, files))
        self.assertIn("review", skip_reason("change\n\nskip-checks: true", ["flake.nix"]))
        self.assertIn("review", skip_reason("feature [CI SKIP]", ["flake.nix"]))
        self.assertEqual(skip_reason("regular change", []), "—")

    def test_wrong_scope_and_superseded_success_are_not_evidence(self):
        run = dict(id=1, head_sha="abc", head_branch="main", repository={"full_name": REPO},
                   path=".github/workflows/security-audit.yml", event="push", conclusion="success")
        runs = [dict(run, id=2, conclusion="cancelled"), run, dict(run, id=3, event="schedule"),
                dict(run, id=4, head_branch="other"), dict(run, id=5, repository={"full_name": "fork"}),
                dict(run, id=6, head_sha="def", conclusion=None, status="queued")]
        result = checks(runs)
        self.assertIn("cancelled", link(result["abc", "Audit"]))
        self.assertIn("queued", link(result["def", "Audit"]))
        self.assertEqual(link(result.get(("abc", "CI"))), "missing")

    @patch("release_evidence.output")
    def test_notes_must_be_new_dated_and_unique(self, output):
        version = "2026121619-slskdn.362"
        heading = f"## [{version}] — 2026-12-16"
        for candidate in ("## [Unreleased]", heading, heading + "\n" + heading):
            output.side_effect = [candidate, heading]
            self.assertIn("missing", notes_status("base", "head", version))
        output.side_effect = [heading.replace("12-16", "12-32"), ""]
        self.assertEqual(notes_status("base", "head", version), "invalid date")


if __name__ == "__main__":
    unittest.main()
