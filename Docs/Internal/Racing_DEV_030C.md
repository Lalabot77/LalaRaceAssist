# TASK 030C — CORE — Functional Telemetry Parity and Authority Separation

**29 December 2026 · UKSIM Desktop · existing CORE 030 conversation · OWNER REVIEW**
[Racing DEV draft #1046](https://github.com/Lalabot77/LalaRaceAssist/pull/1046) · [P1 #1047](https://github.com/Lalabot77/LalaRaceAssist/issues/1047) · [Connected qualification #1043](https://github.com/Lalabot77/LalaRaceAssist/issues/1043) · [Coordination #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881). Development use only. Preserve both open issues, the nine production holds and the original evidence.

## Why the session failed

The connected McLaren at Lime Rock reported **SessionID 0 and SubSessionID 0**. In [030A](Racing_DEV_030A.md), DataUpdate accepted that pair for the fuel token. EngineerContext required a positive subsession before it could bind a driver. DriverAuthority required that binding for Live and Record but let an unbound solo Replay through. Both the UI profile path and the LIVE identity push depended on Controls. The resulting Default selection and missing LIVE session followed a successful car and track probe.

The three Record markers and the additional Live pair showed no entry and generation zero. The simulator playback bit was true in the menu and false in the seated Live sample. Neither value changed the zero-ID rejection. A pre-change resolver probe reproduced the asymmetry on `cf3fbe1c27449cbfcc47f326da66dbad941f3785` with command clearance withheld. The displayed 0.7998 L and 45.2 s were insufficient evidence of learning.

Replay selection called EnsureCarTrack, which can create and save a missing track. The retained before/after profiles showed an empty Lime Rock record added to the existing McLaren. No owner record was removed or repaired. The separate tank edit cannot be attributed to this automatic path. The [026 investigation](https://github.com/Lalabot77/LalaRaceAssist/issues/1033) remains relevant for absent legacy fields, retained values and simulator playback. No operational recovery implementation was added.

## Functional parity

The [permanent rule](Architecture_Guardrails.md#functional-telemetry-parity) applies to all future changes. The following results combine the reported failure with offline matched inputs. A seated interval alone does not establish a clean lap.

| Case | Before 030C | Live and Record now | SimHub Replay now |
|---|---|---|---|
| Valid 0:0 car and track at Go to Grid | Connected stayed on Default, Replay could select | Read and focus existing combo, publish LIVE identity | Same |
| Missing profile or track | Replay could create a permanent entry | Temporary defaults until a qualifying connected seat | Temporary defaults only |
| Seated local driver, simulator playback false | Connected lacked an entry, Replay bypassed the gate | Bind and calculate within one observation | Same binding and calculations |
| Clean laps, fuel, pace, Strategy, dashboard and PER LAP | Zero-ID connected path blocked | Qualified crossings, burn window and three matching laps for LIVE pace | Same functional result |
| New 0:0 session | Same token could retain previous measurements | New temporary generation and clean measurements | Same |
| Known positive IDs | Covered by 030A tests | Keep positive session handling and command checks | No physical dispatch or permanent learning |
| Spectator, roster conflict, stale data or simulator playback | Solo replay bypass could mask missing evidence | Identification with coherent identity, no unsupported driver samples | Same |

[EngineerContext](../../EngineerContext.cs) resolves the normalized car and track on the same frame as the host and simulator evidence. [DriverAuthority](../../DriverAuthority.cs) separates fresh driver samples, connected profile learning and staged physical commands. [DataUpdate](../../LalaLaunch.cs) focuses the observed profile before fuel consumers, publishes changes to [FuelCalcs](../../FuelCalcs.cs) and leaves MANUAL choices with the operator. [Profiles](../../ProfilesManagerViewModel.cs) and [track defaults](../../CarProfiles.cs) share the existing defaults with detached working values. The data flow reuses the existing session generation and detectors.

When either ID is explicitly zero, the local observation follows host playback domain, session number, team context, player and local identity, car, track and clock. Disconnect, broken scope, reversal, a jump over five session seconds, stale resumption or return from racing to pre-start can start a new observation. Live → Record on a continuous feed does not split the data. The raw token stays unchanged. A temporary generation is never a durable event key. Two sessions presenting identical uninterrupted evidence cannot be distinguished until a boundary is visible. Missing and negative IDs do not become zero.

A fresh entry can support Engineer observations without a seated local driver. Fuel samples need a confirmed driver, consistent lane and uninterrupted evidence. Profile lookup and identity do not need the seat. Replay can calculate rates and demonstrate a stop. It cannot automatically persist PB, fuel, pace, refuel or tyre rates, pit loss, shift targets or gear hints. Explicit human edits and enabled diagnostic outputs remain separate. Replay and temporary [Engineer history](../../EngineerSession.cs) cannot load or save an operational event. Physical commands need both IDs positive, independent SDK clearance and all existing driver, timing and per-action checks. No recovery permission follows from an observation. Playback lifecycle, missing source fields, external effects such as command transport or optional audio suppression, and permanent storage are the permitted differences.

## Verification

- **Compilation.** Release at [cde1739](https://github.com/Lalabot77/LalaRaceAssist/commit/cde1739357d3c53240aa6c102117f5229d5125b3), Visual Studio 2022 MSBuild 17.14.60, Any CPU solution, x86 plugin, .NET Framework 4.8 and C# 7.3. Zero warnings and errors. The final build matched the tested DLL.
- **Automated logic.** [Matched fixture](../../Tools/Racing030A/test.py) passed 93,129 assertions with the private inputs. Each mode processed all 15,457 Lime Rock rows, 369 seated rows and two scope starts including the recorded 312 s → 0.067 s rewind. No racing laps occurred in that capture. The two retained Okayama extracts supplied 429 frames around 14 + 19 crossings per mode, each with one PER LAP request. SDK, roster and missing source inputs were modelled. Three qualifying laps were supplied separately on both ID types.
- **Compiled consumers.** [Strategy](../../Tools/StrategyRegression.cs) passed 60 new checks, including catalogue hits and misses, promotion, file and later-save equality in Replay, MANUAL independence and repeated-session cleanup. With an explicit 110 L test preset in place of unavailable raw capacity, all three modes produced 1:27.000, 2.2 L/lap, 48.8 L total and zero stops on the 20-lap fixture. Existing planner, simulator and edit tests passed, including 568 planner checks, 4,608 timed and 3,888 lap crossings, 5,040 minimum-stop cases and 1,440 simulator comparisons.
- **Protection.** Three x86 runs each passed 244 command, 293 MAX, 86 combined and 2,034 precision checks using inert transport. Includes losing positive IDs during dispatch. Guidance 127 and baseline 10. Profile, global, marker and message protection passed 48, 35, 36 and 60 checks. Refuel 80, lifecycle 31, actual fuel 12 sealed rows, Snapshot 41 with 1,200 consecutive writes. Finish 9 and allowance 36 retain the prior zero-allowance DEBUG expectation discrepancy.
- **Static and integration.** Engineer 839 checks with the [paired 029 dashboard fixture](Connected_Race_029.md), 492 referenced properties, 20 local actions and 610 expressions. Isolated WPF navigation and edits passed. Driver assembly 7 plus catalogue, Python 22 passes and six existing #942 observations. Messaging 15 passes and six existing observations. Dashboard contracts 16 passes and Strategy package checks passed. Advisory audit still exits 1 with the [same six errors, 23 warnings and 16 information groups](Racing_DEV_030A.md#dashboard-and-snapshot-coverage). No dashboard or binding change. Strategy 005 retains the legacy MAX toggle.
- **Manual SimHub runtime.** Launched the installed plugin once in licensed, non-elevated SimHub 9.13.15 at 00:27:45 UTC. Overview showed Loaded v1.1, 22 profiles and Waiting for data. LIVE waited for session data with the existing empty-plan lap-time prompt. Race Engineer waited for a verified race entry. Normal exit 00:28:19 UTC. No WARN, ERROR or FATAL entries. No simulator, native replay, commands or owner interruption. A connected drive and separately supervised replay still require confirmation.

For repeatable offline checks run `Tools/Racing030A/test.py` under Windows Python with VS Roslyn. Its default synthetic cases require no private data. Optional arguments are the two 030 Okayama window CSVs and the 030B Lime Rock TSV. Keep private inputs outside Git. Run `Tools/Test-Strategy.ps1`, the paired Engineer suites and the safety suites against Release. A request to write a column and an actual writer run are distinct checks.

The owner reserved the connected test for manual verification. Disconnected startup checks deployment and binding without interfering with a drive or playing recordings. Offline evidence fixes the admission error but cannot verify a native host callback sequence, real clean-lap quality, simulator acknowledgement or a connected save. The paired dashboard is a test fixture only.

## Installation and rollback

Only `LaunchPlugin.dll` changed. Assembly version 1.1.0.0. Installed SHA-256 `140864D5AE6AB11A47D5B08445BAA6A6E7862CF17A3F5065DFE909F04F7A91BA`. Both applications were closed at replacement. Protected 3,594 paths including a hash-only licence check. Nine additional recording files (8,593,132,999 bytes) were copied and checked independently. After normal exit the 57 host housekeeping changes were archived and reversed. Final comparison found only the intended DLL difference. Profiles and recording bytes matched.

UKSIM local rollback is `bin\030C\deployment\Rollback.ps1` under the primary checkout. With both applications closed, run without arguments to verify or use `-Restore` to return just the DLL to CORE 030A SHA-256 `ACF014387577FFCA9A318210D992F6934357A16B8B7FEBD5250386586C823561`. Rehearsal and installed checks passed. The previous CORE 030A → 029 rollback remains intact. Do not restore stale profile or settings snapshots over later owner activity.

## Connected checks

1. With the owner stationary at Go to Grid, verify McLaren, Lime Rock, existing profile and Strategy LIVE. Mark one snapshot with Raw Debug, Fuel/Strategy and RE identity enabled. Menu playback can be true.
2. Once seated, mark another. Check host mode, simulator playback false, bound entry, generation and samples. A 0:0 event must keep CommandEligible false.
3. Enable PER LAP and START before driving. After three clean full laps in one condition, check detector increments, capture columns, fuel source and LIVE pace against dashboard and Engineer. A mixed or invalid lap may delay readiness. Check qualified connected learning separately after safe shutdown.
4. Under owner supervision only, compare the same recording, confirm temporary history and unchanged profile data, then check a fresh session for carry-over. No physical control test is required here.

RETURN TO: Lala Dev Control Centre
