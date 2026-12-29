#!/usr/bin/env bash
set -euo pipefail

chart_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
repo_root="$(cd "$chart_dir/../../../../" && pwd)"

command -v helm >/dev/null || { echo "helm is required" >&2; exit 127; }
command -v python3 >/dev/null || { echo "python3 is required" >&2; exit 127; }

python3 "$repo_root/scripts/check-helm-config-bindings.py"
