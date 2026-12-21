# Incident points and Race Control · [#931](https://github.com/Lalabot77/LalaRaceAssist/issues/931)

**Keep Overview at 25 / -- for the reported example.** The owner saw 25 team points, 1 for the current driver and 13 for the local member in the spotter recording. The matched roster row agreed on 25 and 1. Several other rows returned −1. The event showed unlimited, initial 100 and subsequent 20. This is one reported observation. It contains no issuance or clearance edge. No replay was available here.

## Evidence and subject

* [Official Sporting Code](https://www.iracing.com/iracing-official-sporting-code/), December 8 revision, §§3.5.4–5 and glossary distinguish a maximum resulting in removal from recurring drive-through penalties without resetting accumulated points. The text uses both “exceeded” and “met”. §§7.6.1–6 distinguish a warning, penalty, repairs and other black flag causes. The code describes rules independently of SDK serialization. The specific event settings and Race Control display govern.
* [SDK variable descriptions](https://github.com/kutu/pyirsdk/blob/ff61356973467f4bc0b911813c689cdfaef43293/vars.txt) and [generated declarations](https://github.com/lespalt/iRon/blob/03f3270f30ae8d9a2f8ea08dc692307cc2b964d6/iracing.h) distinguish the three session counters. [DriverInfo structure](https://sajax.github.io/irsdkdocs/yaml/driverinfo.html) and [WeekendInfo](https://sajax.github.io/irsdkdocs/yaml/weekendinfo.html) are partial community references. [Another implementation's hosted settings interpretation](https://github.com/iracedeck/iracedeck/issues/887) supports the field mapping hypothesis. It cannot establish the event configuration or zero/unlimited encoding.
* T denotes DataCorePlugin.GameRawData.Telemetry, Y denotes DataCorePlugin.GameRawData.SessionData. W is Y.WeekendInfo.WeekendOptions. [Property catalogue](../../../Resources/SimHub-property-catalog.json) confirms the paths exist in a sample, including literal unlimited on both warnings. Treat YAML and telemetry as separate updates.

|Source|Meaning and admissible use|Withdraw or verify|
|---|---|---|
|T.PlayerCarTeamIncidentCount|Session team total in points, current RE.Incidents source|Nonnegative integer including zero, bound player entry only. A decrease interrupts stint attribution. Check solo independently.|
|T.PlayerCarDriverIncidentCount|Team's current driver's session count|Key by matched active UserID. A return can resume a prior count. Never subtract across substitutions.|
|T.PlayerCarMyIncidentCount|Player's own session count|Key by local DriverUserID, including while relieved. A different current driver can add team points while this stays flat.|
|Y.DriverInfo.DriversNN.TeamIncidentCount and CurDriverIncidentCount|Roster cross-checks for entry and current user respectively, supported by #931|Find exactly one CarIdx match with expected team or solo ID, number and driver. NN is the row ordinal. Suppress conflicted joins, measure delay, do not backfill the team total from a stale row. DriverInfo.DriverIncidentCount is separate and unqualified here. No opponent visibility guarantee.|
|W.IncidentLimit|Raw legacy limit. A finite positive value is a candidate DQ ceiling|Verify DQ-only, combined and no-limit rules. Explicit unlimited can coexist with finite warnings. Missing or malformed stays unknown.|
|W.IncidentWarningInitialLimit / IncidentWarningSubsequentLimit|Candidates for first drive-through and subsequent increment in points|Require matched rule panel and threshold crossings. No universal default for 0, absent, unlimited or one-shot.|
|T.SessionFlags / CarIdxSessionFlags[index]|Client display vs indexed flags. Snapshot the corresponding SessionFlagsDetails if available|Confirm bit representation, entrant, cadence, visibility and clearing in each role. Missing array, sentinel, unknown scope or conflicting subjects leave penalty unknown.|
|T.PlayerIncidents|Incident event log bitfield where populated|No count or proof of an unserved sanction. Weight penalties and service selections cannot provide it either.|

[SDK constants](https://github.com/lespalt/iRon/blob/03f3270f30ae8d9a2f8ea08dc692307cc2b964d6/irsdk/irsdk_defines.h) and [client flag table](https://sajax.github.io/irsdkdocs/telemetry/sessionflags.html) give black 0x10000, DQ 0x20000, service allowed 0x40000, furled 0x80000 and repair 0x100000. Decode as a bit set after validating availability. Check signed high bits, simultaneous flags and SDK version. A matched current black flag can support a **flag shown** status. It alone cannot specify cause, service type, time remaining or clearance. Separate active, cleared and unknown from historical threshold crossings. Require corroborated Race Control assessment and service/clear transitions with continuous coverage before reporting outstanding or served. Losing coverage returns unknown. Never clear on pit entry alone.

## Existing paths reviewed

|Surface|Observed implementation and consequence|
|---|---|
|Driver Dash / LalaAlerts-LalaDash, Strategy MainScreen, Alerts Overlay / LalaAlerts|INCIDENT uses team total over IncidentLimit with missing limit defaulted to unlimited. The colour expression substitutes 500 for unlimited and 0 for absent points, then subtracts. Driver gradient endpoints are 2 and 6 remaining. Visibility uses changed(2000, team), completed laps ≥0 and IsOnTrackCar. This can highlight resets too. The separate Strategy readout can display UNLIMITED alone or default team to zero. No warning ladder. The Lovely TK embedded LalaAlerts copy has the same fallback, separate Lovely functions use TeamLINQ.|
|Messaging|SignalProvider IncidentCount reads the current-driver scalar. MessageEngine binds Eval_IncPoints to an IncidentPointsEvaluator with default ≥14. This warning has no event-rule authority.|
|Driver lap validity|LalaLaunch tracks a positive local My delta for player lap invalidation. Rejoin evidence and shared learning remain independent.|
|Engineer|EngineerSession samples team total and raw limit. EngineerDisplay exposes Points to Race, Our car and the WPF header. These legacy displays can still show 25 / unlimited. Overview binds Incidents with a nonnegative guard and literal / --. Changes or absent counters exclude pace. Entry-boundary changes stay unassigned. A gap into lane now clears earlier partial points. Historical mixed/partial intervals do not contribute driver totals.|
|Traffic|CarSA combines several flag types into compromised status 122. A legacy detail line can include PEN. The compact Overview does not infer an active sanction. Individual decoder discrepancy and lifetime review are in [#938](https://github.com/Lalabot77/LalaRaceAssist/issues/938).|

## Proposed bounded follow-up

After verification, project one read-only snapshot from the existing entry context and session, with observation time, generation, subject IDs, independent nullable team/current/local counters, explicit rule states (unknown, finite, unlimited), next DT points, points remaining, separate DQ ceiling and qualified flag evidence. Do not change RE.IncidentLimit, Points, driver alerts, stored schema or learning. Register any approved new RE fields in CarOppH2H. A later common consumer must preserve the subject and validity of every field. Invalidate on unbound identity, reset or stale publication. Do not infer the event rule from values alone.

Conditional on inclusive assessment and a verified repeating rule, for total T below first F show F. At or above F show F + (floor((T−F)/S)+1)×S for positive step S. Use checked wide arithmetic. Recompute from total after jumps. Show remaining as target minus total. Withhold DT at or beyond a finite DQ, if DQ precedence is unknown or if a required step is missing. A DQ ceiling reached is still separate from an observed DQ flag. Decide with the owner how to label a DQ-only next consequence and coincident boundaries.

|Synthetic T|25|99|100|101|119|120|123|164|
|---|---|---|---|---|---|---|---|---|
|Candidate next DT at F=100 S=20 unlimited DQ|100|100|120|120|120|140|140|180|
|Remaining|75|1|20|19|1|20|17|16|

These values assume the rule has been verified. At T=100 the previous sanction might still be pending. The default unverified case returns no prediction. [Executable cases](scenarios.py) include malformed inputs, zero, jumps, unavailable recurrence, finite DQ precedence and overflow. [Windows to verify](Laptop.md) include the missing event-rule and penalty edges.
