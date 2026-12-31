#!/usr/bin/env python3
"""Inspect a local six-archive build without inventing a release tag or attestation."""
import argparse
from collections import Counter
from datetime import datetime, timezone
from hashlib import sha256
import json
from pathlib import Path
import re
from zipfile import ZipFile
import zlib

from archive_evidence import inspect_set, notices, read_member
from release_evidence import ARCHIVE_TARGETS, URL


def pins(text):
    expected = {f"slskdn-main-{target}.zip" for target in ARCHIVE_TARGETS}
    result = {}
    for line in text.splitlines():
        match = re.fullmatch(r"([a-f0-9]{64}) [ *]([^/]+)", line)
        if not match or match[2] not in expected or match[2] in result:
            raise ValueError("Invalid, unexpected or duplicate archive pin")
        result[match[2]] = match[1]
    if set(result) != expected:
        raise ValueError("Supply one pin for each of the six targets")
    return result


def web_manifest(root):
    manifest = {}
    for path in sorted(root.rglob("*")):
        if path.is_symlink():
            raise ValueError("Links are not allowed in the reference Web build")
        if path.is_file():
            name = "wwwroot/" + path.relative_to(root).as_posix()
            manifest[name] = sha256(path.read_bytes()).hexdigest()
    if "wwwroot/index.html" not in manifest or not any(n.endswith(".js") for n in manifest):
        raise ValueError("Missing reference Web build")
    return manifest


def check_web(archive, reference):
    remaining = set(reference)
    counts = Counter()
    for entry in archive.infolist():
        name = entry.filename
        normalized = name.replace("\\", "/")
        if ".." in normalized.split("/") or normalized.startswith("/"):
            raise ValueError("Unexpected archive path")
        if not normalized.casefold().startswith("wwwroot/") or entry.is_dir():
            continue
        data = read_member(archive, name, 32 << 20)
        if name in reference:
            remaining.remove(name)
            counts["original"] += 1
        else:
            original, _, suffix = name.rpartition(".")
            if original not in reference or suffix not in ("br", "gz"):
                raise ValueError("Unexpected Web file " + name)
            limit = archive.getinfo(original).file_size + 1
            if limit > (32 << 20) + 1:
                raise ValueError("Oversized Web asset")
            if suffix == "gz":
                decoder = zlib.decompressobj(31)
                data = decoder.decompress(data, limit)
                if not decoder.eof or decoder.unused_data:
                    raise ValueError("Invalid gzip copy " + name)
            else:
                import brotli  # Only the staged check needs Brotli 1.2 or newer.
                decoder = brotli.Decompressor()
                data = decoder.process(data, output_buffer_limit=limit)
                if not decoder.is_finished():
                    raise ValueError("Invalid Brotli copy " + name)
            counts[suffix] += 1
            name = original
        if sha256(data).hexdigest() != reference[name]:
            raise ValueError("Web content differs for " + name)
    if remaining:
        raise ValueError("Missing Web files: " + ", ".join(sorted(remaining)))
    return dict(counts)


def inspect(revision, checksums, archives, sboms, web):
    if not re.fullmatch("[a-f0-9]{40}", revision):
        raise ValueError("Supply a full commit SHA")
    source, _ = notices["inventory"](revision)
    reference = web_manifest(web)
    record = dict(tag=None, source=f"{URL}/commit/{revision}", checked=datetime.now(timezone.utc).date().isoformat(),
                  artifacts=[dict(name=name, sha256=digest, checks=["checksum"])
                             for name, digest in pins(checksums.read_text()).items()])
    report = inspect_set(record, archives, sboms, revision)
    report["sourceInventory"] = source
    report["webManifestSha256"] = sha256(json.dumps(reference, sort_keys=True).encode()).hexdigest()
    report["scope"] = ("Local static comparison with the supplied source and Web build. "
                       "Publication, native execution, signer identity and provenance are unverified.")
    for row in report["artifacts"]:
        if not all(row["bundleLinks"].values()) or any(
                v not in ("match", "line-endings") for v in row["notices"].values()):
            raise ValueError("Missing source link or notice in " + row["name"])
        with ZipFile(archives / row["name"]) as archive:
            row["web"] = check_web(archive, reference)
    return report


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("revision")
    for arg in ("checksums", "archives", "sboms", "web"):
        parser.add_argument(arg, type=Path)
    args = parser.parse_args()
    print(json.dumps(inspect(**vars(args)), indent=2))
