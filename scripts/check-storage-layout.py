#!/usr/bin/env python3
"""Preview existing Linux directories with the daemon's identity and mount view."""
import argparse
import os
from pathlib import Path
import re
import sys


def mounts():
    def decode(field):
        return Path(re.sub(r"\\([0-7]{3})", lambda m: chr(int(m[1], 8)), field))

    rows = []
    for line in Path("/proc/self/mountinfo").read_text(errors="surrogateescape").splitlines():
        _, _, device, source, target, _ = line.split(" ", 5)
        rows.append((decode(target), device, decode(source)))
    return sorted(rows, key=lambda row: len(row[0].parts), reverse=True)


def preview(args):
    table = mounts()
    unsafe = False
    shares = {}
    outputs = {}
    roots = [("downloads", args.downloads), ("incomplete", args.incomplete)]
    roots.extend((f"destination[{i}]", path) for i, path in enumerate(args.destination))
    roots.extend((f"share[{i}]", path) for i, path in enumerate(args.share))
    roots.extend((f"file[{i}]", path.parent) for i, path in enumerate(args.target_file))
    for name, raw in roots:
        share = name.startswith("share[")
        try:
            path = raw.resolve(strict=True)
            if not raw.is_absolute() or not path.is_dir() or not os.access(path, os.R_OK | os.X_OK):
                raise ValueError
            writable = os.access(path, os.W_OK | os.X_OK)
            readonly = os.statvfs(path).f_flag & os.ST_RDONLY
            print(name, "read-only mount" if readonly else "writable" if writable else "write denied")
            unsafe |= writable if share else not writable
            for target, device, source in table:
                if path.is_relative_to(target):
                    group = shares if share else outputs
                    group[name] = (path, device, source / path.relative_to(target))
                    break
            else:
                raise ValueError
        except (ValueError, OSError, RuntimeError):
            print(name, "unknown")
            unsafe = True

    destinations = [entry[0] for name, entry in outputs.items() if not name.startswith("file[")]
    seen = set()
    for i, file in enumerate(args.target_file):
        label = f"file[{i}]"
        if label not in outputs:
            continue
        parent, device, backing = outputs[label]
        identity = (device, backing / file.name)
        if not file.name or ".." in file.parts or parent != file.parent or not any(
                parent.is_relative_to(root) for root in destinations):
            print(label, "outside destination or indirect path")
            unsafe = True
        elif identity in seen:
            print(label, "duplicate target")
            unsafe = True
        else:
            try:
                file.lstat()
            except FileNotFoundError:
                print(label, "new target")
            except OSError:
                print(label, "unknown")
                unsafe = True
            else:
                print(label, "existing target, check for replacement")
                unsafe = True
        seen.add(identity)

    def overlap(a, b):
        return a.is_relative_to(b) or b.is_relative_to(a)

    for name, (path, device, backing) in shares.items():
        for output, (other, dev, source) in outputs.items():
            if overlap(path, other) or (device == dev and overlap(backing, source)):
                print(name, "overlaps", output)
                unsafe = True
    return int(unsafe)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("downloads", "incomplete"):
        parser.add_argument("--" + name, type=Path, required=True)
    parser.add_argument("--target-file", type=Path, action="append", default=[],
                        help="Preview an absolute output path with an existing parent, without writing")
    parser.add_argument("--share", type=Path, action="append", required=True)
    parser.add_argument("--destination", type=Path, action="append", default=[])
    try:
        sys.exit(preview(parser.parse_args()))
    except (OSError, ValueError):
        sys.exit("Cannot inspect Linux mounts")
