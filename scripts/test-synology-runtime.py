#!/usr/bin/env python3
"""Test the SPK's generated and sample YAML on Linux, outside DSM.

Run after a Release build with unshare -Urn sh -c 'ip link set lo up &&
python3 scripts/test-synology-runtime.py'. Only disposable state is used.
"""
import json
import os
from pathlib import Path
import secrets
import socket
import subprocess
import tempfile
import time
from urllib.error import URLError
from urllib.request import ProxyHandler, Request, build_opener

ROOT = Path(__file__).resolve().parents[1]
SPK = ROOT / "packaging/synology-spk"
DLL = ROOT / "src/slskd/bin/Release/net11.0/slskd.dll"
HTTP = build_opener(ProxyHandler({}))
URL = "http://127.0.0.1:5030/api/v0/"


def check(condition, message):
    if not condition:
        raise RuntimeError(message)


def api(path, token=None, body=None):
    headers = {"Content-Type": "application/json"}
    if token:
        headers["Authorization"] = "Bearer " + token
    data = json.dumps(body).encode() if body is not None else None
    with HTTP.open(Request(URL + path, data, headers), timeout=3) as response:
        return json.load(response)


def sockets(process):
    # Inspect only sockets held by this daemon, never another process in the namespace.
    listing = subprocess.check_output(["ss", "-Hlnutp"], text=True)
    return {(line.split()[0], line.split()[4]) for line in listing.splitlines()
            if f"pid={process.pid}," in line}


def run(root, password=None):
    app = root / "config"
    secret = app / "data/security/initial-web-password.txt"
    env = {k: v for k, v in os.environ.items() if not k.startswith(("SLSKD_", "SLSKDN_"))}
    env["SLSKD_APP_DIR"] = str(app)
    command = ["dotnet", str(DLL), "--config", str(app / "slskd.yml"), "--no-version-check"]
    with (root / "daemon.log").open("w") as log:
        proc = subprocess.Popen(command, env=env, cwd=ROOT, stdout=log, stderr=subprocess.STDOUT)
        try:
            for _ in range(120):
                check(proc.poll() is None, "SPK configuration failed to start")
                try:
                    if api("session/enabled") is True:
                        break
                except URLError:
                    pass
                time.sleep(0.25)
            else:
                raise TimeoutError("Web UI was not ready")
            if password is None:
                check(secret.is_file() and secret.stat().st_mode & 0o777 == 0o600,
                      "Missing or exposed first-login password")
                password = secret.read_text().strip()
            else:
                check(not secret.exists(), "Stale password file after restart")
            token = api("session", body={"username": "slskd", "password": password})["token"]
            options = api("options/startup", token)
            check(options["shares"]["directories"] == [str(root / "shared")], "Unexpected shares")
            for key in ("downloads", "incomplete"):
                check(options["directories"][key] == str(root / key), "Unexpected " + key)
            check(options["soulseek"]["listenPort"] == 50300, "Wrong peer port")
            for _ in range(60):
                bound = sockets(proc)
                if all(any(proto == p and addr.endswith(":50300") for proto, addr in bound)
                       for p in ("tcp", "udp")):
                    break
                time.sleep(0.25)
            print("Listeners", sorted(bound), flush=True)
            for protocol in ("tcp", "udp"):
                check(any(p == protocol and addr.endswith(":50300") for p, addr in bound),
                      "Missing peer listener for " + protocol)
            check(("tcp", "127.0.0.1:5030") in bound, "Web UI not on loopback")
            check(all(addr.startswith("127.0.0.1:") for p, addr in bound
                      if p == "tcp" and addr.endswith((":5030", ":5031"))), "Public web listener")
        finally:
            proc.terminate()
            try:
                proc.wait(15)
            except subprocess.TimeoutExpired:
                proc.kill()
                proc.wait()
                raise


def main():
    os.umask(0o077)
    check(socket.if_nameindex() == [(1, "lo")], "Use a private loopback network namespace")
    check(DLL.exists(), "Build slskd in Release first")
    postinst = (SPK / "scripts/postinst").read_text()
    generated = postinst.split('cat > "$CONFIG_FILE" << EOF\n', 1)[1].split("\nEOF", 1)[0]
    for name, yaml in (("postinst", generated), ("sample", (SPK / "conf/slskd.yml").read_text())):
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)
            for directory in ("config", "downloads", "incomplete", "shared"):
                (root / directory).mkdir(mode=0o700)
            yaml = yaml.replace("$SHARE_PATH", tmp).replace("/var/packages/slskdn/shares/slskdn", tmp)
            config = root / "config/slskd.yml"
            config.write_text(yaml)
            run(root)
            password = secrets.token_hex(24)
            # codeql[py/clear-text-storage-sensitive-data] This generated credential is used only in the private temporary package fixture.
            config.write_text(yaml.replace('    password: ""', f'    password: "{password}"', 1))
            run(root, password)
            print("PASS", name, "first login, shares, peer sockets and persistent login")


if __name__ == "__main__":
    main()
