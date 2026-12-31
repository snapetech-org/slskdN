#!/usr/bin/env bash
# Offline checks for the post-publication verifier.
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
source "$root/packaging/smoke/version-match.sh"
work=$(mktemp -d)
trap 'rm -rf -- "$work"' EXIT
export PATH="$work:$PATH" FIXTURES="$work/assets" STARTED="$work/started"
mkdir -p "$FIXTURES" "$work/app/vpn-agent" "$work/app/wwwroot/assets"
tag=v2026121619-slskdn.362
matches_release_version "$tag" "slskd (${tag#v})"
matches_release_version "$tag" "2026121619.slskdn.362"
for invalid in "${tag}0" "${tag}-preview" "1${tag#v}" ""; do
  if matches_release_version "$tag" "$invalid"; then exit 1; fi
done

cat >"$work/gh" <<'STUB'
#!/usr/bin/env bash
set -eu
[[ "$1 $2" == "release download" && "$3" == v2026121619-slskdn.362 ]]
cp "$FIXTURES"/* .
STUB
cat >"$work/app/slskd" <<'STUB'
#!/usr/bin/env bash
touch "$STARTED"
echo "${OUTPUT:-2026121619-slskdn.362}"
exit "${EXIT_CODE:-0}"
STUB
chmod +x "$work/gh" "$work/app/slskd"
echo slskdn-footer-session-total >"$work/app/wwwroot/assets/app.js"
for file in GETTING_STARTED README manual-linux-wireguard external-tunnel windows-macos api-contract self-hosted-relay-tester-guide; do
  echo fixture >"$work/app/vpn-agent/$file.md"
done
touch "$work/app/vpn-agent/"{slskdN-vpn-agent,install.sh}
chmod +x "$work/app/vpn-agent/"{slskdN-vpn-agent,install.sh}
(cd "$work/app" && zip -qr "$FIXTURES/slskdn-main-linux-glibc-x64.zip" .)
cd "$FIXTURES"
for rid in linux-glibc-arm64 linux-musl-x64 osx-x64 osx-arm64 win-x64; do
  echo fixture >"slskdn-main-$rid.zip"
done
sha256sum ./*.zip | sed 's|  \./|  |' >"$work/sums"
verify() { bash "$root/scripts/verify-release-artifacts.sh" "$tag" >"$work/log" 2>&1; }
reject() {
  if verify; then echo "Unexpected acceptance for $1"; exit 1; fi
  grep -Fq "$1" "$work/log" || { cat "$work/log"; exit 1; }
}
grep -v linux-glibc-x64 "$work/sums" >SHA256SUMS.txt
reject 'missing archive checksum'
cat "$work/sums" "$work/sums" >SHA256SUMS.txt
reject 'duplicate'
mv slskdn-main-win-x64.zip "$work/windows"
grep -v win-x64 "$work/sums" >SHA256SUMS.txt
reject 'Missing required main release asset'
mv "$work/windows" slskdn-main-win-x64.zip
cp "$work/sums" SHA256SUMS.txt
echo changed >>slskdn-main-win-x64.zip
reject 'FAILED'
[[ ! -e "$STARTED" ]]
echo fixture >slskdn-main-win-x64.zip
OUTPUT=2026121619-slskdn.3620 reject 'did not report'
EXIT_CODE=1 reject 'launcher failed'
verify
echo 'Release set, digest coverage, launcher status and version checks passed.'
