# Docker Compose

<!-- manual-nav -->
[Manual](../README.md) · [Choose an installation](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

Follow [host preparation](../docker.md#prepare-the-host) first, including the discovery decision. Replace `1000:1000` with your non-root UID and GID. Export `SLSKD_PASSWORD` privately and keep this file as `compose.yaml`. Omit the commented share unless you intend to share that library.

```yaml
services:
  slskdn:
    image: ghcr.io/snapetech-org/slskdn:latest
    user: "1000:1000"
    environment:
      SLSKD_PASSWORD: "${SLSKD_PASSWORD:?Set a private Web UI password}"
      SLSKD_DOWNLOADS_DIR: /downloads
    ports:
      - "127.0.0.1:5030:5030"
      - "50300:50300/tcp"
      - "50300:50300/udp"
    volumes:
      - /srv/slskdn/app:/app
      - /srv/slskdn/downloads:/downloads
      # - /srv/media/music:/music:ro
    restart: unless-stopped
```

Validate with `docker compose config --quiet` to avoid printing resolved secrets. Start with `docker compose up -d`. Check `docker compose ps` and [first run](../getting-started.md#first-run). Confirm a downloaded file reaches `/srv/slskdn/downloads`.

For an intentional update, [back up](../migration/backup.md), choose the image, run `docker compose pull slskdn` and `docker compose up -d --force-recreate slskdn` with the same private environment. If changing authentication, check for a conflicting YAML value. [Diagnose bind mounts](../docker-download-permissions.md)
