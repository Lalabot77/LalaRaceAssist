# DASH 008B · Technical verification record

**Offline implementation · OWNER REVIEW · Operational HOLD**

## Identity and rollback

DASH owns presentation, view eligibility and navigation. CORE owns command authorisation and measurements. STRATEGY owns fuel calculations. This changes behaviour only inside the distinct development package. No production package, release manifest, plugin, profile, logger, new action, export, setting or learning path changes.

|Input|Pinned identity|
|---|---|
|Racing DEV base|45f21c8593c88928b2bfa54a5d31a7d067cba1ec|
|[005B #1038](https://github.com/Lalabot77/LalaRaceAssist/pull/1038) · actual input|f131ae38f27cd1f057ccb516c9a5b3d8ddf0389e · SHA256 7541619f8aae9dbb6ab611cd13439db584e4738ce219f2848aea57c5f39ad832|
|[005C #1053](https://github.com/Lalabot77/LalaRaceAssist/pull/1053) · header and identity comparison only|823b30086fc700db30fc72b3b062d4f64e040519 · SHA256 6d961b176ffa40011862be62262c122b32817504926470f6ea0b1197e2cc7845|
|Production Strategy v1.1.1 preserved|SHA256 d257ca3f138e676a98d1ad7c1352d53f6fed84d35d0b1709abed07e9db5cc673|
|008B DEV v0.8.2|a29266d0-4977-5fa5-b94f-4461e288a5fb · native schema 2 · recorded export family 9.13.11 · [checksums](SHA256SUMS.txt)|

Maintain the preceding accepted DEV until supervised qualification. The 005B archive and [assembly source](assemble.py) reproduce the development copy. The ZIP holds editable definitions. Native save, re-export, actual installed identity and recovery remain unverified.

## Verification

1. **Compilation** is inapplicable to this asset-only task. No plugin build or installation. The Windows results in [020D](https://github.com/Lalabot77/LalaRaceAssist/issues/1074#issuecomment-8294880842) apply to its pinned inputs only.
2. **Automated offline checks** passed. [Results](Results.txt) give exact counts. The fixture compiles saved JS in Node and runs a subset against isolated property maps and per-formula state. It never evaluates an action. It checks contact rectangles, all covered non-overlay root buttons, parent widget gates, no-fallback fields on new buttons, role and replay denial, stale or mixed revisions, unknown versus zero, both forecast withdrawal and independent actuals, missed and repeated stops, clock rollback, identity loss, dismissal, control modes, long IDs, crowding, and warning-covered expiry. All 18 service names were observed. All 23 frames fit in Chromium. The repository contract auditor's 16 self-tests passed independently.
3. **Static and integration** gave mixed results. ZIP CRC, root name, sidecar, dimension, archive membership, linked resources, routes, structural audit and JS parsing passed. All 113 previous root IDs, original Basic and Advanced destinations, limiter and dimmer stacks, Rejoin, Launch and Track overlay definitions, and 22 tank items outside their bindings matched 005B. Of 25 members, only the root definition, its metadata, StrategyPit and StrategyFuelTank changed content after name normalisation. All other dependency bytes survived. The expanded contract audit below remains red.
4. **SimHub runtime** was not exercised. Cloud cannot establish import, actual property types, missing-provider behaviour, hidden-layer refresh, touch capture or release, action success, cross-widget JS isolation, NCalc evaluation, priority, timing or native font fit. No real telemetry, connected transmission, deployment or operational acceptance. See the [Windows card](Windows.md).

### Contract audit exceptions

Running the repository audit with both 005B and 008B in addition to the manifest returned exit 1. Across that combined run there were nine error groups. Six concern existing manifest assets, including missing launch actions, obsolete predicted gaps and a traffic version mismatch. 005B adds one launch error. The candidate adds the same inherited launch-widget error and the expected unintegrated service dependency.

* The inherited dashlaunchpopup calls LalaLaunch.ToggleLaunchMode. No registration on this DEV base. The entire unrelated launch widget is preserved. Do not rely on that contact.
* Fuel.Service.Revision is absent on DEV. The full optional service family belongs to [#1079 at 732bd8cb](https://github.com/Lalabot77/LalaRaceAssist/blob/732bd8cb1c1d38184e86bbad37a03da70a449d0b/Docs/Subsystems/Strategy/Fuel_Service_Guidance.md). Computed plugin and native telemetry prefixes account for two unresolved groups. An independent check of [183 observed names](Observed.txt) found 154 LalaLaunch reads, 136 registered on DEV and exactly the 18 pinned additions. Untaken paths and native providers still require inspection.
* Three inherited candidate warning groups concern TrackLearning property case and verbose publication, and launch RPM case. Five informational groups concern external providers or a native name. The contract audit is separate from syntax tests. No ignore rules or registration aliases were added.

## Dependencies and limits

|Owner|Consumer contract and remaining work|
|---|---|
|STRATEGY 020A|Positive, unchanged Fuel.Guidance.Revision with READY and the selected Runtime row status. Before service use Fuel.Delta.LitresWillAdd with Push, Save or no suffix. Explicit STBY uses Norm. On departure wait for a later revision and current tank agreement before Current. This is a conservative display guard. A synchronised sample identity would remove the residual polling ambiguity. Published tenths determine 020A zero.|
|STRATEGY 020C · 18 fields|Fuel.Service prefix. Revision, Visit, State, TankLitres, RequestState, RequestedLitres, DeliveredValid, DeliveredLitres, ProjectionValid, RemainingLitres, ExitFuelLitres, GuidanceRevision and the six ExitMargin fields Push, PushStatus, Norm, NormStatus, Save, SaveStatus. Bracket service reads with matching positive revisions and a local Visit. Never equate Visit with StopIndex. A stable matched GuidanceRevision and VALID or DEGRADED row qualify a margin. DEG overrides sign colour. Require manual ownership and ESTIMATING for projections.|
|STRATEGY 020D and concurrent 020E|Missing or ambiguous dpAutoFuel, a flat step or an invalidated target withdraws projections. A revised amount can update intent only. No local accumulator or re-anchoring. The measured tank layer stays independent. The bottom approach strip reserves capacity warning space. Require a coherent pre-flow warning and optional excess output, selection-specific pre-stop duration and confirmed post-edit target upstream. No local subtraction.|
|CORE 033 and concurrent 033E|The six approach contacts require current local samples, CORE CommandEligible, agreeing Live or Record host modes, explicit replay exclusion and phase, fault and service checks. Missing prerequisites inhibit affected actions. Eligibility cannot prove dispatch or MFD acceptance. Maintain [#1069](https://github.com/Lalabot77/LalaRaceAssist/issues/1069) and [#1070](https://github.com/Lalabot77/LalaRaceAssist/issues/1070). #1080 and later work are separate. Need a positively confirmed maximum or intermediate or zero selection, pending and denied states, safe next-action dispatch and in-service edit authority before enabling those controls. CLEAR ALL needs separate destructive confirmation.|
|CORE measurement · [#1082](https://github.com/Lalabot77/LalaRaceAssist/issues/1082)|The producer can seal a false zero after rapid re-entry. Lane plus phase 5 conflicts with service. Observing that conflict suppresses affected figures and debrief in the tested sequence. No reconstruction of missed litres. A hidden binding or a newly opened manual report may miss the conflict. CORE must fix the measurement and prove both actual and debrief paths before reliance.|
|CORE tyres and repairs|ON CAR and MFD NEXT identify compound and intent. Estimated count is modelled. Fitted stays unavailable. Require independent fitting evidence, and explicit active, waived and complete information for definitive repair status. Red or amber indicates only a positive native clock decreasing across adjacent active samples within 0.5 s in the same stop. Static or zero values only report seconds. Never release on elapsed time.|
|Traffic and integration|Five physical behind slots use negative relative seconds. Their centre is at y80 plus 13 pixels per second behind. Nearest wins within 1.95 s with a count for hidden tags. The exit tag uses the same origin and positive ETA, with separate space above range. Projected neighbours require PitExit.Valid and ActivePitCycle. Absence implies no clearance. Preserve [#1071](https://github.com/Lalabot77/LalaRaceAssist/issues/1071) H2H restrictions and [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904) native review.|
|CORE debrief|Use current entry and the producer BOX section from SummaryText verbatim. No reversal of LastDeltaSec. Actual needs positive total and dtl or direct. The signed LossDeltaSec also requires a positive frozen prediction. Negative means quicker. Do not add stationary time. A missing or unmatched result cannot prove completion.|
|DASH native lifecycle|The auto-dismiss action uses CORE's shared lane latch and may affect other configured surfaces. There is no independent pre-line dismissal export. A brief conservative input guard during uncertain lane handoff or a retained young FINAL can inhibit underlay taps. Confirm native timing and simultaneous screen transitions in the separate multi-dashboard review.|

## Corrections made during offline development

* The first pass could leave an embedded H2H contact exposed because its NCalc condition occupied Visible. A parent layer now preserves that condition and inhibits its descendants under overlays. The expanded fixture failed before this correction.
* Independent repair labels initially disagreed with borders because the fixture primed only some bindings. The renderer now advances the complete frame before sampling the decrease. Native scheduling remains a gate.
* A direct transition from mandatory to optional exposed shared timing state in the header. Each clock now has independent sample storage, both are read on every title update, and the fixture asserts the optional title and amber colour.
* A font-dependent tyre glyph failed visually. Native tread rectangles replace it. Close traffic labels and exit markers have separate columns.
* A later service guard initially referenced a helper outside its generated scope. Executing the archive exposed the error. The generator now resolves it before formula assembly.
* Older Fuel and Burn feedback could display a retained FINAL for 30 seconds. Removed only the duplicate automatic result and exit-line service continuation there. The manual reports remain accessible.

## Reproduction and inventory

Use Python 3 and Node on a trusted copy. Build with `python assemble.py <005B-export> <empty-output-folder>`. The source checks the exact 005B hash and refuses to replace an existing archive. Compare with [SHA256SUMS](SHA256SUMS.txt). Run `python verify.py` here to regenerate the inventory, observed names and local draw lists, then optionally `python render.py` using Python Playwright and Chromium via the CHROMIUM environment variable. Run Tools/Audit-Dashboard.py from repository root, first with the new package and then with --contracts and both DEV inputs. Do not run unknown dashboard expressions in this fixture.

[Inventory.zip](Inventory.zip) contains every saved item binding and nonempty screen expression by indexed path, field, interpreter and SHA256, the exact expression dictionary, all native buttons with targets, geometry, flags, binding keys and behaviour, and all widget instance links. Default editor values can differ from runtime gates. Use the indexed parent path to inspect inherited visibility. [Observed.txt](Observed.txt) lists reads reached by tests. It supplements the complete saved-expression inventory.
