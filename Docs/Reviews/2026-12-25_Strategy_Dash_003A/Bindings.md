# Production binding ledger

Read only at 175ed22b. Fuel and both widget definitions in paint order. Each path inherits parent visibility. Coordinates are local to the exported container. Stored Visible and IsEnabled precede binding overrides. Colours are ARGB. Search a path or action to inspect its expression and fallback.

## Fuel

1060 × 540 · 5bf31317-30f6-48bb-9edc-a4d8bc3c5776

### Fuel 001 · /Fuel gauge

~~~text
WidgetItem   x y w h   941.0 0.0 118.082 541.144
AutoSizeScale = 0.782
WidgetUniqueInstanceId = d2486f2c-4b61-41f3-ae34-91680e7cc53c
FileName = pit fuel.djson
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 002 · /MainMenu

~~~text
GroupItem   x y w h   0.0 0.0 160.0 540.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 003 · /MainMenu/MenuButtons

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 004 · /MainMenu/MenuButtons/Fuel

~~~text
TextItem   x y w h   0.0 497.0 160.0 40.0
FontSize = 35.0
Text = 112L
TextColor = #FF00FFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0L
Bindings.Text.Formula.Expression = if(isnull([LalaLaunch.Fuel.ObserverUnavailable],false),'--',if([Fuel]>0 or (isnull([LalaLaunch.RE.Driving],false) and [Fuel]=0),[Fuel],''+[LalaLaunch.Fuel.Setup.FuelLevel]+'*'))
Bindings.Text.Mode = 2
~~~

### Fuel 005 · /MainMenu/MenuButtons/ExitScreen

~~~text
ButtonItem   x y w h   5.0 390.0 150.0 140.0
IsEnabled = True
BackgroundColor = #00FFFFFF
Visible = True
Behavior.Settings.ScreenId = 8c2e2737-496a-4c82-99c2-f77ff21186ce
Behavior.Settings.DisableButtonIfCurrentScreen = False
Behavior.Settings.ClearNavigationHistory = False
~~~

### Fuel 006 · /MainMenu/MenuButtons/ExitSimple

~~~text
ButtonItem   x y w h   -15.0 390.0 181.0 148.0
TriggerAction = None
IsEnabled = True
BackgroundColor = #00FFFFFF
Visible = True
Behavior.Settings.ScreenId = 946287aa-16fa-4d0c-b711-93ee79201d87
Behavior.Settings.DisableButtonIfCurrentScreen = False
Behavior.Settings.ClearNavigationHistory = False
Bindings.Visible.Formula.Expression = [LalaLaunch.StrategyDash.AdvancedMode]=False
Bindings.Visible.Mode = 2
~~~

### Fuel 007 · /MainMenu/MenuButtons/PitImage

~~~text
ImageItem   x y w h   35.0 255.0 90.0 90.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 008 · /MainMenu/MenuButtons/Stops

~~~text
TextItem   x y w h   0.0 348.0 160.0 40.0
FontSize = 30.0
Text = 31 sec
TextColor = #FF00FFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.0
Bindings.Text.Formula.Expression = format([LalaLaunch.Fuel.Live.TotalStopLoss], '0 sec')
Bindings.Text.Mode = 2
~~~

### Fuel 009 · /MainMenu/MenuButtons/GoToPit

~~~text
ButtonItem   x y w h   0.0 240.0 160.0 150.0
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF000000
Visible = True
Behavior.Settings.ScreenId = 8ee17c36-081a-4261-a447-b979777e2be1
Behavior.Settings.DisableButtonIfCurrentScreen = False
Behavior.Settings.ClearNavigationHistory = False
~~~

### Fuel 010 · /MainMenu/MenuButtons/SessionImage

~~~text
ImageItem   x y w h   30.0 100.0 100.0 90.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 011 · /MainMenu/MenuButtons/Strat

~~~text
TextItem   x y w h   0.0 200.0 160.0 40.0
FontSize = 30.0
Text = 2 Stints
TextColor = #FF00FFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = if(isnull([LalaLaunch.Fuel.ObserverUnavailable],false),'--',If([GameRawData.Telemetry.SessionState]>3, If([LalaLaunch.Fuel.PitStopsRequiredByFuel]=0,'1 Stint', '' + ([LalaLaunch.Fuel.PitStopsRequiredByFuel]+1) + ' Stints'), If([LalaLaunch.StrategyDash.RequiredStopsPreGreen]=0,'1* Stint', '' + ([LalaLaunch.StrategyDash.RequiredStopsPreGreen]+1) + '* Stints')))
Bindings.Text.Mode = 2
~~~

### Fuel 012 · /MainMenu/MenuButtons/GoToStrategy

~~~text
ButtonItem   x y w h   0.0 90.0 160.0 150.0
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF808080
Visible = True
Behavior.Settings.ScreenId = dc001be8-0d06-4662-a3b4-98fc26b429a1
Behavior.Settings.DisableButtonIfCurrentScreen = False
Behavior.Settings.ClearNavigationHistory = False
~~~

### Fuel 013 · /MainMenu/MenuButtons/SessionType

~~~text
TextItem   x y w h   3.0 5.0 155.0 81.0
FontSize = 25.0
Text = Open Qualifying
TextColor = #FF00FFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = [SessionTypeName]
Bindings.Text.Mode = 2
~~~

### Fuel 014 · /MainMenu/MenuButtons/GoToSession

~~~text
ButtonItem   x y w h   0.0 0.0 160.0 90.0
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF000000
Visible = True
Behavior.Settings.ScreenId = 63a041da-022e-4be0-9cc2-14f4fa0a601c
Behavior.Settings.DisableButtonIfCurrentScreen = False
Behavior.Settings.ClearNavigationHistory = False
~~~

### Fuel 015 · /Row 4

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 016 · /Row 4/MaxZeroToggle

~~~text
ButtonItem   x y w h   940.0 0.0 120.0 540.0
TriggerAction = LalaLaunch.Pit.FuelSetMax
IsEnabled = True
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Opacity.Formula.Expression = if([DataCorePlugin.GameRawData.Telemetry.dpFuelFill]=1,100,20)
Bindings.Opacity.Mode = 2
~~~

### Fuel 017 · /Row 4/AddFuel

~~~text
Layer   x y w h   0 0 0 0
Visible = True
Bindings.Opacity.Formula.Expression = if([DataCorePlugin.GameRawData.Telemetry.dpFuelFill]=1,100,20)
Bindings.Opacity.Mode = 2
~~~

### Fuel 018 · /Row 4/AddFuel/AddLbl

~~~text
TextItem   x y w h   797.0 415.0 125.0 100.0
FontSize = 45.0
Text = + 1L
TextColor = #FFFFFFFF
BackgroundColor = #FF000000
BorderStyle.BorderColor = #FF808080
Visible = True
~~~

### Fuel 019 · /Row 4/AddFuel/Add 1l

~~~text
ButtonItem   x y w h   790.0 400.0 140.0 130.0
TriggerAction = LalaLaunch.Pit.FuelAdd1
IsEnabled = True
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 020 · /Row 4/RemoveFuel

~~~text
Layer   x y w h   0 0 0 0
Visible = True
Bindings.Opacity.Formula.Expression = if([DataCorePlugin.GameRawData.Telemetry.dpFuelFill]=1,100,20)
Bindings.Opacity.Mode = 2
~~~

### Fuel 021 · /Row 4/RemoveFuel/RemoveLbl

~~~text
TextItem   x y w h   647.0 415.0 125.0 100.0
FontSize = 45.0
Text = - 1L
TextColor = #FFFFFFFF
BackgroundColor = #FF000000
BorderStyle.BorderColor = #FF808080
Visible = True
~~~

### Fuel 022 · /Row 4/RemoveFuel/Remove1l

~~~text
ButtonItem   x y w h   640.0 400.0 140.0 130.0
TriggerAction = LalaLaunch.Pit.FuelRemove1
IsEnabled = True
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 023 · /Row 4/FuelSource

~~~text
Layer   x y w h   0 0 0 0
Visible = True
Bindings.Opacity.Formula.Expression = if([LalaLaunch.Pit.FuelControl.Mode]=0,30,100)
Bindings.Opacity.Mode = 2
~~~

### Fuel 024 · /Row 4/FuelSource/State

~~~text
TextItem   x y w h   490.0 467.0 125.0 55.0
FontSize = 33.0
Text = PUSH
TextColor = #FF00FF00
BackgroundColor = #FF000000
Visible = True
Bindings.Text.Formula.Expression = [LalaLaunch.Pit.FuelControl.SourceText]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = [LalaLaunch.Pit.FuelControl.Source]
Bindings.TextColor.StartColor = #FF00FF00
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FF00FFFF
Bindings.TextColor.MiddleColorValue = 3.0
Bindings.TextColor.EndColor = #FFFFA500
Bindings.TextColor.StartColorValue = 2.0
Bindings.TextColor.EndColorValue = 4.0
Bindings.TextColor.Mode = 4
~~~

### Fuel 025 · /Row 4/FuelSource/Label

~~~text
TextItem   x y w h   490.0 412.0 125.0 55.0
FontSize = 33.0
Text = STRAT
TextColor = #FFFF0000
BackgroundColor = #FF000000
BorderStyle.BorderColor = #FF808080
Visible = True
Bindings.TextColor.Formula.Expression = [LalaLaunch.Pit.FuelControl.Fault]
Bindings.TextColor.StartColor = #FF808080
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FF808080
Bindings.TextColor.MiddleColorValue = 1.0
Bindings.TextColor.EndColor = #FFFF0000
Bindings.TextColor.StartColorValue = 0.0
Bindings.TextColor.EndColorValue = 2.0
Bindings.TextColor.Mode = 4
Bindings.BlinkEnabled.Formula.Expression = [LalaLaunch.Pit.FuelControl.Fault]=2
Bindings.BlinkEnabled.Mode = 2
~~~

### Fuel 026 · /Row 4/FuelSource/Source

~~~text
ButtonItem   x y w h   480.0 400.0 145.0 130.0
TriggerAction = LalaLaunch.Pit.FuelControl.SourceCycle
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF00FF00
BorderStyle.Bindings.BorderColor.Formula.Expression = [LalaLaunch.Pit.FuelControl.Source]
BorderStyle.Bindings.BorderColor.StartColor = #FF00FF00
BorderStyle.Bindings.BorderColor.EnableMiddleColor = True
BorderStyle.Bindings.BorderColor.MiddleColor = #FF00FFFF
BorderStyle.Bindings.BorderColor.MiddleColorValue = 3.0
BorderStyle.Bindings.BorderColor.EndColor = #FFFFA500
BorderStyle.Bindings.BorderColor.StartColorValue = 2.0
BorderStyle.Bindings.BorderColor.EndColorValue = 4.0
BorderStyle.Bindings.BorderColor.Mode = 4
Visible = True
Bindings.IsEnabled.Formula.Expression = if([LalaLaunch.Pit.FuelControl.Mode]=0,false,true)
Bindings.IsEnabled.Mode = 2
~~~

### Fuel 027 · /Row 4/FuelMode

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 028 · /Row 4/FuelMode/State

~~~text
TextItem   x y w h   335.0 467.0 125.0 55.0
FontSize = 33.0
Text = AUTO
TextColor = #FFFF00FF
BackgroundColor = #FF000000
Visible = True
Bindings.Text.Formula.Expression = [LalaLaunch.Pit.FuelControl.ModeText]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = [LalaLaunch.Pit.FuelControl.Mode]
Bindings.TextColor.StartColor = #FF808080
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FF00FFFF
Bindings.TextColor.MiddleColorValue = 1.0
Bindings.TextColor.EndColor = #FFFF00FF
Bindings.TextColor.StartColorValue = 0.0
Bindings.TextColor.EndColorValue = 2.0
Bindings.TextColor.Mode = 4
~~~

### Fuel 029 · /Row 4/FuelMode/Label

~~~text
TextItem   x y w h   335.0 412.0 125.0 55.0
FontSize = 33.0
Text = REFUEL
TextColor = #FFFF0000
BackgroundColor = #FF000000
BorderStyle.BorderColor = #FF808080
Visible = True
Bindings.TextColor.Formula.Expression = [LalaLaunch.Pit.FuelControl.Fault]
Bindings.TextColor.StartColor = #FF808080
Bindings.TextColor.EnableMiddleColor = False
Bindings.TextColor.MiddleColor = #FF000000
Bindings.TextColor.MiddleColorValue = 1.0
Bindings.TextColor.EndColor = #FFFF0000
Bindings.TextColor.StartColorValue = 0.0
Bindings.TextColor.EndColorValue = 1.0
Bindings.TextColor.Mode = 4
Bindings.BlinkEnabled.Formula.Expression = [LalaLaunch.Pit.FuelControl.Fault]=1
Bindings.BlinkEnabled.Mode = 2
~~~

### Fuel 030 · /Row 4/FuelMode/Mode

