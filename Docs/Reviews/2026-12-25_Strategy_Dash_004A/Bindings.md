# Production object and binding register

[Design](Design.md) · [Review index](README.md) · [Production export](../../../Dash%20Files/Lala-Strategy%20Dash.simhubdash)

Strategy v1.1.1 · SHA-256 d257ca3f138e676a98d1ad7c1352d53f6fed84d35d0b1709abed07e9db5cc673

Pit is Screens[3], AutoPit is Screens[10]. Only AutoPit instantiates VertTrafficDisplay.djson (screen 0) on these two surfaces. Index segments are zero-based Items then Childrens in stored order. Positions include parent group offsets, in each definition's own canvas units, before widget scaling. Hidden means initially hidden in the file. Apply the object's bindings and every enclosing layer in context. Static face text is editor data. A GoTo takes its destination from Behavior.Settings.ScreenId. Action names include the plugin prefix. Inactive key and mapper defaults do not establish a second command.

The three trees below contain 170 objects, 221 binding sites including border styles, 109 distinct binding configurations and 99 bracketed input spellings. Repeated IDs denote identical compact JSON after parsing. The overlay trigger is separate. Follow an ID to see its exact expression, colours, mode and format including escaped line endings. These are read-only extracts. No formula has been run.

## Pit

Screen 8ee17c36-081a-4261-a447-b979777e2be1

