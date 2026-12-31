// <copyright file="OptionsControllerTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Core.API;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Moq;
using slskd;
using slskd.Core.API;
using slskd.Core.Security;
using YamlDotNet.RepresentationModel;
using Xunit;

[CollectionDefinition("Program Configuration Globals", DisableParallelization = true)]
public sealed class ProgramConfigurationCollectionDefinition
{
}

[Collection("Program Configuration Globals")]
public class OptionsControllerTests
{
    [Fact]
    public void StorageReview_RequiresAdminSessionAndAcceptsNoPathInput()
    {
        var method = typeof(OptionsController).GetMethod(nameof(OptionsController.ReviewStorage))!;
        var auth = method.GetCustomAttribute<AuthorizeAttribute>()!;
        Assert.Equal(AuthPolicy.JwtOnly, auth.Policy);
        Assert.Equal(AuthRole.AdministratorOnly, auth.Roles);
        Assert.Empty(method.GetParameters());
        Assert.True(method.GetCustomAttribute<ResponseCacheAttribute>()!.NoStore);
    }

    [Fact]
    public void StorageReview_UsesStartupDirectoriesAndOmitsPrivateData()
    {
        using var temp = new TemporaryFolder();
        var root = temp.FullName;
        var share = Directory.CreateDirectory(Path.Combine(root, "music")).FullName;
        var other = Directory.CreateDirectory(Path.Combine(root, "music-new")).FullName;
        var folder = Directory.CreateDirectory(Path.Combine(share, "inbox")).FullName;
        var startup = new OptionsAtStartup { Directories = new() { Downloads = other, Incomplete = root } };
        var current = new slskd.Options
        {
            Shares = new() { Directories = ["!" + folder, "[PrivateAlias]" + share] },
            Directories = new() { Downloads = share, Incomplete = share },
            Destinations = new() { Folders = [new() { Path = folder }, new() { Path = share }] },
        };
        var result = StorageReview.Inspect(startup, current);
        Assert.Equal(5, result.Length);
        Assert.All(result, entry => Assert.Equal("readWrite", entry.Access));
        Assert.Empty(Directory.EnumerateFileSystemEntries(folder));
        Assert.Empty(Directory.EnumerateFileSystemEntries(other));
        Assert.Equal("shares.directories[1]", result[0].Setting);
        Assert.Equal(new[] { "directories.incomplete", "destinations.folders[0]", "destinations.folders[1]" }, result[0].Conflicts);
        Assert.Empty(result[1].Conflicts);
        Assert.Equal(new[] { "shares.directories[1]" }, result[2].Conflicts);
        Assert.DoesNotContain(root, System.Text.Json.JsonSerializer.Serialize(result));
        Assert.DoesNotContain("PrivateAlias", System.Text.Json.JsonSerializer.Serialize(result));
        Assert.Empty(Directory.EnumerateFileSystemEntries(folder));
    }

    [Fact]
    public void StorageReview_HandlesSymlinksAndMissingFoldersWithoutCreatingThem()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        using var temp = new TemporaryFolder();
        var share = Directory.CreateDirectory(Path.Combine(temp.FullName, "library")).FullName;
        var alias = Directory.CreateSymbolicLink(Path.Combine(temp.FullName, "link"), share).FullName;
        var absent = Path.Combine(temp.FullName, "absent");
        var options = new slskd.Options
        {
            Shares = new() { Directories = [share] },
            Directories = new() { Downloads = alias, Incomplete = absent },
        };

