# Runtime Feature Gates and Network Defaults

<!-- manual-nav -->
[Manual](README.md) · [Networking and remote access](networking/README.md) · [A–Z](index.md)

[Feature and service lifecycle gates](#feature-and-service-lifecycle-gates) · [Explicit reduction profile](#explicit-reduction-profile) · [Upstream-like reduction](#upstream-like-reduction) · [Pods and Gold Star Club](#pods-and-gold-star-club) · [DHT controls](#dht-controls) · [Existing configurations](#existing-configurations)
<!-- /manual-nav -->

slskdN-specific network features are enabled by default. Operators can disable
them individually or use the reduction profile below. The upstream Soulseek
client, shares, search, transfers, and Gluetun integration continue to operate
when all experimental flags are false.

The authenticated native capabilities endpoint (`/api/slskdn/capabilities`,
also available at `/api/v0/slskdn/capabilities`) reports each gated feature's
effective `status`, `enabled` value, and operator-facing message under
`featureGates`. The values come from the same runtime gate used by API
controllers, including dependent service settings such as mesh overlay and
DHT enablement. The Web UI reads this status before opening gated surfaces,
refreshes it when a page returns to the foreground and once per minute, and
keeps older servers compatible when they omit feature-gate metadata. The
separate `/api/v0/capabilities` response describes the peer advertisement.
It cannot determine which local features are available. A failed or malformed
native response suspends gated controls until refresh. A missing endpoint
(HTTP 404) retains the legacy behavior. Messaging
and MediaCore hide disabled Pods controls and avoid PodCore requests; Search
does the same for SongID and federated recommendations; System does the same
for Mesh, DHT rendezvous, VirtualSoulfind, and multi-source downloads. The
`/pods` routes remain registered so they can explain the disabled state
without redirecting elsewhere.
Configuration-disabled API routes return 404. A gated route whose runtime
status is `MovedToSlskr` returns 410 Gone with a link to the separate slskr
project. The current moved-to-slskr inventory entry is a documentation handoff
and has no active API route.

## Feature and service lifecycle gates

These settings gate both their controllers/APIs and their corresponding
background or network service activation:

- `feature.Mesh`
- `feature.Dht`
- `feature.Pods`
- `feature.SocialFederation`
- `feature.VirtualSoulfind`
- `feature.MultiSourceDownloads`

When all are false, slskdN does not start mesh bootstrap or peer-descriptor
refresh, does not register mesh RPC services with the service router, does not
start DHT rendezvous, and does not start VirtualSoulfind or pod workers.

`feature.MeshPublishAvailability` and `feature.MeshParallelSearch` separately
gate availability publication and parallel mesh search. `feature.IdentityFriends`
gates Identity/Friends APIs. Startup mDNS advertising is separately controlled
by `lan_discovery.advertise`, which defaults to `false`; set it to `true` to
publish the peer ID, friend code, display name, API port, and capabilities on
the local network. The Nearby peers browse action remains user-triggered and
works while automatic advertising is off.

In Network Configuration, the active indicator for `lan_discovery.advertise`
requires a running advertiser and a successful local multicast send within
the last 30 seconds. The time marked **sent** records the local send. It
cannot confirm reception by another device. Older daemons without this
measurement show **Unknown**. Changing the switch requires an application
restart. Turning off DHT alone leaves this separate control unchanged.

## Explicit reduction profile

In **System → Network & Mesh → Network**, expand **Network Configuration**.
Configured shows the reported setting. Active reflects the DHT engine,
connected mesh peers or running multi-source jobs. Their timestamps track
successful DHT contact, mesh sync and multi-source data received.

For Pods, federation, Virtual Soulfind and signals, Active means the daemon
observed an operation in the last five minutes. These observations include
pod sends and listen-along replies, accepted federation deliveries, remote
content fetches and signal sends or accepted incoming signals. A time marked
**sent** confirms local submission only. The daemon retains the last time
in memory after the window expires. Restarting clears these observations.
Unknown means no evidence is available. Opening the table sends no probes.
Other network traffic can occur outside these operations.

With administrator YAML editing enabled, open **System → Advanced → Options →
Edit → Soulseek network profile**. Review the draft below and select **Save**
to write it. The profile clears the base Soulseek description and disables the
listed services. External integrations and Now Playing have separate controls.
An application restart may be needed. Public DHT remains the default on an
unchanged installation.

Keep the first-line profile comment in the configuration file. It records the
previous switch values and base description for **Restore network settings**.
To revert, reopen the editor, select that action, review and save. Other edits
are retained. If a managed setting changed in the meantime, the editor refuses
to restore over it. Use your backup for unsupported YAML or a missing comment.
If remote editing is disabled, back up the file and use the manual example.

Use the following settings when an operator wants the upstream Soulseek path
without slskdN's DHT, mesh, pod, federation, or VirtualSoulfind services:

```yaml
feature:
  Mesh: false
  Dht: false
  Pods: false
  SocialFederation: false
  VirtualSoulfind: false
  MultiSourceDownloads: false
  MeshPublishAvailability: false
  MeshParallelSearch: false
  IdentityFriends: false

lan_discovery:
  advertise: false

dht:
  enabled: false
  lan_only: true
  enable_stun: false

mesh:
  enable_dht: false
  enable_overlay: false
  enable_stun: false
  enable_soulseek_capability_handshake: false
  enable_soulseek_rendezvous: false
  probe_soulseek_rendezvous_capabilities: false

overlay:
  enable: false

overlay_data:
  enable: false

virtualSoulfindV2:
  enabled: false

signalSystem:
  enabled: false
  meshChannel:
    enabled: false
  btExtensionChannel:
    enabled: false

soulseek:
  description: ""
```

There is no supported `mesh.enabled` key. Enabling a feature gate does not
implicitly enable every transport: for example, DHT needs both `feature.Dht`
and `dht.enabled`, while mesh descriptor publishing needs `feature.Mesh` and
`mesh.enable_dht`.

## Upstream-like reduction

The reduction profile intentionally focuses on slskdN's networked experimental
services. To use slskdN for standard Soulseek search/transfers plus multiple
download destinations, add these independent controls when they are not
needed:

```yaml
feature:
  Streaming: false
  StreamingRelayFallback: false

wishlist:
  enabled: false

transfers:
  download:
    auto_retry:
      enabled: false
```

The Web player and album-candidate panel are browser-local controls under
**System → Experience**; they are not server feature gates. Auto-replace is
already opt-in by default. Backfill is also separate from Mesh and can be
disabled at runtime with `POST /api/v0/backfill/enable?enabled=false`; that
switch is in-memory and must be reapplied after a restart.

## Pods and Gold Star Club

`feature.Pods: false` prevents Gold Star Club startup, including reserved-pod
creation, DHT publication, and automatic Soulseek-username enrollment. The
Gold Star Club is also independently and strictly opt-in: the reserved pod is
not created, published, or used for automatic enrollment unless the daemon
environment contains the exact value `SLSKDN_POD_GOLD_STAR_CLUB_AUTOJOIN=true`.
Missing, malformed, `false`, `0`, and other values are all disabled.

To opt in, enable the pod feature and export the variable before startup:

```sh
SLSKDN_POD_GOLD_STAR_CLUB_AUTOJOIN=true
```

With pods enabled and the variable unset or not exactly `true`, Gold Star has
no startup side effects. Leaving an existing membership writes a local
revocation marker and prevents later automatic rejoin.

## DHT controls

**Public BitTorrent DHT rendezvous is on by default.** It helps slskdN find
mesh peers. Public DHT nodes can see your public IP address, and a reachable
node can announce its mesh port. File transfers use separate connections.
Ordinary Soulseek search and transfers work with public discovery turned off.

### Change discovery in the Web UI

1. Sign in as an administrator and open **System → Security & Trust → Policies**.
2. Under **Search and Network Policy**, choose the settings below.
3. Change the discovery switches and select **Save DHT**. This dedicated
   administrator control works while broad remote YAML editing is disabled.
   The running DHT service uses startup options, so the app marks a restart as
   pending when the saved policy differs from the active policy. Restart the
   daemon or container, then check **System → Overview → Network**.

| Desired behavior | Enable DHT rendezvous | LAN-only DHT |
| --- | --- | --- |
| Discover public mesh peers (default) | On | Off |
| Skip public discovery and keep known-peer mesh connections available | On | On |
| Stop the DHT rendezvous service | Off | Either |

**LAN-only DHT** skips public bootstrap, saved public nodes, lookups and
announcements. In this mode, the public node count stays at zero. Other
transports can still connect to known peers. Dismissing the public exposure
notice only hides it in that browser.

### For managed configuration

[Remote configuration](config.md#remote-configuration) is off by default and
only gates broad YAML edits. The Policies screen can still save the two DHT
discovery switches through an administrator-only endpoint. For first-launch
policy or a deployment where environment variables or a package manager own
configuration, edit the source configuration before starting the daemon.
The live control updates the YAML file atomically. If that file is a read-only
ConfigMap, Secret, bind mount, or package-managed file, the endpoint reports
that the source is externally managed; change that source and redeploy. A
command-line or environment setting that overrides the YAML value must also be
changed at its source.

```yaml
dht:
  enabled: true
  lan_only: true
```

To stop rendezvous entirely, set `dht.enabled` to `false`. To restore public
discovery, set `dht.enabled` to `true` and `dht.lan_only` to `false`. The
separate `feature.Dht` switch defaults to `true`. If you previously set it to
`false`, restore it to `true` too. It gates the APIs and service at startup.

For a trusted administration interface with a writable configuration file,
you can enable editing with `remote_configuration: true` or
`SLSKD_REMOTE_CONFIGURATION=true`. This grants access to the full YAML
configuration, including credentials. For a Soulseek-only setup, see the
[full list of network switches](#explicit-reduction-profile).

## Existing configurations

Explicit values in an existing configuration override defaults. Operators who
want a reduced surface should set the relevant feature and service controls
explicitly rather than relying on implicit defaults.
