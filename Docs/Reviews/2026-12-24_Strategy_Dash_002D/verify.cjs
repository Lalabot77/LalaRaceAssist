// Exercise the actual native visibility functions and field expressions with no SimHub process.
const assert = require("node:assert/strict")
const docs = JSON.parse(require("node:fs").readFileSync(0, "utf8"))
const main = docs.find(d => d.Metadata.Title === "Lala-Strategy Dash DEV")
const expr = (i, key="Text") => i.Bindings[key].Formula.Expression
const compile = f => new Function("$prop", f)
const read = data => id => data[id.replace(/^LalaLaunch\./, "")]
const layers = main.Screens[0].Items.slice(0,-2)
const filters = layers.map(l => [l.Name, compile(expr(l,"Visible"))])
const states = [
  [100,10,"PracticeGarage"],[200,310,"Practice"],[300,10,"QualGarage"],
  [310,320,"Solo"],[320,330,"Open"],[310,400,"QualOut"],[320,400,"OpenOut"],
  [200,400,"OutLap"],[400,100,"PreRace"],[420,10,"PreRace"],[410,110,"Gridding"],
  [410,120,"Gridding"],[410,200,"Formation"],[400,300,"Unclassified"],
  [410,300,"NoStop"],[420,300,"Single"],[430,300,"Multi"],[410,850,"Final"],
  [200,700,"Entry"],[310,710,"Lane"],[420,715,"Approach"],[410,720,"Service"],
  [430,725,"Departure"],[320,730,"Exit"],[400,800,"Finish"],[410,900,"Finish"],
  [200,900,"SessionEnd"],[320,20,"Observer"],[0,0,"Unavailable"],
  [410,850,"Service",{"Pit.Box.Active":true}],[420,850,"Entry",{RejoinCurrentPitPhase:1}],
  [420,850,"Exit",{RejoinCurrentPitPhase:5}],[420,850,"Lane",{"DataCorePlugin.GameRawData.Telemetry.OnPitRoad":true}],
  [430,720,"Finish",{"RaceFinish.PlayerSnapshotActive":true}],
  [410,300,"Final",{"Race.LastLapLikely":true}],[420,300,"Final",{"Race.EndPhase":2}],
  [410,720,"Observer",{"Fuel.ObserverUnavailable":true}],
  [410,300,"Unavailable",{"Fuel.ObserverUnavailable":null}],
  [0,300,"Unavailable"],[300,330,"Unavailable"],[320,320,"Unavailable"],[200,110,"Unavailable"]
]
let count = 0
function select(s, a, extra) {
  count++
  const p = read({GameRunning:true, SessionType:s, ActivityPhase:a, "Fuel.ObserverUnavailable":false, ...extra})
  return filters.filter(([,f]) => f(p)).map(([name]) => name)
}
for (const [s,a,name,extra] of states)
  assert.deepEqual(select(s,a,extra),[name],JSON.stringify([s,a,name]))
for (const s of [0,100,200,300,310,320,400,410,420,430,999]) {
  for (const a of [0,10,20,100,110,120,200,300,310,320,330,400,700,710,715,720,725,730,800,850,900,999]) {
    assert.equal(select(s,a,{}).length,1)
    assert.deepEqual(select(s,a,{"Fuel.ObserverUnavailable":true}),["Observer"])
    assert.deepEqual(select(s,a,{GameRunning:false}),[])
  }
}
function* flatten(list) {
  for (const x of list) {
    yield x
    if (x.Childrens) yield* flatten(x.Childrens)
  }
}
let scripts = 0
for (const s of main.Screens.slice(0,2)) {
  for (const item of flatten(s.Items)) {
    for (const [key,b] of Object.entries(item.Bindings||{})) {
      if (b.Formula.Interpreter !== 1) continue
      const f = compile(b.Formula.Expression)
      scripts++
      for (const mock of [null,undefined,0]) {
        const value = f(() => mock)
        assert(!/NaN|undefined|Infinity|null/.test(String(value)),item.Name)
        if (key === "Visible") assert.equal(typeof value,"boolean")
      }
    }
  }
}
const texts = [...flatten(main.Screens[1].Items)].filter(t => t.Bindings?.Text)
let fields = 0
function check(fragment, input, result) {
  const candidate = texts.find(t => expr(t).includes(fragment) && !expr(t).includes("function(){"))
  assert(candidate,fragment)
  assert.equal(compile(expr(candidate))(read(input)),result,fragment)
  fields++
}
check("Telemetry.LapLastLapTime",{"DataCorePlugin.GameRawData.Telemetry.LapLastLapTime":59.9999},"1:00.000")
check("Telemetry.LapLastLapTime",{"DataCorePlugin.GameRawData.Telemetry.LapLastLapTime":-1},"--")
check("Fuel.PitWindowLabel",{"Fuel.PitWindowState":4,"Fuel.PitWindowLabel":"SET FUEL!","Fuel.PitWindow.SelectedOpeningLap":0},"SET FUEL!")
check("Fuel.PitWindow.SelectedOpeningLap",{"Fuel.PitWindow.SelectedOpeningLap":0,"Fuel.PitWindow.SelectedClosingLap":5},"--")
check("Fuel.PitWindow.SelectedOpeningLap",{"Fuel.PitWindow.SelectedOpeningLap":10,"Fuel.PitWindow.SelectedClosingLap":16},"L10.0 – 16.0")
check("RaceFinish.PlayerFuelLeft",{"RaceFinish.PlayerFuelLeft":0},"--")
check("RaceFinish.PlayerFuelLeft",{"RaceFinish.PlayerSnapshotActive":true,"RaceFinish.PlayerFuelLeft":0},"0.0 L")
check("Fuel.Pit.WillAddRemaining",{"Fuel.Pit.WillAddRemaining":0},"--")
check("Fuel.Pit.WillAddRemaining",{"Pit.Box.Active":true,"DataCorePlugin.GameRawData.Telemetry.dpFuelFill":true,"Fuel.Pit.Box.WillAddLatched":15,"Fuel.Pit.WillAddRemaining":0},"0.0 L")
check("Car.Behind01P.Gap.Sec",{"Car.Valid":true,"Car.Behind01.IsValid":true,"Car.Behind01P.Gap.Sec":4},"--")
check("Car.Behind01P.Gap.Sec",{"Car.Valid":true,"Car.Behind01.IsValid":true,"Car.Behind01P.Gap.Sec":-1.8},"1.80 s")

