"""Exercise pinned published images with disposable peers on an internal Docker network."""
import argparse
from contextlib import ExitStack, contextmanager
from datetime import datetime, timezone
import hashlib
import json
import os
from pathlib import Path
import re
import secrets
import subprocess
import tempfile
import time

SERVER = "ghcr.io/soulfind-dev/soulfind@sha256:82e3a88bd4c48ddf149bd2c3485c1586af5044e28a67969b934a29e34aca6228"
SIZE = 2 * 1024 * 1024
IMAGES = {"container-ghcr": "ghcr.io/snapetech-org/slskdn", "container-dockerhub": "docker.io/snapetech/slskdn"}


def docker(*args, **kwargs):
    return subprocess.check_output(["docker", *args], text=True, timeout=55, **kwargs).strip()


@contextmanager
def container(network, *args, env=None):
    cid = docker("run", "--pull=never", "--network", network, "--label", "slskdn.test=transfer",
                 "--detach", *args, env=env)
    try:
        yield cid
    finally:
        try:
            docker("stop", "-t", "25", cid)
        finally:
            docker("rm", "-fv", cid)


def wait(probe, label):
    for _ in range(90):
        if value := probe():
            return value
        time.sleep(0.5)
    raise RuntimeError("Timed out waiting for " + label)


def api(cid, password):
    # Pass the token and password on stdin, never as command arguments or in logs.
    token = ""

    def call(path, data=None):
        script = """
            set -eu
            umask 077
            dir=$(mktemp -d)
            trap 'rm -rf "$dir"' EXIT
            touch "$dir/auth"
            read -r token
            if [ -n "$token" ]; then printf 'header = Authorization: Bearer %s\\n' "$token" >"$dir/auth"; fi
            cat >"$dir/body"
            if [ -s "$dir/body" ]; then set -- "$1" --post-file="$dir/body"; fi
            WGETRC="$dir/auth" wget --no-proxy -qO- -t 1 -T 10 --header='Content-Type: application/json' "$@"
        """
        payload = json.dumps(data) if data is not None else ""
        result = docker("exec", "-i", cid, "sh", "-c", script, "request",
                        "http://127.0.0.1:5030/api/v0/" + path, input=token + "\n" + payload)
        return json.loads(result)

    def ready():
        if docker("inspect", "--format", "{{.State.Running}}", cid) != "true":
            raise RuntimeError("Daemon exited during startup")
        try:
            return docker("exec", cid, "wget", "-qO-", "-t1", "-T2",
                          "http://127.0.0.1:5030/health/ready") == "ready"
        except subprocess.CalledProcessError:
            return False

    wait(ready, "readiness")
    token = call("session", {"username": "slskd", "password": password})["token"]
    if not token:
        raise RuntimeError("Empty session token")
    wait(lambda: call("server").get("isLoggedIn"), "private server login")
    return call


def profile(root):
    root.mkdir()
    for directory in ("config", "shared", "downloads", "incomplete"):
        (root / directory).mkdir()
    (root / "config/slskd.yml").write_text("dht:\n  enabled: false\nfeature:\n  dht: false\n  mesh: false\n")
    return dict(SLSKD_SLSK_USERNAME="test" + secrets.token_hex(6), SLSKD_SLSK_PASSWORD=secrets.token_hex(16),
                SLSKD_PASSWORD=secrets.token_hex(24), SLSKD_APP_DIR="/app/config",
                SLSKD_SHARED_DIR="/app/shared", SLSKD_DOWNLOADS_DIR="/app/downloads",
                SLSKD_INCOMPLETE_DIR="/app/incomplete", SLSKD_HTTP_ADDRESS="127.0.0.1",
                SLSKD_SLSK_ADDRESS="soulfind", SLSKD_SLSK_PORT="2242", DOTNET_PROCESSOR_COUNT="3")


@contextmanager
def peer(network, image, version, root, settings):
    args = [arg for name in settings for arg in ("-e", name)]
    with container(network, "--user", f"{os.getuid()}:{os.getgid()}", "--cap-drop=ALL",
                   "--mount", f"type=bind,src={root},dst=/app",
                   "--mount", f"type=bind,src={root}/shared,dst=/app/shared,readonly",
                   *args, image, "./slskd", "--no-version-check", "--no-https",
                   env=dict(os.environ, **settings)) as cid:
        if docker("exec", cid, "./slskd", "--version").split()[0] != version:
            raise RuntimeError("Wrong installed version")
        if docker("inspect", "--format", "{{.Image}}", cid) != docker("image", "inspect", "--format", "{{.Id}}", image):
            raise RuntimeError("Unexpected running image")
        yield api(cid, settings["SLSKD_PASSWORD"])


