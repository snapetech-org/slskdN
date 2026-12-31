#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
source "$repo_root/packaging/linux/install-from-release.sh"

assert_source() {
  local expected="$1"
  shift
  local actual
  actual="$(resolve_dotnet_apt_source "$@")"

  if [[ "$actual" != "$expected" ]]; then
    printf 'Expected APT source mapping %s, got %s\n' "$expected" "$actual" >&2
    exit 1
  fi
}

assert_source "ubuntu 24.04 noble backports" linuxmint 22.3 zena noble
assert_source "ubuntu 24.04 noble backports" ubuntu 24.04 noble ""
assert_source "ubuntu 22.04 jammy backports" linuxmint 21.3 vera jammy
assert_source "debian 12 bookworm microsoft" debian 12 bookworm ""

if resolve_dotnet_apt_source linuxmint 20.3 ulyssa focal >/dev/null 2>&1; then
  echo "Unsupported Linux Mint bases must fail before configuring an APT source." >&2
  exit 1
fi

printf 'Linux installer .NET APT source mappings passed.\n'

# Test source migration independently of the public repositories.
(
  fixture="$(mktemp -d)"
  trap 'rm -rf -- "$fixture"' EXIT
  mkdir "$fixture/sources.list.d"
  legacy="$fixture/sources.list.d/microsoft.list"
  repo=https://packages.microsoft.com/debian/12/prod
  key="$fixture/keyrings/slskdn-microsoft.gpg"
  gpg() {
    if [[ "$2" == --show-keys ]]; then
      printf 'pub::::::::::\nfpr:::::::::%s:\n' "$(cat)"
    else
      cat >"$4"
    fi
  }
  upgrade() { write_scoped_feed "$1" PIN slskdn-microsoft "$repo" bookworm amd64 "$fixture"; }
  printf 'deb [arch=amd64] %s bookworm main\n' "$repo" >"$legacy"
  cp "$legacy" "$fixture/original"
  if upgrade WRONG 2>/dev/null; then exit 1; fi
  cmp "$legacy" "$fixture/original"
  [[ ! -e "$key" ]]
  upgrade PIN
  upgrade PIN
  grep -Fxq "deb [arch=amd64 signed-by=$key] $repo bookworm main" "$legacy"
  [[ "$(stat -c %a "$key")" == 644 ]]
  [[ ! -e "$fixture/sources.list.d/slskdn-microsoft.list" ]]
  echo 'deb https://example.invalid/operator stable main' >>"$legacy"
  cp "$legacy" "$fixture/original"
  if upgrade PIN 2>/dev/null; then exit 1; fi
  cmp "$legacy" "$fixture/original"
  echo 'deb https://packages.microsoft.com/linuxmint/22/prod stable main' >>"$legacy"
  cp "$legacy" "$fixture/original"
  if check_mint_source "$legacy" 2>/dev/null; then exit 1; fi
  cmp "$legacy" "$fixture/original"
  ln -s "$legacy" "$fixture/sources.list.d/slskdn-dotnet-backports.list"
  if write_scoped_feed PIN PIN slskdn-dotnet-backports https://example.invalid noble '' "$fixture" 2>/dev/null; then exit 1; fi
  cmp "$legacy" "$fixture/original"
)
echo 'Scoped feed migration, fingerprint rejection and administrator file preservation passed.'
