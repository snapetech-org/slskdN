# Co-op Cloud recipe draft

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

This directory contains a review-ready Co-op Cloud recipe draft for slskdN.
It uses the public Docker Hub image, Traefik for the web UI, and host-published
TCP/UDP port `50300` for Soulseek traffic.

The recipe is not yet in the canonical `coop-cloud/apps` collection. Submit a
wishlist issue first, then copy this directory into the recipe repository after
the maintainers accept the app. The usual deployment flow is:

```sh
abra app new slskdn
abra app config slskdn.example.com
abra app deploy slskdn.example.com
```

The external `proxy` network and a reachable Docker Swarm host are required.
