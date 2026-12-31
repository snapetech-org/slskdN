#!/usr/bin/env bash
set -euo pipefail

SLSKDN_VERSION="${SLSKDN_VERSION:-}"
DEST="${SLSKDN_DEST:-/opt/slskdn}"
USER="${SLSKDN_USER:-slskd}"
DATA_DIR="${SLSKDN_DATA_DIR:-/var/lib/slskd}"
CONFIG_DIR="${SLSKDN_CONFIG_DIR:-/etc/slskd}"
CONFIG_FILE="${CONFIG_DIR}/slskd.yml"
SERVICE_NAME="${SLSKDN_SERVICE_NAME:-slskd}"
SERVICE_FILE="/etc/systemd/system/${SERVICE_NAME}.service"
WEB_PORT="${SLSKDN_WEB_PORT:-5030}"
SOULSEEK_PORT="${SLSKDN_SOULSEEK_PORT:-50300}"
BUNDLED_RUNTIME=0
ISOLATED_TRIAL=0
INSTALL_PREVIEW=0
SKIP_PUBLIC_DHT=0

configure_isolated_trial() {
  DEST="/opt/slskdn-trial"
  USER="slskdn-trial"
  DATA_DIR="/var/lib/slskdn-trial"
  CONFIG_DIR="/etc/slskdn-trial"
  CONFIG_FILE="${CONFIG_DIR}/slskd.yml"
  SERVICE_NAME="slskdn-trial"
  SERVICE_FILE="/etc/systemd/system/${SERVICE_NAME}.service"
  WEB_PORT="5032"
  SOULSEEK_PORT="50310"
  ISOLATED_TRIAL=1
}

validate_install_options() {
  local port
  if [[ ! "$SERVICE_NAME" =~ ^[a-zA-Z0-9_.@-]+$ ]]; then
    echo "Invalid systemd service name: $SERVICE_NAME" >&2
    return 1
  fi
  for port in "$WEB_PORT" "$SOULSEEK_PORT"; do
    if [[ ! "$port" =~ ^[0-9]{1,5}$ ]] || ((port < 1 || port > 65535)); then
      echo "Invalid install port: $port (expected 1..65535)" >&2
      return 1
    fi
  done
}

print_discovery_notice() {
  echo "Public BitTorrent DHT discovery is on by default. Peers can learn your IP address and port."
  if [[ "$SKIP_PUBLIC_DHT" == 1 ]]; then
    echo "New configuration will skip public DHT discovery (dht.lan_only=true)."
  else
    echo "For a fresh install, add --skip-public-dht. For an existing configuration, set lan_only: true under dht before starting."
  fi
  echo "Known peers can still connect. Mesh STUN and local advertising have separate switches."
  echo "After startup, use System > Security & Trust > Policies, select Save DHT and restart if prompted."
}

print_install_plan() {
  local install_mode="standard install"
  if [[ "$ISOLATED_TRIAL" == 1 ]]; then install_mode="isolated trial"; fi
  echo "slskdN ${install_mode} preview (read-only; no changes will be made)"
  echo "Release: ${SLSKDN_VERSION:-latest stable, resolved when installation runs}"
  echo "Service: ${SERVICE_NAME} (${SERVICE_FILE})"
  echo "Service account: ${USER}"
  echo "Install directory: ${DEST}"
  echo "Configuration: ${CONFIG_FILE}"
  echo "State and downloads: ${DATA_DIR}"
  echo "Web UI port: ${WEB_PORT}"
  echo "Soulseek and shared DHT port: ${SOULSEEK_PORT}/tcp and ${SOULSEEK_PORT}/udp"
  echo "System changes on install: .NET runtime and prerequisites; distro package metadata may be refreshed."
  if [[ "$ISOLATED_TRIAL" == 1 ]]; then
    echo "The existing slskd.service, /etc/slskd and /var/lib/slskd are not targeted."
    echo "The system-wide optional slskdN VPN agent and its units are skipped for this trial."
    echo "Use a separate Soulseek login if the existing instance is currently connected."
  else
    echo "The shared slskd.service, /etc/slskd and /var/lib/slskd may be migrated after explicit opt-in."
    echo "The optional VPN agent installs system-wide helper files and units when included in the release."
  fi
  echo ""
  print_discovery_notice
  echo "Preview complete. Re-run without --preview to install."
}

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

