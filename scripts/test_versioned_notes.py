import unittest
from pathlib import Path

from release_notes import format_curated_notes, is_release_note_path, read_release_notes
from versioned_notes import section, validate

VERSION = "2026121619-slskdn.362"
HEADER = f"## [{VERSION}] — 2026-12-16"
BULLET = "- Check that background searches respect the configured cooldown before starting the next queued job."
NOTES = f"# slskdN {VERSION}\n\nReleased: 2026-12-16\n\n## Highlights\n\n{BULLET}\n"


class VersionedNotes(unittest.TestCase):
    def test_literal_version_and_boundaries(self):
        text = f"{HEADER.replace('.', 'x')}\n- other\n{HEADER}\n{BULLET}\n---\n## [older]\n- old"
        self.assertEqual(section(text, VERSION), ("2026-12-16", BULLET))
        validate(text, VERSION, NOTES)

    def test_invalid_or_ambiguous_headers(self):
        for heading in [HEADER + " draft", HEADER.replace("12-16", "02-30"),
                        HEADER + "\n" + HEADER, HEADER.split(" —")[0], HEADER.replace(".", "x")]:
            with self.subTest(heading=heading), self.assertRaises(ValueError):
                validate(heading + "\n" + BULLET, VERSION, NOTES)

    def test_fallback_cannot_replace_missing_or_short_bullets(self):
        for body in ["", "- tiny", "<!--\n" + BULLET + "\n-->"]:
            with self.subTest(body=body), self.assertRaises(ValueError):
                validate(HEADER + "\n" + body, VERSION, NOTES + "\n" + body)

    def test_reject_mismatched_output(self):
        for notes in [NOTES.replace("12-16", "12-17"), NOTES + NOTES,
                      NOTES.replace(BULLET, "## Other\n" + BULLET), NOTES + "TODO"]:
            with self.assertRaises(ValueError):
                validate(HEADER + "\n" + BULLET, VERSION, notes)

    def test_all_repo_fragments_are_parseable(self):
        root = Path(__file__).resolve().parents[1]
        files = [str(p.relative_to(root)) for p in (root / "release-notes").glob("*.md")]
        entries = [{"file": f} for f in files if is_release_note_path(f)]
        notes, errors = read_release_notes(entries, "WORKTREE", root)
        self.assertEqual(errors, [])
        self.assertTrue(notes)

    def test_security_actions_appear_before_features(self):
        notes = [dict(category=c, area=c, action="none", breaking=False, body="Change")
                 for c in ("added", "security")]
        rendered = format_curated_notes(notes)
        self.assertLess(rendered.index("#### Security"), rendered.index("#### Added"))


if __name__ == "__main__":
    unittest.main()
