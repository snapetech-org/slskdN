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
            "-select_streams", "a:0",
            "-show_entries", "format=duration:format_tags:stream=duration,sample_rate:stream_tags",
            "-of",
            "json",
            str(path.resolve()),
        ], stderr=subprocess.DEVNULL, timeout=30,
    )
    probe = json.loads(raw)
    if not probe.get("streams"):
        raise ValueError("Missing audio stream")
    stream = probe["streams"][0]
    if int(stream.get("sample_rate", "0")) <= 0:
        raise ValueError("Missing audio parameters")
    fmt = probe.get("format", {})
    # Ogg and Opus store Vorbis comments on the stream. Prefer container tags when present.
    tags = {key.lower().replace(" ", "_"): value.strip()
            for source in (stream, fmt) for key, value in source.get("tags", {}).items() if value.strip()}
    duration = fmt.get("duration") or stream.get("duration") or 0
    return {
        "title": tags.get("title", ""),
        "position": number(tags.get("track", "")),
        "disc": number(tags.get("disc", "1")),
        "durationMs": round(float(duration) * 1000),
        "recordingId": tags.get("musicbrainz_trackid", ""),
        "releaseId": tags.get("musicbrainz_albumid", ""),
        "artist": tags.get("album_artist") or tags.get("albumartist") or tags.get("artist", ""),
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
    try:
        items = [inspect(path) for path in sorted(paths)]
    except (OSError, ValueError, OverflowError, subprocess.SubprocessError):
        sys.exit("Could not read a track. Check that FFprobe is installed and the audio files are readable.")
    items.sort(key=lambda item: (item["disc"], item["position"]))
    releases = {i["releaseId"] for i in items if i["releaseId"]}
    if len(releases) > 1:
        sys.exit("Folder contains multiple tagged releases")
    print(
        json.dumps(
            {
                "schema": "ng-tracks-v1",
                "artist": next((i["artist"] for i in items if i["artist"]), ""),
                "album": next((i["album"] for i in items if i["album"]), ""),
                "releaseId": next(iter(releases), ""),
                "tracks": items,
            }
        )
    )
