// <copyright file="TransferStartOffsetMigrationTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Transfers;

using System;
using System.IO;
using Microsoft.Data.Sqlite;
using slskd.Migrations;
using Xunit;

public sealed class TransferStartOffsetMigrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Apply_PreservesImportedHistoryAndAnyExistingOffsets(bool alreadyHasOffset)
    {
        var path = Path.Combine(Path.GetTempPath(), $"slskdn-transfer-offset-{Guid.NewGuid():N}.db");
        var connectionString = new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString();

        try
        {
            using var connection = new SqliteConnection(connectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = """
                CREATE TABLE Transfers (Id TEXT PRIMARY KEY, State INTEGER, StateDescription TEXT, BytesTransferred INTEGER);
                INSERT INTO Transfers VALUES ('download', 1, 'Succeeded', 512);
                """;
            command.ExecuteNonQuery();

            if (alreadyHasOffset)
            {
                command.CommandText = "ALTER TABLE Transfers ADD COLUMN StartOffset INTEGER NOT NULL DEFAULT 0; UPDATE Transfers SET StartOffset = 128;";
                command.ExecuteNonQuery();
            }

            var migration = new Z11302026_TransferStartOffsetMigration(new ConnectionStringDictionary(new()
            {
                [Database.Transfers] = connectionString,
            }));

            Assert.Equal(!alreadyHasOffset, migration.NeedsToBeApplied());
            migration.Apply();
            migration.Apply();
            Assert.False(migration.NeedsToBeApplied());

            command.CommandText = "SELECT StateDescription, BytesTransferred, StartOffset FROM Transfers WHERE Id = 'download'";
            using var row = command.ExecuteReader();
            Assert.True(row.Read());
            Assert.Equal("Succeeded", row.GetString(0));
            Assert.Equal(512L, row.GetInt64(1));
            Assert.Equal(alreadyHasOffset ? 128L : 0L, row.GetInt64(2));
        }
        finally
        {
            System.IO.File.Delete(path);
        }
    }
}
