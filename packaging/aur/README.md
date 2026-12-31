# slskdn AUR Packages

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

This directory contains SnapeTech's unofficial slskd fork packages for the
Arch User Repository (AUR). The AUR package names are `slskdn` and
`slskdn-bin`.

## Package identity and installation mode

The AUR packages intentionally use the existing slskd service and data paths
for an in-place migration. They conflict with the upstream `slskd` packages,
so pacman will refuse to install both at once. Back up the configuration and
data before migrating. For an isolated side-by-side trial, use the Linux
release installer's `--isolated-trial` profile instead of the AUR package.

Public BitTorrent DHT discovery is enabled by default and can reveal your
public IP address and port to DHT participants. Administrators can switch to
LAN-only DHT or turn off rendezvous under System → Security & Trust → Policies,
select **Save DHT**, then restart the daemon when prompted.

The in-place migration uses these paths:

| Resource | Path |
|----------|------|
| Binary launcher | `/usr/lib/slskd/slskd` |
| Bundled release payload | `/usr/lib/slskd/current/` |
| Symlink | `/usr/bin/slskd` |
| Config | `/etc/slskd/slskd.yml` |
| Data | `/var/lib/slskd/` |
| Service | `slskd.service` |
| User | `slskd` |

- Existing configuration and data remain at the listed paths. Review the
  `pacnew` file and the release migration notes before restarting.

## Packages

### slskdn-bin (Recommended)

Binary package - quick installation, no build dependencies.
The package bundles the published self-contained .NET 11 runtime from the
GitHub release zip, so it should not depend on distro `aspnet-runtime` packages.

```bash
yay -S slskdn-bin
```

### slskdn

Source package - builds from source, requires build dependencies.

```bash
yay -S slskdn
```

## In-place migration from slskd

Stop the existing service and back up `/etc/slskd` and `/var/lib/slskd`. Then
remove the upstream package and install one of the slskdn AUR packages:

```bash
sudo systemctl stop slskd
sudo tar -C / -czf "$HOME/slskd-before-slskdn-$(date +%F).tar.gz" etc/slskd var/lib/slskd
yay -R slskd        # Remove old package
yay -S slskdn-bin   # Install slskdn

# Service continues to work
sudo systemctl restart slskd
```

The new package uses `/etc/slskd/slskd.yml` and `/var/lib/slskd/`. Check the
backup and merged configuration before starting `slskd.service`.

If an upgrade prints:

```text
warning: /etc/slskd/slskd.yml installed as /etc/slskd/slskd.yml.pacnew
```

pacman preserved your existing config and wrote the new packaged defaults to
`.pacnew`. Review the diff and merge only the defaults you want:

```bash
sudo diff -u /etc/slskd/slskd.yml /etc/slskd/slskd.yml.pacnew
sudo nano /etc/slskd/slskd.yml
sudo rm /etc/slskd/slskd.yml.pacnew
sudo systemctl restart slskd
```

AUR packages keep the drop-in launcher path at `/usr/lib/slskd/slskd`, but the bundled release payload now lives under `/usr/lib/slskd/current/` (backed by a versioned `releases/` directory). That keeps the compatibility path stable while avoiding pacman upgrade collisions with stale root-level payload files from older/manual installs.

Package upgrades restart `slskd.service` only when it is already running. Fresh installs still leave the service stopped until you review the config and run `systemctl enable --now slskd`.

## Fresh Installation

```bash
# Install
yay -S slskdn-bin

# Set web.authentication.password before starting. To skip public DHT,
# set lan_only: true under dht in the same file.
sudo nano /etc/slskd/slskd.yml

# Start service
sudo systemctl enable --now slskd

# Access web UI
xdg-open http://localhost:5030
```

## File Permissions

The AUR packages run the service as the `slskd` system user and group. Package
upgrades set the configuration file to mode 0600 and the three managed
data directories to 0750. The service uses a 0027 umask. Edit credentials
with `sudoedit /etc/slskd/slskd.yml`. If other services need access, grant
them read access to the downloads directory specifically. Keep any existing
music collection read-only. Check permissions on older files separately.

### Optional AUR extras for SongID workflows

`slskdn` installs with only the core runtime dependencies. If you want full SongID workflows, install any of these optional packages separately.

- `ffmpeg` — audio decoding and media handling used by SongID/AcoustID pipelines
- `python` — Python runtime for optional SongID tools
- `python-torchaudio` — optional advanced Python fingerprint and analysis features
- `docker` — containerized deployment (optional)

Why this is optional:
- Slskdn works without these for normal transfer/search/download behavior.
- SongID uses them only when advanced audio analysis is enabled in configuration.
- Keeping them optional avoids blocking installs on systems that do not need SongID extras or are behind Python package availability delays.

To avoid every optional dependency prompt (or accidental “all”), install like this:

```bash
yay -S --noconfirm slskdn-bin
```

## Configuration

The default config is at `/etc/slskd/slskd.yml`. Key settings:

```yaml
soulseek:
  username: your_username
  password: your_password

directories:
  downloads: /var/lib/slskd/downloads
  incomplete: /var/lib/slskd/incomplete

web:
  address: 127.0.0.1
  port: 5030
  https:
    disabled: true
  authentication:
    username: admin
    password: your_web_password

shares:
  directories:
    - /path/to/your/music
```

## CI / Release

- **Checksums** cover the exact source archive or binary zip and all four static files. A checksum mismatch stops installation. Check the tagged source or release digest before replacing a cached artifact.
- **Source archive root**: the `slskdn` source package downloads lower-case release URLs, but GitHub extracts the `snapetech/slskdN` tag archive under a case-preserving `slskdN-<tag>/` directory. Keep the source PKGBUILD `cd` path tied to `_archive_root`, not `${pkgname}`, so clean `yay` builds can enter the extracted tree.

## Building Manually

```bash
# Clone
git clone https://aur.archlinux.org/slskdn-bin.git
cd slskdn-bin

# Build and install
makepkg -si
```
