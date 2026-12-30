# Connect slskdN to other services

<!-- manual-nav -->
[Manual](../README.md) · [Integrations](README.md) · [A–Z](../index.md)

[Fill a missing album with Lidarr](#fill-a-missing-album-with-lidarr) · [Send collector recommendations to SeerrNG](#send-collector-recommendations-to-seerrng) · [Check a server from a local MCP client](#check-a-server-from-a-local-mcp-client) · [Notify a library indexer](#notify-a-library-indexer)
<!-- /manual-nav -->

## Fill a missing album with Lidarr

Use [the preview workflow](../automation/acquisition.md) for one incomplete album. Confirm the missing tracks and the path both services see. Keep automatic import disabled until a manual import succeeds.

## Send collector recommendations to SeerrNG

On a compatible installation, check the [Taste Recommendations endpoints](../soulseek-native-discovery.md#taste-recommendations). Confirm that the configured collectors actually follow and publish relevant releases. Review the reasons on **Collector Picks** in SeerrNG before requesting anything. Empty results can indicate no shared recommendations.

## Check a server from a local MCP client

Set up the [external SnapeTech MCP process](snapetech-mcp.md) with a dedicated API key. Start with `slskdn_status`. Check that the client reaches the intended host and can read only the desired information. Disable the bridge and revoke its key when retiring it.

## Notify a library indexer

Choose a [webhook](../reference/config-integrations.md#webhooks) for the completion event. Use a private recipient, deduplicate on the event ID and test with a single download. Verify that the recipient can translate the path to its own filesystem. Avoid forwarding full event bodies to public channels.
