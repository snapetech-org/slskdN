"""Print a private track comparison list for Album Completion. No file paths exported."""

import json
import subprocess
import sys
from pathlib import Path


def number(value):
    part = str(value).split("/")[0]
    return int(part) if part.isdecimal() else 0


def inspect(path):
    raw = subprocess.check_output(
        [
            "ffprobe",
            "-v",
            "error",
            "-protocol_whitelist",
            "file",
            "-show_format",
            "-of",
            "json",
            str(path.resolve()),
        ]
    )
    fmt = json.loads(raw)["format"]
    tags = {key.lower(): value for key, value in fmt.get("tags", {}).items()}
    return {
        "title": tags.get("title", ""),
        "position": number(tags.get("track", "")),
        "disc": number(tags.get("disc", "1")),
        "durationMs": round(float(fmt.get("duration", 0)) * 1000),
        "recordingId": tags.get("musicbrainz_trackid", ""),
        "releaseId": tags.get("musicbrainz_albumid", ""),
        "artist": tags.get("album_artist") or tags.get("artist", ""),
        "album": tags.get("album", ""),
    }


if __name__ == "__main__":
    root = Path(sys.argv[1])
    paths = [
        path
        for path in root.rglob("*")
        if path.is_file()
        and not path.is_symlink()
        and path.suffix.lower()
        in {".mp3", ".m4a", ".flac", ".opus", ".ogg", ".wav", ".aac", ".alac"}
    ]
    if not 1 <= len(paths) <= 500:
        sys.exit("Select a single album containing 1 to 500 audio files.")
    items = [inspect(path) for path in paths]
    releases = {i["releaseId"] for i in items if i["releaseId"]}
    if len(releases) > 1:
        sys.exit("Folder contains multiple tagged releases")
    print(
        json.dumps(
            {
                "schema": "ng-tracks-v1",
                "artist": items[0]["artist"],
                "album": items[0]["album"],
                "releaseId": next(iter(releases), ""),
                "tracks": items,
            }
        )
    )
