# Policy extraction checks

The transfer tracker tests exercise duplicate work, retry, eviction and snapshots.
Player tests cover cleanup when the component unmounts. Admin policy tests cover
YAML key and scalar types, numeric-looking secrets and clearing stale DHT settings.
The local run passed 1,430 Web tests and 825 selected backend tests without skips.

## Release build comparison

On Linux with .NET SDK 11.0.101, start each Release build twice per setting with
a fresh tmpfs profile and 2,000 synthetic files. Restrict networking to loopback,
disable connection and version checks, and poll the session endpoint for readiness.
Measure resident memory five seconds later. Toggle DHT, Mesh, Streaming,
CollectionsSharing, MeshParallelSearch, MeshPublishAvailability, IdentityFriends,
Solid, Pods, SocialFederation and MultiSourceDownloads together.

| Revision | Features | Ready (seconds) | Resident (MiB) |
| --- | --- | --- | --- |
| f9857f317 | Off | 2.029, 1.705 | 287.8, 298.9 |
| b8efa89c4 | Off | 1.911, 1.762 | 286.2, 310.6 |
| f9857f317 | On | 2.037, 1.731 | 316.6, 301.0 |
| b8efa89c4 | On | 1.738, 2.127 | 321.5, 320.2 |

The enabled samples used more memory after the change. Two starts per setting
cannot establish a sustained change or isolate its cause.

| Comparison | JS and CSS bytes | Sum of individually gzipped files |
| --- | --- | --- |
| Earlier tracker and player work, 46cef066d to 5b8f1da36 | 4,338,251 to 4,346,774 | 1,085,113 to 1,088,195 |
| Admin policy, f9857f317 to b8efa89c4 | 4,346,774 to 4,347,060 | 1,088,195 to 1,088,296 |

The admin policy extraction added 101 compressed bytes across 100 files.
