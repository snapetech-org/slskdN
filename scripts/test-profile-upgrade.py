#!/usr/bin/env python3
"""Exercise self-contained builds on isolated Linux loopback or sandboxed macOS."""
import argparse
import hashlib
import http.client
import json
import os
from pathlib import Path
import secrets
import shutil
import signal
import socket
import subprocess
import tempfile
import sys
import time


def require(ok, message):
    if not ok:
        raise RuntimeError(message)


def request(port, path="", password=None, key=None):
    conn = http.client.HTTPConnection("127.0.0.1", port, timeout=5)
    headers = {"X-API-Key": key} if key else {}
    body = None
    if password is not None:
        headers["Content-Type"] = "application/json"
        body = json.dumps({"username": "slskd", "password": password})
    try:
        conn.request("POST" if body else "GET", "/api/v0/session" + path, body, headers)
        response = conn.getresponse()
        data = response.read()
        if body and response.status == 200:
            require(bool(json.loads(data).get("token")), "Login returned no token")
        return response.status, data
    finally:
        conn.close()


def check_listener(port, pid):
    if sys.platform == "darwin":
        listing = subprocess.check_output(
            ["/usr/sbin/lsof", "-nP", "-a", "-p", str(pid), "-iTCP:" + str(port),
             "-sTCP:LISTEN", "-Fn"], text=True)
        endpoints = [line[1:] for line in listing.splitlines() if line.startswith("n")]
        require(endpoints == [f"127.0.0.1:{port}"], "Unexpected HTTP listener")
        return
    listeners = []
    for file in (Path("/proc/net/tcp"), Path("/proc/net/tcp6")):
        if not file.exists():
            continue
        for line in file.read_text().splitlines()[1:]:
            fields = line.split()
            address, number = fields[1].split(":")
            if int(number, 16) == port and fields[3] == "0A":
                listeners.append(address)
    require(listeners == ["0100007F"], "Unexpected HTTP listener")


def check_runtime(proc, binary):
    # Compare mapped device and inode as well as path. Reject a host fallback.
    maps = Path(f"/proc/{proc.pid}/maps").read_text().splitlines()
    for name in ("libcoreclr.so", "libhostpolicy.so"):
        target = binary.with_name(name)
        stat = target.stat()
        device = (os.major(stat.st_dev), os.minor(stat.st_dev))
        rows = [line.split(maxsplit=5) for line in maps if "/" + name in line]
        if not rows or any(row[5] != str(target) or int(row[4]) != stat.st_ino or
                           tuple(int(v, 16) for v in row[3].split(":")) != device for row in rows):
            raise RuntimeError(f"Expected bundled {name}")


def start_and_check(binary, app, port, key, password, upgraded):
    config = app / "slskd.yml"
    before = config.read_bytes()
    command = [str(binary), "--app-dir", str(app), "--config", str(config),
               "--no-connect", "--no-version-check", "--no-share-scan", "--no-https"]
    if sys.platform == "darwin":
        policy = ('(version 1)(allow default)(deny network*)'
                  '(allow network* (local ip "localhost:*"))'
                  '(allow network-outbound (remote ip "localhost:*"))')
        command = ["/usr/bin/sandbox-exec", "-p", policy, *command]
    env = {k: v for k, v in os.environ.items() if not k.startswith(("SLSKD_", "SLSKDN_"))}
    env["HOME"] = str(app.parent)
    recovery = app / "data/security/initial-web-password.txt"
    started = time.monotonic()
    with subprocess.Popen(command, cwd=app.parent, env=env, stdout=subprocess.DEVNULL,
                          stderr=subprocess.STDOUT) as daemon:
        try:
            for _ in range(900 if sys.platform == "darwin" else 150):
                require(daemon.poll() is None, "Daemon exited during startup")
                try:
                    if request(port, "/enabled") == (200, b"true"):
                        break
                except (OSError, http.client.HTTPException):
                    pass
                time.sleep(.2)
            else:
                raise TimeoutError("Authentication did not become ready")
            ready_ms = round((time.monotonic() - started) * 1000)
            check_listener(port, daemon.pid)
            if sys.platform.startswith("linux"):
                check_runtime(daemon, binary)
                print(f"Bundled runtime verified at authentication readiness ({ready_ms} ms)", flush=True)
            require(request(port, key=key)[0] == 200, "Integration stopped working")
            if upgraded and password in ("", "slskd"):
                require(recovery.is_file() and not recovery.is_symlink()
                        and not recovery.stat().st_mode & 0o077, "Expected private recovery file")
                require(request(port, password="slskd")[0] == 401, "Legacy password still accepted")
                temporary = recovery.read_text().strip()
                require(temporary and request(port, password=temporary)[0] == 200, "Recovery login failed")
            elif password:
                require(request(port, password=password)[0] == 200, "Configured login failed")
                if upgraded:
                    require(not recovery.exists(), "Unexpected recovery file for custom password")
        finally:
            if daemon.poll() is None:
                daemon.send_signal(signal.SIGINT)
                try:
                    daemon.wait(timeout=15)
                except subprocess.TimeoutExpired:
                    daemon.kill()
                    raise
    require(config.read_bytes() == before, "Startup or shutdown rewrote the user's configuration")


def exercise(old, new, profile, password):
    with tempfile.TemporaryDirectory() as folder:
        root = Path(folder)
        app = root / "app"
        app.mkdir(mode=0o700)
        key = secrets.token_hex(24)
        with socket.socket() as reservation:
            reservation.bind(("127.0.0.1", 0))
            port = reservation.getsockname()[1]
        # codeql[py/clear-text-storage-sensitive-data] Random fixture credentials stay inside this mode-0700 temporary profile.
        (app / "slskd.yml").write_text(f"""dht:
  enabled: false
web:
  address: 127.0.0.1
  port: {port}
  authentication:
    password: "{password}"
    api_keys:
      integration:
        key: "{key}"
        role: readonly
""")
        start_and_check(old, app, port, key, password, False)
        backup = shutil.copytree(app, root / "offline")
        start_and_check(new, app, port, key, password, True)
        app.rename(root / "upgraded")
        shutil.copytree(backup, app)
        start_and_check(old, app, port, key, password, False)
        print(f"PASS {profile} — baseline, upgrade, restored baseline, loopback, API key and unchanged YAML", flush=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("previous", type=Path)
    parser.add_argument("candidate", type=Path)
    args = parser.parse_args()
    if sys.platform != "darwin":
        require([name for _, name in socket.if_nameindex()] == ["lo"], "Run with isolated loopback only")
    os.umask(0o077)
    paths = [p.resolve(strict=True) for p in (args.previous, args.candidate)]
    hashes = [hashlib.sha256(p.with_suffix(".dll").read_bytes()).hexdigest() for p in paths]
    require(hashes[0] != hashes[1], "Expected two different daemon builds")
    print("slskd.dll SHA-256 (previous, candidate)", *hashes, flush=True)
    for name, value in (("custom", secrets.token_hex(24)), ("legacy", "slskd"), ("blank", "")):
        exercise(*paths, name, value)
