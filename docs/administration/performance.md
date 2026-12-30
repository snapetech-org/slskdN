# Tune a NAS or low-powered server

<!-- manual-nav -->
[Manual](../README.md) · [Administration](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

## Establish a baseline

With background jobs idle, record memory, CPU, disk latency, free space and active transfers. Repeat during a search, share scan and completed download. Use [System diagnostics](../system-surfaces.md) or [metrics](../reference/config-runtime.md#metrics). Change one variable, repeat the same workload and keep the original values for rollback.

| Symptom | First experiment | Check afterwards |
| --- | --- | --- |
| Slow database or frequent stalls | Keep persistent application data and SQLite sidecars on a local disk with reliable locking. Mount the media library separately. | Check for database errors and compare UI latency. |
| High CPU during indexing | Narrow share roots. Stagger scans, media analysis and bulk jobs. | Confirm scan progress and compare idle CPU. |
| Memory spikes | Limit concurrent jobs and use narrower searches. Check container memory limits and restarts. | Watch the peak through a complete job. |
| Saturated uplink | Review [slots and speed limits](../reference/config-limits.md) and active uploads. | Check interactive latency and transfer completion. |
| Disk fills up | Check incomplete files, logs, [retention](../reference/config-retention.md) and free space on every target mount. | Verify the next completed transfer and its destination. |

Avoid volatile storage for history you need after restart. Confirm actual host permissions using the service UID. [Storage requirements](../system_requirements.md) · [Collect evidence](../troubleshooting.md#getting-additional-help)
