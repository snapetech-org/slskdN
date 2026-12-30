# Try slskdN alongside slskd

<!-- manual-nav -->
[Manual](../README.md) · [Migrate from upstream slskd](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

For a clean comparison, use separate services, data, configuration, downloads and credentials. If only one Soulseek account is available, disconnect the original before connecting the trial.

| Resource | Typical original | Guarded Linux trial |
| --- | --- | --- |
| Service | `slskd.service` | `slskdn-trial.service` |
| Configuration | `/etc/slskd` | `/etc/slskdn-trial` |
| Data | `/var/lib/slskd` | `/var/lib/slskdn-trial` |
| Web HTTP | 5030 | 5032 |
| Peer TCP and UDP | 50300 | 50310 |

- **Linux service** — [verify and preview the installer](../installation/linux.md) before using trial mode. It requires a newer installer than .362. Skip the standard install.
- **Containers** — use a separate Compose project with new bind mounts and a fresh application directory. Publish `127.0.0.1:5032:5030`. Use a distinct peer port, for example `50310` for both container and host TCP and UDP. Match `soulseek.listen_port` and `dht.dht_port` to that port. Check existing mappings first.
- **Archives** — use a dedicated user or private `--app-dir`, bind HTTP to loopback on a free port and disable HTTPS or give it a distinct port. Set separate peer ports before launching.

Review [discovery defaults](../networking/privacy.md). Confirm the original service still has its own paths and ports. Test a search, a small transfer and a restart. To end the trial stop only the trial service or Compose project. Keep trial files until you verify their contents. [Migration](README.md) is a separate decision.
