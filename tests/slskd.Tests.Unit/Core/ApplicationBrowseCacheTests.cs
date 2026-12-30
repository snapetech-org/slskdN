// <copyright file="ApplicationBrowseCacheTests.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
// </copyright>
namespace slskd.Tests.Unit.Core;

using System;
using System.IO;
using System.Text;
using Xunit;

public class ApplicationBrowseCacheTests
{
    [Fact]
    public void OpenBrowseResponse_KeepsLengthAndStreamOnSameSnapshotDuringReplacement()
    {
        var tempDirectory = Path.Combine(Path.GetTempPath(), $"slskdn-browse-cache-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDirectory);

        try
        {
            var destination = Path.Combine(tempDirectory, "browse.cache");
            var replacement = Path.Combine(tempDirectory, "browse.cache.replacement");

            File.WriteAllText(destination, "old-cache", Encoding.UTF8);
            File.WriteAllText(replacement, "longer-new-cache", Encoding.UTF8);

            var original = Application.OpenBrowseResponse(destination);
            using var stream = original.Stream;

            Application.ReplaceBrowseCacheFile(replacement, destination);

            var updated = Application.OpenBrowseResponse(destination);
            using var updatedStream = updated.Stream;
            Assert.Equal(stream.Length, original.Length);
            Assert.Equal(updatedStream.Length, updated.Length);
            Assert.True(updated.Length > original.Length);

            using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: false);
            var existingReaderContents = reader.ReadToEnd();
            var replacedContents = File.ReadAllText(destination, Encoding.UTF8);

            Assert.Contains("old-cache", existingReaderContents);
            Assert.Equal("longer-new-cache", replacedContents);
        }
        finally
        {
            if (Directory.Exists(tempDirectory))
            {
                Directory.Delete(tempDirectory, recursive: true);
            }
        }
    }
}
