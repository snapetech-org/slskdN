# slskdN TrueNAS SCALE chart

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

This chart deploys the unofficial slskdN fork of slskd. It exposes the standard
Soulseek Web UI, file sharing and transfer features. Public DHT discovery stays
enabled by the application default. Configure DHT policy through the application
or its documented configuration. This chart does not provide Tor, I2P, anonymity,
or mesh controls.

## Before installation

1. Create a Kubernetes Secret containing a unique Web UI password. Do not put
   the value in chart values or a command argument.
2. Select an absolute TrueNAS host directory. The chart defaults to
   `/mnt/slskdn` and stores configuration, downloads, incomplete files and
   shared content in separate child directories.
3. Confirm the shared directory contains files intended for Soulseek users.
   Shares mount read-only by default. Downloads and application state use
   separate writable directories.

`persistence.shares.readOnly` defaults to `true`. Setting it to `false` gives
slskdN write access to the shared library; only do that when a feature
intentionally needs to modify the source collection.

Set `webUiPassword.secretName` and `webUiPassword.secretKey` in the app form to
refer to the Secret. The Deployment reads the value at start. An optional,
separate Secret supplies `SLSKD_SLSK_PASSWORD` for Soulseek account login.

## Network

The Web UI uses TCP port `5030`. The Soulseek listener uses TCP port `50300` by
default, and public DHT rendezvous uses UDP port `50300` by default. The
Kubernetes Service defaults to `ClusterIP`. Configure a suitable TrueNAS
Service type and matching TCP and UDP router forwards when peers need to
connect from outside the cluster. Keep the DHT UDP service port aligned with
`dht.dht_port` in the mounted `slskd.yml` if you change it. HTTPS can be enabled
when the application has a configured certificate.

Do not expose the Web UI directly to the public internet. Use a private,
authenticated reverse proxy and restrict the trusted network path.

### Peer forwarding example

If the router can reach the Service IP, forward external TCP `2247` to
`<service-ip>:2247` and UDP `50444` to `<service-ip>:50444`. Leave the Web UI
off the forwarding list. With NodePort, use the node address and the assigned
TCP and UDP node ports as the internal destinations instead. Keep the external
TCP port equal to the listener that Soulseek advertises.

```yaml
env:
  SLSKD_SLSK_LISTEN_PORT: "2247"
service:
  soulseek:
    port: 2247
  dht:
    port: 50444
```

Set `dht.dht_port` to `50444` in the mounted `slskd.yml` when using this
example. To omit either peer port from the Service, set
`service.soulseek.enabled` or `service.dht.enabled` to `false` and remove
its router forward.

## Settings

The chart exposes only environment variables that have bindings in the
application or its container launcher. Advanced settings belong in the
persistent `slskd.yml` file and should follow the application's configuration
reference. Unrecognized chart values are not translated into app options.

The chart has no external Helm dependencies. It uses local templates for
Deployment, Service and Ingress resources. Run `ci-test.sh` to render default,
HTTPS, Secret and read-only variants before changing an install.

## Upgrade and recovery

Keep the Web UI Secret stable across restarts and upgrades. Back up the
configuration and application directory before changing the chart or image.
Use the exact previous chart and image versions when rolling back. Do not roll
back the application database independently of the matching binary.

See the [project documentation](https://github.com/snapetech-org/slskdN/tree/main/docs)
and [upstream slskd project](https://github.com/slskd/slskd) for application
configuration and behavior.

### First login and recovery

Create separate files containing unique passwords without trailing newlines.
Keep them outside the checkout with owner-only permissions. In the release
namespace, create the Secrets before installing.

```sh
kubectl create secret generic web-v1 --from-file=admin-login=./web-password
kubectl create secret generic peer-v1 --from-file=peer-login=./peer-password
```

Use these references in your chart values. Omit the Soulseek reference if
you have no peer account. A named Secret and its key must exist for the pod
to start. Never pass literal passwords through Helm values.

```yaml
webUiPassword:
  secretName: web-v1
  secretKey: admin-login
soulseekPassword:
  secretName: peer-v1
  secretKey: peer-login
```

Sign in locally as `slskd` with the Web password. The peer password is for
Soulseek only. If locked out, back up the stopped profile and check for a
`web.authentication.password` override in `slskd.yml` before changing the
Secret. Keep the data volume. Create a new Secret such as `web-v2` with the
same key and a fresh password. Upgrade with the same chart and saved values,
changing only the Web Secret name. Wait for the replacement pod and test a
fresh login. Verify the old password fails. Existing sessions may persist
until expiry. To roll back, restore the prior reference only if that password
is still safe. Remove unused Secrets only after checking for other consumers.
