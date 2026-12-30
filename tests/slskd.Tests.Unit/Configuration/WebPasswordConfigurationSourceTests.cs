// <copyright file="WebPasswordConfigurationSourceTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Configuration;

using System;
using System.IO;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using slskd.Bootstrap;
using slskd.Configuration;
using slskd.Core.Security;
using Options = slskd.Options;
using Xunit;

public sealed class WebPasswordConfigurationSourceTests
{
    private const string Prefix = "SLSKDN_WEB_PASSWORD_SOURCE_TEST_";

    [Fact]
    public void Describe_YamlOverridesEnvironment_AndLegacyValueFallsBackToBootstrap()
    {
        const string environmentPassword = "environment-secret-for-test";
        const string yaml = "web:\n  authentication:\n    password: slskd\n";
        var environmentName = Prefix + "PASSWORD";
        var previousEnvironmentValue = Environment.GetEnvironmentVariable(environmentName);
        var directory = Directory.CreateTempSubdirectory("slskdn-password-source-");

        try
        {
            Environment.SetEnvironmentVariable(environmentName, environmentPassword);
            var (configuration, fileProvider) = BuildConfiguration(directory, yaml);
            try
            {
                var options = new Options();
                configuration.GetSection(slskd.Program.AppName).Bind(options, bind => bind.BindNonPublicProperties = true);
                var source = WebPasswordConfigurationSource.Describe(configuration, slskd.Program.AppName);

                Assert.Equal("slskd", configuration[$"{slskd.Program.AppName}:web:authentication:password"]);
                Assert.Equal("YAML file", source.EffectiveSource);
                Assert.Equal(new[] { "environment variable", "YAML file" }, source.ConfiguredSources);
                Assert.True(source.HasMultipleSources);
                Assert.DoesNotContain(environmentPassword, string.Join(" ", source.ConfiguredSources));

                var bootstrap = new InitialWebPassword(directory.FullName, options.Web.Authentication);
                var effectivePassword = bootstrap.Resolve(options.Web.Authentication.Password);
                Assert.NotNull(effectivePassword);
                Assert.NotEqual(environmentPassword, effectivePassword);
                Assert.Equal(
                    effectivePassword,
                    File.ReadAllText(Path.Combine(directory.FullName, "security", "initial-web-password.txt")).Trim());
            }
            finally
            {
                (configuration as IDisposable)?.Dispose();
                fileProvider.Dispose();
            }
        }
        finally
        {
            Environment.SetEnvironmentVariable(environmentName, previousEnvironmentValue);
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void Describe_CommandLineOverridesYaml_WithoutReturningAnyPassword()
    {
        const string yaml = "web:\n  authentication:\n    password: yaml-secret-for-test\n";
        const string commandLinePassword = "command-line-secret-for-test";
        var directory = Directory.CreateTempSubdirectory("slskdn-password-source-");

        try
        {
            var (configuration, fileProvider) = BuildConfiguration(
                directory,
                yaml,
                "slskdn --password " + commandLinePassword);
            try
            {
                var source = WebPasswordConfigurationSource.Describe(configuration, slskd.Program.AppName);

                Assert.Equal(commandLinePassword, configuration[$"{slskd.Program.AppName}:web:authentication:password"]);
                Assert.Equal("command line", source.EffectiveSource);
                Assert.Equal(new[] { "YAML file", "command line" }, source.ConfiguredSources);
                Assert.True(source.HasMultipleSources);
                var sourceDescription = string.Join(" ", source.ConfiguredSources) + " " + source.EffectiveSource;
                Assert.DoesNotContain(commandLinePassword, sourceDescription);
                Assert.DoesNotContain("yaml-secret-for-test", sourceDescription);
            }
            finally
            {
                (configuration as IDisposable)?.Dispose();
                fileProvider.Dispose();
            }
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [Fact]
    public void Describe_EmptyEnvironmentAndYamlValuesFallBackToTemporaryBootstrap()
    {
        var environmentName = Prefix + "PASSWORD";
        var previousEnvironmentValue = Environment.GetEnvironmentVariable(environmentName);
        var directory = Directory.CreateTempSubdirectory("slskdn-password-source-empty-");

        try
        {
            Environment.SetEnvironmentVariable(environmentName, string.Empty);
            var (configuration, fileProvider) = BuildConfiguration(
                directory,
                "web:\n  authentication:\n    password: \"\"\n");
            try
            {
                var options = new Options();
                configuration.GetSection(slskd.Program.AppName).Bind(options, bind => bind.BindNonPublicProperties = true);
                var source = WebPasswordConfigurationSource.Describe(configuration, slskd.Program.AppName);
                var bootstrap = new InitialWebPassword(directory.FullName, options.Web.Authentication);
                var effectivePassword = bootstrap.Resolve(options.Web.Authentication.Password);

                Assert.True(string.IsNullOrWhiteSpace(configuration[$"{slskd.Program.AppName}:web:authentication:password"]));
                Assert.Equal("temporary bootstrap", source.EffectiveSource);
                Assert.Empty(source.ConfiguredSources);
                Assert.False(source.HasMultipleSources);
                Assert.NotNull(effectivePassword);
                Assert.Matches("^[0-9A-F]{48}$", effectivePassword);
                Assert.Equal(
                    effectivePassword,
                    File.ReadAllText(Path.Combine(directory.FullName, "security", "initial-web-password.txt")).Trim());
            }
            finally
            {
                (configuration as IDisposable)?.Dispose();
                fileProvider.Dispose();
            }
        }
        finally
        {
            Environment.SetEnvironmentVariable(environmentName, previousEnvironmentValue);
            directory.Delete(recursive: true);
        }
    }

    private static (IConfigurationRoot Configuration, PhysicalFileProvider FileProvider) BuildConfiguration(
        DirectoryInfo directory,
        string yaml,
        string? commandLine = null)
    {
        File.WriteAllText(Path.Combine(directory.FullName, "slskd.yml"), yaml);
        var fileProvider = new PhysicalFileProvider(directory.FullName);
        var builder = new ConfigurationBuilder()
            .AddEnvironmentVariables(typeof(Options), Prefix)
            .AddYamlFile("slskd.yml", typeof(Options), optional: false, provider: fileProvider);
        if (commandLine is not null)
        {
            builder.AddCommandLine(typeof(Options), commandLine: commandLine);
        }

        return (builder.Build(), fileProvider);
    }
}
