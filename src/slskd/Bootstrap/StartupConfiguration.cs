// <copyright file="StartupConfiguration.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>

namespace slskd.Bootstrap;

using Microsoft.Extensions.Configuration;
using Serilog;
using slskd.Configuration;
using System;
using System.Linq;
using slskd.Validation;

public static class StartupConfiguration
{
    internal static void PrepareDhtBinding(Options options, IConfiguration section)
    {
        // ConfigurationBinder appends array entries. An explicit router list
        // must replace the public seeds, including on a configuration reload.
        if (section.GetSection("DhtRendezvous:BootstrapRouters").GetChildren().Any())
        {
            options.DhtRendezvous.BootstrapRouters = Array.Empty<string>();
        }
    }

    public static IConfigurationRoot? TryLoadAndValidate(
        string environmentVariablePrefix,
        string configurationFile,
        VolatileOverlayConfigurationSource<OptionsOverlay> volatileOverlayConfigurationSource,
        OptionsAtStartup optionsAtStartup,
        string appName,
        ILogger log,
        Action<int> exit)
    {
        try
        {
            return LoadAndValidate(
                environmentVariablePrefix,
                configurationFile,
                volatileOverlayConfigurationSource,
                optionsAtStartup,
                appName,
                log,
                exit);
        }
        catch (Exception ex)
        {
            log.Information($"Invalid configuration: {(!optionsAtStartup.Debug ? ex : ex.Message)}");
            exit(1);
            return null;
        }
    }

    public static IConfigurationRoot LoadAndValidate(
        string environmentVariablePrefix,
        string configurationFile,
        VolatileOverlayConfigurationSource<OptionsOverlay> volatileOverlayConfigurationSource,
        OptionsAtStartup optionsAtStartup,
        string appName,
        ILogger log,
        Action<int> exit)
    {
        var configuration = new ConfigurationBuilder()
            .AddSlskdConfigurationProviders(
                environmentVariablePrefix,
                configurationFile,
                reloadOnChange: !optionsAtStartup.Flags.NoConfigWatch,
                volatileOverlayConfigurationSource,
                log)
            .Build();

        var section = configuration.GetSection(appName);
        PrepareDhtBinding(optionsAtStartup, section);
        section.Bind(optionsAtStartup, o => { o.BindNonPublicProperties = true; });

        var passwordSource = WebPasswordConfigurationSource.Describe(configuration, appName);
        var configuredPassword = optionsAtStartup.Web.Authentication.Password;
        var effectivePasswordSource = optionsAtStartup.Web.Authentication.Disabled
            ? "disabled"
            : string.IsNullOrWhiteSpace(configuredPassword)
                || string.Equals(configuredPassword.Trim(), appName, StringComparison.OrdinalIgnoreCase)
                ? "temporary bootstrap"
                : passwordSource.EffectiveSource;
        // codeql[cs/cleartext-storage-of-sensitive-information] This value is a provider label, never the configured password.
        log.Information("[Config] Web UI password source: {PasswordSource}", effectivePasswordSource);
        if (!optionsAtStartup.Web.Authentication.Disabled && passwordSource.HasMultipleSources)
        {
            log.Warning(
                "[Config] Web UI password is set by multiple providers ({ConfiguredSources}); {EffectiveSource} takes precedence. Remove stale values if this was not intended. Password values are not logged.",
                string.Join(" -> ", passwordSource.ConfiguredSources),
                passwordSource.EffectiveSource);
        }

        log.Debug("[Config] After binding OptionsAtStartup.Security.Enabled = {Enabled}, Profile = {Profile}",
            optionsAtStartup.Security?.Enabled ?? false,
            optionsAtStartup.Security?.Profile.ToString() ?? "null");

        var securitySection = configuration.GetSection("security");
        var slskdSecuritySection = configuration.GetSection("slskd:security");
        log.Debug("[Config] Raw config sections - security.Exists={SecurityExists}, slskd:security.Exists={SlskdSecurityExists}",
            securitySection.Exists(),
            slskdSecuritySection.Exists());
        if (securitySection.Exists())
        {
            log.Debug("[Config] Raw security section enabled value: {Enabled}", securitySection["enabled"]);
        }

        if (slskdSecuritySection.Exists())
        {
            log.Debug("[Config] Raw slskd:security section enabled value: {Enabled}", slskdSecuritySection["enabled"]);
        }

        if (!optionsAtStartup.TryValidate(out var result))
        {
            log.Information(result.GetResultView());
            exit(1);
        }

        return configuration;
    }
}
