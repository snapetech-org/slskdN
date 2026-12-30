# Discography Concierge

<!-- manual-nav -->
[Manual](../README.md) · [Music discovery](README.md) · [A–Z](../index.md)

[Using Coverage Maps](#using-coverage-maps) · [Track Statuses](#track-statuses) · [Wishlist Promotion](#wishlist-promotion)
<!-- /manual-nav -->

**Experimental.** Check the [feature inventory](../../FEATURE_INVENTORY.md) and your running version before relying on this workflow.

Map artist coverage from MusicBrainz into local action.

## Using Coverage Maps

1. **Navigate to Search**: Sidebar -> Search
2. **Open Discography Concierge**
3. **Enter Artist MBID**: Use the MusicBrainz artist identifier
4. **Choose Profile**: Core, Extended, or All Releases
5. **Map Coverage**: Build a release/track coverage view

## Track Statuses

- **Available**: HashDb has verified content evidence for the recording
- **Wishlist**: A matching Wishlist seed already exists
- **Ambiguous**: The release track is missing a reliable recording identity
- **Missing**: No local verified evidence or Wishlist seed is known

## Wishlist Promotion

Use **Add missing to Wishlist** to create conservative Wishlist searches for missing tracks. This does not run immediate searches, auto-download files, browse peers, mirror content, or treat slskdN as a backup tool.
