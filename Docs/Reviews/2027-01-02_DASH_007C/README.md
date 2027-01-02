# DASH 007C — Native Qualification Defect Corrections

**OWNER REVIEW · Cloud offline · Existing DASH 007A conversation · 2 January 2027**

[Parent #1091](https://github.com/Lalabot77/LalaRaceAssist/pull/1091) at 43c73925da5802c7abffdd34bcb78eb155afc5ed · [Windows identity findings](https://github.com/Lalabot77/LalaRaceAssist/issues/1071#issuecomment-8309700030) · [Windows presentation findings](https://github.com/Lalabot77/LalaRaceAssist/issues/904#issuecomment-8309704248) · [034B9 reconciliation](Reconciliation.md) · [Windows checks](Windows.md)

**Keep integration on hold.** Windows 007B reproduced both old Track NaN conversions and found the sampled #1091 selected gaps matched the named rivals. Those gap bindings are unchanged. Windows also established role-loss duplication, clipped Strategy H2H content and a Pit availability failure. This review reproduces their inputs offline. No 007C native execution.

## Editable DEV copies

[Checksums](SHA256SUMS.txt) · [Evidence.zip](Evidence.zip) contains exact parent and candidate hashes, versions and IDs in packages.csv, trigger and behaviour inventory in actions.csv, formula locations and old/new hashes in changes.csv, short property locations in properties.csv and synthetic Pit draw lists and transitions in scenes.json. See the [007A inventory](../2027-01-02_H2H_DASH_007A/README.md) for the original unmodified inputs, route maps and historical disposition.

|Native candidate|Version|Review boundary|
|---|---|---|
|[Head2Head](Candidates/Lala-Head2Head%20007C%20DEV.simhubdash)|v1.1.0.73|First driver handover test|
|[Driver](Candidates/Lala-Driver%20H2H%20007C%20DEV.simhubdash)|v1.1.1.73|Includes the Track mini heading|
|[Strategy 008B](Candidates/Lala-Strategy%20008B%20H2H%20007C%20DEV.simhubdash)|v0.8.2.73|Single current Strategy derivative, Basic and Advanced|
|[Strategy Original](Candidates/Lala-Strategy%20Original%20H2H%20007C%20DEV.simhubdash)|v1.1.1.73|Return-path comparison only|
|[Engineer Original](Candidates/Lala-Engineer%20Original%20H2H%20007C%20DEV.simhubdash)|v0.1.0.73|Original driver comparison|
|[Engineer 003G](Candidates/Lala-Engineer%20003G%20H2H%20007C%20DEV.simhubdash)|v0.1.1.73|Earlier role-aware comparison|
|[Engineer 004O](Candidates/Lala-Engineer%20004O%20H2H%20007C%20DEV.simhubdash)|v0.1.0.73|Only with the #1087 line|
|[Engineer 006A](Candidates/Lala-Engineer%20006A%20H2H%20007C%20DEV.simhubdash)|v0.1.0.73|Only with the #1041 line|

The .73 suffix identifies these review builds. Each has a distinct native root, title, dashboard ID, metadata sidecar and matching version helper where present. Use the archive hash and root identity. Some inherited labels and thumbnails still identify the parent. No manifest or release package changes. Never overwrite the owner’s installed or exported template with these archives. Retain the prior worktrees and evidence. Desktop retention allows one approved Strategy DEV and one Engineer DEV under separate host allocation. Keep alternatives archived and Laptop retention independent.

## Role loss

![Simulated duplicate player label and withdrawal](gallery/role.png)

The old centre PlayerName.Text on Race and Track read DataCorePlugin.GameData.PlayerName directly. SessionState above 2 can keep the host visible through handover. Neither that threshold nor a camera following a competitor proves local identity. H2H publishes player timing and rank without an authoritative player name. EngineerContext.Resolve already maps telemetry PlayerCarIdx to one roster entry, checks DriverCarIdx when present and compares the local and active user, Spectating and on-track evidence. The camera is independent.

[Player formula](player.js) replaces those 16 labels only. Require RE.Valid, RoleKnown and Driving, explicit non-spectating state, confirmed local and active positive user IDs, stable generation, RE.PlayerCarIdx and DriverCarIdx equal to telemetry PlayerCarIdx, and RE.Driver. Recheck around the read. Reject live rival index conflicts and ambiguous identical displayed names. No team or camera lookup. Zero is a valid index. A missing driver index, same-name collision or unverifiable replay can suppress a genuine name. This conservative choice leaves player timing, position, LapRef and rival measurements independent.

|Role|Presentation|
|---|---|
|Confirmed local driver|Current RE.Driver, regardless of camera direction|
|Role loss, teammate driving, observer or spectator|Driver card centre name withdraws to --. Dedicated Engineer observer pages retain their RE.Subject projection.|
|Missing roster, inconsistent identifiers, disconnect or unverified playback|No fallback to a nearby driver or last name|
|Freshly re-established local role|Show the newly confirmed driver with no saved identity|

**CORE referral if blocked.** If a supported host cannot prove the local subject, correlate RE.Valid, RoleKnown, Driving, Generation, LocalUserID, ActiveUserID, PlayerCarIdx, DriverCarIdx and Driver with the H2H player index, roster and spectator signal on the same tick. CORE should provide a coherent player-role, generation, index and display-name projection or withdraw it at source. The dashboard cannot prove cross-getter atomicity or determine who owns another team car. No new export requested for the current fallback.

## Geometry and navigation

![Simulated clipping at native viewport width and restored bounds](gallery/viewport.png)

Both Strategy 008B parents keep (104,105) and 848 × 432, AutoSize false. Previously the child was 1060 × 540. At native size the last lap column extended to x=1055 and the Behind row to y=525 relative to the host. Merely setting Width and Height on the host left the child designed for a larger canvas. The Windows observations are consistent with clipping. Internal SimHub transform and hit testing still require native checks.

* H2HStratDash now has a matching 848 × 432 native canvas and metadata. The three 1060 × 100 headings at font 60 become 848 × 80 at 48. Non-interactive 1051 × 429 Race, Track and Delta leaves use native AutoSize with AutoSizeScale 0.8, the mechanism also present at 0.84 in Engineer Duel. Their (5,105) origin becomes (4,84), size 840.8 × 343.2, maximum (844.8,427.2). The visible last lap ends at x=844, Behind at y=420. All internal geometry and bound sector motion remain in the original coordinate space.
* Each oversized NextScreenBehavior contact becomes a native (0,0) 848 × 432 button on the wrapper itself. There are no buttons in the scaled leaves. Screen coordinates cover [104,952) × [105,537). The title and return band and 108 pixels on the right remain outside. Both wrapper instance IDs, per-mode return destinations, page commands, dimmers, covers and warning layers survive. Validate simultaneous views and the previously recorded shared child IDs under #1035.
* Original Strategy had unconditional Advanced exits over Basic edge contacts. Existing destinations stay fixed. Visible and IsEnabled now follow StrategyDash.AdvancedMode on both sets. A missing mode retains the parent’s MainScreen fallback so that a return remains available.
* Driver DashMain AHD BHD Title used a 21-unit font in a 20-unit box. The copy uses 16 and light grey #FFDCDCDC against black. Compact Engineer Duel retains nine 103 × 60 native tab targets. The independent Engineer host needs touch testing. No evidence supports changing those routes.

## Dedicated Pit and final debrief

![Simulated stationary phase with qualified host and missing optional service](gallery/pit.png)

The owner probe returned null for GameRunning and 1 for DataCorePlugin.GameRunning. The former failed driver(), so stage() returned 0 even with valid lane and box evidence. This reproduces a sufficient cause of the unavailable panel. It cannot identify every missing signal in the 42 capture pairs. All 1,079 short occurrences across the 008B root, StrategyPit and StrategyFuelTank now use the qualified provider, collapsing redundant fallback reads. Both JS and NCalc sites are included. The remaining short names and counts are in [Results](Results.txt). No same-frame evidence establishes other aliases as invalid. In particular, disagreement or absence of IsInPitLane versus OnPitRoad still inhibits the witnessed lane. Verify SpeedKmh, PitLimiterOn and the other aliases separately.

Host running enables evaluation only. Existing sample, driver, session, activity, lane, stall and finish guards remain. Phase 0 remains unavailable on approved DEV. [#1089](https://github.com/Lalabot77/LalaRaceAssist/pull/1089) supplies 310 for qualified Offline Testing after the out-lap. The fixture exercises both inputs. Optional service data never controls the whole layout. Unknown amounts stay unavailable. The automatic entry bridge, manual routes, command authority, feedback cover, warning priority and in-box locks are unchanged.

![Simulated stationary service and the witnessed final overlay](gallery/final.png)

**Final rendering remains unproven on Windows.** BASIC Pending followed by Multi-Stop cannot distinguish a missed trigger, a failed role/host check, a higher-priority message or a gap in capture. Basic and Advanced both allow overlays. The root Multi layer can be true underneath the independent Final pit debrief overlay. A plugin calculation alone does not establish that it painted.

[Trigger](final.js) fixes two additional reproducible sequencing defects. Initialising the visit key used to discard the first stationary sample. FINAL arriving one evaluation before Valid used to clear the pending witness. Key on generation, active user, session number and StopIndex. Accept the first qualified stationary COLLECTING observation, tolerate departure, then require LANE_EXIT or AWAITING_OUT_LAP on road. Wait through split publication. FINAL requires Valid and finite CORE AgeSec in [0,5). Age is elapsed UTC time from plugin finalisation. Warnings, Rejoin, Launch, offline overlays and command feedback consume the same window. The residual interval can resume. Never start a fresh timer or navigate away from the underlying page.

Reject retained FINAL without history, disputed lane/phase 5, key or role loss, reverse time, over-five-second sampling gaps, active Pit, age reversal and duplicate completed visits. Reopening after an unwitnessed stop cannot reconstruct service. Hidden evaluation and scheduling remain native risks. The independent cover conservatively blocks underlying contacts during a valid final interval even if that trigger missed the witness. Check return immediately after expiry.

## Verification

1. Compilation was inapplicable to the unchanged plugin. Node parsed emitted JavaScript. NCalc and native loading remain unexecuted.
2. [Results](Results.txt) include 8,192 unchanged 007A assertions, 448 identity checks, the 4,396-assertion 008B suite on each archive, 44 parent and 96 revised Pit checks, 32 #1089 home checks and 16/16 repository contract tests. The revised 008B and #1089 fixtures supply the qualified provider and null short alias. Phase verification exercises the consumer with known resolver outputs. No C# execution here.
3. All eight archives rebuild identically. Structural and production manifest checks passed. All 1,490 action or behaviour sites retain their command and destination data. 54 synthetic coordinate probes cover both parents and all tabs. [Expanded audit](Audit.txt) remains red with identical findings under the same labels. Property Snapshot list reviewed: yes, existing owner properties suffice.
4. No 007C SimHub, Windows, connected, physical touch, installation or deployment checks. The gallery uses synthetic names, timing and colours, native coordinates, packaged Roboto and evaluated Pit draw lists. Native clipping, fonts, timing, stacking and performance require [Windows requalification](Windows.md).

Run from this directory with the Git objects for #1091, its [input locks](../2027-01-02_H2H_DASH_007A/inputs.py), #1086 and #1089 present. Python 3.12, Node 24, Pillow 13 for the gallery. Use matching zlib for byte comparisons.

~~~sh
python3 -B verify.py
python3 -B audits.py
python3 -B gallery.py
sha256sum -c SHA256SUMS.txt
~~~

[build.py](build.py) accepts a **new** directory only. The exported archives are editable. Keep the migration separate from native edits. The verifier's --record option refreshes the evidence archive only when deliberately requested. Expanded audit success means matching inherited findings, with qualification still open.
