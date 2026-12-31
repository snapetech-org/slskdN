#!/usr/bin/env python3
"""Use pre-pulled, immutable images on a local Linux Docker daemon with disposable data."""
import hashlib
import os
from pathlib import Path
import secrets
import shutil
import subprocess
import tempfile
import time

# Historical pair. Keep both digest pins when the next candidate changes.
OLD = ("2026121415-slskdn.359", "sha256:c3e6e814f47b766bada950d0266f46eedeefdba5875a0712dcfea5b8086a8e98")
NEW = ("2026121619-slskdn.362", "sha256:9f5e03f8cee83bdd40cd7a40e6e3ded26ba7c8568b54cc7530b0d7e5c74f067b")


def docker(*args, **kwargs):
    return subprocess.check_output(["docker", *args], text=True, **kwargs).strip()


def start(app, pin, password):
    version, digest = pin
    image = f"docker.io/snapetech/slskdn@{digest}"
    cid = docker("run", "--pull=never", "--network", "none", "--cap-drop=ALL", "--detach",
                 "--label", "slskdn.test=catalog-rollback", "--user", f"{os.getuid()}:{os.getgid()}",
                 "--mount", f"type=bind,src={app},dst=/app", "-e", "SLSKD_PASSWORD",
                 "-e", "SLSKD_APP_DIR=/app", "-e", "DOTNET_PROCESSOR_COUNT=4",
                 image, "./slskd", "--no-connect", "--no-https", "--no-version-check",
                 "--no-share-scan", "--http-address", "127.0.0.1",
                 env=dict(os.environ, SLSKD_PASSWORD=password))
    try:
        if docker("inspect", "--format", "{{.Image}}", cid) != docker("image", "inspect", "--format", "{{.Id}}", image):
            raise RuntimeError("Image ID mismatch")
        if docker("exec", cid, "./slskd", "--version").split()[0] != version:
            raise RuntimeError("Unexpected version")
        for _ in range(90):
            try:
                if docker("exec", cid, "wget", "-qO-", "-T", "2", "-t", "1",
                          "http://127.0.0.1:5030/health/ready", stderr=subprocess.DEVNULL) == "ready":
                    break
            except subprocess.CalledProcessError:
                if docker("inspect", "--format", "{{.State.Running}}", cid) != "true":
                    raise RuntimeError("Container exited during startup") from None
            time.sleep(1)
        else:
            raise RuntimeError("Readiness timeout")
        docker("exec", cid, "sh", "-ec", """
            umask 077
            trap 'rm -f /tmp/session.json' EXIT
            printf '{"username":"slskd","password":"%s"}' "$SLSKD_PASSWORD" >/tmp/session.json
            wget -qO- -T 10 -t 1 --header='Content-Type: application/json' --post-file=/tmp/session.json \
              http://127.0.0.1:5030/api/v0/session | grep -q '"token"'
        """)
        print(version, digest, "ready and authenticated", flush=True)
    finally:
        docker("stop", "-t", "30", cid)
        docker("rm", "-v", cid)


def snapshot(root):
    return {path.relative_to(root): (path.stat().st_mode, hashlib.sha256(path.read_bytes()).digest())
            for path in root.rglob("*") if path.is_file()}


def main():
    if os.getuid() == 0:
        raise RuntimeError("Use a non-root account")
    password = secrets.token_hex(24)
    with tempfile.TemporaryDirectory() as folder:
        root = Path(folder)
        app = root / "original"
        app.mkdir(mode=0o700)
        (app / "slskd.yml").write_text("dht:\n  enabled: false\nfeature:\n  mesh: false\n  dht: false\n")
        start(app, OLD, password)
        before = snapshot(app)
        if Path("data/transfers.db") not in before:
            raise RuntimeError("Missing database")
        backup = shutil.copytree(app, root / "backup")
        start(app, NEW, password)
        restored = shutil.copytree(backup, root / "restored")
        if snapshot(restored) != before:
            raise RuntimeError("Snapshot restoration mismatch")
        print("Restored matching paths, modes and bytes for", len(before), "files", flush=True)
        start(restored, OLD, password)


if __name__ == "__main__":
    main()
