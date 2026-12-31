# StartOS submission packet

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

This package wraps SnapeTech's unofficial fork of slskd, maintained in the
source repository linked below.

Public BitTorrent DHT discovery is enabled by default and can reveal your
public IP address and port. Administrators can choose LAN-only DHT or disable
rendezvous in System Policies and restart when the app reports a pending
restart.

The compiled StartOS wrapper is published at
https://github.com/snapetech/slskdn-startos.

- Package ID: `slskdn`
- Image: `docker.io/snapetech/slskdn:2026121619-slskdn.362`
- Web UI: TCP `5030`
- Soulseek/mesh: TCP and UDP `50300`
- Persistent data: `/app`, `/downloads`, `/music`

The wrapper passes the current Start9 SDK typecheck and `ncc` build. Start9's
marketplace submission is a human-gated review: send the wrapper repository URL
and this source repository to `submissions@start9labs.com`, including the
license and runtime-port details above.
