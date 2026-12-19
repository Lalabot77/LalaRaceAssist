# Dashboard packages and control contracts

Scope follows Dash_Integration.md 56–70. Manifest entries are independent assets requiring plugin >=1.1.0 and <1.2.0. All six roots and logical mappings pass VersionManifestAudit. Head2Head uses the spaced logical key Lala-Head 2 Head but the condensed archive and root. Shared widgets inherit parent versions. This is a source and archive audit. No SimHub rendering or input was observed.

|Package under Dash Files|Root version|Size|Root screens|Documents / screens including widgets|Items|Expressions (JS)|Repeat sites|Action entries|
|---|---|---|---:|---:|---:|---:|---:|---:|
|Lala-Driver Dash|1.1.1|960×540|3|20 / 35|937|1,308 (8)|469|12|
|Lala-Strategy Dash|1.1.1|1060×540|13|19 / 47|2,212|1,961 (5)|856|174|
|Lala-Alerts Overlay|1.1.0|720×405|1|11 / 11|349|426 (2)|95|8|
|Lala-VerticalTrafficBar Overlay|1.1.0|160×475|1|2 / 3|43|79 (0)|33|0|
|Lala-Head2Head|1.1.0|1170×450|1|6 / 9|223|382 (0)|71|4|
|Lala-Fuel Calculator|1.1.0|1060×480|3|2 / 4|127|98 (0)|18|14|
|Lala-Race Engineer, candidate|0.1.0|1200×800|17|6 / 24|762|834 (4)|211|30|
|Lala-Lovely Dashboard TK Edition, unlisted|blank|850×480|13|39 / 109|2,543|5,216 (4,786)|3,260|51|
|Lala-Lovely Dashboard, unlisted|blank|850×480|5|39 / 101|2,502|5,168 (4,738)|3,221|51|

First four are release-critical. Last three are comparative only. Archive/Lala-Head 2 Head is historical. Root IsOverlay is false for Head2Head despite manifest type overlay. Verify intended import mode before treating the two metadata meanings as equivalent. Engineer has 17 root screen objects and Metadata.ScreenCount 15. Layer roles make raw count equality unsafe. Retain Engineer-specific tests. Lovely copies use LovelyPlugin, SOELPEC and ControlMapperPlugin. Keep those dependencies out of official release assumptions.

## Scope of the automated pass

The six assets have 60 documents, 109 screens, 3,891 named item records, 4,239 non-JS formula sites and 15 JS sites. Counts include nested definitions irrespective of reachability. Repeat sites equal total minus distinct exact expressions per package. 907 Visible bindings, 65 BlinkEnabled, 8 screen-enabled expressions and 6 overlay triggers were found. All recorded screen minimum intervals and rendering skips are zero. This is not a measured refresh rate. The inventory retains per-site expressions and parent paths including nested groups. Use the commands in [11](11_Verification_and_Evidence.md) and select records by package, file, path, screen, item and kind. The baseline archives are the immutable source for exact whitespace and binding mode.

* Driver root MainScreen, Overlays and Idle lead to DashMain AHD BHD, Racing, Timing, Practice and Head2Head. Inspect auto versus manual mode, including Offline Testing exclusions. Strategy root MainScreen-Basic and MainScreen use StrategyDash.ModeText SIMPLE/ADVANCED. Strategy, Pit, Fuel, Idle, H2H, ShiftAssist, FuelCalculator, TrackLearning, AutoPit, LaunchScreen and Rejoin Assist complete the root. ShiftAssist uses Learn.Enabled, TrackLearning OfflineDataModule. Fuel Calculator root has Screen, Debugging and System. Both official overlays and Head2Head have one root Screen.
* 289 button items. 69 GoTo, 32 Next and 10 Previous behaviour sites across items. 212 TriggerAction entries include 74 literal None and three formula bindings returning 'LalaLaunch.BurnDisplayToggle' (registered 8365). These are overlapping mechanisms. No conclusion of 74 broken controls. Check native behaviour precedence, hit regions, shared masks and hardware separately.
* Engine and ignition JS predicates are repeated in pit popups. Driver PBAlert converts positive seconds to rounded ms and rejects nonfinite values. OnTrackOpp uses OpponentsCount and getopponentleaderboardposition_aheadbehind(1). Check native list presence against physical vs race selection, without replacing plugin targets. 51 case-variant plugin references include LaLaLaunch.RPMInTargetRange and Lalalaunch.ClassLeader.Name. Exact-case drift warrants normalization during related edits. Host case behaviour remains unverified.
* No iRacingExtraProperties token found in extracted inventory. 220 font binaries across six packages represent 40 distinct hashes, 34,308,984 uncompressed bytes vs 5,886,892 distinct. Each package individually has unique font hashes. Preserve independent installs. Also 23 PNG, 23 carclasses, 20 ressources, 6 metadata and 6 JS entries. Review asset rights and references in Dash Studio before removal.

## Reproducible findings

**TH04 / #943.** Driver DashLaunchPopup.djson, Strategy and Alerts dashlaunchpopup.djson, Screen / LaunchToggle, /Screens/0/Items/0/Childrens/6/Childrens/1. Enabled 305×208 button at local (13,174), no binding override. TriggerAction = LalaLaunch.ToggleLaunchMode. No such registration. LalaLaunch.cs 319–345 and 8382 provide LalaLaunch.LaunchMode. Verify manual prime, blocked arm and active abort with one touch and a physical binding. Reach through Driver LalaAlerts-LalaDash, Alerts LalaAlerts and Strategy LaunchScreen. Same stale string in both Lovely copies, outside the proposed edit.

