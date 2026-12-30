# Migrate from upstream slskd

<!-- manual-nav -->
[Manual](../README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

First decide whether to [try slskdN separately](trial.md), [upgrade an existing slskdN](upgrade.md) or replace upstream. The applications can share default paths and service names. A new binary can change the database schema on startup.

## Rehearse on a copy

1. Record both versions, service definition, service user, application and config paths, storage mappings, ports and active automations. Finish or pause transfers and [take an offline backup](backup.md).
2. Restore into a private, **different** application directory. Check absolute paths in YAML, service arguments, environment, container mounts and directory links. Point incomplete and completed files at a separate test area. Disconnect integrations and avoid sharing until the copy is verified.
3. Keep upstream stopped when reusing its Soulseek login. Configure a [new Web UI password](../getting-started/login.md) and review [public discovery](../networking/privacy.md). Start the new build with the copied state. Never attach both daemons to the same database.
4. Review startup and database migration messages. Check retained transfers, shares, saved searches and privileges. Queue one file and verify its final path. Restart and confirm that history and settings persist.
5. If the copy fails, preserve its logs, return to the previous binary and **original untouched state**, and consult [database recovery](../migrations.md). Report both versions and the migration error privately if it contains sensitive details.

## Switch over

Stop the test instance. Confirm that the original has stayed stopped or repeat the snapshot with the latest state. Switch one service at a time. Restore the intended mounts, ports, proxy and integrations. Recheck the same acceptance steps before retiring the backup.

The [guarded Linux service installer](../installation/linux.md) needs explicit `SLSKDN_MIGRATE_FROM_SLSKD=1` for an unrecognized install. Use that opt-in only for a deliberate replacement after reviewing the preview. Older installers can stop the original without asking. For containers, preserve the old Compose file and image digest alongside the original data.
