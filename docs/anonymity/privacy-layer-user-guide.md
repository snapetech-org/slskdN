# Privacy layer status

This file replaces an obsolete setup guide. Its former `privacy:` examples and
claims about message padding, timing protection, batching, cover traffic and
anonymity were not validated as end-to-end protections. Do not configure or
rely on those examples. Configuration classes and UI labels are not proof that
traffic is protected.

## Current, documented controls

- Public BitTorrent DHT rendezvous is enabled by default. DHT participants can
  observe the node's public IP address and advertised port. An administrator
  can switch to LAN-only discovery or turn DHT off in **System → Security &
  Trust → Policies**. See [DHT controls](../runtime-feature-gating.md#dht-controls).
- Soulseek type-1 obfuscation can change framing for compatible peer-message,
  distributed-message and file-transfer connections. It is not encryption,
  anonymity or protection for the official Soulseek server connection. See
  [the current configuration and limits](../soulseek-type1-obfuscation.md).
- Experimental mesh transport selection has narrower, path-specific behavior.
  See [the Soulseek type-1 obfuscation guide](../soulseek-type1-obfuscation.md)
  and check the feature inventory before relying on it.

These controls do not make slskdN anonymous or isolate it from the network.
Use a separately configured VPN or network policy when you need to control
which interfaces and destinations the host can reach, and verify that policy
outside the application.
