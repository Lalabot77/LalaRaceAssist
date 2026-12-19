# Strategy Task 018 · desktop acceptance card

[Programme register](17_Acceptance_015.md) · [Desktop queue, step 6](18_Decisions_015.md#desktop-only-verification-campaign) · [Task 018 evidence](https://github.com/Lalabot77/LalaRaceAssist/blob/bad0466c2c3c62b424f5d33c572880bd31a9b7dd/Docs/Reviews/2026-12-18_Pit_Integrity_018/README.md) · [Original acceptance instructions](https://github.com/Lalabot77/LalaRaceAssist/blob/bad0466c2c3c62b424f5d33c572880bd31a9b7dd/Docs/Reviews/2026-12-18_Pit_Integrity_018/Acceptance.md)

**Strategy development is on HOLD.** Tasks 017 and 018 are development complete. No further Strategy implementation or production merge is authorised. This card schedules missing evidence for a future authorised desktop session. All Task 018 Windows and connected checks below remain **NOT RUN**. The installed comparison with a reconciled #972 is **BLOCKED**.

## What must be proven separately

|Candidate|Preserved isolated evidence|Desktop acceptance test|
|---|---|---|
|[#994](https://github.com/Lalabot77/LalaRaceAssist/pull/994) · `f2f1b38`|36 corrected cases and six producer controls. The wrap case still wrote 509.12 s once.|For each eligible measured cycle observe one publication and one take. Check changing lap times, direct and DTL sources, stable pending values, superseding entries, reset and competing consumers. Preserve phase and warning behaviour.|
|[#995](https://github.com/Lalabot77/LalaRaceAssist/pull/995) · `84d7a84`|36 cases, 11 continuity controls, eight timing checks and fresh same-lap recovery. The wrap case generated no request.|Require interruption handling before the first false exit or flush. Confirm no debrief, publication, take, persistence request, adoption or blocked metadata for an interrupted visit. Verify both lock states and recovery. #994 alone cannot protect persistence.|
|[#996](https://github.com/Lalabot77/LalaRaceAssist/pull/996) · `bad0466`|Revised code `1e34ba1` passed 62 box-visit cases and strict producer checks. Host phase detection was simulated.|Independently count witnessed completed box visits in an eligible race. Match each trace sample and the final Summary to physical departures. Evaluate a genuine visit even when there is no measurable lap pair.|

**Counting rule.** A witnessed continuous lane entry and `InBox` must precede departure. Count once on `LeavingBox` with an explicitly clear stall flag, or use continuous lane exit if box departure was unconfirmed. A missing stall flag alone is insufficient. Count confirmed empty, cancelled-order, penalty-only and unknown-work visits. Services, requests, learning eligibility, profile locks, persistence and lap timing validity cannot determine the count. A drive-through, transit, missed box alone, unsupported phase, disputed visit, open stall at finish or cooldown visit counts zero. Retain driver authority, continuity, witnessed green and finish requirements.

## Regression and protection before playback

The earlier 56-case service matrix and the current 62-case matrix share 56 inputs. Ten shared stop totals changed from zero to one. The eleventh discrepancy reported against the earlier code comes from one of six added controls, `boxBeforeFlag`. Its final count is one even though the last trace sample still reads zero. Preserve that distinction when comparing the two files.

1. After host approval, qualify each reviewed layer separately on the desktop. Check clean parent and tip, post-build actions, isolation and backups before Visual Studio MSBuild Release / Any CPU, .NET Framework 4.8 and C# 7.3. Run Driver `-Suite all`, Strategy, Engineer, EngineerDashboard and EngineerView. Verify both Profiles tooltips and Strategy help. Record warnings, skips, package and final post-runner DLL hashes, installed hash and actual load.
2. Use the [pinned regression sequence](18_Decisions_015.md#task-018-handoff-and-regression-register) with the reviewed runner. Preserve the 36 historical #991 cases and expected strict failures, separate A/B comparisons, 56 historical service cases and 62 current box cases. Check source controls and the Summary profile with the recorded known failures. Keep missing fixtures explicit. Do not substitute isolated source counts for installed evidence.
3. Use the combined #996 candidate for measured replay. Reuse valid results at their exact identity and scope. If a difference needs attribution, repeat only that gate on the relevant parent. Use [protected replay handling](../SimHub_Replay_Testing.md) and [private child records](13_Evidence_Collection.md). No simulator commands. No historical profile or CSV repair.

## Continuous desktop runs

Start each at frame zero on recorded timestamps at 1×. Preserve genuine green, all pit phases, first driver line, cooldown and first EOF for eligible races. No seek, pause or acceleration. The first three runs total **7,220 s (2 h 00 min 20 s)** before setup, R06 and directed work.

|Original reference|Expected result on the new identity|
|---|---|
|R03 Imola · `20260312_203911` · 4,062 s|35 laps, lap 23 fuel-only visit, about 44 L. One confirmed departure and one stop, previously 11.|
|R04 Algarve · `20260122_144613` · 1,749 s|12 laps, dry to wet, about 27 L and four tyres. One confirmed departure and one stop, previously eight.|
|R01 Zandvoort · `20261005_104221` · 1,409 s|12 laps, zero visits, publications, requests or debriefs. Flat zero trace and zero stops.|
|R06 Daytona solo · `20261209_002845` · 4,907 s|Preserve two genuine visits, first fuel plus tyres and second fuel only. No eligible complete Summary from the mid-race start. Isolate the third open visit at automatic wrap as a separate #992 boundary test.|

For R03 and R04 require one debrief, one eligible publication and take, at most one request and no later increase on ordinary laps. Compare against independent lane, stall and completed-lap observations.

**R06 protection.** Compare locked and unlocked disposable seeds immediately before the first clock regression, after wrap and after reload. No phantom box completion, first invalid write or repeat. A valid locked sample may record rejection metadata. An interrupted sample must leave that metadata untouched. Distinguish pause from rewind, restart, token change and in-stall interruption. Require a fresh outside-lane observation before rearming, a valid later entry and a continuous repair over 300 s with normal travel. Track opening burn separately under #993.

## Directed and connected evidence

- **Adjacent visits.** Check the actual car, track and lap numbers on `20241227_230039` around both recorded visits. If needed, obtain a true adjacent pair before the first out-lap qualifies. Require two completed visits even with one valid learning pair. Use an eligible full multi-stop race for the final row.
- **Independence.** Compare valid, missing and invalid lap timing under otherwise continuous authority. Include disabled learning, locked and unlocked profiles, bare transit, actual drive-through, cancelled requests, penalty-only dwell, missed and aborted visits, tyre-only, fuel-only, combined, tiny fill, tear-off, optional, mandatory and fast repairs. Test duplicate phase edges and consecutive races. Qualify the short pit-entry asset against raw evidence before using it.
- **Handover.** On Daytona team `20260117_152731` align approach, indexed entry, seat change, exit and later laps. Require no split or disputed attribution. Confirm a fresh authorised visit can learn. Retain supervised connected tests for actual departure and flag timing, handover, disputed authority and any unobservable service cases under #915 and #903.
- **Files and finish.** Parse the unchanged **30-column Summary v2** header and nine-field trace. Verify one append per eligible race, no partial or cooldown append, one final racing lap, separate traces and preserved earlier bytes. Keep expected and actual laps down distinct at columns 12 and 28. Column 17 `Actual_PitStops` includes a confirmed departure after the last trace sample but before finish. `PitStopIndex` reflects cumulative departures at each sample. Test simultaneous exit and driver line, finish in lane after leaving the box, missing stall evidence and open box at finish. No invented lap or double count.

Record physical events, publication, consumption, requests, adoption, debrief and file results separately. Compare identity, phases, service flags, timings, unrelated tracks, locks and source metadata in closed files. Stop on unexpected writes or authority failures. Restore verified originals and retain evidence privately. Report each layer to #919, #901 and #881 with the four verification levels. All existing #971 lifecycle, #972 parity, connected, safety and owner gates remain in force.
