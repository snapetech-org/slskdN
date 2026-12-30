// <copyright file="DownloadJobTracker.cs" company="slskd Team">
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
namespace slskd.Transfers.MultiSource;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

/// <summary>Atomically moves active jobs to bounded, peer-free completion summaries.</summary>
internal sealed class DownloadJobTracker
{
    private const int HistoryLimit = 128;
    private readonly List<Summary> history = new();

    internal ConcurrentDictionary<Guid, MultiSourceDownloadStatus> Active { get; } = new();

    internal bool TryStart(MultiSourceDownloadStatus status)
    {
        lock (history)
        {
            if (!Active.TryAdd(status.Id, status))
            {
                return false;
            }

            history.RemoveAll(entry => entry.Id == status.Id);
            return true;
        }
    }

    internal void Finish(MultiSourceDownloadStatus status, MultiSourceDownloadResult result)
    {
        lock (history)
        {
            if (!Active.TryRemove(new KeyValuePair<Guid, MultiSourceDownloadStatus>(status.Id, status)) || !result.Success)
            {
                return;
            }

            if (history.Count == HistoryLimit)
            {
                history.RemoveAt(0);
            }

            // Never retain names, paths, peer timeouts, fingerprints or mutable result objects.
            history.Add(new Summary(status.Id, status.FileSize, result.BytesDownloaded,
                status.TotalChunks, status.CompletedChunks, result.CompletionMethod));
        }
    }

    internal MultiSourceDownloadStatus? Get(Guid id)
    {
        lock (history)
        {
            if (Active.TryGetValue(id, out var active))
            {
                return active;
            }

            var summary = history.FindLast(item => item.Id == id);
            if (summary == null)
            {
                return null;
            }

            return new MultiSourceDownloadStatus
            {
                Id = id,
                FileSize = summary.Size,
                BytesDownloaded = summary.Bytes,
                TotalChunks = summary.Chunks,
                CompletedChunks = summary.Completed,
                State = MultiSourceDownloadState.Completed,
                CompletionMethod = summary.Method,
            };
        }
    }

    private sealed record Summary(Guid Id, long Size, long Bytes, int Chunks, int Completed, string? Method);
}
