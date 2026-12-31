# Web UI login and password recovery

<!-- manual-nav -->
[Manual](../README.md) · [Getting started](README.md) · [A–Z](../index.md)

[Before first launch](#before-first-launch) · [Choose your version](#choose-your-version) · [Recover access](#recover-access)
<!-- /manual-nav -->

Use the **Web UI** account for the browser. The default username is `slskd`. `SLSKD_PASSWORD` sets the Web UI password. `SLSKD_SLSK_PASSWORD` belongs to your Soulseek account.

## Before first launch

Create a private `slskd.yml` in the active application directory or edit the existing file. Merge into any existing `web` section. Replace the placeholder with a unique password and restrict the file to the service identity and administrators.

```yaml
web:
  authentication:
    password: 'replace-this-with-a-unique-web-password'
```

You can instead supply `SLSKD_PASSWORD` from the service environment. **Command line overrides YAML, which overrides the environment.** On main, a blank YAML password leaves a nonempty environment password in effect. The old YAML value `slskd` masks it and triggers a temporary password. Check the selected `--config` file and any service overrides. Recreate the container after changing its environment. Avoid passwords in command lines, screenshots or logs.

## Choose your version

- **Published .362** still documents the legacy shared default in its [tagged reference](https://github.com/snapetech-org/slskdN/blob/v2026121619-slskdn.362/docs/config.md#authentication). Configure a unique password before starting. The temporary file below is a later change.
- **Source builds with the new login policy** generate a different password on each startup when the effective password is missing, blank or the former default. An existing custom password continues to work. Check your [release notes](https://github.com/snapetech-org/slskdN/releases) before following the source behaviour.
- **Flatpak** has its own [first launch procedure](../../packaging/flatpak/README.md#before-the-first-launch). The current wrapper stores the generated persistent password in `~/.var/app/tech.snape.slskdN/config/slskdn/slskd.yml`.

## Recover access

1. Confirm the version, instance and port. Check the startup log for the temporary file path. Open it privately as the service user or administrator. On native builds it is `data/security/initial-web-password.txt` under application data. In the Docker example, run `docker exec slskdn cat /app/data/security/initial-web-password.txt`. In Compose use `docker compose exec slskdn cat /app/data/security/initial-web-password.txt`.
2. If you cannot retrieve that file or have forgotten a persistent password, stop your own instance, set a new password in the winning provider and start it again. Preserve the databases. Protect the parent directory and check who can read existing files.
3. Sign in locally. Set a persistent password before another restart, update dependent integrations, then confirm a second login after restarting. The daemon removes a stale generated password file when switching to persistent authentication and preserves unrelated files.
4. For provider sign-in failures, follow [OIDC recovery](../oidc-authentication.md). For cookie or proxy problems see [Web UI diagnosis](../troubleshooting/web.md).

See [authentication reference](../config.md#authentication) for API keys and sessions.

### Windows permissions in source builds

Use a private, ACL-capable location such as a folder on NTFS. Run slskdN
under the account that will own the data. The server requests access for
that account alone when creating private state directories, recovery
credentials, new configuration files and backups. It checks the permissions
before writing private file contents. If the filesystem ignores the rules,
choose storage that supports them. The server leaves existing directories
alone and preserves the live configuration's access rules on save.

Check permissions on existing data, logs and configuration before first
launch or when changing the service account. A shared parent can allow
another user to replace or delete a file even when its contents are private.
Keep the collection separate. Do not change ownership of your music to
resolve an application data permission error.