~~~text
ButtonItem   x y w h   325.0 400.0 145.0 130.0
TriggerAction = LalaLaunch.Pit.FuelControl.ModeCycle
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FFFF00FF
BorderStyle.Bindings.BorderColor.Formula.Expression = [LalaLaunch.Pit.FuelControl.Mode]
BorderStyle.Bindings.BorderColor.StartColor = #FF808080
BorderStyle.Bindings.BorderColor.EnableMiddleColor = True
BorderStyle.Bindings.BorderColor.MiddleColor = #FF00FFFF
BorderStyle.Bindings.BorderColor.MiddleColorValue = 1.0
BorderStyle.Bindings.BorderColor.EndColor = #FFFF00FF
BorderStyle.Bindings.BorderColor.StartColorValue = 0.0
BorderStyle.Bindings.BorderColor.EndColorValue = 2.0
BorderStyle.Bindings.BorderColor.Mode = 4
Visible = True
~~~

### Fuel 031 · /Row 4/BurnMode

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 032 · /Row 4/BurnMode/State

~~~text
TextItem   x y w h   180.0 468.0 125.0 55.0
FontSize = 33.0
Text = LIVE
TextColor = #FFFF00FF
BackgroundColor = #FF000000
Visible = True
Bindings.Text.Formula.Expression = [LalaLaunch.Pit.FuelControl.DataText]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = [LalaLaunch.Pit.FuelControl.DataColor]
Bindings.TextColor.Mode = 2
~~~

### Fuel 033 · /Row 4/BurnMode/Label

~~~text
TextItem   x y w h   180.0 413.0 125.0 55.0
FontSize = 33.0
Text = DATA
TextColor = #FF808080
BackgroundColor = #FF000000
BorderStyle.BorderColor = #FF808080
Visible = True
~~~

### Fuel 034 · /Row 4/BurnMode/DATA

~~~text
ButtonItem   x y w h   170.0 400.0 145.0 130.0
TriggerAction = LalaLaunch.Pit.FuelControl.CycleData
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FFFF00FF
BorderStyle.Bindings.BorderColor.Formula.Expression = if([LalaLaunch.Fuel.Refuel.DataMode]='LIVE','Magenta', if([LalaLaunch.Fuel.Refuel.DataMode]='SAVED','Cyan', 'Red'))
BorderStyle.Bindings.BorderColor.Mode = 2
Visible = True
~~~

### Fuel 035 · /PitExitCue

~~~text
Layer   x y w h   0 0 0 0
Visible = False
Bindings.Visible.Formula.Expression = [LalaLaunch.RejoinCurrentPitPhase]=4
Bindings.Visible.Mode = 2
~~~

### Fuel 036 · /PitExitCue/RectangleBack

~~~text
RectangleItem   x y w h   0.0 0.0 160.0 540.0
BackgroundColor = #FF696969
Visible = True
~~~

### Fuel 037 · /PitExitCue/ExitLineDist

~~~text
TextItem   x y w h   0.0 59.0 160.0 251.0
FontSize = 37.0
Text = 125m
TextColor = #FFFFFFFF
BackgroundColor = #FF0000FF
Visible = True
Bindings.Text.FormatString = 0m
Bindings.Text.Formula.Expression = [LalaLaunch.PitExit.DistanceM]
Bindings.Text.Mode = 2
Bindings.Height.Formula.Expression = [LalaLaunch.PitExit.DistanceM]*2.375
Bindings.Height.Mode = 2
~~~

### Fuel 038 · /PitExitCue/ExitLineTime

~~~text
TextItem   x y w h   0.0 0.0 160.0 65.0
FontSize = 35.0
Text = Exit 23s
TextColor = #FFFFFFFF
BackgroundColor = #FF000000
Visible = True
Bindings.Text.FormatString = Exit 0s
Bindings.Text.Formula.Expression = [LalaLaunch.PitExit.TimeS]
Bindings.Text.Mode = 2
~~~

### Fuel 039 · /PitExitCue/RectangleMain

~~~text
RectangleItem   x y w h   0.0 60.0 160.0 480.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 040 · /PreGreen

~~~text
Layer   x y w h   0 0 0 0
Visible = True
Bindings.Visible.Formula.Expression = [GameRawData.Telemetry.SessionState]<4
Bindings.Visible.Mode = 2
~~~

### Fuel 041 · /PreGreen/Row 3

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 042 · /PreGreen/Row 3/BurnData

~~~text
TextItem   x y w h   690.0 310.0 240.0 60.0
FontSize = 50.0
Text = 3.20
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.Refuel.SelectedBurnPerLap]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = [LalaLaunch.Pit.FuelControl.DataColor]
Bindings.TextColor.Mode = 2
~~~

### Fuel 043 · /PreGreen/Row 3/BurnDataLabel

~~~text
TextItem   x y w h   690.0 255.0 240.0 40.0
FontSize = 35.0
Text = BURN PLAN
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 044 · /PreGreen/Row 3/Stops

~~~text
TextItem   x y w h   160.0 310.0 240.0 60.0
FontSize = 50.0
Text = 2 Stop
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0 Stop
Bindings.Text.Formula.Expression = [LalaLaunch.StrategyDash.RequiredStopsPreGreen]
Bindings.Text.Mode = 2
~~~

### Fuel 045 · /PreGreen/Row 3/StopsLabel

~~~text
TextItem   x y w h   160.0 255.0 240.0 40.0
FontSize = 35.0
Text = STOPS
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 046 · /PreGreen/Row 3/Cont

~~~text
TextItem   x y w h   400.0 310.0 300.0 60.0
FontSize = 50.0
Text = 1.2 Laps
TextColor = #FFFFA500
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = format([LalaLaunch.Fuel.Contingency.Laps], '0.0 Laps')
Bindings.Text.Mode = 2
~~~

### Fuel 047 · /PreGreen/Row 3/ContLabel

~~~text
TextItem   x y w h   400.0 255.0 300.0 40.0
FontSize = 35.0
Text = CONTINGENCY
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 048 · /PreGreen/Row 2

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 049 · /PreGreen/Row 2/RefuelTgt

~~~text
TextItem   x y w h   420.0 160.0 260.0 60.0
FontSize = 50.0
Text = 43L
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = format([LalaLaunch.StrategyDash.NextRefuelTargetLitres] + 0.49, '0L')
Bindings.Text.Mode = 2
~~~

### Fuel 050 · /PreGreen/Row 2/RefuelTgtLabel

~~~text
TextItem   x y w h   420.0 105.0 260.0 40.0
FontSize = 35.0
Text = PIT TARGET
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 051 · /PreGreen/Row 2/FuelNeeded

~~~text
TextItem   x y w h   160.0 160.0 260.0 60.0
FontSize = 50.0
Text = 117.3L
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.0L
Bindings.Text.Formula.Expression = [LalaLaunch.PreRace.TotalFuelNeeded]
Bindings.Text.Mode = 2
~~~

### Fuel 052 · /PreGreen/Row 2/NeededLabel

~~~text
TextItem   x y w h   160.0 105.0 260.0 40.0
FontSize = 35.0
Text = PLAN TOTAL
TextColor = #FF808080
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 053 · /PreGreen/Row 2/StartFuel

~~~text
TextItem   x y w h   680.0 160.0 260.0 60.0
FontSize = 50.0
Text = 34L
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0L
Bindings.Text.Formula.Expression = [GameRawData.Telemetry.PitSvFuel]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = [GameRawData.Telemetry.PitSvFuel]-[LalaLaunch.StrategyDash.NextRefuelTargetLitres]
Bindings.TextColor.StartColor = #FFFF0000
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FF00FF00
Bindings.TextColor.MiddleColorValue = 1.0
Bindings.TextColor.EndColor = #FFFFFF00
Bindings.TextColor.StartColorValue = 0.0
Bindings.TextColor.EndColorValue = 10.0
Bindings.TextColor.Mode = 4
~~~

### Fuel 054 · /PreGreen/Row 2/StartFuelLabel

~~~text
TextItem   x y w h   680.0 105.0 260.0 40.0
FontSize = 35.0
Text = MFD SET
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 055 · /PreGreen/Row 1

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 056 · /PreGreen/Row 1/InfoTextLine1

~~~text
TextItem   x y w h   165.0 5.0 775.0 80.0
FontSize = 35.0
Text = DATA LIVE | LAP PROFILE / BURN LIVE
TextColor = #FFFF00FF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = [LalaLaunch.PreRace.LiveFacingBasisText]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = [LalaLaunch.Pit.FuelControl.DataColor]
Bindings.TextColor.Mode = 2
~~~

### Fuel 057 · /PracticeOrOfflineTesting

~~~text
Layer   x y w h   0 0 0 0
Visible = True
Bindings.Visible.Formula.Expression = [SessionTypeName]='Offline Testing' or [SessionTypeName]='Practice' or [SessionTypeName]='Warm Up'
Bindings.Visible.Mode = 2
~~~

### Fuel 058 · /PracticeOrOfflineTesting/Background

~~~text
RectangleItem   x y w h   163.0 6.0 772.0 379.0
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 059 · /PracticeOrOfflineTesting/Row 3

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 060 · /PracticeOrOfflineTesting/Row 3/Stint

~~~text
TextItem   x y w h   690.0 310.0 240.0 60.0
FontSize = 50.0
Text = 3.20
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.Burn.Analysis.CurrentStint]
Bindings.Text.Mode = 2
~~~

### Fuel 061 · /PracticeOrOfflineTesting/Row 3/StintLbl

~~~text
TextItem   x y w h   690.0 255.0 240.0 40.0
FontSize = 35.0
Text = AVG STINT
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 062 · /PracticeOrOfflineTesting/Row 3/ResetStint

~~~text
ButtonItem   x y w h   700.0 248.0 214.0 125.0
TriggerAction = LalaLaunch.BurnAnalysisResetCurrentStint
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FFFF0000
Visible = True
~~~

### Fuel 063 · /PracticeOrOfflineTesting/Row 3/Avg

~~~text
TextItem   x y w h   400.0 310.0 300.0 60.0
FontSize = 50.0
Text = 3.66
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.Burn.Analysis.Avg3]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = if([LalaLaunch.Fuel.Burn.Analysis.AvgSampleCount]<3,'Gray','White')
Bindings.TextColor.Mode = 2
~~~

### Fuel 064 · /PracticeOrOfflineTesting/Row 3/AvgLbl

~~~text
TextItem   x y w h   400.0 255.0 300.0 40.0
FontSize = 35.0
Text = AVG 3 LAPS
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 065 · /PracticeOrOfflineTesting/Row 3/ResetAvg

~~~text
ButtonItem   x y w h   444.0 248.0 214.0 125.0
TriggerAction = LalaLaunch.BurnAnalysisResetAverages
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FFFF0000
Visible = True
~~~

### Fuel 066 · /PracticeOrOfflineTesting/Row 3/Last

~~~text
TextItem   x y w h   160.0 310.0 240.0 60.0
FontSize = 50.0
Text = 3.39
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.Burn.Analysis.LastLap]
Bindings.Text.Mode = 2
~~~

### Fuel 067 · /PracticeOrOfflineTesting/Row 3/LastLbl

~~~text
TextItem   x y w h   160.0 255.0 240.0 40.0
FontSize = 35.0
Text = LAST LAP
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 068 · /PracticeOrOfflineTesting/Row 2

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 069 · /PracticeOrOfflineTesting/Row 2/ConfSamples

~~~text
TextItem   x y w h   680.0 160.0 260.0 60.0
FontSize = 50.0
Text = 54% (3)
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = '' + format([LalaLaunch.Fuel.LiveFuelPerLap_StableConfidence],'0') + '% (' + [LalaLaunch.Fuel.Burn.Analysis.StintSampleCount] + ')'
Bindings.Text.Mode = 2
~~~

### Fuel 070 · /PracticeOrOfflineTesting/Row 2/ConfLbl

~~~text
TextItem   x y w h   680.0 105.0 260.0 40.0
FontSize = 35.0
Text = DATA CONF
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 071 · /PracticeOrOfflineTesting/Row 2/Source

~~~text
TextItem   x y w h   420.0 160.0 260.0 60.0
FontSize = 50.0
Text = Live
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0L
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.LiveFuelPerLap_StableSource]
Bindings.Text.Mode = 2
~~~

### Fuel 072 · /PracticeOrOfflineTesting/Row 2/SourceLbl

~~~text
TextItem   x y w h   420.0 105.0 260.0 40.0
FontSize = 35.0
Text = FUEL SOURCE
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 073 · /PracticeOrOfflineTesting/Row 2/Burn

~~~text
TextItem   x y w h   160.0 160.0 260.0 60.0
FontSize = 50.0
Text = 3.66
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = if(isnull([DataCorePlugin.Computed.Fuel_LitersPerLap],0)<0.1,[LalaLaunch.Fuel.LiveFuelPerLap_Stable],[DataCorePlugin.Computed.Fuel_LitersPerLap])
Bindings.Text.Mode = 2
~~~

### Fuel 074 · /PracticeOrOfflineTesting/Row 2/BurnLbl

~~~text
TextItem   x y w h   160.0 105.0 260.0 40.0
FontSize = 35.0
Text = BURN NOW
TextColor = #FF808080
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 075 · /PracticeOrOfflineTesting/Row 1

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 076 · /PracticeOrOfflineTesting/Row 1/InfoTextLine1