resolve_release_tag() {
  local requested="$1"
  if [ -n "$requested" ]; then
    echo "$requested"
    return
  fi

  local latest_json latest_tag
  latest_json="$(wget -qO- https://api.github.com/repos/snapetech-org/slskdN/releases/latest)"
  latest_tag="$(echo "$latest_json" | sed -n 's/.*"tag_name":[[:space:]]*"\([^"]*\)".*/\1/p' | head -n 1)"
  if [ -z "$latest_tag" ]; then
    echo "Unable to resolve latest release tag from GitHub API" >&2
    exit 1
  fi

  echo "$latest_tag"
}

detect_asset_candidates() {
  local arch
  arch="$(uname -m)"

  case "$arch" in
    x86_64|amd64)
      printf '%s\n' \
        'slskdn-main-linux-glibc-x64.zip' \
        'slskdn-main-linux-x64.zip' \
        "slskdn-${SLSKDN_VERSION//-slskdn/.}-linux-x64.zip" \
        "slskdn-${SLSKDN_VERSION}-linux-x64.zip"
      ;;
    aarch64|arm64)
      printf '%s\n' \
        'slskdn-main-linux-glibc-arm64.zip' \
        'slskdn-main-linux-arm64.zip' \
        "slskdn-${SLSKDN_VERSION//-slskdn/.}-linux-arm64.zip" \
        "slskdn-${SLSKDN_VERSION}-linux-arm64.zip"
      ;;
    *)
      echo "Unsupported architecture: $arch" >&2
      exit 1
      ;;
  esac
}

download_asset() {
  local release_tag="$1"
  local asset_name="$2"
  local destination="$3"
  local url="https://github.com/snapetech-org/slskdN/releases/download/${release_tag}/${asset_name}"

  if wget -q -O "$destination" "$url"; then
    echo "$url"
    return 0
  fi

  rm -f "$destination"
  return 1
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

resolve_dotnet_apt_source() {
  local distro_id="$1"
  local distro_version="$2"
  local distro_codename="$3"
  local ubuntu_codename="$4"

  if [ "$distro_id" = "linuxmint" ]; then
    case "$ubuntu_codename" in
      noble)
        printf 'ubuntu 24.04 noble backports\n'
        ;;
      jammy)
        printf 'ubuntu 22.04 jammy backports\n'
        ;;
      *)
        echo "Unsupported Linux Mint Ubuntu base: ${ubuntu_codename:-unknown}" >&2
        return 1
        ;;
    esac
  elif [ "$distro_id" = "ubuntu" ]; then
    printf '%s %s %s backports\n' "$distro_id" "$distro_version" "$distro_codename"
  else
    printf '%s %s %s microsoft\n' "$distro_id" "$distro_version" "$distro_codename"
  fi
}

# Only migrate the exact single-source file emitted by the old installer.
# Never alter global trust or silently truncate administrator additions.
write_scoped_feed() (
  set -euo pipefail
  local key="$1" expected="$2" name="$3" repo="$4" suite="$5" arch="$6"
  local root="$7" line legacy old list keyring staged fingerprint
  keyring="$root/keyrings/$name.gpg"
  list="$root/sources.list.d/$name.list"
  legacy="$root/sources.list.d/microsoft.list"
  line="deb [${arch:+arch=$arch }signed-by=$keyring] $repo $suite main"
  if [[ "$name" == slskdn-microsoft && -f "$legacy" ]] && grep -Fq -- "$repo" "$legacy"; then
    old="deb [arch=$arch] $repo $suite main"
    if [[ -L "$legacy" || -e "$list" || -L "$list" ]] ||
       ! { cmp -s "$legacy" <(printf '%s\n' "$old") || cmp -s "$legacy" <(printf '%s\n' "$line"); }; then
      echo "Review $legacy before upgrading. Keep only one scoped entry for $repo." >&2
      exit 1
    fi
    list="$legacy"
  fi
  if [[ -L "$keyring" || -L "$list" || -L "$root/keyrings" || -L "$root/sources.list.d" ]]; then
    echo "Refusing redirected APT files." >&2
    exit 1
  fi
  if [[ "$list" != "$legacy" && -e "$list" ]] && ! cmp -s "$list" <(printf '%s\n' "$line"); then
    echo "Review existing $list before upgrading. Its contents were not changed." >&2
    exit 1
  fi
  fingerprint="$(printf '%s\n' "$key" | gpg --batch --show-keys --with-colons |
    awk -F: '$1 == "pub" { primary = 1 } $1 == "fpr" && primary { print $10; primary = 0 }')"
  if [[ "$fingerprint" != "$expected" ]]; then
    echo "Unable to verify the $name package signing key." >&2
    exit 1
  fi
  if [[ ! -d "$root/keyrings" ]]; then mkdir -m 0755 "$root/keyrings"; fi
  staged="$(mktemp -d "$root/.slskdn-apt.XXXXXXXX")"
  trap 'rm -rf -- "$staged"' EXIT
  printf '%s\n' "$key" | gpg --batch --dearmor -o "$staged/key.gpg"
  printf '%s\n' "$line" >"$staged/feed.list"
  chmod 0644 "$staged/key.gpg" "$staged/feed.list"
  mv -T -- "$staged/key.gpg" "$keyring"
  mv -T -- "$staged/feed.list" "$list"
)

