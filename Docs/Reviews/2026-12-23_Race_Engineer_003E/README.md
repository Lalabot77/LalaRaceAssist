# TASK 003E — RACE ENGINEER — Property Discovery and Read-Only Publications

**OWNER REVIEW • UKSIM • 23 December 2026 • [Draft #1014](https://github.com/Lalabot77/LalaRaceAssist/pull/1014)**

**Native acceptance is blocked.** The outer Rejoin host intercepted taps over ordinary Overview cards while the child was hidden. Compare [host visible](warningHit.jpg) with [host inactive](probeHit.jpg). See the [controlled test and proposed next steps](Audit.md#touch-and-cancellation).

[Download the review ZIP](Review-003E.zip) · [Illustrated v0.4](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.pdf) · [Working text](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.md) · [003D history](../2026-12-23_Race_Engineer_003D/README.md)

## For Lala Dashboard Development

- [Search names by provider and repeat the capture](Catalogue.md) or [download all 14,541 reviewed names](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/e46213ca42d2d992878234f0502aac9ef128f44b/Docs/Reviews/2026-12-23_Race_Engineer_003E/Properties.csv). SimHub 9.13.11, IRacing Live waiting. No driver or spectator values are claimed.
- [All 2,469 source registrations and Engineer element names](Candidate.csv) · [216 field decisions, roles, owners and tests](Matrix.csv) · [Implementation notes and 003F recommendations](Audit.md).
- The installed DLL has 390 Engineer properties. The source has 512, including 115 new read-only publications. The dashboard directly consumes 110 of the additions. The remaining five are the engineer rotation and row lap counts. No change to the existing 20 actions.

## Native screen review

The following captures use the original licensed WPF renderer with **fictional inputs** in an isolated clone. The root and widget formulas used substituted property inputs. Idle navigation was enabled. Service and fuel writes were disconnected. Counts and durations illustrate layout independently and do not describe a single race. Open the direct JPEG for the full image.

- [00 · Overview](00.jpg) · Compact clocks and traffic · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/e46213ca42d2d992878234f0502aac9ef128f44b/Docs/Reviews/2026-12-23_Race_Engineer_003E/00.jpg)
- [01 · Race Plan](01.jpg) · Four structured rows, 24 stops and positive offset · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/e46213ca42d2d992878234f0502aac9ef128f44b/Docs/Reviews/2026-12-23_Race_Engineer_003E/01.jpg)
- [02 · Stint](02.jpg) · Signed comparisons and unknown seat time · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/e46213ca42d2d992878234f0502aac9ef128f44b/Docs/Reviews/2026-12-23_Race_Engineer_003E/02.jpg)
- [05 · Racing Ahead](05.jpg) · Three-lap comparison and observed entries · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/e46213ca42d2d992878234f0502aac9ef128f44b/Docs/Reviews/2026-12-23_Race_Engineer_003E/05.jpg)
- [07 · Racing Behind](07.jpg) · Mirrored pace comparison · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/e46213ca42d2d992878234f0502aac9ef128f44b/Docs/Reviews/2026-12-23_Race_Engineer_003E/07.jpg)
- [08 · Class](08.jpg) · Team labels, gaps and observed laps · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/e46213ca42d2d992878234f0502aac9ef128f44b/Docs/Reviews/2026-12-23_Race_Engineer_003E/08.jpg)
- [09 · Fuel](09.jpg) · Three reaches and original confirmation lap · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/e46213ca42d2d992878234f0502aac9ef128f44b/Docs/Reviews/2026-12-23_Race_Engineer_003E/09.jpg)
- [11 · Pit](11.jpg) · Concurrent service, lane loss and box · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/e46213ca42d2d992878234f0502aac9ef128f44b/Docs/Reviews/2026-12-23_Race_Engineer_003E/11.jpg)
- [12 · Adjust](12.jpg) · Separate lane, tyre and fuel timings · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/e46213ca42d2d992878234f0502aac9ef128f44b/Docs/Reviews/2026-12-23_Race_Engineer_003E/12.jpg)
- [Editor](editor09.jpg) · Editable groups and representative text · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/e46213ca42d2d992878234f0502aac9ef128f44b/Docs/Reviews/2026-12-23_Race_Engineer_003E/editor09.jpg)
- [Warning](warning.jpg) · Native SVG and header mask · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/e46213ca42d2d992878234f0502aac9ef128f44b/Docs/Reviews/2026-12-23_Race_Engineer_003E/warning.jpg)

