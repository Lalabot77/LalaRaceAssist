// Offline trusted DEV expressions. Never invokes a SimHub action.
const fs = require('node:fs')
const assert = require('node:assert/strict')
const examples = require('./examples.json')
const [details, preview, gauge] = JSON.parse(fs.readFileSync(0, 'utf8'))
const pages = Object.fromEntries(details.map(s => [s.Name, s.Items]))
const fuel = pages['Shared Fuel detail']
const burn = pages['Shared Burn Analysis']
const cache = new Map()
const telemetry = 'DataCorePlugin.GameRawData.Telemetry.'
const val = (a, key, data) => {
  const formula = a.Bindings?.[key]?.Formula
  if (!formula || formula.Interpreter !== 1) return a[key]
  const js = formula.Expression
  if (!cache.has(js)) cache.set(js, new Function('$prop', js))
  return cache.get(js)(name => data[name.replace(/^LalaLaunch\./, '')])
}
function flat(items, data, all=false) {
  return items.flatMap(a => {
    if (!all && !val(a,'Visible',data)) return []
    return a.Childrens ? flat(a.Childrens,data,all) : [a]
  })
}
function fields(items, data) {
  return Object.fromEntries(flat(items,data).filter(a=>a.IsTextItem).map(a=>[a.Name,val(a,'Text',data)]))
}
function commands(page,data) {
  return flat(pages[page],data).filter(a=>a.TriggerAction && val(a,'IsEnabled',data)).map(a=>a.TriggerAction.slice(11))
}
const home = examples.Request
const patch = obj => ({...home,...obj})
const active = ['Pit.FuelControl.CycleData','Pit.FuelControl.SetPush','Pit.FuelControl.SetNorm',
  'Pit.FuelControl.SetSave','Pit.ToggleFuel','Pit.FuelControl.ModeCycle','Pit.FuelControl.SourceCycle',
  'Pit.FuelRemove1','Pit.FuelAdd1','Pit.FuelSetMax','Pit.FuelSetZero']
for (const mode of ['Basic','Advanced']) {
  const page=mode+' fuel'
  assert.deepEqual(commands(page,home),active)
  assert.deepEqual(commands(mode+' burn',home),['CurrentStint','SessionAverage','Averages','MaxObserved','MinObserved'].map(k=>'BurnAnalysisReset'+k))
  assert.deepEqual(commands(page,examples.Exit),active.filter(a=>!a.includes('.Set')&&!a.endsWith('SourceCycle')))
  for(const v of [examples.Offline,examples.Observer,examples.Garage,examples.Result,{},patch({'RE.Valid':false}),
    patch({'DataCorePlugin.GameData.ReplayMode':true}),patch({[telemetry+'IsReplayPlaying']:1}),patch({'Fuel.ObserverUnavailable':null})]) {
    assert.deepEqual(commands(page,v),[])
    assert.deepEqual(commands(mode+' burn',v),[])
  }
}
for (const [k,v] of Object.entries(examples)) {
  for (const [prefix,items] of [['Detail ',fuel],['Analysis ',burn]]) {
    const fixed=preview.find(p=>p.Name===prefix+k).Items
    const rendered=fields(items,v)
    for(const [key,t] of Object.entries(rendered)) {
      if(key!=='Header.Build')assert.equal(t,fixed.find(a=>a.Name===key)?.Text,k+' '+key)
      assert(!/NaN|undefined|Infinity|null/.test(t))
    }
  }
}
const data = v=>fields(fuel,v)
const test = (key,v,expected)=>assert.equal(data(v)[key],expected,key)
test('Margin.NORM.Value',home,'0.0 L')
test('Margin.PUSH.Value',home,'-1.0 L')
test('Margin.SAVE.Value',home,'+1.0 L')
test('Margin.NORM.Value',examples.Service,'PENDING')
test('Margin.NORM.Value',examples.Saved,'PENDING')
test('Margin.NORM.Value',examples.Exit,'0.0 L')
test('Margin.NORM.Value',examples.Cancel,'PENDING')
test('Margin.PUSH.Title',examples.NoStop,'PUSH   /   SEL')
test('Margin.SAVE.Title',examples.Multi,'SAVE   /   SEL')
test('Margin.NORM.Title',examples.Saved,'NORM')
test('Target.Detail',examples.Practice,'DATA  LIVE   /   ACT  PEND')
test('Target.Detail',examples.Saved,'DATA  SAVED   /   ACT  SAVED')
test('Box.2.Value',examples.Service,'12.0 L')
test('Box.2.Value',examples.Cancel,'--')
test('Qual.Lower.3.Value',examples.Qualifying,'10:00')
test('Qual.2.Value',examples.Qualifying,'8:00')
test('Qual.2.Value',{...examples.Qualifying,'DataCorePlugin.GameRawData.CurrentSessionInfo.IsLimitedTime':false,
 'DataCorePlugin.GameRawData.CurrentSessionInfo.IsLimitedSessionLaps':true,'DataCorePlugin.GameData.LapsRemaining':5},'5 laps')
