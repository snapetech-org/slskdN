# Install a release archive

<!-- manual-nav -->
[Manual](../README.md) · [Choose an installation](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

Use the [release page](https://github.com/snapetech-org/slskdN/releases/latest) for the version you intend to run. Record the tag and choose the application zip, leaving the source archives alone. The [.362 asset list](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) is the baseline below.

| Host | Filename suffix | Launcher |
| --- | --- | --- |
| Windows x64 | `win-x64.zip` | `.\slskd.exe` |
| Intel Mac / Apple silicon | `osx-x64.zip` / `osx-arm64.zip` | `./slskd` |
| Linux x64 / arm64 with glibc | `linux-glibc-x64.zip` / `linux-glibc-arm64.zip` | `./slskd` |
| Linux x64 with musl | `linux-musl-x64.zip` | `./slskd` |

1. Compare the exact filename and SHA-256 digest with the release’s `SHA256SUMS.txt`. Use `sha256sum` on Linux, `shasum -a 256` on macOS or `Get-FileHash -Algorithm SHA256` in PowerShell. Stop on a mismatch. A same-release checksum detects corruption but cannot independently establish origin.
2. Extract into a new folder. On Unix, give the verified launcher execute permission if needed (`chmod u+x ./slskd`). Use a regular user account.
3. **Choose private application data first.** Use a new directory for `--app-dir`. The defaults can overlap with upstream slskd. [Set your password](../getting-started/login.md) and [choose discovery settings](../networking/privacy.md) in that directory’s `slskd.yml` before launching. Keep the UI inaccessible from untrusted networks.
4. Run from the extracted directory. For example, `./slskd --app-dir "$HOME/slskdn-data"` on Unix or `.\slskd.exe --app-dir "$HOME\slskdn-data"` in PowerShell. Keep the terminal open. If another instance is running, use the [trial plan](../migration/trial.md) before this step.
5. Check the startup log for the selected paths, listener and errors. [Sign in and test a transfer](../getting-started.md#first-run).

For upgrades, retain the old executable and a matching [data snapshot](../migration/backup.md).
