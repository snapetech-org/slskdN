#!/usr/bin/env python3
"""Exercise the Web example in docs/security-configuration.md in an offline namespace."""
import json
import os
from pathlib import Path
import secrets
import socket
import ssl
import subprocess
import tempfile
import time
from urllib.error import HTTPError, URLError
from urllib.request import HTTPSHandler, ProxyHandler, Request, build_opener

ROOT = Path(__file__).resolve().parents[1]
DLL = ROOT / "src/slskd/bin/Release/net11.0/slskd.dll"
URL = "https://127.0.0.1:5031/api/v0/session"
PLACEHOLDER = "replace-with-a-unique-password"


def login(client, password):
    body = json.dumps({"username": "slskd", "password": password}).encode()
    try:
        with client.open(Request(URL, body, {"Content-Type": "application/json"}), timeout=3) as response:
            return response.status if json.load(response).get("token") else None
    except HTTPError as error:
        return error.code


def exercise(root, example, source):
    env = {k: v for k, v in os.environ.items() if not k.startswith(("SLSKD_", "SLSKDN_"))}
    passwords = {name: secrets.token_hex(24) for name in ("environment variable", "YAML file", "command line")}
    env.update(SLSKD_APP_DIR=str(root), SLSKD_PASSWORD=passwords["environment variable"])
    config = example.replace(PLACEHOLDER, passwords["YAML file"])
    if source == "environment variable":
        config = config.split("  authentication:")[0]
    (root / "slskd.yml").write_text(config)
    cert, key, pfx = (root / name for name in ("cert.pem", "key.pem", "server.pfx"))
    subprocess.run(["openssl", "req", "-x509", "-newkey", "rsa:2048", "-nodes", "-days", "1",
                    "-subj", "/CN=localhost", "-addext", "subjectAltName=IP:127.0.0.1",
                    "-out", cert, "-keyout", key], stderr=subprocess.PIPE, check=True)
    subprocess.run(["openssl", "pkcs12", "-export", "-in", cert, "-inkey", key, "-out", pfx,
                    "-passout", "pass:"], check=True)
    client = build_opener(ProxyHandler({}), HTTPSHandler(context=ssl.create_default_context(cafile=str(cert))))
    command = ["dotnet", str(DLL), "--https-cert-pfx", str(pfx), "--no-connect", "--no-version-check", "--no-share-scan"]
    if source == "command line":
        command.extend(["--password", passwords[source]])
    log = root / "startup.log"
    with log.open("w") as output:
        process = subprocess.Popen(command, cwd=ROOT, env=env, stdout=output, stderr=subprocess.STDOUT)
        try:
            for _ in range(120):
                if process.poll() is not None:
                    raise RuntimeError("daemon exited during startup")
                try:
                    with client.open(URL + "/enabled", timeout=2) as response:
                        if json.load(response) is True:
                            break
                except URLError:
                    pass
                time.sleep(0.25)
            else:
                raise TimeoutError("session API unavailable")
            rows = subprocess.check_output(["ss", "-Hlnpt"], text=True).splitlines()
            listeners = {row.split()[3] for row in rows if f"pid={process.pid}," in row
                         and row.split()[3].endswith((":5030", ":5031"))}
            if listeners != {"127.0.0.1:5030", "127.0.0.1:5031"}:
                raise AssertionError(f"unexpected listeners {listeners}")
            for name, password in {**passwords, "placeholder": PLACEHOLDER, "default": "slskd"}.items():
                if login(client, password) != (200 if name == source else 401):
                    raise AssertionError(f"unexpected login result for {name} with {source} selected")
        finally:
            if process.poll() is None:
                process.terminate()
            try:
                process.wait(timeout=20)
            except subprocess.TimeoutExpired:
                process.kill()
                process.wait()
                raise
    text = log.read_text()
    if any(value in text for value in passwords.values()):
        raise AssertionError("credential in daemon output")
    if f"Web UI password source: {source}" not in text.replace('"', ""):
        raise AssertionError("missing effective provider")
    if ("password is set by multiple providers" in text) != (source != "environment variable"):
        raise AssertionError("incorrect conflict warning")
    print("PASS", source)


if __name__ == "__main__":
    if os.getuid() == 0 or [name for _, name in socket.if_nameindex()] != ["lo"]:
        raise SystemExit("Use an unprivileged loopback-only network namespace")
    guide = (ROOT / "docs/security-configuration.md").read_text()
    example = guide.split("```yaml\n", 1)[1].split("```", 1)[0]
    if example.count(PLACEHOLDER) != 1:
        raise ValueError("expected one Web password placeholder")
    for source in ("YAML file", "environment variable", "command line"):
        with tempfile.TemporaryDirectory() as directory:
            exercise(Path(directory), example, source)
