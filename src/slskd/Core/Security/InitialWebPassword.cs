// <copyright file="InitialWebPassword.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Core.Security;

using System;
using System.IO;
using System.Security.Cryptography;
using Serilog;
using slskd.Common.IO;

/// <summary>Keep the bootstrap password out of the options tree, diagnostics and logs.</summary>
public sealed class InitialWebPassword
{
    private readonly string? generated;

    public InitialWebPassword(string dataDirectory, Options.WebOptions.WebAuthenticationOptions auth)
    {
        if (auth.Disabled || !NeedsPassword(auth.Password))
        {
            RetireStaleGeneratedPassword(dataDirectory);
            return;
        }

        var directory = Path.Combine(dataDirectory, "security");
        PrivateState.CreateDirectory(directory);
        var path = Path.Combine(directory, "initial-web-password.txt");
        generated = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
        AtomicFileWriter.WriteAllText(path, generated + Environment.NewLine, PrivateState.OwnerFile);

        Log.Warning("Set SLSKD_PASSWORD or web.authentication.password. A temporary Web UI password for this run is in {Path}", path);
    }

    public string? Resolve(string? configured) => NeedsPassword(configured) ? generated : configured!.Trim();

    private static bool NeedsPassword(string? password) =>
        string.IsNullOrWhiteSpace(password) || string.Equals(password.Trim(), Program.AppName, StringComparison.OrdinalIgnoreCase);

    private static void RetireStaleGeneratedPassword(string dataDirectory)
    {
        if (string.IsNullOrWhiteSpace(dataDirectory)) return;

        var path = Path.Combine(dataDirectory, "security", "initial-web-password.txt");
        try
        {
            var file = new FileInfo(path);
            if (!file.Exists || file.LinkTarget is not null || (file.Attributes & FileAttributes.ReparsePoint) != 0)
            {
                return;
            }

            var contents = File.ReadAllText(path);
            var value = contents.EndsWith("\r\n", StringComparison.Ordinal)
                ? contents[..^2]
                : contents.EndsWith('\n')
                    ? contents[..^1]
                    : null;
            if (!IsGeneratedPassword(value)) return;

            File.Delete(path);
        }
        catch (FileNotFoundException)
        {
            // The file can disappear while configuration is being replaced.
        }
        catch (DirectoryNotFoundException)
        {
            // A first run with a persistent password may not have a security directory.
        }
        catch (IOException exception)
        {
            Log.Warning(exception, "Could not retire stale temporary Web UI password file {Path}", path);
        }
        catch (UnauthorizedAccessException exception)
        {
            Log.Warning(exception, "Could not retire stale temporary Web UI password file {Path}", path);
        }
    }

    private static bool IsGeneratedPassword(string? value)
    {
        if (value is null || value.Length != 48) return false;

        foreach (var character in value)
        {
            if (!((character >= '0' && character <= '9') || (character >= 'A' && character <= 'F')))
            {
                return false;
            }
        }

        return true;
    }
}
