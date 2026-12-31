#!/usr/bin/env bash
# Sourced by package-smoke. Use the public archive key only for this fetch.
ppa_matches() {
  local upstream="${1%-1ppa*}" revision="${1##*-1ppa}"
  [[ "$1" == "$2-1ppa$revision" && "$upstream" == "$2" && "$revision" =~ ^[0-9]{12}~(jammy|noble)$ && "${revision#*~}" == "$3" ]]
}

fetch_ppa() {
  local series native cpu source_dir key name package_arch
  series="$(. /etc/os-release; [[ "$ID" == ubuntu ]] && echo "$VERSION_CODENAME")" || die "Ubuntu required"
  case "$series" in jammy|noble) ;; *) die "unsupported Ubuntu series: $series" ;; esac
  native="$(dpkg --print-architecture)"
  cpu="$(archive_cpu "$arch")" || die "unsupported architecture"
  [[ "$cpu" == "$(archive_cpu "$native")" ]] || die "requested PPA architecture differs from host"
  [[ "$PPA" =~ ^ppa:[a-z0-9-]+/[a-z0-9-]+$ && "$PPA_SIGNING_KEY" =~ ^[A-F0-9]{40}$ ]] ||
    die "invalid PPA identity"

  source_dir="$(realpath "$tmp_dir")"
  key="$source_dir/archive.asc"
  cp "$script_dir/launchpad-slskdn.asc" "$key"
  # The directory holds only public metadata and the package. Let APT drop privileges.
  if (( EUID == 0 )); then chmod 711 "$source_dir"; fi
  mkdir -p "$source_dir/lists/partial"
  archive_host=ppa.launchpadcontent.net
  printf 'deb [arch=%s signed-by=%s,%s] https://%s/%s/ubuntu %s main\n' \
    "$native" "$key" "$PPA_SIGNING_KEY" "$archive_host" "${PPA#ppa:}" "$series" >"$source_dir/ppa.list"
  local -a opts=(-o "Dir::Etc::sourcelist=$source_dir/ppa.list" -o Dir::Etc::sourceparts=-
    -o "Dir::State::lists=$source_dir/lists" -o Dir::Cache::pkgcache= -o Dir::Cache::srcpkgcache=
    -o APT::Update::Error-Mode=any -o Acquire::Languages=none)
  # No host source files, existing package indexes or global trust changes.
  echo "Checking $PPA $series $native with $PPA_SIGNING_KEY"
  apt-get "${opts[@]}" update
  (cd "$source_dir" && apt-get "${opts[@]}" download "$PROJECT:$native")
  local -a files=("$source_dir"/*.deb)
  [[ ${#files[@]} == 1 && -f "${files[0]}" ]] || die "expected exactly one PPA package"
  ppa_file="${files[0]}"
  name="$(dpkg-deb -f "$ppa_file" Package)"
  package_arch="$(dpkg-deb -f "$ppa_file" Architecture)"
  ppa_version="$(dpkg-deb -f "$ppa_file" Version)"
  [[ "$name" == "$PROJECT" && "$package_arch" == "$native" ]] || die "wrong PPA package or architecture"
  ppa_matches "$ppa_version" "$(normalized_version "$version")" "$series" || die "unexpected PPA version $ppa_version"
  archive_name="${ppa_file##*/}"
  archive_sha256="$(sha256sum "$ppa_file" | cut -d' ' -f1)"
  echo "Verified $name $ppa_version $package_arch $archive_sha256"
  dpkg-deb --fsys-tarfile "$ppa_file" | tar -tf - >"$source_dir/contents"
  local entry
  for entry in slskd libhostfxr.so libhostpolicy.so libcoreclr.so; do
    grep -Fxq "./usr/lib/slskd/$entry" "$source_dir/contents" || die "PPA package lacks $entry"
  done
}
