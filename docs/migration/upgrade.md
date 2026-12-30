# Upgrade slskdN

<!-- manual-nav -->
[Manual](../README.md) · [Migrate from upstream slskd](README.md) · [A–Z](../index.md)
<!-- /manual-nav -->

1. Compare your running tag with the [published release notes](https://github.com/snapetech-org/slskdN/releases). [Unreleased changes](../CHANGELOG.md#unreleased) apply only when included in your build.
2. Before leaving older builds, set a unique `SLSKD_PASSWORD` or `web.authentication.password`. Remove conflicting values. Update Web UI integrations and leave the separate Soulseek account alone. [Recovery by version](../getting-started/login.md)
3. Check HTTP and HTTPS binding, public DHT policy and writable directories. [Stop and back up](backup.md) before changing binaries.
4. Replace the [archive](../installation/archives.md) in a fresh directory, or recreate the [container](../installation/compose.md) with the intended image and existing mounts. Review [Linux service conflicts](../installation/linux.md) for service installs.
5. Check migration logs, sign in locally, verify the Soulseek connection and check for pending restarts. Test an ordinary download before enabling automation. If anything fails, [roll back the matching software and data](backup.md#test-restoration-and-roll-back).
