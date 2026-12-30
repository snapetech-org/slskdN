# Search, browse and download

<!-- manual-nav -->
[Manual](../README.md) · [Search and transfers](README.md) · [A–Z](../index.md)

[Searching for Files](#searching-for-files) · [Read the badges](#read-the-badges) · [Advanced Search Filters](#advanced-search-filters) · [Save a filter](#save-a-filter) · [Downloading Files](#downloading-files) · [Browse a peer](#browse-a-peer) · [Clean up without losing files](#clean-up-without-losing-files)
<!-- /manual-nav -->

After [first run](../getting-started.md), use an ordinary search for a one-off download. Saved background searches, ranking and multi-source rescue are [experimental](../../FEATURE_INVENTORY.md).

## Searching for Files

1. **Navigate to Search** in the sidebar
2. **Enter your search query** (for example, `artist album`)
3. **Click Search** or press Enter
4. **Browse results** and click **Download** on desired files

Manual Search is direct user intent. It opens results without a separate
approval queue.

## Read the badges

Open a result and look beside the peer’s name. In the [example search](tour.md#compare-results) both peers have a free slot, nobody waiting and very different files to offer. Use the folder name and format to pick the edition you want.

| Indicator | What it tells you |
| --- | --- |
| Purple star | The [ranking score](ranking.md) for this candidate. Hover for the available reasons. |
| Green download badge | Five or more successful downloads from this peer. |
| Blue download badge | One to four successful downloads. |
| Orange download badge | At least one failure and no successes yet. |
| Grey download badge | No successes or failures recorded. |

Hover over the download badge for both counts. A missing badge can mean the history is unavailable. A score cannot verify a recording or guarantee that a peer is still online.

For a large result set, switch from **Smart Ranking** to **Upload Speed**, **Queue Depth** or **File Count** and change the page size. Try **Fold Duplicates** to compare similar results with less scrolling. Expand the group before choosing a source.

## Advanced Search Filters

Use the filter editor to narrow results by quality and format.

- **Quality Presets**: "High Quality (320kbps+)", "Lossless Only", "Clear Quality"
- **Minimum Bitrate**: Filter by bitrate (kbps)
- **Minimum Bit Depth**: Filter by bit depth (bits)
- **Minimum Sample Rate**: Filter by sample rate (Hz)
- **File Extensions**: Filter by file type (e.g., `flac mp3 wav`)

## Save a filter

Try the text filter on a search with plenty of results. The filter narrows what you see. The search query controls what the network receives.

| Try | When to use it |
| --- | --- |
| `islossless -live` | Look for lossless files and exclude paths containing “live”. A live recording can still have a different name. |
| `mp3 minbr:320` | Look for MP3s reporting at least 320 kbps. |
| `minfilesinfolder:8` | Favour folders with enough files for an album. |
| `minfilesize:10mb maxfilesize:100mb` | Limit file sizes. |

Use **Save named filter** to keep a preset, or **Save as default filter** to apply the filter to new searches in this browser. If a search suddenly looks empty, clear the default, check the blocked, locked and free-slot switches, then look again. [Wishlist](../wishlist.md) has its own per-item filters.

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

Keep several peers open in separate Browse tabs to compare folders. Downloading a directory includes its subfolders. Check the file count before confirming, or select individual tracks if you only need a few.

The note control beside a username opens **User Note**. Add a description, choose a colour and optionally flag the note as **High Priority**. Try “Complete concert, both discs” or “Only the radio edit”. Your note is separate from the calculated source score.

![Peer result with filename, size and bitrate](../assets/readme-showcase/search-cc-track-result-card.png)

If a transfer stops, check [queue and connectivity](../troubleshooting/transfers.md) before enabling [automatic recovery](../automation/recovery.md).

## Clean up without losing files

- **One unwanted folder** — [ignore that particular Wishlist result](../wishlist.md#ignoring-one-persistent-false-positive) to keep other matches from the same peer.
- **One unwanted peer** — choose **Block this user from search results**. Turn off **Hide Blocked Users** to see the result again and unblock them. This is a local display preference. Use the [server blacklist](../reference/config-limits.md#user-blacklist) to restrict access to shares.
- **Old searches** — **Clear All** removes completed searches. **Clear Old** narrows the cleanup to older searches. Keep any searches you still need before clearing history.
- **Completed transfers** — the list cleanup keeps completed files on disk. A separate delete-file action, where offered, also removes the local copy. Check the destination before confirming it.

See [transfer history and retention](../transfer-operations.md#download-request-history) for what the server keeps.
