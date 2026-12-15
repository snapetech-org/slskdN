import unittest
from unittest.mock import patch

import timeways_releases as bot


def release(number, **kwargs):
    return dict(id=number, published_at=f"2026-12-16T00:00:0{number}Z",
                tag_name=f"v{number}", draft=False, prerelease=False,
                body="private test notes") | kwargs


class TimewaysTest(unittest.TestCase):
    def test_projects(self):
        self.assertEqual(set(bot.PROJECTS), {"seerrng", "slskr", "TorrentNG", "ROMarrNG",
                                             "QuestarrNG", "chaptarrng", "bookshelfng"})
        for repo, name in bot.PROJECTS.items():
            msg = bot.message(repo, "v1/<tag>")
            self.assertEqual(msg["body"], f"{name} v1/<tag>\nRead the changelog: "
                             f"https://github.com/snapetech-org/{repo}/releases/tag/v1%2F%3Ctag%3E")
            self.assertIn("&lt;tag&gt;", msg["formatted_body"])

    @patch.object(bot, "releases", return_value=[
        release(5, draft=True), release(4, prerelease=True), release(3), release(2),
        release(1, published_at="2026-12-14T00:00:00Z")])
    @patch.object(bot, "matrix", return_value={"event_id": "$test"})
    def test_future_only(self, matrix, releases):
        state = {}
        bot.check("slskr", state, True)
        matrix.assert_not_called()
        bot.check("slskr", state, False)
        bot.check("slskr", state, False)
        self.assertEqual(matrix.call_count, 4)
        for index, tag in [(0, "v2"), (2, "v3")]:
            self.assertEqual(matrix.call_args_list[index].args[1], bot.message("slskr", tag))
            self.assertEqual(matrix.call_args_list[index + 1].args[0], bot.STATE)

    @patch.object(bot, "releases", return_value=[release(1)])
    @patch.object(bot, "matrix", return_value={})
    def test_retry(self, matrix, releases):
        state = {}
        with self.assertRaises(ValueError):
            bot.check("seerrng", state, False)
        self.assertEqual(state, {})
        matrix.return_value = {"event_id": "$test"}
        bot.check("seerrng", state, False)
        self.assertEqual(matrix.call_args_list[0], matrix.call_args_list[1])


if __name__ == "__main__":
    unittest.main()
