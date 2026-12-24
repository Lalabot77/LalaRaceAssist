# TASK 002B — DASH — Strategy Dash Native Design Pilot

**OWNER REVIEW** · 24 December 2026 · UKSIM desktop · New local Codex conversation · [#904](https://github.com/Lalabot77/LalaRaceAssist/issues/904)

[Illustrated design briefing v0.1 · 13-page PDF](Strategy_Dash_Design_Briefing_v0.1.pdf) · [Editable briefing and comparisons](Strategy_Dash_Design_Briefing_v0.1.md) · [Checksums](SHA256SUMS.txt)

Review the four Basic decisions, nine Advanced readings and the separate control row. The two modes share the same fuel guidance. Only these six layouts are built. Other phases and detail pages await acceptance.

|Idle|Configuration|
|---|---|
|[![Idle and readiness](images/01-idle.jpg)](images/01-idle.jpg)|[![Configuration and RETURN](images/02-configuration.jpg)](images/02-configuration.jpg)|
|**Basic gridding**|**Advanced gridding**|
|[![Four grid decisions](images/03-basic-grid.jpg)](images/03-basic-grid.jpg)|[![Nine grid readings and direct controls](images/04-advanced-grid.jpg)](images/04-advanced-grid.jpg)|
|**Basic formation**|**Advanced formation**|
|[![Formation without a stop](images/05-basic-formation.jpg)](images/05-basic-formation.jpg)|[![No stop, refuel off and strategy standby](images/06-advanced-formation.jpg)](images/06-advanced-formation.jpg)|

These are offline SimHub WPF renders of **fixed PREVIEW examples** at the second design revision. Idle illustrates readiness and an example roster. Configuration groups nine destinations. The grid shows a one-stop plan and formation shows no stop. Different examples exercise different states. They do not represent a continuous session or live measurements.

## Choose a review file

- [Preview Only](Lala-002B-Preview-Only.simhubdash) is the offline walkthrough. Tap anywhere to advance through the six examples. The whole screen is a next button. The controls are illustrations with no plugin bindings, simulated keys or command actions.
- [Strategy Lab](Lala-002B-Strategy-Lab.simhubdash) is the editable, bound development dashboard. **Its controls can change real settings and issue service commands.** Keep it out of production. Inspect in Dash Studio under a fresh exclusive allocation. Idle is the expected offline view. There is no fixture switch in this package.
- For the review without SimHub, use PDF pages 2–7 for the comparisons, 8–9 for construction and navigation, 10 for the binding review, 11–12 for the phase matrix and 13 for decisions.

## Original screens

These are the review copies from [002A, draft #1015 at 0a97abc4](https://github.com/Lalabot77/LalaRaceAssist/tree/0a97abc4bfd23f4ca7eccc62bec508950214e199/Docs/Reviews/2026-12-23_Strategy_Dash_002A). They establish the prior presentation in licensed WPF. They do not validate the new formulas.

|Context|Original Basic|Original Advanced|What to compare|
|---|---|---|---|
|Idle|[Simple](images/original-idle-simple.png)|[Advanced](images/original-idle-advanced.png)|Global mode and status controls. Advanced Idle is the nearest reference for Configuration. No equivalent menu was captured.|
|Grid · 410 / 110|[46 seconds](images/original-09-grid-basic.jpg)|[3 seconds](images/original-09-grid-advanced.jpg)|Readiness, strategy, burn and repairs. Neither image proves 120.|
|Formation · 410 / 200|[Basic](images/original-10-formation-basic.jpg)|[Advanced](images/original-10-formation-advanced.jpg)|No stop, burn, margin and unlimited repairs. The new header omits simulator time.|

The TASK 001 inventory is carried forward through the 002A source maps and expressions. A separate 001 file was not identified. The accepted Strategy archive was checked independently across 19 definitions, 47 screens and 2,212 items. [Race Engineer #1014](https://github.com/Lalabot77/LalaRaceAssist/pull/1014) at `b28ebbea96f911c02790017ddc6f145694ebe5c5` supplied HMI v0.2 and illustrated v0.4 styling only. Both drafts and earlier evidence remain unchanged.

## Native evidence

All captures below use Dash Studio or offline WPF on licensed UKSIM SimHub 9.13.11. Earlier tests are identified separately because the first revision exposed overlapping background text in the editor. The lab uses two homes, two shared backgrounds and ten menu screens with explicit return targets. The 14 screen entries implement six layouts. Grid and formation use the same SessionType, ActivityPhase and observer gates in both modes.

|Capture|Expected and observed|Limit|
|---|---|---|
|[Heading edit](images/edit-heading.jpg)|Moved Basic Heading.Name from x=25 to 26. Save reflected 26. Restored 25 and reopened.|Editor proof during development. See final import for the corrected background.|
|[Source.State](images/edit-state.jpg) · [Preview text](images/edit-preview.jpg)|The bound text can be selected separately from Source.Tap. The example has editable native text.|Selection and layout only. No operational press.|
|[Window A](images/window-a-basic.jpg) · [B menu](images/window-b-menu.jpg) · [B after RETURN](images/window-b-advanced.jpg)|Both opened Basic. B changed to Advanced and returned there. A stayed Basic and returned to Basic from its own menu.|First revision, two desktop windows. Device clients and saved defaults remain unproven.|
|[Fuel route](images/fuel-route.jpg)|The focused menu identifies Fuel and provides a dedicated RETURN.|Route preview only. No completed detail page or in-session tile press.|
|[Import receipt](images/import.jpg) · [Reopened editor](images/edit-import.jpg) · [Bound Idle](images/after-import.jpg)|Final Lab reimport matched all 22 files. Reopened editor and observed real offline readiness with zero drivers. Changed Basic to Advanced in Configuration and returned to Advanced.|Offline only. No live phase transitions or action dispatch tested.|

The mode selector uses native GotoScreenBehavior and explicit destinations. It never writes a global mode. A desktop title bar intercepted a centre press at 800 × 408. The lower edge worked and the maximized view accepted the centre press. Recheck touch clearance, restarts and separate device defaults before wider use. Settings, mode and RETURN work in the menu. Other entries reserve destinations. Button Box key mappings need review and Custom Messages remains unfinished.

## Verification and preservation

|Level|Result|
|---|---|
|Compilation|Skipped. Only review documents and dashboard packages changed. No DLL was built or deployed.|
|Automated logic|PASS for 14 dashboard contract tests, 154 substituted NCalc cases and 148 JavaScript assertions with mocked property reads. All 105 NCalc sites parsed. The synthetic tests used format and null helpers. They do not exercise live telemetry.|
|Static and integration|PASS for version manifest, package structure, bounds, IDs, navigation, mode gates, nine existing action registrations and asset checks. The bound package has 702 items and 131 binding sites, including 26 JavaScript sites. The 512-item fixture has no bindings. The full repository contract audit still FAILS with six existing errors, 23 warnings and 16 informational findings. None is in either pilot.|
|Manual SimHub|PASS for the observed offline editor edit, save and reopen, six fixed renders, window isolation on the first revision, final Lab import, Idle and menu return. PARTIAL for overall runtime coverage. No connected session, replay, service command, phone or tablet test. The separately saved preview was not clean-imported again after packaging.|

The six repository errors are three obsolete ToggleLaunchMode references in Alerts, Driver and Strategy, two predicted PitExit gaps in Strategy and the VerticalTrafficBar v1.0.9 version finding. Preserve #943, #944, #1016 and #1017 as independent work. Property Snapshot list reviewed: yes, the existing groups still cover the same exports. No export or property contract changed.

- Source baseline and rollback parent `f32564950c124cf0f3991f567d3dce7843625754`. Accepted Strategy 1.1.1 archive SHA-256 `d257ca3f138e676a98d1ad7c1352d53f6fed84d35d0b1709abed07e9db5cc673`.
- Installed LaunchPlugin.dll assembly 1.1.0.0 SHA-256 `12a6a9b4790daaca08aded688182ef31a2d080e380fe7b5c2990e16125904b45`. Source commit unverified. Installed Strategy definition SHA-256 `1fd8765f2581d2d618c92c9ee6d105f131bc04ff9b3942a4458f7b3878f78c7f`. Both stayed in place.
- First Lab SHA-256 `9b27a090718acb2edaf69da6e28e7134b08f6579b1b21ded83309b69d3615175`. Native export SHA-256 `0a0401ec63d4e1d7a867624368ffc55a889ef1c1fde9648a4e2dd8608c67bcbf`. Final Lab retains the saved bindings, actions and screen IDs. Four locked backplates now cover the shared Idle underlay. The package retains only the two required Roboto fonts and licence files from the accepted package. The 33 unrelated font files from the native export were excluded.
- [UKSIM released on #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8032444543). SimHub closed normally. The test templates and test-only state were taken out of the host. Restored settings and caches matched the baseline across 3,236 protected files, including 1,863 dashboard files. Property snapshots matched. Private backups, logs and raw exports stay local.

## Decision requested

1. Keep or revise the four and nine tile layouts, blue headers and separated pushbuttons. Check whether Basic needs the requested MFD litres beside the target. Decide whether humidity, track usage and next tyre compound can move off the main view.
2. Accept or revise the local return technique and editor structure. Resolve desktop header clearance and test actual device touch targets before wider adoption.
3. Keep the remaining concepts provisional. Strategy and Fuel should confirm fuel-basis validity and endurance. Dashboard and Core should confirm pit, finish, solo qualifying and observer precedence before any shared correction.

**RETAIN** the development branch, worktree, evidence and conversation for owner feedback. Internal review only. No release, merge, candidate changes or further construction.

RETURN TO: Lala Dashboard Development
