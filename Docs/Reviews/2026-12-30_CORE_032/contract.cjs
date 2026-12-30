// Disposable model over synthetic evidence. Never loaded by a dashboard or plugin.
'use strict'
const assert = require('node:assert/strict')
const C = 'DataCorePlugin.GameRawData.CurrentSessionInfo.'
const T = 'DataCorePlugin.GameRawData.Telemetry.'
const ex = T+'SessionLapsRemainEx', sec = T+'SessionTimeRemain', state = T+'SessionState'
const lap = C+'IsLimitedSessionLaps', time = C+'IsLimitedTime', cap = C+'_SessionLaps', duration = C+'_SessionTime'
const end = 'Race.EndPhase', player = 'RaceFinish.PlayerSnapshotActive'
const bounded = (n, a, b) => Number.isInteger(n) && n >= a && n <= b
const flag = x => x === true || x === 1 ? true : x === false || x === 0 ? false : null
const validDuration = n => Number.isFinite(n) && n > 0 && n < 604800
const terminal = ['leaderFinished','playerFinished','complete']
const formats = (l, d, basis) => d !== null ? (l !== null ? 'dual' : 'time') :
  l !== null && ['absent','administrative'].includes(basis) ? 'laps' : 'unknown'

// Context, rule and zero latch are supplied evidence. No simulated rule lookup or finish solver.
function facts(f, proof = {}) {
  if (f.GameRunning !== true || f['Fuel.ObserverUnavailable'] !== false || ![400,410,420,430].includes(f.SessionType) || flag(f[C+'IsRace']) !== true ||
      typeof f[player] !== 'boolean' || proof.context === false) return null
  const s = f[state], e = f[end], raw = f[sec]
  const a = flag(f[lap]), b = flag(f[time])
  // Only qualified numeric fallback representations. Reject malformed preferred values.
  const total = f[cap] == null ? f[C+'SessionLaps'] : f[cap]
  const seconds = f[duration] == null ? f[C+'SessionTime'] : f[duration]
  const l = a === true && bounded(total,1,32766) && !proof.capConflict ? total : null
  const basis = b === false ? 'absent' : b !== true || proof.ruleConflict ? 'unresolved' :
    a === false ? 'race' : a === true && proof.rule === 'dual' ? 'race' :
    a === true && proof.rule === 'ceiling' ? 'administrative' : 'unresolved'
  const d = basis === 'race' && validDuration(seconds) && !proof.durationConflict ? seconds : null
  let phase
  if (s === 6 && e === 4) phase = 'complete'
  else if ((s === 4 && [1,2].includes(e)) || (s === 5 && e === 3)) {
    if (f[player] || proof.driverLatch) phase = 'playerFinished'
    else if (s === 5) phase = 'leaderFinished'
    else if (proof.overall || proof.terminalConflict) return null
    else if (basis === 'race' && (proof.zeroLatch || (e === 2 && raw === 0))) phase = 'expired'
    else if (e === 2 && l === null) return null
    else phase = 'running'
  } else if (bounded(s,1,3) && e === 0 && !f[player] && !proof.driverLatch) phase = 'staged'
  else return null
  const active = phase === 'running' || phase === 'expired'
  const n = active && l !== null && !proof.counterConflict && bounded(f[ex],0,l) ? f[ex] : null
  const t = !active || d === null ? null : phase === 'expired' ? 0 :
    e === 1 && Number.isFinite(raw) && raw > 0 && raw <= d && !proof.clockConflict ? Math.ceil(raw) : null
  return {phase, format:formats(l,d,basis), limitLaps:l, durationSec:d, remainingLaps:n,
    remainingSec:t, timeBasis:basis, lapSource:n === null ? 'unavailable' : 'nativeEx'}
}

// A synthetic lifecycle supplies boundaries. Retirement invalidates in-flight work.
function model() {
  let generation = 0, revision = 0, prior, wire = '', sequence = 0, terminalRank = -1, expired = false
  function retire() {
    generation++
    revision = sequence = 0
    prior = undefined
    terminalRank = -1
    expired = false
    wire = ''
  }
  function put(ticket, order, f, proof = {}) {
    if (ticket !== generation || order <= sequence) return wire
    const p = facts(f,proof)
    if (!p) { retire(); return wire }
    sequence = order
    const rank = terminal.indexOf(p.phase)
    if (rank < terminalRank) return wire = ''
    if (expired && p.phase === 'running' && p.remainingSec !== null) {
      if (p.limitLaps === null) return wire = ''
      p.remainingSec = null // reject the clock regression independently
    }
    terminalRank = rank
    expired ||= p.phase === 'expired'
    const key = JSON.stringify(p)
    if (wire && key === prior) return wire
    prior = key
    return wire = JSON.stringify({v:1,epoch:'E'+generation,revision:++revision,...p})
  }
  return {retire,put,ticket:()=>generation,read:()=>wire}
}

