#!/usr/bin/env python3
"""Durably record public-DHT progress and process resources for a soak run."""

from __future__ import annotations

import argparse
import datetime as dt
import json
import os
from pathlib import Path
import sys
import time
from urllib.request import Request, urlopen


def metric(payload: dict, *names: str, default=None):
    for name in names:
        if name in payload:
            return payload[name]
    return default


def parse_timestamp(value):
    if not isinstance(value, str) or not value.strip():
        return None
    normalized = value.strip().replace('Z', '+00:00')
    parsed = dt.datetime.fromisoformat(normalized)
    if parsed.tzinfo is None:
        parsed = parsed.replace(tzinfo=dt.timezone.utc)
    return parsed.astimezone(dt.timezone.utc)


def validate_public_progress(payload: dict, now: dt.datetime, started_at: dt.datetime,
                             startup_grace_seconds: int, max_announce_age_seconds: int):
    enabled = metric(payload, 'isEnabled', 'IsEnabled', default=False)
    lan_only = metric(payload, 'lanOnly', 'LanOnly', default=True)
    beacon_capable = metric(payload, 'isBeaconCapable', 'IsBeaconCapable', default=False)
    if enabled is not True or lan_only is not False:
        raise ValueError('DHT policy changed away from enabled public mode during the soak')
    if beacon_capable is not True:
        raise ValueError('DHT is not beacon-capable; successful public announcements cannot be measured')
    last_announce = parse_timestamp(metric(payload, 'lastAnnounceTime', 'LastAnnounceTime'))
    if last_announce is None:
        if (now - started_at).total_seconds() > startup_grace_seconds:
            raise ValueError('No successful DHT announce was observed before startup grace expired')
        return None
    age = (now - last_announce).total_seconds()
    if age < 0:
        raise ValueError('Last successful DHT announce is in the future')
    if age > max_announce_age_seconds:
        raise ValueError(f'Last successful DHT announce is stale ({int(age)} seconds old)')
    return last_announce


def validate_interval(previous, observed, interval_seconds, request_timeout_seconds):
    if previous is None:
        return
    elapsed = (observed - previous).total_seconds()
    if elapsed <= 0 or elapsed > interval_seconds + request_timeout_seconds:
        raise ValueError(f'Invalid telemetry interval ({elapsed:.2f} seconds)')


def process_resources(pid: int) -> dict:
    proc = Path('/proc') / str(pid)
    status = (proc / 'status').read_text(encoding='utf-8')
    rss_bytes = None
    for line in status.splitlines():
        if line.startswith('VmRSS:'):
            rss_bytes = int(line.split()[1]) * 1024
            break
    if rss_bytes is None:
        raise RuntimeError(f'Could not read VmRSS for process {pid}')
    socket_fds = 0
    for entry in (proc / 'fd').iterdir():
        try:
            if os.readlink(entry).startswith('socket:['):
                socket_fds += 1
        except FileNotFoundError:
            continue
    return {'pid': pid, 'processRssBytes': rss_bytes, 'processSocketFdCount': socket_fds}


def fetch_status(base_url: str, token: str, timeout_seconds: float) -> dict:
    url = base_url.rstrip('/') + '/api/v0/dht/status'
    request = Request(url, headers={'Authorization': f'Bearer {token}', 'Accept': 'application/json'})
    with urlopen(request, timeout=timeout_seconds) as response:
        payload = json.load(response)
    if not isinstance(payload, dict):
        raise ValueError('DHT status response was not a JSON object')
    return payload


def append_sample(path: Path, sample: dict) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open('a', encoding='utf-8') as stream:
        stream.write(json.dumps(sample, sort_keys=True, separators=(',', ':')) + '\n')
        stream.flush()
        os.fsync(stream.fileno())


def read_pid(args) -> int:
    if args.pid_file:
        text = Path(args.pid_file).read_text(encoding='ascii').strip()
        pid = int(text)
    else:
        pid = args.pid
    if pid <= 0:
        raise ValueError('PID must be a positive integer')
    return pid


