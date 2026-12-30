#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
source "$root/packaging/linux/install-from-release.sh"
# Both downloads have to work as standalone scripts.
helpers() { sed -n '/^# These helpers/,/^# End standalone/p' "$1"; }
diff -u <(helpers "$root/packaging/linux/install-from-release.sh") \
  <(helpers "$root/packaging/proxmox-lxc/setup-inside-ct.sh")

test_root="$(mktemp -d)"
trap 'rm -rf -- "$test_root"' EXIT
(
  cd "$test_root"
  printf 'fixture' > release.zip
  printf 'other' > other.zip
  sha256sum release.zip other.zip > SHA256SUMS.txt
  verify_asset_checksum SHA256SUMS.txt release.zip
  printf 'changed' >> release.zip
  if verify_asset_checksum SHA256SUMS.txt release.zip >/dev/null 2>&1; then
    echo "Installer accepted a mismatched archive" >&2
    exit 1
  fi
  mv release.zip missing.zip
  if verify_asset_checksum SHA256SUMS.txt release.zip >/dev/null 2>&1; then
    echo "Installer accepted an unrelated checksum" >&2
    exit 1
  fi
)
DEST="$test_root/app"
DATA_DIR="$test_root/data"
CONFIG_DIR="$test_root/etc"
CONFIG_FILE="$CONFIG_DIR/slskd.yml"
SERVICE_NAME=slskd
SERVICE_FILE="$test_root/slskd.service"
USER=slskd
SYSTEMCTL_LOG="$test_root/systemctl.log"
UPSTREAM_UNIT_PRESENT=0
systemctl() {
  printf '%s\n' "$*" >> "$SYSTEMCTL_LOG"
  case "$*" in
    'cat slskd.service') [[ "$UPSTREAM_UNIT_PRESENT" == 1 ]] ;;
    'is-active --quiet slskdn-trial.service'|'stop slskdn-trial.service') return 0 ;;
    *) return 1 ;;
  esac
}
unset SLSKDN_MIGRATE_FROM_SLSKD
reject() {
  if preflight_install 2>/dev/null; then echo "Unexpectedly accepted $DEST" >&2; exit 1; fi
}
preflight_install
UPSTREAM_UNIT_PRESENT=1
SERVICE_NAME=slskdn-trial
SERVICE_FILE="$test_root/slskdn-trial.service"
DEST="$test_root/trial-app"
DATA_DIR="$test_root/trial-data"
CONFIG_DIR="$test_root/trial-etc"
CONFIG_FILE="$CONFIG_DIR/slskd.yml"
USER=slskdn-trial
preflight_install
mkdir -p "$CONFIG_DIR" "$DEST"
echo prior > "$DEST/slskd.dll"
echo trial-config > "$CONFIG_FILE"
printf 'Documentation=https://github.com/snapetech-org/slskdN\nExecStart=/usr/bin/dotnet %s/slskd.dll --config %s\n' "$DEST" "$CONFIG_FILE" > "$SERVICE_FILE"
preflight_install
DEST=/ reject
DEST="$test_root/app"
DATA_DIR="$test_root/data"
CONFIG_DIR="$test_root/etc"
CONFIG_FILE="$CONFIG_DIR/slskd.yml"
UPSTREAM_UNIT_PRESENT=0
SERVICE_NAME=slskd
SERVICE_FILE="$test_root/slskd.service"
USER=slskd
DEST="$DATA_DIR/nested" reject
mkdir -p "$CONFIG_DIR" "$DEST"
echo original > "$CONFIG_FILE"
reject
echo unrelated > "$DEST/other"
SLSKDN_MIGRATE_FROM_SLSKD=1 reject
rm "$DEST/other"
echo previous > "$DEST/slskd.dll"
SLSKDN_MIGRATE_FROM_SLSKD=1 preflight_install
ln -s "$test_root" "$DATA_DIR"
SLSKDN_MIGRATE_FROM_SLSKD=1 reject
unlink "$DATA_DIR"
printf 'Documentation=https://github.com/snapetech-org/slskdN\nExecStart=/usr/bin/dotnet %s/slskd.dll --config %s\n' "$DEST" "$CONFIG_FILE" > "$SERVICE_FILE"
preflight_install
python3 - "$test_root" <<'PY'
import sys, zipfile
for name in ("slskd.dll", "wrong.dll"):
    with zipfile.ZipFile(sys.argv[1] + "/" + name + ".zip", "w") as archive:
        archive.writestr(name, "current")
PY
SERVICE_NAME=slskdn-trial
DEST="$test_root/trial-app"
if replace_release "$test_root/wrong.dll.zip" 2>/dev/null; then exit 1; fi
grep -qx prior "$DEST/slskd.dll"
replace_release "$test_root/slskd.dll.zip"
grep -qx current "$DEST/slskd.dll"
grep -qx prior "$DEST".previous.*/app/slskd.dll
grep -qx original "$CONFIG_FILE"
grep -Fxq 'stop slskdn-trial.service' "$SYSTEMCTL_LOG"
if grep -Fxq 'stop slskd.service' "$SYSTEMCTL_LOG"; then
  echo "Installer stopped the upstream/shared unit during an isolated replacement" >&2
  exit 1
fi

bash "$root/scripts/test-linux-installer-preview.sh"
