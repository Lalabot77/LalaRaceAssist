const a=require("node:assert/strict"),s=JSON.parse(require("node:fs").readFileSync(0,"utf8"))
let inputs={},root={},count=0
const fn=Object.fromEntries(Object.entries(s).map(([k,v])=>[k,Function('$prop','root','Date',v)]))
const run=k=>fn[k](x=>inputs[x]??null,root,class extends Date{constructor(){super('2026-01-03T00:01:00+01:00')}})
function eq(k,v){a.equal(run(k),v,k);count++}
const re='LalaLaunch.RE.',signal='InputStatus.GraphicalDashPlugin.LalaRE003View'
for(let k of Object.keys(fn))run(k)
eq("REPanel",1)

for(let wide of [false,true]){
 inputs[re+'WideTraffic']=wide
 for(let j of [2,2,4,1,3,1]){
 const r=j===1?(wide?2:1):j===2?5:j
 inputs[signal+j]=1;eq('REPanel',r);inputs[signal+j]=0;eq('REPanel',r)
 inputs[re+'Lane']=true;eq('REPanel',r);inputs[re+'Lane']=false;eq('REPanel',r)
 }}
for(let i=1;i<=10;i++)inputs[re+'Bar'+i+'.Gap']=[15,12,-7,-4.9,3,2.8,-1.8,1.6,0.08,-0.2][i-1]
for(const mode of [1,2]){
 inputs['variable.REPanel']=mode
 let mask=run('REVisibleBars'),ys=[0],scale=mode===1?5:25
 for(let i=1;i<=10;i++)if(mask&(1<<(i-1))){
 let y=270*inputs[re+'Bar'+i+'.Gap']/scale
 a.ok(Math.abs(y)<=270 && ys.every(t=>Math.abs(y-t)>=33));count++;ys.push(y)
 }
}
inputs[re+'Bar10.Threat']=true;inputs[re+'Bar10.Rank']='P3';inputs[re+'Bar10.Status']='FAST!'
eq('EngineerTraffic/Track traffic/Traffic.Priority/Text','P3  FAST!  -0.20s')
for(let side of ['Ahead','Behind']){
 const k='Engineer'+side+'/RACE/Fight.Value/Text';inputs[re+side+'.FightLaps']=7.5
 for(let gap of [null,'--','+1L','+3.2s'])for(let d of [null,0,-.42,.42]){
 inputs[re+'Overview.'+side+'.Distance']=gap;inputs[re+side+'.PaceDeltaSec']=d
 eq(k,gap==='+3.2s'&&(side==='Ahead'?d>0:d<0)?'7.5 LAPS':'--')
 }}
for(let [n,v] of [[0,'0000'],[43200,'1200'],[78000,'2140'],[86399,'2359'],[86400,'--'],[null,'--']]){
 inputs[re+'Valid']=true;inputs['DataCorePlugin.GameRawData.Telemetry.SessionTimeOfDay']=n
 eq("EngineerClock/UTC and simulation/Clock.SIM.Time/Text",v)
}
eq("EngineerClock/UTC and simulation/Clock.REAL.Time/Text","2301Z")

inputs={}
let exit='EngineerPitExit/EngineerPitExit/Merge.Ahead.Gap/Text'
const pin=(k,v)=>inputs['LalaLaunch.'+k]=v
for(let [k,v] of Object.entries({'RE.Driving':true,'RE.PlayerCarIdx':0,'RE.DriverCarIdx':0,'RE.Lane':true,'RE.ClassRankState':'Current','PitExit.Valid':true,'PitExit.ActivePitCycle':true,'PitExit.PredictedPositionInClass':3,'PitExit.Ahead.CarNumber':'42','PitExit.Ahead.GapSec':0}))pin(k,v)
eq(exit,'+0.0s')
for(let [k,v] of Object.entries({'RE.Driving':false,'RE.DriverCarIdx':4,'RE.ClassRankState':'Held','RE.Lane':false,'PitExit.ActivePitCycle':false,'PitExit.Valid':false,'PitExit.Ahead.CarNumber':'','PitExit.Ahead.GapSec':null})){
 let save=inputs['LalaLaunch.'+k];pin(k,v);eq(exit,'--');pin(k,save)}