test('Header.Tank',patch({[telemetry+'FuelLevel']:0,'Fuel.Pit.TankSpaceAvailable':60}),'TANK  0.0 L     /     SPACE  60.0 L')
test('Phase.Title',patch({'Pit.Box.Active':true}),'FUEL   /   IN BOX')
test('Phase.Title',patch({ActivityPhase:720,'RaceFinish.PlayerSnapshotActive':true}),'FUEL   /   RACE FINISH')
test('Phase.Title',patch({ActivityPhase:850,RejoinCurrentPitPhase:5}),'FUEL   /   PIT EXIT')
test('Phase.Title',patch({ActivityPhase:110}),'FUEL   /   GRIDDING')
test('Phase.Title',patch({ActivityPhase:100}),'FUEL   /   PRE RACE')
test('Basis.Context',examples.Multi,'AFTER REQUEST   /   FURTHER STOPS')
for(const x of [null,undefined,NaN,Infinity,'',false]) {
  for (const field of ['Fuel.Delta.LitresPlan','Fuel.LiveFuelPerLap_Stable','Fuel.LiveLapsRemainingInRace_Stable',telemetry+'PitSvFuel']) {
    test('Margin.NORM.Value',patch({[field]:x}),'PENDING')
  }
}
for (const p of [patch({'Fuel.Refuel.Valid':false}),patch({'Pit.Box.Active':true}),patch({[telemetry+'PlayerCarInPitStall']:1})])
  test('Margin.NORM.Value',p,'PENDING')
