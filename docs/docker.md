# Run slskdN in Docker

<!-- manual-nav -->
[Manual](README.md) · [Choose an installation](installation/README.md) · [A–Z](index.md)

[Prepare the host](#prepare-the-host) · [Docker Run](#docker-run) · [Sharing an existing library](#sharing-an-existing-library)
<!-- /manual-nav -->

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

[Compose](installation/compose.md) · [Permissions](docker-download-permissions.md) · [Hardening](installation/container-security.md) · [Media tools](installation/media-tools.md)

<a id="running-in-docker"></a>

## Prepare the host

Install [Docker](https://docs.docker.com/get-docker/). Create persistent host directories `/srv/slskdn/app` and `/srv/slskdn/downloads`. Use a non-root account that can write to both. Keep `/app` private and outside all shares. For existing containers, [back up](migration/backup.md) before changing images or paths.

**Public DHT discovery is enabled by default.** Other peers can learn your public IP and mesh port. Removing a UDP mapping still allows outbound discovery. [Set LAN-only mode or disable DHT](runtime-feature-gating.md#dht-controls) in `/srv/slskdn/app/slskd.yml` before launch if needed.

Set a [unique Web UI password](getting-started/login.md) in that file, or privately export `SLSKD_PASSWORD` in this shell. The example below requires an exported password. YAML overrides the environment. Your Soulseek account uses a different password. Use a reviewed version tag or digest instead of `latest` for repeatable deployments.

## Docker Run

```bash
: "${SLSKD_PASSWORD:?Export the Web UI password privately first}"
docker run -d --name slskdn \
  --user "$(id -u):$(id -g)" \
  -e SLSKD_PASSWORD \
  -e SLSKD_DOWNLOADS_DIR=/downloads \
  -p 127.0.0.1:5030:5030 \
  -p 50300:50300/tcp -p 50300:50300/udp \
  -v /srv/slskdn/app:/app \
  -v /srv/slskdn/downloads:/downloads \
  ghcr.io/snapetech-org/slskdn:latest
```

Use `docker logs slskdn` privately to check startup and open [the local Web UI](http://127.0.0.1:5030). Follow [first run](getting-started.md#first-run). Recreate the container after changing its environment. If using only YAML, omit the shell check and `-e SLSKD_PASSWORD` after setting the persistent password.

Only the Docker host can reach the published HTTP port directly. For remote administration use a [trusted proxy](reverse_proxy.md) or SSH tunnel. If needed, also publish HTTPS on `127.0.0.1:5031:5031`. Peer TCP and UDP are separate from the Web UI. [Check network policy](networking/privacy.md) before opening inbound ports.

## Sharing an existing library

Add `-v /srv/media/music:/music:ro` to the run command, or use the [Compose example](installation/compose.md). Recreate the container and list only intended roots in your existing configuration.

```yaml
shares:
  directories:
    - /music
```

To add an audiobook library, mount `/srv/media/audiobooks:/ebooks:ro` and add `/ebooks` to the list. An alternative is `-e 'SLSKD_SHARED_DIR=/music;/ebooks'` if YAML does not define those shares. Verify scanning under **System → Shares**. Neither mount should overlap downloads.

Broad [remote editing](config.md#remote-configuration) exposes configuration, including credentials. Keep it disabled when managing YAML on the host. Empty environment settings are ignored on main. Use explicit values for overrides.