def main(argv=None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--base-url', required=True, help='slskdN base URL, without an API path')
    parser.add_argument('--token-file', required=True, help='file containing an administrator API bearer token')
    pid_group = parser.add_mutually_exclusive_group(required=True)
    pid_group.add_argument('--pid', type=int, help='Linux process ID for the daemon')
    pid_group.add_argument('--pid-file', help='file containing the current Linux daemon PID')
    parser.add_argument('--output', required=True, help='append-only JSONL telemetry path')
    parser.add_argument('--duration-hours', type=float, default=120)
    parser.add_argument('--interval-seconds', type=float, default=60)
    parser.add_argument('--request-timeout-seconds', type=float, default=10)
    parser.add_argument('--startup-grace-seconds', type=int, default=1800)
    parser.add_argument('--max-announce-age-seconds', type=int, default=1800)
    args = parser.parse_args(argv)
    if min(args.duration_hours, args.interval_seconds, args.request_timeout_seconds) <= 0:
        parser.error('duration, interval and request timeout must be positive')
    if min(args.startup_grace_seconds, args.max_announce_age_seconds) <= 0:
        parser.error('announce grace and age limits must be positive')
    token = Path(args.token_file).read_text(encoding='utf-8').strip()
    if not token:
        parser.error('token file is empty')

    output = Path(args.output)
    output.parent.mkdir(parents=True, exist_ok=True)
    try:
        output.touch(mode=0o600, exist_ok=False)
    except FileExistsError:
        parser.error('output already exists; use a fresh telemetry file')
    previous = None
    started_at = dt.datetime.now(dt.timezone.utc)
    try:
        while True:
            payload = fetch_status(args.base_url, token, args.request_timeout_seconds)
            observed_at = dt.datetime.now(dt.timezone.utc)
            validate_interval(previous, observed_at, args.interval_seconds, args.request_timeout_seconds)
            if previous is None:
                deadline = time.monotonic() + args.duration_hours * 3600
            previous = observed_at
            last_announce = validate_public_progress(
                payload, observed_at, started_at,
                args.startup_grace_seconds, args.max_announce_age_seconds,
            )
            pid = read_pid(args)
            sample = {
                'observedAt': observed_at.isoformat().replace('+00:00', 'Z'),
                'isEnabled': metric(payload, 'isEnabled', 'IsEnabled'),
                'lanOnly': metric(payload, 'lanOnly', 'LanOnly'),
                'isBeaconCapable': metric(payload, 'isBeaconCapable', 'IsBeaconCapable'),
                'isDhtRunning': metric(payload, 'isDhtRunning', 'IsDhtRunning'),
                'dhtNodeCount': metric(payload, 'dhtNodeCount', 'DhtNodeCount'),
                'lastAnnounceTime': metric(payload, 'lastAnnounceTime', 'LastAnnounceTime'),
                'lastDiscoveryTime': metric(payload, 'lastDiscoveryTime', 'LastDiscoveryTime'),
                'lastSuccessfulDhtContactAt': metric(payload, 'lastSuccessfulDhtContactAt', 'LastSuccessfulDhtContactAt'),
                'totalDhtRecoveryAttempts': metric(payload, 'totalDhtRecoveryAttempts', 'TotalDhtRecoveryAttempts', default=0),
                'lastDhtRecoveryAt': metric(payload, 'lastDhtRecoveryAt', 'LastDhtRecoveryAt'),
                'lastDhtRecoveryReason': metric(payload, 'lastDhtRecoveryReason', 'LastDhtRecoveryReason'),
                'lastDhtReadyAt': metric(payload, 'lastDhtReadyAt', 'LastDhtReadyAt'),
                **process_resources(pid),
            }
            append_sample(output, sample)
            announce_age = None if last_announce is None else int((observed_at - last_announce).total_seconds())
            print(f"{sample['observedAt']} state={'ready' if sample['isDhtRunning'] else 'recovering'} "
                  f"nodes={sample['dhtNodeCount']} announceAgeSeconds={announce_age} "
                  f"recoveries={sample['totalDhtRecoveryAttempts']} rssBytes={sample['processRssBytes']} "
                  f"socketFds={sample['processSocketFdCount']}", flush=True)
            remaining = deadline - time.monotonic()
            if remaining <= 0:
                return 0
            # Measure the requested duration between samples, including the final fetch.
            time.sleep(min(args.interval_seconds, remaining))
    except KeyboardInterrupt:
        print('Soak interrupted; the recorded interval is incomplete.', file=sys.stderr)
        return 130
    except Exception as error:
        print(f'DHT soak failed: {error}', file=sys.stderr)
        return 2


if __name__ == '__main__':
    raise SystemExit(main())
