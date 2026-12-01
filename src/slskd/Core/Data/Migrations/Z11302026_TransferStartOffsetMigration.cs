// <copyright file="Z11302026_TransferStartOffsetMigration.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Migrations;

using System;
using System.Linq;
using Microsoft.Data.Sqlite;
using Serilog;

/// <summary>
///     Adds the resume offset to transfer databases imported from upstream.
/// </summary>
public sealed class Z11302026_TransferStartOffsetMigration(ConnectionStringDictionary connectionStrings) : IMigration
{
    private string ConnectionString { get; } = connectionStrings[Database.Transfers];

    public bool NeedsToBeApplied()
    {
        var schema = SchemaInspector.GetDatabaseSchema(ConnectionString);
        return schema.TryGetValue("Transfers", out var columns) &&
            !columns.Any(column => column.Name.Equals("StartOffset", StringComparison.OrdinalIgnoreCase));
    }

    public void Apply()
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        using var command = new SqliteCommand("PRAGMA table_info(Transfers)", connection, transaction);
        var foundTable = false;

        using (var columns = command.ExecuteReader())
        {
            while (columns.Read())
            {
                foundTable = true;
                if (columns.GetString(1).Equals("StartOffset", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }
        }

        if (!foundTable)
        {
            return;
        }

        command.CommandText = "ALTER TABLE Transfers ADD COLUMN StartOffset INTEGER NOT NULL DEFAULT 0";
        command.ExecuteNonQuery();
        transaction.Commit();
        Log.ForContext<Z11302026_TransferStartOffsetMigration>().Information("> Added StartOffset to the transfers database");
    }
}