|Index|Object and type|Bounds|Initial face or target|Binding IDs|
|---|---|---|---|---|
|/0|PitScreen · Layer|layer|||
|/0/0|BackgroundMain · RectangleItem|160,0 · 1060×540|||
|/0/1|RectangleItemMiddle · RectangleItem|160,269 · 1070×201|||
|/0/2|RectangleItemTop · RectangleItem|160,-5 · 1070×75|||
|/0/3|MainMenu · GroupItem|0,0 · 160×540|||
|/0/3/0|MenuButtons · Layer|layer|||
|/0/3/0/0|ExitScreen · ButtonItem|5,230 · 150×140|GoTo MainScreen||
|/0/3/0/1|ExitSimple · ButtonItem|-15,240 · 181×148|GoTo MainScreen-Basic|Visible [B001](#b001)|
|/0/3/0/2|FuelImage · ImageItem|35,405 · 90×85|PastedImage2||
|/0/3/0/3|Fuel · TextItem|0,497 · 160×40|112L|Text [B002](#b002)|
|/0/3/0/4|GoToFuel · ButtonItem|0,390 · 160×150|GoTo Fuel||
|/0/3/0/5|Stops · TextItem|0,348 · 160×40|31 sec|Text [B003](#b003)|
|/0/3/0/6|SessionImage · ImageItem|30,100 · 100×90|PastedImage1||
|/0/3/0/7|Strat · TextItem|0,200 · 160×40|2 Stints|Text [B004](#b004)|
|/0/3/0/8|GoToStrategy · ButtonItem|0,90 · 160×150|GoTo Strategy||
|/0/3/0/9|SessionType · TextItem|3,5 · 155×81|Open Qualifying|Text [B005](#b005)|
|/0/3/0/10|GoToSession · ButtonItem|0,0 · 160×90|GoTo H2H||
|/0/4|GridLines · Layer|layer|||
|/0/4/0|Row1 · RectangleItem|0,0 · 160×90|||
|/0/4/1|Row3 · RectangleItem|0,240 · 160×150|||
|/0/4/2|SidePanel · RectangleItem|0,0 · 160×540|||
|/0/4/3|Outer · RectangleItem|0,0 · 1060×540|||
|/0/5|Timing · Layer|layer|||
|/0/5/0|DT · TextItem|164,480 · 135×50|DT: 34s|Text [B006](#b006)|
|/0/5/1|Fuel · TextItem|515,480 · 160×50|Fuel: 16s|TextColor [B007](#b007) · Text [B008](#b008)|
|/0/5/2|TotalPit · TextItem|690,480 · 190×50|56s Loss|BorderStyle.BorderColor [B009](#b009) · Text [B010](#b010)|
|/0/5/3|Tyres · TextItem|305,480 · 190×50|Tyres: 22s|TextColor [B011](#b011) · Text [B012](#b012)|
|/0/5/4|ExitPos · TextItem|895,480 · 160×50|Exit P26|BorderStyle.BorderColor [B013](#b013) · Text [B014](#b014) · TextColor [B013](#b013)|
|/0/5/5|BoxTimeRemain · TextItem · hidden|168,480 · 505×50|Est Box Time Remaining: 85s|Text [B015](#b015) · TextColor [B016](#b016) · Visible [B017](#b017)|
|/0/6|Buttons · Layer|layer|||
|/0/6/0|ClearAll · Layer|layer|||
|/0/6/0/0|Label · TextItem|900,300 · 140×140|CLEAR ALL|Opacity [B018](#b018)|
|/0/6/0/1|ClearAll · ButtonItem|885,285 · 170×170|LalaLaunch.Pit.ClearAll|BorderStyle.BorderColor [B019](#b019) · IsEnabled [B020](#b020)|
|/0/6/1|FastRepair · GroupItem|705,285 · 170×170|||
|/0/6/1/0|State · TextItem|719,375 · 140×57|OFF|Text [B021](#b021) · TextColor [B022](#b022)|
|/0/6/1/1|Label · TextItem|719,310 · 140×61|REPAIR||
|/0/6/1/2|FastRepair · ButtonItem|705,285 · 170×170|LalaLaunch.Pit.ToggleFastRepair|BorderStyle.BorderColor [B022](#b022) · IsEnabled [B023](#b023)|
|/0/6/2|MaxZero · Layer|layer|||
|/0/6/2/0|MaxLabel · TextItem|896,171 · 150×75|MAX|TextColor [B024](#b024) · Opacity [B025](#b025)|
|/0/6/2/1|ZeroLabel · TextItem|896,96 · 150×75|ZERO|TextColor [B026](#b026) · Opacity [B025](#b025)|
|/0/6/2/2|Max · ButtonItem|885,85 · 170×170|LalaLaunch.Pit.FuelSetMax|Opacity [B025](#b025)|
|/0/6/3|AddFuel · Layer|layer|||
|/0/6/3/0|AddLbl · TextItem|720,100 · 140×140|+ 1L|Opacity [B025](#b025)|
|/0/6/3/1|Add 1l · ButtonItem|705,85 · 170×170|LalaLaunch.Pit.FuelAdd1|Opacity [B025](#b025)|
|/0/6/4|RemoveFuel · Layer|layer|||
|/0/6/4/0|RemoveLbl · TextItem|540,100 · 140×140|- 1L|Opacity [B025](#b025)|
|/0/6/4/1|Remove1l · ButtonItem|525,85 · 170×170|LalaLaunch.Pit.FuelRemove1|Opacity [B025](#b025)|
|/0/6/5|FuelSource · Layer|layer||Opacity [B027](#b027)|
|/0/6/5/0|State · TextItem|355,170 · 150×75|PUSH|Text [B028](#b028) · TextColor [B029](#b029)|
|/0/6/5/1|Label · TextItem|355,95 · 150×75|STRAT|TextColor [B030](#b030) · BlinkEnabled [B031](#b031)|
|/0/6/5/2|Source · ButtonItem|345,85 · 170×170|LalaLaunch.Pit.FuelControl.SourceCycle|BorderStyle.BorderColor [B029](#b029) · IsEnabled [B032](#b032)|
|/0/6/6|FuelMode · Layer|layer|||
|/0/6/6/0|State · TextItem|175,170 · 150×75|AUTO|Text [B033](#b033) · TextColor [B034](#b034)|
|/0/6/6/1|Label · TextItem|175,95 · 150×75|REFUEL|TextColor [B035](#b035) · BlinkEnabled [B036](#b036)|
|/0/6/6/2|Mode · ButtonItem|165,85 · 170×170|LalaLaunch.Pit.FuelControl.ModeCycle|BorderStyle.BorderColor [B034](#b034)|
|/0/6/7|TyreMode · Layer|layer|||
|/0/6/7/0|NextTyre · TextItem|540,300 · 140×140|WET NEXT|BorderStyle.BorderColor [B037](#b037) · TextColor [B037](#b037) · Text [B038](#b038) · Opacity [B039](#b039) · BackgroundColor [B040](#b040)|
|/0/6/7/1|Tyre mode · GroupItem|345,285 · 170×170|||
|/0/6/7/1/0|State · TextItem|359,375 · 140×57|OFF|Text [B041](#b041) · TextColor [B042](#b042)|
|/0/6/7/1/1|Label · TextItem|359,310 · 140×61|TYRE|TextColor [B043](#b043)|
|/0/6/7/1/2|TyreMode · ButtonItem|345,285 · 170×170|LalaLaunch.Pit.TyreControl.ModeCycle|BorderStyle.BorderColor [B042](#b042)|
|/0/6/7/2|Currenttyre · TextItem|180,300 · 140×140|DRY NOW|BorderStyle.BorderColor [B044](#b044) · TextColor [B044](#b044) · Text [B045](#b045) · BackgroundColor [B046](#b046)|
|/0/7|TopLine · Layer|layer|||
|/0/7/0|RefuelLbl · TextItem|490,5 · 560×60|Space: 119.8, Will Add: 116.5|Opacity [B047](#b047) · TextColor [B048](#b048) · Text [B049](#b049)|
|/0/7/1|MFD · TextItem|344,5 · 110×60|110L|Opacity [B047](#b047) · Text [B050](#b050) · TextColor [B048](#b048)|
|/0/7/2|RefuelLbl · TextItem|169,5 · 170×60|REFUEL: |Opacity [B047](#b047) · TextColor [B048](#b048)|
|/0/7/3|PitCmdText · TextItem · hidden|160,0 · 900×66|AUTO FUEL SELECTED|Text [B051](#b051) · Visible [B052](#b052) · BackgroundColor [B053](#b053) · TextColor [B054](#b054) · BlinkEnabled [B055](#b055)|
|/0/7/4|PitDebrief · Layer|layer||Visible [B056](#b056)|
|/0/7/4/0|PitEntryDebrief · TextItem|160,2 · 898×65|PIT ENTRY GOOD (Δ +0.0s)|Text [B057](#b057) · BackgroundColor [B058](#b058) · Visible [B059](#b059) · TextColor [B060](#b060)|
|/0/7/4/1|PitBoxDebrief · TextItem|160,2 · 898×65|PIT SERVICE GOOD (Δ -0.5s)|Text [B061](#b061) · BackgroundColor [B062](#b062) · Visible [B063](#b063) · TextColor [B064](#b064)|
|/0/7/4/2|PitLossDebrief · TextItem · hidden|160,2 · 898×65|PIT STRATEGY Δ +91.7s|Text [B065](#b065) · BackgroundColor [B066](#b066) · Visible [B067](#b067) · TextColor [B068](#b068)|
|/0/8|Full Screen Alerts · Layer|layer|||
|/0/8/0|LIMITER ALERT · TextItem · hidden|0,0 · 1060×540|LIMITER OFF|Visible [B069](#b069)|
|/0/8/1|PitSpeedAlert · Layer · hidden|layer||Visible [B070](#b070)|
|/0/8/1/0|PitSpeeding · TextItem|0,2 · 1060×540|SLOW DOWN|BackgroundColor [B071](#b071) · TextColor [B072](#b072)|
|/0/8/1/1|LimitSpd · TextItem|650,279 · 300×93|>> 00|Text [B073](#b073) · TextColor [B072](#b072)|
|/0/8/1/2|Speed · TextItem|140,214 · 460×220|00|Text [B074](#b074) · TextColor [B072](#b072)|
|/0/8/1/3|RectangleItem · RectangleItem|0,0 · 1060×540|||
|/0/8/2|LimStillOn · TextItem · hidden|0,0 · 1060×540|Turn OFF Limiter!|Visible [B075](#b075)|
|/1|DarkMode · Layer|layer|||
|/1/0|DarkModeText · TextItem · hidden|330,240 · 400×60|Dark Mode - Auto|Visible [B076](#b076) · Text [B077](#b077)|
|/1/1|RectangleItem · RectangleItem · hidden|3,0 · 1060×540||Opacity [B078](#b078) · Visible [B079](#b079)|

## AutoPit

Screen eb4ee894-9fe2-4fec-9d40-631a34a649e3 · [LalaLaunch.PitScreenActive] and [LalaLaunch.MsgDashShowPitScreen]

|Index|Object and type|Bounds|Initial face or target|Binding IDs|
|---|---|---|---|---|
|/0|PitScreen · Layer|layer|||
|/0/0|BackgroundMain · RectangleItem|-1,0 · 1060×540|||
|/0/1|RectangleItemMiddle · RectangleItem|159,269 · 1070×201|||
|/0/2|RectangleItemTop · RectangleItem|159,-5 · 1070×75|||
|/0/3|GridLines · Layer|layer|||
|/0/3/0|Row1 · RectangleItem|-1,0 · 160×90|||
|/0/3/1|Row3 · RectangleItem|-1,240 · 160×150|||
|/0/3/2|SidePanel · RectangleItem|-1,0 · 160×540|||
|/0/3/3|Outer · RectangleItem|-1,0 · 1060×540|||
|/0/4|Timing · Layer|layer|||
|/0/4/0|DT · TextItem|163,480 · 135×50|DT: 34s|Text [B006](#b006)|
|/0/4/1|Fuel · TextItem|514,480 · 160×50|Fuel: 16s|TextColor [B007](#b007) · Text [B008](#b008)|
|/0/4/2|TotalPit · TextItem|689,480 · 190×50|56s Loss|BorderStyle.BorderColor [B009](#b009) · Text [B010](#b010)|
|/0/4/3|Tyres · TextItem|304,480 · 190×50|Tyres: 22s|TextColor [B011](#b011) · Text [B012](#b012)|
|/0/4/4|ExitPos · TextItem|894,480 · 160×50|Exit P26|BorderStyle.BorderColor [B013](#b013) · Text [B014](#b014) · TextColor [B013](#b013)|
|/0/4/5|BoxTimeRemain · TextItem · hidden|167,480 · 505×50|Est Box Time Remaining: 85s|Text [B015](#b015) · TextColor [B016](#b016) · Visible [B017](#b017)|
|/0/5|Buttons · Layer|layer|||
|/0/5/0|ClearAll · Layer|layer|||
|/0/5/0/0|Label · TextItem|899,300 · 140×140|CLEAR ALL|Opacity [B018](#b018)|
|/0/5/0/1|ClearAll · ButtonItem|884,285 · 170×170|LalaLaunch.Pit.ClearAll|BorderStyle.BorderColor [B019](#b019) · IsEnabled [B020](#b020)|
|/0/5/1|FastRepair · GroupItem|704,285 · 170×170|||
|/0/5/1/0|State · TextItem|718,375 · 140×57|OFF|Text [B021](#b021) · TextColor [B022](#b022)|
|/0/5/1/1|Label · TextItem|718,310 · 140×61|REPAIR||
|/0/5/1/2|FastRepair · ButtonItem|704,285 · 170×170|LalaLaunch.Pit.ToggleFastRepair|BorderStyle.BorderColor [B022](#b022) · IsEnabled [B023](#b023)|
|/0/5/2|MaxZero · Layer|layer|||
|/0/5/2/0|MaxLabel · TextItem|895,171 · 150×75|MAX|TextColor [B024](#b024) · Opacity [B025](#b025)|
|/0/5/2/1|ZeroLabel · TextItem|895,96 · 150×75|ZERO|TextColor [B026](#b026) · Opacity [B025](#b025)|
|/0/5/2/2|Max · ButtonItem|884,85 · 170×170|LalaLaunch.Pit.FuelSetMax|Opacity [B025](#b025)|
|/0/5/3|AddFuel · Layer|layer|||
|/0/5/3/0|AddLbl · TextItem|719,100 · 140×140|+ 1L|Opacity [B025](#b025)|
|/0/5/3/1|Add 1l · ButtonItem|704,85 · 170×170|LalaLaunch.Pit.FuelAdd1|Opacity [B025](#b025)|
|/0/5/4|RemoveFuel · Layer|layer|||
|/0/5/4/0|RemoveLbl · TextItem|539,100 · 140×140|- 1L|Opacity [B025](#b025)|
|/0/5/4/1|Remove1l · ButtonItem|524,85 · 170×170|LalaLaunch.Pit.FuelRemove1|Opacity [B025](#b025)|
|/0/5/5|FuelSource · Layer|layer||Opacity [B027](#b027)|
|/0/5/5/0|State · TextItem|354,170 · 150×75|PUSH|Text [B028](#b028) · TextColor [B029](#b029)|
|/0/5/5/1|Label · TextItem|354,95 · 150×75|STRAT|TextColor [B030](#b030) · BlinkEnabled [B031](#b031)|
|/0/5/5/2|Source · ButtonItem|344,85 · 170×170|LalaLaunch.Pit.FuelControl.SourceCycle|BorderStyle.BorderColor [B029](#b029) · IsEnabled [B032](#b032)|
|/0/5/6|FuelMode · Layer|layer|||
|/0/5/6/0|State · TextItem|174,170 · 150×75|AUTO|Text [B033](#b033) · TextColor [B034](#b034)|
|/0/5/6/1|Label · TextItem|174,95 · 150×75|REFUEL|TextColor [B035](#b035) · BlinkEnabled [B036](#b036)|
|/0/5/6/2|Mode · ButtonItem|164,85 · 170×170|LalaLaunch.Pit.FuelControl.ModeCycle|BorderStyle.BorderColor [B034](#b034)|
|/0/5/7|TyreMode · Layer|layer|||
|/0/5/7/0|NextTyre · TextItem|539,300 · 140×140|WET NEXT|BorderStyle.BorderColor [B037](#b037) · TextColor [B037](#b037) · Text [B038](#b038) · Opacity [B039](#b039) · BackgroundColor [B040](#b040)|
|/0/5/7/1|Tyre mode · GroupItem|344,285 · 170×170|||
|/0/5/7/1/0|State · TextItem|358,375 · 140×57|OFF|Text [B041](#b041) · TextColor [B042](#b042)|
|/0/5/7/1/1|Label · TextItem|358,310 · 140×61|TYRE|TextColor [B043](#b043)|
|/0/5/7/1/2|TyreMode · ButtonItem|344,285 · 170×170|LalaLaunch.Pit.TyreControl.ModeCycle|BorderStyle.BorderColor [B042](#b042)|
|/0/5/7/2|Currenttyre · TextItem|179,300 · 140×140|DRY NOW|BorderStyle.BorderColor [B044](#b044) · TextColor [B044](#b044) · Text [B045](#b045) · BackgroundColor [B046](#b046)|
|/0/6|TopLine · Layer|layer|||
|/0/6/0|RefuelLbl · TextItem|489,5 · 560×60|Space: 119.8, Will Add: 116.5|Opacity [B047](#b047) · TextColor [B048](#b048) · Text [B049](#b049)|
|/0/6/1|MFD · TextItem|343,5 · 110×60|110L|Opacity [B047](#b047) · Text [B050](#b050) · TextColor [B048](#b048)|
|/0/6/2|RefuelLbl · TextItem|168,5 · 170×60|REFUEL: |Opacity [B047](#b047) · TextColor [B048](#b048)|
|/0/6/3|PitCmdText · TextItem · hidden|159,0 · 900×66|AUTO FUEL SELECTED|Text [B051](#b051) · Visible [B052](#b052) · BackgroundColor [B053](#b053) · TextColor [B054](#b054) · BlinkEnabled [B055](#b055)|
|/0/6/4|PitDebrief · Layer|layer||Visible [B056](#b056)|
|/0/6/4/0|PitEntryDebrief · TextItem|159,2 · 898×65|PIT ENTRY GOOD (Δ +0.0s)|Text [B057](#b057) · BackgroundColor [B058](#b058) · Visible [B059](#b059) · TextColor [B060](#b060)|
|/0/6/4/1|PitBoxDebrief · TextItem|159,2 · 898×65|PIT SERVICE GOOD (Δ -0.5s)|Text [B061](#b061) · BackgroundColor [B062](#b062) · Visible [B063](#b063) · TextColor [B064](#b064)|
|/0/6/4/2|PitLossDebrief · TextItem · hidden|159,2 · 898×65|PIT STRATEGY Δ +91.7s|Text [B065](#b065) · BackgroundColor [B066](#b066) · Visible [B067](#b067) · TextColor [B068](#b068)|
|/0/7|VertTrafficDisplay · WidgetItem|8,9 · 143.1×639.9|VertTrafficDisplay.djson||
|/0/8|Full Screen Alerts · Layer|layer|||
|/0/8/0|LIMITER ALERT · TextItem · hidden|-1,0 · 1060×540|LIMITER OFF|Visible [B069](#b069)|
|/0/8/1|PitSpeedAlert · Layer · hidden|layer||Visible [B070](#b070)|
|/0/8/1/0|PitSpeeding · TextItem|-1,2 · 1060×540|SLOW DOWN|BackgroundColor [B071](#b071) · TextColor [B072](#b072)|
|/0/8/1/1|LimitSpd · TextItem|649,279 · 300×93|>> 00|Text [B073](#b073) · TextColor [B072](#b072)|
|/0/8/1/2|Speed · TextItem|139,214 · 460×220|00|Text [B074](#b074) · TextColor [B072](#b072)|
|/0/8/1/3|RectangleItem · RectangleItem|-1,0 · 1060×540|||
|/0/8/2|LimStillOn · TextItem · hidden|-1,0 · 1060×540|Turn OFF Limiter!|Visible [B075](#b075)|
|/0/9|RectangleItem · RectangleItem|-1,0 · 1060×540||BorderStyle.BorderColor [B080](#b080)|
|/1|DarkMode · Layer|layer|||
|/1/0|DarkModeText · TextItem · hidden|330,240 · 400×60|Dark Mode - Auto|Visible [B076](#b076) · Text [B077](#b077)|
|/1/1|RectangleItem · RectangleItem|0,0 · 1060×540||Opacity [B078](#b078) · Visible [B079](#b079)|
|/2|Exit · ButtonItem|7,461 · 1048×76|LalaLaunch.MsgCx||

## VertTrafficDisplay

Screen 4373a625-3e69-4aea-b497-07f019d12e71

|Index|Object and type|Bounds|Initial face or target|Binding IDs|
|---|---|---|---|---|
|/0|TrafficDisplay · Layer|layer||Visible [B081](#b081)|
|/0/0|Gauge · Layer|layer|||
|/0/0/0|NoTraffic · TextItem|1,1 · 104×468|CLEAR|Visible [B082](#b082)|
|/0/0/1|label5 · TextItem|26,443 · 55×30|5s|Text [B083](#b083)|
|/0/0/2|label4 · TextItem|26,363 · 55×30|4s|Text [B084](#b084)|
|/0/0/3|label3 · TextItem|26,281 · 55×30|3s|Text [B085](#b085)|
|/0/0/4|label2 · TextItem|26,201 · 55×30|2s|Text [B086](#b086)|
|/0/0/5|label1 · TextItem|26,120 · 55×30|1s|Text [B087](#b087)|
|/0/0/6|Markers · Layer|layer|||
|/0/0/6/0|Marking2 · RectangleItem|86,56 · 20×2|||
|/0/0/6/1|Marking1 · RectangleItem|1,56 · 20×2|||
|/0/1|Exit · TextItem|-5,300 · 120×50|EXIT|Top [B088](#b088) · Visible [B089](#b089)|
|/0/2|Gap3 · TextItem|16,120 · 75×40|P38|BorderStyle.BorderColor [B090](#b090) · Text [B091](#b091) · Top [B092](#b092) · BackgroundColor [B093](#b093) · TextColor [B094](#b094) · Visible [B095](#b095)|
|/0/3|Gap2 · TextItem|16,120 · 75×40|P38|BorderStyle.BorderColor [B096](#b096) · Text [B097](#b097) · Top [B098](#b098) · BackgroundColor [B099](#b099) · TextColor [B100](#b100) · Visible [B101](#b101)|
|/0/4|Gap1 · TextItem|16,120 · 75×40|P38|BorderStyle.BorderColor [B102](#b102) · Text [B103](#b103) · Top [B104](#b104) · BackgroundColor [B105](#b105) · TextColor [B106](#b106) · Visible [B107](#b107)|
|/0/5|Traffic · TextItem|0,-1 · 106×61|TRAFFIC|BackgroundColor [B108](#b108) · Visible [B109](#b109)|

## Direct dependencies

- MainScreen-Basic → /2/0/5 0,240 · 160×150 · GoToPit → Pit
- MainScreen → /2/0/5 0,240 · 160×150 · GoToPit → Pit
- Strategy → /2/0/7 0,240 · 160×150 · GoToPit → Pit
- Fuel → /1/0/5 0,240 · 160×150 · GoToPit → Pit

## Property spellings

- `CompletedLaps`
- `DataCorePlugin.GameData.PitLimiterOn`
- `DataCorePlugin.GameData.SessionTypeName`
- `DataCorePlugin.GameData.SpeedLocal`
- `DataCorePlugin.GameRawData.CurrentSessionInfo._SessionTime`
- `DataCorePlugin.GameRawData.SessionData.DriverInfo.DriverPitTrkPct`
- `DataCorePlugin.GameRawData.Telemetry.FastRepairAvailable`
- `DataCorePlugin.GameRawData.Telemetry.LapDistPct`
- `DataCorePlugin.GameRawData.Telemetry.PitSvTireCompound`
- `DataCorePlugin.GameRawData.Telemetry.PlayerTireCompound`
- `DataCorePlugin.GameRawData.Telemetry.WeatherDeclaredWet`
- `DataCorePlugin.GameRawData.Telemetry.dpFuelFill`
- `DataCorePlugin.GameRawData.Telemetry.dpLFTireChange`
- `DataCorePlugin.GameRawData.Telemetry.dpLRTireChange`
- `DataCorePlugin.GameRawData.Telemetry.dpRFTireChange`
- `DataCorePlugin.GameRawData.Telemetry.dpRRTireChange`
- `Fuel`
- `GameRawData.Telemetry.FastRepairUsed`
- `GameRawData.Telemetry.IsOnTrackCar`
- `GameRawData.Telemetry.PitSvFlags`
- `GameRawData.Telemetry.PitSvFuel`
- `GameRawData.Telemetry.PlayerCarInPitStall`
- `GameRawData.Telemetry.SessionState`
- `GameRawData.Telemetry.dpFastRepair`
- `GameRawData.Telemetry.dpLFTireChange`
- `GameRawData.Telemetry.dpTireChange`
- `IsInPitLane`
- `LalaLaunch.Car.Behind01.CarNumber`
- `LalaLaunch.Car.Behind01.ClassColorHex`
- `LalaLaunch.Car.Behind01.Gap.RelativeSec`
- `LalaLaunch.Car.Behind01.IsValid`
- `LalaLaunch.Car.Behind01.PositionInClass`
- `LalaLaunch.Car.Behind02.CarNumber`
- `LalaLaunch.Car.Behind02.ClassColorHex`
- `LalaLaunch.Car.Behind02.Gap.RelativeSec`
- `LalaLaunch.Car.Behind02.IsValid`
- `LalaLaunch.Car.Behind02.PositionInClass`
- `LalaLaunch.Car.Behind03.CarNumber`
- `LalaLaunch.Car.Behind03.ClassColorHex`
- `LalaLaunch.Car.Behind03.Gap.RelativeSec`
- `LalaLaunch.Car.Behind03.IsValid`
- `LalaLaunch.Car.Behind03.PositionInClass`
- `LalaLaunch.Car.Player.ClassColorHex`
- `LalaLaunch.Dash.DarkMode.Active`
- `LalaLaunch.Dash.DarkMode.Mode`
- `LalaLaunch.Dash.DarkMode.ModeText`
- `LalaLaunch.Dash.DarkMode.OpacityPct`
- `LalaLaunch.Fuel.IsPitWindowOpen`
- `LalaLaunch.Fuel.Live.PitLaneLoss_S`
- `LalaLaunch.Fuel.Live.RefuelRate_Lps`
- `LalaLaunch.Fuel.Live.TireChangeTime_S`
- `LalaLaunch.Fuel.Live.TotalStopLoss`
- `LalaLaunch.Fuel.ObserverUnavailable`
- `LalaLaunch.Fuel.Pit.NeedToAdd`
- `LalaLaunch.Fuel.Pit.TankSpaceAvailable`
- `LalaLaunch.Fuel.Pit.WillAdd`
- `LalaLaunch.Fuel.PitStopsRequiredByFuel`
- `LalaLaunch.Fuel.Setup.FuelLevel`
- `LalaLaunch.MsgCxPressed`
- `LalaLaunch.MsgDashShowPitLimiter`
- `LalaLaunch.MsgDashShowVerboseMessaging`
- `LalaLaunch.Pit.Box.LastDeltaSec`
- `LalaLaunch.Pit.Box.RemainingSec`
- `LalaLaunch.Pit.Command.Active`
- `LalaLaunch.Pit.Command.DisplayText`
- `LalaLaunch.Pit.Command.FuelSetMaxToggleState`
- `LalaLaunch.Pit.Command.Severity`
- `LalaLaunch.Pit.Debrief.AgeSec`
- `LalaLaunch.Pit.Debrief.Box.QualityText`
- `LalaLaunch.Pit.Debrief.Box.StationarySec`
- `LalaLaunch.Pit.Debrief.Entry.QualityText`
- `LalaLaunch.Pit.Debrief.Entry.SummaryText`
- `LalaLaunch.Pit.Debrief.StateText`
- `LalaLaunch.Pit.Debrief.Timing.LossDeltaSec`
- `LalaLaunch.Pit.Debrief.Timing.LossSource`
- `LalaLaunch.Pit.Debrief.Valid`
- `LalaLaunch.Pit.EntryAssistActive`
- `LalaLaunch.Pit.FuelControl.Fault`
- `LalaLaunch.Pit.FuelControl.Mode`
- `LalaLaunch.Pit.FuelControl.ModeText`
- `LalaLaunch.Pit.FuelControl.Source`
- `LalaLaunch.Pit.FuelControl.SourceText`
- `LalaLaunch.Pit.LimiterSpeedKph`
- `LalaLaunch.Pit.TyreControl.Fault`
- `LalaLaunch.Pit.TyreControl.Mode`
- `LalaLaunch.Pit.TyreControl.ModeText`
- `LalaLaunch.PitExit.Ahead.GapSec`
- `LalaLaunch.PitExit.Behind.GapSec`
- `LalaLaunch.PitExit.PredictedPositionInClass`
- `LalaLaunch.PitExit.TimeToExitSec`
- `LalaLaunch.PitScreenMode`
- `LalaLaunch.RE.Driving`
- `LalaLaunch.RejoinCurrentPitPhase`
- `LalaLaunch.StrategyDash.AdvancedMode`
- `LalaLaunch.StrategyDash.RequiredStopsPreGreen`
- `PitLimiterOn`
- `PitLimiterSpeed`
- `SessionTypeName`
- `SpeedKmh`

## Binding configurations

### B001

```json
{"Formula":{"Expression":"[LalaLaunch.StrategyDash.AdvancedMode]=False"},"Mode":2}
```

### B002

```json
{"FormatString":"0L","Formula":{"Expression":"if(isnull([LalaLaunch.Fuel.ObserverUnavailable],false),'--',if([Fuel]>0 or (isnull([LalaLaunch.RE.Driving],false) and [Fuel]=0),[Fuel],''+[LalaLaunch.Fuel.Setup.FuelLevel]+'*'))"},"Mode":2}
```

### B003

```json
{"FormatString":"0.0","Formula":{"Expression":"format([LalaLaunch.Fuel.Live.TotalStopLoss], '0 sec')"},"Mode":2}
```

### B004

```json
{"FormatString":"","Formula":{"Expression":"if(isnull([LalaLaunch.Fuel.ObserverUnavailable],false),'--',If([GameRawData.Telemetry.SessionState]>3,\r\nIf([LalaLaunch.Fuel.PitStopsRequiredByFuel]=0,'1 Stint', '' + ([LalaLaunch.Fuel.PitStopsRequiredByFuel]+1) + ' Stints'),\r\nIf([LalaLaunch.StrategyDash.RequiredStopsPreGreen]=0,'1* Stint', '' + ([LalaLaunch.StrategyDash.RequiredStopsPreGreen]+1) + '* Stints')))"},"Mode":2}
```

### B005

```json
{"FormatString":"","Formula":{"Expression":"[SessionTypeName]"},"Mode":2}
```

### B006

```json
{"Formula":{"Expression":"'DT: ' + Format([LalaLaunch.Fuel.Live.PitLaneLoss_S], '0s')"},"Mode":2}
```

### B007

```json
{"Formula":{"Expression":"If([LalaLaunch.Fuel.Pit.WillAdd]<1, 'Gray', 'White')"},"Mode":2}
```

### B008

```json
{"Formula":{"Expression":"'Refuel: ' + If([LalaLaunch.Fuel.Pit.WillAdd]>1, Format([LalaLaunch.Fuel.Pit.WillAdd]/(isnull([LalaLaunch.Fuel.Live.RefuelRate_Lps],2.5)), '0s'), '0s')"},"Mode":2}
```

### B009

```json
{"Formula":{"Expression":"if([LalaLaunch.Fuel.IsPitWindowOpen],'Lime','Red')"},"Mode":2}
```

### B010

```json
{"Formula":{"Expression":"format([LalaLaunch.Fuel.Live.TotalStopLoss], '0s') + ' Loss'"},"Mode":2}
```

### B011

```json
{"Formula":{"Expression":"If([LalaLaunch.Fuel.Live.TireChangeTime_S]<1, 'Gray', 'White')"},"Mode":2}
```

### B012

```json
{"Formula":{"Expression":"'Tyres: ' + If([LalaLaunch.Fuel.Live.TireChangeTime_S]>1, Format([LalaLaunch.Fuel.Live.TireChangeTime_S], '0s'), '0s')"},"Mode":2}
```

### B013

```json
{"Formula":{"Expression":"if(\r\n([LalaLaunch.PitExit.Ahead.GapSec]>0 && [LalaLaunch.PitExit.Ahead.GapSec]<1) ||\r\n([LalaLaunch.PitExit.Behind.GapSec]>0 && [LalaLaunch.PitExit.Behind.GapSec]<1),\r\n'Orange',\r\nif(\r\n([LalaLaunch.PitExit.Ahead.GapSec]>0 && [LalaLaunch.PitExit.Ahead.GapSec]<2) ||\r\n([LalaLaunch.PitExit.Behind.GapSec]>0 && [LalaLaunch.PitExit.Behind.GapSec]<2),\r\n'Yellow',\r\nif(\r\n([LalaLaunch.PitExit.Ahead.GapSec]>0 && [LalaLaunch.PitExit.Ahead.GapSec]<5) ||\r\n([LalaLaunch.PitExit.Behind.GapSec]>0 && [LalaLaunch.PitExit.Behind.GapSec]<5),\r\n'White',\r\n'Lime')))"},"Mode":2}
```

### B014

```json
{"FormatString":"Exit P0","Formula":{"Expression":"[LalaLaunch.PitExit.PredictedPositionInClass]"},"Mode":2}
```

### B015

```json
{"FormatString":"Est Box Time Remaining: 0s","Formula":{"Expression":"if([LalaLaunch.Pit.Box.RemainingSec]<60,format([LalaLaunch.Pit.Box.RemainingSec],'0s'),secondstotimespan([LalaLaunch.Pit.Box.RemainingSec]))\r\n+\r\n' Estimated Box Time Left'"},"Mode":2}
```

### B016

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.Box.RemainingSec]"},"StartColor":"#FFFF0000","EnableMiddleColor":true,"MiddleColor":"#FFFFFFFF","MiddleColorValue":5.0,"EndColor":"#FFFFFFFF","StartColorValue":0.0,"EndColorValue":6.0,"Mode":4}
```

### B017

```json
{"Formula":{"Expression":"[GameRawData.Telemetry.PlayerCarInPitStall]\r\nand\r\n[LalaLaunch.Pit.Box.RemainingSec]>0"},"Mode":2}
```

### B018

```json
{"Formula":{"Expression":"if([GameRawData.Telemetry.PitSvFlags]>0,100,30)"},"Mode":2}
```

### B019

```json
{"Formula":{"Expression":"if([GameRawData.Telemetry.PitSvFlags]>0,'Orange','Gray')"},"Mode":2}
```

### B020

```json
{"Formula":{"Expression":"[GameRawData.Telemetry.PitSvFlags]>0"},"Mode":2}
```

### B021

```json
{"Formula":{"Expression":"if([GameRawData.Telemetry.dpFastRepair]=1,'ON','OFF')"},"Mode":2}
```

### B022

```json
{"Formula":{"Expression":"if([GameRawData.Telemetry.dpFastRepair]=0,'Gray',\r\nIf([GameRawData.Telemetry.FastRepairUsed]>=isnull([DataCorePlugin.GameRawData.Telemetry.FastRepairAvailable],100),'Red','Lime'))"},"Mode":2}
```

### B023

```json
{"Formula":{"Expression":"[DataCorePlugin.GameRawData.Telemetry.FastRepairAvailable]"},"Mode":2}
```

### B024

```json
{"Formula":{"Expression":"if([LalaLaunch.Pit.Command.FuelSetMaxToggleState]=true,'Gray', 'White')"},"Mode":2}
```

### B025

```json
{"Formula":{"Expression":"if([DataCorePlugin.GameRawData.Telemetry.dpFuelFill]=1,100,20)"},"Mode":2}
```

### B026

```json
{"Formula":{"Expression":"if([LalaLaunch.Pit.Command.FuelSetMaxToggleState]=true,'White', 'Gray')"},"Mode":2}
```

### B027

```json
{"Formula":{"Expression":"if([LalaLaunch.Pit.FuelControl.Mode]=0,30,100)"},"Mode":2}
```

### B028

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.FuelControl.SourceText]"},"Mode":2}
```

### B029

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.FuelControl.Source]"},"StartColor":"#FF00FF00","EnableMiddleColor":true,"MiddleColor":"#FF00FFFF","MiddleColorValue":3.0,"EndColor":"#FFFFA500","StartColorValue":2.0,"EndColorValue":4.0,"Mode":4}
```

### B030

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.FuelControl.Fault]"},"StartColor":"#FF808080","EnableMiddleColor":true,"MiddleColor":"#FF808080","MiddleColorValue":1.0,"EndColor":"#FFFF0000","StartColorValue":0.0,"EndColorValue":2.0,"Mode":4}
```

### B031

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.FuelControl.Fault]=2"},"Mode":2}
```

### B032

```json
{"Formula":{"Expression":"if([LalaLaunch.Pit.FuelControl.Mode]=0,false,true)"},"Mode":2}
```

### B033

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.FuelControl.ModeText]"},"Mode":2}
```

### B034

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.FuelControl.Mode]"},"StartColor":"#FF808080","EnableMiddleColor":true,"MiddleColor":"#FF00FFFF","MiddleColorValue":1.0,"EndColor":"#FFFF00FF","StartColorValue":0.0,"EndColorValue":2.0,"Mode":4}
```

### B035

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.FuelControl.Fault]"},"StartColor":"#FF808080","EnableMiddleColor":false,"MiddleColor":"#FF000000","MiddleColorValue":1.0,"EndColor":"#FFFF0000","StartColorValue":0.0,"EndColorValue":1.0,"Mode":4}
```

### B036

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.FuelControl.Fault]=1"},"Mode":2}
```

### B037

```json
{"Formula":{"Expression":"if(\r\n[DataCorePlugin.GameRawData.Telemetry.WeatherDeclaredWet]=[DataCorePlugin.GameRawData.Telemetry.PitSvTireCompound],if(isnull([GameRawData.Telemetry.dpLFTireChange],0)=0, 'Gray', 'Aqua'),'Red')"},"Mode":2}
```

### B038

```json
{"Formula":{"Expression":"if([DataCorePlugin.GameRawData.Telemetry.PitSvTireCompound]= 1,'WET NEXT','DRY NEXT')"},"Mode":2}
```

### B039

```json
{"Formula":{"Expression":"if(\r\n([DataCorePlugin.GameRawData.Telemetry.dpLFTireChange]\r\nand\r\n[DataCorePlugin.GameRawData.Telemetry.dpRFTireChange]\r\nand\r\n[DataCorePlugin.GameRawData.Telemetry.dpRRTireChange]\r\nand\r\n[DataCorePlugin.GameRawData.Telemetry.dpLRTireChange])=1\r\nor \r\nisnull([GameRawData.Telemetry.dpTireChange],0)=1\r\n, '100', '70')"},"Mode":2}
```

### B040

```json
{"Formula":{"Expression":"if(\r\n[DataCorePlugin.GameRawData.Telemetry.WeatherDeclaredWet]=[DataCorePlugin.GameRawData.Telemetry.PitSvTireCompound],'Transparent','Yellow')"},"Mode":2}
```

### B041

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.TyreControl.ModeText]"},"Mode":2}
```

### B042

```json
{"Formula":{"Expression":"if(isnull([LalaLaunch.Pit.TyreControl.Mode],0)=1,'White',\r\nif(isnull([LalaLaunch.Pit.TyreControl.Mode],0)=2,'Aqua',\r\nif(isnull([LalaLaunch.Pit.TyreControl.Mode],0)=3,'Magenta','Gray')\r\n))"},"Mode":2}
```

### B043

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.TyreControl.Fault]"},"StartColor":"#FF808080","EnableMiddleColor":false,"MiddleColor":"#FF000000","MiddleColorValue":1.0,"EndColor":"#FFFF0000","StartColorValue":0.0,"EndColorValue":1.0,"Mode":4}
```

### B044

```json
{"Formula":{"Expression":"if(\r\n[DataCorePlugin.GameRawData.Telemetry.WeatherDeclaredWet]=[DataCorePlugin.GameRawData.Telemetry.PlayerTireCompound],if([DataCorePlugin.GameRawData.Telemetry.PlayerTireCompound]= 1,'Aqua','White'),'Red')"},"Mode":2}
```

### B045

```json
{"Formula":{"Expression":"if([DataCorePlugin.GameRawData.Telemetry.PlayerTireCompound]= 1,'WET NOW','DRY NOW')"},"Mode":2}
```

### B046

```json
{"Formula":{"Expression":"if(\r\n[DataCorePlugin.GameRawData.Telemetry.WeatherDeclaredWet]=[DataCorePlugin.GameRawData.Telemetry.PlayerTireCompound],'Transparent','Yellow')"},"Mode":2}
```

### B047

```json
{"Formula":{"Expression":"if([GameRawData.Telemetry.PitSvFuel]>0,100,40)"},"Mode":2}
```

### B048

```json
{"Formula":{"Expression":"if([GameRawData.Telemetry.PitSvFuel]>[LalaLaunch.Fuel.Pit.WillAdd],'Red',\r\nif(([LalaLaunch.Fuel.Pit.WillAdd]<[LalaLaunch.Fuel.Pit.NeedToAdd]) and ([DataCorePlugin.GameRawData.CurrentSessionInfo._SessionTime]>1),'Red', 'Green'))"},"Mode":2}
```

### B049

```json
{"Formula":{"Expression":"'Space: ' + format([LalaLaunch.Fuel.Pit.TankSpaceAvailable], '0.0') + ', Will Add: ' + format([LalaLaunch.Fuel.Pit.WillAdd], '0.0')"},"Mode":2}
```

### B050

```json
{"FormatString":"+0L","Formula":{"Expression":"[GameRawData.Telemetry.PitSvFuel]"},"Mode":2}
```

### B051

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.Command.DisplayText]"},"Mode":2}
```

### B052

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.Command.Active]"},"Mode":2}
```

### B053

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.Command.Severity]"},"StartColor":"#FF000000","EnableMiddleColor":true,"MiddleColor":"#FFFFFF00","MiddleColorValue":3.0,"EndColor":"#FFFF0000","StartColorValue":2.0,"EndColorValue":4.0,"Mode":4}
```

### B054

```json
{"Formula":{"Expression":"if([LalaLaunch.Pit.Command.Severity]=4, 'Yellow',\r\nif([LalaLaunch.Pit.Command.Severity]=3, 'Red',\r\nif([LalaLaunch.Pit.Command.Severity]=2, 'Cyan','White'\r\n)))"},"Mode":2}
```

### B055

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.Command.Severity]=4"},"Mode":2}
```

### B056

```json
{"Formula":{"Expression":"[LalaLaunch.MsgDashShowVerboseMessaging]\r\nand\r\n[CompletedLaps]>0\r\nand\r\n[GameRawData.Telemetry.IsOnTrackCar]"},"Mode":2}
```

### B057

```json
{"FormatString":"","Formula":{"Expression":"[LalaLaunch.Pit.Debrief.Entry.SummaryText]"},"Mode":2}
```

### B058

```json
{"Formula":{"Expression":"if([LalaLaunch.Pit.Debrief.Entry.QualityText]='GOOD','green',\r\nif([LalaLaunch.Pit.Debrief.Entry.QualityText]='NORMAL','white',\r\nif([LalaLaunch.Pit.Debrief.Entry.QualityText]='POOR','orange',\r\n'black')))"},"Mode":2}
```

### B059

```json
{"Formula":{"Expression":"[LalaLaunch.RejoinCurrentPitPhase]=2\r\nand\r\n!(changed(20000,[LalaLaunch.MsgCxPressed]))"},"Mode":2}
```

### B060

```json
{"Formula":{"Expression":"if([LalaLaunch.Pit.Debrief.Entry.QualityText]='NORMAL','black',\r\n'white')"},"Mode":2}
```

### B061

```json
{"FormatString":"","Formula":{"Expression":"'PIT SERVICE ' + isnull([LalaLaunch.Pit.Debrief.Box.QualityText],'UNKNOWN') +\r\n' (Δ ' +\r\nif([LalaLaunch.Pit.Box.LastDeltaSec]<>0,\r\n    if(([LalaLaunch.Pit.Box.LastDeltaSec]*-1)>=0,'+','') +\r\n    format([LalaLaunch.Pit.Box.LastDeltaSec]*-1,'0.0') + 's',\r\n    'PENDING'\r\n) +\r\n')'"},"Mode":2}
```

### B062

```json
{"Formula":{"Expression":"if(([LalaLaunch.Pit.Box.LastDeltaSec]*-1)<-0.5,'limegreen',\r\nif(([LalaLaunch.Pit.Box.LastDeltaSec]*-1)>1.0,'red',\r\n'white'))"},"Mode":2}
```

### B063

```json
{"Formula":{"Expression":"(\r\n    ([LalaLaunch.RejoinCurrentPitPhase]=4)\r\n    or\r\n    ([LalaLaunch.RejoinCurrentPitPhase]=5)\r\n)\r\n  and\r\n  [LalaLaunch.Pit.Debrief.Box.StationarySec]>0\r\n  and\r\n  !(changed(20000,[LalaLaunch.MsgCxPressed]))"},"Mode":2}
```

### B064

```json
{"Formula":{"Expression":"if(([LalaLaunch.Pit.Box.LastDeltaSec]*-1)<-0.5,'black',\r\nif(([LalaLaunch.Pit.Box.LastDeltaSec]*-1)>1.0,'white',\r\n'black'))"},"Mode":2}
```

### B065

```json
{"FormatString":"","Formula":{"Expression":"'PIT STRATEGY Δ ' +\r\nif([LalaLaunch.Pit.Debrief.Timing.LossSource]='unavailable',\r\n    'PENDING',\r\n    if([LalaLaunch.Pit.Debrief.Timing.LossDeltaSec]>=0,'+','') +\r\n    format([LalaLaunch.Pit.Debrief.Timing.LossDeltaSec],'0.0') + 's'\r\n)"},"Mode":2}
```

### B066

```json
{"Formula":{"Expression":"if([LalaLaunch.Pit.Debrief.Timing.LossSource]='unavailable','black',\r\nif([LalaLaunch.Pit.Debrief.Timing.LossDeltaSec]<=-3,'green',\r\nif([LalaLaunch.Pit.Debrief.Timing.LossDeltaSec]<=3,'white',\r\nif([LalaLaunch.Pit.Debrief.Timing.LossDeltaSec]<=10,'orange',\r\n'red'))))"},"Mode":2}
```

### B067

```json
{"Formula":{"Expression":"[LalaLaunch.Pit.Debrief.Valid] = true\r\nand\r\n[LalaLaunch.Pit.Debrief.StateText]='FINAL'\r\nand\r\n[LalaLaunch.Pit.Debrief.AgeSec]>0\r\nand\r\n[LalaLaunch.Pit.Debrief.AgeSec]<30\r\nand\r\n!(changed(30000,[LalaLaunch.MsgCxPressed]))\r\nand\r\n[CompletedLaps]>0"},"Mode":2}
```

### B068

```json
{"Formula":{"Expression":"if([LalaLaunch.Pit.Debrief.Timing.LossSource]='unavailable','white',\r\nif([LalaLaunch.Pit.Debrief.Timing.LossDeltaSec]<=3 and [LalaLaunch.Pit.Debrief.Timing.LossDeltaSec]>-3,'black',\r\n'white'))"},"Mode":2}
```

### B069

```json
{"Formula":{"Expression":"[IsInPitLane]=1\r\n\r\nand\r\n\r\n[SpeedKmh]>20\r\n\r\n\r\nand\r\n\r\n[DataCorePlugin.GameData.PitLimiterOn]=0\r\n\r\nand\r\n\r\n[LalaLaunch.MsgDashShowPitLimiter]"},"Mode":2}
```

### B070

```json
{"Formula":{"Expression":"([IsInPitLane]or[PitLimiterOn]or[LalaLaunch.Pit.EntryAssistActive])\r\nand\r\n(([SpeedKmh]-1)>[LalaLaunch.Pit.LimiterSpeedKph])\r\nand\r\n[LalaLaunch.MsgDashShowPitLimiter]"},"Mode":2}
```

### B071

```json
{"Formula":{"Expression":"If([IsInPitLane], 'Red','Orange')"},"Mode":2}
```

### B072

```json
{"Formula":{"Expression":"If([IsInPitLane], 'White','Blue')"},"Mode":2}
```

### B073

```json
{"Formula":{"Expression":"'>> ' + round([PitLimiterSpeed], 0)"},"Mode":2}
```

### B074

```json
{"Formula":{"Expression":"round([DataCorePlugin.GameData.SpeedLocal], 0)"},"Mode":2}
```

### B075

```json
{"Formula":{"Expression":"[PitLimiterOn]\r\nand\r\n[DataCorePlugin.GameRawData.Telemetry.LapDistPct]>[DataCorePlugin.GameRawData.SessionData.DriverInfo.DriverPitTrkPct]\r\nand\r\n[DataCorePlugin.GameRawData.Telemetry.LapDistPct]<([DataCorePlugin.GameRawData.SessionData.DriverInfo.DriverPitTrkPct]+0.2)\r\nand\r\n[IsInPitLane]=0\r\nand\r\n[LalaLaunch.MsgDashShowPitLimiter]"},"Mode":2}
```

### B076

```json
{"Formula":{"Expression":"changed(2000,[LalaLaunch.Dash.DarkMode.Mode])"},"Mode":2}
```

### B077

```json
{"Formula":{"Expression":"'Dark Mode: '\r\n+\r\n[LalaLaunch.Dash.DarkMode.ModeText]"},"Mode":2}
```

### B078

```json
{"Formula":{"Expression":"[LalaLaunch.Dash.DarkMode.OpacityPct]"},"Mode":2}
```

### B079

```json
{"Formula":{"Expression":"[LalaLaunch.Dash.DarkMode.Active]"},"Mode":2}
```

### B080

```json
{"Formula":{"Expression":"if([LalaLaunch.PitScreenMode]='auto','Magenta','Cyan')"},"Mode":2}
```

### B081

```json
{"Formula":{"Expression":"!(isnull([DataCorePlugin.GameData.SessionTypeName],'')='Lone Qualify')"},"Mode":2}
```

### B082

```json
{"Formula":{"Expression":"!(([LalaLaunch.Car.Behind01.IsValid] and (isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)<-0.1) and if([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)>-30),(isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)>-6))) or ([LalaLaunch.Car.Behind02.IsValid] and (isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)<-0.1) and if([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)>-30),(isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)>-6))) or ([LalaLaunch.Car.Behind03.IsValid] and (isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)<-0.1) and if([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)>-30),(isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)>-6))))"},"Mode":2}
```

### B083

```json
{"Formula":{"Expression":"if([GameRawData.Telemetry.PlayerCarInPitStall], '25s', '5s')"},"Mode":2}
```

### B084

```json
{"Formula":{"Expression":"if([GameRawData.Telemetry.PlayerCarInPitStall], '20s', '4s')"},"Mode":2}
```

### B085

```json
{"Formula":{"Expression":"if([GameRawData.Telemetry.PlayerCarInPitStall], '15s', '3s')"},"Mode":2}
```

### B086

```json
{"Formula":{"Expression":"if([GameRawData.Telemetry.PlayerCarInPitStall], '10s', '2s')"},"Mode":2}
```

### B087

```json
{"Formula":{"Expression":"if([GameRawData.Telemetry.PlayerCarInPitStall], '5s', '1s')"},"Mode":2}
```

### B088

```json
{"Formula":{"Expression":"60\r\n+\r\n\r\nif([GameRawData.Telemetry.PlayerCarInPitStall],([LalaLaunch.PitExit.TimeToExitSec]*16),\r\n([LalaLaunch.PitExit.TimeToExitSec]*80))"},"Mode":2}
```

### B089

```json
{"Formula":{"Expression":"[LalaLaunch.RejoinCurrentPitPhase]>1"},"Mode":2}
```

### B090

```json
{"Formula":{"Expression":"If([LalaLaunch.Car.Behind03.ClassColorHex]=[LalaLaunch.Car.Player.ClassColorHex], 'Yellow', 'Silver')"},"Mode":2}
```

### B091

```json
{"FormatString":"","Formula":{"Expression":"if([LalaLaunch.Car.Behind03.IsValid],if(isnull([LalaLaunch.Car.Behind03.PositionInClass],0)=0,'#'+isnull([LalaLaunch.Car.Behind03.CarNumber],'--'),'P'+isnull([LalaLaunch.Car.Behind03.PositionInClass],0)),'--')"},"Mode":2}
```

### B092

```json
{"Formula":{"Expression":"if([LalaLaunch.Car.Behind03.IsValid],\n40\n+\nif([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)*-16),\n(isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)*-80)),\n9999)"},"Mode":2}
```

### B093

```json
{"Formula":{"Expression":"If([LalaLaunch.Car.Behind03.IsValid],If(isnull([LalaLaunch.Car.Behind03.ClassColorHex],'_behind')=isnull([LalaLaunch.Car.Player.ClassColorHex],'_player'), 'Red', 'DimGray'),'Black')"},"Mode":2}
```

### B094

```json
{"Formula":{"Expression":"If([LalaLaunch.Car.Behind03.IsValid],If(isnull([LalaLaunch.Car.Behind03.ClassColorHex],'_behind')=isnull([LalaLaunch.Car.Player.ClassColorHex],'_player'), 'Yellow', 'Silver'),'Black')"},"Mode":2}
```

### B095

```json
{"Formula":{"Expression":"([LalaLaunch.Car.Behind03.IsValid] and (isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)<-0.1) and if([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)>-30),(isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)>-6)))"},"Mode":2}
```

### B096

```json
{"Formula":{"Expression":"If([LalaLaunch.Car.Behind02.ClassColorHex]=[LalaLaunch.Car.Player.ClassColorHex], 'Yellow', 'Silver')"},"Mode":2}
```

### B097

```json
{"FormatString":"","Formula":{"Expression":"if([LalaLaunch.Car.Behind02.IsValid],if(isnull([LalaLaunch.Car.Behind02.PositionInClass],0)=0,'#'+isnull([LalaLaunch.Car.Behind02.CarNumber],'--'),'P'+isnull([LalaLaunch.Car.Behind02.PositionInClass],0)),'--')"},"Mode":2}
```

### B098

```json
{"Formula":{"Expression":"if([LalaLaunch.Car.Behind02.IsValid],\n40\n+\nif([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)*-16),\n(isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)*-80)),\n9999)"},"Mode":2}
```

### B099

```json
{"Formula":{"Expression":"If([LalaLaunch.Car.Behind02.IsValid],If(isnull([LalaLaunch.Car.Behind02.ClassColorHex],'_behind')=isnull([LalaLaunch.Car.Player.ClassColorHex],'_player'), 'Red', 'DimGray'),'Black')"},"Mode":2}
```

### B100

```json
{"Formula":{"Expression":"If([LalaLaunch.Car.Behind02.IsValid],If(isnull([LalaLaunch.Car.Behind02.ClassColorHex],'_behind')=isnull([LalaLaunch.Car.Player.ClassColorHex],'_player'), 'Yellow', 'Silver'),'Black')"},"Mode":2}
```

### B101

```json
{"Formula":{"Expression":"([LalaLaunch.Car.Behind02.IsValid] and (isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)<-0.1) and if([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)>-30),(isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)>-6)))"},"Mode":2}
```

### B102

```json
{"Formula":{"Expression":"If([LalaLaunch.Car.Behind01.ClassColorHex]=[LalaLaunch.Car.Player.ClassColorHex], 'Yellow', 'Silver')"},"Mode":2}
```

### B103

```json
{"FormatString":"","Formula":{"Expression":"if([LalaLaunch.Car.Behind01.IsValid],if(isnull([LalaLaunch.Car.Behind01.PositionInClass],0)=0,'#'+isnull([LalaLaunch.Car.Behind01.CarNumber],'--'),'P'+isnull([LalaLaunch.Car.Behind01.PositionInClass],0)),'--')"},"Mode":2}
```

### B104

```json
{"Formula":{"Expression":"if([LalaLaunch.Car.Behind01.IsValid],\n40\n+\nif([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)*-16),\n(isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)*-80)),\n9999)"},"Mode":2}
```

### B105

```json
{"Formula":{"Expression":"If([LalaLaunch.Car.Behind01.IsValid],If(isnull([LalaLaunch.Car.Behind01.ClassColorHex],'_behind')=isnull([LalaLaunch.Car.Player.ClassColorHex],'_player'), 'Red', 'DimGray'),'Black')"},"Mode":2}
```

### B106

```json
{"Formula":{"Expression":"If([LalaLaunch.Car.Behind01.IsValid],If(isnull([LalaLaunch.Car.Behind01.ClassColorHex],'_behind')=isnull([LalaLaunch.Car.Player.ClassColorHex],'_player'), 'Yellow', 'Silver'),'Black')"},"Mode":2}
```

### B107

```json
{"Formula":{"Expression":"([LalaLaunch.Car.Behind01.IsValid] and (isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)<-0.1) and if([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)>-30),(isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)>-6)))"},"Mode":2}
```

### B108

```json
{"Formula":{"Expression":"if(([LalaLaunch.Car.Behind01.IsValid] and (isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)<-0.1) and if([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)>-30),(isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)>-6))),isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)*-1,if(([LalaLaunch.Car.Behind02.IsValid] and (isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)<-0.1) and if([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)>-30),(isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)>-6))),isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)*-1,if(([LalaLaunch.Car.Behind03.IsValid] and (isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)<-0.1) and if([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)>-30),(isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)>-6))),isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)*-1,6)))"},"StartColor":"#FFFFFF00","EnableMiddleColor":false,"MiddleColor":"#FF000000","MiddleColorValue":2.1,"EndColor":"#FF000000","StartColorValue":2.0,"EndColorValue":2.1,"Mode":4}
```

### B109

```json
{"Formula":{"Expression":"(([LalaLaunch.Car.Behind01.IsValid] and (isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)<-0.1) and if([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)>-30),(isnull([LalaLaunch.Car.Behind01.Gap.RelativeSec],0)>-6))) or ([LalaLaunch.Car.Behind02.IsValid] and (isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)<-0.1) and if([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)>-30),(isnull([LalaLaunch.Car.Behind02.Gap.RelativeSec],0)>-6))) or ([LalaLaunch.Car.Behind03.IsValid] and (isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)<-0.1) and if([GameRawData.Telemetry.PlayerCarInPitStall],(isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)>-30),(isnull([LalaLaunch.Car.Behind03.Gap.RelativeSec],0)>-6))))"},"Mode":2}
```
