"""Keep fork identity and network choices together before install instructions."""
import argparse
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
NOTICE = """> **slskdN** is SnapeTech’s unofficial fork of [slskd](https://github.com/slskd/slskd).
> An install can replace the `slskd` service or reuse its data. Back up before migrating.
> Public peer discovery is on by default on main. DHT peers can see your IP address and port.
> [Choose discovery settings before launch](https://github.com/snapetech-org/slskdN/blob/main/docs/networking/privacy.md) · [Get slskdN support](https://github.com/snapetech-org/slskdN/issues)"""


def guides():
    yield "README.md"
    for page in ("getting-started", "getting-started/README", "installation/README",
                 "installation/linux", "installation/archives", "installation/compose",
                 "docker", "build", "migration/trial", "migration/upgrade"):
        yield f"docs/{page}.md"
    for path in sorted((ROOT / "packaging").rglob("README.md")):
        name = path.relative_to(ROOT).as_posix()
        # Smoke is an operator test guide. YunoHost assembles its README from doc/.
        if name not in ("packaging/smoke/README.md", "packaging/yunohost/slskdn_ynh/README.md"):
            yield name
    for page in ("DESCRIPTION", "PRE_INSTALL"):
        yield f"packaging/yunohost/slskdn_ynh/doc/{page}.md"


def with_notice(name, text):
    if name == "README.md":
        marker = "## Quick Start\n"
    elif "<!-- /manual-nav -->" in text:
        marker = "<!-- /manual-nav -->\n"
    elif text.startswith("# "):
        marker = text.splitlines(keepends=True)[0]
    else:
        marker = ""
    pos = text.index(marker) + len(marker)
    return text[:pos] + ("\n" if marker else "") + NOTICE + "\n\n" + text[pos:].lstrip("\n")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--insert", action="store_true", help="Insert notices in new guides")
    args = parser.parse_args()
    errors = []
    pages = list(guides())
    for page in pages:
        path = ROOT / page
        text = path.read_text(encoding="utf-8")
        if args.insert and NOTICE not in text and "> **slskdN** is SnapeTech" not in text:
            text = with_notice(page, text)
            path.write_text(text, encoding="utf-8")
        if text.count(NOTICE) != 1 or text != with_notice(page, text.replace(NOTICE + "\n\n", "")):
            errors.append(page)
    if errors:
        raise SystemExit("Check the pre-install notice in " + ", ".join(errors))
    print(f"Verified fork, collision, discovery and support notices in {len(pages)} install sources.")
