"""Inventory decisions must be supported by a policy and appropriate proof."""
import runpy
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[1]
check = runpy.run_path(str(ROOT / "scripts/check-feature-inventory.py"))["check"]
inventory = (ROOT / "FEATURE_INVENTORY.md").read_text(encoding="utf-8")


class InventoryTests(unittest.TestCase):
    def test_rejects_missing_policy_or_mismatched_decision(self):
        for old, new in [
            ("- **gate** —", "- **unassigned** —"),
            ("| moved-to-slskr | move-to-slskr |", "| moved-to-slskr | keep |"),
            ("| experimental | gate |", "| experimental | unassigned |"),
            ("| broken | remove |", "| broken | keep |"),
        ]:
            with self.subTest(old=old):
                self.assertIn(old, inventory)
                with self.assertRaisesRegex(ValueError, "maintenance policy"):
                    check(inventory.replace(old, new, 1))


if __name__ == "__main__":
    unittest.main()
