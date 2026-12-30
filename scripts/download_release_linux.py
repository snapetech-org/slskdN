"""Verify an existing GitHub release archive before rebuilding downstream packages."""

import hashlib
import json
import os
from pathlib import Path
import re
import subprocess
import tempfile
from urllib.request import Request, urlopen

ASSET = "slskdn-main-linux-glibc-x64.zip"


def select_asset(release, tag):
    if release.get("tag_name") != tag or release.get("draft") is not False:
        raise ValueError("An existing published release for the exact tag is required")
    matches = [a for a in release["assets"] if a.get("name") == ASSET]
    if len(matches) != 1:
        raise ValueError("Expected one Linux x64 glibc archive")
    asset = matches[0]
    if (asset.get("state") != "uploaded" or
            not re.fullmatch(r"sha256:[0-9a-f]{64}", asset.get("digest") or "") or
            type(asset.get("id")) is not int or asset["id"] < 1 or
            type(asset.get("size")) is not int or not 0 < asset["size"] <= 2**30):
        raise ValueError("Missing or invalid release asset metadata")
    return asset


def download(stream, asset, destination):
    digest = hashlib.sha256()
    size = 0
    with tempfile.TemporaryDirectory(dir=destination.parent) as temp:
        staged = Path(temp) / "archive.zip"
        with staged.open("xb") as out:
            while chunk := stream.read(1024 * 1024):
                size += len(chunk)
                if size > asset["size"]:
                    raise ValueError("Release asset exceeds declared size")
                digest.update(chunk)
                out.write(chunk)
        if size != asset["size"] or "sha256:" + digest.hexdigest() != asset["digest"]:
            raise ValueError("Release archive failed size or digest validation")
        # Never replace a file from the checkout, even on a rerun.
        os.link(staged, destination)


def main():
    tag = os.environ["RELEASE_TAG"]
    if not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9._-]{0,127}", tag):
        raise ValueError("Invalid tag")
    repo = os.environ["GITHUB_REPOSITORY"]
    if repo.lower() != "snapetech-org/slskdn":
        raise ValueError("Unexpected repository")
    revision = subprocess.check_output(
        ["git", "rev-parse", "--verify", f"refs/tags/{tag}^{{commit}}"], text=True
    ).strip()
    subprocess.run(["git", "merge-base", "--is-ancestor", revision, os.environ["GITHUB_SHA"]], check=True)

    def fetch(path, media):
        request = Request(f"https://api.github.com/repos/{repo}/releases/{path}",
                          headers={"Accept": media})
        request.add_unredirected_header("Authorization", "Bearer " + os.environ["GH_TOKEN"])
        return urlopen(request, timeout=45)

    with fetch("tags/" + tag, "application/vnd.github+json") as response:
        asset = select_asset(json.load(response), tag)
    with fetch(f"assets/{asset['id']}", "application/octet-stream") as response:
        download(response, asset, Path(ASSET))
    print(f"Verified {ASSET} for {tag} ({revision})")


if __name__ == "__main__":
    main()
