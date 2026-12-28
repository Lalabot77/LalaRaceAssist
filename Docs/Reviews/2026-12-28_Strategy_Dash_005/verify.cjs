// Run only on the pinned review archives via verify.py. No dispatch or host.
const assert = require('node:assert/strict')
const pages = JSON.parse(require('node:fs').readFileSync(0, 'utf8'))
const samples = require('../2026-12-25_Strategy_Dash_003C/examples.json')
function flatten(items) {
  return items.flatMap(i => [i, ...flatten(i.Childrens || [])])
}
const all = Object.values(pages).flatMap(s => flatten(s.Items))
const expressions = new Map()
function evaluate(binding, input) {
  const source = binding.Formula.Expression
  if (!expressions.has(source)) expressions.set(source, new Function('$prop', source))
  return expressions.get(source)(key => input[key.replace(/^LalaLaunch\./, '')])
}
for (const i of all) {
  for (const [key, b] of Object.entries(i.Bindings || {})) {
    if (b.Formula?.Interpreter !== 1) continue
    for (const frame of [{}, samples.Request, samples.Garage, samples.Observer]) {
      const result = evaluate(b, frame)
      if (key === 'Text') assert(!/undefined|null|NaN|Infinity/.test(result), i.Name)
      if (['Visible','IsEnabled'].includes(key)) assert.equal(typeof result, 'boolean')
      if (key === 'FontSize') assert(Number.isFinite(result) && result >= 11)
    }
  }
}
function check(item, data, expected, key='Text') {
  const binding = all.find(i => i.Name === item).Bindings[key]
  assert.equal(evaluate(binding, data), expected, item)
}
for (let j=1; j<=10; j++) {
  const nn=String(j).padStart(2,'0'), slot='Slot'+nn, k='Pit.CustomMessage'+nn
  for (const [name, flag, expected] of [
    [undefined,true,false],['Test',undefined,false],['',true,false],['  ',true,false],
    ['Test',false,false],['Test','false',false],[null,true,false],[1,true,false],
    [' Test ',true,true],['W'.repeat(80),true,true]
  ]) {
    const data = {[k+'.Name']:name, [k+'.Configured']:flag}
    check(slot+'.Tap',data,expected,'IsEnabled')
    check(slot+'.Label',data,!expected?'UNAVAILABLE':name.length>50?'W'.repeat(19)+'…':'Test')
    check(slot+'.Face',data,expected?'#FF173B50':'#FF14222A','BackgroundColor')
  }
}
for (const [v,label] of [[0,'OFF'],[1,'REDUCED'],[2,'SPARSE'],[3,'--'],[null,'--']])
  check('Declutter.State',{DeclutterMode:v},label)
for (const v of [true,false,undefined,null,0,1,'true','false','On','Off']) {
  const data = {'ShiftAssist.Enabled':v,'ShiftAssist.State':v===true?'Off':'On'}
  check('Assist.State',data,v===true?'ON':v===false?'OFF':'UNAVAILABLE')
  check('Assist.Select.Tap',data,typeof v==='boolean','IsEnabled')
  check('Assist.State',data,typeof v==='boolean'?65:49,'FontSize')
}
for (const v of [0,100,-1,101,null])
  check('Brightness',{'Dash.DarkMode.BrightnessPct':v},v===0||v===100?v+'%':'--')
for (const [v,label] of [[0,'OFF'],[1,'MANUAL'],[2,'AUTO'],[null,'--']])
  check('Mode.Label',{'Dash.DarkMode.Mode':v},label)
check('League.State',{},'--')
check('League.Roster',{'LeagueClass.ConfigStatusText':'CSV read error: example'},'CSV read error')
check('Conditions.Rain',{GameRunning:true,'DataCorePlugin.GameRawData.Telemetry.Precipitation':0},'0%')
check('Weather.Air',{GameRunning:false,'DataCorePlugin.GameRawData.Telemetry.AirTemp':21},'--')
check('Car.Setup',{GameRunning:true,'GameRawData.SessionData.DriverInfo.DriverSetupName':'folder/test'},'test')
check('Car.Actual',samples.Empty,'0.0 L')
check('Car.Actual',samples.Garage,'--')
check('Car.Fuel',samples.Request,'--')
check('Car.Fuel',samples.Garage,samples.Garage['Fuel.Setup.FuelLevel'].toFixed(1)+' L')
for (const d of [samples.Offline,samples.Observer,samples.Result,{}]) {
  check('Car.Actual',d,'--')
  check('Reserve.Remove.Tap',d,false,'IsEnabled')
}
check('Reserve.Add.Tap',samples.Request,true,'IsEnabled')
console.log(expressions.size,'utility and reserve JS expressions, 100 slot scenarios and state checks passed')
