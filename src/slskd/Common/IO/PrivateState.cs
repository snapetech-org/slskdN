// <copyright file="PrivateState.cs" company="slskd Team">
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

namespace slskd.Common.IO;

using System;
using System.IO;
using System.Runtime.Versioning;
using System.Security.AccessControl;
using System.Security.Principal;

internal static class PrivateState
{
    internal const UnixFileMode OwnerFile = UnixFileMode.UserRead | UnixFileMode.UserWrite;

    // Supply permissions at creation. A shared parent must not expose even a
    // short-lived plaintext credential. Existing directories are left alone.
    internal static void CreateDirectory(string path)
    {
        if (!OperatingSystem.IsWindows())
        {
            Directory.CreateDirectory(path, OwnerFile | UnixFileMode.UserExecute);
            return;
        }

        if (Directory.Exists(path))
        {
            return;
        }

        var security = new DirectorySecurity();
        RestrictToAccount(security, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit);
        var directory = new DirectoryInfo(path);
        directory.Create(security);
        VerifyProtection(directory.GetAccessControl(AccessControlSections.Access));
    }

    [SupportedOSPlatform("windows")]
    internal static FileStream CreateWindowsFile(string path, FileOptions options)
    {
        var security = new FileSecurity();
        RestrictToAccount(security, InheritanceFlags.None);
        var stream = new FileInfo(path).Create(
            FileMode.CreateNew, FileSystemRights.Write | FileSystemRights.ReadPermissions,
            FileShare.None, 4096, options, security);
        try
        {
            // Check the open handle before writing to a filesystem that may
            // have accepted the descriptor without enforcing it.
            VerifyProtection(stream.GetAccessControl());
            return stream;
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }

    [SupportedOSPlatform("windows")]
    private static void VerifyProtection(FileSystemSecurity security)
    {
        using var identity = WindowsIdentity.GetCurrent();
        var rules = security.GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier));
        if (!security.AreAccessRulesProtected || rules.Count != 1 ||
            rules[0] is not FileSystemAccessRule rule || rule.AccessControlType != AccessControlType.Allow ||
            !rule.IdentityReference.Equals(identity.User))
        {
            throw new UnauthorizedAccessException("Private state requires a filesystem that enforces Windows account permissions.");
        }
    }

    [SupportedOSPlatform("windows")]
    private static void RestrictToAccount(FileSystemSecurity security, InheritanceFlags inheritance)
    {
        using var identity = WindowsIdentity.GetCurrent();
        var account = identity.User ?? throw new UnauthorizedAccessException("No Windows account for private state.");
        security.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
        security.AddAccessRule(new FileSystemAccessRule(
            account, FileSystemRights.FullControl, inheritance, PropagationFlags.None, AccessControlType.Allow));
    }
}
