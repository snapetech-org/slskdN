# Proposed services and integrations

<!-- manual-nav -->
[Manual](../README.md) · [Architecture and design](README.md) · [A–Z](../index.md)

[Service Fabric (T-SF01-07, H-01)](#service-fabric-t-sf01-07-h-01) · [Multi-Domain VirtualSoulfind (T-VC01-04, H-11-15)](#multi-domain-virtualsoulfind-t-vc01-04-h-11-15) · [Proxy/Relay Services (T-PR01-05, H-PR05)](#proxyrelay-services-t-pr01-05-h-pr05) · [Configuration](#configuration) · [Use Cases](#use-cases) · [Performance](#performance)
<!-- /manual-nav -->

> **Design history.** This is an engineering proposal. Examples, planned controls and performance assumptions can differ from the running application. Consult [implemented controls](../security/implemented-security.md), [feature status](../../FEATURE_INVENTORY.md) and [current settings](../config.md) before deployment.

## Service Fabric (T-SF01-07, H-01)

### What It Enables
Generic service discovery and RPC over the mesh overlay network. Any feature can be exposed as a service without custom protocols.

### Features

#### Service Discovery
- **Mesh-DHT Publishing**: Services publish signed descriptors to the slskdN mesh DHT over the mesh overlay; public BitTorrent DHT is endpoint rendezvous only
- **Signature Validation**: Ed25519 signatures prevent spoofing
- **TTL-Based Expiry**: Services auto-expire if not refreshed
- **Reputation Filtering**: Discovery respects peer reputation

#### Service Routing
- **Generic RPC**: Call any service method with typed request/response
- **Correlation IDs**: Track requests across network boundaries
- **Timeout Handling**: Automatic timeouts with cancellation
- **Rate Limiting**: Per-peer and per-service call limits (100 calls/min default)

#### Security & Abuse Prevention
- **Work Budget Integration**: Every call consumes work units
- **ViolationTracker Integration**: Abuse feeds into existing security system
- **Payload Size Limits**: Configurable max payload size (1MB default)
- **Service Allowlists**: Control which services are exposed

#### HTTP Gateway (H-01)
- **Localhost API**: External tools access mesh services via HTTP
- **API Key Authentication**: Required for non-localhost access
- **CSRF Protection**: Required for localhost mutating operations
- **Service Allowlist**: Control which services are HTTP-accessible
- **Request Logging**: Audit trail for all gateway requests

**Default**: Disabled (opt-in)

---

## Multi-Domain VirtualSoulfind (T-VC01-04, H-11-15)

### What It Enables
Content-aware acquisition that's not limited to music. Supports multiple content types with appropriate matching logic and backend selection for each.

### Features

#### Multi-Domain Support
- **ContentDomain Enum**: Music, GenericFile, (future: Movies, TV, Books)
- **Domain-Specific Matching**:
  - Music: MBID, duration, bitrate, codec matching
  - GenericFile: SHA256 hash matching
  - Future domains: custom matching logic per domain
- **Domain-Specific Backends**:
  - Music: Soulseek, mesh DHT/overlay, Torrents, Local
  - GenericFile: mesh DHT/overlay, Torrents, HTTP, Local (NO Soulseek)

#### Soulseek Safety
- **Compile-Time Gating**: Soulseek backend only accepts `ContentDomain.Music`
- **Rate Caps**: Configurable searches/browses per minute
- **Friendly Mode**: Respects Soulseek etiquette by default
- **Work Budget**: All Soulseek operations consume budget

**Result**: Soulseek abuse for non-music content is prevented by multiple enforcement layers (domain gating, work budget, rate caps, plan validation).

#### Intent Management
- **Origin Tracking**: Tag intents by source (UserLocal, LocalAutomation, RemoteMesh, RemoteGateway)
- **Priority Scheduling**: User intents prioritized over remote requests
- **Remote Intent Control**: Disabled by default, requires explicit config
- **Work Budget Per Intent**: Budget exhaustion fails gracefully

#### Privacy Modes
- **Normal Mode**: Per-peer tracking for smart source selection
- **Reduced Mode**: Aggregated sources only, less correlation
- **Opaque IDs**: VirtualSoulfind never stores Soulseek usernames or IPs
- **PII Separation**: Soulseek-specific data lives in Soulseek modules only

#### Verification & Advertisement
- **Content Verification**: Duration/size/hash matching before marking as "verified"
- **Selective Advertisement**: Only verified, shared, non-private content advertised to mesh
- **No Third-Party Data**: Never publishes what other Soulseek users share

**Default**: Music domain enabled, remote intent management disabled

---

## Proxy/Relay Services (T-PR01-05, H-PR05)

### What They Enable
Application-specific fetch and relay capabilities without becoming a generic proxy or exit node.

### Features

#### Catalogue Fetch Service
**Purpose**: Fetch and cache metadata from whitelisted external APIs.

- **Domain Allowlist**: Only whitelisted domains (MusicBrainz, cover art, etc.)
- **Method Restriction**: GET and HEAD only (no POST/PUT/DELETE)
- **SSRF Protection**: Blocks loopback and private IP ranges
- **Response Caching**: In-memory cache with configurable TTL (10 min default)
- **Size Limits**: Max response body size (256 KB default)
- **Request Timeout**: Configurable timeout (10 seconds default)
- **Work Budget**: Consumes units per fetch (cache hits are free)

**Use Case**: Multiple peers fetch same MusicBrainz metadata → one external API call, cached and shared via mesh.

**Default**: Enabled with conservative limits

#### Content Relay Service
**Purpose**: Serve verified content chunks to mesh peers (mesh CDN).

- **Content ID Mapping**: Accept content IDs, not file paths (no arbitrary file access)
- **Verification Required**: Only serves content marked as verified and advertisable
- **Chunked Delivery**: Configurable chunk size (64 KB default)
- **Stream Caps**: Per-peer and global concurrent stream limits
- **Integrity Hashes**: Optional chunk hashing for verification
- **Work Budget**: Consumes units per chunk served

**Use Case**: Peer has slow Soulseek source, you have verified copy → serve chunks via fast mesh connection.

**Default**: Enabled with conservative stream caps

#### Integrated Web Player
**Purpose**: Play streamable audio directly in the slskdN Web UI without an external media server.

- **Persistent Player Dock**: Footer-safe player with collapse/expand drawer behavior.
- **Transport Controls**: Play/pause, stop, previous/next, rewind, fast-forward, and browser-local mute.
- **Collection Browser**: Modal collection picker with collection list, item list, and explicit play actions.
- **Local File Browser**: Searchable modal over configured shared/downloaded local audio.
- **Browser/PWA Support**: Inline browser audio plus Media Session metadata and action handlers where supported.
- **Player Extras**: Optional MilkDrop visualizer, spectrum/oscilloscope analyzer, equalizer, synced lyrics, crossfade, karaoke-style center-channel reduction, and ListenBrainz now-playing/scrobble submission.

**Use Case**: Queue a collection, audition downloaded audio, or follow a pod/listening-party stream from the browser while keeping playback local to the current device.

**Docs**: [Listening Party and Player](../listening-party.md)

#### Trusted Relay Service
**Purpose**: NAT traversal for your own nodes/friends via logical service names.

- **Peer Allowlist**: Explicit list of trusted peer IDs
- **Target Service Allowlist**: Explicit list of allowed internal services ("slskdn-ui", "slskdn-api")
- **Logical Routing**: Routes by service name, not host:port (no generic proxy)
- **Tunnel Management**: Track tunnels per peer, enforce caps
- **Work Budget**: Consumes units per relay message

**Use Case**: VPS and home server (behind NAT) relay through each other for remote management.

**Default**: Disabled (requires explicit trust configuration)

---

## Configuration

The snippets below are design examples for advanced mesh and gateway features.
Use `config/slskd.example.yml` and `docs/config.md` as the source of truth for
current user-facing option names, casing, and defaults.

### Service Fabric
```yaml
ServiceFabric:
  Enabled: true
  MaxDescriptorsPerLookup: 20
  MaxDescriptorBytes: 4096
```

### Mesh Gateway
```yaml
MeshGateway:
  Enabled: false  # Disabled by default
  BindAddress: "127.0.0.1"  # Localhost only
  Port: 5030
  ApiKey: ""  # MUST be set if enabling
  CsrfToken: ""  # Auto-generated if empty
  AllowedServices:
    - "pod-chat"
    - "shadow-index"
    - "mesh-stats"
  MaxRequestBodyBytes: 1048576  # 1 MB
  RequestTimeoutSeconds: 30
```

### VirtualSoulfind v2
```yaml
VirtualSoulfind:
  Enabled: true
  PrivacyMode: Normal  # Normal | Reduced
  AllowRemoteIntentManagement: false  # Remote intent creation
  AllowPlanExecution: false  # HTTP gateway plan execution
  SoulseekCaps:
    MaxSearchesPerMinute: 20
    MaxBrowsesPerMinute: 5
```

### Catalogue Fetch
```yaml
CatalogFetch:
  Enabled: true
  AllowedDomains:
    - "musicbrainz.org"
    - "coverartarchive.org"
  MaxBodyBytes: 262144  # 256 KB
  RequestTimeoutSeconds: 10
  CacheTtlSeconds: 600  # 10 minutes
```

### Content Relay
```yaml
ContentRelay:
  Enabled: true
  MaxChunkBytes: 65536  # 64 KB
  MaxConcurrentStreamsPerPeer: 2
  MaxConcurrentStreamsGlobal: 20
```

### Trusted Relay
```yaml
TrustedRelay:
  Enabled: false  # MUST be explicitly enabled
  TrustedPeerIds: []  # Explicit peer allowlist
  AllowedTargetServices:
    - "slskdn-ui"
    - "slskdn-api"
  MaxTunnelsPerPeer: 4
  MaxTunnelsGlobal: 20
```

---

## Use Cases

### Music Acquisition (Existing + Enhanced)
- Search Soulseek with etiquette caps
- Multi-source downloads (Soulseek + mesh overlay + torrents)
- MBID-based matching via shadow index
- Verified content served via mesh CDN

### Generic File Sharing (New)
- Hash-based matching (SHA256)
- Mesh DHT/overlay/torrent backends only (NO Soulseek)
- Content verification before advertisement
- Mesh CDN for verified files

### Metadata Collaboration (New)
- Fetch MusicBrainz via catalogue fetch service
- Cache and share via mesh (reduce API load)
- Multiple peers benefit from single fetch
- Respects external API rate limits

### Personal Infrastructure (New)
- NAT traversal via trusted relay
- VPS and home server communicate via mesh
- Access remote slskdn instances via HTTP gateway
- No port forwarding or VPN required

### Identity & Friends (New)

Human-friendly peer addressing and discovery system enabling the "befriend → group → share → recipient backfill download → recipient stream" workflow.

#### Features

- **Peer Profiles**: Signed identity objects with display names, friend codes, and network endpoints
- **Contact Management**: Local contact list with nicknames and verification status
- **Friend Codes**: Short, shareable codes (e.g., `ABCD-EFGH-IJKL-MNOP`) for easy addressing
- **Invite Links**: `slskdn://invite/...` links with QR code support for adding friends
- **mDNS LAN Discovery**: Browse nearby peers on demand; automatic startup advertising is separately opt-in
- **API Integration**: Full REST API for profile and contact management

#### Configuration
```yaml
Feature:
  IdentityFriends: true
lan_discovery:
  advertise: false # Set true to publish this peer's identity over mDNS at startup
```

Identity/Friends APIs are enabled by default. Automatic mDNS advertising is
disabled by default; nearby-peer browsing remains user-triggered.

#### Use Cases

- **Human-Friendly Sharing**: Add friends by display name instead of raw peer IDs
- **LAN Discovery**: Automatically discover peers on the same network
- **Invite-Based Networking**: Share invite links or QR codes to connect with friends
- **Contact-Based Groups**: Create share groups using contact nicknames

### Solid Integration (New)

Optional integration with Solid (WebID + Solid-OIDC) for decentralized identity and Pod-backed metadata.

#### Features

- **WebID Resolution**: Resolve WebID profiles and extract OIDC issuer information for Solid identity integration
- **Solid-OIDC Client ID Document**: Serves compliant JSON-LD Client ID document at `/solid/clientid.jsonld` (dereferenceable per Solid-OIDC specification)
- **SSRF Hardening**: Comprehensive security controls for WebID/Pod fetches:
  - **Host Allow-List**: `AllowedHosts` configuration - empty list denies all remote fetches by default (SSRF protection)
  - **HTTPS Enforcement**: HTTPS-only by default (`AllowInsecureHttp: false`), configurable for dev/test only
  - **Private IP Blocking**: Automatically blocks localhost, `.local` domains, and RFC1918/link-local IP ranges
  - **Response Limits**: Configurable max response size (`MaxFetchBytes`: 1MB default) and timeout (`TimeoutSeconds`: 10s default)
- **RDF Parsing**: Uses dotNetRDF library for parsing WebID profiles in Turtle and JSON-LD formats
- **API Endpoints**:
  - `GET /api/v0/solid/status` - Check Solid integration status and configuration
  - `POST /api/v0/solid/resolve-webid` - Resolve a WebID URI and extract OIDC issuer information
- **Frontend UI**: New "Solid" navigation item and settings page (`/solid`) for WebID resolution testing

#### Configuration
```yaml
feature:
  Solid: true  # Enable Solid integration (default: true)

solid:
  allowedHosts: []  # Empty = deny all remote fetches (SSRF safety)
                     # Add hostnames like ["your-solid-idp.example", "your-pod-provider.example"]
  timeoutSeconds: 10
  maxFetchBytes: 1000000
  allowInsecureHttp: false  # ONLY for dev/test. Keep false in production
  redirectPath: "/solid/callback"
```

**Default**: Enabled (`true`) but non-functional until `AllowedHosts` is configured (SSRF safety)

#### Security by Default

- Feature is **enabled by default** but **non-functional for remote WebID fetches** until `AllowedHosts` is explicitly configured
- This provides SSRF protection: even with the feature on, no remote fetches occur until explicitly allowed
- HTTPS-only enforcement blocks accidental insecure WebID fetches on the Solid path
- Private IP blocking blocks common SSRF targets on the Solid path

#### Use Cases

- **WebID Identity**: Resolve WebID profiles to discover OIDC issuers for authentication
- **Solid-OIDC Integration**: Provide Client ID document for Solid-OIDC authentication flows
- **Future Pod Integration**: Foundation for Pod-backed metadata storage (playlists, sharelists) - coming in future releases

#### Future Extensions (not in MVP)

- Full OIDC Authorization Code + PKCE flow
- Token storage (encrypted via Data Protection)
- DPoP proof generation
- Pod metadata read/write (playlists, sharelists)
- Type Index / SAI registry discovery
- Access control (WAC/ACP) writers

### Streaming (New)

HTTP range request support for content streaming with session limiting and authentication. This endpoint powers the integrated Web UI player and listening-party playback.

#### Features

- **Range Request Support**: Standard HTTP `Range` header support for seeking
- **Session Limiting**: Configurable concurrent stream limits per content
- **Token Authentication**: Share token-based authentication for recipients
- **Content Resolution**: Automatic MIME type detection and file path resolution from indexed content, share grants, and allowed local share/download roots
- **Player Integration**: Browser playback through the persistent player, collection browser, and local file browser

#### Configuration
```yaml
Feature:
  Streaming: true  # Enable streaming API
```

**Default**: Disabled (opt-in)

### Scene ↔ Pod Bridging (New)

Unified search experience that aggregates results from both the Pod/Mesh network and the Soulseek Scene network, with intelligent action routing based on result source.

#### Features

- **Unified Search**: Single search query hits both Pod/Mesh and Soulseek Scene providers in parallel
- **Result Merging**: Automatic deduplication and merging of results from multiple sources
- **Provenance Badges**: Clear visual indicators showing result source (POD, SCENE, or POD+SCENE)
- **Intelligent Action Routing**:
  - **Pod Results**: Download from remote mesh peers if not available locally, or stream via streaming API
  - **Scene Results**: Use standard Soulseek download pipeline
- **Provider Selection**: UI checkboxes to select which providers to search (Pod and/or Scene)
- **Privacy Protection**: Pod peer identities never exposed to Soulseek Scene network

#### How It Works

1. **Search Aggregation**: When enabled, searches run in parallel across both networks:
   - Pod/Mesh search queries the mesh overlay network for content
   - Scene search queries the Soulseek network
   - Results are merged and deduplicated based on hash (if available) or filename+size

2. **Deduplication Logic**:
   - Primary key: Content hash (exact match)
   - Secondary key: Normalized filename + size
   - When duplicates found: Combined result shows both sources, with Pod preferred as primary source

3. **Action Routing**:
   - **Download**: Routes to appropriate download handler based on `PrimarySource`
     - Pod: Checks local availability first, then fetches from mesh peers
     - Scene: Uses existing Soulseek download pipeline
   - **Stream**: Only available for Pod results (Scene streaming not supported)

4. **Privacy Guarantees**:
   - Pod peer IDs (`peerId`) never exposed in Scene-facing APIs or UI
   - No auto-advertising of Pod content to Scene
   - No proxying of Scene downloads through Pod by default

#### Configuration

```yaml
Feature:
  ScenePodBridge: false  # Opt in to experimental Scene ↔ Pod Bridging (default: false)
  ScenePodBridgeOptions:
    ProxyTransfers: false     # Proxy scene downloads through pod (future feature, intentionally disabled)
    ExportPodAvailability: false  # Export pod availability to scene (future feature, intentionally disabled)
```

**Default**: Disabled (opt-in). Normal searches stay on the upstream-compatible Soulseek search path unless this feature is explicitly enabled.

#### Use Cases

- **Unified Discovery**: Find content across both networks with a single search
- **Source-Aware Downloads**: Automatically use the best download method for each result
- **Mesh-First Preference**: Pod results preferred when available from both sources (privacy-preserving)
- **Fallback Support**: Scene results available when Pod network doesn't have the content

#### API Endpoints

- `POST /api/v0/searches/{searchId}/items/{itemId}/download` - Download a search result item (routes based on source)
- `POST /api/v0/searches/{searchId}/items/{itemId}/stream` - Stream a pod result (returns 400 for scene results)

#### Remote Pod Downloads

When downloading Pod results that aren't available locally:
- System checks local content via `IContentLocator`
- If not local, fetches from mesh peers using `IMeshContentFetcher`
- Falls back to `IMeshDirectory` lookup if peer ID from search result is missing
- Downloads saved to incomplete downloads directory
- Errors handled with appropriate HTTP status codes (404 for peer not found, 502 for fetch failures)

### External Tool Integration (New)
- Music apps access VirtualSoulfind via HTTP gateway
- Query missing tracks, library stats, catalogue gaps
- Execute intents remotely (if enabled)
- Work budgets and rate limits reduce abuse risk

### Jobs API (Multi-Swarm Integration)
- **Job Management**: Create and track discography and label crate download jobs
- **Enhanced List Endpoint**: `GET /api/jobs` with pagination, sorting, and filtering
  - **Pagination**: `limit` and `offset` parameters (default limit: 100)
  - **Sorting**: Sort by `status`, `created_at`, or `id` with `asc`/`desc` order
  - **Default Sorting**: Newest jobs first (`created_at` descending)
  - **Response Metadata**: Includes `total`, `limit`, `offset`, and `has_more` for pagination
  - **Job Details**: Each job includes `created_at` timestamp and `progress` object with completion statistics
- **Job Types**: Discography jobs (artist releases) and label crate jobs (label releases)
- **Use Case**: Efficient job management in UIs with large numbers of jobs, supporting pagination and sorting by status or creation date

### Discography Coverage API
- **Coverage endpoint**: `GET /api/v0/musicbrainz/artist/{artistId}/discography-coverage`
  - Query parameters: `profile=CoreDiscography|ExtendedDiscography|AllReleases`, `forceRefresh=false`
  - Returns artist totals plus release/track cells with coverage status and evidence
- **Wishlist promotion endpoint**: `POST /api/v0/musicbrainz/artist/{artistId}/discography-coverage/wishlist`
  - Body: `profile`, `filter`, `maxResults`
  - Creates Wishlist searches only for currently missing tracks
- **Network behavior**: MusicBrainz refreshes may contact the configured MusicBrainz endpoint; coverage mapping does not browse Soulseek peers or trigger downloads

---

## Performance

### Caching
- **Catalogue Fetch**: In-memory cache (10 min TTL)
- **Content Relay**: Chunk cache for hot content (LRU)
- **VirtualSoulfind**: Catalogue cache for repeated queries

### Streaming
- **Content Relay**: Chunked delivery, not full-file buffering
- **HTTP Gateway**: Streaming responses where applicable
- **DHT Queries**: Limited result count (max 20 descriptors)

### Concurrency
- **Stream Caps**: Prevent resource exhaustion (per-peer and global)
- **Rate Limits**: Prevent DoS (per-peer and global)
- **Work Budget**: Fail fast on exhaustion (no wasted work)

---
