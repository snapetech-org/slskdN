# From a saved search to a library import

<!-- manual-nav -->
[Manual](../README.md) · [Automation](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

**Experimental.** Start with one item. Background searches send queries to Soulseek. Automated matches can use bandwidth and write to disk while your browser is closed.

1. Search manually. Check your query against real filenames, alternate editions and formats. Choose a writable [default destination](../user-guide/destinations.md) for automated requests.
2. Create one [Wishlist entry](../wishlist.md) with auto-download off. Try a filter such as `flac OR mp3 minbr:320` and check the next cycle’s visible, locked and filtered hits. Narrow the query before enabling automatic downloads. Check that your build supports per-item cooldown before setting it.
3. For [Lidarr](../lidarr-integration.md), enter the URL and private API key, then preview Wanted/Missing. Check an incomplete album produces the expected missing tracks. Confirm both services can read the completed directory, using path mapping when their container paths differ.
4. Enable the smallest intended sync. Watch one request in **Downloads**. Check the selected file and collision policy, then test a manual import before enabling automated import.
5. Review the library, destination and request history after another cycle. If duplicates appear, stop automatic import and sync, disable auto-download and inspect queued work separately. Check [retry and replacement](recovery.md) before cancelling or restarting.

[Jobs](jobs.md) · [Filter and destination rules](../transfer-operations.md) · [Troubleshooting](../troubleshooting/features.md)
