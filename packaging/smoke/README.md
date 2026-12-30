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

Channels currently wired: `github-archive`, `deb`, `rpm`, `container-ghcr`, `container-dockerhub`, `aur`, `aur-bin`, `copr`, `ppa`, `snap`, `chocolatey`, `winget`, `homebrew`, `nix`, `flatpak`, `helm`, `unraid`, `proxmox-lxc`, and `synology-spk`.
