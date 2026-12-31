#!/usr/bin/env bash
# Exercise the actual daemon and session middleware with private, disposable state.
set -euo pipefail
umask 077
work="$(mktemp -d)"
mkdir -p src/slskd/bin/Release/net11.0/wwwroot
pid=''
stop() {
  if [[ -n "$pid" ]]; then
    kill "$pid" 2>/dev/null || true
    wait "$pid" || true
    pid=''
  fi
}
trap 'stop; rm -rf -- "$work"' EXIT
port="$(python3 -c 'import socket; s=socket.socket(); s.bind(("127.0.0.1",0)); print(s.getsockname()[1])')"
url="http://127.0.0.1:$port/api/v0/session"
secret="$work/data/security/initial-web-password.txt"
start() {
  (
    local -a overrides=(--http-address 127.0.0.1 --http-port "$port" --no-https)
    if [[ "${2:-}" == installer ]]; then
      overrides=()
      unset SLSKD_PASSWORD SLSKD_USERNAME SLSKD_HTTP_PORT SLSKD_HTTP_ADDRESS
    else
      export SLSKD_PASSWORD="$1"
    fi
    exec dotnet src/slskd/bin/Release/net11.0/slskd.dll \
      --app-dir "$work" --config "$work/slskd.yml" --no-connect \
      --no-version-check --no-share-scan "${overrides[@]}"
  ) >"$work/server.log" 2>&1 &
  pid=$!
  for _ in {1..120}; do
    if curl --noproxy '*' -fs --max-time 2 "$url/enabled" | grep -qx true; then return; fi
    if ! kill -0 "$pid" 2>/dev/null; then break; fi
    sleep 0.5
  done
  echo "Test daemon failed to start" >&2
  grep -Ei 'exception|fatal|error|invalid' "$work/server.log" | head -5 >&2 || true
  exit 1
}
login() {
  local status
  status="$(printf '%s' "$1" | jq -Rs --arg username "${3:-slskd}" '{username:$username,password:.}' | \
    curl --noproxy '*' --max-time 10 -sS -o "$work/result" -w '%{http_code}' \
    -H 'Content-Type: application/json' --data-binary @- "$url")"
  if [[ "$status" != "$2" ]]; then echo "Expected login HTTP $2, received $status" >&2; exit 1; fi
  if [[ "$2" == 200 ]]; then jq -e '.token | length > 0' "$work/result" >/dev/null; fi
}
session_status() {
  curl --noproxy '*' --max-time 10 -sS -o /dev/null -w '%{http_code}' \
    -H "Authorization: Bearer $1" "$url"
}
if [[ "${1:-}" == --installer ]]; then
  # Generate the same fresh file and instructions as the Linux installer.
  (
    source packaging/linux/install-from-release.sh
    USER="$(id -un)"
    CONFIG_FILE="$work/slskd.yml"
    DATA_DIR="$work"
    WEB_PORT="$port"
    SKIP_PUBLIC_DHT=1
    write_default_config
  ) >"$work/instructions"
  read -r endpoint username < <(awk '/^First login: / { print $3, $5 }' "$work/instructions")
  [[ "$endpoint" == "http://127.0.0.1:$port" && -n "$username" ]]
  url="$endpoint/api/v0/session"
  grep -Fxq "Before starting, edit $work/slskd.yml under web.authentication." "$work/instructions"
  grep -Fq 'Uncomment the password line' "$work/instructions"
  password="$(python3 - "$work/slskd.yml" <<'PYTHON'
import secrets
import sys
from pathlib import Path

config = Path(sys.argv[1])
text = config.read_text()
line = '    # password: ""'
assert text.count(line) == 1
password = secrets.token_hex(24)
config.write_text(text.replace(line, f'    password: "{password}"'))
print(password)
PYTHON
)"
  for phase in 'first start' 'second start'; do
    start '' installer
    login "$password" 200 "$username"
    [[ ! -e "$secret" ]]
    stop
    echo "Installer-directed Web UI login passed on $phase."
  done
  exit 0
fi
if [[ "${1:-}" == --policy-roundtrip ]]; then
  export SLSKD_UPLOAD_SPEED_LIMIT=731
  password="$(python3 -c 'import secrets; print(secrets.token_hex(24))')"
  api="${url%/session}/options"
  cat > "$work/slskd.yml" <<YAML
