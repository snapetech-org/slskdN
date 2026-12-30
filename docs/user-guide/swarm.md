# Multi-source transfers

<!-- manual-nav -->
[Manual](../README.md) · [Search and transfers](README.md) · [A–Z](../index.md)

[How It Works](#how-it-works) · [Monitoring Swarm Downloads](#monitoring-swarm-downloads) · [Optimizing Swarm Performance](#optimizing-swarm-performance)
<!-- /manual-nav -->

**Experimental.** Check the [feature inventory](../../FEATURE_INVENTORY.md) and your running version before relying on this workflow.

Swarm downloads and rescue paths use multiple verified sources to download or
recover content more reliably. Normal Soulseek downloads remain the default
path; multi-source behavior is opt-in or explicitly triggered by rescue,
remediation, or integration flows.

## How It Works

1. **Multiple Sources**: slskdN finds multiple peers with the same file
2. **Content Verification**: Checks candidate identifiers and compatible hashes before combining sources
3. **Chunk Assignment**: Divides file into chunks and assigns to different peers
4. **Parallel Download**: Downloads chunks simultaneously from multiple peers
5. **Automatic Assembly**: Assembles chunks into complete file

**Activation:**
- Mesh-overlay peers can support parallel chunking when verified sources exist.
- Public Soulseek peers use conservative sequential failover/resume behavior.
- Rescue and accelerated behavior should be visible to the user and bounded by
  network-health policy.

## Monitoring Swarm Downloads

1. **Downloads View**: See swarm status in Downloads list
2. **Jobs Dashboard**: System → Jobs → Active Swarm Downloads
3. **Detailed Visualization**: Click "View Details" for:
   - Peer contribution breakdown
   - Chunk assignment heatmap
   - Performance metrics
   - Real-time progress

## Optimizing Swarm Performance

**Chunk Size:**
- Automatically optimized based on:
  - File size
  - Number of peers
  - Network conditions
- Manual override available in API

**Peer Selection:**
- Automatically selects best peers based on:
  - Upload speed
  - Reliability (success rate)
  - Latency
  - Reputation
