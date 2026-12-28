# ENGINEER 005A — Numeric Fuel Entry and Dashboard Refinements

**DRAFT HOLD · [#1030](https://github.com/Lalabot77/LalaRaceAssist/pull/1030) · Cloud offline · 28 December 2026**

[Download the review ZIP](Review-005A.zip) · [Illustrated v0.4, pages 25–29](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_005A.pdf) · [Operator steps](../../Features/Race_Engineer_Guide.md#confirm-fuel-by-touch) · [State and interruption rules](../../Subsystems/Race_Engineer.md#005a--tablet-numeric-entry) · [Inventory](../../Internal/SimHubParameterInventory.md#005a--numeric-entry)

Extract the ZIP and open **index.html** on a phone. It contains no scripts or online dependencies. Each image link below opens the full figure. These are **offline projections** with fictional inputs. The owner approved the reference designs. Licensed rendering, touch, runtime authority and production acceptance remain open.

## Screen 10

* [Working values](10-working.png) · Tap the centre value to replace it. The amber report button marks unconfirmed changes.
* [Fuel quantity](10-fuel.png) · 48.0 L is pending. The predictions still use 24.5 L. SET FUEL starts the working observation.
* [Working burn](10-burn.png) · 3.15 L/lap will apply from SET onwards. Consumption already accrued at 3.20 stands.

## First entry

* [Both values unknown](10-start.png) · Start with burn. Neither quick adjustment can create an initial value.
* [Burn established](10-first.png) · Fuel stays unknown. The centre quantity is ready for direct entry.
* [First manual quantity](10-entry.png) · Check the driver reading before SET. Predictions wait for a quantity.

## Protection

* [Capacity exceeded](10-invalid.png) · 48 L exceeds this fictional 45 L tank. SET is disabled. Check the limit or correct the entry.
* [Measured zero](10-measured.png) · Fuel and report controls are locked. The burn control remains available.

## Screen 09

* [Fuel and stint](09-normal.png) · Compare the three reach bands and the selected mode. Check the original report lap and age.
* [Overdue report](09-overdue.png) · The amber reminder persists at 20 minutes without measurement after acknowledging the banner.

## Vertical comparisons

* [Working screen comparison](compare-working.png) · Approved design above the offline projection.
* [Fuel entry comparison](compare-fuel.png) · Approved design above the offline projection.
* [Burn entry comparison](compare-burn.png) · Approved design above the offline projection.
* [Screen 09 comparison](compare-09.png) · Earlier 005 projection above the 005A projection. No separate approved 09 PNG was supplied.

Approved references · [Working](Approved/Screen-10-Working.png) · [Fuel](Approved/Screen-10-Fuel.png) · [Burn](Approved/Screen-10-Burn.png). ZIP integrity and all four supplied SHA-256 entries verified. The HTML interaction reference remains outside the deliverables. The new index only presents review images.

## Build and decision

* Implementation [f0c5e9d7](https://github.com/Lalabot77/LalaRaceAssist/commit/f0c5e9d77c85b7fcecd2c491976f66dd45f982ec) on `codex/900-engineer-005-local-fuel`. Rollback is the matching dashboard and plugin at `72e75f5f56e35c9ce767e71fb20bc744ae517e5b`. Preserve the reviewed chain #956 → #968 → #1014 → #1026 → #1030. #1026 remains the parent at `7145d3e11ecff49ad847b064c2023405f91d0a43`.
* Dashboard SHA-256 `b4da17160b8d9504a939e54b59b16305a9ac96c4b232c2d4f4a9a64f3ffaa27d`. The existing root changed only Fuel and Confirm. Two vector icons were added. All earlier widget, font, notice and other asset bytes match 005. [Review checksums](SHA256SUMS).
* A shared temporary session entry lets the existing lock, revision and edit owner arbitrate WPF and tablet changes. Each delivered key edits text only. Successful SET consumes the tablet edit for the published frame, exactly like a quick adjustment. Confirm the observation separately. A stale editor requires reopening. Reserve changes alone preserve report evidence. See the [005 transaction record](../2026-12-26_Race_Engineer_005/Decision.md).
* The keypad and its gate require the paired DLL. Earlier 005 displays retain quick adjustments. Older draft controls remain read-only and Apply cannot change fuel. A missing keypad publication supplies no entry permission. Never validate with a mixed pair. A genuine measured zero remains authoritative.
* Keep operational reserve restoration and recovery disabled. CORE 026C and CORE 024B are offline decisions. No shared candidate was incorporated. Native qualification and Windows work proceed separately. Strategy #929, actual burn evidence and all prior holds remain independent. No simulator command, persistent typing, plan rewrite, shared reserve change, optimisation or ASSUME FULL enhancement.

## Verification

1. **Compilation** · Cloud SDK 8.0.428, C# 7.3. Isolated model and WPF markup build including generated BAML passed with zero warnings or errors. Linux lacks Visual Studio MSBuild.exe and licensed host dependencies. Full .NET Framework 4.8 compilation remains open.
2. **Automated logic** · `python3 -B Tools/Test-EngineerCloud.py --compile-view` passed 1,060 Engineer checks (881 existing plus 179 new), 182 separate-process checks (61 inherited, 118 from 005, 3 keypad/recovery), 64 CarSA and 29 Messaging cases. Includes ordered repeated keys, fractional limits, qualified capacity, initialisation, cancellation, movement, competing revisions, measurements, expiry, driver changes, priority interruptions and stale decisions. 004A checkpoint retirement and prospective undo retained.
3. **Static and integration** · 504 RE properties and 40 actions resolved. Property Snapshot list reviewed: yes, RE.* maps to CarOppH2H. `Tools/Test-Engineer005.py` checks the historical parent delta, packaged 005A controls, bindings, mask, bounds, routes and mutually exclusive hit regions. `Tools/Test-Engineer003F.py` ran 263 JavaScript sites, 199 assertions and enumerated [94 source intersections](Rejoin.csv). The CSV describes expected Rejoin behaviour subject to each control’s own gate. Dashboard audit found 18 screens, 879 root items and two fonts. All 14 dashboard contract tests passed. Driver checks passed 21 cases with six existing #942 observations.
4. **Manual runtime** · None authorised or performed. No SimHub, Dash Studio, deployment, UKSIM, laptop, private recording or physical touch. Installed DLL unchanged. No release or Daytona readiness decision.

Use `python3 -B Tools/Test-Engineer005.py --review` with Node, ReportLab and PyMuPDF. The renderer reads packaged controls, bounds, Roboto and SVGs, evaluates a restricted formula subset with representative properties and runs packaged sizing scripts. Shared clock, RETURN and Gap Trend are schematic. The footer sits below the 1200 × 800 design. Platform text layout, foreground dimming, z-order and hit dispatch need real validation. All 14 new PNGs and the 29-page PDF reproduced byte-for-byte. Original pages 1–24 remain in the briefing.

## Native acceptance

Only on a separately authorised host, with the matching pair and the prior pair available for rollback.

1. Build with Visual Studio MSBuild. Run the Windows Engineer, binding, dashboard and view suites with the licensed NCalc assembly. Import, reopen and re-export. Check all four entries, hour rollover, report age, active mode, narrow glyphs and both icons. Verify missing plugin, unknown values, valid zero and cold reconnect.
2. Check all keys, edges, gaps, rapid repeats including 00, decimal rejection, backspace and long values. Verify no fall-through to ±, reset, CONFIRM, RETURN, WIDGETS or Traffic.Scale. Confirm the foreground still receives acknowledgement and Rejoin cancellation. Check automatic pit arrival, popup dismissal and a short Rejoin between fuel samples. Interrupted text must never return.
3. Exercise concurrent WPF and two physical tablets. Compare issued touches with delivered actions and displayed digits at slow and fast refresh. Test duplicate, delayed and cross-mode SET, navigation, device reconnect and driver changes. Recheck the report after movement and a fresh measurement.
4. Literal host triggers carry no device, entry or delivery ID. The session cannot distinguish a repeated physical digit from duplicated delivery, detect missing or reordered deliveries, or identify a delayed same-mode SET arriving during a later valid entry. External page changes without a CloseFuel callback cannot signal cancellation. Until qualified, use one operator and check digits before SET. The smallest robust extension is a host-provided device and entry identifier plus a monotonic sequence on keys and SET, with a cancellation callback on page loss. Time-based debounce would lose intended repeats.

Recommend offline technical review only. Retain ENGINEER 002–005, all production holds and next independent number 006.