for (const [key, value] of Object.entries({
  'Fuel.Refuel.BurnMode':'SAVE','Fuel.Refuel.LapSource':'PROFILE','Fuel.Refuel.BurnSource':'DEFAULT',
  'Fuel.Refuel.DataMode':'SAVED','Pit.FuelControl.DataText':'PEND','Fuel.MaxTank':10,
  [telemetry+'PlayerCarInPitStall']:null,'Pit.Box.Active':null,'RE.Driving':false
})) {
  const candidate=data(patch({[key]:value}))['Margin.NORM.Value']
  assert(['--','PENDING'].includes(candidate),key)
}
test('Basis.Context',examples.Formation,examples.Formation['PreRace.LiveFacingBasisText'])
test('Basis.Sources',examples.Formation,examples.Formation['StrategyDash.NextRefuelAdviceText'])
test('Mode.State',patch({'Pit.FuelControl.OverrideActive':true}),'MAN   /   MAX OVERRIDE')
test('Mode.State',examples.Multi,'AUTO   /   TARGET 48L')
test('Basis.Context',patch({[telemetry+'PitSvFuel']:50}),'AFTER REQUEST   /   ABOVE SPACE')
for(const mode of ['Basic','Advanced']) {
  for (const sample of [patch({'RE.Driving':false}),patch({'DataCorePlugin.GameData.ReplayMode':null})])
    for(const kind of [' fuel',' burn']) assert.deepEqual(commands(mode+kind,sample),[])
  for (const sample of [examples.Practice,examples.Qualifying,examples.Formation])
    assert(!commands(mode+' fuel',sample).some(c=>c.includes('FuelControl.Set')))
}
const short=fields(burn,examples.Building)
assert.equal(short['Analysis.1.Detail'],'BUILDING   2 / 3')
assert.equal(short['Analysis.4.Value'],'--')
assert.equal(short['Analysis.5.Value'],'3.00 L/lap')
assert.equal(short['CONSERVATIVE.Value'],'--')
assert.equal(short['OPTIMISTIC.Value'],'8.6 laps')
for(const n of [0,1,2,3,4,5,9,10]){
 const fieldsNow=fields(burn,patch({'Fuel.Burn.Analysis.AvgSampleCount':n}))
 for(const [j,k] of [3,5,10].entries()){
   assert.equal(fieldsNow['Analysis.'+(j+1)+'.Detail'].startsWith('READY'),n>=k)
   if(!n)assert.equal(fieldsNow['Analysis.'+(j+1)+'.Value'],'--')
 }
}
let checks=0
for(const s of [0,100,200,300,310,320,400,410,420,430,999]){
 for(const a of [0,10,20,100,110,120,200,300,310,320,330,400,700,710,715,720,725,730,800,850,900,999]){
  for(const flag of [true,false,null]){
   const v=patch({SessionType:s,ActivityPhase:a,'Fuel.ObserverUnavailable':flag})
   const groups=fuel.filter(i=>i.Name.startsWith('Phase.')&&i.Childrens&&val(i,'Visible',v))
   assert.equal(groups.length,2)
   const spots=groups.map(i=>i.Childrens[0].Top).sort()
   assert.deepEqual(spots,[110,274])
   if(flag!==false)assert.deepEqual(commands('Basic fuel',v),[])
   checks++
  }
 }
}
for(const p of Object.values(pages)) for(const a of [...p,...flat(p,{},true)])
 for(const key of Object.keys(a.Bindings||{}))for(const v of [{},home,examples.Observer]){
  const result=val(a,key,v)
  if(key==='Visible'||key==='IsEnabled')assert.equal(typeof result,'boolean')
  if(key==='Text')assert(!/undefined|NaN|Infinity|null/.test(String(result)),a.Name)
 }
