"""Static candidate validation must fail on incomplete or substituted Web content."""
import gzip
from hashlib import sha256
from io import BytesIO
import json
from pathlib import Path
import unittest
from zipfile import ZipFile

from archive_evidence import sbom_summary
from staged_archives import check_web, pins
from release_evidence import ARCHIVE_TARGETS


class StagedArchives(unittest.TestCase):
    def test_rehearsal_sboms_identify_all_six_local_archives(self):
        docs = Path(__file__).resolve().parents[1] / "docs/dev"
        report = json.loads((docs / "staged-76eb980e1.json").read_text())
        self.assertIsNone(report["tag"])
        self.assertCountEqual([a["name"] for a in report["artifacts"]],
                              [f"slskdn-main-{t}.zip" for t in ARCHIVE_TARGETS])
        for item in report["artifacts"]:
            name = item["name"]
            raw = (docs / "sbom-76eb980e1" / (name + ".cdx.json")).read_bytes()
            self.assertEqual(item["sbom"], sbom_summary(raw, name, item["sha256"]))

    def test_documented_launchers_match_public_and_rehearsal_archives(self):
        docs = Path(__file__).resolve().parents[1] / "docs/dev"
        runtime = json.loads((docs / "runtime-76eb980e1.json").read_text())
        guide = (docs.parents[1] / "packaging/smoke/README.md").read_text()
        self.assertCountEqual(runtime["targets"], ARCHIVE_TARGETS)
        for name in ("archive-evidence-362.json", "staged-76eb980e1.json"):
            report = json.loads((docs / name).read_text())
            for target, result in runtime["targets"].items():
                archive, = (item for item in report["artifacts"]
                            if item["name"] == f"slskdn-main-{target}.zip")
                root = "slskd.exe" if target == "win-x64" else "slskd"
                self.assertIn(root, archive["launchers"])
                command = (".\\" if target == "win-x64" else "./") + root + " --version"
                self.assertEqual(result["command"], command)
                self.assertIn(f"`{command}`", guide)
                self.assertEqual(result["stdout"].split()[0], runtime["version"])

    def test_exactly_six_distinct_pins(self):
        lines = ["a" * 64 + f"  slskdn-main-{target}.zip" for target in ARCHIVE_TARGETS]
        self.assertEqual(len(pins("\n".join(lines))), 6)
        for invalid in (lines[:-1], lines + [lines[0]], lines + ["b" * 64 + "  other.zip"],
                        [lines[0][1:], *lines[1:]]):
            with self.assertRaises(ValueError):
                pins("\n".join(invalid))

    def check(self, files):
        with ZipFile(BytesIO(), "w") as archive:
            for name, content in files.items():
                archive.writestr(name, content)
            return check_web(archive, {"wwwroot/app.js": sha256(b"checked").hexdigest()})

    def test_compressed_copy_must_match(self):
        files = {"wwwroot/app.js": b"checked", "wwwroot/app.js.gz": gzip.compress(b"checked")}
        self.assertEqual(self.check(files), {"original": 1, "gz": 1})
        for data in (gzip.compress(b"stale"), gzip.compress(b"checked") + b"extra",
                     gzip.compress(b"checked")[:-3], gzip.compress(b"oversized")):
            with self.assertRaises(ValueError):
                self.check({**files, "wwwroot/app.js.gz": data})

    def test_reject_missing_extra_changed_and_ambiguous_files(self):
        valid = {"wwwroot/app.js": b"checked"}
        for files in ({}, {"wwwroot/app.js": b"other"}, {**valid, "wwwroot/extra": b"other"},
                      {**valid, "WWWROOT/APP.JS": b"alias"}, {**valid, "wwwroot/../app.js": b"other"},
                      {**valid, "wwwroot\\app.js": b"other"}):
            with self.assertRaises(ValueError):
                self.check(files)


if __name__ == "__main__":
    unittest.main()
