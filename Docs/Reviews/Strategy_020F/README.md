# STRATEGY 020F — Service Display Contract and Dashboard Reconciliation

**Disposable Cloud candidate · HOLD · #1074 #904 #903 #1069 #881**

[Native editable review copy](Lala-Strategy%20020F%20DEV.simhubdash) · v0.8.2.74 · **contains live command identifiers**. No deployment, native approval or shared intake. Source is the 008B derivative in [007C](../2027-01-02_DASH_007C/README.md), not the Original variant. The two archives have independent root IDs, folder names and metadata. Keep the original and any private edits.

|File|SHA-256|
|---|---|
|007C 008B|6950c260718512618cbdc1497a4c7b3816ea6b0c2e775367e2ac8add4f9d12a6|
|020F|545194a09c72389f66c6f83374b8d8bf20025079a0f386d3a9ef2dce5bae4fd6|

## What the driver sees

The fixed top-left delta remains in litres. STBY uses NORM. EST. FUEL Δ includes only supported fuel. During service TANK Δ is a separate current balance, with no future delivery included. A red OVER amount and the space above it remain independent of a positive race margin. EST marks uncertain capacity and DEG marks degraded guidance. A dash means the value is unavailable. OFF means deselected.

ADDED is the measured visit total. RISE means the last observation increased. REQUESTED is current MFD intent, including a valid edit. Neither implies the crew accepted a change. A brief flat step hides EST. TO GO and the gauge's EST EXIT. A new supported rise can restore them. No new estimate follows an ambiguous edit. Check native controls and crew for completion, tyre fitment and actual repairs.

## Binding inventory

