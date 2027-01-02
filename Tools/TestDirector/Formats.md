# Test Director portable formats

## 004EE · supported results

Recorded campaigns continue to use library/2 and session/results/4. **JUDGE** retains the 004EC clock and relationship rules. **REVISE** retains the operator decision, evidence references and reason available in the ledger. The current integrity view has policy 004EE and revision 2. The unnumbered 004EE draft and 004EC projections are used for historical validation only. The application recomputes support on open and recovery.

- The frozen results and original outcomes describe the historical attempt. Reviewed means the latest recorded operator decision or the original when unchanged. The support list under evidence coverage describes associated record IDs. Association alone cannot qualify a result.
- For current acceptance read **integrity.attempts[].supported**, **integrity.supported** and **integrity.outstanding** together. The last lists unresolved point IDs. **analysis.outstanding** separately records unfinished points. The progress line counts completed decisions independently of supported passes.
- On opening or recovering a 004EC file the reader first validates its supplied projection against that policy. It computes the current projection from the original ledger and frozen campaign. A previously unsupported reviewed PASS can therefore remain in the history while the supported result is INCONCLUSIVE. Keep the original file for rollback. Old readers may reject the new projection.
- [Synthetic prior file](fixtures/old-reviewed.json) · [New export](examples/reviewed-results.json) · [Examples and handover](Requalification.md)

## 004EC compatibility and migration

- Existing v1–v3 and earlier v4 histories open without changing their original decisions. The 004EC reader extends library/2 and session/results/4. Keep originals for rollback. Earlier readers may reject the new fields.
- A MARK rule declares `relation` as `after` or `caused`. Other values and a relation on another operation are invalid. Omission on a legacy MARK leaves its acceptance ambiguous and INCONCLUSIVE. No keyword inference is used. For new timing campaigns use the exact title, instruction and expected statement in [the timing point](examples/replay.json). A mismatch cannot pass. The [causal example](examples/causal.json) always requires authority beyond observed timing.
- To migrate, open the library in the editor, select the MARK point and choose **MARK acceptance**. The selection fills the contract wording. Re-select the intended relation after changing it if restoring the standard wording. Review the clock, change the revision when authoring externally and save a new library. Never edit an existing session to migrate it.
- New JUDGE data carries policy 004EC. The timestamp parser preserves the original string and compares UTC instants exactly to seven fractional places. Previous JUDGE events replay through their historical rules for verification only. A separate check applies current policy against the original source stamps. Incompatible historical passes remain in the original totals and are flagged in the supported view.
- Replay JSON adds `integrity` with per-attempt original, reviewed and supported outcomes, warnings, proof basis and MARK order, association and causation. `original`, `reviewed` and `supported` totals count the latest attempt per enabled point. `outstanding` here lists discrepancies and unfinished requirements. The existing analysis index lists unfinished points separately. Ledger replay validates the derived data on reopen.
- Recovery uses the original two storage slots and 900,000-character cap per slot. New entries record publication time. Older entries show their last event time when available. Only successfully stored state counts toward recovery. No source rows are dropped to fit.

## 004EA recorded evidence and recovery

[Editable library](examples/replay.json) · [Fixture contract and rule semantics](Automatic.md) · [Results](examples/replay-results.json)

- A library containing a card with replay scope uses `lala.library/2`. The card adds replay.session and replay.generation. Each evidence condition has source, op, key, unit, string target, numeric tolerance, maxAgeSec, from, until and durationSec. Include zero for unused tolerance and duration. A recorded point requires ACK and limitSec zero. Built-in samples cannot resolve it.
- A replay or a recovered run uses `lala.session/4` or `lala.results/4`. Earlier portable v1–v3 sessions and results still open. Without these additions their versions stay unchanged. Use 004EE to reopen current and earlier v4 exports.
- INGEST contains new normalised records. SCAN binds the active set to the session, generation and clock offset. Resolve each file's locations pairs as original address and record ID. E12.3 means the third new record in event 12. Versions can share IDs. REQUEST identifies an acknowledged synthetic MARK window. MARK itself remains a local annotation.
- JUDGE stores a frozen rule, campaign and attempt, source scan, observations, ages, support IDs, earlier evidence and the original result with its reason. The reducer recomputes the decision on import. The evidence projection includes manual revisions. Replay exports also provide an analysis index of decisions, late records, interruptions and outstanding points. The first demonstration predates this optional index and the per-version location map.
- RECOVER records the last event UTC and whether END was pending. Local checkpoints add a serial and a sampled active time outside the portable record. Only explicit recovery can open an active checkpoint. Portable export first holds unfinished work. Neither path authorises replay of controls, speech or file access.

