# MonoTorrent source pin

This directory contains the 11 runtime projects and shared build files from
[MonoTorrent d66fb445eceb9b81966b459439a0fae6bdf5d20f](https://github.com/alanmcgovern/monotorrent/tree/d66fb445eceb9b81966b459439a0fae6bdf5d20f)
under the [MIT license](LICENSE). The source pin is 18 commits beyond the
3.9.0-alpha.unstable.rev0000 NuGet package. It includes upstream's channel-based
DHT implementation. The .NET build uses project references so Docker and CI
build the same revision without fetching a moving branch.

## Local changes

- In MessageLoop.cs, reject responses without a 20-byte node ID before
  unregistering a query. This preserves the valid reply and timeout paths.
  KRPC errors can still complete queries without a node ID.
- Directory.Build.targets and GitInfoHelper.cs use fixed version metadata
  instead of inferring a MonoTorrent version from slskdN's Git history.
  Project references flow through to the application and tests.
- NodeId, MerkleRoot and CompactEndPoint use compiler-sized inline array spans.
  Endpoint writes are confined to the constructor.
- The application includes the MIT notice in its output.

## Refreshing

Compare the pinned commit with the next upstream release. Import the license,
version files, shared src files and src/MonoTorrent* project directories,
excluding samples, tests and the solution. Reconcile the local changes above.
Run the DhtRendezvous and MonoTorrentBitTorrentBackend tests, including
Bootstrap_MissingNodeIdDoesNotConsumePendingQuery, before updating the pin.