The reimported **production-binding clone** showed unavailable states in [Behind](idle07.jpg) and [Pit](idle11.jpg) with the installed plugin waiting. These are inactive checks only. No new capture is claimed for automatic activation. Screen 13 shares the service model and gains a rule caption. Its existing visit clocks and per-visit dismissal require separate active validation.

## Four levels

1. Visual Studio 2022 MSBuild 17.14.60, Release Any CPU, .NET Framework 4.8, C# 7.3. Passed with zero warnings and errors.
2. 482 Engineer assertions, compiled synthetic WPF edits/navigation, 23 Driver/Strategy expressions, 240 H2H and 17 lane/weather/pace checks plus mask arbitration passed. Portable runner repeated the Engineer cases and added 64 CarSA and 29 Messaging characterizations. Strategy passed timed, lap-limited, minimum-stop, simulator, editor, condition and presentation suites. Driver production checks passed. The source runner retains six known #942 lower-severity cases.
3. 18 root definitions, 794 root items and 17 widgets. 378 referenced RE properties, 441 distinct NCalc expressions and 20 actions passed the Engineer harness. Local JavaScript probe exercised 207 sites with 120 assertions. All geometry, actions, IDs, original parent, child, fonts and linked navigation matched 003D. Only root, Ahead, Behind, Order and Stop definitions changed. General static scan flags 29 dynamic expression groups and six existing errors outside Engineer. Property Snapshot list reviewed: yes, all 115 additions inherit CarOppH2H.
4. Partial licensed runtime. Complete catalog secured privately, representative editor and native views, SVG, warning mask, RETURN and Pit–Adjust round trip exercised. [Reimport succeeded](importSuccess.jpg) with 29/29 clone payloads identical. The driving host obstruction remains. The candidate DLL was never installed. No replay or connection. Driver/spectator values, paired first paint, car settings, physical buttons, device scaling, rapid pulses, actual visit, dismissal and endurance remain open.

## Reproducibility and disposition

- Current main at check f32564950c124cf0f3991f567d3dce7843625754. #956 24f3e4afa54f6ecec7eda64531517e2d3df04393 and #968 46c822d552b8cf98435c49c92ca9419244d6be71 remain on HOLD. #985 historical only.
- Branch codex/904-race-engineer-003a-review. Restore point bacf39e0d709925d1668ee6541e5d7782cfd851b. 003D archive SHA-256 377d6c1c2cee0b132c2ed8883beb8a8f52563144be0f1d389d6965bad65e7039.
- Read-only code a25840eebf4876555cd58e9c7440ac4bbf250f7a. [Dashboard source](https://github.com/Lalabot77/LalaRaceAssist/blob/0b400570dba3326240303012457f9558275ffafe/Dash%20Files/Lala-Race%20Engineer.simhubdash) 0b400570dba3326240303012457f9558275ffafe. Runner follow-up 9d68304116b8f2ca815aaf2c2c2b9d98fe050a08. Evidence e46213ca42d2d992878234f0502aac9ef128f44b.
- Candidate dashboard SHA-256 624fea66d92c999bab17bae5277da072cc9326aa4d71c1f4db3a4ca58d49212d. Local Release 1.1.0.0 SHA-256 ea9846c3b6340f3933e6ce7fe82c96187cb47791413308207e8ad8be54de8e63.
- Native clone export SHA-256 1102eeef55640eca53c6435700d786336acc25a11a7405f2911d19f9d9d3ed3b. The clone has a unique title, folder and identity to protect the original.
- Installed LaunchPlugin.dll SHA-256 12a6a9b4790daaca08aded688182ef31a2d080e380fe7b5c2990e16125904b45. Installed Engineer root SHA-256 c2c28792bb0a2035be8dcfe33fb7197e8cc458023f86d67940f592b96ea80540. All 52 protected files and 1,863 pre-existing dashboard files matched after cleanup. SimHub stopped. [Allocation released](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8003338247).
- RETAIN TASK 002 and 003. No production change, merge or release. Obtain separate authority for a host hit-area fix, subject-safe extensions and deferred transactions. Coordinate subsequent active telemetry with Dev Control.
