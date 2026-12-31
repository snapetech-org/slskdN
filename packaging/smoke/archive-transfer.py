"""Start two copies of a pinned Linux release in the smoke harness's disposable namespaces."""
from contextlib import ExitStack
import json
import os
from pathlib import Path
import re
import runpy
import socket
import subprocess
import sys

if (os.getpid() != 1 or os.geteuid() != 0 or socket.if_nameindex() != [(1, "lo")]
        or Path("/proc/self/uid_map").read_text().split()[-1] != "1"):
    raise SystemExit("Use package-smoke's isolated archive transfer mode")

binary = Path(sys.argv[1]).resolve(strict=True)
root = Path(os.environ["TMPDIR"])
suite = runpy.run_path(str(Path(__file__).resolve().parents[2] / "scripts/test-chart-transfers.py"))
config = json.loads(binary.with_name("slskd.runtimeconfig.json").read_text())
versions = {item["name"]: item["version"] for item in config["runtimeOptions"]["includedFrameworks"]}
subprocess.run(["ip", "link", "set", "lo", "up"], check=True)
# Soulfind asks the kernel for a source address. Keep that route on loopback.
subprocess.run(["ip", "route", "add", "default", "dev", "lo", "src", "127.0.0.1"], check=True)
with ExitStack() as stack:
    server = subprocess.Popen(["soulfind"], cwd=root, stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT)
    stack.callback(suite["stop"], server)
    chart = suite["helm"]["CHARTS"][0]
    suite["transfer"](chart, 512, 2048, binary=binary)
    if len(sys.argv) == 4:
        (root / "upgrading").touch()
        previous = Path(sys.argv[2]).resolve(strict=True)
        version = subprocess.check_output([previous, "--version"], cwd=previous.parent, text=True)
        if not re.search(r"(?<![\w.])v?" + re.escape(sys.argv[3][1:]) + r"(?![\w.-])", version):
            raise ValueError("Wrong previous release")
        suite["transfer"](chart, 512, 2048, binary=previous, upgrade_to=binary)
(root / "runtime.json").write_text(json.dumps({
    "bytes": suite["SIZE"], "coreclr": versions["Microsoft.NETCore.App"],
    "aspnet": versions["Microsoft.AspNetCore.App"],
}))
