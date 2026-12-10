FROM docker.io/snapetech/slskdn:2026113020-slskdn.355

ENV SLSKD_APP_DIR=/app/data \
    SLSKD_DOWNLOADS_DIR=/app/data/downloads \
    SLSKD_SHARED_DIR=/app/data/music \
    DOTNET_BUNDLE_EXTRACT_BASE_DIR=/tmp/.net

COPY --chmod=0555 start.sh /usr/local/bin/slskdn-cloudron-start
WORKDIR /slskd
# Cloudron mounts /app/data as root; the entrypoint fixes ownership then uses gosu to drop privileges.
# nosemgrep: dockerfile.security.last-user-is-root.last-user-is-root -- startup fixes mounted ownership and the entrypoint immediately drops privileges.
USER root
ENTRYPOINT ["/usr/local/bin/slskdn-cloudron-start"]
CMD ["./slskd"]
