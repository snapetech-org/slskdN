#!/usr/bin/env python3
"""Exercise DHT policy transitions against a synthetic routing table in a private netns.

Build slskd in Release, install tcpdump and iproute2, then run
python3 scripts/test-dht-egress.py.
Only packet counts are retained. A separate browser journey tests transfers.
"""
from collections import Counter
from contextlib import ExitStack
import json
import os
from pathlib import Path
import re
import secrets
import selectors
import signal
import socket
import struct
import subprocess
import sys
import tempfile
import time
from urllib.request import ProxyHandler, Request, build_opener

ROOT = Path(__file__).resolve().parents[1]
DLL = ROOT / "src/slskd/bin/Release/net11.0/slskd.dll"
PORT = 49001


def routers(stack, selector):
    nodes = bytearray()
    for i in range(12):
        host = f"198.18.0.{i + 1}"
        sock = stack.enter_context(socket.socket(socket.AF_INET, socket.SOCK_DGRAM))
        sock.bind((host, PORT))
        node = bytes([i * 21 + 1]) * 20
        selector.register(sock, selectors.EVENT_READ, node)
        if i:
            nodes.extend(node + socket.inet_aton(host) + struct.pack("!H", PORT))
    return bytes(nodes)


def respond(key, nodes, counts):
    data, addr = key.fileobj.recvfrom(4096)
    query = re.search(rb"1:q[0-9]+:([a-z_]+)1:t([0-9]+):", data)
    if not query:
        raise RuntimeError("Unexpected traffic to fixture router")
    method = query[1].decode()
    tid = data[query.end():query.end() + int(query[2])]
    counts[method] += 1
    response = b"d1:rd2:id20:" + key.data
    if method in ("find_node", "get_peers"):
        response += b"5:nodes%d:" % len(nodes) + nodes
    if method == "get_peers":
        response += b"5:token4:test"
    key.fileobj.sendto(response + b"e1:t%d:" % len(tid) + tid + b"1:y1:re", addr)


def exercise(app, selector, nodes, mode):
    enabled = mode != "off"
    lan = mode in ("lan", "installer")
    config = {
        "feature": {"mesh": True, "dht": True},
        "dht": {"enabled": enabled, "lan_only": lan, "enable_stun": False,
                "bootstrap_routers": [f"198.18.0.1:{PORT}"],
                "announce_interval_seconds": 10, "discovery_interval_seconds": 10},
    }
    if mode == "installer":
        # Render the actual first-launch configuration without installing anything.
        subprocess.run(["bash", "-ec", """
            source packaging/linux/install-from-release.sh
            CONFIG_FILE="$1/slskd.yml"
            DATA_DIR="$1"
            USER="$(id -un)"
            main --preview --skip-public-dht >/dev/null
            write_default_config >/dev/null
        """, "_", app], cwd=ROOT, check=True, env={"PATH": os.environ["PATH"]})
    else:
        (app / "slskd.yml").write_text(json.dumps(config))
    env = {k: v for k, v in os.environ.items() if not k.startswith(("SLSKD_", "SLSKDN_"))}
    env.update(SLSKD_APP_DIR=str(app), SLSKD_PASSWORD=secrets.token_hex(24))
    counts = Counter()
    # Count bencoded UDP dictionaries on every port, including any fallback
    # destination. All routes in this isolated namespace terminate on loopback.
    packet_filter = "udp and ((ip and udp[8] = 100) or (ip6 and ip6[48] = 100))"
    with tempfile.TemporaryFile() as stats:
        sniffer = subprocess.Popen(["tcpdump", "-i", "lo", "-p", "-n", "-l", "-Q", "in",
                                    packet_filter], stdout=stats, stderr=subprocess.PIPE,
                                   text=True, env=dict(os.environ, LC_ALL="C"))
        try:
            line = sniffer.stderr.readline()
            if "verbose output suppressed" in line:
                line = sniffer.stderr.readline()
            if "listening on lo" not in line:
                raise RuntimeError("Cannot count loopback UDP packets")
            proc = subprocess.Popen(["dotnet", str(DLL), "--no-connect", "--no-https",
                                     "--no-version-check", "--no-share-scan", "--http-address", "127.0.0.1"],
                                    cwd=ROOT, env=env, stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT)
            try:
                start = time.monotonic()
                while time.monotonic() - start < 45:
                    if proc.poll() is not None:
                        raise RuntimeError("Daemon stopped unexpectedly")
                    for key, _ in selector.select(0.2):
                        respond(key, nodes, counts)
                http = build_opener(ProxyHandler({}))
                api = "http://127.0.0.1:5030/api/v0/"
                body = json.dumps({"username": "slskd", "password": env["SLSKD_PASSWORD"]}).encode()
                login = Request(api + "session", body, {"Content-Type": "application/json"})
                with http.open(login, timeout=5) as response:
                    token = json.load(response)["token"]
                status = Request(api + "dht/status", headers={"Authorization": "Bearer " + token})
                with http.open(status, timeout=5) as response:
                    policy = json.load(response)
                if policy["isEnabled"] != enabled or policy["lanOnly"] != lan:
                    raise RuntimeError("Running policy differs from requested policy")
            finally:
                proc.terminate()
                try:
                    proc.wait(20)
                except subprocess.TimeoutExpired:
                    proc.kill()
                    proc.wait()
                    raise
            time.sleep(1)
        finally:
            sniffer.send_signal(signal.SIGINT)
            _, summary = sniffer.communicate(timeout=10)
        if sniffer.returncode or "0 packets dropped by kernel" not in summary.splitlines():
            raise RuntimeError("Incomplete counter observation")
        stats.seek(0)
        packets = sum(bool(line.strip()) for line in stats)
    print(mode, "UDP dictionaries", packets, "queries", dict(counts), flush=True)
    if mode == "public":
        if not (counts["get_peers"] and counts["announce_peer"] and packets >= sum(counts.values())):
            raise RuntimeError("Missing public-mode positive control")
    elif counts or packets:
        raise RuntimeError("DHT traffic observed in restricted mode")


def main():
    namespace = os.readlink("/proc/self/ns/net")
    if len(sys.argv) == 1:
        os.execvp("unshare", ["unshare", "-Urn", sys.executable, __file__, namespace])
    if socket.if_nameindex() != [(1, "lo")] or namespace == sys.argv[1]:
        raise RuntimeError("Run in a fresh loopback-only network namespace")
    subprocess.run(["ip", "link", "set", "lo", "up"], check=True)
    for family in ("-4", "-6"):
        subprocess.run(["ip", family, "route", "add", "local", "default", "dev", "lo", "table", "local"], check=True)
    with ExitStack() as stack:
        app = Path(stack.enter_context(tempfile.TemporaryDirectory()))
        selector = stack.enter_context(selectors.DefaultSelector())
        nodes = routers(stack, selector)
        with tempfile.TemporaryDirectory() as fresh:
            exercise(Path(fresh), selector, nodes, "installer")
        for mode in ("public", "lan", "off", "public"):
            exercise(app, selector, nodes, mode)


if __name__ == "__main__":
    main()