All plugin names below start with LalaLaunch. S denotes Fuel.Service, V denotes Fuel.Service.Display, G denotes Fuel.Guidance. [Strategy contract](https://github.com/Lalabot77/LalaRaceAssist/blob/9765606af29d6219318a757daf68914718951797/Docs/Subsystems/Strategy/Service_Display.md) · [CORE interface](https://github.com/Lalabot77/LalaRaceAssist/blob/031dcccd951198498b795d6405517d65744c2703/Docs/Subsystems/Pit_System/Pit_Commands_And_Fuel_Control.md#confirmed-max-and-zero).

|Disposition|Bindings and destinations|
|---|---|
|Retain 11 S fields|Revision, Visit, State, RequestState, RequestedLitres, TankLitres, DeliveredValid, DeliveredLitres, ProjectionValid, RemainingLitres, ExitFuelLitres. StrategyPit reads the request and addition separately with one retry on a crossed read in the same visit. The original StrategyFuelTank already shows projected exit. No second exit or tank figure in the box.|
|Replace seven reads|S.GuidanceRevision and the three ExitMargin rows and statuses stay exported. Remove the second row-selection calculation from the Pit tile. No dependency on a displayed gauge quantity.|
|Adopt all 16 V fields|Revision, Visit and Delivery guard phases. ObservedRise marks ADDED. RequestState and RequestedLitres supply the preview. SpaceLitres, CapacityStatus, ComparisonValid, ExceedsCapacity and ExcessLitres supply the independent warning. Strategy, Basis, DeltaLitres, DeltaStatus and GuidanceRevision supply the selected balance. Require current source, matching visit in lane, stable positive revisions and G.State READY for a delta. Pre-line V.Visit is zero.|
|Supported alternative|Only in box without a projection, require a current S.TankLitres equal to G.Tank and use G.Runtime.{Push,Norm,Save}.CurrentStatus with Fuel.Delta.LitresCurrent{Push,empty,Save}. Never reuse a prior estimate. The departure balance waits for V.Basis ACTUAL and a newer provider poll.|
|Confirmed control|Pit.FuelControl.MaxZero.{Next,State,Eligible,Pending,Reason,Outcome}. Exactly one Pit.FuelControl.ApplyMaxZero button at (728,85), 170 square per route, indexes 6/7/26. Existing muted grey and active blue artwork. ZERO or INTERMEDIATE offers MAX, MAX offers ZERO. Require a coherent ready MAN offer, existing live authority and all service, overlay and replay vetoes. Outcome records the prior operation. No remembered direction, inferred thresholds, repeat, key simulation or CLEAR ALL addition.|
|Retain|Existing 25 s traffic, gauge, ±1 L locations and inhibition, command feedback, repair countdown highlights and tyre intent. Independent falling PitRepairLeft and PitOptRepairLeft support activity. Fitted stays unknown. Pit.Debrief COLLECTING drives the immediate strip. The unchanged 007C witnessed FINAL appears for remaining AgeSec below five after the out-lap. Warnings and Rejoin take priority.|
|Outstanding|No independent proof of stationary completion, revised-target acceptance or fitment. Missing AutoFuel evidence prevents an estimate and an offer. No stale fallback on loss of authority, visit, service frame or selection. The replay disappearance cause needs aligned native samples.|

## Pins and handoff

|Line|Verified GitHub head|
|---|---|
|main / committed Racing DEV|1946bf3d845c1348f231fc47134a21064adf8bfe / 45f21c8593c88928b2bfa54a5d31a7d067cba1ec|
|#1079 → #1085 → 020F|732bd8cb1c1d38184e86bbad37a03da70a449d0b → fdcfbc5c00d5898ab200a7fd9df0fb03f7ff736a → 9765606af29d6219318a757daf68914718951797|
|#1083|3bd4b0d5a315d13e8feaec0366cd340b0bfb8719|
|#1080 → #1084|5e76794889d14c0929c26e1bd98e0cd34d111ff7 → 031dcccd951198498b795d6405517d65744c2703|
|#1086 archive source|247a85a1934363aebc9eed0ac3df01aa6f4024e1|
|#1091 → #1092|43c73925da5802c7abffdd34bcb78eb155afc5ed → 39ccf2b198ddfec9733663d496e52f4821c9c0f6|

1. [CORE 034B11](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8311988766) reports local 9050dd36 already contains #1075, #1083, #1089, #1079, #1085 and the scanner correction. Preserve that order. On a separate authorised comparison with those inputs, apply only the #1085 → #1094 delta. Preserve the CORE visit result before UpdateFuelService, snapshot order and merged documentation. This unpublished tree was unavailable here. #1080 → #1084 → #1090 → [#1093](https://github.com/Lalabot77/LalaRaceAssist/pull/1093) remains a separate CORE decision. #1093 at fb0289392715395a23a03707dde58d10ce18374f retains the six registrations and action. The tested command line here ends at #1084. Without the confirmed interface, keep MAX/ZERO muted. No instruction here authorises intake.
2. DASH should start from the preserved private export under separate authority. Compare its common 008B ancestor, #1092 and this copy by screen ID, object and binding. [007D](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8311845803) reports four extra Display references and six additional action sites. Map all ten by path, expression and press behaviour before porting. Do not infer the four suffixes or the split between ApplyMaxZero and ClearAll. Replace overlapping reads and guards in place. Do not stack contacts or remove local ClearAll. Keep the 007C wrapper, role, GameRunning, warnings and final trigger. #1086 is the archival input to #1091, not another set of changes to layer on #1092. Roll back by retaining the separate unchanged originals.
3. For offline verification fetch the #1086 object and run `python -B Docs/Reviews/Strategy_020F/verify.py /path/to/strategy/Tools/Fuel020C/test.py` from this checkout with Python 3, Node and .NET SDK 8. Without the argument only the JS fixtures run. [Build script](build.py) recreates the review copy from untouched archives and refuses to replace a file. [Display formulas](display.js) are embedded natively. Nothing runs at plugin build time.
4. Separately require Visual Studio MSBuild Release, matched DLL and package under the authorised native campaign. Compare frames around service steps and edits, immediate departure, Rejoin and the eligible final window. Distinguish a hidden item from an unavailable property or mixed revision. Keep #903 live acknowledgement separate. No host testing here.

## Results

4,492 parent checks. 4,873 candidate checks including eight synthetic C# publications, 2,125 JS sites parsed. Confirmed +20.6 L alongside 18.3 L space and 1.7 L excess. A 20 L request and 8 L added stayed visible through a flat step. SAVE resumed at 9 L added, 11 L remaining and +1 L. An edit to 19 L kept 10 L added and withdrew the forecast. Unchanged gauge, root screens apart from three contacts, resources, archive CRC and structural audit checked. No NCalc execution, SimHub render, touch, physical send, installation or acceptance.

An independent diagnostic reproduced and resolved 22 dynamic service names. With both providers and that diagnostic, seven existing package groups remain. Four ToggleLaunchMode references affect Alerts, Driver, manifest Strategy and this derivative. DASH should verify intended LaunchMode behaviour with CORE before rebinding. Validate the two manifest Strategy PredictedGapAheadSeconds / PredictedGapBehindSeconds sites against PitExit.Ahead.GapSec / Behind.GapSec including identity, sign and availability. Reconcile the VerticalTrafficBar helper v1.0.9 with its v1.1.0 root. Two computed JS provider groups still need dynamic checks. None of these package errors originated in the 020F changes.
