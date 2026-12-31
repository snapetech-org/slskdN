"""Read the same literal changelog section for generation and release checks."""
import argparse
from datetime import date
from pathlib import Path
import re


def section(text, version):
    prefix = f"## [{version}]"
    lines = text.splitlines()
    indexes = [i for i, line in enumerate(lines) if line.startswith(prefix)]
    if not indexes:
        return None
    if len(indexes) != 1:
        raise ValueError(f"duplicate changelog section for {version}")
    start = indexes[0]
    heading = lines[start]
    if heading == prefix:
        # Legacy backfills can use the commit date. Publishing requires a dated heading.
        released = ""
    else:
        match = re.fullmatch(re.escape(prefix) + r" — (\d{4}-\d{2}-\d{2})", heading)
        if not match:
            raise ValueError(f"malformed changelog heading for {version}")
        released = date.fromisoformat(match[1]).isoformat()
    body = []
    for line in lines[start + 1:]:
        if line.startswith("## ["):
            break
        if line != "---":
            body.append(line)
    return released, "\n".join(body).strip("\n")


def validate(text, version, notes):
    entry = section(text, version)
    if not entry or not entry[0]:
        raise ValueError(f"expected a dated section for {version}")
    released, body = entry
    lines = notes.splitlines()
    if not lines or lines[0] != f"# slskdN {version}" or sum(s.startswith("# ") for s in lines) != 1:
        raise ValueError("wrong or duplicate release title")
    if [s for s in lines if s.startswith("Released:")] != [f"Released: {released}"]:
        raise ValueError("release date must match the changelog")
    if lines.count("## Highlights") != 1:
        raise ValueError("expected one Highlights section")
    start = lines.index("## Highlights") + 1
    end = next((i for i in range(start, len(lines)) if lines[i].startswith("## ")), len(lines))
    highlights = "\n" + "\n".join(lines[start:end]) + "\n"
    if "\n" + body + "\n" not in highlights:
        raise ValueError("Highlights must include the matching changelog entry")
    if re.search(r"No recorded changes|No changes|TODO|TBD|placeholder|Add release notes here", notes, re.I):
        raise ValueError("notes contain placeholder or empty-release wording")
    # Fragment headings, provenance footers and commit summaries cannot fill an empty entry.
    visible = re.sub(r"<!--.*?-->", "", body, flags=re.S)
    bullets = re.findall(r"^- .*(?:\n[ \t]+.+)*", visible, re.M)
    size = len("".join("".join(bullets).split()))
    if not bullets or size < 80:
        raise ValueError(f"expected a changelog bullet and at least 80 non-space characters, got {size}")
    print(f"Release notes validated for {version} with {len(bullets)} changelog bullets.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("changelog", type=Path)
    parser.add_argument("version")
    parser.add_argument("notes", nargs="?", type=Path)
    args = parser.parse_args()
    try:
        text = args.changelog.read_text(encoding="utf-8")
        if args.notes:
            validate(text, args.version, args.notes.read_text(encoding="utf-8"))
        else:
            entry = section(text, args.version)
            if entry:
                print(*entry, sep="\n")
    except (ValueError, OSError) as error:
        parser.error(str(error))
