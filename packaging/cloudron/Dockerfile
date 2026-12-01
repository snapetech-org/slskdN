FROM docker.io/snapetech/slskdn:2026100421-slskdn.338

ENV SLSKD_APP_DIR=/app/data \
    SLSKD_DOWNLOADS_DIR=/app/data/downloads \
    SLSKD_SHARED_DIR=/app/data/music \
    DOTNET_BUNDLE_EXTRACT_BASE_DIR=/tmp/.net

COPY --chmod=0555 start.sh /usr/local/bin/slskdn-cloudron-start
WORKDIR /slskd
# Cloudron mounts /app/data as root on installation and after root-owned restores.
USER root
ENTRYPOINT ["/usr/local/bin/slskdn-cloudron-start"]
CMD ["./slskd"]
