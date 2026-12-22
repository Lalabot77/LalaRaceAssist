# Isolated C# regression runner

Python 3.12 and .NET SDK 8 on PATH (tested on Linux x64 8.0.428). Run trusted checkouts and revisions only. From repository root run the commands separately.

```sh
python3 -B Tools/FinishRegression/run.py
python3 -B Tools/FinishRegression/run.py --clock-only --revision 3b7a216
python3 -B Tools/FinishRegression/run.py --revision 82e5581
python3 -B Tools/FinishRegression/run.py --revision 3b7a216
python3 -B Tools/FinishRegression/run.py --engineer
python3 -B Tools/FinishRegression/run.py --pure
python3 -B Tools/FinishRegression/run.py --summary
python3 -B Tools/FinishRegression/run.py --summary --strict
python3 -B Tools/FinishRegression/run.py --shadow
```

|Mode|Coverage and expected exit|
|---|---|
|default|Clock, Monitor predicate, driver evidence and 480 lifecycle variations. Zero on combined. Both earlier revisions intentionally exit 1 on missing changes.|
|clock-only|247 checks. Zero on both candidates, exit 1 on baseline.|
|engineer|51 existing assertions from Tools/EngineerRegression.cs, context, role, pit, seek and numeric checks. Uses whole EngineerContext, DriverAuthority and PitObservation sources. Excludes SameNumber, long event, storage, UI, NCalc and recording blocks and the Windows entry point.|
|pure|Nine direct Release controls over projection, stint and service. The zero allowance DEBUG assertion expects 0 while Release returns a 100 s lap for this example. Pin the existing result and track separately under #901.|
|summary|Real v2 writer plus independent CSV inspection. Zero means defects reproduced. With --strict the five proposed #919 controls intentionally return 1.|
|shadow|Experimental #911 C# model, decimal event oracle, production helper comparisons and timing. No live execution.|

Append `--revision <trusted commit>` to apply today's fixtures to earlier production and regression source via git show. No checkout switch. Each invocation creates a fresh offline temporary SDK console project, Release net8.0, LangVersion 7.3, SDK-supplied Newtonsoft.Json, cleared package sources and disposable CLI home, temp and log directories. All fixtures are text outside LaunchPlugin.csproj. No plugin build changes or external test packages.

**Fidelity.** run.py extracts unchanged method ranges between declaration anchors from LalaLaunch, the timing-reset portion of ManualRecoveryReset and the two planner comparison helpers. Review anchors for source changes. Count calls before forwarding to the real Summary runtime. The regular suite compiles eleven intact source files including DriverAuthority, EngineerContext, writer and projection/service math. Host.cs.txt supplies synthetic properties, arrays, raw flag and state values, logger, class lookup, FuelCalcs data and position snapshot reset. Actual SafeReadDouble, SafeReadBool, ReadFlagBool, ReadSessionStateInt, array readers and session type checks consume the synthetic properties. Synthetic role frames go through real DriverAuthority. Tick models token-before and type-after recovery order. It does not execute DataUpdate, full ManualRecoveryReset, real binding, live calculations, WPF, actual position capture or telemetry transport. The host models the revocation reset. Missing and malformed values exercise the real fallback to NaN. A paused/caution sample exercises unchanged state 4 with no finish evidence. No independent yellow-flag parser is exercised.

**Future Cloud check.** Pin a verified SDK patch and Python in a disposable worker with no credentials during execution. Select only reviewed trusted commits and enforce source anchors. Record hashes, counts, expected negative controls and build warnings independently. Split each suite into fresh processes to avoid static Summary carry-over. Run default, pure and engineer as fast controls. Keep historical red reproductions and shadow experiments separate from required checks. Move strict Summary into the passing set only after #919. Avoid stubbing enough WPF to claim planner parity. Keep the independent Windows gates in [verification](../../Docs/Reviews/2026-12-17_Runtime_Finish/Verification.md).

Host.cs.txt supplies synthetic properties, raw arrays, logger, sample authority and planner values. It substitutes session type and class lookup and snapshot reset. It does not run DataUpdate, WPF, SimHub, actual profile learning, role arbitration, transport or real flag ordering. A NaN input represents the production missing-value fallback. Nine source files, including Summary code and pure projection/service helpers, are compiled intact. Passing isolated checks cannot replace a Windows build or replay.

## TASK 019J — #887 identity recovery

Run python -B Tools/FinishRegression/identity.py separately from the original 247 assertions. This executable fixture extracts the timing reset from ManualRecoveryReset and runs it before the normal timing method for each changed pair. The probe supplies driver sample permission. It exercises same-lap return, warning gates, flags with and without crossings, repeated changes, invalid continuity, loss of permission, running clock pauses, grid, replacement and fresh expiry. Actual caution flags, host callback order and connected authority still require supervised verification.

The initial 461 checks reproduced 90 failures before editing. The final 501 checks reproduced 101 failures on 3c3e1f4c and none on the correction. The unchanged wider Tools/CloudFinish/run.py produced 5,107 failures in 39,905 assertions. Four newly exposed checks (39745, 39747–49) and two inherited origin checks (39746, 39754) now pass. No new failures. Retain the original failure ledger and the two supplemental non-race findings. An isolated resolution with #967 passed both 39,905-assertion timing suites. It does not modify the dependent branch.

## TASK 019K — #887 retention

Run `python -B Tools/FinishRegression/retention.py` for the original countdown cases and the bounded gap, renewed clock, flag, warning and immediate replacement probes. The new directed cases initially exposed 26 failures on 2b05a3c1. The 501 identity controls are unchanged.

Owner correction of two private supplemental expectations only. On 20241227_230039 both identities changed from Race to Practice across a 212.149 s recording gap and 2378.217 s clock regression. Expect immediate withdrawal and continued clearance in the first two Practice observations. Retain the 019J result of two failures in 3,767 and the old fixture. The revised 3,767 pass. Same-identity blanks have independent controls. The 5,107 wider failures are unchanged, including driver and cooldown expectations outside #965.

## Integrated #886 controls

Use the integrated Tick host for identity.py (501) and retention.py (40,153 including the original 39,905). The explicit timing reset control invokes ResetFinishTimingState directly because the #886 manual recovery path intentionally preserves an active finish. Keep checking both the warning phase and driver latch. Before the final integration fix two repeated-flag controls retained phase 3 and the three warning suppressions (eight failures). The integrated checks require a cleared running phase and exactly one preserved driver result. A separate 39,945 run checks the actual usable-token assignment, including absent session and subsession values.
