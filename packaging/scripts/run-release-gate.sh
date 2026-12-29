#!/usr/bin/env bash

set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
cd "$ROOT"

bash scripts/check-release-branch-sync.sh
bash packaging/scripts/validate-packaging-metadata.sh
bash scripts/check-linux-installer-safety.sh
bash scripts/check-systemd-permission-matrix.sh
bash scripts/check-path-containment.sh
bash scripts/check-flatpak-manifest-structure.sh
bash scripts/test-flatpak-launcher.sh
bash packaging/scripts/validate-aur-pkgbuild-hashes.sh packaging/aur/PKGBUILD packaging/aur/PKGBUILD-bin
python3 scripts/check-nuget-vulnerabilities.py
python3 scripts/test_release_notes.py
python3 scripts/test_release_gate_run.py
python3 scripts/test_verify_github_target.py

pnpm install --frozen-lockfile
pnpm audit --audit-level high
pnpm --filter @slskdn/web test

dotnet test tests/slskd.Tests.Unit/slskd.Tests.Unit.csproj \
    -c Release --blame-hang --blame-hang-timeout 5m \
    --blame-hang-dump-type none --logger 'console;verbosity=normal'
dotnet test tests/slskd.Tests/slskd.Tests.csproj \
    -c Release --blame-hang --blame-hang-timeout 5m \
    --blame-hang-dump-type none --logger 'console;verbosity=normal'
bash packaging/scripts/run-release-integration-smoke.sh
bash scripts/test-web-login.sh

pnpm --filter @slskdn/web build
pnpm --filter @slskdn/web check:bundle
node src/web/scripts/verify-build-output.mjs
node src/web/scripts/smoke-subpath-build.mjs
