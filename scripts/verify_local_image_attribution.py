#!/usr/bin/env python3
"""Verify notices and source links in a locally built slskdN container image."""
import argparse
import json
from pathlib import Path
import re
import runpy
import subprocess
import sys
import tempfile
import uuid

from image_attribution import MACHINES, inspect_app

ROOT = Path(__file__).resolve().parents[1]
ATTRIBUTION = runpy.run_path(str(Path(__file__).with_name("verify-attribution.py")))
FOOTER = "src/web/src/components/Shared/Footer.jsx"


def failures(report):
    result = report.get("image", {})
    problems = []
    if result.get("platform") not in ("linux/amd64", "linux/arm64"):
        problems.append("unsupported or missing image platform")
    notices = result.get("notices", {})
    if set(notices) != set(report.get("sources", {})):
        problems.append("image notice set differs from the source inventory")
    problems.extend(f"image notice does not match: {name}" for name, state in notices.items()
                    if state not in ("match", "line-endings"))
    links = result.get("bundleLinks", {})
    if set(links) != {"https://github.com/snapetech-org/slskdN", "https://github.com/slskd/slskd"}:
        problems.append("unexpected source link set")
    problems.extend(f"source link missing from image: {link}" for link, found in links.items() if found is not True)
    for artifact in report.get("artifacts", []):
        checks = artifact.get("checks", {})
        problems.extend(f"{artifact.get('name', 'archive')} notice does not match: {name}"
                        for name, state in checks.items() if state not in ("match", "line-endings"))
        if set(checks) != set(report.get("sources", {})):
            problems.append(f"{artifact.get('name', 'archive')} notice set differs from the source inventory")
    return problems


def verify_image(image, revision, archives=()):
    identity = subprocess.check_output(
        ["docker", "image", "inspect", image, "--format", "{{.Id}} {{.Os}}/{{.Architecture}}"],
        text=True).strip().split()
    if len(identity) != 2 or not re.fullmatch(r"sha256:[a-f0-9]{64}", identity[0]):
        raise ValueError("Docker did not return a local image digest and platform")
    image_id, platform = identity
    architectures = {"linux/" + arch: arch for arch in MACHINES}
    if platform not in architectures:
        raise ValueError("Use a native Linux amd64 or arm64 candidate image")
    arch = architectures[platform]
    inventory, files = ATTRIBUTION["inventory"](revision)
    source = subprocess.check_output(["git", "show", f"{inventory['revision']}:{FOOTER}"], cwd=ROOT, text=True)
    links = re.findall(r"^const (?:GITHUB_BASE|SLSKD_GITHUB) = ['\"](https://github.com/[^'\"]+)['\"];", source, re.M)
    container = "slskdn-attribution-" + uuid.uuid4().hex[:12]
    with tempfile.TemporaryDirectory(prefix="slskdn-image-attribution-") as folder:
        root = Path(folder)
        created = False
        try:
            subprocess.run(["docker", "create", "--name", container, "--network", "none",
                            "--platform", platform, image_id], check=True, stdout=subprocess.DEVNULL)
            created = True
            subprocess.run(["docker", "cp", f"{container}:/slskd/.", str(root)], check=True)
            inventory["image"] = dict(image=image, imageId=image_id, platform=platform,
                                      **inspect_app(root, arch, links, files))
            inventory["artifacts"] = [ATTRIBUTION["inspect"](Path(path), files) for path in archives]
            inventory["scope"] = (
                "Local image and supplied archive contents only. This does not establish registry digest, "
                "provenance, signature, publication or rendered About-page behavior.")
        finally:
            if created:
                subprocess.run(["docker", "rm", container], check=True, stdout=subprocess.DEVNULL)
    return inventory


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--revision", default="HEAD", help="Commit that defines the expected inventory")
    parser.add_argument("--image", required=True, help="Already-built local Docker image reference")
    parser.add_argument("--archive", type=Path, action="append", default=[], help="Candidate ZIP to check")
    args = parser.parse_args()
    try:
        report = verify_image(args.image, args.revision, args.archive)
    except (OSError, ValueError, subprocess.CalledProcessError) as error:
        parser.error(str(error))
    print(json.dumps(report, indent=2))
    return int(bool(failures(report)))


if __name__ == "__main__":
    sys.exit(main())
