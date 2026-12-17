# Race Engineer Overview · owner review

**Development candidate 5d063e0** on the #933 construction standard. [Download the visual review](Overview_Review.zip) · [Field sources](Matrix.md) · [Screen map and every root tap](Navigation.md) · [Edit in Dash Studio](../../Features/Race_Engineer_Dash_Studio.md) · [Full v0.3 brief](../../Product/Race_Engineer_Overview_Technical_Briefing_v0.3.pdf).

## Compare page one with the editor

|Approved reference, illustrative only|Native Dash Studio editor without replay|
|---|---|
|![Page one artwork](Screenshots/Reference.png)|![Overview in Dash Studio](Screenshots/Editor.png)|

Open the images at original size. [Previous editor](../2026-12-17_Dash_Studio_Development/Before.jpg) · [Layer tree](Screenshots/Hierarchy.png) · [Idle WPF](Screenshots/Idle.jpg). The illustration uses example values. The native editor uses deliberately static captions. Check idle for dashes and hidden moving bars. The renderer's cursor and hover effects are incidental. The tablet has not been tested.

The 1200 × 800 canvas has four 290 × 84 headers and two columns of 440 × 225 cards. The physical strip aligns with header four. Identity outlines are white and muted magenta. Titles use Roboto and cyan chevrons. Measured values, manual selections and projections have separate labels or headings. A positive rival delta is favourable on either side. Compared with the artwork, target and reach use violet, stop counts say OBS., the example driver is generic and missing penalty and class-exit inputs stay unavailable. Class colours are provided by the matched owner. Names shrink at the width limit, so check readability at the intended distance.

## SimHub 9.13.11 on Windows

These are WPF captures. Dark rectangular masks remove identifying or sensitive fields. A dash in the actual interface means unavailable. Private originals stay off GitHub. Use the filenames and pass table below to distinguish the tested revisions. The source build for all three was the same Release DLL.

|Driving, physical ±5 s|Spotter, physical ±25 s|
|---|---|
|![Measured context with race time and physical traffic](Screenshots/Driving.png)|![Missing fuel prompts local update](Screenshots/Spotter.png)|
|Normal driving shows FUEL & STINT and time to pit. Masked values were present privately.|No confirmed quantity. The amber reminder replaces all four headers. No observer zero.|

|Question|Inspect|Expected and observed|
|---|---|---|
|Do alerts release the header?|[Box](Screenshots/Box.png) → [Traffic](Screenshots/AfterBox.png) · [Spotter after tap](Screenshots/Traffic.png) · [Current Stint](Screenshots/Stint.jpg)|Box or fuel first, then ordinary traffic when applicable. Acknowledging is local. A separate tap after the banner clears opens Stint. RETURN goes home. The strip shows actual overlaps.|
|What happens when rank is lost?|[Withdrawn](Screenshots/Withdrawn.png) → [Recovered](Screenshots/Recovery.png)|In the spotter camera-change window ranks and class comparisons disappear and return. The physical panel stays team-centred. The images alone do not identify a camera.|
|What happens at substitution?|[After handover](Screenshots/Handover.png) · [Local correction example](Screenshots/Manual.png)|Driving replay changed driver while holding the same entry. The next observed stint requested a quantity after exit. Separate spotter trial confirmed a synthetic 3 L and decreased with progress. No evidence for an automatic full tank.|
|Does text fit?|[Before](Screenshots/BeforeFit.jpg) → [After](Screenshots/AfterFit.jpg)|Synthetic WPF test copies replace only example inputs. Wide characters clipped the number at first. Four JS size bindings now preserve the prefix and ellipsis. Minute gaps fit. No universal font/client guarantee.|
|Can I edit once?|[Overview](Screenshots/PropagationA.jpg) and [Ahead](Screenshots/PropagationB.jpg)|One saved child caption SHARED 904 appeared in both native test views. This disposable edit is absent from the candidate. See also the [linked layer experiment](../2026-12-17_Dash_Studio_Development/README.md).|

