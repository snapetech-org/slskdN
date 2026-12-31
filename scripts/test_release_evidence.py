import json
import unittest
from pathlib import Path
from unittest.mock import patch

from release_evidence import ARCHIVE_TARGETS, IMAGES, mechanical_update, LANES, REPO, URL, container_receipts, expected_stages, archive_receipts, change_reviews, table_text, checks, lane_evidence, link, notes_status, readiness, skip_impact, skip_reason, skip_reviews


def checked_archives():
    return [dict(name=f"slskdn-main-{host}.zip", version_checked=True) for host in ARCHIVE_TARGETS]


class ReleaseEvidenceTests(unittest.TestCase):
    @patch("release_evidence.subprocess.check_output")
    def test_skipped_merge_uses_first_parent_and_preserves_unusual_names(self, output):
        output.side_effect = ["first second", b"one\0two\nwords\0", b"two\nwords\0extra\0"]
        self.assertEqual(skip_impact("merge", "candidate"), {
            "first_parent_paths": ["one", "two\nwords"], "different_at_head": ["two\nwords"]})
        self.assertEqual(output.call_args_list[1].args[0][-2:], ["first", "merge"])

    @patch("release_evidence.output")
    def test_only_exact_independent_skip_decisions_count(self, output):
        sha, other, head = "a" * 40, "b" * 40, "c" * 40
        pr = dict(base=dict(repo=dict(full_name=REPO), ref="main"), head=dict(sha=head),
                  user=dict(id=1), draft=False, state="open")
        review = dict(user=dict(id=2, login="reviewer", type="User"), id=123, state="APPROVED",
                      submitted_at="2026-12-31T18:00:00Z", commit_id=head,
                      body=f"Reviewed-CI-Skip: {sha}\r\nTests replayed.\n> Reviewed-CI-Skip: {other}")
        role = dict(user=dict(id=2), permission="write")
        commit = dict(author=dict(id=3), committer=dict(id=4))

        def check(pages, source=pr, permission=role, change=commit):
            output.side_effect = [json.dumps(x) for x in (source, pages, permission, change)]
            return skip_reviews(7, head, [sha, other])

        result = check([[review], [dict(review, state="COMMENTED")]])
        self.assertEqual(list(result), [sha])
        self.assertEqual(result[sha]["url"], f"{URL}/pull/7#pullrequestreview-123")
        self.assertEqual(result[sha]["candidate"], head)
        for state in ("DISMISSED", "CHANGES_REQUESTED"):
            self.assertFalse(check([[review], [dict(review, state=state)]]))
        for stale in (dict(review, commit_id=other), dict(review, body="Looks good"),
                      dict(review, user=dict(review["user"], type="Bot")), dict(review, user=None)):
            self.assertFalse(check([[stale]]))
        for invalid in (dict(pr, draft=True), dict(pr, head=dict(sha=other)),
                        dict(pr, base=dict(pr["base"], ref="test")), dict(pr, state="closed", merged=False)):
            with self.assertRaises(ValueError):
                check([[review]], source=invalid)
        self.assertFalse(check([[review]], source=dict(pr, user=dict(id=2))))
        self.assertFalse(check([[review]], permission=dict(role, permission="read")))
        self.assertFalse(check([[review]], permission=dict(role, user=dict(id=99))))
        for field in ("author", "committer"):
            for identity in (None, dict(id=2)):
                self.assertFalse(check([[review]], change={**commit, field: identity}))
        output.reset_mock()
        self.assertEqual(skip_reviews(None, head, [sha]), {})
        output.assert_not_called()

    def test_review_requires_exact_revision_or_explicit_trailer(self):
        group = dict(rationale="intent", checks="test", upgrade="impact", recovery="restore")
        index = dict(base="base", commits={"abc": "one,two"}, concerns={"one": group, "two": group})
        messages = {"abc": "subject", "def": "change\n\nRelease-Review: two, one",
                    "no-review": "other", "typo": "change\n\nRelease-Review: typo",
                    "repeated": "change\n\nRelease-Review: one\nRelease-Review: two",
                    "body": "change\n\nRelease-Review: one\n\nmore text"}
        result = change_reviews(index, "base", messages)
        self.assertEqual(result["abc"], ["one", "two"])
        self.assertEqual(result["def"], ["two", "one"])
        for key in ("no-review", "typo", "repeated", "body"):
            self.assertEqual(result[key], [])
        self.assertEqual(change_reviews(index, "different", messages)["abc"], [])
        group["recovery"] = " "
        with self.assertRaises(ValueError):
            change_reviews(index, "base", messages)

    def test_metadata_changes_preserve_recipe_structure(self):
        old, new = b"2026121618-slskdn.361", b"2026121619-slskdn.362"
        self.assertTrue(mechanical_update(old, new, new))
        self.assertTrue(mechanical_update(b'sha256 "' + b'a'*64 + b'"', b'sha256 "' + b'b'*64 + b'"', new))
        for value in [new + b"\n", new + b"; command", new + b"\x00", new + b"0", b"2026121619.362"]:
            self.assertFalse(mechanical_update(old, value, new))
        self.assertFalse(mechanical_update(b"echo " + b"a"*64, b"echo " + b"b"*64, new))

    def test_review_gaps_block_readiness(self):
        lanes = {name: dict(status="success", jobs=[dict(status="success")]) for name in LANES}
        verdict = readiness(lanes, True, "validated for v", "v", checked_archives(), ["abc"])
        self.assertEqual(verdict["status"], "incomplete")
        self.assertEqual(table_text("fix | [link](url)"), r"fix \| \[link\]\(url\)")

    def test_pinned_archive_matches_one_candidate_only(self):
        version = "2026121619-slskdn.362"
        asset = "slskdn-main-linux-glibc-x64.zip"
        manifest = dict(maintainer=REPO, tag="v" + version, source=URL + "/commit/current",
                        artifacts=[dict(name=asset, sha256="a" * 64)])
        receipt = dict(project="slskdn", channel="github-archive", archive_name=asset, archive_sha256="a" * 64,
                       arch="amd64", archive_host="linux-glibc-x64",
                       status="passed", verification_depth="installed-binary-version", archive_pin_checked=True,
                       requested_version="v" + version, resolved_version=version, stages=expected_stages())
        self.assertTrue(archive_receipts(manifest, [receipt], "current", version)[0]["version_checked"])
        for change in [dict(arch="arm64"), dict(archive_host=None), dict(archive_host="osx-x64"),
                       dict(archive_host="linux-musl-x64"), dict(archive_sha256="b" * 64), dict(archive_pin_checked=False), dict(status="failed"),
                       dict(resolved_version=version + "0"), dict(resolved_version=version + "+other"),
                       dict(stages=expected_stages("first_login")), dict(stages=None), dict(failure="bad"),
                       dict(verification_depth="metadata-only")]:
            with self.subTest(change=change), self.assertRaises(ValueError):
                archive_receipts(manifest, [dict(receipt, **change)], "current", version)
        for head, inputs in [("other", [receipt]), ("current", [receipt, receipt])]:
            with self.assertRaises(ValueError):
                archive_receipts(manifest, inputs, head, version)

    def test_archive_profile_rollback_and_container_privacy_require_matching_evidence(self):
        version = "2026121619-slskdn.362"
        name = "slskdn-main-linux-glibc-x64.zip"
        digest = "a" * 64
        manifest = dict(maintainer=REPO, tag="v" + version, source=URL + "/commit/current",
                        artifacts=[dict(name=name, sha256=digest)])
        profile = dict(restored=["custom", "legacy", "blank"], loopback=True,
                       integration=True, yaml_preserved=True)
        privacy = dict(bind="passed", volume="passed")
        base = dict(project="slskdn", channel="github-archive", archive_name=name, archive_sha256=digest,
                    arch="x86_64", archive_host="linux-glibc-x64", status="passed", archive_pin_checked=True,
                    requested_version="v" + version, resolved_version=version, upgrade_source={
                        "tag": "v2026121415-slskdn.359", "sha256": "b" * 64},
                    stages=dict(expected_stages("first_login", "upgrade"), privacy="passed"),
                    verification_depth="archive-profile-upgrade", profile_upgrade=profile,
                    container_privacy=privacy)
        matched = archive_receipts(manifest, [base], "current", version)
        checked, = [row for row in matched if row["version_checked"]]
        self.assertEqual(checked["profile_upgrade"], profile)
        self.assertEqual(checked["container_privacy"], privacy)
        self.assertEqual(checked["privacy_stage"], "passed")
        privacy_only = dict(base, stages=dict(expected_stages(), privacy="passed"), upgrade_source=None,
                            verification_depth="archive-container-privacy", profile_upgrade=None,
                            container_privacy=privacy)
        self.assertTrue(archive_receipts(manifest, [privacy_only], "current", version)[0]["version_checked"])
        runtime = dict(bytes=2097152, coreclr="11.0.1", aspnet="11.0.1")
        transfer = dict(base, stages=dict(expected_stages("first_login", "transfer", "upgrade"), privacy="passed"),
                        verification_depth="archive-first-login-transfer", bundled_runtime=runtime)
        self.assertTrue(archive_receipts(manifest, [transfer], "current", version)[0]["version_checked"])
        for change in (
            dict(profile_upgrade=dict(profile, restored=["custom", "blank"])),
            dict(profile_upgrade=None),
            dict(container_privacy=dict(bind="passed", volume="failed")),
            dict(stages=expected_stages("first_login", "upgrade")),
            dict(upgrade_source=None),
            dict(verification_depth="installed-binary-version"),
            dict(channel="local-archive"),
        ):
            with self.subTest(change=change), self.assertRaises(ValueError):
                archive_receipts(manifest, [dict(base, **change)], "current", version)
        for change in (
            dict(container_privacy=None), dict(stages=expected_stages()),
            dict(stages=expected_stages("privacy"), verification_depth="archive-profile-upgrade"),
        ):
            with self.subTest(change=change), self.assertRaises(ValueError):
                archive_receipts(manifest, [dict(privacy_only, **change)], "current", version)

    def test_published_linux_receipt_and_six_platform_selectors(self):
        docs = Path(__file__).resolve().parents[1] / "docs/dev"
        manifest = json.loads((docs / "verification-362.json").read_text())
        receipt = json.loads((docs / "archive-linux-x64-362.json").read_text())
        head = manifest["source"].split("/")[-1]
        version = manifest["tag"][1:]
        matched = archive_receipts(manifest, [receipt], head, version)
        self.assertEqual([a["archive_host"] for a in matched if a["version_checked"]], ["linux-glibc-x64"])
        # Only the Linux receipt above is live evidence. Exercise other selectors with synthetic rows.
        fixtures = []
        for artifact in matched:
            target = artifact["name"].removeprefix("slskdn-main-").removesuffix(".zip")
            fixtures.append(dict(receipt, archive_host=target, arch=target.rsplit("-", 1)[1],
                                 archive_name=artifact["name"], archive_sha256=artifact["sha256"]))
        self.assertEqual(len(fixtures), 6)
        self.assertTrue(all(a["version_checked"] for a in archive_receipts(manifest, fixtures, head, version)))

    def test_linux_transfer_requires_both_stages_runtime_and_upgrade_identity(self):
        docs = Path(__file__).resolve().parents[1] / "docs/dev"
        manifest = json.loads((docs / "verification-362.json").read_text())
        receipt = json.loads((docs / "archive-transfer-linux-x64-362.json").read_text())
        head = manifest["source"].split("/")[-1]
        version = manifest["tag"][1:]
        results = archive_receipts(manifest, [receipt], head, version)
        self.assertEqual(sum(row["version_checked"] for row in results), 1)
        row, = [r for r in results if r["version_checked"]]
        self.assertEqual(row["stages"], receipt["stages"])
        self.assertEqual(row["upgrade_source"], receipt["upgrade_source"])
        for change in (dict(stages=dict(receipt["stages"], transfer="not-run")),
                       dict(stages=dict(receipt["stages"], install="passed")),
                       dict(stages=dict(receipt["stages"], uninstall="failed")),
                       dict(stages=dict(receipt["stages"], first_login="failed")),
                       dict(stages=dict(receipt["stages"], upgrade="not-run")),
                       dict(bundled_runtime=None), dict(upgrade_source=None),
                       dict(upgrade_source=dict(receipt["upgrade_source"], tag=manifest["tag"])),
                       dict(upgrade_source=dict(receipt["upgrade_source"], sha256=receipt["archive_sha256"]))):
            with self.subTest(change=change), self.assertRaises(ValueError):
                archive_receipts(manifest, [dict(receipt, **change)], head, version)

    def test_container_receipts_require_both_digest_pins_and_matching_registry(self):
        docs = Path(__file__).resolve().parents[1] / "docs/dev"
        package = json.loads((docs / "verification-362.json").read_text())
        head = package["source"].split("/")[-1]
        version = package["tag"][1:]
        rows = [json.loads((docs / a["transferReceipt"]).read_text())
                for a in package["artifacts"] if a.get("transferReceipt")]
        self.assertEqual(len(rows), 2)
        result = container_receipts(package, rows, head, version)
        self.assertEqual({r["channel"] for r in result}, {"container-ghcr", "container-dockerhub"})
        with self.assertRaises(ValueError):
            container_receipts(package, rows, "wrong", version)
        with self.assertRaises(ValueError):
            container_receipts(package, rows * 2, head, version)
        row = rows[0]
        for change in [dict(previous_image=row["image"]), dict(previous_version=version),
                       dict(image=rows[1]["image"]), dict(platform="linux/arm64"),
                       dict(previous_image=row["previous_image"].split("@")[0] + "@sha256:" + "a"*64),
                       dict(bytes_each=1), dict(fresh_sha256=row["upgraded_sha256"]),
                       dict(mounted_files_preserved=False), dict(status="failed"),
                       dict(verification_depth="metadata-only"), dict(started_at=row["finished_at"]),
                       *[dict(stages=dict(row["stages"], **{stage: "failed"})) for stage in row["stages"]]]:
            with self.subTest(change=change), self.assertRaises(ValueError):
                container_receipts(package, [dict(row, **change)], head, version)
        lanes = {name: dict(status="success", jobs=[dict(status="success")]) for name in LANES}
        for count in (0, 1, 2):
            verdict = readiness(lanes, True, f"validated for {version}", version, checked_archives(),
                                containers=result[:count], package=package)
            self.assertEqual(len(verdict["missing_or_unsuccessful"]), 4 - count)

    def test_workflow_success_never_qualifies_the_candidate(self):
        lanes = {name: dict(status="success", jobs=[dict(status="success")]) for name in LANES}
        checks = checked_archives()
        rows = [dict(channel=channel, platform=platform)
                for channel in IMAGES for platform in ("linux/amd64", "linux/arm64")]
        package = dict(artifacts=[dict(name=IMAGES[row["channel"]] + ":v", platform=row["platform"])
                                  for row in rows])

        def report(archives=checks, manifest=package, **kwargs):
            return readiness(lanes, True, "validated for v", "v", archives, containers=rows, package=manifest, **kwargs)

        self.assertEqual("manual review required", report()["status"])
        self.assertEqual("incomplete", report(checks[:1] * 6)["status"])
        self.assertEqual("incomplete", report(manifest={"artifacts": []})["status"])
        self.assertEqual("incomplete", report(skipped=["abc"])["status"])
        for jobs in [[], [dict(status="skipped")], [dict(status="cancelled")]]:
            lanes["Package smoke"]["jobs"] = jobs
            result = readiness(lanes, False, "missing", "v", checks[:5])
            self.assertEqual("incomplete", result["status"])
            self.assertEqual(8, len(result["missing_or_unsuccessful"]))

    def test_codeql_transition_preserves_old_receipts(self):
        from release_evidence import checks, REPO
        old = dict(id=1, head_branch="main", head_sha="old", repository={"full_name": REPO},
                   path="dynamic/github-code-scanning/codeql", event="dynamic")
        new = dict(old, id=2, head_sha="new", path=".github/workflows/codeql.yml", event="push")
        self.assertEqual({("old", "CodeQL"): old, ("new", "CodeQL"): new},
                         checks([old, new, dict(new, id=3, event="pull_request")]))


    @patch("release_evidence.output")
    def test_job_results_belong_to_candidate_and_skips_survive(self, output):
        run = dict(id=3, run_attempt=2, head_sha="candidate", conclusion="success")
        job = dict(id=9, run_attempt=2, name="Package", run_id=3, head_sha="candidate", conclusion="skipped")
        output.return_value = json.dumps([{"jobs": [job], "total_count": 1}])
        self.assertEqual("skipped", lane_evidence(run)["jobs"][0]["status"])
        self.assertEqual("missing", lane_evidence(None)["status"])
        for pages in ([], [{"jobs": [job, job], "total_count": 1}],
                      [{"jobs": [job], "total_count": 1}, {"jobs": [], "total_count": 2}]):
            output.return_value = json.dumps(pages)
            with self.assertRaises(ValueError):
                lane_evidence(run)
        self.assertIn("/runs/3/attempts/2", link(run))
        older = dict(job, id=8, run_attempt=1, conclusion="success")
        output.return_value = json.dumps([{"jobs": [older, dict(job, conclusion="success")], "total_count": 2}])
        mixed = lane_evidence(run)
        self.assertEqual("mixed attempts", mixed["status"])
        self.assertEqual([1, 2], [j["attempt"] for j in mixed["jobs"]])
        for invalid in (dict(job, run_id=4), dict(job, head_sha="previous"),
                        dict(job, run_attempt=3), dict(job, run_attempt=None), dict(job, run_attempt=True)):
            output.return_value = json.dumps([{"jobs": [invalid], "total_count": 1}])
            with self.assertRaises(ValueError):
                lane_evidence(run)
        output.return_value = json.dumps([{"jobs": [job], "total_count": 2}])
        with self.assertRaises(ValueError):
            lane_evidence(run)

    def test_only_expected_metadata_paths_match(self):
        subject = "chore(release): update stable metadata to 2026121619-slskdn.362 [skip ci]"
        self.assertEqual(skip_reason(subject, ["flake.nix"]), "metadata paths")
        for files in ([], ["flake.nix", "src/example.cs"], ["packaging/unknown"]):
            self.assertIn("review", skip_reason(subject, files))
        self.assertIn("review", skip_reason("change\n\nskip-checks: true", ["flake.nix"]))
        self.assertIn("review", skip_reason("feature [CI SKIP]", ["flake.nix"]))
        self.assertEqual(skip_reason("regular change", []), "—")

    def test_wrong_scope_and_superseded_success_are_not_evidence(self):
        run = dict(id=1, run_attempt=1, head_sha="abc", head_branch="main", repository={"full_name": REPO},
                   path=".github/workflows/security-audit.yml", event="push", conclusion="success")
        runs = [dict(run, id=2, conclusion="cancelled"), run, dict(run, id=3, event="schedule"),
                dict(run, id=4, head_branch="other"), dict(run, id=5, repository={"full_name": "fork"}),
                dict(run, id=6, head_sha="def", conclusion=None, status="queued")]
        result = checks(runs)
        self.assertIn("cancelled", link(result["abc", "Audit"]))
        self.assertIn("queued", link(result["def", "Audit"]))
        self.assertEqual(link(result.get(("abc", "CI"))), "missing")

    @patch("release_evidence.output")
    def test_notes_must_be_new_dated_and_unique(self, output):
        version = "2026121619-slskdn.362"
        heading = f"## [{version}] — 2026-12-16"
        for candidate in ("## [Unreleased]", heading, heading + "\n" + heading):
            output.side_effect = [candidate, heading]
            self.assertIn("missing", notes_status("base", "head", version))
        output.side_effect = [heading.replace("12-16", "12-32"), ""]
        self.assertEqual(notes_status("base", "head", version), "invalid date")


    @patch("release_evidence.subprocess.run")
    @patch("release_evidence.output")
    def test_notes_use_candidate_range_and_tracked_changelog(self, output, run):
        version = "2026121619-slskdn.362"
        output.side_effect = [f"## [{version}] — 2026-12-16", "", ""]
        run.return_value.returncode = 0
        self.assertEqual(notes_status("a" * 40, "b" * 40, version), f"validated for {version}")
        self.assertEqual(run.call_count, 2)
        for call in run.call_args_list:
            self.assertEqual(call.kwargs["env"]["RELEASE_NOTES_BASE_COMMIT"], "a" * 40)
            self.assertEqual(call.kwargs["env"]["CHANGELOG_PATH"], "docs/CHANGELOG.md")


if __name__ == "__main__":
    unittest.main()
