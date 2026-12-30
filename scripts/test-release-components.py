#!/usr/bin/env python3
from hashlib import sha256
import json
from pathlib import Path
import runpy
import tempfile
import unittest
from zipfile import ZipFile

inventory = runpy.run_path(str(Path(__file__).with_name("release-components.py")))["inventory"]


class ComponentChecks(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.paths = []
        self.record = dict(tag="v1", source="test", checked="2026-12-30", artifacts=[])
        for arch in ("x64", "arm64"):
            path = Path(temp.name) / (arch + ".zip")
            with ZipFile(path, "w") as archive:
                archive.writestr("slskd.deps.json", json.dumps({
                    "runtimeTarget": {"name": arch}, "targets": {arch: {}},
                    "libraries": {"common/1": {"type": "package"}, arch + "/1": {"type": "runtimepack"}},
                }))
            self.paths.append(path)
            self.record["artifacts"].append(dict(name=path.name, checks=["checksum"],
                                                 sha256=sha256(path.read_bytes()).hexdigest()))

    def test_per_target(self):
        result = inventory(self.record, self.paths)
        self.assertEqual(result["common"], ["package:common/1"])
        self.assertEqual([a["additional"] for a in result["artifacts"]],
                         [["runtimepack:arm64/1"], ["runtimepack:x64/1"]])

    def test_requires_exact_set_and_bytes(self):
        for paths in (self.paths[:1], self.paths * 2):
            with self.assertRaises(ValueError):
                inventory(self.record, paths)
        self.paths[0].write_bytes(b"changed")
        with self.assertRaisesRegex(ValueError, "Digest differs"):
            inventory(self.record, self.paths)


if __name__ == "__main__":
    unittest.main()
