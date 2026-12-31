#!/usr/bin/env python3
"""Apply the Web profile to a private daemon and verify effective gates after restart.

Run from a Linux checkout with Web dependencies and a Release daemon build.
"""
import json
import os
from pathlib import Path
import secrets
import socket
import subprocess
import sys
import tempfile
import time
from urllib.error import URLError
from urllib.request import ProxyHandler, Request, build_opener

ROOT = Path(__file__).resolve().parents[1]
BASE = "http://127.0.0.1:5030/api/v0/"
GATES = {"songId", "dht", "mesh", "pods", "virtualSoulfind", "socialFederation", "multiSourceDownloads"}


def toggle(text):
    script = """
        import { readFileSync } from 'node:fs';
        import { toggleNetworkProfile } from './src/web/src/lib/networkProfile.js';
        process.stdout.write(toggleNetworkProfile(readFileSync(0, 'utf8')));
    """
    return subprocess.run(["node", "--input-type=module", "-e", script], cwd=ROOT,
                          input=text, capture_output=True, text=True, check=True).stdout


def observe(app, config, expected):
    (app / "slskd.yml").write_text(config)
    env = {k: v for k, v in os.environ.items() if not k.startswith(("SLSKD_", "SLSKDN_"))}
    env.update(SLSKD_APP_DIR=str(app), SLSKD_PASSWORD=secrets.token_hex(24), HOME=str(app))
    client = build_opener(ProxyHandler({}))
    headers = {"Content-Type": "application/json"}

    def api(path, data=None):
        body = None if data is None else json.dumps(data).encode()
        with client.open(Request(BASE + path, body, headers), timeout=5) as response:
            return json.load(response)

    cmd = ["dotnet", "src/slskd/bin/Release/net11.0/slskd.dll", "--no-connect", "--no-https",
           "--no-share-scan", "--no-version-check", "--http-address", "127.0.0.1"]
    proc = subprocess.Popen(cmd, env=env, cwd=ROOT, stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT)
    try:
        for _ in range(240):
            if proc.poll() is not None:
                raise RuntimeError("Daemon exited during startup")
            try:
                if api("session/enabled") is True:
                    break
            except URLError:
                pass
            time.sleep(0.25)
        else:
            raise RuntimeError("Daemon did not become ready")
        headers["Authorization"] = "Bearer " + api("session", {
            "username": "slskd", "password": env["SLSKD_PASSWORD"]
        })["token"]
        gates = api("slskdn/capabilities")["featureGates"]
        actual = {key: gate["enabled"] for key, gate in gates.items()}
        if not GATES <= actual.keys() or {key for key in GATES if actual[key]} != expected:
            raise RuntimeError(f"Unexpected effective gates {actual}")
        providers = api("options/startup")["integration"]
        expected_sections = {"acoustId", "chromaprint", "ftp", "lastFm", "lidarr", "musicBrainz", "ntfy",
                             "pushbullet", "pushover", "spotify", "vpn", "youTube"}
        if any(not isinstance(providers.get(key), dict) for key in expected_sections):
            raise RuntimeError("Missing provider settings in the full host")
        print("PASS provider settings", sorted(expected_sections), flush=True)
        stats = api("network/stats")
        if not isinstance(stats.get("activity"), dict):
            raise RuntimeError("Missing activity snapshot")
        print("PASS enabled gates", sorted(expected), flush=True)
    finally:
        proc.terminate()
        try:
            proc.wait(timeout=15)
        except subprocess.TimeoutExpired:
            proc.kill()
            proc.wait()


def main():
    namespace = os.readlink("/proc/self/ns/net")
    if len(sys.argv) == 1:
        os.execvp("unshare", ["unshare", "-Urn", sys.executable, __file__, namespace])
    if namespace == sys.argv[1] or socket.if_nameindex() != [(1, "lo")]:
        raise RuntimeError("Expected a new loopback-only network namespace")
    subprocess.run(["ip", "link", "set", "lo", "up"], check=True)
    with tempfile.TemporaryDirectory() as tmp, tempfile.TemporaryDirectory(dir=ROOT / "src/slskd/bin/Release/net11.0") as web:
        app = Path(tmp)
        original = f"""web:
  content_path: {Path(web).name}
feature:
  SongId: true
  Mesh: true
  Dht: true
  Pods: true
  SocialFederation: true
  VirtualSoulfind: true
  MultiSourceDownloads: true
mesh:
  enable_overlay: true
dht:
  enabled: true
"""
        observe(app, original, GATES)
        reduced = toggle(original)
        # SongID is independent of the Soulseek network profile.
        observe(app, reduced, {"songId"})
        observe(app, reduced.replace("SongId: true", "SongId: false"), set())
        observe(app, toggle(reduced), GATES)


if __name__ == "__main__":
    main()
