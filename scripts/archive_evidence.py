#!/usr/bin/env python3
"""Bind six archive inventories to launcher headers, runtime IDs, notices and source links."""
import argparse
from collections import Counter
from hashlib import sha256
import json
from pathlib import Path
import re
import runpy
import stat
import subprocess
from zipfile import ZipFile

from release_evidence import ARCHIVE_TARGETS
from release_provenance import source_revision

notices = runpy.run_path(str(Path(__file__).with_name("verify-attribution.py")))
dependencies = runpy.run_path(str(Path(__file__).with_name("release-components.py")))


def sbom_summary(raw, name, digest):
    bom = json.loads(raw)
    root = bom["metadata"]["component"]
    items = bom["components"]
    if (bom.get("bomFormat") != "CycloneDX" or root.get("type") != "file"
            or root.get("name") != name or root.get("version") != f"sha256:{digest}"
            or not isinstance(items, list) or not any(item.get("type") == "library" for item in items)):
        raise ValueError(f"Missing inventory or incorrect SBOM subject for {name}")
    return dict(name=name + ".cdx.json", sha256=sha256(raw).hexdigest(),
                spec=bom["specVersion"], components=dict(sorted(Counter(item["type"] for item in items).items())))


def check_header(target, header, commands=""):
    cpu = "aarch64" if target.endswith("arm64") else "x86_64"
    family = {"win": "COFF-", "osx": "Mach-O ", "linux": "elf64-"}[target.split("-")[0]]
    if (f"Arch: {cpu}" not in header.splitlines() or f"Format: {family}" not in header
            or "AddressSize: 64bit" not in header.splitlines()):
        raise ValueError("Wrong executable format or architecture for " + target)
    if family == "COFF-":
        size = re.search(r"^\s*CertificateTableSize: (0x[0-9a-fA-F]+)$", header, re.M)
        if not size:
            raise ValueError("Missing PE certificate directory information")
        return "certificate table present" if int(size[1], 16) else "no certificate table"
    if family == "Mach-O ":
        if "Load command 0" not in commands:
            raise ValueError("Missing Mach-O load commands")
        return "signature command present" if "cmd LC_CODE_SIGNATURE" in commands else "no signature command"
    return "ELF, detached signature not checked"


def read_member(archive, name, limit):
    entries = [item for item in archive.infolist()
               if item.filename.replace("\\", "/").casefold() == name.casefold()]
    if (len(entries) != 1 or entries[0].filename != name or stat.S_ISLNK(entries[0].external_attr >> 16)
            or not 0 < entries[0].file_size <= limit):
        raise ValueError("Missing, ambiguous or invalid file " + name)
    return archive.read(entries[0])


def inspect_zip(path, target, links):
    with ZipFile(path) as archive:
        programs = {}
        for base in ("slskd", "vpn-agent/slskdN-vpn-agent"):
            name = base + (".exe" if target.startswith("win-") else "")
            data = read_member(archive, name, 256 << 20)
            header = subprocess.check_output(["llvm-readobj", "--file-header", "-"], input=data).decode()
            commands = ""
            if target.startswith("osx-"):
                commands = subprocess.check_output(
                    ["llvm-objdump", "--macho", "--private-headers", "-"], input=data).decode()
            programs[name] = dict(sha256=sha256(data).hexdigest(), signingMetadata=check_header(target, header, commands))
        found = {url: False for url in links}
        for member in archive.namelist():
            if re.fullmatch(r"wwwroot/assets/[^/]+\.js", member):
                js = read_member(archive, member, 32 << 20)
                for url in links:
                    if re.search(rb"""([`"'])""" + re.escape(url.encode()) + rb"\1", js):
                        found[url] = True
    return programs, found


def report(record, folder, sboms):
    revision = source_revision(record)
    return inspect_set(record, folder, sboms, revision)


def inspect_set(record, folder, sboms, revision):
    targets = {f"slskdn-main-{target}.zip": target for target in ARCHIVE_TARGETS}
    paths = sorted(folder.glob("*.zip"))
    if sorted(targets) != [path.name for path in paths] or any(p.is_symlink() for p in paths):
        raise ValueError("Supply exactly six regular archive files")
    summary = dependencies["inventory"](record, paths)
    _, files = notices["inventory"](revision)
    footer = notices["git"]("show", revision + ":src/web/src/components/Shared/Footer.jsx").decode()
    urls = re.findall(r"""^const (?:GITHUB_BASE|SLSKD_GITHUB) = ['"](https://github.com/[^'"]+)['"];""", footer, re.M)
    if len(set(urls)) != 2:
        raise ValueError("Missing footer repository links")
    for item in summary["artifacts"]:
        name = item["name"]
        path = folder / name
        target = targets[name]
        if item["target"].split("/")[-1] != target.replace("linux-glibc-", "linux-"):
            raise ValueError("Wrong runtime identifier in " + name)
        sidecar = sboms / (name + ".cdx.json")
        item["sbom"] = sbom_summary(sidecar.read_bytes(), name, item["sha256"])
        item["launchers"], item["bundleLinks"] = inspect_zip(path, target, urls)
        attribution = notices["inspect"](path, files)
        if attribution["sha256"] != item["sha256"]:
            raise ValueError("Archive changed during inspection")
        item["notices"] = attribution["checks"]
    return dict(source=record["source"], tag=record["tag"], artifacts=summary["artifacts"],
                scope="Static inspection. Signature metadata does not authenticate a signer. Verify provenance independently.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for arg in ("record", "archives", "sboms"):
        parser.add_argument(arg, type=Path)
    args = parser.parse_args()
    result = report(json.loads(args.record.read_text()), args.archives, args.sboms)
    print(json.dumps(result, indent=2))
    if any(not all(item["bundleLinks"].values()) or
           any(v not in ("match", "line-endings") for v in item["notices"].values())
           for item in result["artifacts"]):
        raise SystemExit("Missing or mismatched notices or links")
