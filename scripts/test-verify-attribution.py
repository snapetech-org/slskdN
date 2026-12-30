#!/usr/bin/env python3
"""Exercise ZIP and extracted attribution checks without a release download."""
from pathlib import Path
import runpy
import tempfile
import unittest
from zipfile import ZipFile

verify = runpy.run_path(str(Path(__file__).with_name("verify-attribution.py")))
inspect = verify["inspect"]


class NoticeChecks(unittest.TestCase):
    def test_text_and_archive_layout(self):
        cases = [
            ({"NOTICE": b"original\n"}, "match"),
            ({"NOTICE": b"original\r\n"}, "line-endings"),
            ({"NOTICE": b"changed\n"}, "different"),
            ({"NOTICE": b"x" * 2000}, "different"),
            ({"nested/NOTICE": b"original\n"}, "missing"),
            ({"NOTICE": b"original\n", "notice": b"shadow"}, "invalid"),
        ]
        with tempfile.TemporaryDirectory() as tmp:
            path = Path(tmp) / "asset.zip"
            for contents, expected in cases:
                with self.subTest(expected=expected):
                    with ZipFile(path, "w") as archive:
                        for name, data in contents.items():
                            archive.writestr(name, data)
                    result = inspect(path, {"NOTICE": b"original\n"})
                    self.assertEqual(result["checks"]["NOTICE"], expected)

    def test_directory(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            (root / "LICENSE").write_bytes(b"original")
            result = inspect(root, {"LICENSE": b"original", "NOTICE": b"example"})
            self.assertEqual(result["checks"], {"LICENSE": "match", "NOTICE": "missing"})


if __name__ == "__main__":
    unittest.main()
