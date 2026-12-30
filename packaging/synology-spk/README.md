# slskdN - Synology Package Center (SPK)

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

Install slskdN, an unofficial fork of slskd, on Synology NAS devices through Package Center. The package uses the daemon's standard Web UI, API, Soulseek, and documented extension settings.

## Installation

### Prerequisites

- Synology DSM 7.0 or later
- At least 2GB RAM available
- 2GB free storage space
- Internet connection for downloads

### Installing the Package

1. **Download the SPK file** from the [slskdN releases page](https://github.com/snapetech-org/slskdN/releases)
2. **Open Package Center** on your Synology DSM
3. **Click "Manual Install"** (top right)
4. **Upload the SPK file** (`slskdn.spk`)
5. **Follow the installation wizard**

### First-Time Setup

New installations bind the Web UI to NAS loopback. Use a restricted reverse
proxy or an existing SSH account with local forwarding. DSM versions below
7.0-40000 are unsupported. The Linux fixture tests configuration and daemon
restart. Native DSM installation, upgrade and reboot remain unverified.

1. Start slskdN in Package Center.
2. From your workstation, substitute your SSH account and NAS address and keep this tunnel open.

   ```sh
   ssh -N -L 127.0.0.1:15030:127.0.0.1:5030 user@your-nas-ip
   ```

3. Read the temporary password on the NAS using the command below. Sign in as
   `slskd` at <http://127.0.0.1:15030>.
4. Set a unique persistent password, configure Soulseek and review your shares.

## Configuration

### Package Settings

The package automatically configures:

- **Data directories** in `/var/packages/slskdn/shares/slskdn/`
- **Configuration file** at `/var/packages/slskdn/shares/slskdn/config/slskd.yml`
- **Service integration** with DSM

### Customizing Configuration

Edit the configuration file:
```
sudo vi /var/packages/slskdn/shares/slskdn/config/slskd.yml
```

Then restart the package from Package Center.

Until you set a persistent password, each start creates a temporary password with owner-only
permissions. Read it through DSM SSH with:

```sh
sudo cat /var/packages/slskdn/shares/slskdn/config/data/security/initial-web-password.txt
```

For a password that survives restarts, replace the blank
`web.authentication.password` value in the same file, then restart the
package. The current configuration keys are `soulseek.listen_port`,
`directories.downloads`, `directories.incomplete`, and `shares.directories`.

### Directory Structure

```
/var/packages/slskdn/
├── shares/slskdn/
│   ├── config/          # Configuration, data/ and logs/
│   ├── shared/          # Files you're sharing
│   ├── downloads/       # Downloaded files
│   └── incomplete/      # Temporary downloads
├── target/              # Application binaries
└── var/                 # Runtime data
```

## Usage

### Starting/Stopping

- **Via Package Center**: Select slskdN → Run/Stop
- **Via Command Line**:
  ```bash
  sudo /usr/local/etc/rc.d/slskdn.sh start
  sudo /usr/local/etc/rc.d/slskdn.sh stop
  sudo /usr/local/etc/rc.d/slskdn.sh status
  ```

### Accessing Web UI

- **URL**: http://127.0.0.1:15030 through the tunnel
  - **Credentials**: Use the configured Web UI account and password
- **Features**:
  - Search and access community content
  - Manage shared community resources
  - View transfer and service status
  - Configure advanced networking options

### Soulseek Network

- **Listen Port**: 50300 (TCP Soulseek and UDP public DHT)
- **Web UI Port**: 5030 (HTTP)
- **Firewall**: The installer requests peer TCP and UDP rules on 50300 when synofirewall is active.

## Storage Management

### Shared Folders

Create shared folders in DSM and configure them in slskdN:

1. **DSM Storage & Snapshots** → **Shared Folder** → Create
2. **slskdN Web UI** → Settings → Directories → Add shared folder

### Download Location

Configure download location in slskdN settings to point to a DSM shared folder.

### Permissions

The package creates a dedicated user/group:
- **User**: `slskdn`
- **Group**: `slskdn`

Ensure shared folders have appropriate permissions for this user.

## Performance Tuning

### For High-Performance NAS

```yaml
# In slskd.yml
global:
  upload:
    slots: 8
    speedLimit: 0
  download:
    slots: 16
    speedLimit: 0

system:
  memory:
    maxWorkingSet: 1024MB
```

### For Resource-Constrained NAS

```yaml
# In slskd.yml
global:
  upload:
    slots: 2
    speedLimit: 51200  # 50 MB/s
  download:
    slots: 4
    speedLimit: 102400  # 100 MB/s

system:
  memory:
    maxWorkingSet: 256MB
```

## Troubleshooting

### Service Won't Start

1. **Check logs**:
   ```bash
   cat /var/packages/slskdn/shares/slskdn/logs/*.log
   ```

2. **Check service status**:
   ```bash
   sudo /usr/local/etc/rc.d/slskdn.sh status
   ```

3. **Check port conflicts**:
   ```bash
   netstat -tln | grep -E '[:](5030|5031|50300)[[:space:]]'
   netstat -uln | grep -E ':50300[[:space:]]'
   ```

### Cannot Connect to Soulseek

- Verify username/password in configuration
- Check network connectivity
- Ensure TCP port 50300, UDP port 50300, and Web UI port 5030 are available
- Try different Soulseek listen port

### Storage Issues

- Check disk space: `df -h`
- Verify permissions on shared folders
- Ensure slskdn user has access

### Performance Issues

- Monitor resource usage in Resource Monitor
- Adjust upload/download slots in configuration
- Check for background processes consuming resources

## Upgrading

### Via Package Center

1. Download new SPK file
2. Package Center → Manual Install
3. Select upgrade option
4. Configuration is preserved

### Backup Configuration

Before upgrading, backup your configuration:
```bash
cp -r /var/packages/slskdn/shares/slskdn/config /volume1/backup/
```

## Uninstalling

1. **Stop the package** in Package Center
2. **Uninstall** from Package Center
3. **Optional**: Remove data directories
   ```bash
   sudo rm -rf /var/packages/slskdn
   ```

**Note**: User data is preserved during uninstallation for safety.

## Building the Package

### Prerequisites

- Linux system with Synology toolkit
- .NET 11 SDK, as pinned in the repository's `global.json`
- SPK packaging tools

### Build Process

```bash
# Build a linux-x64 SPK from source.
SLSKDN_VERSION=2026051600-slskdn.259 \
  packaging/synology-spk/build-spk.sh

# Reuse an existing publish directory instead of publishing again.
SLSKDN_VERSION=2026051600-slskdn.259 \
SLSKDN_SPK_PUBLISH_DIR=/path/to/publish-linux-x64 \
  packaging/synology-spk/build-spk.sh

# Override the Synology package architecture metadata for another DSM target.
SLSKDN_SPK_RUNTIME=linux-arm64 \
SLSKDN_SPK_ARCH=aarch64 \
SLSKDN_VERSION=2026051600-slskdn.259 \
  packaging/synology-spk/build-spk.sh
```

The builder publishes the real `slskd` application binary into `package.tgz`.
It fails if the payload does not contain an executable `slskd`.

## Security

New installs bind HTTP and HTTPS to 127.0.0.1 and skip the Web UI firewall
opening. Upgrades preserve existing YAML and may retain older firewall rules.
Review both Web UI ports (5030 and 5031) and remove obsolete allow rules.
For local-only access set `web.address` to `127.0.0.1` and restart the package.
Review peer rules separately if you change the default port. Public DHT
discovery is enabled by default.

## Advanced Features

### DHT discovery

Public BitTorrent DHT rendezvous is enabled by default for mesh peer discovery.
Public DHT nodes can observe the node's public IP address and advertised port.
Use **System → Security & Trust → Policies** to select LAN-only discovery or
turn DHT rendezvous off. This narrow administrator control is available while
broad remote YAML editing is disabled. See the
[DHT control guide](https://github.com/snapetech-org/slskdN/blob/main/docs/runtime-feature-gating.md#dht-controls)
for exact network behavior.

## Support

- **Documentation**: https://github.com/snapetech-org/slskdN#readme
- **Issues**: https://github.com/snapetech-org/slskdN/issues
- **Upstream slskd**: https://github.com/slskd/slskd
- **Synology Forums**: Community support
- **Soulseek Forums**: Network-specific help

## License

slskdN is licensed under GPL-3.0.

---

**Note**: This SPK package is designed for Synology DSM 7.0+.
Test thoroughly before deploying in production environments.
