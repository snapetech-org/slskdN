#!/usr/bin/env bash
# Offline contract checks. No Kubernetes context or release downloads required.
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT
export PATH="$work:$PATH" PACKAGE_SMOKE_ARTIFACT_DIR="$work/proof" CALLS="$work/calls"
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
while [[ "$#" -gt 0 ]]; do
  if [[ "$1" == '-o' ]]; then printf 'fixture' >"$2"; exit 0; fi
  shift
done
exit 1
STUB
chmod +x "$work"/{kubectl,helm,curl}
smoke() {
  bash "$root/packaging/smoke/package-smoke" slskdn "$1" fixture "${@:2}"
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
if PACKAGE_SMOKE_ARCHIVE_TRANSFER=1 smoke github-archive; then exit 1; fi
jq -e '.failure == "archive transfer requires Linux, a non-root user and a pinned SHA-256"
       and .stages.transfer == "not-run"' "$evidence"
if PACKAGE_SMOKE_PREVIOUS_TAG=v2026121618-slskdn.361 smoke github-archive; then exit 1; fi
jq -e '.failure == "upgrade requires transfer mode and a distinct pinned previous release"
       and .stages.upgrade == "not-run"' "$evidence"
mkdir "$work/local"
printf 'archive fixture' >"$work/local/slskdn-main-linux-glibc-x64.zip"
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
