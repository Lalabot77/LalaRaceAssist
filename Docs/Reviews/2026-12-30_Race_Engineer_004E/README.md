# ENGINEER 004E — Historical Restoration and Journal Scaling Architecture Review

**OWNER REVIEW · Cloud offline · [#1034 OPEN](https://github.com/Lalabot77/LalaRaceAssist/issues/1034) · 30 December 2026**

|Decision|Classification|Recommendation|
|---|---|---|
|A · Reusing a restored event|Correction required before operational integration|Block continuation when the latest accepted state cannot be proved. Keep restores detached and read-only. Require independent continuity evidence before allowing same-event writes across a cold boundary.|
|B · [Journal scaling](Scaling.md)|Deferred optimisation|Keep full verification for the expected Daytona load. Requalify adverse bursts and shutdown on Windows before Daytona. No compaction.|

[Reproduction, references and qualification gates](Qualification.md) · [004D Windows evidence](https://github.com/Lalabot77/LalaRaceAssist/tree/56fa17f81bae70471367eb96c328165f7fce34de/Docs/Reviews/2026-12-30_Race_Engineer_004D) · [004C writer](https://github.com/Lalabot77/LalaRaceAssist/blob/b46a727b7dac56ca2394896f6eea4d61260d45cc/EngineerStore.cs#L330-L486)

This reviews a held candidate. Race Engineer owns persistence. CORE owns irreversible admission and retains IDs only for the current admission interval. The host has no positive recovery provider in #1040. Ordinary local history can use the same writer without protected authority. No implementation, operational enablement or readiness decision follows from this review.

## A · What failed

The first explicit Apply moved the next planned pit from 0440Z to 0435Z. A complete pre-Apply restore removed that action from both the journal and the checkpoint audit. The second effect was **one more durable schedule change under the same GUID**, this time to 0436Z. There was no automatic replay, double delivery of a ticket, simulator command or second physical pit service.

|Situation|Supported access and evidence|Consequence|
|---|---|---|
|Orderly shutdown and restart|Ordinary. Shutdown can queue a final checkpoint, closes queue admission and waits outside Sync. Cold read rebuilds spent IDs. Protected load still needs authority.|With intact files, immediate and rotated challenges retained 0435Z. A later qualified observation can save a detached Return. Follow stays off.|
|Interrupted replacement|Plausible failure. 004D native cuts left 46 old, 27 absent and 23 installed primaries.|73 blocked. Of 23 installed, six complete and 17 missing only C. Exact installation proof permits only the missing receipt. A torn outcome, orphan or uncertain predecessor blocks. No automatic retry.|
|Automatic backup recovery|No such candidate operation. The backup is checked as predecessor evidence. Read can finish C for an installed pending P or F.|No backup promotion, newest-file choice or reconstruction from a preparation.|
|Selected file restoration|Manual filesystem action outside the [candidate procedure](https://github.com/Lalabot77/LalaRaceAssist/blob/b46a727b7dac56ca2394896f6eea4d61260d45cc/Docs/Features/Race_Engineer_Guide.md#3--application-or-storage-failure).|Tested mismatches and backup-only receipts block. Unmarked legacy pairs get 004C semantic checks. A subset that happens to recreate a fully consistent earlier state has the same limit as a complete restore.|
|Coherent older set|Possible via operator, backup utility or machine image with the writer stopped. Maintainer restoration requires independent verification. No ordinary dashboard restore control.|Same key and absolute path, matching old primary, predecessor, complete earlier chain, consistent audit and no orphan. A fresh reader can accept stale facts. Loss of *all* evidence can also resemble first creation.|
|Deliberate ID reconstruction|Fixture only. No supported UI or ordinary restart supplies an old GUID. The test uses reflection on two readonly fields.|A new, eligible, explicitly acknowledged proposal and available synthetic provider were still needed. An ordinary fresh proposal can also change a stale plan without reusing any ID.|

### Evidence and counterfactuals

[EngineerContext](https://github.com/Lalabot77/LalaRaceAssist/blob/b46a727b7dac56ca2394896f6eea4d61260d45cc/EngineerContext.cs#L118-L154) resolves live/replay, subsession, session, team/solo and entry (team or user ID plus exact car number). Camera, current relief driver and transient generation cannot substitute for durable entry identity. The store binds the key and full path. Restart discards in-memory knowledge. Session time and progress ahead of the restored values satisfy lower bounds without proving continuity.

[004D controller](https://github.com/Lalabot77/LalaRaceAssist/blob/56fa17f81bae70471367eb96c328165f7fce34de/Tools/Engineer004D/campaign.py#L122-L144) and [challenge](https://github.com/Lalabot77/LalaRaceAssist/blob/56fa17f81bae70471367eb96c328165f7fce34de/Tools/Engineer004D/Edges.py#L40-L60) used the original destination. A separate process restarted with synthetic epoch 89 and advanced to Now + 4. It checked detached state and obtained a current 0436Z preview for the same entry. It substituted both RecoveryPreview.Request and its store-issued EngineerOperation.Id, then called RequestRecovery with acknowledgement. IssuedFor requires matching IDs and store. Submitted, audit membership, outstanding work and materiality are checked before queueing. The writer separately checks its spent set before temporary creation. All retained P records spend IDs, including refusals and uncertain outcomes. A matching audit alone grants no permission.

**New Cloud controls** on independent synthetic events used that same challenge. Each row starts after the original Apply. The Return column counts a new checkpoint before the challenged decision. The decision counters exclude it.

|Evidence at restart|0436Z request|Return|New Apply admissions / replacements / C|Pit after test|
|---|---|---:|---|---|
|Intact|Both IDs replaced, acknowledged|1|0 / 0 / 0|0435Z|
|Intact after four rotations|Both replaced, acknowledged|1|0 / 0 / 0|0435Z|
|Complete older set|Request only or proposal only, two controls|1 each|0 / 0 / 0 each|0440Z|
|Complete older set|Both replaced, no acknowledgement|1|0 / 0 / 0|0440Z|
|Complete older set|Fresh issued ID, acknowledged|1|1 / 1 / 1|0436Z|
|Complete older set|Both replaced, acknowledged|1¹|1 / 1 / 1 · **FAIL**|0436Z|

¹ The strict child exits on the original assertion. Its final journal tail showed Return followed by Apply. The completed controls directly counted the Return records. The strict result repeated on Windows and Cloud. The old ID was supplied by the controller. It cannot be recovered from the restored set itself.

**The first risky write is earlier than Apply.** [Loaded, Save and Update](https://github.com/Lalabot77/LalaRaceAssist/blob/b46a727b7dac56ca2394896f6eea4d61260d45cc/EngineerSession.cs#L263-L355) can persist a Return and rotate the backup while detached. [StampObservation](https://github.com/Lalabot77/LalaRaceAssist/blob/b46a727b7dac56ca2394896f6eea4d61260d45cc/EngineerRecovery.cs#L265-L298) records a gap from the restored time. A review dialog only at Apply would arrive too late. For two worlds with identical local bytes, one stopped at that head and one restored to it, every local comparison has the same inputs. Checksums, timestamps, a new epoch, fresh GUIDs or another restored file cannot tell them apart.

### What else can regress

- An earlier history may lack completed stints, substitutions, sealed lane and service observations, measured zero, an interrupted outcome, manual corrections, notes or later DATA GAPs. Never infer service from elapsed time or assign missing laps to the returning driver.
- Confirmed litres, original progress, lap, report time, burn, service intent and reserve can all move backwards together. Working edits remain volatile. An earlier assumption or anchor cannot replace a report. Keep inherited, protected reset and explicit zero distinct.
- An older plan can lose Apply, Undo, retirement, successor and revised working rows. Archived Plans are separate. Preserve each original and its revision, including any newer surviving archive. An archive cannot prove the latest event or fill a gap. Treat any unverified period as unknown, with Follow detached.

## Options for restoration

|Option|Failure coverage and expected benefit|Complexity and burden|Residual risk|
|---|---|---|---|
|A · Current protocol plus documented exclusion|Strong for retained evidence, ordinary restarts and tested partial damage. No new failure points.|Low. Preserve whole sets and escalate.|Silent coherent rollback and new writes on stale history remain possible. Acceptable only for the held offline scope.|
|B · Detached review before writes|Stops rotation for declared restores. Holding every cold continuation also covers undeclared restores until release.|Moderate. Split inspection from mutation, obtain independent evidence, revalidate at release. Slows handover.|A checkbox, crew memory or clean shutdown marker alone cannot establish the latest head. Unknown or missing proof must remain blocked.|
|C · Independent durable event head plus B|Detects regression, forks and missing history within the defined independent failure domain. Allows verified normal restart.|Higher. Independent storage, ordering, enrollment, availability and recovery procedures. Extra durable writes.|Loss, rollback or cloning of both stores defeats proof. A stale witness can strand a valid event. A head detects loss without reconstructing facts.|
|D · Forensic access only, deny same-event continuation|Smallest safe fallback when no independent proof exists. Preserve originals and use external scoring, driver reports and printed rotation.|Low implementation burden, high availability cost. Require a genuinely distinct verified event to resume.|Cannot safely implement automatic first-use after total loss via an empty folder or renamed path. A new namespace alone does not remove the conflict.|

### Minimum credible policy

Adopt **B with D on missing proof**. Keep protected writes disabled until the owner chooses the continuity boundary. If same-event recovery must remain available after restart, use **C with a small independent head**, retaining the full local journal as the ID ledger. No second copy of every ID is needed if the entire witnessed prefix is compulsory and verified. A trusted, current out-of-band receipt can serve the same purpose only if every potentially admitted operation is covered. A periodic export leaves an unwitnessed suffix. Without such a guarantee, deny continuation. A declared-restore-only gate requires explicit owner acceptance of silent rollback and fails the strict threat model.

1. At cold open, event switch, loss of ownership or reported restore, inspect without repairs, edits, Return, ordinary Save, shutdown checkpoint or protected admission until continuity is checked. Preserve evidence privately before repair. Include unmarked and empty sets in the decision. The gate must precede any automatic receipt repair in Read and any authority-independent rotation. Use the existing ordered writer and invalidate stale queued work.
2. For C, require an independently administered single-writer record keyed by canonical event and entry. Restoring the event backup must leave that record intact. Bind the approved destination, enrollment identity, monotonic sequence, preceding head, journal length and chain tip, pending ID and kind, before/backup/after digests, plan lineage, operation revision and outcome. The chain binds subject and acknowledgement. Never bootstrap from absence, a new path or a second station. Require independent proof of first use or reviewed legacy enrollment. Serialize competing owners by conditional advancement from the exact previous head.
3. Verify the previous head and complete local evidence. Flush temporary and P, verify both, then durably witness P **before** irreversible admission. Revalidate the current owner and CORE evidence after the extra wait. One reservation covers the identical prepared snapshot including reserve. Deliver once outside locks and dispose on all paths. An admitted transaction may finish after withdrawal. No additional admission, retries or automatic Follow.
4. Verify installation, flush C and verify locally, then advance the witness to C before reporting durable success or allowing another write. Similarly witness a positive R and preserve its spent ID. F or unresolved P stays fenced. A crash before witness acknowledgement, missing witness, unexpected suffix, fork or ambiguous ordering blocks writes. Only a provable installed pending result may receive its missing C and matching witness completion, with no new effect. Local C ahead of witnessed P needs exact reconciliation. Never roll the witness back to resolve uncertainty.
5. For an actual restore, require explicit review of event, destination, independent latest receipt, confirmed facts, plans and missing coverage. Recheck evidence under ownership after review. Release only a proven matching set, detached, with new live authority and separate material acknowledgement for any recovery action. Otherwise quarantine and retain fallback operations. If both evidence domains can roll back together, no automatic detection claim is defensible. The owner must accept that boundary or require an independent external authority.

This proposal belongs to EngineerStore and EngineerSession, with EngineerRecovery enforcing review and fresh proposal eligibility. No CORE change, new provider, operator control or storage format is approved here.
