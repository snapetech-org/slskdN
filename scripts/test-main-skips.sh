#!/usr/bin/env bash
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
work="$(mktemp -d)"
trap 'rm -rf -- "$work"' EXIT
export GIT_CONFIG_NOSYSTEM=1 GIT_CONFIG_GLOBAL=/dev/null
git init -q -b main "$work"
cd "$work"
git config user.name Fixture
git config user.email tests@example.invalid
mkdir scripts
cp "$root"/scripts/{check-main-skips,release_evidence,container_transfer}.py scripts/
commit_change() {
    echo "$1" >>"$2"
    git add -A
    git commit -qm "$1"
}
check_push() {
    bash "$root/.githooks/pre-push" fixture local <<<"HEAD $(git rev-parse HEAD) refs/heads/main $base"
}
reject() {
    if check_push 2>failure; then
        echo "Expected rejection" >&2
        exit 1
    fi
    grep -q 'CI skip outside' failure
    rm failure
    base="$(git rev-parse HEAD)"
}
commit_change 'version = "2026121618-slskdn.361";' flake.nix
base="$(git rev-parse HEAD)"
subject='chore(release): update stable metadata to 2026121619-slskdn.362 [skip ci]'
sed -i 's/2026121618-slskdn.361/2026121619-slskdn.362/' flake.nix
git commit -qam "$subject"
commit_change regular app.txt
check_push
base="$(git rev-parse HEAD)"
commit_change "$subject" flake.nix
reject
sed -i 's/2026121619-slskdn.362/2026121620-slskdn.363/' flake.nix
git commit -qam "$subject"
reject
git update-index --chmod=+x flake.nix
git commit -qm "$subject"
reject
commit_change 'feature [CI SKIP]' app.txt
commit_change 'later change' app.txt
reject
commit_change $'feature\n\nskip-checks: true' app.txt
reject
commit_change "$subject" app.txt
reject
git mv app.txt Formula.rb
commit_change "$subject" flake.nix
reject
echo 'PASS main push ranges and skip exceptions'
