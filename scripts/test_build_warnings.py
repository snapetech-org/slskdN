#!/usr/bin/env python3
"""Exercise warning matching and TRX accounting offline."""
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest

from check_build_warnings import additions, inventory, snapshot


class WarningTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name).resolve()
        self.source = self.root / "Sample.cs"
        self.source.write_text("first\nsecond\n")
        self.warning = "/agent/Sample.cs(2,3): warning CS8604: nullable [/agent/App.csproj]"
        self.baseline = snapshot(self.parse(self.warning))

    def parse(self, *lines):
        return inventory(lines, self.root, "/agent")

    def test_moved_lines_and_repeated_build_output(self):
        self.source.write_text("extra\nfirst\nsecond\n")
        line = self.warning.replace("(2,", "(3,")
        self.assertEqual([], list(additions(self.parse(line, line), self.baseline)))

    def test_changed_line_rule_column_message_and_project(self):
        for before, after in [("CS8604", "CA2016"), ("2,3", "2,4"), ("nullable", "other"),
                              ("App.csproj", "Library.csproj")]:
            with self.subTest(change=after):
                self.assertTrue(list(additions(self.parse(self.warning.replace(before, after)), self.baseline)))
        self.source.write_text("first\nchanged\n")
        self.assertTrue(list(additions(self.parse(self.warning), self.baseline)))

    def test_repeated_identical_source_and_project_warnings(self):
        self.source.write_text("second\nsecond\n")
        extra = self.warning.replace("(2,", "(1,")
        project = "/agent/App.csproj : warning NU1510: unused"
        result = list(additions(self.parse(self.warning, extra, project, project), self.baseline))
        self.assertEqual(2, len(result))

    def test_unrecognized_location_cannot_pass(self):
        with self.assertRaises(ValueError):
            self.parse("compiler: warning CS1234: unexpected")

    def test_class_must_have_an_actual_passing_result(self):
        trx = self.root / "selection.trx"
        for test_id, expected in [("correct", 0), ("other", 1)]:
            trx.write_text(f"""<TestRun xmlns="urn:trx"><Counters total="1" passed="1"/>
                <UnitTest id="correct"><TestMethod className="Unit.MigrationTests"/></UnitTest>
                <UnitTestResult testId="{test_id}" outcome="Passed"/></TestRun>""")
            result = subprocess.run([sys.executable, Path(__file__).with_name("summarize-dotnet-trx.py"),
                                     "--require-class", "MigrationTests", trx], capture_output=True)
            self.assertEqual(expected, result.returncode, result.stderr)

    def test_report_rejects_empty_partial_skipped_or_short_selections(self):
        trx = self.root / "report.trx"
        for counts, expected in [('total="2" passed="2"', 0), ('total="1" passed="1"', 1),
                                 ('total="0"', 1), ('total="3" passed="2"', 1),
                                 ('total="3" passed="2" notExecuted="1"', 1)]:
            with self.subTest(counts=counts):
                trx.write_text(f"<TestRun><ResultSummary><Counters {counts}/></ResultSummary></TestRun>")
                result = subprocess.run([sys.executable, Path(__file__).with_name("summarize-dotnet-trx.py"),
                                         "--minimum-passed", "2", "--fail-on-skipped", trx],
                                        capture_output=True)
                self.assertEqual(expected, result.returncode, result.stderr)


if __name__ == "__main__":
    unittest.main()
