# Harden a Docker deployment

<!-- manual-nav -->
[Manual](../README.md) · [Choose an installation](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

Prepare [credentials and network policy](../docker.md#prepare-the-host) first. This Linux example uses host networking. Set a persistent password and review the bind address in the mounted YAML because it overrides environment values. Check the sample UID, GID and host paths before use. Prepare the private configuration file first. Set the download directory to /downloads in that file and omit the library mount if unused.

For an internet-facing or always-on host, prefer a hardened container launch.
This keeps the web UI on loopback for a reverse proxy or SSH tunnel, drops
Linux capabilities, prevents privilege escalation, and makes the container
filesystem read-only except for explicit state and download mounts:

```shell
docker run -d \
  --name slskdn \
  --network host \
  --user 1000:1000 \
  --read-only \
  --tmpfs /tmp:rw,noexec,nosuid,nodev,size=256m \
  --tmpfs /run:rw,noexec,nosuid,nodev,size=32m,mode=1777 \
  --cap-drop ALL \
  --security-opt no-new-privileges:true \
  --security-opt apparmor=slskdn-docker \
  --pids-limit 512 \
  --memory 4g \
  --memory-swap 4g \
  -e SLSKD_HTTP_ADDRESS=127.0.0.1 \
  -e SLSKD_NO_HTTPS=true \
  -e SLSKD_UMASK=0007 \
  -v /srv/slskdn/config/slskd.yml:/etc/slskd/slskd.yml:ro \
  -v /srv/slskdn/app:/app \
  -v /srv/slskdn/downloads:/downloads \
  -v /srv/media/music:/shares:ro \
  ghcr.io/snapetech-org/slskdn:latest \
  ./slskd --config /etc/slskd/slskd.yml --app-dir /app
```

The optional AppArmor profile lives at
`packaging/docker/apparmor/slskdn-docker`. Load it on hosts where AppArmor is
enabled before using `--security-opt apparmor=slskdn-docker`:

```shell
sudo apparmor_parser -r packaging/docker/apparmor/slskdn-docker
```

If AppArmor is disabled on the Docker host, omit the AppArmor security option
and keep the other hardening flags. Docker will reject an unknown or unloaded
profile.

To prove the profile on an AppArmor-enabled Docker host, build or pull the
image you want to test and run:

```shell
SLSKDN_DOCKER_IMAGE=ghcr.io/snapetech-org/slskdn:latest \
  bash packaging/scripts/run-docker-apparmor-smoke.sh
```

The smoke test loads the profile, starts a local container with the hardened
Docker flags, checks the Web UI and API, verifies capability/seccomp/no-new-
privileges state, verifies writable app/download mounts, and verifies the share
mount rejects writes.

Keep writable mounts as narrow as possible. Shared libraries that slskd only
serves to Soulseek peers should be mounted read-only; only application state,
incomplete downloads, and final download destinations need write access.
Avoid world-writable host media directories; use a dedicated media group and
group-writable permissions instead. The container warns when the app directory
is world-writable. Set `SLSKD_STRICT_APP_DIR_PERMISSIONS=true` to make the
entrypoint set only the app directory itself to `0770`; it does not recursively
change mounted media trees.

Use a dedicated application directory with mode `0700` for owner-only
access and leave strict group mode off. A trusted group can write to a
`0770` directory, including replacing files in it. On Unix, main creates
a fresh configuration and its API backups with mode `0600`. Existing
configuration permissions are preserved. Check existing files, database
and log access separately. `SLSKD_UMASK=0077` restricts new process files
and can affect access to new downloads. Keep media on separate mounts.

New Unix state directories created by the daemon request mode `0700`.
This covers the application root when absent, data, database backups,
scripts and disk logs. The container launcher or volume driver can supply
an existing root. Check it and any pre-existing subdirectories separately.
Startup leaves existing directory modes and download permissions alone.

To repeat the Docker privacy check on Linux x64, publish a self-contained
Release build into a fresh folder with an empty `wwwroot` if needed. Pull
the runtime image pinned in the Dockerfile, then run
`python3 scripts/test-container-privacy.py /path/to/publish` as a non-root
Docker user. The [test](../../scripts/test-container-privacy.py) runs the
launcher without external networking on a disposable bind mount and an
anonymous Docker volume. It checks owner access and attempts reads with
two group memberships under a different UID.

On main, `/health/live` reports that HTTP responds. `/health/ready` returns
503 during host startup and shutdown, and 200 while the host accepts work.
The service can be ready while offline or still scanning. To check background
progress, sign in and read `shares.scanPending`, `shares.scanning` and
`shares.ready` from `GET /api/v0/application`. The probes expose no share
paths or remote account details.

For multiple download destinations, `:rw` only makes the Docker mount writable;
the host directory must also be writable by the container's runtime UID/GID.
See [Docker Download Permissions](../docker-download-permissions.md) for the
recommended numeric `user:` setup, legacy `PUID`/`PGID` migration, host ownership and
ACL examples, and verification commands.
