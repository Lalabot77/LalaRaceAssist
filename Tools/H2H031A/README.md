# C CORE 031A — Racing DEV H2H Target Selection and Withdrawal Integrity Reconciliation

[Cloud restart](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8286397482) · [#1050](https://github.com/Lalabot77/LalaRaceAssist/issues/1050) · [H2H contract](../../Docs/Subsystems/Race_Awareness/H2H.md#target-behavior) · **OWNER REVIEW / HOLD**

This is an independent topic from Racing DEV `45f21c8593c88928b2bfa54a5d31a7d067cba1ec`. Main remains `1946bf3d845c1348f231fc47134a21064adf8bfe`. Preserve [#1052](https://github.com/Lalabot77/LalaRaceAssist/pull/1052), [#1054](https://github.com/Lalabot77/LalaRaceAssist/pull/1054) and the [031B finding](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8217289460). Zero class IDs do not establish membership. [#1046](https://github.com/Lalabot77/LalaRaceAssist/pull/1046) is the permanent rolling comparison. DO NOT MERGE.

## Reconciliation

The two production files from `0dd2c23d` applied to this DEV parent without conflicts. H2HEngine and Opponents were unchanged from the original parent. Later work added a CarSA line-sector reader, Engineer projection checks, 030F settlement, scoring and accounting and the 023A1 Pit Debrief restart. The topic leaves those paths and callback order intact.

Keep the original H2HEngine change. Explicit live selection requires a complete car identity, usable progress and a different index from the player. Empty selections withdraw immediately. Only the existing Race blink hold retains cosmetics. Identity changes reset H2H timing. Neither a blank side nor a missing rank proves first or last place.

The original patch passed all 89 checks on DEV. Three extra controls then exposed a retained Track slot with a missing row, an old number or a previous driver's name. CarSA can keep resolved cosmetics. The bounded LalaLaunch change checks the player and each selected physical index through the same DriverInfo reader CarSA uses. Withdraw on missing or conflicting identity, publish the current name on a match and retry next update. No re-selection by number or class inference. These reads can scan up to 64 rows each for the player and two selected sides. Check callback cost on a full grid. Race consumes the current Opponents binding directly, removing the old reverse searches.

H2H reads the current indexed timing arrays and CarSA fixed sectors. A snapshot contains sector presence and duration, without an occupant generation. H2H cannot certify upstream cache provenance on index reuse. Preserve the owner boundary and refer any observed mismatch to CORE. A backward clock resets H2H history. Forward movement alone cannot identify a seek.

## Reproduce

Run from the topic root with a .NET 8 SDK and Python 3. The first fixture intentionally expects the original defects. The second expects the correction. The third inventories the pinned packages and requires review if expressions change.

```bash
set -eo pipefail
before=$(mktemp -d)
git archive 45f21c85 '*.cs' Resources/SimHub-property-catalog.json | tar -x -C "$before"
git archive 96021470 Tools/Classification031 | tar -x -C "$before"
python3 -B "$before/Tools/Classification031/run.py"
python3 -B Tools/H2H031A/run.py
python3 -B Tools/H2H031A/bindings.py
```

[run.py](run.py) compiles production Opponents, CarSA and H2H sources plus extracted LalaLaunch members as C# 7.3. [Fixture.cs](Fixture.cs) supplies synthetic host properties and League decisions. [Cases.cs](Cases.cs) supplies physical slots, fixed sectors, fallback colour presentation and a registration sink. Tests exercise the real selectors and getters. They do not host the complete callback, cache ingestion, WPF or SimHub.

Three consecutive critical rounds completed with the same source, fixture and dashboard fingerprints and no new failures. The raw failing controls below were compared separately. The two production files also passed Roslyn C# 7.3 syntax parsing. No Windows plugin compilation or runtime claim.

| Control | Unchanged DEV | Candidate per round |
| --- | --- | --- |
| CORE 031 | 51/51 including false rival 0 for player 1 and missing Track gap converted to zero | 46 unchanged assertions in 01–27, five corrected case 28 expectations, all 38 further #1054 checks and 17 DEV additions, 106/106 |
| Selection and recovery | Player zero or unusable index-zero progress masked the defect | Both directions, real player and rival zero, first/last with known order, incomplete identities, substitution, repeated loss/recovery, rank and class loss, reset, backwards seek, invalid clock, PB and 116 withdrawn target getters |
| Finish | 39,905 finish, 121 integrity and 36 allowance passed | Same, with five strict Summary goals, exact v2 rows and Summary010 writer controls |
| Engineer logic | 891 including 52 lap publication passed | Same. Matched driver, role loss, observer, projection and withdrawal checks retained |
| Other DEV | 180 synthetic 030A observations, 81 lifecycle, 80 refuel, 12 sealed rows, 030F loss and accounting passed | Same, including restart and interrupted-pair controls |
| Monitor, Messaging and dashboards | 8 monitor, 14 Messaging passes plus six known results, 16 dashboard tests | Same. Custom message metadata and allocation control also passed |

Use [DEV regression instructions](../../Docs/Internal/Racing_DEV_023A.md#verification) for the broader suites. Cloud ran CloudFinish default, `--integrity`, `--allowance` and `--summary --strict`. For Windows-only Python fixtures a disposable adapter substituted SDK Roslyn and .NET 8 for vswhere, x86 compiler and executable launch, retaining generated inputs, assertions, constants and warnings. No private samples. Full Windows Snapshot, Strategy and plugin-linked checks remain host gates.

### Inherited findings

- The separate CloudFinish `--debug-probe` returned 1 on both revisions with four passes and the same failing zero strategy projection expectation. This check is outside the three critical rounds.
- CloudFinish `--engineer` still fails CS0103 on both trees. It extracts calls without the definitions of `Examples`, `Operational` and `ObservedRace`. A disposable build used the complete logic regression, matching Engineer sources, SDK Newtonsoft.Json and host stubs. Only the native binding and optional recording calls were excluded. No Engineer changes. Four CS0649 warnings in the Engineer and finish fixture builds, none in the H2H build.
- The same extracted Engineer package reference checks found 270 registered properties, 20 local actions and 366 distinct expressions on both trees. This was a static inventory without the native parser. Both expected Rejoin signatures are absent from the current package (#1072). Keep the fixture and package paired for native retest.
- Messaging retains its pit boundary, yellow placeholder, two repeat, replay jump and reset diagnostics findings. The contract audit exits 1 identically with six errors, 23 warnings and 16 informational groups. Errors cover ToggleLaunchMode on three surfaces, two PitExit aliases and the Vertical Traffic Bar helper version.

## Consumer contract and DASH 007

[bindings.py](bindings.py) found 12 direct expressions each in Driver, Strategy and Race Engineer. All four sides in each package have a numeric read, a `secondstotimespan` call and a `<60` visibility expression. No direct gap read was found in standalone Head2Head. Keep checking its identity, rank, timing and sector presentation.

- The double getter retains NaN. The tracking probe writes an empty cell for unavailable and `0.000` for measured zero. The existing CarOppH2H snapshot group preserves `NaN` and `0`. Engineer subject matching and Monitor validity checks do not convert this gap.
- The .NET time conversion used in the Engineer test harness throws on NaN. A below-60 visibility comparison cannot guard an independently evaluated conversion. No direct dashboard expression is qualified for unavailable input. This does not identify the cause of a native expression error.
- [#1071](https://github.com/Lalabot77/LalaRaceAssist/issues/1071) belongs to DASH. Verify the exact expression and incoming value, including hidden instances. Require a live side and finite value before numeric formatting or conversion. Show a dash when unavailable and genuine zero when measured. Test both directions, signed inputs, the minute boundary, substitution and recovery. Separate #1035 instance identity and #1017 Behind getter checks. No new property or package change.

## UKSIM acceptance checklist

1. **Windows offline.** Pin the reviewed source and package hashes. Build LaunchPlugin.sln with Visual Studio MSBuild.exe, Release / Any CPU, .NET Framework 4.8 and C# 7.3. Repeat native Engineer binding, Snapshot and affected DEV checks. Hold on new diagnostics or package mismatch.
2. **Existing recordings first.** Compare owner selections, getters, probe and snapshots at 1× in Driver, Strategy, Engineer and standalone H2H. Use populated index 0 with empty selectors, real index-zero participants, known first and last, mixed physical traffic despite unavailable class comparison, rank loss without P0, PB, blink expiry, target and driver changes, disconnected intervals, session changes, seeks both ways and recovery. Inspect reused-index sectors. Confirm dashboard NaN handling and measured zero with controlled offline inputs if absent from recordings.
3. **Connected only for remaining gaps, under separate authority.** Retain the owner-reported Daytona 27/27 index-zero comparison as historical evidence under its original build and sampling limits. It cannot qualify this topic. During an already scheduled session compare live and recorded owner identities, physical gaps and callback cost on a populated grid. Use natural swaps, loss and reconnect where replay lacks coverage. No dedicated driving or forced disconnect requested.

Dev Control owns sequential integration and rollback. Before integration retain the approved DEV parent and leave this topic unmerged. No native run, installation, release or change to the nine production holds.
