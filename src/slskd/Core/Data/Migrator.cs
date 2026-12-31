// <copyright file="Migrator.cs" company="slskd Team">
//     Copyright (c) slskd Team. All rights reserved.
//
//     This program is free software: you can redistribute it and/or modify
//     it under the terms of the GNU Affero General Public License as published
//     by the Free Software Foundation, either version 3 of the License, or
//     (at your option) any later version.
//
//     This program is distributed in the hope that it will be useful,
//     but WITHOUT ANY WARRANTY; without even the implied warranty of
//     MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
//     GNU Affero General Public License for more details.
//
//     You should have received a copy of the GNU Affero General Public License
//     along with this program.  If not, see https://www.gnu.org/licenses/.
// </copyright>

// <copyright file="Migrator.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd;

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Serilog;
using slskd.Migrations;

/// <summary>
///     Applies database migrations.
/// </summary>
public class Migrator
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="Migrator"/> class.
    /// </summary>
    /// <param name="databases">A list of known databases.</param>
    public Migrator(ConnectionStringDictionary databases)
    {
        Databases = databases;

        Migrations = new()
        {
            // The legacy state migration copies StartOffset from the original table.
            { nameof(Z11302026_TransferStartOffsetMigration), new Z11302026_TransferStartOffsetMigration(connectionStrings: Databases) },
            { nameof(Z04012025_TransferStateMigration), new Z04012025_TransferStateMigration(connectionStrings: Databases) },
            { nameof(Z07062025_TransferIndexesMigration), new Z07062025_TransferIndexesMigration(connectionStrings: Databases) },
            { nameof(Z07262025_PrivateMessageWasReplayedMigration), new Z07262025_PrivateMessageWasReplayedMigration(connectionStrings: Databases) },
            { nameof(Z04292026_TransferRetryBatchMigration), new Z04292026_TransferRetryBatchMigration(connectionStrings: Databases) },
            { nameof(Z05132026_TransferDestinationDirectoryMigration), new Z05132026_TransferDestinationDirectoryMigration(connectionStrings: Databases) },
            { nameof(Z05152026_SearchStartedAtIndexMigration), new Z05152026_SearchStartedAtIndexMigration(connectionStrings: Databases) },
            { nameof(Z05182026_SearchSourceAndWishlistItemIdMigration), new Z05182026_SearchSourceAndWishlistItemIdMigration(connectionStrings: Databases) },
            { nameof(Z05192026_TransferAudioMetadataMigration), new Z05192026_TransferAudioMetadataMigration(connectionStrings: Databases) },
            { nameof(Z05222026_TransferFileDetailsMigration), new Z05222026_TransferFileDetailsMigration(connectionStrings: Databases) },
            { nameof(Z05292026_DownloadRequestMigration), new Z05292026_DownloadRequestMigration(connectionStrings: Databases) },
            { nameof(Z07152026_PrivateMessageAcknowledgementIndexMigration), new Z07152026_PrivateMessageAcknowledgementIndexMigration(connectionStrings: Databases) },
            { nameof(Z07152026_PrivateMessageTimelineIndexMigration), new Z07152026_PrivateMessageTimelineIndexMigration(connectionStrings: Databases) },
            { nameof(Z07152026_TransferUpdatedAtMigration), new Z07152026_TransferUpdatedAtMigration(connectionStrings: Databases) },
            { nameof(Z07152026_TransferHistoryIndexesMigration), new Z07152026_TransferHistoryIndexesMigration(connectionStrings: Databases) },
            { nameof(Z07162026_AutoRetryIndexMigration), new Z07162026_AutoRetryIndexMigration(connectionStrings: Databases) },
            { nameof(Z07162026_DownloadRequestSummaryIndexMigration), new Z07162026_DownloadRequestSummaryIndexMigration(connectionStrings: Databases) },
            { nameof(Z08032026_AutoReplaceAttemptsMigration), new Z08032026_AutoReplaceAttemptsMigration(connectionStrings: Databases) },
            { nameof(Z10112026_TransferLookupIndexesMigration), new Z10112026_TransferLookupIndexesMigration(connectionStrings: Databases) },
            { nameof(Z10132026_DownloadRequestOriginMetadataMigration), new Z10132026_DownloadRequestOriginMetadataMigration(connectionStrings: Databases) },
            { nameof(Z10132026_SearchBrowseIndexMigration), new Z10132026_SearchBrowseIndexMigration(connectionStrings: Databases) },
            { nameof(Z10132026_TransferBrowseIndexMigration), new Z10132026_TransferBrowseIndexMigration(connectionStrings: Databases) },
        };
    }

    private ConnectionStringDictionary Databases { get; }
    private ILogger Log { get; } = Serilog.Log.ForContext<Migrator>();

    /// <summary>
    ///     A map of all migrations, to be applied in the order they are specified (descending).
    /// </summary>
    /// <remarks>
    ///     This could be done with reflection (e.g. find all instances of IMigration) but it's useful during development
    ///     to selectively add/comment out lines. Slight risk that something is missed, so this should be append only.
    /// </remarks>
    private Dictionary<string, IMigration> Migrations { get; }

    /// <summary>
    ///     Applies database migrations.
    /// </summary>
    /// <param name="force">Apply all migrations, regardless of whether there's evidence they have been applied already.</param>
    public void Migrate(bool force = false)
    {
        var snapshot = new MigrationSnapshot(Program.DataDirectory, Program.DataBackupDirectory);
        if (snapshot.RestorePending())
        {
            Log.Warning("Restored the pre-migration databases after an interrupted migration");
        }

        List<string> migrationsToApply = [];
        List<string> migrationsToSkip = [];

        /*
            determine which migrations need to be applied

            for the time being, we'll rely on each of the migrations to determine whether they need to be applied
            this will work until:
              1) there's a migration that isn't idempotent (can't tell whether it needs to be applied on its own), or..
              2) there are > ~20 migrations, making repeated I/O of database files too slow/expensive on low spec hardware

            when the time comes, migration history should be stored within the database files themselves.
        */
        try
        {
            foreach (var migration in Migrations.Keys)
            {
                // warning: performs I/O
                if (!Migrations[migration].NeedsToBeApplied())
                {
                    Log.Debug("Migration {Name} does not need to be applied", migration);
                    migrationsToSkip.Add(migration);
                }
                else
                {
                    Log.Debug("Migration {Name} needs to be applied", migration);
                    migrationsToApply.Add(migration);
                }
            }
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Failed to disposition migrations: {Message}", ex.Message);
            throw;
        }

        Log.Debug("Migrations: {@Migrations}", new { migrationsToApply, migrationsToSkip });

        if (migrationsToApply.Count == 0)
        {
            Log.Information("Databases are up to date!");
            return;
        }

        /*
            MIGRATION TIME!
            ---------------------------------------------------------------------------------------------------------------------------------------------------
        */
        Log.Warning("{Count} outstanding database migration(s) to apply. This operation must be completed before the application can start.", migrationsToApply.Count());

        var migrationId = snapshot.Begin();
        Log.Warning("Pre-migration backup ID: {MigrationId}", migrationId);

        // we know which migrations to apply, and we've backed all of the databases up. let's go!
        try
        {
            Log.Warning("Beginning migration(s)");
            Log.Warning("This may take some time. Avoid stopping the application before the process is complete. If the process is interrupted it may be necessary to manually revert to backups.");

            var overallSw = new Stopwatch();
            overallSw.Start();

            var current = 0;
            var total = migrationsToApply.Count();

            var currentSw = new Stopwatch();

            foreach (var migration in migrationsToApply)
            {
                current++;
                currentSw.Restart();

                Log.Warning("Applying migration {Name} ({Current} of {Total})", migration, current, total);

                try
                {
                    Migrations[migration].Apply();

                    Log.Information("Migration {Name} was applied successfully (elapsed: {Duration}ms)", migration, currentSw.ElapsedMilliseconds);
                }
                catch (Exception ex)
                {
                    Log.Fatal(ex, "Failed to apply migration {Name}: {Message}", migration, ex.Message);
                    throw;
                }
            }

            snapshot.Complete();
            Log.Information("{Count} migration(s) applied successfully (elapsed: {Duration}ms)", total, overallSw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Failed to apply one or more migration(s): {Message}", ex.Message);

            try
            {
                Log.Information("Attempting to restore databases from backups...");

                snapshot.RestorePending();
                Log.Information("Databases restored successfully");
            }
            catch (Exception restoreEx)
            {
                Log.Fatal(restoreEx, "Failed to restore one or more databases from backup: {Message}", restoreEx.Message);
                Log.Fatal($"Keep backup set {migrationId} and migration.pending together. Check docs/migrations.md before restarting.");
            }

            throw new SlskdException("Failed to apply one or more database migrations. See inner Exception for details.", ex);
        }

        Log.Information("Migration(s) complete!");
    }
}
