// <copyright file="StartupFileSystemTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Bootstrap;

using System.Security.Cryptography.X509Certificates;
using Serilog;
using slskd.Bootstrap;
using Xunit;

public sealed class StartupFileSystemTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), $"slskdn-startup-files-{Guid.NewGuid():N}");

    public StartupFileSystemTests()
    {
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        Directory.Delete(_tempDir, recursive: true);
    }

    [Fact]
    public void NewStateIsPrivateAndExistingMountsRetainTheirModes()
    {
        if (OperatingSystem.IsWindows())
        {
            return;
        }

        var directories = StartupApplicationDirectoryResolver.Resolve(Path.Combine(_tempDir, "profile"), _tempDir, "fixture");
        StartupApplicationDirectoryResolver.VerifyDefaults(directories);
        const UnixFileMode owner = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute;
        foreach (var path in new[] { directories.AppDirectory, directories.DataDirectory, directories.DataBackupDirectory, directories.ScriptDirectory })
        {
            Assert.Equal(owner, File.GetUnixFileMode(path) & (UnixFileMode)0x1ff);
        }

        const UnixFileMode shared = owner | UnixFileMode.GroupRead | UnixFileMode.GroupExecute;
        File.SetUnixFileMode(directories.AppDirectory, shared);
        File.SetUnixFileMode(directories.DataDirectory, shared);
        File.SetUnixFileMode(directories.DefaultDownloadsDirectory, shared);
        StartupApplicationDirectoryResolver.VerifyDefaults(directories);
        Assert.Equal(shared, File.GetUnixFileMode(directories.AppDirectory));
        Assert.Equal(shared, File.GetUnixFileMode(directories.DataDirectory));
        Assert.Equal(shared, File.GetUnixFileMode(directories.DefaultDownloadsDirectory));
    }

    [Fact]
    public void FirstRun_UsesPrivateModeAndLeavesExistingConfigurationIntact()
    {
        var folder = Directory.CreateDirectory(Path.Combine(_tempDir, "config"));
        var source = Path.Combine(folder.FullName, "fixture.example.yml");
        var file = Path.Combine(_tempDir, "fixture.yml");
        File.WriteAllText(source, "# template");
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(source, UnixFileMode.UserRead | UnixFileMode.OtherRead);
        }

        StartupFileSystem.RecreateConfigurationFileIfMissing(file, "fixture", _tempDir, Log.Logger);
        Assert.Equal("# template", File.ReadAllText(file));
        if (!OperatingSystem.IsWindows())
        {
            Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite, File.GetUnixFileMode(file));
        }

        File.WriteAllText(file, "# existing");
        StartupFileSystem.RecreateConfigurationFileIfMissing(file, "fixture", _tempDir, Log.Logger);
        Assert.Equal("# existing", File.ReadAllText(file));
        Assert.Empty(Directory.EnumerateFiles(_tempDir, "*.tmp"));
    }

    [Fact]
    public void GenerateX509Certificate_WritesLoadableRestrictiveBundleAtomically()
    {
        const string password = "EXAMPLE_CERTIFICATE_PASSWORD";

        var result = StartupFileSystem.GenerateX509Certificate(
            "slskdn-test",
            _tempDir,
            password,
            "certificate.pfx",
            Log.Logger);

        using var certificate = X509CertificateLoader.LoadPkcs12FromFile(
            result.Filename,
            result.Password,
            X509KeyStorageFlags.EphemeralKeySet,
            new Pkcs12LoaderLimits());

        Assert.True(certificate.HasPrivateKey);
        Assert.Empty(Directory.EnumerateFiles(_tempDir, "certificate.pfx.*.tmp"));
        if (!OperatingSystem.IsWindows())
        {
            Assert.Equal(
                UnixFileMode.UserRead | UnixFileMode.UserWrite,
                File.GetUnixFileMode(result.Filename));
        }
    }

    [Theory]
    [InlineData("../outside.pfx")]
    [InlineData("nested/certificate.pfx")]
    [InlineData("nested\\certificate.pfx")]
    public void GenerateX509Certificate_RejectsPathsOutsideApplicationDirectory(string filename)
    {
        Assert.Throws<ArgumentException>(() => StartupFileSystem.GenerateX509Certificate(
            "slskdn-test",
            _tempDir,
            "EXAMPLE_CERTIFICATE_PASSWORD",
            filename,
            Log.Logger));
    }

    [Fact]
    public void GenerateX509Certificate_RejectsRootedOutputPath()
    {
        var rootedPath = Path.Combine(Path.GetTempPath(), "outside-certificate.pfx");

        Assert.Throws<ArgumentException>(() => StartupFileSystem.GenerateX509Certificate(
            "slskdn-test",
            _tempDir,
            "EXAMPLE_CERTIFICATE_PASSWORD",
            rootedPath,
            Log.Logger));
    }
}
