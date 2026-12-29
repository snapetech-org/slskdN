# Dependency and container scan policy

## Blocking checks

The Security audit workflow blocks when a release container has a HIGH or
CRITICAL vulnerability with an available fix. NuGet and npm dependency checks
also retain their configured blocking thresholds. A passing blocking job means
the configured threshold passed; it does not mean that no lower-severity or
unfixed findings exist.

## Full-severity evidence

For each `linux/amd64` and `linux/arm64` release container, CI uploads a
full-severity Trivy JSON report alongside the separate blocking report and
`trivy --version` output. The relay container gets the same pair of reports.
Reports are retained for 14 days with the workflow run. The version output
records the scanner and vulnerability database metadata available to that run.
Compare reports by image digest and workflow run; do not treat two reports as
comparable when either value differs.

The full report is informational. The blocking scan continues to fail on
fixed HIGH and CRITICAL findings. A lower-severity or unfixed finding must not
be hidden by changing the blocking command.

## Exceptions

Record any accepted exception in the table before adding a suppression or
changing a scan threshold. Include the affected package or image digest, finding
ID and severity, owner, rationale, compensating control, approval date, review
date, and removal condition. Recheck it at each release. An expired exception
cannot justify a release until it is reviewed.

| Finding | Affected artifact | Owner | Rationale and control | Approved | Review by | Removal condition |
| --- | --- | --- | --- | --- | --- | --- |
| None recorded | — | — | — | — | — | — |

If an exception is needed, replace the placeholder row with an evidence-backed
entry. Never add a broad scanner ignore rule without recording its scope here.
