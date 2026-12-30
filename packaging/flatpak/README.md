# slskdN for Flatpak

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

This is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
The local bundle installs as `tech.snape.slskdN`. It runs a daemon with a
browser interface. The manifest pins a **released Linux x86-64 archive** and
its checksum. Building the bundle does not compile the current checkout.

## Build and install

Install Flatpak and flatpak-builder. With the Flathub remote configured for
your user, run these commands from the repository root.

```bash
flatpak install --user flathub org.freedesktop.Platform//25.08 org.freedesktop.Sdk//25.08
bash packaging/flatpak/build.sh
flatpak install --user ./packaging/flatpak/slskdn.flatpak
```

## Before the first launch

**Public BitTorrent DHT discovery is enabled by default.** Other nodes can
learn your IP and port. To keep it off from startup, create the configuration
below **before** launching. Choose a unique password and protect the file with
mode 0600. When supplying your own file, the wrapper keeps it unchanged.

```yaml
web:
  address: 127.0.0.1
  authentication:
    password: "replace-with-your-own-unique-password"
dht:
  enabled: false
```

Otherwise, the wrapper creates
`~/.var/app/tech.snape.slskdN/config/slskdn/slskd.yml` on first launch with a
random, persistent Web UI password. Read the `web.authentication.password`
field privately. Never include it in a support request.

Run `flatpak run tech.snape.slskdN` and open <http://127.0.0.1:5030>. Sign in
as `slskd`. Configure your separate Soulseek account and choose which folders
to share. Changes to [DHT settings](../../docs/runtime-feature-gating.md#dht-controls)
require a restart. Older releases may require editing the YAML file directly.

To use a different HTTP port, stop the daemon, apply the override and start
again.

```bash
flatpak override --user --env=SLSKD_HTTP_PORT=8080 tech.snape.slskdN
```

## File and network access

- Network access is necessary for Soulseek. The wrapper forces local HTTP on
  127.0.0.1 and disables the separate HTTPS listener. Older releases could bind
  HTTPS to all interfaces even with a loopback HTTP address. These command-line
  settings also apply to migrated profiles.
- The wrapper uses the `slskdn` subdirectory of the XDG Downloads folder for
  completed files and app-private cache storage for incomplete transfers.
- The manifest permits reading Music, Videos, Pictures and Documents. It grants
  no write access to those folders. The generated configuration lists no shares.
- The daemon needs no display or device sockets. Check effective permissions
  with `flatpak info --show-permissions tech.snape.slskdN` and check overrides
  with `flatpak override --user --show tech.snape.slskdN`. Review system-wide
  overrides as well. A writable library override removes that protection.

## Migrating from io.github.slskd.slskdn

Stop the old app, back up `~/.var/app/io.github.slskd.slskdn/` and install
the new bundle. The two app IDs have separate storage. Copy only the required
configuration and data into the corresponding folders under
`~/.var/app/tech.snape.slskdN/`. Before starting the new app, set a unique
Web UI password, check the bind address, update download paths and review
shares. Check old permission overrides individually. Keep the backup until
you have verified login, downloads and the list of shares.

[Native migration, permission and transfer results for .362](../linux/qualification-20261230.md#native-flatpak)
