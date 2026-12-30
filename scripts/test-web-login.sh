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
cat > "$work/slskd.yml" <<'YAML'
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
YAML
start() {
  SLSKD_PASSWORD="$1" dotnet src/slskd/bin/Release/net11.0/slskd.dll \
    --app-dir "$work" --config "$work/slskd.yml" --no-connect --no-https \
    --no-version-check --no-share-scan --http-address 127.0.0.1 --http-port "$port" \
    >"$work/server.log" 2>&1 &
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
  status="$(printf '%s' "$1" | jq -Rs '{username:"slskd",password:.}' | \
    curl --noproxy '*' --max-time 10 -sS -o "$work/result" -w '%{http_code}' \
    -H 'Content-Type: application/json' --data-binary @- "$url")"
  if [[ "$status" != "$2" ]]; then echo "Expected login HTTP $2, received $status" >&2; exit 1; fi
  if [[ "$2" == 200 ]]; then jq -e '.token | length > 0' "$work/result" >/dev/null; fi
}
session_status() {
  curl --noproxy '*' --max-time 10 -sS -o /dev/null -w '%{http_code}' \
    -H "Authorization: Bearer $1" "$url"
}
start slskd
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
cat > "$work/updated.yml" <<YAML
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
    password: $custom
YAML
jq -Rs . "$work/updated.yml" > "$work/update.json"
status="$(curl --noproxy '*' --max-time 10 -sS -o "$work/update-result" -w '%{http_code}' \
  -X PUT -H 'Content-Type: application/json' \
  -H "Authorization: Bearer $temporary_token" --data-binary "@$work/update.json" \
  "http://127.0.0.1:$port/api/v0/options/yaml")"
if [[ "$status" != 200 ]]; then
  echo "Expected password update HTTP 200, received $status" >&2
  cat "$work/update-result" >&2
  exit 1
fi
sleep 0.5
[[ "$(session_status "$temporary_token")" == 200 ]]
login "$temporary" 401
login "$custom" 200
restart_token="$(jq -r '.token' "$work/result")"
logout_status="$(curl --noproxy '*' --max-time 10 -sS -o /dev/null -w '%{http_code}' \
  -X DELETE -H "Authorization: Bearer $temporary_token" "$url")"
[[ "$logout_status" == 204 ]]
[[ "$(session_status "$temporary_token")" == 401 ]]
stop
start "$custom"
[[ "$(session_status "$restart_token")" == 401 ]]
login "$custom" 200
echo "Temporary, configured, password-change, logout and restart session checks passed."
