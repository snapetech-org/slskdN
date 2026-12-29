---
category: security
audience: users, operators
area: web-login
action: Set a unique password before upgrading via the `SLSKD_PASSWORD` environment variable or `web.authentication.password` in `slskd.yml`. YAML takes precedence. Update affected integrations.
breaking: true
---
Existing custom Web UI passwords still work. With a missing, blank or legacy `slskd` password, each restart generates a new password in `data/security/initial-web-password.txt` under the app directory (`/app` in Docker). Your Soulseek password stays the same.
