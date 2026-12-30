#!/usr/bin/env python3
"""Check or refresh the catalog totals in the localization roadmap."""
import argparse
import json
from pathlib import Path
import re

root = Path(__file__).resolve().parents[1]
web = root / "src/web"
parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("--write", action="store_true")
args = parser.parse_args()

selector = (web / "src/lib/interfaceLocale.js").read_text(encoding="utf-8")
options = selector.split("export const INTERFACE_LANGUAGE_OPTIONS = [", 1)[1].split("];", 1)[0]
languages = re.findall(r"""value:\s*['"]([^'"]+)['"]""", options)
catalogs = {p.stem: p for p in (web / "public/locales").glob("*.json")}
if sorted(languages) != sorted(["en", *catalogs]) or not catalogs:
    raise SystemExit("Interface language options and catalogs disagree")
keys = None
for path in catalogs.values():
    current = json.loads(path.read_text(encoding="utf-8")).keys()
    if keys is not None and keys != current:
        raise SystemExit(f"Catalog keys differ in {path.name}")
    keys = current

statement = (f"The current catalogs contain {len(keys):,} source keys across {len(catalogs)} locales, "
             f"supporting {len(languages)} interface languages including English.")
roadmap = root / "docs/localization-roadmap.md"
before = roadmap.read_text(encoding="utf-8")
after, count = re.subn(r"^The current catalogs contain [^.]+\.", statement, before, flags=re.M)
if count != 1:
    raise SystemExit("Expected a single catalog summary in the roadmap")
if args.write:
    roadmap.write_text(after, encoding="utf-8")
elif before != after:
    raise SystemExit("Run python3 scripts/check-locale-counts.py --write")
print(statement)