// Read actual native formulas by layer and component. Never read a simulator or write an action.
function expect(phase, part, input, expected, key="Text", mode=1) {
  const layer = main.Screens[mode].Items.find(t=>t.Name===phase)
  const item = [...flatten(layer.Childrens)].find(t=>t.Name.endsWith(part))
  assert(item?.Bindings?.[key],phase+" "+part)
  assert.equal(compile(expr(item,key))(read(input)),expected,phase+" "+part)
  fields++
}
const raw = "DataCorePlugin.GameRawData.Telemetry."
const session = "DataCorePlugin.GameRawData.CurrentSessionInfo."
const clock = {[session+"IsLimitedTime"]:true,[session+"IsLimitedSessionLaps"]:false}
const byLap = {[session+"IsLimitedTime"]:false,[session+"IsLimitedSessionLaps"]:true}
const distance = "DataCorePlugin.GameData.LapsRemaining"
for (const [input,caption,value] of [
  [{}, "SESSION","--"],
  [{...clock,[session+"IsLimitedSessionLaps"]:true,[distance]:1,[raw+"SessionTimeRemain"]:55},"1 LAP LEFT","00:55"],
  [{...clock,[raw+"SessionTimeRemain"]:0},"TIME LEFT","00:00"],
  [{...clock,[raw+"SessionTimeRemain"]:59.1},"TIME LEFT","01:00"],
  [{...clock,[raw+"SessionTimeRemain"]:90061},"TIME LEFT","25:01:01"],
  [{...clock,[raw+"SessionTimeRemain"]:-1},"TIME LEFT","--:--"],
  [{...clock,[raw+"SessionTimeRemain"]:604800},"TIME LEFT","--:--"],
  [{...byLap,[distance]:0,[raw+"SessionTimeRemain"]:1500},"LAPS LEFT","0"],
  [{...byLap,[distance]:7},"LAPS LEFT","7"],
  [{...byLap,[distance]:32767},"LAPS LEFT","--"],
  [{...byLap,[distance]:2.3},"LAPS LEFT","--"],
  [{...clock,[session+"IsLimitedSessionLaps"]:true,[distance]:2,[raw+"SessionTimeRemain"]:61},"2 LAPS LEFT","01:01"]
]) {
  for (const mode of [0,1]) {
    expect("OpenOut","Session.Limit",input,caption,"Text",mode)
    expect("OpenOut","Session.Left",input,value,"Text",mode)
  }
}
const lapData = {"ClassBest.Valid":true,"ClassBest.CarIdx":0,"ClassBest.BestLapTimeSec":92.85,
  [raw+"LapBestLapTime"]:93.6,[raw+"LapLastLapTime"]:94.005,"ClassBest.GapToPlayerSec":9.1}
