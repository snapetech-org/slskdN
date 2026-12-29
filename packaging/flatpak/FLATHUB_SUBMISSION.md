# Flathub submission checklist

Before submitting to Flathub, update `tech.snape.slskdN.yml` as follows.

## 1. .NET 11.0 runtime — ✅ done

- `dotnet` module uses the pinned .NET 11.0.0 x64 runtime archive with Microsoft's verified SHA-512 hash. No `curl | tar`; Flatpak extracts the archive and build-commands copy into `/app/dotnet/`.
- To bump: use the URL and SHA-512 `hash` from Microsoft's <https://builds.dotnet.microsoft.com/dotnet/release-metadata/11.0/releases.json> entry for the runtime version; store the hash in the manifest's `sha512` field.

## 2. slskdn application — ✅ done

- `slskdn` module uses `https://github.com/snapetech/slskdn/releases/download/v2026121619-slskdn.362/slskdn-main-linux-glibc-x64.zip` with sha256.
- Stable releases publish the Linux glibc x64 asset as `slskdn-main-linux-glibc-x64.zip`.
- Keep native libraries, runtime assets and web content together in `/app/lib/slskdn/`. The wrapper runs `/app/lib/slskdn/slskd`.

## 3. Icon — ✅ done

- Manifest uses `slskdn.svg` installed as `share/icons/hicolor/scalable/apps/tech.snape.slskdN.svg` (Icon=tech.snape.slskdN in desktop).

## 4. Build and test

```bash
flatpak-builder --force-clean build-dir tech.snape.slskdN.yml
flatpak-builder --run build-dir tech.snape.slskdN.yml sh -c "echo OK"
flatpak build-bundle build-dir slskdn.flatpak tech.snape.slskdN
flatpak install --user slskdn.flatpak
flatpak run tech.snape.slskdN
```

## 5. Flathub

- See <https://docs.flathub.org/docs/for-app-authors/submission/>.
- App ID `tech.snape.slskdN` must match the Flathub application; ensure the `app-id` in the manifest is what Flathub expects.
