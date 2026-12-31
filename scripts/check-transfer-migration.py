#!/usr/bin/env python3
"""Verify a stopped, single-download migration fixture and its rollback copy."""

import argparse
import filecmp
import sqlite3
from contextlib import closing
from pathlib import Path


def require(condition, message):
    if not condition:
        raise ValueError(message)


def rows(path):
    with closing(sqlite3.connect(path.resolve().as_uri() + "?mode=ro", uri=True)) as db:
        require(db.execute("PRAGMA integrity_check").fetchall() == [("ok",)], "SQLite integrity failure")
        columns = {row[1] for row in db.execute("PRAGMA table_info(Transfers)")}
        offset = "StartOffset" if "StartOffset" in columns else "NULL"
        return {row[0]: row[1:] for row in db.execute(
            "SELECT Id, Username, Filename, Size, State, BytesTransferred, " + offset + " FROM Transfers"
        )}


def verify(saved, upgraded, rollback, source):
    original = rows(saved / "data/transfers.db")
    require(len(original) == 1, "expected one original transfer")
    key, (peer, name, size, state, _, offset) = next(iter(original.items()))
    require(state == 8 and size == source.stat().st_size, "expected an active transfer of the fixture")
    partial, = (p for p in (saved / "incomplete").rglob("*") if p.is_file())
    length = partial.stat().st_size
    require(0 < length < size, "missing partial bytes")
    with source.open("rb") as expected, partial.open("rb") as actual:
        while chunk := actual.read(65536):
            require(expected.read(len(chunk)) == chunk, "partial content mismatch")

    for profile in (upgraded, rollback):
        data = profile / "data"
        require(not (data / "backups/migration.pending").exists(), "unresolved migration")
        history = rows(data / "transfers.db")
        require(len(history) == 2 and key in history, "original attempt missing or duplicate retry")
        require(history.pop(key)[:3] == (peer, name, size), "original attempt changed")
        completed, = history.values()
        require(completed[:4] == (peer, name, size, 48), "missing successful retry")
        if profile == upgraded:
            require(completed[4:] == (size, length), "incorrect final byte count or resume offset")
            if offset is None:
                backups = (data / "backups").glob("transfers.pre-migration-backup.*.db")
                require(any(rows(path) == original for path in backups), "missing upstream snapshot")
        result, = (p for p in (profile / "downloads").rglob("*") if p.is_file())
        require(filecmp.cmp(result, source, shallow=False), "completed file differs from source")
    print(f"PASS retained original row, resumed at {length}, verified {size} bytes on upgrade and rollback")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for field in ("saved", "upgraded", "rollback", "source"):
        parser.add_argument(field, type=Path)
    verify(**vars(parser.parse_args()))
