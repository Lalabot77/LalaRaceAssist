# Race Engineer 003B · Detail pages 01–04

22 December 2026 · UKSIM · #881 / #904 · draft [#1014](https://github.com/Lalabot77/LalaRaceAssist/pull/1014) · OWNER REVIEW

The [approved illustrations and native results](../Reviews/2026-12-22_Race_Engineer_003/003B/README.md) replace the four corresponding page designs in [v0.2](Race_Engineer_Technical_Briefing_v0.2.pdf). Keep [Overview v0.3](Race_Engineer_Overview_Technical_Briefing_v0.3.pdf), the [HMI standard](Lala_HMI_Design_Standard.pdf) and the [native construction standard](../Subsystems/Dashboard_Management/Dash_Studio_Development_Standard.md). The remaining pages and traffic redesign require individual owner review. Retain both TASK 002 production holds.

## Layout and interaction

The 1200 × 800 canvas uses the Overview Roboto fonts, dark cards, cyan titles, thin blue borders and violet estimates. The left 903 pixels hold the shared alert area and the page body. The right side retains the linked cyan RETURN and existing interactive traffic strip. This preserves the foreground on held screens even though the drawings use an outlined RETURN. A message covers the header and its taps, with RETURN still available on details. The native acknowledgement action and priority rules are unchanged. No new command, profile, storage or timer.

|Overview tap|Destination and preserved native identifier|Local touch|
|---|---|---|
|Race Remaining|Race Plan · `065cba04-964a-59b1-b8b2-9ecf4faa23aa`|Race Remaining › opens Race Overview (`363fad3c-5140-51bb-8dea-3438dd052807`). This replaces the footer.|
|Est. Stint Remaining|Stint · `038e97a2-9c74-513e-8b27-e977238cd97a`|Read only|
|Track / Air Temps|Weather · `016ec14f-d52f-5bbf-965c-d92ad2240492`|Read only|
|Track Conditions|Track Map · new `2cad4bf2-c652-5165-b524-60c4524b07ef`|Tap the 887 × 555 map to cycle static → driver heading → static within the widget.|

### Clocks

The smallest Overview change fits REAL and SIM on two lines beside race remaining in its original cell. The card, navigation rectangle, banner and other three cells keep their geometry. Each new detail header uses one instance of EngineerClock. REAL reads UTC hours and minutes with Z from the host clock. SIM reads fresh iRacing SessionTimeOfDay seconds in [0, 86400) and formats HHmm. Midnight is 0000. A missing or invalid sample yields dashes. The two clocks have separate labels and no elapsed-time substitution.

**Separate authorisation required.** Add an Engineer display preference defaulting to UTC and an optional local zone. Publish a formatted real clock and per-row start from absolute instants with the zone rules at each instant. Test seasonal offsets, ambiguous and skipped times, date rollover and a fallback numeric offset for ambiguous abbreviations. The current formatted run string lacks a year and offset. For now it stays HH:mm LOC even with REAL in UTC. Do not use today's offset for a scheduled start.

## Binding audit and bounded follow-ups

Audited the reviewed G package and EngineerDisplay, EngineerOverview, EngineerOperations, EngineerContext, EngineerPlan and EngineerTrial before editing. RE below means LalaLaunch.RE. The runtime deliberately binds unsupported values to dashes. Editor examples are for fitting. A zero is retained where it represents a measurement. The following proposals require owner approval and have no implementation in the plugin.

### 01 · Race Plan

* **Live** uses RE.RaceRemaining. **Schedule** uses RE.Run1 through Run4 from the current Follow cursor or detached plan. NOW is the first EST run, subsequent estimates retain EST and detached rows retain PLAN. Driver and engineer occupy separate lines. FUEL is planned fill-to or MAX, TYRES is the planned instruction, and END marks no further planned service. None reports measured service.
* The G RunLine representation has fixed separators. Read its run number, driver, engineer, local start, fuel and tyres only for a complete recognised row. Preserve the source when shortening names. Changed formatting or ambiguous slash-delimited names can withdraw the row. The mode reads the first line prefix. SERVICE PENDING or EXTRA VISIT keeps the held state and withholds unqualified cells. A missing first line leaves the status unavailable. The top-level plan remains read-only throughout.
* **Request** a read-only projection of the existing plan revision, cursor, structured rows, remaining planned service count, target duration, row box/loss, cadence and assignment summaries. Include a signed offset against an identified original only with valid coverage and a matching baseline. Withhold after a hold or gap. Observed trips, current fuel reach and current service loss cannot supply those fields. No extra solver or #929 optimisation.
* **Request** independent, qualified class and overall leader catch estimates with identity, race progress, pace coverage and withdrawal rules. Existing neighbour fight laps do not establish either lapping event.

