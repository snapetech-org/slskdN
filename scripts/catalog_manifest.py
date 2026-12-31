#!/usr/bin/env python3
"""Generate repository pin evidence from checked release digests and channel sources."""
import argparse
import json
from pathlib import Path
import re
from xml.etree import ElementTree

ROOT = Path(__file__).resolve().parents[1]
PACKAGES = ROOT / "packaging"


def generate(receipt):
    version = (PACKAGES / "docker/stable-image-version").read_text().strip()
    if receipt["tag"] != "v" + version:
        raise ValueError("Stable image and verification receipt disagree")
    digests = {row["name"]: row["pullDigest"] for row in receipt["artifacts"] if "pullDigest" in row}
    docker = "docker.io/snapetech/slskdn:" + version
    ghcr = "ghcr.io/snapetech-org/slskdn:" + version
    if digests[docker] != digests[ghcr] or not re.fullmatch("sha256:[a-f0-9]{64}", digests[docker]):
        raise ValueError("Expected matching verified Docker and GHCR indexes")
    rows = []

    def record(name, path, image):
        if image not in (docker, ghcr):
            raise ValueError(f"Unexpected image for {name}")
        rows.append(dict(channel=name, source="packaging/" + path, image=image, digest=digests[image]))

    def match(name, path, expression):
        (image,) = re.findall(expression, (PACKAGES / path).read_text(), re.MULTILINE)
        record(name, path, image)

    match("StartOS", "startos/README.md", r"^- Image: `([^`]+)`")
    match("Co-op Cloud", "coop-cloud/slskdn/compose.yml", r"^    image: (\S+)$")
    match("Cloudron", "cloudron/Dockerfile", r"^FROM (\S+)$")
    match("Compose", "catalogs/compose.yaml", r"^    image: (\S+)$")
    for variant in ("experimental-media", "all-tools"):
        match(variant, "docker/Dockerfile." + variant, r"^ARG BASE_IMAGE=(\S+)$")
    xml = ElementTree.parse(PACKAGES / "unraid/slskdn.xml")
    if xml.findtext("Branch/Tag") != version:
        raise ValueError("Unraid branch selector differs from stable version")
    record("Unraid", "unraid/slskdn.xml", xml.findtext("Repository"))
    for name, chart in (("Helm", "helm/slskdn"), ("TrueNAS SCALE", "truenas-scale/charts/slskdn")):
        settings = (PACKAGES / chart / "values.yaml").read_text()
        (repo,) = re.findall(r"^  repository: (\S+)$", settings, re.MULTILINE)
        (tag,) = re.findall(r'^  tag: "([^"]*)"', settings, re.MULTILINE)
        (app,) = re.findall(r'^appVersion: "?([^"\s]+)', (PACKAGES / chart / "Chart.yaml").read_text(), re.MULTILINE)
        if app != version:
            raise ValueError(f"Unexpected chart version for {name}")
        record(name, chart + "/values.yaml", repo + ":" + (tag or app))
    return dict(version=version, maintainer=receipt["maintainer"], checked=receipt["checked"],
                scope="Repository defaults and upstream image indexes. External catalog listings unverified.",
                channels=rows)


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("receipt", type=Path)
    parser.add_argument("--check", type=Path)
    args = parser.parse_args()
    manifest = generate(json.loads(args.receipt.read_text()))
    if args.check:
        if json.loads(args.check.read_text()) != manifest:
            raise SystemExit("Channel manifest differs from repository pins")
    else:
        print(json.dumps(manifest, indent=2))
