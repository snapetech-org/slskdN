"""Check that the handoff cannot silently lose work or overstate verification."""
import unittest

from check_handoff import HANDOFF, REGISTER, changes, reconcile

register = REGISTER.read_text(encoding="utf-8")
handoff = HANDOFF.read_text(encoding="utf-8")


class HandoffTests(unittest.TestCase):
    def test_compare_keeps_reopened_work_separate_even_if_totals_match(self):
        old = reconcile(register, handoff)
        new = reconcile(register, handoff)
        verified = next(k for k, row in old["findings"].items() if row["state"] == "Verified")
        pending = next(k for k, row in old["findings"].items() if row["state"] != "Verified")
        new["findings"][verified]["state"] = "In progress"
        new["findings"][pending].update(state="Verified", acceptance="Different test")
        result = changes(old, new)
        self.assertEqual(result["reopened"], [verified])
        self.assertEqual(result["now_verified"], [pending])
        self.assertEqual(result["changed_acceptance"], [pending])
        self.assertEqual(result["original_count"], len(result["still_outstanding"]) + 1)

    def test_rejects_missing_or_duplicate_finding(self):
        for replacement in ("### F58", "### F85", ""):
            with self.subTest(replacement=replacement), self.assertRaises(ValueError):
                reconcile(register.replace("### F56\n", replacement + "\n", 1), handoff)

    def test_rejects_missing_duplicate_or_misassigned_task(self):
        task = next(line for line in handoff.splitlines() if line.startswith("| [F"))
        for replacement in ("", task + "\n" + task, task.replace(" | W", " | X")):
            with self.subTest(replacement=replacement), self.assertRaises(ValueError):
                reconcile(register, handoff.replace(task, replacement))

    def test_rejects_bad_priority_totals_and_checkbox(self):
        for original, invalid in [
            ("- [x] Verified", "- [ ] Verified"),
            ("**P1** —", "**P2** —"),
            ("| 9 | 2 | 7 | 0 |", "| 8 | 2 | 7 | 0 |"),
        ]:
            with self.subTest(original=original):
                self.assertIn(original, register)
                with self.assertRaises(ValueError):
                    reconcile(register.replace(original, invalid, 1), handoff)
        with self.assertRaises(ValueError):
            reconcile(register, handoff.replace(" verified,", " qualified,", 1))


if __name__ == "__main__":
    unittest.main()
