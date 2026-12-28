# TASK 030 — CORE — Connected Strategy Data Failure Investigation

**P1 · OWNER REVIEW · 28 December 2026** · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881) · [Crossing defect #1043](https://github.com/Lalabot77/LalaRaceAssist/issues/1043) · [Projection parsing #1044](https://github.com/Lalabot77/LalaRaceAssist/issues/1044)

**Connected lap learning failed in two recorded races.** The strongest explanation is a missing replay classification that clears the lap detector on every frame. The mechanism reproduced on all three revisions. The original recordings contain simulator telemetry, but omit the host property pair needed to prove the exact branch taken during the races. Keep connected acceptance open under [#903](https://github.com/Lalabot77/LalaRaceAssist/issues/903).

## Connected evidence

UKSIM, SimHub 9.13.11, [#1042](https://github.com/Lalabot77/LalaRaceAssist/pull/1042) development plugin 1.1.0.0. The installed DLL and retained Release output both hash to `167943A98341A0117FA83EDD81084AD8AE8CC415B7015A8958E5CB9C435248AB`. The host logged Record for both races. A preceding race also raised stale learning before recording began. No comparable summary or recording was found for that earlier race.

| Observation | Single class | Multiclass |
| --- | ---: | ---: |
| Race definition, minutes | 20 | 30 |
| Summary laps completed | 15 | 20 |
| Valid pace laps / valid fuel laps | 0 / 0 | 0 / 0 |
| Rising completed-lap edges examined in racing state 4 | 14 | 19 |
| First race stale learning warning, lap | 8 | 8 |
| Planner total at race entry, rounded litres | 34.31 | 53.20 |

- Same LMP3 car and track profile, dry, solo driver in both formats. At examined boundaries the player slot matched the driver index, the local user matched the roster and simulator playback was false. The raw lap counter advanced, lap times populated and fuel fell across clean stretches. A raw identity match does not establish a bound plugin entry.
- Two connected practice markers showed matching player and driver indices and a positive local ID. The active ID was unresolved, generation was zero, status was `Missing session`, and validity, role known and driving were false. The frame age was only milliseconds. Binding failed before the driver comparison or the two-second age check. There is no race-time property capture.
- The session summaries and [race-entry snapshot](../Subsystems/Developer_Tools/Trace_Logging.md) show planner values at entry. They cannot establish what was on screen later. Validation ran with the correct time limits and a 100 L limit. The logs include lap-time and fuel validation failures during changes of session or source. There is no basis for claiming the calculator never ran or the plan stayed valid throughout.

## Reproduced cause

Line references use [installed source 80a7dcac](https://github.com/Lalabot77/LalaRaceAssist/tree/80a7dcac0f970fdf8745dd0f715d1d057a46c3bd).

1. [EngineerContext.Resolve, lines 100–120](https://github.com/Lalabot77/LalaRaceAssist/blob/80a7dcac0f970fdf8745dd0f715d1d057a46c3bd/EngineerContext.cs#L100-L120) reads `GameData.IsReplay` and `GameData.ReplayMode`. The installed GameReaderCommon API returns the strings Live, Record and Replay. StatusDataBase exposes ReplayMode and IsGameReplay. It has no IsReplay property. This does not rule out a dynamic host alias. With no usable IsReplay, the Flag method accepts booleans or 0/1. Only Replay has explicit positive text handling. Live and Record leave Replay null. Resolve returns before roster binding. The simulator's IsReplayPlaying is separate.
2. [DataUpdate](https://github.com/Lalabot77/LalaRaceAssist/blob/80a7dcac0f970fdf8745dd0f715d1d057a46c3bd/LalaLaunch.cs#L12321-L12329) observes the frame. [DriverAuthority.ObserveLocked](../../DriverAuthority.cs) still permits samples and controls for a known solo non-spectator. This explains continuing profile selection and Live Detect. [PitObservation.Update](../../PitObservation.cs) also allows solo learning. Neither grants a valid fuel interval.
3. [ObserveFuelFrame](https://github.com/Lalabot77/LalaRaceAssist/blob/80a7dcac0f970fdf8745dd0f715d1d057a46c3bd/LalaLaunch.cs#L7691-L7778) rejects `!frame.Replay.HasValue` even with valid token, phase, time, fuel, state and permissions. InterruptFuelMeasurements calls ResetFuelLapInterval(true), setting the prior completed count to −1 and discarding the fuel baseline. Repetition prevents continuity. The separate snapshot replay-transition check only triggers on changes.
4. [DetectLapCrossing](../../LalaLaunch.cs#L4127) seeds that negative count and returns false before testing a +1 lap. In UpdateLiveFuelCalcs (4624–4629, 4792–4797), AcceptCrossing therefore returns false. The subsequent pace and burn checks, session summary lap callback, per-lap capture and learning never see the crossing. Even a perfect lap cannot pass. This precedes individual incident, pit, outlier and wet/dry filters.

## Matched offline comparison

Used the [CORE 021 fixture approach](../../Tools/Lifecycle021/README.md) with exact source sections and each revision's EngineerContext, DriverAuthority and PitObservation. Compiled isolated C# 7.3 probes with Visual Studio Roslyn. For each positive increment wholly in racing state, read six frames before, the increment and six after. Used recorded clock, state, lap, position, speed, lane, fuel, slot, on-track flags and simulator playback. Modelled a valid stable session, matched anonymised local roster, non-spectator and a fresh detector per window. Mapped the raw completed count to the game data count. These 429 frames test crossing detection only. A crossing does not guarantee sample acceptance. No commands, persistence or native playback.

| Host inputs | Single crossings | Multi crossings | Result on every revision |
| --- | ---: | ---: | --- |
| Live, flag absent | 0/14 | 0/19 | Missing session, null replay on every frame |
| Record, flag absent | 0/14 | 0/19 | Same, despite solo sample permission |
| Replay, flag absent | 14/14 | 19/19 | Bound, commands ineligible |
| Record, explicit false | 14/14 | 19/19 | Bound, command eligibility also changes |
| Unknown text, flag absent | 0/14 | 0/19 | Remains unresolved |

To reproduce without owner data, supply two consecutive frames with a positive subsession, session 2, state 4, time 100.00 → 100.02, completed laps 4 → 5, fraction 0.999 → 0.001, speed 180 km/h, 40 L, solo, matching local driver on track and no pit or playback. Run Resolve via Update, Observe, PitObservation.Update, ObserveFuelFrame, DetectLapCrossing and AcceptCrossing in production order. Record the prior count just before detection. Only the two positive controls retain 4 on the second frame.

- Main `a0c7a37041b4a420c2621bf3f466c76e8a8524d4` already contains [the CORE 021 dependency](https://github.com/Lalabot77/LalaRaceAssist/commit/424b15f16201a43b7d1e61299f098ade04b67026). The parser predates this dependency.
- ENGINEER 003F `47ea4d1d772effb01a89716bc4f0808dd46c696f` changed Engineer integration and driver display. The relevant resolver, fuel lifecycle, authority, lap learning, profile and planner paths behave identically.
- CORE 029 adds only 28 plugin lines over 003F for custom message and Shift Assist exports. [364c21fe](https://github.com/Lalabot77/LalaRaceAssist/commit/364c21fe15a0871cfd09b021697856c173a3cf3b) changes the evidence document only. No support for a CORE 029 regression. Rolling back to either comparator retains the defect.

## Planner, profile and display

- [FuelCalcs](../../FuelCalcs.cs) ApplyLiveLapPaceEstimate requires positive pace, a known condition and at least three fresh samples. ApplyPlanningSourceToAutoFields can use a matching positive profile time, then an eligible simulator estimate. ResolveFuelChoice requires active LIVE and stable Live authority for live burn and can use eligible profile or computed fuel. A stable number alone cannot establish live learning.
- The practice markers showed zero pace averages and burn samples alongside **Profile** burn. The later race also selected saved dry fuel. A positive profile pace appeared briefly in the first race. Both retained profile versions contain the later planner fuel save, no average pace in either condition, a Manual pace timestamp and no condition lock. The first recorded race had no saved pace at entry. The second had saved fuel only. The manual timestamp cannot supply a missing value.
- [CarProfiles.cs](../../CarProfiles.cs#L1895) AvgLapTimeDryText assigns the parsed nullable result even for empty or invalid input. The update stamp is conditional. The planner save path requires a positive parsed time. No edit sequence establishes how the value became null. Test valid save, edit, focus loss, reload and selection separately. Preserve the owner's files.
- CalculateStrategy (5529 onward) validates player pace at 20–900 seconds and burn above 0 through 50 L/lap, then tank and effective race basis. ClearInvalidPlan withdraws totals, stops and breakdown. [FuelCalculatorView](../../FuelCalculatorView.xaml) binds LiveAverageLapTimeDisplay, LiveFuelPerLapDisplay and ValidationMessage. Installed Strategy 005 DEV reads Pace.StintAvgLapTimeSec, Pace.Last5LapAvgSec, Fuel.Burn.Analysis counts and Fuel.LiveFuelPerLap_Stable. Both depend on the same missing fresh samples. The dashboard can show profile burn and separate advice. Exact screen agreement is unverified.
- Separate [#1044](https://github.com/Lalabot77/LalaRaceAssist/issues/1044) concerns implausible runtime estimator values. General TimeSpan parsing in GetProjectionLapSeconds and ResolveDataGovernedBurnAndPaceBasis treats a short minutes/seconds entry as hours/minutes. The planner has a distinct parser. This does not reset the detector.

## Property Snapshot

Both pre-race rolling files were below 0.25 MiB with four and ten timestamp columns against 8 MiB and 8,192. No cap, schema, access or write failure was logged. START is runtime-only. One later interval had Soft Debug off. The later START, two manual markers and STOP are logged. Only those manual columns appeared in the installation root. Documents retained its earlier file. [MaybeWritePropertySnapshotPerLap](https://github.com/Lalabot77/LalaRaceAssist/blob/80a7dcac0f970fdf8745dd0f715d1d057a46c3bd/LalaLaunch.cs#L16721-L16756) runs inside the accepted-crossing branch and needs a new positive completed lap. A marker bypasses that condition. The observations fit lost crossings. No evidence that deleting history restored automation. Use [archive and reset](Property_Snapshot_Debug_Workflow.md#rolling-limits-and-recovery) if needed.

## Narrow correction and verification gates

Confirm the exact host pair and types with recording off and on in a controlled connected drive. Capture session fields, replay classification, binding, sample permission, reset reason, detector before/after, matching samples, planner sources and validation. Use a short independent frequency capture or manual markers around attachment and a crossing. PER LAP cannot diagnose its own missing trigger.

Recognise only verified Live and Record text in the context resolver for observation. Preserve explicit replay indicators, unknown or conflicting inputs, freshness, generation, ownership, simulator playback and interruption checks. **Keep command authority separate.** A naive false assignment would also affect DriverAuthority.CommandGeneration. Require existing positive command evidence. Check every newly bound consumer before accepting any patch.

Regression must cover mode and flag combinations, recording transitions, stale frames, spectator and team handover, session changes, gaps, seeks, duplicate crossings, pit exclusion, fresh fuel and three-lap pace readiness, dry/wet fallbacks, invalidation, saved data round-trip, manual and automatic snapshots, UI and DEV outputs. Verify no unintended persistence or dispatch. Require a connected driver run and a separate guarded replay control.

**Verification and disposition.** Documentation only. No new solution build. Matched #1042 Release output and installed identity. Isolated reproducer passed its failure and control assertions. Source and binding checks completed. No new manual SimHub test. Stopped at the reproduced mechanism before playback or deployment. Normal Final Exit and process absence confirmed. Runtime released. Private copies verified, original settings, profiles and DLL untouched. Retain the draft and all production holds.
