"""Live FFmpeg + FFprobe checks using only temporary tagged silence."""
import json
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest

SCRIPT = Path(__file__).with_name("album_tracks.py")


class AlbumTracks(unittest.TestCase):
    def setUp(self):
        folder = tempfile.TemporaryDirectory()
        self.addCleanup(folder.cleanup)
        self.root = Path(folder.name)

    def fixture(self, name, position, release="release"):
        subprocess.run(["ffmpeg", "-nostdin", "-v", "error", "-f", "lavfi", "-i",
                        "anullsrc=r=48000:cl=mono", "-t", "0.2", "-metadata", "title=Écho",
                        "-metadata", "album_artist=Artist", "-metadata", "album=Album",
                        "-metadata", f"track={position}/3", "-metadata", "disc=2/2",
                        "-metadata", f"musicbrainz_trackid=t{position}",
                        "-metadata", f"musicbrainz_albumid={release}", str(self.root / name)], check=True)

    def compare(self):
        result = subprocess.run([sys.executable, SCRIPT, self.root], text=True, capture_output=True)
        self.assertNotIn(str(self.root), result.stdout + result.stderr)
        return result

    def test_stream_and_container_tags(self):
        for position, name in enumerate(("c.flac", "b.ogg", "a.opus"), 1):
            self.fixture(name, position)
        (self.root / "ignore.flac").symlink_to(self.root / "c.flac")
        result = self.compare()
        self.assertEqual(result.returncode, 0, result.stderr)
        data = json.loads(result.stdout)
        self.assertEqual(data["releaseId"], "release")
        self.assertEqual([t["position"] for t in data["tracks"]], [1, 2, 3])
        for i, track in enumerate(data["tracks"], 1):
            self.assertEqual((track["artist"], track["album"], track["title"]), ("Artist", "Album", "Écho"))
            self.assertEqual((track["disc"], track["recordingId"]), (2, f"t{i}"))
            self.assertTrue(190 <= track["durationMs"] <= 220)

    def test_conflicting_releases(self):
        self.fixture("a.flac", 1)
        self.fixture("b.opus", 2, "other")
        result = self.compare()
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("multiple tagged releases", result.stderr)

    def test_unreadable_input_does_not_export_partial_list(self):
        (self.root / "private.flac").write_bytes(b"invalid")
        result = self.compare()
        self.assertNotEqual(result.returncode, 0)
        self.assertEqual(result.stdout, "")
        self.assertNotIn("private.flac", result.stderr)


if __name__ == "__main__":
    unittest.main()
