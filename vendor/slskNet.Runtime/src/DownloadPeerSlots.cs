// <copyright file="DownloadPeerSlots.cs" company="slskdN Team">
//     Copyright (c) slskdN Team. All rights reserved.
//     SPDX-License-Identifier: GPL-3.0-only
// </copyright>

namespace Soulseek
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    ///     Accounts for requested files and their sizes independently for each peer.
    /// </summary>
    internal sealed class DownloadPeerSlots
    {
        private readonly object sync = new();
        private readonly Dictionary<string, Peer> peers = new(StringComparer.OrdinalIgnoreCase);
        private readonly int fileLimit;
        private readonly long byteLimit;

        internal DownloadPeerSlots(int fileLimit, long byteLimit)
        {
            this.fileLimit = fileLimit == 0 ? int.MaxValue : fileLimit;
            this.byteLimit = byteLimit == 0 ? long.MaxValue : byteLimit;
        }

        internal async Task<IDisposable> AcquireAsync(string username, long size, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // A single file larger than the configured budget can run alone.
            var lease = new Lease(this, username, Math.Min(size, byteLimit));
            Peer peer;
            LinkedListNode<Lease> waiting;
            lock (sync)
            {
                if (!peers.TryGetValue(username, out peer))
                {
                    peer = new Peer();
                    peers.Add(username, peer);
                }

                waiting = peer.Waiting.AddLast(lease);
                GrantWaiting(username, peer);
            }

            using (cancellationToken.Register(() => Cancel(waiting, peer)))
            {
                await lease.Ready.Task.ConfigureAwait(false);
            }

            return lease;
        }

        private void Cancel(LinkedListNode<Lease> waiting, Peer peer)
        {
            lock (sync)
            {
                // If admission has already won the race, disposal releases the lease.
                if (waiting.List == null)
                {
                    return;
                }

                peer.Waiting.Remove(waiting);
                waiting.Value.Ready.TrySetCanceled();
                GrantWaiting(waiting.Value.Username, peer);
            }
        }

        private void Release(Lease lease)
        {
            lock (sync)
            {
                var peer = peers[lease.Username];
                peer.Files--;
                peer.Bytes -= lease.Bytes;
                GrantWaiting(lease.Username, peer);
            }
        }

        private void GrantWaiting(string username, Peer peer)
        {
            while (peer.Waiting.First != null && peer.Files < fileLimit)
            {
                var next = peer.Waiting.First.Value;
                if (next.Bytes > byteLimit - peer.Bytes)
                {
                    break;
                }

                peer.Waiting.RemoveFirst();
                peer.Files++;
                peer.Bytes += next.Bytes;
                next.Ready.SetResult(true);
            }

            if (peer.Files == 0 && peer.Waiting.Count == 0)
            {
                peers.Remove(username);
            }
        }

        private sealed class Peer
        {
            internal int Files { get; set; }

            internal long Bytes { get; set; }

            internal LinkedList<Lease> Waiting { get; } = new();
        }

        private sealed class Lease : IDisposable
        {
            private DownloadPeerSlots owner;

            internal Lease(DownloadPeerSlots owner, string username, long bytes)
            {
                this.owner = owner;
                Username = username;
                Bytes = bytes;
            }

            internal string Username { get; }

            internal long Bytes { get; }

            internal TaskCompletionSource<bool> Ready { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

            public void Dispose() => Interlocked.Exchange(ref owner, null)?.Release(this);
        }
    }
}
