# TASK 005A — DASH — Native Construction and Verification

> Historical 005A checkpoint. All installation, block and pending statements below refer to that run. [005B](Completion.md) supersedes them. The revised pair now occupies the approved development locations.

**005A partial acceptance · UKSIM released** · [Allocation](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8158161869) · [Recovery](https://github.com/Lalabot77/LalaRaceAssist/issues/881#issuecomment-8158630827) · [Source and binding guide](README.md) · [Package SHA-256](SHA256SUMS.txt)

**Use PREVIEW for inspection.** DEV contains operational targets, simulated keys and learning resets. The installed pair and the revised pair share their respective identities. Keep them separate. The installed pair predates the change to the Shift Assist setting. Its Driver page describes runtime only.

![Configuration and utilities in WPF](native/Hub.jpg)

## Which package is which

|Dashboard and root ID|Installed native export on ENGINEER|Revised editable package, offline only|
|---|---|---|
|Lala-Strategy 005 DEV · `3342d051-ffe0-41ea-9944-1abcc835c21b`|[25/25 members](initial/Lala-Strategy%20005%20DEV.simhubdash) · needs CORE 027 for messages|[DEV](Lala-Strategy%20005%20DEV.simhubdash) · also needs CORE 028 for saved enablement|
|Lala-Strategy 005 PREVIEW · `bbebe796-5768-4ab2-8960-e7323b4f4efc`|[29/29 members](initial/Lala-Strategy%20005%20PREVIEW.simhubdash) · fixed examples|[PREVIEW](Lala-Strategy%20005%20PREVIEW.simhubdash) · fixed UNAVAILABLE example, no plugin dependency|

Both are v0.5.0. The Stage A names and IDs collided with the shelved v0.4.0 pair. Changed the folder, root filename, sidecars, title, description and root ID for each new dashboard. Kept screen and widget identifiers. The initial WPF imports came from separate template folders, with full native exports through Dash Studio after reopening the host. Exported members equal the initial editable files byte for byte. No editor reserialization was qualified. The separate file extraction and resource checks do not establish native reimport.

The amended pair changes only the Driver Shift Assist card and DEV description. The [#1039](https://github.com/Lalabot77/LalaRaceAssist/pull/1039) registration at `8e038d22858fe65f8651030e10de4ba11173b980` supplies read-only `LalaLaunch.ShiftAssist.Enabled`. Strict true and false show ON and OFF. All other values show UNAVAILABLE with a smaller font and a disabled tap. The same `LalaLaunch.ShiftAssistToggle` action remains behind that guard. Runtime `ShiftAssist.State` cannot establish the saved value. CORE 028 was excluded from deployment. Verify the missing-property view and both Boolean values natively before acceptance.

## DASH 005A — Dependency Update

**Offline binding verified · Native qualification pending** · [#1036](https://github.com/Lalabot77/LalaRaceAssist/issues/1036) · [CORE 028 source](https://github.com/Lalabot77/LalaRaceAssist/blob/8e038d22858fe65f8651030e10de4ba11173b980/LalaLaunch.cs#L9238)

CORE 028 was accepted for offline use. The revised pair at `08685058735ce9599299af6a047b9dfab5b85642` already consumes the approved Boolean. This Cloud follow-up preserves all four package hashes. The export reads the current global checkbox. Persistence still requires a successful save and reload.

![Offline Shift Assist states with independent runtime values](images/005A-Shift-Assist.png)

[Editable comparison](source/005A-Shift-Assist.svg) · Synthetic inputs evaluated against the revised DEV card in Node. Inkscape rendered the resulting SVG. The initial WPF capture below predates the change.

The [verifier](verify.py) checks the pinned getter, toggle registration and exclusive input to all five PBA expressions. [50 cases](verify.cjs) cross ten enablement inputs with runtime On, Off, NoData, Cooldown and absent. They check label, size, state colour, tap enablement and toggle colour. All passed. No actions were executed.

For later qualification on an explicitly authorised host, confirm the revised DEV displays UNAVAILABLE and ignores taps without the export. With a separately approved build, verify Boolean true at idle with runtime Off, false with no driver samples, checkbox updates, one toggle per press and withdrawal on property loss. Confirm the revised PREVIEW remains inert. Record save/reload separately. CORE 028 deployment is excluded from DASH 005A.

## What the renderer showed

Licensed SimHub 9.13.11 on UKSIM, 28 December 2026. WPF, waiting for data. The logical canvas is 1060 × 540. Full-screen captures are 1920 × 1080 with letterboxing. Window captures are 800 × 408. Each link opens the complete capture. The cursor and temporary window controls can appear. PREVIEW values are fixed. No live or physical-device inference.

|Surface|Evidence and outcome|
|---|---|
|Configuration|[Full screen](native/Hub.jpg) and [windowed](native/HubWindow.jpg). Six tiles and the left column fit. Each utility returned to the hub. [Driver](native/Driver.jpg) opened and returned before the dependency amendment. Its runtime state view is superseded.|
|Session|[Fixed circuit and cards](native/Session.jpg) and [DEV disconnected](native/Disconnected.jpg). Map and unknown values withdraw. The original generated map styles were compared offline. No active circuit, units or live weather check.|
|Custom Messages|[Fixed long label and inactive 10](native/Messages.jpg), [DEV on ENGINEER](native/Engineer.jpg) and [isolated property probe](native/Missing.jpg). Slot 06 fits with ellipsis. All ten real slots are grey and UNAVAILABLE. The feedback strip is idle.|
|Button Box|[CAR](native/Car.jpg) → [DRE](native/Dre.jpg) → [SIM](native/Sim.jpg) → [REPLAY tab](native/ReplayTab.jpg) → painted BACK to hub. The tab highlight and faces changed locally. Compare [original controls](Sources.md). DEV StreamDeck and its resource bytes match production. No key or replay command tested.|
|Fuel Calculator|[Original layout in PREVIEW](native/Calculator.jpg). The original widget is softer than the host heading at full scale. The header return worked. DEV definition and class sidecar match the standalone source. No reset tested.|
|Learning|[Track](native/Track.jpg) and [Shift](native/Shift.jpg). Seven gear rows and bottom controls fit. Both returns worked. No learning, lock, beep or reset action tested.|
|Local navigation|[Idle](native/Idle.jpg) → gallery → gear → hub → [Basic Practice](native/Basic.jpg) → [Advanced Practice](native/Advanced.jpg) → Track Data → Advanced Practice. Launch and Track Data appear on Practice. No operational shortcut test. Two simultaneous DEV windows held Advanced and Basic separately. The second opened Basic while the first retained Advanced.|
|Detail and reserve|[Stage A illustration only](images/15-Detail-Practice.png). Both reserve targets, nested settings routes and local returns checked statically. Fuel rendering, exact recovery after restart and all mode/detail combinations remain open.|

### Metadata and H2H

The probe used NCalc isnull for absent names and a false fallback for absent flags. JavaScript required a string and a strict Boolean. All ten rows took the missing path. For each NN from 01 to 10 the verifier checks `LalaLaunch.Pit.CustomMessageNN.Name`, `.Configured` and the corresponding `LalaLaunch.CustomMessageNN` target. Feedback uses Pit.Command.Active, DisplayText and Severity. No fallback action or message body. Configured confers no authority and gives no delivery evidence.

Automatic execution review rejected the combined temporary DLL and template update before any write. The exact [CORE 027A](https://github.com/Lalabot77/LalaRaceAssist/pull/1032#issuecomment-8152281006) artifact at `e860ca797724ba321bd2574bf1ca20b50279c7bc` matched SHA-256 `F1E231515BBAD55C934FB87FBD45777F38EA4788AA931B3CF4DD3C3D0575EC41`. It was never installed in this task. Prior catalogue System.Object declarations and string/Boolean values do not prove native binding. Configured names, native true/false handling with #1032, active feedback, expiry and withdrawal after replacement remain open.

[#1035](https://github.com/Lalabot77/LalaRaceAssist/issues/1035) used an isolated 800 × 408 widget host without the live visibility gate. It retained the inherited IDs and local next-screen behaviour, with simulated keys stripped. [Racing](native/Racing.jpg) → [Track](native/OnTrack.jpg) → [Delta](native/Delta.jpg) rendered distinct pages. A second instance started the widget on Racing and advanced to Track while the first stayed on Delta. No aliasing observed in that sequence. Save/reopen, live content and the original key-bearing paths remain unqualified. No ID correction.

## Verification and recovery

1. **Compilation** not applicable. No shared plugin or project change.
2. **Automated logic passed.** 14 contract tests. [Candidate checks](verify.py) and [JS cases](verify.cjs) covered 213 utility and reserve expressions, 100 slot cases, 10 saved-setting inputs including opposing runtime states, 768 Main cases, 799 home bindings with three inputs, 103 field cases, 726 Fuel combinations, 48 fixed details, 21 service steps and 76 Pit expectations.
3. **Static and integration partial.** CRC, paths, root/listing, screen references, touch bounds, local returns, specific original widget bytes, two packaged Roboto fonts and protected Main, Fuel, Pit and overlays checked. DEV has 113 root screens, 98 reachable interactive pages. PREVIEW has 180 and 172 respectively, with zero executable expressions, actions or simulated keys. The advisory audit exits 1 with 28 error, 26 warning and 21 information groups. Six production errors remain, plus the inherited Launch popup and 21 properties supplied on separate branches. Keep #943, #944, #950, #960, #1016 and #1017 open. Property Snapshot list reviewed: yes, existing Pit and ShiftAssist groups apply. No exports changed here.
4. **Manual native partial.** Evidence above. The no-action requirement failed once. The renderer navigation bar hid before a Next click landed. The underlying DEV brightness-increase action fired at 17:23:44 UTC, logged 100 → 100. Global settings stayed byte-identical. Avoid transient renderer controls over DEV buttons. No message, pit service, simulated key, reset, replay or connected test. This is a test incident, with no evidence of a persistent change.

Host closed normally. Original ENGINEER DLL `3C8F809FB5E8B79C15C1BCD7DEC1503BE222C5972F3F178D0A1AE24E7A406216` stayed installed. Restored affected SimHub settings, cache and backup files and retained test-only screen states privately. Removed the temporary probe from the host to private storage. All 3,443 baseline files matched, with no missing or extra files outside the new pair. This includes production, ENGINEER assets, both snapshot locations, profiles, histories and shelved [004B](../2026-12-26_Strategy_Dash_004B/README.md). No owner drift was found in the previous protection set.

Retain draft #1038, [Stage A rollback](https://github.com/Lalabot77/LalaRaceAssist/commit/0e819290a2c0fb8ce1c65da733ba30fd20ff8197) and unchanged parent #1018 at da2fb1de. Keep CORE 024B–D, STRATEGY 020A and deferred 020B separate. Preserve the Burn Analysis Exit referral for conflicting FuelRemove1 and BurnDisplayToggle. Before acceptance, obtain a fresh slot and execution clearance, compare owner edits, qualify the revised exports through editor save, reopen and independent native reimport, and complete the outstanding checks above. No production replacement, acceptance or merge.
