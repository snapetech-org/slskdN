#!/usr/bin/env bash
# Offline contract checks. No Kubernetes context or release downloads required.
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT
export PATH="$work:$PATH" PACKAGE_SMOKE_ARTIFACT_DIR="$work/proof" CALLS="$work/calls"
mkdir -p "$work/archive"
cat >"$work/archive/slskd" <<'BINARY'
#!/usr/bin/env bash
printf '2026123119-slskdn.363\n'
BINARY
chmod +x "$work/archive/slskd"
python3 - "$work" <<'PY'
import hashlib
import pathlib
import sys
import zipfile

root = pathlib.Path(sys.argv[1])
archive = root / "slskdn-main-linux-glibc-x64.zip"
with zipfile.ZipFile(archive, "w", zipfile.ZIP_DEFLATED) as output:
    output.write(root / "archive/slskd", "slskd")
digest = hashlib.sha256(archive.read_bytes()).hexdigest()
(root / "SHA256SUMS.txt").write_text(f"{digest}  {archive.name}\n", encoding="utf-8")
PY
export MOCK_ARCHIVE="$work/slskdn-main-linux-glibc-x64.zip" MOCK_CHECKSUMS="$work/SHA256SUMS.txt"
cat >"$work/kubectl" <<'STUB'
#!/usr/bin/env bash
echo "$*" >>"$CALLS"
if [[ "$1 $2" == 'create namespace' && -n "${COLLISION:-}" ]]; then exit 1; fi
STUB
cat >"$work/helm" <<'STUB'
#!/usr/bin/env bash
echo "$*" >>"$CALLS"
if [[ "$1" == uninstall && -n "${REMOVE_FAILED:-}" ]]; then exit 1; fi
STUB
cat >"$work/curl" <<'STUB'
#!/usr/bin/env bash
url="" output=""
while [[ "$#" -gt 0 ]]; do
  case "$1" in
    -o) output="$2"; shift 2 ;;
    http*) url="$1"; shift ;;
    *) shift ;;
  esac
done
[[ -n "$output" && -n "$url" ]]
if [[ "$url" == */SHA256SUMS.txt ]]; then
  cp "${MOCK_CHECKSUMS_FILE:-$MOCK_CHECKSUMS}" "$output"
else
  cp "$MOCK_ARCHIVE" "$output"
fi
STUB
chmod +x "$work"/{kubectl,helm,curl}
smoke() {
  local channel="$1"; shift
  bash "$root/packaging/smoke/package-smoke" slskdn "$channel" "${PACKAGE_SMOKE_TEST_VERSION:-fixture}" "$@"
}
evidence="$PACKAGE_SMOKE_ARTIFACT_DIR/evidence.json"
if PACKAGE_SMOKE_FLATPAK_BUNDLE="$work/missing" smoke flatpak; then exit 1; fi
jq -e '.status=="failed" and .stages.build=="not-run" and .stages.first_login=="not-run"' "$evidence"
smoke proxmox-lxc
jq -e '.stages.metadata=="passed" and .stages.install=="not-run" and .stages.first_login=="not-run"' "$evidence"
if smoke proxmox-lxc --require-install; then exit 1; fi
jq -e '.status=="failed" and .install_verified==false and .stages.metadata=="passed"
  and (.failure | contains("install, first_login, uninstall, version"))' "$evidence"
if smoke proxmox-lxc --require-stage transfer; then exit 1; fi
jq -e '.status=="failed" and .stages.transfer=="not-run"' "$evidence"
if smoke proxmox-lxc --require-stage unknown; then exit 1; fi
smoke proxmox-lxc --require-stage metadata
jq -e '.status=="passed" and .install_verified==false' "$evidence"
PACKAGE_SMOKE_TEST_VERSION=v2026123119-slskdn.363 smoke github-archive --arch amd64 --require-stage metadata
jq -e '.status=="passed" and .stages.metadata=="passed" and .stages.install=="not-run"
  and .archive_pin_checked==true and .verification_depth=="archive-launcher-version"' "$evidence"
printf '%064d  slskdn-main-linux-glibc-x64.zip\n' 0 >"$work/bad-checksums.txt"
if PACKAGE_SMOKE_TEST_VERSION=v2026123119-slskdn.363 MOCK_CHECKSUMS_FILE="$work/bad-checksums.txt" \
  smoke github-archive --arch amd64 --require-stage metadata; then exit 1; fi
jq -e '.status=="failed" and .failure=="release archive checksum mismatch" and .stages.metadata=="not-run"' "$evidence"
unset MOCK_CHECKSUMS_FILE
if COLLISION=1 smoke helm; then exit 1; fi
[[ "$(wc -l <"$CALLS")" -eq 1 ]]
grep -Eq '^create namespace package-smoke-slskdn-[a-f0-9]{16}$' "$CALLS"
smoke helm --require-stage install --require-stage uninstall
grep -q 'webUiPassword.secretName=smoke-web' "$CALLS"
jq -e '.stages.install=="passed" and .stages.uninstall=="passed" and .stages.upgrade=="not-run"' "$evidence"
if smoke helm --require-install; then exit 1; fi
jq -e '.status=="failed" and .stages.install=="passed" and .stages.uninstall=="passed"
  and .stages.first_login=="not-run" and .install_verified==false' "$evidence"
if REMOVE_FAILED=1 smoke helm --require-stage uninstall; then exit 1; fi
jq -e '.status=="failed" and .stages.uninstall=="failed"' "$evidence"
if PACKAGE_SMOKE_ARCHIVE_SHA256=bad smoke github-archive; then exit 1; fi
jq -e '.status=="failed" and .failure=="release archive digest mismatch" and .verification_depth=="not-run"' "$evidence"
mkdir "$work/local"
cp "$MOCK_ARCHIVE" "$work/local/slskdn-main-linux-glibc-x64.zip"
if PACKAGE_SMOKE_LOCAL_DIR="$work/local" PACKAGE_SMOKE_ARCHIVE_TRANSFER=1 smoke local-archive --arch amd64; then exit 1; fi
jq -e '.failure == "local archive requires a directory and an independent SHA-256 pin"
       and .stages.transfer == "not-run"' "$evidence"
if PACKAGE_SMOKE_PREVIOUS_TAG=v2026121618-slskdn.361 smoke github-archive; then exit 1; fi
jq -e '.failure == "upgrade requires transfer mode and a distinct pinned previous release"
       and .stages.upgrade == "not-run"' "$evidence"
local_sha="$(sha256sum "$work/local/slskdn-main-linux-glibc-x64.zip" | awk '{print $1}')"
export PACKAGE_SMOKE_LOCAL_DIR="$work/local" PACKAGE_SMOKE_ARCHIVE_SHA256=0000000000000000000000000000000000000000000000000000000000000000
if smoke local-archive; then exit 1; fi
jq -e '.status=="failed" and .failure=="release archive digest mismatch"
  and .archive_pin_checked==false and .stages.privacy=="not-run"' "$evidence"
export PACKAGE_SMOKE_PROFILES=2
if smoke local-archive; then exit 1; fi
jq -e '.status=="failed" and (.failure | contains("must be 0 or 1"))' "$evidence"
export PACKAGE_SMOKE_ARCHIVE_SHA256="$local_sha" PACKAGE_SMOKE_PROFILES=1
if smoke local-archive; then exit 1; fi
jq -e '.status=="failed" and .archive_pin_checked==true
  and (.failure | contains("profile upgrade requires")) and .stages.privacy=="not-run"' "$evidence"
