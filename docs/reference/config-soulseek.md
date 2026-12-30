# Soulseek account, chat, listener and proxy

<!-- manual-nav -->
[Manual](../README.md) · [Reference](README.md) · [A–Z](../index.md)

[Auto-Joining Rooms](#auto-joining-rooms) · [Server Connection](#server-connection) · [Username and Password](#username-and-password) · [Native Interests](#native-interests) · [Distributed Network](#distributed-network) · [Listen IP Address and Port](#listen-ip-address-and-port) · [Type-1 Peer, Distributed, and File Transfer Obfuscation](#type-1-peer-distributed-and-file-transfer-obfuscation) · [Soulseek Mesh Rendezvous and Capability Handshakes](#soulseek-mesh-rendezvous-and-capability-handshakes) · [Other](#other) · [Connection Options](#connection-options) · [Diagnostic Level](#diagnostic-level)
<!-- /manual-nav -->

[Configuration reference](../config.md) · [Example YAML](../../config/slskd.example.yml)

## Chat Rooms and Private Messaging

### Auto-Joining Rooms

A configured list of chat rooms will now be automatically joined on connect.

The list can be specified via command line (e.g. --rooms <room1> --rooms <room2>), with the SLSKD_ROOMS environment variable (rooms separated by a semicolon).

Additionally, when the client is disconnected, any rooms that were joined at the time of the disconnect are rejoined upon reconnect, as long as the app hasn't been restarted in between.

| Command-Line  | Environment Variable | Description                             |
| ------------- | ---------------------| ----------------------------------------|
| `--rooms`     | `SLSKD_ROOMS`        | A list of chat rooms to join on startup |

#### **YAML**
```yaml
rooms:
  - <room 1>
  - <room 2>
```


## Soulseek Configuration

The Soulseek configuration determines how slskd interacts with the Soulseek network and the vendored [slskNet.Runtime](https://github.com/snapetech/slskNet.Runtime) library, which is derived from Soulseek.NET.

### Server Connection

By default the application connects to `vps.slsknet.org` on port `2271`.  This should work for nearly everyone, but it is possible to override both defaults if necessary.

| Command-Line     | Environment Variable | Description                        |
| ---------------- | ---------------------| -----------------------------------|
| `--slsk-address` | `SLSKD_SLSK_ADDRESS` | The address of the Soulseek server |
| `--slsk-port`    | `SLSKD_SLSK_PORT`    | The port of the Soulseek server    |

#### **YAML**
```yaml
soulseek:
  address: vps.slsknet.org
  port: 2271
```

### Username and Password

Credentials to log in to the Soulseek network.

Changing either of these values requires the server connection to be reset.

The password field is masked when serializing options to JSON or YAML to avoid inadvertently exposing the value.

| Command-Line      | Environment Variable       | Description                           |
| ----------------- | -------------------------- | ------------------------------------- |
| `--slsk-username` | `SLSKD_SLSK_USERNAME`      | The username for the Soulseek network |
| `--slsk-password` | `SLSKD_SLSK_PASSWORD`      | The password for the Soulseek network |

#### **YAML**
```yaml
soulseek:
  username: <username>
  password: <password>
```

### Native Interests

slskdN can publish configured native Soulseek liked and disliked interests after login. These values are public to Soulseek interest/recommendation features, so keep them intentional and concise.

| Command-Line              | Environment Variable           | Description                                             |
| ------------------------- | ------------------------------ | ------------------------------------------------------- |
| `--slsk-liked-interests`  | `SLSKD_SLSK_LIKED_INTERESTS`   | Native Soulseek interests to publish as likes after login |
| `--slsk-hated-interests`  | `SLSKD_SLSK_HATED_INTERESTS`   | Native Soulseek interests to publish as dislikes after login |

#### **YAML**
```yaml
soulseek:
  liked_interests:
    - jazz
    - lossless
  hated_interests:
    - low bitrate
```

### Distributed Network

Options for the Soulseek distributed network, which is how search requests are delivered.

The distributed network should only be disabled if no files are being shared.

Child connections should generally only be disabled on low spec systems or situations where network bandwidth is scarce. Received search requests are re-broadcast to each child connection, and incoming requests are numerous. Consider increasing the child limit from the default of 25 on systems with CPU and memory headroom.

Depending on the current state, changing these values may require the server connection to be reset.

| Command-Line              | Environment Variable    | Description                                                                                                                                                                           |
| ------------------------- | ----------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `--slsk-no-dnet`          | `SLSKD_SLSK_NO_DNET`          | Determines whether the distributed network is disabled. If disabled, the client will not obtain a parent or any child connections, and will not receive distributed search requests. |
| `--slsk-dnet-no-children` | `SLSKD_SLSK_DNET_NO_CHILDREN` | Determines whether to disallow distributed children                                                                                                                                   |
| `--slsk-dnet-children`    | `SLSKD_SLSK_DNET_CHILDREN`    | The maximum number of distributed children to accept                                                                                                                                  |
| `--slsk-dnet-logging`     | `SLSKD_SLSK_DNET_LOGGING`     | Determines whether to enable distributed network logging

#### **YAML**
```yaml
soulseek:
  distributed_network:
    disabled: false
    disable_children: false
    child_limit: 25
```

### Listen IP Address and Port

The local IP address and port on which the application listens for incoming connections.

As with any other Soulseek client, configuring the listen port and port forwarding ensures full connectivity with other clients, including those without a correctly configured a listening port.

Symptoms of a misconfigured listen port include poor search results and the inability to browse or retrieve user information for some users.

The local IP address defaults to 0.0.0.0, and this should be correct for most people.  If you have multiple network adapters or are using a VPN you may want to set this value to ensure
incoming traffic is properly routed.

If your VPN provider assigns dynamic forwarded ports, use the
[slskdN VPN Agent](../../src/slskdN.VpnAgent/README.md) rather than hard-coding a
stale listen port. The Web UI/API can usually remain local or LAN-bound while
Soulseek traffic uses VPN egress. When VPN integration is enabled, the agent
keeps the configured local `soulseek.listen_port` bound and advertises the
active provider mapping as the public Soulseek port. The public and local ports
may therefore differ, while plain/type-1 Soulseek and mesh TCP still share one
TCP forward by default.

For a home instance behind CGNAT, the
[self-hosted relay mode](../../src/slskdN.VpnAgent/self-hosted-relay.md) uses a
private Tailscale or WireGuard control URL and requires
`integrations.vpn.self_hosted_relay: true` together with
`integrations.vpn.port_forwarding: true`. This explicit mode enables relay
diagnostics without probing optional relay endpoints on ordinary Gluetun
installations.

When Gluetun's control server uses an API key or Basic authentication, allow
the configured credentials to access `GET /v1/publicip/ip`. If
`integrations.vpn.port_forwarding` is enabled, also allow `GET /v1/portforward`.
Keep the control server on a private container or host network; do not expose it
to the public internet.

| Command-Line                | Environment Variable           | Description                                                      |
| --------------------------- | ------------------------------ | ---------------------------------------------------------------- |
| `--slsk-listen-ip-address`  | `SLSKD_SLSK_LISTEN_IP_ADDRESS` | The local IP address on which to listen for incoming connections |
| `--slsk-listen-port`        | `SLSKD_SLSK_LISTEN_PORT`       | The port on which to listen for incoming connections             |

#### **YAML**
```yaml
soulseek:
  listen_ip_address: 0.0.0.0
  listen_port: 50300
```

### Type-1 Peer, Distributed, and File Transfer Obfuscation

slskdN exposes Soulseek type-1 peer-message, distributed-message, and file-transfer obfuscation as a first-class feature option. It defaults to `enabled: true` in `compatibility` mode, which means regular Soulseek paths stay available and obfuscated reachability is added for compatible peers. The runtime advertises obfuscation metadata, accepts type-1 obfuscated peer-message, distributed-message, and file-transfer connections, and can prefer compatible outbound obfuscated dials.

This is obfuscation, not transport security. It should be treated as a compatibility and traffic-shaping posture, not encryption. Current runtime support covers peer-message (`P`), distributed-network message (`D`), and file-transfer (`F`) streams, with regular fallback retained for all three.

Modes:

| Mode | Intent |
| ---- | ------ |
| `compatibility` | Keep regular peer/distributed/transfer reachability available and add obfuscated reachability when runtime support exists. This is the default and safest broad-client posture. |
| `prefer` | Prefer type-1 obfuscated outbound peer/distributed/transfer dials when compatible peer metadata is available, while preserving regular fallback. |
| `only` | Reserved for obfuscated-only reachability. The current runtime rejects this mode because slskdN keeps regular fallback for legacy clients. |

| Command-Line                             | Environment Variable                         | Description |
| ---------------------------------------- | -------------------------------------------- | ----------- |
| `--slsk-obfuscation`                     | `SLSKD_SLSK_OBFUSCATION`                     | Enables the type-1 obfuscation feature option and status reporting |
| `--slsk-obfuscation-mode`                | `SLSKD_SLSK_OBFUSCATION_MODE`                | Obfuscation posture: `compatibility`, `prefer`, or `only` |
| `--slsk-obfuscation-listen-port`         | `SLSKD_SLSK_OBFUSCATION_LISTEN_PORT`         | Dedicated type-1 obfuscated peer/distributed/transfer listen port; `0` (default) shares `listen_port` instead, with plain and obfuscated connections distinguished per-connection |
| `--slsk-obfuscation-advertise-regular-port` | `SLSKD_SLSK_OBFUSCATION_ADVERTISE_REGULAR_PORT` | Advertises the regular listen port alongside obfuscation metadata |
| `--slsk-obfuscation-prefer-outbound`     | `SLSKD_SLSK_OBFUSCATION_PREFER_OUTBOUND`     | In `prefer` mode, prefers compatible type-1 obfuscated outbound peer/distributed/transfer dials |

#### **YAML**
```yaml
soulseek:
  listen_port: 50300
  obfuscation:
    enabled: true
    mode: compatibility
    listen_port: 0
    advertise_regular_port: true
    prefer_outbound: true  # only changes outbound priority when mode is prefer
```

With the default `obfuscation.listen_port: 0`, obfuscated peer/distributed/transfer connections are accepted on the same TCP socket as `soulseek.listen_port` -- there's nothing extra to forward. On each accepted connection, slskdN reads the first bytes and tests whether they form a plausible plain init frame; if not, it treats them as the start of an obfuscated frame. Set `obfuscation.listen_port` to an explicit nonzero value only if you need obfuscated connections to arrive on a dedicated port instead.

Mesh-DHT and overlay transport selection uses the separate `security.adversarial` options. The code has experimental Tor, I2P, WebSocket tunnel, HTTP tunnel, obfs4, and meek paths for selected mesh operations, with normal-route fallback when an alternate transport is unavailable. This is not a complete privacy or censorship-resistance guarantee: it does not wrap the official Soulseek server connection or the separate public BitTorrent DHT rendezvous layer. Public DHT remains on by default and can expose the node's public IP and port. The older setup pages in [`docs/anonymity`](../anonymity/privacy-layer-user-guide.md) have been withdrawn because their examples and claims were not qualified.

### Soulseek Mesh Rendezvous and Capability Handshakes

slskdN can use the native Soulseek interest graph as an explicit rendezvous path for finding other slskdN mesh peers. This is separate from DHT rendezvous and is disabled by default because enabling it publishes the recognizable `slskdn-mesh-v1` interest tag on the configured Soulseek account.

Runtime capability handshakes are separate from rendezvous interest publishing. When enabled, slskdN peers can exchange signed capability descriptors over Soulseek peer-message connections. Capability file discovery still falls back to `@@slskdn/__caps__.json` when a runtime descriptor is unavailable.

| YAML option | Default | Description |
| ----------- | ------- | ----------- |
| `mesh.enable_soulseek_capability_handshake` | `false` | Opts into slskdN peer capability descriptor exchange over Soulseek peer-message connections. |
| `mesh.enable_soulseek_rendezvous` | `false` | Allows System -> Mesh and API callers to publish/remove the public `slskdn-mesh-v1` rendezvous interest and query rendezvous candidates. |
| `mesh.probe_soulseek_rendezvous_capabilities` | `false` | Probes rendezvous candidates for runtime peer capability descriptors when running active rendezvous discovery. |

#### **YAML**
```yaml
mesh:
  enable_soulseek_capability_handshake: false
  enable_soulseek_rendezvous: false
  probe_soulseek_rendezvous_capabilities: false
```

### Other

Users can configure "profile" information for other users on the network to view, including a description and a photo.  Note that Soulseek NS doesn't support .PNG,
so formats .JPG/.JPEG, .GIF, and .BMP are advised.

| Command-Line         | Environment Variable       | Description                                   |
| -------------------- | -------------------------- | --------------------------------------------- |
| `--slsk-description` | `SLSKD_SLSK_DESCRIPTION`   | The user description for the Soulseek network |
| `--slsk-picture`     | `SLSKD_SLSK_PICTURE`       | The user picture for the Soulseek network     |

#### **YAML**
```yaml
soulseek:
  description: "A slskdN user. Unofficial fork of slskd: https://github.com/snapetech-org/slskdN"
  picture: path/to/slsk-profile-picture.jpg
```

### Connection Options

#### Timeouts

Timeout options control how long the application waits for connections to connect, and how long connections can be inactive before they are disconnected.

Higher connect timeout values will help ensure that operations (browse, download requests, etc.) are successful the first time but decrease the responsiveness of commands that will ultimately fail.

Inactivity timeouts help the application determine when a distributed parent connection has stopped sending data and when connections that have delivered search results (and are unlikely to be used further) from remaining open longer than needed. Reducing this timeout can help low spec systems if port exhaustion is a concern but may result in the application "hunting" for a distributed parent connection needlessly. Values below one minute can also break slow peer browse responses and transfer acknowledgements.

Transfer connections use their own timeout value; other Soulseek clients regulate transfer speed by controlling how often data is sent (e.g. send full speed for 5 seconds, send nothing for 25 seconds),
and as such transfers can easily time out due to inactivity if using a lower value.  This setting must be at least 30 seconds.

| Command-Line                | Environment Variable            | Description                                      |
| --------------------------- | ------------------------------- | ------------------------------------------------ |
| `--slsk-connection-timeout` | `SLSKD_SLSK_CONNECTION_TIMEOUT` | The connection timeout value, in milliseconds    |
| `--slsk-inactivity-timeout` | `SLSKD_SLSK_INACTIVITY_TIMEOUT` | The connection inactivity value, in milliseconds |
| `--slsk-transfer-timeout`   | `SLSKD_SLSK_TRANSFER_TIMEOUT`   | The transfer connection timeout value, in milliseconds |

#### **YAML**
```yaml
soulseek:
  connection:
    timeout:
      connect: 10000
      inactivity: 60000
      transfer: 60000
```

#### Server MTU

The optional `mtu` value caps the TCP segment size used for the Soulseek server connection. Leave it unset to use the operating system default. Systems with jumbo frames enabled can try `1500` if the server connection stalls; the setting applies to the server connection only.

| Command-Line | Environment Variable | Description |
| --- | --- | --- |
| `--slsk-connection-mtu` | `SLSKD_SLSK_CONNECTION_MTU` | Optional server TCP MTU cap; valid values are 1280 through 9000 |

#### **YAML**
```yaml
soulseek:
  connection:
    mtu: 1500 # optional; remove or use null for the operating system default
```

#### Buffers

Buffer options control the application's internal buffer to batch socket reads and writes. The host Operating System controls actual socket buffer sizes (.NET is not great in this department currently, and the behavior is not consistent cross-platform).

Larger buffer sizes can improve performance, especially for file transfers, resulting in increased memory usage.

The transfer buffer size is used for file transfers (both read and write), and the read and write buffer sizes are used for all other connection types. The transfer buffer size directly correlates with transfer speed; setting this value much lower than the default will result in slow uploads (which may be good for low-spec hardware).

The write queue option is the hard limit for the number of concurrent writes for a connection. It generally only applies to distributed child connections and prevents a memory leak if the application continues to try and send data after a connection has gone "bad". This value can be set as low as five if memory is a constraint, though the default has been tested extensively and should be suitable for most scenarios, including low spec.

| Command-Line             | Environment Variable         | Description                                        |
| ------------------------ | ---------------------------- | -------------------------------------------------- |
| `--slsk-read-buffer`     | `SLSKD_SLSK_READ_BUFFER`     | The connection read buffer size, in bytes          |
| `--slsk-write-buffer`    | `SLSKD_SLSK_WRITE_BUFFER`    | The connection write buffer size, in bytes         |
| `--slsk-transfer-buffer` | `SLSKD_SLSK_TRANSFER_BUFFER` | The read/write buffer size for transfers, in bytes |
| `--slsk-write-queue`     | `SLSKD_SLSK_WRITE_QUEUE`     | The connection write buffer size, in bytes         |

#### **YAML**
```yaml
soulseek:
  connection:
    buffer:
      read: 16384
      write: 16384
      transfer: 262144
      write_queue: 250
```

#### Proxy

Connections can optionally use a SOCKS5 proxy, with or without username and password authentication.

An address and port must also be specified if the proxy is enabled.

| Command-Line            | Environment Variable        | Description                              |
| ----------------------- | --------------------------- | ---------------------------------------- |
| `--slsk-proxy`          | `SLSKD_SLSK_PROXY_ENABLED`  | Determines whether a proxy is to be used |
| `--slsk-proxy-address`  | `SLSKD_SLSK_PROXY_ADDRESS`  | The proxy address                        |
| `--slsk-proxy-port`     | `SLSKD_SLSK_PROXY_PORT`     | The proxy port                           |
| `--slsk-proxy-username` | `SLSKD_SLSK_PROXY_USERNAME` | The proxy username, if applicable        |
| `--slsk-proxy-password` | `SLSKD_SLSK_PROXY_PASSWORD` | The proxy password, if applicable        |

#### **YAML**
```yaml
soulseek:
  connection:
    proxy:
      enabled: false
      address: ~
      port: ~
      username: ~
      password: ~
```

### Diagnostic Level

The diagnostic level option is passed to the vendored `slskNet.Runtime` configuration and determines the level of detail the library produces diagnostic messages. This option should generally be left to `Info` or `Warning` but can be set to `Debug` if more verbose logging is desired.

| Command-Line        | Environment Variable       | Description                                               |
| ------------------- | -------------------------- | --------------------------------------------------------- |
| `--slsk-diag-level` | `SLSKD_SLSK_DIAG_LEVEL`    | The minimum diagnostic level (None, Warning, Info, Debug) |

#### **YAML**
```yaml
soulseek:
  diagnostic_level: Info
```
