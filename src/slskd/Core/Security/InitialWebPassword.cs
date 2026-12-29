// <copyright file="InitialWebPassword.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Core.Security;

using System;
using System.IO;
using System.Security.Cryptography;
using Serilog;

/// <summary>Keep the bootstrap password out of the options tree, diagnostics and logs.</summary>
public sealed class InitialWebPassword
{
    private readonly string? generated;

    public InitialWebPassword(string dataDirectory, Options.WebOptions.WebAuthenticationOptions auth)
    {
        if (auth.Disabled || !NeedsPassword(auth.Password)) return;

        var directory = Path.Combine(dataDirectory, "security");
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "initial-web-password.txt");
        var temporary = Path.Combine(directory, Path.GetRandomFileName());
        var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write, Share = FileShare.None };
        if (!OperatingSystem.IsWindows())
        {
            options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
        }

        generated = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
        using (var stream = new FileStream(temporary, options))
        {
            using var writer = new StreamWriter(stream);
            writer.WriteLine(generated);
        }

        try
        {
            // Never read an existing file as a credential or follow an existing file link.
            File.Move(temporary, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }

        Log.Warning("Set SLSKD_PASSWORD or web.authentication.password. A temporary Web UI password for this run is in {Path}", path);
    }

    public string? Resolve(string? configured) => NeedsPassword(configured) ? generated : configured!.Trim();

    private static bool NeedsPassword(string? password) =>
        string.IsNullOrWhiteSpace(password) || string.Equals(password.Trim(), Program.AppName, StringComparison.OrdinalIgnoreCase);
}
