#!/usr/bin/env python3
"""Render the tracked manual into one searchable file, with no runtime downloads."""
import argparse
from base64 import b64encode
from collections import Counter
from html.parser import HTMLParser
import json
from pathlib import Path
import posixpath
import re
import subprocess
from urllib.parse import unquote, urlsplit

from markdown_it import MarkdownIt

from manual.navigation import DOCS, MARKDOWN, ROOT, SECTIONS, guide, parent, title, tracked

ASSETS = ROOT / 'scripts/manual'
BRAND = DOCS / 'assets/brand'
BANNER = BRAND / 'slskdn-shop-window.png'
WORDMARK = BRAND / 'slskdn-neon.png'
REPO = 'https://github.com/snapetech-org/slskdN'
ALIAS = re.compile(r'<a (?:id|name)="([\w-]+)"></a>')
RENDERER = MarkdownIt('commonmark', {'html': False}).enable(['table', 'strikethrough'])


def png_url(path):
    return 'data:image/png;base64,' + b64encode(path.read_bytes()).decode()


def resolve(current, href, files, revision):
    parts = urlsplit(href)
    if parts.scheme or parts.netloc:
        return href
    path = posixpath.normpath(posixpath.join(posixpath.dirname(current), unquote(parts.path))) if parts.path else current
    suffix = '#' + parts.fragment if parts.fragment else ''
    if path + '/README.md' in files:
        path += '/README.md'
    if path in files:
        return '#/' + path + suffix
    kind = 'tree' if (ROOT / path).is_dir() else 'blob'
    return f'{REPO}/{kind}/{revision}/{path}{suffix}'


def render(path, files, revision):
    source = (ROOT / path).read_text(encoding='utf-8')
    source = re.sub(r'<!-- /?manual-nav -->', '', source)
    if path == 'README.md':
        # GitHub centers the masthead and badge rows. The reader uses its own CSS.
        source = re.sub(r'^(?:<div align="center">|</div>)$', '', source, flags=re.M)
    if path in ('docs/README.md', 'docs/index.md'):
        # The reader already shows the linked wordmark in its persistent header.
        first, _, rest = source.partition('\n')
        if first.startswith('<a ') and f'src="assets/brand/{WORDMARK.name}"' in first:
            source = rest
    tokens = RENDERER.parse(source)
    counts = Counter()
    label = ''
    for index, token in enumerate(tokens):
        if token.type == 'heading_open':
            heading = tokens[index + 1].content
            if not label:
                label = heading
            base = MARKDOWN['slug'](heading)
            if base:
                token.attrSet('id', base + ('-' + str(counts[base]) if counts[base] else ''))
                counts[base] += 1
        if token.type != 'inline':
            continue
        # Remote badges become linked labels so opening the manual makes no requests.
        if path == 'README.md' and token.content.startswith('[![') and tokens[index - 1].type == 'paragraph_open':
            if any(child.type == 'image' and child.attrGet('src').startswith('https://')
                   for child in token.children or []):
                tokens[index - 1].attrSet('class', 'badge-links')
        # Allow only empty, validated compatibility anchors, never arbitrary HTML.
        if ALIAS.search(token.content) and not ALIAS.sub('', token.content).strip():
            token.type = 'html_block'
            token.content = ''.join(f'<span id="{key}"></span>' for key in ALIAS.findall(token.content))
            token.children = None
            continue
        for child in token.children or []:
            if child.type == 'link_open':
                child.attrSet('href', resolve(path, child.attrGet('href'), files, revision))
            if child.type == 'image':
                src = child.attrGet('src')
                image = (ROOT / path).parent / unquote(src)
                local = image.resolve()
                if ((local.is_relative_to(DOCS / 'assets/readme-showcase') or local == BANNER)
                        and local.suffix == '.png' and local.is_file()):
                    child.attrSet('src', png_url(local))
                else:
                    child.type = 'text'
                    child.content = child.content or 'Image available on GitHub'
    body = RENDERER.renderer.render(tokens, RENDERER.options, {})
    return label or Path(path).stem, body


class RenderedLinks(HTMLParser):
    """Make sure GitHub links actually survive offline rendering."""

    def __init__(self):
        super().__init__()
        self.ids = set()
        self.targets = []
        self.images = 0

    def handle_starttag(self, tag, attributes):
        attrs = dict(attributes)
        if 'id' in attrs:
            self.ids.add(attrs['id'])
        if tag == 'a' and attrs.get('href', '').startswith('#/'):
            self.targets.append(attrs['href'][2:])
        if tag == 'img':
            if not attrs.get('src', '').startswith('data:image/png;base64,') or not attrs.get('alt'):
                raise ValueError('Expected a local image with alt text')
            self.images += 1


def verify(pages):
    parsed = {}
    for key, page in pages.items():
        parser = RenderedLinks()
        parser.feed(page['body'])
        parser.close()
        parsed[key] = parser
    for key, page in parsed.items():
        for target in page.targets:
            path, _, anchor = target.partition('#')
            if path not in parsed or (anchor and anchor not in parsed[path].ids):
                raise ValueError(f'Unreachable link in {key}: {target}')
    if parsed['docs/user-guide/tour.md'].images < 7 or parsed['README.md'].images < 8:
        raise ValueError('Missing banner or showcase screenshots')
    print('Verified', sum(len(page.targets) for page in parsed.values()), 'internal reader links')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', type=Path, default=ROOT / 'dist/manual')
    args = parser.parse_args()
    revision = subprocess.check_output(['git', 'rev-parse', 'HEAD'], cwd=ROOT, text=True).strip()
    dirty = subprocess.run(['git', 'diff', '--quiet', 'HEAD'], cwd=ROOT).returncode
    if dirty:
        revision = 'main'
    files = {'docs/' + path for path in tracked()}
    files.update(['README.md', 'FEATURE_INVENTORY.md', 'SECURITY.md', 'CONTRIBUTING.md'])
    files.update(subprocess.check_output(['git', 'ls-files', 'packaging/*/README.md'],
                                         cwd=ROOT, text=True).splitlines())
    files.update('src/slskdN.VpnAgent/' + name for name in ('GETTING_STARTED.md', 'README.md', 'self-hosted-relay.md'))
    sections = [['docs/' + key + '/README.md', title(key + '/README.md')] for key in SECTIONS]
    pages = {}
    for path in sorted(files):
        name, body = render(path, files, revision)
        short = path.removeprefix('docs/')
        engineering = (path.startswith('docs/') and not guide(short) and short != 'CHANGELOG.md')
        section = parent(short) if path.startswith('docs/') else None
        pages[path] = {'name': name, 'body': body, 'engineering': engineering,
                       'section': 'docs/' + section + '/README.md' if section in SECTIONS else ''}
    verify(pages)
    data = {'pages': pages, 'sections': sections, 'revision': revision}
    encoded = json.dumps(data, ensure_ascii=False, separators=(',', ':')).replace('<', r'\u003c')
    source = (ASSETS / 'reader.html').read_text()
    source = source.replace('<!-- WORDMARK -->', png_url(WORDMARK))
    source = source.replace('/* STYLE */', (ASSETS / 'reader.css').read_text())
    source = source.replace('/* SCRIPT */', (ASSETS / 'reader.js').read_text())
    source = source.replace('<!-- DATA -->', encoded)
    directory = args.output.resolve()
    directory.mkdir(parents=True, exist_ok=True)
    (directory / 'index.html').write_text(source, encoding='utf-8')
    print(f'Built {len(pages)} searchable pages at {directory / "index.html"} ({revision[:12]})')


if __name__ == '__main__':
    main()
