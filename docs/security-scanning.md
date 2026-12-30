# Security scanning

<!-- manual-nav -->
[Manual](README.md) · [Security and privacy](security/README.md) · [A–Z](index.md)
<!-- /manual-nav -->

Run `./scripts/security-scan-local.sh` to scan this checkout locally. Semgrep Community Edition uses the free `p/default` community rules with metrics disabled; the source stays on the machine. The rule pack is fetched from the public Semgrep Registry when it is missing or refreshed, so the first scan needs network access. For a disconnected run, set `SEMGREP_CONFIG` to a local rules directory and `SEMGREP_OFFLINE=1` after caching the Semgrep package.

Semgrep runs on supported source and security configuration. It defaults to two worker jobs for memory-limited environments; set `SEMGREP_JOBS` to change that. Trivy selects `secret` for source/config, `vuln` when dependency manifests or lockfiles are present, and `misconfig` for container, workflow, Kubernetes, Helm, or Terraform files.

The installed pre-commit hook runs Semgrep on staged source/config files; Trivy runs during full local scans.

A public GitHub Actions job runs Semgrep CE with `p/default` on pull requests, pushes to `main`, and weekly. Findings fail the job; accepted inline suppressions are removed from the retained SARIF artifact.

Public Trivy jobs scan source and deployment files and build both supported release-container architectures plus the VPN relay on pull requests, pushes to `main`, and weekly with the current Trivy release and vulnerability database. High and critical findings fail the scans.

CI audits every NuGet project in the product, tests, build tools, and the vendored Soulseek runtime. The web dependency audit includes production and development dependencies at high severity and above.

Local scans report findings without failing by default so existing findings can be triaged. Set `SEMGREP_FAIL_ON_FINDINGS=1` or `TRIVY_EXIT_CODE=1` to make a local scan fail on findings. Trivy downloads its vulnerability and check databases automatically; use `TRIVY_OFFLINE=1` only after those databases are cached. The default timeout is 20 minutes for slow first downloads; set `TRIVY_TIMEOUT` to change it.

Run `./scripts/update-security-tools.sh` to refresh the local Semgrep package cache, pull the current Semgrep fallback image, and refresh Trivy's database. Public scan workflows use weekly schedules to exercise current scanner releases and rules.

Semgrep uses the POSIX I/O backend by default for compatibility with restricted Linux runners. Set `SEMGREP_EIO_BACKEND` only if your runner needs a different backend.
