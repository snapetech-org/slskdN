# Security policy

## Supported versions

Security fixes target the current `main` branch and the latest stable slskdN
release. Upgrade to the latest stable release before reporting an issue that
may already have been fixed.

## Reporting a vulnerability

Report suspected vulnerabilities through
[GitHub Security Advisories](https://github.com/snapetech-org/slskdN/security/advisories/new).
Do not publish exploit details, credentials, private keys, or personal data in
a public issue or discussion. If private reporting is unavailable, contact the
maintainers through the security contact listed on the repository profile.

Include the affected release or commit, platform, configuration needed to
reproduce the issue, impact, and a minimal reproduction when available. The
maintainers will acknowledge reports and coordinate a fix and disclosure for
confirmed issues. No fixed response-time or release-time guarantee is offered.

## Fixes and disclosure

Use the private advisory to coordinate reproduction, affected versions, a
regression test, and a remediation or workaround. After a fix is available,
publish the affected and fixed versions, impact, upgrade instructions and any
required credential rotation in the advisory and release notes. Keep private
reports and sensitive evidence out of public tickets.

[Historical key cleanup](docs/SECURITY_KEY_ROTATION.md#current-state) records
the files removed from tracking and the remaining history concern. Removal
from the current tree alone cannot establish revocation of every prior key.

## Security documentation

See [Security configuration](docs/security-configuration.md) for supported
operator controls and [security non-goals](docs/security/security-non-goals.md)
for explicit product boundaries.
