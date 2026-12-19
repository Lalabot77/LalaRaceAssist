# TASK 011 — Recommendations awaiting approval

## Decisions to record on #973

1. **Scope and identity.** Keep one MSGV1 engine and existing names. Confirm Lala → Driver and Msg → Strategy. Leave overlays dedicated and Engineer independent. Approve which messages each will actually show. Do not infer approval from workbook switches.
2. **Coverage.** Identify mandatory warnings by ID, the source of valid inputs and the degraded state if missing. Recommend a persistent dedicated warning until source clearance for critical conditions. Allow acknowledgement of supplementary text only. Prevent single and double presses from silencing protected coverage. Decide Rejoin override implications explicitly before reusing the button more broadly.
3. **Lifecycle.** Recommend High > Med > Low with a stable equal-priority incumbent, then oldest eligible and ordinal ID. Higher priority interrupts immediately. Drop stale rows, let timed cues age while hidden, resume only while valid. Decide whether any cue requires guaranteed reading time. Prefer MinOnTimeMS as a timed expiry floor, never a barrier to urgent interruption or invalidation. No general queue or timer pause.
4. **Events.** Prefer one toast per owner event. Use positive finite durations. State warnings track fresh conditions. Re-arm on validated clearance then a new occurrence or a changed owner event ID, subject to cooldown. Missing telemetry withdraws dependent advice without inventing clearance. Agree escalation bypass, repeat intervals and whether cooldown survives event change. Resolve green variants and FCY/safety-car overlap at their owner. Decide position eligibility separately from closed #871.
5. **Acknowledgement.** Preserve MsgCx and the 500 ms indication. Recommend explicit Driver primary when active, otherwise an explicitly selected Strategy surface. Never silently cancel an unseen unrelated ID. If no reliable active-surface information exists, agree a fixed scope and label it before rollout. Same ID shares suppression. Retain ≤350 ms second press for eligible general entries only within agreed scope. Reset press history on context loss. Decide if double clear should span both surfaces. Keep RE.Acknowledge separate.
6. **Persistence.** Choose partial quarantine versus full in-memory fallback under #961, zero-survivor behavior, required-warning replacement and degraded indication. Preserve original bytes. Approve an opt-in versioned comparison/merge for new rows on existing installations. No automatic overwriting, editor, new schema or public alias in this recovery.

## Paste-ready implementation tasks in merge order

Each block requires separate owner approval. Start on current origin/main in a clean issue branch. Follow AGENTS.md and CODEX_CONTRACT. Preserve C# 7.3, Framework 4.8 and existing contracts. Record rollout/rollback, property grouping, docs and four verification levels. Never merge without approval.

### 1 · Requirements
> TASK 011A — Record the six decisions above on #973. Produce an accepted per-ID matrix for authority, session, visibility, safety, acknowledgement and rearm. Resolve protected warning loss, stale data and simultaneous-surface cases with the owner. No implementation. Exit when every unresolved ID is explicitly held back or approved.

### 2 · Admission and catalogue
> TASK 011B — Land #961 independently using Task 006 fixtures and the agreed degraded mode. Preserve healthy neighbors as approved, invalid bytes and prior backups. Verify duplicates, exclusions, legacy arrays, partial corruption and missing evaluators. Then reconcile Register.json with a fresh first-run export and a copied older installation. Plan reversible opt-in additions. Under #975 and #977 correct authority and text only after owner sign-off. Keep unsupported rows unavailable. Obtain verified owner events for catch, incident, distance and penalty before enabling them. No reconstruction of removed ExtraProperties dependencies.

### 3 · Engine correctness
> TASK 011C — Implement the approved lifecycle and acknowledgement rules in Messaging under #976, leaving signal production with its owners. Pin deterministic ties, interruption, protected warnings, reset, missing report persistence, same-token rearm, position initialization and transition handling. Preserve all action side effects outside the approved change. Require traces for each changed outcome. Keep #962 separate and conditional on measurements.

### 4 · Regression
> TASK 011D — Extend Test-Messaging to the approved cases and Windows production assembly. Replace each resolved KNOWN trace with its approved assertion in the same change as the fix. Require complete rows, #961 safety coverage, unchanged Driver and Engineer baselines and documented exceptions. If pursuing #962 compare empty/active allocation and timing with Task 009, mutable, missing, throwing and late reads, reset, consumed pulses and re-init. Never cache signal values. Verify identical output traces.

### 5 · Driver then Strategy
> TASK 011E — After 1–4 and separate package permission, use the Dash Studio standard on distinct test copies. Bind one Driver pilot to Lala text/ID/style, then Strategy to Msg. Verify scope, missing values, contrast, arbitration against dedicated alerts and split-lane controls under #904. Preserve an immediate package rollback. No dual display of the same cue. Gate traffic work on #939.

### 6 · Engineer
> TASK 011F — With Engineer owner approval verify #938/#939 and generation, team, active driver, role and freshness evidence. Consume only approved team events through Engineer-owned selection. Preserve RE.Message and RE.Acknowledge. Prove observer, driver swap, stale withdrawal and no driver-only leakage before enabling. Do not create another generic engine.

### 7 · End to end
> TASK 011G — Execute Windows.md against the baseline and candidate. Attach redacted trace comparisons on #973 and #904. Resolve every missing safety case, timing ambiguity and connected-only check before rollout.

### 8 · Compatibility
> TASK 011H — Keep legacy exports and controls through package migration. Inventory optional, archived and third-party consumers, minimum compatible versions and rollback. Require approved deprecation notice, tested coexistence and a separate retirement decision. Absence of repository bindings alone is insufficient.
