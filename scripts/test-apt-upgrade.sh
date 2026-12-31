#!/usr/bin/env bash
# Live APT exercise. Only run package management inside disposable containers.
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
for image in debian:12 debian:13 ubuntu:22.04 ubuntu:24.04; do
  docker run --rm -i --pull=never -e DEBIAN_FRONTEND=noninteractive \
    --mount "type=bind,src=$root/packaging/linux/install-from-release.sh,dst=/installer.sh,readonly" \
    "$image" bash -s <<'CHECK'
set -euo pipefail
source /installer.sh
export GNUPGHOME=/tmp/gnupg
mkdir -m700 "$GNUPGHOME"
install_dotnet_runtime
. /etc/os-release
printf '# operator file\n' >/etc/apt/sources.list.d/operator.list
cp /etc/apt/keyrings/slskdn-*.gpg /etc/apt/keyrings/operator.gpg
if [[ "$ID" == debian ]]; then
  # Recreate the old unscoped source without modifying the host.
  target=/etc/apt/sources.list.d/microsoft.list
  sed 's/ signed-by=[^]]*//' /etc/apt/sources.list.d/slskdn-microsoft.list >"$target"
  mv /etc/apt/sources.list.d/slskdn-microsoft.list /tmp/old.list
  cp /etc/apt/keyrings/operator.gpg /etc/apt/trusted.gpg.d/microsoft.gpg
else
  target=/etc/apt/sources.list.d/slskdn-dotnet-backports.list
fi
sha256sum /etc/apt/{keyrings/operator.gpg,sources.list.d/operator.list,trusted.gpg.d/*} >/tmp/checks
install_dotnet_runtime
grep -F 'signed-by=/etc/apt/keyrings/slskdn-' "$target"
sha256sum --quiet -c /tmp/checks
dotnet --list-runtimes | grep 'Microsoft.AspNetCore.App 11'
echo "PASS $ID $VERSION_ID"
CHECK
done
