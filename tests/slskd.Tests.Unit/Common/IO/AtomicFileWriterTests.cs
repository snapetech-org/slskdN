// <copyright file="AtomicFileWriterTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Common.IO;

using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using slskd.Common.IO;
using Xunit;

public sealed class AtomicFileWriterTests : IDisposable
{
    private readonly string _tempDir;

    public AtomicFileWriterTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"slskdn-atomic-file-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    [Fact]
    public async Task WindowsPrivateState_DoesNotInheritSharedParentAndKeepsLiveConfigurationGrants()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        using var identity = WindowsIdentity.GetCurrent();
        var users = new SecurityIdentifier(WellKnownSidType.BuiltinUsersSid, null);
        var parent = new DirectoryInfo(_tempDir);
        var shared = parent.GetAccessControl();
        shared.AddAccessRule(new FileSystemAccessRule(
            users, FileSystemRights.Read, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
            PropagationFlags.InheritOnly, AccessControlType.Allow));
        parent.SetAccessControl(shared);
        var before = parent.GetAccessControl().GetSecurityDescriptorSddlForm(AccessControlSections.Access);

        var folder = new DirectoryInfo(Path.Combine(_tempDir, "state"));
        PrivateState.CreateDirectory(folder.FullName);
        var config = new FileInfo(Path.Combine(_tempDir, "config.yml"));
        AtomicFileWriter.WriteNewBytes(config.FullName, "old"u8.ToArray(), PrivateState.OwnerFile);
        var backup = new FileInfo(config.FullName + ".bak");
        await AtomicFileWriter.WriteAllTextAsync(backup.FullName, "old", unixFileMode: PrivateState.OwnerFile);

        foreach (var acl in new FileSystemSecurity[] { folder.GetAccessControl(), config.GetAccessControl(), backup.GetAccessControl() })
        {
            Assert.True(acl.AreAccessRulesProtected);
            var rule = Assert.Single(acl.GetAccessRules(true, true, typeof(SecurityIdentifier)).Cast<FileSystemAccessRule>());
            Assert.Equal(identity.User, rule.IdentityReference);
            Assert.Equal(AccessControlType.Allow, rule.AccessControlType);
        }

        var custom = config.GetAccessControl();
        custom.AddAccessRule(new FileSystemAccessRule(users, FileSystemRights.Read, AccessControlType.Allow));
        config.SetAccessControl(custom);
        AtomicFileWriter.ReplaceConfiguration(config.FullName, "new");
        Assert.Equal("new", File.ReadAllText(config.FullName));
        Assert.Contains(config.GetAccessControl().GetAccessRules(true, true, typeof(SecurityIdentifier))
            .Cast<FileSystemAccessRule>(), rule => rule.IdentityReference.Equals(users));
        Assert.Equal(before, parent.GetAccessControl().GetSecurityDescriptorSddlForm(AccessControlSections.Access));
    }

    [Fact]
    public void ReplaceConfiguration_LeavesExistingUnixGrantsIntact()
    {
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var path = Path.Combine(_tempDir, "config.yml");
        File.WriteAllText(path, "old");
        var mode = PrivateState.OwnerFile | UnixFileMode.GroupRead;
        File.SetUnixFileMode(path, mode);
        AtomicFileWriter.ReplaceConfiguration(path, "new");
        Assert.Equal(mode, File.GetUnixFileMode(path));
        Assert.Equal("new", File.ReadAllText(path));
    }

    [Fact]
    public void WriteAllText_ReplacesExistingFileWithoutTempResidue()
    {
        var path = Path.Combine(_tempDir, "state.json");
        File.WriteAllText(path, "old", Encoding.UTF8);

        AtomicFileWriter.WriteAllText(path, "new");

        Assert.Equal("new", File.ReadAllText(path));
        Assert.Empty(Directory.EnumerateFiles(_tempDir, "state.json.*.tmp"));
    }

    [Fact]
    public async Task WriteAllBytesAsync_CreatesDirectoryAndReplacesExistingFileWithoutTempResidue()
    {
        var directory = Path.Combine(_tempDir, "nested");
        var path = Path.Combine(directory, "state.bin");

        await AtomicFileWriter.WriteAllBytesAsync(path, new byte[] { 1, 2, 3 }, CancellationToken.None);
        await AtomicFileWriter.WriteAllBytesAsync(path, new byte[] { 4, 5 }, CancellationToken.None);

        Assert.Equal(new byte[] { 4, 5 }, await File.ReadAllBytesAsync(path));
        Assert.Empty(Directory.EnumerateFiles(directory, "state.bin.*.tmp"));
    }

    [Fact]
    public void WriteAllBytes_AppliesRestrictiveModeWithoutTempResidue()
    {
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var path = Path.Combine(_tempDir, "secret.bin");
        var mode = UnixFileMode.UserRead | UnixFileMode.UserWrite;

        AtomicFileWriter.WriteAllBytes(path, new byte[] { 1, 2, 3 }, mode);

        Assert.Equal(mode, File.GetUnixFileMode(path));
        Assert.Empty(Directory.EnumerateFiles(_tempDir, "secret.bin.*.tmp"));
    }
}