**TH34 / #960.** Strategy ShiftLearning.djson, Screen / ButtonItem, /Screens/0/Items/2/Childrens/7/Childrens/6/Childrens/1. TriggerAction = LalaLaunch.ShiftAssist_Unlock_G7, no override, (720,401), 125×40. Caption reads if([LalaLaunch.ShiftAssist.Learn.Locked_G7]=true, 'LOCKED', 'UNLOCKED'). G1–6 toggle. L8470 forces false and L8478 toggles. Check parity with the existing G7 toggle and stack persistence (3369–86). G8 actions exist. No requirement inferred for an eighth row.

**TH05 / #944.** Strategy root MainScreen-Basic and MainScreen / PitExitPos / FontSize have the following NCalc expression (whitespace condensed).

~~~text
if(abs([LalaLaunch.PitExit.PredictedGapAheadSeconds])>99 ||
abs([LalaLaunch.PitExit.PredictedGapBehindSeconds])>99 ||
[LalaLaunch.PitExit.PredictedPositionInClass]>99,32,38)
~~~

Both gap keys are absent. Text binds the actual Ahead.GapSec and Behind.GapSec (9334/9343), caps above 60 at >60s, displays nonpositive as -- and adds signs. Sizing on raw gap >99 may therefore be unnecessary. Test missing targets, PitExit.Valid, 0/60/61/99/100 and three-digit positions. Keep gap semantics in Opponents. TrackLearning / PitData / Text uses the following unqualified final read despite registration at 8638.

~~~text
If([Lalalaunch.TrackLearning.PitLoss.SourceText] = 'MANUAL', 'Manual',
If([Lalalaunch.TrackLearning.PitLoss.SourceText] = 'DIRECT', 'Direct',
If([Lalalaunch.TrackLearning.PitLoss.SourceText] = 'DTL', 'DTL',
[TrackLearning.PitLoss.SourceText])))
~~~

Qualify consistently and test blank, unknown and all three branches.

**TH11 / #950.** VerticalTrafficBar JavascriptExtensions/LalaDashboardVersion.js L6–16, L46–63. LALA_DASH_VERSION = "v1.0.9" versus v1.1.0 root. The pinned helper returns UPDATE REQUIRED with mocked LalaLaunch.Dashboards.VerticalTrafficBar.ExpectedVersion = 1.1.0. The overlay contains no JS expression site. No visible error claimed. All other helpers return OK. Driver dashidle / Screen / Version and Strategy Idle / Version use lalaDashVersionStatusText() and lalaDashStatusColour(), with lalaDashShowVersionWarning() on Strategy. The helpers compare local with bundled, not GitHub Available. Validate independently from Overview.

**TH33 / #904.** Driver OnTrackOpp.djson / Main, Ahead and Behind / OnRadio.Text use if(isnull([LalaLaunch.Radio.TransmitFrequencyMuted],false)=true, 'MUTED ', 'Tx '+[LalaLaunch.Radio.TransmitFrequencyName]). L9350 returns empty by design. Confirm literal Tx and MUTED intent. Do not substitute local channel identity.

**TH19 / #904.** Strategy StreamDeck.djson Car Button BackgroundColor and BlinkEnabled both read [ATSR_Hub.Telemetry_HeadlightFlash]. Label colours use if([ATSR_Hub.Telemetry_Headlight]=1, 'Blue', 'Transparent') and [ATSR_Hub.Telemetry_Wiper]. Check boolean vs colour coercion and absent provider. Popup ThrottleGauge blink uses changed(300,(isnull([ShakeITMotorsV3Plugin.Export.TractionLoss.All],0)>55)) across the three TH04 packages. Driver DashMain Practice ThrottleValue uses 25, WheelSpin 20 plus started and speed limits. Compare thresholds with intentional mode differences. Check PersistantTrackerPlugin.AllTimeBest on Driver timing and Strategy BestLap, plus DriverBehind_00_Gap at missing opponent. Retain neutral output for absent providers.

**TH20 / #933.** In Alerts, Driver and Strategy, PitEntry.djson Screen SelectedServices Text (1,801 characters, SHA-256 prefix e7fbd8f796) combines Fuel.Pit.WillAdd, four dp tyre flags, dpFastRepair, dpWindshieldTearoff and Pit.TyreControl.ModeText. It formats whole litres and constructs a service description from 31 reads. VertTrafficDisplay.djson Screen Traffic BackgroundColor (976 characters, b94e871743) repeats 18 reads of seven keys including Behind01.IsValid, Gap.RelativeSec and PlayerCarInPitStall. Inspect exact formulas via inventory, compare missing values, 0/1/4 tyres, negative gaps around −0.1, pit and out-of-range. Distinguish formatting from service or target selection. No evidence justifies moving business logic into NCalc.

## Host review under #904

Test native and web at logical scale, long names, zero vs unavailable, rounding near a whole litre, high contrast, all declutter levels and dark-mode opacity. Across six packages there are 38 DeclutterMode references, 24 exact Dash.DarkMode.Active expressions and 23 OpacityPct expressions. Compare masks with hit regions, not colour alone. In Strategy force overlap of pit, launch and rejoin (reason >50 with Solo Qualifying exclusion 310), then MsgCx and return. Include Stall changed(20000, ([EngineStarted]=0 and [EngineIgnitionOn]=1)). Record actual overlay order and callbacks on hidden pages. Follow #933 backup, unique template, editable re-export and round trip. No visual, input latency or hidden-cost verdict from source.
