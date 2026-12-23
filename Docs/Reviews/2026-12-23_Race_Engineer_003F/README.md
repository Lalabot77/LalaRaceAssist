# TASK 003F — RACE ENGINEER — Observer H2H, Historical Trends and Operational Properties

**OWNER REVIEW · OFFLINE ONLY · [draft #1014](https://github.com/Lalabot77/LalaRaceAssist/pull/1014) on HOLD**

[Download review ZIP](Review-003F.zip) · [v0.4 PDF](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.pdf) · [Working text](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.md) · [Technical decisions and dependencies](Audit.md)

## Start here

The outer Engineer Rejoin host now uses the same activation decision across Overview, detail navigation and Automatic pit. The old [003E blocked tap](../2026-12-23_Race_Engineer_003E/warningHit.jpg) needs a native retest. No SimHub operation, installation, replay or connection occurred in 003F. This branch remains a review candidate.

|Open a fictional example|What to check|
|---|---|
|[06 · Observer RACE, TRACK and PB](Observer.png)|The centre stays with the active driver. Physical comparisons can outlive a lost rank. Live split coverage stops at the first missing sector.|
|[14 · Gap Trend](Trend.png)|A smaller gap is good ahead and bad behind. A missing lap breaks the line.|
|[05, 07, 08 · Identity](Identity.png)|The same entry changes active credentials. The class mean can change with substitutions.|
|[03, 04 · Weather](Weather.png)|Independent temperature windows, actual intensity, raw wind and unqualified solar events.|

These graphics illustrate the source rules at dce47477 using fictional inputs and Roboto. They are explanatory figures drawn with ReportLab and rasterised with Poppler. They do not establish layout, host rendering, actual observations or physical behaviour. [Earlier licensed captures](../2026-12-23_Race_Engineer_003E/README.md) remain separate.

## For Dashboard Development

- [122 new properties](Publications.csv) from compiled registration compared with the retained 003E inventory. 116 have dashboard formula uses, including the two means selected dynamically. Leader.Notice also reaches the overview indirectly. There are 634 keys in the context and session fixture. The separately attached RE.AutoPit stays outside that count.
- [Updated dependency matrix](Matrix.csv) carries the 216 previous decisions and five additional rows. Use [003E field metadata](../2026-12-23_Race_Engineer_003E/Matrix.csv) for unchanged entries. [Reusable catalogue and capture instructions](../2026-12-23_Race_Engineer_003E/Catalogue.md) · [Property names](../2026-12-23_Race_Engineer_003E/Properties.csv) · [Maintenance and HMI notes](../../Features/Race_Engineer_Dash_Studio.md) · [Dash Studio standard](../../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md).
- [74 touch coordinates](Touches.csv) pair with [the package fixture](../../../Tools/Test-Engineer003F.py). Use overlay state and the correct page to choose a target. Source geometry cannot establish native hit testing.

## Four verification levels

1. **Compilation passed.** VS MSBuild 17.14.60, LaunchPlugin.sln Release Any CPU, .NET Framework 4.8, C# 7.3. Zero warnings and errors. Independent worktree output.
2. **Automated.** 822 Engineer checks on Windows and the portable runner. The count includes 300 pre-window samples. 48 simulated Rejoin states, 240 original H2H guards, 23 Driver/Strategy expressions, 17 display checks and message masks passed. Portable checks also passed 64 CarSA and 29 Messaging cases. Compiled synthetic WPF edits and navigation passed after adapting the fixture for optional inputs. Strategy passed 4,608 timed, 3,888 lap-limited, 568 other, 5,040 minimum-stop, 73 simulator, 1,440 comparison, 64 condition, 151 fuel-editor and nine presentation checks. Driver production controls passed. Python covered the source-only paths and retained six known #942 descending alert cases.
3. **Static integration.** 32 archive members, 18 root screens, 20 widgets. 492 Engineer references, 20 local actions, 610 NCalc expressions and 248 JS sites with 137 assertions. All 103 buttons other than the intentional shield gate match 003E. Original driver children, Rejoin payload, traffic, clock, circuit, services, class progress and Pit Exit payloads match. Cross-package audit recorded six errors outside Engineer, 23 warnings, 21 information groups and 29 unresolved groups overall. These include dynamic references. The errors concern ToggleLaunchMode in Alerts, Driver and Strategy, two Strategy PitExit names and the VerticalTrafficBar helper version. Property Snapshot list reviewed: yes, RE. remains CarOppH2H.
4. **Licensed runtime NOT RUN by direction.** No control of the DASH allocation requested or taken. There is no Engineer runtime session to release. No current installed state was read. Last recorded 003E SimHub 9.13.11 installed DLL SHA-256 12a6a9b4790daaca08aded688182ef31a2d080e380fe7b5c2990e16125904b45 and installed Engineer root c2c28792bb0a2035be8dcfe33fb7197e8cc458023f86d67940f592b96ea80540 are historical only.

## Identities

- Branch codex/904-race-engineer-003a-review. Restore point 2769234e0df34dc592497a6e02dae836d70cec07. Main f32564950c124cf0f3991f567d3dce7843625754. #956 24f3e4afa54f6ecec7eda64531517e2d3df04393 and #968 46c822d552b8cf98435c49c92ca9419244d6be71 remain independent and on HOLD. #985 historical.
- Rejoin d9a0066f62f63ff3541fc64666a1278ceb02df33. Engineer publications and tests 47ea4d1d772effb01a89716bc4f0808dd46c696f. [Package and fixture](https://github.com/Lalabot77/LalaRaceAssist/blob/dce47477983ac82f93553432939d97b91cfddd2a/Dash%20Files/Lala-Race%20Engineer.simhubdash) dce47477983ac82f93553432939d97b91cfddd2a.
- Candidate SHA-256 0fee76d7d8ee9471393e5d7953e84f510382b77e8b9d119de3f6e6ae885772ef. Independent Release DLL 1.1.0.0 SHA-256 3c8f809fb5e8b79c15c1bcd7dec1503be222c5972f3f178d0a1ae24e7a406216. No DLL in the review ZIP.

## Next acceptance campaign

1. Obtain fresh Dev Control allocation and paired candidate authority. Record preflight identities and restore points. Retest 50/51, mapped cancellation, the 20-second window including page changes, observer withdrawal and automatic pit masking in WPF and on hardware. Check long names, SVG, day/night, zoom, scaling and export/reimport.
2. With separate active telemetry authority, capture paired driver and observer property lists. Check subject indices against camera changes, class overrides, rank loss, rotations and individual sector freshness. Compare exact callback order at the line, lapping, missing rows, visits, selected traffic scale and genuine pit exit separation.
3. Verify grid completeness versus late join, stalls versus transit, weather units, cardinal winds, precipitation bands, surface cohorts and event-time ownership. Preserve absent values until qualified. Restore and verify original files before releasing any future slot.

Retain TASK 002 and TASK 003. Preserve #903, #904, #919, #929, #931 and #932. No production merge, release or Daytona approval.
