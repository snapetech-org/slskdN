#!/usr/bin/env python3
"""Observe the daemon's real five-minute retention pass on disposable records.

Build src/slskd in Release, install psutil and run on Linux with:
unshare -Urn sh -c 'ip link set lo up && python3 scripts/test-retention-runtime.py'
Only the scratch SQLite files created by this process receive fixture inserts.
"""
import argparse
import datetime as dt
import json
import os
from pathlib import Path
import secrets
import socket
import sqlite3
import subprocess
import tempfile
import time
from contextlib import closing, contextmanager
from urllib.error import URLError
from urllib.request import Request
from uuid import uuid4

import psutil

from offline_tls import loopback_tls

ROOT = Path(__file__).resolve().parents[1]
DLL = ROOT / "src/slskd/bin/Release/net11.0/slskd.dll"
BASE = "https://127.0.0.1:5031"
COMPLETED, SUCCEEDED, ERRORED, ACTIVE = 16, 32, 256, 8
SUCCESS = COMPLETED | SUCCEEDED
FAILURE = COMPLETED | ERRORED


def stamp(minutes):
    return (dt.datetime.now(dt.timezone.utc) - dt.timedelta(minutes=minutes)).strftime("%Y-%m-%d %H:%M:%S.%f")


def seed(data, *, repeat=False):
    with closing(sqlite3.connect(data / "transfers.db", timeout=10)) as db, db:
        for label, count, state, minutes in [
            ("active", 200, ACTIVE, 0), ("expire", 3000, SUCCESS, 240),
            ("recent", 3000, SUCCESS, 10), ("failed", 3000, FAILURE, 240),
            ("removed", 3000, SUCCESS, 4320),
        ]:
            if repeat and label != "expire":
                continue
            at = stamp(minutes)
            db.executemany(
                """INSERT INTO Transfers
                (Id, Username, Direction, Filename, Size, StartOffset, Attempts, State,
                 RequestedAt, UpdatedAt, EndedAt, BytesTransferred, AverageSpeed, Removed)
                VALUES (?, ?, 'Download', ?, 20000, 0, 1, ?, ?, ?, ?, ?, 0, ?)""",
                ((str(uuid4()).upper(), label, f"Batch{i}.flac", state, at, at,
                  None if state == ACTIVE else at, 20000 if state == SUCCESS else 0, label == "removed")
                 for i in range(count)))
    with closing(sqlite3.connect(data / "search.db", timeout=10)) as db, db:
        for i in range(3000 if repeat else 3200):
            at = stamp(240 if i < 3000 else 10)
            db.execute(
                """INSERT INTO Searches
                (Id, EndedAt, FileCount, LockedFileCount, ResponseCount, ResponsesJson,
                 SearchText, StartedAt, State, Token) VALUES (?, ?, 0, 0, 0, '[]', ?, ?, 4, ?)""",
                (str(uuid4()).upper(), at, f"fixture-{i}", at, i + 1))


def snapshot(data):
    with closing(sqlite3.connect(data / "transfers.db", timeout=10)) as db:
        transfers = db.execute(
            "SELECT Username, State, Removed, COUNT(*) FROM Transfers "
            "GROUP BY Username, State, Removed ORDER BY Username").fetchall()
    with closing(sqlite3.connect(data / "search.db", timeout=10)) as db:
        searches = db.execute(
            "SELECT Token > 3000, COUNT(*) FROM Searches GROUP BY 1 ORDER BY 1").fetchall()
    return transfers, searches


@contextmanager
def daemon(app):
    env = {k: v for k, v in os.environ.items() if not k.startswith(("SLSKD_", "SLSKDN_"))}
    env.update(SLSKD_APP_DIR=str(app), SLSKD_PASSWORD=secrets.token_hex(24))
    client, pfx = loopback_tls(app)
    proc = subprocess.Popen(
        ["dotnet", str(DLL), "--no-connect", "--no-version-check", "--no-share-scan",
         "--https-cert-pfx", pfx, "--http-address", "127.0.0.1"], env=env, cwd=ROOT,
        stdout=subprocess.DEVNULL, stderr=subprocess.STDOUT)
    try:
        deadline = time.monotonic() + 90
        while proc.poll() is None and time.monotonic() < deadline:
            try:
                with client.open(BASE + "/health/ready", timeout=3) as response:
                    if response.read() == b"ready":
                        break
            except URLError:
                pass
            time.sleep(0.2)
        else:
            raise RuntimeError("No ready daemon. Check the Release build and web content directory.")
        login = json.dumps(dict(username="slskd", password=env["SLSKD_PASSWORD"])).encode()
        with client.open(Request(BASE + "/api/v0/session", login, {"Content-Type": "application/json"}),
                       timeout=5) as response:
            token = json.load(response)["token"]
        yield psutil.Process(proc.pid), client, Request(BASE + "/api/v0/application",
                                                headers={"Authorization": "Bearer " + token})
    finally:
        proc.terminate()
        try:
            proc.wait(30)
        except subprocess.TimeoutExpired:
            proc.kill()
            proc.wait()
            raise


