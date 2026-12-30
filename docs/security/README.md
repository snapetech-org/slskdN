# Security and privacy

<!-- manual-nav -->
[Manual](../README.md) · [A–Z](../index.md)

[What is implemented](#what-is-implemented) · [Roadmap-only security claims](#roadmap-only-security-claims) · [Engineering](#engineering)
<!-- /manual-nav -->

[Report a vulnerability privately](../../SECURITY.md) · [Login recovery](../getting-started/login.md) · [Access controls](../security-configuration.md) · [OpenID Connect](../oidc-authentication.md)

Review [network exposure](../networking/privacy.md) and [DHT controls](../runtime-feature-gating.md#dht-controls) before the first start. The discovery default and the stability of a feature are independent.

## What is implemented

Check [implemented controls](implemented-security.md), [security non-goals](security-non-goals.md) and [the inventory](../../FEATURE_INVENTORY.md). The [security configuration guide](../security-configuration.md) covers operator actions.

## Roadmap-only security claims

The [security roadmap](security-roadmap.md) describes proposed work. A proposal is not a protection you can rely on. `HashFromAudioFileEnabled` is unavailable and fails startup validation when enabled. Check [SongID capabilities](../songid-discovery.md) for available tools.

## Engineering

[Security scanning](../security-scanning.md) · [Scan policy](scan-policy.md) · [CSRF tests](CSRF_TESTING_GUIDE.md) · [Key rotation](../SECURITY_KEY_ROTATION.md) · [Network review](../network-privacy-security-surfaces.md)
