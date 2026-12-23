# 003D · Binding and action audit

23 December 2026 · [Review index](README.md) · [Draft #1014](https://github.com/Lalabot77/LalaRaceAssist/pull/1014)

## Before editing

The Race Engineer dashboard owns presentation. The 003B native map and clocks and 003C H2H, draft exits, service widget and dense strip remain the starting point. EngineerDisplay, EngineerOverview, EngineerContext and EngineerOperations own validity, subjects, priority and local transactions. Opponents owns racing rivals and pit projections. CarSA owns spatial slots. Strategy, profiles, lap references and fuel maths remain read-only upstream. Consumers are the tablet, Dash Studio and the two guides. Behaviour changes cover display, navigation, selection and guarded readouts only. No assembly, setting, profile, command or lifecycle change.

Main f3256495 differs from held G 46c822d5 in the Engineer archive. #956 at 24f3e4af precedes G. #1014 at bfc908c9 retains 003B/C. The Alerts archive is identical on all four revisions. Preserve #985 as historical. Preserve #903, #904, #919, #929, #931 and #932. The 26 owner manifest entries verified, including the written decisions. Earlier comparison sheets stay historical. See the [v0.4 draft](../../Product/Race_Engineer_Dashboard_Briefing_v0.4_DRAFT.md) for the single dependency register.

## Input and action map

RE means LalaLaunch.RE. Withdraw absent, stale or unqualified data. Check zero independently of absence. Driving means the fresh local driver. No camera-relative substitution.

|Surface|Available source and action|Boundary to enforce|
|---|---|---|
|Overview and shared chrome|RE.Message, Overview.Severity, Acknowledge, EngineerClock, linked navigation and four header targets|ChooseMessage owns BOX, fuel, traffic and pit advisory order. Mask 1200 or 903 pixels. Keep return and visit dismissal reachable. UTC default and simulation clock stay separate.|
|01|Run1–4 via RunLine, RaceRemaining, plan status and original Race link|Local starts, plan or forecast provenance. Stops counts observed visits. No reconstructed original, actual schedule, time shift or remaining optimisation.|
|02|Points, StintPoints, observed laps and durations, LastThreeSec, StintAverageSec, BestSec|Keep missing threshold and history unknown. Preserve partial stints.|
|03|TrackC, AirC, Surface, valid raw Telemetry.Precipitation and RelativeHumidity fractions, WindVel m/s, WindDir radians|LalaLaunch and EngineerOverview read the intensity path. [Telemetry reference](https://github.com/SemSodermans31/iFL03/blob/main/iracing.cpp) supports units. From/to and host availability unverified. No inferred solar dates or trends.|
|04|EngineerCircuit static and driver-heading switch, rubber, numeric wind, surface|Driver guard for heading. No observer marker claim or roster count.|
|05 / 07|Ahead or Behind and Overview distance, signed pace and FightLaps. Opp.Ahead1 or Behind1 for matched ratings and LapsSincePit|Require index, number, rank and validity. Laps since pit is neither tyre age nor guaranteed full stint. Physical slots are mixed class. Withhold ambiguous nearest same-class rather than pairing a different rival.|
|06|EngineerDuel, H2HStratDash, h2hrace, h2htrack and h2hdelta, Overview.Delta, Stint link|Preserve Driving gate. Last versus eligible stint best is not a live delta.|
|08|Window, Board1–8, Track.Ahead1–5 and Behind1–5, matched Car slots|Window pins leader, redistributes edges and owns duplicates. Match physical index and number, never join on row ordinal alone. No unqualified PB, PEN or drill.|
|09|Fuel, Burn, Reserve, Mode, Push, Normal, Save, Target, Reach, PitLap, StintRemaining, Confirmed, AgeSec, Reminder|Operation gives selected reach only. Reminder covers missing or 1200 s old manual report without measurement. All four entries invoke Preview.|
|10|PreviewFuel, PreviewBurn, LitreUp/Down, BurnUp/Down, Preview, Apply and Cancel|Only revision-checked drafts. Preserve explicit Apply, Reload and both Cancel exits. Reserve litres are read-only.|
|11 / 12|EngineerStop, FuelAdd, Tyres, ZeroMax, AddUp/Down, TearOff, Repair, ToggleServices, BoxSec, LossSec|ZeroMax toggles. AddDown from MAX uses capacity, not headroom. Never chain. Preserve deselection. Loss already includes lane loss.|
|13|AutoPit, PitPopup, DismissPit, Lane, RejoinCurrentPitPhaseName from PitEngine, PitLite.Live.TimeOnPitRoadSec, Pit.Box.Active and ElapsedSec, PitExit.TimeToExitSec|Require driver and current lane for player clocks. Lane timer latches after exit. Zero exit estimate can indicate missing. Do not use local estimates as elapsed.|
|14|REPanel, graphical inputs, WideTraffic, TrafficScale, Bar1–10, Board1–8, PitExit.Valid and ActivePitCycle, signed neighbour magnitudes|Preserve scale independently of selection. PitExit is a player class model distinct from local service intent. No trend history from rendered frames. Keep selection during temporary display.|
|Rejoin|Alerts LalaAlerts.djson RejoinAssist parent and DashRejoinWidget.djson|Existing MsgCx changes MsgCxPressed and also calls other engines. No button dispatches MsgCx in the supplied Alerts root, parent or child. Do not repurpose Engineer Acknowledge. Preserve external cancellation, suppress observer routing and verify on host before acceptance.|

### Recovery

Restore the dashboard and tests together from bfc908c973e558c69420d7704311a65c2ecf04e4 through a reviewed revert. Keep the current installed files and prior evidence. No history rewrite. Check protected touches, rapid pulses, identity withdrawal, zero fuel, boundary laps, in-lane clocks, overlay arbitration and visual scaling before acceptance.
