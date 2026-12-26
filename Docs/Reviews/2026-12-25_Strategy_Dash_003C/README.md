# DASH 003C — Fuel Gauge Implementation and Native Verification

**OWNER REVIEW · v0.3.1 · UKSIM released** · Existing DASH 003 · [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904) · [draft #1018](https://github.com/Lalabot77/LalaRaceAssist/pull/1018) · [Allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8063572899) · [Release](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8063960467)

[19-page illustrated review](Owner-review.pdf) · [DEV with real controls](Lala-Strategy%20Dash%20DEV.simhubdash) · [PREVIEW with local navigation only](Lala-Strategy%20Dash%20PREVIEW.simhubdash) · [Native image register](#native-image-register) · [Checks](#verification)

Review the measured boundary, full-height colour comparisons, WILL ADD versus TO GO, and small text on pp. 2–6 and 18. **Red and green are fixed examples only.** DEV withholds both comparison layers and the above-capacity reference until Strategy provides a comparable protected requirement. The approved [main screens](../2026-12-24_Strategy_Dash_002D/README.md) remain unchanged.

![Native fixed service example with 20 litres measured and 12 remaining](images/Service.jpg)

## Reading the rail

The revised Option A replaces the inert slot from [003B](../2026-12-25_Strategy_Dash_003B/README.md). The [legacy audit](../2026-12-25_Strategy_Dash_003B/Gauge.md) and [service investigation](../2026-12-25_Strategy_Dash_003A/Service.md) explain why the old setup fallback, full-height command and local fuel requirement were excluded.

|Element|Input, validity and interpretation|
|---|---|
|Level, maximum and fractions|A driver-qualified finite Telemetry.FuelLevel in 0…Fuel.MaxTank is blue. Genuine zero preserves a white baseline. Quarter, half and three-quarter marks stay fixed. Unknown or out-of-range measurement withdraws the live scale and level. The positive permitted cap is used once.|
|SETUP|Garage activity 10, non-driving, Fuel.Setup.FuelLevelValid and finite nonnegative Fuel.Setup.FuelLevel permit an amber setup figure. The block also requires a positive cap and setup within capacity. Setup never substitutes for measured zero.|
|Expected addition before service|A selected, valid request with a coherent space-limited addition permits violet to the existing Fuel.Pit.FuelOnExit. Measured blue covers the bottom portion. No second stack on departure, exit or outlap.|
|Service|Stall or box evidence withdraws the fresh request block. Require Pit.Box.Active, selected fill, positive bounded Fuel.Pit.Box.WillAddLatched, bounded AddedSoFar and valid WillAddRemaining within available space. Draw the remaining segment immediately above the blue boundary by scaling its pixel height. Clip at the physical top. No derived exit-fuel quantity, requirement, strategy margin, smoothing or dashboard latch.|
|RES|Fuel.Contingency.Litres with identified source and driver or setup context. A text quantity only. It adds nothing to the physical level.|
|WILL ADD|Fuel.Pit.WillAdd under measured, MFD and space checks. Read dpFuelFill and PitSvFuel for intent and validate against Fuel.Pit.TankSpaceAvailable. Accept a confirmed disabled zero. Do not relabel remaining delivery as WILL ADD.|
|Outcome|Observer, unavailable and disconnected contexts suppress driver content. A player finish switches to the existing snapshot card. Pit exit uses the recognised debrief for delivery and the current tank for guidance.|

The passive `StrategyFuelTank.djson` is a one-screen widget embedded in the DEV archive. Definition `d13ade2e-d738-5c8a-af61-b907da3c6bb8`, instance `3360f8ea-68fa-531c-8862-d840f2837dfa` on `Shared Fuel detail`. Its 28 named text and rectangle elements are in paint order. The shared background owns one instance at (941,47), 112 × 484, native scale one. Volume occupies 106 × 344 with fixed marks at local y 146, 232 and 318. `Compare.Uncovered` and `Compare.Surplus` are dormant, hidden surfaces. No touch target, operational action, script extension or mutable shared state. Copy the definition with its font resources and give any future instance a unique ID. No other dashboard was migrated.

### Interpreting the comparisons

* A 60 L tank starts at 12 L, with 32 L required including reserve. Requests of 10, 20 and 30 L give the fixed examples on pp. 3–4. The uncovered section is red from 22 to 32 L. The exact example ends in violet at 32 L. The surplus is green from 32 to 42 L.
* With 48 L on board and 59 L required, the MFD asks for 20 L. WILL ADD is 12 L. The feasible surplus is 1 L. The existing AFTER REQUEST NORM margin is +9 L because that export uses raw intent. ABOVE SPACE flags this difference. A thin 1 L band needs a device check. In the multi-stop illustration the fixed 107 L NORM reference exceeds capacity. SAVE is selected and has its own margin. Neither the arrow nor the colour sections are live claims.
* At 12 L entry with a 20 L latch, an 8 L delivery leaves 20 L measured and 12 L to go. WILL ADD remains 20 L if the original request still fits. In the edited-request test a 15 L request changes the footer while the plugin countdown still reads 12 L. This describes the published latch, with no assurance of eventual delivery. On deselection the violet segment clears. Measured fuel remains. Invalid progress never reuses the raw request as remaining service.

## Verification

|Level|Evidence and limits|
|---|---|
|Compilation|Skipped. Dashboard-only change. No plugin build, DLL installation or shared source edits.|
|Automated logic|[Python](verify.py) and [Node](verify.cjs) checks passed on the final archives. 768 main phase cases, 799 home expressions under three input sets, 103 field cases, 726 detail combinations, 118 distinct detail expressions and 48 fixed detail views. [Synthetic fixtures](examples.json) plus 21 service steps, early stall, edited MFD, missing progress, bad cap, falsy inputs, measured zero, setup validity, gridding, departure and final-state assertions. No plugin logic test or simulator command.|
|Static integration|ZIP integrity, package identity, roles, original mains and automatic overlays, action bounds and separation, disabled hit regions, 93 detail and 25 widget property keys with overlap, 16 named action registrations and local routes checked. All 102 PREVIEW screens reachable with 406 local GoTo buttons, zero operational actions, executable formulas, scripts or telemetry bindings. Contract audit retains six errors, 23 warnings and 16 information groups outside both candidates.|
|Manual native|SimHub 9.13.11, licensed UKSIM desktop, waiting for data. DEV opened, saved, closed, reopened and exercised at 800 × 408 WPF. Both Fuel parents were entered using the renderer’s next-screen control because standby has no running fuel tile. For each mode tested Fuel → Settings → Fuel → Analysis → Settings → Analysis → Fuel → originating main. Confirmed read-only inhibition. PREVIEW opened in the editor and rendered all 24 fixed Fuel examples and two Analysis examples, including local dismissal. Declined saving PREVIEW editor state to retain its inert source. Both exported through Dash Studio. No live event, connected data, operational fuel action or reset issued.|

### Interaction and outstanding gates

The [003B binding table](../2026-12-25_Strategy_Dash_003B/README.md#commands-and-feedback) still applies. Verified `Pit.FuelControl.CycleData`, direct `SetPush`, `SetNorm` and `SetSave`, the actual selected state, AUTO/MAN/OFF/STBY presentation, MFD toggle, ±1 L, `Pit.FuelSetMax` as **MAX / ZERO TOGGLE**, and separate ZERO by registration, expression and package checks. No dispatch. Verified five independent reset mappings for stint, session, rolling averages, maximum and minimum. Analysis dismissal has no stored command or binding. Settings and RETURN use local parent IDs. Command feedback was exercised with synthetic data. Live arbitration, dispatch effects and reset isolation at the plugin remain open.

Preserve all 002D and 003B gates. Physical tablet and phone legibility, browser rendering, simultaneous Basic and Advanced clients, restart persistence, role recovery, active main-to-detail transitions, overlay priority, class and timing validity, mixed-tick freshness, live zero and cap accuracy, edited or interrupted service, input latency and operational command outcomes remain unaccepted. The smaller view on p. 18 is a scale illustration. PREVIEW uses fixed native primitives evaluated from DEV geometry, with explicit illustrative comparison bands. Populated examples cannot establish live widget behaviour.

Strategy Dev still owns matched per-rate margins, validity and common update identity, protected requirement and reserve by basis, feasibility and service-aware exit quantities, setup endurance and lifecycle validity. Pit Control owns a genuine one-way MAX. Keep those changes separate. No calculation inferred from a displayed margin, no Fuel Calculator work and no production approval.

### Retention and recovery

Branch `codex/904-dash-002b-native`, reviewed and rollback source `22bb217e75e70d211eb5f37b40c62b0b07690270`. Main `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`. [002D](../2026-12-24_Strategy_Dash_002D/README.md) was the last installed pair. All 73 previous files matched before replacement and were privately preserved. Both new installed folders are retained with editable root definitions in the packages and private source copies. Native editing is authoritative. No ongoing generator.

|Installed v0.3.1|Dashboard ID|Root SHA-256|Review archive SHA-256|
|---|---|---|---|
|Lala-Strategy Dash DEV|`612702d8-d9f8-447d-823e-7e8d66007998`|`9d2b291f9bc56127bdd251388dab785813fe17fd76a6054b79686437ce1805d0`|`ddaaa76ec057417f3f4b81638921606dd8f991d5d6832c3cc49359bd6495dbc3`|
|Lala-Strategy Dash PREVIEW|`62ae84cc-aaee-51eb-ae25-59824ccada19`|`87b3480d3d20d0e0726e40fd9ebab4c12ce7ca72d29a8c4aadb5ea3fcd6e6af2`|`64ffac6b56d7e3912d59a587ac022c70f5bfa4ecbdbd61ec184030e125fc7040`|

* DEV save replaced dashboard ID `217e7680-75d2-4f5a-b2c7-1e12dab0cdfd` and omitted zero radii and default AutoSizeScale 1. Screen IDs, bindings, controls and the widget survived. Widget SHA-256 `d927a7a11ec1a3c082e56299f738d173db4264354839f67091c79e734432fe5b`. The full 68-member native archive `a8751abc897630ae664ea133f3600f59cb22b2d507479b5ae6a3c26e06d8de23` is retained privately. The public review has 35 identical members including 23 native thumbnails. It excludes 33 additional host fonts. Roboto Regular and Bold and licence remain.
* PREVIEW is the full nine-member native export, identical in content to the offline candidate. The old main labels still identify v0.2.2. From standby tap the heading for the Fuel series, the card area for next and the title for previous. ANALYSIS and RETURN FUEL link paired fixtures. The painted controls never operate the plugin.
* Installed LaunchPlugin.dll 1.1.0.0 SHA-256 `3c8f809fb5e8b79c15c1bcd7dec1503be222c5972f3f178d0a1ae24e7a406216`, unchanged. DEV targets the reviewed plugin contracts. PREVIEW has no plugin dependency. Logs confirmed initialization and shutdown with no warning or error level entries. An informational idle strategy rejection for absent valid lap time remains.
* All 68 + 9 native members matched the closed host. Retained 81 files including four DEV backups. Restored 22 verified session changes with post-test versions held privately. All 3,303 monitored entries outside the pair matched, including the DLL, settings, profiles, production and 76 Engineer files. The separate property snapshot matched. Production archive SHA-256 `d257ca3f138e676a98d1ad7c1352d53f6fed84d35d0b1709abed07e9db5cc673` unchanged. No merge. Preserve owner edits and compare current identities before any later update under fresh allocation.

## Native image register

All images below are v0.3.1. The three editor captures show the native structure. All others use 800 × 408 WPF. DEV is disconnected. PREVIEW values are illustrative throughout. A pointer or renderer chrome may remain visible. None demonstrates command acceptance.

|Image|Context and expected reading|
|---|---|
|[fuel-edit](images/fuel-edit.jpg)|DEV • Basic fuel in the editor. The tank fits its rail at 100%. Dynamic content is at authoring defaults.|
|[reopen](images/reopen.jpg)|DEV • Basic reopened in Dash Studio with its original layout and mode controls.|
|[dev-basic-fuel](images/dev-basic-fuel.jpg)|DEV • Basic Fuel after returning from Settings. The offline fuel surface is read-only.|
|[dev-analysis](images/dev-analysis.jpg)|DEV • Fuel opens Analysis. Unknown history suppresses reset targets.|
|[analysis-settings](images/analysis-settings.jpg)|DEV • Settings opened from Analysis. RETURN targets that Analysis parent.|
|[basic-return](images/basic-return.jpg)|DEV • Fuel RETURN restores Basic standby.|
|[advanced-return](images/advanced-return.jpg)|DEV • Fuel RETURN restores Advanced standby.|
|[preview-editor](images/preview-editor.jpg)|PREVIEW • Editor shows standby with review navigation.|
|[Request](images/Request.jpg)|PREVIEW • NORM selected. A 20 L addition reaches the illustrated 32 L requirement.|
|[Under](images/Under.jpg)|PREVIEW • Red 10 L shortfall above measured and expected fuel.|
|[Over](images/Over.jpg)|PREVIEW • Green 10 L surplus above the same requirement.|
|[Service](images/Service.jpg)|PREVIEW • 20 L measured. 12 L left to deliver. WILL ADD still reads 20 L.|
|[Cancel](images/Cancel.jpg)|PREVIEW • 20 L remains measured, MFD off, latch withdrawn.|
|[Limited](images/Limited.jpg)|PREVIEW • Raw 20 L request, only 12 L fits. The physical graphic stops at 60 L.|
|[Empty](images/Empty.jpg)|PREVIEW • A genuine 0 L keeps its scale and has no blue or setup fill.|
|[Garage](images/Garage.jpg)|PREVIEW • 42 L of validated setup fuel drawn in amber and explicitly labelled.|
|[Multi](images/Multi.jpg)|PREVIEW • 107 L is the fixed NORM reference. SAVE is selected. The tank stays at 60 L.|
|[Exit](images/Exit.jpg)|PREVIEW • 20 L delivered, 32 L on board, no second addition.|
|[Observer](images/Observer.jpg)|PREVIEW • Observer suppresses every quantity and all operations.|
|[Result](images/Result.jpg)|PREVIEW • Finish snapshot retained on the card. Current tank withdrawn.|
|[Formation](images/Formation.jpg)|PREVIEW • Pre-green plan asks for 10 L. MFD 20 L, WILL ADD 18 L.|
|[NoStop](images/NoStop.jpg)|PREVIEW • PUSH selected. On-board comparison, no pending addition.|
|[Practice](images/Practice.jpg)|PREVIEW • LIVE selected, authority pending, profile burn and live pace.|
|[Qualifying](images/Qualifying.jpg)|PREVIEW • Five fuel laps and ten minutes compared with eight minutes left.|
|[Saved](images/Saved.jpg)|PREVIEW • SAVED with profile sources and unmatched margins pending.|
|[Invalid](images/Invalid.jpg)|PREVIEW • Unclassified race. Physical tank remains, strategy results withheld.|
|[Offline](images/Offline.jpg)|PREVIEW • Disconnected. Quantity withheld and controls read-only.|
|[QualGarage](images/QualGarage.jpg)|PREVIEW • Setup and session limit retained, unsupported duration withheld.|
|[Final](images/Final.jpg)|PREVIEW • Five litres with a small on-board margin difference.|
|[Approach](images/Approach.jpg)|PREVIEW • Box 125 m away with advice, raw request and space-limited addition.|
|[Analysis](images/Analysis.jpg)|PREVIEW • Practice with accepted rolling history and live basis.|
|[Building](images/Building.jpg)|PREVIEW • Two accepted samples. Stint cleared independently.|
|[Burn](images/Burn.jpg)|PREVIEW • Full rolling windows, separate stint and session counts, both endurance limits.|
|[Partial](images/Partial.jpg)|PREVIEW • Building windows and cleared maximum. Only optimistic endurance remains.|

RETAIN draft #1018, branch, worktree, private recovery material and existing conversation for owner review.

RETURN TO: Lala Dashboard Development
