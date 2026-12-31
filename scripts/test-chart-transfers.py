#!/usr/bin/env python3
"""Test throughput and queue fairness using real offline daemon peers.

Run as a non-root user in a private mount namespace with mount permissions.
The only network interface must be lo, with a local Soulfind on TCP 2242.
See docs/dev/slskdn-handoff.md for the fixture and measurement method.
"""
import argparse
from contextlib import ExitStack
import json
import os
from pathlib import Path
import runpy
import secrets
import socket
import subprocess
import tempfile
import time
from urllib.request import Request

helm = runpy.run_path(str(Path(__file__).with_name("test-helm-runtime.py")))
SIZE = 2 * 1024 * 1024


def stop(process):
    if process.poll() is None:
        process.terminate()
    try:
        process.wait(timeout=15)
    except subprocess.TimeoutExpired:
        process.kill()
        process.wait()
        raise


def peer(stack, chart, sender, speed, *, slot=None, files=None, prepare=None, binary=None):
    root = Path(stack.enter_context(tempfile.TemporaryDirectory()))
    direction = "UPLOAD" if sender else "DOWNLOAD"
    username = "fixture" + secrets.token_hex(6)
    env = helm["environment"](chart, root, f"SLSKD_{direction}_SPEED_LIMIT", str(speed))
    env.update(SLSKD_SLSK_USERNAME=username, SLSKD_SLSK_ADDRESS="127.0.0.1", SLSKD_SLSK_PORT="2242",
               SLSKD_HTTP_PORT="5040" if sender else "5050", SLSKD_HTTPS_PORT="5041" if sender else "5051",
               SLSKD_SLSK_LISTEN_PORT="50400" if sender else "50500")
    if slot is not None:
        env.update(SLSKD_HTTP_PORT=str(5060 + slot * 2), SLSKD_HTTPS_PORT=str(5061 + slot * 2),
                   SLSKD_SLSK_LISTEN_PORT=str(50600 + slot))
    for field in ("APP_DIR", "SHARED_DIR", "DOWNLOADS_DIR", "INCOMPLETE_DIR"):
        path = Path(env["SLSKD_" + field])
        if not path.resolve().is_relative_to(root):
            raise ValueError("Chart path escaped test directory")
        path.mkdir()
    helm["mounted_paths"](stack, root, env)
    if sender:
        for name, size in (files or {"fixture.bin": SIZE}).items():
            (root / "volume-SHARED_DIR" / name).write_bytes(os.urandom(size))
    limits = "" if slot is None else (
        f"transfers:\n  upload:\n    slots: {2 if slot == 1 else 1}\n  download:\n    slots: 2\n"
        "    slots_per_user: 1\n    remote_queue_slots: 1\n")
    (Path(env["SLSKD_APP_DIR"]) / "slskd.yml").write_text(
        "dht:\n  enabled: false\nfeature:\n  dht: false\n  mesh: false\n" + limits)
    if prepare:
        prepare(root, env)
    return root, username, env, launch(stack, env, binary), direction, speed


def launch(stack, env, binary=None):
    command = ["bash", "packaging/docker/slskdn-container-start", "dotnet",
               "src/slskd/bin/Release/net11.0/slskd.dll", "--no-version-check"]
    if binary:
        command = [str(binary), "--no-version-check"]
    proc = subprocess.Popen(command, cwd=binary.parent if binary else helm["ROOT"], env=env, stdout=subprocess.DEVNULL,
                            stderr=subprocess.STDOUT)
    stack.callback(stop, proc)
    return proc