remote_configuration: true
feature:
  dht: false
DhtRendezvous:
  Enabled: false
  LanOnly: false # keep me
directories:
  incomplete: '$work'
  downloads: '$work'
web:
  authentication:
    api_keys:
      operator_setting:
        key: "$(python3 -c 'import secrets; print(secrets.token_hex(24))')"
        role: readonly
YAML
  admin() {
    curl --noproxy '*' --max-time 10 -sS -H "Authorization: Bearer $token" "$@"
  }
  start "$password"
  login "$password" 200
  token="$(jq -r '.token' "$work/result")"
  admin -f -D "$work/headers" -o /dev/null "$api/yaml"
  version="$(awk 'tolower($1) == "etag:" {print $2}' "$work/headers" | tr -d '\r')"
  [[ -n "$version" ]]
  admin -f -X PUT -H 'Content-Type: application/json' \
    -d '{"enabled":false,"lanOnly":true,"expectedEnabled":false,"expectedLanOnly":false}' \
    "$api/dht-policy" | jq -e '.restartRequired' >/dev/null
  cp "$work/slskd.yml" "$work/saved"
  [[ "$(admin -X PUT -H 'Content-Type: application/json' \
    -d '{"enabled":true,"lanOnly":false,"expectedEnabled":false,"expectedLanOnly":false}' \
    -o /dev/null -w '%{http_code}' "$api/dht-policy")" == 409 ]]
  sed -i '/^DhtRendezvous:$/a\  DhtPort: 50421' "$work/saved"
  cat >> "$work/saved" <<YAML
transfers:
  upload:
    slots: 22
