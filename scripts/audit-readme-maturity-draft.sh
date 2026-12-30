#!/usr/bin/env bash
# Keep the historical entry point used by release and fork validation jobs.
set -euo pipefail
cd "$(dirname "$0")/.."
python3 scripts/check-manual.py
