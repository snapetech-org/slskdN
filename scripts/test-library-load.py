#!/usr/bin/env python3
"""Measure a cold share scan, idle API and active WAV transfer with offline peers."""
import argparse
from contextlib import ExitStack
import hashlib
import json
import math
import os
from pathlib import Path
import runpy
import socket
import tempfile
import time
import wave

import psutil

peers = runpy.run_path(str(Path(__file__).with_name("test-chart-transfers.py")))
FEATURES = "Dht Mesh Streaming CollectionsSharing MeshParallelSearch MeshPublishAvailability IdentityFriends Solid Pods SocialFederation MultiSourceDownloads".split()
# Generous failure bounds for a four-processor Linux Release fixture, not user SLAs.
LIMITS = dict(peakMiB=1536, cpuSeconds=90, sockets=256, apiP95ms=1000, scanSeconds=120)


def fingerprint(root):
    digest = hashlib.sha256()
    for item in sorted(root.rglob("*")):
        digest.update(str(item.relative_to(root)).encode())
        digest.update(item.stat().st_mode.to_bytes(4, "little"))
        if item.is_file():
            digest.update(hashlib.sha256(item.read_bytes()).digest())
    return digest.digest()


def run(count, enabled, browser_output=None):
    timings = {}
    chart = peers["helm"]["CHARTS"][0]

    def prepare(root, env):
        library = root / "volume-SHARED_DIR"
        for i in range(count):
            folder = library / str(i // 200)
            if i % 200 == 0:
                folder.mkdir()
            (folder / f"{i}.txt").write_text("fixture")
        with wave.open(str(library / "track.wav"), "wb") as track:
            track.setparams((1, 2, 44100, 0, "NONE", "not compressed"))
            track.writeframes(bytes(2 * 1024 * 1024))
        config = Path(env["SLSKD_APP_DIR"]) / "slskd.yml"
        config.write_text(json.dumps({"dht": {"enabled": enabled, "lan_only": True, "bootstrap_routers": []},
                                      "feature": {k: enabled for k in FEATURES}}))
        timings["before"] = fingerprint(library)
        timings["start"] = time.monotonic()

    with ExitStack() as stack:
        receiver = peers["peer"](stack, chart, False, 2048)
        download = peers["client"](receiver)
        sender = peers["peer"](stack, chart, True, 384, files={"track.wav": 0}, prepare=prepare)
        proc = psutil.Process(sender[3].pid)
        host = peers["client"](sender)
        boot = time.monotonic() - timings["start"]
        times = {"idle": [], "active": []}
        sockets = 0

        def sample(phase):
            nonlocal sockets
            start = time.monotonic()
            shares = host("application")["shares"]
            if phase:
                times[phase].append((time.monotonic() - start) * 1000)
            sockets = max(sockets, len(proc.net_connections(kind="inet")))
            if shares.get("faulted"):
                raise RuntimeError("Share scan fault")
            return shares["ready"] and not shares["scanning"] and shares["files"] == count + 2

        peers["wait_for"](lambda: sample(None), "scan did not converge", 120)
        scanned = time.monotonic() - timings["start"]
        for _ in range(20):
            sample("idle")
            time.sleep(0.1)
        library = sender[0] / "volume-SHARED_DIR"
        source = library / "track.wav"
        request = [{"filename": "shared\\track.wav", "size": source.stat().st_size}]
        download("transfers/downloads/" + sender[1], request)
        out = receiver[0] / "volume-DOWNLOADS_DIR"
        start = time.monotonic()
        while time.monotonic() - start < 30:
            sample("active")
            if browser_output:
                # Export only numeric progress from this isolated, single-file fixture.
                for peer in download("transfers/downloads"):
                    for directory in peer["directories"]:
                        for item in directory["files"]:
                            snapshot = dict(backgroundFiles=count, optional=enabled,
                                            bytesTransferred=item.get("bytesTransferred") or 0,
                                            size=source.stat().st_size)
                            with tempfile.NamedTemporaryFile(mode="w", dir=browser_output.parent,
                                                             delete=False) as pending:
                                json.dump(snapshot, pending)
                            os.replace(pending.name, browser_output)
            matches = list(out.rglob("track.wav"))
            if len(matches) == 1 and matches[0].read_bytes() == source.read_bytes():
                break
            time.sleep(0.1)
        else:
            raise TimeoutError("Missing, incomplete or duplicate WAV")
        duration = time.monotonic() - start
        status = Path(f"/proc/{proc.pid}/status").read_text().splitlines()
        peak = int(next(line for line in status if line.startswith("VmHWM:")).split()[1]) / 1024
        p95 = {key: sorted(v)[math.ceil(len(v) * 0.95) - 1] for key, v in times.items()}
        metrics = dict(peakMiB=peak, cpuSeconds=sum(proc.cpu_times()[:2]), sockets=sockets,
                       apiP95ms=max(p95.values()), scanSeconds=scanned)
        if fingerprint(library) != timings["before"]:
            raise RuntimeError("Read-only library changed")
        print(json.dumps(dict(backgroundFiles=count, optional=enabled, boot=boot, waveSeconds=duration,
                              latencyMs=p95, samples={k: len(v) for k, v in times.items()}, **metrics)), flush=True)
        for key, limit in LIMITS.items():
            if metrics[key] > limit:
                raise RuntimeError(f"{key} exceeded the test budget")


if __name__ == "__main__":
    if os.getuid() == 0 or socket.if_nameindex() != [(1, "lo")]:
        raise SystemExit("Use the offline chart transfer namespace")
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--features", choices=("off", "on"), required=True)
    parser.add_argument("--browser-output", type=Path,
                        help="Write synthetic WAV progress to a dedicated fixture JSON file")
    args = parser.parse_args()
    for size in (0, 2000, 50000):
        run(size, args.features == "on", args.browser_output)
