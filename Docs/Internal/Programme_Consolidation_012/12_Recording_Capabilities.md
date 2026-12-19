# CORE TASK 012B — Optimised Local Verification Campaign

## Qualify the desktop library before scheduling

**Historical planning matrix.** Use the [CORE 017 inventory](../Replay_Matrix_2026-12-14.md#host-inventory) for current availability, R06 identity, race limits, coverage and retention. Preserve the original scouting grades below.

[Capability matrix](recording_capabilities.csv) covers all 44 [indexed recordings](../Replay_Matrix_2026-12-14.md), a separate owner report and a template for new desktop discoveries. The index sampled at 15 seconds. [December observations](../Overnight_Review_2026-12-14.md) and the [team investigation](../Race_Engineer_Phase_1.md) add historical detail. No desktop files have been examined in this planning task.

* H = historical observation, C = candidate for scouting, O = owner report, ? = unknown, X = unsuitable as primary evidence. **None is a current PASS.** The format column distinguishes historical timed races, scheduled 24 hours (timed24), a 24-hour label (24?) and the owner's configuration (owner24). Confirm active limits independently. No lap-limited recording is yet qualified.
* States describe a whole file. 1–3 with 4 suggests a start, 3 a possible formation sequence, 5 a finish search and 6 cooldown. Check flags, authority and line order directly. Multiple classes suggest potential traffic. Pit road suggests an edge search. A service label only prompts a refuelling check. Long-operation C means the indexed file spans at least an hour, possibly across sessions. Segment means a known venue change. Clock means the Watkins Glen timestamp anomaly. Unknown gaps are never presumed absent.
* Create one private row per verified **segment**. Record metadata, sidecar and recording SHA-256, layout, simulator build, actual car/class/role, session number, unique token, time and lap limits, team flag, roster, index coverage, first/last frame, ordered event offsets, gaps, speed mode, missing signals and usable duration. Keep a private alias for duplicate hashes. For different encodings compare session, role, time span and sampled events before treating two labels as distinct evidence.

With the host stopped, point PowerShell at an approved library folder and new private evidence folder outside Git. First list names, lengths and timestamps. Hash only selected families before opening the host. Match the actual index and companions even if names differ.

~~~powershell
$files = Get-ChildItem -LiteralPath $library -File -Recurse -ErrorAction Stop
$files | Select-Object FullName,Length,LastWriteTimeUtc |
  Export-Csv (Join-Path $private 'inventory.csv') -NoTypeInformation -NoClobber
# Populate $selectedPaths from the matched recording, index and metadata files.
if (-not $selectedPaths) { throw 'No qualified files selected' }
$selectedPaths | ForEach-Object { Get-FileHash -LiteralPath $_ -Algorithm SHA256 -ErrorAction Stop } |
  Export-Csv (Join-Path $private 'file-hashes.csv') -NoTypeInformation -NoClobber
~~~

Scout read-only with an approved local reader or Replay Manager using disposable data. Close external readers before SimHub. Match UI metadata and verify raw SessionNum, SubSessionID, SessionState, SessionTime, flags, remaining clock, lap limit, TeamRacing and roster. Check index monotonicity, resets, gaps around each edge, paused clocks, switched venues and missing arrays. Inspect samples immediately on both sides. Preserve originals. Acceleration is scouting only. Start again on clean data at continuous timestamped 1× for evidence.

## Selection by useful coverage per minute

Use shortest **qualified** coverage for an uncovered question. Rank by the number of still-uncovered event sequences with complete lead-in and aftermath divided by required 1× minutes including reset. Never trade away a required role, format or named control. Do not repeat scouting per build.

|Priority and asset|High-value observations|Boundary|
|---|---|---|
|1 · Zandvoort 20261005_104221, 23:29|Standing sprint, timer sentinel, profile to learned burn, first driver vs P1, cooldown, Summary and solo checks|Observe actual go and lap 12 versus 13. No service proof. 20250908_204522 is a shorter finish scout only. 20261004_194419 offers wet gaps. 20250825_210222 changes venue around 3802.|
|2 · Zandvoort 20261005_101106, 30:45|Practice, qualifying, race transition, prior-state withdrawal and passive messages|Validate order and any service. Keep restart and presses separate.|
|3 · Algarve 20260122_144613, 29:09|Start, weather and compound change around 537, fill, fuel and finish in one short file|No assured cooldown. 20260120_215234, 24:46 is the complementary missing-start wet control.|
|4 · Imola 20260312_203911, 67:42|Longer fuel-only pit cycle, delayed debrief, plan lock, zero and line authority|Verify formation. League off first. League on requires an independent roster and separate run.|
|5 · Daytona 20260117_152731, 44:50 and 20260117_205753, 27:02|Driving to relief, fuel, lane and occupant substitution on the first. Spotter, rank and viewed versus team neighbours on the second.|Same team event at separated times, running state only. An apparent exit at seat loss or position zero needs indexed confirmation. Do not stitch.|
|6 · Daytona 20261209_002845, 81:47|Multiclass P1, service around 915–1010, four tyres, later entry near 2457. Check whether the interval is a complete stint.|State 4 excerpt. No green or finish credit. 20250119_134620 supplies older marker observations near 2359–2410. 20261202_215623 switches from Suzuka to Daytona offline around 4131. Check actual segment before using exit near 4295.|
|Directed discoveries|Prioritise lap-limited grid through cooldown, rolling start, two stops, caution, P1 handoff, lapped finish, missing flags, real role loss and reconnect.|Use shortest eligible match for missing events. F3 20250602_223556 for manual starts, 20260616_133857 for pit approach, 20260228_130755 for shifts. Watkins Glen 20250529_193726 supports sequence only. Restore timestamp mode.|

### Principal individual Daytona trial

First determine whether OWNER-DAYTONA is R06, a longer parent or another session. Verify the reported 86,400 s race setting, individual role, full stint and pit independently. An index label alone grants no credit. If identical, use the already scheduled D/E timelines for matching criteria. If distinct, keep R06 and select the most complete individual file for a **single additional H integration trial** when it closes real gaps. Record extra duration separately. H needs its own run even when an E file matches. Pair G or E only for outstanding controlled comparisons.

Begin at file start or earlier confirmed stint origin with sufficient initialisation. Require a witnessed grid/green or prior service exit, continuous driver and lap coverage to next entry, actual lane, stationary service, fuel rise or confirmed no-fill, exit, out-lap and next crossing. Preserve longer history for confidence and learning. If boundaries are clipped score only the witnessed section. Capture solo entry identity independent of camera, fuel confidence, burn and balance, planned versus actual duration, competitor progression, traffic, local rotation and plan readback, debrief, history, display, profile differences and shutdown. Require two comparable rival stints before judging a stop range.

Observe working set, private bytes, CPU, GC, callback gaps and queues at start, service, hourly and end. Report actual uninterrupted wall time and recorded session span separately. Use a matched debug-off run for profiling if needed. No automatic Engineer replay event write is expected. Confirm real persistence on protected live storage. One individual stint cannot qualify crew changes, spectator authority, network recovery, a complete race or 24 hours of uptime. Keep separate Team, Soak and physical acceptance.
