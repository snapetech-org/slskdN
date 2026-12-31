#!/usr/bin/env python3
"""Compare two registry indexes, BuildKit metadata and extracted slskdN image files."""
import argparse
from hashlib import sha256
import json
from pathlib import Path
import re
import runpy
import sys

attribution = runpy.run_path(str(Path(__file__).with_name("verify-attribution.py")))
PROJECT = "https://github.com/snapetech-org/slskdN"
MACHINES = {"amd64": 62, "arm64": 183}


def digest(data):
    return "sha256:" + sha256(data).hexdigest()


def platforms(raw, mirror, expected, provenance, revision):
    if raw != mirror or digest(raw) != expected:
        raise ValueError("Index bytes do not match the pinned registry pair")
    entries = json.loads(raw)["manifests"]
    by_arch = {}
    for arch in MACHINES:
        target = "linux/" + arch
        images = [item for item in entries if item.get("platform", {}).get("os") == "linux"
                  and item["platform"].get("architecture") == arch]
        if len(images) != 1:
            raise ValueError("Missing or duplicate platform " + target)
        image = images[0]["digest"]
        proofs = [item["digest"] for item in entries
                  if item.get("annotations", {}).get("vnd.docker.reference.digest") == image
                  and item["annotations"].get("vnd.docker.reference.type") == "attestation-manifest"]
        if len(proofs) != 1 or not all(re.fullmatch(r"sha256:[a-f0-9]{64}", item) for item in [image, *proofs]):
            raise ValueError("Expected one attestation reference for " + target)
        statement = provenance[target]["SLSA"]
        vcs = statement["runDetails"]["metadata"]["buildkit_metadata"]["vcs"]
        workflow = statement["buildDefinition"]["internalParameters"]
        if (vcs["revision"] != revision or vcs["source"] != PROJECT
                or workflow["github_workflow_sha"] != revision):
            raise ValueError("Provenance source mismatch for " + target)
        by_arch[arch] = dict(platform=target, image=image, attestation=proofs[0],
                             source=vcs["source"], workflow=workflow["github_workflow_ref"])
    if len({row["image"] for row in by_arch.values()}) != len(by_arch):
        raise ValueError("Reused platform manifest")
    return by_arch


def inspect_app(root, arch, links, files):
    launcher = root / "slskd"
    if launcher.is_symlink() or not launcher.is_file():
        raise ValueError("Missing regular launcher")
    with launcher.open("rb") as stream:
        header = stream.read(20)
    if (len(header) != 20 or header[:6] != b"\x7fELF\x02\x01"
            or int.from_bytes(header[18:20], "little") != MACHINES[arch]):
        raise ValueError("Wrong Linux launcher for " + arch)
    bundles = (root / "wwwroot/assets").glob("*.js")
    found = {link: False for link in links}
    for path in bundles:
        if path.is_file() and path.resolve().is_relative_to(root.resolve()) and not path.is_symlink():
            data = path.read_bytes()
            for link in links:
                if re.search(rb"""([`"'])""" + re.escape(link.encode()) + rb"\1", data):
                    found[link] = True
    return dict(launcherSha256=sha256(launcher.read_bytes()).hexdigest(), bundleLinks=found,
                notices=attribution["inspect"](root, files)["checks"])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("revision")
    parser.add_argument("index_digest")
    parser.add_argument("folder", type=Path)
    args = parser.parse_args()
    root = args.folder
    report, files = attribution["inventory"](args.revision)
    revision = report["revision"]
    rows = platforms((root / "docker.json").read_bytes(), (root / "ghcr.json").read_bytes(),
                     args.index_digest, json.loads((root / "provenance.json").read_bytes()), revision)
    footer = attribution["git"]("show", revision + ":src/web/src/components/Shared/Footer.jsx").decode()
    links = re.findall(r"""^const (?:GITHUB_BASE|SLSKD_GITHUB) = ['"](https://github.com/[^'"]+)['"];""", footer, re.M)
    if len(set(links)) != 2:
        raise ValueError("Expected two distinct footer repository URLs")
    for arch, row in rows.items():
        row.update(inspect_app(root / arch, arch, links, files))
    report.update(index=args.index_digest, images=list(rows.values()), scope=(
        "Registry index equality, supplied BuildKit source fields and extracted files. "
        "Verify extraction custody, signatures, SBOM and rendered attribution separately."))
    print(json.dumps(report, indent=2))
    return int(any(not all(row["bundleLinks"].values()) or
                   any(v not in ("match", "line-endings") for v in row["notices"].values())
                   for row in rows.values()))


if __name__ == "__main__":
    sys.exit(main())