~~~text
TextItem   x y w h   165.0 5.0 775.0 80.0
FontSize = 35.0
Text = DATA LIVE | LAP PROFILE / BURN LIVE
TextColor = #FFFF00FF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = [LalaLaunch.PreRace.LiveFacingBasisText]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = [LalaLaunch.Pit.FuelControl.DataColor]
Bindings.TextColor.Mode = 2
~~~

### Fuel 077 · /Qualy

~~~text
Layer   x y w h   0 0 0 0
Visible = True
Bindings.Visible.Formula.Expression = ([SessionTypeName]='Open Qualify' or [SessionTypeName]='Lone Qualify')
Bindings.Visible.Mode = 2
~~~

### Fuel 078 · /Qualy/Background

~~~text
RectangleItem   x y w h   163.0 6.0 772.0 379.0
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 079 · /Qualy/QualyGarage

~~~text
Layer   x y w h   0 0 0 0
Visible = True
Bindings.Visible.Formula.Expression = [GameRawData.Telemetry.IsOnTrack]=False
Bindings.Visible.Mode = 2
~~~

### Fuel 080 · /Qualy/QualyGarage/Row 3

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 081 · /Qualy/QualyGarage/Row 3/MaxBurn

~~~text
TextItem   x y w h   550.0 310.0 385.0 60.0
FontSize = 50.0
Text = 3.20
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = ([LalaLaunch.Fuel.FuelBurnPredictor]*1.05)
Bindings.Text.Mode = 2
~~~

### Fuel 082 · /Qualy/QualyGarage/Row 3/MaxLbl

~~~text
TextItem   x y w h   550.0 255.0 385.0 40.0
FontSize = 35.0
Text = SAFE BURN
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 083 · /Qualy/QualyGarage/Row 3/AvgBurn

~~~text
TextItem   x y w h   160.0 310.0 385.0 60.0
FontSize = 50.0
Text = 3.39
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.FuelBurnPredictor]
Bindings.Text.Mode = 2
~~~

### Fuel 084 · /Qualy/QualyGarage/Row 3/AvgLbl

~~~text
TextItem   x y w h   160.0 255.0 385.0 40.0
FontSize = 35.0
Text = AVG BURN
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 085 · /Qualy/QualyGarage/Row 2

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 086 · /Qualy/QualyGarage/Row 2/LapsLeft

~~~text
TextItem   x y w h   550.0 160.0 385.0 60.0
FontSize = 50.0
Text = 19.1 Laps
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.0 Laps
Bindings.Text.Formula.Expression = if( isnull([LalaLaunch.Fuel.FuelBurnPredictor],0)>0, ([LalaLaunch.Fuel.Setup.FuelLevel]/[LalaLaunch.Fuel.FuelBurnPredictor]), 0)
Bindings.Text.Mode = 2
~~~

### Fuel 087 · /Qualy/QualyGarage/Row 2/LapsLbl

~~~text
TextItem   x y w h   550.0 105.0 385.0 40.0
FontSize = 35.0
Text = FUEL LAPS IN TANK
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 088 · /Qualy/QualyGarage/Row 2/SessionTimeLeft

~~~text
TextItem   x y w h   375.0 160.0 170.0 60.0
FontSize = 50.0
Text = 39:33
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = m\:ss
Bindings.Text.Formula.Expression = secondstotimespan( [GameRawData.Telemetry.SessionTimeRemain] )
Bindings.Text.Mode = 2
~~~

### Fuel 089 · /Qualy/QualyGarage/Row 2/TimeDivider

~~~text
TextItem   x y w h   345.0 161.0 20.0 60.0
FontSize = 50.0
Text = /
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 090 · /Qualy/QualyGarage/Row 2/FuelTimeLeft

~~~text
TextItem   x y w h   160.0 160.0 170.0 60.0
FontSize = 50.0
Text = 36:50
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = m\:ss
Bindings.Text.Formula.Expression = if( isnull([LalaLaunch.Fuel.FuelBurnPredictor],0)>0, secondstotimespan( ([LalaLaunch.Fuel.Setup.FuelLevel]/ ([LalaLaunch.Fuel.FuelBurnPredictor]*1.05)) * [LalaLaunch.Lala.Pit.AvgPaceUsedSec] ), '-')
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = if( isnull([LalaLaunch.Fuel.FuelBurnPredictor],0)>0, ( ([LalaLaunch.Fuel.Setup.FuelLevel]/ ([LalaLaunch.Fuel.FuelBurnPredictor]*1.05)) * [LalaLaunch.Lala.Pit.AvgPaceUsedSec] ) - [GameRawData.Telemetry.SessionTimeRemain], 0)
Bindings.TextColor.StartColor = #FFFF0000
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FFFFFF00
Bindings.TextColor.MiddleColorValue = 10.0
Bindings.TextColor.EndColor = #FF32CD32
Bindings.TextColor.StartColorValue = 0.0
Bindings.TextColor.EndColorValue = 11.0
Bindings.TextColor.Mode = 4
~~~

### Fuel 091 · /Qualy/QualyGarage/Row 2/TimeLbl

~~~text
TextItem   x y w h   160.0 105.0 385.0 40.0
FontSize = 35.0
Text = FUEL vs SESSION TIME
TextColor = #FF808080
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 092 · /Qualy/QualyGarage/Row 1

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 093 · /Qualy/QualyGarage/Row 1/InfoTextLine1

~~~text
TextItem   x y w h   165.0 5.0 770.0 80.0
FontSize = 35.0
Text = DATA LIVE | LAP PROFILE / BURN LIVE
TextColor = #FFFF00FF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = [LalaLaunch.PreRace.LiveFacingBasisText]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = [LalaLaunch.Pit.FuelControl.DataColor]
Bindings.TextColor.Mode = 2
~~~

### Fuel 094 · /Qualy/QualyOnTrack

~~~text
Layer   x y w h   0 0 0 0
Visible = True
Bindings.Visible.Formula.Expression = [GameRawData.Telemetry.IsOnTrack]
Bindings.Visible.Mode = 2
~~~

### Fuel 095 · /Qualy/QualyOnTrack/Background

~~~text
RectangleItem   x y w h   163.0 95.0 772.0 285.0
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 096 · /Qualy/QualyOnTrack/Row 3

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 097 · /Qualy/QualyOnTrack/Row 3/LastBurn

~~~text
TextItem   x y w h   160.0 310.0 385.0 60.0
FontSize = 50.0
Text = 3.39
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = [DataCorePlugin.Computed.Fuel_LastLapConsumption]
Bindings.Text.Mode = 2
~~~

### Fuel 098 · /Qualy/QualyOnTrack/Row 3/LastLbl

~~~text
TextItem   x y w h   160.0 255.0 385.0 40.0
FontSize = 35.0
Text = LAST LAP BURN
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 099 · /Qualy/QualyOnTrack/Row 3/AvgBurn

~~~text
TextItem   x y w h   550.0 310.0 385.0 60.0
FontSize = 50.0
Text = 3.39
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = if([LalaLaunch.Fuel.Burn.Analysis.Avg3]<0.1,[LalaLaunch.Fuel.FuelBurnPredictor],[LalaLaunch.Fuel.Burn.Analysis.Avg3])
Bindings.Text.Mode = 2
~~~

### Fuel 100 · /Qualy/QualyOnTrack/Row 3/AvgLbl

~~~text
TextItem   x y w h   550.0 255.0 385.0 40.0
FontSize = 35.0
Text = AVG BURN
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 101 · /Qualy/QualyOnTrack/Row 2

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 102 · /Qualy/QualyOnTrack/Row 2/LapsLeft

~~~text
TextItem   x y w h   550.0 160.0 385.0 60.0
FontSize = 50.0
Text = 19.1 Laps
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.0 Laps
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.LapsRemainingInTank]
Bindings.Text.Mode = 2
~~~

### Fuel 103 · /Qualy/QualyOnTrack/Row 2/LapsLbl

~~~text
TextItem   x y w h   550.0 105.0 385.0 40.0
FontSize = 35.0
Text = FUEL LAPS IN TANK
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 104 · /Qualy/QualyOnTrack/Row 2/SessionTimeLeft

~~~text
TextItem   x y w h   375.0 160.0 170.0 60.0
FontSize = 50.0
Text = 39:33
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = m\:ss
Bindings.Text.Formula.Expression = secondstotimespan( [GameRawData.Telemetry.SessionTimeRemain] )
Bindings.Text.Mode = 2
~~~

### Fuel 105 · /Qualy/QualyOnTrack/Row 2/TimeDivider

~~~text
TextItem   x y w h   345.0 161.0 20.0 60.0
FontSize = 50.0
Text = /
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 106 · /Qualy/QualyOnTrack/Row 2/TimeLeft

~~~text
TextItem   x y w h   160.0 160.0 170.0 60.0
FontSize = 50.0
Text = 33:31
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = m\:ss
Bindings.Text.Formula.Expression = secondstotimespan([LalaLaunch.Fuel.LapsRemainingInTank] * [LalaLaunch.Fuel.ProjectionLapTime_Stable] )
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = ([LalaLaunch.Fuel.LapsRemainingInTank] * [LalaLaunch.Fuel.ProjectionLapTime_Stable] ) -[GameRawData.Telemetry.SessionTimeRemain]
Bindings.TextColor.StartColor = #FFFF0000
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FFFFFF00
Bindings.TextColor.MiddleColorValue = 10.0
Bindings.TextColor.EndColor = #FF32CD32
Bindings.TextColor.StartColorValue = 0.0
Bindings.TextColor.EndColorValue = 11.0
Bindings.TextColor.Mode = 4
~~~

### Fuel 107 · /Qualy/QualyOnTrack/Row 2/TimeLbl

~~~text
TextItem   x y w h   160.0 105.0 385.0 40.0
FontSize = 35.0
Text = FUEL vs SESSION TIME
TextColor = #FF808080
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 108 · /Qualy/Row 1

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 109 · /Qualy/Row 1/InfoTextLine1

~~~text
TextItem   x y w h   165.0 5.0 770.0 80.0
FontSize = 35.0
Text = DATA LIVE | LAP PROFILE / BURN LIVE
TextColor = #FFFF00FF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = [LalaLaunch.PreRace.LiveFacingBasisText]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = [LalaLaunch.Pit.FuelControl.DataColor]
Bindings.TextColor.Mode = 2
~~~

### Fuel 110 · /Race

~~~text
Layer   x y w h   0 0 0 0
Visible = True
Bindings.Visible.Formula.Expression = [GameRawData.Telemetry.SessionState]>3 and [SessionTypeName]='Race'
Bindings.Visible.Mode = 2
~~~

### Fuel 111 · /Race/Background

~~~text
RectangleItem   x y w h   163.0 6.0 773.0 379.0
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 112 · /Race/Row 3

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 113 · /Race/Row 3/BackgroundRow3

~~~text
RectangleItem   x y w h   165.0 245.0 770.0 140.0
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 114 · /Race/Row 3/Data Normal

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 115 · /Race/Row 3/Data Normal/Save

~~~text
TextItem   x y w h   170.0 310.0 240.0 60.0
FontSize = 50.0
Text = 2.3L
TextColor = #FF00FF00
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.0L
Bindings.Text.Formula.Expression = If( [LalaLaunch.Fuel.PitStopsRequiredByFuel]>0, [LalaLaunch.Fuel.Pit.FuelSaveDeltaAfterStop], [LalaLaunch.Fuel.Delta.LitresPlanSave] )
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = If( [LalaLaunch.Fuel.PitStopsRequiredByFuel]>0, [LalaLaunch.Fuel.Pit.FuelSaveDeltaAfterStop], [LalaLaunch.Fuel.Delta.LitresPlanSave] )
Bindings.TextColor.StartColor = #FFFF0000
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FFFFFF00
Bindings.TextColor.MiddleColorValue = 1.0
Bindings.TextColor.EndColor = #FF00FF00
Bindings.TextColor.StartColorValue = 0.0
Bindings.TextColor.EndColorValue = 2.0
Bindings.TextColor.Mode = 4
~~~

### Fuel 116 · /Race/Row 3/Data Normal/SaveLabel

~~~text
TextItem   x y w h   170.0 255.0 240.0 40.0
FontSize = 35.0
Text = ∆ SAVE
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 117 · /Race/Row 3/Data Normal/Delta

~~~text
TextItem   x y w h   430.0 310.0 240.0 60.0
FontSize = 50.0
Text = 0.5L
TextColor = #FFFFFF00
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.0L
Bindings.Text.Formula.Expression = If( [LalaLaunch.Fuel.PitStopsRequiredByFuel]>0, [LalaLaunch.Fuel.Pit.DeltaAfterStop], [LalaLaunch.Fuel.Delta.LitresCurrent] )
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = If( [LalaLaunch.Fuel.PitStopsRequiredByFuel]>0, [LalaLaunch.Fuel.Pit.DeltaAfterStop], [LalaLaunch.Fuel.Delta.LitresCurrent] )
Bindings.TextColor.StartColor = #FFFF0000
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FFFFFF00
Bindings.TextColor.MiddleColorValue = 1.0
Bindings.TextColor.EndColor = #FF00FF00
Bindings.TextColor.StartColorValue = 0.0
Bindings.TextColor.EndColorValue = 2.0
Bindings.TextColor.Mode = 4
~~~