assert.equal(fields(pages['Basic fuel'],patch({'Pit.Command.Active':true,'Pit.Command.DisplayText':'REFUEL SET ZERO'}))['Feedback.Message'],'REFUEL SET ZERO')
console.log(checks,'detail phase combinations,',cache.size,'distinct expressions,',preview.length,'fixed detail views checked')
const tank = v=>Object.fromEntries(flat(gauge,v).map(a=>[a.Name,{
 t:val(a,'Text',v),y:val(a,'Top',v),h:val(a,'Height',v)
}]))
for(const [k,v] of Object.entries(examples)){
 const items=preview.find(p=>p.Name==='Detail '+k).Items
 for(const [n,g] of Object.entries(tank(v))){
  const a=items.find(i=>i.Name===n)
  assert(a,k+' '+n)
  assert.equal(a.Text,g.t,n)
  assert(Math.abs(a.Top-47-g.y)<0.0001 && Math.abs(a.Height-g.h)<0.0001,n)
 }
}
const at=(k,n)=>tank(examples[k])[n]?.t
assert.equal(at('Service','Tank.WillAdd'),'20.0 L')
assert.equal(at('Limited','Tank.WillAdd'),'12.0 L')
assert.equal(at('Empty','Tank.Level'),'0.0 L')
assert.equal(at('Garage','Setup.Label'),'SETUP')
assert.equal(at('Observer','Tank.Level'),'--')
assert.equal(at('Result','Tank.Level'),'--')
for(const k of ['Observer','Offline','Result','Cancel','Exit','Empty','Garage']) {
 const t=tank(examples[k])
 assert(!t['Volume.Request']&&!t['Volume.Service'])
}
for(const key of ['Under','Over','Request','Multi','Limited']){
 const fixed=preview.find(p=>p.Name==='Detail '+key).Items
 assert.equal(fixed.some(a=>a.Name==='Compare.Uncovered'),key==='Under')
 assert.equal(fixed.some(a=>a.Name==='Compare.Surplus'),['Over','Limited'].includes(key))
 assert.equal(fixed.some(a=>a.Name==='Compare.Future'),key==='Multi')
}
for(let delivered=0;delivered<=20;delivered++){
 const t=tank({...examples.Service,[telemetry+'FuelLevel']:12+delivered,'Fuel.Pit.TankSpaceAvailable':48-delivered,
  'Fuel.Pit.WillAddRemaining':20-delivered,'Fuel.Pit.AddedSoFar':delivered})
 assert(!t['Volume.Request'])
 assert.equal(t['Tank.WillAdd'].t,'20.0 L')
 const violet=t['Volume.Service']
 if(delivered===20)assert(!violet)
 else assert(Math.abs(violet.h-(20-delivered)*344/60)<1e-5&&Math.abs(violet.y+violet.h-t['Volume.Measured'].y)<1e-5)
}
for(const x of [null,undefined,NaN,Infinity,'',false,-1,62]){
 const t=tank(patch({[telemetry+'FuelLevel']:x}))
 assert.equal(t['Tank.Level'].t,'--')
 assert(!t['Volume.Measured']&&!t['Volume.Setup']&&!t['Volume.Request'])
}
for(const x of [0,0.01,1.5,15,30,45,59.99,60]){
 const t=tank(patch({[telemetry+'FuelLevel']:x,'Fuel.Pit.TankSpaceAvailable':60-x}))
 assert(!t['Volume.Setup'])
 const actual=t['Volume.Measured']
 if(x===0)assert(!actual)
 else assert(Math.abs(actual.h-344*x/60)<1e-5&&Math.abs(actual.y+actual.h-404)<1e-5)
}
for(const [activity,session] of [[100,420],[110,420],[120,420],[200,420],[310,200],[320,310],[330,320],[725,410],[730,410],[400,410],[850,410]]){
 const t=tank(patch({SessionType:session,ActivityPhase:activity}))
 assert.equal(t['Tank.Level'].t,'12.0 L')
}
for(const v of [...Object.values(examples),{},patch({'Fuel.MaxTank':0}),patch({'Fuel.ObserverUnavailable':null})]){
 const t=tank(v)
 assert(!t['Compare.Surplus']&&!t['Compare.Uncovered'])
 for(const [k,a] of Object.entries(t)){
  assert(a.y>=0&&a.h>0&&a.y+a.h<=484.0001,k)
  if(k.startsWith('Volume.'))assert(a.y>=60&&a.y+a.h<=404.0001)
 }
}
const edited=tank({...examples.Service,[telemetry+'PitSvFuel']:15,'Fuel.Pit.WillAdd':15})
assert.equal(edited['Tank.WillAdd'].t,'15.0 L')
assert.equal(edited['Volume.Service'].h,tank(examples.Service)['Volume.Service'].h)
const early=tank({...examples.Service,'Pit.Box.Active':false,ActivityPhase:715})
assert(!early['Volume.Request']&&!early['Volume.Service'])
for(const key of ['Fuel.Pit.WillAddRemaining','Fuel.Pit.Box.WillAddLatched','Fuel.Pit.AddedSoFar']) {
 for(const v of [null,undefined,NaN,-1,100]){
  const t=tank({...examples.Service,[key]:v})
  assert(!t['Volume.Request']&&!t['Volume.Service'])
  assert.equal(t['Tank.WillAdd'].t,'20.0 L')
 }
}
for(const cap of [0,-1,null,NaN,Infinity])assert(!tank(patch({'Fuel.MaxTank':cap}))['Volume.Measured'])
assert(!tank({...examples.Garage,'Fuel.Setup.FuelLevelValid':false})['Volume.Setup'])
console.log('Gauge geometry, 21 service steps, live withdrawal and fixed comparisons passed')
