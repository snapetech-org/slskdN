# Network exposure and privacy

<!-- manual-nav -->
[Manual](../README.md) · [Networking and remote access](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

**On main, public BitTorrent DHT discovery is enabled by default.** Public nodes can see your IP address and may see an advertised mesh port. This is how mesh peers find one another. File transfers take place on separate connections. Ordinary Soulseek activity still involves the server and peers when public DHT is disabled.

| Goal | Action | Check |
| --- | --- | --- |
| Skip public DHT before launch | Add `lan_only: true` under `dht` in the active YAML. | Public node count should stay at zero. Known peers may still connect. |
| Stop rendezvous | Set `dht.enabled` to `false`. | Confirm the running state after restart. |
| Change policy in the running UI | **System → Security & Trust → Policies → Search and Network Policy**, select **Skip public DHT discovery** (called **LAN-only DHT** in older builds) or disable rendezvous, then **Save DHT**. | Restart if requested. Compare saved and active switches under **System → Overview → Network**. |
| Reduce other networking too | Follow the [Soulseek-only guide](soulseek-only.md). | Check each service individually. |

[Exact YAML and overrides](../runtime-feature-gating.md#dht-controls) · [Ports](../getting-started.md#first-run-ports) · [Security boundaries](../security/security-non-goals.md)

## What the transport settings cover

| Setting | Traffic and dependency | What can still be visible |
| --- | --- | --- |
| Soulseek TCP and type-1 obfuscation | Peer messaging and transfers use compatible peers. Obfuscation changes framing on supported connections. | Peer addresses, the server login, searches and shared listings remain relevant. |
| Soulseek proxy | The configured proxy handles outgoing Soulseek TCP connections. | Check incoming peers, DNS, UDP discovery and HTTP requests separately. |
| Direct mesh and QUIC | Known peers can use enabled overlay transports. QUIC needs runtime support and UDP reachability. | Remote peers can observe the connecting endpoint. A configured switch does not prove a connection succeeded. |
| Tor or I2P mesh transport | Eligible mesh connections need the corresponding local SOCKS service, a compatible destination and an allowing transport policy. | Other connections can still use direct paths. These switches do not move Soulseek login, DHT or external integrations onto the mesh transport. |
| Mesh STUN | When enabled, the NAT detector may query configured STUN servers. | Servers see the source endpoint even when public DHT discovery is off. |
| Local advertising | Local identity and advertising settings control multicast announcements. | Other devices on the local network can receive them. |
| VPN agent | Coverage depends on the [active routing mode](../../src/slskdN.VpnAgent/README.md#which-connections-use-the-tunnel). | A forwarded port alone establishes no outbound coverage. Check DNS and IPv6 separately. |

## What else leaves the host?

- Soulseek sees your login and search requests. Other users can browse configured shares. Use narrow read-only roots and keep private data outside them.
- [Metadata providers](../songid-discovery.md), [scrobbling](../media/player.md), webhooks and [Lidarr](../lidarr-integration.md) may send queries or activity to third parties. Review providers and tokens before enabling them.
- The Web UI and API can control transfers. Keep them private and use [authenticated remote access](remote.md). Dismissing a notice or omitting a UDP forward does not turn off discovery. Type-1 obfuscation does not provide anonymity.
