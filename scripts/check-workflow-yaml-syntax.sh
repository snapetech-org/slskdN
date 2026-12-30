#!/usr/bin/env bash
set -euo pipefail

repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
failed=0

while IFS= read -r workflow; do
  rel="${workflow#$repo_root/}"

  if LC_ALL=C grep -n $'\t' "$workflow" >&2; then
    printf '%s contains tab characters; GitHub workflow YAML must be spaces-only\n' "$rel" >&2
    failed=1
  fi
done < <(find "$repo_root/.github/workflows" -maxdepth 1 -type f \( -name '*.yml' -o -name '*.yaml' \) | sort)

chocolatey_shell_count="$(awk '
  /^      - name: Pack and Push$/ { in_step=1; next }
  in_step && /^      - / { exit }
  in_step && /^        shell:/ { count++ }
  END { print count+0 }
' "$repo_root/.github/workflows/publish-chocolatey.yml")"
if [[ "$chocolatey_shell_count" != 1 ]]; then
  printf 'publish-chocolatey.yml Pack and Push step must define one shell, found %s\n' "$chocolatey_shell_count" >&2
  failed=1
fi

parse_workflows() {
  if command -v ruby >/dev/null; then
    ruby -e 'require "yaml"; ARGV.each { |path| YAML.safe_load(File.read(path), aliases: true) }' "$@"
  else
    python3 -c 'import sys, yaml
for path in sys.argv[1:]:
    with open(path, encoding="utf-8") as workflow:
        yaml.safe_load(workflow)' "$@"
  fi
}

if ! parse_workflows "$repo_root"/.github/workflows/*.yml; then
  printf 'GitHub workflow YAML parsing failed\n' >&2
  failed=1
fi

if [ "$failed" -ne 0 ]; then
  exit 1
fi

printf 'GitHub workflow YAML files parse and contain no tab indentation.\n'
