# Proxy and relay design

<!-- manual-nav -->
[Manual](../README.md) · [Architecture and design](README.md) · [A–Z](../index.md)

[What They Are](#what-they-are) · [What Problems They Solve](#what-problems-they-solve) · [Key Technical Choices](#key-technical-choices) · [Why These Choices](#why-these-choices)
<!-- /manual-nav -->

> **Design history.** This is an engineering proposal. Examples, planned controls and performance assumptions can differ from the running application. Consult [implemented controls](../security/implemented-security.md), [feature status](../../FEATURE_INVENTORY.md) and [current settings](../config.md) before deployment.

## Part 3: Proxy/Relay Primitives (T-PR01-05, H-PR05)

### What They Are

Three **application-specific** relay capabilities:

1. **Catalogue Fetch**: Whitelisted HTTP fetcher for metadata (MusicBrainz, cover art)
2. **Content Relay**: Serve verified content chunks by Content ID (mesh CDN)
3. **Trusted Relay**: NAT traversal for your own nodes/friends via logical service names

### What Problems They Solve

**Catalogue Fetch**:
- **Before**: 10 peers each fetch MusicBrainz metadata → 10 API calls, rate limit risk
- **After**: 1 peer fetches and caches → other peers request from mesh cache

**Content Relay**:
- **Before**: Peer has slow/broken source, you have verified copy → they still download from slow source
- **After**: You serve chunks to them via mesh (like a mini-CDN)

**Trusted Relay**:
- **Before**: Your VPS and home server behind NAT can't talk directly
- **After**: They relay through each other's mesh connections using logical service names

### Key Technical Choices

1. **No Generic Proxy**: Everything is application-aware (domains, content IDs, service names)
2. **Domain Allowlists**: Catalogue fetch only contacts whitelisted domains
3. **Content ID Mapping**: Content relay never sees file paths, only opaque content IDs
4. **Peer + Target Allowlists**: Trusted relay requires explicit peer trust AND target service allowlist

### Why These Choices

- **No generic proxy**: Avoids liability and abuse; not trying to be Tor
- **Domain allowlists**: SSRF protection; can't be tricked into fetching internal services
- **Content ID mapping**: Can't be tricked into serving arbitrary files (no path traversal)
- **Dual allowlists**: Trusted relay is for YOUR infrastructure, not arbitrary internet

---
