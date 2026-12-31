# Database Migrations

<!-- manual-nav -->
[Manual](README.md) · [Migrate from upstream slskd](migration/README.md) · [A–Z](index.md)

[Migration Process](#migration-process) · [What to Do If a Migration Fails](#what-to-do-if-a-migration-fails) · [If the Migration Continues to Fail](#if-the-migration-continues-to-fail) · [Preventing Migration Issues](#preventing-migration-issues)
<!-- /manual-nav -->

Database migrations are used to update the structure of the application's databases to support new features or improve functionality. These migrations are applied automatically when the application starts. If a migration fails, the application will attempt to restore the database to its pre-migration state using backups created before the migration process began.

## Migration Process

When the application detects that a migration is required, it performs the following steps:

1. Back up existing databases: Before applying any changes, the application creates a backup of each database. These backups are stored in the `backups` directory within the application's data directory. The backup files are named using the format `<database>.pre-migration-backup.<migration id>.db`.

2. Apply migrations: The application applies the necessary changes to the database schema and data.

The backup ID identifies one attempt. The current build uses SQLite snapshots to include committed changes still in the write-ahead log. Once the set is complete, `backups/migration.pending` records the ID and the databases that existed before migration. A successful migration clears this marker. After an interruption, the next normal startup restores every listed database before checking the schema again. If restoration fails partway through, the marker stays in place for another attempt.

## What to Do If a Migration Fails

1. Stop the application and any other processes using this profile. Copy the whole profile, including backups, partial downloads and SQLite sidecar files, to private storage. Keep the original copy intact.
2. Check free space, ownership and the first error in the startup log. Match the reported backup ID to the files in `data/backups`. A pending marker identifies the set needed for automatic recovery. Keep all files in that set together. A missing file or a damaged marker requires investigation before retrying.
3. Once the cause is fixed, start a single instance with the same profile. Confirm that the transfer history and incomplete files match your records and verify a resumed download.

## If the Migration Continues to Fail

Stop the service. For rollback, restore the complete pre-upgrade profile in a separate directory and use its matching application version. Keep the failed profile for diagnosis. Mixing old databases with newer journal files or partial downloads can lose data. If you only have individual database snapshots, work on a separate copy and verify the backup ID against the first failing attempt before recovery.

Report the version, migration name and redacted error. Keep credentials, raw databases, filenames and peer details private.

## Preventing Migration Issues

To minimize the risk of migration failures:

- Ensure Sufficient Disk Space: Verify that there is enough disk space available for creating backups and applying migrations.
- Avoid Interruptions: Do not stop the application while a migration is in progress.
- Monitor Logs: Check the application logs for detailed information about the migration process and any errors encountered.
