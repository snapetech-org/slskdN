#!/usr/bin/env python3
"""Exercise chart Services inside the private topology created by test-peer-service.sh."""
from pathlib import Path
import hashlib
import json
import os
import runpy
import secrets
import socket
import struct
import subprocess
import sys
import tempfile
import time

import yaml

HELM = runpy.run_path(str(Path(__file__).with_name("test-helm-runtime.py")))
PUBLIC = "198.51.100.1"
SERVER = "198.51.100.2"
BACKEND = "10.42.0.20"


def word(n):
    return struct.pack("<I", n)


def field(value):
    return word(len(value)) + value


def receive(sock, expected):
    for _ in range(100):
        length = int.from_bytes(sock.recv(4, socket.MSG_WAITALL), "little")
        if not 4 <= length <= 1048576:
            raise ValueError("Invalid local server frame")
        data = sock.recv(length, socket.MSG_WAITALL)
        if data[:4] == word(expected):
            return data[4:]
    raise RuntimeError("Missing local server response")


def probe(username, tcp, udp):
    # Ask the private server what a second peer actually sees.
    with socket.create_connection((SERVER, 2242), timeout=4) as server:
        user = secrets.token_hex(8).encode()
        password = secrets.token_hex(16).encode()
        # codeql[py/weak-sensitive-data-hashing] Soulseek mandates MD5 for this handshake; both credentials are random and fixture-local.
        check = hashlib.md5(user + password, usedforsecurity=False).hexdigest().encode()
        server.sendall(field(word(1) + field(user) + field(password) + word(160) + field(check) + word(1)))
        if receive(server, 1)[:1] != b"\x01":
            raise RuntimeError("Fixture login failed")
        for _ in range(30):
            server.sendall(field(word(3) + field(username.encode())))
            record = receive(server, 3)
            prefix = field(username.encode())
            if not record.startswith(prefix):
                raise RuntimeError("Unexpected peer identity")
            payload = record[len(prefix):]
            advertised = (socket.inet_ntoa(payload[:4][::-1]), int.from_bytes(payload[4:8], "little"))
            if advertised[1]:
                break
            time.sleep(.5)
        print("advertised", advertised, flush=True)
        if advertised != (PUBLIC, tcp):
            raise RuntimeError("Wrong advertised peer endpoint")
    with socket.create_connection(advertised, timeout=4) as peer:
        print("TCP connected", peer.getpeername(), flush=True)
    with socket.socket(socket.AF_INET, socket.SOCK_DGRAM) as peer:
        peer.settimeout(1)
        query = b"d1:ad2:id20:" + secrets.token_bytes(20) + b"e1:q4:ping1:t4:TEST1:y1:qe"
        for attempt in range(12):
            peer.sendto(query, (PUBLIC, udp))
            try:
                response, address = peer.recvfrom(2048)
                break
            except TimeoutError:
                if attempt == 11:
                    raise
        if address != (PUBLIC, udp) or b"1:t4:TEST" not in response or b"1:y1:r" not in response:
            raise RuntimeError("Unmatched DHT response")
        print("UDP DHT reply", address)


def kube(*args, doc=None):
    return subprocess.check_output(["k3s", "kubectl", *args], input=json.dumps(doc).encode() if doc else None)


