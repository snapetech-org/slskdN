<a href="../README.md"><img align="right" src="assets/brand/slskdn-neon.png" width="150" alt="slskdN"></a>

# Documentation A–Z

[Manual home](README.md) · [Guides A–Z](#manual-and-reference) · [Engineering A–Z](#engineering-and-research) · [Settings](config.md) · [Release history](project/versions.md) · [Archive](archive/)

## Find a task

| I want to… | Start here |
| --- | --- |
| Try slskdN alongside slskd | [Side-by-side trial](migration/trial.md) · [Choose a platform](installation/README.md) · [Compare the clients](project/comparison.md) |
| Install or upgrade a server | [Docker](docker.md) · [Release archives](installation/archives.md) · [Linux service](installation/linux.md) · [Back up](migration/backup.md) · [Upgrade](migration/upgrade.md) |
| Get into the Web UI | [First login](getting-started.md#first-run) · [Recover a password](getting-started/login.md#recover-access) · [OpenID Connect](oidc-authentication.md) |
| Choose between two copies of a song | [See the results](user-guide/tour.md#compare-results) · [Read the badges](user-guide/search.md#read-the-badges) · [Save a filter](user-guide/search.md#save-a-filter) |
| Find the last track on an album | [Browse the folder](user-guide/search.md#browse-a-peer) · [Retry a stalled download](automation/recovery.md) · [Wishlist](wishlist.md) · [Lidarr](lidarr-integration.md) |
| Identify a recording or explore an artist | [SongID](songid-discovery.md) · [Discovery Graph](songid-discovery.md#discovery-graph) · [Discography coverage](discovery/discography.md) |
| Play an album with friends | [Collections](media/collections.md) · [Browser player](media/player.md) · [Listening parties](listening-party.md) |
| Chat or get a notification | [Rooms and pods](pods-and-rooms.md) · [ntfy and Pushover](system-surfaces.md#integrations) · [Webhooks](reference/config-integrations.md#webhooks) |
| Manage downloads and sharing | [Destinations](user-guide/destinations.md) · [Transfer history](transfer-operations.md) · [Limits and groups](reference/config-limits.md) · [Blacklist](reference/config-limits.md#user-blacklist) |
| Control who can reach my server | [Network exposure](networking/privacy.md) · [DHT controls](runtime-feature-gating.md#dht-controls) · [Reverse proxy](reverse_proxy.md) · [VPN and ports](networking/remote.md) |
| Automate a task or change a setting | [REST API](api-documentation.md) · [Integrations](integrations/README.md) · [CLI and environment](reference/options.md) · [Configuration priority](reference/config-sources.md) |
| Fix a problem or report a bug | [Troubleshooting](troubleshooting.md) · [Check my version](user-guide/tour.md#identify-your-build) · [Get help](troubleshooting.md#getting-additional-help) · [Private security reports](../SECURITY.md) |

## Manual and reference

[A](#guides-a) · [B](#guides-b) · [C](#guides-c) · [D](#guides-d) · [F](#guides-f) · [G](#guides-g) · [H](#guides-h) · [I](#guides-i) · [K](#guides-k) · [L](#guides-l) · [M](#guides-m) · [N](#guides-n) · [O](#guides-o) · [P](#guides-p) · [R](#guides-r) · [S](#guides-s) · [T](#guides-t) · [U](#guides-u) · [V](#guides-v) · [W](#guides-w)

### Guides A

- [A tour of the Web UI](user-guide/tour.md)
- [About slskdN](project/README.md)
- [Administration](administration/README.md)
- [Advanced workflows](advanced-features.md)
- [API Documentation](api-documentation.md)
- [Application data, downloads, shares and permissions](reference/config-storage.md)
- [Architecture and design](architecture/README.md)
- [Auto-replace and retry](automation/recovery.md)
- [Automation](automation/README.md)

### Guides B

- [Back up and restore](migration/backup.md)
- [Background jobs](automation/jobs.md)
- [Browser checks on December 31, 2026](dev/browser-20261231/README.md)
- [Building slskd from Source](build.md)

### Guides C

- [Cannot open the Web UI or sign in](troubleshooting/web.md)
- [Choose an installation](installation/README.md)
- [Choosing between slskd and slskdN](project/comparison.md)
- [Collections and sharing](media/collections.md)
- [Command-line and environment index](reference/options.md)
- [Configuration changes do not take effect](troubleshooting/settings.md)
- [Configuration reference](config.md)
- [Configuration sources, overrides, remote editing and headless mode](reference/config-sources.md)
- [Connect slskdN to other services](integrations/recipes.md)
- [Connection and transfer problems](troubleshooting/transfers.md)

### Guides D

- [Dashboard](dashboard.md)
- [Database Migrations](migrations.md)
- [Development and testing](dev/README.md)
- [Diagnose optional features](troubleshooting/features.md)
- [Diagnostic guides](troubleshooting/README.md)
- [Discography Concierge](discovery/discography.md)
- [Docker Compose](installation/compose.md)
- [Docker Permissions for Download Destinations](docker-download-permissions.md)

### Guides F

- [Feature catalogue](FEATURES.md)
- [Feature implementation notes](architecture/capabilities.md)
- [Federation Diagnostics](federation-diagnostics.md)
- [Forking slskdN](FORKING.md)
- [Frequently asked questions](user-guide/faq.md)
- [From a saved search to a library import](automation/acquisition.md)

### Guides G

- [Get started with slskdN](getting-started.md)
- [Getting started](getting-started/README.md)
- [Glossary](reference/glossary.md)

### Guides H

- [Harden a Docker deployment](installation/container-security.md)
- [How slskdN works](HOW-IT-WORKS.md)
- [How the services interact](architecture/interactions.md)

### Guides I

- [Implemented Security Controls](security/implemented-security.md)
- [Install a release archive](installation/archives.md)
- [Install the Linux service](installation/linux.md)
- [Integrated Web player](media/player.md)
- [Integrations](integrations/README.md)

### Guides K

- [Known Issues](known_issues.md)

### Guides L

- [Lidarr Integration](lidarr-integration.md)
- [Limits, groups, queues and blacklists](reference/config-limits.md)
- [Listening Party](listening-party.md)
- [Logging, metrics, feature flags and commands](reference/config-runtime.md)

### Guides M

- [Maintain the manual](dev/documentation.md)
- [Messages and community](community/README.md)
- [Migrate from upstream slskd](migration/README.md)
- [Multi-source transfers](user-guide/swarm.md)
- [Multiple download destinations](user-guide/destinations.md)
- [Music discovery](discovery/README.md)
- [MusicBrainz & Discogs Integration Design](MUSICBRAINZ_INTEGRATION.md)

### Guides N

- [Network exposure and privacy](networking/privacy.md)
- [Networking and remote access](networking/README.md)

### Guides O

- [OpenID Connect sign-in](oidc-authentication.md)
- [Optional media tools in Docker](installation/media-tools.md)

### Guides P

- [Playback and collections](media/README.md)
- [Pods, Rooms, And Messages](pods-and-rooms.md)
- [Proposed services and integrations](architecture/proposals.md)
- [Proxy and relay design](architecture/proxies.md)

### Guides R

- [Reference](reference/README.md)
- [Relay controller and agents](reference/config-relay.md)
- [Relay Mode](relay.md)
- [Releases by version](project/versions.md)
- [Remote access, VPN and CGNAT](networking/remote.md)
- [Run slskdN in Docker](docker.md)
- [Running Behind a Reverse Proxy](reverse_proxy.md)
- [Runtime Feature Gates and Network Defaults](runtime-feature-gating.md)

### Guides S

- [Scene and pod bridging](community/bridge.md)
- [Search and transfers](user-guide/README.md)
- [Search filters, download exclusions and retention](reference/config-retention.md)
- [Search or save the manual](project/manual.md)
- [Search, browse and download](user-guide/search.md)
- [Security and performance assumptions](architecture/assumptions.md)
- [Security and privacy](security/README.md)
- [Security configuration](security-configuration.md)
- [Security Non-Goals](security/security-non-goals.md)
- [Security Roadmap](security/security-roadmap.md)
- [Security scanning](security-scanning.md)
- [Self-Hosted Relay Tester Guide](self-hosted-relay-tester-guide.md)
- [Service fabric](architecture/services.md)
- [slskdN Implementation Status](status.md)
- [slskdN Pod Private Service Gateway](pod-vpn/vpn-user-guide.md)
- [Smart ranking](user-guide/ranking.md)
- [SnapeTech MCP](integrations/snapetech-mcp.md)
- [Solid Integration User Guide](SOLID_USER_GUIDE.md)
- [SongID And Discovery](songid-discovery.md)
- [Soulseek account, chat, listener and proxy](reference/config-soulseek.md)
- [Soulseek Native Discovery](soulseek-native-discovery.md)
- [Soulseek Type-1 Obfuscation](soulseek-type1-obfuscation.md)
- [Streaming](media/streaming.md)
- [System Admin Surfaces](system-surfaces.md)
- [System Requirements](system_requirements.md)

### Guides T

- [Transfer Operations](transfer-operations.md)
- [Troubleshooting](troubleshooting.md)
- [Try slskdN alongside slskd](migration/trial.md)
- [Tune a NAS or low-powered server](administration/performance.md)

### Guides U

- [UI localization roadmap](localization-roadmap.md)
- [Upgrade slskdN](migration/upgrade.md)
- [Use cases and scope](architecture/scenarios.md)
- [Use ordinary Soulseek without mesh services](networking/soulseek-only.md)

### Guides V

- [Virtual Soulfind User Guide](VIRTUAL_SOULFIND_USER_GUIDE.md)
- [VirtualSoulfind domains](architecture/virtual.md)

### Guides W

- [Web access, HTTPS, login and API keys](reference/config-web.md)
- [Web UI login and password recovery](getting-started/login.md)
- [Webhooks, scripts, Lidarr and media services](reference/config-integrations.md)
- [What slskd needs before slskdN can disappear](FORK_RETIREMENT.md)
- [Wishlist & Search Guide](wishlist.md)

## Engineering and research

Proposals, engineering records and audits can describe earlier or planned behaviour.

[0–9](#engineering-09) · [A](#engineering-a) · [B](#engineering-b) · [C](#engineering-c) · [D](#engineering-d) · [E](#engineering-e) · [F](#engineering-f) · [G](#engineering-g) · [H](#engineering-h) · [I](#engineering-i) · [L](#engineering-l) · [M](#engineering-m) · [N](#engineering-n) · [O](#engineering-o) · [P](#engineering-p) · [R](#engineering-r) · [S](#engineering-s) · [T](#engineering-t) · [U](#engineering-u) · [V](#engineering-v) · [W](#engineering-w)

### Engineering 0–9

- [9 Research Tasks — Design & Scope](research/9-research-design-scope.md)

### Engineering A

- [Adversarial Fuzz Harness Template](dev/bug-council-adversarial-fuzz.md)
- [AI-Assisted Workflow](AI_DISCLAIMER.md)
- [Analyzer Suppression Audit](analyzer-suppressions.md)
- [Anonymous Endpoint Allowlist](ANONYMOUS_ENDPOINT_ALLOWLIST.md)
- [API Route Versioning Policy](api-route-versioning-policy.md)

### Engineering B

- [BitTorrent DHT Rendezvous Layer - Design Document](DHT_RENDEZVOUS_DESIGN.md)
- [Bridge Proxy Wrapper Design](dev/bridge-proxy-wrapper-design.md)
- [Bug Burn-Down Ledger](dev/bug-burndown-ledger.md)
- [Bug Council Behavior-Pinning Pattern](dev/bug-council-behavior-pinning.md)
- [Bug Council Severity And Confidence Schema](dev/bug-council-severity-schema.md)
- [Bug Council Sibling-Search Rule](dev/bug-council-sibling-search.md)
- [Bugfix Verification Checklist](dev/bugfix-verification-checklist.md)
- [Build warning inventory](dev/build-warnings.md)

### Engineering C

- [Changelog](CHANGELOG.md)
- [CI coverage and evidence matrix](dev/ci-coverage-matrix.md)
- [CSRF Protection - Implementation Summary](security/CSRF_PROTECTION_SUMMARY.md)
- [CSRF Protection Testing Guide](security/CSRF_TESTING_GUIDE.md)
- [Current API surface inventory](system-surfaces-current.md)
- [Cursor / LLM Implementation Warnings](CURSOR-WARNINGS.md)

### Engineering D

- [Database Poisoning Protection - Task Breakdown](security/database-poisoning-tasks.md)
- [Database Poisoning Protection Analysis](security/database-poisoning-analysis.md)
- [Dependency and container scan policy](security/scan-policy.md)
- [Dependency Ownership Inventory](dependencies.md)
- [dev/40-fixes: Security & Hardening Plan](dev/40-fixes-plan.md)
- [DHT and Mesh Architecture](DHT_MESH_ARCHITECTURE.md)

### Engineering E

- [E2E Testing Framework Guide](dev/e2e-testing-guide.md)
- [Experimental mesh transport status](anonymity/obfuscated-transports-user-guide.md)

### Engineering F

- [Feature Coherence Implementation Backlog](dev/feature-coherence-next-patches.md)
- [First Pod & Social Framework Design](pod-f1000-social-hub-design.md)

### Engineering G

- [Gold Star Club Design](design/gold-star-club.md)

### Engineering H

- [Hardening — 2026-04-20](security/HARDENING-2026-04-20.md)

### Engineering I

- [I2P transport status](anonymity/i2p-setup-guide.md)
- [Identity & Friends MVP — Design & Implementation Guide](design/identity-friends-mvp.md)
- [Implementation Effort Analysis: slskdN Security Recommendations](security/IMPLEMENTATION_EFFORT_ANALYSIS.md)
- [Iris & Oxide: the slskdN / slskr color identities](design/iris-oxide.md)

### Engineering L

- [Local Development Guide](dev/LOCAL_DEVELOPMENT.md)

### Engineering M

- [MCP Layer Hardening & Security](MCP-HARDENING.md)
- [Mesh Sync Security](security/mesh-sync-security.md)
- [Multi-Source Chunked Downloads (Experimental)](experimental/multi-source-downloads.md)
- [Multi-Source Downloads: Scope, Mechanics, and Network Impact](multipart-downloads.md)
- [Multi-Swarm + MBID Intelligence Implementation Guide](MULTI_SWARM_IMPLEMENTATION_GUIDE.md)
- [Music Discovery Federation Plan](design/music-discovery-federation-plan.md)

### Engineering N

- [Network, Privacy, and Security Surface Notes](network-privacy-security-surfaces.md)
- [Non-Versioned Route Allowlist](NON_VERSIONED_ROUTE_ALLOWLIST.md)

### Engineering O

- [Observability & Stats Tracking - Implementation Checklist](OBSERVABILITY-CHECKLIST.md)

### Engineering P

- [Phase 10: PodCore & Soulseek Chat Bridge — Research Summary](phase10-podcore-research.md)
- [Phase 12: Adversarial Resilience & Privacy Hardening (Historical Proposal)](phase12-adversarial-resilience-design.md)
- [Phase 2-Extended: Advanced AudioVariant Fingerprinting & Quality Heuristics](phase2-advanced-fingerprinting-design.md)
- [Phase 2A: Canonical Edition Scoring - Detailed Design](phase2-canonical-scoring-design.md)
- [Phase 2B: Collection Doctor / Library Health - Detailed Design](phase2-library-health-design.md)
- [Phase 2C: RTT + Throughput-Aware Swarm Scheduler - Detailed Design](phase2-swarm-scheduling-design.md)
- [Phase 2D: Rescue Mode for Underperforming Soulseek Transfers - Detailed Design](phase2-rescue-mode-design.md)
- [Phase 6: Virtual Soulfind Mesh - Detailed Implementation Design](phase6-virtual-soulfind-implementation-design.md)
- [Phase 8: MeshCore Foundation — Research Summary](phase8-meshcore-research.md)
- [Plan: full implementation of Bas's feedback + re-key](plans/download-rekey-and-ux.md)
- [Player quality audit](dev/player-quality-audit.md)
- [Player resource measurement](dev/player-resource-measurement.md)
- [Pod API Design – Base Shape for App Host & Ecosystem Apps](pod-api-design.md)
- [Pod Identity & Lifecycle Management](pod-identity-lifecycle.md)
- [Pods ↔ Soulseek Chat Bridge](design/pods-soulseek-chat-bridge.md)
- [Policy extraction checks](dev/policy-extraction-checks.md)
- [Privacy layer status](anonymity/privacy-layer-user-guide.md)
- [Public package notices checked on 2026-12-31](dev/package-listings.md)

### Engineering R

- [Release Checklist](dev/release-checklist.md)
- [Release confidence on 2026-12-30](dev/release-confidence-20261230.md)
- [Release Copy Budgets](dev/release-copy.md)
- [Remediation Review Checklist](REMEDIATION_REVIEW_CHECKLIST.md)
- [Repeat reports and verification](dev/repeat-report-evidence.md)
- [Route and UI Parity Matrix](route-ui-parity-matrix.md)

### Engineering S

- [Security Guidelines](SECURITY-GUIDELINES.md)
- [Security Hardening Roadmap](SECURITY_HARDENING_ROADMAP.md)
- [Security Implementation Specifications](SECURITY_IMPLEMENTATION_SPECS.md)
- [Security: Key Rotation and GitGuardian Alerts](SECURITY_KEY_ROTATION.md)
- [Service Fabric Implementation Tasks](SERVICE_FABRIC_TASKS.md)
- [Service Fabric Testing Strategy](TESTING-STRATEGY.md)
- [Setup experience contract](design/setup-experience-contract.md)
- [ShareGroups + Collections + Shares + Streaming + Hybrid Search — Assessment & Merged Design](design/sharegroups-collections-streaming-assessment.md)
- [Signal System Configuration](design/signal-system-configuration.md)
- [Signal: Swarm.RequestBtFallback](design/signal-request-bt-fallback.md)
- [slskd Bug Council Negative-Space Gate](dev/bug-council-negative-space.md)
- [slskd Focused Remediation Tracker](dev/bug-council-phases.md)
- [slskdN handoff](dev/slskdn-handoff.md)
- [slskdn Multi-Source & DHT Implementation Roadmap](IMPLEMENTATION_ROADMAP.md)
- [slskdn Multi-Swarm Architecture (Experimental Branch)](multi-swarm-architecture.md)
- [slskdn Multi-Swarm Roadmap (Experimental Branch)](multi-swarm-roadmap.md)
- [slskdN remediation plan for Luna](dev/slskdn-remediation-plan.md)
- [slskdN remediation register](dev/slskdn-remediation-register.md)
- [slskNet.Runtime Sync Notes](slsknet-runtime-sync.md)
- [Solid Compatibility Layer — Implementation Map (Refined)](dev/SOLID_IMPLEMENTATION_MAP.md)
- [SongID Integration Map](dev/SONGID_INTEGRATION_MAP.md)
- [Soulfind CI Integration](dev/SOULFIND_CI_INTEGRATION.md)
- [Soulfind Integration Notes (Dev-Time Only)](dev/soulfind-integration-notes.md)
- [SOULSEEK COMPATIBILITY & TURBO BEHAVIOR AMENDMENT](SOULSEEK-COMPATIBILITY-AMENDMENT.md)
- [Soulseek Server Simulation Options for Testing](dev/soulseek-server-simulation-options.md)

### Engineering T

- [T-901: Ed25519 Signed Identity System — Design](research/T-901-ed25519-identity-design.md)
- [T-902: Mesh DHT Node and Routing Table — Design](research/T-902-dht-node-design.md)
- [T-903: DHT Storage with TTL and Signatures — Design](research/T-903-dht-storage-design.md)
- [T-906: Native Mesh Protocol Backend — Design](research/T-906-native-mesh-backend-design.md)
- [T-907: HTTP / WebDAV / S3 Backend — Design](research/T-907-http-webdav-s3-backend-design.md)
- [T-908: Private BitTorrent Backend](research/T-908-private-bittorrent-backend-design.md)
- [Testing Policy](dev/testing-policy.md)
- [Tier-1 Pod Private Service Gateway — Agent Implementation Doc](pod-vpn/agent-implementation-doc.md)
- [Tor transport status](anonymity/tor-setup-guide.md)
- [Transfer Manager Rework — Single Pane of Glass](design/transfer-manager-rework.md)

### Engineering U

- [Upstream Bug Testing Documentation](upstream-bug-testing.md)

### Engineering V

- [Verification for slskdN .362](dev/verification-362.md)
- [Virtual Soulfind Mesh Architecture](virtual-soulfind-mesh-architecture.md)
- [VirtualSoulfind Content Domain Refactoring (T-VC series)](VIRTUALSOULFIND-CONTENT-DOMAINS.md)
- [VirtualSoulfind v2 – Design Document](virtualsoulfind-v2-design.md)

### Engineering W

- [WebGL MilkDrop3 Port Plan](design/webgl-milkdrop3-port.md)
