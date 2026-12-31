# Bugfix Verification Checklist

## Purpose

Use this checklist for any tester-reported or externally reported bug before calling a change "fixed" or cutting a release that claims to address it.

This exists because issues `#200` and `#201` were treated as fixed based on partial local signals while the tester's actual flows were still broken.

For each repeat report, update the same [verification entry](repeat-report-evidence.md).
Include the symptom and failing scenario, affected version, candidate or
verified fix commit, published version, test result, remaining limits and
whether the reporter confirmed the outcome. Mark missing information as unknown.

## What remains unconfirmed

The last reporter update in [#201](https://github.com/snapetech-org/slskdN/issues/201)
described a later disconnect and an empty **System → Info** screen. Treat that
combination as unconfirmed. A controlled reconnect and a populated overview
cover part of the report. Confirm the original failure separately with the
affected configuration, elapsed time and network conditions. Record the
tested commit, elapsed time and result before changing that assessment.

For a repeat report, keep one thread with the reproduction steps, candidate
build and a single verification request. Mark which actions were automated.
Link unsuccessful attempts and update the existing diagnosis. Silence or
issue closure alone provides no evidence of recovery.

## Rule

Do not ship a build that claims to fix a reported bug unless the same failure was either:

- reproduced locally or in an equivalent environment and then disproved after the patch, or
- explicitly documented as an unverified mitigation rather than a confirmed fix

## 1. Capture The Repro Contract

Write down the exact user-visible failure before changing code.

- issue / tester reference
- exact URLs, routes, API paths, or UI clicks involved
- expected result
- actual result
- logs, HTTP status codes, screenshots, or console/network evidence
- environment details that matter:
  - config values
  - auth mode
  - reverse proxy / `web.url_base`
  - package/install path
  - OS / browser / storage / network assumptions

If the report contains multiple symptoms, split them into separate lines now. Do not treat "blank tab + 404s + jobs broken" as one bug.

## 2. Define Acceptance Before The Fix

For each symptom, define the acceptance check in observable terms:

- route returns `200` instead of `404`
- page loads without white screen
- transfer starts instead of stopping at `Connection refused`
- service worker no longer serves stale assets

Do not use internal signals like "exception disappeared" unless that is the user-visible acceptance criterion.

## 3. Reproduce The Failure First

Before tagging or saying "fixed":

- reproduce the exact failing request, page, or workflow locally when practical
- if full repro is not practical, reproduce the narrowest equivalent path and record what remains unverified
- add or update an automated regression test for the reproduced path when practical

If you cannot reproduce it, you may still ship a mitigation, but you must say "attempted mitigation" or "possible fix", not "fixed".

## 4. Verify The Same Path After The Patch

Run the same repro contract again after the change.

- same URL family
- same UI action
- same auth mode
- same packaging or hosted path assumptions
- same relevant logs or HTTP status checks

If one symptom passes and another does not, only mark the passing symptom resolved.

## 5. Release Claim Rules

You may say a bug is fixed only when:

- the repro contract was captured
- the relevant failing path was exercised after the patch
- the acceptance checks passed on that same path
- any still-unverified or still-broken sub-symptoms are called out explicitly

Use this language:

- `Fixed`: reproduced and disproved with matching acceptance checks
- `Mitigated`: one identified cause fixed, but full user path not yet proven
- `Needs confirmation`: plausible fix landed, exact reported path still not reproduced locally

## 6. Minimum Automation Follow-Up

Every bug that reaches a release tag should leave behind one of these when practical:

- focused frontend/unit/integration test for the reported route or component
- release-smoke addition covering the exact production path
- packaging or hosted-path smoke for installer / proxy / subpath behavior
- config validation that blocks the known bad setup earlier

## 7. Pre-Tag Bugfix Gate

Before cutting a bugfix build, answer all of these:

- What exact user-visible failure are we claiming to fix?
- Which exact repro path did we run ourselves?
- Which automated test now covers that path?
- Which sub-symptoms remain unresolved or unverified?

If those answers are missing, the build is not ready to be described as a fix release.

## Intermittent problems and automated checks

Use the [intermittent form](../../.github/ISSUE_TEMPLATE/01-intermittent.yml)
for delayed failures. For an existing report, keep the original thread.
Summarize connection type, affected feature, approximate elapsed time and
recovery outcome using the form choices. Record the last working and tested
versions if known. Keep raw logs, support bundles, paths and account details
out of public replies.

A maintainer owns the response. Keep one status comment per report and edit
it when checks finish. Label each automated check with its run link, build,
scenario, duration and result. Keep reporter observations separate. Ask for
one retest with a specific expected outcome and a way to report failure.

**After one failed retest, stop automated follow-ups.** A human maintainer
must read the original symptoms and the new evidence, record what differed
from the test setup, and decide the next investigation before requesting
another test or closing the issue. Reopen the investigation if the symptom
persists. Record the reviewer, date, tested build and observed outcome in
the verification entry. A passing automated check or lack of response alone
cannot establish reporter confirmation.

### Connection reports

Open the diagnostic bundle under System Info. Review the preview privately.
For a public report, copy just the connection phase, readiness and relevant
pass or fail results alongside the build and approximate elapsed time.
A stale phase means the client is waiting for a new snapshot. It does
not establish a server disconnect. If the browser denies clipboard access
the preview is selected for manual copying. Never request raw state,
credentials, account names or the entire configuration.
