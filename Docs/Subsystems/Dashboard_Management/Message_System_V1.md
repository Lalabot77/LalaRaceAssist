# Message System V1

Validated against commit: 9f784a9
Last updated: 2026-04-10
Branch: work

## Purpose
Evaluate message definitions against telemetry and plugin signals, maintain an active stack, and publish styled SimHub exports for Lala/Msg dashes.

> Status note: Message System V1 / `MSGV1.*` is still under active development and is **not** part of the shipped plugin v1.0 runtime contract.

---

## Inputs
- Fuel model outputs, pit state, session type, and other plugin exports.
- Message definitions (JSON) loaded at init.
- MsgCx action pulses (driver cancel/override).
- Pit marker pulses (`TrackMarkers.Pulse.*`) produced by `PitEngine`/`LalaLaunch`.
- Legacy MSG lane signals from `MessagingSystem` (e.g., `MSG.OvertakeApproachLine`, `MSG.OtherClassBehindGap`) feeding catalog evaluators; there is no `MSGOtherClassBehindGap` alias.
- `MSG.OvertakeApproachLine` is a formatted string. Its primary SimHub-opponent path asks the existing race-context presentation resolver for a League label using `Opponent.Name`, then prefers readable `Opponent.CarClass`, then the native catalogue ShortName resolved from positive `Opponent.CarClassID`; if none is readable it displays `CLASS`. The SimHub opponent object has no `CarIdx`; no identity is inferred from `Opponent.Id`. Numeric IDs are never emitted as class labels. Its existing CarIdx-based telemetry fallback is unchanged.
- Legacy `IRacingExtraProperties` traffic/slowdown signal paths are removed; signals without native/plugin-owned authority now remain unavailable and log a bounded warning.

---

## Storage (definitions JSON)
- **Current file:** `PluginsData/Common/LalaPlugin/Messages.json` (managed by `MessageDefinitionStore`).
- **Legacy file:** `LalaLaunch.Messages.json` in the common storage root; copied unchanged only when fully valid and the new file is missing. Partial catalogues run in memory.
- New definitions are saved as a schema root wrapper (schema version 1) with `Messages[]` and defaulted properties for missing values.

---

## Internal state
- Evaluator dictionary with placeholder evaluators for missing IDs (logged).
- Outputs struct (`MessageEngineOutputs`) containing active text, priorities, colors, font sizes, stack CSV, and missing-evaluator CSV.
- Session reset hook to clear stack when session type/token changes.

---

## Calculation blocks (high level)
1. **Evaluator registration:** Build evaluator map; missing evaluators replaced with placeholders and logged.
2. **Signal ingestion:** Signals pulled from SimHub/plugin exports each evaluation tick (cadence controlled by host).
3. **Message activation:** Evaluators set active messages, priorities, and styles; outputs written to exports.
4. **Cancel handling:** MsgCx triggers `_msgV1Engine.OnMsgCxPressed()` to clear/cancel messages per engine rules.
5. **Pit marker latching:** `Eval_TrackMarkersCaptured/LengthDelta/LockedMismatch` consume marker pulses once per track key, latching tokens to avoid repeat toasts while markers remain unchanged or locked.

---

## Outputs
- Exports: `MSGV1.ActiveText_*`, priority, IDs, colors, font sizes, `ActiveCount`, `LastCancelMsgId`, `ClearAllPulse`, `StackCsv`, `MissingEvaluatorsCsv` (see inventory).
- Logs: `[LalaPlugin:MSGV1] Registered placeholder evaluators: ...` and other engine-level messages.
- Pit marker toasts are definition-driven (`MsgId`: `trackmarkers.captured`, `trackmarkers.length_delta`, `trackmarkers.lock_mismatch`) with no legacy/adhoc path; texts live in `Messages.json` via `MessageDefinitionStore`.

---

## Reset rules
- `ResetSession()` invoked on session type change and session token change; clears outputs/stack and missing-evaluator CSV.

---

## Failure modes
- Missing evaluator IDs -> placeholders; logged with evaluator→message mapping.
- Signals marked TBD in catalog (e.g., incident-ahead) have no evaluator yet; messages will never fire until implemented.

---

## Test checklist
- Load plugin and check log for missing evaluators; verify `MissingEvaluatorsCsv` export matches log.
- Trigger MsgCx action and confirm `ClearAllPulse` or cancel IDs update, stack clears.
- Simulate pit window open, fuel deficit, or flag changes to see message activations per catalog.


## Log hygiene note
- MSGV1 no longer emits obsolete legacy ExtraProperties fallback-removal warnings for unavailable legacy signal IDs. The optional session marker is gated by master `Enable debugging mode` plus child `Enable Debug Logging` and uses current debug-logging terminology.

## Messages.json recovery

Both arrays and version 1 wrappers retain valid independent rows in order. Missing, blank or ambiguous IDs and every member of a case-insensitive collision are excluded. Affected alerts, including local yellow, can be unavailable on both lanes. Check the startup warning before driving. Repair the original while stopped, then restart and verify the warning clears.

A missing catalogue can be created once. Whole-document failures, including malformed JSON, unsupported wrappers and denied reads, use validated stock definitions in memory only. A readable empty, excluded-only or rejected-only catalogue stays empty. Startup never writes the filtered list back. Explicit SaveAll also parses an existing document before replacement and checks its bytes again. Keep a single writer.

An amber banner above all plugin tabs and the existing Plugin.StatusText and Plugin.StatusLineText exports signal **MESSAGING DEGRADED** for any rejection, fallback, creation failure, empty result or missing essential coverage. The banner names unavailable essential warnings. Preserve all copies and use the SimHub log to diagnose the source. Repair the original or access permissions with SimHub stopped and restart. The independent Monitor System and other plugin functions continue normally.

### Essential warning coverage at startup

The three course warnings use the existing MSGV1 definitions and evaluators. These checks do not emit warnings, enable disabled lanes or change tick or priority rules.

| Warning | Message ID | Required evaluator |
| --- | --- | --- |
| Local yellow | `flag.yellow.local` | `Eval_FlagYellowLocal` |
| Full-course yellow | `flag.yellow.fcy` | `Eval_FlagFCY` |
| Safety car | `flag.safetycar` | `Eval_SafetyCar` |

Each requires a unique admitted ID, its matching registered evaluator before placeholder registration, a nonblank template and at least one enabled output lane. IDs and evaluator keys are case-insensitive. This measures configuration coverage. Actual delivery still depends on telemetry, cancellation, priority and dashboard configuration.

Acceptance covers synthetic flag conflicts and the degraded startup notice in licensed SimHub. Live on-track delivery of the three essential warnings remains a separate verification step.
