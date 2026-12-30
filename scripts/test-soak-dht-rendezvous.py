#!/usr/bin/env python3
"""Unit tests for the DHT soak collector's progress guards."""

import datetime as dt
import importlib.util
from pathlib import Path
import unittest


script_path = Path(__file__).with_name('soak-dht-rendezvous.py')
spec = importlib.util.spec_from_file_location('soak_dht_rendezvous', script_path)
soak = importlib.util.module_from_spec(spec)
spec.loader.exec_module(soak)


class DhtSoakProgressTests(unittest.TestCase):
    def setUp(self):
        self.now = dt.datetime(2026, 12, 29, 12, 0, tzinfo=dt.timezone.utc)
        self.started = self.now - dt.timedelta(minutes=5)
        self.status = {
            'isEnabled': True,
            'lanOnly': False,
            'isBeaconCapable': True,
            'lastAnnounceTime': '2026-12-29T11:58:00Z',
        }

    def test_recent_public_announce_passes(self):
        value = soak.validate_public_progress(self.status, self.now, self.started, 1800, 1800)
        self.assertEqual(value, dt.datetime(2026, 12, 29, 11, 58, tzinfo=dt.timezone.utc))

    def test_invalid_sample_intervals_fail(self):
        soak.validate_interval(self.now, self.now + dt.timedelta(seconds=61), 60, 10)
        for seconds in (-1, 0, 71, 120):
            with self.subTest(seconds=seconds), self.assertRaisesRegex(ValueError, 'interval'):
                soak.validate_interval(self.now, self.now + dt.timedelta(seconds=seconds), 60, 10)

    def test_future_announce_fails(self):
        self.status['lastAnnounceTime'] = '2026-12-29T13:00:00Z'
        with self.assertRaisesRegex(ValueError, 'future'):
            soak.validate_public_progress(self.status, self.now, self.started, 1800, 1800)

    def test_lan_only_policy_fails(self):
        self.status['lanOnly'] = True
        with self.assertRaisesRegex(ValueError, 'public mode'):
            soak.validate_public_progress(self.status, self.now, self.started, 1800, 1800)

    def test_missing_announce_is_allowed_only_during_startup_grace(self):
        self.status['lastAnnounceTime'] = None
        soak.validate_public_progress(self.status, self.now, self.started, 600, 1800)
        with self.assertRaisesRegex(ValueError, 'startup grace'):
            soak.validate_public_progress(self.status, self.now, self.started - dt.timedelta(hours=1), 600, 1800)

    def test_stale_announce_fails(self):
        self.status['lastAnnounceTime'] = '2026-12-29T10:00:00Z'
        with self.assertRaisesRegex(ValueError, 'stale'):
            soak.validate_public_progress(self.status, self.now, self.started, 1800, 1800)

    def test_not_beacon_capable_fails(self):
        self.status['isBeaconCapable'] = False
        with self.assertRaisesRegex(ValueError, 'beacon-capable'):
            soak.validate_public_progress(self.status, self.now, self.started, 1800, 1800)


if __name__ == '__main__':
    unittest.main()
