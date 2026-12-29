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
DEST="$test_root/app"
DATA_DIR="$test_root/data"
CONFIG_DIR="$test_root/etc"
CONFIG_FILE="$CONFIG_DIR/slskd.yml"
SERVICE_FILE="$test_root/slskd.service"
USER=slskd
systemctl() { return 1; }
unset SLSKDN_MIGRATE_FROM_SLSKD
reject() {
  if preflight_install 2>/dev/null; then echo "Unexpectedly accepted $DEST" >&2; exit 1; fi
}
preflight_install
DEST=/ reject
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
if replace_release "$test_root/wrong.dll.zip" 2>/dev/null; then exit 1; fi
grep -qx previous "$DEST/slskd.dll"
replace_release "$test_root/slskd.dll.zip"
grep -qx current "$DEST/slskd.dll"
grep -qx previous "$DEST".previous.*/app/slskd.dll
grep -qx original "$CONFIG_FILE"
