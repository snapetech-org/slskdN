# slskdn on Proxmox LXC

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

Template and scripts to run SnapeTech's unofficial fork of slskd in a Proxmox
**LXC** (Linux Container). The standalone `slskdn` package shares slskd's
configuration and service paths; back up before migrating an existing install.

Public BitTorrent DHT discovery is enabled by default and can reveal your
public IP address and port. Change it under System → Security & Trust →
Policies with **Save DHT**, then restart when the app reports a pending restart.

## Quick start

1. **Create an LXC** from a Debian 12 or Ubuntu 22.04 template (see below).
2. **Bind-mount** storage for app data and downloads (optional but recommended).
3. **Run the setup script** inside the container: `setup-inside-ct.sh`.
4. **Edit** `/etc/slskd/slskd.yml` (Soulseek username, shares, etc.).
5. **Start**: `systemctl enable --now slskd`.
6. **Web UI** at `http://127.0.0.1:5030` inside the container. For remote access, use an SSH tunnel to its loopback interface.

## 1. Create the LXC

On the Proxmox host:

```bash
# Download a Debian 12 or Ubuntu 22.04 template (if needed)
pveam update
pveam available | grep -E "debian-12|ubuntu-22"
pveam download local debian-12-standard_12.2-1_amd64.tar.zst

# Create the container (adjust VMID and storage)
pct create 200 local:vztmpl/debian-12-standard_12.2-1_amd64.tar.zst \
  --hostname slskdn \
  --memory 512 --swap 256 \
  --cores 1 \
  --rootfs local-lvm:4 \
  --net0 name=eth0,bridge=vmbr0,ip=dhcp \
  --unprivileged 1
```

For bind-mounts (app data, downloads, shares), add `mp` entries. Example (`/etc/pve/lxc/200.conf` or via `pct set`):

```
mp0: /mnt/pve/storage/slskdn-data,mp=/var/lib/slskd
mp1: /mnt/pve/storage/slskdn-downloads,mp=/var/lib/slskd/downloads
```

Then:

```bash
pct start 200
pct exec 200 -- bash
```

## 2. Run the setup script inside the CT

**This setup script is for a fresh, dedicated LXC.** It installs
`slskd.service` and uses `/etc/slskd` and `/var/lib/slskd`; running it inside a
container that already hosts slskd can replace that service and app tree. For
an isolated side-by-side trial inside an existing Linux host or CT, use the
release installer’s `--preview --isolated-trial` flow documented in the
repository README and verify the release attestation first. Releases published
before the attestation workflow cannot pass that verification. A dedicated
LXC has its own service and port namespace.

Copy `setup-inside-ct.sh` into the container (or clone the repo, or run via `pct push`), then:

```bash
chmod +x setup-inside-ct.sh
./setup-inside-ct.sh
```

The script will:

- Install the native dependencies for the self-contained release
- Download the slskdn Linux x64 release from GitHub
- Extract to `/opt/slskdn`
- Create `slskd` user and `/var/lib/slskd`, `/etc/slskd`
- Install a systemd unit and minimal config
- **Not** start the service (you edit config first)

The following command is for the same fresh dedicated CT described above; it
does not install alongside an existing `slskd` service. You can pin a specific
release tag with `SLSKDN_VERSION`:

```bash
SLSKDN_VERSION=v2026121619-slskdn.362 ./setup-inside-ct.sh
```

If `SLSKDN_VERSION` is not set, the script resolves the latest release tag from GitHub automatically.

## 3. Configure and start

```bash
nano /etc/slskd/slskd.yml
# Set: soulseek.username, soulseek.password, shares.directories, directories.downloads, etc.

systemctl enable --now slskd
systemctl status slskd
```

## Ports

| Port  | Purpose                    |
|-------|----------------------------|
| 5030  | Web UI (HTTP)              |
| 5031  | HTTPS (if enabled)         |
| 50300 | Soulseek (forward on router) |

## Example pct.conf snippet

See `slskdn.conf.example` for `pct.conf`-style options you can merge into `/etc/pve/lxc/<vmid>.conf`.

## Alternative: Debian package

If you use our PPA or a .deb:

```bash
apt update && apt install -y slskdn
# Config: /etc/slskd/slskd.yml; data: /var/lib/slskd
systemctl enable --now slskd
```

The `setup-inside-ct.sh` path (binary from GitHub) is for when no repo is available.

## Links

- [slskdn](https://github.com/snapetech-org/slskdN)
- [Proxmox LXC](https://pve.proxmox.com/pve-docs/chapter-pct.html)

The service starts the bundled launcher at `/opt/slskdn/slskd`. Install an updated release for runtime patches. The [Linux recovery steps](../../docs/installation/linux.md) also apply to interrupted container installs.
