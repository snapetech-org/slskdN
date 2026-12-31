"""Replay retention under live transfers in the isolated chart transfer fixture."""
from contextlib import closing, ExitStack
import json
from pathlib import Path
import runpy
import socket
import sqlite3
import time

import psutil

peers = runpy.run_path(str(Path(__file__).with_name("test-chart-transfers.py")))
history = runpy.run_path(str(Path(__file__).with_name("test-retention-runtime.py")))


def prepare(root, env):
    with (Path(env["SLSKD_APP_DIR"]) / "slskd.yml").open("a") as config:
        config.write("""
global:
  download:
    auto_retry:
      enabled: false
retention:
  transfers:
    download:
      succeeded: 60
    removed: 1440
  search: 120
shares:
  cache:
    storage_mode: disk
""")
    for i in range(2000):
        (root / "volume-SHARED_DIR" / f"file{i}.txt").write_text("fixture")


def refresh(data):
    with closing(sqlite3.connect(data / "transfers.db", timeout=10)) as db, db:
        old = history["stamp"](4320)
        if db.execute("UPDATE Transfers SET UpdatedAt=?, EndedAt=? WHERE Username='expire' AND Removed=1",
                      (old, old)).rowcount != 3000:
            raise RuntimeError("Expected one batch pending deletion")
    history["seed"](data, repeat=True)


def run(stack):
    if {name for _, name in socket.if_nameindex()} != {"lo"}:
        raise RuntimeError("Run only inside an isolated loopback namespace")
    chart = peers["helm"]["CHARTS"][0]
    files = {f"load-{i:03d}.bin": 1048576 for i in range(180)}
    sender = peers["peer"](stack, chart, True, 128, files=files)
    receiver = peers["peer"](stack, chart, False, 2048, prepare=prepare)
    peers["client"](sender)
    api = peers["client"](receiver)
    if api("options/startup")["global"]["download"]["autoRetry"]["enabled"]:
        raise RuntimeError("Automatic retry would replace selected history during the test")
    data = Path(receiver[2]["SLSKD_APP_DIR"]) / "data"
    proc = psutil.Process(receiver[3].pid)
    time.sleep(12)
    history["seed"](data)
    identities = history["protected"](data)
    result = api("transfers/downloads/" + sender[1],
                 [{"filename": "shared\\" + name, "size": size} for name, size in files.items()])
    if len(result["enqueued"]) != len(files):
        raise RuntimeError("Queue did not accept all files")
    expected = [("active", 8, 0, 200), ("expire", 48, 1, 3000),
                ("failed", 272, 0, 3000), ("recent", 48, 0, 3000)]
    start = time.monotonic()
    verified = set()
    previous = 0
    for cycle in range(1, 4):
        while time.monotonic() - start < cycle * 360:
            mark = time.monotonic()
            if not api("server")["isLoggedIn"]:
                raise RuntimeError("Lost peer connection")
            latency = round((time.monotonic() - mark) * 1000, 2)
            for path in (receiver[0] / "volume-DOWNLOADS_DIR").rglob("*.bin"):
                if path.name not in verified:
                    if path.read_bytes() != (sender[0] / "volume-SHARED_DIR" / path.name).read_bytes():
                        raise RuntimeError("File contents changed")
                    verified.add(path.name)
            rows, searches = history["snapshot"](data)
            fixture = [row for row in rows if row[0] != sender[1]]
            done = fixture == expected and searches == [(1, 200)]
            sizes = {p.name: p.stat().st_size for p in data.glob("*.db*")}
            print(json.dumps(dict(cycle=cycle, elapsed=round(mark-start, 2), api_ms=latency,
                                  completed=len(verified), rss=proc.memory_info().rss, sizes=sizes,
                                  io=proc.io_counters()._asdict(), fixture=fixture, searches=searches, done=done)))
            if done:
                if sizes.get("shares.local.db", 0) < 100000:
                    raise RuntimeError("Expected a populated share database")
                if history["protected"](data) != identities or not previous < len(verified) < len(files):
                    raise RuntimeError("History changed or queue stopped progressing")
                previous = len(verified)
                if cycle < 3:
                    refresh(data)
                break
            time.sleep(5)
        else:
            raise RuntimeError("Retention deadline exceeded")
    for name in ("search.db", "transfers.db"):
        with closing(sqlite3.connect(data / name, timeout=10)) as db:
            if db.execute("PRAGMA quick_check").fetchall() != [("ok",)]:
                raise RuntimeError("SQLite integrity check failed")


if __name__ == "__main__":
    with ExitStack() as stack:
        run(stack)
