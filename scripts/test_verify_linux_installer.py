import hashlib
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

from verify_linux_installer import NAME, REPO, verify


class VerificationTests(unittest.TestCase):
    def setUp(self):
        directory = tempfile.TemporaryDirectory()
        self.addCleanup(directory.cleanup)
        self.directory = Path(directory.name)
        self.tag = "v2026121619-slskdn.362"
        self.source = "a" * 40
        self.file = self.directory / NAME
        self.sums = self.directory / "SHA256SUMS.txt"
        self.original = b"fixture"
        self.file.write_bytes(self.original)
        digest = hashlib.sha256(self.original).hexdigest()
        self.sums.write_text(f"{digest}  {NAME}\n")
        self.receipt = dict(tag=self.tag, maintainer=REPO, source=f"https://github.com/{REPO}/commit/{self.source}",
                            artifacts=[dict(name=NAME, sha256=digest)])
        git = patch("verify_linux_installer.subprocess.check_output")
        self.git = git.start()
        self.addCleanup(git.stop)
        self.git.side_effect = [self.source.encode(), self.original]

    def check(self):
        return verify(self.receipt, self.directory, self.tag, self.source)

    def test_match(self):
        self.assertEqual(self.check(), self.receipt["artifacts"][0]["sha256"])

    def test_replaced_download_and_checksum(self):
        self.file.write_bytes(b"other")
        self.sums.write_text(f"{hashlib.sha256(b'other').hexdigest()}  {NAME}\n")
        with self.assertRaisesRegex(ValueError, "checksum"):
            self.check()

    def test_modified_installer(self):
        self.file.write_bytes(b"other")
        with self.assertRaisesRegex(ValueError, "Installer differs"):
            self.check()

    def test_duplicate_checksum(self):
        self.sums.write_text(self.sums.read_text() * 2)
        with self.assertRaisesRegex(ValueError, "duplicated"):
            self.check()

    def test_moved_tag(self):
        self.git.side_effect = [b"b" * 40]
        with self.assertRaisesRegex(ValueError, "Local tag"):
            self.check()

    def test_missing_download(self):
        self.file.unlink()
        with self.assertRaisesRegex(ValueError, "Missing"):
            self.check()


if __name__ == "__main__":
    unittest.main()
