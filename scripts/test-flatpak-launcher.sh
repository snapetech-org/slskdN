#!/usr/bin/env bash
# Exercise the embedded wrapper without launching the daemon or reading a real profile.
set -euo pipefail
cd "$(dirname "$0")/.."
work="$(mktemp -d)"
trap 'rm -rf -- "$work"' EXIT
python3 - "$work/launch" <<'PY'
from pathlib import Path
import sys, textwrap

manifest = Path("packaging/flatpak/tech.snape.slskdN.yml").read_text()
wrapper = textwrap.dedent(manifest.split("<< 'EOF'\n", 1)[1].split("\n        EOF\n", 1)[0])
before, launch, after = wrapper.partition('exec /app/lib/slskdn/slskd --config "$SLSKD_CONFIG" --http-address 127.0.0.1 --no-https')
if not launch or after.strip():
    sys.exit("Unexpected daemon launch command")
Path(sys.argv[1]).write_text(before + """
[[ "$SLSKD_DOWNLOADS_DIR" == "$HOME/Test Downloads/slskdn" && -d "$SLSKD_DOWNLOADS_DIR" ]]
[[ "$SLSKD_INCOMPLETE_DIR" == "$XDG_CACHE_HOME/slskdn/incomplete" && -d "$SLSKD_INCOMPLETE_DIR" ]]
""")
PY
export HOME="$work/home" XDG_CACHE_HOME="$work/cache" XDG_CONFIG_HOME="$work/config"
export PATH="$work:$PATH"
printf '%s\n' '#!/bin/sh' 'echo "$HOME/Test Downloads"' > "$work/xdg-user-dir"
chmod +x "$work/xdg-user-dir"
config="$XDG_CONFIG_HOME/slskdn/slskd.yml"
bash "$work/launch"
[[ "$(stat -c '%a' "$config")" == 600 ]]
grep -qx '  address: 127.0.0.1' "$config"
grep -Eq '^    password: "[0-9a-f]{48}"$' "$config"
cp "$config" "$work/first"
bash "$work/launch"
cmp "$work/first" "$config"
rm -- "$config"
bash "$work/launch"
if cmp -s "$work/first" "$config"; then echo 'New profiles reused a password' >&2; exit 1; fi
printf 'dht:\n  enabled: false\n' > "$config"
cp "$config" "$work/migrated"
bash "$work/launch"
cmp "$work/migrated" "$config"
echo 'Flatpak first run and existing profile checks passed.'
