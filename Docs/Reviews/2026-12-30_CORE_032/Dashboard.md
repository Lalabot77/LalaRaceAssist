# CORE 032 — Race Header Authority and Publication Contract

## Dashboard development briefing · for DASH 005C follow-up

**OWNER REVIEW · design handoff only.** Keep #1053, its #1038 parent and the installed pair unchanged. The [v1 producer](README.md#exact-proposed-v1-contract) is proposed. Wait for separate producer and package authority. No import, command or runtime work is requested.

### What to display

Use the following as meaning and test expectations. Layout may vary by package. Keep a total and a remaining value visibly distinct. The clock examples use total hours without 24-hour wrap.

|State|Main example, top / bottom|Shared Session, Limit / Time left|
|---|---|---|
|Confirmed lap cap before green, including unresolved secondary time|LAP CAP / 26 LAPS|26 LAPS / --|
|Lime Rock green, then lap seven|LEFT OF 26 LAPS / 26 LAPS, then 19 LAPS|26 LAPS / --|
|Counter unavailable|LEFT OF 26 LAPS / --|26 LAPS / --|
|Valid zero laps or one lap|LEFT OF 26 LAPS / 0 LAPS or 1 LAP|26 LAPS / --|
|Timed formation|RACE DURATION / 24:00:00|24:00:00 / --|
|Timed sprint|LEFT OF 20:00 / 14:15|20:00 / 14:15|
|Proven dual|26 LAPS + 20:00 / 19 LAPS + 14:15|26 LAPS + 20:00 / 14:15|
|Proven dual, timer expired|26 LAPS + 20:00 / 2 LAPS + 00:00|26 LAPS + 20:00 / 00:00|
|Timed expiry while still racing|TIME EXPIRED / 00:00|20:00 / 00:00|
|Overall leader finished, player still racing|OVERALL LEADER / FINISHED|20:00 / -- if timed|
|Player finish or cooldown|Existing Finish view|-- / --|
|Missing, unsupported, invalid or withdrawn header in race|RACE / -- or existing unavailable route|-- / --|

Use separate units for simultaneous constraints. The fixture uses a slash within a dual line. A wide layout can use two labelled columns. Preserve either supported side if the other is missing. No uncertain time marker, fake zero, hidden administrative countdown, pace conversion or forecast fallback. The static Time left cell may never hold laps. Preserve pre-start countdowns elsewhere and the existing non-race timers.

### Consume one revision

Use one JS Text evaluation for the whole presentation unit, ideally a single multiline text item. The following is illustrative pseudocode. `readOnce` and `view` refer to the validated [offline reference](contract.cjs), not installed extensions. Port to the supported Jint subset, including safe integer checks. Resolve existing non-race, observer and finish routes first.

```js
// Whole Strategy header, one call to $prop inside readOnce.
var h = readOnce(function (name) { return $prop(name); });
var lines = view(h, false);
return lines === null ? "" : lines.join("\n");
```

For Driver use the same read and format one compact line, e.g. `19 / 26 LAPS` or `14:15 OF 20:00`. For Race Engineer preserve its availability and subject gate. Show both constraints when present and keep estimated fuel or driving time separately labelled. Shared Session uses `view(h, true)` for both values. Design for independent units and stable styling so a second FontSize or visibility evaluation cannot silently change the meaning.

- Validate the entire envelope before use. Catch both lookup and parse errors. Missing plugin, unsupported version, invalid type, missing key or impossible pair withdraws the unit. Explicit null removes only its field. Test `value === null` before formatting. Never use truthiness for 0, a cached previous header, local timers, JS shared state or a second raw race expression. Treat unknown format with valid laps as useful.
- NCalc can retain simple existing routes such as `isnull([LalaLaunch.RaceFinish.PlayerSnapshotActive],false)`. No demonstrated safe NCalc JSON decoder. Do not split the string or regex its fields. Keep parent selection independent of forecast or race-length calculation.
- Two Text bindings can read different revisions, even with identical code, an epoch check in each, a shared widget or duplicate reads around each expression. The [probe](Qualification.md) reproduced the split. If native multiline typography cannot fit, qualify a native single-evaluation layout, or present self-contained data and leave atomic layout acceptance open. Do not promise cross-item or cross-device frame synchronisation.
- Old dashboards ignore the additive property and keep their existing limitations. On an older plugin the future race consumer fails closed. Do not copy forward the #1053 raw race fallback. Existing non-race behaviour stays behind positive non-race selection with its race veto. No operational changes.

### Package map and acceptance

1. **Strategy.** [005C inventory](https://github.com/Lalabot77/LalaRaceAssist/blob/823b30086fc700db30fc72b3b062d4f64e040519/Docs/Reviews/2026-12-30_Strategy_Dash_005C/Authority.md#inventory) covers 44 Main pairs, 16 race-only, 14 shared and 14 non-race across Basic/Advanced. Preserve shared out-lap and pit routing, final/850, 800/900, class-only and observer priority. Account for Shared Session's two text items, font sizing and 12 DEV / 17 PREVIEW links. Change fixed examples, illustrations and assertions together. Remove `TIME?` everywhere in future outputs, including grid, formation, utility and unresolved dual fixtures. Preserve the historical evidence.
2. **Driver and Engineer.** A byte-string survey of main's package JS and djson members found 17 raw `Telemetry.SessionTimeRemain` occurrences in Driver and 64 in Strategy. Engineer had one `RE.RaceRemaining` reference. No `Race.Header` in those three packages. These are occurrences, not a count of eligible race headers. Inventory each active package and route before migrating race-only sites. Retain unrelated launch, fuel, pace, service and command bindings.
3. **Later verification under #904.** Use an editable isolated copy after producer review. Verify single evaluation, parse and fallback on the actual host, formula errors, package version compatibility, editor round trip, missing plugin and malformed values, replay recovery, same-frame transitions, dim/normal WPF and web, tablet and phone. Test worst-case dual width including 32766 and 167:59:59, hours beyond 24, singular, zero, clipping and missing sides. Check hidden pages, callback cost and native render cadence. Preserve #1032/#1039 dependencies, #1053's existing advisory findings and all safety holds. No deployment or acceptance follows from this brief.

RETURN TO: Lala Dev Control Centre
