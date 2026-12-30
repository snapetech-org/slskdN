# Optional media tools in Docker

<!-- manual-nav -->
[Manual](../README.md) · [Choose an installation](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

These examples use the [Docker Run](../docker.md) container name. Check the image version and [SongID capability report](../songid-discovery.md) before adding tools.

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
docker exec -u root slskdn install-optional-media-tools distro ai-python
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
docker exec -u root slskdn install-optional-media-tools distro ai-python c2pa songrec audfprint

docker exec -u root \
  -e PANAKO_JAR_URL=https://example.invalid/panako.jar \
  slskdn install-optional-media-tools panako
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

Some releases also provide an amd64 omnibus testers image for operators who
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