// One property access, no carried display state. Unknown additive keys are ignored.
function readOnce(get) {
  try {
    const value = get('LalaLaunch.Race.Header')
    if (typeof value !== 'string' || !value) return null
    const h = JSON.parse(value)
    const {phase:p,limitLaps:l,durationSec:d,remainingLaps:n,remainingSec:t,timeBasis:b} = h
    if (h.v !== 1 || typeof h.epoch !== 'string' || !h.epoch.trim() ||
        !Number.isSafeInteger(h.revision) || h.revision < 1 ||
        !['staged','running','expired',...terminal].includes(p) ||
        !['race','absent','administrative','unresolved'].includes(b) ||
        !(l === null || bounded(l,1,32766)) || !(d === null || (b === 'race' && validDuration(d))) ||
        !(n === null || (l !== null && bounded(n,0,l))) ||
        !(t === null || (d !== null && bounded(t,0,Math.ceil(d)))) ||
        h.lapSource !== (n === null ? 'unavailable' : 'nativeEx') || h.format !== formats(l,d,b) ||
        ((p === 'staged' || terminal.includes(p)) && (n !== null || t !== null)) ||
        (p === 'expired' && (b !== 'race' || t !== (d === null ? null : 0))) ||
        (p === 'running' && t === 0)) return null
    return h
  } catch { return null }
}

const laps = n => n === null ? '--' : n + (n === 1 ? ' LAP' : ' LAPS')
function clock(n) {
  if (n === null) return '--'
  const x = Math.ceil(n), digits = v => String(v).padStart(2,'0')
  return (x >= 3600 ? Math.floor(x/3600)+':' : '') + digits(Math.floor(x/60)%60)+':'+digits(x%60)
}
function view(h, utility = false) {
  const blank = utility ? ['--','--'] : ['RACE','--']
  if (!h) return blank
  const {phase:p,limitLaps:l,durationSec:d,remainingLaps:n,remainingSec:t} = h
  if (p === 'playerFinished' || p === 'complete') return utility ? blank : null
  const both = l !== null && d !== null
  if (utility) return [both ? laps(l)+' / '+clock(d) : l !== null ? laps(l) : clock(d), clock(t)]
  if (p === 'leaderFinished') return ['OVERALL LEADER','FINISHED']
  if (both) return [laps(l)+' / '+clock(d),p === 'staged' ? '--' : laps(n)+' / '+clock(t)]
  if (l !== null) return p === 'staged' ? ['LAP CAP',laps(l)] : ['LEFT OF '+laps(l),laps(n)]
  if (d === null) return blank
  if (p === 'staged') return ['RACE DURATION',clock(d)]
  return p === 'expired' ? ['TIME EXPIRED','00:00'] : ['LEFT OF '+clock(d),clock(t)]
}

function locked(pair) {
  if (!pair) return null
  return pair.map(x => x.replace(/^TO (\d+) LAP CAP \/ TIME\?$/, 'LEFT OF $1 LAPS').replace(' / TIME?', ''))
}
let pairs = 0, changes = 0, sessions = 0, sessionChanges = 0
const seen = new Map()
function compare(f, expected, utility, layer) {
  const wire = model().put(0,1,f)
  const h = readOnce(()=>wire)
  if (wire) assert.ok(h)
  const revised = locked(expected)
  if (flag(f[C+'IsRace']) === false && f.SessionType < 400) {
    assert.equal(wire,'') // historical package already checked the unchanged non-race output
  } else {
    const output = layer === 'Practice' && !h ? ['--','--'] : view(h,utility)
    assert.deepEqual(output,revised)
  }
  assert.ok(!revised.join(' ').includes('TIME?'))
  return revised
}
exports.main = (f, expected, layer) => {
  if (!expected) {
    const h = readOnce(()=>model().put(0,1,f))
    if (layer === 'Finish') {
      if (f.ActivityPhase === 800 && !f[player]) assert.equal(h.phase,'leaderFinished') // routing wins
      else assert.equal(view(h),null)
    } else assert.equal(h,null)
    return
  }
  const revised = compare(f,expected,false,layer)
  pairs += 2
  if (expected[0] !== revised[0]) changes += 2
  const name = ({Gridding:'grid',Formation:'formation'})[layer] || layer
  if (!seen.has(name)) seen.set(name,new Set())
  seen.get(name).add(JSON.stringify(revised))
}
exports.session = (f,a,b) => {
  const revised = compare(f,[a,b],true)
  sessions++
  if (a !== revised[0]) sessionChanges++
}
exports.finish = examples => {
  let previews = 0
  for (const [name,pair] of Object.entries(examples)) {
    assert.ok(seen.get(name.split(' ')[1]).has(JSON.stringify(locked(pair))),name)
    if (locked(pair)[0] !== pair[0]) previews++
  }
  assert.equal(pairs,248)
  console.log({pairs,changes,sessions,sessionChanges,previews})
  additional()
}

