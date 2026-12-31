#!/usr/bin/env bash
# Compare complete version tokens. A later build number or prerelease suffix
# must not count as the requested stable release.
matches_release_version() {
  local expected="${1#v}" normalized token line
  normalized="${expected//-/.}"
  while IFS= read -r line; do
    while [[ "$line" =~ [[:alnum:]_.+-]+ ]]; do
      token="${BASH_REMATCH[0]}"
      if [[ "${token#v}" == "$expected" || "${token#v}" == "$normalized" ]]; then
        return 0
      fi
      line="${line#*"$token"}"
    done
  done <<<"$2"
  return 1
}
