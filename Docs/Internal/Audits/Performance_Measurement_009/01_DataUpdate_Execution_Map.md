# TASK 009 — Performance Investigation and Measurement Tooling
## Callback map

Coordinates in LalaLaunch.cs at bc49138 unless qualified. Read top to bottom. F denotes actual callbacks/s, S array slots, N retained rows, C class members, D definitions, A active messages, P selected properties, K history columns. Costs describe visible work, excluding unknown host lookup, logging, scheduling and I/O latency. Count entered, early-returned and completed stages separately.

|Lines and owner|Trigger and inputs → publication or consumer|Scale, allocation and timing boundary|
|---|---|---|
|11904–11984 Engineer, authority and identity|Each callback including stopped. Frame reader, revoke controls on loss, combo keys, marker and cancel pulse expiry|Delegate on live frame, string conversion, params and LINQ. Preserve generation and immediate revoke before returns|
|11985–12027 host|Missing manager/settings returns. Otherwise clear persisted rolling arm once, enforce debug, flush due edits, dark mode, League preview, pending roster reset. Stopped/no data clears live identity and runway|Mostly scalar, preview depends on roster. Pending JSON write can block even stopped|
|12028–12142 session and controls|Live tyre selection, clock, remaining time, IDs, on-track control gates, token changes → profile and message lifecycle|Conversions and string token each tick, logs and resets at edges. Preserve authority and same-type restart|
|12143–12247 Pit, Engineer and Finish|Fresh lane/subject → tracking if enabled in Race, marker capture, pit phases, finish timing, dashboard state and PitLite pace baseline|Scalar plus profile lookup, conditional files and learning. Finish identity can itself refresh fuel at 25497–25502. Separate from later finish capture|
|12248–12328 Rejoin and inputs|Live incident latch, pace/loss, eligibility, lap arrays, debug capture at 12312, CarSA checkpoint eligibility|O(S) filter requests, delegates and conversions. Snapshot before roster publication may see prior outputs. See 03 for synchronous cost|
|12329–12365 Opponents direct and pit debrief|Eligible practice-like, qualifying-like or Race (86–102), excludes Offline Testing. Pit edges, time-to-exit, lap invalidity, flags|64 probes on full build then O(N log N + C log C) sorting plus matching, row objects and lists. Flag fallback reflection. Publish class state first|
|12366–12556 CarSA, RaceFinish, H2H|Current spatial update and caches, session/flag gates, pending finish snapshots, race and track selectors, status, health, pit entry log and exit notification|Slot work, selector and name objects, telemetry paths. 64 slots and 60 checkpoint history positions do not imply 3,840 operations/tick. Preserve crossing order and validity|
|12559–12956 pit learning|Four tyre flags, stall, service state, refuel and exit → learned values and diagnostics|Fixed checks, conditional formatted logs, profile writes and rejection paths. Retain timing and wet/lock policy|
|12957–12981 messages and Engineer|Elapsed ≥250 ms → live cap, traffic or cancel timers, V1 Tick independently, gated Engineer inputs then Publish|Provider plus O(D) dispatch, evaluator work, active ordering up to O(A log A), captures. Disabling traffic still maintains timers|
|12982–13098 Fuel, LapRef and roster|Clutch read outside gate. Elapsed ≥500 ms → fuel, lap reference, changed best, eligible new combo selection, second roster call|Profile search, Dispatcher.Invoke 13052 waits for UI and generation check. Split wait, UI work, save and roster time|
|13100–13238 live, Launch, Shift, session and dash|Live properties, driver-only launch timers and trace, Shift, Race startup or phase switch, ignition arm → dash task|Scalar checks plus trace strings, session summary and resets. Task.Run 13225 changes page then token-checks after 750 ms. Worker time separate|
|13239–13338 Opponents and health|Raw road change → third possible refresh. Fuel/monitor health, brake peak, gated decel capture|Repeat build plus scalar tracking even with pit screen closed. Preserve brake latch and stale recovery|

Poll stopwatches restart once per eligible pass. A stalled callback does not replay missed intervals. For a continuous 10 s synthetic grid starting just after both resets, 30 Hz yields 37/20 polls because 250 ms first passes at tick 8. At 20 and 60 Hz expect 40/20. Neither wall-clock polling nor UTC debug intervals advance in lockstep with replay session time.

### Outside the synchronous path

* AttachCore (7824–34) registers getters. Host demand, dashboard formulas, expression caching and renderer refresh have independent rates. RaceFinish.PlayerClassPosition (8801,10577–99) may resolve live data. League slots (9490–95) can allocate on demand. Attribute explicit getter invocations from snapshots (16303–38) to the callback and exclude them from the external count.
* Loaded EngineerView.xaml.cs 15–30 ticks at 500 ms until unload. OverviewTabView.xaml.cs 83 configures 2 s. Compare closed, open idle and switching tabs. Separate Dispatcher delay from work. Catalogue worker and store ownership are in 03. Do not sum sampled inclusive stacks, UI waits and worker CPU as serial latency.
