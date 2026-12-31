"""Validate YunoHost template choices on a checksum-verified Linux archive, without a service install."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import secrets
import socket
import subprocess
import tempfile
import time
import tomllib
from urllib.error import URLError
from urllib.request import Request, ProxyHandler, build_opener
import zipfile

ROOT = Path(__file__).resolve().parents[1] / "packaging/yunohost/slskdn_ynh"
API = "http://127.0.0.1:15030/slskdn/api/v0/"


def choice(value):
    return subprocess.check_output(
        ["bash", "-ec", 'source scripts/_common.sh; discovery_lan_only "$1"', "_", value],
        cwd=ROOT, text=True).strip()


def verify(executable, app, value):
    password = secrets.token_hex(24)
    replacements = dict(DHT_LAN_ONLY=choice(value), PORT="15030", PORT_SOULSEEK="50300",
                        WEB_PASSWORD=password, PATH="/slskdn", DATA_DIR=str(app))
    config = re.sub(r"__([A-Z_]+)__", lambda m: replacements[m[1]], (ROOT / "conf/slskd.yml").read_text())
    path = app / "slskd.yml"
    path.write_text(config)
    env = {"PATH": os.environ["PATH"], "HOME": str(app), "SLSKD_APP_DIR": str(app),
           "DOTNET_PROCESSOR_COUNT": "4", "TMPDIR": str(app)}
    proc = subprocess.Popen([executable, "--config", path, "--no-connect", "--no-version-check"],
                            env=env, cwd=app, stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT)
    try:
        http = build_opener(ProxyHandler({}))
        credentials = json.dumps({"username": "slskd", "password": password}).encode()
        for _ in range(180):
            if proc.poll() is not None:
                raise RuntimeError("Daemon exited during startup")
            try:
                with http.open(Request(API + "session", credentials, {"Content-Type": "application/json"}), timeout=5) as response:
                    token = json.load(response)["token"]
                break
            except URLError:
                time.sleep(0.25)
        else:
            raise RuntimeError("No authenticated response under the configured URL prefix")
        with http.open(Request(API + "dht/status", headers={"Authorization": "Bearer " + token}), timeout=5) as response:
            status = json.load(response)
        if status["isEnabled"] is not True or status["lanOnly"] != (value == "skip"):
            raise RuntimeError("Requested and effective public discovery settings differ")
        print("PASS", value, "prefixed login, lanOnly", status["lanOnly"], flush=True)
    finally:
        proc.terminate()
        try:
            proc.wait(timeout=15)
        except subprocess.TimeoutExpired:
            proc.kill()
            proc.wait()
            raise


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("archive", type=Path)
    args = parser.parse_args()
    if {name for _, name in socket.if_nameindex()} != {"lo"}:
        raise RuntimeError("Use an isolated loopback-only network namespace")
    manifest = tomllib.loads((ROOT / "manifest.toml").read_text())
    question = manifest["install"]["discovery_policy"]
    if question["default"] != "public" or set(question["choices"]) != {"public", "skip"}:
        raise RuntimeError("Unexpected prompt options")
    try:
        choice("invalid")
    except subprocess.CalledProcessError:
        pass
    else:
        raise RuntimeError("Invalid selection accepted")
    digest = manifest["resources"]["sources"]["main"]["amd64"]["sha256"]
    if hashlib.sha256(args.archive.read_bytes()).hexdigest() != digest:
        raise RuntimeError("Archive does not match YunoHost pin")
    with tempfile.TemporaryDirectory() as folder:
        root = Path(folder)
        with zipfile.ZipFile(args.archive) as archive:
            archive.extractall(root)
        executable = root / "slskd"
        executable.chmod(0o700)
        for value in question["choices"]:
            with tempfile.TemporaryDirectory() as app:
                verify(executable, Path(app), value)


if __name__ == "__main__":
    main()
