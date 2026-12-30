# Background jobs

<!-- manual-nav -->
[Manual](../README.md) · [Automation](README.md) · [A–Z](../index.md)

[Accessing Job Dashboard](#accessing-job-dashboard) · [Job Types](#job-types) · [Job Dashboard Features](#job-dashboard-features) · [Monitoring Best Practices](#monitoring-best-practices)
<!-- /manual-nav -->

**Experimental.** Check the [feature inventory](../../FEATURE_INVENTORY.md) and your running version before relying on this workflow.

Monitor and manage all background jobs.

## Accessing Job Dashboard

**Navigation**: System → Jobs

## Job Types

1. **Discography Jobs**: Downloading entire discographies
2. **Label Crate Jobs**: Downloading label collections
3. **Swarm Downloads**: Multi-source downloads
4. **Other Background Jobs**: Various system jobs

## Job Dashboard Features

1. **Analytics Overview**:
   - Total jobs
   - Active jobs
   - Completed jobs
   - Jobs by type/status

2. **Active Swarm Downloads**:
   - Real-time progress
   - Chunks/second rate
   - Estimated time remaining
   - Active workers count

3. **Job List**:
   - Filterable by type and status
   - Sortable by date, status, ID
   - Paginated for large lists
   - Progress visualization

4. **Swarm Visualization**:
   - Click "View Details" on swarm job
   - Peer contribution breakdown
   - Chunk assignment heatmap
   - Performance metrics

## Monitoring Best Practices

- **Regular Checks**: Monitor jobs dashboard periodically
- **Swarm Visualization**: Use for troubleshooting slow downloads
- **Filter & Sort**: Use filters to find specific jobs
- **Check Logs**: Review logs for failed jobs
