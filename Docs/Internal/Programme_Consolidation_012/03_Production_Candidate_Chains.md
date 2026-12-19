# CORE TASK 012 — Programme Consolidation

**CORE 015 amendment.** The approved Strategy sequence is #965 → #967 → #971 → #994 → #995 → #996, followed by reconciliation of #972. [Current gates](18_Decisions_015.md) and [Task 018 desktop acceptance](21_Strategy_Desktop_015.md) supplement the frozen stages below. Strategy development is on hold. No further implementation or production merge is authorised.

## Frozen acceptance stages

[Production equivalence](10_Cloud_Closeout_012A.md) keeps A as the precise comparison checkout through #986 and #981. Use the accepted register separately for test tooling. No candidate head changed in CORE 012A.

All revisions are reachable from `origin/codex/core-012-combined-acceptance`. [Full hashes, package SHA-256 and effective file sets](builds.csv). Each B–G product tree matches its original owner head byte for byte outside Docs and Tools. Originals remain open, including root conflicts with shared documentation. Local staging commits preserve both parents and are reachable via the single remote draft. Do not merge #985. A later acceptance needs a fresh review of each original PR and parent.

|Stage|Parent|Candidate|Effective production delta|
|---|---|---|---|
|A|#984|fca4620f|No change since 89502046|
|B|A|2732af46 · STRATEGY #965|LalaLaunch rechecks timed limit, valid remaining and forward clock edge. Unknown or negative time cannot establish likely or expiry. Genuine latched zero survives gaps. Test conflicting limits, rewind, short races and independent flags.|
|C|B|45bf8efa · STRATEGY #967|LalaLaunch tracks overall, class and driver instants separately. First verified driver line latches once. Later cooldown cannot replace it. Check identity reset, delayed lap count and unresolved role.|
|D|C|540997ef · STRATEGY #971|LalaLaunch, SessionSummaryRuntime and SessionSummaryLogger gate on witnessed green, matching context and the first driver line. Reserve a separate trace, avoid duplicate final laps. Preserve the 30-column v2 header and expressions.|
|E|D|cd72c10a · STRATEGY #972|Only LalaLaunch and FuelProjectionMath add private sampling and comparison. Log-only. No new public registration or consumption by fuel guidance, refuelling, windows, pit commands or Engineer.|
|F|A|f7c41c90 · RACE ENGINEER #956|EngineerSession and EngineerDisplay clear stale publication and interrupted points, guard orphan .tmp, reject invalid report pairs and reset dismissal on a distinct visit. Verify recovery without losing valid zero.|
|G|F|81e36549 · RACE ENGINEER #968|Roster/occupant agreement, pace reset, missing lane, incident wording, preview cancellation, class labels, signed and clock formatting. LalaLaunch passes league and H2H evidence to Publish. Keep that change paired with the Engineer archive.|
|H|E + G|e59153aa · CORE #985|Merge E first, G second. LalaLaunch combined without overlap. Only G contributes a package. No new product hunks. Compare H to both parents, never pool their verdicts.|

The index, status and development log carry both histories. F/G retain an extra general Engineer index pointer, consolidated in H. At D, Trace Logging distinguishes the new candidate lifecycle from CORE 010 observations and preserves actual empty path override, append risk, unused embedded writer and pit index semantics. At H, the log inventory preserves both CrossingShadow and RE.Storage recovery. Use [CORE 010 decisions](../Audits/Race_Summaries_010/Decisions.md) alongside D. Do not start a second writer fix. Start proof, matching MANUAL intent, wet PB, nominal versus funded comparison, final valid samples, pending stops, replay write policy, errors and incomplete coverage still require decisions.

## Cross-subsystem review

* Race/session tokens, driver authority, indexed team, active occupant, local user and viewed camera are separate. Check same-type swaps, observer loss and re-entry, clock rewind, invalid rank, caution and back-to-back races. Session Summary consumes timing evidence. Never infer player finish from P1 or substitute a late plan.
* Strategy and Fuel Model retain crossing, distance, burn, service assumptions, requirements and refuelling ownership. PitObservation, pit cycle and service owners distinguish lane interruption, stopped work and a completed cycle. Compare pending fill and final lap independently. The Engineer's plan, rotation, trial and fuel corrections remain local. Distinguish measured zero, reported quantity, estimated balance and unknown. No observer learning, plan selection changes or Engineer dispatch. Verify command gates at both request and transport.
* Profiles own learning. Protect profiles, global settings, markers, presets, messages, Summary files and Engineer journals separately. CarSA owns physical neighbours, Opponents race order. MSGV1 arbitrates its own lanes only. Preserve Monitor, Rejoin, Shift, pit and fuel warnings. No new calculation or automatic cue transfer.
* Keep #929 continuation, #931 thresholds, #932 pause, #938 flags, #939 approach, #942 demotion, #961 initialization and #962 accessor work open. Preserve #915–917 evidence gaps. A stale frame remains unavailable. A measured replay pause needs separate wall-clock evidence.

[Owner PRs and historical sources](01_PR_Integration_Register.md) · [Windows acceptance](05_Consolidated_Verification_Matrix.md)
