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
feature:
  Dht: false
  Mesh: false
  Pods: false
  VirtualSoulfind: false
  SocialFederation: false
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
start slskd
[[ "$(curl --noproxy '*' -fsS "http://127.0.0.1:$port/health/live")" == live ]]
[[ "$(curl --noproxy '*' -fsS "http://127.0.0.1:$port/health/ready")" == ready ]]
[[ "$(stat -c '%a' "$secret")" == 600 ]]
temporary="$(cat "$secret")"
[[ "$temporary" =~ ^[0-9A-F]{48}$ ]]
if grep -Fq -f "$secret" "$work/server.log"; then echo "Credential appeared in logs" >&2; exit 1; fi
login slskd 401
login "$temporary" 200
stop
custom="$(python3 -c 'import secrets; print(secrets.token_hex(24))')"
start "$custom"
login "$temporary" 401
login "$custom" 200
echo "Temporary and configured web login checks passed."
