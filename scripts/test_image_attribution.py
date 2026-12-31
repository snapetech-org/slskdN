import json
from pathlib import Path
import tempfile
import unittest

from image_attribution import PROJECT, digest, inspect_app, platforms


class ImageAttribution(unittest.TestCase):
    def setUp(self):
        self.rows = []
        self.proofs = {}
        for arch in ("amd64", "arm64"):
            image = digest(arch.encode())
            self.rows += [
                dict(platform=dict(os="linux", architecture=arch), digest=image),
                dict(digest=digest(image.encode()), annotations={
                    "vnd.docker.reference.digest": image,
                    "vnd.docker.reference.type": "attestation-manifest",
                }),
            ]
            self.proofs["linux/" + arch] = {"SLSA": {
                "runDetails": {"metadata": {"buildkit_metadata": {"vcs": dict(revision="rev", source=PROJECT)}}},
                "buildDefinition": {"internalParameters": dict(github_workflow_sha="rev", github_workflow_ref="test")},
            }}

    def collect(self, other=None, pin=None):
        raw = json.dumps(dict(manifests=self.rows)).encode()
        return platforms(raw, other or raw, pin or digest(raw), self.proofs, "rev")

    def test_pair_and_digest(self):
        self.assertEqual(set(self.collect()), {"amd64", "arm64"})
        for change in (dict(other=b"changed"), dict(pin="other")):
            with self.assertRaises(ValueError):
                self.collect(**change)

    def test_duplicate_platform_and_missing_attestation(self):
        self.rows.append(self.rows[0])
        with self.assertRaises(ValueError):
            self.collect()
        del self.rows[-2:]
        with self.assertRaises(ValueError):
            self.collect()

    def test_wrong_revision(self):
        self.proofs["linux/arm64"]["SLSA"]["buildDefinition"]["internalParameters"]["github_workflow_sha"] = "other"
        with self.assertRaises(ValueError):
            self.collect()

    def test_machine_and_literal_link_boundaries(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            (root / "slskd").write_bytes(b"\x7fELF\x02\x01" + bytes(12) + b"\x3e\x00")
            assets = root / "wwwroot/assets"
            assets.mkdir(parents=True)
            (assets / "app.js").write_text("a=`first`,b='second',c=\"third/release\"")
            links = ["first", "second", "third"]
            row = inspect_app(root, "amd64", links, {})
            self.assertEqual(row["bundleLinks"], dict(first=True, second=True, third=False))
            with self.assertRaises(ValueError):
                inspect_app(root, "arm64", links, {})


if __name__ == "__main__":
    unittest.main()
