# I2P transport status

This file replaces an obsolete setup guide. The former instructions described
an end-to-end anonymous networking feature and included YAML examples that
were not qualified as a complete route. Do not use those examples or treat an
I2P SAM connection as proof that all slskdN traffic is routed through I2P.

The current code includes experimental I2P transport support for selected mesh
paths. It does not wrap the official Soulseek server connection or the separate
public BitTorrent DHT rendezvous path. Those paths can still expose the host's
network address. Review the actual transport route and current status in
[the Soulseek type-1 obfuscation guide](../soulseek-type1-obfuscation.md)
before relying on this feature.

Public DHT remains enabled by default and can be changed in **System → Security
& Trust → Policies**. See [DHT controls](../runtime-feature-gating.md#dht-controls)
and [security non-goals](../security/security-non-goals.md).
