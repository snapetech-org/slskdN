# Tor transport status

This file replaces an obsolete setup guide. The former instructions implied
that slskdN routes all peer-to-peer traffic through Tor and provided examples
that do not match the current configuration contract. Do not use those examples
or treat Tor availability as an anonymity guarantee.

The current code includes experimental Tor SOCKS transport support for selected
mesh paths. It does not wrap the official Soulseek server connection or the
separate public BitTorrent DHT rendezvous path. Those paths can still expose the
host's network address. A configured transport is not proof that every request
uses it; review the current route and status in
[the Soulseek type-1 obfuscation guide](../soulseek-type1-obfuscation.md)
before relying on it.

Public DHT remains enabled by default and can be changed in **System → Security
& Trust → Policies**. See [DHT controls](../runtime-feature-gating.md#dht-controls)
and [security non-goals](../security/security-non-goals.md).
