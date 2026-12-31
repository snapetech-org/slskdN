#!/bin/bash
# setup-inside-ct.sh — run as root inside a Debian 12 or Ubuntu 22.04 LXC
# Installs self-contained slskdn from GitHub release, systemd unit, and minimal config.
# Does not start the service (edit /etc/slskd/slskd.yml first).

set -eo pipefail

SLSKDN_VERSION="${SLSKDN_VERSION:-}"
DEST="/opt/slskdn"
USER="slskd"
DATA_DIR="/var/lib/slskd"
CONFIG_DIR="/etc/slskd"
CONFIG_FILE="${CONFIG_DIR}/slskd.yml"

if [ "$(id -u)" -ne 0 ]; then
  echo "Run as root (e.g. inside LXC: pct exec <vmid> -- bash -c './setup-inside-ct.sh')"
  exit 1
fi

ISOLATED_TRIAL=1 # No global VPN helper is installed in this container.
BUNDLED_RUNTIME=1
vpn_units=()
SERVICE_NAME="slskd"
SERVICE_FILE="/etc/systemd/system/${SERVICE_NAME}.service"
# These helpers are kept identical in the two standalone installers.
preflight_install() {
  local path
  for path in "$DEST" "$DATA_DIR" "$DATA_DIR/downloads" "$DATA_DIR/incomplete" "$CONFIG_DIR" "$CONFIG_FILE"; do
    if [[ ! "$path" =~ ^/[a-zA-Z0-9._-]+/[a-zA-Z0-9._/-]+$ || "$(realpath -m -- "$path")" != "$path" || -L "$path" ]]; then
      echo "Refusing unsafe or redirected install path: $path" >&2
      return 1
    fi
    case "$path" in
      /usr/*|/bin/*|/sbin/*|/dev/*|/sys/*|/proc/*|/var/lib|/var/log|/etc/systemd|/etc/systemd/*)
        echo "Refusing system path: $path" >&2
        return 1 ;;
    esac
  done
  if [[ "$USER" == root || ! "$USER" =~ ^[a-z_][a-z0-9_-]*$ || -L "$SERVICE_FILE" ||
        "$DATA_DIR/" == "$DEST/"* || "$CONFIG_DIR/" == "$DEST/"* ||
        "$DEST/" == "$DATA_DIR/"* || "$DEST/" == "$CONFIG_DIR/"* ||
        "$CONFIG_DIR/" == "$DATA_DIR/"* || "$DATA_DIR/" == "$CONFIG_DIR/"* ]]; then
    echo "Use a dedicated service account and separate install, config and data directories." >&2
    return 1
  fi
  if [[ -e "$DEST" && ! -f "$DEST/slskd.dll" && -n "$(ls -A -- "$DEST")" ]]; then
    echo "Refusing to replace an unrelated directory: $DEST" >&2
    return 1
  fi
  if [[ -f "$SERVICE_FILE" ]] && grep -Fxq -e "ExecStart=/usr/bin/dotnet $DEST/slskd.dll --config $CONFIG_FILE" \
      -e "ExecStart=$DEST/slskd --config $CONFIG_FILE" "$SERVICE_FILE" &&
      grep -Eq '^Documentation=https://github.com/(snapetech/slskdn|snapetech-org/slskdN)$' "$SERVICE_FILE"; then
    return 0
  fi
  if [[ -e "$SERVICE_FILE" || -e "$CONFIG_FILE" || -e "$DEST/slskd.dll" || -e "$DATA_DIR" ]] ||
      systemctl cat "${SERVICE_NAME}.service" >/dev/null 2>&1; then
    if [[ "${SLSKDN_MIGRATE_FROM_SLSKD:-0}" != 1 ]]; then
      echo "Existing slskd installation or data. Back up first, then set SLSKDN_MIGRATE_FROM_SLSKD=1 to migrate deliberately." >&2
      return 1
    fi
  fi
}

# The daemon stays stopped while mutable installer-owned paths are changed.
# No database or library contents are copied, deleted or migrated here.
finish_release() {
  local rc="$1" path index failed=0
  trap - EXIT
  trap '' HUP INT TERM
  set +e
  if (( rc != 0 )); then
    if (( profile_started )); then
      for path in "${files[@]}"; do
        if [[ -e "$stage/before$path" || -L "$stage/before$path" ]]; then
          mv -Tf -- "$stage/before$path" "$path" || failed=1
        else
          rm -f -- "$path" || failed=1
        fi
      done
      for ((index=${#directories[@]}-1; index>=0; index--)); do
        path="${directories[index]}"
        if [[ -n "${owners[$path]:-}" ]]; then
          chown -- "${owners[$path]}" "$path" && chmod -- "${modes[$path]}" "$path" || failed=1
        elif [[ -d "$path" ]]; then
          rmdir -- "$path" || echo "Keeping nonempty directory: $path" >&2
        fi
      done
    fi
    # Check the move results on disk, including signals between two renames.
    if [[ ! -d "$payload" && -d "$DEST" ]]; then
      mv -T -- "$DEST" "$stage/rejected" || failed=1
    fi
    if [[ -n "$backup" && -d "$backup/app" ]]; then
      mv -T -- "$backup/app" "$DEST" || failed=1
      rmdir -- "$backup" || failed=1
    fi
    if (( profile_started )); then systemctl daemon-reload || failed=1; fi
    if (( restart_previous && !failed )); then systemctl start "${SERVICE_NAME}.service" || failed=1; fi
    if (( failed )); then
      echo "Rollback incomplete. Check $stage and ${backup:-$DEST} before starting the service." >&2
      exit 1
    fi
    echo "Installation interrupted. Restored the prior application state." >&2
  fi
  rm -rf -- "$stage"
  exit "$rc"
}

replace_release() (
  set -e
  local zip="$1" stage payload backup
  mkdir -p -- "$(dirname "$DEST")"
  stage="$(mktemp -d "$DEST.stage.XXXXXXXX")"
  trap 'rm -rf -- "$stage"' EXIT
  payload="$stage/app"
  unzip -q "$zip" -d "$payload"
  if [[ -n "$(find "$payload" -type l -print -quit)" ]]; then
    echo "Unexpected symlink in release archive" >&2
    exit 1
  fi
  if [[ ! -f "$payload/slskd.dll" ]]; then
    if [[ -d "$payload/slskdn-main" ]]; then payload="$payload/slskdn-main"
    elif [[ -d "$payload/slskd" ]]; then payload="$payload/slskd"
    fi
  fi
  if [[ ! -s "$payload/slskd.dll" ]]; then
    echo "Release is missing slskd.dll" >&2
    exit 1
  fi
  chmod -R u+rwX,go+rX,go-w "$payload"
  if [[ "${BUNDLED_RUNTIME:-0}" == 1 ]]; then
    if [[ ! -s "$payload/slskd" || ! -s "$payload/libhostfxr.so" || ! -s "$payload/libcoreclr.so" ]]; then
      echo "Release is missing the self-contained launcher or runtime." >&2
      exit 1
    fi
    chmod 0755 "$payload/slskd"
  fi
  local restart_previous=0 profile_started=0 path
  local -a files=("$CONFIG_FILE" "$SERVICE_FILE") directories=("$CONFIG_DIR" "$DATA_DIR" "$DATA_DIR/downloads" "$DATA_DIR/incomplete")
  local -A owners=() modes=()
  backup=""
  trap 'finish_release "$?"' EXIT
  trap 'exit 129' HUP
  trap 'exit 130' INT
  trap 'exit 143' TERM
  if systemctl is-active --quiet "${SERVICE_NAME}.service"; then
    restart_previous=1
    systemctl stop "${SERVICE_NAME}.service"
  fi
  if [[ -n "${2:-}" ]]; then
    if [[ "${ISOLATED_TRIAL:-1}" == 0 && -x "$payload/vpn-agent/slskdN-vpn-agent" ]]; then
      directories+=(/usr/local/lib/slskdN-vpn-agent /var/lib/slskdN-vpn)
      files+=(/usr/local/lib/slskdN-vpn-agent/slskdN-vpn-agent /usr/local/bin/slskdN-vpn-agent)
      if [[ -d "$payload/vpn-agent/systemd" ]]; then
        for path in "${vpn_units[@]}"; do files+=("/etc/systemd/system/$path"); done
      fi
    fi
    for path in "${directories[@]}"; do
      if [[ -L "$path" || ( -e "$path" && ! -d "$path" ) ]]; then
        echo "Refusing redirected or invalid directory: $path" >&2
        exit 1
      fi
      if [[ -d "$path" ]]; then
        owners[$path]="$(stat -c %u:%g -- "$path")"
        modes[$path]="$(stat -c %a -- "$path")"
      fi
    done
    for path in "${files[@]}"; do
      if [[ -L "$path" && "$path" != /usr/local/bin/slskdN-vpn-agent ]] ||
          [[ -e "$path" && ! -f "$path" ]]; then
        echo "Refusing redirected or invalid file: $path" >&2
        exit 1
      fi
      if [[ -e "$path" || -L "$path" ]]; then
        mkdir -p -- "$stage/before$(dirname "$path")"
        cp -a -- "$path" "$stage/before$path"
      fi
    done
  fi
  if [[ -d "$DEST" ]]; then
    backup="$(mktemp -d "$DEST.previous.XXXXXXXX")"
    mv -T -- "$DEST" "$backup/app"
    echo "Previous binaries kept at $backup/app"
  fi
  mv -T -- "$payload" "$DEST" || exit 1
  if [[ -n "${2:-}" ]]; then
    profile_started=1
    "$2"
  fi
)
# End standalone helpers.

preflight_install

resolve_release_tag() {
  local latest_json
  latest_json="$(wget -qO- https://api.github.com/repos/snapetech-org/slskdN/releases/latest)"
  local latest_tag
  latest_tag="$(echo "$latest_json" | sed -n 's/.*"tag_name":[[:space:]]*"\([^"]*\)".*/\1/p' | head -n 1)"
  if [ -z "$latest_tag" ]; then
    echo "Unable to resolve latest release tag from GitHub API" >&2
    exit 1
  fi

  echo "$latest_tag"
}

