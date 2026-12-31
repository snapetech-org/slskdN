"""Exercise offline failures without executing release programs or contacting GitHub."""
import gzip
from hashlib import sha256
from io import BytesIO
import json
from pathlib import Path
import stat
import subprocess
import tempfile
import unittest
from unittest.mock import patch
from zipfile import ZipFile, ZipInfo

from archive_evidence import check_header, read_member, sbom_summary
from release_evidence import ARCHIVE_TARGETS, REPO, URL
from release_provenance import verify, WORKFLOW


class ArchiveEvidenceTests(unittest.TestCase):
    def test_six_saved_sboms_match_the_published_zip_pins(self):
        docs = Path(__file__).resolve().parents[1] / "docs/dev"
        record = json.loads((docs / "verification-362.json").read_text())
        report = json.loads((docs / "archive-evidence-362.json").read_text())
        expected = {a["name"]: a["sha256"] for a in record["artifacts"] if a["name"].endswith(".zip")}
        self.assertEqual(sorted(expected), sorted(f"slskdn-main-{t}.zip" for t in ARCHIVE_TARGETS))
        self.assertEqual(record["source"], report["source"])
        self.assertEqual(sorted(expected), sorted(a["name"] for a in report["artifacts"]))
        for item in report["artifacts"]:
            name = item["name"]
            self.assertEqual(expected[name], item["sha256"])
            raw = (docs / "sbom-362" / (name + ".cdx.json")).read_bytes()
            self.assertEqual(item["sbom"], sbom_summary(raw, name, expected[name]))
            with self.assertRaises(ValueError):
                sbom_summary(raw, name, "0" * 64)
            with self.assertRaises(ValueError):
                sbom_summary(raw, "other.zip", expected[name])

    def test_image_sboms_identify_both_pinned_platform_manifests(self):
        docs = Path(__file__).resolve().parents[1] / "docs/dev"
        index = json.loads((docs / "image-attribution-362.json").read_text())
        self.assertEqual(["linux/amd64", "linux/arm64"], sorted(i["platform"] for i in index["images"]))
        for image in index["images"]:
            name = image["platform"].replace("/", "-") + ".cdx.json.gz"
            with gzip.open(docs / "sbom-362" / name, "rt", encoding="utf-8") as stream:
                bom = json.load(stream)
            subject = bom["metadata"]["component"]
            self.assertEqual("CycloneDX", bom["bomFormat"])
            self.assertEqual("container", subject["type"])
            self.assertEqual("ghcr.io/snapetech-org/slskdn", subject["name"])
            self.assertEqual(image["image"], subject["version"])
            self.assertTrue(any(component["type"] == "library" for component in bom["components"]))

    def test_provenance_report_covers_all_published_files(self):
        docs = Path(__file__).resolve().parents[1] / "docs/dev"
        record = json.loads((docs / "verification-362.json").read_text())
        proof = json.loads((docs / "provenance-362.json").read_text())
        self.assertEqual(record["source"], proof["source"])
        self.assertEqual(record["tag"], proof["tag"])
        self.assertEqual(WORKFLOW, proof["workflow"])
        self.assertEqual([(a["name"], a["sha256"]) for a in record["artifacts"] if "sha256" in a],
                         [(a["name"], a["sha256"]) for a in proof["artifacts"]])
        self.assertTrue(all(row["provenance"] == "unverified (HTTP 404)" for row in proof["artifacts"]))

    def test_wrong_cpu_platform_and_missing_signing_fields_fail(self):
        header = "Format: COFF-x86-64\nArch: x86_64\nAddressSize: 64bit\n"
        for target in ("linux-glibc-x64", "osx-arm64", "win-x64"):
            with self.assertRaises(ValueError):
                check_header(target, header)
        self.assertEqual(check_header("win-x64", header + "CertificateTableSize: 0x0"), "no certificate table")
        self.assertEqual(check_header("win-x64", header + "CertificateTableSize: 0x30"), "certificate table present")
        with self.assertRaises(ValueError):
            check_header("linux-glibc-arm64", header.replace("COFF-", "elf64-"))

    def test_ambiguous_oversized_and_link_entries_fail(self):
        with ZipFile(BytesIO(), "w") as archive:
            archive.writestr("slskd", b"app")
            with self.assertRaises(ValueError):
                read_member(archive, "slskd", 2)
            archive.writestr("SLSKD", b"other")
            link = ZipInfo("link")
            link.external_attr = (stat.S_IFLNK | 0o777) << 16
            archive.writestr(link, "slskd")
            for name in ("slskd", "link", "missing"):
                with self.assertRaises(ValueError):
                    read_member(archive, name, 64)

    @patch("release_provenance.subprocess.check_output", return_value="a" * 40)
    @patch("release_provenance.subprocess.run")
    def test_provenance_checks_the_whole_set_before_gh(self, gh, git):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            path = root / "one.zip"
            item = dict(name=path.name, sha256=sha256(b"one").hexdigest())
            record = dict(tag="v2026121619-slskdn.362", source=f"{URL}/commit/" + "a" * 40,
                          maintainer=REPO, artifacts=[item])
            for content in (None, b"different"):
                if content:
                    path.write_bytes(content)
                with self.assertRaises(ValueError):
                    verify(record, root)
            path.write_bytes(b"one")
            for change in (dict(artifacts=[item, item]), dict(source="other"), dict(maintainer="other")):
                with self.assertRaises(ValueError):
                    verify(dict(record, **change), root)
            gh.assert_not_called()
            gh.return_value = subprocess.CompletedProcess([], 1, stderr=b"HTTP 404")
            self.assertEqual(verify(record, root)["artifacts"][0]["provenance"], "unverified (HTTP 404)")
            command = gh.call_args.args[0]
            self.assertEqual(command[command.index("--source-digest") + 1], "a" * 40)
            self.assertEqual(command[command.index("--signer-workflow") + 1], WORKFLOW)
            gh.return_value = subprocess.CompletedProcess([], 0)
            self.assertEqual(verify(record, root)["artifacts"][0]["provenance"], "verified")


if __name__ == "__main__":
    unittest.main()
