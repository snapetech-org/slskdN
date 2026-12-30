# Configuration changes do not take effect

<!-- manual-nav -->
[Manual](../README.md) · [Diagnostic guides](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

1. Confirm the running version, active `--config` path and application directory from the service definition and startup log. The container’s `/app` must be persistent.
2. Check indentation, repeated YAML keys and supported names against the [example file](../../config/slskd.example.yml). Merge settings under existing keys. Keep secrets local when checking syntax.
3. Check [source precedence](../reference/config-sources.md). Command-line values override YAML. Recreate a container to change its environment. Restart if System shows pending changes.
4. Check the service user’s access to the file and parent directory. For a read-only mount or managed configuration, update the deployment source. Keep secrets restricted. Avoid granting other users access to fix a write error.
5. Broad remote YAML editing is disabled by default. Use the dedicated administrator [Save DHT action](../runtime-feature-gating.md#dht-controls) when supported, or edit the source configuration.
6. If startup fails, restore the last working file and reintroduce one change at a time. [Collect a redacted report](../troubleshooting.md#getting-additional-help).
