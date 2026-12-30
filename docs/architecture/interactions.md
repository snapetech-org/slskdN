# How the services interact

<!-- manual-nav -->
[Manual](../README.md) · [Architecture and design](README.md) · [A–Z](../index.md)

[Synergy 1: VirtualSoulfind Over Service Fabric](#synergy-1-virtualsoulfind-over-service-fabric) · [Synergy 2: Catalogue Fetch + Multi-Domain Matching](#synergy-2-catalogue-fetch--multi-domain-matching) · [Synergy 3: Content Relay + VirtualSoulfind Verification](#synergy-3-content-relay--virtualsoulfind-verification) · [Synergy 4: Trusted Relay + HTTP Gateway](#synergy-4-trusted-relay--http-gateway) · [Synergy 5: Multi-Domain + Domain-Specific Backends](#synergy-5-multi-domain--domain-specific-backends) · [Pattern 1: Mesh-Collaborative Metadata](#pattern-1-mesh-collaborative-metadata) · [Pattern 2: Quality-Filtered Content Distribution](#pattern-2-quality-filtered-content-distribution) · [Pattern 3: Multi-Source Acquisition with Domain Safety](#pattern-3-multi-source-acquisition-with-domain-safety) · [Pattern 4: Decentralized Control Plane](#pattern-4-decentralized-control-plane)
<!-- /manual-nav -->

> **Design history.** This is an engineering proposal. Examples, planned controls and performance assumptions can differ from the running application. Consult [implemented controls](../security/implemented-security.md), [feature status](../../FEATURE_INVENTORY.md) and [current settings](../config.md) before deployment.

## How They Synergize

### Synergy 1: VirtualSoulfind Over Service Fabric

**What Happens**:
- VirtualSoulfind exposes methods as `IMeshService`:
  - `GetMissingTracks()` - query catalogue gaps
  - `QueryByMbid()` - shadow index lookups
  - `GetLibraryStats()` - introspection

**Why This Matters**:
- Other mesh peers can query your catalogue without custom protocols
- HTTP gateway can expose these methods to external tools (e.g., music apps)
- Work budget and rate limits are automatic (handled by service fabric)

**Concrete Use Case**:
```
Music App (external) → HTTP Gateway (localhost:5030)
  → Mesh Service Client → Peer's VirtualSoulfind Service
  → Returns missing tracks for a release
```

---

### Synergy 2: Catalogue Fetch + Multi-Domain Matching

**What Happens**:
- `MusicContentDomainProvider` needs MusicBrainz metadata
- Instead of fetching directly, it calls `CatalogFetchService` (over mesh or local)
- Multiple peers benefit from cached metadata

**Why This Matters**:
- Reduces external API calls (respect MusicBrainz rate limits)
- Mesh peers collaborate on metadata without exposing what they're searching for
- Cache is application-aware (knows about MusicBrainz vs other APIs)

**Concrete Use Case**:
```
Peer A: Needs MBID metadata → CatalogFetch (cache miss) → Fetches from MusicBrainz
Peer B: Needs same MBID → CatalogFetch (cache hit) → Gets from Peer A's cache
Result: 1 external API call instead of 2
```

---

### Synergy 3: Content Relay + VirtualSoulfind Verification

**What Happens**:
- VirtualSoulfind marks local files as "verified" (duration, hash, quality checks)
- `ContentRelayService` only serves content that VirtualSoulfind deems verified
- Other peers request chunks by Content ID (not file path)

**Why This Matters**:
- Mesh becomes a **quality-filtered CDN** (only verified content propagates)
- No risk of serving incomplete/corrupted files
- Content ID prevents path traversal attacks

**Concrete Use Case**:
```
Peer A: Has verified FLAC (duration matches, hash correct)
Peer B: Downloads from Soulseek but source is slow (5 KB/s)
Peer B: Discovers Peer A has same content (via VirtualSoulfind mesh query)
Peer B: Requests chunks from Peer A (fast mesh connection)
Result: Multi-source download (Soulseek + mesh CDN)
```

---

### Synergy 4: Trusted Relay + HTTP Gateway

**What Happens**:
- You run slskdn on VPS (public IP) and home server (behind NAT)
- VPS and home server are in each other's `TrustedPeerIds`
- Home server uses trusted relay to access VPS's HTTP gateway
- Now home server can control VPS remotely

**Why This Matters**:
- NAT traversal without port forwarding or VPN
- Logical service names (not host:port) keep it application-specific
- Only your nodes can relay through each other (explicit trust)

**Concrete Use Case**:
```
Home Server: Behind strict NAT, can't receive incoming connections
VPS: Public IP, runs slskdn
Home Server: Connects to VPS mesh, establishes trusted relay tunnel
Home Server: Sends HTTP requests via tunnel to VPS's "slskdn-api" target service
VPS: Routes to localhost HTTP gateway
Result: Home server controls VPS without port forwarding
```

---

### Synergy 5: Multi-Domain + Domain-Specific Backends

**What Happens**:
- `ContentDomain.Music` uses: Soulseek, mesh DHT/overlay, Torrents, Local
- `ContentDomain.GenericFile` uses: mesh DHT/overlay, Torrents, HTTP, Local (NO Soulseek)
- Future domains can add their own backends without touching existing code

**Why This Matters**:
- Soulseek abuse for non-music domains is prevented at multiple layers (compile-time domain gating, runtime work budget enforcement, rate limiting)
- Each domain gets appropriate matching logic (MBID for music, hash for files)
- No code duplication; planner/resolver are domain-agnostic

**Concrete Use Case**:
```
Music Intent (MBID-based):
  → MusicDomainProvider
  → Backends: Soulseek (capped), Mesh, BT, Local
  → Matching: duration ±2s, bitrate, codec

GenericFile Intent (hash-based):
  → GenericFileDomainProvider
  → Backends: Mesh, BT, HTTP, Local (Soulseek excluded at compile time)
  → Matching: SHA256, file size

Result: Right tool for each job, no Soulseek for generic files
```

---

## The Emergent Patterns

### Pattern 1: Mesh-Collaborative Metadata

**Without these features**: Each peer fetches its own metadata from external APIs.

**With these features**:
1. Peer fetches via `CatalogFetchService` (goes to mesh first)
2. If cache hit, returns immediately (no external call)
3. If cache miss, one peer fetches and shares via mesh
4. Result: N peers make 1 external call instead of N

**Why it works**: Service fabric + catalogue fetch + caching

---

### Pattern 2: Quality-Filtered Content Distribution

**Without these features**: Peers download from whoever claims to have it; no verification.

**With these features**:
1. VirtualSoulfind verifies local content (duration, hash, quality)
2. Only verified content gets advertised via mesh service
3. `ContentRelayService` serves chunks, but only for verified content
4. Result: Mesh becomes a curated CDN of known-good files

**Why it works**: Multi-domain VirtualSoulfind + content relay + verification

---

### Pattern 3: Multi-Source Acquisition with Domain Safety

**Without these features**: Either music-only OR risk Soulseek abuse for other content.

**With these features**:
1. Intent specifies `ContentDomain`
2. Planner selects domain-appropriate backends
3. Soulseek gated to Music domain at type level
4. Generic files use mesh/BT/HTTP/local only
5. Result: Right sources for each content type, no abuse risk

**Why it works**: Multi-domain abstraction + domain gating + work budget

---

### Pattern 4: Decentralized Control Plane

**Without these features**: Each feature needs custom DHT keys, custom protocols.

**With these features**:
1. VirtualSoulfind exposes methods as mesh service
2. HTTP gateway exposes mesh services to localhost
3. External tools call HTTP API
4. Requests route via mesh to appropriate peer
5. Result: Decentralized but accessible control plane

**Why it works**: Service fabric + HTTP gateway + authentication

---
