# Package Smoke Validation

`packaging/smoke/package-smoke` validates post-release package channels by installing from the public channel and writing evidence:

```bash
packaging/smoke/package-smoke slskdn container-ghcr 2026042900-slskdn.202
```

The driver emits `evidence.json`, `junit.xml`, and logs under `artifacts/package-smoke/`.
The manual GitHub workflow runs the archive version check and container health
check on disposable GitHub-hosted runners. Container checks bind the Web UI to
loopback, provide a one-run password through a private temporary env file, and
wait for `/health/ready` to return HTTP 200. Logs are not printed because application
startup diagnostics may contain operator-sensitive information.

Other channels in the driver still need a dedicated runner and post-install
acceptance path. A metadata parse or successful `--version` command does not
count as a full install or service smoke test.

Channels currently wired: `github-archive`, `container-ghcr`, `container-dockerhub`, `aur`, `aur-bin`, `copr`, `ppa`, `snap`, `chocolatey`, `winget`, `homebrew`, `nix`, `flatpak`, `helm`, `unraid`, `proxmox-lxc`, and `synology-spk`.

## Public release 2026121619-slskdn.362

On 2026-12-30 all 11 files matched the release checksum list. The
[verification manifest](../../docs/dev/verification-362.json) records source,
digests, commands and test depth. The six ZIPs contain the expected launcher
at the root. Use `./slskd --version` on Linux and macOS or
`.\slskd.exe --version` in Windows PowerShell. Both Linux x64 archives passed the version check. Both amd64 container pulls reported the same digest
and passed readiness. This release predates the new installer checks.
The published Jammy package has missing native libraries. The Docker Hub [catalog check](../catalogs/README.md#catalog-isolation-check-on-2026-12-30)
verified login with explicit credentials. Other logins, transfers, upgrades
and rollback are unqualified.

To repeat from a disposable native Linux x64 host, run

```bash
tag=v2026121619-slskdn.362
# For Linux glibc x64 only. Change the digest to match your exact target.
PACKAGE_SMOKE_ARCHIVE_SHA256=6b3093b6fdfdc6ca31dba18d02858b4be5c3ce80a2370104980b27d99c307e4a \
packaging/smoke/package-smoke slskdn github-archive "$tag" --arch amd64
packaging/smoke/package-smoke slskdn container-ghcr "${tag#v}" --arch amd64
packaging/smoke/package-smoke slskdn container-dockerhub "${tag#v}" --arch amd64
```

Archive checks use the host OS, libc and CPU. Supported selectors are
Linux glibc and macOS on x64 or arm64, plus Linux musl and Windows on x64.
Use a matching runner. To check the selector without executing binaries, run
`bash scripts/test-package-targets.sh /absolute/path/to/downloaded-zips`.
Use the PPA or COPR channel for repository testing on disposable hosts.
Before any upgrade, retain the previous immutable package and a matching
offline copy of configuration and databases. Restore them together on an
isolated host before reconnecting. No downgrade of migrated databases has
been established.
