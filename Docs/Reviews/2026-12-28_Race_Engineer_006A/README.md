# C ENGINEER 006A — Keypad Feedback and Automatic Pit Navigation Integrity

**Cloud · OWNER REVIEW / DRAFT HOLD** · [#1041](https://github.com/Lalabot77/LalaRaceAssist/pull/1041) on [#1030](https://github.com/Lalabot77/LalaRaceAssist/pull/1030) · [Original 006 evidence](../2026-12-28_Race_Engineer_006/README.md)

[Download nine PNGs](Review-006A.zip) · [Illustrated v0.4, pp. 46–51](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_006A.pdf) · [Operator guide](../../Features/Race_Engineer_Guide.md#adjust-the-local-pit-plan) · [SHA-256](SHA256SUMS)

## Review on a phone

- [Before and after](Keypad.png) · [A · Original 12B](A.png) · [B · 18 L entered, 6 L over](B.png)
- [Compare space estimates](Space.png) · [C · 8 L fits](C.png) · [D · Unknown space](D.png)
- [Compare navigation](Navigation.png) · [E · Off after exit](E.png) · [F · Visible summary](F.png)

![Corrected feedback while entering 18 litres](B.png)

A is the original 12B, byte for byte. B–D use the registered values captured from synthetic EngineerSession edits and the candidate’s packaged keypad objects. E and F use the corresponding exit gates with fictional plan and receipt values. The Roboto projections use the 006 offline renderer with schematic shared chrome and trend. Their footers describe the tested state. They do not show licensed rendering or prove physical touch behaviour.

## What changed

With 20 L committed, 18 L typed and 12 L available, the old keypad bound the entry-space row to the committed FitsText. It said **12 L FITS · 8 L OVER**. The row now gives the space itself. The feedback line shows **12 L FITS · 6 L OVER** in amber. At 8 L it shows **8 L FITS** in cyan. If the estimate is unavailable the dash and grey FIT UNKNOWN avoid a false zero. The two adjustment views share these rules. In-lane adjustment has no future entry estimate for that stop.

The request limit controls SET independently. Preview uses the same full-precision pit-entry calculation and conservative display rounding as the plan. Typing and deleting do not change the operation revision, working fuel, confirmed fuel, measured fuel, burn, reserve, service selection or timing. SET commits the full valid request. CANCEL discards the entry.

## Exit and navigation

[Before.json](Before.json) records synthetic values from the approved [starting revision and paired rollback](https://github.com/Lalabot77/LalaRaceAssist/commit/ddfb34b8085778fb13b5d5a76f7ee1894f0a4f1a). The isolated LocalPit probe ran Update, ObserveBox, SetInputs and Project at one-second intervals with a fresh team driver. After the 20/18 L probe it used a 3 L/lap rate to avoid a fuel alert, entered for two callbacks, exited, closed the enabled receipt, then repeated with Automatic Pit off. PitPopup was false after exit. AutoPit came from the same setting value as the input. Trigger and visibility were evaluated separately against the actual archive expressions.

|Post-exit case|AutoPit|PitSummary before → after|Trigger before → after|Visible before → after|Routes enabled before → after|
|---|---|---|---|---|---|
|Disabled at exit|Off|Yes → No|No → No|No → No|0 → 4|
|Disabled at +9 s|Off|Yes → No|No → No|No → No|0 → 4|
|Disabled at +10 s|Off|No → No|No → No|No → No|4 → 4|
|Enabled, visible|On|Yes → Yes|Yes → Yes|Yes → Yes|0 → 0|
|Manually closed|On|No → No|No → No|No → No|4 → 4|

The four targets are Screen 11 RETURN to Overview, Screen 12 RETURN to Next Pit Stop, and WIDGETS to the Traffic gallery on each page. The exit callback now checks the setting before retaining a receipt. Disabled callbacks and input samples retire it. The four controls also require an enabled overlay before the summary can mask them, covering a settings change between display samples. Existing keypad and Rejoin guards remain. Only a new qualifying visit can supply a new receipt. The driver retains release authority.

![Offline contrast with Automatic Pit disabled and enabled](Navigation.png)

## Verification

Implementation [8dcaef37](https://github.com/Lalabot77/LalaRaceAssist/commit/8dcaef37e94390ca0c5537050784f5b693c12517). Run from the candidate root with the isolated SDK, WindowsDesktop targeting pack, Node and Python.

```sh
python3 -B Tools/Test-EngineerCloud.py --compile-view
python3 -B Tools/Test-Driver.py
python3 -B Tools/Test-Engineer005.py
python3 -B Tools/Test-Engineer003F.py
python3 -B Tools/Test-Engineer006.py
python3 -B Tools/test_dashboard_contracts.py
python3 -B Tools/Audit-Dashboard.py "Dash Files/Lala-Race Engineer.simhubdash"
```

1. **Compilation** · SDK 8.0.428 isolated C# 7.3 Release model and generated WPF BAML and InitializeComponent passed with zero warnings or errors. The adapter and full Windows project remain outside this fixture.
2. **Logic** · Engineer 1,157 → 1,229. The 72 additional checks cover preview editing, authority and revision guards, setting transitions, exit timing and masking. Recovery process 182, CarSA 64, Messaging 29 and Driver 21 passes unchanged. Six inherited #942 observations unchanged. No new failures or skipped cases in these suites.
3. **Static and integration** · [006A regression](../../../Tools/Test-Engineer006A.py) joins actual synthetic session publications to the packaged expression subset. Seven keypad inputs on both copies plus the active visit, disabled and visible exits, route destinations, stale setting, Rejoin and modal guards passed. Only eight objects changed bindings in the root. Other objects, geometry, widgets, assets, routes and membership matched 006. CRC passed. 567 → 570 RE references from three new preview fields, 60 actions unchanged. RE.* remains in CarOppH2H. Inherited counts unchanged at 14 dashboard contracts, 15 projections, 20 confirmation cases, 81 combinations, 261 JS sites, 201 JS assertions and 149 Rejoin intersections. The historical Test-EngineerIntegrity.py still fails its Package 2 membership expectation against 55759373. The independent archive and semantic comparisons passed.
4. **Manual SimHub** · NOT PERFORMED by direction. No desktop, laptop, import, replay, connected session or deployment. These expressions ran offline, outside licensed NCalc.

Dashboard SHA-256 `05f118f0e9cb448b66c9bc08c6fe9b71e64d6e9dff03c2b9f38c7d7bc3c2174e`.

## Remaining gates

Review keypad readability, the separate space and fit lines, and exit navigation. Under separate Windows authority, build Release Any CPU with Visual Studio MSBuild.exe, .NET Framework 4.8 and C# 7.3. Run the Engineer, dashboard and view PowerShell suites. Verify licensed NCalc, both keypad copies, native font fit, rapid backspace and SET, two clients, live setting changes at exit, expiry, repeated visits, Rejoin and higher-priority alerts on WPF and tablet. Touch centres and corners on all four controls with each mask active and inactive. A setting switched off and back on entirely between observations cannot be inferred from samples.

Retain the [006 dependency and reconciliation checklist](../2026-12-28_Race_Engineer_006/Verification.md#independent-persistence-reconciliation). Keep #1040 independent at b46a727b. Reconcile EngineerSession, LalaLaunch, EngineerOperations, shared tests and documentation explicitly with PreserveOperations and PreserveDecision. Recheck operation IDs, equal-revision rejection, interrupted replacement and working versus confirmed state. No persistence or recovery change. #1034 OPEN, 004D deferred to separate Windows allocation. Racing DEV 030A, Strategy 020B, prediction and #929 remain independent. No production, release or Daytona decision.
