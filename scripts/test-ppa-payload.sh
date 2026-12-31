#!/usr/bin/env bash
# Exercise both publishing layouts without network, root, signing or a release.
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
source "$root/packaging/smoke/project.env"
source "$root/packaging/smoke/ppa.sh"
work="$(mktemp -d)"
trap 'rm -rf -- "$work"' EXIT
cd "$work"
upstream=2026121619.slskdn.362
version="$upstream-1ppa202612162107~jammy"
ppa_matches "$version" "$upstream" jammy
for wrong in "$upstream" "$version.1" "${version%~*}~noble" "${version/.362-/.3620-}" "${version/1ppa/1ppa1ppa}"; do
  if ppa_matches "$wrong" "$upstream" jammy; then echo "Accepted $wrong"; exit 1; fi
done

grep -Fxq $'\tdh_installsystemd --no-enable --no-start' "$root/packaging/debian/rules"
if command -v gpg >/dev/null; then
  mkdir -m 700 keys
  key="$(gpg --homedir "$work/keys" --batch --with-colons --show-keys "$root/packaging/smoke/launchpad-slskdn.asc" | awk -F: '/^fpr:/ {print $10; exit}')"
  [[ "$key" == "$PPA_SIGNING_KEY" ]]
fi
for series in jammy noble; do
  mkdir "$work/$series"
  cd "$work/$series"
  dir="slskdn-$upstream"
  if [[ "$series" == jammy ]]; then dir="slskdn-${upstream/.slskdn/-slskdn}"; fi
  mkdir -p "$dir/usr/lib/slskd"
  for lib in libhostfxr.so libhostpolicy.so libcoreclr.so; do
    printf 'binary\0%s' "$lib" >"$dir/usr/lib/slskd/$lib"
  done
  tar -czf "slskdn_${upstream}.orig.tar.gz" "$dir"
  cp -R "$root/packaging/debian" "$dir/"
  sed -i "1cslskdn (${version%~*}~$series) $series; urgency=medium" "$dir/debian/changelog"
  if [[ "$series" == noble ]]; then
    (cd "$dir" && find usr/lib/slskd -type f >debian/source/include-binaries)
  fi
  dpkg-source -b "$dir"
  dpkg-source -x ./*.dsc extracted
  diff -r "$dir/usr" extracted/usr
done
echo "PPA version, service defaults and source payload checks passed."
