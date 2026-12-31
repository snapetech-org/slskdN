// <copyright file="MigrationSnapshotTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Transfers;

using System;
using System.IO;
using Microsoft.Data.Sqlite;
using Xunit;

public sealed class MigrationSnapshotTests : IDisposable
{
    private readonly string root = Directory.CreateTempSubdirectory().FullName;

    [Fact]
    public void InterruptedRestoreReplaysCommittedWalAndSkipsAbsentDatabases()
    {
        var snapshot = new MigrationSnapshot(root, root);
        using var search = Open("search");
        using var transfers = Open("transfers");
        foreach (var db in new[] { search, transfers })
        {
            Execute(db, "PRAGMA journal_mode=WAL; CREATE TABLE History (Bytes INTEGER); INSERT INTO History VALUES (512);");
        }

        var id = snapshot.Begin();
        Execute(search, "DELETE FROM History");
        Execute(transfers, "DELETE FROM History");
        var backup = Path.Combine(root, $"transfers.pre-migration-backup.{id}.db");
        File.Move(backup, backup + ".offline");

        Assert.Throws<SqliteException>(() => snapshot.RestorePending());
        Assert.Equal(512L, Execute(search, "SELECT Bytes FROM History"));
        Execute(search, "DELETE FROM History");
        File.Move(backup + ".offline", backup);

        Assert.True(new MigrationSnapshot(root, root).RestorePending());
        Assert.Equal(512L, Execute(search, "SELECT Bytes FROM History"));
        Assert.Equal(512L, Execute(transfers, "SELECT Bytes FROM History"));
        Assert.False(File.Exists(Path.Combine(root, "events.db")));
        Assert.False(snapshot.RestorePending());
        Assert.NotEqual(id, snapshot.Begin());
        snapshot.Complete();
        Assert.False(snapshot.RestorePending());
    }

    [Fact]
    public void UnknownNamesCannotSelectAnArbitraryRestoreTarget()
    {
        File.WriteAllLines(Path.Combine(root, "migration.pending"), [Guid.NewGuid().ToString("N"), "../other"]);
        Assert.Throws<InvalidDataException>(() => new MigrationSnapshot(root, root).RestorePending());
    }

    public void Dispose() => Directory.Delete(root, recursive: true);

    private static object? Execute(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return command.ExecuteScalar();
    }

    private SqliteConnection Open(string name)
    {
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(root, $"{name}.db"),
            Pooling = false,
        }.ToString());
        connection.Open();
        return connection;
    }
}
