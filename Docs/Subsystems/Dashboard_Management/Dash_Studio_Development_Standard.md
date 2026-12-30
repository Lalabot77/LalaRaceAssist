# Dash Studio development standard

Use for every Lala dashboard, overlay or widget change. Dashboard Management owns construction and binding discipline. [HMI](../../Product/HMI_Design_Standard.md) governs appearance. [Dash Integration](Dash_Integration.md) and the relevant subsystem govern meaning and validity. If an output is missing, record the dependency with its owner.

[SimHub 9.13.11 experiment and images](../../Reviews/2026-12-17_Dash_Studio_Development/README.md) · [Engineer maintenance](../../Features/Race_Engineer_Dash_Studio.md) · [Audit](../../../Tools/Audit-Dashboard.py)

## Priority metric assessment

For each screen and phase identify the operator, the decision needed now, the primary metric and its authoritative source. Explain its position, size, contrast, units and freshness. Identify competing information and what can move to a subpage. Verify the hierarchy with unavailable, changing and extreme values, simultaneous warnings and automatic phase transitions. Preserve warning priority over routine metrics and check that overlays, navigation and return paths remain usable. DASH owns these presentation decisions. [Subsystem owners](../../Internal/Architecture_Guardrails.md#programme-boundaries) supply meaning and validity.

## Start from an editable copy

1. Identify the accepted commit, ZIP and installed template. Confirm file equality or identify local edits before importing anything. The installed copy may contain the owner's only changes. Coordinate exclusive host use, stop replay and back up the closed host following [replay preflight](../../Internal/SimHub_Replay_Testing.md). Verify hashes. Preserve the installed DLL even for a visual test.
2. Work in an isolated checkout and a uniquely titled test copy. Use **Dash Studio → Dashboards → More → Duplicate dashboard** or prepare a separate archive with a new folder, root filename, dashboard identity and metadata title. Verify its imported name before accepting any overwrite. A renamed ZIP alone still addresses the original template.
3. Open **More → Edit dashboard**. Ctrl+O also opens Recent and All dashboards. Pick a screen in the bottom strip. Record the logical size, idle/in-game/pit roles, overlay trigger, assigned background and foreground, navigation IDs, touch mode, variables, fonts, widgets and dependencies. A screen shown in the editor may be ineligible in the current mode.
4. Decide which file owns each edit. Keep the native export as editable source. A one-time JSON migration must leave real native objects, bindings and IDs editable. Never regenerate over a hand edit during a build. Document any ongoing generator explicitly. Review a semantic JSON diff in addition to the ZIP diff.

## Build a hierarchy the next editor can use

Use short searchable names. Start with the subject, then the purpose and part. Keep stable screen names and IDs on existing routes. Give repeated slots a side and number. Avoid generic Element numbers, position-only names and captions as identifiers. Use the same stem on an invisible hit region and its visible caption.

```text
Overview
  Header                       Layer, screen coordinates
    Header.Race                Group, relative child coordinates
      Header.Race.Surface      locked when structural
      Header.Race.Value
      Header.Race.Tap          transparent, top of group
  Rivals
    Ahead                      Group
      Ahead.Identity
      Ahead.Gap
      Ahead.Tap
  Traffic.Panel                Widget instance
Detail chrome                  Foreground role, linked by consuming pages
  Navigation.Return.Caption
  Navigation.Return.Tap
  Alert                        conditional layer above ordinary objects
```

* Drag **Layer** from the toolbox for folder-like organisation or a single visibility condition over screen-coordinate items. Use **Group** for a bounded unit that moves as one. Give children local coordinates. When moving existing items into a group subtract its origin once, check padding and positioning mode, then inspect all four edges. A hidden or locked parent can explain a child that refuses to respond. Inspect the eye, padlock and formula indicators independently.
* Use the hierarchy filter by name or text. Expand the arrow beside a layer. Select a leaf there when a transparent button intercepts canvas clicks. Lock foundations and completed decorative lines via the context menu. Unlock only the intended component, then restore its lock. Check selection, alignment and stacking after regrouping. Later siblings in the tested JSON draw over earlier ones. The editor hierarchy showed the top items first.
* Set representative **Text**, colour, size and position before adding the binding. Prefer visibly illustrative values such as P12, a wide clock or a clearly labelled preview. Use different initial marker positions. Design for a crowded example and repeat with a long name, a sign and large hours. Keep labels and units separate where values grow. Avoid shrinking all text to fit one unusual name.
* Set editor Visible off for conditional full-width masks and popups. Bind actual visibility explicitly on the mask and its button, or on their shared parent. Test the false-to-true transition. An unbound false can hide a warning permanently. Do not leave an invisible tap region intercepting input. Use editor-only preview state for demonstrations. Never use a plausible number as a formula fallback. Simulate missing plugin, no game, stale session, zero and resumed valid data. A failed formula can expose design text, so missing-data and error-log checks are release gates.

## Choose the smallest native reuse mechanism

|Need|Construction|Boundary to verify|
|---|---|---|
|Same structure in one location|Group or Layer in the owning screen|Move groups. Gate layers. Copying is independent.|
|Same background or controls on several pages|Manage Screens → Add Screen → Background layer or Foreground layer. On **each consumer** choose it under Appearance in the corresponding dropdown.|A role alone produced an empty header. Verify screen ID links and the layout with the toolbar B/F visibility and opacity controls.|
|Repeated gauge or reusable panel|Widgets → Create new widget or Create new widget from selection. Insert Widget on each parent. Right-click its hierarchy row → Edit widget.|Keep one packaged definition with distinct instance IDs. Verify dimensions, background, local coordinates, variables and page settings. A reference inside another package is a separate copy.|
|Local modes such as Race, Track and Delta|Use multiple screens inside a widget. A transparent NextScreenBehavior button cycles the widget.|The lab changed child screen without changing parent. The second instance started on its own default. Verify saved screen, activation and cycling separately.|
|Global navigation|Keep primary screens at dashboard level. Use a native Go to specific screen with the existing ScreenId.|Avoid dependence on crossing widget scope. Strategy ShiftLearning contains parent IDs. Treat these as requiring host testing.|
|Temporary intervention|Use an existing overlay role with explicit trigger, eligible parents, coverage and dismissal. Use a foreground layer for common smaller messages.|Test simultaneous alert, popup, navigation and acknowledgement. Confirm whether a hidden parent still evaluates children before making any cost claim.|

**Linking recipe demonstrated.** Create the shared screen, set its role and clear ordinary roles. On Primary and Secondary assign its ID using Appearance. In the saved definition the keys are `ForegroundLayerScreenId` and `BackgroundLayerScreenId` on the consumers. These point at the shared screen's `ScreenId`. A folder named identically on two pages is insufficient. Edit the source once, Ctrl+S, check both thumbnails and run both pages. Repeat after export/import. Leave full-width exceptions unlinked or give them a different foreground. A single background rail and shared heading survived this test.

A dashboard uses `Screens[].Items`, containers use the exported spelling `Childrens`. An embedded WidgetItem uses `FileName` and a distinct `WidgetUniqueInstanceId`. Check nested files recursively. Do not change a widget's internal IDs just to make another instance. Check the actual parent canvas for clipping and intercepting buttons. Do not assume a widget can accept an arbitrary parameter or an outer page variable. Without a demonstrated parameter contract use a named fixed input, or keep separate semantics in the owner. Investigate Dashboard variables in the editor for local display choices. Test both instances, shutdown, restoration and web clients before relying on scope. Never store fuel, planning, acknowledgement or learning state in a JavaScript variable.

## Bindings and formula troubleshooting

Open the item's property and its fx button. Use the expression editor, check the evaluated result and type, and test the owning mode. These examples distinguish measured behaviour from syntax found in the packages.

|Purpose|Expression or approach|Evidence|
|---|---|---|
|Display a number with explicit rounding|`'NCalc   '+format(12.34,'0.0')`|Lab WPF showed 12.3 inside a nested child.|
|Hide an idle alert until applicable|`not(isnull([GameRunning],false))`|The editor mask was hidden and the idle renderer showed the alert. This is a lab condition only.|
|Negative sentinel with valid zero|`if(isnull([LalaLaunch.RE.PreviewFuel],-1)<0,'--',format([LalaLaunch.RE.PreviewFuel],'0.0')+' L')`|Engineer uses negative for missing quantity. Do not apply to a signed delta.|
|Bound colour|`if(isnull([LalaLaunch.RE.Driving],false),'#FFFFFFFF','#FF929CA8')`|Illustrative ARGB. Verify the target accepts a colour. Keep the role in text too.|
|Stateful test motion|`root.n=((root.n\|\|0)+2)%350;return root.n;`|Lab JavaScript moved Left at a configured 50 ms minimum. This counter is no clock.|
|Null-safe JS text|`var x=$prop('LalaLaunch.RE.RaceRemaining'); return 'JS    '+ (x \|\| 'UNAVAILABLE');`|Lab idle result. For numeric zero use explicit null and range checks instead of truthiness.|

Use NCalc for straightforward visibility, comparisons, formatting and geometry. A tested expression binding is `{"Mode":2,"Formula":{"Expression":"..."}}`. JavaScript uses the editor's JavaScript option, exported here with Interpreter 1 and JSExt 1 on Formula. Prefer JS for a short, readable transformation when nested NCalc becomes hard to debug. Check null, empty strings and finite conversions before coercion. Use a supplied lap-time string when possible. For numeric times test 59.999, minute carry, hours beyond 24 and the owner's sentinel separately. Never strip a sign from a pace comparison or derive an incident limit.

The [SimHub JS reference](https://github.com/SHWotever/SimHub/wiki/Javascript-Formula-Engine) describes Jint, per-formula root and resets on errors. Avoid browser APIs, cross-expression global state and shared mutable extension data. The [Dash Studio wiki](https://github.com/SHWotever/SimHub/wiki/Dash-Studio) is background guidance. Verify against the installed build. Local host settings, pooled engines and remote clients can differ.

When debugging, replace a binding in a disposable copy with a constant of the right type. Restore the property path, then the validity gate, formatting and any colour or motion independently. Check the single plugin prefix, units, group origin and z-order. Compare an advancing Property Snapshot with the same renderer frame. Inspect current host logs for parser, property, resource and JS errors. An unchanged valid measurement is not proof of staleness. A paused frame is not advancing authority. Keep identity checks, class membership, threats, timing, learning, alert arbitration and fuel maths in existing owners.

## Visual and interaction checks

Use the HMI palette and a text or shape cue with colour. Apply matching radii and edge widths to the surface, align captions by baseline and protect descenders. Use inverse video for an intentional focal point. Avoid stacked flashing. A transient foreground must fully cover the intended band and leave RETURN accessible. Verify both corners and centre of every tap target. Keep a native button's SimulateKey disabled and check TriggerAction and Behavior separately. A displayed service plan is local intent. Never wire a dashboard inspection to an actual command.

For a linear gauge test min, max, zero, unavailable and out of range. Bind a group position for a moving bar, keep its children together, gate out-of-range values and prioritise by drawing order without moving the measured centre. Check ties and crossing. For automatic screens test trigger, expiry, manual dismissal and re-entry. Check normal and dim operation, aspect-preserving scaling and the real viewing distance. WPF desktop success cannot establish mobile font metrics, web touch, tablet latency or dark-mode contrast.

## Fonts, cost and packaging

The inspected Driver package contains multiple generations of Roboto. A suffix such as _0 does not prove identical bytes. Inspect name-table family, weight, version, copyright and license and compare hashes. The 2017 Roboto-Regular.ttf and Roboto-Bold.ttf in that package report version 2.137, family Roboto, Google 2011, Apache 2.0. Use the actual family and style, include the matching license and preserve notices for redistribution under the [Apache terms](https://www.apache.org/licenses/LICENSE-2.0). Never assume a current online font license applies to an older embedded binary. Withhold unverified assets.

Keep only font binaries under the template's _SHFonts directory. Place licence and notice files beside the main definition. In the #904 round trip, 9.13.11 tried to identify a font family for each .txt in _SHFonts. Check that the notices survive native export and reattach them before distribution if necessary. Test installed family selection and a missing-font client. The authoring PC may satisfy a reference from another installation. The [community font discussion](https://www.simhubdash.com/community-2/dashboard-templates/romainrobs-collection/paged/50/) suggests testing a real browser. It provides no guarantee of portability. Our two-font lab became 35 distinct files after native save/export. Reopen the actual export and review the font diff every time.

The Properties pane recommends a longer minimum update interval for slower data and describes inheritance from a layer/group. Strategy uses 50, 100, 320, 500, 1000 and 2000 ms overrides. Keep defaults for responsive data until measurement justifies a change. Never throttle timing or alert gates by putting them inside a slow label group. Counts of formula sites are maintenance indicators. Hidden objects may still be evaluated, instances may evaluate separately and fewer source lines do not prove a faster frame. Profile comparable scenes, renderer, refresh rate, device, process CPU/memory, frame delay and input latency before claiming a gain.

## Development dashboard retention

For authorised installed work preserve every production dashboard. UKSIM desktop retains one clearly versioned Strategy DEV and one clearly versioned Engineer DEV for owner review. Archive superseded development copies and optional PREVIEW packages outside the active UKSIM installation under the host allocation. The laptop may retain additional clearly versioned development and test dashboards. Never infer installation from a repository fixture.

* Follow the [editable copy preflight](#start-from-an-editable-copy) under exclusive SimHub and Dash Studio allocation. Give the development copy a clear name such as `Strategy DEV` and a distinct identity. Preserve production dashboards and packages. Before each update compare the installed copy with the last recorded revision. If owner edits or identity conflicts are possible, preserve both versions and resolve the conflict before replacing anything. Retention never authorises overwriting owner changes.
* Update that same development copy as work progresses. Preserve matching editable source and export packages. With the host closed, compare the installed definition and resources with the reviewed export before reporting retention as verified. Record the active and archived identities and verify recovery before any authorised move. Hold ambiguous copies for review. No blanket deletion. Supply a private illustrated PDF for host reviews, synchronised to owner-accessible storage where available. If unavailable record private retention and pending delivery.
* In the existing task handover record the installed name, revision, matching export and required plugin version or candidate commit. Distinguish required and installed builds, flag unmet dependencies and identify provisional, simulated, incomplete or unverified functions for each variant. Keep private evidence out of GitHub. Without runtime access or allocation, record installation as outstanding and retention as unverified.
* Retention grants no production acceptance or release approval. Follow the existing plugin deployment and recovery procedure even when the dashboard requires an unmerged build.

## Return to Git

1. Save, close and reopen. Check Main, Idle, pit, overlays, layer references and widget tabs. Export through **Dashboards → More → Export dashboard** into private staging. Never overwrite a tracked package from the first export.
2. Check one root folder, matching main .djson, metadata, previews, .ressources, .carclasses where used, fonts, licenses, JS extensions and nested resources. Exclude backups, local settings and recording content. Review hidden layers and media for sensitive content.
3. Run `python Tools/Audit-Dashboard.py "Dash Files/Lala-Race Engineer.simhubdash"` with Python 3. The read-only tool checks CRC, case collisions, screen IDs, linked roles, packaged widget filenames and local or root GoTo references. It reports naming, blank bound Text, repeated expression sites and font hashes by count. A match to a root ID cannot prove a child can navigate to it. It does not evaluate formulas, CSS, all images or font licenses. Run the package-specific checks as well.
4. Reimport into an isolated template environment, verify all dependencies, run offline and on representative replay. Check stale withdrawal, genuine zero, role and session transitions, long text, overlapping actions, invalid inputs and timing boundaries at continuous 1× when relevant. Save a representative editor view and clean host renders with the tested build and limits. Follow the contract for private evidence.
5. Return the reviewed export to the worktree. Update the route map, field sources, owner documentation, review notes and changelog. Check unrelated packages and rollback hashes. With the host closed, follow [development dashboard retention](#development-dashboard-retention) and restore other affected data under [replay cleanup](../../Internal/SimHub_Replay_Testing.md#8-cleanup). Report all four verification levels and outstanding device tests.
