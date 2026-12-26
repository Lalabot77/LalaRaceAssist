# SimHub property catalogue • UKSIM • 23 December 2026

[Review](README.md) · [All 14,541 reviewed names](Properties.csv) · [Candidate source registrations](Candidate.csv) · [Field decisions](Matrix.csv) · [Repeat capture](#repeat-capture)

**Use the smaller tables for GitHub search.** Download the full CSV for spreadsheet filters, provider, provenance, availability and dashboard references. The canonical [plugin inventory](../../Internal/SimHubParameterInventory.md) defines plugin behaviour. This catalogue records evidence from a particular host.

|Search table|Names|What it covers|
|---|---:|---|
|[LalaLaunch](LalaLaunch.csv)|2,346|Reviewed names in the installed export, including 390 RE fields|
|[iRacing telemetry](Telemetry.csv)|425|GameRawData.Telemetry, including player scalars and indexed car arrays|
|[Roster](Roster.csv)|3,305|SessionData.DriverInfo fields, including indexed slots|
|[Sessions](Session.csv)|5,259|SessionInfo, results and timing paths|
|[Remaining session data](OtherSession.csv)|2,345|WeekendInfo, options, setup, camera, qualifying, splits and radio schema|
|[Host and other providers](Host.csv)|861|GameData, Computed, CurrentSessionInfo, LovelyPlugin, PersistantTrackerPlugin and other reviewed providers|

## What the export establishes

Licensed SimHub 9.13.11, installed Lala v1.1, Live selected, IRacing waiting for data, game isRunning false. The Complete catalog JSON records 2026-12-23 17:50:56 UTC. The file picker offered JSON. CSV is a derived review format. The alternate Current property view option describes a filtered properties-only export. Its output format and filter behaviour were not exercised.

One Complete catalog operation captured 14,755 unique property names and 229 actions across 16 provider prefixes with the game-specific display switch off. The JSON includes simHubVersion, generatedAt, activeGame, properties (name, type, value) and actions (name). Provider is the name prefix. There is no separate owner, validity, unit, update interval or driver/observer contract. Of the 14,755 names, 14,271 were System.Object. Treat a boxed type as unknown until checked. Generic type names in the public table omit assembly details.

All 10,909 SessionData and 425 Telemetry names were present without driving, as were 295 GameData and seven Computed properties. The names can reflect available schema or cached paths. They give no assurance of current values, units, game support, index coverage or spectator availability. No populated capture was authorised in this session. DriverValue and ObserverValue are therefore unknown across the catalogue. Source-based units are a separate annotation. No value or availability was inferred from a default.

The private original stays outside git. The published view excludes 214 names through provider, device, custom-expression, identifier and sensitive-name filters. No raw values, action lists, machine paths, IDs of participants or hardware mappings are included. A field such as Drivers01.UserID is a schema key. It contains no driver's identifier. The [candidate table](Candidate.csv) lists 2,469 reviewed source registrations separately, including 512 RE keys. All 2,347 installed LalaLaunch names match source. The 122 missing from the host include 115 new fields plus Ahead, Behind and Leader LastLap and four H2HRace/H2HTrack side Name fields from earlier work. Check both DLL and archive before diagnosing missing text.

## Reuse and limitations

- Filter by exact prefix and preserve spelling, including PersistantTrackerPlugin. A match in a template is evidence of an expression, not proof that it currently works. LiteralOrAliasReferences scans 324 installed djson files and repository packages. Conventional GameData aliases are candidates. Dynamic concatenation and optional provider scripts require separate inspection.
- Strategy and Driver already read precipitation and Car.iRatingSOF. Strategy also uses WindDir and Computed.Fuel_LitersPerLap. Its fuel estimate cannot replace Engineer source selection. Installed templates use GameData.ABSLevel, TCLevel and BrakeBias. Verify the actual setting rather than an intervention flag, setup default or cockpit display scale.
- Use explicit missing tests. Zero is a valid quantity, gap, elapsed time, offset or service component. In JavaScript avoid truthiness as an availability check. In NCalc use a sentinel outside the domain and a separate validity flag where zero can be a provider default.
- Resolve SessionData slots by CarIdx, number and user plus team where applicable. A one-based Drivers01 slot is not car index 1. Verify rank and current subject after camera or seat changes. Never reuse a prior occupant's pace.
- Test both an unmodified clone and a disconnected fixture. The former detects missing providers. The latter isolates geometry, formula rendering and touch conflicts. Preserve native IDs, linked layers, font licence and widget contents. Test through the centre and edge of transparent widgets. An invisible child can leave an active outer host intercepting input. See [the paired test](Audit.md#touch-and-cancellation).
- Use the [Dash Studio standard](../../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md) for construction, protection and export checks. Record exact membership by host version before changing a shared contract.

## Repeat capture

1. Secure exclusive allocation for the intended state. Arrange separate inactive, active driver and team spectator observations under the appropriate authority. Stop if another session owns the host. Follow the repository preflight and record version, DLL hash, selected game, capture time and role privately.
2. With the licensed original open, choose Available properties in the left menu. Clear search, select All plugins, leave Search inside values off. Record Show game specific properties. Choose Export list then Complete catalog. Save JSON in a private location outside tracked files. Check the name and type fields and provider counts. Record the original file hash privately.
3. Repeat with game-specific display on and Current property view for a targeted comparison if required. Check a known raw path and an ordinary plugin path. Do not confuse a filtered view with a full catalogue. Use one file per state. Never overwrite an earlier capture.
4. In each authorised populated state record separately whether indexed identities, session time, lap progression, pit phases, incident rules and controls are present, moving and valid. Compare the same subject before and after a camera change and a seat handoff. Record withdrawal separately. A listed name, non-null sample, plausible value and qualified binding are different findings.
5. Compare sets by exact name and type. Whitelist reviewed schema keys, strip all values and action data, remove assembly qualification, and quarantine new or custom names for manual review. Exclude identifiers, names derived from devices, formula text, settings, personal strings, paths and spreadsheet formula prefixes. Publish only reviewed columns, counts, limitations and version metadata. Keep the originals private.
6. Verify no installed content drift, close the host if initially stopped and record release on #881. Keep active evidence distinct from this inactive snapshot.