def protected(data):
    """Keep identities as well as counts for history selected by retention policy."""
    with closing(sqlite3.connect(data / "transfers.db", timeout=10)) as db:
        transfers = db.execute(
            "SELECT Id, Username, Filename FROM Transfers WHERE Username IN ('active','recent','failed') ORDER BY Id"
        ).fetchall()
    with closing(sqlite3.connect(data / "search.db", timeout=10)) as db:
        searches = db.execute("SELECT Id, SearchText FROM Searches WHERE Token > 3000 ORDER BY Id").fetchall()
    return transfers, searches


def churn(data, tick):
    # Bound the working set, as a queue advancing in place would do.
    with closing(sqlite3.connect(data / "transfers.db", timeout=10)) as db, db:
        changed = db.execute(
            "UPDATE Transfers SET BytesTransferred=?, UpdatedAt=? WHERE Username='active'",
            (tick * 100, stamp(0))).rowcount
        if changed != 200:
            raise RuntimeError("Lost active rows during churn")
    with closing(sqlite3.connect(data / "search.db", timeout=10)) as db, db:
        changed = db.execute(
            "UPDATE Searches SET FileCount=? WHERE Token > 3000", (tick,)).rowcount
        if changed != 200:
            raise RuntimeError("Lost recent search history")


def measure(app, continuous=False):
    (app / "slskd.yml").write_text(json.dumps({
        "feature": dict(mesh=False, dht=False, virtual_soulfind=False, social_federation=False, pods=False),
        "retention": {"transfers": {"download": {"succeeded": 60}, "removed": 1440}, "search": 120},
    }))
    data = app / "data"
    start = time.monotonic()
    with daemon(app) as (process, client, request):
        # Let the initial sweep finish before seeding the periodic one.
        time.sleep(12)
        seed(data)
        retained = [("active", ACTIVE, 0, 200), ("failed", FAILURE, 0, 3000), ("recent", SUCCESS, 0, 3000)]
        before = sorted(retained + [("expire", SUCCESS, 0, 3000), ("removed", SUCCESS, 1, 3000)])
        if snapshot(data) != (before, [(0, 3000), (1, 200)]):
            raise RuntimeError("Unexpected initial retention fixture")
        expected = sorted(retained + [("expire", SUCCESS, 1, 3000)])
        identities = protected(data)
        tick = 0
        while time.monotonic() - start < 420:
            tick += 1
            if continuous:
                churn(data, tick)
            mark = time.monotonic()
            with client.open(request, timeout=6) as response:
                if json.load(response)["server"]["isLoggedIn"]:
                    raise RuntimeError("Expected offline mode")
            elapsed = round((time.monotonic() - mark) * 1000, 2)
            transfers, searches = snapshot(data)
            files = {p.name: p.stat().st_size for p in data.glob("*.db*")
                     if p.name.startswith(("search.db", "transfers.db"))}
            cache = sum(p.stat().st_size for p in app.rglob("*") if p.is_file() and
                        any("cache" in part.lower() for part in p.relative_to(app).parts))
            print(json.dumps(dict(cacheBytes=cache, tick=tick, fixtureIo=psutil.Process().io_counters()._asdict(),
                                  seconds=round(mark - start, 2), rss=process.memory_info().rss,
                                  cpu=sum(process.cpu_times()[:2]), io=process.io_counters()._asdict(),
                                  appMs=elapsed, files=files, transfers=transfers, searches=searches)), flush=True)
            if (transfers, searches) == (expected, [(1, 200)]):
                if protected(data) != identities:
                    raise RuntimeError("Cleanup replaced protected records")
                if not continuous or mark - start >= 340:
                    break
            time.sleep(5)
        else:
            raise TimeoutError("Retention did not preserve the expected cohorts")
    for name in ("search.db", "transfers.db"):
        with closing(sqlite3.connect(data / name)) as db:
            if db.execute("PRAGMA quick_check").fetchall() != [("ok",)]:
                raise RuntimeError(f"Integrity check failed for {name}")


if __name__ == "__main__":
    if socket.if_nameindex() != [(1, "lo")]:
        raise RuntimeError("Run in a private loopback-only network namespace")
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--churn", action="store_true", help="Update 400 active and retained rows every sample")
    args = parser.parse_args()
    with tempfile.TemporaryDirectory() as directory:
        measure(Path(directory), args.churn)
