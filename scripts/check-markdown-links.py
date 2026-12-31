#!/usr/bin/env python3
"""Validate local destinations and heading anchors in tracked Markdown."""

from __future__ import annotations

import html
import re
import subprocess
import sys
import tempfile
import urllib.parse
from pathlib import Path


FENCE = re.compile(r"^ {0,3}(?P<fence>`{3,}|~{3,}).*$")
HTML_TARGET = re.compile(r"\b(?:href|src)\s*=\s*(?:\"([^\"]+)\"|'([^']+)'|([^\s>]+))", re.I)
REF_DEF = re.compile(r"^ {0,3}\[[^\]]+\]:\s*(?:<([^>]+)>|(\S+))", re.M)
ATX = re.compile(r"^ {0,3}(#{1,6})\s+(.+?)\s*#*\s*$")
SETEXT = re.compile(r"^ {0,3}(=+|-+)\s*$")


def without_code(text: str) -> str:
    """Blank fenced and inline code while preserving line boundaries."""
    result: list[str] = []
    fence_char = ""
    fence_len = 0
    for line in text.splitlines(keepends=True):
        match = FENCE.match(line)
        if fence_char:
            closing = match and match.group("fence")[0] == fence_char and len(match.group("fence")) >= fence_len
            result.append("\n" if line.endswith("\n") else "")
            if closing:
                fence_char = ""
                fence_len = 0
            continue
        if match:
            fence_char = match.group("fence")[0]
            fence_len = len(match.group("fence"))
            result.append("\n" if line.endswith("\n") else "")
            continue
        result.append(line)
    text = "".join(result)
    return re.sub(r"(`+)(?:(?!\1).)*?\1", lambda m: "\n" * m.group(0).count("\n"), text, flags=re.S)


def destinations(text: str) -> list[str]:
    """Read Markdown inline/reference destinations and HTML href/src values."""
    text = without_code(text)
    found = [html.unescape(a or b).strip() for a, b in REF_DEF.findall(text)]
    pos = 0
    while True:
        marker = text.find("](", pos)
        if marker < 0:
            break
        i = marker + 2
        while i < len(text) and text[i].isspace():
            i += 1
        if i < len(text) and text[i] == "<":
            end = text.find(">", i + 1)
            if end < 0:
                pos = i + 1
                continue
            found.append(html.unescape(text[i + 1 : end]).strip())
            pos = end + 1
            continue
        start = i
        depth = 0
        escaped = False
        while i < len(text):
            char = text[i]
            if escaped:
                escaped = False
            elif char == "\\":
                escaped = True
            elif char == "(" and depth == 0:
                depth += 1
            elif char == ")":
                if depth == 0:
                    break
                depth -= 1
            elif char.isspace() and depth == 0:
                break
            i += 1
        value = text[start:i].strip()
        if value:
            found.append(html.unescape(value.replace("\\)", ")").replace("\\(", "(")))
        pos = max(i + 1, marker + 2)
    found.extend(html.unescape(a or b or c).strip() for a, b, c in HTML_TARGET.findall(text))
    return found


def slug(value: str) -> str:
    value = re.sub(r"<!--.*?-->", "", value, flags=re.DOTALL)
    value = re.sub(r"!\[([^\]]*)\]\([^)]*\)", r"\1", value)
    value = re.sub(r"\[([^\]]+)\]\([^)]*\)", r"\1", value)
    value = re.sub(r"<[^>]*>", "", value)
    value = re.sub(r"`+([^`]*)`+", r"\1", value)
    value = html.unescape(value).lower().strip()
    value = re.sub(r"\s+", "-", value)
    return "".join(ch for ch in value if ch.isalnum() or ch in "-_")


