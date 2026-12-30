# Repeat reports and verification

Evidence reviewed 2026-12-30. Release links indicate a published tag containing the commit. This does not prove that an affected installation upgraded or that all distribution channels carried identical builds. Unknown versions are left unspecified.

## [201](https://github.com/snapetech-org/slskdN/issues/201#issuecomment-4279016462) · Intermittent disconnect and blank System Info

Affected version unknown. The reporter still observed both symptoms after earlier interventions. Candidate dbbda4eb8 is in [318](https://github.com/snapetech-org/slskdN/releases/tag/2026090318-slskdn.318). No verified fixing revision. On 21cbf99c6 [audit 135](https://github.com/snapetech-org/slskdN/actions/runs/52794872388/job/163417281335) exercised socket loss through a delayed proxy with a frozen tab. The peers recovered in 11.053 seconds and the 4 MiB file matched. The 71.133-second test does not reproduce the reporter's full session. Keep F44 open for longer runs.

## [318](https://github.com/snapetech-org/slskdN/issues/318#issuecomment-5530332675) · Admin Policies changes disappeared after leaving settings

Affected version unknown. Changing incoming concurrency produced a validation warning and the saved change disappeared on re-entry. Commit 547d3be53 is in [318](https://github.com/snapetech-org/slskdN/releases/tag/2026090318-slskdn.318). F37 records the daemon save and restart, preservation of inline comments and a named API key, and exclusion of inherited settings from the saved file. The guided editor tests passed again on 4a52150fa. The reporter’s original validation failure has no confirmed retest.

## [336](https://github.com/snapetech-org/slskdN/issues/336#issuecomment-6025327771) · Inactive search responses incurred parsing cost

Reported on 2026090620-slskdn.321. Merge b6282d398 is in [322](https://github.com/snapetech-org/slskdN/releases/tag/2026092418-slskdn.322). The maintainer reproduced parsing of an invalid file count after an inactive token. Both focused tests passed after restoring the fix. Live CPU load, API latency and connection spikes remain unverified.

## [458](https://github.com/snapetech-org/slskdN/issues/458#issuecomment-7780577096) · DHT bootstrap or first announce stopped progressing

Affected version unknown. The reporter used Docker host networking with UDP 50300 forwarded. Commit ae108b9b8 is in [360](https://github.com/snapetech-org/slskdN/releases/tag/v2026121617-slskdn.360). The pinned F42 harness on 975fe6a35 resumed queries and announcements after the controlled 90-second outage. The five-day soak is pending. No reporter confirmation.