expect("Solo","ClassPole.Value",lapData,"1:32.850")
expect("Open","BestVsPole.Value",lapData,"+0.750 s")
expect("QualGarage","LastVsPole.Value",lapData,"+1.155 s")
expect("Solo","BestVsPole.Value",{...lapData,[raw+"LapBestLapTime"]:92.85},"0.000 s")
expect("Open","BestVsPole.Value",{...lapData,[raw+"LapBestLapTime"]:92.75},"-0.100 s")
for (const bad of [{"ClassBest.Valid":false},{"ClassBest.CarIdx":-1},{"ClassBest.BestLapTimeSec":0}]) {
  expect("Open","ClassPole.Value",{...lapData,...bad},"--")
  expect("Solo","BestVsPole.Value",{...lapData,...bad},"--")
}
const rank = {"Car.Valid":true,"Car.Player.CarIdx":0,"Car.Player.PositionInClass":6,[raw+"PlayerCarPosition"]:3}
expect("Solo","LiveClass.Value",rank,"P6")
expect("Solo","LiveClass.Value",{...rank,"Car.Player.PositionInClass":0},"--")
expect("Solo","LiveClass.Value",{...rank,"Car.Valid":false},"--")
expect("Solo","LiveClass.Note",{"LeagueClass.Enabled":true,"LeagueClass.Player.Valid":true},"LEAGUE CLASS")
expect("Solo","LiveClass.Note",{"LeagueClass.Enabled":false},"NATIVE CLASS")
expect("OpenOut","TrackUsage.Value",{[session+"SessionTrackRubberState"]:"Moderately low usage"},"MODERATELY LOW")
expect("OpenOut","TrackUsage.Value",{[session+"SessionTrackRubberState"]:"Unknown"},"--")
expect("OutLap","NextStint.Note",{SessionType:200},"PROFILE LAP")
expect("OutLap","NextStint.Note",{SessionType:420,[raw+"dpFuelFill"]:false},"MFD OFF")
const plan = {SessionType:430,"Fuel.Refuel.Valid":true,"Fuel.Delta.AfterStop.Selected":-58.7,
  [raw+"dpFuelFill"]:true,[raw+"PitSvFuel"]:60,"Fuel.Refuel.NextText":"REFUEL 62L"}
expect("Multi","MarginAfterRequest.Value",plan,"-58.7 L")
expect("Multi","MarginAfterRequest.Note",plan,"MORE FUEL NEEDED")
expect("Multi","MarginAfterRequest.Value",plan,"#FFFFC247","TextColor")
expect("Multi","MarginAfterRequest.Value",{...plan,"Fuel.Refuel.Valid":false},"--")
expect("Multi","MarginAfterRequest.Value",{...plan,[raw+"dpFuelFill"]:null},"--")
expect("Multi","NextFill·Calc.Note",plan,"MFD +60.0 L")
expect("Multi","NextFill·Calc.Value",plan,"REFUEL 62L")
expect("Single","MarginAfterRequest.Value",{...plan,SessionType:420},"#FFFF4545","TextColor")
expect("NoStop","MarginNow.Value",{"Fuel.Live.IsFuelReady":true,"Fuel.LiveLapsRemainingInRace_Stable":2,
  [raw+"FuelLevel"]:2.5,"Fuel.Delta.LitresCurrent":-2},"-2.0 L")
expect("Multi","PitWindow.Value",{"Fuel.PitWindowState":8},"#FFFF4545","TextColor")
const tyre = {[raw+"dpLFTireChange"]:1,[raw+"dpRFTireChange"]:0,[raw+"dpLRTireChange"]:true,[raw+"dpRRTireChange"]:false}
expect("Service","Tyres·Mfd.Value",tyre,"LF LR")
expect("Service","Tyres·Mfd.Value",{...tyre,[raw+"dpLFTireChange"]:null},"--")
expect("Service","FastRepair·Mfd.Value",{[raw+"dpFastRepair"]:false},"OFF")
expect("Service","FastRepair·Mfd.Value",{},"--")
expect("Service","ServiceLeft.Value",{"Pit.Box.Active":true,"Pit.Box.RemainingSec":0,"Pit.Box.TargetSec":12},"0.0 s")
expect("Service","ServiceLeft.Value",{"Pit.Box.Active":false,"Pit.Box.RemainingSec":5},"--")
for (const [input,result] of [[0,"0.0 L"],[null,"--"],[NaN,"--"],[32,"32.0 L"]]) {
  expect("Departure","Delivered.Value",{"Pit.Debrief.StateText":"COLLECTING","Pit.Debrief.Service.FuelAddedLitres":input},result)
}
expect("Departure","Delivered.Value",{"Pit.Debrief.StateText":"EMPTY","Pit.Debrief.Service.FuelAddedLitres":30},"--")
expect("Entry","ExitClassEst.Value",{"PitExit.Valid":true,SessionType:420,"PitExit.PredictedPositionInClass":6},"P6")
expect("Lane","ExitClassEst.Value",{"PitExit.Valid":true,SessionType:310,"PitExit.PredictedPositionInClass":6},"--")
expect("Exit","EstBehind.Value",{"PitExit.Valid":true,SessionType:420,"PitExit.Behind.GapSec":2},"--")
console.log(count,"phase cases,",scripts,"home JS bindings x 3 missing/zero inputs,",fields,"field cases")