def exercise(chart, router, client, pod_pid, port, udp):
    with tempfile.TemporaryDirectory() as folder:
        root = Path(folder)
        username = "fixture" + secrets.token_hex(8)
        docs = list(yaml.safe_load_all(subprocess.check_output([
            "helm", "template", "fixture", chart, "--set", "webUiPassword.secretName=fixture-web",
            "--set", "soulseekPassword.secretName=fixture-soulseek",
            "--set-string", f"env.SLSKD_SLSK_LISTEN_PORT={port}", "--set", f"service.soulseek.port={port}",
            "--set", f"service.dht.port={udp}"])))
        svc = next(d for d in docs if d and d["kind"] == "Service")
        pod = next(d for d in docs if d and d["kind"] == "Deployment")["spec"]["template"]
        if not svc["spec"]["selector"].items() <= pod["metadata"]["labels"].items():
            raise RuntimeError("Selector mismatch")
        ports = {p["name"]: p for p in pod["spec"]["containers"][0]["ports"]}
        name = svc["metadata"]["name"]
        peers = {p["name"]: p for p in svc["spec"]["ports"] if p["name"] in ("soulseek", "dht")}
        endpoints = []
        for key, protocol in [("soulseek", "TCP"), ("dht", "UDP")]:
            p = peers[key]
            target = ports[p["targetPort"]]
            if p["protocol"] != protocol or target["protocol"] != protocol or p["port"] != target["containerPort"]:
                raise RuntimeError("Service and container ports differ")
            endpoints.append(dict(name=key, protocol=protocol, port=target["containerPort"]))
        env = HELM["environment"](chart, root, "SLSKD_SLSK_LISTEN_PORT", str(port))
        env.update(SLSKD_SLSK_USERNAME=username, SLSKD_SLSK_ADDRESS=SERVER, SLSKD_SLSK_PORT="2242")
        for key in ("APP_DIR", "DOWNLOADS_DIR", "INCOMPLETE_DIR", "SHARED_DIR"):
            path = Path(env["SLSKD_" + key])
            if not path.resolve().is_relative_to(root):
                raise ValueError("Unexpected fixture path")
            path.mkdir()
        (Path(env["SLSKD_APP_DIR"]) / "slskd.yml").write_text(
            f"dht:\n  dht_port: {udp}\n  enabled: true\n  enable_stun: false\n  bootstrap_routers: ['198.51.100.2:6881']\n"
            "feature:\n  dht: true\n  mesh: true\n")
        print("Testing", chart, flush=True)
        live = json.loads(kube("create", "-f", "-", "-o", "json", doc=svc))
        vip = live["spec"]["clusterIP"]
        rules = []
        try:
            kube("create", "-f", "-", doc={
                "apiVersion": "discovery.k8s.io/v1", "kind": "EndpointSlice", "addressType": "IPv4",
                "metadata": {"name": name, "labels": {"kubernetes.io/service-name": name,
                                                       "endpointslice.kubernetes.io/managed-by": "fixture"}},
                "ports": endpoints, "endpoints": [{"addresses": [BACKEND], "conditions": {"ready": True}}]})
            # Wait for kube-proxy to program both the Service and the backend.
            for _ in range(90):
                nat = subprocess.check_output(["iptables", "-t", "nat", "-S"], text=True)
                if all(f"--to-destination {BACKEND}:{p['port']}" in nat and
                       any(vip + "/32" in line and f"-p {p['protocol'].lower()} " in line
                           and f"--dport {p['port']} " in line for line in nat.splitlines())
                       for p in endpoints):
                    break
                time.sleep(.5)
            else:
                raise RuntimeError("Proxy failed to program peer routes")
            for p in endpoints:
                cmd = ["nsenter", "-t", router, "-n", "iptables", "-t", "nat"]
                args = ["PREROUTING", "-i", "wan", "-d", PUBLIC, "-p", p["protocol"].lower(),
                        "--dport", str(p["port"]), "-j", "DNAT", "--to-destination", vip]
                subprocess.run(cmd + ["-A"] + args, check=True)
                rules.append(cmd + ["-D"] + args)
            prefix = ["nsenter", "-t", pod_pid, "-n"]
            proc = subprocess.Popen(prefix + ["dotnet", "src/slskd/bin/Release/net11.0/slskd.dll", "--no-version-check",
                                     "--no-share-scan"], env=env, stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT)
            try:
                for _ in range(80):
                    sockets = subprocess.check_output(prefix + ["ss", "-Hlnptu"], text=True)
                    if all(any(line.startswith(p["protocol"].lower()) and f":{p['port']} " in line
                               and f"pid={proc.pid}," in line for line in sockets.splitlines()) for p in endpoints):
                        break
                    if proc.poll() is not None:
                        raise RuntimeError("Daemon exited before binding")
                    time.sleep(.25)
                else:
                    raise RuntimeError("Missing daemon socket")

                print("Service", vip, endpoints, flush=True)
                subprocess.run(["nsenter", "-t", client, "-n", sys.executable, "-B", __file__, "probe",
                                username, str(port), str(peers["dht"]["port"])], check=True)
            finally:
                proc.terminate()
                proc.wait(20)
        finally:
            for rule in rules:
                subprocess.run(rule, check=True)
            kube("delete", "endpointslice", name, "--ignore-not-found")
            kube("delete", "service", name)


if __name__ == "__main__":
    if (os.geteuid() != 0 or Path("/proc/self/uid_map").read_text().split()[-1] != "1"
            or os.environ.get("KUBECONFIG") != os.environ.get("TMPDIR", "") + "/config"
            or Path("/proc/1/comm").read_text().strip() != "bash"):
        raise RuntimeError("Use the isolated test wrapper")
    if sys.argv[1] == "probe":
        probe(sys.argv[2], int(sys.argv[3]), int(sys.argv[4]))
    else:
        for chart in HELM["CHARTS"]:
            exercise(chart, sys.argv[1], sys.argv[2], sys.argv[3], 50300, 50300)
            exercise(chart, sys.argv[1], sys.argv[2], sys.argv[3], 2247, 50444)
