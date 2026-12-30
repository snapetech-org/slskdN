#!/usr/bin/env python3
"""Record source pins and compare shipped notices with a release commit."""
import argparse
from datetime import datetime, timezone
from hashlib import sha256
import json
from pathlib import Path
import re
import stat
import subprocess
import sys
from zipfile import ZipFile

ROOT = Path(__file__).resolve().parents[1]
FILES = {
    "LICENSE": "LICENSE",
    "NOTICE": "NOTICE",
    "licenses/MonoTorrent.txt": "vendor/MonoTorrent/LICENSE",
    "licenses/slskNet.Runtime/LICENSE": "vendor/slskNet.Runtime/LICENSE",
    "licenses/slskNet.Runtime/NOTICE": "vendor/slskNet.Runtime/NOTICE",
}


def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT)


def inventory(revision):
    commit = git("rev-parse", "--verify", "--end-of-options", revision + "^{commit}").decode().strip()

    def blob(path):
        return git("show", f"{commit}:{path}")

    sync = dict(line.split("=", 1) for line in blob("vendor/slskNet.Runtime.sync").decode().splitlines()
                if "=" in line and not line.startswith("#"))
    mono = blob("vendor/MonoTorrent/README.md").decode()
    pin = re.search(r"https://github.com/alanmcgovern/monotorrent/tree/[a-f0-9]{40}", mono)
    if not pin:
        raise ValueError("Missing MonoTorrent pin")
    paths = git("ls-tree", "-r", "--name-only", commit, "--", "patches", "vendor").decode().splitlines()
    patches = {path: sha256(blob(path)).hexdigest() for path in paths if path.endswith(".patch")}
    if sync["local_patch"] not in patches:
        raise ValueError("Missing runtime patch")
    files = {target: blob(source) for target, source in FILES.items()}
    return {
        "revision": commit,
        "checked": datetime.now(timezone.utc).date().isoformat(),
        "runtime": sync,
        "monoTorrent": pin[0],
        "monoTorrentChanges": "vendor/MonoTorrent/README.md#local-changes",
        "patchSha256": patches,
        "sources": {name: {"path": FILES[name], "sha256": sha256(content).hexdigest()}
                    for name, content in files.items()},
    }, files


def compare(size, read, expected):
    # Windows checkouts can expand each LF to CRLF. Bound reads before
    # decompression and distinguish these from byte-identical copies.
    if size > len(expected) + expected.count(b"\n"):
        return "different"
    actual = read()
    if actual == expected:
        return "match"
    if actual.replace(b"\r\n", b"\n") == expected.replace(b"\r\n", b"\n"):
        return "line-endings"
    return "different"


def inspect(path, files):
    result = {"name": path.name, "checks": {}}
    checks = result["checks"]
    if path.is_dir():
        for name, expected in files.items():
            file = path / name
            checks[name] = "missing"
            if file.is_file() and not file.is_symlink() and file.resolve().is_relative_to(path.resolve()):
                checks[name] = compare(file.stat().st_size, file.read_bytes, expected)
    else:
        digest = sha256()
        with path.open("rb") as stream:
            for chunk in iter(lambda: stream.read(1024 * 1024), b""):
                digest.update(chunk)
        result["sha256"] = digest.hexdigest()
        with ZipFile(path) as archive:
            for name, expected in files.items():
                entries = [item for item in archive.infolist() if item.filename.casefold() == name.casefold()]
                if not entries:
                    checks[name] = "missing"
                elif len(entries) != 1 or entries[0].filename != name or stat.S_ISLNK(entries[0].external_attr >> 16):
                    checks[name] = "invalid"
                else:
                    checks[name] = compare(entries[0].file_size, lambda: archive.read(entries[0]), expected)
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--revision", default="HEAD", help="Source tag or commit for the artifacts")
    parser.add_argument("artifacts", type=Path, nargs="+", help="ZIP archives or extracted publish directories")
    args = parser.parse_args()
    report, files = inventory(args.revision)
    report["artifacts"] = [inspect(path, files) for path in args.artifacts]
    print(json.dumps(report, indent=2))
    sys.exit(int(any(value not in ("match", "line-endings") for item in report["artifacts"] for value in item["checks"].values())))
