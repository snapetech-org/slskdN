"""Negative fixtures for the chart contract. No cluster or network required."""
from pathlib import Path
import runpy
import unittest

check = runpy.run_path(str(Path(__file__).with_name("check-helm-config-bindings.py")))


class HelmBindings(unittest.TestCase):
    def setUp(self):
        self.bindings = check["schema"]()

    def test_unknown_malformed_and_repeated_overrides(self):
        port = {"name": "SLSKD_HTTP_PORT", "value": "5030"}
        for values, error in [
            ([{"name": "SLSKD_WEB_PORT"}], "unbound"),
            ([dict(port, value="80/tcp")], "integer"),
            ([dict(port, value="2147483648")], "integer"),
            ([{"name": "SLSKD_HEADLESS", "value": "off"}], "boolean"),
            ([port, port], "repeats"),
        ]:
            with self.subTest(values=values), self.assertRaisesRegex(SystemExit, error):
                check["check_settings"](values, self.bindings, "fixture")

    def test_supported_name_with_wrong_claim(self):
        with self.assertRaisesRegex(SystemExit, "stale claim"):
            check["check_claims"](self.bindings, [("HTTP_PORT", (), "web.https.port")])

    def test_launcher_only_setting_has_no_api_path(self):
        with self.assertRaisesRegex(SystemExit, "launcher"):
            check["check_claims"](self.bindings, [("UMASK", (), "web.umask")])

    def test_shared_override_keeps_both_paths(self):
        self.assertEqual({path for path, _ in self.bindings["SLSKD_AUTO_REPLACE_INTERVAL"]},
                         {"slskd:autoreplace:intervalseconds", "slskd:global:download:autoreplaceinterval"})


if __name__ == "__main__":
    unittest.main()