## Optional 004D event extension

[Assisted session](examples/assisted-session.json) · [Reopenable results](examples/assisted-results.json) · [Controls](Windows.md)

A session containing ASSIST events uses `lala.session/3` or `lala.results/3`, with the complete v2 evidence projection even when no files were imported. Existing libraries stay at v1. Runs without ASSIST retain the appropriate v1 or v2 format. Open v3 in 004D. Keep original earlier files for rollback.

ASSIST entries have the usual seq, session, point, global attempt, UTC and active ms. Each data object contains kind, source and detail. Control events identify WINMM or SYNTHETIC, button number, release duration and requested action. The next matching runner event is the accepted transition. A control request alone cannot prove an outcome. A local cue replay leaves the same attempt in place. The REPEAT ledger transition is the deliberate retry.

Speech events identify WINDOWS requests and matching engine callbacks or SYNTHETIC captions. A cancellation identifies the original request sequence even across a transition. Audio records LOCAL mute changes. Device records WINMM disconnection. Times are page receipt times. No engine callback proves audibility. No ASSIST entry by itself changes the result. Reopening replays data without sending recorded inputs or old speech to the host. A new process requires explicit assignments.

### 004DA · Confirmation history

ASSIST Control details record END REQUEST and the button and duration. END CANCELLED and END CONFIRMED cite the request event sequence. The source identifies the originating input route. Cancellation details distinguish a switch release from automatic dismissal on save, review, hidden display or loss. Only a confirmed request causes an END transition through this route. Existing touch END and normal FINISH are unchanged.

The transient question never enters the portable state. Its ledger entries share the frozen active time and retain separate UTC stamps. A save first dismisses the question and records the reason. Loading history never replays controls or speech. No new schema or change to v1–v3 compatibility.

## 004B and 004C

004C preserves these v1 definitions. See [local evidence](Evidence.md) for the additional readers, version 2 sessions and results.

The v1 files are UTF-8 JSON except the plain text report. Use the [working library](examples/library.json) as an authoring template. **Open JSON** accepts all three schemas. **Import library** in the editor accepts only a library. Definitions are data. Text is displayed literally. There is no expression evaluator, command field, script hook or simulator action path.

## Libraries and campaigns

The root is an object with exactly `schema` = `lala.library/1` and `cards` = an array of 1–40 ordered campaign definitions. Each card is one reusable sequence. All named keys are required, including nullable fields. Unknown fields, duplicate keys, duplicate IDs, unsupported versions and invalid values reject the file before replacing the loaded data. IDs are case-sensitive, 1–80 characters, start with an ASCII letter or digit and otherwise allow letters, digits, dots, underscores and hyphens. Keep IDs stable across edits. New cards and duplicated points get new IDs. Increment the card revision when authoring a changed definition externally.

| Card key | Meaning |
|---|---|
| id, revision | Unique card ID in this library and integer 1–999999. The editor increments changed existing cards once per apply or export. |
| title, description | Title up to 80 characters, description up to 500, possibly empty. |
| points | 1–100 points with distinct IDs within this card. At least one must be enabled. Order is execution order. |

| Point key | Meaning |
|---|---|
| id, title | Point ID and tab caption, up to 60 characters for the caption. |
| instruction, initial, expected | Required nonblank strings of at most 500, 1000 and 1000 characters respectively. Initial conditions are read by the driver. The application does not infer physical state. |
| enabled, ack | Booleans. Disabled points are preserved but skipped. If ack is true, acknowledge before scoring or choose inconclusive. |
| limitSec | Integer 0–86400. Zero turns the deadline off. Active time starts at acknowledgement when required, otherwise on entry. The exact deadline expires to INCONCLUSIVE. |
| condition | Null for driver assessment or one numeric synthetic comparison using the object below. |

```json
{
  "key": "Pit.Box.ElapsedSec",
  "unit": "s",
  "target": 20,
  "tolerance": 0.5,
  "sample": 21.4,
  "maxAgeSec": 3
}
```

