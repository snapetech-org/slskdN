// <copyright file="AtomicFileWriter.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Common.IO;

using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
///     Writes durable state files through flushed sibling temp files and atomic replacement.
/// </summary>
public static class AtomicFileWriter
{
    private static readonly Encoding Utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    public static void WriteAllText(string path, string contents, UnixFileMode? unixFileMode = null)
    {
        WriteAllBytes(path, Utf8NoBom.GetBytes(contents), unixFileMode);
    }

    public static void WriteAllBytes(string path, byte[] contents, UnixFileMode? unixFileMode = null)
        => WriteBytes(path, contents, unixFileMode, overwrite: true);

    public static void WriteNewBytes(string path, byte[] contents, UnixFileMode? unixFileMode = null)
        => WriteBytes(path, contents, unixFileMode, overwrite: false);

    internal static void ReplaceConfiguration(string path, string contents)
    {
        var mode = OperatingSystem.IsWindows() ? PrivateState.OwnerFile : File.GetUnixFileMode(path);
        WriteBytes(path, Utf8NoBom.GetBytes(contents), mode, overwrite: true, preserveWindowsAcl: true);
    }

    private static void WriteBytes(string path, byte[] contents, UnixFileMode? unixFileMode, bool overwrite, bool preserveWindowsAcl = false)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(contents);

        var tempPath = CreateTempPath(path);

        try
        {
            EnsureDirectory(path);

            using (var stream = CreateTempFile(tempPath, unixFileMode, useAsync: false))
            {
                stream.Write(contents, 0, contents.Length);
                stream.Flush(flushToDisk: true);
            }

            SetUnixFileModeIfNeeded(tempPath, unixFileMode);
            if (preserveWindowsAcl && OperatingSystem.IsWindows())
            {
                // Retain operator grants on the live config only. Never copy
                // permissive legacy ACLs onto a backup or temporary password.
                File.Replace(tempPath, path, destinationBackupFileName: null);
            }
            else
            {
                File.Move(tempPath, path, overwrite);
            }
        }
        catch
        {
            TryDeleteTempFile(tempPath);
            throw;
        }
    }

    public static Task WriteAllTextAsync(
        string path,
        string contents,
        CancellationToken cancellationToken = default,
        UnixFileMode? unixFileMode = null)
    {
        return WriteAllBytesAsync(path, Utf8NoBom.GetBytes(contents), cancellationToken, unixFileMode);
    }

    public static async Task WriteAllBytesAsync(
        string path,
        byte[] contents,
        CancellationToken cancellationToken = default,
        UnixFileMode? unixFileMode = null)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(contents);

        var tempPath = CreateTempPath(path);

        try
        {
            EnsureDirectory(path);

            await using (var stream = CreateTempFile(tempPath, unixFileMode, useAsync: true))
            {
                await stream.WriteAsync(contents, cancellationToken).ConfigureAwait(false);
                await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
                stream.Flush(flushToDisk: true);
            }

            SetUnixFileModeIfNeeded(tempPath, unixFileMode);
            File.Move(tempPath, path, overwrite: true);
        }
        catch
        {
            TryDeleteTempFile(tempPath);
            throw;
        }
    }

    private static string CreateTempPath(string path)
    {
        return $"{path}.{Guid.NewGuid():N}.tmp";
    }

    private static FileStream CreateTempFile(string tempPath, UnixFileMode? unixFileMode, bool useAsync)
    {
        var options = new FileStreamOptions
        {
            Access = FileAccess.Write,
            Mode = FileMode.CreateNew,
            Options = useAsync ? FileOptions.Asynchronous : FileOptions.None,
            Share = FileShare.None,
        };

        if (OperatingSystem.IsWindows() && unixFileMode == PrivateState.OwnerFile)
        {
            return PrivateState.CreateWindowsFile(tempPath, options.Options);
        }

        if (unixFileMode.HasValue && !OperatingSystem.IsWindows())
        {
            options.UnixCreateMode = unixFileMode.Value;
        }

        return new FileStream(tempPath, options);
    }

    private static void EnsureDirectory(string path)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    private static void SetUnixFileModeIfNeeded(string tempPath, UnixFileMode? unixFileMode)
    {
        if (unixFileMode.HasValue && !OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(tempPath, unixFileMode.Value);
        }
    }

    private static void TryDeleteTempFile(string tempPath)
    {
        try
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
        catch
        {
            // best-effort cleanup; preserve the original failure.
        }
    }
}
