# ENGINEER 005B — Fuel Confirmation HMI Refinement

**HOLD · [Draft #1030](https://github.com/Lalabot77/LalaRaceAssist/pull/1030) · Cloud offline · 28 December 2026**

[Mobile comparison](10-comparison.png) · [Download all nine images](Review-005B.zip) · [Illustrated v0.4, pages 25–30](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_005B.pdf) · [Operator steps](../../Features/Race_Engineer_Guide.md#confirm-fuel-by-touch) · [Checksums](SHA256SUMS)

![Screen 10 disabled and enabled confirmation states, offline projections](10-comparison.png)

## Full Screen 10 projections

|Condition|Report button|Supporting text|
|---|---|---|
|[Both values unknown](10-start.png)|Grey · ENTER BURN FIRST|TAP WORKING BURN|
|[Burn established, fuel unknown](10-first.png)|Grey · ENTER FUEL QUANTITY|TAP FUEL QUANTITY TO ENTER LITRES|
|[Measured zero](10-measured.png)|Grey · REPORT LOCKED|MEASURED FUEL|
|[Stale editor](10-stale.png)|Grey · REPORT LOCKED|EDIT LOCKED|
|[Previously confirmed](10-recorded.png)|Grey · REPORT LOCKED|REPORT RECORDED|
|[Unconfirmed values](10-working.png)|Amber · CONFIRM FUEL|UNCONFIRMED CHANGES|
|[Overdue update](10-overdue.png)|Amber · CONFIRM FUEL|FUEL UPDATE REQUIRED|
|[Normal estimate](10-normal.png)|Cyan · CONFIRM FUEL|WORKING ESTIMATE|

Fictional inputs and packaged native geometry, Roboto and bindings. RETURN and Gap Trend are schematic. The projections assume the global banner has been acknowledged. Acknowledgement has no effect on a fuel report. The compact comparison groups the actual captions and fills with separate review labels. No figure establishes native rendering or physical input behaviour.

## Defect and correction

The [005A unknown values](../2026-12-28_Race_Engineer_005A/10-start.png) and [first quantity](../2026-12-28_Race_Engineer_005A/10-first.png) reproduced a disabled tap with amber `#FFFFC247` and CONFIRM FUEL. In both, Reminder was true. The second also had FuelDirty true. The first regression run against the original package failed on the expected grey and burn prompt.

The three bindings now check the unchanged Confirm.Report.Tap gate before selecting attention colours or wording. Grey `#FF92A9BC` applies whenever disabled, including keypad protection. Enabled dirty and overdue together show UNCONFIRMED CHANGES. Otherwise the enabled state uses the overdue prompt or cyan `#FF35D4E8` working estimate. Measured fuel still wins over a missing burn. Unknown permission defaults to disabled. Neither Screen 09 nor the global alert uses this local colour decision.

[Implementation 3fc51858](https://github.com/Lalabot77/LalaRaceAssist/commit/3fc518581fdad04d5ec7ef8e9dc48b4766099bfc) · branch `codex/900-engineer-005-local-fuel`. Rollback and preserved evidence at `ae95df974e7f16a38d009f1e7735fac3202b309e`. Parent #1026 unchanged. Retain #956 → #968 → #1014 → #1026 → #1030.

Dashboard SHA-256
`3dd8e3e2b2c9e4719eb3d2f045d0fe102ff6c93ef3671307e64cec231b33dea5`

## Verification and limits

1. **Compilation** · Cloud SDK 8.0.428 isolated C# 7.3 model and WPF markup including BAML passed with zero warnings and errors. Linux has no Visual Studio MSBuild.exe or licensed SimHub dependencies. Windows .NET Framework 4.8 compilation remains open.
2. **Automated logic** · `python3 -B Tools/Test-EngineerCloud.py --compile-view` passed 1,060 Engineer checks, 182 process checks, 64 CarSA and 29 Messaging checks. Driver controls passed 21 with six existing #942 observations.
3. **Static and integration** · `python3 -B Tools/Test-Engineer005.py --confirmation` reproduces 005A and verifies 20 cases and 81 combinations of confirmation permission, keypad, dirty and reminder flags, including missing inputs. The offline evaluator covers the NCalc subset used here. Deep comparison after excluding only three presentation bindings preserves all other definitions including the tap, keypad, alert hierarchy and navigation. Every other archive member is byte-identical, including widgets, fonts and icons. 504 RE property references and 40 actions resolved. Property Snapshot list reviewed: yes, RE.* remains in CarOppH2H. No new exports. Dashboard audit passed, 14 contract tests passed, 263 JavaScript sites and 199 assertions passed. All 94 Rejoin intersections match 005A. The nine PNGs and 30-page PDF reproduced byte-for-byte.
4. **Manual runtime** · No access or deployment. On a separately authorised Windows host check licensed NCalc, colour transitions, font fit, alert coexistence, keypad masking, rapid input, both navigation exits and multiple devices. Keep [005A delivery limitations](../2026-12-28_Race_Engineer_005A/README.md#native-acceptance) and shared authority requirements open.

ENGINEER 005 remains on HOLD pending Windows qualification, native interaction testing and shared authority integration. Retain ENGINEER 002–005 conversations and all production holds. Next independent number 006.
