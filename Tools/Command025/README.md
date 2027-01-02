# CORE 025C — Command Authority Expiry Correction

[Defect #1024](https://github.com/Lalabot77/LalaRaceAssist/issues/1024) · [Pit command contract](../../Docs/Subsystems/Pit_System/Pit_Commands_And_Fuel_Control.md#command-expiry-and-recovery) · [025B reproductions on #1023](https://github.com/Lalabot77/LalaRaceAssist/blob/d8238d0cef00c5676b26f62a0863b6021b856ab6/Tools/Replay025/Command_025B.md)

The original sender could regain its command ticket after two seconds of callback silence. With the correction, a press started at frame age 1,940 ms can still post text at 1,992 ms. A new advancing frame at 2,001 ms retires the old ticket under the existing authority lock. At 2,004 ms the old press cannot post Enter. It cannot retry. Already delivered input may remain in chat. A new eligible press works.

## Reproduce offline

For [CORE 024B](../PitMax024/Integration.md), run `python3 -B Tools/Command025/test.py` with Python 3 and the .NET 8 SDK. This checkout includes MAX and the CORE 033D cases below. Use [the pinned 025C runner](https://github.com/Lalabot77/LalaRaceAssist/blob/cc3d51902b81143b0e607c9f23fa726d25f24353/Tools/Command025/test.py) on its original revision for the earlier standalone and overlay comparison.

[The runner](test.py) compiles checkout context, authority, command, observation, measurement and controller code plus selected LalaLaunch entry points. [The fixture](Command.cs.txt) adapts the 025B reproductions into acceptance checks. It substitutes monotonic and UTC clocks, waits, synthetic settings, telemetry, logging, window lookup and the native PostMessage sink. One test hook allows an observation between successive characters outside the authority lock. The real key pairing, sender loops, checks, feedback, controller decisions and candidate exclusion lock execute. A test worker delivers observations at controlled points. These interleavings establish logic behaviour without measuring live host scheduling.

## CORE 033F fuel AUTO

**Cloud · offline candidate · #881, #903, #1069** · [Fuel AUTO policy](../../Docs/Subsystems/Pit_System/Pit_Commands_And_Fuel_Control.md#fuel-auto). Dependent on #1080 → #1084 → [#1090](https://github.com/Lalabot77/LalaRaceAssist/pull/1090). Parent and candidate rollback point `85c0cc08fd42efecb21d3217e2dfca38cbbd963b`. Racing DEV remains at `45f21c8593c88928b2bfa54a5d31a7d067cba1ec`.

### Inert reconstruction

Start in MAN with fuel selected, 2 L requested and a supported 8 L PUSH target. Use the command probe's fake window and key sink. In separate runs fail window resolution, refuse Enter or advance the clock to exactly 2,000 ms before cancelling. Clear the failure, refresh expired authority with an advancing frame, change PUSH to 9 L and call OnLapCross. The table counts submissions at the inert Enter boundary. It cannot establish simulator acceptance.

|Step|#1090 before correction|033F|
|---|---|---|
|Select PUSH manually|`#fuel 8` once|Same|
|ModeCycle to AUTO|`#fuel 8` again|Armed with no posts|
|ModeCycle out of AUTO|Window failure, unsubmitted `#-fuel` text or locked ticket. All three leave AUTO armed.|No snapshot, transport or ticket required. MAN/STBY with the selector still checked.|
|Next eligible 9 L crossing|`#fuel 9`|Silent|
|Separate control with AUTO left armed|Changed target permitted|One `#fuel 9` across two crossings at 9 L|

### Regression and integration

Run `python -B Tools/Command025/test.py` and `python -B Tools/PitMax024/test.py` from the checkout with SDK 8. The first compiles the controller and action methods with native calls removed. The second replaces the native sender with an inert attempt recorder. Keep the native exclusions in both runners.

* Cloud Roslyn C# 7.3 with .NET 8 references. Parent passed 1,206 command checks despite the reproduction. Candidate passed 1,318. Both passed 302 MAX, 86 combined and 2,034 precision checks. Four CS0649 warnings concern unused HostEvidence fields in the MAX fixture. The previous preparation assertion now requires zero snapshot reads on cancellation. The combined count excludes the former duplicate submission.
* `FuelAutoPolicy` and `PendingFuelAuto` in [Command.cs.txt](Command.cs.txt) cover authority gaps, repeated cancellation, manual fuel and tyres, zero-pair Live and Record, session resets, native edits, MAX eligibility and interruption before Enter. A rearmed controller cannot finish the old submission. Earlier tests retain [#1090 precision](Relative034.md), expiry, exclusion and ZERO checks.
* No changed bindings, properties, snapshot groups, fuel calculations or project inputs. Only Pit Fuel Control supplies a revocable guard to the existing sender. A partial chat prefix may remain after interruption. No cleanup command or retry is emitted.
* Windows gate open. Verify the exact tip and dependency chain. Locate Visual Studio MSBuild.exe with vswhere. Rebuild LaunchPlugin.sln Release / Any CPU with the existing x86 target, .NET Framework 4.8, C# 7.3, SimHub references, isolated outputs and deployment disabled. Record diagnostics and DLL identity. Repeat both inert suites on that revision and on any separately authorised combined result. CORE must reconcile shared LalaLaunch callbacks and documents against the then-current DEV checkpoint. No runtime, deployment, integration or acceptance in this task.

### Owner driving card

Only after separate host release and supervised installation. Use a private AI race with a verified driver, stable target, native AutoFuel off and no active service. Compare the native Add amount and checkbox with dashboard mode, source and timestamped attempt logs. Stop on unexpected input.

1. Confirm one manual request. Arm AUTO and check the native selection stays unchanged. At a later eligible crossing with a changed target, verify one matching native update.
2. Cancel AUTO. Verify STBY, unchanged checkbox and Add, then no update at a changed crossing. Check one deliberate adjustment still works. In Offline Testing confirm manual service with verified 0:0 if available.
3. On a fresh AUTO selection, change Add independently on the MFD. Confirm takeover with no corrective send. A coincident matching edit cannot prove authorship.

## CORE 033E request checks

[Command and DASH 008B contract](../../Docs/Subsystems/Pit_System/Pit_Commands_And_Fuel_Control.md#confirmed-max-and-zero) · [parallel work register](../../Docs/Internal/Programme_Consolidation_012/Integration/033E.md) · [accepted 033D live scope](https://github.com/Lalabot77/LalaRaceAssist/issues/903#issuecomment-8294683997).

Use the inert runner above. SDK 9 Roslyn can also compile the fixture against installed .NET 8 references and runtime. [Request cases](Requests.cs.txt) use the actual production controller, authority, raw readers, entry points, normalization and sender gates. The fixture verifies registrations and Snapshot routing. It does not load SimHub. For parent comparison insert only RelativeRepro into a disposable copy of the #1080 fixture, call it at Main entry and check for the original false MFD text. Do not run the later interface cases against a branch without those exports.

### Combined AI race and dashboard card

**Future owner release only.** Allow about 10–15 minutes after setup, subject to pace and valid data. Use a verified reversible deployment, licensed SimHub, one reviewed Strategy DEV display with the single guarded action, and no duplicate wheel, key or macro paths. The original Strategy can cover manual fuel and STRAT only. Skip the new button if the DEV contract is missing. Keep repairs, AUTO and unrelated controls untouched.

1. Use one private fixed ten-lap AI race on a short familiar dry circuit with a small grid and about five laps of fuel. Skip extra sessions where possible. Record IDs, fresh verified driver, seat, advancing clock, Live/Record, no playback, new epoch and CommandEligible. Do not assume AI supplies any of them. Stop if authority or isolation is uncertain.
2. Build a stable LIVE rate and remaining distance on clean laps. Stop safely clear of the stall and traffic with ample space, native AutoFuel off and no service. Require a supported, non-MAX NORM target and manual selection. Use the native fuel MFD and record a positive request. Check +1 and −1 separately for one attempt, actual Add change and no false MFD message. Make one independent native edit and verify takeover.
3. From STBY select NORM, PUSH and SAVE one at a time only when valid. Compare each supported command with its whole-litre ceiling and native Add. Return to STBY without a send. If unavailable, expect FUEL TARGET N/A and no changed request. Skip further source checks until evidence exists.
4. Verify the button with raw request, capacity restriction, tank and explicit selector flags visible. If AutoFuel evidence is absent, require disabled and record the gap. From a confirmed intermediate request press MAX once, observe disabled pending and compare the native request with actual space. Only with a new confirmed MAX press ZERO once. Record whether refuelling remains selected, the exact raw amount and the next action. No retry for a missing echo. Check a native edit changes the displayed action appropriately.
5. Stop on unexpected output, service, stale evidence or mismatch. Correlate timestamped command logs, native selection and dash video with 2 Hz Pit/PitExit and Fuel/Strategy snapshots. Use a higher-rate read-only native trace if available for brief transitions. Keep all evidence private. End normally, restore and hash-check the approved installation. No physical delivery result follows from this card.

## CORE 033D local driver checks

The [033C owner test](https://github.com/Lalabot77/LalaRaceAssist/issues/903#issuecomment-8293634276) established positive-ID manual operation outside the stall. The previous AI recording showed **no** command eligibility on its original build. Neither proves the new candidate works in the simulator. Preserve #1076 separately. Its deliberate containment excludes it from this test.

Run this fixture, [PitMax024](../PitMax024/test.py), [Racing030A](../Racing030A/test.py) and [Lifecycle021](../Lifecycle021/test.py) before deployment. Include the two [030F accounting](../Racing030F/accounting.py) and [loss](../Racing030F/loss.py) controls. Use [the command contract](../../Docs/Subsystems/Pit_System/Pit_Commands_And_Fuel_Control.md) for authority and feedback semantics.

- Compare positive and explicit zero pairs. Live and Record must show advancing local driving evidence before a zero pair qualifies. Reject half-zero, malformed, absent, stale, replay, playback, unverified seat and ambiguous roster. Custom chat stays positive-only.
- At an interrupted submission, allow only the already posted prefix. Exercise host clearance, session number, return to grid, rewind, frozen clock, disconnect, car, track and seat changes. After recovery assert a new ticket, no inherited numeric request or AUTO evaluation and a working fresh press. Interrupt a lap decision during the final target read.
- Exercise manual enable, relative changes and DRY without distance. Require one unavailable warning, prior raw command retained, no send and STBY on invalid selection. Check supported balanced zero with real measurement operands in PitMax024. Check the three valid rows, no dispatch returning to standby and a failed submission separately.

### Owner sequence after separate approval

Allow roughly 10–15 minutes after loading, plus session creation and any extra laps needed for valid targets. Use licensed SimHub and the original Lala-Strategy Dash v1.1.1 Pit page. Verify the candidate hash and loaded module first. Recheck action bindings and isolate duplicate senders, especially Fast Repair plus simulated key 49. No wheel mapping tests, AUTO, MAX/ZERO or repairs. Keep the owner in control. Use UTC-aligned plugin logs and read-only telemetry around 10 Hz. Record the dashboard state and native MFD independently. No notes or button work while moving.

1. **Offline Testing** with a part-filled familiar GT3. Verify explicit 0:0, cleared host, current driver, advancing session time, CommandEligible and no playback. Stop clear of the stall and service with space in the tank and native AutoFuel off. From OFF request MAN once. Verify refuel ticked, then +1 and −1 separately against native Add. From TYRE OFF check one DRY selection. With an unavailable NORM row, press STRAT once from MAN/STBY. Expect FUEL TARGET N/A, STBY and unchanged native litres. Stop on any unexpected output.
2. **New private AI Race** on a short supported dry layout, same car, minimal grid, no practice or qualifying if possible. Use a fixed lap count, for example ten laps with about five laps of starting fuel. Require a new observation, no inherited command, no pending work and no AUTO. Record both IDs, seat, host and CommandEligible again. A positive pair is only a positive control. If authority stays false, record the failing evidence and stop.
3. Take the green and run clean laps until measured fuel, stable consumption, a supported runtime distance (prefer SIM_LAPS), LIVE data and valid Norm, Push and Save CurrentStatus are available. Aim for distinct uncapped requests with no MAX override. Park safely off the racing line, clear of active service. Recheck all gates after stopping. If guidance becomes stale, defer the numeric check.
4. With MAN/STBY, advance **NORM → PUSH → SAVE → STBY** one press at a time. Record Fuel.Guidance revision, tank, each Runtime row Total, target and override, normalized command, submit timestamp, native dpFuelFill, PitSvFuel and owner MFD reading. For an uncapped LIVE row expect the ceiling of max(0, Total minus tank). Check the unchanged request and no send on STBY. Equal rounded targets cannot prove a native change. Stop on a mismatch, partial chat, authority loss or unexpected service. Exit normally and restore the verified prior DLL and settings with SimHub closed.

## Historical 025C evidence

Three consecutive runs gave identical console results with SDK 8.0.428, .NET 8.0.34 and C# 7.3. Both fixtures compiled successfully. CS0649 is suppressed for unassigned synthetic fields.

| Scope | Result per run |
|---|---:|
| Corrected main | 219 checks |
| Corrected main with integrated #1020 overlay | 241 checks |

* Silent expiry with and without a getter, a prolonged stall, repeated timestamps, frozen solo and team callbacks, advancing refresh beyond two seconds, the 1,999/2,000 ms edge, fresh presses and no automatic retries.
* Authority changes within the freshness interval, including disconnect, session, driver, spectator, unknown solo spectator, missing host classification, host replay and simulator playback. Loss of explicit solo spectator evidence must also retire an old ticket even when solo sampling remains possible.
* Built-in inputs, custom slot text, manual fuel and tyre preparation, window lookup, Escape, T, each possible character cutoff, Enter, delayed confirmation and a change during the confirmation read. Preserved window, chat, send and confirmation warnings.
* Legacy MAX/ZERO alternation and dedicated ZERO, source and mode changes, offline configuration, pending fuel expectations, current lap decisions, resumed tyre AUTO and one-way MAX. Separate tests cover both directions of MAX contention and shared admission for two legacy commands.

During correction a rejected manual SAVE could still replace armed PUSH, causing a new lap to send the rejected amount. A lap could also arrive while the original sender was waiting. Both direct selection and cycling now keep the proposed active source local until the send returns. Tests require the previous PUSH target during interruption, its independent update on a later lap, and correct SAVE feedback after a new eligible press. A genuine transport failure retains its existing controller policy.

Additional Cloud checks, outside the two counts above:

* The original #1020 PitMax024 fixture passed 293 checks on the temporary integration, including service exclusions and restricted capacity. Its SDK project runner failed at NuGet mutex initialization. The same fixture and source extraction ran with direct Roslyn compilation and a temporary .NET 8 host.
* Existing CORE 020, 021 and 022 synthetic controls passed 80, 31 and 12 sealed v2 rows respectively using temporary Linux compiler and host substitutions. Historical comparison and private recordings excluded.
* Unchanged 025B on the two original pins reproduced its 121 and 140 characterization checks. A temporary 025A run against this checkout with the old epoch expectation inverted passed 204 checks and three v2 rows. Its SDK Newtonsoft.Json reference produced the previously documented CS1701. Prior recovery and replay risks remain separate.

## Historical #1020 overlay

The overlay uses a three-way source merge in a temporary directory with two deliberate integration decisions. It preserves #1020's SetMax method and the corrected PUSH/NORM/SAVE method signatures beside it. It also separates exclusive admission from the presence of an expected generation. The original MAX candidate inferred exclusivity from that argument. Doing so after this correction would make ordinary manual sends exclusive too. The overlay passes an explicit exclusive flag only from one-way MAX. 024B retains both decisions in the combined sources.

## Remaining gates

Build the combined solution with Visual Studio MSBuild, .NET Framework 4.8, C# 7.3, WPF and supported SimHub references. Run native controller, Engineer and Strategy regressions, including settings/feedback and real callback order. Under separately authorised [#903](https://github.com/Lalabot77/LalaRaceAssist/issues/903) conditions correlate advancing telemetry, role, action, stage and acknowledgement times. Check safe interrupted prefixes and current deliberate presses. No observed simulator effect, runtime allocation, deployment or production acceptance here. Preserve all holds.
