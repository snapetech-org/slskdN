# Flathub submission checklist

The [local build guide](README.md) covers installation and migration. These
checks apply before submission and do not imply a store listing.

1. Verify the release archive and SHA-256 against the published assets.
   The pinned source is
   `https://github.com/snapetech-org/slskdN/releases/download/v2026121619-slskdn.362/slskdn-main-linux-glibc-x64.zip`.
   The self-contained application includes the .NET 11.0 runtime and ASP.NET
   Core. Check both versions in `slskd.runtimeconfig.json` when updating.
2. Build with `bash packaging/flatpak/build.sh` from the repository root on
   x86-64. Confirm the launcher, icon, desktop file and AppStream metadata
   use the same ID, `tech.snape.slskdN`.
3. Install the resulting bundle in a clean profile. Verify Web UI login,
   password persistence after restart, LAN-only discovery, and one complete
   transfer. Check that a disposable file in Music cannot be modified and
   that the Downloads subdirectory is writable. Repeat with a migrated profile.
4. Check the app ID, ownership, manifest and metadata against the
   [Flathub submission requirements](https://docs.flathub.org/docs/for-app-authors/submission/).