### Fuel 118 · /Race/Row 3/Data Normal/DeltaLabel

~~~text
TextItem   x y w h   430.0 255.0 240.0 40.0
FontSize = 35.0
Text = ∆ AVG NOW
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = If([LalaLaunch.Fuel.PitStopsRequiredByFuel]>0, '∆ PIT NOW', '∆ AVG END')
Bindings.Text.Mode = 2
~~~

### Fuel 119 · /Race/Row 3/Data Normal/Push

~~~text
TextItem   x y w h   690.0 310.0 240.0 60.0
FontSize = 50.0
Text = -0.5L
TextColor = #FFFF0000
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.0L
Bindings.Text.Formula.Expression = If( [LalaLaunch.Fuel.PitStopsRequiredByFuel]>0, [LalaLaunch.Fuel.Pit.PushDeltaAfterStop], [LalaLaunch.Fuel.Delta.LitresPlanPush] )
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = If( [LalaLaunch.Fuel.PitStopsRequiredByFuel]>0, [LalaLaunch.Fuel.Pit.PushDeltaAfterStop], [LalaLaunch.Fuel.Delta.LitresPlanPush] )
Bindings.TextColor.StartColor = #FFFF0000
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FFFFFF00
Bindings.TextColor.MiddleColorValue = 1.0
Bindings.TextColor.EndColor = #FF00FF00
Bindings.TextColor.StartColorValue = 0.0
Bindings.TextColor.EndColorValue = 2.0
Bindings.TextColor.Mode = 4
~~~

### Fuel 120 · /Race/Row 3/Data Normal/PushLabel

~~~text
TextItem   x y w h   690.0 255.0 240.0 40.0
FontSize = 35.0
Text = ∆ PUSH
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 121 · /Race/Row 3/Data with No Time or many stops

~~~text
Layer   x y w h   0 0 0 0
Visible = False
Bindings.Visible.Formula.Expression = if([DataCorePlugin.GameRawData.CurrentSessionInfo._SessionTime]<1, true, false) or isnull([LalaLaunch.Fuel.PitStopsRequiredByFuel],0)>1 or [GameRawData.Telemetry.SessionState]<4 or [SessionTypeName]='Practice' or [SessionTypeName]='Offline Testing'
Bindings.Visible.Mode = 2
~~~

### Fuel 122 · /Race/Row 3/Data with No Time or many stops/RectangleCentre

~~~text
RectangleItem   x y w h   165.0 244.0 770.0 142.0
BackgroundColor = #FF000000
BorderStyle.BorderColor = #FF000000
Visible = True
~~~

### Fuel 123 · /Race/Row 3/Data with No Time or many stops/Burn

~~~text
TextItem   x y w h   420.0 310.0 260.0 60.0
FontSize = 50.0
Text = 2.17
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.LiveFuelPerLap_Stable]
Bindings.Text.Mode = 2
~~~

### Fuel 124 · /Race/Row 3/Data with No Time or many stops/BurnLabel

~~~text
TextItem   x y w h   400.0 255.0 300.0 40.0
FontSize = 35.0
Text = BURN: Profile
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = 'BURN: ' + [LalaLaunch.Fuel.LiveFuelPerLap_StableSource]
Bindings.Text.Mode = 2
~~~

### Fuel 125 · /Race/Row 3/Data with No Time or many stops/Save

~~~text
TextItem   x y w h   160.0 310.0 260.0 60.0
FontSize = 50.0
Text = 1.95
TextColor = #FF7FFFD4
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.FuelSavePerLap]
Bindings.Text.Mode = 2
~~~

### Fuel 126 · /Race/Row 3/Data with No Time or many stops/SaveLabel

~~~text
TextItem   x y w h   160.0 255.0 260.0 40.0
FontSize = 35.0
Text = SAVE
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 127 · /Race/Row 3/Data with No Time or many stops/Push

~~~text
TextItem   x y w h   680.0 310.0 260.0 60.0
FontSize = 50.0
Text = 2.21
TextColor = #FFEE82EE
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.PushFuelPerLap]
Bindings.Text.Mode = 2
~~~

### Fuel 128 · /Race/Row 3/Data with No Time or many stops/PushLabel

~~~text
TextItem   x y w h   680.0 255.0 260.0 40.0
FontSize = 35.0
Text = PUSH
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 129 · /Race/Row 3/Data with No Time or many stops/BurnDisplay

~~~text
ButtonItem   x y w h   675.0 95.0 260.0 145.0
TriggerAction = None
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FFFFA500
Visible = True
Bindings.TriggerAction.Formula.Expression = 'LalaLaunch.BurnDisplayToggle'
Bindings.TriggerAction.Mode = 2
~~~

### Fuel 130 · /Race/Row 3/Buttons

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 131 · /Race/Row 3/Buttons/RectangleSAVE

~~~text
RectangleItem   x y w h   170.0 247.0 240.0 135.0
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF00FF00
BorderStyle.Bindings.BorderColor.Formula.Expression = if([LalaLaunch.Pit.FuelControl.Source]=2,'lime', if([LalaLaunch.Pit.FuelControl.Source]=4, 'orange', 'gray'))
BorderStyle.Bindings.BorderColor.Mode = 2
Visible = True
Bindings.Visible.Formula.Expression = [LalaLaunch.Pit.FuelControl.Mode]>0 and [LalaLaunch.Pit.FuelControl.Source]=2
Bindings.Visible.Mode = 2
~~~

### Fuel 132 · /Race/Row 3/Buttons/RectangleNORM

~~~text
RectangleItem   x y w h   430.0 247.0 240.0 135.0
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF00FF00
BorderStyle.Bindings.BorderColor.Formula.Expression = if([LalaLaunch.Pit.FuelControl.Source]=1,'lime', if([LalaLaunch.Pit.FuelControl.Source]=4, 'orange', 'gray'))
BorderStyle.Bindings.BorderColor.Mode = 2
Visible = True
Bindings.Visible.Formula.Expression = [LalaLaunch.Pit.FuelControl.Mode]>0 and ( [LalaLaunch.Pit.FuelControl.Source]=1 or [LalaLaunch.Pit.FuelControl.Source]=4 )
Bindings.Visible.Mode = 2
~~~

### Fuel 133 · /Race/Row 3/Buttons/RectanglePUSH

~~~text
RectangleItem   x y w h   690.0 247.0 240.0 135.0
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF00FF00
BorderStyle.Bindings.BorderColor.Formula.Expression = if([LalaLaunch.Pit.FuelControl.Source]=0,'lime', if([LalaLaunch.Pit.FuelControl.Source]=4, 'orange', 'gray'))
BorderStyle.Bindings.BorderColor.Mode = 2
Visible = True
Bindings.Visible.Formula.Expression = [LalaLaunch.Pit.FuelControl.Mode]>0 and [LalaLaunch.Pit.FuelControl.Source]=0
Bindings.Visible.Mode = 2
~~~

### Fuel 134 · /Race/Row 3/Buttons/SourceSAVE

~~~text
ButtonItem   x y w h   170.0 261.0 240.0 118.0
TriggerAction = LalaLaunch.Pit.FuelControl.SetSave
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #00FFFFFF
Visible = True
Bindings.IsEnabled.Formula.Expression = [LalaLaunch.Pit.FuelControl.Mode]>0
Bindings.IsEnabled.Mode = 2
~~~

### Fuel 135 · /Race/Row 3/Buttons/SourceNORM

~~~text
ButtonItem   x y w h   430.0 261.0 240.0 118.0
TriggerAction = LalaLaunch.Pit.FuelControl.SetNorm
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #00FFFFFF
Visible = True
Bindings.IsEnabled.Formula.Expression = [LalaLaunch.Pit.FuelControl.Mode]>0
Bindings.IsEnabled.Mode = 2
~~~

### Fuel 136 · /Race/Row 3/Buttons/SourcePUSH

~~~text
ButtonItem   x y w h   690.0 260.0 240.0 118.0
TriggerAction = LalaLaunch.Pit.FuelControl.SetPush
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #00FFFFFF
Visible = True
Bindings.IsEnabled.Formula.Expression = [LalaLaunch.Pit.FuelControl.Mode]>0
Bindings.IsEnabled.Mode = 2
~~~

### Fuel 137 · /Race/Row 2

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 138 · /Race/Row 2/BackgroundRow2

~~~text
RectangleItem   x y w h   165.0 95.0 770.0 140.0
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 139 · /Race/Row 2/FuelConf

~~~text
TextItem   x y w h   680.0 160.0 260.0 60.0
FontSize = 45.0
Text = 3.37 / 100%
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = format([LalaLaunch.Fuel.Refuel.SelectedBurnPerLap], '0.00') + ' / ' + format([LalaLaunch.Fuel.Confidence]/100, '0%')
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = [LalaLaunch.Fuel.Confidence]
Bindings.TextColor.StartColor = #FFFF0000
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FFFFFF00
Bindings.TextColor.MiddleColorValue = 50.0
Bindings.TextColor.EndColor = #FFFFFFFF
Bindings.TextColor.StartColorValue = 20.0
Bindings.TextColor.EndColorValue = 80.0
Bindings.TextColor.Mode = 4
~~~

### Fuel 140 · /Race/Row 2/FuelConfLabel

~~~text
TextItem   x y w h   680.0 105.0 260.0 40.0
FontSize = 35.0
Text = BURN / CONF
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 141 · /Race/Row 2/FuelNeeded

~~~text
TextItem   x y w h   420.0 160.0 260.0 60.0
FontSize = 45.0
Text = 32.5
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0L
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.Refuel.NextLitresCeil]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = if( isnull([LalaLaunch.Fuel.Pit.NeedToAdd],0) < 1, 'Gray', 'White' )
Bindings.TextColor.Mode = 2
~~~

### Fuel 142 · /Race/Row 2/NeededLabel

~~~text
TextItem   x y w h   420.0 105.0 260.0 40.0
FontSize = 35.0
Text = NEED NEXT
TextColor = #FF808080
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 143 · /Race/Row 2/TankSpace

~~~text
Layer   x y w h   0 0 0 0
Visible = True
Bindings.Visible.Formula.Expression = if(isnull([LalaLaunch.Fuel.Pit.NeedToAdd],0)<1,true, false) or if([DataCorePlugin.GameRawData.CurrentSessionInfo._SessionTime]<1, true, false) or isnull([LalaLaunch.Fuel.PitStopsRequiredByFuel],0)>1 or [GameRawData.Telemetry.SessionState]<4
Bindings.Visible.Mode = 2
~~~

### Fuel 144 · /Race/Row 2/TankSpace/Tank Space

~~~text
TextItem   x y w h   420.0 160.0 260.0 60.0
FontSize = 45.0
Text = 72L
TextColor = #FFFFFFFF
BackgroundColor = #FF000000
Visible = True
Bindings.Text.FormatString = 0
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.Pit.TankSpaceAvailable]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = if([GameRawData.Telemetry.PitSvFuel]>[LalaLaunch.Fuel.Pit.WillAdd],'Red', if(([LalaLaunch.Fuel.Pit.WillAdd]<[LalaLaunch.Fuel.Pit.NeedToAdd]) and ([DataCorePlugin.GameRawData.CurrentSessionInfo._SessionTime]>1),'Red', 'Lime'))
Bindings.TextColor.Mode = 2
~~~

### Fuel 145 · /Race/Row 2/TankSpace/TankSpaceLabel

~~~text
TextItem   x y w h   420.0 105.0 260.0 40.0
FontSize = 35.0
Text = TANK SPACE
TextColor = #FF808080
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 146 · /Race/Row 2/MFD

~~~text
TextItem   x y w h   160.0 160.0 260.0 60.0
FontSize = 45.0
Text = 34L
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0L
Bindings.Text.Formula.Expression = [GameRawData.Telemetry.PitSvFuel]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = if( [DataCorePlugin.GameRawData.Telemetry.dpFuelFill]=0, 'Gray', if( [GameRawData.Telemetry.PitSvFuel]>[LalaLaunch.Fuel.Pit.WillAdd], 'Red', if( ([LalaLaunch.Fuel.Pit.WillAdd]<[LalaLaunch.Fuel.Pit.NeedToAdd]) and ([DataCorePlugin.GameRawData.CurrentSessionInfo._SessionTime]>1), 'Red', 'Lime' ) ) )
Bindings.TextColor.Mode = 2
~~~

### Fuel 147 · /Race/Row 2/MFDLabel

~~~text
TextItem   x y w h   160.0 105.0 260.0 40.0
FontSize = 35.0
Text = MFD SET
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 148 · /Race/Row 1

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 149 · /Race/Row 1/BackgroundRow1

~~~text
RectangleItem   x y w h   165.0 10.0 770.0 75.0
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 150 · /Race/Row 1/InfoTextLine1

~~~text
TextItem   x y w h   165.0 10.0 775.0 75.0
FontSize = 35.0
Text = DATA LIVE | LAP PROFILE / BURN LIVE
TextColor = #FFFF00FF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = [LalaLaunch.PreRace.LiveFacingBasisText]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = [LalaLaunch.Pit.FuelControl.DataColor]
Bindings.TextColor.Mode = 2
~~~

### Fuel 151 · /InBox

