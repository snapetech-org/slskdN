# Security configuration

<!-- manual-nav -->
[Manual](README.md) · [Security and privacy](security/README.md) · [A–Z](index.md)

[Web UI access](#web-ui-access) · [Shared files and downloads](#shared-files-and-downloads) · [DHT discovery](#dht-discovery) · [Feature maturity](#feature-maturity)
<!-- /manual-nav -->

Use the settings below to configure protections that are present in the
daemon. The older examples in this guide described `appsettings.*` sections,
security profiles, `NetworkGuard`, and `PeerReputation`; those examples do not
configure slskdN and have been removed.

## Web UI access

For a local install, replace the placeholder with a unique password in
`slskd.yml` before starting the daemon. Restrict the file to the service
account. This example binds the Web UI to IPv4 loopback.

```yaml
web:
  address: 127.0.0.1
  authentication:
    password: "replace-with-a-unique-password"
```

`SLSKD_PASSWORD` can supply the same Web UI password. Configuration providers
are applied in order: YAML overrides environment variables, and the
`--password` command-line option overrides YAML. Startup reports the winning
source without printing its value and warns when multiple providers supply a
password. Remove an old YAML value if you intend to use `SLSKD_PASSWORD`. This
is separate from `soulseek.password`, which is used to sign in to Soulseek. Do
not put either password in a public issue or support diagnostic.

Bind the Web UI to loopback when it only needs local access. For remote use,
restrict access with a trusted reverse proxy, firewall, and TLS. See the
[reverse proxy guide](reverse_proxy.md) and [configuration reference](config.md).

## Shared files and downloads

Share only directories you intend to expose to Soulseek peers. Give download
destinations write access and mount library/share paths read-only where your
platform supports it. Review the destination and collision behavior in
[Transfer Operations](transfer-operations.md).

## DHT discovery

Public BitTorrent DHT rendezvous is enabled by default for mesh peer discovery.
Public DHT nodes can observe the node's public IP address and advertised port.
Open **System → Security & Trust → Policies** to turn discovery off or switch
to LAN-only mode. This control remains available when broad remote YAML editing
is disabled. See [Runtime Feature Gates and Network Defaults](runtime-feature-gating.md#dht-controls)
for the exact network behavior.

## Feature maturity

**Design only.** NetworkGuard and PeerReputation do not provide runtime protection.

The feature inventory distinguishes implemented protections from experiments
and design notes. Do not treat names such as “zero trust,” “reputation,”
“paranoid,” or “anonymous” as guarantees unless the inventory marks the exact
behavior implemented and verified.
