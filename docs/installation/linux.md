# Install the Linux service

<!-- manual-nav -->
[Manual](../README.md) · [Choose an installation](README.md) · [A–Z](../index.md)

[Releases with the guarded installer](#releases-with-the-guarded-installer) · [Isolated trial](#isolated-trial) · [Standard install or migration](#standard-install-or-migration)
<!-- /manual-nav -->

> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)

**Check your release first.** The [December 16 release, .362](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362) predates installer attestations, migration checks and trial mode. Its installer can stop `slskd.service`. Use the [standalone archive](archives.md) with private application data for that release. Do not bypass the verification below.

## Releases with the guarded installer

These steps require Bash, GitHub CLI with `gh attestation verify` and GNU sha256sum. Use a new empty directory and the same shell throughout. Review the [backup plan](../migration/backup.md) and [public discovery defaults](../networking/privacy.md) first. A system package change can affect other services.

**Already running slskd?** The standard Linux installer targets
`slskd.service`, `/etc/slskd` and `/var/lib/slskd`. It stops before changing an
unrecognized installation unless you explicitly set
`SLSKDN_MIGRATE_FROM_SLSKD=1`. Back up the service, configuration and data
before choosing that migration. For a separate trial, use the installer’s
isolated profile below. Its preview prints the service, account, config/data paths and ports before any files or packages are
changed. The isolated trial does not stop or replace `slskd.service`, reuse its
configuration or data, or install the optional system-wide VPN helper. Use a
separate Soulseek login if the existing instance is currently connected.

The guarded `Build on Tag` workflow attests new release assets. These
commands require a specific guarded release tag, download the installer and checksum list,
verify the installer against the workflow attestation and then check its
release checksum before running it. If the release has no attestation, stop
here. Use the [archive instructions](archives.md) for that version.

Get the expected SHA-256 from an independently trusted manifest or calculate it from a trusted local checkout of the chosen release with `git --no-replace-objects show HEAD:packaging/linux/install-from-release.sh | sha256sum`. Verify the checkout revision first. The release workflow copies that file without modification.

```bash
set -euo pipefail
read -r -p 'Enter the exact guarded release tag (including v) ' RELEASE_TAG
[[ "$RELEASE_TAG" =~ ^v[0-9]{10}-slskdn\.[0-9]+$ ]] || exit 1
read -r -p 'Enter the installer SHA-256 from the independently trusted manifest ' INSTALLER_SHA256
[[ "$INSTALLER_SHA256" =~ ^[0-9a-f]{64}$ ]] || exit 1
gh release download "$RELEASE_TAG" \
  --repo snapetech-org/slskdN \
  --pattern install-linux-release.sh \
  --pattern SHA256SUMS.txt
printf '%s  install-linux-release.sh\n' "$INSTALLER_SHA256" | sha256sum --check --strict -
gh attestation verify ./install-linux-release.sh \
  --repo snapetech-org/slskdN \
  --source-ref refs/heads/main \
  --signer-workflow snapetech-org/slskdN/.github/workflows/build-on-tag.yml
grep -Fxq "$INSTALLER_SHA256  install-linux-release.sh" SHA256SUMS.txt
SLSKDN_VERSION="$RELEASE_TAG" bash ./install-linux-release.sh --preview --isolated-trial
```

### Skip public discovery before the first launch

When the verified installer lists `--skip-public-dht` in its help, append that flag to both the preview and installation commands for a new configuration. This writes `lan_only: true` under `dht`. It refuses to overwrite an existing file. For an older installer or an existing installation, edit the active configuration before starting the service. Known peers, STUN and local advertising have [independent settings](../networking/privacy.md).

## Isolated trial

Check the paths printed above. For a separate trial, install that same profile
in the shell where verification succeeded.

```bash
printf '%s  install-linux-release.sh\n' "$INSTALLER_SHA256" | sha256sum --check --strict - &&
  sudo env SLSKDN_VERSION="$RELEASE_TAG" bash ./install-linux-release.sh --isolated-trial
```

