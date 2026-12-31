# Self-hosting catalog deployment

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

This directory is the source of truth for Docker-based self-hosting catalog
submissions for SnapeTech's unofficial fork of slskd, slskdN. The catalog adapters intentionally use the
public Docker Hub image because it is pullable by new installations without a
registry login.

## Current stable image

```text
docker.io/snapetech/slskdn:2026121619-slskdn.362
```

The image supports `linux/amd64` and `linux/arm64`. The web UI is available on
TCP port `5030`. TCP port `50300` carries the Soulseek listener and mesh TCP
traffic. UDP port `50300` carries public DHT rendezvous, mesh control, and QUIC
traffic. Public DHT is enabled by default and can reveal your public IP address
and port; the administrator can select LAN-only DHT or disable rendezvous in
System Policies and save with **Save DHT**.

The published container stable tag predates the current Web UI password
migration. Set a unique `SLSKD_PASSWORD` before starting this image. The
catalog Compose recipe requires it and binds its Web UI to host loopback by
default. Set `SLSKDN_HTTP_BIND` only when a private reverse proxy or trusted
LAN deployment requires a different host bind address. Do not expose port
`5030` directly to the public internet.

For Compose-based catalogs, persist `/app`, mount the download destination at
`/downloads`, and mount the shared music library at `/music` (read-only is
recommended). The Cloudron adapter instead keeps all three paths under its
`/app/data` persistent mount.
`SLSKD_SLSK_USERNAME` and `SLSKD_SLSK_PASSWORD` supply Soulseek credentials.
They are separate from the required Web UI password.

The platform-specific submissions prepared from this contract are CasaOS /
ZimaOS, Umbrel, TrueNAS, Cosmos, CapRover, Portainer, Co-op Cloud, Cloudron,
and StartOS. Unraid and YunoHost are maintained separately.

## Catalog isolation check on 2026-12-30

Compose rejected both missing and empty Web passwords with an empty env
file. On Linux amd64 the tested Docker Hub image was
`snapetech/slskdn@sha256:9f5e03f8cee83bdd40cd7a40e6e3ded26ba7c8568b54cc7530b0d7e5c74f067b`
(.362). To repeat, use disposable volumes and an isolated network. Start
the catalog with a fresh random Web password. Reproduce the rendered
port mappings with Docker proxies in a private host network namespace.
Connect a second client namespace by a virtual Ethernet pair without an
internet route. The following checks passed.

| Probe | Observed |
| --- | --- |
| Host loopback on TCP 5030 | Readiness 200, default login 401, configured login 200 |
| Second client against the host interface | TCP 5030 refused, TCP 50300 accepted |
| Second client DHT ping on UDP 50300 | 47-byte reply |

This checks the recipe with explicit credentials. It does not establish
safe defaults for other deployments of .362 or test an external router.

## Pinned channels and recovery

The [channel manifest](../../docs/dev/channels-362.json) lists nine repository defaults, their version, maintainer, verification date and image index digest. The Docker Hub and GHCR indexes matched on December 30. This check covers repository templates. Check the external catalog separately before installing. Cloudron remains in testing.

Keep the pinned version for repeatable installs. To opt into automatic changes, explicitly choose the floating `latest` tag in your deployment or set `image.tag=latest` in Helm. A later pull can replace that tag. For immutable deployments use `repository@sha256:…` with the full digest from the manifest.

Before upgrading, stop writes and back up the application directory, configuration and any separately mounted data. Record the installed digest. To roll back, stop the new instance, restore the previous snapshot into a separate directory, start the previous digest against that copy and verify readiness and login before switching traffic. Keep the upgraded copy for recovery.

The [Linux amd64 replay](../../scripts/test-catalog-rollback.py) used disposable, network-isolated containers. It started .359, backed up its application directory, upgraded to .362, restored all 22 original files with matching paths, permissions and bytes, then started .359 on the restored directory. All three starts passed readiness and password login. This does not test opening upgraded databases with an older binary. No production data or public listings changed.

To repeat, pull both image digests listed in the replay from `docker.io/snapetech/slskdn` and run these commands as a non-root user from the repository root.

```sh
python3 -B scripts/test-catalog-rollback.py
python3 -B scripts/catalog_manifest.py docs/dev/verification-362.json --check docs/dev/channels-362.json
```

For another release, update the stable version and channel sources, check both registry digests and supply a corresponding verification receipt to the generator. Omit `--check` to print the new JSON. Keep previous receipts unchanged.
