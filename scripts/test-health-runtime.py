#!/usr/bin/env python3
"""Measure probes and authenticated share progress on a cold, offline Linux daemon.

After a Release build, run in a fresh network namespace with
unshare -Urn sh -c 'ip link set lo up && python3 scripts/test-health-runtime.py'.
"""
import argparse
import json
import os
from pathlib import Path
import secrets
import socket
import subprocess
import tempfile
import time
from urllib.error import HTTPError, URLError
from urllib.request import ProxyHandler, Request, build_opener

ROOT = Path(__file__).resolve().parents[1]
DLL = ROOT / "src/slskd/bin/Release/net11.0/slskd.dll"
HTTP = build_opener(ProxyHandler({}))
BASE = "http://127.0.0.1:5030"


def get(path, headers=None, data=None):
    with HTTP.open(Request(BASE + path, data, headers or {}), timeout=3) as response:
        return response.read()


def measure(app, size):
    share = app / "music"
    share.mkdir()
    for i in range(size):
        folder = share / str(i // 100)
        if i % 100 == 0:
            folder.mkdir()
        (folder / f"track-{i}.txt").write_bytes(b"fixture" * 32)
    (app / "slskd.yml").write_text(json.dumps({
        "shares": {"directories": [f"[Synthetic]{share}"]},
        "feature": {"dht": False, "mesh": False},
    }))
    password = secrets.token_hex(24)
    env = {k: v for k, v in os.environ.items() if not k.startswith(("SLSKD_", "SLSKDN_"))}
    env.update(SLSKD_APP_DIR=str(app), SLSKD_PASSWORD=password)
    start = time.monotonic()
    proc = subprocess.Popen(["dotnet", str(DLL), "--no-connect", "--no-version-check",
                             "--no-https", "--http-address", "127.0.0.1"], env=env, cwd=ROOT,
                            stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT)
    observations = {"files": size}
    try:
        for probe in ("live", "ready"):
            while proc.poll() is None and time.monotonic() - start < 90:
                try:
                    if get("/health/" + probe) == probe.encode():
                        observations[probe] = round(time.monotonic() - start, 3)
                        break
                except URLError:
                    pass
                time.sleep(0.1)
            else:
                raise RuntimeError(f"Failed {probe} probe")
        login = json.dumps({"username": "slskd", "password": password}).encode()
        token = json.loads(get("/api/v0/session", {"Content-Type": "application/json"}, login))["token"]
        observations["login"] = round(time.monotonic() - start, 3)
        background = False
        while time.monotonic() - start < 180:
            state = json.loads(get("/api/v0/application", {"Authorization": "Bearer " + token}))
            if state["server"]["isLoggedIn"]:
                raise RuntimeError("Unexpected external connection")
            shares = state["shares"]
            if shares["faulted"]:
                raise RuntimeError("Share scan failed")
            if shares["ready"] and not shares["scanning"] and not shares["scanPending"] and shares["files"] == size:
                break
            if shares["scanning"] and "overlapStatus" not in observations:
                headers = {"Authorization": "Bearer " + token}
                request = Request(BASE + "/api/v0/shares", headers=headers, method="PUT")
                try:
                    with HTTP.open(request, timeout=3) as response:
                        status = response.status
                except HTTPError as error:
                    with error:
                        status = error.code
                # The initial scan may have ended between the status read and PUT.
                if status not in (200, 409):
                    raise RuntimeError(f"Unexpected rescan status {status}")
                observations["overlapStatus"] = status
            background = True
            if get("/health/live") != b"live" or get("/health/ready") != b"ready":
                raise RuntimeError("Local service unhealthy during scan")
            time.sleep(0.2)
        else:
            raise TimeoutError("Timed out waiting for the expected share count")
        observations.update(scanComplete=round(time.monotonic() - start, 3), observedBackgroundScan=background)
    finally:
        proc.terminate()
        try:
            proc.wait(20)
        except subprocess.TimeoutExpired:
            proc.kill()
            proc.wait()
            raise
    exited = time.monotonic()
    for probe in ("live", "ready"):
        try:
            get("/health/" + probe)
        except URLError as error:
            if not isinstance(error.reason, ConnectionRefusedError):
                raise
        else:
            raise RuntimeError("Probe responded after daemon exit")
    observations["refusedAfterExitMs"] = round((time.monotonic() - exited) * 1000, 2)
    print(json.dumps(observations), flush=True)
    return observations


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--require-overlap", action="store_true",
                        help="Require an HTTP 409 while the large startup scan is running")
    args = parser.parse_args()
    if socket.if_nameindex() != [(1, "lo")]:
        raise RuntimeError("Run in a private loopback-only network namespace")
    for size in (0, 50000):
        with tempfile.TemporaryDirectory() as directory:
            result = measure(Path(directory), size)
            if size and args.require_overlap and result.get("overlapStatus") != 409:
                raise RuntimeError("Did not observe a rejected overlapping scan")