The trial uses `slskdn-trial.service`, the `slskdn-trial` account,
`/opt/slskdn-trial`, `/etc/slskdn-trial`, `/var/lib/slskdn-trial`, Web UI port
5032 and Soulseek/shared DHT port 50310 by default. The service is installed
but not started. Set its persistent Web UI password and Soulseek credentials,
then start it with `sudo systemctl enable --now slskdn-trial.service`. The
.NET runtime and prerequisites are system-wide package changes even in trial
mode.

[Linux launch measurements and runtime update responsibilities](../../packaging/linux/qualification-20261230.md#self-contained-launch) cover the pinned x86-64 archive.

## Standard install or migration

**The standard install can replace slskd.** Skip the trial installation command. Back up your existing configuration and data, then review the standard paths before proceeding.

```bash
SLSKDN_VERSION="$RELEASE_TAG" bash ./install-linux-release.sh --preview
```

**Stop if the listed paths belong to another installation.** Only proceed after checking the backup and service name.

```bash
printf '%s  install-linux-release.sh\n' "$INSTALLER_SHA256" | sha256sum --check --strict - &&
  sudo env SLSKDN_VERSION="$RELEASE_TAG" bash ./install-linux-release.sh
```

Releases published before this workflow change do not have an attestation and
will fail the verification command. Do not run those installer assets based
only on a checksum file downloaded from the same release.

After installation, [configure the Web UI and Soulseek accounts](../getting-started.md#first-run). If you deliberately want to replace an existing service, follow the [migration checklist](../migration/README.md) before opting in.

### Verify the archived .362 installer without running it

The [dated manifest](../dev/verification-362.json) records the SHA-256 digest, repository, version and exact source revision. Use a trusted checkout containing the verifier and the original release tag. Independently confirm the full commit ID against your retained source record. Downloading a replacement manifest from the same untrusted location as the script would defeat this check.

From the checkout root, compare the release files with the Git blob at the recorded commit. These commands neither run the downloaded script nor require administrator privileges.

```bash
set -euo pipefail
archive="$(mktemp -d)"
gh release download v2026121619-slskdn.362 --repo snapetech-org/slskdN \
  --dir "$archive" --pattern install-linux-release.sh --pattern SHA256SUMS.txt
python3 -B scripts/verify_linux_installer.py docs/dev/verification-362.json \
  "$archive" v2026121619-slskdn.362 c44b7688ae046a7e4db75304dd93886d2c41d5db
```

The December 30 check matched the installer byte for byte. Editing the script failed the check. Replacing the checksum list to match the edit also failed. This establishes correspondence to the trusted source. The .362 installer predates the guarded workflow and has no attestation. Use the [archive instructions](archives.md) for .362.

### APT sources during an upgrade

The Linux installer verifies the primary signing fingerprint before writing a
dedicated keyring under `/etc/apt/keyrings`. Debian 12 and 13 use different
Microsoft keys. Ubuntu and supported Mint bases use the Ubuntu backports key
when that feed is needed. Each managed entry names its keyring with
`signed-by`.

An older `microsoft.list` containing only the matching installer-created
entry is upgraded in place. If it also contains operator settings, the
installer stops. Back up the file and keep unrelated entries intact. Review
any duplicate entries for the same feed before continuing. On Mint, disable
only the obsolete Microsoft Linux Mint entry if it is present.

The installer leaves existing global keys in place because another repository
may depend on them. Scope those repositories individually before retiring a
legacy global key. Reverting the application does not require restoring global
trust. The isolated trial shares the host package manager.

**If installation stops after the service shuts down**, check the final message. On a command failure or a caught HUP, INT or TERM signal, the guarded installer restores the previous application, configuration, unit, optional helper files and directory permissions. It requests a restart only if the service was running and restoration succeeded. If rollback fails, keep the reported staging and backup paths private. They can contain credentials. Compare the files with your backup before starting the service.

The installer leaves installed dependencies and newly created accounts in place. Keep an independent backup of data and shares. A power loss, forced kill or database migration after the new application starts requires [manual recovery](../migrations.md).