~~~text
Layer   x y w h   0 0 0 0
Visible = False
Bindings.Visible.Formula.Expression = [GameRawData.Telemetry.PlayerCarInPitStall]
Bindings.Visible.Mode = 2
~~~

### Fuel 152 · /InBox/Row 3

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 153 · /InBox/Row 3/BackgroundRow3

~~~text
RectangleItem   x y w h   165.0 245.0 770.0 140.0
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 154 · /InBox/Row 3/Data In Box

~~~text
Layer   x y w h   0 0 0 0
Visible = True
Bindings.Visible.Formula.Expression = [GameRawData.Telemetry.PlayerCarInPitStall]
Bindings.Visible.Mode = 2
~~~

### Fuel 155 · /InBox/Row 3/Data In Box/InBoxBackground

~~~text
RectangleItem   x y w h   228.0 258.0 710.0 123.0
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 156 · /InBox/Row 3/Data In Box/Save

~~~text
TextItem   x y w h   680.0 310.0 260.0 60.0
FontSize = 50.0
Text = 2.3L
TextColor = #FF00FF00
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.0L
Bindings.Text.Formula.Expression = ( [LalaLaunch.Fuel.Pit.Box.EntryFuel] + [LalaLaunch.Fuel.Pit.Box.WillAddLatched] ) - ( [LalaLaunch.Fuel.LiveLapsRemainingInRace_Stable_S] * [LalaLaunch.Fuel.FuelSavePerLap] + [LalaLaunch.Fuel.Contingency.Litres] )
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = ( [LalaLaunch.Fuel.Pit.Box.EntryFuel] + [LalaLaunch.Fuel.Pit.Box.WillAddLatched] ) - ( [LalaLaunch.Fuel.LiveLapsRemainingInRace_Stable_S] * [LalaLaunch.Fuel.FuelSavePerLap] + [LalaLaunch.Fuel.Contingency.Litres] )
Bindings.TextColor.StartColor = #FFFF0000
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FFFFFF00
Bindings.TextColor.MiddleColorValue = 1.0
Bindings.TextColor.EndColor = #FF00FF00
Bindings.TextColor.StartColorValue = 0.0
Bindings.TextColor.EndColorValue = 2.0
Bindings.TextColor.Mode = 4
~~~

### Fuel 157 · /InBox/Row 3/Data In Box/SaveLabel

~~~text
TextItem   x y w h   680.0 255.0 260.0 40.0
FontSize = 35.0
Text = ∆ SAVE
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 158 · /InBox/Row 3/Data In Box/Delta

~~~text
TextItem   x y w h   420.0 310.0 260.0 60.0
FontSize = 50.0
Text = 0.5L
TextColor = #FFFFFF00
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.0L
Bindings.Text.Formula.Expression = ( [LalaLaunch.Fuel.Pit.Box.EntryFuel] + [LalaLaunch.Fuel.Pit.Box.WillAddLatched] ) - ( [LalaLaunch.Fuel.LiveLapsRemainingInRace_Stable_S] * [LalaLaunch.Fuel.LiveFuelPerLap_Stable] + [LalaLaunch.Fuel.Contingency.Litres] )
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = ( [LalaLaunch.Fuel.Pit.Box.EntryFuel] + [LalaLaunch.Fuel.Pit.Box.WillAddLatched] ) - ( [LalaLaunch.Fuel.LiveLapsRemainingInRace_Stable_S] * [LalaLaunch.Fuel.LiveFuelPerLap_Stable] + [LalaLaunch.Fuel.Contingency.Litres] )
Bindings.TextColor.StartColor = #FFFF0000
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FFFFFF00
Bindings.TextColor.MiddleColorValue = 1.0
Bindings.TextColor.EndColor = #FF00FF00
Bindings.TextColor.StartColorValue = 0.0
Bindings.TextColor.EndColorValue = 2.0
Bindings.TextColor.Mode = 4
~~~

### Fuel 159 · /InBox/Row 3/Data In Box/DeltaLabel

~~~text
TextItem   x y w h   420.0 255.0 260.0 40.0
FontSize = 35.0
Text = ∆ NORM
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = If([LalaLaunch.Fuel.PitStopsRequiredByFuel]>0, '∆ NORM', '∆ TO END')
Bindings.Text.Mode = 2
~~~

### Fuel 160 · /InBox/Row 3/Data In Box/Push

~~~text
TextItem   x y w h   160.0 310.0 260.0 60.0
FontSize = 50.0
Text = -0.5L
TextColor = #FFFF0000
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.0L
Bindings.Text.Formula.Expression = ( [LalaLaunch.Fuel.Pit.Box.EntryFuel] + [LalaLaunch.Fuel.Pit.Box.WillAddLatched] ) - ( [LalaLaunch.Fuel.LiveLapsRemainingInRace_Stable_S] * [LalaLaunch.Fuel.PushFuelPerLap] + [LalaLaunch.Fuel.Contingency.Litres] )
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = ( [LalaLaunch.Fuel.Pit.Box.EntryFuel] + [LalaLaunch.Fuel.Pit.Box.WillAddLatched] ) - ( [LalaLaunch.Fuel.LiveLapsRemainingInRace_Stable_S] * [LalaLaunch.Fuel.PushFuelPerLap] + [LalaLaunch.Fuel.Contingency.Litres] )
Bindings.TextColor.StartColor = #FFFF0000
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FFFFFF00
Bindings.TextColor.MiddleColorValue = 1.0
Bindings.TextColor.EndColor = #FF00FF00
Bindings.TextColor.StartColorValue = 0.0
Bindings.TextColor.EndColorValue = 2.0
Bindings.TextColor.Mode = 4
~~~

### Fuel 161 · /InBox/Row 3/Data In Box/PushLabel

~~~text
TextItem   x y w h   160.0 255.0 260.0 40.0
FontSize = 35.0
Text = ∆ PUSH
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 162 · /InBox/Row 3/Buttons

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 163 · /InBox/Row 3/Buttons/RectangleSAVE

~~~text
RectangleItem   x y w h   690.0 300.0 240.0 85.0
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF00FF00
BorderStyle.Bindings.BorderColor.Formula.Expression = if([LalaLaunch.Pit.FuelControl.Source]=2,'lime', if([LalaLaunch.Pit.FuelControl.Source]=4, 'orange', 'gray'))
BorderStyle.Bindings.BorderColor.Mode = 2
Visible = True
Bindings.Visible.Formula.Expression = [LalaLaunch.Pit.FuelControl.Mode]>0 and [LalaLaunch.Pit.FuelControl.Source]=2
Bindings.Visible.Mode = 2
~~~

### Fuel 164 · /InBox/Row 3/Buttons/RectangleNORM

~~~text
RectangleItem   x y w h   430.0 300.0 240.0 85.0
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF00FF00
BorderStyle.Bindings.BorderColor.Formula.Expression = if([LalaLaunch.Pit.FuelControl.Source]=1,'lime', if([LalaLaunch.Pit.FuelControl.Source]=4, 'orange', 'gray'))
BorderStyle.Bindings.BorderColor.Mode = 2
Visible = True
Bindings.Visible.Formula.Expression = [LalaLaunch.Pit.FuelControl.Mode]>0 and ( [LalaLaunch.Pit.FuelControl.Source]=1 or [LalaLaunch.Pit.FuelControl.Source]=4 )
Bindings.Visible.Mode = 2
~~~

### Fuel 165 · /InBox/Row 3/Buttons/RectanglePUSH

~~~text
RectangleItem   x y w h   170.0 300.0 240.0 85.0
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF00FF00
BorderStyle.Bindings.BorderColor.Formula.Expression = if([LalaLaunch.Pit.FuelControl.Source]=0,'lime', if([LalaLaunch.Pit.FuelControl.Source]=4, 'orange', 'gray'))
BorderStyle.Bindings.BorderColor.Mode = 2
Visible = True
Bindings.Visible.Formula.Expression = [LalaLaunch.Pit.FuelControl.Mode]>0 and [LalaLaunch.Pit.FuelControl.Source]=0
Bindings.Visible.Mode = 2
~~~

### Fuel 166 · /InBox/Row 3/Buttons/SourceSAVE

~~~text
ButtonItem   x y w h   690.0 261.0 240.0 118.0
TriggerAction = LalaLaunch.Pit.FuelControl.SetSave
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #00FFFFFF
Visible = True
Bindings.IsEnabled.Formula.Expression = [LalaLaunch.Pit.FuelControl.Mode]>0
Bindings.IsEnabled.Mode = 2
~~~

### Fuel 167 · /InBox/Row 3/Buttons/SourceNORM

~~~text
ButtonItem   x y w h   430.0 261.0 240.0 118.0
TriggerAction = LalaLaunch.Pit.FuelControl.SetNorm
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #00FFFFFF
Visible = True
Bindings.IsEnabled.Formula.Expression = [LalaLaunch.Pit.FuelControl.Mode]>0
Bindings.IsEnabled.Mode = 2
~~~

### Fuel 168 · /InBox/Row 3/Buttons/SourcePUSH

~~~text
ButtonItem   x y w h   170.0 260.0 240.0 118.0
TriggerAction = LalaLaunch.Pit.FuelControl.SetPush
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #00FFFFFF
Visible = True
Bindings.IsEnabled.Formula.Expression = [LalaLaunch.Pit.FuelControl.Mode]>0
Bindings.IsEnabled.Mode = 2
~~~

### Fuel 169 · /InBox/Row 3/PitLineDebrief

~~~text
TextItem   x y w h   163.0 244.0 769.0 141.0
FontSize = 45.0
Text = BAD entry: Speed Δ at line 16.6kph, braked 7.7m too late.
TextColor = #FFFF0000
BackgroundColor = #FF000000
BorderStyle.BorderColor = #FFFF0000
BorderStyle.Bindings.BorderColor.Formula.Expression = if([LalaLaunch.Pit.EntryLineDebrief]='safe','green','red')
BorderStyle.Bindings.BorderColor.Mode = 2
Visible = True
Bindings.TextColor.Formula.Expression = if([LalaLaunch.Pit.EntryLineDebrief]='safe','lime',if([LalaLaunch.Pit.EntryLineDebrief]='normal', 'White','red'))
Bindings.TextColor.Mode = 2
Bindings.Text.Formula.Expression = [LalaLaunch.Pit.EntryLineDebriefText]
Bindings.Text.Mode = 2
Bindings.Visible.Formula.Expression = [SessionTypeName]='Offline Testing'
Bindings.Visible.Mode = 2
~~~

### Fuel 170 · /InBox/Row 2

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 171 · /InBox/Row 2/BackgroundRow2

~~~text
RectangleItem   x y w h   165.0 95.0 770.0 140.0
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 172 · /InBox/Row 2/FuelTime

~~~text
TextItem   x y w h   680.0 160.0 260.0 60.0
FontSize = 50.0
Text = 40:41
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = m\:ss
Bindings.Text.Formula.Expression = [DataCorePlugin.Computed.Fuel_RemainingTime]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = timespantoseconds([DataCorePlugin.Computed.Fuel_RemainingTime]) - ([LalaLaunch.Fuel.Live.ProjectedDriveSecondsRemaining]+([LalaLaunch.Fuel.Contingency.Laps]*[LalaLaunch.LapRef.Player.LapTimeSec]))
Bindings.TextColor.StartColor = #FFFF0000
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FFFFA500
Bindings.TextColor.MiddleColorValue = 0.0
Bindings.TextColor.EndColor = #FF32CD32
Bindings.TextColor.StartColorValue = -30.0
Bindings.TextColor.EndColorValue = 30.0
Bindings.TextColor.Mode = 4
~~~

### Fuel 173 · /InBox/Row 2/FuelTimeLabel

~~~text
TextItem   x y w h   680.0 105.0 260.0 40.0
FontSize = 35.0
Text = FUEL TIME
TextColor = #FF808080
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 174 · /InBox/Row 2/Tank Space

~~~text
TextItem   x y w h   420.0 160.0 260.0 60.0
FontSize = 50.0
Text = 72L
TextColor = #FFFFFFFF
BackgroundColor = #FF000000
Visible = True
Bindings.Text.FormatString = 0L
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.Pit.TankSpaceAvailable]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = if([GameRawData.Telemetry.PitSvFuel]>[LalaLaunch.Fuel.Pit.WillAdd],'Red', if(([LalaLaunch.Fuel.Pit.WillAdd]<[LalaLaunch.Fuel.Pit.NeedToAdd]) and ([DataCorePlugin.GameRawData.CurrentSessionInfo._SessionTime]>1),'Red', 'Lime'))
Bindings.TextColor.Mode = 2
~~~

### Fuel 175 · /InBox/Row 2/TankSpaceLabel

~~~text
TextItem   x y w h   420.0 105.0 260.0 40.0
FontSize = 35.0
Text = TANK SPACE
TextColor = #FF808080
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 176 · /InBox/Row 2/MFD