check_mint_source() {
  if [[ -f "$1" ]] && grep -E '^[[:space:]]*deb(-src)?[[:space:]]' "$1" | grep -F 'packages.microsoft.com/linuxmint/' >/dev/null; then
    echo "Review the obsolete Linux Mint entry in $1. Disable only that entry before continuing." >&2
    return 1
  fi
}

install_dotnet_runtime() {
  . /etc/os-release
  if [[ "$ID" == linuxmint ]]; then
    check_mint_source /etc/apt/sources.list.d/microsoft.list
  fi

  local package_source
  package_source="$(resolve_dotnet_apt_source "$ID" "$VERSION_ID" "${VERSION_CODENAME:-}" "${UBUNTU_CODENAME:-}")"
  local repo_id repo_version codename feed
  read -r repo_id repo_version codename feed <<< "$package_source"

  apt-get update -qq
  apt-get install -y -qq wget ca-certificates unzip gpg

  if [ "$feed" = "microsoft" ]; then
    local signing_key_url expected_fingerprint signing_key
    signing_key_url="https://packages.microsoft.com/keys/microsoft.asc"
    expected_fingerprint="BC528686B50D79E339D3721CEB3E94ADBE1229CF"
    if [ "$repo_id" = "debian" ] && dpkg --compare-versions "$repo_version" ge "13"; then
      signing_key_url="https://packages.microsoft.com/keys/microsoft-2025.asc"
      expected_fingerprint="AA86F75E427A19DD33346403EE4D7792F748182B"
    fi
    signing_key="$(wget -qO- "$signing_key_url")"
    write_scoped_feed "$signing_key" "$expected_fingerprint" slskdn-microsoft \
      "https://packages.microsoft.com/${repo_id}/${repo_version}/prod" "$codename" "$(dpkg --print-architecture)" /etc/apt
    apt-get update -qq
  elif [[ -e /etc/apt/sources.list.d/slskdn-dotnet-backports.list ]] || ! apt-cache show aspnetcore-runtime-11.0 >/dev/null 2>&1; then
    local ppa_key=45A3F127159BE9E5017811C62125B164E8E5D3FA
    local signing_key
    signing_key="$(wget -qO- "https://keyserver.ubuntu.com/pks/lookup?op=get&search=0x${ppa_key}")"
    write_scoped_feed "$signing_key" "$ppa_key" slskdn-dotnet-backports \
      https://ppa.launchpadcontent.net/dotnet/backports/ubuntu "$codename" "" /etc/apt
    apt-get update -qq
  fi

  apt-get install -y -qq aspnetcore-runtime-11.0 yt-dlp
}

check_discovery_target() {
  if [[ "$SKIP_PUBLIC_DHT" == 1 && ( -e "$CONFIG_FILE" || -L "$CONFIG_FILE" ) ]]; then
    echo "--skip-public-dht requires a new configuration. Set lan_only: true under dht in $CONFIG_FILE before startup." >&2
    return 1
  fi
}

