# Race Engineer in Dash Studio

Read the [technical construction standard](../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md) and [baseline assessment](../Reviews/2026-12-17_Dash_Studio_Development/Engineer.md) before editing.

[Screen IDs, diagram and every button rectangle](../Reviews/2026-12-16_Race_Engineer_Package_3/Navigation.md) · [Field ownership](../Subsystems/Race_Engineer.md) · [Property inventory](../Internal/SimHubParameterInventory.md)

## Find the layer

The editable source in Git is [Lala-Race Engineer.simhubdash](../../Dash%20Files/Lala-Race%20Engineer.simhubdash). It is a ZIP with one Lala-Race Engineer folder. The main version 2 definition is Lala-Race Engineer.djson. Keep its .metadata and .ressources sidecars alongside it. Four additional files travel inside the package. H2HStratDash.djson embeds h2hrace.djson, h2htrack.djson and h2hdelta.djson. Preserve filename case as exported for the Windows host.

The prototype and this pass used one-off JSON edits to native Dash Studio objects, followed by repacking and checks. There is no build-time generator or loose master that will overwrite a manual edit. The installed template is a working copy. Exporting it back to Git is essential. No global widget or driver dashboard needs replacement.

The main canvas is 1200 × 800 (3:2). Text uses Arial Narrow bold from the host. No font ships in the archive. Use a 3:2 preview to check fitting. The top 94 pixels are reserved for titles, navigation and alerts. The first three header cells become one title on detail pages. The last quarter holds RETURN. Class uses all available data width. H2H centres the inherited 1060 × 540 widget with 1051 × 429 child views. Automatic pit draws an opaque page and uses a separate bottom DISMISS control.

Each page owns an Items list. Find a screen by Name, then locate a layer using the map's first column. The visible caption and the transparent ButtonItem above it are separate. Later items can cover earlier ones. Keep graphics below the matching button. Keep the message mask and its acknowledgement target above the header. Fixed numeric Element names are local to each screen. The traffic view is repeated inline, not a shared live widget. Repeat changes on all intended pages or deliberately limit the change to one page. The H2H files are packaged copies. Modifying a copy affects only references inside this package.

## Navigation ownership

Dash Studio selects the current screen using native ButtonItem.Behavior. There is no plugin page number. For example Overview Element2 goes to Race Plan using the following behavior.

```json
{
  "$type": "SimHub.Plugins.OutputPlugins.GraphicalDash.Behaviors.Buttons.GotoScreenBehavior, SimHub.Plugins",
  "Settings": {
    "ScreenId": "065cba04-964a-59b1-b8b2-9ecf4faa23aa",
    "DisableButtonIfCurrentScreen": false,
    "ClearNavigationHistory": false
  }
}
```

RETURN uses the same type with ScreenId `37330594-3637-554a-9a4a-531681515a13` and ClearNavigationHistory true. It always goes to Overview. Adjust also has a separate Pit link. Use the local link when staying in the workflow. The Race Plan footer opens Race. Both temperatures and conditions currently open Weather. A native map requires a verified team marker. Traffic detail is the available gallery destination. No unsupported gallery selector is wired.

H2H visibility uses `isnull([LalaLaunch.RE.Driving],false)`. The other state shows a driver reference unavailable notice. The widget's own transparent button uses `SimHub.Plugins.OutputPlugins.GraphicalDash.Behaviors.Buttons.NextScreenBehavior, SimHub.Plugins`. Tap inside the widget to cycle its screens. The inherited rectangles extend past the child's right edge. Use the visible area, not the overflow.

|Widget screen|ScreenId|Child|Button x, y, w, h|
|---|---|---|---|
|Racing|731cff1f-5aba-4d4b-b03c-567deb8f3b1e|H2HRace|2, 2, 1164, 445|
|Track|2c264873-45a2-4425-9bf1-8b26ec501cbf|H2HTrack|0, 0, 1171, 450|
|Delta|0d51f08f-91f1-4dac-9d69-339de6f7852a|H2HDelta|0, 0, 1171, 450|

Delta consumes existing driver references including `[LalaLaunch.LapRef.Compare.ProfileBest.S1DeltaSec]`. There is no separate Engineer PB selector, no observer substitution and no Race/Track switch in the class-rival pages. Their main target is Opponents. The lower physical row belongs to CarSA.

## Binding and action recipes

Look under Bindings → property → Formula → Expression (Mode 2). A ButtonItem.TriggerAction is a literal action name. Keep SimulateKey false. The plugin registers RE actions in LalaLaunch.cs and reads from EngineerSession. Navigation belongs to each dashboard instance. Scale, acknowledgements, dismissal and operational edits belong to one local plugin session, so two displays can affect each other. There is no remote synchronisation or per-device draft. Concurrent displays have not been exercised.

