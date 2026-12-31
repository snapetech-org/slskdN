import unittest

from support_outcomes import summarize


class Outcomes(unittest.TestCase):
    def setUp(self):
        self.snapshot = {"cohorts": {"neither": {"issues": [1]}}}
        self.issue = dict(number=1, state="closed", comments=1,
                          created_at="2026-12-01T00:00:00Z", user={"id": 2})
        self.comment = dict(id=3, issue_url="issues/1", created_at="2026-12-01T00:01:00Z",
                            user={"type": "User", "id": 2}, body="private text .119")
        self.review = (1, 3, ".119", "confirmed")

    def report(self, **changes):
        return summarize(self.snapshot, [self.issue], [dict(self.comment, **changes)], [self.review])

    def test_confirmation(self):
        result = self.report()
        self.assertEqual(60, result["medianSecondsToConfirmation"])
        self.assertNotIn("private text", str(result))

    def test_no_confirmation(self):
        self.review = (1, 3, None, "repeat")
        result = self.report()
        self.assertIsNone(result["medianSecondsToConfirmation"])
        self.assertEqual(1, result["unverifiedInReview"])

    def test_bot_outside_review(self):
        self.comment["user"] = {"id": 4, "type": "Bot"}
        result = summarize(self.snapshot, [self.issue], [self.comment], [])
        self.assertEqual([[1, 3]], result["botComments"])

    def test_reject_mismatches(self):
        for change in (dict(user={"type": "User", "id": 4}), dict(body="no version"),
                       dict(created_at="2025-01-01T00:00:00Z"), dict(issue_url="issues/2")):
            with self.subTest(change=change), self.assertRaises(ValueError):
                self.report(**change)

    def test_reject_incomplete_or_duplicate_pages(self):
        for comments in ([], [self.comment, self.comment]):
            with self.assertRaises(ValueError):
                summarize(self.snapshot, [self.issue], comments, [])


if __name__ == "__main__":
    unittest.main()
