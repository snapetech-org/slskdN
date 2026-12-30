// <copyright file="InitialWebPasswordTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Common.Security;

using System;
using System.IO;
using slskd.Core.Security;
using Xunit;
using Auth = slskd.Options.WebOptions.WebAuthenticationOptions;

public class InitialWebPasswordTests
{
    [Fact]
    public void LegacyOrMissingPassword_GeneratesPrivateFreshCredential()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var path = Path.Combine(root.FullName, "security", "initial-web-password.txt");
            var first = new InitialWebPassword(root.FullName, new Auth());
            var value = File.ReadAllText(path).Trim();
            Assert.Matches("^[0-9A-F]{48}$", value);
            Assert.Equal(value, first.Resolve(null));
            Assert.Equal(value, first.Resolve(" slskd "));
            Assert.Equal("custom", first.Resolve("custom"));
            if (!OperatingSystem.IsWindows())
            {
                Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite, File.GetUnixFileMode(path));
            }

            var second = new InitialWebPassword(root.FullName, new Auth { Password = "slskd" });
            Assert.NotEqual(value, second.Resolve("slskd"));
            Assert.Equal(File.ReadAllText(path).Trim(), second.Resolve(""));
        }
        finally
        {
            root.Delete(true);
        }
    }

    [Fact]
    public void Login_UsesExactCredentialsAndRejectsTheSharedDefault()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var options = new OptionsAtStartup();
            var monitor = new Moq.Mock<Microsoft.Extensions.Options.IOptionsMonitor<slskd.Options>>();
            monitor.SetupGet(m => m.CurrentValue).Returns(options);
            var initial = new InitialWebPassword(root.FullName, options.Web.Authentication);
            var service = new SecurityService(initial, new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(new byte[32]),
                options, monitor.Object, new JwtRevocationStore(Path.Combine(root.FullName, "revocations.json")));
            var password = File.ReadAllText(Path.Combine(root.FullName, "security", "initial-web-password.txt")).Trim();
            Assert.False(service.AuthenticateAdminCredentials("slskd", "slskd"));
            Assert.False(service.AuthenticateAdminCredentials("slskd", password + "\0"));
            Assert.True(service.AuthenticateAdminCredentials("slskd", password));
        }
        finally
        {
            root.Delete(true);
        }
    }

    [Fact]
    public void ExplicitPassword_DoesNotGenerateOrFallBackToKnownDefault()
    {
        var instance = new InitialWebPassword(string.Empty, new Auth { Password = "custom" });
        Assert.Equal("custom", instance.Resolve("custom"));
        Assert.Null(instance.Resolve("slskd"));
        Assert.Null(instance.Resolve(" "));
        Assert.Null(new InitialWebPassword(string.Empty, new Auth { Disabled = true }).Resolve(""));
    }

    [Fact]
    public void PersistentPassword_RetiresOnlyRecognizedGeneratedBootstrapFile()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var security = Directory.CreateDirectory(Path.Combine(root.FullName, "security"));
            var path = Path.Combine(security.FullName, "initial-web-password.txt");
            var bootstrap = new InitialWebPassword(root.FullName, new Auth());
            var temporaryPassword = File.ReadAllText(path).Trim();

            var persistent = new InitialWebPassword(root.FullName, new Auth { Password = "persistent-custom-password" });

            Assert.Equal("persistent-custom-password", persistent.Resolve("persistent-custom-password"));
            Assert.Equal(temporaryPassword, bootstrap.Resolve("slskd"));
            Assert.Null(persistent.Resolve("slskd"));
            Assert.False(File.Exists(path));
            Assert.Matches("^[0-9A-F]{48}$", temporaryPassword);
        }
        finally
        {
            root.Delete(true);
        }
    }

    [Fact]
    public void PersistentPassword_PreservesUnrecognizedFile()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var security = Directory.CreateDirectory(Path.Combine(root.FullName, "security"));
            var path = Path.Combine(security.FullName, "initial-web-password.txt");
            File.WriteAllText(path, "operator note\n");

            _ = new InitialWebPassword(root.FullName, new Auth { Password = "persistent-custom-password" });

            Assert.Equal("operator note\n", File.ReadAllText(path));
        }
        finally
        {
            root.Delete(true);
        }
    }

    [Fact]
    public void PersistentPassword_PreservesBootstrapPathSymlink()
    {
        if (OperatingSystem.IsWindows()) return;

        var root = Directory.CreateTempSubdirectory();
        try
        {
            var security = Directory.CreateDirectory(Path.Combine(root.FullName, "security"));
            var outside = Path.Combine(root.FullName, "operator-owned-password.txt");
            var path = Path.Combine(security.FullName, "initial-web-password.txt");
            File.WriteAllText(outside, "operator-owned-content\n");
            File.CreateSymbolicLink(path, outside);

            _ = new InitialWebPassword(root.FullName, new Auth { Password = "persistent-custom-password" });

            Assert.True(File.Exists(path));
            Assert.Equal("operator-owned-content\n", File.ReadAllText(outside));
        }
        finally
        {
            root.Delete(true);
        }
    }
}
