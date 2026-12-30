# Use cases and scope

<!-- manual-nav -->
[Manual](../README.md) · [Architecture and design](README.md) · [A–Z](../index.md)

[What This Enables (Concrete Use Cases)](#what-this-enables-concrete-use-cases) · [Why This Approach](#why-this-approach) · [What We're NOT Building](#what-were-not-building)
<!-- /manual-nav -->

> **Design history.** This is an engineering proposal. Examples, planned controls and performance assumptions can differ from the running application. Consult [implemented controls](../security/implemented-security.md), [feature status](../../FEATURE_INVENTORY.md) and [current settings](../config.md) before deployment.

## What This Enables (Concrete Use Cases)

### Use Case 1: Multi-Source Music Acquisition

**Setup**:
- Peer A has VirtualSoulfind v2 with Music domain
- Release "Abbey Road" has 3 sources: Soulseek, Mesh peer B, Local

**Flow**:
1. User adds "Abbey Road" to desired releases (local intent)
2. VirtualSoulfind queries Soulseek (capped, friendly)
3. VirtualSoulfind queries mesh services (discovers peer B has verified copy)
4. Planner creates multi-source plan: Soulseek + mesh peer B
5. Resolver downloads chunks from both simultaneously
6. Verification: checks duration, hash, MBID match
7. Result: Faster download, Soulseek-friendly (not hammering one source)

**Why it works**: Multi-domain + content relay + Soulseek gating + work budget

---

### Use Case 2: Decentralized Metadata Sharing

**Setup**:
- 5 peers all need MusicBrainz metadata for same release
- Catalogue fetch service enabled on all peers

**Flow**:
1. Peer A needs metadata → calls catalogue fetch service
2. Cache miss → fetches from MusicBrainz API
3. Peer B needs same metadata → calls catalogue fetch service
4. Service checks mesh peers for cache
5. Finds Peer A has cached copy → returns from cache
6. Peers C, D, E also get cached copy from A or B
7. Result: 1 MusicBrainz API call instead of 5

**Why it works**: Service fabric + catalogue fetch + caching

---

### Use Case 3: NAT Traversal for Personal Infrastructure

**Setup**:
- VPS (public IP) runs slskdn
- Home server (behind strict NAT) runs slskdn
- Both are in each other's trusted peer list

**Flow**:
1. Home server connects to VPS via mesh overlay
2. Establishes persistent mesh connection (outbound from home, NAT allows)
3. Home server opens trusted relay tunnel to VPS
4. Home server sends requests via tunnel (target service: "slskdn-api")
5. VPS routes to localhost HTTP gateway
6. Home server can now control VPS remotely
7. Result: No port forwarding, no VPN, no third-party relay

**Why it works**: Trusted relay + service fabric + HTTP gateway

---

### Use Case 4: Generic File Sharing Without Soulseek

**Setup**:
- User wants to share software ISOs, ebooks, datasets
- These are `ContentDomain.GenericFile` (not music)

**Flow**:
1. User adds files to local library
2. VirtualSoulfind categorizes as GenericFile domain
3. Planner excludes Soulseek backend (domain gating)
4. Uses only: Mesh, BitTorrent, HTTP, Local
5. Matching: hash-based (SHA256)
6. Content relay serves verified chunks via mesh
7. Result: Efficient sharing without Soulseek abuse

**Why it works**: Multi-domain + domain gating + content relay

---

## Why This Approach

### Design Philosophy

1. **Application-Specific, Not Generic**:
   - No generic SOCKS/HTTP proxy
   - Everything operates on application primitives (content IDs, service names, domains)
   - Result: Can't accidentally become liability

2. **Security Baked In, Not Bolted On**:
   - Work budget from day one
   - Domain gating at type level
   - SSRF protection universal
   - Result: Abuse is architecturally difficult

3. **Opt-In for Risk**:
   - Trusted relay disabled by default
   - Remote intent management disabled by default
   - Plan execution via HTTP disabled by default
   - Result: Safe defaults, explicit choices for risk

4. **Composable, Not Monolithic**:
   - Service fabric is generic (any service type)
   - VirtualSoulfind is domain-aware (any content type)
   - Proxy/relay are task-specific (fetch, relay, tunnel)
   - Result: New features don't require core changes

---

## What We're NOT Building

To be clear about scope:

**NOT building**:
- ❌ Generic anonymization network (not Tor)
- ❌ Exit node for arbitrary internet traffic (not a proxy service)
- ❌ Generic file sharing for anything (domain-specific only)
- ❌ Cryptocurrency/blockchain features (out of scope)
- ❌ Social network features (beyond existing pod/chat)

**ARE building**:
- ✅ Application-specific service fabric
- ✅ Content-domain-aware acquisition
- ✅ Whitelisted metadata fetching
- ✅ Verified content CDN over mesh
- ✅ Personal infrastructure NAT traversal

---
