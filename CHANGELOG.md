# Changelog

The maintained changelog is [`docs/CHANGELOG.md`](docs/CHANGELOG.md). The latest
published stable release is
[`v2026121619-slskdn.362`](https://github.com/snapetech-org/slskdN/releases/tag/v2026121619-slskdn.362).

## Unreleased

- **Breaking change — Web UI password.** Before upgrading, set a unique
  `SLSKD_PASSWORD` or `web.authentication.password` in `slskd.yml`. Existing
  custom Web UI passwords keep working. The Soulseek account password is
  separate and unchanged. See the [full migration and recovery steps](docs/CHANGELOG.md#unreleased).
- **DHT policy.** Public discovery remains enabled by default. Administrators
  can save the DHT switches from Policies even when broad remote YAML editing
  is disabled; the UI reports when a daemon restart is needed, and the Network pane
  surfaces pending-restart status. The recurring daemon reminder clarifies that Soulseek file hashes are not published to DHT.
- **Package identity.** Package descriptions identify slskdN as SnapeTech's
  unofficial slskd fork. The AUR guide documents its upstream package conflict,
  migration paths, and configuration/data backup requirements.
