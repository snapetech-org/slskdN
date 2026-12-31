# slskdN - Homebrew Formula

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

Install SnapeTech's unofficial fork of slskd on macOS using the `slskdn`
Homebrew formula. The project is maintained separately from upstream slskd.

## Installation

### Prerequisites

- macOS 10.15 or later
- [Homebrew](https://brew.sh/) package manager

The published Homebrew formula uses a self-contained release archive, so you do
not need to install the .NET SDK or runtime to run slskdN.

### Install slskdN

```bash
# Add the slskdN tap (once available)
# brew tap slskd/slskdn

# Install slskdN
brew install slskd/slskdn/slskdn
```

## Usage

### Start slskdN Service

```bash
# Start slskdN as a background service
brew services start slskdn

# Check service status
brew services list | grep slskdn
```

### Access Web UI

Open http://localhost:5030 in your browser.

### First-Time Setup

1. **Create Account**: Set up an admin username and password
2. **Configure Soulseek**: Enter your Soulseek network credentials
3. **Set Up Shares**: Configure folders to share with other users
4. **Optional network features**: Review mesh and DHT behavior before enabling extensions
5. **Start Using**: Search for and download files!

Public DHT is enabled by default for mesh peer discovery and can reveal the
node's public IP address and port to DHT participants. It is not an anonymity
feature. Use **System → Security & Trust → Policies** to select LAN-only DHT or
disable DHT discovery, then choose **Save DHT**. This administrator control
works without enabling broad remote YAML editing. Restart when the app reports
a pending restart to apply the change.

## Configuration

### Configuration File

The main configuration file is located at:
```
$(brew --prefix)/etc/slskdn/slskd.yml
```

### Data Directories

slskdN stores data in:
```
$(brew --prefix)/var/slskdn/
├── shared/          # Files you're sharing
├── downloads/       # Downloaded files
└── incomplete/      # Temporary download files
```

### Environment Variables

You can override configuration using environment variables:

```bash
# Set custom web UI port
export SLSKD_HTTP_PORT=8080

# Keep the Web UI on the local machine unless a reverse proxy is configured
export SLSKD_HTTP_ADDRESS=127.0.0.1

# Set SLSKD_NO_HTTPS=false and configure web.https.certificate in YAML

# Set Soulseek listen port
export SLSKD_SLSK_LISTEN_PORT=2235

# Configure data directories
export SLSKD_SHARED_DIR="/path/to/shared"
export SLSKD_DOWNLOADS_DIR="/path/to/downloads"
```

## Advanced Configuration

### Soulseek Network Settings

```yaml
# In $(brew --prefix)/etc/slskdn/slskd.yml
soulseek:
  username: "your_soulseek_username"
  password: "your_soulseek_password"
  listen_port: 50300
```

### Web UI Settings

```yaml
web:
  port: 5030
  address: 127.0.0.1
  https:
    disabled: true
```

### Security Settings

Use the documented `web.authentication` settings for the Web UI password and
API keys. See the [authentication reference](../../docs/config.md#authentication).

### Public DHT discovery

```yaml
dht:
  enabled: true
  lan_only: false
```

Set `lan_only: true` to skip public bootstrap, lookup, and announce. Set
`enabled: false` to stop DHT rendezvous. Other enabled transports can still
connect to known peers.

## Troubleshooting

### Service Won't Start

```bash
# Check service status
brew services list

# View logs
tail -f $(brew --prefix)/var/log/slskdn.log
tail -f $(brew --prefix)/var/log/slskdn.error.log
```

### Cannot Connect to Soulseek

1. Verify username/password are correct
2. Check network connectivity
3. Ensure port 2234 is not blocked by firewall
4. Try a different Soulseek listen port

### Permission Issues

```bash
# Fix permissions on data directories
sudo chown -R $(whoami) $(brew --prefix)/var/slskdn
chmod -R 755 $(brew --prefix)/var/slskdn
```

### Port Conflicts

If port 5030 is already in use:

```bash
# Edit configuration file
nano $(brew --prefix)/etc/slskdn/slskd.yml

# Change port and restart
brew services restart slskdn
```

## Upgrading

```bash
# Update Homebrew
brew update

# Upgrade slskdN
brew upgrade slskdn

# Restart service
brew services restart slskdn
```

## Uninstalling

```bash
# Stop service
brew services stop slskdn

# Remove service
brew services remove slskdn

# Uninstall slskdN
brew uninstall slskdn

# Remove configuration (optional)
rm -rf $(brew --prefix)/etc/slskdn
rm -rf $(brew --prefix)/var/slskdn
```

## Development

### Building from Source

Install the [.NET 11 SDK](https://dotnet.microsoft.com/download) specified by
the repository's `global.json` before building.

```bash
# Clone repository
git clone https://github.com/snapetech-org/slskdN.git
cd slskdn

# Build for macOS
dotnet publish src/slskd/slskd.csproj \
  -c Release \
  -r osx-x64 \
  --self-contained true \
  -p:PublishSingleFile=true \
  -p:PublishTrimmed=true \
  -o ./bin/publish/osx-x64

# Test installation
./bin/publish/osx-x64/slskd --version
```

### Updating the Formula

When new releases are available, update the formula:

1. Update version and URLs in `slskdn.rb`
2. Update SHA256 hash: `shasum -a 256 <downloaded-tarball>`
3. Test the formula: `brew install --build-from-source slskdn.rb`
4. Submit pull request to homebrew-core

## Features

slskdN includes these documented workflows:

- Soulseek search, browsing, and file transfers through the Web UI and API
- Public or LAN-only DHT rendezvous for mesh peer discovery
- Optional mesh, pod, and VPN-agent workflows with maturity described in the feature inventory
- Web UI authentication, HTTPS, and API-key controls

## Support

- **Documentation**: https://github.com/snapetech-org/slskdN#readme
- **Issues**: https://github.com/snapetech-org/slskdN/issues
- **Upstream slskd**: https://github.com/slskd/slskd
- **Discussions**: GitHub Discussions
- **Soulseek Forums**: Community support

## License

slskdN is licensed under GPL-3.0.

## Contributing

Contributions are welcome! See the main repository for contribution guidelines.
