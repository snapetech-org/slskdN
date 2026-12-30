# Network exposure and privacy

<!-- manual-nav -->
[Manual](../README.md) · [Networking and remote access](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

**On main, public BitTorrent DHT discovery is enabled by default.** Public nodes can see your IP address and may see an advertised mesh port. This is how mesh peers find one another. File transfers take place on separate connections. Ordinary Soulseek activity still involves the server and peers when public DHT is disabled.

| Goal | Action | Check |
| --- | --- | --- |
| Skip public DHT before launch | Add `lan_only: true` under `dht` in the active YAML. | Public node count should stay at zero. Known peers may still connect. |
| Stop rendezvous | Set `dht.enabled` to `false`. | Confirm the running state after restart. |
| Change policy in the running UI | **System → Security & Trust → Policies → Search and Network Policy**, select LAN-only or disable rendezvous, then **Save DHT**. | Restart if requested. Compare saved and active switches under **System → Overview → Network**. |
| Reduce other networking too | Follow the [Soulseek-only guide](soulseek-only.md). | Check each service individually. |

[Exact YAML and overrides](../runtime-feature-gating.md#dht-controls) · [Ports](../getting-started.md#first-run-ports) · [Security boundaries](../security/security-non-goals.md)

## What else leaves the host?

- Soulseek sees your login and search requests. Other users can browse configured shares. Use narrow read-only roots and keep private data outside them.
- [Metadata providers](../songid-discovery.md), [scrobbling](../media/player.md), webhooks and [Lidarr](../lidarr-integration.md) may send queries or activity to third parties. Review providers and tokens before enabling them.
- The Web UI and API can control transfers. Keep them private and use [authenticated remote access](remote.md). Dismissing a notice or omitting a UDP forward does not turn off discovery. Type-1 obfuscation does not provide anonymity.
