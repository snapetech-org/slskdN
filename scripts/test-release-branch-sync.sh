#!/usr/bin/env bash
# Use a disposable local remote so no release or network request can occur.
set -euo pipefail
guard="$(cd "$(dirname "$0")" && pwd)/check-release-branch-sync.sh"
work="$(mktemp -d)"
trap 'rm -rf -- "$work"' EXIT
export GIT_CONFIG_NOSYSTEM=1 GIT_CONFIG_GLOBAL=/dev/null
git init -q --bare -b main "$work/remote"
git init -q -b main "$work/local"
cd "$work/local"
git config user.email tests@example.invalid
git config user.name Fixture
git remote add origin "$work/remote"
commit_fixture() {
    echo "$1" >file
    git add file
    git commit -qm "$1"
}
reject() {
    if bash "$guard" --candidate "$1" >/dev/null 2>&1; then
        echo "Unexpected release acceptance for $2" >&2
        exit 1
    fi
}
commit_fixture one
first="$(git rev-parse HEAD)"
reject "$first" "missing remote branch"
git push -q origin main
bash "$guard" --candidate "$first"
git checkout --quiet --detach
reject "$first" "detached HEAD"
git switch -q main
commit_fixture two
second="$(git rev-parse HEAD)"
reject "$first" "local HEAD moved"
reject "$second" "unpushed candidate"
git push -q origin main
reject "$first" "superseded candidate"
bash "$guard" --candidate "$second"
git --git-dir="$work/remote" update-ref refs/heads/main "$first"
reject "$second" "remote changed during validation"
echo "PASS exact release branch checks without an upstream"
