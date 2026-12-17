# Cost of a telemetry update

Source coordinates use LalaLaunch.cs unless named otherwise. These are static call paths and deterministic work counts. No SimHub CPU, frame-rate or GC samples were collected.

## What runs when

|Gate|Work and evidence|Cost boundary|
|---|---|---|
|Callback entry 11904–12026|Engineer frame read, authority observation, conditional revoke, combo discovery, debug and debounce, dark mode, League preview, then offline return|The callback can do work without a live frame. Instrument before and after the return. Preserve immediate control revocation.|
|Connected tick 12028–12334|Selected tyres, session clock, token, pit observation and service, Rejoin, loss, snapshot gate, arrays, checkpoint eligibility and Opponents|Two identity strings produce a token each tick. FirstNonEmpty at 11932 uses params and LINQ. Compare this cost with actual provider calls before replacing it.|
|Traffic and timing 12334–12567|CarSA, telemetry caches, transmit state, H2H, flag reads, tyre and pit edges|Keep ordering around direct checkpoints, crossings, threat and pit edges. CarSA has 64 car indices and 60 mini-sector checkpoints, not a 3,840-element scan on every callback.|
|Elapsed ≥250 ms 12957–12979|Live max fuel, enabled traffic update or MsgCx maintenance, Message V1, conditional Engineer inputs and publication|At most roughly 4 Hz under regular callbacks. Disabled traffic still has timers to maintain.|
|Elapsed ≥500 ms 12996–13098|Fuel and lap context, conditional best and combo handling, synchronous UI work on change, Opponents refresh|Roughly 2 Hz maximum. Both stopwatches restart, missed ticks do not imply catch-up calls.|
|Later tick 13100–13338|Live properties, gated Launch and tracing, Shift, session edges, auto dash, pit change refresh, health, decel|Brake peak state is updated even when pit capture is off. Check other peak consumers before gating.|
|External demand 7824–7834, 16303–16338|Core delegates invoked by SimHub and selected debug snapshots|Getter invocation rates are host-dependent. Snapshot enumerates all core entries before group filtering.|

DataUpdate occupies the source interval 11904–13338. Four literal paths occur twice directly in that span (SessionTimeRemain, CarIdxOnPitRoad, PlayerCarInPitStall and IsReplay). This excludes wrapper calls and does not establish co-execution. Stall is read at 12189 and 12567. SessionTime at 12039 is also fetched via 12309/13981. CarIdxLap appears in orchestrator, Opponents and telemetry caches (16909–16913). Preserve different missing defaults and acquisition order. Count nulls, failed conversions and actual equal samples before reusing a local. Do not retain provider arrays across ticks.

## TH09 and TH24 · Opponents

The direct call at 12329 precedes pit debrief and CarSA update. The 500 ms call at 13097 follows fuel refresh. A road edge at 13239–44 can call the same helper again. The latter two combine raw road and lane flags (21239–46). The first supplies inLane. A coincident tick can enter Update three times. This is an upper bound, not three identical snapshots. Opponents.cs 94–150 returns early for ineligible sessions, withdraws invalid state and builds the race model on success. Its one-second off-road prediction throttle at 2119–48 occurs **after** roster work.

On a full probe path (1086–1118), three scalar reads, seven arrays and 64 DriversNN.CarIdx probes precede or accompany per-row work. Each candidate creates a padded path. Skipped identity and row construction both read CarNumber and CarClassColor (1231–41 and 1292–1302), plus optional raw-number fallback. At N retained normal rows this exposes 2N repeated lookups per build, 120 for 60, up to 360 for three such builds. This excludes additional pace-car metadata. Preserve anomaly handling, first valid index, changed identities and same-number rivals.

The model sorts valid progress and same-class progress separately by lap, distance and index (1501–23). Three list materializations on the populated path, plus ordering buffers, give O(N log N + C log C) sorting for C class members. The membership predicate has its own cost. Filtering an already ordered list might preserve ties, but measure after row-read work and prove invalid-row parity. CarSA and Opponents target sets are intentionally different.

TH24 is a maintenance win only. Both invalid-loss branches try the public getter backed by the same function. The finite nonnegative return at 23655 precludes that path. Do not substitute a new zero fallback.

## TH27, TH25 and TH17 · measurable local changes

