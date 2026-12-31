#!/usr/bin/env python3
"""Check actual multicast sends in a disposable namespace without external interfaces."""
import json
import os
from pathlib import Path
import secrets
import socket
import subprocess
import tempfile
import time
from urllib.error import URLError
from urllib.request import Request

from offline_tls import loopback_tls

ROOT = Path(__file__).resolve().parents[1]
BASE = "https://127.0.0.1:5031/api/v0/"


def probe(app, enabled, advertise):
    client, pfx = loopback_tls(app)
    password = secrets.token_hex(24)
    env = {k: v for k, v in os.environ.items() if not k.startswith(("SLSKD_", "SLSKDN_"))}
    env.update(SLSKD_APP_DIR=str(app), SLSKD_PASSWORD=password)
    (app / "slskd.yml").write_text(json.dumps({
        "feature": {"identity_friends": enabled, "mesh": False, "dht": False},
        "lan_discovery": {"advertise": advertise},
        "dht": {"enabled": False},
    }))
    command = ["dotnet", "src/slskd/bin/Release/net11.0/slskd.dll", "--no-connect", "--no-version-check",
               "--no-share-scan", "--https-cert-pfx", pfx, "--http-address", "127.0.0.1"]
    proc = subprocess.Popen(command, cwd=ROOT, env=env, stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT)
    try:
        for _ in range(160):
            if proc.poll() is not None:
                raise RuntimeError("Daemon startup failed")
            try:
                with client.open(BASE + "session/enabled", timeout=3) as response:
                    if json.load(response) is True:
                        break
            except URLError:
                pass
            time.sleep(0.25)
        else:
            raise TimeoutError("Daemon not ready")
        payload = json.dumps({"username": "slskd", "password": password}).encode()
        with client.open(Request(BASE + "session", payload, {"Content-Type": "application/json"}), timeout=4) as res:
            headers = {"Authorization": "Bearer " + json.load(res)["token"]}
        with client.open(Request(BASE + "options/startup", headers=headers), timeout=5) as res:
            config = json.load(res)
        if config["feature"]["identityFriends"] != enabled or config["lanDiscovery"]["advertise"] != advertise:
            raise RuntimeError("Incorrect effective options")
        first = None
        for _ in range(30):
            with client.open(Request(BASE + "network/stats", headers=headers), timeout=5) as res:
                status = json.load(res)["lanAdvertisement"]
            if not (enabled and advertise):
                if status["active"] or status.get("lastSentAt"):
                    raise RuntimeError("Inactive service reported a send")
                break
            if status["active"] and status.get("lastSentAt"):
                if first and status["lastSentAt"] > first:
                    break
                first = status["lastSentAt"]
            time.sleep(0.5)
        else:
            raise TimeoutError("No periodic announcement progress")
        print(f"PASS identity={enabled} advertise={advertise} active={status['active']}", flush=True)
    finally:
        proc.terminate()
        try:
            proc.wait(timeout=20)
        except subprocess.TimeoutExpired:
            proc.kill()
            proc.wait()
            raise


if __name__ == "__main__":
    if os.getuid() == 0 or socket.if_nameindex() != [(1, "lo")]:
        raise SystemExit("Run unprivileged with loopback as the only network interface")
    for identity, advertising in [(True, False), (False, True), (True, True)]:
        with tempfile.TemporaryDirectory() as directory:
            probe(Path(directory), identity, advertising)
