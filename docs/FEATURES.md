# Feature catalogue

<!-- manual-nav -->
[Manual](README.md) · [About slskdN](project/README.md) · [A–Z](index.md)

[Choose a workflow](#choose-a-workflow) · [Build and scope](#build-and-scope) · [Browse all groups](#browse-all-groups)
<!-- /manual-nav -->

[Search and download](user-guide/search.md) is the core workflow. The [feature inventory](../FEATURE_INVENTORY.md) is authoritative for maturity. The [status summary](status.md) distinguishes shipped behaviour from experiments and design work. **Experimental does not mean disabled.** Review [public discovery](runtime-feature-gating.md#dht-controls) first.

## Choose a workflow

| Goal | Guides |
| --- | --- |
| Find a recording | [Native recommendations](soulseek-native-discovery.md) · [Smart ranking](user-guide/ranking.md) · [Discography coverage](discovery/discography.md) |
| Recover or automate | [Retry and replacement](automation/recovery.md) · [Wishlist](wishlist.md) · [Lidarr](lidarr-integration.md) · [Jobs](automation/jobs.md) |
| Listen | [Collections](media/collections.md) · [Streaming](media/streaming.md) · [Player](media/player.md) · [Listening party](listening-party.md) |
| Connect services | [MCP](integrations/snapetech-mcp.md) · [Webhooks](reference/config-integrations.md#webhooks) · [API](api-documentation.md) |
| Operate a server | [Destinations](user-guide/destinations.md) · [Type-1 obfuscation](soulseek-type1-obfuscation.md) · [VPN](networking/remote.md) · [Access](security/README.md) |

## Build and scope

The source targets .NET 11.0 or later in the current major line. See [build prerequisites](build.md) and [detailed feature notes](architecture/capabilities.md). Historical design examples are [separate](architecture/proposals.md). They do not specify supported configuration or provide security guarantees.

## Browse all groups

<a id="configuration-4"></a><a id="configuration-5"></a><a id="features-4"></a><a id="features-5"></a><a id="features-6"></a><a id="features-7"></a><a id="integrated-web-player-1"></a><a id="what-it-enables-1"></a>

<a id="core-features-existing"></a><a id="soulseek-client"></a>

**[Search, browse and transfer](user-guide/README.md)**

<a id="integrated-web-player"></a><a id="now-playing--scrobble-integration"></a>

**[Player, collections and listening parties](media/README.md)**

<a id="discovery-graph--constellation"></a><a id="songid"></a>

**[SongID and Discovery Graph](songid-discovery.md)**

<a id="soulseek-native-discovery"></a><a id="soulseek-type-1-message-obfuscation"></a>

**[Soulseek discovery and obfuscation](soulseek-native-discovery.md)**

<a id="system-admin-surfaces"></a>

**[Administration and diagnostics](system-surfaces.md)**

<a id="built-in-lidarr-integration"></a><a id="discography-concierge"></a>

**[Discography, Wishlist and Lidarr](automation/acquisition.md)**

<a id="cancel-transfers-on-blacklist"></a><a id="per-group-file-type-restrictions"></a>

**[Groups, permissions and limits](reference/config-limits.md)**

<a id="prometheus-metrics-ui"></a><a id="usercard-score-badges"></a>

**[Metrics and dashboards](reference/config-runtime.md#metrics)**

<a id="unified-messages"></a>

**[Rooms, pods and messages](pods-and-rooms.md)**

<a id="mesh-overlay-network"></a>

**[Mesh, remote access and VPN](networking/README.md)**

<a id="multi-source-downloads"></a>

**[Experimental multi-source transfers](user-guide/swarm.md)**

<a id="security--privacy"></a>

**[Security boundaries](security/README.md)**

<a id="features"></a><a id="http-gateway-h-01"></a><a id="security--abuse-prevention"></a><a id="service-discovery"></a><a id="service-fabric-t-sf01-07-h-01"></a><a id="service-routing"></a><a id="what-it-enables"></a>

**[Service fabric design](architecture/services.md)**

<a id="intent-management"></a><a id="multi-domain-support"></a><a id="multi-domain-virtualsoulfind-t-vc01-04-h-11-15"></a><a id="privacy-modes"></a><a id="soulseek-safety"></a><a id="verification--advertisement"></a>

**[VirtualSoulfind](VIRTUAL_SOULFIND_USER_GUIDE.md)**

<a id="catalogue-fetch-service"></a><a id="content-relay-service"></a><a id="proxyrelay-services-t-pr01-05-h-pr05"></a><a id="trusted-relay-service"></a><a id="what-they-enable"></a>

**[Relay options](networking/remote.md)**

<a id="global-principles"></a><a id="logging--metrics"></a><a id="rate-limiting"></a><a id="security--hardening"></a><a id="ssrf-protection"></a><a id="violation-tracking"></a>

**[Security configuration](security-configuration.md)**

<a id="catalogue-fetch"></a><a id="configuration"></a><a id="content-relay"></a><a id="mesh-gateway"></a><a id="service-fabric"></a><a id="trusted-relay"></a><a id="virtualsoulfind-v2"></a>

**[Configuration reference](config.md)**

<a id="api-endpoints"></a><a id="configuration-1"></a><a id="configuration-2"></a><a id="configuration-3"></a><a id="discography-coverage-api"></a><a id="external-tool-integration-new"></a><a id="features-1"></a><a id="features-2"></a><a id="features-3"></a><a id="future-extensions-not-in-mvp"></a><a id="generic-file-sharing-new"></a><a id="how-it-works"></a><a id="identity--friends-new"></a><a id="jobs-api-multi-swarm-integration"></a><a id="metadata-collaboration-new"></a><a id="music-acquisition-existing--enhanced"></a><a id="personal-infrastructure-new"></a><a id="remote-pod-downloads"></a><a id="scene--pod-bridging-new"></a><a id="security-by-default"></a><a id="solid-integration-new"></a><a id="streaming-new"></a><a id="use-cases"></a><a id="use-cases-1"></a><a id="use-cases-2"></a><a id="use-cases-3"></a>

**[Experimental integrations and API](integrations/README.md)**

<a id="caching"></a><a id="concurrency"></a><a id="performance"></a><a id="streaming"></a>

**[Performance tuning](administration/performance.md)**

<a id="phase-1-service-fabric--implemented--experimental"></a><a id="phase-2-security-hardening--in-progress"></a><a id="phase-3-multi-domain-foundation"></a><a id="phase-4-virtualsoulfind-v2"></a><a id="phase-5-proxyrelay-services"></a><a id="phase-6-testing--hardening"></a><a id="roadmap"></a>

**[Implementation and roadmap](status.md)**

<a id="installation"></a><a id="quick-start"></a><a id="requirements"></a>

**[Installation methods](installation/README.md)**

<a id="code-review"></a><a id="contributing"></a><a id="documentation"></a><a id="license"></a><a id="philosophy"></a><a id="security-first"></a><a id="status"></a><a id="task-implementation"></a>

**[Documentation and contributions](dev/README.md)**