def exercise(network, root, image, version, upgrade=None):
    root.mkdir()
    sender, receiver = root / "sender", root / "receiver"
    source, target = profile(sender), profile(receiver)
    name = source["SLSKD_SLSK_USERNAME"]
    payload = secrets.token_bytes(SIZE)
    shared = sender / "shared/fixture.bin"
    shared.write_bytes(payload)
    filename = "shared\\fixture.bin"

    original_config = (receiver / "config/slskd.yml").read_bytes()

    def verify(client):
        def completed():
            return [f for user in client("transfers/downloads") for directory in user["directories"]
                    for f in directory["files"] if f["filename"] == filename and "Succeeded" in f["state"]]
        files = wait(completed, "completed transfer")
        copies = list((receiver / "downloads").rglob("fixture.bin"))
        if (len(files) != 1 or files[0]["id"] != transfer_id or len(copies) != 1
                or copies[0].read_bytes() != payload or shared.read_bytes() != payload):
            raise RuntimeError("Transfer identity, count or bytes changed")

    with peer(network, image, version, sender, source), peer(network, image, version, receiver, target) as client:
        wait(lambda: any(d["name"] == "shared" and any(f["filename"] == "fixture.bin" and f["size"] == SIZE
                         for f in d["files"]) for d in client(f"users/{name}/browse")["directories"]), "share")
        queued = client(f"transfers/downloads/{name}", [{"filename": filename, "size": SIZE}])["enqueued"]
        if len(queued) != 1:
            raise RuntimeError("Unexpected queue size")
        transfer_id = queued[0]["id"]
        verify(client)
    if upgrade:
        with peer(network, *upgrade, receiver, target) as restored:
            verify(restored)
    copies = list((receiver / "downloads").rglob("fixture.bin"))
    if (len(copies) != 1 or copies[0].read_bytes() != payload or shared.read_bytes() != payload
            or (receiver / "config/slskd.yml").read_bytes() != original_config):
        raise RuntimeError("Removal changed mounted files")
    return hashlib.sha256(payload).hexdigest()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("manifest", type=Path)
    parser.add_argument("channel", choices=IMAGES)
    parser.add_argument("output", type=Path)
    parser.add_argument("--platform", default="linux/amd64", choices=("linux/amd64", "linux/arm64"))
    args = parser.parse_args()
    if os.getuid() == 0 or args.output.exists() or not args.output.parent.is_dir():
        parser.error("Use a non-root account and a new receipt path")
    manifest = json.loads(args.manifest.read_text())
    version = manifest["tag"].removeprefix("v")
    if (manifest.get("maintainer") != "snapetech-org/slskdN"
            or not re.fullmatch(r"https://github\.com/snapetech-org/slskdN/commit/[a-f0-9]{40}", manifest["source"])
            or manifest["tag"] != "v" + version):
        parser.error("Expected a slskdN release manifest")
    repo = IMAGES[args.channel]
    rows = [r for r in manifest["artifacts"]
            if r["name"] == f"{repo}:{version}" and r.get("platform") == args.platform]
    if len(rows) != 1:
        parser.error("Expected one matching registry and platform")
    row = rows[0]
    previous, pin = row["upgradeFrom"]["version"], row["upgradeFrom"]["pullDigest"]
    for value in (previous, version):
        if not re.fullmatch(r"[0-9]{10}-slskdn\.[0-9]+", value):
            parser.error("Expected stable logical versions")
    if tuple(map(int, re.findall(r"\d+", previous))) >= tuple(map(int, re.findall(r"\d+", version))):
        parser.error("Expected an earlier release")
    digest = row["pullDigest"]
    if digest == pin or not all(re.fullmatch(r"sha256:[0-9a-f]{64}", d) for d in (digest, pin)):
        parser.error("Expected distinct digest pins")
    image = repo + "@" + digest
    old = repo + "@" + pin
    for ref in (image, old):
        info = json.loads(docker("image", "inspect", ref))[0]
        if info["Os"] + "/" + info["Architecture"] != row["platform"]:
            parser.error("Unexpected platform")
    started = datetime.now(timezone.utc)
    with ExitStack() as stack:
        root = Path(stack.enter_context(tempfile.TemporaryDirectory()))
        network = docker("network", "create", "--internal", "slskdn-" + secrets.token_hex(10))
        stack.callback(docker, "network", "rm", network)
        stack.enter_context(container(network, "--network-alias", "soulfind", SERVER))
        fresh = exercise(network, root / "fresh", image, version)
        migrated = exercise(network, root / "upgrade", old, previous, (image, version))
    receipt = dict(project="slskdn", status="passed", source=manifest["source"],
                   verification_depth="container-transfer-upgrade", mounted_files_preserved=True,
                   channel=args.channel, platform=row["platform"], requested_version=version,
                   image=image, previous_image=old, previous_version=previous, server=SERVER,
                   started_at=started.isoformat(), finished_at=datetime.now(timezone.utc).isoformat(),
                   bytes_each=SIZE, fresh_sha256=fresh, upgraded_sha256=migrated,
                   stages=dict(metadata="not-run", build="not-run", install="passed", first_login="passed",
                               transfer="passed", upgrade="passed", uninstall="passed"))
    with args.output.open("x") as output:
        json.dump(receipt, output, indent=2)
        output.write("\n")


if __name__ == "__main__":
    main()
