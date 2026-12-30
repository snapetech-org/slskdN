# Back up and restore

<!-- manual-nav -->
[Manual](../README.md) · [Migrate from upstream slskd](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

## Capture a consistent snapshot

1. Record the running version or image digest, service identity, unit or Compose definition, environment overrides, external secrets and mount paths. Check for a separate `--config`.
2. Pause automation and stop the daemon or container. Verify it has exited. Copy the **entire** private application directory, including SQLite sidecars, keys and metadata, and the active YAML. Preserve ownership, permissions and timestamps. In Docker save the host directory or volume backing `/app`.
3. Back up separately mounted downloads, incomplete files and libraries according to their own retention requirements. A database backup cannot recreate the media.
4. Store the snapshot privately outside all shared roots. Check that the copy is readable and contains the expected databases and configuration. Record its date and matching binary.

## Test restoration and roll back

Restore into an empty private location with the original ownership. Use the matching version. Isolate the rehearsal from the network and any production storage before starting, since saved settings can reconnect automatically. Check history, settings and writable destinations. Keep the original snapshot intact.

If an upgrade fails, stop the new version and retain the failed copy for diagnosis. Restore **both** the old executable or image and its pre-upgrade data, including overrides. Check a local login, history and a test transfer before re-enabling scheduled work. Never run the old version against a partially upgraded database. [Database migration details](../migrations.md)