download_asset() {
  local release_tag="$1"
  local zip_name="$2"
  local destination="$3"

  local url="https://github.com/snapetech-org/slskdN/releases/download/${release_tag}/${zip_name}"
  if wget -q -O "$destination" "$url"; then
    echo "$url"
  else
    return 1
  fi
}

download_checksums() {
  local release_tag="$1"
  local destination="$2"
  local url="https://github.com/snapetech-org/slskdN/releases/download/${release_tag}/SHA256SUMS.txt"

  wget -q -O "$destination" "$url"
}

verify_asset_checksum() {
  local checksum_file="$1"
  local asset_name="$2"

  if [ ! -s "$checksum_file" ]; then
    echo "Missing SHA256SUMS.txt for release ${SLSKDN_VERSION}; refusing to install unverified artifact." >&2
    exit 1
  fi

  # Require exactly one checksum for the selected file. Another valid file
  # in the same directory cannot stand in for a missing download.
  awk -v asset="$asset_name" '
    NF == 2 && ($2 == asset || $2 == "*" asset) {
      count++
      print $1 "  " asset
    }
    END { if (count != 1) exit 1 }
  ' "$checksum_file" | sha256sum --check --strict -
}

echo "Public DHT discovery can expose your IP address and port. Review discovery settings before starting."
echo "[1/7] Installing prerequisites for the self-contained slskdN release…"
apt-get update -qq
apt-get install -y -qq wget ca-certificates unzip yt-dlp libgcc-s1 libgssapi-krb5-2 libstdc++6 zlib1g libicu-dev libssl-dev

