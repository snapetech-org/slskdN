# VirtualSoulfind domains

<!-- manual-nav -->
[Manual](../README.md) · [Architecture and design](README.md) · [A–Z](../index.md)

[What It Is](#what-it-is) · [What Problem It Solves](#what-problem-it-solves) · [Key Technical Choices](#key-technical-choices) · [Why These Choices](#why-these-choices)
<!-- /manual-nav -->

> **Design history.** This is an engineering proposal. Examples, planned controls and performance assumptions can differ from the running application. Consult [implemented controls](../security/implemented-security.md), [feature status](../../FEATURE_INVENTORY.md) and [current settings](../config.md) before deployment.

## Part 2: Multi-Domain VirtualSoulfind (T-VC01-04, H-11-15)

### What It Is

A **content-domain-aware** version of VirtualSoulfind that:
- Abstracts "works" and "items" instead of "releases" and "tracks"
- Supports multiple content types: Music, GenericFile, (future: Movies, TV, Books)
- **Enforces Soulseek-only-for-Music at the type level**
- Tracks intent origin (user local vs remote mesh vs gateway)

### What Problem It Solves

**Before**: VirtualSoulfind was music-only and tightly coupled to MBID matching. Adding new content types would require duplicating the entire planner/resolver/backend stack.

**After**: New content types are just new `IContentDomainProvider` implementations. The planner, resolver, and backend selection logic is domain-aware.

### Key Technical Choices

1. **Domain Gating at Type Level**: `SoulseekBackend` only accepts `ContentDomain.Music`
2. **Opaque Internal IDs**: VirtualSoulfind never stores Soulseek usernames or IPs
3. **Privacy Modes**: Normal (per-peer tracking) vs Reduced (aggregated sources only)
4. **Intent Origin Tagging**: User requests get priority; remote mesh requests are capped

### Why These Choices

- **Domain gating**: Prevents accidental Soulseek abuse for non-music content (compile-time enforcement)
- **Opaque IDs**: Privacy separation; Soulseek-specific data lives in Soulseek modules only
- **Privacy modes**: Reduced mode trades features for less correlation (user choice)
- **Origin tagging**: Remote peers can't dominate your resolver's work queue

---
