// <copyright file="MigrationSnapshot.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd;

using System;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;

/// <summary>
///     Checkpoints the existing databases before a startup migration. Keep the
///     marker until every migration or every restore has committed.
/// </summary>
internal sealed class MigrationSnapshot(string dataDirectory, string backupDirectory)
{
    private readonly string pending = Path.Combine(backupDirectory, "migration.pending");

    internal string Begin()
    {
        var id = Guid.NewGuid().ToString("N");
        var names = Database.List.Select(db => db.Name).Where(name => File.Exists(Live(name))).ToArray();
        foreach (var name in names)
        {
            Copy(Live(name), Backup(name, id));
        }

        // A partial set must never become eligible for automatic restoration.
        var temp = Path.Combine(backupDirectory, $"{id}.tmp");
        try
        {
            File.WriteAllLines(temp, [id, .. names]);
            File.Move(temp, pending);
        }
        finally
        {
            File.Delete(temp);
        }

        return id;
    }

    internal void Complete() => File.Delete(pending);

    internal bool RestorePending()
    {
        if (!File.Exists(pending))
        {
            return false;
        }

        var lines = File.ReadAllLines(pending);
        if (lines.Length == 0 || !Guid.TryParseExact(lines[0], "N", out _) ||
            lines.Skip(1).Any(name => !Database.List.Any(db => db.Name == name)))
        {
            throw new InvalidDataException("Invalid pending database migration. Check the backup directory.");
        }

        // Replaying the whole set is safe even after a process exit between restores.
        foreach (var name in lines.Skip(1))
        {
            Copy(Backup(name, lines[0]), Live(name));
        }

        Complete();
        return true;
    }

    private string Live(string name) => Path.Combine(dataDirectory, $"{name}.db");

    private string Backup(string name, string id) => Path.Combine(backupDirectory, $"{name}.pre-migration-backup.{id}.db");

    private static void Copy(string source, string destination)
    {
        // Include committed WAL pages. SQLite rolls back an incomplete destination write.
        using var input = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = source,
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false,
        }.ToString());
        input.Open();
        using var output = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = destination,
            Pooling = false,
        }.ToString());
        output.Open();
        input.BackupDatabase(output);
    }
}
