# TASK 009 — Performance Investigation and Measurement Tooling
## Paired comparison

Freeze baseline and candidate source, DLL hash, effective settings, input stream, host properties including type/null/exception sequence, clock schedule and reset point. Run identical isolated input twice on baseline first. Reject unexplained baseline drift. Keep timing samples outside semantic traces. Pair by run, session generation, source frame and ordered stage, including missing and repeated events. Compare all outputs, validity flags, pre/post state, event reasons and side effects. Treat unknown as distinct from false or zero. No tolerance for changed selections, timing gates, logging policy, cadence or lost writes.

For deterministic adapters emit one UTF-8 JSON object per event, for example

~~~json
{"frame":42,"stage":"direct","generation":2,"outputs":{"ahead":7,"valid":true},"events":["publish"]}
~~~

Use python3 Tools/Performance009/compare.py before.jsonl after.jsonl on private files. Object key order ignored, sequence and JSON scalar types preserved. Represent nonfinite values by explicit tagged strings. Keep times relative to the controlled epoch. Comparator checks supplied fields only. Check trace completeness and coverage separately. No production trace emitter was added. Host replay requires independent evidence of comparable inputs and manual alignment where exact frames are unavailable. Flag incomplete visibility as UNCERTAIN.

|Case and input sequence|Must match before accepting|Coverage|
|---|---|---|
|Idle → practice 1 → qualifying 20 → Race 8/60 single class and 64 slots multiclass → stopped, same-type restart, seek backwards|Authority generation, blank exports, gate openings, invalidation, lap boundaries, reset order, no unintended learning|D schedules, E replay and connected|
|#948 direct, poll only as additional call, edge only as additional call, both. Entry and exit with raw/lane disagreement, last seen 0.99/1/1.01 s, changed pace/loss, lap crossing|Per-call flags, identities, complete ordered rows, pace ingestion, targets, class leader, checkpoint freshness, H2H race versus physical selectors, debrief, exit notify, predictor throttle, RaceFinish snapshot and final getter values|D order, E. Include #889|
|Missing player/arrays, duplicate index, same number different colour, raw fallback, player pace flag, skipped pace identity, blink at 1.99/2/2.01 s, index reuse, rewind|First retained row, stale status and withdrawal, roster counts and validity, no self-target. Native single → unresolved → multi, League off/CSV/suffix/reload, subgroup rank unavailable, names learned once under existing rules|C identity subset, E #890|
|#949 absent/empty/short estimate and lap arrays, invalid player, sparse surface and pit, disconnected, zero fraction, wrap, stationary, multiple simultaneous threats and different minima|Filter order, accepted indices, distance, TTC, severity, message and incident latch. Compare 200 m gate, 35 m spike, 0.8 s dropout, current demotion behaviour, MsgCx, pit suppression and reset. Shift all fractions together as #939 control|C pre-guard subset and changing-provider negative, B severity pending, E. Reuse accepted Task 008 clocks later. #942 separate|
|#962 missing → late values → getter exception, settings toggle, simultaneous priority conflict, natural expiry, cancellation, cooldown, token change, reset and new plugin instance|TryGet success/type/value, live metadata, exactly-once captured/length/mismatch pulses, stack order, suppression, clear pulses, selected text and priority, no stale plugin references|B partial accessor controls pending, E full engine and dashboards|
|#891 off, enabled without Soft Debug, manual, paused combined, 1/2 Hz, lap mode, simultaneous triggers, group removal/readd, repeated stamps, quotes and newlines, legacy header, fallback then both paths fail|Warning transitions, exact schema and sorted history, NA/0/1 on next manual after automatic, previous-state update and retry schedule. Compare bytes with controlled stamps, otherwise verify stamp order and spacing independently|C CSV subset, B wide pending, E paths|
|#891 identical save requests then final changed value, failed load/reload, locks, backup, concurrent reader, shutdown mid-request|Decision and failure order, complete reopened records, unrelated tracks, last mutation, pending retries, restore path and original bytes on protected failure. Treat known unsafe baseline as recovery blocker|C happy-path JSON only, Task 006 fault fixtures and E|
|Deferred getters, sorting, UI, logs and flags|Equal ordering on tied/invalid rows, all slot fields and invalidations, unavailable flag fallbacks, tab reload and per-reason log sequence. Include closed dashboard and snapshot consumers|E|

No cost gain overrides a mismatch. Retain baseline on unexplained divergence. If a correctness issue needs deliberate change, isolate its tests and approval from performance work.
