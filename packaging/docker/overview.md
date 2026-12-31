# slskdN

SnapeTech maintains this unofficial [slskd](https://github.com/slskd/slskd)
fork. Back up your profile before reusing an existing installation.

Public BitTorrent DHT discovery is on by default. Participants can learn
your IP address and advertised port. To skip public discovery before the
first start, include this section in the mounted `/app/slskd.yml` file.
Merge it with any existing `dht` settings.

```yaml
dht:
  lan_only: true
```

For a running instance, open System → Security & Trust → Policies,
skip public discovery, select **Save DHT** and restart if prompted.
Known peers, STUN and local advertising have separate controls. File
transfers use separate connections. A Soulseek proxy handles outgoing
Soulseek TCP. Check UDP discovery, inbound traffic, DNS and HTTP separately.
Installing a VPN helper does not route traffic through a VPN.

Set a unique Web UI password before launch. The .362 image predates
automatic temporary passwords. A nonempty YAML password takes precedence
over `SLSKD_PASSWORD`. Publish the Web UI on host loopback, persist
`/app` and mount existing music read-only.

[Container setup](https://github.com/snapetech-org/slskdN/blob/main/docs/docker.md)
· [Network settings](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md)
· [Support](https://github.com/snapetech-org/slskdN/issues)
