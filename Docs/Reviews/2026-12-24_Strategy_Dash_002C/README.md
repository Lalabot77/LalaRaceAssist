# TASK 002C — DASH — Complete Main Screen Presentations

**BLOCKED for UKSIM access** · Existing local conversation · [#904 owner disposition](https://github.com/Lalabot77/LalaRaceAssist/issues/904#issuecomment-8034124025) · [#881 exclusive allocation request](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8034119610) · [Draft #1018](https://github.com/Lalabot77/LalaRaceAssist/pull/1018)

[Open the 24-page Basic and Advanced comparison](Main-screen-pairs.pdf) · [Editable native development package](Lala-Strategy-DEV-002C.simhubdash) · [Accepted pilot](../2026-12-24_Strategy_Dash_002B/README.md)

The owner accepted the [002B design at f2c5baeb](https://github.com/Lalabot77/LalaRaceAssist/blob/f2c5baeb1e2136900d1ba434cded6cb945ae1bda/Docs/Reviews/2026-12-24_Strategy_Dash_002B/README.md), including the card treatment, four and nine tile layouts, separate pushbuttons, instance-local navigation and information refinements. This continuation adds 24 pairs of phase presentations to the same two homes. All 002B evidence remains intact. No production release or installation has taken place.

**Use the PDF for review.** Each page presents Basic above Advanced. The PDF uses the package coordinates, native field definitions and illustrative values. It approximates typography, borders and the gear icon. The examples are independent of each other. They establish the intended layout only. These are static drawings, without SimHub rendering or live telemetry. The native file has **real controls with real service actions** and contains no example data.

## What the driver sees

|PDF pages|When|Basic priorities|Advanced additions|
|---|---|---|---|
|1–2|Practice or qualifying garage|Conditions, stored profile, learning samples and endurance. Qualifying leads with laps remaining.|Fuel basis, profile lap, timing, confidence and condition history. No physical traffic.|
|3|Race garage or pre-grid|Start target against measured or valid setup fuel, selected plan, total, margin and conditions.|Contingency −/+ invokes the existing one-litre adjustment actions. Only the recommendation changes. MFD and the advised fill stay separate.|
|4|Practice running|Current lap, timing, endurance, samples and shift learning.|Stint pace, conditions and profile references.|
|5–8|Solo or open qualifying, flying lap or outlap|Timing, endurance and pace. Only open qualifying displays nearby cars.|Separate ahead and behind gaps. A missing or wrong-side gap is withheld. Unknown qualifying type on an outlap shares the traffic-free layout.|
|9|Practice or race outlap|Timing, conditions, fuel range and pace.|Pit debrief with a validity gate. The title follows the session.|
|10–13|Race estimate pending, no stop, one stop or multiple stops|Withhold the decision until classified. No stop leads with finish margin. One and multiple stops lead with range, the pit window, the next fill and the driver request.|Burn source, reserve, selected forecast, position and post-stop margin. A negative margin after a planned stop can still imply another stop.|
|14|Last lap likely, time expired or leader finished|Keep the player's fuel decision visible while racing continues.|Use the leader-finished title on 850. Personal results require player finish evidence.|
|15–20|Entry, lane, approach, service, departure and exit|Entry cue, speed, box distance, service progress and rejoin context take priority over race estimates.|Distinguish measured fuel, latched target, added fuel, remaining fuel and exit prediction.|
|21–22|Player finish or session complete|Results, best laps, remaining fuel and average burn. Non-race sessions show a timing and learning summary.|Class and overall field sizes, class winner, gap and fuel sample count. No operating row.|
|23–24|Observer or unsupported context|Withhold driver calls and commands. Show the available session and activity labels.|Same safe state. Mode and settings remain accessible.|

Idle, Configuration, grid, start ready and formation continue from 002B. The Basic grid and formation footer now places the MFD request beside the conditions. Start and total requirements still use the existing StrategyDash and PreRace results. No formation allowance is added by the dashboard.

## Native structure and authority

- Both homes use identical visibility functions under SessionType and ActivityPhase. There are 26 conditional layers per home including grid and formation. The shared Idle background handles a stopped game. Select a layer in the hierarchy to edit it, then restore its visibility binding and editor state. The editor initially shows Unavailable. The locked full-size background prevents overlap.
- There are 20 root screen entries. Two homes and two shared backgrounds support fourteen menu destinations including the plain menu in each mode. The two additional entries are automatic pit and rejoin overlays. Local navigation uses explicit GoTo targets and a dedicated RETURN. The H2H and Shift Learning routes highlight their menu positions. Full detail pages remain separate work.
- The four pushbuttons retain the existing tyre, refuel, DATA and source actions. Source stays disabled when refuel is off. The original AutoPit and Rejoin Assist interventions and their two widgets are carried forward with driver gates. The pit cancel remains MsgCx. Unassigned key simulation is off. Automatic overlays, cancellation, re-entry and interaction with finish states need runtime evidence. LaunchScreen and the unresolved launch action remain outside this main-screen change.
- The race estimate follows the 400/410/420/430 catalogue. Fuel.PitWindowState and Fuel.PitWindowLabel own the stable decision. SelectedOpeningLap and SelectedClosingLap only describe a forecast. Unsupported zero or inverted ranges show dashes. Fuel.Refuel.NextText and Valid govern the next service. PitSvFuel with dpFuelFill describes the request. Fuel.Delta.AfterStop.Selected is plan-based. It is not a measurement of the completed stop.
- Fuel.LapsRemainingInTank is shown only with positive measured fuel and a stable burn basis. Setup fuel is explicitly labelled in eligible pre-green views. The live timing examples depend on iRacing lap-time channels. No range, pace, race classification or formation math is recreated. The profile card displays the stored reference and sample count. Fuel-model readiness is a separate signal.
- Session finish and a player snapshot suppress routine service guidance. When 850 hides ordinary pit activity, Pit.Box.Active, RejoinCurrentPitPhase and OnPitRoad retain the physical context. This is a presentation rule to verify. The numeric pit phase mirror, transition timing, stale withdrawal, finish snapshot availability and observer recovery are still runtime gates. The two automatic overlays retain separate SimHub trigger expressions.
- Field contracts are documented in the [parameter inventory](../../Internal/SimHubParameterInventory.md), [dashboard integration](../../Subsystems/Dashboard_Management/Dash_Integration.md) and [pit controls](../../Subsystems/Pit_System/Pit_Commands_And_Fuel_Control.md). The [construction standard](../../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md) governs import and export.

## Verification

Run from the repository root with Python 3 and Node installed.

```text
python Docs/Reviews/2026-12-24_Strategy_Dash_002C/verify.py
python Tools/test_dashboard_contracts.py
python Tools/Audit-Dashboard.py Docs/Reviews/2026-12-24_Strategy_Dash_002C/Lala-Strategy-DEV-002C.simhubdash
python Tools/Audit-Dashboard.py --contracts Docs/Reviews/2026-12-24_Strategy_Dash_002C/Lala-Strategy-DEV-002C.simhubdash
```

|Level|Result|
|---|---|
|Compilation|Skipped. No C#, project, plugin DLL or production asset changed.|
|Automated logic|14 dashboard tests passed. [Package checks](verify.py) and [expression tests](verify.cjs) verified 768 selection cases, 702 JavaScript binding sites against null, undefined and zero, and 11 targeted field cases. These use mocked reads.|
|Static and integration|Three definitions, 4,825 native items, 1,174 bindings, two overlay triggers and two licensed Roboto fonts. The 474 NCalc expressions including both triggers parsed with NCalc 3.1.0.0. Package structure, local routes and the version manifest passed. The full audit retains six existing errors, 23 warnings and 16 informational findings outside the candidate. No 002C finding. Property Snapshot list reviewed: yes, the existing property groups are unchanged.|
|Manual SimHub|BLOCKED pending exclusive access. No 002C import, editor round trip, WPF, physical device, restart, automatic phase transition or service-command result. No replay or connected test. The pilot's two-window evidence applies only to its tested revision.|

## Installation record and next checkpoint

The package contains the editable native definitions, resources, fonts and notices. It was assembled from the saved pilot in the isolated worktree. A native re-export is pending. The installed plugin identity and host baseline must be checked again when a slot is granted. No 002C template has been installed.

- Package **Lala-Strategy-DEV-002C** v0.2.0 · ID `627017ac-ad7a-53a4-b3e4-ff80b347f05d`
- Archive SHA-256 `67d3849a77e5db935ccf028c37bf2ba017d3ad69f2e18f6aefca043dd780bfad`
- Main editable definition SHA-256 `e83a2470a45ce468186ee513e0ef47516fa297510e91ae0aa93e0017749a608e`
- Source pilot `f2c5baeb1e2136900d1ba434cded6cb945ae1bda` · production baseline `f32564950c124cf0f3991f567d3dce7843625754`

After exclusive allocation, compare the closed host and preserve any existing owner edits. Import under the unique name, test offline, save, reopen and compare the actual native export including font and widget dependencies. The owner's retention exception covers only the latest matching development dashboard under DashTemplates. Record its installed hash and plugin dependencies. Restore unrelated state and preserve all production packages, settings, profiles, other candidates and the installed DLL. Release the slot at review. Retention does not authorize a production replacement or merge.

**RETAIN** draft #1018, the worktree, the accepted pilot and the existing conversation. No connected testing or replay campaign.

RETURN TO: Lala Dashboard Development
