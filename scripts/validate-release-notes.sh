#!/usr/bin/env bash

set -euo pipefail

version="${1:-}"
notes_path="${2:-}"
changelog_path="${CHANGELOG_PATH:-docs/CHANGELOG.md}"

fail() {
  echo "[validate-release-notes] ERROR: $*" >&2
  exit 1
}

[[ -n "$version" && -n "$notes_path" ]] || fail "usage: $0 <logical-version> <notes-path>"
[[ -s "$notes_path" ]] || fail "release notes are missing or empty: $notes_path"
[[ -f "$changelog_path" ]] || fail "changelog not found: $changelog_path"

exec python3 "$(dirname "$0")/versioned_notes.py" "$changelog_path" "$version" "$notes_path"
