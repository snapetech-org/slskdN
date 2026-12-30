# Choosing between slskd and slskdN

<!-- manual-nav -->
[Manual](../README.md) · [About slskdN](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

Both projects offer a self-hosted Soulseek client, a Web UI and an API. slskdN brings more tasks into the client. It is independently maintained. Check the [dated upstream comparison](../FORK_RETIREMENT.md) for version-specific observations and the [feature inventory](../../FEATURE_INVENTORY.md) for current limitations.

| If you want to… | What changes with slskdN |
| --- | --- |
| Keep a familiar manual workflow | Search, browse and queue ordinary transfers. [Reduce optional services](../networking/soulseek-only.md) and check the resulting network state. |
| Keep looking for a missing track | [Wishlist](../wishlist.md) runs saved searches and can queue matches. Begin with manual review. |
| Recover an incomplete album | [Lidarr](../lidarr-integration.md) can supply individual missing tracks. [Auto-replace](../automation/recovery.md) can look for alternate sources. |
| Identify and listen to a track | [SongID](../songid-discovery.md), related items and the [player](../media/player.md) share a browser interface. |
| Experiment with other peers | [Mesh and pods](../pods-and-rooms.md) require compatible peers and their own settings. Public discovery is enabled by default on main. |

The extensions are experimental. They add background activity, optional provider requests and configuration to maintain. If your existing client and external scripts already meet your needs, test the specific benefit you want in a [separate instance](../migration/trial.md) before migrating. Direct questions about fork behaviour to [slskdN support](../troubleshooting.md).