pin('Pit.Box.Active',true);pin('Pit.Box.ElapsedSec',0)
let box='EngineerStop/Local services/Visit.Box.Value/Text'
if (s[box].includes('RE.BoxElapsed')) {
 // 006 gates on the matched Engineer visit. Generic player countdown alone must stay unavailable.
 eq(box,'—');pin('RE.BoxElapsed',0);eq(box,'0:00.0')
 pin('Pit.Box.Active',false);pin('RE.BoxElapsed',34.1);eq(box,'0:34.1')
 pin('RE.BoxElapsed',null);eq(box,'—')
} else {
 eq(box,'0.0s');pin('Pit.Box.Active',false);eq(box,'--')
}
pin('RE.Valid',true)
for(let side of ['Ahead','Behind']){
 pin('RE.Ahead.CarIdx',null);pin('RE.Behind.CarIdx',null)
 let k='Engineer'+side+'/RACE/Rival.CurrentStint.Value/Text'
 for(let p of ['RE.'+side+'.','Opp.'+side+'1.','RE.Track.'+side+'1.']){
 pin(p+'CarIdx',12);pin(p+'Number','09');pin(p+'CarNumber','09');pin(p+'IsValid',true);pin(p+'Position',4);pin(p+'PositionInClass',4);pin(p+'LapsSincePit',0);pin(p+'Distance','2.4s')}
 eq(k,'0 LAPS')
 pin('RE.'+side+'.CarIdx',22);eq(k,'--');pin('RE.'+side+'.CarIdx',12)
 pin('RE.ClassRankState','Held');eq(k,'--');pin('RE.ClassRankState','Current')
 pin('Opp.'+side+'1.PositionInClass',3);eq(k,'--')
}
for(const side of ['Ahead','Behind']){
 let name='EngineerTrend/EngineerTrend/Trend.'+side+'.'
 for(let [i,x] of [2,0,null,4,1].entries())pin('RE.'+side+'.Sample'+(i+1),x)
 eq(name+'Point1/Top',135);eq(name+'Point2/Top',95);// 003G straight connectors rotate about the midpoint.
 for(const [u,v] of [[0,4],[4,0],[2,2],[2,0],[0,2]]){
  for(let [i,x] of [u,v,null,4,0].entries())pin('RE.'+side+'.Sample'+(i+1),x)
  let prop=k=>run(name+'Connector1/'+k),w=prop('Width'),rad=prop('Rotation')*Math.PI/180
  let mid=prop('Top')+1,dy=w*Math.sin(rad)/2
  for(let [actual,expected] of [[prop('Left')+w/2,46],[w*Math.cos(rad),60],[mid-dy,100+20*u],[mid+dy,100+20*v]]){
   a.ok(Math.abs(actual-expected)<1e-6);count++
  }
 }
 for(const points of [[null,null,null,null,null],[3,null,null,null,null],[3,null,4,null,null]]){
  for(let [i,x] of points.entries())pin('RE.'+side+'.Sample'+(i+1),x)
  for(const k of ['Top','Left','Width','Rotation']){a.ok(Number.isFinite(run(name+'Connector1/'+k)));count++}
 }
 pin('RE.'+side+'.GainSec',1);eq(name+'Change/Text','GAIN  1.00 s')
 pin('RE.'+side+'.GainSec',-1);eq(name+'Change/Text','LOSS  1.00 s')
}
for(const where of ['Air','Track']){
 let k='Lala-Race Engineer/Weather/Weather.'+where+'ChangeC/Text'
 for(let [v,label] of [[null,'--'],[-.5,'COOLING -0.50°C'],[.5,'WARMING +0.50°C'],[0,'STABLE 0.00°C']]){
 pin('RE.'+where+'ChangeC',v);eq(k,label)}
}
pin('RE.Valid',true)
for(let [r,deg] of [[null,'--'],[-1,'--'],[0,'0°'],[Math.PI*1.5,'270°'],[Math.PI*2,'0°']]){
 inputs['DataCorePlugin.GameRawData.Telemetry.WindDir']=r
 eq('Lala-Race Engineer/Weather/Weather.Wind.Source/Text','RAW · '+deg)
}
console.log(Object.keys(fn).length,'packaged JS sites',count,'assertions passed')