~~~text
TextItem   x y w h   160.0 160.0 260.0 60.0
FontSize = 50.0
Text = 34
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.0
Bindings.Text.Formula.Expression = [GameRawData.Telemetry.PitSvFuel]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = if([GameRawData.Telemetry.PitSvFuel]>[LalaLaunch.Fuel.Pit.WillAdd],'Red', if(([LalaLaunch.Fuel.Pit.WillAdd]<[LalaLaunch.Fuel.Pit.NeedToAdd]) and ([DataCorePlugin.GameRawData.CurrentSessionInfo._SessionTime]>1),'Red', 'Lime'))
Bindings.TextColor.Mode = 2
~~~

### Fuel 177 · /InBox/Row 2/MFDLabel

~~~text
TextItem   x y w h   160.0 105.0 260.0 40.0
FontSize = 35.0
Text = MFD SET
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 178 · /InBox/Row 1

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 179 · /InBox/Row 1/BoxTimeRemain

~~~text
TextItem   x y w h   168.0 5.0 768.0 85.0
FontSize = 45.0
Text = 13s Estimated Box Time Left
TextColor = #FFFFFFFF
BackgroundColor = #FF000000
Visible = False
Bindings.Text.Formula.Expression = if([LalaLaunch.Pit.Box.RemainingSec]<60,format([LalaLaunch.Pit.Box.RemainingSec],'0s'),secondstotimespan([LalaLaunch.Pit.Box.RemainingSec])) + ' Estimated Box Time Left'
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = [LalaLaunch.Pit.Box.RemainingSec]
Bindings.TextColor.StartColor = #FFFF0000
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FFFFFFFF
Bindings.TextColor.MiddleColorValue = 5.0
Bindings.TextColor.EndColor = #FFFFFFFF
Bindings.TextColor.StartColorValue = 0.0
Bindings.TextColor.EndColorValue = 6.0
Bindings.TextColor.Mode = 4
Bindings.Visible.Formula.Expression = [LalaLaunch.Pit.Box.Active] and [LalaLaunch.Fuel.PitStopsRequiredByFuel]>1 and [GameRawData.Telemetry.PlayerCarInPitStall]
Bindings.Visible.Mode = 2
~~~

### Fuel 180 · /Finish

~~~text
Layer   x y w h   0 0 0 0
Visible = False
Bindings.Visible.Formula.Expression = [GameRawData.Telemetry.SessionState]>4 and [SessionTypeName]='Race'
Bindings.Visible.Mode = 2
~~~

### Fuel 181 · /Finish/Background

~~~text
RectangleItem   x y w h   160.0 0.0 782.0 540.0
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 182 · /Finish/Row 4

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 183 · /Finish/Row 4 /Info4

~~~text
TextItem   x y w h   165.0 395.0 770.0 140.0
FontSize = 45.0
Text = -1.6L DELTA STRATEGY PLAN
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = format([LalaLaunch.RaceFinish.PlayerFuelLeft]-[LalaLaunch.Fuel.Contingency.Litres],'0.0L DELTA STRATEGY PLAN')
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = [LalaLaunch.RaceFinish.PlayerFuelLeft]-[LalaLaunch.Fuel.Contingency.Litres]
Bindings.TextColor.StartColor = #FFFF0000
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FFFFA500
Bindings.TextColor.MiddleColorValue = 0.0
Bindings.TextColor.EndColor = #FF00FF00
Bindings.TextColor.StartColorValue = -1.0
Bindings.TextColor.EndColorValue = 1.0
Bindings.TextColor.Mode = 4
~~~

### Fuel 184 · /Finish/Row 3

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 185 · /Finish/Row 3/Info3

~~~text
TextItem   x y w h   160.0 245.0 770.0 140.0
FontSize = 45.0
Text = 3.17L/Lap SESSION AVG BURN
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = '' + format([LalaLaunch.Fuel.Burn.Analysis.SessionAvg],'0.00') + 'L/Lap SESSION AVG BURN'
Bindings.Text.Mode = 2
~~~

### Fuel 186 · /Finish/Row 2

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 187 · /Finish/Row 2/Info2

~~~text
TextItem   x y w h   160.0 95.0 770.0 140.0
FontSize = 45.0
Text = 6.1L FUEL LEFT AT FINISH LINE
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.TextColor.Formula.Expression = if([LalaLaunch.RaceFinish.PlayerFuelLeft]<[LalaLaunch.Fuel.Contingency.Litres],'Orange','Lime')
Bindings.TextColor.Mode = 2
Bindings.Text.FormatString = 0.0L FUEL LEFT AT FINISH LINE
Bindings.Text.Formula.Expression = [LalaLaunch.RaceFinish.PlayerFuelLeft]
Bindings.Text.Mode = 2
~~~

### Fuel 188 · /Finish/Row 1

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 189 · /Finish/Row 1/BackgroundRow1

~~~text
RectangleItem   x y w h   160.0 10.0 770.0 75.0
BackgroundColor = #FF000000
Visible = True
~~~

### Fuel 190 · /Finish/Row 1/InfoTextLine1

~~~text
TextItem   x y w h   160.0 10.0 775.0 75.0
FontSize = 50.0
Text = RACE FUEL SUMMARY
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 191 · /BurnDisplay

~~~text
ButtonItem   x y w h   170.0 100.0 760.0 135.0
TriggerAction = None
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FFFFA500
Visible = True
Bindings.TriggerAction.Formula.Expression = 'LalaLaunch.BurnDisplayToggle'
Bindings.TriggerAction.Mode = 2
~~~

### Fuel 192 · /FuelBurnDisplay

~~~text
WidgetItem   x y w h   160.0 10.0 780.0 530.0
WidgetUniqueInstanceId = 416eadfd-ace0-4bfc-b4d2-d2a19faff4db
FileName = FuelBurnDisplay.djson
BackgroundColor = #00FFFFFF
Visible = False
Bindings.Visible.Formula.Expression = isnull([LalaLaunch.Fuel.Burn.DisplayAnalysis],false)=true
Bindings.Visible.Mode = 2
~~~

### Fuel 193 · /PitDebrief

~~~text
Layer   x y w h   0 0 0 0
Visible = False
Bindings.Visible.Formula.Expression = [LalaLaunch.MsgDashShowVerboseMessaging] and [CompletedLaps]>0 and [GameRawData.Telemetry.IsOnTrackCar]
Bindings.Visible.Mode = 2
~~~

### Fuel 194 · /PitDebrief/PitEntryDebrief

~~~text
TextItem   x y w h   160.0 0.0 780.0 90.0
FontSize = 45.0
Text = PIT ENTRY GOOD (Δ +0.0s)
TextColor = #FFFFFFFF
BackgroundColor = #FF000000
Visible = True
Bindings.Text.Formula.Expression = [LalaLaunch.Pit.Debrief.Entry.SummaryText]
Bindings.Text.Mode = 2
Bindings.BackgroundColor.Formula.Expression = if([LalaLaunch.Pit.Debrief.Entry.QualityText]='GOOD','green', if([LalaLaunch.Pit.Debrief.Entry.QualityText]='NORMAL','white', if([LalaLaunch.Pit.Debrief.Entry.QualityText]='POOR','orange', 'black')))
Bindings.BackgroundColor.Mode = 2
Bindings.Visible.Formula.Expression = [LalaLaunch.RejoinCurrentPitPhase]=2 and !(changed(20000,[LalaLaunch.MsgCxPressed]))
Bindings.Visible.Mode = 2
Bindings.TextColor.Formula.Expression = if([LalaLaunch.Pit.Debrief.Entry.QualityText]='NORMAL','black', 'white')
Bindings.TextColor.Mode = 2
~~~

### Fuel 195 · /PitDebrief/PitBoxDebrief

~~~text
TextItem   x y w h   160.0 0.0 780.0 90.0
FontSize = 45.0
Text = PIT SERVICE GOOD (Δ -0.5s)
TextColor = #FF000000
BackgroundColor = #FFFFA500
Visible = True
Bindings.Text.Formula.Expression = 'PIT SERVICE ' + isnull([LalaLaunch.Pit.Debrief.Box.QualityText],'UNKNOWN') + ' (Δ ' + if([LalaLaunch.Pit.Box.LastDeltaSec]<>0, if(([LalaLaunch.Pit.Box.LastDeltaSec]*-1)>=0,'+','') + format([LalaLaunch.Pit.Box.LastDeltaSec]*-1,'0.0') + 's', 'PENDING' ) + ')'
Bindings.Text.Mode = 2
Bindings.BackgroundColor.Formula.Expression = if(([LalaLaunch.Pit.Box.LastDeltaSec]*-1)<-0.5,'limegreen', if(([LalaLaunch.Pit.Box.LastDeltaSec]*-1)>1.0,'red', 'white'))
Bindings.BackgroundColor.Mode = 2
Bindings.Visible.Formula.Expression = ( ([LalaLaunch.RejoinCurrentPitPhase]=4) or ([LalaLaunch.RejoinCurrentPitPhase]=5) ) and [LalaLaunch.Pit.Debrief.Box.StationarySec]>0 and !(changed(20000,[LalaLaunch.MsgCxPressed]))
Bindings.Visible.Mode = 2
Bindings.TextColor.Formula.Expression = if(([LalaLaunch.Pit.Box.LastDeltaSec]*-1)<-0.5,'black', if(([LalaLaunch.Pit.Box.LastDeltaSec]*-1)>1.0,'white', 'black'))
Bindings.TextColor.Mode = 2
~~~

### Fuel 196 · /PitDebrief/PitLossDebrief

~~~text
TextItem   x y w h   160.0 0.0 780.0 90.0
FontSize = 45.0
Text = PIT STRATEGY Δ +91.7s
TextColor = #FFFFFFFF
BackgroundColor = #FF008000
Visible = True
Bindings.Text.Formula.Expression = 'PIT STRATEGY Δ ' + if([LalaLaunch.Pit.Debrief.Timing.LossSource]='unavailable', 'PENDING', if([LalaLaunch.Pit.Debrief.Timing.LossDeltaSec]>=0,'+','') + format([LalaLaunch.Pit.Debrief.Timing.LossDeltaSec],'0.0') + 's' )
Bindings.Text.Mode = 2
Bindings.BackgroundColor.Formula.Expression = if([LalaLaunch.Pit.Debrief.Timing.LossSource]='unavailable','black', if([LalaLaunch.Pit.Debrief.Timing.LossDeltaSec]<=-3,'green', if([LalaLaunch.Pit.Debrief.Timing.LossDeltaSec]<=3,'white', if([LalaLaunch.Pit.Debrief.Timing.LossDeltaSec]<=10,'orange', 'red'))))
Bindings.BackgroundColor.Mode = 2
Bindings.Visible.Formula.Expression = [LalaLaunch.Pit.Debrief.Valid] = true and [LalaLaunch.Pit.Debrief.StateText]='FINAL' and [LalaLaunch.Pit.Debrief.AgeSec]>0 and [LalaLaunch.Pit.Debrief.AgeSec]<30 and !(changed(30000,[LalaLaunch.MsgCxPressed])) and [CompletedLaps]>0
Bindings.Visible.Mode = 2
Bindings.TextColor.Formula.Expression = if([LalaLaunch.Pit.Debrief.Timing.LossSource]='unavailable','white', if([LalaLaunch.Pit.Debrief.Timing.LossDeltaSec]<=3 and [LalaLaunch.Pit.Debrief.Timing.LossDeltaSec]>-3,'black', 'white'))
Bindings.TextColor.Mode = 2
~~~

### Fuel 197 · /PitCmdText

~~~text
TextItem   x y w h   160.0 5.0 780.0 85.0
FontSize = 50.0
Text = AUTO FUEL SELECTED
TextColor = #FF00FFFF
BackgroundColor = #FF000000
BorderStyle.BorderColor = #FF000000
Visible = False
Bindings.Text.Formula.Expression = [LalaLaunch.Pit.Command.DisplayText]
Bindings.Text.Mode = 2
Bindings.Visible.Formula.Expression = [LalaLaunch.Pit.Command.Active]
Bindings.Visible.Mode = 2
Bindings.BackgroundColor.Formula.Expression = [LalaLaunch.Pit.Command.Severity]
Bindings.BackgroundColor.StartColor = #FF000000
Bindings.BackgroundColor.EnableMiddleColor = True
Bindings.BackgroundColor.MiddleColor = #FFFFFF00
Bindings.BackgroundColor.MiddleColorValue = 3.0
Bindings.BackgroundColor.EndColor = #FFFF0000
Bindings.BackgroundColor.StartColorValue = 2.0
Bindings.BackgroundColor.EndColorValue = 4.0
Bindings.BackgroundColor.Mode = 4
Bindings.TextColor.Formula.Expression = if([LalaLaunch.Pit.Command.Severity]=4, 'Yellow', if([LalaLaunch.Pit.Command.Severity]=3, 'Red', if([LalaLaunch.Pit.Command.Severity]=2, 'Cyan','White' )))
Bindings.TextColor.Mode = 2
Bindings.BlinkEnabled.Formula.Expression = [LalaLaunch.Pit.Command.Severity]=4
Bindings.BlinkEnabled.Mode = 2
~~~

### Fuel 198 · /Full Screen Alerts

~~~text
Layer   x y w h   0 0 0 0
Visible = False
~~~

### Fuel 199 · /Full Screen Alerts/LIMITER ALERT

