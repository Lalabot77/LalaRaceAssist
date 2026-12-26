# ENGINEER 004 — Race Plan Recovery and RESUME FROM NOW

[004A · Checkpoint replacement, preview integrity and latest verification](004A.md) · CORE 026 owns the required authority contract. The panel illustration below records the 004 baseline.

**DRAFT HOLD · Cloud offline · [#900](https://github.com/Lalabot77/LalaRaceAssist/issues/900) · [allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8100334215)**

The native Race Plan panel and event transaction are implemented. **No operational recovery writer is enabled.** Only [the synthetic fixture](../../../Tools/EngineerRecoveryCases.cs) supplies transport authority. No deployment, runtime allocation, production approval or Daytona readiness follows.

[Decision record](#decision-record) · [CORE dependency](#core-dependency) · [Tests and open gates](Verification.md) · [Operator guide](../../Features/Race_Engineer_Guide.md#after-an-absence) · [Layout](Recovery.svg)

![Fictional Race Plan panel with unacknowledged recovery](Recovery.svg)

Hand-authored SVG illustrating [the WPF layout](../../../EngineerView.xaml), reviewed in Inkscape. Fictional local observer, 31 January, after editing the next pit. The manual fuel form also adopts a burn, so this example labels 3.20 MANUAL. The unchecked action is dim. This illustration cannot establish native font metrics, focus, clipping or host behaviour.

## Decision record

* Before this change, Save Original archived a timestamped local input file. Latest read the newest file without event binding. The projected runs, drift, locked position and What If revision lived in memory. Suspend retired the publication and Follow. Detach rebuilt the offline schedule, losing the projected rows. Restart read only schema 1 history and local operations. No displayed row or newest unrelated file can prove the working schedule.
* [EngineerSession](../../../EngineerSession.cs) remains the sole event owner. [EngineerRecovery](../../../EngineerRecovery.cs) adds an optional checkpoint alongside the same measured stints, operations, notes and immutable service decisions. Use the verified live subsession, session, team ID and car number. Confirm player slot, active and local identities, role, simulation clock and coherent indexed progress. A changed active identity is a present observation. Camera selection is irrelevant. A returning operator can be an observer. Simulator authority is unchanged.
* Save the original before ordinary Follow. With authority, capture the original, plan ID, revision, working inputs and typed projected rows whenever Follow starts or changes. Store numeric start, duration, loss and a separate absolute UTC pit entry per nonterminal row. Preserve these through detachment. Stamp qualified progress on existing event saves, interruption and End flush. On abrupt power loss the durable observation can predate the last displayed frame. Never claim the unseen tail. Explicit offline replacement retires the checkpoint. Replanning requires leaving fixed Follow.
* Use the plan's local event start converted once to UTC, anchored at the observed green start. Reject ambiguous or invalid local starts. Add ordered simulation elapsed time. This is schedule UTC, dependent on a correctly aligned start and uninterrupted clock authority. The original pit entry excludes service loss. Count original deadlines in (last, return]. Display a separate DATA GAP row per qualified interruption. Keep the existing interrupted stint partial. Suppress elapsed, endpoint lap count and incident attribution across that hole. Preserve observed samples and team totals. Do not manufacture visits, swaps, duty, tyres, repairs or deliveries.
* Restore matched history only after qualification. Stay detached. Inspect the earliest future working pit at or beyond the last position, or the terminal row. HHmmZ selects the closest event date to the scheduled stop. Reject the 12-hour tie, elapsed times or collisions. Only this deadline is editable. Keep run targets, local planned starts, assignments, service intentions and later deadlines as reference. No #929 calculation. Reach uses the existing selected band and configured reserve. Check the following interval against planned service loss and complete laps from StintFuelMath with the next run's plan reserve, burn and pace. Unknown capacity gives a qualitative warning. No advisory edits the plan.
* Acknowledge unresolved work separately from Service Review. Existing measured, assumed, manually confirmed, partial, unknown and interrupted evidence remains on each visit. Pre-anchor corrections change the decision without advancing the new position. Subsequent qualified exits use [002 service reconciliation](../../../EngineerTrial.cs) once. A pending visit holds timing. Ordinary Follow still requires coverage from the start.

## Transaction and storage

The session lock binds the request to the loaded checkpoint, event, CORE epoch, frame generation, local role, player, driver, plan and operations revisions, observation interval, visit count and deadline. A lap crossing, backwards progress, new evidence, changed deadline interval, outstanding meter or unknown lane clearance invalidates it. The existing indexed observer clearance rule applies. A camera change alone does not. A new edit clears acknowledgement.

1. Inspection and Stay Detached perform no save. Qualified observation saves happen independently. Refuse admission while the ordered writer is busy. Snapshot a new revision, request GUID, actor, epoch, time, progress, visit frontier, row and before/after pit. Invalidate superseded What If trials on publication.
2. On the existing writer, validate the candidate, serialize the event with a recovery checksum, write and flush the same-directory temporary file and compare the primary against its read/write identity. Under the session lock revalidate against current evidence and any queued saves. Replace the primary, retaining the previous backup, then publish. No additional store or timer. File replacement inside the lock needs Windows latency qualification.
3. Before replacement the prior primary wins. After replacement the new audit is authoritative, including on restart before display refresh. A repeated request finds its receipt. Never auto-promote a temporary file or backup. Invalid checksums, schema, chronology or missing primaries with remnants require manual recovery. A checksum protects against accidental damage only. Preserve exclusive store ownership. An externally restored older complete file across a cold restart cannot be distinguished without independent version evidence.
4. Undo appends a compensating revision and returns to detached scheduling only while the same session still holds the original decision interval, before either pit deadline and without intervening evidence. Never remove history or gaps. Restart requires fresh reconciliation. Old schema 1 files remain readable without recovery rights. Older binaries could drop unknown fields on save. Protect all event files before downgrade.

## CORE dependency

[025A](https://github.com/Lalabot77/LalaRaceAssist/blob/d8238d0cef00c5676b26f62a0863b6021b856ab6/Tools/Replay025/README.md) found conflicting Live and Replay signals. [025B](https://github.com/Lalabot77/LalaRaceAssist/blob/d8238d0cef00c5676b26f62a0863b6021b856ab6/Tools/Replay025/Command_025B.md) showed expired tickets returning. [025C](https://github.com/Lalabot77/LalaRaceAssist/blob/cc3d51902b81143b0e607c9f23fa726d25f24353/Tools/Command025/README.md) addresses command epochs under [#1024](https://github.com/Lalabot77/LalaRaceAssist/issues/1024). No common read-only contract for Engineer exists on this chain.

CORE must supply an immutable observation bound to the exact event and frame with transport status presence and mode, conflicts, simulator playback separately, pause, seek, queued restoration, callback presence and monotonic freshness, simulation continuity and a revocable generation. Supply an atomic validation boundary at commit. Withdraw on missing/conflicting or expired evidence, including silence without a getter. Renew with a distinct epoch before a fresh callback can enable a new decision. Cover role, entry and generation transitions, reversed clocks, retained callbacks and first Live after Replay. The nullable synthetic epoch in this candidate demonstrates admission only. Do not connect a command ticket or infer eligibility locally. #932 pause semantics and CORE 018/020/021/022 protections stand.

## Identity and rollback

Verified remote heads and ancestry, in order, all held.

|Candidate|Commit|
|---|---|
|#956|24f3e4afa54f6ecec7eda64531517e2d3df04393|
|#968|46c822d552b8cf98435c49c92ca9419244d6be71|
|#1014 parent and rollback|8ed026227b460c536557825be3195dc8500252b7|
|004 implementation|5b938fe64e715512708ec9861fc36866141c5ac4|
|004 three-process regression|4d12150c8fca0cfa748478256ba14c463b1c3ed7|

Branch `codex/900-engineer-004-recovery` targets `codex/904-race-engineer-003a-review`. Main a0c7a37041b4a420c2621bf3f466c76e8a8524d4 had four unique commits, left separate. Withhold the dependent draft to roll back. No installed DLL changed. Retain 002, 003, 004, all branch evidence and #985 as historical only.
