# TASK 009 — Performance Investigation and Measurement Tooling
## #891 · TH32

Follow the [debug workflow](../../Property_Snapshot_Debug_Workflow.md). LalaLaunch.cs 6301–03,11994–12003,12312,4771,16151–16300. Soft Debug and snapshot enable gate captures. Process changed marker count once, including rolling when combined even if automatic capture is paused. Then evaluate runtime-active combined frequency mode (UTC, clamped 1–2 Hz). Separate per-lap mode needs a new completed lap and crossing. Manual and automatic can both fire. Persisted runtime active state clears on startup. Disabled presses are consumed. Expect one disabled-gate warning until setting off or enabled path rearms it. A failed manual/frequency attempt consumes marker count, automatic timestamps/lap IDs advance after successful writes. Watch retry bursts on failure.

16303–16418,16594–16662 enumerate core registrations, resolve group before invoking selected getters and add 11 external FuelStrategy rows when selected. Preserve FuelStrategy, CarOppH2H including RE, PitPitExit, ShiftAssist, MessageSystem, LeagueClass and RawDebug including Car.Debug and fallback. Keep converted text, null, escaped line breaks, source and order. One-shot PropertySnapshots/PropertySnapshot_* includes SimHubProperty, InternalSource, Value, GroupType and optional ChangedVsPrevious (NA/0/1). Even rolling-only calls allocate an 8,192-capacity builder and format that body. Previous values update after writes. First experiment could skip unused body only when neither output nor summary needs it. Still collect values, update previous dictionary at the same point and propagate errors.

16419–16593,16663–16722. PropertySnapshot_Rolling.csv is a wide, ordinal-sorted union by property with capture stamps as columns. Read all lines, parse quotes, pad gaps for absent/new rows, append stamp and serialize escaped CSV. Wrong first header including legacy SnapshotUtc causes logged schema reset. No age/size eviction found. Existing history can persist across runs. The append helper at 16451 is not the active writer. File.WriteAllText truncates and rewrites synchronously without visible writer lock, staged replacement or history backup. Readers may contend. Primary exception retries the fallback location against its own history, warns on success, outer handlers warn on failure. Roots may coincide. Partial writes can lose prior contents. Do not infer rollback or combine histories silently.

For fixed P and K from empty, each extension handles O(PK + P log P) work and O(PK) transient cells plus input lines, dictionary, lists, strings and builder. Cumulative value cells P×K×(K+1)/2. At P=500 for one hour, 1 Hz gives 3,240,900,000 cells and 2 Hz gives 12,961,800,000, assuming every interval succeeds. Actual size depends on escaped values and evolving union. Measure fresh versus aged tables separately.

|Option|Effect|Decision|
|---|---|---|
|Skip unused one-shot body|Avoid four field conversions/appends per row plus header and optional comparison when unused. Wide cost remains|Conditional parity trial|
|Reuse serialized row prefixes|Potentially fewer parses, same rewrite bytes|Defer. Must detect external edits, path switches, malformed files and schema changes|
|Bound last K columns|Linear cumulative cost after cap|Approval for eviction, rollover and support retrieval|
|Append samples then pivot|Linear foreground bytes|Approval for format, visibility, recovery and tooling|
|Batch or defer writes|Fewer rewrites or less callback waiting|Approval for lag, ordering, queue limits, overflow, shutdown drain and crash window|

## TH17 · write attribution

Use [Task 006](../Persistence_Startup_006/01_Persistence.md) for fault cases. All references below are at bc49138.

|Store and site|Path and measurement|
|---|---|
|ProfilesManagerViewModel.cs 1951–2119, LalaLaunch.cs 6176,13957,9858|Seed, manual, learned rate/gear and shutdown can serialize the full v2 collection synchronously. Direct write catches failures. No byte comparison. Count size and unchanged hashes by reason, including locked tracks|
|LalaLaunch.cs 9862–9949,19279–19318,12003,9853–58|Settings initialization/migration and ordinary actions normalize and write directly. Custom edits due after 500 ms, flushed on callback or forced at End. Reentrancy skip differs from completion. A thrown save can block following profile save|
|PitEngine.cs 916–941,990–1114,1356–1493|Track marker seed/migration, reset/lock, length unlock and edge capture can rewrite dictionary on caller. No assumed shutdown retry. Count track count, bytes, capture reason, locks and reload failure|
|NativeClassNameCatalogue.cs 176–221,283–360,438–530,551–586|Learning under Gate queues ThreadPool work. Measure queue delay, pending/retry state, reread/merge, temp serialization, existing-file replacement with .bak or first creation and contention. Preserve malformed-file barrier and external edits. No evidence backups are unnecessary. Keep ID 100 diagnostics until GTE review|
|SessionSummaryRuntime.cs 212,295 and SessionSummaryLogger.cs 49–117|Synchronous append per eligible lap and summary emission. Count rows, headers, failures and finalization separately. Do not count unused helper declarations as writes|
|LalaLaunch.cs 14109,14285,15033,15454,27928–28112,9846|Shift debug append, buffered car probe flush, CarSA export creation, launch StreamWriter header flush, samples, final append and closure. Attribute bytes and stalls by gate, include discard and shutdown|

No evidence here of actual unchanged repeated writes, excessive backups or measured lock waits. On synthetic stores record request → guard/skip → serialize → open/write/replace → return/error → reopened hash and parsed values. Count equal-content completions separately from file changes. Correlate profiler and file events with same-clock reason markers. Missing reason data stays unknown. Test reader open, failed load, denied staging, replace failure and last mutation during shutdown only in disposable fixtures. Retain locks, atomicity where present, recovery barriers, schema, backups and last authorized state. Resolve #940/#941/#945 first.

### Diagnostic control

[December review lines 164–168](../../Overnight_Review_2026-12-14.md#performance-and-diagnostics) recorded 3,688 reset messages, 2,388 validation failures, 452 live-cap and 213 snapshot-gate warnings in mixed use. Earlier 36 persist requests and 21 decisions cannot establish writes. LalaLaunch.cs 25448–25540 calls reset on sustained non-race streak ≥3, log gated by state (also 10354–87). FuelCalcs.cs 3195–3210 logs changed nonblank validation and 2493–2512 logs cap source/availability changes or elapsed >8 s. Compare transition, stopped, invalid-plan, replay restart and equal-duration stable controls. Count reasons/min, requests, actual state deltas, messages, CPU stacks, completed writes, changed files and shutdown outcomes independently. Coordinate finish work #886. Do not suppress actionable failures.
