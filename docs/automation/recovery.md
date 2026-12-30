# Auto-replace and retry

<!-- manual-nav -->
[Manual](../README.md) · [Automation](README.md) · [A–Z](../index.md)

[How It Works](#how-it-works) · [Enabling Auto-Replace](#enabling-auto-replace) · [Configuration Options](#configuration-options)
<!-- /manual-nav -->

**Experimental.** Check the [feature inventory](../../FEATURE_INVENTORY.md) and your running version before relying on this workflow.

There are three ways to recover a transfer. Check which controls are on before troubleshooting a retry.

| Control | When it acts | What to check |
| --- | --- | --- |
| Automatic retry | Revisits failed requests after a delay. It can try an alternate source before returning to the original peer. | `transfers.download.auto_retry.enabled` and `max_attempts`. Set `alternate_sources_enabled: false` in this block to retry only the original peer through this mechanism. |
| Auto-Replace | Looks for another matching copy of a stuck download. | **Downloads → Auto-Replace**, size tolerance and `auto_replace.max_retries`. |
| Accelerated downloads | Can rescue underperforming transfers with verified sources. | [Multi-source guide](../user-guide/swarm.md) and **System → Swarm Analytics**. |

Disabling one leaves the other controls unchanged. For example, if you need a particular edition from one specific person, check all three before you queue it.

## How It Works

1. **Detection**: Monitors download status
2. **Stuck Detection**: Identifies stuck downloads (timeout, error, rejected)
3. **Search Alternatives**: Searches for same file from other sources
4. **Ranking**: Ranks alternatives by:
   - Size match (within tolerance)
   - Upload speed
   - Queue length
   - Free slots
   - User history
5. **Auto-Replace**: Cancels stuck download, starts best alternative

## Enabling Auto-Replace

**Web UI:**
- Toggle "Auto-Replace" in Downloads header

**Configuration:**
```yaml
auto_replace:
  interval_seconds: 300
  size_threshold_percent: 0 # exact-size alternatives; raise this to allow a difference
  max_retries: 3 # replacement attempts per download request; 0 = unlimited

transfers:
  download:
    auto_retry:
      enabled: true
      max_attempts: 5 # persisted automatic retries per download request; 0 = unlimited
```

The older `transfers.download.auto_replace_*` aliases are still accepted for
compatibility, but new configuration should use the top-level `auto_replace`
block. The Auto-Replace toggle is persisted separately from YAML, so disabling
it stops future background replacement cycles; deleting the YAML file does not
delete retained transfer history or that toggle state.

## Configuration Options

- **Max Size Difference**: How much size can differ (the canonical default is 0%, meaning exact size)
- **Check Interval**: How often to check for stuck downloads
- **Maximum Retries**: How many persisted replacement cycles a download request may receive (default 3; 0 means unlimited)
- **File Extension Filter**: Only replace files with matching extensions

Failed terminal transfers remain in the database for review and manual retry.
They may be hidden by the normal completed-history view, but the persisted
replacement and auto-retry budgets prevent a restart from resetting automatic
retry limits. If old work should never be resumed automatically, disable both
Auto-Replace and `transfers.download.auto_retry` before removing or manually
retrying the failed rows.
