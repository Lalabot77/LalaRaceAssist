# Fuel-saving evidence · phase 6

Read LalaLaunch.cs 3867–3992 (seed), 5011–5159 (condition windows and profile), 5331–5351 (stable selection and raw MFD), 5558–5564 (save), 5685–5715 (targets), 11524–11811 (control) and 24720–24816 (authority). Normal means stable qualified burn in the current condition. Profile average is fallback with confidence floor. A held value or Computed.Fuel_LitersPerLap alone cannot justify a stop cancellation. Observe NewData.Fuel, verified finite and current, and the same fractional racing distance as the finish estimate. Distinguish a valid empty tank from missing fuel.

ECO in planning can use the chosen live or stored minimum. Runtime FuelSaveFuelPerLap uses the active dry/wet minimum, including possible seed, else 97% normal. Profile MinFuelPerLapDry/Wet can assist PLAN with the existing guard (default ±10%, adjustable 0–30 in the guarded path). A minimum may be one anomalous lap. The 90% target floor, guard, fallback and push maximum are guidance limits. None demonstrate sustainable saving. #884 is a passive comparison, excluded from every input. A separate STINT margin protects pit reach. SESSION target adds a 40 s per estimated stop no-burn credit (Fuel Model §selector). Never apply that credit again to a distance already service-adjusted.

## Proposed evidence threshold

For the first trial take the second-lowest accepted burn among at least three fresh matching, non-seed laps with existing confidence ready. Thus two observations must support it. If a credible matched configured ECO is also present, use the higher burn of those two estimates. Apply current plausibility limits. Never assume a derived wet estimate, profile minimum alone or one exceptional coast is repeatable. Without supporting observations display required saving as unproven and preserve the stop option. With observations 2.60, 2.85, 3.00 and profile ECO 2.80 this policy accepts 2.85. A target 2.75 would pass the minimum-only test yet fail repeatability. A stricter all-three criterion gives 3.00 and rejects even 2.90. Validate against long clean runs. Reprice pace and recheck the possible extra crossing if saving changes ETA.

For distance D > 0, protected litres P = R outside, zero inside. Required saving per racing lap = max(0, b − (F−P)/D). Compare unrounded required burn against supported sustainable burn. Avoid using clamped display output for feasibility. Example D=4, b=3, R=2, credible save=2.8, all quantities litres.

|Aboard|Inside release|Outside|Required saving inside|Full add if necessary|
|---|---|---|---|---|
|14|normal|normal|0|0|
|12|use reserve|refuel|0|2|
|11.6|save|refuel|0.10|2.4|
|11.2|save at limit|refuel|0.20|2.8|
|11.199|refuel|refuel|0.20025|2.801|
|any with required service|retain service separately|same|evaluate fuel independently|respect box reach and capacity|

With 11.6, a fifth lap needs 2.32 L/lap. Even four laps at worsened sustainable 2.95 exceed aboard. Withdraw the saving claim promptly, restore the full target and recheck reach. In pit avoid issuing a competing save call. After adding 3.4 to 11.6 use the observed 15 and current distance. Until verified, do not count planned additions. If current fuel is oscillating near 11.2, a 0.02 L uncertainty makes exact equality nominal only. Price 11.18 before declaring safe. The model uses an arithmetic epsilon of 1e−9 L, no sensor tolerance. Confidence and a realistic error bound remain host verification items.
