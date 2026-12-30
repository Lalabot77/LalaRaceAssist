# Property Snapshot Debug Workflow (Internal)

[CORE 030F](Racing_DEV_030F.md) · The verified driver finish can call the existing PER LAP writer after leader finish. Its completed-lap guard handles overlap with a running crossing. A marker can still show a prior score until matching succeeds. No new fields or controls. Compare Raw Debug, Fuel/Strategy, Car/Opp/H2H, Pit/PitExit and Engineer evidence against the settled trace and Summary v2.

[030D owner checks](Racing_DEV_030D.md#owner-checks) · Keep the same groups and all eleven Debug.Host fields. Capture the menu and seated markers before PER LAP. Each accepted line still requests at most one column. That column can precede scoring and can show the previous average. Join it by generation and completed lap to the later pace log and trace before judging attribution. If needed, use a separate safe manual observation after scoring. Keep the rolling buffer and existing limits.

[030C connected checks](Racing_DEV_030C.md#connected-checks) supersede the earlier candidate procedure. Compare mode, simulator playback, RE generation, Samples and DetectorLap on menu and seated markers. Zero IDs must keep CommandEligible false. A new observation re-arms the per-lap duplicate guard. Retain the existing file and size safeguards.

**Racing DEV** · [Connected checklist](Racing_DEV_030A.md#connected-checks). Include Raw Debug for Debug.Host.*, Car/Opp/H2H for RE identity, Fuel/Strategy for all 49 Fuel.Guidance properties and Pit/PitExit for service and feedback. A manual marker bypasses the crossing gate. PER LAP needs runtime START and a new eligible positive completed lap. Disabled debug, an interrupted lap, a rejected crossing or a stopped writer can leave the marker as the only column.

Validated against commit: HEAD
Last updated: 2026-12-20

## STRATEGY 020A · Fuel guidance

The existing FuelStrategy group includes the 49 [Fuel.Guidance properties](../Subsystems/Strategy/DASH_003_Fuel_Contract.md) via the Fuel. prefix and AttachCore inventory. Check revision, state, sources and per-row statuses alongside the existing deltas. Do not promote zero or empty snapshot cells to valid evidence. No new group, periodic capture or trace is required. Native host visibility remains unverified.

## Purpose and ownership
This page is the **canonical internal workflow guide** for Property Snapshot debugging operations:
- manual snapshot workflow,
- rolling capture workflow,
- replay workflow,
- snapshot group usage guidance,
- troubleshooting decision matrix,
- escalation workflow.

This page is **not** the canonical owner for:
- export/property definitions (see `Docs/Internal/SimHubParameterInventory.md`),
- log-message contracts/tags (see `Docs/Internal/SimHubLogMessages.md`).

## Manual vs Rolling capture

### Manual capture (one-shot)
Use manual capture when you need a precise moment sample (for example: pit-entry edge, finish-latch edge, or a specific Strategy transition).

Recommended pattern:
1. Enable required debug toggles in plugin settings.
2. Select only the snapshot groups relevant to the issue.
3. Trigger the marker/capture at the event of interest.
4. Save the one-shot file and annotate session context (track/car/session type/replay or live).

Use manual capture when:
- issue is event-edge specific,
- you need low-noise evidence,
- you are validating one state transition.

### Rolling capture
Use rolling capture when you need state evolution across time/laps.

Rolling modes:
- **MANUAL**: rolling file present, writes driven by explicit trigger workflow.
- **FREQUENCY**: time-based captures.
- **PER LAP**: one capture per completed lap (deduplicated by lap index).

Guidance:
- prefer **PER LAP** for strategy/fuel stability issues,
- prefer **FREQUENCY** for rapid state transitions,
- keep enabled groups narrow to reduce noisy rows.

### Rolling limits and recovery

- Before capture, check both `Logs/LalaPluginData` under the SimHub application directory and `SimHub/Logs/LalaPluginData` under Windows Documents. Each location has its own `PropertySnapshot_Rolling.csv` and `PropertySnapshots` one-shot folder. The paths can coincide. Preserve existing files before testing. Use the [guarded replay procedure](../../Tools/Snapshot/README.md#one-guarded-test-pass) for automated runs.
- START arms automation for this run only. STOP leaves manual Event Marker capture available. When combined CSV is enabled, a marker also attempts a rolling column even while stopped. A due automatic capture can follow in the same update. FREQUENCY waits 0.5–1 second after success, plus scheduling and write time. PER LAP needs a crossing with a positive completed lap different from the last one captured.
- Allow up to **8 MiB and 8,192 timestamps per rolling file**, counting prior runs. Whichever limit binds first wins. Capture fewer groups and shorter windows. Event Marker writes its one-shot first. An unsuccessful combined write leaves the previous comparison baseline unchanged.
- The writer reads sorted rows one at a time and stages the replacement alongside the CSV. A legacy or incompatible first header still starts a fresh wide schema within the byte budget. Oversized history, an unterminated quoted field, unsorted or duplicate historical keys and excess row width stop capture. Limits and memory errors never switch destinations. Storage or access failure can try the distinct fallback once. Keep the files separate.
- On a limit or unrecovered export failure, automatic capture stops. With the gates enabled, Settings → Debug shows amber **STOPPED** and a recovery hint. The exported status stays READY for compatibility. The failed column is absent. The last good file remains in place. Check the SimHub log for the cause, locks, free space and any leftover `Snapshot-*.tmp` files.
- For a fresh file, STOP first if recording. Choose **ARCHIVE & RESET** (existing `PropertySnapshotRolling.ResetCsv` action). Each current rolling file moves beside itself as `PropertySnapshot_Rolling_yyyy-MM-dd_HH-mm-ss-fff.csv` using one UTC stamp. This preserves both histories and leaves one-shots alone. Confirm READY, then START for automatic modes or use Event Marker for manual capture. The next successful capture creates the new file. Reset while recording leaves automation active on success.
- A name collision, busy writer or inaccessible path can interrupt reset. Files move individually. Check both folders and the logged paths, fix the problem and retry before starting. Existing archives are never overwritten. Retain evidence privately and budget disk space for archives. There is no automatic rotation or retention policy.

### CSV expectations
- Rolling CSV is a wide, evolving debug artifact for timeline analysis.
- One-shot snapshots remain best for event-edge forensic checks.
- Treat CSV as **debug evidence**, not a runtime contract source.
- Export meaning/source-of-truth stays in Parameter Inventory.

## Replay workflow
Replay is valid for many diagnostics, but some signals can differ from live timing/hydration behavior.

Recommended replay workflow:
1. Identify issue category first (fuel/strategy/pitexit/finish/league/dash).
2. Run a short replay window around the anomaly.
3. Capture one-shot snapshots at anomaly edge and one rolling sequence around it.
4. Cross-check with canonical logs by tag.
5. Confirm whether behavior reproduces in live session.

Replay caveats:
- session transitions and hydration gaps can look different than live,
- finish lifecycle and end-phase edges may tick differently,
- do not promote replay-only artifacts to runtime truth without live corroboration.

## Property Snapshot group usage
Use groups to limit noise and preserve ownership boundaries.

- **Fuel/Strategy**: runtime fuel, strategy basis, pre-race planning deltas, and the `MonitorSystem.*` dash-facing monitor surface.
- **Car/Opp/H2H**: race context, opponents, pit-exit cohort/position surfaces, class context.
- **Pit/PitExit**: `Pit.*` and `PitExit.*`. Select Raw Debug for `PitLite.*`, including `PitLite.LastSaved.Sec`.
- **Shift Assist** includes `ShiftAssist.Enabled` (global setting), `ShiftAssist.State` (runtime evaluator) and shift cues. Compare the two even at idle.
- **Message System**: message engine outputs and queue surfaces.
- **League Class**: effective class resolver outputs and class-facing publication seams.
- **Raw Debug**: everything else that is intentionally uncategorized.

Group membership behavior is implementation-owned; this page defines operational usage only.

## Troubleshooting decision matrix
| Issue type | Primary tool | Snapshot groups | Key exports (examples) | Key logs | Replay caveats | Escalation path |
|---|---|---|---|---|---|---|
| Fuel runtime mismatch | Rolling + one-shot at lap edge | Fuel/Strategy | `Fuel.*`, `Fuel.Refuel.*`, `Fuel.Delta.*`, `Fuel.Contingency.*` | `[LalaPlugin:Fuel Burn]`, `[LalaPlugin:FUEL PER LAP]` | Early-lap confidence and replay hydration can mask live authority transitions | Validate in live session; then compare with Strategy subsystem assumptions |
| Strategy mismatch | One-shot + PER LAP rolling | Fuel/Strategy | `StrategyDash.*`, `LalaLaunch.PreRace.*`, planner-facing fuel basis exports | `[LalaPlugin:Strategy]`, `[LalaPlugin:Leader Lap]` | Live Detect/session metadata may resolve differently in replay windows | Confirm selected planner owner/source before escalation |
| PreRace discrepancy | One-shot pre-grid + at green transition | Fuel/Strategy | `LalaLaunch.PreRace.*`, `StrategyDash.*` | `[LalaPlugin:Strategy]` and fuel basis logs | Pre-green vs race-running authority seam differs by design | Escalate with exact phase (`SessionState`) evidence |
| PitExit issue | Rolling around pit-in/out + one-shot at both edges | Car/Opp/H2H + Pit/PitExit + League Class | `PitExit.*`, class-position/context exports | `[LalaPlugin:PitExit]`, `[LalaPlugin:Opponents]` | Replay may alter opponent row availability timing | Include league mode state + pit-loss source in escalation |
| League issue | One-shot at resolver transition + short rolling sequence | League Class + Car/Opp/H2H | League/effective-class exports and class-facing fields | League and class-resolution logs in canonical log doc | Replay may show transient unresolved identity rows | Provide league definition + fallback state in escalation note |
| RaceFinish issue | One-shot at finish-latch + rolling through end-phase | Car/Opp/H2H + Fuel/Strategy | `RaceFinish.*`, `Race.EndPhase.*`, related race-state exports | `[LalaPlugin:Finish]`, RaceDenom diagnostics | Finish lifecycle ticks can differ in replay and post-race churn | Corroborate with live reproduction when possible |
| Dash visibility issue | One-shot with control state + matching log window | Fuel/Strategy and/or relevant feature group | Dash-facing state exports and visibility mode fields | `[LalaPlugin:Dash]`, `[LalaPlugin:PitScreen]` | Replay may not mirror real input cadence | Verify dashboard expression uses plugin-owned exports only |
| Replay anomaly | Combined one-shot + rolling + log timeline | Narrow to affected subsystem groups | Issue-specific canonical exports only | Issue-specific canonical logs | Replay-only anomalies can be false positives | Mark as replay-only until live verified |
| Property Snapshot issue | Snapshot controls + rolling CSV checks | Raw Debug + affected subsystem groups | `Debug.PropertySnapshot.*` + affected family | Property snapshot debug logs | Replay itself usually not primary cause | Escalate with control-state + mode + schema/reset context |

## Common log usage flow
1. Filter logs by subsystem tag first.
2. Pair log timestamps with snapshot rows.
3. Confirm active authority/source from exports.
4. Only then infer behavior correctness.

Canonical log tag details remain in `Docs/Internal/SimHubLogMessages.md`.

## Escalation workflow
When opening an internal debugging escalation, include:
- issue category,
- live vs replay,
- selected snapshot groups,
- one-shot file(s) and rolling interval,
- key log excerpt tags,
- expected behavior vs observed behavior,
- whether repro is deterministic.

## Race end / finish lifecycle note
RaceFinish remains distributed ownership by design:
- export contract: `SimHubParameterInventory` (`RaceFinish.*`, `Race.EndPhase.*`),
- observability contract: `SimHubLogMessages` (finish diagnostics, RaceDenom/lifecycle tags),
- validation history: `RepoStatus` and `Development_Changelog`,
- subsystem context: lifecycle explanation in existing subsystem docs.

No standalone `Docs/Subsystems/RaceFinish.md` is introduced in this sweep.


## 2026-06-08 Debug UI/master-gate update
- `Enable debugging mode` / `EnableSoftDebug` is the operational master gate for Property Snapshot. When it is off, manual Event Marker captures and rolling captures are inert; an active rolling runtime state is stopped/fail-safe by the master gate without clearing the persisted child settings.
- Settings UI visibility is parent-driven: all Property Snapshot child controls (Select All, group checkboxes, changed-vs-previous, rolling combined CSV, rolling mode/frequency/buttons/status, and helper text) are hidden until `Enable Property Snapshot` is on; rolling controls/status are hidden until `Write rolling combined CSV` is on; and `Frequency Hz` is hidden unless rolling mode is `FREQUENCY`.
- Rolling frequency is normalized to the runtime cap of 1–2 Hz. Entering a higher value such as 20 is stored/displayed as 2, matching the capture interval used at runtime.
- The exported status uses the existing rolling status resolver (`OFF` / `READY` / `RECORDING`) and is refreshed from settings UI button clicks, rolling mode/enable changes, master debug toggle changes, and the plugin debug-UI refresh callback fired by rolling START/STOP/RESET actions. Dashboard/plugin actions continue to resolve status through the same exported status text.
- SimHub log hygiene: START, STOP, RESET, ignored START guards, path discovery, schema reset, and write/fallback failures remain logged. Routine auto-capture heartbeat and successful one-shot/rolling write lines are intentionally suppressed because the CSV files themselves prove successful captures.
- Event Marker still triggers a manual Property Snapshot only when both master debugging mode and `Enable Property Snapshot` are enabled; other Event Marker consumers are not changed.
