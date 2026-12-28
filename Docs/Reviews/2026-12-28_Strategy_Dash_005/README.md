# DASH 005 — Configuration and Utilities

**OWNER REVIEW · Cloud · Stage A only · v0.5.0**
[Programme allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8156190302) · [Acceptance #904](https://github.com/Lalabot77/LalaRaceAssist/issues/904) · [Production source register](Sources.md) · [Package hashes](SHA256SUMS.txt)

Review the layout and return paths from the illustrations. The [editable PREVIEW](Lala-Strategy%20Dash%20PREVIEW.simhubdash) contains fixed examples and local navigation only. The [editable DEV](Lala-Strategy%20Dash%20DEV.simhubdash) contains real actions, reset controls and simulated keys. **Do not operate or install either package under this allocation.** No v0.5.0 host evidence exists.

![Offline Configuration hub](images/01-Configuration.png)

## Illustration index

Each image shows the entire 1060 × 540 design and a separate 40 px evidence label. The editable SVGs lay out PREVIEW objects with fixed text, a synthetic circuit, embedded artwork and approximate font metrics. Inkscape rendered the PNGs. Values, controller states and examples are illustrative. They establish neither SimHub layout nor operational results.

|Full-size view|Editable source|What to check|
|---|---|---|
|[01 Configuration](images/01-Configuration.png)|[SVG](source/01-Configuration.svg)|Left display controls and six utility tiles. No duplicate main selector.|
|[02 Driver](images/02-Driver.png)|[SVG](source/02-Driver.svg)|Independent declutter and Shift Assist controls. Runtime qualification below.|
|[03 Session](images/03-Session.png)|[SVG](source/03-Session.svg)|Map, class colours, wind and four cards. Garage setup shown with measured fuel unavailable.|
|[04 Messages](images/04-Messages.png)|[SVG](source/04-Messages.svg)|Slot 06 uses a long label. Slot 10 is unavailable. Feedback is inactive.|
|[05 Buttons CAR](images/05-Buttons-CAR.png)|[SVG](source/05-Buttons-CAR.svg)|Original CAR layout with the host return on the right.|
|[06 Buttons DRE](images/06-Buttons-DRE.png)|[SVG](source/06-Buttons-DRE.svg)|DRE retains the original volume and communication keys.|
|[07 Buttons SIM](images/07-Buttons-SIM.png)|[SVG](source/07-Buttons-SIM.svg)|SIM retains external dependencies and unassigned buttons.|
|[08 Buttons REPLAY](images/08-Buttons-REPLAY.png)|[SVG](source/08-Buttons-REPLAY.svg)|REPLAY retains the unfinished INFO labels.|
|[09 Calculator](images/09-Calculator.png)|[SVG](source/09-Calculator.svg)|Full-width calculator and four reset areas. Static samples are independent of the live calculations.|
|[10 Track](images/10-Track.png)|[SVG](source/10-Track.svg)|Offline Data, pit loss, marker locks, pace and burn.|
|[11 Shift](images/11-Shift.png)|[SVG](source/11-Shift.svg)|Gear targets, learning samples and diagnostics. G7 remains unlock-only.|
|[12 Advanced Practice](images/12-Advanced-Practice.png)|[SVG](source/12-Advanced-Practice.svg)|Practice with both conditional controls. Track / Air links to Session Information.|
|[13 Basic Practice](images/13-Basic-Practice.png)|[SVG](source/13-Basic-Practice.svg)|Same shortcut positions on Basic. Simultaneous visibility is illustrative.|
|[14 Idle](images/14-Idle.png)|[SVG](source/14-Idle.svg)|Standby status, selected DATA, brightness and dark mode.|
|[15 Detail Practice](images/15-Detail-Practice.png)|[SVG](source/15-Detail-Practice.svg)|Current tank reserve and separate ±1 L reserve controls above the existing Fuel controls.|

## Ancestry and boundaries

Production main `a0c7a37041b4a420c2621bf3f466c76e8a8524d4` is the merge base and an ancestor of [004B draft #1018](https://github.com/Lalabot77/LalaRaceAssist/pull/1018), 11 commits ahead. The independent branch `codex/904-dash-005-utilities` starts at **da2fb1de07ad481b70d7d4a1bb253010d743b05a**. Restore the [004B pair, resource hashes and closed-host recovery record](../2026-12-26_Strategy_Dash_004B/README.md#installation-and-retention) for rollback. Retain both drafts, worktrees and conversations. No deletion, merge, deployment or release.

|Variant|Identity retained for the eventual controlled update|004B rollback package SHA-256|
|---|---|---|
|DEV|9296910c-1854-47f1-b632-cde5ed83e7fa|89f536f2862d456654cc069eaf9dc871f64a0cfeeef4e16f14797bbd3f04c1dc|
|PREVIEW|62ae84cc-aaee-51eb-ae25-59824ccada19|7a3c6f65f1574a5f2fbb6c1fb985d08c3392fd1bc3d93c7db29663ce9f251f32|

The [001 inventory carried into 002A](https://github.com/Lalabot77/LalaRaceAssist/pull/1015), [002D main](../2026-12-24_Strategy_Dash_002D/README.md), [003C Fuel](../2026-12-25_Strategy_Dash_003C/README.md) and 004B supplied the baseline. Inspected the 19 Strategy definitions and the standalone Calculator archive before assembling native objects. The ZIP packages are the editable source. No generator or build integration is needed. Root metadata and listing identify v0.5.0. Normalized ZIP separators and omitted stale native thumbnails. Preserve Roboto Regular and Bold and the existing notices. Keep all review assets outside production packaging.

## DEV interaction contract

* Main gear, existing plan landing and detail settings open the same background. Basic and Advanced each have local host screens for Main, plan, Fuel, Burn and Pit. Each of the seven utility wrappers returns to its own hub, whose RETURN leads to the original screen or mode. Direct weather, learning and shift routes return to their own main mode. No plugin mode write. The top row retains the main selectors and gear, with space for both conditional keys below the 44 px title area.
* PREVIEW opens on Configuration. RETURN leads to Idle. Use the Idle cards for the existing gallery, gear for settings and the title for Pit. The gallery uses fixed examples. Its gear and detail settings return to the labelled Practice example for the same mode or detail family, without tracking live phase. Direct Advanced conditions and Practice learning return to the exact example. DEV uses separate route IDs for each actual origin.
* Monitor and League Class toggles move to the hub. Idle retains their status, DATA and display controls. The selected dark mode and brightness come from the shared plugin. Lovely can override effective dimming. Loaded count and configuration status report roster availability separately from enabled state. The hub shortens fallback and CSV error descriptions.
* Driver Settings reads DeclutterMode and cycles it with DeclutterMode. ShiftAssistToggle operates the existing switch. ShiftAssist.State reports On, Off, Cooldown or NoData. Loss of driver samples can reset it to Off regardless of saved preference. **Saved Shift enablement cannot be confirmed independently** with these exports. [#1036](https://github.com/Lalabot77/LalaRaceAssist/issues/1036) records that gap. No new declutter, shift or persistence logic.
* The parent lacked contingency buttons. The new Fuel header uses StrategyContingencyRemove1L and StrategyContingencyAdd1L with the DATA control's eligibility gate. The original tank RES and Fuel LIVE/SAVED selection remain. The shared action can switch contingency to litres and clamps at 0 and 20. No replacement of the pit-window graphic. Shelved Pit, report and AutoPit remain unchanged except revision text. Burn Exit stays navigation-only. Never restore or dispatch the legacy conflicting FuelRemove1 / BurnDisplayToggle pairing.
* The original Advanced LaunchToggle visibility and enable expressions govern the new LaunchMode key. The popup retains its original overlay trigger, definition and cancel action. Launch, H2H with all three children, and Rejoin widget bytes are preserved. H2H filenames match reference case. [#1035](https://github.com/Lalabot77/LalaRaceAssist/issues/1035) records the inherited duplicate Track and Delta instance ID and same screen ID in separate files. All new host instances have unique IDs.
* Track Data uses SessionType 100 or 200 and OfflineDataModule_Toggle. The original automatic TrackLearning overlay is unchanged. The manual utility uses the same production data group, a renamed Offline Data control, retained locks and a separate local RETURN. Omitted the blank inert hit region. ShiftLearning retains its bindings and all operational actions including ShiftAssist_Unlock_G7. The host replaces two mode-dependent production exits. Themed labels, larger lock targets and button faces preserve gear coverage.
* Button Box uses Strategy's StreamDeck.djson and its resource bytes directly. Only resource filename case was normalized. All four local tabs, 56 buttons, 15 simulated-key flags, ATSR_Hub light and wiper dependencies and placeholders are intact. The host maps the painted BACK region and a separate RETURN to the hub. No key test. The original FuelCalculator.djson and class sidecar come from Lala-Fuel Calculator.simhubdash. Strategy's older inline screen and Tools placeholder are distinct. The owner widget has four resets and no internal screen jumps. Its negative title offset is retained under the host heading. PREVIEW freezes these views, removes actions and keys and retains local tabs.

## Session and message bindings

RaceStats uses the original GeneratedMapItem settings, class overrides, opponent and player styles. The wind image follows the source WindDir + 180 expression. A larger frame and a game-running gate replace the old map bounds. No classification or forecast logic. The two session labels use SimHub SessionTypeName and LalaLaunch.SessionTypeName. A separate event title is unverified. Time and lap limits and time left remain. PlayerClassOpponentsCount stays separate from Race.PlayerClassFieldSize. Nonpositive class sizes and unavailable SOF are withheld.

The current session rubber property follows accepted Main instead of the legacy fixed Sessions01. Track wetness, precipitation, road and air temperature, humidity, wind direction and speed remain. Car model, setup filename, gear stack, max litres, live refuel rate and player compound use existing source fields. The 003C gauge eligibility checks separate garage setup from measured telemetry, including measured zero and observer withdrawal. Unknowns show --. Verify raw units, class scope, garage validity and time formatting natively.

[CORE 027 / 027A #1032](https://github.com/Lalabot77/LalaRaceAssist/pull/1032) at `e860ca797724ba321bd2574bf1ca20b50279c7bc` is a separate dependency. For each NN from 01 to 10, the DEV button checks `LalaLaunch.Pit.CustomMessageNN.Name` for nonblank string and `.Configured` for boolean true. It calls only `LalaLaunch.CustomMessageNN`. Missing or invalid inputs fail closed. Labels normalize space, reduce font and ellipsize long names. Slot numbers stay visible. Configured means a nonempty message in settings. Editing and all dispatch safeguards stay in the plugin. Pit.Command.Active, DisplayText and Severity supply transient feedback. No body export, readiness or delivery claim.

## Verification and limits

1. **Compilation** outside scope. No plugin, project, DLL or solution changes.
2. **Automated logic** passed 14 dashboard fixtures and [candidate checks](verify.py) with [synthetic state tests](verify.cjs). 210 distinct JS expressions across the shared pages and reserve, 100 slot cases, 768 Main phase cases, 799 home bindings with three missing/zero sets, 103 field cases and 726 Fuel combinations. The 003C tests use current detail expressions and their matching 48 historical examples and gauge for 21 service steps. The 004B suite uses the current tank, Pit and report with 149 expressions and 76 expectations.
3. **Static integration** passed CRC, case, references, role indexes, package identity, scoped navigation, host return and control bounds, widget comparisons, action mapping and PREVIEW isolation. DEV has 14 definitions and 98 reachable interactive pages. PREVIEW has 18 and 172. The original 003C and 004B Python checks stop on backslash PREVIEW ZIP paths on Linux. Both passed with paths normalized in memory. The older Fuel service frame expected 20 L WILL ADD. The protected 004B frame correctly retains 12 L TO GO after 8 L delivered. Both fixtures and the parent text comparison are retained.
4. **Manual SimHub** not authorised or performed. No candidate DLL, licensed renderer, replay, connected test, physical interaction or persistence evidence. No installed v0.5.0 copy verified.

The advisory contract command exits 1 with 27 error groups, 26 warnings and 21 information groups. Six production errors remain across #943, #944 and #950. DEV adds the unchanged #943 Launch popup and 20 metadata names absent on this branch. The latter were checked against the #1032 registration loop separately. Case warnings in Launch and Track Learning and the unqualified pit-loss fallback remain. Keep #960, #1016 and #1017 open. Property Snapshot list reviewed: yes, Pit and ShiftAssist grouping is unchanged. Internal-only documentation impact. No log, tooltip, driver, release guide or production contract change.

Run from this folder in a trusted checkout with Python 3, Node and the #1032 Git object available.

```sh
python verify.py
python ../../../Tools/Audit-Dashboard.py *.simhubdash
python ../../../Tools/Audit-Dashboard.py --contracts --details *.simhubdash
python -m unittest discover -s ../../../Tools -p test_dashboard_contracts.py
```

## Proposed next allocation

Stop for Stage A owner review. After CORE 026J releases UKSIM, request separate DASH 005A authority for disconnected native construction and qualification. Follow the [retention preflight](../../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md#development-dashboard-retention). Verify installed 004B identities, owner edits, closed-host backups and recovery first. Preserve both versions on conflict. Protect production, Engineer, settings, profiles and the installed DLL.

1. Inspect both PREVIEW mode routes, real WPF font fit, dimming, clipping, scaled widgets, Shift lock edges, map and all overlay priorities. Save, reopen, export and reimport in isolation. Check resources, fonts, metadata, IDs and the fixed-data isolation audit again.
2. Inspect DEV without dispatching any command, key or reset. Verify background touches, StreamDeck BACK, Fuel header, nested returns, two independent clients and shutdown restoration. Verify missing metadata disables buttons. Separately authorise any combined build and DLL deployment. CORE 027A verified discovery and live edits on 9.13.11. Both catalogue types remain System.Object. Check native NCalc and JS boolean/string compatibility, long labels, edits, feedback expiry and withdrawal before operational use. No catalogue change is requested.
3. Preserve CORE 024B–D and STRATEGY 020A combined guidance dependencies. STRATEGY 020B remains deferred. Reserve live, replay, intervention timing, command effects and learning persistence for later explicit authority. Only after approval retain matched DEV/PREVIEW exports on the host and verify byte equality with it closed. Stages B–D, production acceptance and merge remain unallocated.
