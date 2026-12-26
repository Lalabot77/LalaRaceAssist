# Race Engineer 003D · Mobile review

**23 December 2026 · UKSIM · [Draft #1014](https://github.com/Lalabot77/LalaRaceAssist/pull/1014) · Owner review**

[Open Overview](00.png) · [Searchable briefing](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.pdf) · [Single dependency table](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.md#dependency-register) · [HMI v0.2](../../Product/Lala_HMI_Design_Standard.pdf)

Each 1280 × 1860 PNG pairs the reference above with the candidate layout below. **Offline evidence only.** The lower panel projects the native 1200 × 800 object tree in 8e1a1e8d. It uses Roboto, native coordinates, stored text and illustrative visibility choices, rendered with ReportLab and PDFium. It does not run SimHub, execute the session or prove native typography. Map geometry needs the host. The H2H plate illustrates driver withdrawal. Examples are fictional, may differ between panels and do not establish supported data.

|Page and individual PNG|Review focus|
|---|---|
|[00 · Overview](00.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/00.png)|Header and widget access · [Caution](00alert.png)|
|[01 · Race Plan](01.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/01.png)|Local starts, four runs and remaining race|
|[02 · Current Stint](02.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/02.png)|Unknown threshold and qualified pace|
|[03 · Weather](03.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/03.png)|Intensity versus surface and SIM events|
|[04 · Track Map](04.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/04.png)|Map reserved for host, marker verification open|
|[05 · Racing Ahead](05.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/05.png)|Signed pace · [TRACK](05track.png)|
|[06 · Our Car / H2H](06.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/06.png)|Black H2H surface and observer guard|
|[07 · Racing Behind](07.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/07.png)|Faster rival behind · [TRACK](07track.png)|
|[08 · Class / Track](08.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/08.png)|All-class TRACK · [CLASS](08class.png)|
|[09 · Fuel and Stint](09.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/09.png)|Selected reach and reserve route|
|[10 · Fuel controls](10.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/10.png)|Safe draft fallback and two cancellation paths|
|[11 · Next Pit Stop](11.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/11.png)|Four equal rows, separate player forecast|
|[12 · Adjust Pit Plan](12.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/12.png)|Guarded fuel steps and repair removal|
|[13 · Automatic Pit](13.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/13.png)|Visit timing and Pit Exit override|
|[14 · Widget Gallery](14.png) · [Direct](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/8e1a1e8d1c9dd784e42268baef4c9046541a272d/Docs/Reviews/2026-12-23_Race_Engineer_003D/14.png)|Four columns and unavailable history|

## Design authority

[Written decisions](Owner-Decisions.md) · [Pre-edit audit](Audit.md) · [Identities and recovery](Identities.md)

Selected styling and widget references include [RETURN and alert geometry](01-Selected/RETURN-B-and-Alert-2.png), [five symbols](01-Selected/Lala-HMI-Alert-Symbols.png), [live fuel B](01-Selected/10-Live-controls-B.png), [Gap Trend A](01-Selected/14-Gap-trend-A.png) and [Pit Exit](01-Selected/14-Pit-exit-only.png). The road illustration shows possible threats. The dashboard has no qualified player threat state for those predictions.

Placement guides cover [08](02-Layout-guides/08-Track-table.png), [09](02-Layout-guides/09-Fuel-and-stint.png), [11](02-Layout-guides/11-Next-pit-stop.png), [12](02-Layout-guides/12-Adjust-pit-plan.png), [13](02-Layout-guides/13-Automatic-pit.png) and [14](02-Layout-guides/14-Gallery.png). Illustrative inputs and earlier artwork confer no telemetry authority.

## Verification boundary

1. Visual Studio MSBuild 17.14.60 Release Any CPU passed with zero warnings and errors.
2. 464 Engineer checks, 23 Driver/Strategy, 240 guarded H2H, 17 lane/weather/pace and mask arbitration passed. An offline Node probe exercised 183 JS sites with 120 assertions. It covered missing and held inputs, matched and changed identities, zero, dense priority, clock boundaries, repeated sampled inputs and both scales.
3. Dashboard integration passed for 18 root definitions, 794 items, 17 embedded widgets and 20 local actions. 244 referenced RE properties and 425 NCalc expressions in the existing audit. Source and packaged child SHA-256 matched. The original parent gate, external cancellation and Engineer acknowledgement were checked separately. Property Snapshot list reviewed: yes, unchanged exports and groups.
4. No new licensed session. [Renewal requested on #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8001338426). The [previous release](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-7987524707) stands. Keep all native gates open, including initial paint, SVG rendering, masks, repeated taps, driver and observer withdrawal, dashboard editing, export and reimport. No live fuel transaction, visit, external cancellation, device propagation, endurance or connected result.

### Historical evidence

[003A](../2026-12-22_Race_Engineer_003/README.md) · [003B](../2026-12-22_Race_Engineer_003/003B/README.md) · [003C](../2026-12-23_Race_Engineer_003C/README.md). Historical editor screenshots remain evidence for their original builds only. The 13 supplied history sheets remain separate in the owner pack. Refresh the user guide after native acceptance. Review retention before integration. Exclude review material from the distributed dashboard.

RETAIN TASK 003 · #956 and #968 on HOLD · No production decision.