~~~text
TextItem   x y w h   160.0 90.0 780.0 300.0
FontSize = 100.0
Text = LIMITER OFF
TextColor = #FFFF0000
BackgroundColor = #FFFFFF00
BorderStyle.BorderColor = #FFFF0000
Visible = False
BlinkEnabled = True
Bindings.Visible.Formula.Expression = [IsInPitLane]=1 and [SpeedKmh]>20 and [DataCorePlugin.GameData.PitLimiterOn]=0 and [LalaLaunch.MsgDashShowPitLimiter]
Bindings.Visible.Mode = 2
~~~

### Fuel 200 · /Full Screen Alerts/PitSpeedAlert

~~~text
Layer   x y w h   0 0 0 0
Visible = False
Bindings.Visible.Formula.Expression = ([IsInPitLane]or[PitLimiterOn]or[LalaLaunch.Pit.EntryAssistActive]) and (([SpeedKmh]-1)>[LalaLaunch.Pit.LimiterSpeedKph]) and [LalaLaunch.MsgDashShowPitLimiter]
Bindings.Visible.Mode = 2
~~~

### Fuel 201 · /Full Screen Alerts/PitSpeedAlert/PitSpeeding

~~~text
TextItem   x y w h   165.0 95.0 770.0 290.0
FontSize = 80.0
Text = SLOW DOWN
TextColor = #FFFFFFFF
BackgroundColor = #FFFF0000
Visible = True
Bindings.BackgroundColor.Formula.Expression = If([IsInPitLane], 'Red','Orange')
Bindings.BackgroundColor.Mode = 2
Bindings.TextColor.Formula.Expression = If([IsInPitLane], 'White','Blue')
Bindings.TextColor.Mode = 2
~~~

### Fuel 202 · /Full Screen Alerts/PitSpeedAlert/LimitSpd

~~~text
TextItem   x y w h   620.0 280.0 300.0 93.0
FontSize = 109.0
Text = >> 00
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = '>> ' + round([PitLimiterSpeed], 0)
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = If([IsInPitLane], 'White','Blue')
Bindings.TextColor.Mode = 2
~~~

### Fuel 203 · /Full Screen Alerts/PitSpeedAlert/Speed

~~~text
TextItem   x y w h   175.0 185.0 430.0 190.0
FontSize = 243.0
Text = 00
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = round([DataCorePlugin.GameData.SpeedLocal], 0)
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = If([IsInPitLane], 'White','Blue')
Bindings.TextColor.Mode = 2
~~~

### Fuel 204 · /Full Screen Alerts/PitSpeedAlert/RectangleItem

~~~text
RectangleItem   x y w h   160.0 90.0 780.0 300.0
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FFFFFF00
Visible = True
BlinkEnabled = True
~~~

### Fuel 205 · /Full Screen Alerts/LimStillOn

~~~text
TextItem   x y w h   160.0 90.0 780.0 300.0
FontSize = 100.0
Text = Turn OFF Limiter!
TextColor = #FF0000FF
BackgroundColor = #FFFFA500
BorderStyle.BorderColor = #FF0000FF
Visible = False
Bindings.Visible.Formula.Expression = [PitLimiterOn] and [DataCorePlugin.GameRawData.Telemetry.LapDistPct]>[DataCorePlugin.GameRawData.SessionData.DriverInfo.DriverPitTrkPct] and [DataCorePlugin.GameRawData.Telemetry.LapDistPct]<([DataCorePlugin.GameRawData.SessionData.DriverInfo.DriverPitTrkPct]+0.2) and [IsInPitLane]=0 and [LalaLaunch.MsgDashShowPitLimiter]
Bindings.Visible.Mode = 2
~~~

### Fuel 206 · /GridLines

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 207 · /GridLines/Row1

~~~text
RectangleItem   x y w h   0.0 0.0 943.0 90.0
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF808080
Visible = True
~~~

### Fuel 208 · /GridLines/Row3

~~~text
RectangleItem   x y w h   0.0 240.0 942.0 150.0
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF808080
Visible = True
~~~

### Fuel 209 · /GridLines/SidePanel

~~~text
RectangleItem   x y w h   0.0 0.0 160.0 540.0
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF808080
Visible = True
~~~

### Fuel 210 · /GridLines/Column2

~~~text
RectangleItem   x y w h   460.0 0.0 300.0 540.0
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF808080
Visible = False
~~~

### Fuel 211 · /GridLines/Outer

~~~text
RectangleItem   x y w h   0.0 0.0 1060.0 540.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 212 · /GridLines/Outer2

~~~text
RectangleItem   x y w h   0.0 0.0 945.0 540.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Fuel 213 · /DarkMode

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Fuel 214 · /DarkMode/DarkModeText

~~~text
TextItem   x y w h   330.0 240.0 400.0 60.0
FontSize = 40.0
Text = Dark Mode - Auto
TextColor = #FFFFFFFF
BackgroundColor = #FF800080
Visible = False
Bindings.Visible.Formula.Expression = changed(2000,[LalaLaunch.Dash.DarkMode.Mode])
Bindings.Visible.Mode = 2
Bindings.Text.Formula.Expression = 'Dark Mode: ' + [LalaLaunch.Dash.DarkMode.ModeText]
Bindings.Text.Mode = 2
~~~

### Fuel 215 · /DarkMode/RectangleItem

~~~text
RectangleItem   x y w h   0.0 0.0 1060.0 540.0
BackgroundColor = #FF000000
Opacity = 28.0
Visible = False
Bindings.Opacity.Formula.Expression = [LalaLaunch.Dash.DarkMode.OpacityPct]
Bindings.Opacity.Mode = 2
Bindings.Visible.Formula.Expression = [LalaLaunch.Dash.DarkMode.Active]
Bindings.Visible.Mode = 2
~~~

## Tank

151 × 692 · 6f3b5f65-9b44-4708-811f-7d0a2fa80eea

### Tank 001 · /Data

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Tank 002 · /Data/NegDelta

~~~text
Layer   x y w h   0 0 0 0
Visible = True
Bindings.Visible.Formula.Expression = [GameRawData.Telemetry.dpFuelFill]=1 and ( [Fuel] + if([LalaLaunch.Pit.Box.Active]=1, [LalaLaunch.Fuel.Pit.WillAddRemaining], [LalaLaunch.Fuel.Pit.WillAdd] ) <= ( [LalaLaunch.Fuel.LiveLapsRemainingInRace_Stable_S] * if([LalaLaunch.Pit.FuelControl.Source] == 0, [LalaLaunch.Fuel.PushFuelPerLap], if([LalaLaunch.Pit.FuelControl.Source] == 2, [LalaLaunch.Fuel.FuelSavePerLap], [LalaLaunch.Fuel.LiveFuelPerLap_Stable] ) ) + [LalaLaunch.Fuel.Contingency.Litres] ) )
Bindings.Visible.Mode = 2
~~~

### Tank 003 · /Data/NegDelta/Red

~~~text
LinearGaugeItem   x y w h   -192.0 270.0 535.0 145.0
GaugeColor = #FFFF0000
Minimum = 0.0
Maximum = 55.0
Value = 37.5191669464111
Rotation = 270.0
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Maximum.Formula.Expression = ([DataCorePlugin.GameData.MaxFuel]*isnull([GameRawData.SessionData.DriverInfo.DriverCarMaxFuelPct],1))
Bindings.Maximum.Mode = 2
Bindings.Value.Formula.Expression = [LalaLaunch.Fuel.LiveLapsRemainingInRace_Stable_S] * if([LalaLaunch.Pit.FuelControl.Source] == 0, [LalaLaunch.Fuel.PushFuelPerLap], if([LalaLaunch.Pit.FuelControl.Source] == 2, [LalaLaunch.Fuel.FuelSavePerLap], [LalaLaunch.Fuel.LiveFuelPerLap_Stable] ) ) + [LalaLaunch.Fuel.Contingency.Litres]
Bindings.Value.Mode = 2
~~~

### Tank 004 · /Data/NegDelta/Purple

~~~text
LinearGaugeItem   x y w h   -192.0 270.0 535.0 145.0
GaugeColor = #FFFF00FF
Minimum = 0.0
Maximum = 55.0
Value = 37.5191669464111
Rotation = 270.0
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Maximum.Formula.Expression = ([DataCorePlugin.GameData.MaxFuel]*isnull([GameRawData.SessionData.DriverInfo.DriverCarMaxFuelPct],1))
Bindings.Maximum.Mode = 2
Bindings.Value.Formula.Expression = [Fuel] + if([LalaLaunch.Pit.Box.Active]=1, [LalaLaunch.Fuel.Pit.WillAddRemaining], [LalaLaunch.Fuel.Pit.WillAdd] )
Bindings.Value.Mode = 2
~~~

### Tank 005 · /Data/PlusDelta

~~~text
Layer   x y w h   0 0 0 0
Visible = True
Bindings.Visible.Formula.Expression = [GameRawData.Telemetry.dpFuelFill]=1 and ( [Fuel] + if([LalaLaunch.Pit.Box.Active]=1, [LalaLaunch.Fuel.Pit.WillAddRemaining], [LalaLaunch.Fuel.Pit.WillAdd] ) > ( [LalaLaunch.Fuel.LiveLapsRemainingInRace_Stable_S] * if([LalaLaunch.Pit.FuelControl.Source] == 0, [LalaLaunch.Fuel.PushFuelPerLap], if([LalaLaunch.Pit.FuelControl.Source] == 2, [LalaLaunch.Fuel.FuelSavePerLap], [LalaLaunch.Fuel.LiveFuelPerLap_Stable] ) ) + [LalaLaunch.Fuel.Contingency.Litres] ) )
Bindings.Visible.Mode = 2
~~~

### Tank 006 · /Data/PlusDelta/Green

~~~text
LinearGaugeItem   x y w h   -192.0 270.0 535.0 145.0
GaugeColor = #FF00FF00
Minimum = 0.0
Maximum = 55.0
Value = 37.5191669464111
Rotation = 270.0
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Maximum.Formula.Expression = ([DataCorePlugin.GameData.MaxFuel]*isnull([GameRawData.SessionData.DriverInfo.DriverCarMaxFuelPct],1))
Bindings.Maximum.Mode = 2
Bindings.Value.Formula.Expression = [Fuel] + if([LalaLaunch.Pit.Box.Active]=1, [LalaLaunch.Fuel.Pit.WillAddRemaining], [LalaLaunch.Fuel.Pit.WillAdd] )
Bindings.Value.Mode = 2
~~~

### Tank 007 · /Data/PlusDelta/Purple

~~~text
LinearGaugeItem   x y w h   -192.0 270.0 535.0 145.0
GaugeColor = #FFFF00FF
Minimum = 0.0
Maximum = 55.0
Value = 37.5191669464111
Rotation = 270.0
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Maximum.Formula.Expression = ([DataCorePlugin.GameData.MaxFuel]*isnull([GameRawData.SessionData.DriverInfo.DriverCarMaxFuelPct],1))
Bindings.Maximum.Mode = 2
Bindings.Value.Formula.Expression = [LalaLaunch.Fuel.LiveLapsRemainingInRace_Stable_S] * if([LalaLaunch.Pit.FuelControl.Source] == 0, [LalaLaunch.Fuel.PushFuelPerLap], if([LalaLaunch.Pit.FuelControl.Source] == 2, [LalaLaunch.Fuel.FuelSavePerLap], [LalaLaunch.Fuel.LiveFuelPerLap_Stable] ) ) + [LalaLaunch.Fuel.Contingency.Litres]
Bindings.Value.Mode = 2
~~~

### Tank 008 · /Data/Fuel

~~~text
LinearGaugeItem   x y w h   -192.0 270.0 537.0 146.0
GaugeColor = #FF00BFFF
Minimum = 0.0
Maximum = 55.0
Value = 27.5
Rotation = 270.0
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FFD3D3D3
Visible = True
Bindings.Maximum.Formula.Expression = ([DataCorePlugin.GameData.MaxFuel]*isnull([GameRawData.SessionData.DriverInfo.DriverCarMaxFuelPct],1))
Bindings.Maximum.Mode = 2
Bindings.Value.Formula.Expression = if([Fuel]>0,[Fuel],isnull([LalaLaunch.Fuel.Setup.FuelLevel],0))
Bindings.Value.Mode = 2
~~~

### Tank 009 · /Data/Contingency

~~~text
LinearGaugeItem   x y w h   -192.0 270.0 537.0 146.0
GaugeColor = #FF0000FF
Minimum = 0.0
Maximum = 55.0
Value = 5.8
Rotation = 270.0
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FFD3D3D3
Opacity = 40.0
Visible = True
Bindings.Maximum.Formula.Expression = ([DataCorePlugin.GameData.MaxFuel]*isnull([GameRawData.SessionData.DriverInfo.DriverCarMaxFuelPct],1))
Bindings.Maximum.Mode = 2
Bindings.Value.Formula.Expression = [LalaLaunch.Fuel.Contingency.Litres]
Bindings.Value.Mode = 2
~~~

### Tank 010 · /Data/Add fuel

~~~text
TextItem   x y w h   12.0 636.0 128.0 56.0
FontSize = 43.0
Text = 42
TextColor = #FFFF00FF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.Pit.WillAdd]
Bindings.Text.Mode = 2
~~~

