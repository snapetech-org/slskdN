# slskdN - Synology Package Center (SPK)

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

After installation:

1. **Start slskdN**: Package Center → Installed → slskdN → Run
2. **Access Web UI**: Open http://your-nas-ip:5030
3. **Set Web UI credentials**: Configure a unique Web UI password before allowing remote access
4. **Configure Soulseek**: Enter your Soulseek credentials
5. **Set Up Shares**: Configure shared folders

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

On first start, the daemon writes a temporary Web UI password with owner-only
permissions. Read it through DSM SSH with:

```sh
sudo cat /var/packages/slskdn/shares/slskdn/config/security/initial-web-password.txt
```

For a password that survives restarts, replace the blank
`web.authentication.password` value in the same file, then restart the
package. The current configuration keys are `soulseek.listen_port`,
`directories.downloads`, `directories.incomplete`, and `shares.directories`.

### Directory Structure

```
/var/packages/slskdn/
├── shares/slskdn/
│   ├── config/          # Configuration files
│   ├── shared/          # Files you're sharing
│   ├── downloads/       # Downloaded files
│   ├── incomplete/      # Temporary downloads
│   └── logs/           # Application logs
├── target/              # Application binaries
└── var/                 # Runtime data
```

## Usage

### Starting/Stopping

- **Via Package Center**: Select slskdN → Run/Stop
- **Via DSM Desktop**: Click slskdN icon
- **Via Command Line**:
  ```bash
  sudo /usr/local/etc/rc.d/slskdn.sh start
  sudo /usr/local/etc/rc.d/slskdn.sh stop
  sudo /usr/local/etc/rc.d/slskdn.sh status
  ```

### Accessing Web UI

- **URL**: http://your-nas-ip:5030
  - **Credentials**: Use the configured Web UI account and password
- **Features**:
  - Search and access community content
  - Manage shared community resources
  - View transfer and service status
  - Configure advanced networking options

### Soulseek Network

- **Listen Port**: 50300 (TCP Soulseek and UDP public DHT)
- **Web UI Port**: 5030 (HTTP)
- **Firewall**: Automatically configured if enabled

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
   netstat -tln | grep :5030
   netstat -tln | grep :50300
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

The package does not configure DSM firewall rules or claim to make the Web UI
private. Set a unique Web UI password before allowing remote access. Restrict
the Web UI with DSM firewall rules or a trusted reverse proxy, and check the
package's configuration and share permissions after installation. Public DHT
discovery is enabled by default and is described below.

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
