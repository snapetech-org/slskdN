#!/usr/bin/env bash
set -euo pipefail
source "$(dirname "$0")/../packaging/linux/install-from-release.sh"
scratch="$(mktemp -d)"
trap 'rm -rf -- "$scratch"' EXIT
DEST="$scratch/app"
SERVICE_FILE="$scratch/service"
CONFIG_DIR="$scratch/config"
CONFIG_FILE="$CONFIG_DIR/config"
DATA_DIR="$scratch/data"
ISOLATED_TRIAL=1
mkdir -p "$DEST" "$DATA_DIR" "$CONFIG_DIR"
printf original >"$DEST/slskd.dll"
printf credentials >"$CONFIG_FILE"
printf database >"$DATA_DIR/test.db"
printf unit >"$SERVICE_FILE"
chmod 640 "$CONFIG_FILE"
chmod 710 "$DATA_DIR"
python3 - "$scratch" <<'PY'
from zipfile import ZipFile
import sys
with ZipFile(sys.argv[1]+'/release.zip','w') as archive:
    archive.writestr('slskd.dll', 'upgrade')
PY
systemctl() {
  echo "$1" >>"$scratch/events"
  if [[ "$1" == is-active ]]; then [[ "$active" == 1 ]]; fi
}
fail_install() {
  [[ "$(cat "$DEST/slskd.dll")" == upgrade ]]
  chmod 750 "$DATA_DIR"
  mkdir "$DATA_DIR/downloads"
  chmod 600 "$CONFIG_FILE"
  echo new >"$CONFIG_FILE"
  echo changed >"$SERVICE_FILE"
  if [[ "$active" == 1 ]]; then kill -TERM "$BASHPID"; fi
  return 33
}
for active in 0 1; do
  : >"$scratch/events"
  set +e
  replace_release "$scratch/release.zip" fail_install
  rc=$?
  set -e
  if [[ "$active" == 1 ]]; then
    [[ "$rc" == 143 ]]
    diff -u <(printf '%s\n' is-active stop daemon-reload start) "$scratch/events"
  else
    [[ "$rc" == 33 ]]
    diff -u <(printf '%s\n' is-active daemon-reload) "$scratch/events"
  fi
  [[ "$(cat "$CONFIG_FILE")" == credentials && "$(stat -c %a "$CONFIG_FILE")" == 640 ]]
  [[ "$(cat "$SERVICE_FILE")" == unit && "$(cat "$DEST/slskd.dll")" == original ]]
  [[ "$(cat "$DATA_DIR/test.db")" == database && "$(stat -c %a "$DATA_DIR")" == 710 ]]
  [[ ! -d "$DATA_DIR/downloads" && -z "$(find "$scratch" -name 'app.*' -print -quit)" ]]
done
: >"$scratch/events"
if BUNDLED_RUNTIME=1 replace_release "$scratch/release.zip"; then exit 1; fi
[[ ! -s "$scratch/events" && "$(cat "$DEST/slskd.dll")" == original ]]
echo 'Installer rollback and missing runtime checks passed.'