def client(node):
    _, _, env, proc, direction, expected = node
    options = helm["startup"](proc, env)
    if options["global"][direction.lower()]["speedLimit"] != expected:
        raise RuntimeError("Incorrect effective speed limit")
    base = f"http://127.0.0.1:{env['SLSKD_HTTP_PORT']}/api/v0/"
    headers = {"Content-Type": "application/json"}

    def api(path, data=None, method=None):
        payload = None if data is None else json.dumps(data).encode()
        with helm["HTTP"].open(Request(base + path, payload, headers, method=method), timeout=10) as response:
            return None if response.status == 204 else json.load(response)

    token = api("session", {"username": "slskd", "password": env["SLSKD_PASSWORD"]})["token"]
    headers["Authorization"] = "Bearer " + token
    for _ in range(80):
        if api("server").get("isLoggedIn"):
            break
        time.sleep(0.25)
    else:
        raise RuntimeError("Peer did not log in")
    listeners = subprocess.check_output(["ss", "-Hlnpt"], text=True).splitlines()
    if not any(f"pid={proc.pid}," in row and row.split()[3].endswith(":" + env["SLSKD_SLSK_LISTEN_PORT"])
               for row in listeners):
        raise RuntimeError("Missing peer listener")
    if int(env["SLSKD_SLSK_LISTEN_PORT"]) >= 50600:
        download = options["global"]["download"]
        if (download["slots"], download["slotsPerUser"], download["remoteQueueSlots"]) != (2, 1, 1):
            raise RuntimeError("Unexpected per-user or remote queue limits")
    return api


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


def transfer(chart, upload, download, *, binary=None, upgrade_to=None):
    with ExitStack() as stack:
        sender = peer(stack, chart, True, upload, binary=binary)
        receiver = peer(stack, chart, False, download, binary=binary)
        client(sender)
        api = client(receiver)
        if binary:
            for node in (sender, receiver):
                check_runtime(node[3], binary)
        for _ in range(20):
            listing = api("users/" + sender[1] + "/browse")
            if any(d["name"] == "shared" and any(
                    f["filename"] == "fixture.bin" and f["size"] == SIZE for f in d["files"])
                   for d in listing["directories"]):
                break
            time.sleep(0.25)
        else:
            raise RuntimeError("Read-only fixture was not advertised")
        filename = "shared\\fixture.bin"
        started = time.monotonic()
        result = api("transfers/downloads/" + sender[1], [{"filename": filename, "size": SIZE}])
        if len(result["enqueued"]) != 1:
            raise RuntimeError("Expected exactly one download")
        for _ in range(180):
            matches = list((receiver[0] / "volume-DOWNLOADS_DIR").rglob("fixture.bin"))
            if matches and matches[0].stat().st_size == SIZE:
                break
            time.sleep(0.1)
        else:
            raise RuntimeError("Timed out waiting for download")
        elapsed = time.monotonic() - started
        if len(matches) != 1 or matches[0].read_bytes() != (sender[0] / "volume-SHARED_DIR/fixture.bin").read_bytes():
            raise RuntimeError("Wrong or duplicate output")
        if upgrade_to:
            stop(receiver[3])
            restarted = launch(stack, receiver[2], upgrade_to)
            restored = client((*receiver[:3], restarted, *receiver[4:]))
            check_runtime(restarted, upgrade_to)

            def restored_files():
                return [f for user in restored("transfers/downloads") for folder in user["directories"]
                        for f in folder["files"] if f["filename"] == filename]

            history = wait_for(restored_files, "upgraded download history")
            if (len(history) != 1 or "Succeeded" not in history[0]["state"]
                    or history[0]["id"] != result["enqueued"][0]["id"]
                    or matches[0].read_bytes() != (sender[0] / "volume-SHARED_DIR/fixture.bin").read_bytes()):
                raise RuntimeError("Upgrade changed completed transfer or bytes")
            print("Upgrade retained login, download ID, status and contents", flush=True)
        rate = SIZE / 1024 / elapsed
        limit = min(upload, download)
        print(f"{chart} upload={upload} download={download} observed={rate:.1f} KiB/s", flush=True)
        # Include queue setup, file moves and the token bucket's initial burst.
        if not binary and not 0.65 * limit <= rate <= 1.15 * limit:
            raise AssertionError("Observed rate outside the loopback test window")
        return rate


def wait_for(probe, description, seconds=30):
    deadline = time.monotonic() + seconds
    while time.monotonic() < deadline:
        value = probe()
        if value:
            return value
        time.sleep(0.2)
    raise TimeoutError(description)


