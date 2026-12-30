#!/usr/bin/env python3
"""Build Release, then run under unshare -Urnm with only loopback enabled."""
from contextlib import contextmanager
from pathlib import Path
import json
import os
import secrets
import socket
import subprocess
import sys
import tempfile
import time
from urllib.error import HTTPError, URLError
from urllib.request import Request

from offline_tls import loopback_tls

ROOT = Path(__file__).resolve().parents[1]
BASE = "https://127.0.0.1:5031/api/v0/"
REVIEW = BASE + "options/storage-review"


@contextmanager
def readonly(source, target):
    subprocess.run(["mount", "--bind", source, target], check=True)
    try:
        subprocess.run(["mount", "-o", "remount,bind,ro", target], check=True)
        if not os.statvfs(target).f_flag & os.ST_RDONLY:
            raise RuntimeError("Expected a read-only mount")
        yield
    finally:
        subprocess.run(["umount", target], check=True)


def exercise(app, library, incoming, stage, alias):
    password = secrets.token_hex(24)
    key = secrets.token_hex(24)
    (app / "slskd.yml").write_text(json.dumps({
        "shares": {"directories": ["[PrivateAlias]" + str(library)]},
        "directories": {"downloads": str(incoming), "incomplete": str(stage)},
        "destinations": {"folders": [{"name": "Overlap", "path": str(alias)}]},
        "feature": dict(mesh=False, dht=False, virtual_soulfind=False, social_federation=False, pods=False),
        "web": {"authentication": {"api_keys": {"fixture": {"key": key, "role": "readonly"}}}},
    }))
    env = {k: v for k, v in os.environ.items() if not k.startswith(("SLSKD_", "SLSKDN_"))}
    env.update(SLSKD_APP_DIR=str(app), SLSKD_PASSWORD=password)
    client, pfx = loopback_tls(app)
    proc = subprocess.Popen(
        ["dotnet", "src/slskd/bin/Release/net11.0/slskd.dll", "--no-connect", "--no-version-check",
         "--no-share-scan", "--https-cert-pfx", pfx, "--http-address", "127.0.0.1"], env=env, cwd=ROOT,
        stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT)
    try:
        deadline = time.monotonic() + 60
        while proc.poll() is None and time.monotonic() < deadline:
            try:
                with client.open(BASE + "session/enabled", timeout=4) as response:
                    if response.read() == b"true":
                        break
            except URLError:
                pass
            time.sleep(.2)
        else:
            raise RuntimeError("Check the Release build and web content directory")
        for headers in ({}, {"X-API-Key": key}):
            try:
                with client.open(Request(REVIEW, headers=headers), timeout=4):
                    raise RuntimeError("Non-admin access accepted")
            except HTTPError as error:
                with error:
                    if error.code not in (401, 403):
                        raise
        login = json.dumps(dict(username="slskd", password=password)).encode()
        with client.open(Request(BASE + "session", login, {"Content-Type": "application/json"}), timeout=5) as response:
            token = json.load(response)["token"]
        with client.open(Request(REVIEW, headers={"Authorization": "Bearer " + token}), timeout=5) as response:
            body = response.read().decode()
            if any(value in body for value in (str(app.parent), "PrivateAlias", password, key)):
                raise RuntimeError("Private values in review")
            rows = json.loads(body)
        print(rows)
        checks = {r["setting"]: (r["access"], r["conflicts"], r["incomplete"]) for r in rows}
        if checks != {
            "shares.directories[0]": ("readOnly", ["destinations.folders[0]"], False),
            "directories.downloads": ("readWrite", [], False),
            "directories.incomplete": ("readWrite", [], False),
            "destinations.folders[0]": ("readWrite", ["shares.directories[0]"], False),
        }:
            raise RuntimeError("Wrong storage classifications")
    finally:
        proc.terminate()
        try:
            proc.wait(20)
        except subprocess.TimeoutExpired:
            proc.kill()
            proc.wait()
            raise


if __name__ == "__main__":
    if socket.if_nameindex() != [(1, "lo")] or os.geteuid() != 0 or Path("/proc/self/uid_map").read_text().split()[-1] != "1":
        raise RuntimeError("Use unshare -Urnm with loopback enabled")
    with tempfile.TemporaryDirectory() as folder:
        root = Path(folder)
        app, source, library, incoming, stage = [root / name for name in (
            "app", "original", "private music", "incoming", "stage")]
        for path in (app, source, library, incoming, stage):
            path.mkdir()
        alias = source / "child"
        alias.mkdir()
        marker = alias / "fixture.txt"
        marker.write_text("original")
        with readonly(source, library):
            command = [sys.executable, ROOT / "scripts/check-storage-layout.py",
                       "--downloads", incoming, "--incomplete", stage, "--share", library]
            subprocess.run(command, check=True)
            for path, expected in ((alias, "overlaps"), (root / "missing", "unknown")):
                result = subprocess.run(command + ["--destination", path], capture_output=True, text=True)
                if result.returncode != 1 or expected not in result.stdout or str(root) in result.stdout:
                    raise RuntimeError("Incorrect preview")
            if (root / "missing").exists():
                raise RuntimeError("Preview created missing root")
            planned = incoming / "download.txt"
            shortcut = incoming / "shortcut"
            shortcut.symlink_to(alias, target_is_directory=True)
            dangling = incoming / "dangling"
            dangling.symlink_to(root / "missing")
            for targets, code, expected in [
                ([planned], 0, "new target"),
                ([planned, planned], 1, "duplicate target"),
                ([dangling], 1, "existing target"),
                ([shortcut / "new.txt"], 1, "overlaps"),
                ([incoming / ".." / "other.txt"], 1, "outside destination"),
                ([incoming / "missing" / "new.txt"], 1, "unknown"),
            ]:
                flags = [value for target in targets for value in ("--target-file", target)]
                result = subprocess.run(command + flags, capture_output=True, text=True)
                if result.returncode != code or expected not in result.stdout or str(root) in result.stdout:
                    raise RuntimeError(f"Unexpected preview for {expected}")
            if planned.exists() or (incoming / "missing").exists():
                raise RuntimeError("Preview wrote to disk")
            planned.write_bytes(b"previous")
            backup = root / "backup"
            backup.write_bytes(planned.read_bytes())
            collision = subprocess.run(command + ["--target-file", planned], capture_output=True, text=True)
            if collision.returncode != 1 or "existing target" not in collision.stdout or planned.read_bytes() != b"previous":
                raise RuntimeError("Existing output was not protected during preview")
            planned.write_bytes(b"disposable replacement")
            backup.replace(planned)
            if planned.read_bytes() != b"previous":
                raise RuntimeError("Failed to recover original output")
            exercise(app, library, incoming, stage, alias)
        if marker.read_text() != "original" or set(source.rglob("*")) != {marker, alias}:
            raise RuntimeError("Library changed")
        print("PASS read-only bind, writable destinations, overlap and access control")
