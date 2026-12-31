#!/usr/bin/env bash
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
source "$root/packaging/linux/install-from-release.sh"
test_root="$(mktemp -d)"
trap 'rm -rf -- "$test_root"' EXIT

trial_plan="$(
  SLSKDN_VERSION=2026121619-slskdn.362 \
  SLSKDN_DEST=/opt/slskdn \
  SLSKDN_USER=slskd \
  SLSKDN_DATA_DIR=/var/lib/slskd \
  SLSKDN_CONFIG_DIR=/etc/slskd \
  SLSKDN_SERVICE_NAME=slskd \
  SLSKDN_WEB_PORT=5030 \
  SLSKDN_SOULSEEK_PORT=50300 \
  main --preview --isolated-trial
)"
grep -Fqx 'Service: slskdn-trial (/etc/systemd/system/slskdn-trial.service)' <<< "$trial_plan"
grep -Fqx 'Service account: slskdn-trial' <<< "$trial_plan"
grep -Fqx 'Install directory: /opt/slskdn-trial' <<< "$trial_plan"
grep -Fqx 'Configuration: /etc/slskdn-trial/slskd.yml' <<< "$trial_plan"
grep -Fqx 'State and downloads: /var/lib/slskdn-trial' <<< "$trial_plan"
grep -Fqx 'Web UI port: 5032' <<< "$trial_plan"
grep -Fqx 'Soulseek and shared DHT port: 50310/tcp and 50310/udp' <<< "$trial_plan"
grep -Fq 'existing slskd.service, /etc/slskd and /var/lib/slskd are not targeted' <<< "$trial_plan"
grep -Fq 'VPN agent and its units are skipped' <<< "$trial_plan"
[[ "$trial_plan" == *'read-only; no changes will be made'* ]]

standard_plan="$(main --preview)"
grep -Fqx 'Service: slskd (/etc/systemd/system/slskd.service)' <<< "$standard_plan"
grep -Fqx 'Service account: slskd' <<< "$standard_plan"
grep -Fqx 'Install directory: /opt/slskdn' <<< "$standard_plan"
grep -Fqx 'Configuration: /etc/slskd/slskd.yml' <<< "$standard_plan"
grep -Fqx 'State and downloads: /var/lib/slskd' <<< "$standard_plan"

(
  DEST="$test_root/preview-app"
  USER="$(id -un)"
  DATA_DIR="$test_root/preview-data"
  CONFIG_DIR="$test_root/preview-etc"
  CONFIG_FILE="$CONFIG_DIR/slskd.yml"
  SERVICE_NAME=slskd
  SERVICE_FILE="$test_root/preview-slskd.service"
  WEB_PORT=5030
  SOULSEEK_PORT=50300
  INSTALL_PREVIEW=0
  main --preview >/dev/null
  [[ ! -e "$DEST" && ! -e "$DATA_DIR" && ! -e "$CONFIG_DIR" && ! -e "$SERVICE_FILE" ]]
)

SERVICE_NAME='../outside-systemd'
if main --preview >/dev/null 2>&1; then
  echo 'Preview accepted a path-like systemd unit name' >&2
  exit 1
fi
SERVICE_NAME=slskd
WEB_PORT=70000
if main --preview >/dev/null 2>&1; then
  echo 'Preview accepted an out-of-range port' >&2
  exit 1
fi
WEB_PORT=5030

CONFIG_DIR="$test_root/config"
CONFIG_FILE="$CONFIG_DIR/slskd.yml"
DATA_DIR="$test_root/data"
USER="$(id -un)"
WEB_PORT=5032
SOULSEEK_PORT=50310
mkdir -p "$CONFIG_DIR"
write_default_config >/dev/null
grep -Fxq '  listen_port: 50310' "$CONFIG_FILE"
grep -Fxq "  downloads: $test_root/data/downloads" "$CONFIG_FILE"
grep -Fxq '  port: 5032' "$CONFIG_FILE"
grep -Fxq '  address: 127.0.0.1' "$CONFIG_FILE"
grep -Fq '# Public BitTorrent DHT rendezvous is enabled by default.' "$CONFIG_FILE"
grep -Fxq '# The shared peer ports are 50310/tcp and 50310/udp.' "$CONFIG_FILE"

grep -Fq -- '--skip-public-dht' <<< "$standard_plan"
grep -Fq 'IP address and port' <<< "$standard_plan"
grep -Fq 'STUN' <<< "$trial_plan"
grep -Fqx '#   lan_only: false' "$CONFIG_FILE"
cp "$CONFIG_FILE" "$test_root/before"
(
  main --preview --skip-public-dht >"$test_root/plan"
  grep -Fq 'dht.lan_only=true' "$test_root/plan"
  if write_default_config 2>/dev/null; then
    echo 'The opt-out silently accepted an existing configuration' >&2
    exit 1
  fi
  cmp "$CONFIG_FILE" "$test_root/before"
  CONFIG_FILE="$test_root/fresh.yml"
  write_default_config >/dev/null
  grep -Fxq 'dht:' "$CONFIG_FILE"
  grep -Fxq '  lan_only: true' "$CONFIG_FILE"
)

printf 'Linux installer preview is read-only and trial paths/config are isolated.\n'
