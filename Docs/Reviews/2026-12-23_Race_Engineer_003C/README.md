# Race Engineer 003C · Mobile review

**Start with [05 Racing Ahead](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/05/C-Comparison.png)** · [Consolidated briefing draft](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.md) · [Design and dependencies](../../Product/Race_Engineer_003C.md) · [Identities and rollback](Identities.md)

23 December 2026 · UKSIM · [Draft #1014](https://github.com/Lalabot77/LalaRaceAssist/pull/1014) · [Previous 01–04 review](../2026-12-22_Race_Engineer_003/003B/README.md)

## Individual PNG downloads

A is owner artwork. B is actual SimHub WPF with illustrative inputs. C pairs A on the left and B on the right. D is the Dash Studio editor with static example text. No image represents live telemetry. The comparison scales only A. Use each original for its full resolution.

|Screen|A|B|C|D|
|---|---|---|---|---|
|05 Racing Ahead|[Design](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/05/A-Approved.png)|[Native](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/05/B-Native.png)|[Pair](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/05/C-Comparison.png)|[Editor](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/05/D-Editor.png)|
|06 Our Car · Head to Head|[Design](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/06/A-Approved.png)|[Native](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/06/B-Native.png)|[Pair](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/06/C-Comparison.png)|[Editor](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/06/D-Editor.png)|
|07 Racing Behind|[Design](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/07/A-Approved.png)|[Native](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/07/B-Native.png)|[Pair](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/07/C-Comparison.png)|[Editor](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/07/D-Editor.png)|
|08 Class Leaderboard|[Design](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/08/A-Approved.png)|[Native](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/08/B-Native.png)|[Pair](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/08/C-Comparison.png)|[Editor](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/08/D-Editor.png)|
|09 Estimated Fuel and Stint|[Design](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/09/A-Approved.png)|[Native](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/09/B-Native.png)|[Pair](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/09/C-Comparison.png)|[Editor](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/09/D-Editor.png)|
|10 Manual Fuel Confirmation|[Design](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/10/A-Approved.png)|[Native](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/10/B-Native.png)|[Pair](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/10/C-Comparison.png)|[Editor](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/10/D-Editor.png)|
|11 Next Pit Stop|[Design](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/11/A-Approved.png)|[Native](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/11/B-Native.png)|[Pair](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/11/C-Comparison.png)|[Editor](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/11/D-Editor.png)|
|12 Adjust Pit Plan|[Design](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/12/A-Approved.png)|[Native](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/12/B-Native.png)|[Pair](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/12/C-Comparison.png)|[Editor](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/12/D-Editor.png)|
|13 Automatic Pit Screen|[Design](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/13/A-Approved.png)|[Native](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/13/B-Native.png)|[Pair](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/13/C-Comparison.png)|[Editor](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/13/D-Editor.png)|
|14 Graphical Widget Gallery|[Design](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/14/A-Approved.png)|[Native](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/14/B-Native.png)|[Pair](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/14/C-Comparison.png)|[Editor](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/14/D-Editor.png)|

### Alternate states

- **05**  [Track](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/05/Track.png)
- **06**  [Track](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/06/Track.png) · [PB](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/06/PB.png) · [Full H2H](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/06/Expanded.png)
- **07**  [Track](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/07/Track.png)
- **08**  [Track](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/08/Track.png)
- **09**  [SAVE](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/09/Save.png)
- **10**  [Edited draft](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/10/Edited.png)
- **11**  [SELECT ALL](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/11/Select.png)
- **12**  [SELECT ALL](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/12/Select.png)
- **14**  [±5 s](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/14/Live.png) · [±25 s](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/14/Wide.png) · [Rejoin](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/14/Rejoin.png) · [Class](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/14/Class.png) · [Wide selected](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/14/WideSelected.png) · [Rejoin selected](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/14/RejoinSelected.png) · [Class selected](https://raw.githubusercontent.com/Lalabot77/LalaRaceAssist/65f73863d19eaef6a4da696bf866fe176b602aee/Docs/Reviews/2026-12-23_Race_Engineer_003C/14/ClassSelected.png)

## Compare in navigation order

### 05 · Racing Ahead

Check the qualified pace delta, positive signed race gap and closing estimate. TRACK exposes a different physical neighbour. The absolute pace and rating details need additional sources.

[![05 Racing Ahead comparison](05/C-Comparison.png)](05/C-Comparison.png)

### 06 · Our Car · Head to Head

RACE, TRACK and PB retain the native driver references. The main body opens the original full view. The centre lower card opens Current Stint.

[![06 Our Car · Head to Head comparison](06/C-Comparison.png)](06/C-Comparison.png)

### 07 · Racing Behind

The mirrored page shows a faster rear rival in red and an independent negative distance. The comparison grid never substitutes a physical rival for a race opponent.

[![07 Racing Behind comparison](07/C-Comparison.png)](07/C-Comparison.png)

### 08 · Class Leaderboard

Leader and own car use different emphasis. Test data includes a shortened surname and an hour-scale gap. Only the verified driver is displayed. TRACK retains the expanded physical list. Its illustrative numbers repeat on opposite sides and are unsuitable for identity validation.

[![08 Class Leaderboard comparison](08/C-Comparison.png)](08/C-Comparison.png)

### 09 · Estimated Fuel and Stint

Target remains in the title. Only the selected mode has a qualified reach. Compare NORMAL and SAVE. The last confirmation uses age without a guessed lap.

[![09 Estimated Fuel and Stint comparison](09/C-Comparison.png)](09/C-Comparison.png)

### 10 · Manual Fuel Confirmation

Compare the two illustrative drafts. Edits, reload and explicit approval use existing actions. The active reach cannot stand in for a draft preview. Both exits cancel.

[![10 Manual Fuel Confirmation comparison](10/C-Comparison.png)](10/C-Comparison.png)

### 11 · Next Pit Stop

Check the title link, switch to SELECT ALL after clearing and Behind / Our Car / Ahead exit order. Blank setup and rejoin values need separate contracts.

[![11 Next Pit Stop comparison](11/C-Comparison.png)](11/C-Comparison.png)

### 12 · Adjust Pit Plan

RETURN opens 11. A finite amount must go through MAX before ZERO. Repairs can be removed when unavailable. The service timing breakdown awaits a source.

[![12 Adjust Pit Plan comparison](12/C-Comparison.png)](12/C-Comparison.png)

### 13 · Automatic Pit Screen

An enabled simulated visit opened the overlay. It shares 11’s service body. Upper-right dismissal is reserved for the visit. There is no gallery button.

[![13 Automatic Pit Screen comparison](13/C-Comparison.png)](13/C-Comparison.png)

### 14 · Graphical Widget Gallery

Choose any full column. Selected mode returns to Overview and propagates to ordinary strip pages. Look for a priority warning above the dense strip, exact anchor ticks and a clear team marker. The rejoin panel remains explicitly unavailable.

[![14 Graphical Widget Gallery comparison](14/C-Comparison.png)](14/C-Comparison.png)

## Evidence limits

- A files are unchanged 2400 × 1600 references. The owner supplied 07 as a mirrored illustration. B is the 1620 × 1080 content region of a 1920 × 1080 WPF window. D retains the entire 1698 × 1000 editor window. A provenance line sits outside every capture. Small pointers may be visible.
- Used isolated dashboard copies on the licensed host. Replaced property inputs with fictional samples, kept the original element geometry and formulas, and reused the controlled native H2H example from 003A. Enabled idle routes for capture. In the populated copies service and fuel writes were disconnected. Traffic scale and Cancel remained local actions. SAVE, edited quantities and cleared services are separate inputs, not a recorded transaction. Session data, names, gaps and forecasts need not agree across examples.
- First-pass samples gave the unchanged Overview pit-title Boolean a string. Corrected the fixture and repeated Overview, gallery and automatic overlay checks with no corresponding log errors. The earlier detail captures use unaffected inputs. The last editor pass replaced the preview-only rendering of columns three and four with shared widgets and covered the automatic footer. The unchanged views retain their original captures.
- The reimported copy used production bindings. It showed unavailable data and the driver gate with SimHub waiting. No on-track session, replay campaign, physical tablet or candidate DLL installation. No observer-marker or fuel accuracy acceptance.

## Four verification levels

1. **Compilation passed.** Visual Studio 2022 MSBuild 17.14.60, LaunchPlugin.sln Release Any CPU, 0 warnings and 0 errors.
2. **Automated logic passed.** 464 Engineer checks, 23 Driver/Strategy, 240 H2H, 17 lane/weather/pace and message arbitration. Includes draft cancellation, correction after motion, toggles, tyre retention, repair exclusion, dismissal and new visit. A local Node probe exercised 102 JS sites and 61 assertions covering signed fight eligibility, exact-position crowding, priority, mode retention, daytime, nighttime and midnight clock formatting.
3. **Static/integration passed within scope.** 18 root definitions, 767 root items, 14 embedded widgets, 233 referenced properties in the NCalc audit, 20 local actions and 391 NCalc expressions. All original IDs preserved. Overview, 003B screens, H2H children, linked navigation, fonts, licence and notice checked against the previous checkpoint. Property Snapshot list reviewed: yes, unchanged exports and groups.
4. **Manual SimHub partial.** Licensed 9.13.11. Editor review for ten pages, selector changes, full H2H and Stint links, physical list, fuel routes and both exits, pit and adjustment return, illustrative overlay activation, four gallery choices, retention and header scales checked. Native export and reimport matched 21/21 payloads. The small window and full-size view were inspected. No end-to-end operating fuel or pit writes, real visit dismissal or race alert delivery, real day/night lighting, motion, connected timing, endurance or rapid multi-device touch sign-off. Repeated very short input pulses require device testing.

**Disposition** · RETAIN TASK 003. Owner review and separate capability decisions pending. Both TASK 002 holds remain. No production integration or release. Review asset retention before integration. Keep all review files out of the shipped dashboard.
