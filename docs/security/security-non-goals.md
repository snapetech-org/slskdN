# Security Non-Goals

<!-- manual-nav -->
[Manual](../README.md) · [Security and privacy](README.md) · [A–Z](../index.md)

[Non-goals for current slskdN builds](#non-goals-for-current-slskdn-builds) · [Operator expectations](#operator-expectations) · [Documentation rule](#documentation-rule)
<!-- /manual-nav -->

This document keeps security claims narrow and testable. It should prevent design language from being mistaken for active protection.

## Non-goals for current slskdN builds

Unless a feature is explicitly listed as implemented in `docs/security/implemented-security.md` and marked `stable` or `experimental` in `FEATURE_INVENTORY.md`, current slskdN builds do not claim to provide:

- A complete zero-trust security architecture.
- Byzantine-safe multi-source verification.
- Proof-of-storage guarantees for remote peers.
- Cryptographic commit/reveal guarantees for all transfers.
- A global peer reputation or trust network.
- Active honeypot/canary trap enforcement.
- Entropy-based anomaly detection.
- Paranoid-mode adversarial hardening.
- Fully adversarial mesh or DHT hardening.
- End-to-end anonymous or metadata-free operation.
- Automatic safety for arbitrary executable, archive, or script downloads.
- Security guarantees for experimental mesh, pod, federation, or swarm features.

Public BitTorrent DHT rendezvous is a deliberate default-on product feature, not
an anonymity or network-isolation feature. Public DHT nodes can observe the
node's public IP address and advertised port. Administrators can switch to
LAN-only discovery or turn rendezvous off from **System → Security & Trust →
Policies**, including when broad remote YAML editing is disabled. The normal
Soulseek connection and other enabled transports remain separate network paths.

## Operator expectations

Operators should assume experimental distributed features can expose metadata, contact third-party services, or behave differently from standard slskd-compatible operation unless the feature documentation says otherwise.

Experimental distributed features should be explicit opt-in. Public DHT is the
documented exception and remains enabled by default for mesh peer discovery.
Installers and documentation must disclose that behavior and make its opt-out
easy to find.

## Documentation rule

If a feature is a non-goal, roadmap item, or experiment, documentation should say so directly. Avoid vague hardening language that sounds stronger than the implementation.
