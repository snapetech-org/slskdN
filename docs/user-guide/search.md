# Search, browse and download

<!-- manual-nav -->
[Manual](../README.md) · [Search and transfers](README.md) · [A–Z](../index.md)

[Searching for Files](#searching-for-files) · [Advanced Search Filters](#advanced-search-filters) · [Downloading Files](#downloading-files) · [Browse a peer](#browse-a-peer)
<!-- /manual-nav -->

After [first run](../getting-started.md), use an ordinary search for a one-off download. Saved background searches, ranking and multi-source rescue are [experimental](../../FEATURE_INVENTORY.md).

## Searching for Files

1. **Navigate to Search** in the sidebar
2. **Enter your search query** (for example, `artist album`)
3. **Click Search** or press Enter
4. **Browse results** and click **Download** on desired files

Manual Search is direct user intent. It opens results without a separate
approval queue.

## Advanced Search Filters

Click the **⚙️ Advanced Filters** button to access:
- **Quality Presets**: "High Quality (320kbps+)", "Lossless Only", "Clear Quality"
- **Minimum Bitrate**: Filter by bitrate (kbps)
- **Minimum Bit Depth**: Filter by bit depth (bits)
- **Minimum Sample Rate**: Filter by sample rate (Hz)
- **File Extensions**: Filter by file type (e.g., `flac mp3 wav`)

## Downloading Files

1. On Search Results or Browse, choose a configured folder from **Download to**
2. **Click Download** on the desired file or folder
3. **Monitor progress** in the Downloads section
4. **Files are saved** to the selected destination; the browser remembers the
   choice for later manual downloads

To prevent unwanted categories from being downloaded, open **Download filters**
in the Downloads header and add one literal filename or path term per line.

Wishlist and other automatic downloads use the folder marked `default: true`.
If none is marked, they use `directories.downloads`. See
[Multiple Download Destinations](destinations.md)
for configuration and container-mount examples.

## Browse a peer

Open a peer’s file list from a result. Expand a folder, inspect the filenames and sizes, choose **Download to** and select the files you want. A selected destination applies to manual requests in this browser. [Automatic downloads](../automation/acquisition.md) use the server default.

![Peer result with filename, size and bitrate](../assets/readme-showcase/search-cc-track-result-card.png)

If a transfer stops, check [queue and connectivity](../troubleshooting/transfers.md) before enabling [automatic recovery](../automation/recovery.md).
