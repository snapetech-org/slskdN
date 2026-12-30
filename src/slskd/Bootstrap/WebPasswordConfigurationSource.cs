// <copyright file="WebPasswordConfigurationSource.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>

namespace slskd.Bootstrap;

using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Configuration;
using slskd.Configuration;

/// <summary>Describes which configuration provider supplies the Web UI password without exposing it.</summary>
public sealed record WebPasswordConfigurationSourceInfo(string EffectiveSource, IReadOnlyList<string> ConfiguredSources)
{
    /// <summary>Gets a value indicating whether multiple providers contain a non-empty password.</summary>
    public bool HasMultipleSources => ConfiguredSources.Count > 1;
}

/// <summary>Reports the effective source of the configured Web UI password without returning its value.</summary>
public static class WebPasswordConfigurationSource
{
    /// <summary>Finds the highest-precedence provider that supplies a non-empty Web UI password.</summary>
    /// <param name="configuration">The built configuration root.</param>
    /// <param name="appName">The application's configuration root key.</param>
    /// <returns>Source names only; password values are never returned.</returns>
    public static WebPasswordConfigurationSourceInfo Describe(IConfigurationRoot configuration, string appName)
    {
        var key = ConfigurationPath.Combine(appName, "web", "authentication", "password");
        var sources = new List<string>();
        foreach (var provider in configuration.Providers)
        {
            if (provider.TryGet(key, out var value) && !string.IsNullOrWhiteSpace(value))
            {
                sources.Add(DescribeProvider(provider));
            }
        }

        return new WebPasswordConfigurationSourceInfo(
            sources.Count == 0 ? "temporary bootstrap" : sources[^1],
            sources.ToArray());
    }

    private static string DescribeProvider(IConfigurationProvider provider)
    {
        if (provider is EnvironmentVariableConfigurationProvider)
        {
            return "environment variable";
        }

        if (provider is YamlConfigurationProvider)
        {
            return "YAML file";
        }

        if (provider is CommandLineConfigurationProvider)
        {
            return "command line";
        }

        var providerType = provider.GetType();
        if (providerType.IsGenericType
            && providerType.GetGenericTypeDefinition() == typeof(VolatileOverlayConfigurationProvider<>))
        {
            return "runtime configuration overlay";
        }

        return "configuration provider";
    }
}
