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
