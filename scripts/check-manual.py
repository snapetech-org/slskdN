#!/usr/bin/env python3
"""Validate navigation, current setup contracts and generated reference data."""
import argparse
from collections import defaultdict
import os
from pathlib import Path
from urllib.parse import urlsplit
import re
import sys

from manual.navigation import DOCS, GENERATED, MARKDOWN, ROOT, SECTIONS, guide, parent, title, tracked

SLUG = MARKDOWN['slug']
ERRORS = []


def options():
    # Use only actual argument attributes, never undocumented C# property names.
    source = (ROOT / 'src/slskd/Core/Options.cs').read_text()
    attributes = re.findall(r'((?:^[ \t]*\[\w+.*\]\s*\n)+)[ \t]*public ', source, re.M)
    rows = []
    for block in attributes:
        cli = re.search(r'\[Argument\([^,]*,\s*"([^"]+)"', block)
        env = re.search(r'\[EnvironmentVariable\("([^"]+)"', block)
        if cli or env:
            rows.append(('--' + cli[1] if cli else '', 'SLSKD_' + env[1] if env else ''))
    names = {e for _, e in rows if e}
    declared = {'SLSKD_' + n for n in re.findall(r'^\s*\[EnvironmentVariable\("([^"]+)"', source, re.M)}
    if names != declared or len(names) < 100:
        ERRORS.append(f'Configuration attribute parsing changed. Check {sorted(declared - names)}')
    flags = {flag for flag, _ in rows if flag}
    for path in sorted((DOCS / 'reference').glob('config-*.md')):
        text = path.read_text()
        for name in sorted(set(re.findall(r'\bSLSKD_[A-Z0-9_]+', text)) - names -
                           {'SLSKD_UMASK', 'SLSKD_SCRIPT_DATA', 'SLSKD_SOME_OPTION'}):
            ERRORS.append(f'{path.name} has an unrecognized environment setting {name}')
        for flag in sorted(set(re.findall(r'^\|[^|\n]*(?:\\\|)?(--[\w-]+)`', text, re.M)) - flags):
            ERRORS.append(f'{path.name} has an unrecognized argument {flag}')
    output = ['# Command-line and environment index', '',
              'Generated from [Options.cs](../../src/slskd/Core/Options.cs) for this checkout. '
              'Run `slskd --help` and `slskd --envars` to confirm the running binary. '
              'Package wrappers may define additional variables, such as Docker’s `SLSKD_UMASK`. '
              'See [source precedence](config-sources.md) and [settings by topic](../config.md).', '',
              '| Long option | Environment variable |', '| --- | --- |']
    for flag, env in sorted(set(rows), key=lambda row: (row[1] or '~', row[0])):
        output.append('| ' + ' | '.join(f'`{item}`' if item else '—' for item in (flag, env)) + ' |')
    return '\n'.join(output)


def versions():
    log = (DOCS / 'CHANGELOG.md').read_text()
    output = ['# Releases by version', '', '[Unreleased changes](../CHANGELOG.md#unreleased) · '
              '[Published downloads](https://github.com/snapetech-org/slskdN/releases)']
    output.append('')
    for heading in re.findall(r'^## (\[[^]]+\].*)$', log, re.M):
        version = heading.split(']')[0][1:]
        if version != 'Unreleased':
            output.append(f'- [{version}](../CHANGELOG.md#{SLUG(heading)})' + heading.split(']', 1)[1])
    return '\n'.join(output)


def alphabetic(pages):
    intro = ROOT / 'scripts/manual/index-intro.md.in'
    lines = intro.read_text(encoding='utf-8').strip().splitlines() + ['']
    for group, heading in [(True, 'Manual and reference'), (False, 'Engineering and research')]:
        lines.append('## ' + heading)
        if not group:
            lines.extend(['', 'Proposals, engineering records and audits can describe earlier or planned behaviour.'])
        letters = defaultdict(list)
        for path in sorted(pages - {'index.md', 'README.md'}):
            if guide(path) != group:
                continue
            name = title(path)
            key = re.sub('^[^A-Za-z0-9]+', '', name)[:1].upper() or '0'
            letters[key if key.isalpha() else '0–9'].append((name, path))
        prefix = 'Guides' if group else 'Engineering'
        lines.extend(['', ' · '.join(f'[{k}](#{SLUG(prefix + " " + k)})' for k in sorted(letters))])
        for k in sorted(letters):
            lines.extend(['', f'### {prefix} {k}', ''])
            for name, path in sorted(letters[k], key=lambda pair: pair[0].casefold()):
                lines.append(f'- [{name}]({path})')
        lines.append('')
    return '\n'.join(lines)


def navigation(path, text):
    folder = parent(path)
    if not folder or not guide(path) or path == 'index.md':
        return text
    text = re.sub(r'\n<!-- manual-nav -->.*?<!-- /manual-nav -->\n', '\n', text, flags=re.S)
    h1, _, body = text.partition('\n')
    if not h1.startswith('# '):
        ERRORS.append(f'{path} needs a title')
    rel = lambda target: os.path.relpath(target, Path(path).parent)
    nav = [f'[Manual]({rel("README.md")})']
    section = folder + '/README.md'
    if path != section:
        nav.append(f'[{title(section)}]({rel(section)})')
    nav.append(f'[A–Z]({rel("index.md")})')
    clean = MARKDOWN['without_code'](body)
    heads = re.findall(r'^## (.+)$', clean, re.M)
    if len(heads) < 3:
        heads = re.findall(r'^### (.+)$', clean, re.M)
    toc = {}
    for heading in heads:
        label = re.sub(r'[\[\]*_`<>]', '', heading).strip()
        if label and len(label) < 64 and SLUG(heading):
            toc[SLUG(heading)] = label
    navtext = ' · '.join(nav)
    if 3 <= len(toc) <= 24:
        navtext += '\n\n' + ' · '.join(f'[{v}](#{k})' for k, v in toc.items())
    return h1 + '\n\n<!-- manual-nav -->\n' + navtext + '\n<!-- /manual-nav -->\n\n' + body.lstrip('\n')


