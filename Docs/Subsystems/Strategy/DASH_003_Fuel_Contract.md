# STRATEGY 020A · DASH 003 fuel publication contract

**Draft for Dashboard Dev review** · #881 / #901 / #904 / #1018. No dashboard changes. [Fuel Model](Fuel_Model_Subsystem.md) owns the operands in [LalaLaunch](../../../LalaLaunch.cs) and [FuelGuidance](../../../FuelGuidance.cs). [Offline controls](../../../Tools/Fuel020A/README.md).

## Reading one update

Prefix every key below with `LalaLaunch.`. New keys are under `Fuel.Guidance.`, abbreviated **G** in the tables. The normal update is the existing 500 ms fuel poll. The existing session refresh can also publish. No UI action is needed.

Read **G.Revision** before and after a group. Use one unchanged positive revision with **G.State = READY**. Reject mixed reads. Revision zero means no current publication. Revision is local to this plugin instance, not a clock, session ID or command acknowledgement. PENDING covers reset and calculation in progress. STALE covers interrupted or expired authority. An old DLL with absent properties supplies no affirmative validity. Do not persist the preceding revision into a new session.

The existing fuel frame, DriverAuthority sample permission and fresh, driving, non-spectating engineer identity gate the sample. Loss of authority, interrupted telemetry, session replacement and witnessed restart withdraw the old publication. A ready sample may still have unusable individual fields. The next poll re-evaluates condition, DATA and inputs. Local controls and raw MFD fields can move before it.

| New suffix after Fuel.Guidance. | Unit / tokens | Meaning and invalid handling |
|---|---|---|
| Revision / State | integer / text | Publication boundary as above. |
| Condition / Data | DRY, WET, UNKNOWN / LIVE, SAVED, NONE | Sampled tyre condition and selected DATA. Neither proves a source. |
| Tank | L | Finite nonnegative driver measurement, including zero. NaN when unavailable. A value above capacity is preserved. |
| Capacity / CapacitySource | L / LIVE, HELD, OVERRIDE, NONE | Unrounded runtime cap. Zero and NONE when absent. LIVE uses restricted DriverInfo first, then GameData MaxFuel or CarSettings_MaxFUEL. HELD uses the existing 30 s limit. OVERRIDE uses configured MaxFuelOverride. |
| SpaceValid | bool | True for measured 0 ≤ tank ≤ supported capacity. Use Fuel.Pit.TankSpaceAvailable. Full means valid zero space. Assumed LIVE, HELD and OVERRIDE degrade supported WillAdd margins. |
| Request | ON, OFF, UNAVAILABLE | ON requires a readable enabled quantity. OFF means effective zero even if a stored quantity remains. Unknown selection or unreadable enabled request invalidates dependent margins. |
| EnduranceValid | bool | Physical Fuel.LapsRemainingInTank only. Requires measured tank and supported positive stable burn. |

