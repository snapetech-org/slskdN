"""Shared structure for the GitHub manual, its checks and the offline reader."""
from pathlib import Path
import re
import runpy
import subprocess

ROOT = Path(__file__).resolve().parents[2]
DOCS = ROOT / 'docs'
MARKDOWN = runpy.run_path(str(ROOT / 'scripts/check-markdown-links.py'))

# Preserve published URLs for guides that predate the section directories.
SECTIONS = {
    'getting-started': 'getting-started',
    'installation': 'docker docker-download-permissions system_requirements',
    'migration': 'migrations',
    'user-guide': 'advanced-features dashboard transfer-operations',
    'discovery': 'songid-discovery soulseek-native-discovery MUSICBRAINZ_INTEGRATION VIRTUAL_SOULFIND_USER_GUIDE',
    'automation': 'wishlist lidarr-integration',
    'media': 'listening-party',
    'community': 'pods-and-rooms federation-diagnostics SOLID_USER_GUIDE pod-vpn/vpn-user-guide',
    'networking': 'relay reverse_proxy runtime-feature-gating self-hosted-relay-tester-guide soulseek-type1-obfuscation',
    'administration': 'system-surfaces',
    'security': 'security-configuration oidc-authentication security-scanning',
    'integrations': '',
    'reference': 'config api-documentation',
    'troubleshooting': 'known_issues troubleshooting',
    'project': 'FEATURES FORK_RETIREMENT FORKING localization-roadmap status',
    'dev': 'build',
    'architecture': 'HOW-IT-WORKS',
}
OWNERS = {name + '.md': directory for directory, names in SECTIONS.items() for name in names.split()}
GENERATED = {'index.md', 'reference/options.md', 'project/versions.md'}


def tracked():
    paths = subprocess.check_output(['git', 'ls-files', '-z', '--', 'docs/*.md'], cwd=ROOT).decode()
    return {path[5:] for path in paths.split('\0') if path and not path.startswith('docs/archive/')}


def title(path):
    source = (DOCS / path).read_text(encoding='utf-8')
    match = re.search(r'^# +(.+)$', source, re.M)
    line = match.group(1) if match else Path(path).stem.replace('-', ' ')
    return re.sub(r'[\[\]*`<>]', '', line).strip()


def parent(path):
    return OWNERS.get(path, path.split('/')[0] if '/' in path else None)


def guide(path):
    if path in OWNERS or path in GENERATED or path == 'README.md':
        return True
    folder = parent(path)
    if folder in ('security', 'dev'):
        return Path(path).name in {'README.md', 'documentation.md', 'implemented-security.md',
                                    'security-roadmap.md', 'security-non-goals.md'}
    return folder in SECTIONS
