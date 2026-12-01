#!/bin/sh
set -eu

app_data=/app/data
if [ ! -d "$app_data" ] || [ -L "$app_data" ] || [ "$(id -u slskdn)" -eq 0 ]; then
    echo "Cloudron startup requires a persistent app directory and a non-root slskdn user." >&2
    exit 1
fi

if [ "$(stat -c '%u:%g' "$app_data")" != "$(id -u slskdn):$(id -g slskdn)" ]; then
    chown -h slskdn:slskdn "$app_data"
fi

exec gosu slskdn /usr/bin/tini -- /bin/sh -ec '
    mkdir -p "$SLSKD_DOWNLOADS_DIR" "$SLSKD_SHARED_DIR"
    exec "$@"
' slskdn "$@"