YAML
  jq -Rs . "$work/saved" > "$work/edit"
  put_edit() {
    admin -X PUT -H 'Content-Type: application/json' -H "If-Match: $version" \
      --data-binary "@$work/edit" -o "$work/response" -w '%{http_code}' "$api/yaml"
  }
  status="$(put_edit)"
  [[ "$status" == 412 ]] || { echo "Expected stale save rejection, received $status"; exit 1; }
  admin -f -D "$work/headers" -o /dev/null "$api/yaml"
  version="$(awk 'tolower($1) == "etag:" {print $2}' "$work/headers" | tr -d '\r')"
  [[ -n "$version" && "$(put_edit)" == 200 ]]
  stop
  start "$password"
  login "$password" 200
  token="$(jq -r '.token' "$work/result")"
  admin -f "$api/startup" | jq -e '
    (.dhtRendezvous // .dht) as $dht |
    $dht.enabled == false and $dht.lanOnly == true and $dht.dhtPort == 50421 and
    .global.upload.slots == 22 and .global.upload.speedLimit == 731' >/dev/null
  cmp "$work/saved" "$work/slskd.yml"
  grep -q 'LanOnly: true # keep me' "$work/slskd.yml"
  grep -q "operator_setting:" "$work/slskd.yml"
  if grep -Eq 'speed_limit|^dht:' "$work/slskd.yml"; then exit 1; fi
  # Exercise the file watcher independently from both controller write paths.
  wait_policy() {
    for _ in {1..60}; do
      if admin -f "${url%/session}/application" | jq -e "$1" >/dev/null; then return; fi
      sleep .25
    done
    echo "Application did not report the expected pending DHT policy for $1" >&2
    return 1
  }
  wait_policy '.pendingRestart == false and .pendingDhtPolicy == null'
  sed -i 's/LanOnly: true/LanOnly: false/' "$work/slskd.yml"
  wait_policy '.pendingRestart and .pendingDhtPolicy == {"enabled":false,"lanOnly":false}'
  cp "$work/saved" "$work/slskd.yml"
  wait_policy '.pendingRestart == false and .pendingDhtPolicy == null'
  echo "Policy conflict handling, startup options and external changes passed."
  exit 0
fi
# Use a loopback-only network namespace. The default starts public discovery.
if [[ "${1:-}" == --fresh-dht ]]; then
  [[ "$(ip -j link show | jq -r ".[].ifname")" == lo ]] || { echo "A private network namespace is required" >&2; exit 1; }
  request() {
    curl --noproxy '*' --max-time 10 -sS -H "Authorization: Bearer $token" "$@"
  }
  for expected in true false; do
    start slskd
    login "$(cat "$secret")" 200
    token="$(jq -r '.token' "$work/result")"
    request -f "${url%/session}/dht/status" | jq -e --argjson enabled "$expected" \
      '.isEnabled == $enabled and .lanOnly == ($enabled | not)' >/dev/null
    [[ "$(request -o /dev/null -w '%{http_code}' "${url%/session}/options/yaml")" == 403 ]]
    if [[ "$expected" == true ]]; then
      request -f -X PUT -H 'Content-Type: application/json' \
        -d '{"enabled":false,"lanOnly":true}' "${url%/session}/options/dht-policy" |
        jq -e '.restartRequired == true' >/dev/null
    fi
    stop
  done
  echo "Fresh DHT opt-out persisted with remote editing disabled."
  exit 0
fi
api_key="$(python3 -c 'import secrets; print(secrets.token_hex(24))')"
cat > "$work/slskd.yml" <<YAML
remote_configuration: true
feature:
  dht: false
  mesh: false
  pods: false
  virtual_soulfind: false
  social_federation: false
dht:
  enabled: false
  lan_only: true
web:
  authentication:
    api_keys:
      integration:
        key: $api_key
        role: readonly
YAML
check_integration() {
  local status
  status="$(curl --noproxy '*' --max-time 10 -sS -o /dev/null -w '%{http_code}' \
    -H "X-API-Key: $api_key" "$url")"
  if [[ "$status" != "$1" ]]; then
    echo "Expected integration HTTP $1, received $status" >&2
    exit 1
  fi
}
start slskd
check_integration 200
# A read-only integration cannot revoke a browser login.
[[ "$(curl --noproxy '*' --max-time 10 -sS -o /dev/null -w '%{http_code}' \
  -X DELETE -H "X-API-Key: $api_key" "$url")" == 403 ]]
[[ "$(curl --noproxy '*' -fsS "http://127.0.0.1:$port/health/live")" == live ]]
[[ "$(curl --noproxy '*' -fsS "http://127.0.0.1:$port/health/ready")" == ready ]]
[[ "$(stat -c '%a' "$secret")" == 600 ]]
temporary="$(cat "$secret")"
[[ "$temporary" =~ ^[0-9A-F]{48}$ ]]
if grep -Fq -f "$secret" "$work/server.log"; then echo "Credential appeared in logs" >&2; exit 1; fi
login slskd 401
login "$temporary" 200
temporary_token="$(jq -r '.token' "$work/result")"
[[ "$(session_status "$temporary_token")" == 200 ]]

custom="$(python3 -c 'import secrets; print(secrets.token_hex(24))')"
cp "$work/slskd.yml" "$work/updated.yml"
cat >> "$work/updated.yml" <<YAML
    password: $custom
YAML
jq -Rs . "$work/updated.yml" > "$work/update.json"
status="$(curl --noproxy '*' --max-time 10 -sS -o "$work/update-result" -w '%{http_code}' \
  -X PUT -H 'Content-Type: application/json' \
  -H "Authorization: Bearer $temporary_token" --data-binary "@$work/update.json" \
  "http://127.0.0.1:$port/api/v0/options/yaml")"
if [[ "$status" != 200 ]]; then
  echo "Expected password update HTTP 200, received $status" >&2
  exit 1
fi
sleep 0.5
[[ "$(session_status "$temporary_token")" == 200 ]]
check_integration 200
login "$temporary" 401
login "$custom" 200
restart_token="$(jq -r '.token' "$work/result")"
logout_status="$(curl --noproxy '*' --max-time 10 -sS -o /dev/null -w '%{http_code}' \
  -X DELETE -H "Authorization: Bearer $temporary_token" "$url")"
[[ "$logout_status" == 204 ]]
[[ "$(session_status "$temporary_token")" == 401 ]]
[[ "$(session_status "$restart_token")" == 200 ]]
check_integration 200
stop
start "$custom"
check_integration 200
[[ "$(session_status "$restart_token")" == 401 ]]
login "$custom" 200
stop
sed -i '/^    api_keys:/,/^        role: readonly/d' "$work/slskd.yml"
start "$custom"
check_integration 401
login "$custom" 200
echo "Password, independent JWT, logout, restart and API-key checks passed."
