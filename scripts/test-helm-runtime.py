#!/usr/bin/env python3
"""Exercise rendered Helm environment values on a disposable Linux loopback network."""
import argparse
from contextlib import ExitStack, nullcontext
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

import yaml

ROOT = Path(__file__).resolve().parents[1]
CHARTS = ("packaging/helm/slskdn", "packaging/truenas-scale/charts/slskdn")
HTTP = build_opener(ProxyHandler({}))
# Environment suffix, two alternate Helm values, startup API path.
CASES = (
    ("APP_DIR", ("alternate-config", "second-config"), None),
    ("SLSK_USERNAME", ("fixture-user", "other-user"), "soulseek.username"),
    ("HTTP_PORT", ("5047", "5057"), "web.port"),
    ("HTTP_ADDRESS", ("127.0.0.1", "0.0.0.0"), "web.address"),
    ("HTTPS_PORT", ("5048", "5058"), "web.https.port"),
    ("SLSK_LISTEN_PORT", ("2247", "2257"), "soulseek.listenPort"),
    ("UMASK", ("0077", "0027"), None),
    ("SHARED_DIR", ("alternate-shared", "second-shared"), "shares.directories"),
    ("DOWNLOADS_DIR", ("alternate-downloads", "second-downloads"), "directories.downloads"),
    ("INCOMPLETE_DIR", ("alternate-incomplete", "second-incomplete"), "directories.incomplete"),
    ("DOWNLOAD_SPEED_LIMIT", ("321", "1321"), "global.download.speedLimit"),
    ("UPLOAD_SPEED_LIMIT", ("223", "1223"), "global.upload.speedLimit"),
)


SECRET_REFS = {
    "SLSKD_PASSWORD": ("fixture-web", "admin-login"),
    "SLSKD_SLSK_PASSWORD": ("fixture-soulseek", "peer-login"),
}


def environment(chart, root, key, value, credentials=None):
    command = ["helm", "template", "fixture", chart, "--set", "webUiPassword.secretName=fixture-web",
               "--set", "soulseekPassword.secretName=fixture-soulseek",
               "--set", "webUiPassword.secretKey=admin-login", "--set", "soulseekPassword.secretKey=peer-login", "--set-string", f"env.{key}={value}"]
    docs = yaml.safe_load_all(subprocess.check_output(command, cwd=ROOT, text=True))
    deployment = next(doc for doc in docs if doc and doc["kind"] == "Deployment")
    container = deployment["spec"]["template"]["spec"]["containers"][0]
    env = {k: v for k, v in os.environ.items() if not k.startswith(("SLSKD_", "SLSKDN_"))}
    secrets_by_ref = credentials or {ref: secrets.token_hex(24) for ref in SECRET_REFS.values()}
    for item in container["env"]:
        name = item["name"]
        if name in SECRET_REFS:
            ref = item.get("valueFrom", {}).get("secretKeyRef", {})
            pair = (ref.get("name"), ref.get("key"))
            if pair != SECRET_REFS[name] or "value" in item or name in env or ref.get("optional"):
                raise AssertionError(f"unsafe or incorrect Secret reference for {name}")
            env[name] = secrets_by_ref[pair]
        else:
            env[name] = item["value"].replace("/app/", str(root) + "/")
    if env.get(key) != value or not env.get("SLSKD_PASSWORD") or not env.get("SLSKD_SLSK_PASSWORD"):
        raise AssertionError(f"Incorrect rendered setting or missing Secret reference for {key}")
    return env


def reject_password(port, password):
    url = f"http://127.0.0.1:{port}/api/v0/session"
    body = json.dumps({"username": "slskd", "password": password}).encode()
    try:
        with HTTP.open(Request(url, body, {"Content-Type": "application/json"}), timeout=5):
            raise AssertionError("unexpected Web login with rejected credential")
    except HTTPError as error:
        if error.code != 401:
            raise


def startup(process, env):
    url = f"http://127.0.0.1:{env['SLSKD_HTTP_PORT']}/api/v0/"
    credentials = json.dumps({"username": "slskd", "password": env["SLSKD_PASSWORD"]}).encode()
    for _ in range(90):
        if process.poll() is not None:
            raise RuntimeError(f"daemon exited with status {process.returncode}")
        try:
            with HTTP.open(url + "session/enabled", timeout=2) as response:
                if json.load(response) is True:
                    break
        except URLError:
            pass
        time.sleep(0.25)
    else:
        raise TimeoutError("session API not ready")
    login = Request(url + "session", credentials, {"Content-Type": "application/json"})
    with HTTP.open(login, timeout=5) as response:
        token = json.load(response)["token"]
    request = Request(url + "options/startup", headers={"Authorization": "Bearer " + token})
    with HTTP.open(request, timeout=5) as response:
        return json.load(response)


