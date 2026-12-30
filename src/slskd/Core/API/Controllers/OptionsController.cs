// <copyright file="OptionsController.cs" company="slskd Team">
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

// <copyright file="OptionsController.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
using Microsoft.Extensions.Options;

namespace slskd.Core.API
{
    using System;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Text.Json.Serialization;
    using System.Text.RegularExpressions;
    using Asp.Versioning;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using Serilog;
    using slskd.Common.IO;
    using slskd.Core.Security;
    using slskd.Validation;
    using YamlDotNet.RepresentationModel;
    using IOFile = System.IO.File;

    /// <summary>
    ///     Options.
    /// </summary>
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("0")]
    [ApiController]
    [Produces("application/json")]
    [Consumes("application/json")]
    [ValidateCsrfForCookiesOnly] // CSRF protection for cookie-based auth (exempts JWT/API key)
    public class OptionsController : ControllerBase
    {
        private const int MaxYamlValidationBytes = 1024 * 1024;
        private static readonly object ConfigurationFileSync = new();

        /// <summary>Request body for the narrowly scoped DHT discovery controls.</summary>
        [JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
        public sealed class DhtPolicyUpdateRequest
        {
            public bool? Enabled { get; set; }
            public bool? LanOnly { get; set; }
            public bool? ExpectedEnabled { get; set; }
            public bool? ExpectedLanOnly { get; set; }
        }

        public OptionsController(
            OptionsAtStartup optionsAtStartup,
            IOptionsSnapshot<Options> optionsSnapshot,
            IStateMutator<State> stateMutator)
        {
            OptionsAtStartup = optionsAtStartup;
            OptionsSnapshot = optionsSnapshot;
            StateMutator = stateMutator;
        }

        private IOptionsSnapshot<Options> OptionsSnapshot { get; }
        private OptionsAtStartup OptionsAtStartup { get; }
        private IStateMutator<State> StateMutator { get; }
        private ILogger Log { get; } = Serilog.Log.ForContext<OptionsController>();

        /// <summary>
        ///     Reviews configured storage without creating or changing files.
        /// </summary>
        [HttpGet("storage-review")]
        [Authorize(Policy = AuthPolicy.JwtOnly, Roles = AuthRole.AdministratorOnly)]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult ReviewStorage() => Ok(StorageReview.Inspect(OptionsAtStartup, OptionsSnapshot.Value));

        /// <summary>
        ///     Gets the current application options.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Policy = AuthPolicy.Any)]
        [ProducesResponseType(typeof(Options), 200)]
        public IActionResult Current()
        {
            return Ok(OptionsSnapshot.Value.Redact());
        }

        /// <summary>
        ///     Gets the application options provided at startup.
        /// </summary>
        /// <returns></returns>
        /// <summary>
        ///     Overlay the application options with new values.
        /// </summary>
        /// <param name="overlay">The overlay to apply.</param>
        /// <returns></returns>
        [HttpPatch] // nosemgrep: csharp.dotnet.security.mvc-missing-antiforgery.mvc-missing-antiforgery -- the controller-level ValidateCsrfForCookiesOnly filter validates unsafe cookie-authenticated requests.
        [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.AdministratorOnly)]
        [ProducesResponseType(typeof(OptionsOverlay), 200)]
        public IActionResult ApplyOverlay([FromBody] OptionsOverlay overlay)
        {
            if (!OptionsSnapshot.Value.RemoteConfiguration)
            {
                Log.Warning("Blocked options overlay application; remote configuration is disabled");
                return Forbid();
            }

            if (overlay is null)
            {
                return BadRequest("Options overlay is required");
            }

            if (!overlay.TryValidate(out var result))
            {
                Log.Warning("Options patch validation failed: {Message}", result.GetResultString());
                return BadRequest("Invalid options overlay");
            }

            try
            {
                Program.ApplyConfigurationOverlay(overlay);
                return Ok(Program.ConfigurationOverlay?.Redact());
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to apply options patch");
                return StatusCode(500, "Failed to apply options patch");
            }
        }

        [HttpGet]
        [Route("startup")]
        [Authorize(Policy = AuthPolicy.Any)]
        [ProducesResponseType(typeof(Options), 200)]
        public IActionResult Startup()
        {
            return Ok(OptionsAtStartup.Redact());
        }

        /// <summary>
        ///     Gets the debug view of the current application options.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("debug")]
        [Authorize(Policy = AuthPolicy.JwtOnly, Roles = AuthRole.AdministratorOnly)]
        [ProducesResponseType(typeof(string), 200)]
        public IActionResult Debug()
        {
            if (!OptionsAtStartup.Debug || !OptionsSnapshot.Value.RemoteConfiguration)
            {
                return Forbid();
            }

            // retrieve the IConfigurationRoot instance with reflection to avoid
            // exposing it as a public member of Program.
            var property = typeof(Program).GetProperty("Configuration", BindingFlags.NonPublic | BindingFlags.Static);
            var configurationRoot = property?.GetValue(null, null) as IConfigurationRoot;
            if (configurationRoot is null)
            {
                return StatusCode(500, "Configuration root is unavailable");
            }

            return Ok(RedactConfigurationDebugView(configurationRoot.GetDebugView()));
        }

        [HttpGet]
        [Authorize(Policy = AuthPolicy.JwtOnly, Roles = AuthRole.AdministratorOnly)]
        [Route("yaml/location")]
        public IActionResult GetYamlFileLocation()
        {
            if (!OptionsSnapshot.Value.RemoteConfiguration)
            {
                return Forbid();
            }

            return Ok(Program.ConfigurationFile);
        }

        [HttpGet]
        [Authorize(Policy = AuthPolicy.JwtOnly, Roles = AuthRole.AdministratorOnly)]
        [Route("yaml")]
        public IActionResult GetYamlFile()
        {
            if (!OptionsSnapshot.Value.RemoteConfiguration)
            {
                return Forbid();
            }

            if (string.IsNullOrWhiteSpace(Program.ConfigurationFile) || !IOFile.Exists(Program.ConfigurationFile))
            {
                return NotFound();
            }

            var yaml = IOFile.ReadAllText(Program.ConfigurationFile);
            if (HttpContext != null)
            {
                Response.Headers.ETag = YamlVersion(yaml);
                Response.Headers.CacheControl = "no-store";
            }

            return Ok(yaml);
        }

        private static string YamlVersion(string yaml) => $"\"{Compute.Sha256Hash(yaml)}\"";

        [HttpPut] // nosemgrep: csharp.dotnet.security.mvc-missing-antiforgery.mvc-missing-antiforgery -- the controller-level ValidateCsrfForCookiesOnly filter validates unsafe cookie-authenticated requests.
        [Authorize(Policy = AuthPolicy.JwtOnly, Roles = AuthRole.AdministratorOnly)]
        [Route("yaml")]
        public IActionResult UpdateYamlFile([FromBody] string yaml)
        {
            if (!OptionsSnapshot.Value.RemoteConfiguration)
            {
                return Forbid();
            }

            if (yaml is null)
            {
                return BadRequest("YAML is required");
            }

            if (System.Text.Encoding.UTF8.GetByteCount(yaml) > MaxYamlValidationBytes)
            {
                return StatusCode(413, "YAML is too large");
            }

            if (!TryValidateYaml(yaml, out var error, out var detail))
            {
                Log.Error("Failed to validate YAML configuration: {Error}", error);
                return BadRequest(string.IsNullOrWhiteSpace(detail) ? error : $"{error}: {detail}");
            }

            try
            {
                lock (ConfigurationFileSync)
                {
                    var version = HttpContext?.Request.Headers.IfMatch.ToString();
                    if (!string.IsNullOrEmpty(version) &&
                        version != YamlVersion(IOFile.ReadAllText(Program.ConfigurationFile)))
                    {
                        return StatusCode(412, new { code = "configuration.changed" });
                    }

                    PersistConfigurationYaml(yaml);
                }

                if (OptionsSnapshot.Value.Flags.NoConfigWatch)
                {
                    Log.Information("Configuration watch is disabled; restart required for changes to take effect");
                    StateMutator.SetValue(state => state with { PendingRestart = true });
                }

                return Ok();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to update configuration file");
                return StatusCode(500, "Failed to update configuration file");
            }
        }

        /// <summary>
        ///     Changes only the public DHT discovery switches. This deliberately remains available
        ///     when broad remote YAML editing is disabled, so an administrator can turn off public
        ///     discovery without granting the web UI access to rewrite unrelated configuration.
        /// </summary>
        [HttpPut]
        [Route("dht-policy")]
        [Authorize(Policy = AuthPolicy.JwtOnly, Roles = AuthRole.AdministratorOnly)]
        public IActionResult UpdateDhtPolicy([FromBody] DhtPolicyUpdateRequest request)
        {
            if (request is null || request.Enabled is null || request.LanOnly is null)
            {
                return BadRequest("DHT policy requires enabled and lanOnly boolean values");
            }

            // The DHT service is constructed from OptionsAtStartup and does not
            // reconfigure its live engine when the YAML file reloads. Tell the
            // operator about the required restart for either watcher mode.
            var restartRequired =
                OptionsAtStartup.DhtRendezvous.Enabled != request.Enabled.Value ||
                OptionsAtStartup.DhtRendezvous.LanOnly != request.LanOnly.Value;

            if (string.IsNullOrWhiteSpace(Program.ConfigurationFile) || !IOFile.Exists(Program.ConfigurationFile))
            {
                return NotFound("Configuration file is unavailable");
            }

            try
            {
                lock (ConfigurationFileSync)
                {
                    var stream = new YamlStream();
                    var originalYaml = IOFile.ReadAllText(Program.ConfigurationFile);
                    using (var reader = new StringReader(originalYaml))
                    {
                        stream.Load(reader);
                    }

                    // The shipped example is entirely comments. Keep its instructions
                    // and append the first active mapping on a fresh install.
                    var empty = stream.Documents.Count == 0;
                    if (empty)
                    {
                        stream.Add(new YamlDocument(new YamlMappingNode()));
                    }

                    if (stream.Documents.Count != 1 || stream.Documents[0].RootNode is not YamlMappingNode root)
                    {
                        return BadRequest("Configuration must contain one YAML mapping");
                    }

                    var existingDht = DhtPolicyYaml.Find(root, "dht", "dhtrendezvous");
                    if (existingDht != null && existingDht is not YamlMappingNode)
                    {
                        return BadRequest("The dht configuration must be a YAML mapping");
                    }

                    var section = existingDht as YamlMappingNode;
                    var dht = section ?? new YamlMappingNode();
                    var defaults = new slskd.DhtRendezvous.DhtRendezvousOptions();
                    if ((request.ExpectedEnabled is bool expectedEnabled &&
                         expectedEnabled != DhtPolicyYaml.Read(DhtPolicyYaml.Find(dht, "enabled"), defaults.Enabled)) ||
                        (request.ExpectedLanOnly is bool expectedLanOnly &&
                         expectedLanOnly != DhtPolicyYaml.Read(DhtPolicyYaml.Find(dht, "lanonly"), defaults.LanOnly)))
                    {
                        return Conflict(new { code = "dht.policy-changed" });
                    }

                    if (!TryValidateDhtPolicy(dht, request.Enabled.Value, request.LanOnly.Value, out var error))
                    {
                        Log.Warning("DHT policy update failed DHT validation: {Error}", error);
                        return BadRequest(error);
                    }

                    var updatedYaml = DhtPolicyYaml.Update(originalYaml, root, section, request.Enabled.Value, request.LanOnly.Value);
                    if (IOFile.ReadAllText(Program.ConfigurationFile) != originalYaml)
                    {
                        return Conflict(new { code = "dht.policy-changed" });
                    }

                    PersistConfigurationYaml(updatedYaml);
                }

                StateMutator.SetValue(state => state with
                {
                    PendingDhtPolicy = restartRequired
                        ? new PendingDhtPolicyState
                        {
                            Enabled = request.Enabled.Value,
                            LanOnly = request.LanOnly.Value,
                        }
                        : null,
                });

                return Ok(new { restartRequired });
            }
            catch (Exception ex) when (ex is InvalidDataException or YamlDotNet.Core.YamlException)
            {
                return BadRequest("Cannot safely update the DHT mapping. Check for duplicate keys, aliases or invalid values.");
            }
            catch (UnauthorizedAccessException ex)
            {
                Log.Warning(ex, "DHT policy update was blocked by read-only configuration storage");
                return Conflict("Configuration storage is read-only or externally managed. Update the configuration source and redeploy the service.");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to update DHT policy configuration");
                return StatusCode(500, "Failed to update DHT policy configuration");
            }
        }

        private static bool TryValidateDhtPolicy(YamlMappingNode dht, bool enabled, bool lanOnly, out string error)
        {
            error = string.Empty;
            if (!enabled)
            {
                return true;
            }

            var defaults = new slskd.DhtRendezvous.DhtRendezvousOptions();
            if (!TryReadOptionalInteger(dht, "dht_port", defaults.DhtPort, out var dhtPort) ||
                dhtPort <= 0 || dhtPort > 65535)
            {
                error = "DHT rendezvous requires an explicit UDP port between 1 and 65535. Configure dht.dht_port to a stable forwarded or allow-listed port.";
                return false;
            }

            if (!TryReadOptionalInteger(dht, "advertised_overlay_port", defaults.AdvertisedOverlayPort, out var advertisedOverlayPort) ||
                advertisedOverlayPort < 0 || advertisedOverlayPort > 65535)
            {
                error = "DHT rendezvous advertised overlay port must be 0 or between 1 and 65535. Configure dht.advertised_overlay_port to the VPN-assigned public TCP port, or leave it unset to use dht.overlay_port.";
                return false;
            }

            if (!lanOnly)
            {
                var bootstrapRouters = defaults.BootstrapRouters;
                if (DhtPolicyYaml.Find(dht, "bootstraprouters") is { } routersNode)
                {
                    if (routersNode is not YamlSequenceNode routers)
                    {
                        error = "DHT rendezvous requires at least one bootstrap router. Configure dht.bootstrap_routers with reachable BitTorrent DHT routers.";
                        return false;
                    }

                    bootstrapRouters = routers.Children
                        .OfType<YamlScalarNode>()
                        .Select(router => router.Value ?? string.Empty)
                        .ToArray();
                }

                if (bootstrapRouters.Length == 0 || bootstrapRouters.All(string.IsNullOrWhiteSpace))
                {
                    error = "DHT rendezvous requires at least one bootstrap router. Configure dht.bootstrap_routers with reachable BitTorrent DHT routers.";
                    return false;
                }
            }

            return true;
        }

        private static bool TryReadOptionalInteger(YamlMappingNode mapping, string key, int fallback, out int value)
        {
            value = fallback;
            if (DhtPolicyYaml.Find(mapping, key.Replace("_", string.Empty)) is not { } node)
            {
                return true;
            }

            return node is YamlScalarNode scalar &&
                   int.TryParse(scalar.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
        }

        private static void PersistConfigurationYaml(string yaml)
        {
            var configurationFile = Program.ConfigurationFile;
            // Create the backup privately even for a legacy world-readable file.
            // Preserve intentional sharing permissions on the live file.
            var mode = OperatingSystem.IsWindows() ? (UnixFileMode?)null : IOFile.GetUnixFileMode(configurationFile);
            AtomicFileWriter.WriteAllBytes(
                $"{configurationFile}.bak",
                IOFile.ReadAllBytes(configurationFile),
                UnixFileMode.UserRead | UnixFileMode.UserWrite);
            AtomicFileWriter.WriteAllText(configurationFile, yaml, mode);
        }

        [HttpPost] // nosemgrep: csharp.dotnet.security.mvc-missing-antiforgery.mvc-missing-antiforgery -- the controller-level ValidateCsrfForCookiesOnly filter validates unsafe cookie-authenticated requests.
        [Authorize(Policy = AuthPolicy.Any, Roles = AuthRole.ReadWriteOrAdministrator)]
        [Route("yaml/validate")]
        public IActionResult ValidateYamlFile([FromBody] string yaml)
        {
            if (!OptionsSnapshot.Value.RemoteConfiguration)
            {
                return Forbid();
            }

            if (yaml is null)
            {
                return BadRequest("YAML is required");
            }

            if (System.Text.Encoding.UTF8.GetByteCount(yaml) > MaxYamlValidationBytes)
            {
                return StatusCode(413, "YAML is too large");
            }

            if (!TryValidateYaml(yaml, out var error))
            {
                return Ok(error);
            }

            return Ok();
        }

        private bool TryValidateYaml(string yaml, out string error) => TryValidateYaml(yaml, out error, out _);

        /// <summary>
        ///     Validates the supplied YAML, producing both a generic, safe-to-expose-to-any-caller
        ///     <paramref name="error"/> and a <paramref name="detail"/> message with the specific
        ///     reason validation failed. <paramref name="detail"/> is only surfaced to callers that
        ///     require Administrator privileges (i.e. <see cref="UpdateYamlFile"/>), since it can
        ///     reveal details about the server's configuration/filesystem; lower-privileged callers
        ///     (e.g. <see cref="ValidateYamlFile"/>) must continue to use <paramref name="error"/> only.
        /// </summary>
        private bool TryValidateYaml(string yaml, out string error, out string detail)
        {
            error = string.Empty;
            detail = string.Empty;

            try
            {
                var options = NormalizeCompatibilityYaml(yaml).FromYaml<Options>();

                if (options is null)
                {
                    return true;
                }

                if (!options.TryValidate(out var result))
                {
                    detail = result.GetResultString();
                    Log.Warning("Configuration validation failed: {Message}", detail);
                    error = "Invalid YAML configuration";
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Configuration validation failed");
                error = "Invalid YAML configuration";
                detail = ex.Message;

                return false;
            }

            return true;
        }

        private static string NormalizeCompatibilityYaml(string yaml)
        {
            var stream = new YamlStream();

            using (var reader = new StringReader(yaml))
            {
                stream.Load(reader);
            }

            if (stream.Documents.Count == 0 || stream.Documents[0].RootNode is not YamlMappingNode root)
            {
                return yaml;
            }

            var changed = false;
            changed |= NormalizeTopLevelAlias(root, "global", "transfers");
            changed |= NormalizeTopLevelAlias(root, "integration", "integrations");
            changed |= DhtPolicyYaml.NormalizeForValidation(root);
            changed |= NormalizeLegacyShares(root);
            changed |= NormalizeNestedGlobalLimits(root);
            changed |= NormalizeTransfersGroups(root);

            if (!changed)
            {
                return yaml;
            }

            using var writer = new StringWriter();
            stream.Save(writer, assignAnchors: false);
            return writer.ToString();
        }

        private static bool NormalizeTopLevelAlias(YamlMappingNode root, string legacyName, string canonicalName)
        {
            if (!TryGetMappingChild(root, legacyName, out var legacyKey, out var legacyValue))
            {
                return false;
            }

            if (TryGetMappingChild(root, canonicalName, out _, out var canonicalValue))
            {
                if (canonicalValue is YamlMappingNode canonicalMap && legacyValue is YamlMappingNode legacyMap)
                {
                    MergeMissingYamlChildren(canonicalMap, legacyMap);
                }

                root.Children.Remove(legacyKey);
                return true;
            }

            root.Children.Remove(legacyKey);
            root.Children.Add(new YamlScalarNode(canonicalName), legacyValue);
            return true;
        }

        private static bool NormalizeLegacyShares(YamlMappingNode root)
        {
            if (!TryGetMappingChild(root, "shares", out var sharesKey, out var sharesValue) ||
                sharesValue is not YamlSequenceNode)
            {
                return false;
            }

            var shares = new YamlMappingNode();
            shares.Children.Add(new YamlScalarNode("directories"), sharesValue);
            root.Children.Remove(sharesKey);
            root.Children.Add(sharesKey, shares);
            return true;
        }

        private static bool NormalizeNestedGlobalLimits(YamlMappingNode root)
        {
            if (!TryGetMappingChild(root, "transfers", out _, out var transfersNode) ||
                transfersNode is not YamlMappingNode transfers ||
                !TryGetMappingChild(transfers, "upload", out _, out var uploadNode) ||
                uploadNode is not YamlMappingNode upload ||
                !TryGetMappingChild(upload, "limits", out var uploadLimitsKey, out var uploadLimitsNode))
            {
                return false;
            }

            if (TryGetMappingChild(transfers, "limits", out _, out var limitsNode) &&
                limitsNode is YamlMappingNode limits &&
                uploadLimitsNode is YamlMappingNode uploadLimits)
            {
                MergeMissingYamlChildren(limits, uploadLimits);
            }
            else if (!TryGetMappingChild(transfers, "limits", out _, out _))
            {
                transfers.Children.Add(new YamlScalarNode("limits"), uploadLimitsNode);
            }

            upload.Children.Remove(uploadLimitsKey);
            return true;
        }

        private static bool NormalizeTransfersGroups(YamlMappingNode root)
        {
            if (!TryGetMappingChild(root, "transfers", out _, out var transfersNode) ||
                transfersNode is not YamlMappingNode transfers ||
                !TryGetMappingChild(transfers, "groups", out var transfersGroupsKey, out var transfersGroupsNode))
            {
                return false;
            }

            transfers.Children.Remove(transfersGroupsKey);

            if (TryGetMappingChild(root, "groups", out _, out var rootGroupsNode))
            {
                if (rootGroupsNode is YamlMappingNode rootGroups && transfersGroupsNode is YamlMappingNode transfersGroups)
                {
                    MergeMissingYamlChildren(rootGroups, transfersGroups);
                }
            }
            else
            {
                root.Children.Add(new YamlScalarNode("groups"), transfersGroupsNode);
            }

            return true;
        }

        private static void MergeMissingYamlChildren(YamlMappingNode target, YamlMappingNode source)
        {
            foreach (var child in source.Children.ToArray())
            {
                var name = (child.Key as YamlScalarNode)?.Value;
                if (name is not null && TryGetMappingChild(target, name, out _, out var existing))
                {
                    if (existing is YamlMappingNode existingMap && child.Value is YamlMappingNode childMap)
                    {
                        MergeMissingYamlChildren(existingMap, childMap);
                    }

                    continue;
                }

                target.Children.Add(child.Key, child.Value);
            }
        }

        private static bool TryGetMappingChild(
            YamlMappingNode mapping,
            string name,
            out YamlNode key,
            out YamlNode value)
        {
            var normalizedName = NormalizeYamlKey(name);

            foreach (var child in mapping.Children)
            {
                if (child.Key is YamlScalarNode scalar && NormalizeYamlKey(scalar.Value) == normalizedName)
                {
                    key = child.Key;
                    value = child.Value;
                    return true;
                }
            }

            key = null!;
            value = null!;
            return false;
        }

        private static string NormalizeYamlKey(string? value)
            => (value ?? string.Empty).Replace("_", string.Empty).Replace("-", string.Empty).ToLowerInvariant();

        private static string RedactConfigurationDebugView(string debugView)
        {
            return Regex.Replace(
                debugView ?? string.Empty,
                @"(?im)^(\s*[^=\r\n]*(?:password|passwd|pwd|secret|token|apikey|api_key|key)\s*=\s*).*$",
                "$1*****");
        }
    }
}
