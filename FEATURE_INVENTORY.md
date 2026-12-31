# slskdN Feature Inventory

This file is the canonical truth table for feature maturity. README, docs, startup registration, API routes, UI routes, config examples, and release notes should agree with this inventory.

## Scope of the "resolve before release claims" gate

The `stable` status below and the `chore(release): update stable metadata ...` version bumps are **two different meanings of the word "stable"** and must not be conflated:

- The release-channel "stable" (versus a `dev`/pre-release channel) is just which channel a build ships on. Cutting a stable-channel build is allowed regardless of this table.
- The `stable` status in this table is a **per-feature** maturity claim. The gate ("`unknown` must be resolved before release claims are made") governs **user-facing per-feature claims** in the README, docs, config examples, UI copy, and release notes — not the channel name.

Practical rule: until a feature is marked `stable` in the **Status** column, do not describe it as stable/production-ready/done in any user-facing text.

The 51 user features include 2 stable, 48 experimental and 1 broken. Six engineering controls, six designs and one handoff are counted separately.

### Evidence reviewed 2026-12-30

[CI #1117](https://github.com/snapetech-org/slskdN/actions/runs/52835767327/job/163556610833) ran the linked backend and Web UI suites on GitHub-hosted Ubuntu x64 at [b1c66301f](https://github.com/snapetech-org/slskdN/commit/b1c66301f). The stable feature checks also passed in Chromium on hosted Linux with two local peers. The client signed in without shares, searched, downloaded and verified a 287,069-byte file. This automated review covers that path only. Public peers, third-party delivery and other operating systems need separate evidence.

Test links identify the closest exercised behavior. A scope note limits what the test proves. Unlinked smoke entries describe outstanding checks. Promotion requires a dated platform review, linked passing tests and a successful smoke run for the claimed behavior.

## Status values

- `stable` - implemented, documented, tested, and intended for normal users.
- `experimental` - implemented or partly implemented with limited stability guarantees. [Defaults vary by feature](docs/runtime-feature-gating.md).
- `design-only` - described in docs/plans, but not a shipped runtime feature.
- `broken` - present in code/config/docs but known not to work correctly.
- `moved-to-slskr` - superseded by the Rust rewrite / slskr direction.
- `delete` - should be removed.
- `unknown` - not yet classified; must be resolved before release claims are made.

## Maintenance responsibility

The slskdN maintainer reviewing a change is responsible for each experimental
row in this repository, including its documentation and rollback. The **Decision**
column determines what that maintainer must check. The **Tests and scope** and
**Smoke evidence or plan** columns define the feature-specific evidence.

- **gate** — keep unavailable actions hidden. Exercise both states of the capability,
  including a running server without the provider. Remove the gate only after
  the feature’s test and smoke cases pass on the supported target.
- **needs-test** — fix regressions within the documented scope. Before promotion,
  reproduce the user action, its failure case and recovery on the same build.
- **keep** — maintain compatibility and rerun the cited tests after changes to
  callers. Experimental controls still require a recorded host-level check.
- **remove** — keep the unsupported file-to-PCM option out of the public
  configuration. Preserve the startup rejection until old configurations have a
  migration path. Raw sample hashing is a separate input.
- **move-to-slskr** — the slskdN maintainer owns the migration notice and links.
  The receiving project controls its own implementation. Retire the notice only
  when a documented replacement and migration have been verified there.
- **demote-docs** — keep designs out of the supported feature list until a
  working implementation has an owner, a test and a demonstrated user path.

A missing smoke result keeps the item experimental. Record a dated passing
result before promoting it. If maintenance stops, remove the control, document
the change and preserve a route back to the last working configuration.

## Decision values

- `keep` - keep as-is after verification.
- `gate` - require explicit feature gate / config and clear experimental warning.
- `demote-docs` - change README/docs so this is not presented as shipped/stable.
- `move-to-slskr` - point users/testers to slskr instead of slskdN.
- `remove` - delete code/docs/config surface.
- `needs-test` - code may be real but needs tests before stable claims.
- `needs-real-implementation` - current surface is not enough to support the claim.

## Inventory

| Feature | README claim | Config key | Startup registration | API endpoint | UI surface | Primary service/class | Tests and scope | Smoke evidence or plan | Status | Decision | Notes |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Core slskd-compatible daemon | Existing slskd-compatible app/fork | core slskd config | Core startup | Existing API | Existing Web UI | Program / Application / Soulseek client wiring | [ApplicationLifecycleTests](tests/slskd.Tests.Unit/Core/ApplicationLifecycleTests.cs) | [Loopback transfer](https://github.com/snapetech-org/slskdN/actions/runs/52835765331/job/163556585952) | stable | keep | Preserve upstream-compatible behavior first. |
| Normal single-source Soulseek downloads | Standard download path | transfers/download options | Download services | `/api/v0/transfers` family | Downloads page | `DownloadService` | [DownloadServiceTests](tests/slskd.Tests.Unit/Transfers/Downloads/DownloadServiceTests.cs) | [Loopback transfer](https://github.com/snapetech-org/slskdN/actions/runs/52835765331/job/163556585952) | stable | needs-test | Do not destabilize while cleaning experiments. |
| Auto-replace stuck downloads | Automatic alternative source replacement | auto-replace options | Transfer/rescue startup | transfer/rescue endpoints if present | Downloads header toggle | rescue/auto-replace services | [AutoReplaceServiceTests](tests/slskd.Tests.Unit/Transfers/AutoReplace/AutoReplaceServiceTests.cs) | No smoke recorded | experimental | gate | Keep conservative single-source rescue separate from swarm/chunking. |
| Wishlist / background search | Background saved searches | wishlist options | Wishlist services | wishlist endpoints | Wishlist page | `WishlistService` | [WishlistServiceTests](tests/slskd.Tests/Wishlist/WishlistServiceTests.cs) | No smoke recorded | experimental | needs-test | Verify before stable marketing. |
| Multiple download destinations | Multiple folders | destinations/folders | Transfer config | transfer enqueue APIs | destination selector | destination handling | [DestinationsControllerTests](tests/slskd.Tests.Unit/Destinations/DestinationsControllerTests.cs) | No smoke recorded | experimental | needs-test | Confirm path validation and UI behavior. |
| Clear all searches | Search cleanup | none/unknown | Search services | search endpoints | Search UI | search services | [Searches.test](src/web/src/components/Search/Searches.test.jsx) (Search view only) | No smoke recorded | experimental | needs-test | Likely real; verify. |
| Smart search result ranking | Ranked search results | ranking/history options | Search/ranking services | search APIs | Search UI badges/sort | ranking services | [searchCandidateRanking.test](src/web/src/lib/searchCandidateRanking.test.js) | No smoke recorded | experimental | needs-test | Ensure math matches claims. |
| User download history badges | Source history indicators | ranking/history storage | Ranking services | ranking endpoint | Search/Browse badges | source ranking DB/services | [UserCard.test](src/web/src/components/Shared/UserCard.test.jsx) (User card only) | No smoke recorded | experimental | needs-test | Verify data source. |
| Block users from search results | Local hide/block | browser localStorage | UI only | none/unknown | Search UI | web components | [UserBlocksControllerTests](tests/slskd.Tests.Unit/Users/UserBlocksControllerTests.cs) | browser smoke | experimental | needs-test | Local-only feature should be labelled as such. |
| Delete files on disk | UI removal plus file delete | transfer options | Download service | transfer delete endpoint | Downloads page | `DownloadService` / file services | [FileServiceSecurityTests](tests/slskd.Tests.Unit/Files/FileServiceSecurityTests.cs) (File service guards only) | filesystem smoke | experimental | needs-test | Needs path guard + root containment tests. |
| Save search filters | Persist filters | browser/local settings | UI only | none/unknown | Search UI | web components | [SearchFilterModal.test](src/web/src/components/Search/Detail/SearchFilterModal.test.jsx) (Filter controls) | browser smoke | experimental | needs-test | Likely harmless. |
| Advanced search filters | Text/visual filter syntax | browser/local settings | Search services | search API | Search UI | search filter parser/services | [SearchFilterModal.test](src/web/src/components/Search/Detail/SearchFilterModal.test.jsx) (Filter controls) | search smoke | experimental | needs-test | Need parser tests. |
| User notes and ratings | Peer notes/ratings | storage options | User services | user endpoints | Search/Browse | user note services | [UserNotesControllerTests](tests/slskd.Tests.Unit/Users/UserNotesControllerTests.cs) | No smoke recorded | experimental | needs-test | Verify persistence model. |
| Improved chat rooms | Enhanced rooms/messages | messaging options | Messaging services | messaging endpoints | Messages/Rooms UI | messaging services | [RoomSession.test](src/web/src/components/Rooms/RoomSession.test.jsx) | live smoke | experimental | needs-test | Separate Soulseek-native from pod/mesh features. |
| Multi-select folder downloads | Download selected folders recursively | none/unknown | Browse/download services | browse/download endpoints | Browse UI | browse + download services | [BrowseSession.test](src/web/src/components/Browse/BrowseSession.test.jsx) (Browse session only) | live smoke | experimental | needs-test | Regression test recursive collection. |
| Ntfy notifications | Mobile notifications | notification options | integration services | notification endpoints/status | System/Integrations | notification integration services | [index.test](src/web/src/components/System/Integrations/index.test.jsx) (Configuration only) | provider smoke | experimental | gate | Third-party egress disclosure required. |
| Pushover notifications | Mobile notifications | notification options | integration services | notification endpoints/status | System/Integrations | notification integration services | [index.test](src/web/src/components/System/Integrations/index.test.jsx) (Configuration only) | provider smoke | experimental | gate | Third-party egress disclosure required. |
| Tabbed browsing | Multiple browse tabs | browser local state | UI only | browse APIs | Browse UI | web components | [Browse.test](src/web/src/components/Browse/Browse.test.jsx) | browser smoke | experimental | needs-test | UI-only unless server caching claimed. |
| Unified smart source ranking | Source selection based on history | ranking options | ranking services | `/api/v0/ranking` if present | Badges/source sort | ranking services | [SourceRankingServiceTests](tests/slskd.Tests.Unit/Transfers/Ranking/SourceRankingServiceTests.cs) | No smoke recorded | experimental | needs-test | Needs exact scoring docs/tests. |
| Now Playing / scrobble | Updates profile from media players | nowplaying/integration options | nowplaying services | nowplaying/webhook endpoints | System/Player | nowplaying services | [NowPlayingControllerTests](tests/slskd.Tests.Unit/NowPlaying/NowPlayingControllerTests.cs) (Now Playing API only) | provider smoke | experimental | gate | Must document privacy/profile mutation. |
| Integrated web player | Local shared/downloaded playback | player options | streaming/player services | stream endpoints | footer player | streaming/player services | [PlayerBar.test](src/web/src/components/Player/PlayerBar.test.jsx) | browser playback smoke | experimental | gate | Verify auth/range/root containment. |
| Listening parties | Pod/listen-along metadata | listening-party/pod options | listening party services | party endpoints | Player/Pod UI | listening party services | [ListeningPartyServiceTests](tests/slskd.Tests.Unit/ListeningParty/ListeningPartyServiceTests.cs) | mesh smoke | experimental | gate | Depends on pod/mesh status. |
| Cancel transfers on ban | Ban cancels active transfer | blacklist/options | blacklist/transfer services | ban endpoints | user/block UI | blacklist + transfer services | [BlacklistTests](tests/slskd.Tests.Unit/Common/BlacklistTests.cs) (Blacklist only) | live smoke | experimental | needs-test | Good candidate for stable after tests. |
| File type restrictions per group | Upload group extension allowlist | transfers.groups.* | upload services | upload/group endpoints | System policies | upload policy logic | [GroupsOptionsTests](tests/slskd.Tests.Unit/Core/GroupsOptionsTests.cs) (Group options only) | upload smoke | experimental | needs-test | Needs enforcement tests. |
| Prometheus metrics dashboard | Built-in metrics UI | metrics options | metrics services | metrics endpoint | System/Metrics | prometheus/metrics services | [MetricsControllerTests](tests/slskd.Tests.Unit/Telemetry/MetricsControllerTests.cs) (Metrics API only) | local smoke | experimental | gate | Auth and password rules must be verified. |
| User score badges everywhere | Reputation/stat badges | ranking/reputation options | ranking/user services | ranking/user APIs | chat/search/browse/transfers | ranking/user services | [UserCard.test](src/web/src/components/Shared/UserCard.test.jsx) (User card only) | browser smoke | experimental | needs-test | Avoid claiming reputation if only transfer stats exist. |
| PWA/mobile support | Installable app/mobile support | web manifest | web static files | web manifest | Web UI | web app | [serviceWorkerCaching.test](src/web/src/serviceWorkerCaching.test.js) (Cache only) | browser smoke | experimental | needs-test | Check manifest/service worker. |
| Discovery surfaces | Search/SongID/graph discovery | discovery options | discovery services | discovery endpoints | Search/SongID/Graph UI | discovery services | [DiscoveryGraphServiceTests](tests/slskd.Tests.Unit/SongID/DiscoveryGraphServiceTests.cs) | No smoke recorded | experimental | gate | Split concrete search flows from graph/SongID claims. |
| SongID | Identify tracks from URLs/files/text | `feature.SongId` plus songid options/integrations | SongID services | songid endpoints gated by `FeatureGate` | SongID UI | `SongIdService`, `SongIdCapabilityReporter` | [SongIdControllerTests](tests/slskd.Tests.Unit/SongID/SongIdControllerTests.cs), [SongIdCapabilityReporterTests](tests/slskd.Tests.Unit/SongID/SongIdCapabilityReporterTests.cs) | provider smoke | experimental | gate | Enabled by default but explicitly gated; `/api/v0/songid/capabilities` reports available, unavailable, and broken provider lanes at runtime. |
| System admin surfaces | Guided operator panels | many | system services | system endpoints | System tabs | system controllers/UI | [SetupHealthCheckModal.test](src/web/src/components/System/Info/SetupHealthCheckModal.test.jsx) (Setup health only) | browser smoke | experimental | needs-test | Ensure panels reflect real config only. |
| Multi-source swarm downloads | Parallel/verified/chunked downloads | `feature.MultiSourceDownloads` plus swarm/multisource options | multisource services | multisource endpoints gated by `FeatureGate` | Downloads accelerated toggle | multi-source services | [MultiSourceDownloadServiceCanonicalTests](tests/slskd.Tests.Unit/Transfers/MultiSource/MultiSourceDownloadServiceCanonicalTests.cs) | live smoke | experimental | gate | Enabled by default but explicitly gated; split into tiers and do not conflate auto-replace with public chunking. |
| DHT peer discovery | Public BitTorrent DHT rendezvous | `feature.Dht`, `dht.enabled`, `dht.lan_only` | DHT rendezvous services | dht endpoints gated by `FeatureGate` | System → Policies and Network | DHT rendezvous services | [FeatureOptionsTests](tests/slskd.Tests.Unit/Core/FeatureOptionsTests.cs), [DhtRendezvousServiceTests](tests/slskd.Tests.Unit/DhtRendezvous/DhtRendezvousServiceTests.cs) | network smoke | experimental | gate | Public discovery is enabled by default. It finds mesh endpoints. [Change discovery mode](docs/runtime-feature-gating.md#dht-controls). |
| Mesh overlay networking | TLS P2P mesh plus mesh DHT metadata | `feature.Mesh` plus mesh options | mesh services | mesh endpoints gated by `FeatureGate` | Mesh UI/footer | mesh services | [MeshOverlayConnectorTests](tests/slskd.Tests.Unit/DhtRendezvous/MeshOverlayConnectorTests.cs) | network smoke | experimental | gate | Mesh DHT records travel over the overlay; file bytes stay on overlay transfers and must not be conflated with public DHT rendezvous. |
| Hash DB mesh gossip | Epidemic hash sync | mesh/hashdb options | mesh/hashdb services | hashdb endpoints | Mesh/System | gossip/hashdb services | [RealmAwareGossipServiceTests](tests/slskd.Tests.Unit/Mesh/Gossip/RealmAwareGossipServiceTests.cs) (Gossip only) | mesh smoke | experimental | gate | Do not imply verified global truth. |
| Runtime capability handshakes | SlskdN peer capabilities | soulseek/mesh options | runtime/cap services | soulseek endpoints | Mesh/Soulseek UI | capability services/runtime | [CapabilityServiceTests](tests/slskd.Tests.Unit/Capabilities/CapabilityServiceTests.cs) (Capabilities only) | live peer smoke | experimental | gate | Verify against vendored runtime. |
| Soulseek mesh rendezvous | Interest-tag discovery | rendezvous options | soulseek discovery services | soulseek endpoints | Mesh discovery tools | soulseek discovery services | [SoulseekDiscoveryControllerTests](tests/slskd.Tests.Unit/SoulseekDiscovery/SoulseekDiscoveryControllerTests.cs) | live smoke | experimental | gate | Must be opt-in only. |
| Type-1 obfuscation | Obfuscated P/D/F support | soulseek obfuscation options | runtime options | network status endpoint | System/Network | `SoulseekObfuscationSupport` / vendored runtime | [SoulseekOptionsValidationTests](tests/slskd.Tests.Unit/SoulseekOptionsValidationTests.cs), [ApplicationLifecycleTests](tests/slskd.Tests.Unit/Core/ApplicationLifecycleTests.cs), [SharedMeshTcpListenerTests](tests/slskd.Tests.Unit/DhtRendezvous/SharedMeshTcpListenerTests.cs) | no public-peer smoke recorded | experimental | needs-test | Unit tests cover option planning and listener lifecycle; public-server advertisement and compatible-peer P/D/F interoperability remain unverified. |
| Soulseek native discovery | Interests/recs/similar users | soulseek discovery options | native discovery services | `/api/v0/soulseek/*` | Search discovery UI | Soulseek discovery services | [SoulseekDiscoveryControllerTests](tests/slskd.Tests.Unit/SoulseekDiscovery/SoulseekDiscoveryControllerTests.cs) | live smoke | experimental | gate | No native calls unless explicit UI/API invocation. |
| MusicBrainz integration | Metadata enrichment | integrations.musicBrainz | integration services | metadata endpoints | Integrations/SongID/Library | MusicBrainz client/services | [MusicBrainzClientTests](tests/slskd.Tests.Unit/Integrations/MusicBrainz/MusicBrainzClientTests.cs) | provider smoke | experimental | gate | Third-party egress disclosure required. |
| AcoustID integration | Fingerprint lookup | integrations.acoustId | integration services | metadata endpoints | Integrations/SongID | AcoustID client/services | [BrainzClientTests](tests/slskd.Tests.Unit/Integrations/MusicBrainz/BrainzClientTests.cs) | provider smoke | experimental | gate | Disabled by default unless privacy docs accurate. |
| Chromaprint integration | Fingerprint generation | integrations.chromaprint | integration services | metadata/songid endpoints | SongID/Library | Chromaprint services | [FingerprintExtractionServiceTests](tests/slskd.Tests.Unit/Integrations/Chromaprint/FingerprintExtractionServiceTests.cs) | binary/library smoke | experimental | gate | Verify executable/library availability. |
| Hash-from-audio-file | Audio hash from PCM | internal `HashFromAudioFileEnabled` only; public CLI/env toggle removed | validator blocks/unavailable | unknown | SongID/Library | unknown | [HardeningValidatorTests](tests/slskd.Tests/HardeningValidatorTests.cs) (Rejection of unsupported PCM) | none | broken | remove | Startup always fails if enabled because PCM extraction is unavailable. |
| Auto-tagging pipeline | Automatic MusicBrainz tagging | integrations.autotagging | integration services | library endpoints | Library/System | autotagging services | [MusicBrainzClientTests](tests/slskd.Tests.Unit/Integrations/MusicBrainz/MusicBrainzClientTests.cs) (Metadata client only) | provider/file smoke | experimental | gate | Must avoid destructive tag writes without clear opt-in. |
| Library health scanner | Detect transcodes/missing tracks | libraryHealth options | library health services | library endpoints | System/Library | library health services | [LibraryHealthServiceTests](tests/slskd.Tests.Unit/LibraryHealth/LibraryHealthServiceTests.cs) | local library smoke | experimental | gate | Separate analysis from remediation. |
| Library health remediation | Auto-fix/redownload | remediation options | remediation services | remediation endpoints | System/Library | remediation services | [LibraryHealthRemediationServiceTests](tests/slskd.Tests.Unit/LibraryHealth/LibraryHealthRemediationServiceTests.cs) | live smoke | experimental | gate | Must be opt-in and dry-run capable. |
| Lidarr integration | Wanted/import bridge | integrations.lidarr | Lidarr services | `/api/v0/integrations/lidarr/*` | Integrations/Lidarr UI | Lidarr client/sync/import services | [LidarrImportServiceTests](tests/slskd.Tests.Unit/Integrations/Lidarr/LidarrImportServiceTests.cs) | provider smoke | experimental | gate | Recent active changes; verify. |
| VPN binding / port-forward agent | Host-side VPN companion | vpn options | VPN integration/agent | vpn endpoints/status | System/Integrations | VPN agent/services | [VPNServiceTests](tests/slskd.Tests.Unit/Integrations/VPN/VPNServiceTests.cs) (Service only) | host smoke | experimental | gate | OS/network safety critical. |
| Pod system | Decentralized communities | `feature.Pods` plus pod options | pod services | pod endpoints gated by `FeatureGate` | Pod UI/messages | pod services | [PodServiceTests](tests/slskd.Tests.Unit/PodCore/PodServiceTests.cs) | mesh smoke | experimental | gate | Enabled by default but explicitly gated. |
| Gold Star Club auto-join | Explicitly opted-in bootstrap pod | `feature.Pods` plus exact `SLSKDN_POD_GOLD_STAR_CLUB_AUTOJOIN=true` | pod startup/publication | pod endpoints | Pod UI | pod services | [GoldStarClubServiceTests](tests/slskd.Tests.Unit/PodCore/GoldStarClubServiceTests.cs) | focused unit | experimental | gate | Missing or non-`true` opt-in keeps creation, publication, and enrollment dormant. |
| Social federation | Federated social features | `feature.SocialFederation` plus federation options | social federation services | federation endpoints gated by `FeatureGate` | unknown | social federation services | [FederationServiceTests](tests/slskd.Tests.Unit/SocialFederation/FederationServiceTests.cs) | none | experimental | gate | Enabled by default but explicitly gated; verify before stable claim. |
| VirtualSoulfind | Extended discovery/network layer | `feature.VirtualSoulfind` plus virtualSoulfind options | VirtualSoulfind services | VirtualSoulfind endpoints gated by `FeatureGate` | unknown | VirtualSoulfind services | [VirtualSoulfindServiceCollectionExtensionsTests](tests/slskd.Tests.Unit/Bootstrap/VirtualSoulfindServiceCollectionExtensionsTests.cs) (Registration only) | none | experimental | gate | Enabled by default but explicitly gated; needs design/status doc. |

## Engineering controls

| Feature | README claim | Config key | Startup registration | API endpoint | UI surface | Primary service/class | Tests and scope | Smoke evidence or plan | Status | Decision | Notes |
|---|---|---|---|---|---|---|---|---|---|---|---|
| PathGuard | Directory traversal prevention | always-on/none | security/common utility | indirect | indirect | `PathGuard` | [PathGuardTests](tests/slskd.Tests.Unit/Common/Security/PathGuardTests.cs) | [Unit checks](https://github.com/snapetech-org/slskdN/actions/runs/52835767327/job/163556610833) | stable | needs-test | Real implementation; expand tests and call-site audit. |
| ContentSafety | Magic-byte mismatch/executable detection | safety options/unknown | security/common utility | indirect | indirect | `ContentSafety` | [ContentSafetyTests](tests/slskd.Tests.Unit/Common/Security/ContentSafetyTests.cs) | [Unit checks](https://github.com/snapetech-org/slskdN/actions/runs/52835767327/job/163556610833) | stable | needs-test | Real implementation; verify post-download integration. |
| BindExposureAnalyzer | No README claim; supports startup hardening correctness | web bind options | Program.cs hardening wiring | none | none | `BindExposureAnalyzer` | [BindExposureAnalyzerTests](tests/slskd.Tests.Unit/Common/Security/BindExposureAnalyzerTests.cs) | startup validation path | experimental | keep | Startup now uses analyzed listener exposure instead of port-enabled semantics. |
| HardeningValidator | Startup config fail-fast | web/security/diagnostics/metrics | startup validation | none | startup logs | `HardeningValidator` | [HardeningValidatorTests](tests/slskd.Tests/HardeningValidatorTests.cs) | config smoke | experimental | needs-test | Uses BindExposureAnalyzer for remote reachability; full-host startup tests remain optional follow-up. |
| Build quality gates | Static/coverage/regression tasks | MSBuild props | build only | none | build logs | custom MSBuild tasks | [Build policy](src/slskd/slskd.csproj) | [CI build](https://github.com/snapetech-org/slskdN/actions/runs/52835767327/job/163556610833) | experimental | needs-test | Move tasks out of app assembly. |
| Analyzer suppressions | Warning suppression list | csproj NoWarn | build | none | build logs | csproj | [Build policy](src/slskd/slskd.csproj) | [CI build](https://github.com/snapetech-org/slskdN/actions/runs/52835767327/job/163556610833) | stable | keep | Build infrastructure, not a user-facing feature; the NoWarn list ships and works in every build. Remaining work is documenting a reason per suppression (a docs chore, not a maturity question). |

## Designs and handoffs

| Feature | README claim | Config key | Startup registration | API endpoint | UI surface | Primary service/class | Tests and scope | Smoke evidence or plan | Status | Decision | Notes |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Swarm analytics | Analytics/recommendations | analytics options | analytics services | analytics endpoints | System dashboard | analytics services | Design only. No runtime test. | Out of scope | design-only | demote-docs | Treat as roadmap unless real data path/tests exist. |
| NetworkGuard | Central network guard | planned | unknown | unknown | unknown | planned/new | Design only. No runtime test. | Out of scope | design-only | demote-docs | Keep in security roadmap unless real implementation exists. |
| PeerReputation | Behavioral peer scoring | planned/reputation | unknown | unknown | badges maybe | planned/new | Design only. No runtime test. | Out of scope | design-only | demote-docs | Do not conflate transfer stats with security reputation. |
| CryptographicCommitment | Commit/reveal protocol | planned | unknown | unknown | none | planned/new | Design only. No runtime test. | Out of scope | design-only | demote-docs | Roadmap only unless protocol exists. |
| ProofOfStorage | Random chunk challenges | planned | unknown | unknown | none | planned/new | Design only. No runtime test. | Out of scope | design-only | demote-docs | Roadmap only. |
| ByzantineConsensus | 2/3+1 voting | planned | unknown | unknown | none | planned/new | Design only. No runtime test. | Out of scope | design-only | demote-docs | Roadmap only. |
| slskr Rust rewrite handoff | Forward-looking implementation | n/a | n/a | n/a | README/docs | separate repo | Outside this repository | Out of scope | moved-to-slskr | move-to-slskr | Docs must clearly state which features moved. |

## Release rule

No README claim should be upgraded to `stable` unless the feature has concrete code, tests, and a successful smoke path recorded here.
