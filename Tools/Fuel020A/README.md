# STRATEGY 020A · Offline evidence

[CORE 024B integration](../PitMax024/Integration.md) runs the same baseline and 127 candidate assertions. The combined runner uses production measurement, selector, request, clipping and publication code. It supplies synthetic telemetry and frame authority. The original results below describe #1022.

Candidate logic `6f94cced54a6edc581db2e42734c3809f20aba7d` · baseline and rollback `a0c7a37041b4a420c2621bf3f466c76e8a8524d4` · #881 / #901 / #904. [Dashboard contract](../../Docs/Subsystems/Strategy/DASH_003_Fuel_Contract.md).

Use a trusted checkout with baseline Git objects, Python 3 and .NET SDK 8. The harness extracts actual methods and the tactical block into a temporary C# 7.3 console with test inputs instead of a host. It neither loads the plugin nor creates commands.

```sh
python3 -B Tools/Fuel020A/test.py --baseline
python3 -B Tools/Fuel020A/test.py
python3 -B Tools/CloudFinish/run.py --pure
python3 -B Tools/CloudFinish/run.py --allowance
```

## Results in Cloud

- **Before**, tests committed first in 67a6bc9. Ten characterization assertions passed by reproducing the old results. Cold and 0.04 L/lap both yielded 0.1. Empty PUSH produced 0 instead of −10. A 3.00 profile to 3.01 live change relabelled 3.00. Lone saved PUSH failed the pair gate. Wet 111 s and missing wet both returned dry 100 s. SAVED simulator burn was marked DEFAULT. Infinite capacity passed and unsupported history survived a condition change.
- **After**, 123 assertions passed including registration of 49 unique keys. Checks include source changes inside the deadband, independent extrema, inverted sides, wet pace and transition, simulator fallback, unsupported input, empty and full, anomaly, retention and expiry, selected recommendation, both DATA modes and four source selections, fractional distance, signed margins, first EMA, clearance and observer veto. Lifecycle tests here exercise the withdrawal seam with simulated frame state. The host dispatch order is a static check.
- CloudFinish pure 9 and allowance 36 passed. Preserve the known DEBUG discrepancy where zero allowance returns 100 and the assertion expects 0. No expectation was weakened.
- Synthetic CORE tests ran before and after via a disposable Linux launcher using SDK 8.0.408 Roslyn, net8 references and dotnet in place of Windows compiler discovery and PE startup. Original runner inputs, assertions, C# cases and CSV checks unchanged. Refuel020 80 passed, Lifecycle021 31 passed including the pinned comparison, ActualFuel022 12 sealed rows passed. No private recordings.
- A temporary no-UI host compiled the unchanged FuelCalcs, CarProfiles, RacePreset, RacePresetStore, PitServiceTimeModel and PlannerLiveSessionMatchHelper with extracted pre-race helpers. StrategyRegression CheckCrossings, CheckTimedControls, CheckTimedGrid and CheckLapGrid passed 101 checks with 4,608 timed and 3,888 lap-limited cases. This subset includes MANUAL planner inputs. It does not exercise WPF editing, the complete Strategy suite or actual SimHub integration.
- Registration, project inclusion, source consumers, legacy units and branch scope checked. A Roslyn comparison of project sources found no additional compiler diagnostics relative to baseline under the same incomplete Linux references. Missing Windows and SimHub types prevent a product build. Disposable fixture hosts produced unused-member warnings.

## Remaining acceptance evidence

On an authorised Windows host use Visual Studio MSBuild Release Any CPU, .NET Framework 4.8, C# 7.3. Run Tools/Test-Strategy.ps1 and the three original Tools/{Refuel020,Lifecycle021,ActualFuel022}/test.py runners. Retain prior known findings. Then separately qualify SimHub publication, host fuel zero and null handling, observer loss, restart, mid-poll DATA and tyre changes, missing rate or pace, restricted-cap expiry and fallback, new tokens, Snapshot visibility and dashboard rendering. Pit Control consumes updated upstream values, so compare targets without changing its ownership or dispatch rules.

No host run, deployment, monitoring change, command, package edit, acceptance or release. Future STRATEGY 020B needs independent evidence of PitSvFuel semantics. Preserve all CORE and TASK 019 holds and the pinned CORE 023A Algarve candidate.