function additional() {
  const base = {GameRunning:true,'Fuel.ObserverUnavailable':false,SessionType:420,[C+'IsRace']:true,[state]:4,[end]:1,[player]:false,
    [lap]:true,[time]:true,[cap]:26,[duration]:86400,[ex]:19,[sec]:85742}
  const dual = {rule:'dual'}, admin = {rule:'ceiling'}
  const snap = (delta = {}, proof = {}) => {
    const wire = model().put(0,1,{...base,...delta},proof)
    const h = readOnce(()=>wire)
    assert.ok(h)
    return h
  }
  // Only rule provenance varies. No public source for this side input has been established.
  assert.deepEqual(view(snap({},dual)),['26 LAPS / 24:00:00','19 LAPS / 23:49:02'])
  assert.deepEqual(view(snap({},dual),true),['26 LAPS / 24:00:00','23:49:02'])
  assert.deepEqual(view(snap({[state]:2,[end]:0,[sec]:90},dual)),['26 LAPS / 24:00:00','--'])
  for (const [proof,format,basis] of [[admin,'laps','administrative'],[{},'unknown','unresolved'],
    [{...dual,ruleConflict:true},'unknown','unresolved']]) {
    const h = snap({},proof)
    assert.deepEqual([h.format,h.timeBasis,h.durationSec,h.remainingSec],[format,basis,null,null])
    assert.deepEqual(view(h),['LEFT OF 26 LAPS','19 LAPS'])
  }
  assert.equal(snap({[duration]:600,[sec]:90},admin).remainingSec,null)
  assert.equal(snap({[lap]:false,[sec]:86400}).remainingSec,86400)
  assert.equal(snap({[time]:null}).remainingLaps,19)
  assert.equal(snap({[cap]:null,[C+'SessionLaps']:26}).remainingLaps,19)
  assert.equal(snap({[cap]:1.5,[C+'SessionLaps']:26}).remainingLaps,null)
  assert.equal(snap({[duration]:null,[C+'SessionTime']:'86400.0000 sec'},dual).durationSec,null)
  assert.equal(snap({[duration]:null,[C+'SessionTime']:86400},dual).durationSec,86400)
  assert.equal(snap({[lap]:2}).durationSec,null)
  assert.equal(snap({[lap]:1,[time]:0}).format,'laps')
  assert.equal(snap({[ex]:undefined,'DataCorePlugin.GameData.RemainingLaps':19,
    [T+'SessionLapsRemain']:18,[T+'RaceLaps']:7}).remainingLaps,null)
  assert.equal(model().put(0,1,base,{context:false}),'')
  assert.equal(model().put(0,1,base,{overall:true}),'')
  assert.equal(model().put(0,1,{...base,[state]:5,[end]:1}),'')
  assert.equal(snap({[lap]:null}).remainingSec,null)
  assert.equal(snap({[cap]:19.5},dual).remainingSec,85742)
  assert.equal(snap({[cap]:19.5},dual).remainingLaps,null)
  assert.equal(snap({[duration]:NaN},dual).remainingLaps,19)
  assert.equal(snap({[duration]:NaN},dual).remainingSec,null)
  assert.equal(snap({[ex]:0},dual).remainingLaps,0)
  assert.equal(snap({[sec]:-1},dual).remainingLaps,19)
  assert.equal(snap({[sec]:0},dual).remainingSec,null)
  assert.equal(snap({[sec]:0,[end]:2}).phase,'running')
  assert.equal(snap({[sec]:300,[end]:2},{...dual,zeroLatch:true}).remainingSec,0)
  for (const key of ['counterConflict','capConflict','durationConflict','clockConflict']) {
    const h = snap({},{...dual,[key]:true})
    const loseTime = ['durationConflict','clockConflict'].includes(key)
    assert.deepEqual([h.remainingLaps,h.remainingSec],loseTime ? [19,null] : [null,85742])
  }
  for (const distance of [20.6,19,0]) {
    assert.equal(snap({[ex]:null,'Fuel.LiveLapsRemainingInRace_Stable':distance,
      'DataCorePlugin.GameData.LapsRemaining':19}).remainingLaps,null)
  }
  const m = model()
  const send = (n,delta = {},proof = dual) => m.put(m.ticket(),n,{...base,...delta},proof)
  const initial = send(1)
  assert.equal(send(2,{[sec]:85741.8}),initial)
  assert.equal(JSON.parse(send(3,{[ex]:null})).revision,2)
  assert.equal(JSON.parse(send(4)).revision,3)
  const latest = m.read()
  assert.equal(send(3,{[ex]:10}),latest)
  for (const n of [19,18,17]) {
    const h = JSON.parse(send(25-n,{[end]:2,[sec]:0,[ex]:n,'RaceFinish.ClassSnapshotActive':true}))
    assert.deepEqual([h.phase,h.remainingSec,h.remainingLaps],['expired',0,n])
  }
  const rebound = JSON.parse(send(9,{[ex]:17}))
  assert.deepEqual([rebound.remainingLaps,rebound.remainingSec],[17,null])
  const restored = model()
  const expiredFrame = {...base,[sec]:0,[end]:2}
  const former = restored.ticket()
  assert.equal(JSON.parse(restored.put(former,1,expiredFrame,dual)).remainingSec,0)
  assert.equal(restored.put(former,2,base,{context:false}),'')
  assert.equal(restored.put(former,3,base,dual),'')
  const recovered = JSON.parse(restored.put(restored.ticket(),1,base,{...dual,zeroLatch:true}))
  assert.deepEqual([recovered.remainingSec,recovered.revision],[0,1])
  const afterFlag = {[state]:5,[end]:3,[sec]:300}
  const flag = JSON.parse(send(10,afterFlag))
  assert.deepEqual([flag.phase,flag.remainingLaps,flag.remainingSec],['leaderFinished',null,null])
  assert.equal(send(11),'')
  assert.equal(JSON.parse(send(12,afterFlag,{...dual,driverLatch:true})).phase,'playerFinished')
  assert.equal(send(13,afterFlag),'')
  assert.equal(JSON.parse(send(14,{[state]:6,[end]:4})).phase,'complete')
  assert.equal(send(15,afterFlag),'')

  // Synthetic retirement signals supplied by the observation owner, including a seek to
  // identical displayed values. Restoration requires a new qualified frame.
  for (const mode of ['Live','Record','Replay']) for (const id of [0,12]) {
    const lifecycle = model()
    let scope, previousTime
    function observe(event, seconds, valid, reset = false) {
      const key = [mode,id,event].join('/')
      if (!valid || reset || key !== scope || seconds < previousTime || seconds-previousTime > 5) {
        lifecycle.retire()
        scope = valid ? key : null
        previousTime = seconds
        return lifecycle.read()
      }
      previousTime = seconds
      return lifecycle.put(lifecycle.ticket(),seconds,base)
    }
    const epochs = new Set()
    for (const row of [[1,50,true],[1,52,false],[1,54,true],[2,56,true],
                       [2,58,true,true],[2,20,true],[2,100,true]]) {
      const ticket = lifecycle.ticket()
      assert.equal(observe(...row),'')
      assert.equal(lifecycle.put(ticket,500,base),'')
      if (!row[2]) continue
      const h = JSON.parse(observe(row[0],row[1]+1,true))
      assert.equal(h.revision,1)
      assert.equal(h.remainingLaps,19)
      assert.ok(!epochs.has(h.epoch))
      epochs.add(h.epoch)
    }
  }
  const good = JSON.parse(initial)
  for (const patch of [{v:2},{epoch:''},{revision:0},{revision:1e18},{phase:'other'},
    {format:'laps'},{limitLaps:null},{remainingLaps:19.1},{remainingSec:'0'},
    {remainingSec:0},{remainingSec:86401},{timeBasis:'administrative'},
    {lapSource:'normalized'},{phase:'expired'},{phase:'leaderFinished'},{durationSec:undefined}])
    assert.equal(readOnce(()=>JSON.stringify({...good,...patch})),null)
  for (const bad of [null,undefined,'',false,{},'null','{','[]','{}','NaN']) assert.equal(readOnce(()=>bad),null)
  assert.equal(readOnce(()=>{throw Error('old plugin')}),null)
  assert.equal(readOnce(()=>JSON.stringify({...good,extra:1})).remainingLaps,19)
  let reads = 0
  assert.deepEqual(view(readOnce(()=>++reads === 1 ? initial : '')),view(good))
  assert.equal(reads,1)
  const before = performance.now()
  for (let i=0;i<100000;i++) if (!readOnce(()=>initial)) throw Error('parse')
  console.log('Rule, partial, continuity, ordering and compatibility checks passed.',
    '100k Node reads with validation (ms):',Math.round(performance.now()-before))
}
