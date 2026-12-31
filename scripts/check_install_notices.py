"""Keep fork identity and network choices together before install instructions."""
import argparse
import textwrap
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


def check_prompts():
    for recipe in ("PKGBUILD", "PKGBUILD-bin"):
        text = (ROOT / "packaging/aur" / recipe).read_text()
        description, = [line.lower() for line in text.splitlines() if line.startswith("pkgdesc=")]
        if not all(term in description for term in ("unofficial", "dht", "by default", "ip address", "port", "opt out")):
            raise SystemExit(f"Incomplete AUR listing in {recipe}")
    files = (
        "packaging/docker/overview.md",
        "Formula/slskdn.rb", "packaging/homebrew/Formula/slskdn.rb",
        "packaging/scripts/update-stable-release-metadata.sh", "packaging/aur/slskd.install",
        "packaging/chocolatey/slskdn.nuspec", "packaging/chocolatey/tools/chocolateyinstall.ps1",
        "packaging/debian/control", "packaging/debian/postinst", "packaging/rpm/slskdn.spec", "packaging/snap/snapcraft.yaml",
        "packaging/flatpak/slskdn.metainfo.xml.in", "packaging/synology-spk/scripts/postinst",
        "packaging/truenas-scale/charts/slskdn/questions.yaml", "packaging/unraid/slskdn.xml",
        "packaging/winget/snapetech.slskdn.locale.en-US.yaml", "packaging/scripts/update-winget-manifests.sh",
        "packaging/yunohost/slskdn_ynh/doc/PRE_INSTALL.md",
    )
    for name in files:
        copy = " ".join((ROOT / name).read_text(encoding="utf-8").lower().split())
        if name == "packaging/rpm/slskdn.spec":
            copy = copy.split("%post ", 1)[-1].split("%preun", 1)[0]
        if name in {"packaging/rpm/slskdn.spec", "packaging/debian/postinst", "packaging/aur/slskd.install"}:
            for notice in ("lan_only: true", "web.authentication.password", "does not route traffic"):
                if notice not in copy.split("sudo systemctl enable", 1)[0]:
                    raise SystemExit(f"Missing {notice!r} before service activation in {name}")
        for term in ("dht", "by default", "ip address", "port", "lan_only: true", "save dht", "restart"):
            if term not in copy:
                raise SystemExit(f"Missing {term!r} in {name}")

    workflow = (ROOT / ".github/workflows/build-on-tag.yml").read_text(encoding="utf-8")
    if 'TAG="${{ needs.parse.outputs.release_tag }}"' not in workflow:
        raise SystemExit("Homebrew tap must use the exact published release tag")
    if "github.com/snapetech-org/homebrew-slskdn.git tap" not in workflow:
        raise SystemExit("Homebrew publisher points at the wrong tap repository")
    marker = "cat > Formula/slskdn.rb <<EOF\n"
    if marker not in workflow:
        raise SystemExit("Missing generated Homebrew formula in the release workflow")
    formula_lines = workflow.split(marker, 1)[1].splitlines(keepends=True)
    body = []
    for line in formula_lines:
        if line.strip() == "EOF":
            break
        body.append(line)
    else:
        raise SystemExit("Unterminated generated Homebrew formula in the release workflow")
    generated_formula = " ".join(textwrap.dedent("".join(body)).lower().split())
    for term in ("public dht discovery is on by default", "ip address and port",
                 "lan_only: true", "save dht", "restart"):
        if term not in generated_formula:
            raise SystemExit(f"Missing {term!r} in generated Homebrew tap formula")
    print(f"Checked public discovery disclosures in {len(files) + 1} package sources, including the generated Homebrew tap formula.")


if __name__ == "__main__":
    check_prompts()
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