        var result = StorageReview.Inspect(options, options);
        Assert.Equal(new[] { "directories.downloads" }, result[0].Conflicts);
        Assert.Equal("readWrite", result[1].Access);
        Assert.Equal("unknown", result[2].Access);
        Assert.True(result[0].Incomplete);
        Assert.False(Directory.Exists(absent));
    }

    private sealed class TemporaryFolder : IDisposable
    {
        public string FullName { get; } = Directory.CreateTempSubdirectory().FullName;
        public void Dispose() => Directory.Delete(FullName, recursive: true);
    }

    private static readonly HashSet<string> CredentialPropertyNames = new(StringComparer.Ordinal)
    {
        "AccessToken",
        "ApiKey",
        "ClientSecret",
        "Password",
        "Secret",
        "Token",
        "TokenSigningKey",
    };

    [Fact]
    public void Options_AllCredentialPropertiesAreMarkedSecret()
    {
        var unprotectedCredentials = GetTypeTree(typeof(slskd.Options))
            .SelectMany(type => type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
            .Where(property => property.PropertyType == typeof(string))
            .Where(property => CredentialPropertyNames.Contains(property.Name))
            .Where(property => property.GetCustomAttribute<SecretAttribute>() == null)
            .Select(property => $"{property.DeclaringType?.FullName}.{property.Name}")
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        Assert.Empty(unprotectedCredentials);
    }

    [Fact]
    public void Current_RedactsSharingTokenSigningKey()
    {
        const string signingKey = "do-not-return-this-signing-key";
        var options = new slskd.Options
        {
            Sharing = new slskd.Options.SharingOptions
            {
                TokenSigningKey = signingKey,
            },
        };
        var controller = CreateController(options);

        var result = Assert.IsType<OkObjectResult>(controller.Current());
        var redacted = Assert.IsType<slskd.Options>(result.Value);

        Assert.Equal("*****", redacted.Sharing.TokenSigningKey);
        Assert.Equal(signingKey, options.Sharing.TokenSigningKey);
    }

    [Fact]
    public void Current_RedactsEveryWebhookHeaderValue()
    {
        const string authorization = "EXAMPLE_AUTHORIZATION_VALUE";
        const string customValue = "EXAMPLE_CUSTOM_HEADER_VALUE";
        var options = new slskd.Options
        {
            Integration = new slskd.Options.IntegrationOptions
            {
                Webhooks = new Dictionary<string, slskd.Options.IntegrationOptions.WebhookOptions>
                {
                    ["example"] = new()
                    {
                        Call = new()
                        {
                            Url = "https://example.invalid/webhook",
                            Headers =
                            [
                                new() { Name = "Authorization", Value = authorization },
                                new() { Name = "X-Custom-Metadata", Value = customValue },
                            ],
                        },
                    },
                },
            },
        };
        var controller = CreateController(options);

        var result = Assert.IsType<OkObjectResult>(controller.Current());
        var redacted = Assert.IsType<slskd.Options>(result.Value);
        var headers = redacted.Integration.Webhooks["example"].Call.Headers;

        Assert.All(headers, header => Assert.Equal("*****", header.Value));
        Assert.Equal(authorization, options.Integration.Webhooks["example"].Call.Headers[0].Value);
        Assert.Equal(customValue, options.Integration.Webhooks["example"].Call.Headers[1].Value);
    }

    [Fact]
    public void Current_RedactsLegacyBridgePassword()
    {
        const string password = "EXAMPLE_BRIDGE_PASSWORD";
        var options = new slskd.Options
        {
            VirtualSoulfind = new slskd.Core.VirtualSoulfindOptions
            {
                Bridge = new slskd.VirtualSoulfind.Bridge.BridgeOptions
                {
                    Password = password,
                },
            },
        };
        var controller = CreateController(options);

        var result = Assert.IsType<OkObjectResult>(controller.Current());
        var redacted = Assert.IsType<slskd.Options>(result.Value);

        Assert.Equal("*****", redacted.VirtualSoulfind?.Bridge?.Password);
        Assert.Equal(password, options.VirtualSoulfind.Bridge?.Password);
    }

    [Fact]
    public void ApplyOverlay_WithNullBody_ReturnsBadRequest()
    {
        var controller = CreateController();

        var result = controller.ApplyOverlay(null!);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Options overlay is required", badRequest.Value);
    }

    [Fact]
    public void ValidateYamlFile_WithNullBody_ReturnsBadRequest()
    {
        var controller = CreateController();

        var result = controller.ValidateYamlFile(null!);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("YAML is required", badRequest.Value);
    }

    [Fact]
    public void UpdateYamlFile_StaleEditorDoesNotReplaceNewerConfiguration()
    {
        var property = typeof(Program).GetProperty(nameof(Program.ConfigurationFile))!;
        var oldPath = Program.ConfigurationFile;
        var folder = Directory.CreateTempSubdirectory();
        var file = Path.Combine(folder.FullName, "slskd.yml");
        try
        {
            property.SetValue(null, file);
            var controller = CreateController();
            controller.ControllerContext = new ControllerContext { HttpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext() };
            File.WriteAllText(file, "remote_configuration: true\n");
            Assert.IsType<OkObjectResult>(controller.GetYamlFile());
            var version = controller.Response.Headers.ETag.ToString();
            Assert.NotEmpty(version);
            controller.Request.Headers.IfMatch = version;
            const string newer = "remote_configuration: true\n# External edit\n";
            File.WriteAllText(file, newer);
            var candidate = $$"""
                remote_configuration: true
                directories:
                  incomplete: '{{folder.FullName}}'
                  downloads: '{{folder.FullName}}'
                web:
                  content_path: .
                """;
            var rejected = Assert.IsType<ObjectResult>(controller.UpdateYamlFile(candidate));
            Assert.Equal(412, rejected.StatusCode);
            Assert.Equal(newer, File.ReadAllText(file));
            Assert.False(File.Exists(file + ".bak"));
            Assert.IsType<OkObjectResult>(controller.GetYamlFile());
            controller.Request.Headers.IfMatch = controller.Response.Headers.ETag;
            Assert.IsType<OkResult>(controller.UpdateYamlFile(candidate));
            Assert.Equal(candidate, File.ReadAllText(file));
            Assert.Equal(newer, File.ReadAllText(file + ".bak"));
            if (!OperatingSystem.IsWindows())
            {
                Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite, File.GetUnixFileMode(file + ".bak"));
            }
        }
        finally
        {
            property.SetValue(null, oldPath);
            folder.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RevertingPendingDhtPolicy_PreservesOtherRestartReasons(bool otherRestart)
    {
        var state = new State { PendingRestart = otherRestart };
        var pending = state with { PendingDhtPolicy = new PendingDhtPolicyState { LanOnly = true } };
        Assert.True(pending.PendingRestart);
        Assert.Equal(otherRestart, (pending with { PendingDhtPolicy = null }).PendingRestart);
    }

    [Fact]
    public void UpdateDhtPolicy_RequiresBothBooleanFields()
    {
        var controller = CreateController(remoteConfiguration: false);

        var result = controller.UpdateDhtPolicy(new OptionsController.DhtPolicyUpdateRequest
        {
            Enabled = null,
            LanOnly = false,
        });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("DHT policy requires enabled and lanOnly boolean values", badRequest.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("# Example settings\n#remote_configuration: false")]
    [InlineData("custom:\n  keep: preserved\ndht:\n  enabled: true\n  lan_only: false\n  dht_port: 50300\n")]
    public void UpdateDhtPolicy_PersistsOnlyDhtSwitchesWhenRemoteYamlEditingIsDisabled(string originalYaml)
    {
        var originalConfigurationFile = Program.ConfigurationFile;
        var appDirectory = Path.Combine(Path.GetTempPath(), $"slskdn-dht-policy-{Guid.NewGuid():N}");
        Directory.CreateDirectory(appDirectory);
        var configurationFile = Path.Combine(appDirectory, "slskd.yml");
        File.WriteAllText(configurationFile, originalYaml);

        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(configurationFile, UnixFileMode.UserRead | UnixFileMode.UserWrite);
        }

        try
        {
            typeof(Program).GetProperty(nameof(Program.ConfigurationFile))!.SetValue(null, configurationFile);
            var stateMutator = new Mock<IStateMutator<State>>();
            var updatedState = new State();
            stateMutator
                .Setup(mutator => mutator.SetValue(It.IsAny<Func<State, State>>()))
                .Callback<Func<State, State>>(update => updatedState = update(updatedState));
            var controller = CreateController(remoteConfiguration: false, stateMutator: stateMutator);

            var result = controller.UpdateDhtPolicy(new OptionsController.DhtPolicyUpdateRequest
            {
                Enabled = false,
                LanOnly = true,
            });

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(true, ok.Value?.GetType().GetProperty("restartRequired")?.GetValue(ok.Value));
            stateMutator.Verify(mutator => mutator.SetValue(It.IsAny<Func<State, State>>()), Times.Once);
            Assert.True(updatedState.PendingRestart);
            Assert.Equal(new PendingDhtPolicyState { Enabled = false, LanOnly = true }, updatedState.PendingDhtPolicy);
            var stream = new YamlStream();
            using (var reader = new StringReader(File.ReadAllText(configurationFile)))
            {
                stream.Load(reader);
            }

            var root = Assert.IsType<YamlMappingNode>(stream.Documents[0].RootNode);
            var dht = Assert.IsType<YamlMappingNode>(root.Children[new YamlScalarNode("dht")]);
            Assert.Equal("false", Assert.IsType<YamlScalarNode>(dht.Children[new YamlScalarNode("enabled")]).Value);
            Assert.Equal("true", Assert.IsType<YamlScalarNode>(dht.Children[new YamlScalarNode("lan_only")]).Value);
            if (originalYaml.StartsWith("custom:", StringComparison.Ordinal))
            {
                Assert.Equal("50300", Assert.IsType<YamlScalarNode>(dht.Children[new YamlScalarNode("dht_port")]).Value);
                Assert.Contains("keep: preserved", File.ReadAllText(configurationFile));
            }
            else
            {
                Assert.Single(root.Children);
                Assert.StartsWith(originalYaml, File.ReadAllText(configurationFile));
            }

            Assert.Equal(originalYaml, File.ReadAllText($"{configurationFile}.bak"));

            if (!OperatingSystem.IsWindows())
            {
                Assert.Equal(
                    UnixFileMode.UserRead | UnixFileMode.UserWrite,
                    File.GetUnixFileMode(configurationFile));
            }
        }
        finally
        {
            typeof(Program).GetProperty(nameof(Program.ConfigurationFile))!.SetValue(null, originalConfigurationFile);
            Directory.Delete(appDirectory, recursive: true);
        }
    }

    [Theory]
    [InlineData("dht", "lan_only")]
    [InlineData("DhtRendezvous", "LanOnly")]
    [InlineData("dhtRendezvous", "lanOnly")]
    [InlineData("DHT_RENDEZVOUS", "lan-only")]
    public void UpdateDhtPolicy_PreservesSpellingAndDetectsStaleTabs(string section, string key)
    {
        var oldPath = Program.ConfigurationFile;
        var folder = Directory.CreateTempSubdirectory();
        var file = Path.Combine(folder.FullName, "slskd.yml");
        var before = $"# header\r\n{section}:\r\n  Enabled: true # keep\r\n  {key}: false\r\ncustom: 'unchanged'\r\n";
        var property = typeof(Program).GetProperty(nameof(Program.ConfigurationFile))!;
        try
        {
            File.WriteAllText(file, before);
            property.SetValue(null, file);
            var controller = CreateController(remoteConfiguration: false);
            var request = new OptionsController.DhtPolicyUpdateRequest
            {
                Enabled = true,
                LanOnly = true,
                ExpectedEnabled = true,
                ExpectedLanOnly = false,
            };
            Assert.IsType<OkObjectResult>(controller.UpdateDhtPolicy(request));
            var saved = before.Replace(": false", ": true");
            Assert.Equal(saved, File.ReadAllText(file));

            request.Enabled = false;
            Assert.IsType<ConflictObjectResult>(controller.UpdateDhtPolicy(request));
            Assert.Equal(saved, File.ReadAllText(file));
            Assert.Equal(before, File.ReadAllText(file + ".bak"));

            var external = before.Replace("Enabled: true", "Enabled: false");
            File.WriteAllText(file, external);
            Assert.IsType<ConflictObjectResult>(controller.UpdateDhtPolicy(request));
            Assert.Equal(external, File.ReadAllText(file));
            Assert.Equal(before, File.ReadAllText(file + ".bak"));
        }
        finally
        {
            property.SetValue(null, oldPath);
            folder.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData("dht: {}\n", "dht: {enabled: false, lan_only: true}\n")]
    [InlineData("dht:\n  enabled: true # original\n", "dht:\n  lan_only: true\n  enabled: false # original\n")]
    [InlineData("dht: {lanOnly: false}\n", "dht: {enabled: false, lanOnly: true}\n")]
    public void DhtPolicyYaml_FillsMissingKeysWithoutRewritingComments(string yaml, string expected)
    {
        var stream = new YamlStream();
        stream.Load(new StringReader(yaml));
        var root = (YamlMappingNode)stream.Documents.Single().RootNode;
        var section = (YamlMappingNode)root.Children[new YamlScalarNode("dht")];
        Assert.Equal(expected, DhtPolicyYaml.Update(yaml, root, section, false, true));
    }

    [Fact]
    public void UpdateDhtPolicy_RejectsInvalidPublicDhtPortWithoutWritingConfiguration()
    {
        var originalConfigurationFile = Program.ConfigurationFile;
        var appDirectory = Path.Combine(Path.GetTempPath(), $"slskdn-dht-invalid-policy-{Guid.NewGuid():N}");
        Directory.CreateDirectory(appDirectory);
        var configurationFile = Path.Combine(appDirectory, "slskd.yml");
        const string originalYaml = "custom:\n  keep: preserved\ndht:\n  enabled: false\n  dht_port: 0\n";
        File.WriteAllText(configurationFile, originalYaml);

        try
        {
            typeof(Program).GetProperty(nameof(Program.ConfigurationFile))!.SetValue(null, configurationFile);
            var controller = CreateController(remoteConfiguration: false);

            var result = controller.UpdateDhtPolicy(new OptionsController.DhtPolicyUpdateRequest
            {
                Enabled = true,
                LanOnly = true,
            });

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("UDP port", badRequest.Value?.ToString() ?? string.Empty, StringComparison.Ordinal);
            Assert.Equal(originalYaml, File.ReadAllText(configurationFile));
            Assert.False(File.Exists($"{configurationFile}.bak"));
        }
        finally
        {
            typeof(Program).GetProperty(nameof(Program.ConfigurationFile))!.SetValue(null, originalConfigurationFile);
            Directory.Delete(appDirectory, recursive: true);
        }
    }

    [Fact]
    public void UpdateDhtPolicy_RequiresJwtAdministratorAuthorization()
    {
        var method = typeof(OptionsController).GetMethod(nameof(OptionsController.UpdateDhtPolicy))!;
        var authorize = Assert.Single(method.GetCustomAttributes<AuthorizeAttribute>(inherit: true));

        Assert.Equal(AuthPolicy.JwtOnly, authorize.Policy);
        Assert.Equal(AuthRole.AdministratorOnly, authorize.Roles);
        Assert.NotNull(typeof(OptionsController).GetCustomAttribute<ValidateCsrfForCookiesOnlyAttribute>(inherit: true));
    }

    [Fact]
    public void ValidateYamlFile_WithMalformedYaml_DoesNotLeakParserExceptionMessage()
    {
        var controller = CreateController();

        var result = controller.ValidateYamlFile(":\n  : bad");

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Invalid YAML configuration", ok.Value);
    }

    [Fact]
    public void ValidateYamlFile_WithInvalidOptions_DoesNotLeakValidationMessage()
    {
        var controller = CreateController();

        var result = controller.ValidateYamlFile("soulseek:\n  listenPort: 1");

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.DoesNotContain("1024", ok.Value?.ToString() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        Assert.Equal("Invalid YAML configuration", ok.Value);
    }

    [Fact]
    public void TryValidateYaml_WithInvalidOptions_PopulatesDetailForAdministratorOnlyCallers()
    {
        // UpdateYamlFile (Administrator-only) needs the specific validation reason so users
        // can actually fix their configuration; ValidateYamlFile (ReadWrite-or-Administrator)
        // must keep using the generic 'error' only, per the tests above.
        var controller = CreateController();

        var method = typeof(OptionsController).GetMethod(
            "TryValidateYaml",
            BindingFlags.NonPublic | BindingFlags.Instance,
            binder: null,
            types: new[] { typeof(string), typeof(string).MakeByRefType(), typeof(string).MakeByRefType() },
            modifiers: null);

        var args = new object?[] { "soulseek:\n  listen_port: 1", null, null };
        var success = (bool)method!.Invoke(controller, args)!;

        Assert.False(success);
        Assert.Equal("Invalid YAML configuration", args[1]);
        Assert.Contains("1024", (string)args[2]!, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("-0.1")]
    [InlineData("100.1")]
    public void ValidateYamlFile_WithOutOfRangeAutoRetryTolerance_ReturnsInvalidConfiguration(string tolerance)
    {
        var controller = CreateController();
        var yaml = $"transfers:\n  download:\n    auto_retry:\n      alternate_source_size_tolerance_percent: {tolerance}";

        var result = controller.ValidateYamlFile(yaml);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Invalid YAML configuration", ok.Value);
    }

    [Theory]
    [InlineData("dht: {enabled: true, lan_only: false}", true)]
    [InlineData("dhtRendezvous: {Enabled: true, lanOnly: false}", true)]
    [InlineData("DHT_RENDEZVOUS: {Enabled: true, lan-only: false}", true)]
    [InlineData("dht: {}\nDhtRendezvous: {}", false)]
    [InlineData("dht: {lanOnly: true, lan_only: false}", false)]
    [InlineData("DhtRendezvous: {unsupported: true}", false)]
    public void ValidateYamlFile_AcceptsOnlyUnambiguousDhtAliases(string section, bool valid)
    {
        var yaml = $$"""
            {{section}}
            directories:
              incomplete: '{{Path.GetTempPath()}}'
              downloads: '{{Path.GetTempPath()}}'
            web:
              content_path: .
            """;
        var result = CreateController().ValidateYamlFile(yaml);
        if (valid)
        {
            Assert.IsType<OkResult>(result);
        }
        else
        {
            Assert.Equal("Invalid YAML configuration", Assert.IsType<OkObjectResult>(result).Value);
        }
    }

    [Fact]
    public void ValidateYamlFile_AcceptsDocumentedTransfersGroupsPlacement()
    {
        var controller = CreateController();
        var yaml = $$"""
            transfers:
              groups:
                blacklisted:
                  patterns:
                    - '^(?<stem>case)\k<stem>peer$'
            directories:
              incomplete: '{{Path.GetTempPath()}}'
              downloads: '{{Path.GetTempPath()}}'
            web:
              content_path: .
            """;
        var result = controller.ValidateYamlFile(yaml);

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public void ValidateYamlFile_AcceptsLegacyGlobalAndShareListConfiguration()
    {
        var controller = CreateController();
        var yaml = $$"""
            global:
              download:
                auto_replace_stuck: false
                auto_replace_threshold: 5
                auto_replace_interval: 60
            shares: []
            directories:
              incomplete: '{{Path.GetTempPath()}}'
              downloads: '{{Path.GetTempPath()}}'
            web:
              content_path: .
            """;

        var result = controller.ValidateYamlFile(yaml);

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public void ValidateYamlFile_AcceptsLegacyIntegrationAlias()
    {
        var controller = CreateController();
        var yaml = $$"""
            integration:
              acoustid:
                enabled: false
            directories:
              incomplete: '{{Path.GetTempPath()}}'
              downloads: '{{Path.GetTempPath()}}'
            web:
              content_path: .
            """;

        var result = controller.ValidateYamlFile(yaml);

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public void ValidateYamlFile_AcceptsNestedGlobalUploadLimits()
    {
        var controller = CreateController();
        var yaml = $$"""
            transfers:
              upload:
                limits:
                  queued:
                    files: 5
            directories:
              incomplete: '{{Path.GetTempPath()}}'
              downloads: '{{Path.GetTempPath()}}'
            web:
              content_path: .
            """;

        var result = controller.ValidateYamlFile(yaml);

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public void ValidateYamlFile_ValidatesPatternsUnderTransfersGroupsPlacement()
    {
        var controller = CreateController();

        var result = controller.ValidateYamlFile($$"""
            transfers:
              groups:
                blacklisted:
                  patterns:
                    - '[invalid'
            directories:
              incomplete: '{{Path.GetTempPath()}}'
              downloads: '{{Path.GetTempPath()}}'
            web:
              content_path: .
            """);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal("Invalid YAML configuration", ok.Value);
    }

    [Fact]
    public void ValidateYamlFile_TopLevelGroupsOverrideTransfersGroupsCompatibilityValues()
    {
        var controller = CreateController();

        var result = controller.ValidateYamlFile($$"""
            transfers:
              groups:
                blacklisted:
                  patterns:
                    - '[invalid'
            groups:
              blacklisted:
                patterns:
                  - '^valid$'
            directories:
              incomplete: '{{Path.GetTempPath()}}'
              downloads: '{{Path.GetTempPath()}}'
            web:
              content_path: .
            """);

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public void ValidateYamlFile_AcceptsGuidedEditorIntegrationAndPolicyKeys()
    {
        var controller = CreateController();

        var yaml = $$"""
            integrations:
              acoustid:
                enabled: false
              musicbrainz:
                timeout_seconds: 20
              youtube:
                api_key: ''
              lastfm:
                api_key: ''
            transfers:
              upload:
                scheduled_limits:
                  enabled: false
              download:
                scheduled_limits:
                  enabled: false
            filters:
              search_retention:
                max_age_days: 30
                max_count: 1000
                cleanup_interval_seconds: 86400
            feature:
              scene_pod_bridge: false
            directories:
              incomplete: '{{Path.GetTempPath()}}'
              downloads: '{{Path.GetTempPath()}}'
            web:
              content_path: .
            """;
        var result = controller.ValidateYamlFile(yaml);

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public void ApplyOverlay_WithInvalidOverlay_DoesNotLeakValidationMessage()
    {
        var controller = CreateController();

        var result = controller.ApplyOverlay(new OptionsOverlay
        {
            Soulseek = new OptionsOverlay.SoulseekOptionsPatch
            {
                ListenPort = 1
            }
        });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.DoesNotContain("1024", badRequest.Value?.ToString() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        Assert.Equal("Invalid options overlay", badRequest.Value);
    }

    private static OptionsController CreateController(
        bool remoteConfiguration = true,
        Mock<IStateMutator<State>>? stateMutator = null)
    {
        return CreateController(new slskd.Options
        {
            RemoteConfiguration = remoteConfiguration,
        }, stateMutator);
    }

    private static OptionsController CreateController(
        slskd.Options options,
        Mock<IStateMutator<State>>? stateMutator = null)
    {

        var optionsSnapshot = new Mock<IOptionsSnapshot<slskd.Options>>();
        optionsSnapshot.SetupGet(snapshot => snapshot.Value).Returns(options);

        stateMutator ??= new Mock<IStateMutator<State>>();

        return new OptionsController(
            new OptionsAtStartup(),
            optionsSnapshot.Object,
            stateMutator.Object);
    }

    private static IEnumerable<Type> GetTypeTree(Type root) =>
        root.GetNestedTypes(BindingFlags.Public)
            .SelectMany(GetTypeTree)
            .Prepend(root);
}