The key and unit are labels up to 100 and 24 characters. Target, nonnegative absolute tolerance and optional example value are finite JSON numbers of magnitude at most 1,000,000,000. Use null for an empty sample. Maximum age is an integer 1–3600 seconds. Values are parsed as browser numbers. Comparison uses their decimal representations with inclusive endpoints and no unit conversion.

**Synthetic evidence starts at submission.** The operator supplies a simulated reading and its age at that instant. The example value alone does nothing. Age is rounded up to whole milliseconds. The key and unit must match this condition. The sample must be valid, present, within the age limit and no older than the current attempt, required acknowledgement or latest resume. A missing, invalid, stale or out-of-window reading is logged without a verdict. A qualifying reading within tolerance passes and advances. One outside tolerance fails and waits for NEXT or REPEAT. No manual PASS can override automatic checks. The trial does not validate the real property, display, source freshness or driver claim.

[Parameter inventory](../../Docs/Internal/SimHubParameterInventory.md) and [Race Engineer](../../Docs/Subsystems/Race_Engineer.md) supply names and meaning. Every value in the examples is invented for the exercise. Short keys omit the LalaLaunch prefix.

| Example | Reference and unit |
|---|---|
| Fuel | `Fuel.LiveFuelPerLap_Stable` in L/lap, with fuel units cross-checked against [Strategy](../../Docs/Features/Strategy_System.md). No live-source inference. |
| Service | `Pit.Box.ElapsedSec` in seconds. |
| Competitor | `RE.Ahead.PaceDeltaSec` in s/lap, rival minus team. |
| Stint | `RE.StintLaps` in laps. |
| Race distance | `synthetic.completedLaps` is deliberately fictional. Manual traffic, plan, stop and display checks use no invented production exports. |

## Portable session and results

[Save session](examples/interrupted.json) uses `lala.session/1`. [JSON results](examples/results.json) uses `lala.results/1` and opens directly in REVIEW. Both contain a complete checkpoint. An incomplete results file can return to its original mode on hold. The [human report](examples/report.txt) is an assessment aid and cannot restore a run.

| Root key | Content |
|---|---|
| schema, limits | Version string and the application’s fixed evidence limitation statement. |
| id, mode, metadata | Stable local session ID, DIRECT or OBSERVE, and vehicle, circuit and label strings of at most 120 characters each. REVIEW is a view. |
| card | Entire original card, including revision, disabled points, exact order and conditions. No lookup in the current library. |
| state | elapsedMs, held, ended and position (point ID or null). A saved active run is always held. |
| events | Append-order records, beginning with START. Each records seq, session, point ID or null, attempt ID or null, ISO UTC timestamp utc, cumulative active ms, type, data and outcome. The timeline displays newest first and the file stores oldest first. |
| results | DIRECT rows in original order with point, title, expected, condition, status and attempts. OBSERVE has no scored rows. Latest attempt sets the row status. Earlier attempts remain. DISABLED is separate from OUTSTANDING. |

Attempt IDs are 1-based across the session. The on-screen attempt count is per point. Each attempt has id, point, start, ackAt, expected, assessment, actual, result and finished. Times are active milliseconds or null. Assessment identifies manual, synthetic automatic or time limit. Null result remains outstanding. PASS, FAIL and INCONCLUSIVE are distinct terminal outcomes.

- START, ACK, NEXT, REPEAT, HOLD, RESUME, END, TIMEOUT, SAVE, OPEN and MARK use empty data objects. MARK never records plugin receipt. The event causing a transition stays attached to its originating attempt.
- SAMPLE carries key, unit, value or null, ageMs, quality (valid or invalid) and source (synthetic). OBSERVATION carries key, value text with units and synthetic source. ASSESS carries result and actual. NOTE carries note, reference and attempt ID or null for the session.
- Active time uses the page monotonic clock. UTC records when the event was logged. Browser scheduling can delay display. Held, closed and ended intervals add no active time. OPEN does not advance the timer. RESUME keeps the remaining allowance and any prior acknowledgement but requires a new sample. No old sample is automatically reevaluated.
- Import replays each event in order and compares regenerated IDs, timing, decisions, result rows and checkpoint against the file. Inconsistencies reject the import. This verifies internal consistency only. Preserve the source file independently. Import limits are 32 MiB, fewer than 20 nesting levels and 50,000 session events. Use short sessions and export regularly. There is no long-run capacity qualification.
