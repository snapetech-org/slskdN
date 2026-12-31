"""Verify known-peer transfers and STUN separately in the offline chart fixture."""
from contextlib import ExitStack
import os
from pathlib import Path
import runpy
import socket
import subprocess
import sys
import tempfile
import time

peers = runpy.run_path(str(Path(__file__).with_name("test-chart-transfers.py")))


def prepare(root, env):
    sender = env["SLSKD_HTTP_PORT"] == "5040"
    port = 49005 if sender else 49006
    (Path(env["SLSKD_APP_DIR"]) / "slskd.yml").write_text(f"""
feature:
  Mesh: true
  Dht: true
dht:
  enabled: true
  lan_only: true
  dht_port: {port}
  enable_stun: {str(sender).lower()}
mesh:
  enable_stun: {str(not sender).lower()}
  transport:
    enable_direct: {str(sender).lower()}
    tor:
      enabled: {str(not sender).lower()}
    i2p:
      enabled: {str(not sender).lower()}
""")


def verify(api, stun, listener):
    stats = api("network/stats")
    policy = stats["meshPolicy"]
    dht = stats["dht"]
    print(policy, dht["isEnabled"], dht["lanOnly"], dht["isDhtRunning"], flush=True)
    if not dht["isEnabled"] or not dht["lanOnly"] or dht["isDhtRunning"]:
        raise RuntimeError("Public discovery was not disabled")
    if (policy["stun"], policy["direct"], policy["tor"], policy["i2P"]) != (stun, not stun, stun, stun):
        raise RuntimeError("Unexpected transport policy")
    if not policy["overlay"] or not policy["quic"] or type(policy["quicSupported"]) is not bool:
        raise RuntimeError("Missing overlay policy or runtime support")
    api("mesh/nat/detect", {})
    try:
        packet = listener.recv(1024)
    except TimeoutError:
        packet = b""
    if packet.startswith(bytes.fromhex("000100002112a442")) != stun:
        raise RuntimeError("Unexpected STUN traffic")


def main():
    mount = os.readlink("/proc/self/ns/mnt")
    if len(sys.argv) == 1:
        os.execvp("unshare", ["unshare", "-m", sys.executable, "-B", __file__, mount])
    if (len(sys.argv) != 2 or mount == sys.argv[1] or os.geteuid() == 0 or
            {name for _, name in socket.if_nameindex()} != {"lo"}):
        raise RuntimeError("Run only in an isolated mount and network namespace")
    with ExitStack() as stack:
        hosts = stack.enter_context(tempfile.NamedTemporaryFile(mode="w"))
        hosts.write("127.0.0.1 localhost stun.l.google.com stun1.l.google.com\n")
        hosts.flush()
        subprocess.run(["mount", "--bind", hosts.name, "/etc/hosts"], check=True)
        stack.callback(subprocess.run, ["umount", "/etc/hosts"], check=True)
        listener = stack.enter_context(socket.socket(socket.AF_INET, socket.SOCK_DGRAM))
        listener.bind(("127.0.0.1", 19302))
        listener.settimeout(1)
        chart = peers["helm"]["CHARTS"][0]
        sender = peers["peer"](stack, chart, True, 2048, prepare=prepare)
        verify(peers["client"](sender), False, listener)
        receiver = peers["peer"](stack, chart, False, 2048, prepare=prepare)
        api = peers["client"](receiver)
        verify(api, True, listener)
        listing = api("users/" + sender[1] + "/browse")
        if not any(f["filename"] == "fixture.bin" for d in listing["directories"] for f in d["files"]):
            raise RuntimeError("Known peer browse failed")
        api("transfers/downloads/" + sender[1], [{"filename": "shared\\fixture.bin", "size": peers["SIZE"]}])
        for _ in range(120):
            for path in (receiver[0] / "volume-DOWNLOADS_DIR").rglob("fixture.bin"):
                if path.read_bytes() == (sender[0] / "volume-SHARED_DIR" / "fixture.bin").read_bytes():
                    print("Known peer transfer verified")
                    return
            time.sleep(0.25)
        raise RuntimeError("Known peer transfer incomplete")


if __name__ == "__main__":
    main()