def require(path, phrases):
    source = MARKDOWN['without_code']((ROOT / path).read_text()) if path == 'README.md' else (ROOT / path).read_text()
    for phrase in phrases:
        if phrase not in source:
            ERRORS.append(f'{path} needs {phrase!r}')


def verify_routes(pages):
    # The A–Z list is an additional route. It must never be a guide's only route.
    linked = set()
    pending = ['README.md']
    while pending:
        path = pending.pop()
        if path in linked or path == 'index.md' or path not in pages:
            continue
        if not (DOCS / path).exists():
            continue
        linked.add(path)
        for link in MARKDOWN['destinations']((DOCS / path).read_text()):
            target = urlsplit(link)
            if not target.scheme and target.path:
                relative = os.path.normpath(os.path.join(os.path.dirname(path), target.path))
                if relative in pages:
                    pending.append(relative)
    for path in sorted(pages - linked - {'index.md'}):
        if guide(path):
            ERRORS.append(f'Guide only reachable from A–Z: {path}')


def verify_showcase():
    readme = MARKDOWN['without_code']((ROOT / 'README.md').read_text())
    tour = (DOCS / 'user-guide/tour.md').read_text()
    screenshots = r'assets/readme-showcase/[\w.-]+\.png'
    originals = set(re.findall(screenshots, tour))
    if len(originals) < 7:
        ERRORS.append('The visual tour is missing screenshots')
    for image in sorted(originals - set(re.findall(screenshots, readme))):
        ERRORS.append(f'Missing tour screenshot in the README: {image}')
    badges = re.findall(r'\[!\[([^]]+)\]\(https://[^)]+\)\]\([^)]+\)', readme)
    for label in ('Release build', 'Latest release', 'License', 'Docker', 'Linux', 'Windows', 'macOS',
                  'Based on slskd', 'AUR', 'COPR', 'Ubuntu PPA', 'Homebrew', 'Nix', 'Snap',
                  'Chocolatey', 'WinGet', 'Discord', 'Ko-fi'):
        if not any(b == label or b.startswith(label + ' ') for b in badges):
            ERRORS.append(f'Missing linked README badge: {label}')


def verify():
    verify_showcase()
    require('README.md', ['(docs/assets/brand/slskdn-shop-window.png)', '(docs/index.md#find-a-task)'])
    for page in ('docs/README.md', 'docs/index.md'):
        require(page, ['assets/brand/slskdn-neon.png'])
    require('docs/index.md', ['## Find a task', '## Manual and reference', '## Engineering and research'])
    require('README.md', ['(docs/README.md)', '(docs/installation/linux.md)', '(FEATURE_INVENTORY.md)',
                          '(docs/status.md)', '(docs/security/README.md)', 'Experimental features are not guaranteed stable',
                          'Public peer discovery is on by default', '(docs/runtime-feature-gating.md#dht-controls)',
                          '(docs/migration/backup.md)', '(docs/getting-started/login.md)', '(SECURITY.md)'])
    require('docs/security/README.md', ['Roadmap-only security claims', 'implemented-security.md',
                                       'security-roadmap.md', 'security-non-goals.md', 'HashFromAudioFileEnabled'])
    require('docs/getting-started.md', ['## First Run', 'SLSKD_PASSWORD', 'initial-web-password.txt', '5030'])
    require('docs/installation/linux.md', ['.362', 'gh attestation verify', 'sha256sum --check --strict -',
                                          '--preview --isolated-trial', 'SLSKDN_MIGRATE_FROM_SLSKD=1'])
    require('docs/getting-started/login.md', ['SLSKD_PASSWORD', 'SLSKD_SLSK_PASSWORD', 'Published .362'])
    require('docs/README.md', ['(' + folder + '/README.md)' for folder in SECTIONS])
    if (ROOT / 'README.maturity.md').exists():
        ERRORS.append('Keep only the reviewed root README')
    for file in [DOCS / 'api-documentation.md', *DOCS.glob('troubleshooting/*.md')]:
        if re.search(r'localhost:5000|--reset-password|delete auth database', file.read_text(), re.I):
            ERRORS.append(f'Outdated recovery or port in {file.name}')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--write', action='store_true', help='refresh tracked navigation and indexes')
    args = parser.parse_args()
    pages = tracked() | GENERATED
    output = {'reference/options.md': options(), 'project/versions.md': versions()}
    for path in sorted(pages - {'index.md'}):
        target = DOCS / path
        if not guide(path):
            continue
        old = target.read_text() if target.exists() else ''
        text = navigation(path, output.get(path, old)).strip() + '\n'
        if old != text:
            if args.write:
                target.write_text(text)
            else:
                ERRORS.append(f'Outdated manual navigation or reference in {path}')
    if all((DOCS / path).exists() for path in GENERATED - {'index.md'}):
        index = alphabetic(pages).strip() + '\n'
        if args.write:
            (DOCS / 'index.md').write_text(index)
        elif not (DOCS / 'index.md').exists() or index != (DOCS / 'index.md').read_text():
            ERRORS.append('A–Z index has drifted')
    verify()
    verify_routes(pages)
    if ERRORS:
        print('\n'.join(ERRORS), file=sys.stderr)
        return 1
    print(f'Manual checks passed for {len(pages)} indexed documents and {len(SECTIONS)} sections.')
    return 0


if __name__ == '__main__':
    sys.exit(main())