if [ -z "$SLSKDN_VERSION" ]; then
  SLSKDN_VERSION="$(resolve_release_tag)"
fi

echo "[2/7] Downloading slskdn ${SLSKDN_VERSION}…"
work_dir="$(mktemp -d)"
trap 'rm -rf -- "$work_dir"' EXIT
cd "$work_dir"

ZIP_CANDIDATES=(
  "slskdn-main-linux-glibc-x64.zip"
  "slskdn-main-linux-x64.zip"
  "slskdn-${SLSKDN_VERSION//-slskdn/.}-linux-x64.zip"
  "slskdn-${SLSKDN_VERSION}-linux-x64.zip"
)

ZIP=""
RESOLVED_RELEASE_TAG=""
RELEASE_TAGS=(
  "$SLSKDN_VERSION"
  "${SLSKDN_VERSION//.slskdn./-slskdn.}"
)

for release_tag in "${RELEASE_TAGS[@]}"; do
  for candidate in "${ZIP_CANDIDATES[@]}"; do
    # Skip duplicate zip candidate entries
    if [ -n "$ZIP" ]; then
      break 2
    fi
    if download_asset "$release_tag" "$candidate" "$candidate"; then
      ZIP="$candidate"
      RESOLVED_RELEASE_TAG="$release_tag"
      break
    else
      echo "[2/7] Candidate not found: ${candidate} from ${release_tag}"
    fi
  done
