// Trusted packages only. All inputs are synthetic, including the Lime Rock reconstruction.
const assert = require('node:assert/strict')
const {pairs, legacy, examples, utility, visibility} = JSON.parse(require('node:fs').readFileSync(0, 'utf8'))
const info = 'DataCorePlugin.GameRawData.CurrentSessionInfo.'
const raw = 'DataCorePlugin.GameRawData.Telemetry.'
const ex = raw+'SessionLapsRemainEx', state = raw+'SessionState', sec = raw+'SessionTimeRemain'
const byLap = info+'IsLimitedSessionLaps', cap = info+'_SessionLaps', timed = info+'IsLimitedTime'
const duration = info+'_SessionTime', normalized = 'DataCorePlugin.GameData.LapsRemaining'
const end = 'Race.EndPhase', done = 'RaceFinish.PlayerSnapshotActive', phase = 'ActivityPhase'
const lime = {
  GameRunning:true, SessionType:420, [phase]:300, [state]:4, [end]:1, [done]:false,
  'Fuel.ObserverUnavailable':false, [info+'IsRace']:true, [byLap]:true, [cap]:26,
  [timed]:true, [duration]:86400, [sec]:85742, [ex]:19, [normalized]:null,
  'Fuel.LiveLapsRemainingInRace':20.6, 'Fuel.LiveLapsRemainingInRace_Stable':20.6
}
const sprint = {...lime, [byLap]:false, [cap]:32767, [duration]:1200, [sec]:855, SessionType:410}
const lap = {...lime, [timed]:false}
const blank = ['RACE','--'], mixed = ['TO 26 LAP CAP / TIME?', '19 LAPS']
const timedView = ['LEFT OF 20:00','14:15']
const grid = {...lime, [end]:0, [phase]:110, [state]:2, [sec]:90, [ex]:25}
const expired = {...sprint,[end]:2,[sec]:0,'Race.LastLapLikely':true}
const flag = {...expired,[end]:3,[state]:5,[phase]:850,[sec]:300}
const functions = new Map()
function read(expr, frame) {
  if (!functions.has(expr)) functions.set(expr,new Function('$prop',expr))
  return functions.get(expr)(key => frame[key.replace(/^LalaLaunch\./,'')])
}
const evaluate = (pair, frame) => pair.map(expr => read(expr,frame))
let checks = 0
const values = []
const byView = new Map()
function check(frame, expected, layer) {
  for (const mode of ['Basic','Advanced']) {
    const visible = Object.entries(visibility[mode]).filter(([,expr])=>read(expr,frame)).map(([k])=>k)
    assert.deepEqual(visible,layer ? [layer] : [])
    const pair = pairs[mode+'/'+layer]
    if (!expected) { assert.equal(pair,undefined); continue }
    const actual = evaluate(pair,frame)
    assert.deepEqual(actual,expected,mode+'/'+layer+' '+JSON.stringify(frame))
    values.push(actual)
    const view = mode+' '+({Gridding:'grid',Formation:'formation'}[layer] || layer)
    if (!byView.has(view)) byView.set(view,[])
    byView.get(view).push(actual)
    checks++
  }
}
function session(frame,limit,left) {
  assert.equal(read(utility['Competition.Limit'].Text,frame),limit)
  assert.equal(read(utility['Competition.Left'].Text,frame),left)
  const size = read(utility['Competition.Limit'].FontSize,frame)
  assert(size >= 11 && size <= 18)
}
// The old pair read both flags and let the raw clock win even when normalized laps were missing.
assert.deepEqual(evaluate(legacy,lime),['-- LAPS LEFT','23:49:02'])
check(lime,mixed,'Single')
session(lime,'26 LAPS / TIME?','--')
check({...lime,[sec]:86399,[ex]:26},[mixed[0],'26 LAPS'],'Single')
check({...lime,[duration]:1000,[sec]:500},mixed,'Single') // genuine dual, same public ambiguity
check(sprint,timedView,'NoStop')
session(sprint,'20:00','14:15')
for (const [seconds,stamp] of [[86400,'24:00:00'],[90061,'25:01:01'],[604799,'167:59:59']]) {
  check({...sprint,[duration]:seconds,[sec]:seconds},['LEFT OF '+stamp,stamp],'NoStop')
}
check({...sprint,[sec]:59.1},[timedView[0],'01:00'],'NoStop')
for (const [a,st,layer] of [[10,1,'PreRace'],[100,1,'PreRace'],[110,2,'Gridding'],[120,2,'Gridding'],[200,3,'Formation']]) {
  check({...grid,[phase]:a,[state]:st},['LAP CAP / TIME?','26 LAPS'],layer)
  check({...grid,[phase]:a,[state]:st,[byLap]:false},['RACE DURATION','24:00:00'],layer)
}
session(grid,'26 LAPS / TIME?','--')
for (const n of [26,25,19,19,18,1,0]) {
  // Leader count includes this lap even for lapped players and unchanged/delayed scores.
  check({...lap,[ex]:n,[normalized]:24,'DataCorePlugin.GameData.CompletedLaps':2},
        ['LEFT OF 26 LAPS',n+(n===1?' LAP':' LAPS')],'Single')
}
check({...lap,[cap]:1,[ex]:1},['LEFT OF 1 LAP','1 LAP'],'Single')
check({...lime,[cap]:32766,[ex]:32766},['TO 32766 LAP CAP / TIME?','32766 LAPS'],'Single')
check({...sprint,[sec]:0},[timedView[0],'--'],'NoStop')
check(expired,['TIME EXPIRED','00:00'],'Final')
check({...expired,'RaceFinish.ClassSnapshotActive':true},['TIME EXPIRED','00:00'],'Final')
check({...expired,[sec]:300},blank,'Final')
check({...expired,[sec]:-1},blank,'Final')
session(expired,'20:00','00:00')
check(flag,['OVERALL LEADER','FINISHED'],'Final')
check({...flag,'Pit.Box.Active':true},['OVERALL LEADER','FINISHED'],'Service')
session(flag,'20:00','--')
check({...flag,[done]:true},null,'Finish')
check({...flag,[phase]:800},null,'Finish')
check({...flag,[state]:6,[phase]:900,[end]:4},null,'Finish')
session({...flag,[done]:true},'--','--')
for (const invalid of [null,undefined,-1,NaN,Infinity,'',true,'19',19.1,27,32767]) {
  check({...lime,[ex]:invalid,[normalized]:19},[mixed[0],'--'],'Single')
}
for (const invalid of [null,undefined,-1,NaN,Infinity,'',true,'19',1201,604800]) {
  check({...sprint,[sec]:invalid},[timedView[0],'--'],'NoStop')
}
for (const bad of [null,undefined,0,false,-1,'26',Infinity,32767,1.5]) {
  check({...lime,[cap]:bad},blank,'Single')
}
for (const bad of [null,undefined,0,-1,Infinity,604800]) check({...sprint,[duration]:bad},blank,'NoStop')
for (const extra of [{[byLap]:null},{[info+'IsRace']:false},{[state]:3},{[state]:5},
                     {[end]:0},{[end]:4},{[done]:undefined},{[end]:undefined},{[timed]:false,[byLap]:false}]) {
  check({...lime,...extra},blank,'Single')
}
check({...lime,SessionType:0},null,'Unavailable')
check({...lime,GameRunning:false},null,null)
check({...lime,'Fuel.ObserverUnavailable':true},null,'Observer')
check(lime,mixed,'Single')
check({...lime,[ex]:null},[mixed[0],'--'],'Single')
check(lime,mixed,'Single')
check({...lime,SessionType:200,[phase]:310},['--','--'],'Practice')
const other = {...sprint,[info+'IsRace']:false,[sec]:712,SessionTimeLeft:'00:11:52'}
for (const [s,a,k] of [[100,310,'Practice'],[200,310,'Practice'],[200,10,'PracticeGarage'],
  [300,10,'QualGarage'],[310,320,'Solo'],[320,330,'Open'],[310,400,'QualOut'],[320,400,'OpenOut']]) {
  check({...other,SessionType:s,[phase]:a},['TIME LEFT','11:52'],k)
}
session({...other,SessionType:200,'GameRawData.CurrentSessionInfo.IsLimitedTime':true,
         'GameRawData.CurrentSessionInfo._SessionTime':3600},'60 min','00:11:52')
