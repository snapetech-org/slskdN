"""Validate the public report paths offline without opening an issue."""
from pathlib import Path
import unittest

import yaml

FORMS = Path(__file__).resolve().parents[1] / ".github" / "ISSUE_TEMPLATE"


class ReportTests(unittest.TestCase):
    def test_conditional_fields_and_privacy(self):
        for name in ["01-bug-report", "01-intermittent"]:
            with self.subTest(name=name):
                form = yaml.safe_load((FORMS / (name + ".yml")).read_text())
                entries = [item for item in form["body"] if item["type"] != "markdown"]
                fields = {item["id"]: item for item in entries}
                self.assertEqual(len(fields), len(entries))
                expected = {"version", "environment", "behavior", "reproduction",
                            "scope", "connection", "privacy"}
                if name == "01-intermittent":
                    expected.update({"elapsed", "last-good", "recovery"})
                self.assertEqual(set(fields), expected)
                for key in expected - {"privacy"}:
                    self.assertIs(fields[key]["validations"]["required"], True)
                for key in expected & {"scope", "connection", "recovery"}:
                    self.assertEqual(fields[key]["type"], "dropdown")
                    self.assertGreater(len(fields[key]["attributes"]["options"]), 1)
                self.assertIs(fields["privacy"]["attributes"]["options"][0]["required"], True)
                intro = form["body"][0]["attributes"]["value"]
                self.assertIn("/security/advisories/new", intro)
                self.assertIn("original issue", intro)


if __name__ == "__main__":
    unittest.main()
