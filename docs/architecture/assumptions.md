# Security and performance assumptions

<!-- manual-nav -->
[Manual](../README.md) · [Architecture and design](README.md) · [A–Z](../index.md)

[Defense in Depth](#defense-in-depth) · [Why Layered](#why-layered) · [Designed for Efficiency](#designed-for-efficiency)
<!-- /manual-nav -->

> **Design history.** This is an engineering proposal. Examples, planned controls and performance assumptions can differ from the running application. Consult [implemented controls](../security/implemented-security.md), [feature status](../../FEATURE_INVENTORY.md) and [current settings](../config.md) before deployment.

## The Security Model

### Defense in Depth

Every layer has independent security controls:

1. **Service Fabric Layer**:
   - Signed descriptors (prevent spoofing)
   - Per-peer rate limits (100 calls/min default)
   - ViolationTracker integration (abuse logged)
   - Service allowlists (control exposure)

2. **VirtualSoulfind Layer**:
   - Domain gating (Soulseek only for music)
   - Intent origin tagging (prioritize local over remote)
   - Privacy modes (Normal vs Reduced)
   - Verification before advertisement (no bad content propagates)

3. **Proxy/Relay Layer**:
   - Domain allowlists (catalogue fetch)
   - Content ID mapping (content relay)
   - Peer + target allowlists (trusted relay)
   - No generic proxy possible (application-aware only)

4. **Cross-Cutting**:
   - Work budget (every operation consumes units)
   - SSRF protection (all HTTP via safe client)
   - No PII in logs/metrics (privacy by design)
   - Disabled by default (opt-in for risky features)

### Why Layered

If one layer fails (bug, misconfiguration), others still provide protection:

**Example**: Even if domain gating broke:
- Work budget would prevent amplification
- Rate limits would cap damage per peer
- ViolationTracker would catch abuse patterns
- Allowlists would limit which services are exposed

**Result**: No single point of failure for security.

---

## The Performance Model

### Designed for Efficiency

1. **Caching Everywhere**:
   - Catalogue fetch: in-memory cache (10min TTL)
   - Content relay: chunk cache for hot content
   - VirtualSoulfind: catalogue cache for repeated queries

2. **Work Budget Prevents Waste**:
   - Expensive operations consume units
   - Budget exhausted → fail fast (no wasted work)
   - Prevents "death by a thousand queries"

3. **Streaming Where Possible**:
   - Content relay: chunked, not full-file
   - HTTP responses: streamed, not buffered
   - DHT queries: limited result count (max 20 descriptors)

4. **Concurrency Limits**:
   - Max concurrent streams per peer (2 default)
   - Max concurrent streams global (20 default)
   - Prevents resource exhaustion

---