check({...other,SessionType:310,[phase]:400,[byLap]:true,[normalized]:1},['1 LAP LEFT','11:52'],'QualOut')
check({...other,SessionType:310,[phase]:400,[byLap]:true,[normalized]:2},['2 LAPS LEFT','11:52'],'QualOut')
check(sprint,timedView,'NoStop')
for (const [a,k] of [[400,'OutLap'],[700,'Entry'],[710,'Lane'],[715,'Approach'],[720,'Service'],[725,'Departure'],[730,'Exit']]) {
  check({...other,SessionType:200,[phase]:a},['TIME LEFT','11:52'],k)
  check({...lime,[phase]:a},mixed,k)
  check({...lime,[phase]:a,SessionType:200},blank,k)
  check({...sprint,[phase]:a,[duration]:2700,[sec]:1900},['LEFT OF 45:00','31:40'],k)
}
check({...lap,SessionType:430,[cap]:80,[ex]:53},['LEFT OF 80 LAPS','53 LAPS'],'Multi')
check({...lime,SessionType:400,[byLap]:null},blank,'Unclassified')
for (const [path,pair] of Object.entries(examples)) {
  assert.deepEqual(pair,examples[path.replace(/^Basic /,'Advanced ')])
  assert(byView.get(path).some(v=>v[0]===pair[0] && v[1]===pair[1]),path)
}
process.stdout.write(JSON.stringify({checks,values}))
