// <copyright file="DhtPolicyYaml.cs" company="slskd Team">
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
namespace slskd.Core.API;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using YamlDotNet.Core;
using YamlDotNet.RepresentationModel;

/// <summary>Edits just the two DHT switch values without reserializing the operator's file.</summary>
internal static class DhtPolicyYaml
{
    // Same normalization as YamlConfigurationProvider, including the Options.DhtRendezvous alias.
    private static string Normalize(string key) =>
        key.Replace("_", string.Empty).Replace("-", string.Empty).ToLowerInvariant();

    internal static YamlNode? Find(YamlMappingNode mapping, params string[] names)
    {
        var matches = mapping.Children
            .Where(pair => pair.Key is YamlScalarNode { Value: string key } && names.Contains(Normalize(key)))
            .Select(pair => pair.Value).Take(2).ToArray();
        if (matches.Length > 1 || matches.Any(value => !value.Anchor.IsEmpty))
        {
            throw new InvalidDataException("Ambiguous or anchored DHT settings");
        }

        return matches.SingleOrDefault();
    }

    // Only rewrite the temporary validation tree. Persist the original text.
    internal static bool NormalizeForValidation(YamlMappingNode root)
    {
        var section = Find(root, "dht", "dhtrendezvous");
        if (section == null)
        {
            return false;
        }

        var changed = Rename(root, section, "dht");
        if (section is YamlMappingNode settings)
        {
            foreach (var property in typeof(slskd.DhtRendezvous.DhtRendezvousOptions).GetProperties().Where(p => p.CanWrite))
            {
                var value = Find(settings, Normalize(property.Name));
                if (value != null)
                {
                    changed |= Rename(settings, value, YamlDotNet.Serialization.NamingConventions.UnderscoredNamingConvention.Instance.Apply(property.Name));
                }
            }
        }

        return changed;
    }

    private static bool Rename(YamlMappingNode mapping, YamlNode value, string name)
    {
        var key = mapping.Children.First(pair => ReferenceEquals(pair.Value, value)).Key;
        if (key is YamlScalarNode scalar && scalar.Value == name)
        {
            return false;
        }

        mapping.Children.Remove(key);
        mapping.Add(name, value);
        return true;
    }

    internal static bool Read(YamlNode? node, bool fallback)
    {
        if (node is null)
        {
            return fallback;
        }

        return node is YamlScalarNode scalar && bool.TryParse(scalar.Value, out var value)
            ? value
            : throw new InvalidDataException("Expected a DHT boolean");
    }

    internal static string Update(string source, YamlMappingNode root, YamlMappingNode? section, bool enabled, bool lanOnly)
    {
        var edits = new List<(int Start, int Length, string Replacement)>();
        var missing = new List<string>();
        var newline = source.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        foreach (var (key, value) in new[] { ("enabled", enabled), ("lan_only", lanOnly) })
        {
            var scalar = section == null ? null : Find(section, Normalize(key));
            var text = value ? "true" : "false";
            if (scalar == null)
            {
                missing.Add($"{key}: {text}");
            }
            else
            {
                Read(scalar, false);
                edits.Add((checked((int)scalar.Start.Index), checked((int)(scalar.End.Index - scalar.Start.Index)), text));
            }
        }

        if (missing.Count > 0)
        {
            var target = section ?? root;
            var fields = string.Join(", ", missing);
            if (section == null)
            {
                fields = $"dht: {{{fields}}}";
            }

            if (target.Style == YamlDotNet.Core.Events.MappingStyle.Flow)
            {
                edits.Add((checked((int)target.Start.Index + 1), 0, fields + (target.Children.Count > 0 ? ", " : string.Empty)));
            }
            else if (target.Children.Count == 0)
            {
                edits.Add((source.Length, 0, (source.Length > 0 ? newline : string.Empty) + fields + newline));
            }
            else
            {
                var first = target.Children.First().Key.Start;
                var indent = new string(' ', checked((int)first.Column - 1));
                var insert = section == null ? fields : string.Join(newline + indent, missing);
                edits.Add((checked((int)first.Index), 0, insert + newline + indent));
            }
        }

        foreach (var edit in edits.OrderByDescending(item => item.Start))
        {
            source = source.Remove(edit.Start, edit.Length).Insert(edit.Start, edit.Replacement);
        }

        var check = new YamlStream();
        check.Load(new StringReader(source));
        if (check.Documents.Count != 1 || check.Documents[0].RootNode is not YamlMappingNode updated ||
            Find(updated, "dht", "dhtrendezvous") is not YamlMappingNode saved ||
            Read(Find(saved, "enabled"), !enabled) != enabled ||
            Read(Find(saved, "lanonly"), !lanOnly) != lanOnly)
        {
            throw new InvalidDataException("Cannot verify the saved DHT settings");
        }

        return source;
    }
}
