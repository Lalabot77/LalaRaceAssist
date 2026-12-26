# First proposal · RESUME FROM NOW

**Historical proposal.** [ENGINEER 004 decisions and implementation](../2026-12-26_Race_Engineer_004/README.md) supersede the open recovery questions below. Local verified observers are eligible under the same shared authority. Unresolved past work can remain open after explicit acknowledgement. Prospective undo requires an unchanged decision interval. Operational writes remain unavailable.

[Owner review](README.md) · [Dependencies](Dependencies.md) · [Acceptance gates](Acceptance.md)

**Decision requested, no implementation authorised.** Give the operator a way to attach a fixed remaining schedule to a verified present observation after a gap. Put it in the Engineer plugin only. Screen 01 reflects the result. Keep ordinary Follow, original plan, Strategy, measured ledgers and driver behaviour intact. Do not solve a new race or take work from #929.

## Why recovery needs its own action

[Follow](../../../EngineerTrial.cs#L152) requires continuous coverage from race start. [Suspend](../../../EngineerSession.cs#L231) withdraws the publication, clears transient progress, interrupts observation and detaches. [Detach](../../../EngineerTrial.cs#L244) clears the Follow identity and rebuilds runs from forecast with a changed revision. Reopening a saved record or seeing a current driver cannot recover unseen work. A recovery preview must preserve the last trustworthy working revision or refuse it. Simply allowing ordinary Follow after a gap would conceal the missing evidence.

## Prerequisites

1. Obtain the CORE 025 read-only event, live/replay, generation and freshness decision in [the interface review](Dependencies.md). Block during unresolved transport, stale or reversed time, pause uncertainty, replay, queued restore or conflicting records. Retain read-only history and DATA GAP while blocked.
2. Verify the live session, represented entry, present driver and role independently of camera. Require an ordered, current simulation clock and qualified progress. Resolve the latest accepted original ID and immutable revision against the working revision and persisted ledger. Reject another event, team, plan, future-dated record or unknown revision. Never auto-load into a different team.
3. Agree a durable checkpoint and audit format with the existing storage owner. Preserve before-images and write ordering. Keep replay memory isolated. If current storage cannot prove a prior working revision, keep HOLD until an explicit validated plan is available. Do not reconstruct a checkpoint from displayed strings.
4. Agree who can attest and which roles can apply. Default to preview only when authority is uncertain. Block unresolved active visits or in-flight meter completion. Retain CORE 018/020/021/022 protections, including identity, continuity and existing measurement gates.

## Smallest transaction to commission

|Stage|Proposed operator experience and invariant|
|---|---|
|Inspect|Display last trusted observation, now, gap bounds, role, active driver, original and working revision. Keep an open bound unknown. Mark lost driving time and stint totals incomplete. Preserve recorded services, partial work and confirmations with provenance.|
|Preview|Operator selects the present schedule row and the next actionable fixed stop. Compare original deadlines with now. List overdue, missed, partial, disputed and unknown rows separately. Past due is not evidence of a stop. Show future rows unchanged and signed timing offset only with a valid basis. Do not assume an earlier driver continued.|
|Decide|Cancel without writing. For apply, show a single explicit confirmation of the proposed anchor and exclusions. Keep unresolved work visible. Keep existing manual attestation separate from measurement. Acknowledging a gap supplies no fuel, tyre, driver or service facts.|
|Revalidate|Bind preview to event, generation, entry, role, driver, plan IDs and revisions, observation/visit frontier, progress and request ID. Recheck all on apply. Allow ordinary forward clock movement only within the same qualified decision interval. A crossing, deadline change affecting the preview, new service, second gap, role switch or pending write requires a fresh preview.|
|Apply once|Record an idempotent anchor for future scheduling only. Start from a new qualified observation with explicit DATA GAP retained. Do not mark skipped rows completed, reset measurement, replay prior notifications or shift future deadlines. Advance only on later qualified existing events. Keep detached on failure.|
|Cancel or revert|Before commit discard preview. After commit permit a checked prospective undo to the recorded previous schedule only if no intervening change invalidates it. Append a compensating audit entry. Never erase observations or gap markers. After new evidence require fresh reconciliation. Fail closed on interrupted writes and reconcile by request ID before retry.|

## Examples for approval

* At 14:02 the team is last seen with driver A. At 14:31 driver B is verified and a 14:15 row is overdue. Keep the gap, no invented change time or service. Preview a 14:55 next stop at 14:55. Unknown work stays unresolved. A recovered stint has partial coverage.
* Measured zero at reconnect remains zero. An earlier measured uplift stays measured. A selected MAX, assumed service and a manual Partial remain distinct. Never estimate missing litres, reset report age or infer fresh tyres.
* Switch camera without changing the team. Retain the preview if other guards hold. Switch active driver, restore an older file or advance a revision before Apply. Reject and restage. A duplicate Apply or three callbacks for one later qualified completion advances at most once.
* Reconnect while a visit is unresolved, seek through a stop, or return to Live with conflicting replay evidence. No write. Get the first fresh frame and requalify, preserving the hole. Test power interruption before and after durable commit and replay isolation separately.
* Cancel and compare saved state byte-for-byte. Undo before new evidence restores prospective scheduling only. Undo after a new verified visit is rejected. A terminal plan with no valid future stop must allow a clear end-of-plan state without inventing a stop.

## Owner decisions before implementation

1. Approve the fixed deadlines, explicit present row and earliest future stop convention, including the end-of-plan case. Decide whether any unresolved mandatory work should prohibit apply entirely.
2. Define the operator roles and whether connected observers may attest or only preview. Keep crew authority closed pending #903.
3. Confirm durable audit retention, rollback window and the presentation of partial coverage beside Follow status. Require CORE 025 agreement before enabling writes.

## Separate later requests in order

|Order|Bounded decision and dependency|
|---|---|
|1|Local fuel and burn transaction, explicit confirmation, reserve and protected exits on 09–10. Require movement/revision tests. Keep any shared reserve interface outside local work.|
|2|Local pit edits on 11–13, repair evidence and compound warnings. Require authoritative headroom, phase and component times. No dispatch.|
|3|Shared predictor interface review only. Agree team, horizon and visit keys, class results, merge neighbours and comparison history before a consumer change.|
|4|Drive duty and incident evidence. Resolve box intervals, missing coverage and #931 policy before limits.|
|5|Competitor and WATCH identity, row revalidation and map capability. Coordinate #917. Keep timing separate.|
|6|Manual display preferences and ordinary shortcuts. Agree display scope, durable store and touch priority first. Include independent mode retention and masked routing checks.|
|7|Environment evidence and verified display conversions. Resolve wind, intensity, wetness and solar ownership first.|
|8|Advanced H2H observer timing only with a shared freshness and driver-sector contract. Keep qualified fallback.|
|9|Detached Strategy #929 separately, with no implicit plan replacement or optimisation in recovery.|

Book native qualification independently. If active tests reveal concealed controls, leaking taps, wrong team attribution or false service progression, stop the affected acceptance path and route a bounded defect before relying on it. None of these requests is started.
