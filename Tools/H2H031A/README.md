# CORE 031A — H2H Target Selection and Withdrawal Integrity

OWNER REVIEW / HOLD · [#1050](https://github.com/Lalabot77/LalaRaceAssist/issues/1050) · [H2H contract](../../Docs/Subsystems/Race_Awareness/H2H.md#target-behavior)

The candidate starts at accepted main `a0c7a370`. The [CORE 031 evidence](https://github.com/Lalabot77/LalaRaceAssist/pull/1052) stays at `96021470`. The production diff also applied cleanly to a disposable export of [Racing DEV #1046](https://github.com/Lalabot77/LalaRaceAssist/pull/1046) at `33c99a8b`. These results describe offline source execution only.

## Reproduction and results

Use Python 3 and a .NET 8 SDK on PATH. With the three commits available locally, run from the candidate root in a Bash shell.

```bash
set -eo pipefail
before=$(mktemp -d)
git archive a0c7a370 '*.cs' Resources/SimHub-property-catalog.json | tar -x -C "$before"
git archive 96021470 Tools/Classification031 | tar -x -C "$before"
python3 -B "$before/Tools/Classification031/run.py"
python3 -B Tools/H2H031A/run.py

racing=$(mktemp -d)
git archive 33c99a8b '*.cs' Tools/CloudFinish Resources/SimHub-property-catalog.json | tar -x -C "$racing"
cp -R Tools/H2H031A "$racing/Tools/"
git diff a0c7a370 HEAD -- H2HEngine.cs LalaLaunch.cs > "$racing/h2h.patch"
(cd "$racing" && git apply --check h2h.patch && git apply h2h.patch &&
 python3 -B Tools/H2H031A/run.py &&
 python3 -B Tools/CloudFinish/run.py &&
 python3 -B Tools/CloudFinish/run.py --integrity)
```

Main reproduced 51/51 original characterizations **before editing**. Five assertions in case 28 described the defects or their masking conditions. Cases 01–27 retain all 46 original assertions, including adverse observations about incomplete fields, zero IDs, League, rank and PitExit. Passing them confirms unchanged behaviour only. The candidate and #1046 overlay each passed 89/89, comprising those 46, five revised assertions and 38 new assertions.

| Evidence | Main | Corrective candidate |
| --- | --- | --- |
| Case 28, player 1, progress usable at 0, unresolved Race, empty Track ahead | Both Race sides and Track ahead report valid rival 0 | No selection, invalid, index −1, cleared outputs |
| Case 28, player 0 or invalid progress at unselected 0 | Self or timing guard masks defect | Selection absent independently of the array contents |
| Case 28, Track behind at 2 with unavailable directional gap | Live target with fabricated zero | Live target, gap NaN |
| 29–31 | Additional controls | Live neighbours with player 0, then all 116 target getters checked on withdrawal. PB survives. Implicit, incomplete, self and invalid held selections rejected |
| 32–34 | Additional controls | NaN and both infinities unavailable, measured zero preserved in both families. Missing laps, substitution, same-index relief, backwards seek, invalid time and reset exercised |
| 35–37 | Additional controls | Membership loss withdraws Race independently. Blink retains Race cosmetics only, Track clears. Player loss, expiry, reconnect and known first/last boundaries with rival 0 covered |

[run.py](run.py) compiles production Opponents, H2H and CarSA sources plus 18 extracted LalaLaunch methods in a temporary C# 7.3 project. [Fixture.cs](Fixture.cs) uses synthetic telemetry, League decisions, logging and catalogue adapters. [Cases.cs](Cases.cs) supplies physical slots, sector snapshots, a fallback colour resolver and a property registration sink. The catalogue control checks 26 competing non-AI rows from SimHub 9.13.2. This does not execute the full plugin callback, native cache ingestion or host bindings. Session and disconnect paths include explicit resets and synthetic loss/recovery. Callback guards were checked statically.

## Regression controls

- Racing DEV overlay passed 39,905 finish, driver and lifecycle assertions plus 121 integrity assertions. Each build reported 12 fixture CS0649 warnings. Both H2H builds had zero warnings.
- Engineer logic passed 182 checks on main with the correction and 891 on Racing DEV both before and after, including 52 lap-publication checks. The #1046 Engineer build had four CS0649 host-field warnings. The CloudFinish Engineer extraction copies calls in `Run` but omits the definitions of `Examples`, `Operational` and `ObservedRace` in `Tools/EngineerRegression.cs`.
- Disposable Engineer projects used the complete regression source and matching Engineer logic files for each revision, H2H, Opponents, CarSA, fuel and pit dependencies, the SDK Newtonsoft.Json assembly and the host stubs above. Only the native `EngineerBindings.Check` and optional `EngineerRecording.Check` calls were omitted. No timing sample folder was supplied. No Engineer or CloudFinish edits ship here.
- `python3 -B Tools/Test-Messaging.py` retained 14 passes and six known results (pit boundary, yellow placeholder, two repeat cases, replay jump and reset diagnostics). `python3 -B Tools/Test-Driver.py monitor` passed eight checks. `python3 -B Tools/test_dashboard_contracts.py` passed 14.
- `python3 -B Tools/Audit-Dashboard.py --contracts` exited 1 with identical output before and after. Six inherited errors cover three ToggleLaunchMode uses, two PitExit aliases and the Vertical Traffic Bar helper version. There were 23 warnings and 16 informational groups.

## Consumer impact and acceptance gates

No new export. `ResolvePropertySnapshotGroup` keeps both families in `CarOppH2H`. Monitor and Engineer can reject invalid subjects. The tracking probe reads the same index, validity and double gap. A live side may lack a gap or a valid lap comparison. Check each input separately. A true boundary requires independent order evidence. A blank row alone cannot distinguish a boundary from unresolved order. A new reason or availability property would need additional approval.

Driver, Strategy and Race Engineer packages each contain 12 direct gap references across time conversion, numeric value and below-60 visibility expressions. The standalone Head2Head package uses target values and validity without a direct `LiveGapSec` reference in its dash definitions. The packages are unchanged. Visibility alone may leave a time conversion evaluating NaN. Verify no exception, stale text, false zero or P0 during loss, hold, substitution and recovery. Keep #917 rank protections and CORE 030E calculations intact.

1. Build `LaunchPlugin.sln` on Windows with Visual Studio MSBuild.exe, Release / Any CPU, .NET Framework 4.8 and C# 7.3. Run native Engineer bindings, recording controls and dashboard checks.
2. In an authorised SimHub run, check both families against current owner data through first/last, index zero, disconnected and out-of-world player, identity and class loss, session rollover, replay at 1×, backwards and forward seeks. Verify per-car cache provenance on index reuse. Check PB independently.
3. Inspect live getters, snapshots and all four displays with unavailable, measured zero and finite gaps. Gate numeric and time conversions separately. If the host coerces NaN or a package cannot safely format it, retain HOLD and request a separately scoped consumer change. No deployment, production acceptance, merge or release here.
