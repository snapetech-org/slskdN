# How slskdN works

<!-- manual-nav -->
[Manual](README.md) · [Architecture and design](architecture/README.md) · [A–Z](index.md)
<!-- /manual-nav -->

The daemon owns the Soulseek session, searches, queues, local database and file access. The Web UI and [HTTP API](api-documentation.md) control that daemon. Closing a browser leaves the server running.

**Ordinary transfers** start with a search or a peer’s file list. A request chooses a [destination](transfer-operations.md), waits for the peer, writes incomplete data and applies the final path and collision policy. A [Wishlist](wishlist.md) search or [Lidarr](lidarr-integration.md) can supply a request automatically.

**Discovery and playback** are distinct. [SongID](songid-discovery.md) can suggest search terms. The [player](media/player.md) needs an accessible stream. Identifying a track does not grant access to it.

**Networking** includes the regular Soulseek connection and optional mesh services. [DHT](DHT_MESH_ARCHITECTURE.md) assists discovery. Transfers use separate connections. Check [service switches](runtime-feature-gating.md) and [implementation status](status.md) for effective behaviour.

## Design papers

These describe proposed relationships and tradeoffs. See [implemented security](security/implemented-security.md) for controls present today.

<a id="how-it-all-works-together"></a><a id="key-technical-choices-1"></a><a id="key-technical-choices-2"></a><a id="overview"></a><a id="what-it-is-1"></a><a id="what-problem-it-solves-1"></a><a id="why-these-choices-1"></a><a id="why-these-choices-2"></a>

<a id="key-technical-choices"></a><a id="part-1-service-fabric-t-sf01-07-h-01"></a><a id="what-it-is"></a><a id="what-problem-it-solves"></a><a id="why-these-choices"></a>

**[Service fabric](architecture/services.md)**

<a id="part-2-multi-domain-virtualsoulfind-t-vc01-04-h-11-15"></a>

**[VirtualSoulfind domains](architecture/virtual.md)**

<a id="part-3-proxyrelay-primitives-t-pr01-05-h-pr05"></a><a id="what-problems-they-solve"></a><a id="what-they-are"></a>

**[Proxy and relay design](architecture/proxies.md)**

<a id="how-they-synergize"></a><a id="pattern-1-mesh-collaborative-metadata"></a><a id="pattern-2-quality-filtered-content-distribution"></a><a id="pattern-3-multi-source-acquisition-with-domain-safety"></a><a id="pattern-4-decentralized-control-plane"></a><a id="synergy-1-virtualsoulfind-over-service-fabric"></a><a id="synergy-2-catalogue-fetch--multi-domain-matching"></a><a id="synergy-3-content-relay--virtualsoulfind-verification"></a><a id="synergy-4-trusted-relay--http-gateway"></a><a id="synergy-5-multi-domain--domain-specific-backends"></a><a id="the-emergent-patterns"></a>

**[How the services interact](architecture/interactions.md)**

<a id="defense-in-depth"></a><a id="designed-for-efficiency"></a><a id="the-performance-model"></a><a id="the-security-model"></a><a id="why-layered"></a>

**[Security and performance assumptions](architecture/assumptions.md)**

<a id="design-philosophy"></a><a id="use-case-1-multi-source-music-acquisition"></a><a id="use-case-2-decentralized-metadata-sharing"></a><a id="use-case-3-nat-traversal-for-personal-infrastructure"></a><a id="use-case-4-generic-file-sharing-without-soulseek"></a><a id="what-this-enables-concrete-use-cases"></a><a id="what-were-not-building"></a><a id="why-this-approach"></a>

**[Use cases and scope](architecture/scenarios.md)**

<a id="current-status"></a><a id="summary"></a>

**[Current implementation status](status.md)**
