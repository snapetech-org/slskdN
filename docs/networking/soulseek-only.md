# Use ordinary Soulseek without mesh services

<!-- manual-nav -->
[Manual](../README.md) · [Networking and remote access](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

Keep manual search, browsing and single-source transfers. The following procedure reduces optional background services. Peers and Soulseek can still see normal traffic.

1. Back up the active YAML. Stop the daemon if the policy must apply before any connections.
2. Merge the [reduction profile](../runtime-feature-gating.md#explicit-reduction-profile) into existing sections without duplicating keys. This covers feature switches, discovery, mesh transports and related services. Avoid an unsupported `mesh.enabled` setting.
3. Review the [additional switches](../runtime-feature-gating.md#upstream-like-reduction) for playback and other extensions. Disable Wishlist scheduling, automatic replacements, provider connections and integrations you do not want. Keep share roots empty if you do not wish to share.
4. Inspect service arguments and environment, then restart. Check **System → Overview → Network** for the active policy, no public DHT activity and a connected Soulseek session. An administrator can inspect the authenticated `/api/v0/slskdn/capabilities` response for disabled features.
5. Run a manual search. Download to a writable destination and verify the result. Restore the saved YAML and restart to undo the profile.

[Compare public, LAN-only and disabled discovery](privacy.md)
