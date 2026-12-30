# Glossary

<!-- manual-nav -->
[Manual](../README.md) · [Reference](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

| Term | Meaning in slskdN |
| --- | --- |
| Application directory | Private settings, state and databases. Docker normally uses `/app`. |
| Daemon | The server process that keeps the session and queues running. |
| DHT | Distributed hash table. [Public rendezvous](../runtime-feature-gating.md#dht-controls) helps mesh peers discover each other. |
| Discovery Graph | An interface for following connections between music results. |
| Federation | Sharing profile information and activity with other servers using ActivityPub. |
| MCP | [Model Context Protocol](../integrations/snapetech-mcp.md) in the external bridge. In [internal design notes](../MCP-HARDENING.md) it means Moderation / Control Plane. |
| Mesh | Optional networking between compatible peers, separate from the normal Soulseek connection. |
| OIDC | OpenID Connect, an optional Web UI login method. |
| Pod | A group of mesh participants. Membership and Soulseek rooms are separate. |
| Rescue | Recovery of a stalled transfer using compatible alternatives. |
| Share | A directory you intentionally make browsable by peers. |
| SongID | Tools for identifying a track and starting a search from the result. |
| Swarm | A set of compatible sources used for an experimental multi-source transfer. |
| VirtualSoulfind | An experimental discovery and indexing system. |
| Wishlist | Saved searches that can run in the background. |

## What other people can see

Before you start the server, decide which connections to allow. The links below open the relevant settings or instructions. Use the keys in your own configuration file and restart the application after editing. An enabled feature can be available without sending anything until you use it.

| What you want to do | What leaves the server | Where to change it |
| --- | --- | --- |
| Find other installations through the public distributed hash table (DHT) | Public discovery announces your IP address and port and sends lookups. It is on by default on main. | [DHT controls](../runtime-feature-gating.md#dht-controls) in System → Security & Trust → Policies. LAN-only skips public discovery but allows connections to known peers. |
| Connect directly to compatible peers (mesh) | Peers can receive signed descriptions of your server and metadata. Opting into discovery through Soulseek also adds a recognizable interest to your account. | [Set `feature.Mesh` to false](../../config/slskd.example.yml#L419) to disable the mesh. Review public discovery separately. See [System → Mesh](../network-privacy-security-surfaces.md#current-externally-relevant-surfaces) for the Soulseek option. |
| Join a sharing group (pod) | Other participants can see group information and membership. Membership is separate from joining a Soulseek chat room. | [Set `feature.Pods` to false](../../config/slskd.example.yml#L421). [Gold Star automatic enrollment](../runtime-feature-gating.md#pods-and-gold-star-club) has a separate opt-in. |
| Share activity with other servers (federation) | Connected servers can receive profile and activity data. | [Set `feature.SocialFederation` to false](../../config/slskd.example.yml#L422). |
| Get parts of a file from several sources (swarm) | Each source you contact receives a request for data. The queue shows progress locally. | [Set `feature.MultiSourceDownloads` to false](../../config/slskd.example.yml#L424). [Ordinary transfers](../user-guide/swarm.md) use one source by default. |
| Let an external assistant query the server (Model Context Protocol, MCP) | The bridge can read server health, download states and aggregate transfer statistics. | [Configure the external bridge](../integrations/snapetech-mcp.md#credential-and-data-boundaries) or remove its dedicated API key. The internal Moderation / Control Plane shares the initials only. |

For a single example that turns off several services together, see the [reduction profile](../runtime-feature-gating.md#explicit-reduction-profile). Compact View changes the menu only.
