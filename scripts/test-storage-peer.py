#!/usr/bin/env python3
"""Replay a real offline share scan, browse and upload on a disposable Linux volume."""
import argparse
from contextlib import ExitStack
import hashlib
import os
from pathlib import Path
import runpy
import secrets
import socket
import subprocess
import tempfile
import wave

PEERS = runpy.run_path(str(Path(__file__).with_name("test-chart-transfers.py")))


def snapshot(root):
    def entry(path):
        st = path.stat()
        digest = hashlib.sha256(path.read_bytes()).digest() if path.is_file() else None
        return st.st_mode, st.st_uid, st.st_gid, st.st_mtime_ns, digest

    return {path.relative_to(root): entry(path) for path in [root, *root.rglob("*")]}


def exercise(binary, volume):
    if socket.if_nameindex() != [(1, "lo")]:
        raise RuntimeError("Use a private loopback-only guest or namespace")
    with ExitStack() as stack:
        root = Path(stack.enter_context(tempfile.TemporaryDirectory(dir=volume)))
        app = Path(stack.enter_context(tempfile.TemporaryDirectory()))
        source, shared = root / "source", root / "shared"
        source.mkdir()
        shared.mkdir()
        original = source / "track.wav"
        with wave.open(str(original), "wb") as track:
            track.setparams((1, 2, 44100, 0, "NONE", "not compressed"))
            track.writeframes(bytes(2 * 1024 * 1024))

        before = snapshot(source)
        subprocess.run(["mount", "--bind", source, shared], check=True)
        stack.callback(subprocess.run, ["umount", shared], check=True)
        subprocess.run(["mount", "-o", "remount,bind,ro", shared], check=True)
        if not os.statvfs(shared).f_flag & os.ST_RDONLY:
            raise RuntimeError("Library mount is writable")
        server = subprocess.Popen(["soulfind"], cwd=app, stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT)
        stack.callback(PEERS["stop"], server)

        processes = []

        def start(index):
            profile = app / str(index)
            profile.mkdir()
            (profile / "slskd.yml").write_text("dht:\n  enabled: false\nfeature:\n  dht: false\n  mesh: false\n")
            downloads = root / f"downloads{index}"
            incomplete = root / f"incomplete{index}"
            library = root / "empty" if index else shared
            for path in (downloads, incomplete, library):
                path.mkdir(exist_ok=True)
            env = {k: v for k, v in os.environ.items() if not k.startswith(("SLSKD_", "SLSKDN_"))}
            username = "fixture" + secrets.token_hex(8)
            env.update(HOME=str(profile), SLSKD_APP_DIR=str(profile), SLSKD_PASSWORD=secrets.token_hex(24),
                       SLSKD_SLSK_USERNAME=username, SLSKD_SLSK_PASSWORD=secrets.token_hex(24),
                       SLSKD_SLSK_ADDRESS="127.0.0.1", SLSKD_SLSK_PORT="2242",
                       SLSKD_SLSK_LISTEN_PORT=str(50400 + index), SLSKD_SHARED_DIR=str(library),
                       SLSKD_HTTP_PORT=str(5040 + index * 2), SLSKD_HTTPS_PORT=str(5041 + index * 2),
                       SLSKD_HTTP_ADDRESS="127.0.0.1", SLSKD_DOWNLOADS_DIR=str(downloads),
                       SLSKD_INCOMPLETE_DIR=str(incomplete), SLSKD_UPLOAD_SPEED_LIMIT="1024")
            proc = PEERS["launch"](stack, env, binary)
            processes.append(proc)
            return username, PEERS["client"]((root, username, env, proc, "UPLOAD", 1024)), downloads

        name, sender, _ = start(0)
        _, receiver, output = start(1)
        wait = PEERS["wait_for"]
        wait(lambda: sender("application")["shares"]["files"] == 1, "share scan")
        listing = receiver(f"users/{name}/browse")
        tracks = [(folder["name"], file["size"]) for folder in listing["directories"]
                  for file in folder["files"] if file["filename"] == original.name]
        if tracks != [("shared", original.stat().st_size)]:
            raise RuntimeError("Unexpected remote listing")
        response = receiver(f"transfers/downloads/{name}", [
            {"filename": "shared\\track.wav", "size": original.stat().st_size}])
        if len(response["enqueued"]) != 1:
            raise RuntimeError("Expected one file")
        wait(lambda: any(f.stat().st_size == original.stat().st_size for f in output.rglob(original.name)),
             "peer download")
        matches = list(output.rglob(original.name))
        if len(matches) != 1 or matches[0].read_bytes() != original.read_bytes():
            raise RuntimeError("Wrong transfer bytes or duplicate output")
        # Stop both daemons before comparing the final tree, including shutdown cleanup.
        # stop() is idempotent, so ExitStack also handles early errors.
        for process in reversed(processes):
            PEERS["stop"](process)
        if snapshot(source) != before:
            raise RuntimeError("Library changed during transfer")
        print("PASS scan, browse, peer upload and byte comparison", flush=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("launcher", type=Path)
    parser.add_argument("volume", type=Path)
    args = parser.parse_args()
    exercise(args.launcher.resolve(strict=True), args.volume.resolve(strict=True))
