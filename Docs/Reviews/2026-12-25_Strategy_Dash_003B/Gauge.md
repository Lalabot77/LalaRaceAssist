# Fuel tank audit and owner decision

[Owner review, pages 14–26](Owner-review.pdf) · [Implementation](README.md) · [Exact original object and formula ledger](../2026-12-25_Strategy_Dash_003A/Bindings.md#tank) · [Service trace](../2026-12-25_Strategy_Dash_003A/Service.md)

**Recommend option A, subject to owner approval.** One broad tank gives the measured level the most space. Stripes distinguish the expected addition even when colour vision or display brightness is limited. Keep both studies passive. The v0.3.0 packages reserve x 941–1053 and y 47–531. They contain neither a new gauge definition nor the legacy widget.

![Comparison at eight litres delivered](images/Gauge07.png)

## Native reference

The original `pit fuel.djson` in [production Strategy](../../../Dash%20Files/Lala-Strategy%20Dash.simhubdash) has one black 151 × 692 screen. The Fuel parent places it at (941,0) with AutoSizeScale 0.782. Width 118.082, height 541.144. It slightly exceeds the 540-high page. Native clipping and over-range treatment are unverified. The 003A ledger retains object paths, placement, editor defaults and binding modes. ZIP member SHA-256 `e424302064ad6864f906d741a665a3460703e10536d79f63dfc777e14001d1d5`.

The following symbols describe the old formulas only. Host names are unprefixed. Plugin properties have the `LalaLaunch.` prefix.

* **C** = `DataCorePlugin.GameData.MaxFuel` × `isnull(GameRawData.SessionData.DriverInfo.DriverCarMaxFuelPct,1)`. This supplies every gauge Maximum and the integer L label. It assumes an unrestricted multiplier if missing. The authoritative operating cap can differ. Compare Fuel.MaxTank and the Fuel Model live-capacity path before permitting a scale.
* **F** = host Fuel. **M** = F if positive, otherwise Fuel.Setup.FuelLevel or zero. **E** = raw F plus Fuel.Pit.WillAddRemaining when Pit.Box.Active = 1, otherwise raw F plus Fuel.Pit.WillAdd. The stack does not use M as its base.
* **B** = Fuel.PushFuelPerLap if Pit.FuelControl.Source = 0, Fuel.FuelSavePerLap if 2, Fuel.LiveFuelPerLap_Stable otherwise, including STBY. **R** = Fuel.LiveLapsRemainingInRace_Stable_S × B + Fuel.Contingency.Litres. This smooth-distance, common-reserve, runtime-rate estimate can conflict with selected DATA, pace, lap-based contingency and available fuel.
* **Enabled** = GameRawData.Telemetry.dpFuelFill = 1. The raw request is PitSvFuel, a different field. The existing gauge never shows it directly. Six continuous linear bars share Minimum 0, rotation 270°, RenderingSkip 2 and minimum refresh interval 20 ms. All objects store Visible true. Only the two comparison parents have visibility formulas. All children inherit those gates. No hidden validity or observer interlock was found.

|Ledger number and object|Function in paint order|Classification and risk|
|---|---|---|
|001 Data|Unconditional layer over black.|Presentation container.|
|002 NegDelta|Enabled and E ≤ R.|Dashboard computes both eligibility and shortfall, including equality.|
|003 Red, 004 Purple|Transparent backgrounds. Red #FF0000 to R, then #FF00FF to E, each 535 × 145 at (−192,270).|Shows red above expected. Equality covers it. If current tank itself already exceeds R the measured foreground can hide the comparison.|
|005 PlusDelta|Enabled and E > R.|The only surplus path. Both branches vanish when disabled, even if fuel is short.|
|006 Green, 007 Purple|Green #00FF00 to E then #FF00FF to R with the same bounds.|The same magenta colour changes endpoint between branches. It has no unambiguous request meaning.|
|008 Fuel|#00BFFF to M, 537 × 146 at (−192,270), light grey border style. Covers lower comparisons.|Measured zero, unavailable and garage are conflated. Larger foreground can cover a small difference.|
|009 Contingency|#0000FF at 40% opacity to Fuel.Contingency.Litres, same bounds as Fuel.|Reserve overlays the bottom. At empty it can resemble physical fuel. The comparison already includes a reserve.|
|010 Add fuel|Magenta 43 px, whole Fuel.Pit.WillAdd at the foot.|Space-limited add if applied now. Never changes to remaining service semantics.|
|011 Curr fuel|Blue 40 px, black backing, integer M above the bar.|Rounded text can turn a fractional reading into apparent empty. Setup is unlabelled.|
|012 Separator top, 013 Max|Transparent separator with 2 px borders. White 25 px integer C and L.|Scale presentation. A cap and unit are useful. Missing cap has no safety gate.|
|014 1/2, 015–016 Marking1/2|White 25 px centred fraction, paired ticks at y 342.|Fixed geometry. Tick rectangles have transparent fill and two-pixel borders using host colour defaults.|
|017 3/4, 018–019 Marking3/4|Same fraction treatment at y 188 with ticks at y 208.|The marks describe capacity fractions, independent of burn.|
|020 1/4, 021–022 Marking5/6|Fraction at y 459 with ticks at y 481.|Same presentation. Quarter references must remain visually fixed.|
|023 Add, 024 fuel txt|Grey #808080 WILL ADD at 23 px and IN TANK at 20 px.|Both are static captions, even in garage or during delivery.|
|025 Cont|White 32 px, format `0L Cont` from Fuel.Contingency.Litres.|Legends round small reserves. Keep unit and explicit meaning separate from the measured level.|
|026 Separatorbot, 027 Border|Three-pixel separator and seven-pixel border, transparent rectangles. No explicit border colour override.|Pure framing. No input in this widget.|
|Parent Fuel / Row 4 / MaxZeroToggle|120 × 540 at (940,0). Transparent trigger `Pit.FuelSetMax`. Opacity 100 if fill selected, 20 otherwise. IsEnabled remains true.|Pressing a display can silently alternate MAX and ZERO. Opacity is not an interlock. The replacement control is visible and separate. No rail hit region.|

**Verified defects and differences.** F = 0, setup = 42 yields M = 42 while E starts from 0. No observer override exists in that formula. With F = 20, 20 requested, 40 space, 20 latched and 8 already delivered, the stack ends at 32 but the footer still says 20. A new 20 L add would suggest 40. Neither this mismatch nor any historical transient proves a pump or transport fault. A negative or impossible level, unknown cap, missed first rise, cancellation, changed request or interrupted visit cannot be repaired by client-side clipping or a cached previous value.

## Proposed contract

|Meaning|Support today|What is required for the redesigned widget|
|---|---|---|
|Permitted capacity and space|Fuel.MaxTank and Fuel.Pit.TankSpaceAvailable under valid live context. Full space can be zero.|Require matching capacity and level validity, positive cap and coherent units. Suppress the scale for an absent cap. Do not multiply the permitted value by the percentage again.|
|Measured versus setup|Fresh driver Telemetry.FuelLevel including genuine zero, separately Fuel.Setup.FuelLevelValid, Fuel.Setup.FuelLevel and Fuel.Setup.FuelLevelSource.|Only a confirmed garage can show SETUP. Unknown, observer, freshness failure or level outside 0…cap withdraws the live bar. Preserve meaningful zero separately.|
|Request and achievable addition|dpFuelFill and raw PitSvFuel represent enabled intent. Fuel.Pit.WillAdd is space-limited. Fuel.Pit.FuelOnExit is feasible for a new request before service.|Do not stack raw requested litres. Show request on Fuel. The tank shows only feasible addition. Above-space requests require a visible warning.|
|Latch and remaining|Pit.Box.Active, Fuel.Pit.Box.WillAddLatched, AddedSoFar and WillAddRemaining supply provisional progress while selected. EntryFuel can be zero before flow.|Need an explicit service state, target validity and credible remaining quantity after edits, cancellation, split delivery or a lost sample. Do not assume a stalled gauge means completion.|
|Delivered|Matching finite Pit.Debrief.Service.FuelAddedLitres following recognised clearance. Positive, confirmed zero and unknown are different.|Use only for completed uplift. Never add it again to measured fuel. The service-aware projected exit level needs its own Fuel Model output.|
|Protected need and reserve|Fuel.Pit.TotalNeededToEnd is a base requirement. Fuel.Contingency.Litres is a reference. Current and Plan litre deltas have different bases.|Need a matched protected requirement, rate, reserve and source with explicit validity. Do not add a second reserve, back-solve from a delta, or use a smoothed lap estimate. Draw the reserve as a bracket, never a second fill.|
|Shortfall and surplus|Fuel.Delta.LitresCurrent variants support on-board comparison. Plan variants describe request intent. WillAdd variants use the current space clamp and runtime basis.|Require a matching feasible and service margin for the marker. Over-cap need gets an arrow and full number, never a taller tank. Amber describes later visits. Red describes an actual deficit on a comparable final basis.|

Formatting, fractions, pixel scaling of valid quantities, hiding invalid layers, unit labels and drawing a published marker are presentation. Resolving burn, multiplying laps, converting contingency, selecting a strategy basis, estimating remaining delivery and reconciling MFD edits belong upstream. Keep the existing control engine and transport unchanged. No new key names are assumed.

## Two passive options

A uses the full 70-pixel inner width for one liquid level. A light edge separates actual from violet stripes. At fixed 32 L expected, readings of 12, 20 and 32 would leave 20, 12 and 0 striped litres respectively. The amber bracket stays outside the fluid. A dashed threshold and triangular pointer show protected need. The footer switches from ADD to LEFT while delivery is confirmed. Following cancellation remove the prediction until a reliable actual basis is restored.

B shows NOW and EXIT as independent totals sharing one scale. It preserves the distinction when levels are close. Each column is about 31 pixels wide. This makes a small addition harder to spot and can invite accidental addition of totals. Prefer B if comparing endpoints matters more than recognising progress.

At 800 × 408 the rail projects to roughly 85 × 366 pixels. At 640 px width it is about 68 px wide. The 25 px primary number becomes roughly 19 or 15 px, the 15 px secondary text about 11 or 9 px. Prioritise the large measured figure and fixed scale. Phone testing must check fractional litres, 3-digit capacities, contrast, night dimming, overflow, unmistakable emptiness and close thresholds. Consider shortening secondary labels before shrinking the primary number. No device acceptance yet.

A future native widget should use one definition, distinct instances, no commands or mutable cross-instance state, host-managed geometry, fixed ticks and separate eligibility for each overlay. No action, reusable widget file, native drawing or migration has been made for either proposal.

|Illustrated scenario|Decision to inspect|
|---|---|
|[01 Garage](images/Gauge01.png)|42 L setup is an outline, never live blue.|
|[02 Driving](images/Gauge02.png)|24 L measured with 36 L free and no race marker.|
|[03 No stop](images/Gauge03.png)|35 L versus protected 32 L gives +3 L.|
|[04 One stop](images/Gauge04.png)|12 L plus feasible 20 L meets protected 32 L.|
|[05 Multi-stop](images/Gauge05.png)|107 L exceeds capacity. A full 60 L leaves 47 L for later stops.|
|[06 Space-limited](images/Gauge06.png)|48 L on board. Only 12 of 20 requested fits. 59 L need gives +1 L.|
|[07 In service](images/Gauge07.png)|20 L measured, 8 delivered, 12 remaining. Stable endpoint is conditional on service support.|
|[08 Partial cancellation](images/Gauge08.png)|20 L after a confirmed 8 L uplift, 12 L short.|
|[09 Empty](images/Gauge09.png)|0 L is valid, 42 L setup ignored, no reserve fill.|
|[10 Unavailable](images/Gauge10.png)|No physical or predicted quantity is implied.|

**Owner review requested.** Choose A or B and approve or revise the passive interaction, setup outline, reserve bracket, need and overflow marker, predicted endpoint and ADD / LEFT labels. Approval of the appearance alone cannot establish these data contracts.

RETURN TO: Lala Dashboard Development
