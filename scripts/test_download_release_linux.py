import hashlib
from io import BytesIO
from pathlib import Path
import tempfile
import unittest

from download_release_linux import ASSET, download, select_asset


class ReleaseArchiveTests(unittest.TestCase):
    def setUp(self):
        self.asset = dict(name=ASSET, size=3, id=123, state="uploaded",
                          digest="sha256:" + hashlib.sha256(b"abc").hexdigest())
        self.release = dict(tag_name="v1", draft=False, assets=[self.asset])

    def test_exact_archive(self):
        self.assertEqual(select_asset(self.release, "v1"), self.asset)
        with tempfile.TemporaryDirectory() as tmp:
            path = Path(tmp) / ASSET
            download(BytesIO(b"abc"), self.asset, path)
            self.assertEqual(path.read_bytes(), b"abc")
            with self.assertRaises(FileExistsError):
                download(BytesIO(b"abc"), self.asset, path)

    def test_metadata(self):
        for change in (dict(tag_name="v2"), dict(draft=True), dict(assets=[]),
                       dict(assets=[self.asset, self.asset]),
                       dict(assets=[dict(self.asset, digest=None)]),
                       dict(assets=[dict(self.asset, state="new")])):
            with self.subTest(change=change), self.assertRaises(ValueError):
                select_asset(dict(self.release, **change), "v1")

    def test_malformed_download_leaves_no_output(self):
        with tempfile.TemporaryDirectory() as tmp:
            path = Path(tmp) / ASSET
            for payload in (b"abcde", b"ab", b"xbc"):
                with self.subTest(payload=payload), self.assertRaises(ValueError):
                    download(BytesIO(payload), self.asset, path)
                self.assertFalse(path.exists())


if __name__ == "__main__":
    unittest.main()
