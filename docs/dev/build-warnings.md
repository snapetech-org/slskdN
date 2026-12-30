# Build warning inventory

The previous [Linux regression build](https://github.com/snapetech-org/slskdN/actions/runs/52850213850/job/163605692020) at `f9857f317` logged 2,375 warnings. Four restore messages repeated during compilation, leaving 2,371 distinct diagnostics. Passing cancellation tokens through startup, share announcements and test streams, explicitly waiting for the cancellation fixture and normalizing null usernames removed six. The local comparison found no new warnings.

Use a clean Linux x64 checkout with .NET SDK 11.0.101. The regression job runs the unit project in Release with default analyzers and implicit restore. The test filter controls execution after compilation. To repeat the build without running tests, use the same project and configuration.

```bash
set -o pipefail
dotnet build tests/slskd.Tests.Unit/slskd.Tests.Unit.csproj -c Release --no-incremental -clp:NoSummary 2>&1 | tee /tmp/slskdn-unit-release.log
python3 scripts/check_build_warnings.py /tmp/slskdn-unit-release.log
```

The [comparison](../../scripts/check_build_warnings.py) uses the project, source path, column, rule, diagnostic text and reported source line. Moving unchanged lines is allowed. New locations, extra copies and warnings on modified lines fail the job. The summary reports the current counts. A clean build is required because incremental output can omit unchanged diagnostics.

Review cancellation, disposal and nullability first. The two remaining app CA2000 warnings concern the OIDC transport and socket ownership. Review handoff and failure paths before changing disposal. Vendor warnings are counted separately. Header and formatting warnings do not establish a runtime defect.

After reviewing all differences, maintainers can regenerate [the inventory](build-warnings.json) with `--write` and review the diff. CI never regenerates it. Do not suppress a rule to accept a regression.

### Clean Release unit-test build

2365 distinct diagnostics

| Project | Rule | Count |
| --- | --- | ---: |
| `src/slskd/slskd.csproj` | AV0027 | 1 |
| `src/slskd/slskd.csproj` | CA2000 | 2 |
| `src/slskd/slskd.csproj` | CS0618 | 4 |
| `src/slskd/slskd.csproj` | CS1573 | 1 |
| `src/slskd/slskd.csproj` | MsgPack108 | 3 |
| `src/slskd/slskd.csproj` | SA1003 | 1 |
| `src/slskd/slskd.csproj` | SA1111 | 2 |
| `src/slskd/slskd.csproj` | SA1118 | 1 |
| `src/slskd/slskd.csproj` | SA1121 | 20 |
| `src/slskd/slskd.csproj` | SA1137 | 1 |
| `src/slskd/slskd.csproj` | SA1143 | 28 |
| `src/slskd/slskd.csproj` | SA1209 | 1 |
| `src/slskd/slskd.csproj` | SA1315 | 28 |
| `src/slskd/slskd.csproj` | SA1408 | 2 |
| `src/slskd/slskd.csproj` | SA1504 | 3 |
| `src/slskd/slskd.csproj` | SA1505 | 4 |
| `src/slskd/slskd.csproj` | SA1513 | 4 |
| `src/slskd/slskd.csproj` | SA1515 | 6 |
| `src/slskd/slskd.csproj` | SA1636 | 1027 |
| `src/slskd/slskd.csproj` | SA1641 | 1027 |
| `src/slskd/slskd.csproj` | SA1653 | 6 |
| `tests/slskd.Tests.Unit/slskd.Tests.Unit.csproj` | CS0618 | 3 |
| `tests/slskd.Tests.Unit/slskd.Tests.Unit.csproj` | NU1510 | 3 |
| `tools/slskd.BuildTasks/slskd.BuildTasks.csproj` | NU1510 | 1 |
| `vendor/MonoTorrent/src/MonoTorrent.BEncoding/MonoTorrent.BEncoding.csproj::TargetFramework=net8.0` | CS1570 | 1 |
| `vendor/MonoTorrent/src/MonoTorrent.Client/MonoTorrent.Client.csproj::TargetFramework=net8.0` | CS0436 | 5 |
| `vendor/MonoTorrent/src/MonoTorrent.Client/MonoTorrent.Client.csproj::TargetFramework=net8.0` | CS1574 | 11 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | CA2000 | 1 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | S108 | 2 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | S1117 | 1 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | S1168 | 1 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | S1854 | 2 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | S2325 | 9 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | S2365 | 8 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | S2486 | 2 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | S3267 | 1 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | S3358 | 1 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | S4144 | 1 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | S6617 | 30 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | S6966 | 1 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | S8949 | 2 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | SA1117 | 6 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | SA1143 | 1 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | SA1316 | 1 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | SA1414 | 2 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | SA1518 | 93 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | SA1623 | 1 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | SA1642 | 2 |
| `vendor/slskNet.Runtime/src/Soulseek.csproj::TargetFramework=netstandard2.1` | SA1649 | 1 |
