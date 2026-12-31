#!/usr/bin/env python3
"""Build Release, then run under unshare -Urnm with only loopback enabled."""
from contextlib import contextmanager
from pathlib import Path
import argparse
import hashlib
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


def snapshot(root):
    def entry(path):
        info = path.lstat()
        digest = hashlib.sha256(path.read_bytes()).digest() if path.is_file() else None
        return (info.st_mode, info.st_uid, info.st_gid, info.st_mtime_ns, digest)
    return {path.relative_to(root): entry(path) for path in [root, *root.rglob("*")]}


def check_remediation(client, token, library):
    def request(path, data=None):
        headers = {"Authorization": "Bearer " + token, "Content-Type": "application/json"}
        payload = None if data is None else json.dumps(data).encode()
        with client.open(Request(BASE + path, payload, headers), timeout=10) as response:
            return json.load(response)

    scan = request("library/health/scans", {"libraryPath": str(library)})
    for _ in range(100):
        status = request("library/health/scans/" + scan["scanId"])
        if status["status"] not in ("Running", "Pending", "running", "pending"):
            break
        time.sleep(.2)
    if status["status"] != "Completed" or status["filesScanned"] != 1:
        raise RuntimeError("Expected one completed scan")
    issues = request("library/health/issues?limit=10")["issues"]
    if len(issues) != 1 or issues[0]["canAutoFix"]:
        raise RuntimeError("Unidentified track incorrectly marked fixable")
    ids = [issues[0]["issueId"]]
    for route, field in [("library/health/issues/fix", "issueIds"),
                         ("slskdn/library/remediate", "issue_ids")]:
        try:
            request(route, {field: ids})
            raise RuntimeError("Remediation accepted an unfixable selection")
        except HTTPError as error:
            with error:
                if error.code != 400 or b"select only fixable issues" not in error.read():
                    raise
    if request("library/health/issues?limit=10")["issues"] != issues:
        raise RuntimeError("Rejected remediation changed issue state")
    print("PASS library scan and both remediation endpoints")


def exercise(app, library, incoming, stage, alias, binary=None):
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
    command = ["dotnet", "src/slskd/bin/Release/net11.0/slskd.dll"]
    if binary:
        command = [str(binary)]
        if sys.platform == "darwin":
            # Only this fixture's child is constrained. The share may be mounted over SMB.
            policy = ('(version 1)(allow default)(deny network*)'
                      '(allow network* (local ip "localhost:*"))'
                      '(allow network-outbound (remote ip "localhost:*"))'
                      '(deny file-write* (subpath ' + json.dumps(str(library)) + '))')
            command = ["/usr/bin/sandbox-exec", "-p", policy, *command]
    client, pfx = loopback_tls(app)
    proc = subprocess.Popen(
        [*command, "--no-connect", "--no-version-check",
         "--no-share-scan", "--https-cert-pfx", pfx, "--http-address", "127.0.0.1"], env=env, cwd=binary.parent if binary else ROOT,
        stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT)
    try:
        deadline = time.monotonic() + (180 if binary else 60)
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
        protected = "writeDenied" if binary else "readOnly"
        checks = {r["setting"]: (r["access"], r["conflicts"], r["incomplete"]) for r in rows}
        if checks != {
            "shares.directories[0]": (protected, ["destinations.folders[0]"], False),
            "directories.downloads": ("readWrite", [], False),
            "directories.incomplete": ("readWrite", [], False),
            "destinations.folders[0]": (protected if binary else "readWrite", ["shares.directories[0]"], False),
        }:
            raise RuntimeError("Wrong storage classifications")
        check_remediation(client, token, library)
    finally:
        proc.terminate()
        try:
            proc.wait(20)
        except subprocess.TimeoutExpired:
            proc.kill()
            proc.wait()
            raise


def native(binary, parent):
    """Exercise one disposable collection on the requested volume with a separate local profile."""
    if sys.platform not in ("darwin", "win32"):
        raise RuntimeError("Use the isolated bind-mount test on Linux")
    with tempfile.TemporaryDirectory(dir=parent) as folder, tempfile.TemporaryDirectory() as state:
        root = Path(folder).resolve()
        app = Path(state).resolve()
        library, incoming, stage = [root / name for name in ("private music", "incoming", "stage")]
        for path in (library, incoming, stage):
            path.mkdir()
        alias = library / "child"
        alias.mkdir()
        (alias / "fixture.mp3").write_text("original")
        if sys.platform == "darwin":
            alias.chmod(0o555)
            library.chmod(0o555)
        else:
            # Apply only to this disposable collection. Keep deletion rights for cleanup.
            subprocess.run(["icacls", str(library), "/deny", "*S-1-1-0:(OI)(CI)(WD,AD)"], check=True)
        before = snapshot(library)
        try:
            exercise(app, library, incoming, stage, alias, binary)
        finally:
            after = snapshot(library)
            if sys.platform == "darwin":
                library.chmod(0o755)
                alias.chmod(0o755)
            else:
                subprocess.run(["icacls", str(library), "/remove:d", "*S-1-1-0"], check=True)
            if after != before:
                raise RuntimeError("Native collection changed")
        print("PASS native collection fingerprint and storage access review")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--native", type=Path, help="Self-contained launcher on macOS or an offline Windows guest")
    parser.add_argument("--volume", type=Path, help="Writable parent for synthetic files only")
    args = parser.parse_args()
    if args.native or args.volume:
        if not (args.native and args.volume):
            parser.error("--native and --volume must be used together")
        native(args.native.resolve(strict=True), args.volume.resolve(strict=True))
        sys.exit(0)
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
        marker = alias / "fixture.mp3"
        marker.write_text("original")
        before = snapshot(source)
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
        if snapshot(source) != before:
            raise RuntimeError("Library changed")
        print("PASS read-only bind, writable destinations, overlap and access control")