* RejoinAssistEngine.cs 341–358 checks surface and pit inside the loop. For S slots with the player present, requests range from S−1 to 2(S−1) depending on surface rejection. At 20/60/64 in-world slots this gives 38/118/126 calls versus two captured references. Slot count follows array lengths, not visible entrants. Verify stable buffers and unchanged filters first. Keep per-tick detection.
* Six League getters for each of five ahead and five behind slots can invoke the resolver 60 times per complete read. LeagueClassResolver.cs 370–408 uses dictionary lookup then definition search or suffix rules and creates result objects. Compare League disabled, CSV hit and suffix miss. Reuse requires invalidation on slot identity, CSV reload, enabled definitions, rules, settings and overrides.
* Direct session flag lookup at 12334 falls back to reflected property then field at 21588–21690. Probe captures can read more at 14444–47 and 15528–30. Track which path runs. Cache member metadata by actual type only if measured. Never cache unknown values or assume the first raw type persists.
* Time the 13052 dispatcher wait separately from the work it runs. Full-collection JSON writes (ProfilesManagerViewModel.cs 2099–2119) can occur from learning as well as UI. Count requested, skipped, completed and failed writes by cause. Preserve authoritative locks and the last pending change. Include NativeClassNameCatalogue worker contention, trace writes and shift audio lock waits. Review logs by transition under #891 before suppressing any.

## TH32 · debug capture scaling

A selected capture creates a list, a dictionary, one tuple per included getter, converted strings and optional external rows. The one-shot CSV builder runs even for rolling-only calls (16349–99). The active wide writer reads every line, splits every prior field, extends lists, rebuilds a string and replaces the file (16507–66). For a fixed P rows and K samples from empty, value cells serialized are P×K×(K+1)/2. Memory per capture grows with PK. This is active only under debug and capture gates. Frequency mode caps at 2 Hz, with manual and lap triggers separate.

|Captures|Final cells at P=500|Cumulative cells written|
|---:|---:|---:|
|60|30,000|915,000|
|600|300,000|90,150,000|
|1,200|600,000|360,300,000|
|7,200|3,600,000|12,961,800,000|

These are arithmetic controls excluding headers, variable string sizes, retries and schema resets. First skip unused formatting while retaining changed-state tracking. Agree history retention and crash recovery before changing the wide format or buffering. Test quotes, embedded separators, group changes, reset, manual plus automatic triggers and alternate directory failures.

## Matched Windows experiment

Use the same Release DLL identity, host, renderer, warmed replay and continuous 1× segment for three runs per condition. Compare idle, 1/20/60-car synthetic input, real multiclass, pit edge coinciding with poll, and reconnect. Separate dashboard off/on, snapshot off/narrow/all, fresh versus aged CSV. Collect invocation and provider counts, per-stage median/p95/p99/max wall time, allocated bytes, Gen0 collections, UI wait, file bytes, worker backlog and logs per minute. Use a profiler or bounded aggregated counters in a separately authorised build. No per-car logging. Require paired target, validity, slot continuity, timing and exported-value parity before accepting any improvement. No proposed polling slowdown.

## Callback and action controls

TH36 (#962). Messaging/MessageEngine.cs 57–81 constructs a provider every poll, evaluates definitions, expires entries and selects the display. SignalProvider.cs 18–99 rebuilds 26 entries from two stable references. At four polls per second that is four dictionaries and 104 insertions per second, excluding delegate allocations and active sorting at MessageEngine.cs 219–221. Measure disabled traffic, no messages and many active alerts. Cache only the provider if justified. TrackMarkers.Pulse getters consume state, so memoizing results would change semantics.

TH37 (#903). PitCommandEngine.cs 508–542 requests 12+40+12 ms of sleeps on the successful chat path. Stateful confirmation with known prior state requests another 180 ms (59, 211–234). Other paths return earlier. Identify the thread of each actual call. This is a synchronous wait on the caller, not a measured DataUpdate stall. Test revocation between stages with a fake transport. Preserve DriverAuthority checks, focus, acknowledgement and ordering.

### Isolated scaling control

wide_cost.py used Python 3.12.14 csv.reader and csv.writer in memory, 500 synthetic rows of 1.25, one warm-up and seven measured extensions of the same table per size. Median elapsed for 10, 100 and 1,000 existing columns was 0.74, 5.96 and 67.88 ms respectively (29,926 / 255,196 / 2,508,796 ASCII bytes). Each extension preserved all prior cells. This demonstrates the growth of reparsing and rendering a wide table in this Python experiment only. It omits .NET parsing, getter work and disk access and cannot predict plugin latency.
