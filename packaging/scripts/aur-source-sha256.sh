#!/usr/bin/env bash
# GitHub regenerates source archives. Verify the actual URL used by makepkg.
set -euo pipefail
tag="${1:?release tag required}"
[[ "$tag" =~ ^[A-Za-z0-9][A-Za-z0-9._-]{0,127}$ ]] || exit 1
archive="$(mktemp)"
trap 'rm -f -- "$archive"' EXIT
curl --fail --silent --show-error --location --proto '=https' --retry 3 \
  "https://github.com/snapetech-org/slskdN/archive/refs/tags/$tag.tar.gz" -o "$archive"
tar -tzf "$archive" >/dev/null
sha256sum "$archive" | awk '{print $1}'
