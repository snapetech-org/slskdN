// <copyright file="SoulseekSearchExclusions.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Search;

using System.Collections.Generic;
using System.Linq;

/// <summary>
///     The latest excluded phrases announced by the Soulseek server.
/// </summary>
public sealed class SoulseekSearchExclusions
{
    private volatile IReadOnlyList<string> phrases = [];

    public IReadOnlyList<string> Phrases => phrases;

    internal void Replace(IEnumerable<string> announcedPhrases)
        => phrases = announcedPhrases.ToList().AsReadOnly();
}
