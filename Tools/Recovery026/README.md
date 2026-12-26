# CORE 026A — Offline Recovery Authority Contract Fixture

**Accepted offline · Cloud · Evidence only · [#881](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8101473995)**

The [canonical contract](../../Docs/Subsystems/Recovery_Authority.md) records the subsequent owner decision approving irreversible admission. The original report below preserves the experimental question and limits at the time of 026A.

**Keep operational recovery disabled.** The fixture qualifies exact observations, irreversible expiry and revocation **before the writer wins admission**. It also demonstrates why a final boolean check cannot protect a later file operation. The stronger promise that a withdrawal can cancel any operation until the instant the filesystem replaces the file remains unqualified.

- [Original CORE 026 report and complete 13-case matrix](Contract.md) preserved verbatim, including its original design-only status and pre-004A evidence. [Design checkpoint](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8101376993).
- [ENGINEER 004A findings](https://github.com/Lalabot77/LalaRaceAssist/blob/7145d3e11ecff49ad847b064c2023405f91d0a43/Docs/Reviews/2026-12-26_Race_Engineer_004/004A.md) on #1026, [#900](https://github.com/Lalabot77/LalaRaceAssist/issues/900#issuecomment-8101440505). Current offline pin `7145d3e11ecff49ad847b064c2023405f91d0a43`, after the original `c9268ce1`. No branch combination.
- Baseline and rollback parent `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`. Withhold the draft to roll back. No plugin, project, runtime setting or installation change.

## Reproduce offline

Use Python 3.12, Git with `--no-lazy-fetch`, .NET SDK 8.0.428 and its .NET 8 reference pack and Newtonsoft.Json. Provision the exact Git object before disconnecting. The command below checks it without fetching.

```sh
git --no-lazy-fetch cat-file -e 7145d3e11ecff49ad847b064c2023405f91d0a43^{commit}
python3 -B Tools/Recovery026/test.py
```

If absent, fetch `refs/pull/1026/head` from origin before running and verify the pin again. No external NuGet packages, private recordings, simulator, transport control or Development Tools are required. The runner executes trusted source at the fixed pin in a new temporary directory. It never changes a checkout. Use a locally initialized SDK and a writable temporary directory. Run without Python optimization so the pinned assertions remain active.

[Runner](test.py) first executes the pinned Engineer Cloud suite unchanged, including independent restart processes and dashboard binding checks. A separate save process creates a disposable trusted event for each set of trials. Only then does the runner modify disposable C# copies at unique source anchors. Compilation uses C# 7.3. The instrumentation replaces the frame age clock, binds preview and load stamps, checks store provenance, exposes writer barriers, rechecks file identity, wraps the candidate commit sites and suppresses attachment on post-commit loss. Blocking those copies is a fixture result. No such provider is installed in #1026.

## What changed in the proposed contract

### ReadFor

[Authority](Authority.cs.txt) accepts independent synthetic evidence at the existing frame boundary. It does not query or drive a host. The test input supplies source quality, a manager identity, normalized and DataCore modes, status presence, explicit transition flags and continuity. Unknown, fault, Record, contradictory evidence and any replay indication veto the team recovery stamp. Host Live with no usable frame grants nothing. Simulator playback, explicit pause, seek and host restoration must each be known clear. The test assumes those inputs are available. It does not establish a production source or infer clearance from silence.

A callback begins before collection and invalidates access to the prior result. Only its matching completion can publish. The immutable copy distinguishes callback sequence, callback tick, last advancement tick, represented event generation and recovery interval. A reused frame, an equal copy, an old completion or a frame from another subject cannot stand in for the latest observation. Reads never renew time. Both age limits are strictly below 2,000 ms. Inspect the outgoing deadlines before overwriting either clock, including after silence without a getter. A duplicate simulation timestamp does not advance freshness. A clock regression ends the provider.

**Bind the interval by identity, not just a positive epoch number.** Retain the originating stamp from preview through acknowledgement and commit. A new provider can reuse numeric epoch 1. The original stamp must still fail. Compare current evidence against the exact latest frame. Same-subject forward motion inside the interval can retain the original stamp. The first coherent return seeds only. A second advancing frame can issue a new stamp. Publication and permission remain separate. A camera change alone cannot rebind a team car.

The weak table in this test detects hand-fed duplicate objects. Prefer a producer-assigned sequence on an immutable frame for any production implementation. The existing context owns identity. The host must prove observation coherence and discontinuities. The fixture's explicit continuity input cannot discover an unreported forward seek, replay swap or queued restoration.

### Engineer decisions and file provenance

[Writer interleavings](Writer.cs.txt) and [checkpoint cases](Checkpoint.cs.txt) exercise actual 004A session methods, serializer and temporary event store. The real candidate's local checks continue to own plan revisions, service, visit, lane, meter, progress, role, UTC interval and advice. A current CORE stamp is only a prerequisite. A verified observer can acknowledge an unresolved gap without certifying service. No command ticket participates.

1. Check the live namespace before opening a store, including events with no checkpoint. Keep replay transient. A superseded load cannot become current when the same event returns. A stale load is held in this experiment. Production must discard it and initiate a separately bound read. Never promote transient observations.
2. Preserve 004A's explicit successor rule. The predecessor must be durably retired before a fresh ID with higher revision can replace it. A failed retirement remains local. A cold process can only know the last durable primary. Preserve the existing advice comparison at acknowledgement, admission and final validation for both Apply and Undo.
3. Bind the queued operation to the original interval, store, save version and decision revision. Perform preparation, flush and disk comparison on the worker. An expected primary that disappeared must not fall back to creation. Recheck original stamp and local conditions at the last boundary. An earlier receipt answers a duplicate without another mutation. A rejected write may leave a temporary file. Do not promote it.
4. Preserve historical observations and DATA GAP independently of operational activation. The fixture vetoes stale whole snapshots. Production must separate draining already sealed historical facts from new authority-dependent changes. A denied snapshot is not proof that the historical tail reached disk. Never synthesize visits, fuel, service or gaps from a renewed stamp.

### TryEnterCommit and lock order

[Ordering experiment](Ordering.cs.txt) uses an independent thread to probe the candidate lock and events to park a real temporary-file writer. No sleeps determine an outcome. Ten-second waits only detect lack of progress.

|Ordered experiment|Result|
|---|---|
|Extra guard off, revoke immediately after the candidate's last local check|Ordinary save, Apply and Undo each replaced the primary. The earlier check alone leaves a race. This was injected offline.|
|Revoke during temporary-file write, after flush, at final validation or expire at exactly 2,000 ms|Guarded paths preserve the prior primary and backup with no added receipt. Depending on timing, the existing local check can reject first.|
|Replace first, withdraw before publication|One durable change. The fixture publishes no active Follow after loss. Reconcile by request ID on restart.|
|004A Apply enters replacement|A second thread cannot enter EngineerSession.Sync. The candidate holds the same lock used in Update through the filesystem call. No latency bound was measured.|
|Separate writer parked before reservation|Telemetry withdraws and reads current evidence while the writer is parked. Reservation fails. Original bytes survive.|
|Separate writer parked after reservation, before physical replacement|Telemetry can still withdraw. The primary is unchanged while parked. Once released, the admitted writer replaces it. No later request can inherit the revoked interval.|

**Decision needed before enabling writes.** Adopt the start of the irreversible operation as the authorization point only if this last outcome is acceptable. The prototype serializes admission and revocation under one short monitor. A scoped reservation excludes another writer until disposed. It holds no monitor during I/O. Withdrawal before admission wins. Withdrawal afterward immediately closes new access and prevents operational attachment, but cannot recall an admitted write. If cancellation up to physical replacement is mandatory, keep the path disabled. This fixture does not satisfy that stronger guarantee.

The instrumented candidate remains a **contention control**. Adding a CORE monitor around File.Replace would extend blocking into telemetry. The separate ordering experiment proves progress for the isolated reservation, not a completed refactor of EngineerSession. For integration, serialize the existing writer, prepare outside locks, briefly acquire Engineer Sync then CORE for final validation and reservation, release both before the immediate filesystem operation, and re-enter Sync to reconcile the receipt against the current session and pending changes. Never call Engineer from inside CORE. Never take the driver lock, call the SDK, wait on the writer or dispatch UI work under these locks. Keep new changes ordered behind the reservation and test the state merge before enabling anything. No internal lock protects against an external file swap after the identity comparison. Exclusive storage ownership remains required.

## Verification against the accepted matrix

|Case|Offline evidence and bounds|
|---|---|
|01–03|[Sources](Cases.cs.txt) covers no frame, retained Replay, incomplete entry, conflicting modes, null/fault/unknown inputs, simulator playback, pause, seek and restoration. Host timelines remain observations from CORE 026.|
|04–05|Both age clocks at 1,999 / 2,000 / 2,001 / 60,000 ms with and without intermediate reads. Frozen callbacks, advancing return, clock regression, 0.5 / 2 / 5 s boundaries. Separate fuel controls retain their own thresholds.|
|06–07|Exact frame, overlapping callbacks, resolver ambiguity and generation, provider change, A→B→A, indexed observer clearance, stale restore, short suspension, sample-only and full projection. The projection fixture excludes the live Opponents adapter.|
|08|Initiation at 1,940 ms and +125 ms simulation return. Old stamp denied at 2,004 ms after refresh at 2,001. Independent 025B/C sender controls below.|
|09–10|Admission, preparation, post-flush, final and post-replace injections. Ordinary saves, replacement, Apply, Undo, concurrent save, superseded advice and both reservation orders. The candidate still holds Sync across some I/O.|
|11|Missing or changed primary after preparation, protected predecessor, failed writes, temporary remnants, duplicate receipts and separate process returns. No hard kill, power-loss, native filesystem or external rollback guarantee.|
|12|Pinned Daytona, partial service, pre-anchor correction and later qualified visits. Added detached returns, distinct outages, observer and driver decisions, fixed subsequent deadline and compensating Undo. No connected service evidence.|
|13|Independent controls below. No combined production assembly, installer, native sender or live profile writes.|

### Four verification levels

1. **Compilation** · Linux Cloud, SDK 8.0.428, .NET 8.0.34, C# 7.3. Isolated Release build passed with zero warnings and errors on the instrumented build. Full Visual Studio MSBuild Release / Any CPU .NET Framework 4.8 was not run. No production executable changed.
2. **Automated logic** · Three consecutive complete runs each reported 850 fixture checks including 564 authority checks. Counts include repeated setup, positive controls and deliberately reproduced exposures. The pinned suite separately reported 881 Engineer checks, 61 checks across ten process phases, 64 CarSA and 29 Messaging characterizations. Two repeated seed checks are excluded.
3. **Static and isolated integration** · 492 Engineer property references and 20 actions checked. Source anchors, project separation, change scope and link targets reviewed. Property Snapshot list reviewed: yes, RE.* remains in CarOppH2H. No exports, settings, log, dashboard, user workflow or release-note changes.
4. **Manual SimHub** · Not performed. No allocation, deployment, replay or connected activity. Production independence from Development Tools confirmed by unchanged sources and project inputs only.

### Separate controls run for this review

- Main `a0c7a370` · Snapshot synthetic campaign extraction 19. CORE 020 / 021 / 022 reported 80, 31 and 12 sealed v2 rows. The three fuel runners used temporary Linux compiler and host substitutions with SDK Roslyn and .NET 8 reference assemblies. No private inputs or 021 historical comparison.
- [#1023](https://github.com/Lalabot77/LalaRaceAssist/tree/d8238d0cef00c5676b26f62a0863b6021b856ab6/Tools/Replay025) · 025A across nine pinned sources, 1,993 checks and 24 independently parsed rows including #995/#996. CS1701 for SDK Newtonsoft.Json. 025B 121 main and 140 MAX checks. These reproduce known failures, including false Live and expired command reuse.
- [#1025](https://github.com/Lalabot77/LalaRaceAssist/tree/cc3d51902b81143b0e607c9f23fa726d25f24353/Tools/Command025) · 025C 219 standalone and 241 temporary #1020 overlay checks. The pinned MAX fixture also passed 293 checks against the same source composition. Preserve corrected selectors, committed AUTO source, per-stage command revocation and explicit one-way MAX-only exclusivity. [025D Windows evidence](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8101390709) belongs to those revisions only. No connected acceptance.

## Smallest subsequent scope

**Proposed CORE 026B** · Add only a passive, internal, default-denied evidence publication at the existing production callback and context boundary plus the isolated read/expiry tests. Bind each resolved frame once. Preserve unknowns and instrument source availability for separately authorized verification. No command, storage or Engineer consumer connection. No independent workstream number consumed.

Before any subsequent Engineer activation, qualify the manager/status API and callback ordering, explicit clear semantics for pause, seek and restoration, first usable connected return, physical observer and relief evidence, and real store latency. Resolve the reservation decision above. Then adapt the existing 004A writer and load path separately, including ordinary saves, predecessor replacement, Apply, Undo, shutdown and post-write reconciliation, and retest on the actual integrated revision. Preserve #899, #900, #902, #903, #904, #915, #919, #932, #992 and #1024 gates. No automatic Follow, replay promotion, new service owner or Development Tools dependency.
