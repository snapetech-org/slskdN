#!/usr/bin/env bash
# Run only inside a fresh, network-isolated container created by this wrapper.
set -euo pipefail
[[ $# == 4 || $# == 5 ]] || { echo "Usage: $0 LOCAL_UBUNTU_IMAGE_ID PACKAGE.deb ICU.deb VERSION [PREVIOUS.deb]" >&2; exit 2; }
image="$1"
[[ "$image" =~ ^sha256:[a-f0-9]{64}$ && -f "$2" && -f "$3" ]] || exit 2
previous=()
if [[ $# == 5 ]]; then
  test -f "$5"
  sha256sum "$5"
  previous=(-v "$(realpath "$5"):/previous.deb:ro")
fi
sha256sum "$2" "$3"
docker run --rm -i --network none --pull never "${previous[@]}" \
  -v "$(realpath "$2"):/candidate.deb:ro" -v "$(realpath "$3"):/icu.deb:ro" \
  -v "$(realpath "$(dirname "$0")/../packaging/smoke/version-match.sh"):/version-match.sh:ro" \
  "$image" bash -s -- "$4" <<'GUEST'
set -euo pipefail
source /etc/os-release
source /version-match.sh
[[ "$ID" == ubuntu && "$VERSION_CODENAME" =~ ^(jammy|noble)$ ]]
echo "$PRETTY_NAME $(dpkg --print-architecture)"
if dpkg-query -W slskdn >/dev/null 2>&1; then exit 1; fi
[[ "$(dpkg-deb -f /candidate.deb Package)" == slskdn ]]
dpkg-deb -e /candidate.deb /control
# Inspect generated scripts too. A container without systemd can hide automatic starts.
if grep -E 'deb-systemd-invoke .*slskd|_dh_action=start' /control/postinst; then
  echo "Automatic activation in postinst" >&2
  exit 1
fi
config=/etc/slskd/slskd.yml
units() { find /etc/systemd -type l -name 'slskd*' -printf '%p %l\n' | sort; }
dpkg -i /icu.deb
if [[ -f /previous.deb ]]; then
  [[ "$(dpkg-deb -f /previous.deb Package)" == slskdn ]]
  dpkg --compare-versions "$(dpkg-deb -f /previous.deb Version)" lt "$(dpkg-deb -f /candidate.deb Version)"
  dpkg -i /previous.deb >/previous-install
  printf '\n# Operator override retained on upgrade\n' >>"$config"
  sha256sum "$config" >/before
  units >/before-units
  dpkg --force-confold -i /candidate.deb | tee /install
  grep -Fq 'sudo systemctl try-restart slskd' /install
  sha256sum -c /before
else
  : >/before-units
  dpkg -i /candidate.deb | tee /install
  grep -Fq 'sudo systemctl enable --now slskd' /install
fi
grep -Fq 'lan_only: true' /install
units >/after-units
[[ "$(cat /before-units)" == "$(cat /after-units)" ]]
[[ "$(stat -c '%U:%G:%a' "$config")" == slskd:slskd:600 ]]
for lib in libhostfxr.so libhostpolicy.so libcoreclr.so; do test -s "/usr/lib/slskd/$lib"; done
test ! -e /usr/bin/dotnet
version="$(runuser -u slskd -- /usr/bin/slskd --version)"
matches_release_version "$1" "$version"
echo "Installed version $version"
# Use only synthetic credentials. The guest has loopback and no external network.
password="$(cat /proc/sys/kernel/random/uuid)"
printf '\ndht:\n  lan_only: true\n' >>"$config"
sha256sum "$config" >/config.sha256
runuser -u slskd -- env HOME=/var/lib/slskd SLSKD_PASSWORD="$password" bash -ec '
  cd "$HOME"
  umask 027
  echo $$ >daemon.pid
  exec /usr/bin/slskd --config /etc/slskd/slskd.yml
' >/daemon.log 2>&1 &
supervisor=$!
request() {
  local method="$1" path="$2" body="${3:-}"
  exec 3<>/dev/tcp/127.0.0.1/5030 || return 1
  printf '%s %s HTTP/1.1\r\nHost: localhost:5030\r\nConnection: close\r\nContent-Type: application/json\r\nContent-Length: %s\r\n\r\n%s' \
    "$method" "$path" "${#body}" "$body" >&3
  timeout 10 cat <&3
  exec 3>&-
}
for i in {1..60}; do
  if request GET /health/ready >/health 2>/dev/null && grep -Eq '^HTTP/1.1 200 ' /health; then break; fi
  kill -0 "$supervisor"
  sleep 1
done
grep -Eq '^HTTP/1.1 200 ' /health
request POST /api/v0/session "{\"username\":\"slskd\",\"password\":\"$password\"}" >/session
grep -Eq '^HTTP/1.1 200 ' /session
grep -Eq '"token":[[:space:]]*"[^"]+"' /session
pid="$(cat /var/lib/slskd/daemon.pid)"
runuser -u slskd -- grep -Fq '/usr/lib/slskd/libcoreclr.so' "/proc/$pid/maps"
echo "Service-account readiness, bundled runtime and first login passed"
kill -TERM "$pid"
wait "$supervisor" || [[ $? == 143 ]]
dpkg -i /candidate.deb >/reinstall
grep -Fq 'sudo systemctl try-restart slskd' /reinstall
units >/after-units
[[ "$(cat /before-units)" == "$(cat /after-units)" ]]
sha256sum -c /config.sha256
# Exercise the packaged removal hook against a recorder in this disposable
# container. A real init manager is absent. Upgrade must never call stop.
test ! -d /run/systemd/system
mkdir -p /run/systemd/system /recorder
printf '%s\n' '#!/bin/sh' 'echo "$@" >>/calls' >/recorder/deb-systemd-invoke
chmod +x /recorder/deb-systemd-invoke
PATH="/recorder:$PATH" sh /control/prerm upgrade 99
test ! -e /calls
PATH="/recorder:$PATH" sh /control/prerm remove
grep -q '^stop slskd.service ' /calls
for unit in /lib/systemd/system/slskdN-vpn-*; do
  grep -Fwq "${unit##*/}" /calls
done
rmdir /run/systemd/system
echo "Removal-only stop hook covered the daemon and packaged VPN units"
dpkg -r slskdn
test ! -e /usr/bin/slskd
sha256sum -c /config.sha256
echo "Reinstall and removal preserved the configuration"
GUEST
