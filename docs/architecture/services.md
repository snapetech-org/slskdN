# Service fabric

<!-- manual-nav -->
[Manual](../README.md) · [Architecture and design](README.md) · [A–Z](../index.md)

[What It Is](#what-it-is) · [What Problem It Solves](#what-problem-it-solves) · [Key Technical Choices](#key-technical-choices) · [Why These Choices](#why-these-choices)
<!-- /manual-nav -->

> **Design history.** This is an engineering proposal. Examples, planned controls and performance assumptions can differ from the running application. Consult [implemented controls](../security/implemented-security.md), [feature status](../../FEATURE_INVENTORY.md) and [current settings](../config.md) before deployment.

## Part 1: Service Fabric (T-SF01-07, H-01)

### What It Is

A **generic service layer** on top of the slskdN mesh DHT and mesh overlay:
- Services publish signed descriptors to the mesh DHT (`svc:service-name`)
- Clients discover and call services via mesh overlay
- RPC-style calls with correlation IDs, timeouts, rate limits
- HTTP gateway for external tools (localhost-only by default)

### What Problem It Solves

**Before**: Every feature required custom DHT keys, custom message types, custom routing logic.

**After**: New features are just new `IMeshService` implementations. Discovery, routing, security, and HTTP exposure are handled by the fabric.

### Key Technical Choices

1. **Signed Descriptors**: Ed25519 signatures prevent spoofing and DHT poisoning
2. **Work Budget Integration**: Every call consumes work units, preventing amplification
3. **ViolationTracker Integration**: Abuse automatically feeds into existing security system
4. **Service-Level Allowlists**: Operators control which services are exposed (mesh and HTTP)

### Why These Choices

- **Signed descriptors**: DHT is untrusted; signatures make poisoning expensive
- **Work budget**: Without it, malicious peer can flood you with requests across all services
- **ViolationTracker**: Mesh abuse should affect Soulseek reputation (unified security model)
- **Allowlists**: "Disabled by default" prevents accidental exposure

---
