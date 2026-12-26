# Static verification and review limits

DASH 003A — Fuel Detail Screen Audit and Design · UKSIM desktop · Offline only · 25 December 2026 · [Review](README.md) · [Artwork index](Illustrations.md)

## Baseline and checks

The clean isolated #1018 worktree and remote matched `175ed22b642402bd00712e1b46b5e9209aa1224e`. The draft stays on `codex/904-dash-002b-native`. Main was `a0c7a37041b4a420c2621bf3f466c76e8a8524d4`. Use the reviewed parent to recover the prior evidence state. No runtime rollback is necessary.

|Review level|Result|
|---|---|
|Compilation|Skipped. Review documents only. No solution build, DLL or dependency change.|
|Automated logic|No plugin tests run. No implementation. Independent arithmetic checks on the synthetic examples are static review aids.|
|Static and integration|Read-only package audit and ZIP CRC, screen roles, references, inherited layer order, stored actions, binding expressions, gauge geometry, C# registrations and ownership paths inspected. Compared source and production paths to main. Checked all 279 ledger paths and their direct binding expressions, nine litre variants, selected outputs and 19 action registrations including legacy popup entry and five resets. Reviewed the calculated examples, file scope, relative links and evidence metadata.|
|Manual SimHub|Not performed. No host access, Dash Studio, replay, connected test, device touch test, command dispatch or installed package comparison. Deployment and installed retention were not reverified.|

Property Snapshot list reviewed: no, because the proposal changes no properties, actions, settings, logging or registration. The property and action inventory was consulted separately.

## Reproduction and identity

1. At the reviewed revision run `python Tools/Audit-Dashboard.py "Dash Files/Lala-Strategy Dash.simhubdash"`. Read the source ZIP without importing. Walk `Screens[4].Items` and nested `Childrens`, then the single screens of both referenced widgets. Compare [Bindings](Bindings.md) including inherited visibility, TriggerAction versus its bound expression, and the exact case of MinObserved.
2. Cross-check [Fuel calculation](../../../LalaLaunch.cs#L5359-L5376), [gauge](../../../LalaLaunch.cs#L24784-L24854), [direct source](../../../PitFuelControlEngine.cs#L422-L480), [command selection](../../../PitCommandEngine.cs#L73-L105) and [measurement](../../../PitFuelMeasurement.cs). LapRef.Player.LapTimeSec is composed by AttachLapRefSideExports. The old lower-case minimum reference differs from the canonical registration. Formula evaluation and case handling remain host checks.
3. Recalculate [Service](Service.md) independently. Nine current/request/feasible snapshots, three strategy triplets, four points of fixed delivery, SESSION credit, the 0.7-lap rounding example and both endurance bounds checked. These are illustrative quantities, not measured traces.
4. Both PDF and Word rendered to 17 pages. Compared the section headings by page and inspected the layouts, including the corrected NEED NEXT study. PDF uses ReportLab with the package Roboto fonts and fixed illustrations. The editable Word copy uses editable text and embedded figures. The SVG sources keep individual labels and shapes editable. They depend on local font availability. The native gauge would be referenced directly in a future candidate. No drawings evaluate telemetry, dispatch actions or define dashboard objects.
5. Checked the 17 XML drawings for the 1060 × 540 viewBox and static shapes/text only. The packaged 196 × 100 thumbnail matches the source entry byte for byte. Checked the document archive, embedded image metadata and links for private paths or external relationships. Evidence is for branch review only. Revisit retention before any eventual merge and exclude it from releases.

|File or entry|SHA-256|
|---|---|
|Production archive|`d257ca3f138e676a98d1ad7c1352d53f6fed84d35d0b1709abed07e9db5cc673`|
|Lala-Strategy Dash.djson|`7c17d17cfd523ba0aec9d341690c2eb31a0e6a7158aacb00b121cc508749c477`|
|pit fuel.djson|`e424302064ad6864f906d741a665a3460703e10536d79f63dfc777e14001d1d5`|
|FuelBurnDisplay.djson|`23002eb92f4d0e4b8219ba6f05e9fb3aee6716c097c06f327cb0c340b8eb102b`|
|Fuel.pdf|`ddd8a9130a808419d3fca4514a4994ec3c17be96fab648d5d2be838e5f370054`|
|Fuel.docx|`291ea1f5e3e1b9b13e8d5d036a8decbf5e0676e188fd42bf26734cae01a0f011`|

**Open evidence.** Actual MFD behaviour during flow, phase edge ordering, stale withdrawal, validity, fallback colour, disabled input interception, scaling, effective action precedence, client isolation, session lifecycle and accepted-main compatibility require later authorised tests. The design cannot establish a cause for a specific historical stop. No release or production acceptance follows.