### 02 · Current Stint

* RE.Overview.Stint and Driver retain observed and partial context. RE.Points supplies the team count over -- and RE.StintPoints supplies the stint change. Preserve #931. An event limit alone cannot establish the next penalty threshold.
* RE.StintElapsedSec, StintRemaining, StintRemainingSec, StintLaps and StintPartial supply duration, laps and estimated progress. Progress is elapsed divided by elapsed plus estimated remaining, only for complete coverage with a positive total. The fixed title backing keeps the progress label readable. StintAverageSec, LastThreeSec and BestSec use the existing eligible crossings and round to hundredths.
* **Request** the next rule-verified incident threshold under #931. Separately expose verified tyre service and continuous and total seat time from covered driver changes. Never assume a new tyre set at a pit crossing or infer a consecutive stint from a name.
* **Request** three summaries from existing qualified history for the previous stint, this driver's previous stint and best comparable team stint. Supply identity, elapsed, laps and eligible average. Current average minus reference average is green below zero, red above zero and neutral at zero. Today all history cells and deltas are unavailable. Only editor and fictional examples illustrate their colours.

### 03 · Weather

* Six cards show track then air (RE.TrackC and AirC in °C), current precipitation with RE.Surface separately, wind, relative humidity, next sunrise and next sunset. The temperature band reserves a trend caption. Preserve negative temperatures. A dry surface, zero current precipitation and forecast probability are distinct. There is no probability estimate.
* Fresh RE.Valid gates DataCorePlugin.GameRawData.Telemetry values. Precipitation and RelativeHumidity require fractions from 0 through 1. [WindVel](https://sajax.github.io/irsdkdocs/telemetry/windvel.html) is displayed in km/h after multiplying m/s by 3.6. [WindDir](https://gist.github.com/teknologika/0127fa9a031ec686537277a954972ad0/8218ca1086a71e517ee22174afd6479f5f451a7a) is converted from radians to numeric degrees. Verify the provider's direction convention before adding compass arrows or a FROM caption. Raw host availability remains to be checked in-session.
* **Request** two qualified trend outputs with a minimum observation window, coverage, noise threshold and reset on gaps. For solar events request the next simulation-dated rise and set, simulation clock and track zone with rollover and absent-event handling. Both cards stay unavailable without these inputs. The desktop date cannot substitute.

### 04 · Track Map

* Reused the owner's LalaTabletV3 native GeneratedStaticMapItem and GeneratedMapItem types and style settings inside EngineerCircuit. Removed inherited bindings and adapted the line, label and dot sizes. There is no artwork, coordinate simulation or private map asset in the package. Static requires RE.Valid and heading additionally requires RE.Driving. Visibility is separate from whether SimHub has circuit geometry. Without geometry the map may remain clear even when the gate is open. Do not rely on a spectator player marker as team identity.
* Use SessionData.WeekendInfo.TrackDisplayName and GameData.TrackName, numeric wind, track temperature and surface, then CurrentSessionInfo.SessionTrackRubberState across the content width. The editor displays its own sample course and red cursor. Class SOF and actual cars on track stay unavailable. Entry totals, visible traffic slots and debug-only values are insufficient.
* **Request** a current, validated class SOF and actual on-track count with explicit exclusions for pit lane, garages, absent entries and stale state. Confirm the native team's marker, heading, labels, map scale and spectator behaviour with authorised moving data before operational use.

## Acceptance boundary

No changes to the shared plugin, Strategy, learning, fuel accounting, lifecycle, Follow, original-plan storage or command authority. No local-time setting or new properties. [Evidence, installed identities and outstanding verification](../Reviews/2026-12-22_Race_Engineer_003/003B/README.md) accompany the [editable package](../../Dash%20Files/Lala-Race%20Engineer.simhubdash). Review 01 first. Screen 05 onward stays on HOLD.
