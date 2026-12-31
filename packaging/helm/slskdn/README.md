# slskdn Helm Chart (Generic Kubernetes)

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

Helm chart for [slskdN](https://github.com/snapetech-org/slskdN) on any Kubernetes cluster. No TrueCharts or TrueNAS-specific dependencies.

## Prerequisites

- Kubernetes 1.19+
- Helm 3.10+
- PV provisioner (if not using a default `storageClass`)

## Install

```bash
# Add repo (when published) or install from path
kubectl create secret generic slskdn-webui --from-file=password=./webui-password.txt
helm install slskdn ./packaging/helm/slskdn \
  --set webUiPassword.secretName=slskdn-webui

# With a values file
helm install slskdn ./packaging/helm/slskdn -f my-values.yaml

# Override non-secret options
helm install slskdn ./packaging/helm/slskdn \
  --set env.SLSKD_SLSK_USERNAME=myuser \
  --set webUiPassword.secretName=slskdn-webui \
  --set image.tag=2026121619-slskdn.362
```

## Main values

| Section | Key | Default | Description |
|--------|-----|---------|-------------|
| **image** | `repository` | `ghcr.io/snapetech-org/slskdn` | Image |
| | `tag` | (Chart `appVersion`) | Override tag |
| | `pullPolicy` | `IfNotPresent` | Pull policy |
| **service** | `main.port` | `5030` | HTTP port |
| | `https.enabled` | `false` | Expose HTTPS 5031 |
| | `soulseek.enabled` | `true` | Expose the configured Soulseek TCP listen port (default 50300) |
| | `dht.enabled` | `true` | Expose the public BitTorrent DHT rendezvous UDP port |
| | `dht.port` | `50300` | DHT UDP service port; keep it aligned with `dht.dht_port` in the mounted `slskd.yml` |
| **persistence** | `config.enabled` | `true` | PVC for `/app/config` |
| | `config.size` | `1Gi` | Size (and optional `storageClass`) |
| | `downloads` | `10Gi` | `/app/downloads` |
| | `shares` | `10Gi` | `/app/shared`, mounted read-only by default |
| | `incomplete` | `5Gi` | `/app/incomplete` |
| **env** | supported `SLSKD_*` names | (see `values.yaml`) | Application and launcher settings |
| **ingress** | `enabled` | `false` | Create Ingress |
| | `hosts[].host` | `slskdn.local` | Host(s) and paths |
| | `tls` | `[]` | TLS entries |
| **networkPolicy** | `enabled` | `false` | Create opt-in NetworkPolicy |
| | `ingress.web.from` | `[]` | Optional Web UI source selectors |
| | `ingress.soulseek.from` | `[]` | Optional Soulseek source selectors |
| | `egress.enabled` | `false` | Enable explicit egress policy |

`persistence.shares.readOnly` defaults to `true`. Setting it to `false` gives
slskdN write access to the shared library; use that only when uploads or other
features intentionally need to modify the source collection.

## Passwords

Create Secrets before installing. The chart refuses installation until a Web UI
password Secret is configured. The chart reads the password from the Secret at
container start and never renders its value in the Deployment. `webUiPassword`
and `soulseekPassword` use separate Secret names and keys.

The chart pins the currently published application image. Newer builds with a
temporary password still require a persistent Secret in this chart so upgrades
and restarts retain the same login.

## Optional NetworkPolicy

`networkPolicy.enabled` is off by default to avoid changing network behavior on
clusters without a policy controller. When enabled, the chart creates an ingress
policy for the Web UI, Soulseek and DHT ports. Leave `from: []` to allow any
source to that port, or set Kubernetes `podSelector`, `namespaceSelector`, or
`ipBlock` entries to restrict access.

The Soulseek listener is a TCP service and public DHT rendezvous is UDP. The
default Kubernetes Service type is `ClusterIP`. Choose suitable `NodePort` or
`LoadBalancer` services and configure matching router forwards when remote
peers must initiate connections. Do not route the Web UI publicly without a
private, authenticated reverse proxy.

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

Be careful with `networkPolicy.egress.enabled`: Soulseek clients need outbound
TCP to the Soulseek server and remote peers, plus DNS if the cluster requires
it. Only enable egress policy when those destinations are explicitly allowed.

## Upgrade / Uninstall

```bash
helm upgrade slskdn ./packaging/helm/slskdn -f my-values.yaml
helm uninstall slskdn
```

## Links

- [slskdN](https://github.com/snapetech-org/slskdN)
- [slskd configuration](https://github.com/slskd/slskd/wiki/Configuration)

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