def anchors(text: str) -> set[str]:
    text = without_code(text)
    result = set(re.findall(r"\b(?:id|name)\s*=\s*[\"']([^\"']+)[\"']", text, re.I))
    counts: dict[str, int] = {}
    lines = text.splitlines()
    for index, line in enumerate(lines):
        match = ATX.match(line)
        title = match.group(2) if match else None
        if title is None and index + 1 < len(lines) and SETEXT.match(lines[index + 1]):
            title = line.strip()
        if title is None:
            continue
        custom = re.search(r"\s+\{#([^}]+)\}\s*$", title)
        if custom:
            result.add(custom.group(1))
            title = title[: custom.start()]
        base = slug(title)
        if not base:
            continue
        number = counts.get(base, 0)
        counts[base] = number + 1
        result.add(base if number == 0 else f"{base}-{number}")
    return result


def link_errors(root: Path, files: list[Path]) -> tuple[int, list[str]]:
    root = root.resolve()
    contents: dict[Path, str] = {}
    anchor_cache: dict[Path, set[str]] = {}
    for relative in files:
        path = (root / relative).resolve()
        try:
            contents[path] = path.read_text(encoding="utf-8")
        except (OSError, UnicodeError):
            continue
        anchor_cache[path] = anchors(contents[path])

    errors: list[str] = []
    checked = 0
    for source, text in contents.items():
        for target in destinations(text):
            if not target or target.startswith("#"):
                target_path, fragment = source, target[1:] if target.startswith("#") else ""
            else:
                parsed = urllib.parse.urlsplit(target)
                if parsed.scheme or parsed.netloc or target.startswith("//"):
                    continue
                target_path = source if not parsed.path else (source.parent / urllib.parse.unquote(parsed.path)).resolve()
                fragment = urllib.parse.unquote(parsed.fragment)
                if not target_path.exists():
                    errors.append(f"{source.relative_to(root)}: missing target {target!r}")
                    continue
            checked += 1
            if fragment and target_path in anchor_cache and fragment not in anchor_cache[target_path]:
                errors.append(f"{source.relative_to(root)}: missing anchor {fragment!r} in {target_path.relative_to(root)}")
    return checked, errors


def tracked_markdown(root: Path) -> list[Path]:
    result = subprocess.run(
        ["git", "ls-files", "-z", "--", "*.md", "*.markdown"],
        cwd=root,
        check=True,
        capture_output=True,
    )
    files = [Path(item.decode("utf-8")) for item in result.stdout.split(b"\0") if item]
    # Historical snapshots and the working memory log intentionally preserve
    # links from older trees. Current docs must stay navigable; archived links
    # are not current operator guidance and are retained as history.
    return [path for path in files if not path.as_posix().startswith(("docs/archive/", "memory-bank/"))]


def self_test() -> None:
    with tempfile.TemporaryDirectory(prefix="slskdn-markdown-links-") as temporary:
        root = Path(temporary)
        (root / "target.md").write_text("# Heading\n\n## Repeat\n\n## Repeat\n\n<a id='custom-id'></a>\n", encoding="utf-8")
        (root / "source.md").write_text(
            "[valid](target.md#heading) [duplicate](target.md#repeat-1) [custom](target.md#custom-id)\n"
            "`[ignored](missing-inline.md)`\n```md\n[ignored](missing-fenced.md)\n```\n"
            "[broken](target.md#not-here) [missing](absent.md)\n",
            encoding="utf-8",
        )
        checked, errors = link_errors(root, [Path("source.md"), Path("target.md")])
        if checked != 4 or len(errors) != 2 or not any("missing anchor" in error for error in errors) or not any("missing target" in error for error in errors):
            raise AssertionError(f"Markdown link checker fixture failed: checked={checked}, errors={errors}")


def main() -> int:
    root = Path(__file__).resolve().parents[1]
    try:
        self_test()
        files = tracked_markdown(root)
        checked, errors = link_errors(root, files)
    except Exception as error:  # Keep CI output actionable.
        print(f"Markdown link check failed: {error}", file=sys.stderr)
        return 2
    if errors:
        print("Local Markdown link errors:", file=sys.stderr)
        for error in errors:
            print(f"  {error}", file=sys.stderr)
        print(f"Checked {checked} local destinations across {len(files)} Markdown files; found {len(errors)} errors.", file=sys.stderr)
        return 1
    print(f"Markdown link check passed: {checked} local destinations across {len(files)} tracked Markdown files.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
