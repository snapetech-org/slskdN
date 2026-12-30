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