done

if [ -z "$ZIP" ]; then
  echo "Download failed for ${SLSKDN_VERSION}: all candidate asset names were not found"
  exit 1
fi

echo "[2/7] Downloaded ${ZIP}"
download_checksums "$RESOLVED_RELEASE_TAG" SHA256SUMS.txt
verify_asset_checksum SHA256SUMS.txt "$ZIP"

echo "[3/7] Extracting to ${DEST}…"
configure_install() {
echo "[4/7] Creating slskd user and directories…"
id -u "$USER" >/dev/null 2>&1 || useradd -r -s /usr/sbin/nologin -d "$DATA_DIR" "$USER"
mkdir -p "$CONFIG_DIR"
install -d -m 0750 -o "$USER" -g "$USER" "$DATA_DIR" "$DATA_DIR/downloads" "$DATA_DIR/incomplete"

echo "[5/7] Installing minimal config…"
if [ ! -f "$CONFIG_FILE" ]; then
  (umask 077
  cat > "$CONFIG_FILE" << 'CFG'
# slskd configuration — edit: soulseek.username, soulseek.password, shares.directories
# See https://github.com/snapetech-org/slskdN for full options

soulseek:
  username:
  password:
  description: slskd user

directories:
  downloads: /var/lib/slskd/downloads
  incomplete: /var/lib/slskd/incomplete

web:
  port: 5030
  address: 127.0.0.1
  https:
    disabled: true
  # authentication:
  #   username: slskd
  #   password: ""  # choose a unique Web UI password

# shares:
#   directories:
#     - /path/to/music

# serilog:
#   minimum_level: Information
CFG
  )
  echo "Created $CONFIG_FILE — please set soulseek.username and soulseek.password"
else
  echo "Config already exists: $CONFIG_FILE"
fi
chown "${USER}:${USER}" "$CONFIG_FILE"
chmod 600 "$CONFIG_FILE"

echo "[6/7] Installing systemd unit…"
cat > /etc/systemd/system/slskd.service << 'SVC'
[Unit]
Description=slskdN - unofficial slskd fork for Soulseek
Documentation=https://github.com/snapetech-org/slskdN
After=network-online.target
Wants=network-online.target

[Service]
Type=simple
User=slskd
Group=slskd
ExecStart=/opt/slskdn/slskd --config /etc/slskd/slskd.yml
WorkingDirectory=/var/lib/slskd
Environment="HOME=/var/lib/slskd"
UMask=0027
Restart=on-failure
RestartSec=10

NoNewPrivileges=yes
ProtectSystem=full
PrivateTmp=yes
ReadWritePaths=/var/lib/slskd /etc/slskd

[Install]
WantedBy=multi-user.target
SVC
systemctl daemon-reload
}
replace_release "$ZIP" configure_install

echo "[7/7] Done."
echo ""
echo "Next:"
echo "  1. Edit config:  nano $CONFIG_FILE"
echo "     Set a unique web.authentication.password before starting."
echo "     Also set soulseek.username and soulseek.password if you want to connect."
echo "     Sign in as slskd unless you set web.authentication.username."
echo "     Use the Web UI password you chose. Soulseek credentials are separate."
echo "  First login and temporary-password recovery:"
echo "     https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#first-run"
echo "  2. Start:       systemctl enable --now slskd"
echo "  3. Web UI:      http://127.0.0.1:5030 (use an SSH tunnel or explicitly configure web.address)"
echo "  4. Soulseek:    review inbound access before forwarding port 50300"
echo ""
