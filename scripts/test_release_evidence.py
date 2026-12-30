import unittest
from unittest.mock import patch

from release_evidence import REPO, checks, link, notes_status, skip_reason


class ReleaseEvidenceTests(unittest.TestCase):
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
