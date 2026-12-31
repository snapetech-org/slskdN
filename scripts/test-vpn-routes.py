#!/usr/bin/env python3
"""Exercise the Linux agent in a fresh, disposable network and mount namespace."""
from contextlib import closing
import os
from pathlib import Path
import socket
import struct
import subprocess
import sys
import tempfile


def command(*args):
    subprocess.run(args, check=True, timeout=30)


def agent(action, expected=0):
    dll = Path(__file__).resolve().parents[1] / "src/slskdN.VpnAgent/bin/Release/net11.0/slskdN-vpn-agent.dll"
    env = {k: v for k, v in os.environ.items() if not k.startswith(("SLSKD_", "SLSKDN_", "PF_"))}
    env.update(SLSKDN_SERVICE_UID="0", SLSKDN_SERVICE_USER="root", SLSKDN_VPN_IFACE="tunnel",
               SLSKDN_VPN_TUNNEL_TYPE="external", SLSKDN_VPN_TABLE="51820")
    proc = subprocess.run(["dotnet", dll, action], env=env, capture_output=True, text=True, timeout=30)
    if proc.returncode != expected:
        raise RuntimeError(proc.stdout + proc.stderr)
    return proc.stdout


def probe(destination, port, expected):
    family = socket.AF_INET6 if ":" in destination else socket.AF_INET
    payload = os.urandom(12)
    if port == 53:
        payload = struct.pack("!6H", 10, 256, 1, 0, 0, 0) + b"\x07fixture\x04test\x00\x00\x01\x00\x01"
    with closing(socket.socket(socket.AF_PACKET, socket.SOCK_RAW, socket.htons(3))) as packets, \
            closing(socket.socket(family, socket.SOCK_DGRAM)) as sender:
        packets.settimeout(1)
        try:
            sender.sendto(payload, (destination, port))
        except OSError as exc:
            if expected != "blocked" or exc.errno != 22:  # Linux IPv4 blackhole
                raise
            return
        while True:
            packet, info = packets.recvfrom(4096)
            if info[2] == socket.PACKET_OUTGOING and packet.endswith(payload):
                if info[0] != expected:
                    raise RuntimeError(f"Unexpected device {info[0]} for {destination}")
                return


def check(stage, v4, v6, degraded):
    status = agent("route-status", int(degraded))
    if ("DEGRADED" in status) != degraded or "Resolver first hop via uplink" not in status:
        raise RuntimeError(status)
    probe("198.51.100.42", 49001, v4)
    probe("2001:db8:42::1", 49001, v6)
    probe("192.0.2.53", 53, "uplink")
    print(stage, v4, v6, "DNS uplink", "degraded" if degraded else "passed", flush=True)


def main():
    namespaces = [os.readlink(f"/proc/self/ns/{kind}") for kind in ("mnt", "net")]
    if len(sys.argv) == 1:
        os.execvp("unshare", ["unshare", "-Urnm", sys.executable, __file__, *namespaces])
    if (len(sys.argv) != 3 or any(a == b for a, b in zip(namespaces, sys.argv[1:]))
            or socket.if_nameindex() != [(1, "lo")]):
        raise RuntimeError("Expected fresh mount and network namespaces")
    command("ip", "link", "set", "lo", "up")
    with tempfile.NamedTemporaryFile(mode="w") as config:
        config.write("nameserver 192.0.2.53\n")
        config.flush()
        command("mount", "--bind", config.name, "/etc/resolv.conf")
        for i, name in enumerate(("uplink", "tunnel"), 1):
            command("ip", "link", "add", name, "type", "dummy")
            command("ip", "link", "set", name, "up")
            command("ip", "addr", "add", f"192.0.2.{i}/32", "dev", name)
            command("ip", "-6", "addr", "add", f"2001:db8::{i}/128", "dev", name, "nodad")
        command("ip", "route", "add", "default", "dev", "uplink")
        command("ip", "-6", "route", "add", "default", "dev", "uplink")
        check("startup", "uplink", "uplink", True)
        agent("split")
        check("IPv4-only", "tunnel", "uplink", True)
        command("ip", "-6", "route", "replace", "default", "dev", "tunnel")
        check("dual-stack", "tunnel", "tunnel", False)
        command("ip", "rule", "add", "pref", "100", "lookup", "main")
        check("override", "uplink", "tunnel", True)
        command("ip", "rule", "del", "pref", "100")
        command("ip", "route", "del", "default", "dev", "tunnel", "table", "51820")
        check("lost-default", "blocked", "tunnel", True)
        agent("split")
        check("recovery", "tunnel", "tunnel", False)
        command("ip", "link", "set", "tunnel", "down")
        command("ip", "-6", "route", "replace", "default", "dev", "uplink")
        check("link-down", "blocked", "uplink", True)
        command("ip", "link", "set", "tunnel", "up")
        command("ip", "-6", "addr", "replace", "2001:db8::2/128", "dev", "tunnel", "nodad")
        command("ip", "-6", "route", "replace", "default", "dev", "tunnel")
        agent("split")
        check("reconnected", "tunnel", "tunnel", False)


if __name__ == "__main__":
    main()