write_default_config() {
  check_discovery_target || return 1
  local dht_prefix="# " lan_only=false
  if [[ "$SKIP_PUBLIC_DHT" == 1 ]]; then
    dht_prefix=""
    lan_only=true
  fi
  if [ -f "$CONFIG_FILE" ]; then
    echo "Config already exists: $CONFIG_FILE"
    return
  fi

  cat > "$CONFIG_FILE" <<CFG
# slskd configuration — edit: soulseek.username, soulseek.password, shares.directories
# See https://github.com/snapetech-org/slskdN for full options

soulseek:
  username:
  password:
  description: slskd user
  listen_port: ${SOULSEEK_PORT}

directories:
  downloads: ${DATA_DIR}/downloads
  incomplete: ${DATA_DIR}/incomplete

web:
  port: ${WEB_PORT}
  address: 127.0.0.1
  authentication:
    # username: slskd
    # password: ""
  https:
    disabled: true

# Public BitTorrent DHT rendezvous is enabled by default. Peers can learn
# your public IP and port. Skip public DHT discovery in System > Security & Trust >
# Policies and select Save DHT, or set lan_only: true below to skip public
# discovery. Set enabled: false under dht to stop rendezvous. When changing
# YAML manually, restart the daemon; in the UI, restart when it reports pending.
# The shared peer ports are ${SOULSEEK_PORT}/tcp and ${SOULSEEK_PORT}/udp.
# If a VPN rewrites public ports, set
# advertised_overlay_port manually or use vpn_port_sync after enabling the VPN
# integration.
${dht_prefix}dht:
#   enabled: true
${dht_prefix}  lan_only: ${lan_only}
#   advertised_overlay_port: 0
#   vpn_port_sync: disabled
#   dht_port: ${SOULSEEK_PORT}

# integrations:
#   vpn:
#     enabled: false
#     port_forwarding: false
#     gluetun:
#       url: http://127.0.0.1:8010
CFG

  chown "${USER}:${USER}" "$CONFIG_FILE"
  echo "Created $CONFIG_FILE"
  echo "Before starting, edit $CONFIG_FILE under web.authentication."
  echo 'Uncomment the password line and put a unique Web UI password between the quotes.'
  echo "First login: http://127.0.0.1:${WEB_PORT} as slskd with the Web UI password you chose."
  echo "Soulseek credentials are separate. Set soulseek.username and soulseek.password to connect."
}

write_systemd_unit() {
  cat > "$SERVICE_FILE" <<SVC
[Unit]
Description=slskdN - unofficial slskd fork for Soulseek
Documentation=https://github.com/snapetech-org/slskdN
After=network-online.target
Wants=network-online.target

[Service]
Type=simple
User=${USER}
Group=${USER}
ExecStart=/usr/bin/dotnet ${DEST}/slskd.dll --config ${CONFIG_FILE}
WorkingDirectory=${DATA_DIR}
Environment="HOME=${DATA_DIR}"
Environment="DOTNET_ROOT=/usr/share/dotnet"
UMask=0027
Restart=on-failure
RestartSec=10

NoNewPrivileges=yes
ProtectSystem=full
PrivateTmp=yes
ReadWritePaths=${DATA_DIR} ${CONFIG_DIR}

[Install]
WantedBy=multi-user.target
SVC

  systemctl daemon-reload
}

vpn_units=(
  slskdN-vpn-split.service
  slskdN-vpn-ingress.service
  slskdN-vpn-ingress-renew.service
  slskdN-vpn-ingress-renew.timer
  slskdN-vpn-gluetun-compat.service
  slskdN-vpn-watchdog.service
  slskdN-vpn-watchdog.timer
)

install_vpn_agent_payload() {
  local agent_root="${DEST}/vpn-agent"
  local agent_bin="${agent_root}/slskdN-vpn-agent"
  local unit unit_name

  if [ ! -x "$agent_bin" ]; then
    echo "VPN agent payload not present in this release asset; skipping VPN helper install."
    return
  fi

  install -d -m 0755 /usr/local/lib/slskdN-vpn-agent
  install -m 0755 "$agent_bin" /usr/local/lib/slskdN-vpn-agent/slskdN-vpn-agent
  ln -sfn /usr/local/lib/slskdN-vpn-agent/slskdN-vpn-agent /usr/local/bin/slskdN-vpn-agent

  if [ -d "${agent_root}/systemd" ]; then
    for unit_name in "${vpn_units[@]}"; do
      unit="/etc/systemd/system/${unit_name}"
      install -D -m 0644 "${agent_root}/systemd/${unit_name}" "$unit"
      sed -i "/^\\[Install\\]/,\$! s/slskdN\\.service/slskd.service/g" "$unit"
    done
  fi

  install -d -m 0755 /var/lib/slskdN-vpn
  systemctl daemon-reload
}

configure_install() {
  if [[ "$ISOLATED_TRIAL" == 1 ]]; then
    echo "[4/7] Skipping system-wide VPN agent installation for isolated trial..."
  else
    install_vpn_agent_payload
  fi

  echo "[4/7] Creating service account and directories..."
  id -u "$USER" >/dev/null 2>&1 || useradd -r -s /usr/sbin/nologin -d "$DATA_DIR" "$USER"
  mkdir -p "$CONFIG_DIR"
  install -d -m 0750 -o "$USER" -g "$USER" "$DATA_DIR" "$DATA_DIR/downloads" "$DATA_DIR/incomplete"

  echo "[5/7] Installing config..."
  (umask 077; write_default_config)
  chown "${USER}:${USER}" "$CONFIG_FILE"
  chmod 600 "$CONFIG_FILE"

  echo "[6/7] Installing systemd unit..."
  write_systemd_unit
}

