// <copyright file="SmartSearchFallback.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Search;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Builds tightly bounded fallback queries for Wishlist searches whose exact
/// Soulseek query appears to have been suppressed by network-side term rules.
/// </summary>
internal static class SmartSearchFallback
{
    public const int MinimumResultThreshold = 10;
    public const int MaximumFallbackQueries = 2;
    public const int FallbackTimeoutMilliseconds = 5_000;

    public static int MaximumAdditionalWaitSeconds
        => MaximumFallbackQueries * (FallbackTimeoutMilliseconds / 1_000);

    public static bool IsEnabledForSource(string source)
        => string.Equals(source, "wishlist", StringComparison.OrdinalIgnoreCase);

    public static bool NeedsFallback(
        int responseCount,
        int fileCount,
        int responseLimit = int.MaxValue,
        int fileLimit = int.MaxValue)
    {
        var responseThreshold = Math.Min(MinimumResultThreshold, responseLimit);
        var fileThreshold = Math.Min(MinimumResultThreshold, fileLimit);

        return responseCount < responseThreshold && fileCount < fileThreshold;
    }

    public static IReadOnlyList<string> CreateQueries(
        string searchText,
        IEnumerable<string>? configuredTerms = null,
        IEnumerable<string>? serverPhrases = null)
    {
        var terms = SplitTerms(searchText);
        if (terms.Length < 3 || ContainsExplicitQuerySyntax(searchText, terms))
        {
            return Array.Empty<string>();
        }

        var knownPhrases = SuppressedTermRegistry.GetAllSuppressedTerms()
            .Concat(configuredTerms ?? [])
            .Concat(serverPhrases ?? [])
            .Where(phrase => !string.IsNullOrWhiteSpace(phrase))
            .Select(SplitTerms)
            .Where(phrase => phrase.Length <= terms.Length - 2)
            .OrderByDescending(phrase => phrase.Length)
            .ToList();

        // Match whole words or contiguous phrases, preferring the longest
        // match at each position. A phrase is removed wherever it occurs.
        var matches = new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);
        for (var offset = 0; offset < terms.Length; offset++)
        {
            var phrase = knownPhrases.FirstOrDefault(candidate =>
                candidate.Length <= terms.Length - offset &&
                candidate.SequenceEqual(terms.Skip(offset).Take(candidate.Length), StringComparer.OrdinalIgnoreCase));
            if (phrase is null)
            {
                continue;
            }

            var key = string.Join(' ', phrase);
            if (!matches.TryGetValue(key, out var positions))
            {
                positions = [];
                matches.Add(key, positions);
            }

            positions.AddRange(Enumerable.Range(offset, phrase.Length));
            offset += phrase.Length - 1;
        }

        var queries = new List<string>(MaximumFallbackQueries);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // When several phrases match, try removing them together first so no
        // recognized phrase remains to suppress the initial fallback.
        if (matches.Count > 1)
        {
            AddQuery(matches.Values.SelectMany(positions => positions).ToHashSet());
        }

        foreach (var positions in matches.Values)
        {
            if (queries.Count >= MaximumFallbackQueries)
            {
                break;
            }

            AddQuery(positions.ToHashSet());
        }

        return queries;

        void AddQuery(HashSet<int> positions)
        {
            if (terms.Length - positions.Count < 2)
            {
                return;
            }

            var fallback = string.Join(' ', terms.Where((_, index) => !positions.Contains(index)));
            if (seen.Add(fallback))
            {
                queries.Add(fallback);
            }
        }
    }

    private static string[] SplitTerms(string value)
        => value.Split([' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

    private static bool ContainsExplicitQuerySyntax(string searchText, IReadOnlyList<string> terms)
    {
        if (searchText.Contains('"') || searchText.Contains('\'') || searchText.Contains('|'))
        {
            return true;
        }

        return terms.Any(term =>
            string.Equals(term, "OR", StringComparison.OrdinalIgnoreCase) ||
            term.StartsWith("-", StringComparison.Ordinal));
    }
}
