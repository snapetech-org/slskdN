#!/usr/bin/env bash
# Use disposable profiles. Only --bundle runs the packaged daemon inside Flatpak.
set -euo pipefail
cd "$(dirname "$0")/.."
work="$(mktemp -d)"
trap 'rm -rf -- "$work"' EXIT
if [[ "${1:-}" == --bundle ]]; then
  bundle="${2:-packaging/flatpak/slskdn.flatpak}"
  sha256sum "$bundle"
  ostree init --repo="$work/repo" --mode=archive-z2
  flatpak build-import-bundle "$work/repo" "$bundle"
  ostree checkout --user-mode --repo="$work/repo" app/tech.snape.slskdN/x86_64/stable "$work/app"
  mkdir -p "$work/app/var"
  version="$(flatpak build --runtime --unshare=network --nofilesystem=host "$work/app" /app/lib/slskdn/slskd --version)"
  echo "Packaged daemon version: $version"
  if [[ -n "${3:-}" ]]; then
    source packaging/smoke/version-match.sh
    matches_release_version "$3" "$version" || { echo 'Unexpected bundled version' >&2; exit 1; }
  fi
  if [[ -n "${4:-}" ]]; then
    printf '%s\n' "$version" >"$4/version-checked"
  fi
  timeout 90 flatpak build --runtime --unshare=network --nofilesystem=host \
    --env=HOME=/tmp/profile --env=XDG_CONFIG_HOME=/tmp/profile/config \
    --env=XDG_CACHE_HOME=/tmp/profile/cache --env=SLSKD_APP_DIR=/tmp/profile/state \
    --env=SLSKD_HTTP_PORT=5032 --unset-env=SLSKD_PASSWORD --unset-env=SLSKD_USERNAME \
    "$work/app" bash -seu <<'GUEST'
umask 077
mkdir -p "$SLSKD_APP_DIR"
cd "$HOME"
/app/bin/slskdn-wrapper >/tmp/launch.log 2>&1 &
pid=$!
trap 'kill "$pid" 2>/dev/null || true; wait "$pid" || true' EXIT
request() {
  local method="$1" path="$2" body="${3:-}"
  exec 3<>/dev/tcp/127.0.0.1/5032 || return 1
  printf '%s %s HTTP/1.1\r\nHost: localhost:5032\r\nConnection: close\r\nContent-Type: application/json\r\nContent-Length: %s\r\n\r\n%s' \
    "$method" "$path" "${#body}" "$body" >&3
  cat <&3
  exec 3>&-
}
for _ in {1..60}; do
  if request GET /health/ready >/tmp/ready 2>/dev/null && grep -q '^HTTP/1.1 200 ' /tmp/ready; then break; fi
  kill -0 "$pid"
  sleep 1
done
grep -q '^HTTP/1.1 200 ' /tmp/ready
echo 'Packaged daemon ready.'
read -r endpoint username < <(awk '/^First login: / {print $3, $5}' /tmp/launch.log)
[[ "$endpoint" == http://127.0.0.1:5032 && "$username" == slskd ]]
config="$XDG_CONFIG_HOME/slskdn/slskd.yml"
grep -Fq "Read web.authentication.password privately in $config." /tmp/launch.log
[[ "$(stat -c %a "$config")" == 600 ]]
password="$(cut -d '"' -f2 < <(grep '^    password:' "$config"))"
[[ "$password" =~ ^[0-9a-f]{48}$ ]]
if [[ "$(cat /tmp/launch.log)" == *"$password"* ]]; then exit 1; fi
request POST /api/v0/session "{\"username\":\"$username\",\"password\":\"$password\"}" >/tmp/session
grep -q '^HTTP/1.1 200 ' /tmp/session
grep -Eq '"token":[[:space:]]*"[^"]+"' /tmp/session
echo 'Flatpak bundle first login passed with a private generated profile.'
GUEST
  exit 0
fi
python3 - "$work/launch" <<'PY'
from pathlib import Path
import sys, textwrap

manifest = Path("packaging/flatpak/tech.snape.slskdN.yml").read_text()
wrapper = textwrap.dedent(manifest.split("<< 'EOF'\n", 1)[1].split("\n        EOF\n", 1)[0])
before, launch, after = wrapper.partition('exec /app/lib/slskdn/slskd --config "$SLSKD_CONFIG" --http-address 127.0.0.1 --no-https')
if not launch or after.strip():
    sys.exit("Unexpected daemon launch command")
Path(sys.argv[1]).write_text(before + """
[[ "$SLSKD_DOWNLOADS_DIR" == "$HOME/Test Downloads/slskdn" && -d "$SLSKD_DOWNLOADS_DIR" ]]
[[ "$SLSKD_INCOMPLETE_DIR" == "$XDG_CACHE_HOME/slskdn/incomplete" && -d "$SLSKD_INCOMPLETE_DIR" ]]
""")
PY
export HOME="$work/home" XDG_CACHE_HOME="$work/cache" XDG_CONFIG_HOME="$work/config"
export PATH="$work:$PATH"
printf '%s\n' '#!/bin/sh' 'echo "$HOME/Test Downloads"' > "$work/xdg-user-dir"
chmod +x "$work/xdg-user-dir"
config="$XDG_CONFIG_HOME/slskdn/slskd.yml"
SLSKD_HTTP_PORT=5032 bash "$work/launch" >"$work/first-output" 2>&1
grep -Fxq 'First login: http://127.0.0.1:5032 as slskd' "$work/first-output"
grep -Fq "Read web.authentication.password privately in $config." "$work/first-output"
if grep -Eq '[0-9a-f]{48}' "$work/first-output"; then exit 1; fi
[[ "$(stat -c '%a' "$config")" == 600 ]]
grep -qx '  address: 127.0.0.1' "$config"
grep -Eq '^    password: "[0-9a-f]{48}"$' "$config"
cp "$config" "$work/first"
bash "$work/launch" >"$work/second-output" 2>&1
[[ ! -s "$work/second-output" ]]
cmp "$work/first" "$config"
rm -- "$config"
bash "$work/launch"
if cmp -s "$work/first" "$config"; then echo 'New profiles reused a password' >&2; exit 1; fi
printf 'dht:\n  enabled: false\n' > "$config"
cp "$config" "$work/migrated"
bash "$work/launch"
cmp "$work/migrated" "$config"
echo 'Flatpak first run and existing profile checks passed.'
