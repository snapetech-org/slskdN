#!/usr/bin/env python3
"""Inventory daemon dependencies only for archives matching the supplied test record."""
import argparse
from hashlib import sha256
import json
from pathlib import Path
import re
from zipfile import ZipFile


def inventory(record, paths):
    assets = {}
    for row in record["artifacts"]:
        name = row["name"]
        if not name.endswith(".zip"):
            continue
        if name in assets or not re.fullmatch("[0-9a-f]{64}", row.get("sha256", "")) or not row.get("checks"):
            raise ValueError(f"Invalid or duplicate test record for {name}")
        assets[name] = row
    if not assets or sorted(path.name for path in paths) != sorted(assets):
        raise ValueError("Supply exactly one archive for each ZIP in the test record")

    results = []
    components = []
    for path in sorted(paths, key=lambda p: p.name):
        asset = assets[path.name]
        digest = sha256()
        with path.open("rb") as stream:
            for chunk in iter(lambda: stream.read(1024 * 1024), b""):
                digest.update(chunk)
            if digest.hexdigest() != asset["sha256"]:
                raise ValueError(f"Digest differs from the test record for {path.name}")
            with ZipFile(stream) as archive:
                entries = [f for f in archive.infolist() if f.filename.casefold() == "slskd.deps.json"]
                if len(entries) != 1 or entries[0].filename != "slskd.deps.json" or entries[0].file_size > 16777216:
                    raise ValueError(f"Missing, ambiguous or oversized dependency manifest in {path.name}")
                raw = archive.read(entries[0])
        manifest = json.loads(raw)
        target = manifest["runtimeTarget"]["name"]
        libraries = manifest["libraries"]
        if target not in manifest["targets"] or not libraries:
            raise ValueError(f"No runtime target or libraries for {path.name}")
        components.append({info["type"] + ":" + key for key, info in libraries.items()})
        results.append(dict(name=path.name, sha256=digest.hexdigest(), checks=asset["checks"],
                            target=target, manifestSha256=sha256(raw).hexdigest(), count=len(libraries)))
    common = set.intersection(*components)
    for result, items in zip(results, components):
        result["additional"] = sorted(items - common)
    return dict(tag=record["tag"], source=record["source"], checked=record["checked"],
                scope="slskd.deps.json only. For each ZIP combine common and additional entries.",
                limitations=record.get("limitations", []), common=sorted(common), artifacts=results)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("record", type=Path)
    parser.add_argument("archives", type=Path, nargs="+")
    args = parser.parse_args()
    print(json.dumps(inventory(json.loads(args.record.read_text()), args.archives), indent=2))
