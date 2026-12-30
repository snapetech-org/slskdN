#!/usr/bin/env python3
"""Prepare the offline manual, or explicitly publish it to this project's GitHub Pages."""
import argparse
import json
from pathlib import Path
import subprocess
import sys
import tempfile

ROOT = Path(__file__).resolve().parents[1]
PROJECT = 'snapetech-org/slskdN'
REMOTE = f'https://github.com/{PROJECT}.git'
API = f'repos/{PROJECT}'
BRANCH = 'gh-pages'
MARKER = 'slskdn-manual.txt'


def run(*command, cwd=ROOT, stdin=None):
    return subprocess.check_output(command, cwd=cwd, input=stdin, text=True).strip()


def api(endpoint, method='GET', data=None):
    args = ['gh', 'api', '--hostname', 'github.com', '--method', method, endpoint]
    if data is not None:
        args += ['--input', '-']
    result = run(*args, stdin=json.dumps(data) if data is not None else None)
    return json.loads(result) if result else {}


def verify_target():
    if run('git', 'branch', '--show-current') != 'main' or run('git', 'status', '--porcelain'):
        raise SystemExit('Publish a clean main checkout only.')
    revision = run('git', 'rev-parse', 'HEAD')
    if api(API + '/branches/main')['commit']['sha'] != revision:
        raise SystemExit('Local checkout differs from the published main branch.')
    repo = api(API)
    if repo['has_pages']:
        pages = api(API + '/pages')
        source = pages.get('source') or {}
        if source.get('branch') != BRANCH or source.get('path') != '/' or pages.get('build_type') == 'workflow':
            raise SystemExit('A different Pages source is active. No changes made.')
    return revision, repo


def publish(directory, revision, repo):
    def git(*args):
        return run('git', *args, cwd=directory)

    git('init', '-q', '-b', BRANCH)
    git('remote', 'add', 'origin', REMOTE)
    if git('ls-remote', '--heads', 'origin', BRANCH):
        git('fetch', '--depth=1', 'origin', BRANCH)
        allowed = {MARKER, '.nojekyll', 'index.html'}
        if set(git('ls-tree', '-r', '--name-only', 'FETCH_HEAD').splitlines()) != allowed:
            raise SystemExit('Existing Pages files are not managed by this publisher.')
        if not git('show', 'FETCH_HEAD:' + MARKER).startswith(PROJECT + ' '):
            raise SystemExit('Pages marker belongs to another project.')
        # Keep the freshly generated files while adopting the current remote parent.
        git('reset', '--mixed', 'FETCH_HEAD')
    (directory / MARKER).write_text(PROJECT + ' ' + revision + '\n')
    (directory / '.nojekyll').touch()
    git('add', '--', MARKER, '.nojekyll', 'index.html')
    if git('status', '--porcelain'):
        git('commit', '-q', '-m', 'Publish slskdN manual for ' + revision[:12])
        if api(API + '/branches/main')['commit']['sha'] != revision:
            raise SystemExit('Main changed during the build. Rebuild on the current checkout.')
        git('push', 'origin', 'HEAD:refs/heads/' + BRANCH)
    if not repo['has_pages']:
        api(API + '/pages', 'POST', {'source': {'branch': BRANCH, 'path': '/'}})
    print('Deployment requested. Verify status at https://github.com/' + PROJECT + '/settings/pages')


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--publish', action='store_true', help='push the rendered manual and enable Pages')
    args = parser.parse_args()
    print(f'Destination: {PROJECT}, branch {BRANCH}, root directory', flush=True)
    if args.publish:
        revision, repo = verify_target()
    for check in ('check-manual.py', 'check-markdown-links.py'):
        print(run(sys.executable, 'scripts/' + check))
    with tempfile.TemporaryDirectory() as tmp:
        directory = Path(tmp)
        print(run(sys.executable, 'scripts/build-manual.py', '--output', tmp))
        if args.publish:
            publish(directory, revision, repo)
        else:
            print('Dry run complete. No GitHub changes.')


if __name__ == '__main__':
    main()
