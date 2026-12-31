"""Check the recorded browser and proxy events for the three prefixed wake trials."""
import csv
import unittest
from pathlib import Path


class BackgroundWake(unittest.TestCase):
    def test_hidden_outages_recover_in_the_same_tab(self):
        path = Path(__file__).resolve().parents[1] / "docs/dev/browser-20261231/background.csv"
        with path.open(encoding="utf-8") as source:
            rows = list(csv.DictReader(source))
        offline = [i for i, row in enumerate(rows) if row["event"] == "offline"]
        self.assertEqual(len(offline), 3)
        for start, zoom in zip(offline, ("100", "200", "200")):
            with self.subTest(zoom=zoom):
                def next_event(name, after):
                    return next(i for i in range(after + 1, len(rows)) if rows[i]["event"] == name)

                restored = next_event("restored", start)
                hub = next_event("hub", restored)
                snapshot = next_event("snapshot", hub)
                recovered = next_event("page", snapshot)
                self.assertGreater(int(rows[restored]["receivedMs"]) - int(rows[start]["receivedMs"]), 33000)
                self.assertEqual(rows[start - 1]["phase"], "disconnected")
                self.assertEqual(rows[start - 1]["visibility"], "hidden")
                pages = [r for r in rows[start:hub] if r["event"] == "page"]
                self.assertGreater(len(pages), 3)
                self.assertTrue(all(r["visibility"] == "hidden" for r in pages[:-1]))
                self.assertTrue(any(int(r["receivedMs"]) >= int(rows[restored]["receivedMs"])
                                    for r in pages[:-1]))
                self.assertEqual(pages[-2]["phase"], "stale")
                self.assertEqual(pages[-1]["visibility"], "visible")
                self.assertEqual(rows[recovered]["phase"], "disconnected")
                self.assertEqual(rows[recovered]["visibility"], "visible")
                for row in [rows[start - 1], *pages, rows[recovered]]:
                    self.assertEqual(row["path"], "/check/dashboard")
                    self.assertEqual(row["pixelRatioPercent"], zoom)
                    if zoom == "200":
                        self.assertEqual(row["activeElement"], "Search")

        self.assertEqual(rows[-1]["path"], "/check/searches")
        self.assertEqual(rows[-1]["activeElement"], "Search")


if __name__ == "__main__":
    unittest.main()
