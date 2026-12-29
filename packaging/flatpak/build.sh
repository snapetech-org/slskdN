#!/usr/bin/env bash
# Build the pinned x86-64 release without reusing or cleaning a caller's build tree.
set -euo pipefail
cd "$(dirname "$0")"
app_id=tech.snape.slskdN
manifest="$app_id.yml"
for tool in flatpak flatpak-builder; do
  command -v "$tool" >/dev/null || { echo "$tool is required" >&2; exit 1; }
done
if [[ "$(flatpak --default-arch)" != x86_64 ]]; then
  echo "The pinned release archive requires x86_64." >&2
  exit 1
fi
bash ../../scripts/check-flatpak-manifest-structure.sh
stage="$(mktemp -d .slskdn-build.XXXXXXXX)"
trap 'rm -rf -- "$stage"' EXIT
flatpak-builder --default-branch=stable --state-dir="$stage/state" \
  --repo="$stage/repo" "$stage/build" "$manifest"
files="$stage/build/files"
test -x "$files/bin/slskdn-wrapper"
bash -n "$files/bin/slskdn-wrapper"
test -x "$files/lib/slskdn/slskd"
test -s "$files/lib/slskdn/wwwroot/index.html"
test -s "$files/share/metainfo/$app_id.metainfo.xml"
flatpak build-bundle "$stage/repo" "$stage/slskdn.flatpak" "$app_id" stable
test -s "$stage/slskdn.flatpak"
mv -f -- "$stage/slskdn.flatpak" ./slskdn.flatpak
echo "Built $PWD/slskdn.flatpak"
