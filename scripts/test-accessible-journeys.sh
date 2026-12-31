#!/usr/bin/env bash
# Run from a disposable checkout with dependencies installed and Release and Web builds ready.
set -euo pipefail
cd "$(dirname "$0")/.."
test -s src/web/build/index.html
test -s src/slskd/bin/Release/net11.0/slskd.dll
test "$(id -u)" -ne 0
fixture='ghcr.io/soulfind-dev/soulfind@sha256:82e3a88bd4c48ddf149bd2c3485c1586af5044e28a67969b934a29e34aca6228'
image="slskdn-player-a11y:$(sha256sum scripts/player-a11y/Dockerfile | cut -c1-12)"
if ! docker image inspect "$image" >/dev/null 2>&1; then
  docker build --tag "$image" scripts/player-a11y
fi
work=$(mktemp -d)
source_id=''
peer=''
cleanup() {
  if [[ -n "$peer" ]]; then docker rm -f "$peer" >/dev/null; fi
  if [[ -n "$source_id" ]]; then docker rm "$source_id" >/dev/null; fi
  rm -rf "$work"
}
trap cleanup EXIT
source_id=$(docker create --network none "$fixture")
docker cp "$source_id:/bin/soulfind" "$work/soulfind"
# As in archive-transfer.py, give Soulfind a source address without any external interface.
peer=$(docker run -d --network none --dns 127.0.0.1 --cap-add NET_ADMIN --user 0:0 \
  -v "$work/soulfind:/tmp/soulfind:ro" "$image" bash -ec '
    ip route add default dev lo src 127.0.0.1
    cd /tmp
    exec setpriv --reuid=1000 --regid=1000 --clear-groups ./soulfind')
docker run --rm -i --network "container:$peer" --user "$(id -u):$(id -g)" \
  --shm-size 1g -v "$PWD:/work" -w /work/src/web \
  -e HOME=/tmp/a11y -e XDG_RUNTIME_DIR=/tmp/a11y/run -e DOTNET_PROCESSOR_COUNT=6 \
  -e HEADLESS=false -e SLSKDN_PLAYER_SCREEN_READER=1 -e RUN_ACCESSIBLE_JOURNEYS=1 \
  -e SLSKDN_ORCA_LOG=/tmp/orca.log "$image" bash -ec '
    mkdir -p -m700 "$XDG_RUNTIME_DIR"
    exec dbus-run-session -- xvfb-run -a -s "-screen 0 1600x1100x24" bash -se
  ' <<'SESSION'
set -o pipefail
pulseaudio --start --exit-idle-time=-1
speech-dispatcher --run-daemon --timeout 0
address=$(dbus-send --session --print-reply --dest=org.a11y.Bus /org/a11y/bus org.a11y.Bus.GetAddress | cut -d'"' -f2 | tail -1)
test -n "$address"
export AT_SPI_BUS_ADDRESS="$address" ATSPI_BUS_ADDRESS="$address"
orca --replace --speech-system speechdispatcherfactory --debug-file="$SLSKDN_ORCA_LOG" --debug >/tmp/startup 2>&1 &
for i in {1..60}; do
  if grep -q 'SPEECH OUTPUT:' "$SLSKDN_ORCA_LOG" 2>/dev/null; then break; fi
  sleep 0.25
done
grep -q 'SPEECH OUTPUT:' "$SLSKDN_ORCA_LOG"
./node_modules/.bin/playwright test e2e/accessible-journeys.spec.ts --workers=1 --reporter=line --max-failures=1
SESSION
