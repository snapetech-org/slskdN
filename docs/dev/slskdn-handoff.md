# slskdN handoff

[Register](slskdn-remediation-register.md) · [Execution plan](slskdn-remediation-plan.md) · [Changes since the previous handoff](https://github.com/snapetech-org/slskdN/compare/8ccffa4c430e49e526f931f6da3dd31e7db84a20...3e1ccc335268cf19102964360522f929433c1cc1)

As of 2026-12-31, **65 verified, 19 in progress, 0 open**. All 84 findings have an implementation or investigation record. Each linked register entry gives its original evidence, priority and acceptance test. The table below gives the next observable result needed for each unfinished item.

## Delivery

The maintained source is on `remediation/slskdn-handoff`. Current default `main` at [5b63702ed](https://github.com/snapetech-org/slskdN/commit/5b63702ed8de3ae5fa873bd77fca267d4d337df7) is an ancestor; review the [current main-to-branch range](https://github.com/snapetech-org/slskdN/compare/main...remediation/slskdn-handoff). The two commits in the earlier [workflow comparison](https://github.com/snapetech-org/slskdN/compare/54b16f10d...b5b1e7201) change only GitHub workflow files and are outside both default `main` and this branch. The new application changes start after `8ccffa4c4`; review that range separately from earlier staging work. The latest published [stable release](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) predates these changes. No new shipped, disproved or deferred findings are claimed. Unavailable environments and release evidence are recorded as outstanding work below. The historical [verification report](verification-362.md) and [package manifest](verification-362.json) apply to .362 only.

On 7287cabc4 all 1,487 Web UI tests passed. Three [background wake checks](browser-20261231/README.md#background-wake-and-prefixed-search) completed F46, including a prefixed Search fix at 200% zoom. The [idle transfer replay](browser-20261231/README.md#proxy-interruptions-during-an-idle-session) confirmed live recovery before and after reload. The release report now flags jobs from mixed attempts.

The [December 31 platform checks](verification-362.md#native-checks-on-december-31) cover all six published launchers, including two compatibility layers. Both [Linux Mint bases](../../packaging/linux/qualification-20261230.md#linux-mint-profile-upgrades-on-december-31) passed three local upgrade and rollback profiles each. After the Windows privacy changes the Linux Release unit suite passed 6,060 tests with zero skips. Windows-only assertions still require Windows.

Run `python3 -B scripts/check_handoff.py --since 2d3430444` with full history to compare the [original 51 unfinished findings](https://github.com/snapetech-org/slskdN/tree/2d3430444568a0afaf7a0444a582fa85a0e59a79) by ID. The report separates newly verified items, outstanding checks, reopened work and changed acceptance criteria. Add `--json` to retain the comparison and all 84 records.

The five-day interval belongs to F42 alone. It measures recovery during sustained operation on a specific build. It does not gate every release. The first 1,708 samples from December 30 at 15:24:47 to December 31 at 19:52:16 UTC all reported DHT running. They included 343 distinct announcement timestamps, 797 distinct successful-contact timestamps and zero recorded recovery attempts. Peak socket count was 17 and peak RSS was 470,646,784 bytes. The largest sampling gap was 68.02 s. The 120-hour observation remains in progress.

The [change review](change-review.json) covers all 218 commits from .362 through `fae373d18` across 12 concerns. It also covers the README link removal on main at `54b16f10d`. The [release report](../../scripts/release_evidence.py) also reads explicit review trailers on later changes. It distinguishes required procedures from recorded CI results. The full Web UI run on Node 26.15.0 passed 1,475 tests across 217 files. The Linux startup and options selection passed 54 tests.

### What the counts mean

- **Verified** covers the checked acceptance cases. The register identifies the tested scope.
- **Implemented, awaiting independent evidence** includes interface and guide changes that require real operators, native platforms or published packages. These stay in progress.
- **Still under development** includes sustained workload and recovery checks. These also stay in progress.
- **Blocked evidence** includes the unpublished candidate, unavailable native targets and the unfinished observation interval. The register records the last evidence. The remaining checks table gives the next test and its prerequisite.
- **Shipped** is recorded by version and digest only. No item in this change set is counted as newly shipped. No finding has been reclassified as disproved or deferred in this pass.

Use `python3 scripts/check_handoff.py --json` for one record per ID with its acceptance criteria, evidence and remaining task. The check rejects mismatched priorities, work packages and states.

## Local verification

The [December 31 browser checks](browser-20261231/README.md) include six active load cases, five disconnects, prefixed login and recovery, keyboard controls and six narrow layouts. All 53 path and startup tests and 1,478 Web UI tests passed. The production bundle check covered 100 assets. F51 met its performance limits. F77 met the catalog count, review labeling and screenshot criteria. Fluent speakers still need to review the machine drafts before any translation quality claim.

The [network profile test](../../scripts/test-network-profile.py) uses the Web editor transformation and a private loopback namespace. Start with all seven native switches enabled. Applying the reduction profile leaves SongID independent. Disabling SongID separately leaves no enabled switches. Restoring the original profile returns all seven. This requires a Release daemon build and installed Web dependencies.

The December 30 Linux x64 check passed 940 selected backend tests without skips and 1,461 Web UI tests across 215 files. The backend selection included transfers, migrations, profiles, network controller, DHT, integration, configuration and feature gate tests. ESLint passed on the modified Web files. [Network activity semantics](../runtime-feature-gating.md#explicit-reduction-profile) describe the operations observed and their expiry.

[Active migration checks](../../packaging/linux/qualification-20261230.md#active-transfer-migration) verified four upgrade and rollback pairs, including two interrupted upstream restores.

[Linux installer qualification](../../packaging/linux/qualification-20261230.md#installer-upgrades-and-recovery) covers both APT paths, clean and migrated profiles, 24 interruption checks and eight local peer transfers. The harness simulated systemctl. The guarded installer has not shipped.

The slskdN maintainer can repeat the checks below on Linux x64. Test results cover the code in [021d5f0a8](https://github.com/snapetech-org/slskdN/commit/021d5f0a847118368a8adaaea97891bef30ce199) and [0282aab9a](https://github.com/snapetech-org/slskdN/commit/0282aab9ade4724a3d3de16b13e55b33729c9a78). The latest backend and Web results include [advertising telemetry](https://github.com/snapetech-org/slskdN/commit/41e8cfcc3d538a43bb4b5ddcbb6c58f7335a67bb) and [snapshot recovery](https://github.com/snapetech-org/slskdN/commit/d7d506d8be1fa447fa94a68bd70cb46aeaa4dfc4). These are local results. The catalog and smoke checks separately identify the public artifacts they exercised.

| Check | Observed result |
| --- | --- |
| Web, Vitest, Node 26.15.0 | 1,450 passed across 215 files in 42.56 s. ESLint passed for the changed App, Search and Network files. Production build passed the size check for all 100 assets. |
| Release unit tests, .NET SDK 11.0.101 | 6,016 passed in 80 s, zero failed or skipped. |
| Regression selection | 825 passed in 32 s, zero failed or skipped. All nine required classes passed the [TRX check](../../scripts/summarize-dotnet-trx.py). This subset overlaps the full run. |
| Clean build | [2,365 distinct warnings](build-warnings.md), zero new diagnostics. Six warning and result-check fixtures passed. |
| Deployment | Four negative fixtures passed. Both charts rendered. All 48 starts passed in a loopback-only namespace using the launcher, twelve settings, two values each and two charts. The daemon used real bind mounts. No cluster or external NAT was involved. |
| Installation and maintenance | 26 install sources checked, including YunoHost generator inputs. Package metadata passed. The inventory covers 51 user features, six engineering controls, six designs and one separate handoff. |

```bash
pnpm install --frozen-lockfile
pnpm --filter @slskdn/web exec vitest run --maxWorkers=6
dotnet test tests/slskd.Tests.Unit -c Release
python3 -B scripts/test_helm_bindings.py
python3 scripts/check-helm-config-bindings.py
unshare --map-current-user --keep-caps -nm sh -c 'ip link set lo up && python3 scripts/test-helm-runtime.py --mounted'
unshare --map-current-user --keep-caps -n sh -c 'ip link set lo up && python3 scripts/test-helm-runtime.py --secrets'
unshare --map-current-user --keep-caps -n sh -c 'ip link set lo up && python3 scripts/test-security-guide.py'
unshare -Urnm sh -c 'ip link set lo up && python3 scripts/test-storage-review.py'
unshare --map-current-user --keep-caps -n sh -c 'ip link set lo up && ip route add 224.0.0.0/4 dev lo src 127.0.0.1 && python3 -B scripts/test-lan-activity.py'
python3 -B scripts/test-network-profile.py
bash scripts/test-package-smoke-stages.sh
python3 -B scripts/test_release_evidence.py
python3 scripts/check_install_notices.py
python3 scripts/check-feature-inventory.py
python3 scripts/check_handoff.py
bash scripts/check-remediation-baseline.sh
```

For an intentional environment binding change, run
`UPDATE_SLSKDN_BINDINGS=1 dotnet test tests/slskd.Tests.Unit -c Release --filter FullyQualifiedName~DeploymentBindingTests`.
Review the [schema diff](../../config/environment-bindings.json) before accepting it. Seven names bind multiple paths. The provider records no configuration values in the schema. The launcher applies the umask separately.

The settings and UI changes require no credential or package identity conversion. For a database upgrade, save the entire stopped profile and follow [migration recovery](../migrations.md). Keep a pending marker with its matching backup set. Revert the UI with its catalogs and the provider with its schema and tests. Recheck the previous configuration on a copy before reverting a deployed binary. See [restore guidance](../migration/backup.md).

### Offline checks on December 30

The [catalog test](../../packaging/catalogs/README.md#catalog-isolation-check-on-2026-12-30) used the published .362 amd64 image in separate host and client network namespaces. A second smoke run used the pinned Docker Hub image on an internal network with no published ports. It passed version, readiness, first login and cleanup. Archive smoke ran the pinned Linux glibc x64 ZIP and rejected a deliberately wrong digest before extraction. Those checks used no upgrade or external router.

A separate [Linux glibc x64 run](archive-transfer-linux-x64-362.json) used checksum-pinned public .361 and .362 archives. Both transferred 2 MiB with matching bytes. The .362 receiver reopened the .361 profile and retained the completed transfer ID, status and contents. See the [repeat instructions](../../packaging/smoke/README.md#linux-archive-transfer-and-profile-upgrade).

The two charts each passed four login checks on a retained profile. First login used the configured Secret, restart retained it, rotation rejected the old password, and restoring the original reference rejected the rotated password. The peer credential never granted Web access. These checks resolve rendered Secret references locally. They cover the chart and daemon contract without a Kubernetes control plane.

### Read-only collections and repairs

The December 31 repair revision passed 6,069 backend tests, 1,484 Web UI tests and the production Web build. The [staging tests](../../tests/slskd.Tests.Unit/Transfers/MultiSource/MultiSourceDownloadServiceFailoverTests.cs) also ran with a synthetic 20-second FLAC supplied via `SLSKDN_TEST_REPAIR_FLAC`. FFmpeg and Chromaprint processed the staged bytes. The AcoustID client received simulated HTTP responses. A matching recording replaced the destination. A missing or different recording left the previous bytes intact. Request metadata alone could not verify the file. The album tests rejected unverified or mismatched success responses. Native Windows and a complete repair with live providers remain outstanding.

The Release suite passed 6,047 tests with no skips. The December 30 replay used an offline x86-64 KVM guest with Linux 7.3.11, four virtual CPUs and a fresh disk snapshot for each boot. Ext4, XFS, Btrfs, NTFS3, exFAT and tmpfs all passed. NTFS3 here is the Linux driver. Windows ACLs, macOS filesystems and NAS mounts need separate checks.

- The [peer test](../../scripts/test-storage-peer.py) ran two Release daemons and private Soulfind on loopback. The sender scanned a read-only bind mount. The receiver browsed it and downloaded one synthetic WAV with 2 MiB of samples. The test compared the bytes and checked the source tree again after daemon shutdown. Relative paths, SHA-256, modes, ownership and modification times matched on every filesystem.
- The [replacement tests](../../tests/slskd.Tests.Unit/Transfers/MultiSource/MultiSourceDownloadServiceFailoverTests.cs) supplied synthetic peer streams to the real transfer service. A valid file replaced the old copy. A mismatched hash left the old bytes intact. The [concurrency test](../../tests/slskd.Tests.Unit/Common/Security/ContentSafetyTests.cs) published 64 replacements and discarded 64 partial files under one root. Before the fix, concurrent writers could fail to create the parent, or cleanup could remove it during path validation on ext4 and NTFS3. Three consecutive boots passed all six filesystems after the fix. A fourth boot added the live peer test above.
- The [repair tests](../../tests/slskd.Tests.Unit/LibraryHealth/LibraryHealthRemediationServiceTests.cs) used simulated metadata, search and download results. Success required both tracks. Failed or throwing downloads failed the batch. A missing recording, duplicate destination or competing claim prevented any download from starting. The guest also checked both the read-only path and its writable backing alias against the repair guard. A separate SQLite test checked rollback of a competing claim and rejection of another job's completion. This does not exercise public metadata providers or prove that partially downloaded albums roll back as one transaction.

To repeat the live check, put Soulfind from the [pinned fixture](../../scripts/test-core-soulseek-journeys.sh) on PATH. Build the daemon in Release mode. Use a disposable mount with space for a library, staging and downloads. The script creates and removes only its own temporary directories. The guest used a separate tmpfs for profiles. A Linux host with user namespaces, Python, PyYAML, iproute2 and util-linux can run the same check with a mounted volume as the first argument.

```bash
unshare -Urnm sh -c 'ip link set lo up && ip route add default dev lo src 127.0.0.1 &&
  python3 -B scripts/test-storage-peer.py src/slskd/bin/Release/net11.0/slskd "$1"' sh "$volume"
```

### Peer forwarding

The [isolated peer test](../../scripts/test-peer-service.sh) applied each rendered Service to K3s v1.34.4+k3s1 with kube-proxy v1.34.4. A fixture supplied the EndpointSlice from the Deployment's named ports and checked the selector. The Release daemon, router and external peer ran in separate Linux network namespaces. No packets left the fixture. This checks Service routing independently of pod scheduling, CNI policy enforcement and a native TrueNAS install.

Both charts passed TCP and UDP on 50300, then TCP on 2247 and UDP on 50444. The test checked socket ownership and asked a private Soulfind server for the daemon's advertised TCP endpoint. A second peer connected there through NAT and received a matching DHT response from the forwarded UDP port. The custom case uses the same DHT port in the Service and mounted YAML. See the [router example](../../packaging/helm/slskdn/README.md#peer-forwarding-example).

To repeat on Linux, build src/slskd in Release mode and run `PATH="$tools:$PATH" bash scripts/test-peer-service.sh` as an ordinary user. Put kube-proxy and the Soulfind executable from the [journey fixture](../../scripts/test-core-soulseek-journeys.sh) in `$tools`. Install K3s with /etc/rancher present, Helm, Python with PyYAML, iproute2, iptables and util-linux. The kernel must permit unprivileged user and network namespaces. The wrapper starts its own disposable control plane.

### Chart transfers

The [transfer test](../../scripts/test-chart-transfers.py) used the Release daemon, actual chart environment values, read-only bind mounts and separate writable staging and download mounts. Each case browsed the read-only share, queued one random 2 MiB file and compared the final bytes. The opposite limit stayed at 2,048 KiB/s. Rates include queue setup and the final move. Each rate had to fall within 65–115% of its limit and increase by at least 50% on doubling the limit.

| Rendered chart | Upload 256 | Upload 512 | Download 256 | Download 512 |
| --- | ---: | ---: | ---: | ---: |
| Helm, KiB/s | 239.8 | 456.0 | 241.6 | 450.3 |
| TrueNAS, KiB/s | 241.5 | 466.8 | 244.3 | 452.4 |

For a repeat, use the Soulfind image pinned in the [journey script](../../scripts/test-core-soulseek-journeys.sh) on TCP 2242 in a disposable network namespace with only loopback. Set the namespace's default route to device `lo` with source `127.0.0.1` so Soulfind can resolve its own address without an external route. Run the Python test as the build user in that namespace with a private user and mount namespace and permission to bind-mount temporary paths. Run once without flags for rates and again with `--queue` for contention. Do not change the host route table.

The [discovery check](../../scripts/test-mesh-discovery.py) uses the same two-peer harness. Both daemons skipped public DHT. A known Soulseek peer browsed and downloaded the 2 MiB file byte for byte. Only the peer with `mesh.enable_stun` enabled sent a binding request to the isolated STUN listener, even with the inverse `dht.enable_stun` values. The dashboard reported the configured direct, Tor and I2P switches on both peers and indicated that QUIC support was unavailable on this host. These settings describe configuration. No external Tor or I2P circuits were used. [Local advertisement](../../scripts/test-lan-activity.py) was observed only with both identity and advertising enabled.

The four-peer queue case set two download slots, one per user and one additional remote queue request. A slow uploader had its single slot occupied. While its second request waited remotely, a different uploader with two slots could send only one file to the receiver. Cancelling the active download let the next file start. An immediate retry in the first trial was rejected during the expected peer cooldown. The repeat waited 32 seconds, sampled the remote queue throughout and retried successfully. Releasing the held upload allowed the slow file to finish. The receiver restarted with the same profile. Three success records and three matching files remained.

The [load test](../../scripts/test-library-load.py) uses the same isolated setup with `DOTNET_PROCESSOR_COUNT=4`, once with `--features off` and once with `--features on`. Each read-only library includes a small marker and a 2 MiB silent WAV in addition to the background files. It compares the tree's names, modes and contents before and after the transfer. The table shows the sender's process high-water RSS, cumulative CPU, peak sampled internet sockets and 95th-percentile authenticated application API timings. The API timings exclude browser rendering. The local test budgets are 1,536 MiB, 90 CPU seconds, 256 sockets, 1,000 ms API p95 and 120 s to complete the scan.

| Background files | Optional features | Scan complete (s) | RSS (MiB) | CPU (s) | Sockets | Idle p95 (ms) | Transfer p95 (ms) |
| ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | off | 2.43 | 318.7 | 6.27 | 8 | 4.11 | 3.40 |
| 2,000 | off | 2.90 | 309.7 | 6.77 | 8 | 3.60 | 3.20 |
| 50,000 | off | 5.37 | 372.3 | 11.35 | 8 | 5.53 | 4.59 |
| 0 | on | 2.42 | 314.0 | 6.17 | 12 | 6.08 | 3.30 |
| 2,000 | on | 2.92 | 360.7 | 6.74 | 12 | 4.55 | 3.64 |
| 50,000 | on | 5.78 | 367.1 | 12.74 | 9 | 5.94 | 5.66 |

### Retention under repeated writes

Both Linux x64 Btrfs runs used four logical processors and disposable profiles. The [replay](../../scripts/test-retention-runtime.py) seeded 12,200 transfer records and 3,200 searches. Every sample updated 200 active transfers and 200 recent searches. The scheduled sweep preserved their identities, 3,000 recent successes and 3,000 failures, marked 3,000 older successes removed, deleted 3,000 old tombstones and expired 3,000 old searches. Both databases passed SQLite integrity checks in each run.

The table shows byte changes between first and last samples. The fixture writer ran outside the daemon. Linux process I/O counters measure storage charged to each process, excluding the initial seed here. No cache-named file grew in these profiles. That observation does not measure in-memory cache allocation. One sweep per profile cannot establish long-term growth.

| Probe | Samples | Final second | DB | WAL | Disk cache | RSS | Daemon reads | Daemon writes | Fixture writes | Peak RSS |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| HTTP | 66 | 341.09 | 1,384,448 | 1,924,040 | 0 | 59,318,272 | 13,111,296 | 8,626,176 | 29,204,480 | 326,828,032 |
| HTTPS | 66 | 342.18 | 1,384,448 | 2,999,360 | 0 | 98,795,520 | 18,862,080 | 8,527,872 | 34,840,576 | 385,773,568 |

Use a disposable disk-backed `TMPDIR` with the Release daemon built, OpenSSL and Python psutil installed. The current test uses HTTPS.

```sh
DOTNET_PROCESSOR_COUNT=4 unshare --map-current-user --keep-caps -n sh -c 'ip link set lo up && python3 -B scripts/test-retention-runtime.py --churn'
```

### Live retention across three sweeps

The [two-peer replay](../../scripts/test-retention-live.py) uses the isolated Soulfind fixture described above, four logical processors, Btrfs and a disk-backed share cache with 2,000 extra files. Queue 180 one-MiB downloads from a peer capped at 128 KiB/s. The first attempt detected automatic retry replacing one failed record. The measured run explicitly disables retries and checks that setting at startup so the retention policy can be tested independently.

Each sweep expires 3,000 successes, prunes 3,000 previous tombstones and deletes 3,000 old searches. Between sweeps the fixture ages the new tombstones and adds fresh batches. All three sweeps preserved the same IDs and names for 200 active records, 3,000 recent successes, 3,000 retained failures and 200 recent searches. The replay compares each completed download to the source and checks both SQLite databases at the end.

| Seconds since enqueue | Files verified | Transfer and search DB | Their WAL | Share cache | Receiver RSS | Receiver reads | Receiver writes |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 0.0 | 0 | 7,843,840 | 9,002,264 | 1,224,760 | 394,715,136 | 0 | 69,681,152 |
| 285.71 | 35 | 9,261,056 | 11,915,104 | 1,191,992 | 406,433,792 | 8,380,416 | 428,900,352 |
| 586.62 | 73 | 9,408,512 | 10,716,184 | 1,191,992 | 449,691,648 | 12,451,840 | 769,142,784 |
| 887.32 | 111 | 9,441,280 | 12,154,064 | 1,191,992 | 470,933,504 | 21,196,800 | 1,114,394,624 |

All storage and memory columns are in bytes. Cache includes the live and backup share databases and sidecars. Linux process I/O counts are cumulative and exclude the fixture writer. The receiver peaked at 470,933,504 bytes RSS over 180 samples. The slowest server status request took 16.31 ms. This short run measures turnover and growth over three cleanup intervals. It cannot bound memory over days.

### Installer and listing review

The [installation notice checker](../../scripts/check_install_notices.py) checked 26 install sources and 19 package sources, including the generated Homebrew tap formula. The Linux preview test preserved existing configurations. The generated opt-out configuration sent zero DHT dictionaries during 45 seconds in the offline lab. The Chocolatey script printed the warning before a simulated extraction. Both .362 Linux glibc archives matched the release digests. The x64 daemon accepted both [YunoHost template choices](../../packaging/yunohost/README.md#package-status) with authenticated login under a URL prefix. The arm64 version check used QEMU 11.2 with the arm64 filesystem from the Dockerfile runtime-deps image. It did not exercise a native arm64 host.

The [public tap formula](https://github.com/snapetech-org/homebrew-slskdn/blob/76f055ec876b8f89fa1e8100197a7dd2d272c639/Formula/slskdn.rb) now uses the published `v` tag and includes the DHT disclosure and opt-out steps. All three platform URLs returned HTTP 200, and their formula hashes match the published checksum file. The slskdN release workflow uses the exact published tag and generates the same caveat on future updates; the notice checker validates the generated formula. YunoHost lint passed the manifest and package scripts but failed catalog checks because the application is absent. Other external catalog listings remain unqualified.

## Release evidence

The [December 30 archive replay](verification-362.md#archive-and-provenance-replay) covers the published .362 assets and six local cross-publishes from `256c062ae`. All 12 local launchers had the expected architecture. All 30 local notice checks and both source links per ZIP passed. The shared footer passed eight tests on Node 26.15.0. GitHub provenance remains unverified for the 13 published files. The local archives were never promoted. The [local amd64 image](image-attribution-256c062ae.json) passed version, readiness and first login with all five notices and both links present.

The [226-commit comparison](https://github.com/snapetech-org/slskdN/compare/c44b7688ae046a7e4db75304dd93886d2c41d5db...f8dfc6d6893929b9de1fccd58f2554480fcdbb6f) from .362 through f8dfc6d68 includes ten historical skip markers outside the stable metadata exception. Review these before promotion. The current candidate report for [`2c7308e741a9dc346300f6da690d2010fbc6b347`](https://github.com/snapetech-org/slskdN/commit/2c7308e741a9dc346300f6da690d2010fbc6b347) covers 276 commits and counts 12 non-metadata skips: those ten plus `248eaff85b77aaece05726c49c19b07ae4793642` and `b5b1e7201be8e52533597e996fda878104f74939`. The later PR changes have release-review mappings and do not change the skip count. Independent review and exact-main CI remain pending.

- Workflow changes at `8520c939a`, `d27531cef`, `8c3d4e268`, `c8d206e62` and `0600ec94e`.
- Documentation at `b4a0ddaa2` and `31e23a3f9`.
- Album review and mixtapes at `1ef56c784`, `500afffab` and `718fcffff`.

Run `python3 scripts/release_evidence.py v2026121619-slskdn.362` on the actual candidate for updated commit links and job results. The current branch has no main validation receipt. The [release checklist](release-checklist.md) still requires verification of the candidate and each promoted digest.

## Six-archive rehearsal

On December 31 we cross-published [76eb980e1](https://github.com/snapetech-org/slskdN/commit/76eb980e1b30dcf1ec5538d31ba534067b34e003) on Linux x64 with .NET SDK 11.0.101, Node 26.15.0 and pnpm 12.30.1. `2026123119-slskdn.363` is a local test version. No tag, public package, signature verification or attestation resulted from this run.

The [archive report](staged-76eb980e1.json) binds each ZIP digest to its [CycloneDX inventory](sbom-76eb980e1/) and both launcher architectures. Each archive matched all five attribution files, both source links and 159 Web files. Each of its 142 gzip and 142 Brotli copies decoded to the original bytes. To repeat with the matching inputs, run `python3 -B scripts/staged_archives.py 76eb980e1b30dcf1ec5538d31ba534067b34e003 SHA256SUMS archives sboms src/web/build`. Run `python3 -B scripts/test_staged_archives.py` to check the saved inventory bindings without the ZIPs.

The [runtime results](runtime-76eb980e1.json) cover six launcher version checks. Each full profile used the corresponding public .362 ZIP, upgraded to the local build and restored the offline backup under .362. The [profile test](../../scripts/test-profile-upgrade.py) checked login, loopback binding, API key access and unchanged YAML.

| Target | Environment | Upgrade and restore |
| --- | --- | --- |
| Linux glibc x64 | Native | Custom, legacy and blank passwords |
| Linux musl x64 | Alpine container | All three |
| Linux glibc ARM64 | QEMU with longer startup timeout | All three |
| macOS ARM64 | Apple silicon | All three |
| macOS x64 | Rosetta | All three |
| Windows x64 | Wine | Version only |

Linux glibc x64 and a local amd64 container each completed fresh and upgraded 2 MiB transfers with a private Soulfind fixture. Login, transfer ID, status and bytes survived upgrade. The container used the Dockerfile final stage with the extracted archive in place of the build stage. Its application tree matched the ZIP. Both bind and volume tests allowed owner login and save and denied non-owner reads of configuration, backup, credential, database and log.

The local `package-smoke` channel now records this candidate evidence by digest and rejects local receipts from public release reports. Against unpublished .363 ZIP `47f2c2a26ad509065da3fbf7d3abb09d3bad425ff36e284b7b05c2643f6b14bd`, the complete rehearsal passed first login, custom/legacy/blank profile upgrade and rollback, a 2 MiB two-peer transfer from pinned .362 (`6b3093b6fdfdc6ca31dba18d02858b4be5c3ce80a2370104980b27d99c307e4a`), and bind and volume privacy. Its `local-archive` receipt is retained outside the repository; this is not publication or exact-head release evidence.

The local .363 amd64 container image was built from the same pinned source commit as the candidate archive. The [attribution report](image-attribution-local-76eb980e1.json) confirms the exact image ID, all five license and notice files, both source URLs in the Web bundle, and the matching archive SHA-256. This local build does not establish registry publication, provenance, signing or ARM64 image contents.\n\nLocal unsigned Ubuntu packages built from the same archive passed fresh install, reinstall and removal on Jammy and Noble. Jammy also upgraded from the .362 DEB verified against the signed PPA index. The old DEB lacks `libhostfxr.so`. Noble still returned HTTP 404 for the Release file. These container checks exclude systemd boot and public replacement packages.

After this build, [96bd7ac5d](https://github.com/snapetech-org/slskdN/commit/96bd7ac5d5fc278a82ecea97ae38133de5dbc6ab) updated SignalR’s transitive ws dependency from 7.5.14 to 7.5.16. The local audit went from four high findings to zero, all 1,487 Web tests passed and the production Web tree was byte-identical. The versioned .363 notes now validate against all 95 changelog entries; Discord pagination preserved the text across seven pages, and the Matrix link was previewed locally. Public notes and announcement delivery still require publication from the final validated revision.

## Remaining checks

The work package identifies the responsible area. The slskdN maintainer coordinates review. The condition column identifies the evidence still needed. A check on one platform cannot qualify another.

| Finding | Area | Condition | Next check |
| --- | --- | --- | --- |
| [F56](slskdn-remediation-register.md#f56) | W01 | Candidate | Tie full validation, versioned notes and all six native package receipts to one candidate SHA. Windows x64 and Intel macOS still require native smoke tests. |
| [F60](slskdn-remediation-register.md#f60) | W01 | Candidate | Verify [independent review](release-checklist.md#historical-skips-after-362) for all 12 current candidate skip exceptions and attach the final candidate range report. |
| [F61](slskdn-remediation-register.md#f61) | W01 | Review | Confirm an authorized reviewer can verify an updated contribution against its actual head and read-only permissions. |
| [F13](slskdn-remediation-register.md#f13) | W02 | Platform | Repeat the [package checks](../../packaging/linux/qualification-20261230.md#ubuntu-and-fedora-packaging) on corrected public packages. Jammy .362 lacks runtime libraries and Noble has no signed index. |
| [F25](slskdn-remediation-register.md#f25) | W02 | Publication | Recheck the [public descriptions](package-listings.md) after publication and compare each transport disclosure with the installer. |
| [F26](slskdn-remediation-register.md#f26) | W03 | Operator | Observe a first-time user on native, Docker and Flatpak builds using only installer output. Compare with the [bundle login](../../packaging/smoke/README.md#flatpak-bundle-login) and automated native and Docker checks. |
| [F30](slskdn-remediation-register.md#f30) | W03 | Platform | Verify [private state](../getting-started/login.md#windows-permissions-in-source-builds) with separate Windows accounts on NTFS and NAS-specific ACLs. Docker bind, anonymous volume and NAS NFSv4.2 mode checks passed. |
| [F31](slskdn-remediation-register.md#f31) | W03 | Storage | Repeat the [collection checks](#read-only-collections-and-repairs) on Windows and complete a provider-backed repair. APFS and SMB passed with a protected source. |
| [F15](slskdn-remediation-register.md#f15) | W04 | Platform | Verify listeners, shares, login and upgrade on DSM, including a separately authorized reboot test. |
| [F42](slskdn-remediation-register.md#f42) | W05 | Duration | Complete the corrected observation on 975fe6a35. Check contact, announcement progress and recovery across the full interval. |
| [F06](slskdn-remediation-register.md#f06) | W07 | Candidate | Repeat smoke tests on each public artifact and match its candidate version, platform and digest. |
| [F22](slskdn-remediation-register.md#f22) | W07 | Candidate | Match SBOM, provenance, signing status and verification commands to each final artifact. |
| [F76](slskdn-remediation-register.md#f76) | W07 | Publication | Verify both published registry architectures, rendered About behavior and source links after promotion. The unpublished .363 Linux x64 archive and local amd64 image match all five attribution files and include both source links. |
| [F78](slskdn-remediation-register.md#f78) | W08 | Operator | Measure first-download completion with new users in compact navigation and verify reversal. |
| [F79](slskdn-remediation-register.md#f79) | W08 | Operator | Have a new operator configure credentials, skip setup and return to the checklist. |
| [F80](slskdn-remediation-register.md#f80) | W08 | Operator | Record new-user task success against the versioned synthetic desktop and mobile tour. |
| [F55](slskdn-remediation-register.md#f55) | W09 | Review | Verify live triage, identify external automation and check that public replies omit private data. |
| [F57](slskdn-remediation-register.md#f57) | W10 | Candidate | Repeat the [offline rehearsal](release-checklist.md#release-note-rehearsal) with the actual version heading and confirm published notes and announcements. |
| [F01](slskdn-remediation-register.md#f01) | W10 | Publication | Repeat the [Linux and macOS profile checks](../migration/upgrade.md#web-login-rollout-after-362) on public replacements and complete each remaining channel. |