def fairness(chart):
    with ExitStack() as stack:
        slow = peer(stack, chart, True, 128, slot=0, files={"hold.bin": SIZE * 4, "slow.bin": SIZE // 4})
        fast = peer(stack, chart, True, 512, slot=1, files={"one.bin": SIZE, "two.bin": SIZE})
        blocker = peer(stack, chart, False, 2048, slot=2)
        receiver = peer(stack, chart, False, 2048, slot=3)
        client(slow)
        client(fast)
        hold = client(blocker)
        api = client(receiver)

        def enqueue(connection, source, name):
            size = (source[0] / "volume-SHARED_DIR" / name).stat().st_size
            return connection("transfers/downloads/" + source[1],
                              [{"filename": "shared\\" + name, "size": size}])["enqueued"][0]["id"]

        def files(connection):
            return [f for u in connection("transfers/downloads") for d in u["directories"] for f in d["files"]]

        previous = {}

        def observe(connection, identifier, state):
            for f in files(connection):
                if previous.get(f["id"]) != f["state"]:
                    previous[f["id"]] = f["state"]
                    print(f["filename"], f["state"], flush=True)
                if f["id"] == identifier and state in f["state"]:
                    return f

        hold_id = enqueue(hold, slow, "hold.bin")
        wait_for(lambda: observe(hold, hold_id, "InProgress"), "blocker")
        slow_id = enqueue(api, slow, "slow.bin")
        wait_for(lambda: observe(api, slow_id, "Remotely"), "remote queue")
        first = enqueue(api, fast, "one.bin")
        second = enqueue(api, fast, "two.bin")
        wait_for(lambda: observe(api, first, "InProgress"), "fast peer")
        wait_for(lambda: (observe(api, first, "InProgress") or {}).get("bytesTransferred"), "progress")
        if not observe(api, slow_id, "Remotely") or not observe(api, second, "Queued, Locally"):
            raise RuntimeError("Expected slow queue and one active fast slot")
        api(f"transfers/downloads/{fast[1]}/{first}", method="DELETE")
        wait_for(lambda: observe(api, first, "Cancelled"), "cancel")
        wait_for(lambda: observe(api, second, "Succeeded"), "slot reuse")
        # Cancelling an active connection can start the uploader's 30 s peer cooldown.
        # Leave the remote request queued for that window and keep sampling it.
        deadline = time.monotonic() + 32
        while time.monotonic() < deadline:
            if not observe(api, slow_id, "Remotely"):
                raise RuntimeError("Remote queue lost before the held upload was released")
            time.sleep(1)
        retry = enqueue(api, fast, "one.bin")
        wait_for(lambda: observe(api, retry, "Succeeded"), "retry")
        hold(f"transfers/downloads/{slow[1]}/{hold_id}", method="DELETE")
        wait_for(lambda: observe(api, slow_id, "Succeeded"), "slow peer recovery")
        stop(receiver[3])
        restarted = launch(stack, receiver[2])
        api = client((*receiver[:3], restarted, *receiver[4:]))
        wait_for(lambda: len(files(api)) >= 3, "restored history")
        outputs = [p for p in (receiver[0] / "volume-DOWNLOADS_DIR").rglob("*")
                   if p.is_file() and p.name != "probe"]
        if sorted(p.name for p in outputs) != ["one.bin", "slow.bin", "two.bin"]:
            raise RuntimeError("Duplicate or missing completed files")
        for source, name in ((fast, "one.bin"), (fast, "two.bin"), (slow, "slow.bin")):
            matches = list((receiver[0] / "volume-DOWNLOADS_DIR").rglob(name))
            if len(matches) != 1 or matches[0].read_bytes() != (source[0] / "volume-SHARED_DIR" / name).read_bytes():
                raise RuntimeError("Bad restart contents")
            if sum(f["filename"].endswith(name) and "Succeeded" in f["state"] for f in files(api)) != 1:
                raise RuntimeError("Expected one success per file after restart")
        print("PASS queue, progress, cancellation, retry, slot recovery and restart")


if __name__ == "__main__":
    if os.getuid() == 0 or socket.if_nameindex() != [(1, "lo")]:
        raise SystemExit("Use an unprivileged loopback-only namespace")
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--chart", choices=helm["CHARTS"])
    parser.add_argument("--queue", action="store_true")
    args = parser.parse_args()
    if args.queue:
        fairness(args.chart or helm["CHARTS"][0])
        raise SystemExit(0)
    for chart in [args.chart] if args.chart else helm["CHARTS"]:
        for sender_limited in (True, False):
            rates = [transfer(chart, limit, 2048) if sender_limited else transfer(chart, 2048, limit)
                     for limit in (256, 512)]
            if rates[1] < rates[0] * 1.5:
                raise AssertionError("Doubling the active limit did not increase throughput sufficiently")
