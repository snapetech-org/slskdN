// <copyright file="DeploymentBindingTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Configuration;

using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using slskd.Configuration;
using Xunit;

public class DeploymentBindingTests
{
    [Fact]
    public void DeploymentSchemaMatchesDaemonBindings()
    {
        var bindings = EnvironmentVariableConfigurationProvider.Bindings(typeof(slskd.Options), "slskd")
            .OrderBy(binding => binding.Name, StringComparer.Ordinal)
            .ThenBy(binding => binding.Key, StringComparer.Ordinal)
            .Select(binding => new
            {
                name = "SLSKD_" + binding.Name,
                path = binding.Key,
                type = (Nullable.GetUnderlyingType(binding.ValueType) ?? binding.ValueType).Name,
            });
        var schema = JsonSerializer.Serialize(bindings, new JsonSerializerOptions { WriteIndented = true });
        var file = SchemaPath();
        if (Environment.GetEnvironmentVariable("UPDATE_SLSKDN_BINDINGS") == "1")
        {
            File.WriteAllText(file, schema + Environment.NewLine);
        }

        Assert.Equal(File.ReadAllText(file).Trim().ReplaceLineEndings(), schema.ReplaceLineEndings());
    }

    private static string SchemaPath()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "config", "slskd.example.yml")))
            {
                return Path.Combine(dir.FullName, "config", "environment-bindings.json");
            }
        }

        throw new FileNotFoundException("Missing repository configuration directory.");
    }
}