LIVE describes where the current base came from. A GameData base can assume unrestricted capacity if restriction evidence is unusable. In that case a supported WillAdd row is DEGRADED. Current and Plan have no capacity dependency. Neither LIVE nor SpaceValid permits a command. [Capacity and measurement](Fuel_Model_Subsystem.md#capacity-and-measurement) defines the checks. Read the sample again after DATA or condition changes.

## Tactical rows

Expand **R** as Push, Norm or Save. For example, the selected SAVE operand is `LalaLaunch.Fuel.Guidance.Plan.Save.Rate`. **B** is Runtime or Plan. All six rows share full-precision arithmetic upstream. Use the existing signed margin outputs, rounded to 0.1 L. Do not multiply rounded rates, infer reserve, convert lap units, cycle sources or build a second resolver in NCalc or JavaScript.

| Property | Unit | Binding rule |
|---|---|---|
| Fuel.PushFuelPerLap / Fuel.LiveFuelPerLap_Stable / Fuel.FuelSavePerLap | L/lap | Runtime Push / Norm / Save, independent of DATA. |
| G.Plan.R.Rate | L/lap | Selected DATA operands for Plan, simultaneous. Zero and NONE if unsupported. |
| G.B.R.Source | text | LIVE accepted runtime, PROFILE saved, SIM simulator, DERIVED_LIVE / DERIVED_PROFILE / DERIVED_SIM percentage from named normal, NONE unavailable. |
| Fuel.LiveLapsRemainingInRace_Stable / G.Plan.Laps | laps | Runtime / selected distance respectively, fractional. Zero when unavailable. No smoothing suffix. |
| G.B.DistanceSource | text | Runtime pace.stint, profile.avg, fuelcalc.estimated or telemetry.lastlap. Selected LIVE can reuse runtime distance, otherwise PROFILE, SIM or PLAN pace. WET_DERIVED denotes dry profile × wet pace factor. SIM_LAPS denotes direct lap count. NONE means unavailable. |
| G.B.R.Base / Reserve / Total | L | Base = matching rate × distance. Fixed reserve once or configured laps × this rate. Total = base + reserve. NaN for unsupported requirement. Values can exceed capacity. Fuel.Contingency.Source gives planner, profile or default configuration. |
| G.Runtime.R.CurrentStatus | text | Gates Fuel.Delta.LitresCurrentPush / LitresCurrent / LitresCurrentSave. Measured tank less runtime total. |
| G.Runtime.R.WillAddStatus | text | Gates Fuel.Delta.LitresWillAddPush / LitresWillAdd / LitresWillAddSave. Tank plus enabled request clipped to space, less runtime total. Requires known request and feasible tank. |
| G.Plan.R.Status | text | Gates Fuel.Delta.LitresPlanPush / LitresPlan / LitresPlanSave. Tank plus enabled request before clipping, less Plan total. Requires known request. Capacity alone cannot disprove intent. |

Status **VALID** supports the signed value including a real zero. **DEGRADED** is supported with identified fallback, including derived burns, simulator burn, fallback pace, default reserve or retained/override capacity where needed. A valid direct lap count need not have a pace. **UNAVAILABLE** withholds that result. Treat all other/missing statuses as unavailable. Legacy numeric zero alone is ambiguous. A positive rate with an identified source may be available before distance. Finite requirement fields can be used independently of request. Never classify an unavailable margin by its sign.

## Existing and deferred surfaces

- Use Fuel.Setup.FuelLevel, FuelLevelValid and FuelLevelSource together only as preparation. Do not replace measured zero. Keep Fuel.MaxTank as the rounded legacy display. Never scale over-capacity evidence into a false feasible result.
- Fuel.Delta.AfterStop.Selected remains a single Plan selector. STBY uses Norm. Fuel.Refuel.SelectedBurnPerLap describes only the selected recommendation. Use Fuel.Refuel.Valid with NextText and its sources. Fuel.Burn.TargetValid applies only to Target and TargetText. Neither validates tactical rows.
- Fuel.Pit.DeltaAfterStop, PushDeltaAfterStop and FuelSaveDeltaAfterStop, including _S variants, remain **laps** before tactical reserve. At zero exit and ten laps remaining a valid PUSH result is −10 laps. _S is an EMA, not an instantaneous operand.
- Burn predictor is a rate, never a qualifying allowance. For Fuel.Burn.Analysis.RemainingLapsMin require measured tank and positive finite MaxObserved. For RemainingLapsMax require MinObserved. Their independent resets and mixed accepted sample stream remain separate from stable burn. No flying-lap or return allowance is supplied.
- Fuel.Pit.WillAdd and FuelOnExit describe what could be added **if applied now**. Request readability does not establish fresh service intent. Suppress service outcome and stale post-visit projections. Use [020E display guidance](Service_Display.md) for pre-service excess and the selected service delta. Suppress ambiguous edits and wait for a fresh poll after departure. Keep CORE 022 actual and CORE 023A Debrief separate. One-way MAX is a separate Pit Control action. No navigation changes. The original Burn Analysis Exit conflict remains with Dashboard Dev.

**Open gates** — Visual Studio Release Any CPU, Windows Strategy suite and authorised SimHub binding checks. Verify null/NaN rendering, simultaneous reads, zero/full/anomaly, profile and condition transitions, authority loss and new-session recovery before acceptance.