### Tank 011 · /Data/Curr fuel

~~~text
TextItem   x y w h   0.5 5.0 150.0 67.0
FontSize = 40.0
Text = 23
TextColor = #FF00BFFF
BackgroundColor = #FF000000
Visible = True
Bindings.Text.FormatString = 0
Bindings.Text.Formula.Expression = if([Fuel]>0,[Fuel],isnull([LalaLaunch.Fuel.Setup.FuelLevel],0))
Bindings.Text.Mode = 2
~~~

### Tank 012 · /Separator top

~~~text
RectangleItem   x y w h   0.0 71.0 150.0 4.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Tank 013 · /Max

~~~text
TextItem   x y w h   16.0 75.0 120.0 29.0
FontSize = 25.0
Text = Max
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = format(([DataCorePlugin.GameData.MaxFuel]*isnull([GameRawData.SessionData.DriverInfo.DriverCarMaxFuelPct],1)),'0') + 'L'
Bindings.Text.Mode = 2
~~~

### Tank 014 · /1/2

~~~text
TextItem   x y w h   15.0 321.0 120.0 40.0
FontSize = 25.0
Text = 1/2
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Tank 015 · /Marking1

~~~text
RectangleItem   x y w h   7.0 341.5 30.0 4.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Tank 016 · /Marking2

~~~text
RectangleItem   x y w h   115.0 341.5 30.0 4.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Tank 017 · /3/4

~~~text
TextItem   x y w h   15.0 188.0 120.0 40.0
FontSize = 25.0
Text = 3/4
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Tank 018 · /Marking3

~~~text
RectangleItem   x y w h   7.0 208.0 30.0 4.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Tank 019 · /Marking4

~~~text
RectangleItem   x y w h   115.0 208.0 30.0 4.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Tank 020 · /1/4

~~~text
TextItem   x y w h   15.0 459.0 120.0 40.0
FontSize = 25.0
Text = 1/4
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Tank 021 · /Marking5

~~~text
RectangleItem   x y w h   7.0 481.0 30.0 4.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Tank 022 · /Marking6

~~~text
RectangleItem   x y w h   115.0 481.0 30.0 4.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Tank 023 · /Add

~~~text
TextItem   x y w h   12.0 612.0 129.0 36.0
FontSize = 23.0
Text = WILL ADD
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Tank 024 · /fuel txt

~~~text
TextItem   x y w h   8.5 2.0 133.0 33.0
FontSize = 20.0
Text = IN TANK
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Tank 025 · /Cont

~~~text
TextItem   x y w h   7.0 580.0 137.0 32.0
FontSize = 32.0
Text = 3L Cont
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.Formula.Expression = format([LalaLaunch.Fuel.Contingency.Litres], '0L Cont')
Bindings.Text.Mode = 2
~~~

### Tank 026 · /Separatorbot

~~~text
RectangleItem   x y w h   0.0 611.0 150.0 6.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Tank 027 · /Border

~~~text
RectangleItem   x y w h   0.0 0.0 151.0 692.0
BackgroundColor = #00FFFFFF
Visible = True
~~~

## Burn

780 × 530 · dd52f5f7-cd27-4cbd-a92d-ea6ec8d82912

### Burn 001 · /FuelBurns

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Burn 002 · /FuelBurns/Background

~~~text
RectangleItem   x y w h   0.0 0.0 780.0 535.0
BackgroundColor = #FF000000
Visible = True
~~~

### Burn 003 · /FuelBurns/Row 4

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Burn 004 · /FuelBurns/Row 4/ResetMax

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Burn 005 · /FuelBurns/Row 4/ResetMax/Label

~~~text
TextItem   x y w h   630.0 395.0 140.0 120.0
FontSize = 30.0
Text = RESET MAX
TextColor = #FF00BFFF
BackgroundColor = #FF000000
BorderStyle.BorderColor = #FF808080
Visible = True
~~~

### Burn 006 · /FuelBurns/Row 4/ResetMax/Resetmax

~~~text
ButtonItem   x y w h   630.0 395.0 140.0 120.0
TriggerAction = LalaLaunch.BurnAnalysisResetMaxObserved
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF00BFFF
Visible = True
~~~

### Burn 007 · /FuelBurns/Row 4/ResetMin

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Burn 008 · /FuelBurns/Row 4/ResetMin/Label

~~~text
TextItem   x y w h   475.0 395.0 140.0 120.0
FontSize = 30.0
Text = RESET MIN
TextColor = #FF7FFFD4
BackgroundColor = #FF000000
BorderStyle.BorderColor = #FF808080
Visible = True
~~~

### Burn 009 · /FuelBurns/Row 4/ResetMin/ResetMin

~~~text
ButtonItem   x y w h   475.0 395.0 140.0 120.0
TriggerAction = LalaLaunch.BurnAnalysisResetMinObserved
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF7FFFD4
Visible = True
~~~

### Burn 010 · /FuelBurns/Row 4/ResetAVG

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Burn 011 · /FuelBurns/Row 4/ResetAVG/Label

~~~text
TextItem   x y w h   320.0 395.0 140.0 120.0
FontSize = 30.0
Text = RESET AVG
TextColor = #FF6495ED
BackgroundColor = #FF000000
BorderStyle.BorderColor = #FF808080
Visible = True
~~~

### Burn 012 · /FuelBurns/Row 4/ResetAVG/ResetAVG

~~~text
ButtonItem   x y w h   320.0 395.0 140.0 120.0
TriggerAction = LalaLaunch.BurnAnalysisResetAverages
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF6495ED
Visible = True
~~~

### Burn 013 · /FuelBurns/Row 4/ResetSession

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Burn 014 · /FuelBurns/Row 4/ResetSession/Label

~~~text
TextItem   x y w h   165.0 395.0 140.0 120.0
FontSize = 30.0
Text = RESET SESS
TextColor = #FFFF0000
BackgroundColor = #FF000000
BorderStyle.BorderColor = #FF808080
Visible = True
~~~

### Burn 015 · /FuelBurns/Row 4/ResetSession/ResetSession

~~~text
ButtonItem   x y w h   165.0 395.0 140.0 120.0
TriggerAction = LalaLaunch.BurnAnalysisResetSessionAverage
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FFFF0000
Visible = True
~~~

### Burn 016 · /FuelBurns/Row 4/ResetStint

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Burn 017 · /FuelBurns/Row 4/ResetStint/Label

~~~text
TextItem   x y w h   10.0 395.0 140.0 120.0
FontSize = 30.0
Text = RESET STINT
TextColor = #FFFFA500
BackgroundColor = #FF000000
BorderStyle.BorderColor = #FF808080
Visible = True
~~~

### Burn 018 · /FuelBurns/Row 4/ResetStint/ResetStint

~~~text
ButtonItem   x y w h   10.0 395.0 140.0 120.0
TriggerAction = LalaLaunch.BurnAnalysisResetCurrentStint
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FFFFA500
Visible = True
~~~

### Burn 019 · /FuelBurns/Row 3

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Burn 020 · /FuelBurns/Row 3/MaxBurn

~~~text
TextItem   x y w h   535.0 300.0 240.0 60.0
FontSize = 50.0
Text = 3.41
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.Burn.Analysis.MaxObserved]
Bindings.Text.Mode = 2
~~~

### Burn 021 · /FuelBurns/Row 3/MaxLabel

~~~text
TextItem   x y w h   535.0 245.0 240.0 40.0
FontSize = 35.0
Text = MAX
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Burn 022 · /FuelBurns/Row 3/SessionBurn

~~~text
TextItem   x y w h   245.0 300.0 300.0 60.0
FontSize = 50.0
Text = 3.34
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.Burn.Analysis.SessionAvg]
Bindings.Text.Mode = 2
~~~

### Burn 023 · /FuelBurns/Row 3/SessionLabel

~~~text
TextItem   x y w h   245.0 245.0 300.0 40.0
FontSize = 35.0
Text = SESSION (38)
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = SESSION (0)
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.Burn.Analysis.SessionSampleCount]
Bindings.Text.Mode = 2
~~~

### Burn 024 · /FuelBurns/Row 3/StintBurn

~~~text
TextItem   x y w h   5.0 300.0 240.0 60.0
FontSize = 50.0
Text = 3.34
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.Burn.Analysis.CurrentStint]
Bindings.Text.Mode = 2
~~~

### Burn 025 · /FuelBurns/Row 3/StintLabel

~~~text
TextItem   x y w h   5.0 245.0 240.0 40.0
FontSize = 35.0
Text = STINT (9)
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = STINT (0)
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.Burn.Analysis.StintSampleCount]
Bindings.Text.Mode = 2
~~~

### Burn 026 · /FuelBurns/Row 2

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Burn 027 · /FuelBurns/Row 2/Min

~~~text
TextItem   x y w h   535.0 155.0 240.0 60.0
FontSize = 50.0
Text = 3.31
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = [Lalalaunch.Fuel.Burn.Analysis.minobserved]
Bindings.Text.Mode = 2
~~~

### Burn 028 · /FuelBurns/Row 2/MinLabel

~~~text
TextItem   x y w h   535.0 100.0 240.0 40.0
FontSize = 35.0
Text = MIN
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Burn 029 · /FuelBurns/Row 2/Avg3

~~~text
TextItem   x y w h   260.0 155.0 260.0 60.0
FontSize = 50.0
Text = 3.32
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = [LalaLaunch.Fuel.Burn.Analysis.Avg3]
Bindings.Text.Mode = 2
Bindings.TextColor.Formula.Expression = if([LalaLaunch.Fuel.Burn.Analysis.AvgSampleCount]<3,'Gray','White')
Bindings.TextColor.Mode = 2
~~~

### Burn 030 · /FuelBurns/Row 2/Avg3Label

~~~text
TextItem   x y w h   260.0 100.0 260.0 40.0
FontSize = 35.0
Text = AVG LAST 3
TextColor = #FF808080
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Burn 031 · /FuelBurns/Row 2/Last:apBurn

~~~text
TextItem   x y w h   0.0 155.0 260.0 60.0
FontSize = 50.0
Text = 3.35
TextColor = #FFFFFFFF
BackgroundColor = #00FFFFFF
Visible = True
Bindings.Text.FormatString = 0.00
Bindings.Text.Formula.Expression = if( [LalaLaunch.Fuel.Burn.Analysis.LastLap] > 0, [LalaLaunch.Fuel.Burn.Analysis.LastLap], if( isnull([DataCorePlugin.Computed.Fuel_LastLapConsumption], 0) > 0, isnull([DataCorePlugin.Computed.Fuel_LastLapConsumption], 0), 0 ) )
Bindings.Text.Mode = 2
~~~

### Burn 032 · /FuelBurns/Row 2/LastLapBurnLabel

~~~text
TextItem   x y w h   0.0 100.0 260.0 40.0
FontSize = 35.0
Text = LAST LAP
TextColor = #FF808080
BackgroundColor = #FF000000
Visible = True
~~~

### Burn 033 · /FuelBurns/Row 1

~~~text
Layer   x y w h   0 0 0 0
Visible = True
~~~

### Burn 034 · /FuelBurns/Row 1/InfoTextLine1

~~~text
TextItem   x y w h   5.0 0.0 770.0 50.0
FontSize = 40.0
Text = LIVE FUEL BURN DATA ( 38 SAMPLES)
TextColor = #FF00FF00
BackgroundColor = #00FFFFFF
Visible = True
Bindings.TextColor.Formula.Expression = [LalaLaunch.Fuel.Burn.Analysis.SampleCount]
Bindings.TextColor.StartColor = #FF808080
Bindings.TextColor.EnableMiddleColor = True
Bindings.TextColor.MiddleColor = #FFFF0000
Bindings.TextColor.MiddleColorValue = 1.0
Bindings.TextColor.EndColor = #FF00FF00
Bindings.TextColor.StartColorValue = 0.0
Bindings.TextColor.EndColorValue = 5.0
Bindings.TextColor.Mode = 4
Bindings.Text.Formula.Expression = 'LIVE FUEL BURN DATA (' + [LalaLaunch.Fuel.Burn.Analysis.SampleCount] + ' SAMPLES)'
Bindings.Text.Mode = 2
~~~

### Burn 035 · /FuelBurns/Row 1/InfoTextLine2

~~~text
TextItem   x y w h   5.0 48.0 770.0 25.0
FontSize = 28.0
Text = TAP INSIDE BLUE AREA TO EXIT
TextColor = #FF00FFFF
BackgroundColor = #00FFFFFF
Visible = True
~~~

### Burn 036 · /FuelBurns/RectangleItem

~~~text
RectangleItem   x y w h   0.0 80.0 780.0 300.0
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FF00FFFF
Visible = True
~~~

### Burn 037 · /FuelBurns/Exit

~~~text
ButtonItem   x y w h   5.0 85.0 770.0 290.0
TriggerAction = LalaLaunch.Pit.FuelRemove1
IsEnabled = True
BackgroundColor = #00FFFFFF
BorderStyle.BorderColor = #FFFFA500
Visible = True
Bindings.TriggerAction.Formula.Expression = 'LalaLaunch.BurnDisplayToggle'
Bindings.TriggerAction.Mode = 2
~~~