main() {
  local arg isolated_requested=0
  for arg in "$@"; do
    case "$arg" in
      --isolated-trial) isolated_requested=1 ;;
      --preview) INSTALL_PREVIEW=1 ;;
      --skip-public-dht) SKIP_PUBLIC_DHT=1 ;;
      --help|-h)
        cat <<'USAGE'
Usage: install-linux-release.sh [--preview] [--isolated-trial] [--skip-public-dht]

  --skip-public-dht  Skip public DHT discovery in a new configuration only.
  --preview          Print the exact selected service, account, paths and ports.
  --isolated-trial   Use slskdn-trial service/account/config/data and separate ports.

The isolated trial does not replace or stop slskd.service, reuse its config or
data, or install the optional system-wide VPN agent. Preview does not require
root, access the network, or modify files.
USAGE
        print_discovery_notice
        return 0 ;;
      *) echo "Unknown argument: $arg" >&2; return 2 ;;
    esac
  done
  if [[ "$isolated_requested" == 1 ]]; then configure_isolated_trial; fi
  if ! validate_install_options; then return 2; fi
  if [[ "$INSTALL_PREVIEW" == 1 ]]; then
    print_install_plan
    return 0
  fi

  if [ "$(id -u)" -ne 0 ]; then
    echo "Run as root." >&2
    exit 1
  fi

  check_discovery_target || return 2
  print_discovery_notice
  preflight_install
  echo "[1/7] Installing .NET runtime 11.0 and prerequisites..."
  install_dotnet_runtime

  SLSKDN_VERSION="$(resolve_release_tag "$SLSKDN_VERSION")"

  echo "[2/7] Downloading slskdn ${SLSKDN_VERSION}..."
  work_dir="$(mktemp -d)"
  trap 'rm -rf -- "$work_dir"' EXIT
  cd "$work_dir"

  local zip=""
  local release_tag
  local resolved_release_tag=""
  for release_tag in "$SLSKDN_VERSION" "${SLSKDN_VERSION//.slskdn./-slskdn.}"; do
    while IFS= read -r candidate; do
      if download_asset "$release_tag" "$candidate" "$candidate" >/dev/null; then
        zip="$candidate"
        resolved_release_tag="$release_tag"
        break 2
      fi
    done < <(detect_asset_candidates)
  done

  if [ -z "$zip" ]; then
    echo "Download failed for ${SLSKDN_VERSION}: no matching Linux release asset found" >&2
    exit 1
  fi

  local checksum_file="SHA256SUMS.txt"
  download_checksums "$resolved_release_tag" "$checksum_file"
  verify_asset_checksum "$checksum_file" "$zip"

  echo "[3/7] Replacing installed tree at ${DEST}..."
  replace_release "$zip" configure_install

  echo "[7/7] Done."
  echo
  echo "Installed release ${SLSKDN_VERSION} to ${DEST}."
  echo "Installed systemd unit: ${SERVICE_NAME}.service (not started)."
  echo "After setting a persistent Web UI password, start it with: sudo systemctl enable --now ${SERVICE_NAME}.service"
  echo "First login and temporary-password recovery: https://github.com/snapetech-org/slskdN/blob/main/docs/getting-started.md#first-run"
  if [[ "$ISOLATED_TRIAL" == 1 ]]; then
    echo "The system-wide VPN agent was skipped. Configure VPN routing separately before enabling it for this trial."
  else
    echo "The optional Linux VPN agent is installed but not active; it is native Linux software and does not use Wine."
    echo "To set it up, first configure the VPN integration in ${CONFIG_FILE}, then follow ${DEST}/vpn-agent/GETTING_STARTED.md and run: sudo ${DEST}/vpn-agent/install.sh"
    echo "Verify how the VPN routes DNS, TCP and UDP before connecting. Installing the helper alone does not guarantee coverage."
  fi
  echo "Web UI: http://127.0.0.1:${WEB_PORT} (HTTPS is disabled unless you configure it)."
}

if [[ "${BASH_SOURCE[0]}" == "$0" ]]; then
  main "$@"
fi