**Vertical scale.** SetScale invokes `LalaLaunch.RE.TrafficScale`. The centre line stays fixed. Up to five markers on each side use separate narrow columns so tied gaps remain distinguishable. Read the same numbered label to the right. For Ahead1Marker, Top and Visible respectively are

```text
432 - min(275,abs(isnull([LalaLaunch.RE.Track.Ahead1.GapSec],99999))*275.0/if(isnull([LalaLaunch.RE.WideTraffic],false),25,5))
abs(isnull([LalaLaunch.RE.Track.Ahead1.GapSec],99999))<=if(isnull([LalaLaunch.RE.WideTraffic],false),25,5)
```

Behind adds the offset. The visibility condition prevents a clipped car appearing exactly at the edge. OUTSIDE on the text row means off scale. OUT is a car status. TrafficOpen76 goes to `56678218-a1a0-5f47-9cdb-48300e7ee015`. This does not change the class window.

**Alerts.** Both opaque text and tap mask use `isnull([LalaLaunch.RE.Message],'')<>''`. Text uses `isnull([LalaLaunch.RE.Message],'--')`. Tap calls `LalaLaunch.RE.Acknowledge`. A temporary traffic message takes priority over estimated five or ten minute pit reminders. Acknowledgement affects only Engineer. A new trip or generation clears the dismissed keys. On detail pages the alert stops before RETURN. Overview and the automatic overlay allow full-width messages.

**Automatic pit.** OverlayTriggerExpression is `isnull([LalaLaunch.RE.AutoPit],false) and isnull([LalaLaunch.RE.PitPopup],false)`. Enable Automatic Engineer pit screen in dashboard settings. The popup needs the monitored car in lane and an undismissed visit. `LalaLaunch.RE.DismissPit` dismisses the overlay until the visit ends or generation changes. Traffic has its own option. Do not reuse driver pit box, limiter, flag, radio or rejoin triggers as observer advice.

**Fuel.** Fuel Element20 both calls `LalaLaunch.RE.Preview` and jumps to Confirm. Quantity uses

```text
if(isnull([LalaLaunch.RE.PreviewFuel],-1) < 0,'--',format([LalaLaunch.RE.PreviewFuel],'0.0')+' L')
```

TriggerAction uses the prefix `LalaLaunch.RE.` followed by LitreDown, LitreUp, BurnDown or BurnUp. Steps are 1 L or 0.1 L/lap. Preview reloads the draft, Apply confirms and Confirm RETURN also calls Cancel. The side traffic link is navigation only. Reopening from Fuel reloads the preview. Check the reported age, quantity and adopted burn in Strategy.

**Pit plan.** The literal TriggerAction names are `LalaLaunch.RE.ZeroMax`, `LalaLaunch.RE.Tyres`, `LalaLaunch.RE.AddDown`, `LalaLaunch.RE.AddUp`, `LalaLaunch.RE.TearOff`, `LalaLaunch.RE.Repair` and `LalaLaunch.RE.ToggleServices`. The last button reads `isnull([LalaLaunch.RE.ServiceAction],'--')`. These edit local service intent immediately. SELECT ALL restores MAX, the retained compound and tear-off without selecting repair. RETURN does not undo service selections. No simulator command is emitted.

## Make a change and return it to Git

1. Back up your installed template and export first. Use a test copy or a clean installation to avoid overwriting another dashboard. Import the package in SimHub, open Dash Studio, locate Lala-Race Engineer and edit the dashboard. Keep the existing screen IDs.
2. Pick the screen in the editor, then its item in the layer list. For example, Overview Element12 holds RACING AHEAD. Change Text for a static label. For dynamic text, edit the Text binding and check missing, zero and long values. A binding overrides a literal on refresh.
3. Change BackgroundColor, TextColor or BorderStyle on the owning item. BorderStyle has four edge thicknesses, BorderColor and RadiusTopLeft, RadiusTopRight, RadiusBottomLeft and RadiusBottomRight. Inspect bound colours before editing a fallback. Preserve signed comparisons, labels and the team highlight.
4. Move the transparent button with its caption. For a new link duplicate an equivalent navigation button, give it a unique Name, set Left, Top, Width and Height, then select the destination screen. Clear any copied TriggerAction unless intentional. Avoid the alert band. Edit H2H in its packaged widget and check every referencing view.
5. Save and reopen. Test idle, valid data, unavailable values, popups and RETURN in the actual renderer. Export the dashboard with its embedded dependencies. Inspect the ZIP root, compare the main and widget definitions against the previous export, then replace only the tracked .simhubdash in the feature worktree. Keep installed backups outside Git.
6. From the solution root, run the established VS Release build followed by `Tools\Test-EngineerDashboard.ps1` and `Tools\Test-Engineer.ps1`. Update this guide, the screen map and any changed binding contracts. Review the staged package and documentation together. No export or release step should include private evidence.
