// <copyright file="SharePathGuardTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Shares;

using System.IO;
using slskd.Shares;
using Xunit;

public class SharePathGuardTests
{
    [Fact]
    public void IndexedFiles_MustStillBeInsideANonExcludedShare()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var library = root.CreateSubdirectory("Music");
            var hidden = library.CreateSubdirectory("Private");
            var allowed = Path.Combine(library.FullName, "allowed.txt");
            var excluded = Path.Combine(hidden.FullName, "excluded.txt");
            var outside = Path.Combine(root.CreateSubdirectory("Music-old").FullName, "outside.txt");
            foreach (var path in new[] { allowed, excluded, outside }) File.WriteAllText(path, "fixture");

            var shares = new[] { "[Collection]" + library.FullName, "-" + hidden.FullName };
            Assert.Equal(allowed, SharePathGuard.NormalizeAbsolutePathWithinConfiguredShares(allowed, shares));
            Assert.Null(SharePathGuard.NormalizeAbsolutePathWithinConfiguredShares(excluded, shares));
            Assert.Null(SharePathGuard.NormalizeAbsolutePathWithinConfiguredShares(outside, shares));
            Assert.Null(SharePathGuard.NormalizeAbsolutePathWithinConfiguredShares(allowed, null));
        }
        finally
        {
            root.Delete(true);
        }
    }
}
