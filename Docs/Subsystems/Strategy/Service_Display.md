# STRATEGY 020E — Service Guidance Completion and CORE 022 Measurement Reconciliation

**DASH 008A Revision 3 and 008B · offline review** · [#1074](https://github.com/Lalabot77/LalaRaceAssist/issues/1074) · [020C measurement and estimate contract](Fuel_Service_Guidance.md) · [020A tactical operands](DASH_003_Fuel_Contract.md)

This candidate depends on #1079. Apply the [CORE rapid return correction](https://github.com/Lalabot77/LalaRaceAssist/pull/1083) before relying on rapid visits. The separate Strategy draft intentionally retains the #1079 measurement. Packaged dashboards still use their original bindings.

## Reading one sample

Use the prefix `LalaLaunch.Fuel.Service.Display.` for every suffix in this table. [AttachFuelService](../../../LalaLaunch.cs) registers all 16 under Property Snapshot **Fuel/Strategy**. [FuelServiceGuidance](../../../FuelServiceGuidance.cs) owns the display calculations. All litres are Double at calculation precision. Round only for display. Show unavailable as — and genuine zero as 0.0 L.

|Suffix|Type|Contract|
|---|---|---|
|Revision|Int64|Positive local display publication, zero unavailable. Independent of the service and guidance counters.|
|Visit|Int64|Matches Fuel.Service.Visit in lane and after service. Zero with a positive display revision is a pre-line preview.|
|Delivery|String|BEFORE, WAITING, RISING, STEP_GAP, WITHDRAWN, UNKNOWN, SEALED or UNAVAILABLE, defined below.|
|ObservedRise|Boolean|A measured CORE uplift increase above 0.02 L on an advancing boxed frame with stall and measured tank. Independent of forecast eligibility. False cannot confirm a pause or a finish.|
|RequestState|String|BEFORE only. ON requires readable enabled intent, OFF gives zero even with a retained MFD quantity, UNAVAILABLE otherwise.|
|RequestedLitres|Double|Effective quantity before clipping. NaN if unknown or outside BEFORE.|
|SpaceLitres|Double|Supported capacity less current measured tank. Full is zero. NaN if unavailable, over capacity or outside BEFORE.|
|CapacityStatus|String|VALID for a supported live restriction, DEGRADED for an assumed unrestricted GameData fallback, UNAVAILABLE without space.|
|ComparisonValid|Boolean|Both operands available in this preview. Require true for either excess field.|
|ExceedsCapacity|Boolean|Strictly positive excess before rounding. False is inconclusive without ComparisonValid.|
|ExcessLitres|Double|Positive part of request minus space. Exact fit gives zero. NaN without comparison.|
|Strategy|String|PUSH, NORM, SAVE or explicit STBY. STBY displays the NORM row without changing control selection. Unknown selection is UNAVAILABLE.|
|Basis|String|WILL_ADD, ESTIMATE, ACTUAL or UNAVAILABLE. Identifies the tank operand only. Check DeltaStatus too.|
|DeltaLitres|Double|Signed balance after subtracting the selected runtime total once. NaN until ready.|
|DeltaStatus|String|VALID, DEGRADED or UNAVAILABLE. Inherits row status and any assumed preview capacity.|
|GuidanceRevision|Int64|Positive matching Fuel.Guidance.Revision for the delta. Zero when suppressed.|

1. Bracket the display read with one unchanged positive Display.Revision. Read the selected strategy from this group. A source change withdraws the group until a matching sample. Drop all cached values on expiry, discontinuity, authority loss or visit change. Never persist local tokens.
2. When showing ADDED or estimates alongside it, bracket the whole read with one unchanged positive `LalaLaunch.Fuel.Service.Revision` and match both positive visit tokens. Use DeliveredValid with DeliveredLitres, ProjectionValid with RemainingLitres and ExitFuelLitres. Use the original service RequestState and RequestedLitres for in-box **intent** only. Never compare that intent with shrinking space.
3. For a delta also bracket the whole read with one unchanged positive `LalaLaunch.Fuel.Guidance.Revision`. Require Guidance.State READY, matching Display.GuidanceRevision and DeltaStatus VALID or DEGRADED. A poll can change the requirement while Display.Revision stays fixed. Mark degraded values. If any required key is absent or a revision changes, hide that dependent value and retry on the next refresh. The original Service.GuidanceRevision joins only the three 020C exit rows.

## Migration and arithmetic

|Evidence|Display rule|
|---|---|
|BEFORE|Available outside the lane during EnteringPits or with the pit screen active in phase None, then on a witnessed approach with clear stall and inactive service. The preview starts no visit. In lane, box entry, service activity, an unexpected rise or ambiguous phase evidence retires the comparison. Re-evaluate edits only while still before service.|
|WILL_ADD|Use the current frame's measured tank plus the smaller of enabled request and available space. No held or override cap. A missing restriction can use an explicitly degraded fresh GameData estimate. It cannot support a delivery forecast or MAX. At 48 L in a 60 L tank with 20 L requested the excess is 8 L and projected fuel is 60 L.|
|WAITING / STEP_GAP|A qualified target is still available before a material rise or between steps. Keep ADDED. Hide the estimate and delta. The next supported rise can resume immediately. A flat step cannot distinguish paused flow from a stopped pump. No elapsed-time hold.|
|RISING / ESTIMATE|Use tank plus qualified remaining delivery. At 12 L arrival, 20 L requested and 8 L delivered, tank is 20 L and remaining is 12 L if it fits. Exit is 32 L. Runtime totals 33/32/31 L give PUSH/NORM/SAVE −1/0/+1 L. STBY shows 0 L. A final rising sample can show zero remaining.|
|WITHDRAWN / UNKNOWN|Eligibility ended, or observations cannot resolve the state. A measured increase can still be visible after an edit. Show no residual or estimate. An interrupted visit loses the entire publication. UNAVAILABLE also covers no active context.|
|SEALED / ACTUAL|CORE witnessed departure with a valid addition, including zero or a partial fill. This seals the measurement only. Wait for a successful fuel poll with a revision strictly newer than the counter captured at departure. Use the latest measured frame tank minus the fresh row total. Nothing is added back. Unknown uplift or missing tank prevents the delta. Retain through lane transit and strictly before the first outside session time plus two seconds. Clear at the deadline, re-box or invalidation.|

Replace the selected service tile's legacy Plan, AfterStop.Selected, WillAdd and latched gauge arithmetic with Display.DeltaLitres. It uses the Runtime row even with SAVED DATA. The row total includes fixed reserve or that row's reserve laps once. Existing tactical rows, gauge, lap deltas, AUTO, dispatch and learning stay independent. Use [020C migration](Fuel_Service_Guidance.md#departure-and-migration) for the other widgets. Never infer tyres fitted or repairs complete from these properties.

## Evidence still needed from CORE

Read-only inventory at 45f21c85 and #1079. No new physical sensors, command permission or auto-policy decisions.

- **Fuel completion.** A bounded offline survey of 18 locally available native recordings found four sustained fills. In one, fuel selection and the fuel flag cleared while general service continued with repair time remaining. These can also clear on cancellation. A matching amount, full tank, flat fuel, inactive general service or service status cannot independently establish successful fuel completion. Keep the CORE high point visible. To confirm completion during other work, provide a visit-bound fuel-specific completion or pump outcome distinct from pause, cancellation and interruption, with a final sample boundary. Verify fuel-first, tyres-first, concurrent repairs, cap, split fill and abandonment against crew observations.
- **Edits.** A changed PitSvFuel value can be a total, a residual or a new segment. A +1/−1 action, MFD override, cancellation, same-value reselection, countdown or automatic change lacks a correlated acknowledgement with quantity semantics and an aligned CORE measurement boundary. Retire the projection for the visit. No re-anchoring. Match changed and unchanged cases with explicit author and effective request generation before relaxing this rule.
- **Native automation and steps.** The 18 headers exposed dpFuelAutoFillActive and dpFuelAutoFillEnabled, but lacked dpAutoFuel. Neither related flag is assumed equivalent. Qualify provider mapping, including explicit false and transitions, via CORE 033E. Without existing explicit manual evidence the estimate stays unavailable. The four native fill intervals had successive material rises at native cadence. They cannot establish SimHub callback step spacing. Test stepped, paused and resumed samples at actual provider cadence with the same driver. Native rapid return remains unproven.
- **Tyres.** dpLFTireChange, dpRFTireChange, dpLRTireChange and dpRRTireChange describe selection. Fuel.Live.TireChangeCount and Pit.Debrief.Service.TyreChangeCount use selection and fallback evidence. Tyre learning observes clear edges and estimates timing. PitSvFlags, selected compound, PitstopActive and PlayerCarPitSvStatus give no independent fitted-set confirmation. Request a CORE visit-bound fitted result with known/unknown validity from a verified change event or set identity transition, including same-compound replacement, partial selection and cancellation. Per-wheel progress is optional.
- **Repairs.** PitRepairLeft and PitOptRepairLeft are separate remaining-time inputs. A positive static value is pending evidence at most. A verified decline during service supports active work in that stream. The current reader maps missing, invalid and nonpositive values to zero and tries a fallback. A zero alone cannot distinguish completion, deselection and loss. CORE should preserve per-stream availability, selection and progression with pending, active, completed, interrupted and unknown states. Verify simultaneous and duplicate streams.
- **Compact Debrief.** Reuse CalculatePitDebriefServedRepairStreams, its duplicate-stream rule and ResolvePitDebriefBoxDeltaFromFinalElapsed. Request an atomic final visit serial, mandatory and optional served seconds with validity, repair influence, repair-adjusted BoxDeltaSec with validity and suppression. Positive means slower than target. Pit.Box.LastDeltaSec uses the opposite sign and a different target. Do not parse SummaryText or derive this from the live countdown.

## Offline verification

Run `python -B Tools/Fuel020C/test.py` using the [existing fixture setup](Fuel_Service_Guidance.md#verification-and-remaining-evidence). [Display cases](../../../Tools/Fuel020C/Display.cs.txt) extend A–N with boundaries, mixed polls and sources, forecast loss, stepped delivery, exact expiry and repeat visits. The Windows run used disposable SDK 11 / .NET 10 test projects. The production solution remains .NET Framework 4.8, C# 7.3. A detached combination with #1083 passed the phase → CORE → ADDED comparison. No host launch, dashboard rendering or production acceptance.

## 020F approach and consumer checks

Dependent on #1085. The unboxed in-lane comparison and future forecast require EnteringPits or ApproachingBox. Previously a moving lane visit with clear stall and inactive service could show BEFORE even with a missed-box, leaving or exiting phase. This synthetic contradiction now gives UNKNOWN and retires that target for the visit. Returning to approach cannot recover it. This does not change a valid off-lane preview, CORE measurement, current request, driver authority, command or AUTO behaviour.

The separate 020F disposable copy of #1092 uses these 16 fields. Expect an independent excess warning even with a positive margin. Its selected delta uses the matching Display group. During a step gap a separately labelled TANK Δ can use the selected 020A Current row only when the published tank matches the measured service tank exactly. It does not fill in Display.DeltaLitres. An edit invalidates the forecast. A present enabled quantity remains current intent. It cannot prove a revised target was accepted or delivery completed.

Run `python -B Tools/Fuel020C/test.py` with SDK 8. Add `--frames` for eight synthetic publications from the registered delegates, including 20 L requested with 18.3 L free, a step gap, a resumed rise on SAVE, a revision to 19 L, sealed departure, a newer poll and reset. Nonfinite values become JSON null. No host data is recorded. 2,163 checks passed, including all 34 Fuel/Strategy registrations, both here and in a disposable source comparison with #1083 and #1080 → #1084. The latter also passed Command025 (1,021), PitMax024 (302/86/2,034), rapid return (225), 12 sealed rows, Racing030A (180) and Lifecycle021 (81). Linux Roslyn .NET 8 with C# 7.3 and synthetic host inputs. Windows-only fixtures used temporary compiler and runtime substitutions including AnyCPU. Unused fixture fields only. WPF Release, native rendering, live controls and acceptance remain open.

### Reconciliation with CORE

[034B11 on #881](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8311988766) reports #1083, #1079, #1085 and the scanner reconciliation already in its unpublished candidate. Use only the incremental #1094 diff against #1085 there, preserving CORE's scanner, combined documentation and intake order. The unpublished tree was unavailable for a direct check. Keep #1095 separate.

The #1085 scanner misses 22 names from 18 unresolved expressions. A disposable AttachFuelService expansion resolved the 16 Display fields and three ExitMargin names with their status partners, moving three failures in 16 tests to 17/17 passing including the new group check. No scanner patch is needed on top of CORE's reconciliation. Recheck all 34 Fuel/Strategy names with `python -B Tools/test_dashboard_contracts.py` and run `python -B Tools/Audit-Dashboard.py --contracts "<020F archive>"` against the combined providers. The six manifest errors and extra candidate launch action require separate owner review.
