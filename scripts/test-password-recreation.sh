#!/usr/bin/env bash
# Use the release image with an isolated network and recreate it on a persistent
# app directory. --local runs the same cases on a loopback-only Linux build.
set -euo pipefail
umask 077
image="${1:?Supply the local image name or --local}"
if [[ "$image" == --local ]]; then
  [[ "$(ip -j link | jq -r '.[].ifname')" == lo ]] || { echo "Use a private network namespace"; exit 1; }
fi
work="$(mktemp -d)"
mkdir "$work/app"
pid=''
container=''
stop() {
  if [[ -n "$container" ]]; then
    docker rm -f "$container" >/dev/null
    container=''
  elif [[ -n "$pid" ]]; then
    kill "$pid" 2>/dev/null || true
    wait "$pid" || true
    pid=''
  fi
}
trap 'stop; rm -rf -- "$work"' EXIT
random() { python3 -c 'import secrets; print(secrets.token_hex(24))'; }
saved="$(random)"
replacement="$(random)"
override="$(random)"
key="$(random)"
config="$work/app/slskd.yml"
secret="$work/app/data/security/initial-web-password.txt"
url=http://127.0.0.1:5030/api/v0/session
configure() {
  cat >"$config" <<YAML
feature:
  mesh: false
  dht: false
  pods: false
  social_federation: false
  virtual_soulfind: false
web:
  authentication:
    api_keys:
      stored:
        key: "$key"
        role: readonly
YAML
  if [[ $# -gt 0 ]]; then printf '    password: "%s"\n' "$1" >>"$config"; fi
}
inside() {
  if [[ "$image" == --local ]]; then
    "$@"
  else
    docker exec "$container" "$@"
  fi
}
start() {
  local supplied="$1" source="$2" warnings="$3"
  shift 3
  local flags=(--no-connect --no-version-check --no-share-scan --no-https --http-address 127.0.0.1 --http-port 5030)
  if [[ "$image" == --local ]]; then
    SLSKD_APP_DIR="$work/app" SLSKD_PASSWORD="$supplied" dotnet src/slskd/bin/Release/net11.0/slskd.dll \
      "${flags[@]}" "$@" >"$work/log" 2>&1 &
    pid=$!
  else
    # Reproduce Docker's fallback for numeric UIDs even on hosts whose
    # UID happens to match a named account in the image.
    container="$(docker run -e HOME=/ --detach --pull=never --network none --user "$(id -u):$(id -g)" \
      --mount "type=bind,src=$work/app,dst=/app" -e "SLSKD_PASSWORD=$supplied" \
      "$image" ./slskd "${flags[@]}" "$@")"
  fi
  local ready=false
  for _ in {1..90}; do
    if [[ "$(inside wget --no-proxy -q -T 2 -t 1 -O - "$url/enabled" 2>/dev/null)" == true ]]; then
      ready=true
      break
    fi
    sleep .4
  done
  if [[ -n "$container" ]]; then docker logs "$container" >"$work/log" 2>&1; fi
  if [[ "$ready" != true ]]; then
    echo "Startup failed while testing $source"
    if [[ -n "$container" ]]; then
      docker inspect --format 'Container status={{.State.Status}} exit={{.State.ExitCode}}' "$container"
    fi
    if grep -Fq 'System.UnauthorizedAccessException' "$work/log"; then
      echo 'The runtime reported a filesystem access error'
    fi
    exit 1
  fi
  grep -Fq "$source" < <(grep -F 'Web UI password source:' "$work/log") || { echo "Wrong source, expected $source"; exit 1; }
  [[ "$(grep -Fc 'Web UI password is set by multiple providers' "$work/log" || true)" == "$warnings" ]] ||
    { echo "Wrong override warning count for $source"; exit 1; }
  if grep -Fqf <(printf '%s\n' "$saved" "$replacement" "$override" "$key") "$work/log"; then
    echo "A fixture credential appeared in startup logs"; exit 1
  fi
  inside wget --no-proxy -q -T 3 -t 1 --header="X-API-Key: $key" -O /dev/null "$url"
}
login() {
  local path=/app
  if [[ "$image" == --local ]]; then path="$work/app"; fi
  printf '%s' "$1" | jq -Rs '{username:"slskd",password:.}' >"$work/app/login.json"
  inside wget --no-proxy -S -T 4 -t 1 --header='Content-Type: application/json' \
    --post-file="$path/login.json" -O "$path/result" \
    "$url" 2>"$work/status" || true
  rm -f "$work/app/login.json"
  grep -Eq "HTTP/[0-9.]+ $2 " "$work/status" || { echo "Login did not return $2"; exit 1; }
  if [[ "$2" == 200 ]]; then jq -e '.token | length > 0' "$work/app/result" >/dev/null; fi
  rm -f "$work/app/result"
}
configure "$saved"
start "$replacement" 'YAML file' 1
login "$saved" 200
login "$replacement" 401
stop
start "$replacement" 'command line' 1 --password "$override"
login "$saved" 401
login "$override" 200
stop
configure slskd
start "$replacement" 'temporary bootstrap' 1
login "$replacement" 401
login "$(cat "$secret")" 200
stop
configure ''
start "$replacement" 'environment variable' 0
login "$replacement" 200
stop
start '' 'temporary bootstrap' 0
login "$(cat "$secret")" 200
stop
configure
start "$replacement" 'environment variable' 0
[[ ! -e "$secret" ]]
login "$saved" 401
login "$replacement" 200
stop
echo 'PASS six starts, password precedence, stale login rejection and independent stored API key'
