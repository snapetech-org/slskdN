import unittest

from verify_local_image_attribution import failures


class LocalImageAttributionTests(unittest.TestCase):
    def setUp(self):
        self.report = {
            "sources": {"LICENSE": {}, "NOTICE": {}},
            "image": {
                "platform": "linux/amd64",
                "notices": {"LICENSE": "match", "NOTICE": "line-endings"},
                "bundleLinks": {
                    "https://github.com/snapetech-org/slskdN": True,
                    "https://github.com/slskd/slskd": True,
                },
            },
            "artifacts": [{"name": "candidate.zip", "checks": {"LICENSE": "match", "NOTICE": "match"}}],
        }

    def test_accepts_only_complete_notice_and_source_link_evidence(self):
        self.assertEqual(failures(self.report), [])

    def test_rejects_missing_notice_and_source_link(self):
        self.report["image"]["notices"]["NOTICE"] = "missing"
        self.report["image"]["bundleLinks"]["https://github.com/slskd/slskd"] = False
        self.assertEqual(len(failures(self.report)), 2)

    def test_rejects_different_inventory_and_unsupported_platform(self):
        self.report["image"]["platform"] = "linux/386"
        self.report["artifacts"][0]["checks"].pop("NOTICE")
        self.assertEqual(len(failures(self.report)), 2)


if __name__ == "__main__":
    unittest.main()
