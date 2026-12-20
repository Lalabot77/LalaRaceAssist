# TASK 019 — STRATEGY — Daytona Acceptance and Candidate Reconciliation

## 019F · Class gap evidence for #886 and draft #967

UKSIM, 20 December 2026. Source and isolated execution only. [Prior 1× observations](https://github.com/Lalabot77/LalaRaceAssist/issues/886#issuecomment-7885309280) remain at their original identities. All production decisions remain on HOLD.

### Why the endpoints differ

On 455e9a45, UpdateFinishTiming allows state 5 to establish the overall finish lifecycle. Single-class sessions mirror that result. The class identity snapshot then records its own session time. Pending updates and player capture subtract this time from the current clock or latched driver time. The [split snapshot history](https://github.com/Lalabot77/LalaRaceAssist/commit/6011dde5) explains the identity hold and timer. [#608](https://github.com/Lalabot77/LalaRaceAssist/issues/608) reported qualifying activation. [#835](https://github.com/Lalabot77/LalaRaceAssist/issues/835) addressed stale individual flags at green and retained state-first recovery, missing-state safeguards, class targeting and state 6 fallback.

Keep that lifecycle for activity, identity, field sizes, end phase and dependent guidance. Keep the verified driver latch for the player endpoint, fuel and one eligible Summary notification. Rank still comes from RaceFinish. The lifecycle and diagnostic leader times can predate the line. CarSA checkpoint estimates do not establish the class winner's final line. The individual checkered bit was absent at the four recorded lines. The global bit appears before or after P1 and cannot identify that car.

### Independent controls

Times in session seconds, rounded here to milliseconds. The fixture remaps car slots, uses recorded timing edges and lap numbers and supplies synthetic rank, class resolution, flags and progress between edges. It runs extracted production timing, panel dispatch, reset and snapshot methods. It does not replay the host.

| Asset | State 5 | Global bit | Overall and class P1 line | Player line | Expected elapsed | Old method on fixture |
|---|---:|---:|---:|---:|---:|---:|
| R01 20261005_104221 | 1338.083 | 1338.317 | 1344.317 | 1344.317 | 0 | 6.233 |
| R03 20260312_203911 | 3791.450 | 3797.733 | 3797.150 | 3803.233 | 6.083 | 11.783 |
| R04 20260122_144613 | 1744.533 | 1744.717 | 1752.350 | 1752.350 | 0 | 7.817 |
| R05 20260120_215234 | 4045.233 | 4163.450 | 4051.933 | 4170.083 | 118.150 | 124.850 |

The first indexed completed-lap increase and distance wrap bracket each line within about 1/60 s. The 0.0082 s difference between R03 sampled separation and the 6.0751 s classification fits that resolution. The isolated subtraction uses a 2 μs tolerance solely for decimal fixture rounding. Host cadence differs. At 1× bracket both events by their actual adjacent observations and report offsets, without imposing a 2 μs runtime target. Historical panel values 5.87 and 6.90 on R01 and 10.22 on R03 are host samples. They differ from the deterministic fixture. R05 classified P13 with 30 laps against 31. Elapsed separation does not replace laps down. The fuel fixture uses the recorded 5.9312 L sample. The earlier host sampled 5.91259 L.

### Reproduction

Run from a trusted #967 checkout with Python 3.12 and .NET SDK 8. The isolated fixture compiles C# 7.3. The baseline command deliberately fails the proposed gap expectations.

```powershell
py -3.12 -B Tools/CloudFinish/panel019.py --gap --revision 455e9a45989d3da6b8d651844dde7dec6d97b24f
py -3.12 -B Tools/CloudFinish/panel019.py --gap
py -3.12 -B Tools/CloudFinish/panel019.py
py -3.12 -B Tools/CloudFinish/campaign.py --profile driver
```

The initial probe found 18 gap failures after separating the existing late-join and rewind gates. The final expanded fixture reports 23 failures in 40,047 checks on the pinned baseline, including early multiclass flags, missing observations and false zero. The original 39,905 timing and 39,976 panel suites remain independent. The proposed unavailable value in these tests is NaN on the active panel. Both gap exports are doubles. The Strategy Dash package directly formats ClassWinnerGapSec as 0.0s with no separate validity binding. Verify actual rendering before acceptance. No package edit.

### Minimum remaining verification

After CORE 018 clearance, use bounded diagnostics and a protected first-wrap stop. Run R01 from a racing baseline through the extra cooldown crossing, R03 through both separate lines and rank freeze, R04 through the common line and seat loss, R05 through P13 and retained fuel. Use recorded 1× for timing. Retain 455e9a45 R02 non-race evidence at its original scope. Confirm the race-only guard and next grid on the candidate. Include missing indexed data and an early class flag with a different overall winner. Inspect both numeric properties, the visible Strategy Dash, rank, fuel and notification count. Never infer measured zero solely from panel activity.

Supervised Clock-C and Finish-C, multiclass, identity recovery and official scoring of 144 / 144.1 / 256 remain open. Refer shared lifecycle work to CORE 019. Propagation into #971 and its dependants requires command-centre coordination.

RETURN TO: Strategy Dev