def mounted_paths(stack, root, env):
    for folder in ("APP_DIR", "DOWNLOADS_DIR", "INCOMPLETE_DIR", "SHARED_DIR"):
        target = Path(env["SLSKD_" + folder])
        source = root / ("volume-" + folder)
        source.mkdir()
        subprocess.run(["mount", "--bind", source, target], check=True)
        stack.callback(subprocess.run, ["umount", target], check=True)
        if folder == "SHARED_DIR":
            (source / "sample.txt").write_text("fixture")
            subprocess.run(["mount", "-o", "remount,bind,ro", target], check=True)
            if not os.statvfs(target).f_flag & os.ST_RDONLY:
                raise AssertionError("share is writable")
        elif folder != "APP_DIR":
            (target / "probe").write_text("fixture")
            if not (source / "probe").samefile(target / "probe"):
                raise AssertionError("write missed mounted target")


def check_listener(process, env, suffix):
    if suffix not in ("HTTP_ADDRESS", "HTTP_PORT", "HTTPS_PORT"):
        return
    listing = subprocess.check_output(["ss", "-Hlnpt"], text=True)
    sockets = {row.split()[3] for row in listing.splitlines() if f"pid={process.pid}," in row}
    address = env["SLSKD_HTTP_ADDRESS"]
    port = env["SLSKD_HTTP_PORT"]
    if f"{address}:{port}" not in sockets:
        raise AssertionError(f"missing HTTP listener {address}:{port} in {sockets}")
    https = env["SLSKD_HTTPS_PORT"]
    if f"{address}:{https}" not in sockets:
        raise AssertionError(f"missing HTTPS listener {address}:{https} in {sockets}")


def check(chart, suffix, value, path, *, profile=None, credentials=None, rejected=(), mounted=False):
    key = "SLSKD_" + suffix
    with (nullcontext(profile) if profile else tempfile.TemporaryDirectory()) as directory, ExitStack() as stack:
        root = Path(directory)
        if suffix.endswith("_DIR"):
            value = str(root / value)
        env = environment(chart, root, key, value, credentials)
        for name in ("APP_DIR", "DOWNLOADS_DIR", "INCOMPLETE_DIR", "SHARED_DIR"):
            target = Path(env["SLSKD_" + name])
            if not target.resolve().is_relative_to(root):
                raise ValueError("fixture directory escaped its temporary root")
            target.mkdir(exist_ok=True)
        if mounted:
            mounted_paths(stack, root, env)
        config = Path(env["SLSKD_APP_DIR"]) / "slskd.yml"
        if not config.exists():
            config.write_text("dht:\n  enabled: false\n")
        command = ["bash", "packaging/docker/slskdn-container-start", "dotnet",
                   "src/slskd/bin/Release/net11.0/slskd.dll", "--no-connect", "--no-version-check", "--no-share-scan"]
        with (root / "daemon.log").open("w") as log:
            process = subprocess.Popen(command, cwd=ROOT, env=env, stdout=log, stderr=subprocess.STDOUT)
            try:
                options = startup(process, env)
                check_listener(process, env, suffix)
                for wrong in rejected:
                    reject_password(env["SLSKD_HTTP_PORT"], wrong)
                if path:
                    actual = options
                    for part in path.split("."):
                        actual = actual[part]
                    expected = [value] if suffix == "SHARED_DIR" else value
                    if str(actual) != str(expected):
                        raise AssertionError(f"{key} did not reach {path}")
                elif suffix == "UMASK":
                    if f"Umask:\t{value}" not in Path(f"/proc/{process.pid}/status").read_text().splitlines():
                        raise AssertionError("container launcher did not apply the configured umask")
                elif not (config.parent / "data").is_dir():
                    raise AssertionError("daemon did not populate the configured data root")
            finally:
                if process.poll() is None:
                    process.terminate()
                try:
                    process.wait(timeout=20)
                except subprocess.TimeoutExpired:
                    process.kill()
                    process.wait()
                    raise
    print(f"PASS {chart} {key}", flush=True)


def exercise_secrets(chart):
    with tempfile.TemporaryDirectory() as profile:
        first, rotated, peer = (secrets.token_hex(24) for _ in range(3))
        for stage, current, old in [
            ("first-login", first, "slskd"),
            ("restart", first, peer),
            ("rotation", rotated, first),
            ("recovery", first, rotated),
        ]:
            refs = {SECRET_REFS["SLSKD_PASSWORD"]: current, SECRET_REFS["SLSKD_SLSK_PASSWORD"]: peer}
            check(chart, "HTTP_PORT", "5047", "web.port", profile=profile,
                  credentials=refs, rejected=(old, peer) if old != peer else (peer,))
            print(f"PASS {chart} {stage}", flush=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    modes = parser.add_mutually_exclusive_group()
    modes.add_argument("--secrets", action="store_true", help="Verify rotation and recovery on a retained profile")
    modes.add_argument("--mounted", action="store_true", help="Use real bind mounts in a private mount namespace")
    args = parser.parse_args()
    if os.getuid() == 0 or [name for _, name in socket.if_nameindex()] != ["lo"]:
        raise SystemExit("Run as a non-root user inside a loopback-only network namespace")
    # Backend-only builds omit the static content directory required at startup.
    (ROOT / "src/slskd/bin/Release/net11.0/wwwroot").mkdir(exist_ok=True)
    for chart_path in CHARTS:
        if args.secrets:
            exercise_secrets(chart_path)
            continue
        for name, values, option_path in CASES:
            for setting in values:
                check(chart_path, name, setting, option_path, mounted=args.mounted)
