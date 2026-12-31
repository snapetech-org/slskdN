// <copyright file="StorageReview.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Core.API;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Microsoft.Win32.SafeHandles;
using slskd.Common.Security;
using slskd.Shares;

/// <summary>Non-mutating review of configured roots. Never serialize paths or aliases.</summary>
internal static class StorageReview
{
    internal sealed record Entry(string Setting, string Access, string[] Conflicts, bool Incomplete);

    private sealed record Root(string Setting, string Path, string Access, string? Backing);

    internal static Entry[] Inspect(Options startup, Options current)
    {
        var mounts = Mounts();
        var outputs = new List<Root>
        {
            InspectRoot("directories.downloads", startup.Directories.Downloads, mounts),
            InspectRoot("directories.incomplete", startup.Directories.Incomplete, mounts),
        };
        outputs.AddRange(current.Destinations.Folders.Select((folder, i) =>
            InspectRoot($"destinations.folders[{i}]", folder.Path, mounts)));

        var shares = InspectShares(current.Shares.Directories, mounts);

        Entry Compare(Root root, IEnumerable<Root> others) => new(
            root.Setting,
            root.Access,
            others.Where(other => Overlaps(root.Path, other.Path) || Overlaps(root.Backing, other.Backing))
                .Select(other => other.Setting).ToArray(),
            Unresolved(root) || others.Any(Unresolved));

        return shares.Select(s => Compare(s, outputs)).Concat(outputs.Select(o => Compare(o, shares))).ToArray();
    }

    private static Root[] InspectShares(IEnumerable<string> directories, Mount[] mounts) =>
        directories
            .Select((value, i) => (Share: new Share(value), Index: i))
            .Where(item => !item.Share.IsExcluded)
            .Select(item => InspectRoot($"shares.directories[{item.Index}]", item.Share.LocalPath, mounts))
            .ToArray();

    internal static bool AllowsRepair(string directory, IEnumerable<string> shares)
    {
        var mounts = Mounts();
        var target = InspectRoot("repair", directory, mounts);
        if (string.IsNullOrEmpty(target.Path) || !Directory.Exists(target.Path) ||
            ((OperatingSystem.IsLinux() || OperatingSystem.IsMacOS() || OperatingSystem.IsWindows()) &&
             (Unresolved(target) || target.Access != "readWrite")))
        {
            return false;
        }

        return InspectShares(shares, mounts).All(share =>
            !string.IsNullOrEmpty(share.Path) &&
            (!OperatingSystem.IsLinux() || share.Backing != null) &&
            !Overlaps(target.Path, share.Path) && !Overlaps(target.Backing, share.Backing));
    }

    private static bool Unresolved(Root root) =>
        root.Access == "unknown" || (OperatingSystem.IsLinux() && root.Backing == null);

    private static bool Overlaps(string? a, string? b)
    {
        if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
        {
            return false;
        }

        var comparison = OperatingSystem.IsLinux() ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        return a.Equals(b, comparison)
            || a.StartsWith(Path.EndsInDirectorySeparator(b) ? b : b + Path.DirectorySeparatorChar, comparison)
            || b.StartsWith(Path.EndsInDirectorySeparator(a) ? a : a + Path.DirectorySeparatorChar, comparison);
    }

    private static Root InspectRoot(string setting, string value, Mount[] mounts)
    {
        try
        {
            if (Path.IsPathFullyQualified(value))
            {
                var path = Path.TrimEndingDirectorySeparator(PathGuard.ResolveExistingPathComponents(value));
                var mount = mounts.FirstOrDefault(m => m.Contains(path));
                var backing = mount == null
                    ? null
                    : mount.Device + ":" + Path.GetFullPath(Path.Combine(mount.Root, Path.GetRelativePath(mount.Target, path)));
                return new Root(setting, path, Access(path), backing);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            // Do not leak a failing path to the browser.
        }

        return new Root(setting, string.Empty, "unknown", null);
    }

    // Compare bind-mounted subtrees by device and filesystem-relative path too.
    private sealed record Mount(string Device, string Root, string Target)
    {
        internal bool Contains(string path) =>
            Target == "/" || path == Target || path.StartsWith(Target + "/", StringComparison.Ordinal);
    }

    private static Mount[] Mounts()
    {
        if (!OperatingSystem.IsLinux())
        {
            return [];
        }

        static string Decode(string field) => Regex.Replace(field, @"\\([0-7]{3})",
            m => ((char)Convert.ToInt32(m.Groups[1].Value, 8)).ToString());

        try
        {
            return File.ReadLines("/proc/self/mountinfo")
                .Select(line => line.Split(' ', 6))
                .Where(fields => fields.Length == 6)
                .Select(fields => new Mount(fields[2], Decode(fields[3]), Decode(fields[4])))
                .OrderByDescending(m => m.Target.Length)
                .ToArray();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    private static string Access(string path)
    {
        if (!Directory.Exists(path))
        {
            return "unknown";
        }

        if (OperatingSystem.IsWindows())
        {
            return WindowsAccess(path);
        }

        if (!OperatingSystem.IsLinux() && !OperatingSystem.IsMacOS())
        {
            return "unknown";
        }

        const int read = 4, write = 2, traverse = 1;
        if (NativeMethods.CheckAccess(path, read | traverse) != 0)
        {
            return "unknown";
        }

        if (NativeMethods.CheckAccess(path, write | traverse) == 0)
        {
            return "readWrite";
        }

        // EROFS and EACCES both deny directory writes. Neither proves that
        // every existing file is immutable.
        return Marshal.GetLastPInvokeError() switch
        {
            30 => "readOnly",
            1 or 13 => "writeDenied",
            _ => "unknown",
        };
    }

    private static string WindowsAccess(string path)
    {
        // Ask the filesystem for directory rights. Never create a probe file or infer
        // effective permissions from the read-only attribute or an individual ACL.
        const uint listDirectory = 1, addFile = 2, addSubdirectory = 4;
        const uint openExisting = 3, backupSemantics = 0x02000000;
        const FileShare share = FileShare.ReadWrite | FileShare.Delete;
        using var read = NativeMethods.OpenDirectory(path, listDirectory, share, IntPtr.Zero, openExisting, backupSemantics, IntPtr.Zero);
        if (read.IsInvalid)
        {
            return "unknown";
        }

        using var write = NativeMethods.OpenDirectory(path, addFile | addSubdirectory, share, IntPtr.Zero, openExisting, backupSemantics, IntPtr.Zero);
        if (!write.IsInvalid)
        {
            return "readWrite";
        }

        return Marshal.GetLastPInvokeError() switch
        {
            5 => "writeDenied",
            19 => "readOnly",
            _ => "unknown",
        };
    }

    private static class NativeMethods
    {
        [DllImport("kernel32.dll", EntryPoint = "CreateFileW", ExactSpelling = true, CharSet = CharSet.Unicode, SetLastError = true)]
        internal static extern SafeFileHandle OpenDirectory(
            string path, uint access, FileShare share, IntPtr security, uint disposition, uint flags, IntPtr template);

        [DllImport("libc", EntryPoint = "access", SetLastError = true)]
        internal static extern int CheckAccess([MarshalAs(UnmanagedType.LPUTF8Str)] string path, int mode);
    }
}