### Build identification

All images above except Reference are authoring or rendering evidence from this development run. Use the following SHA-256 prefixes to identify the exact dashboard input before temporary renaming. Only title, top-level ID and package path differed in the isolated imports, except where a fixture is explicitly identified.

|Input|Image files and context|
|---|---|
|5d063e0 · 6050168a196e · final|Editor crop, Idle, Driving, Spotter, Traffic. AfterFit uses the final sizing with synthetic strings.|
|75b2ff648b2a · corrected banner and notices|Hierarchy, Box, AfterBox and Stint after native export/reimport. PropagationA/B follow the test caption edit. BeforeFit is the synthetic control before text sizing.|
|d62bd5273ee7 · first pass|Withdrawn, Recovery, Handover, Manual. Same plugin and data sources. These windows were not all rerun after the four sizing bindings.|
|Owner PDF page 1|Reference is a crop from the approved Overview v0.3 design.|

## What to review

- [ ] Compare proportions, compact typography, card order and outlines with the reference at the intended display size.
- [ ] Check the class relationship highlight versus the class edge colour, overlap and legibility on each scale.
- [ ] Confirm that the unsupported fields, local plan, measured and estimated states are clear.
- [ ] Check masked header taps, RETURN and the existing Fuel → Confirm and Pit → Adjust routes.
- [ ] Try a caption change using the [maintenance guide](../../Features/Race_Engineer_Dash_Studio.md). Check the exported font set before returning a package.
- [ ] Keep unsupported status, live and tablet checks open. Review temporary evidence retention before any merge. No release approval.

## Verification

|Level|Result|Evidence and limits|
|---|---|---|
|Compilation|PASS|Visual Studio MSBuild 18.12.3, Release / Any CPU, C# 7.3, .NET Framework 4.8. Zero warnings and errors. Final rebuild reproduced the tested DLL hash.|
|Automated logic|PASS|168 Engineer checks, 23 packaged Driver/Strategy expressions, 4,269 adapter frames (198 off-camera, 165 rank loss, 190 solo), compiled WPF controls and all applicable Strategy suites. The adapter is independent of rendered captures.|
|Static / integration|PASS|270 property references, 20 local actions, 366 NCalc expressions. Four JS size bindings checked separately. Audit, CRC, original IDs, native links, H2H bytes and font checks passed. 528 main items with 58 containers. One 98-item traffic definition. Zero generic numbered names or blank bound text in the root and traffic definition.|
|Manual SimHub|PARTIAL|Both Daytona roles at recorded speed, Zandvoort solo P1 with self comparison suppressed, all four header taps, six cards, gallery, detail RETURN, manual quantity, scale persistence and shared editing. Sought into test windows then used continuous 1× for the observed transitions. No full-race, physical tablet, browser or multiplayer sign-off.|

Native Save/Export expanded two fonts to 35. Moving the licence and notice beside the root definition removed the scanner errors. Both notices survived export. The corrected export reopened and rendered. The final four sizing bindings were imported, rendered in both roles and saved. A further export/reimport after those bindings was not repeated. An early tap near warning expiry opened Stint. The corrected header now explicitly hides the underlying controls while a message is present. Steady-banner retests passed. A tap on the exact expiry frame remains unproven. The host reported a fuel-learning stale diagnostic during short replay windows. This is not a matched driver learning or persistence test.

For remaining limitations see [Matrix](Matrix.md). No new engine, driver command path, subpage design, profile schema or shared calculation. Retain #929, #931 and #932. Restore by returning to the matched accepted fbb1ea8 pair. The test installation was removed, 1,993 protected files verified and runtime access released.

- Tested DLL SHA-256 `542953cf79b2ccc7850561514eff21dcd21eaa24334eaec0419532763e5fe684`
- Candidate archive SHA-256 `6050168a196e16475a12efdaf312127f8bfa2f0154cb9126a60003b27694a347`
