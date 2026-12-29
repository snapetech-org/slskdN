#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
expected="$repo_root/docs/system-surfaces-current.md"
tmp="$(mktemp)"
trap 'rm -f "$tmp"' EXIT

"$repo_root/scripts/generate-route-inventory.sh" "$tmp" >/dev/null

normalize_inventory() {
  sed -E \
    -e 's/^Generated: .*/Generated: <timestamp>/' \
    -e 's/^  - [0-9]+:[[:space:]]*//' \
    -e 's/[[:space:]]*\/\/ nosemgrep:.*$//' \
    "$1"
}

fixture_old="$(mktemp)"
fixture_new="$(mktemp)"
trap 'rm -f "$tmp" "$fixture_old" "$fixture_new"' EXIT
cat >"$fixture_old" <<'EOF'
Generated: 2026-01-01T00:00:00Z
- src/slskd/ExampleController.cs
  - 10: [HttpPost]
  - 12: [Authorize]
EOF
cat >"$fixture_new" <<'EOF'
Generated: 2026-12-29T00:00:00Z
- src/slskd/ExampleController.cs
  - 11: [HttpPost] // nosemgrep: reviewed action
  - 13: [Authorize]
EOF
if ! diff -q <(normalize_inventory "$fixture_old") <(normalize_inventory "$fixture_new") >/dev/null; then
  echo "route inventory normalization changed route semantics for a line-only fixture" >&2
  exit 1
fi
cat >"$fixture_new" <<'EOF'
Generated: 2026-12-29T00:00:00Z
- src/slskd/ExampleController.cs
  - 11: [HttpDelete]
  - 13: [Authorize]
EOF
if diff -q <(normalize_inventory "$fixture_old") <(normalize_inventory "$fixture_new") >/dev/null; then
  echo "route inventory normalization hid a changed HTTP method" >&2
  exit 1
fi
cat >"$fixture_new" <<'EOF'
Generated: 2026-12-29T00:00:00Z
- src/slskd/ExampleController.cs
  - 11: [HttpPost("/changed")]
  - 13: [Authorize]
EOF
if diff -q <(normalize_inventory "$fixture_old") <(normalize_inventory "$fixture_new") >/dev/null; then
  echo "route inventory normalization hid a changed route template" >&2
  exit 1
fi
cat >"$fixture_new" <<'EOF'
Generated: 2026-12-29T00:00:00Z
- src/slskd/ExampleController.cs
  - 11: [HttpPost]
  - 13: [AllowAnonymous]
EOF
if diff -q <(normalize_inventory "$fixture_old") <(normalize_inventory "$fixture_new") >/dev/null; then
  echo "route inventory normalization hid a changed authorization annotation" >&2
  exit 1
fi

if ! diff -u <(normalize_inventory "$expected") <(normalize_inventory "$tmp"); then
  cat >&2 <<'MSG'

API route inventory is stale.
Run: scripts/generate-route-inventory.sh docs/system-surfaces-current.md
MSG
  exit 1
fi

printf 'API route inventory is current.\n'
