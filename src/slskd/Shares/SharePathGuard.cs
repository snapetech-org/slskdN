// <copyright file="SharePathGuard.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Shares;

using slskd.Common.Security;

/// <summary>
/// Applies configured share aliases and exclusions when validating indexed paths.
/// </summary>
internal static class SharePathGuard
{
    /// <summary>
    /// Normalizes a path under a configured shared root and rejects paths under excluded roots.
    /// </summary>
    /// <param name="path">The indexed path to validate.</param>
    /// <param name="directories">The configured raw share entries.</param>
    /// <returns>The normalized path when it is shared and not excluded; otherwise, null.</returns>
    public static string? NormalizeAbsolutePathWithinConfiguredShares(string? path, IEnumerable<string>? directories)
    {
        if (directories is null)
        {
            return null;
        }

        var shares = directories.Select(directory => new Share(directory)).ToArray();
        var normalizedPath = PathGuard.NormalizeAbsolutePathWithinRoots(
            path,
            shares.Where(share => !share.IsExcluded).Select(share => share.LocalPath));
        if (normalizedPath is null)
        {
            return null;
        }

        var excludedPath = PathGuard.NormalizeAbsolutePathWithinRoots(
            normalizedPath,
            shares.Where(share => share.IsExcluded).Select(share => share.LocalPath));

        return excludedPath is null ? normalizedPath : null;
    }
}
