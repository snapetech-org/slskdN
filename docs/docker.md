# Running in Docker

You'll need to [install Docker](https://docs.docker.com/get-docker/) first.

Next, you'll need to make a few choices:

* The HTTP and/or HTTPS ports for the slskd web UI (defaults 5030 and 5031)
* The peer ports (TCP and UDP both default to 50300)
* The directory for the slskd application data

**Public BitTorrent DHT discovery is on by default.** Other peers can learn
your public IP address and mesh port. Docker port mappings control inbound
connections. Removing a UDP mapping still allows outbound discovery. To
disable public discovery before the first start, [set LAN-only mode](runtime-feature-gating.md#dht-controls)
in `/srv/slskdn/app/slskd.yml` on the host for the example below.

This example keeps the Web UI on the Docker host. For remote administration,
use a trusted reverse proxy or SSH tunnel and set a unique Web UI password.
Use a private directory writable by the container user for `/app`.
Never share `/app` or put downloads inside your read-only collection.

**Before upgrading**, keep your existing unique Web UI password or set one
using `SLSKD_PASSWORD`. If you use the command below, export that variable
privately in your shell first. Docker passes it through by name. If you use
Compose, add `SLSKD_PASSWORD` to the service's `environment` list and recreate
the container. A value in `/app/slskd.yml` under `web.authentication.password`
overrides the environment variable. Update or remove a legacy value there.
Update integrations that use the old Web UI password. `SLSKD_SLSK_PASSWORD`
is for your separate Soulseek account.

If the effective Web UI password is missing, blank or `slskd`, each start
generates a new one. For the example below, run
`docker exec slskd cat /app/data/security/initial-web-password.txt` in a
private terminal. See [first login](getting-started.md#first-run).

```shell
docker run -d \
  -e SLSKD_PASSWORD \
  -p 127.0.0.1:5030:5030 \
  -p 127.0.0.1:5031:5031 \
  -p 50300:50300/tcp \
  -p 50300:50300/udp \
  -v /srv/slskdn/app:/app \
  --name slskd \
  ghcr.io/snapetech-org/slskdn:latest
```

TCP carries Soulseek and mesh connections. UDP carries public DHT, overlay
control and QUIC. To change discovery after installation, open **System →
Security & Trust → Policies → Search and Network Policy** as an administrator.
Turn on **LAN-only DHT** or turn off **Enable DHT rendezvous**, then select
**Save DHT**. This administrator-only action works while broad remote YAML
editing is disabled. Restart the container when the app reports a pending
restart to apply the new discovery state. See [DHT controls](runtime-feature-gating.md#dht-controls)
if the configuration is mounted read-only.

The Docker image includes the core runtime tools used by the built-in media and
SongID paths: `ffmpeg`/`ffprobe`, `yt-dlp`, Chromaprint `fpcalc`, and
Microsoft `libmsquic` for .NET QUIC mesh transports on Linux. Larger
experimental recognizers such as Whisper, Demucs, SongRec, Panako, Audfprint,
C2PA tooling, and OCR engines are not bundled by default. They can be installed
after the container is running, or baked into a derived image when you
intentionally enable those workflows.

To populate optional heavyweight media tools in an existing container, run the
installer as root inside the container:

```shell
docker exec -u root slskd install-optional-media-tools distro ai-python
```

The installer supports explicit profiles:

| Profile | Installs |
| --- | --- |
| `distro` | Java 17/21, Python venv support, Tesseract OCR, build tools, Git, Rust/Cargo, curl, and native build libraries used by Cargo-installed recognizers, including SongRec's Linux GUI/audio headers |
| `ai-python` | `openai-whisper` and `demucs` in `/opt/slskdn-media-tools/python`, with `whisper` and `demucs` on `PATH` |
| `c2pa` | `c2patool` via Cargo |
| `songrec` | SongRec via a rustup-managed Cargo toolchain, exposed on `PATH` |
| `audfprint` | `audfprint.py` cloned under `/opt/slskdn-media-tools/audfprint` and exposed on `PATH` |
| `panako` | Installs `panako.jar` to `/usr/local/share/java/panako.jar`; downloads `PANAKO_JAR_URL` when set, otherwise builds JorenSix/Panako from source |
| `all` | Runs every profile |

Examples:

```shell
docker exec -u root slskd install-optional-media-tools distro ai-python c2pa songrec audfprint

docker exec -u root \
  -e PANAKO_JAR_URL=https://example.invalid/panako.jar \
  slskd install-optional-media-tools panako
```

For reproducible deployments, bake the tools into a derived image instead of
mutating a running container:

```dockerfile
FROM ghcr.io/snapetech-org/slskdn:latest

USER root
RUN install-optional-media-tools all
USER slskdn
```

For repeated local validation builds, use the bundled all-tools Dockerfile. It
uses BuildKit cache mounts for apt packages, Python wheels, Rust crates/toolchain
downloads, and Gradle artifacts, so the first build is large but later rebuilds
reuse the downloaded optional-tool dependencies:

```shell
DOCKER_BUILDKIT=1 docker build -t slskdn:all-tools \
  -f packaging/docker/Dockerfile.all-tools \
  --build-arg BASE_IMAGE=ghcr.io/snapetech-org/slskdn:latest \
  .
```

The all-tools image is intentionally large because it includes the complete
optional recognizer stack, including the Python AI packages and their transitive
runtime wheels. Keep substantial free Docker storage available for the final
image, temporary build layers, and cache mounts.

Stable releases also publish an amd64 omnibus testers image for operators who
want every optional prerequisite baked in and are willing to accept the image
size and supply-chain surface:

```shell
docker pull ghcr.io/snapetech-org/slskdn:omnibus

docker pull ghcr.io/snapetech-org/slskdn:2026101723-slskdn.351-omnibus
```

Use `ghcr.io/snapetech-org/slskdn:omnibus` for the latest stable testers image, or
pin the versioned `-omnibus` tag for reproducible internal validation. The
normal `latest` image remains smaller and includes only the default runtime
media prerequisites.

Use `SLSKDN_PIP_PACKAGES` to pin or replace the Python tool set in a derived
image, for example:

```dockerfile
FROM ghcr.io/snapetech-org/slskdn:latest

ENV SLSKDN_PIP_PACKAGES="openai-whisper==20250625 demucs==4.0.1"
USER root
RUN install-optional-media-tools distro ai-python
USER slskdn
```

Use `SLSKDN_RUST_TOOLCHAIN` and `SLSKDN_SONGREC_CRATE_VERSION` to pin the
SongRec toolchain and crate version when baking reproducible local-validation
images.

The app does not install these tools automatically when a UI feature is enabled.
That is intentional: installing Python, Java, Rust-built, or externally hosted
recognizers changes the container supply chain and often requires elevated
container permissions. The SongID capabilities API reports which specific tool
is missing and points Docker users at the matching installer profile.

For opt-in experimental media work, build an experimental media image from the
released runtime image:

```shell
docker build -t slskdn:experimental-media \
  -f packaging/docker/Dockerfile.experimental-media \
  --build-arg BASE_IMAGE=ghcr.io/snapetech-org/slskdn:latest \
  .
```

This variant adds the conservative distro-level prerequisites for OCR and local
recognizer experiments: `tesseract-ocr`, Java, Python, build tools, Git, and
Rust/Cargo. Tools without a stable distro package in the base image, such as
Whisper, Demucs, SongRec, Panako, Audfprint, and C2PA tooling, should still be
installed with `install-optional-media-tools`, installed in a pinned derived
image, or mounted into the container. For local validation where image size is
less important than feature coverage, build
`packaging/docker/Dockerfile.all-tools`. The SongID capabilities API reports
which specific command or file is missing and points Docker users at the
installer.

For an internet-facing or always-on host, prefer a hardened container launch.
This keeps the web UI on loopback for a reverse proxy or SSH tunnel, drops
Linux capabilities, prevents privilege escalation, and makes the container
filesystem read-only except for explicit state and download mounts:

```shell
docker run -d \
  --name slskd \
  --network host \
  --user <uid>:<gid> \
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
  -v <path/to/slskd.yml>:/etc/slskd/slskd.yml:ro \
  -v <path/to/application/data>:/app \
  -v <path/to/downloads>:/downloads \
  -v <path/to/shares>:/shares:ro \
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

For multiple download destinations, `:rw` only makes the Docker mount writable;
the host directory must also be writable by the container's runtime UID/GID.
See [Docker Download Permissions](docker-download-permissions.md) for the
recommended numeric `user:` setup, legacy `PUID`/`PGID` migration, host ownership and
ACL examples, and verification commands.

## Sharing an existing library

First, you need to map each share to the container as a volume. Then each
local directory within the container needs to be added to the configuration.
The image starts the launcher, Tini, and slskdN as the built-in `slskdn` user
by default. Use a numeric runtime user for host bind mounts and give that
user access to the writable host directories. For migration examples, see
[Docker Download Permissions](docker-download-permissions.md).

In the following example, assume that the slskd application directory is
`/srv/slskdn/app` on the Docker host, and that `/srv/media/music` and
`/srv/media/audiobooks` will be shared read-only. Download into a separate
writable directory under `/app` or mount a dedicated download directory.
The following examples enable remote configuration for the Policies editor.
Omit `SLSKD_REMOTE_CONFIGURATION=true` if you manage YAML on the host.

```shell
docker run -d \
  -p 127.0.0.1:5030:5030 \
  -p 127.0.0.1:5031:5031 \
  -p 50300:50300/tcp \
  -p 50300:50300/udp \
  -e SLSKD_REMOTE_CONFIGURATION=true \
  -v /srv/slskdn/app:/app \
  -v /srv/media/music:/music:ro \
  -v /srv/media/audiobooks:/ebooks:ro \
  --user 1000:1000 \
  --name slskd \
  ghcr.io/snapetech-org/slskdn:latest
```

Or, for `docker-compose`:

```yaml
version: "3"
services:
  slskd:
    user: "1000:1000"
    environment:
      - SLSKD_REMOTE_CONFIGURATION=true
    ports:
      - "127.0.0.1:5030:5030/tcp"
      - "127.0.0.1:5031:5031/tcp"
      - "50300:50300/tcp"
      - "50300:50300/udp"
    volumes:
      - /srv/slskdn/app:/app:rw
      - /srv/media/music:/music:ro
      - /srv/media/audiobooks:/ebooks:ro
    image: ghcr.io/snapetech-org/slskdn:latest
```
The YAML configuration file would contain:

```yaml
shares:
  directories:
    - /music
    - /ebooks
```

Optional Docker or Unraid template fields may appear in the container
environment as empty variables, for example `SLSKD_HEADLESS=`. Empty
`SLSKD_*` values are intentionally ignored, so they do not replace Boolean,
numeric, or path values from `slskd.yml` or the image defaults. Set an explicit
non-empty value when you want an environment variable override.

You can achieve the same configuration by setting the `SLSKD_SHARED_DIR` environment variable in the `docker run` command:

```shell
docker run -d \
  -p 127.0.0.1:5030:5030 \
  -p 127.0.0.1:5031:5031 \
  -p 50300:50300/tcp \
  -p 50300:50300/udp \
  -e SLSKD_REMOTE_CONFIGURATION=true \
  -v /srv/slskdn/app:/app \
  -v /srv/media/music:/music:ro \
  -v /srv/media/audiobooks:/ebooks:ro \
  -e "SLSKD_SHARED_DIR=/music;/ebooks" \
  --user 1000:1000 \
  --name slskd \
  ghcr.io/snapetech-org/slskdn:latest
```

Or, for `docker-compose`:

```yaml
version: "3"
services:
  slskd:
    user: "1000:1000"
    environment:
      - SLSKD_REMOTE_CONFIGURATION=true
      - "SLSKD_SHARED_DIR=/music;/ebooks"
    ports:
      - "127.0.0.1:5030:5030/tcp"
      - "127.0.0.1:5031:5031/tcp"
      - "50300:50300/tcp"
      - "50300:50300/udp"
    volumes:
      - /srv/slskdn/app:/app:rw
      - /srv/media/music:/music:ro
      - /srv/media/audiobooks:/ebooks:ro
    image: ghcr.io/snapetech-org/slskdn:latest
```
