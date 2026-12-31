#!/usr/bin/env bash
# Verify release artifacts: download, verify checksums, inspect bundled feature
# markers, and run the Linux binary for version output.
# Usage:
#   ./scripts/verify-release-artifacts.sh [TAG]
#   TAG defaults to latest dev tag (build-dev-*). Use e.g. build-dev-0.24.1.dev.91769607746
set -euo pipefail

script_dir="$(cd "$(dirname "$0")" && pwd)"
source "$script_dir/../packaging/smoke/version-match.sh"
REPO="${REPO:-snapetech-org/slskdN}"
TAG="${1:-}"

if [ -z "$TAG" ]; then
  echo "Fetching latest dev release tag..."
  # gh release list columns: title, type, tag, date (tab-separated)
  TAG=$(gh release list --repo "$REPO" --limit 20 | awk -F'\t' '$3 ~ /^build-dev-/ {print $3; exit}')
  if [ -z "$TAG" ]; then
    echo "No build-dev-* release found. Pass TAG explicitly, e.g. build-dev-0.24.1.dev.91769607746"
    exit 1
  fi
  echo "Using tag: $TAG"
fi

RELEASE_TAG="$TAG"
if [[ "$TAG" == build-main-* ]]; then
  RELEASE_TAG="${TAG#build-main-}"
elif [[ "$TAG" == build-dev-* ]]; then
  RELEASE_TAG="${TAG#build-dev-}"
fi

WORK_DIR="$(mktemp -d)"
trap 'rm -rf "$WORK_DIR"' EXIT
cd "$WORK_DIR"

fail() {
  echo "ERROR: $1" >&2
  exit 1
}

echo "Downloading assets from $REPO @ $RELEASE_TAG..."
gh release download "$RELEASE_TAG" --repo "$REPO" --dir . || fail "Download failed (gh auth? release exists?)"

shopt -s nullglob
zip_files=(*.zip)
if [ "${#zip_files[@]}" -eq 0 ]; then
  fail "No zip assets were downloaded for $TAG"
fi

echo ""
echo "=== Published SHA256SUMS verification ==="
[[ -f SHA256SUMS.txt ]] || fail "SHA256SUMS.txt is missing from release assets"
# Require one flat, unambiguous checksum per archive before extracting or
# running anything. The list need not include generated notes or itself.
awk '
  BEGIN { for (i = 2; i < ARGC; i++) { archives[ARGV[i]] = 1; delete ARGV[i] } }
  substr($0, 65) !~ /^ [ *][a-zA-Z0-9][a-zA-Z0-9_.-]*$/ || length($1) != 64 || $1 !~ /^[a-fA-F0-9]+$/ || NF != 2 { exit 1 }
  { sub(/^\*/, "", $2) }
  $2 !~ /^[a-zA-Z0-9][a-zA-Z0-9_.-]*$/ || seen[$2]++ { exit 1 }
  END {
    for (file in archives) if (!(file in seen)) exit 1
  }
' - "${zip_files[@]}" < SHA256SUMS.txt || fail "Invalid, duplicate or missing archive checksum"
sha256sum --strict -c SHA256SUMS.txt

echo ""
echo "=== Required release asset checks ==="
for required_asset in \
  slskdn-main-linux-glibc-x64.zip \
  slskdn-main-linux-glibc-arm64.zip \
  slskdn-main-linux-musl-x64.zip \
  slskdn-main-osx-x64.zip \
  slskdn-main-osx-arm64.zip \
  slskdn-main-win-x64.zip; do
  if [[ ("$TAG" == build-main-* || "$TAG" =~ -slskdn\.[0-9]+$ || "$TAG" =~ ^v[0-9]+\.[0-9]+\.[0-9]+) && ! -f "$required_asset" ]]; then
    fail "Missing required main release asset: $required_asset"
  fi
done

if [[ "$TAG" == build-dev-* || "$TAG" =~ \.dev\. ]]; then
  for required_asset in \
    slskdn-dev-linux-glibc-x64.zip \
    slskdn-dev-linux-glibc-arm64.zip \
    slskdn-dev-linux-musl-x64.zip \
    slskdn-dev-osx-x64.zip \
    slskdn-dev-osx-arm64.zip; do
    if [ ! -f "$required_asset" ]; then
      fail "Missing required dev release asset: $required_asset"
    fi
  done
fi

echo ""
echo "=== Version check (Linux x64 binary) ==="
if [[ "$TAG" == build-dev-* || "$TAG" =~ \.dev\. ]]; then
  LINUX_ZIP=slskdn-dev-linux-glibc-x64.zip
else
  LINUX_ZIP=slskdn-main-linux-glibc-x64.zip
fi
if [ -f "$LINUX_ZIP" ]; then
  unzip -q -o "$LINUX_ZIP" -d extracted
  if [ -x extracted/vpn-agent/slskdN-vpn-agent ]; then
    echo "VPN helper payload present."
  else
    fail "Linux x64 zip is missing executable vpn-agent/slskdN-vpn-agent"
  fi
  for required_file in \
    vpn-agent/GETTING_STARTED.md \
    vpn-agent/README.md \
    vpn-agent/manual-linux-wireguard.md \
    vpn-agent/external-tunnel.md \
    vpn-agent/windows-macos.md \
    vpn-agent/api-contract.md \
    vpn-agent/self-hosted-relay-tester-guide.md; do
    if [ ! -s "extracted/$required_file" ]; then
      fail "Linux x64 zip is missing $required_file"
    fi
  done
  if [ ! -x extracted/vpn-agent/install.sh ]; then
    fail "Linux x64 zip is missing executable vpn-agent/install.sh"
  fi

  marker_found=0
  for web_asset_pattern in 'wwwroot/static/js/*.js' 'wwwroot/assets/*.js'; do
    web_asset_dump="$WORK_DIR/web-assets-${web_asset_pattern//[^A-Za-z0-9]/_}.js"
    if unzip -p "$LINUX_ZIP" "$web_asset_pattern" >"$web_asset_dump" 2>/dev/null &&
       grep -Fq 'slskdn-footer-session-total' "$web_asset_dump"; then
      marker_found=1
      break
    fi
  done

  if [ "$marker_found" -eq 1 ]; then
    echo "Footer session-total marker present in bundled Web assets."
  else
    fail "Linux x64 zip Web bundle is missing slskdn-footer-session-total"
  fi

  if [ -f extracted/slskd ]; then
    [[ -x extracted/slskd ]] || fail "Linux launcher is not executable in the archive"
    version_output="$(./extracted/slskd --version)" || fail "Linux launcher failed"
    matches_release_version "$RELEASE_TAG" "$version_output" ||
      fail "Linux launcher did not report the requested release $RELEASE_TAG"
    echo "$version_output"
  else
    echo "No extracted/slskd found; listing:" >&2
    ls -la extracted/
    fail "Linux x64 zip is missing slskd binary"
  fi
else
  fail "No Linux x64 zip found to run version and payload checks."
fi

echo ""
echo "Release artifact verification passed."
