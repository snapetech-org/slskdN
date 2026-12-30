#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
source packaging/smoke/project.env
source packaging/smoke/archive-target.sh
while read -r os arch libc expected; do
  actual="$(archive_target "$os" "$arch" "${libc#-}" || echo unsupported)"
  [[ "$actual" == "$expected" ]] || { echo "Expected $expected, got $actual" >&2; exit 1; }
  if [[ -n "${1:-}" && "$actual" != unsupported ]]; then
    test -f "$1/$RELEASE_ASSET_PREFIX-$actual.zip"
  fi
done <<'MATRIX'
Linux amd64 glibc linux-glibc-x64
Linux aarch64 glibc linux-glibc-arm64
Linux x86_64 musl linux-musl-x64
Darwin arm64 - osx-arm64
Darwin x64 - osx-x64
MINGW64_NT x86_64 - win-x64
Linux arm64 musl unsupported
Linux riscv64 glibc unsupported
MSYS_NT arm64 - unsupported
FreeBSD amd64 - unsupported
MATRIX
echo "Package target checks passed."
