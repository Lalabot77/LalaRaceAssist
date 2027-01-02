// Disconnected evaluation only. No host, mapper, navigation or action dispatch.
'use strict';
const fs=require('fs'), assert=require('assert/strict');
const definitions=JSON.parse(fs.readFileSync(0,'utf8'));
const pages=definitions['Lala-Strategy 008B DEV'].Screens;
const panel=definitions.StrategyPit.Screens[0].Items;
const gauge=definitions.StrategyFuelTank.Screens[0].Items;
const expand=items=>items.flatMap(x=>[x,...expand(x.Childrens||[])]);
const leaf=(items,n)=>{const x=expand(items).find(x=>x.Name===n);assert(x,n);return x};
let props={},memory=new Map(),calls=0,checks=0,parsed=0;
const cache=new Map(), observed=new Set();
function run(formula) {
 if(!formula || !formula.Expression || formula.Interpreter!==1) return;
 const code=formula.Expression;
 if(!cache.has(code))cache.set(code,new Function('$prop','root',code));
 if(!memory.has(formula))memory.set(formula,{});
 calls++;
 return cache.get(code)(n=>{observed.add(n);return props[n]??null},memory.get(formula));
}
function read(x,k) {
 const f=x.Bindings?.[k]?.Formula;
 return f?.Interpreter===1?run(f):x[k];
}
const show=(n,k='Text',items=panel)=>read(leaf(items,n),k);
const test=(value,expected,n)=>{assert.deepStrictEqual(value,expected,n);checks++};
const overlay=j=>run(pages[j].OverlayTriggerExpression);
const active=j=>pages[j].Items.filter(x=>x.$type.includes('.ButtonItem,')&&read(x,'Visible')&&read(x,'IsEnabled')).map(x=>x.Name);
const put=(base,patch)=>{for(let k in patch)props[base+k]=patch[k]};
const L=p=>put('LalaLaunch.',p), T=p=>put('DataCorePlugin.GameRawData.Telemetry.',p);
const G=p=>L(prefix('Fuel.Guidance.',p)), S=p=>L(prefix('Fuel.Service.',p)), D=p=>L(prefix('Pit.Debrief.',p));
function prefix(s,p){return Object.fromEntries(Object.entries(p).map(([k,v])=>[s+k,v]))}
for(const doc of Object.values(definitions))for(const s of doc.Screens){
 for(const f of [s.OverlayTriggerExpression,s.ScreenEnabledExpression,...expand(s.Items).flatMap(x=>Object.values(x.Bindings||{}).map(v=>v.Formula))]){
  if(f?.Interpreter===1&&f.Expression){new Function('$prop','root',f.Expression);parsed++}
 }
}
console.log('Parsed',parsed,'JS sites. NCalc is inspected structurally only.');
function init(){
 props={GameRunning:true,SpeedKmh:78,IsInPitLane:false,PitLimiterOn:true,'DataCorePlugin.GameData.PitLimiterOn':true,'DataCorePlugin.GameData.ReplayMode':false};
 memory=new Map();
 L({'SessionType':400,'RE.Valid':true,'RE.Driving':true,'RE.Generation':1,'RE.ActiveUserID':7,'Fuel.ObserverUnavailable':false,
 'ActivityPhase':700,'RaceFinish.PlayerSnapshotActive':false,'RejoinCurrentPitPhase':1,'RejoinAlertReasonCode':0,
 'Debug.Host.Samples':true,'Debug.Host.CommandEligible':true,'Debug.Host.Mode':'Live','Debug.Host.ManagerMode':'Live','Debug.Host.CallbackMode':'Live',
 'Debug.Host.IsGameReplay':false,'Debug.Host.Replay':false,'Debug.Host.IsReplayPlaying':false,'Pit.Command.Active':false,'Pit.Box.Active':false,
 'Pit.Box.BrakeNow':false,'Pit.LimiterSpeedKph':80,'Pit.EntryAssistActive':true,'Pit.EntryDistanceToLine_m':150,'Pit.EntryBrakeCueText':'PREPARE',
 'Pit.FuelControl.Mode':1,'Pit.FuelControl.ModeText':'MAN','Pit.FuelControl.SourceText':'STBY','Pit.FuelControl.Source':4,'Pit.TyreControl.Mode':2,'Pit.TyreControl.ModeText':'WET',
 'Pit.TyreControl.Fault':0,'Pit.FuelControl.Fault':0,'Fuel.MaxTank':50,'Fuel.Refuel.Valid':true,'Fuel.Refuel.NextLitres':18.4,
 'Fuel.Delta.LitresWillAdd':1.6,'Fuel.Delta.LitresWillAddPush':-1.2,'Fuel.Delta.LitresWillAddSave':3,'Fuel.Pit.TankSpaceAvailable':38,
 'MsgDashShowPitScreen':true,'MsgDashShowPitLimiter':true,'MsgDashShowPitBoxAssist':true,'MsgDashShowPitEntryAssist':true,'MsgDashShowTraffic':true,
 'MsgDashShowRejoinAssist':true,'PitScreenActive':false,'PitScreenMode':'auto','Car.Valid':true});
 G({Revision:10,State:'READY',Capacity:50,Tank:12,SpaceValid:true,'Runtime.Norm.WillAddStatus':'VALID','Runtime.Push.WillAddStatus':'VALID','Runtime.Save.WillAddStatus':'DEGRADED'});
 T({SessionNum:1,SessionTime:50,IsReplayPlaying:false,PlayerCarInPitStall:false,OnPitRoad:false,PitstopActive:false,dpFuelFill:true,PitSvFuel:20,
 dpAutoFuel:false,FuelLevel:12,FastRepairAvailable:true,dpFastRepair:true,dpLFTireChange:true,dpRFTireChange:true,dpLRTireChange:true,dpRRTireChange:true,PlayerTireCompound:0,PitSvTireCompound:1});
 for(let [j,gap,car] of [[1,-4.8,'24'],[2,-12.3,'71'],[3,-21.9,'09']])slot(j,gap,car);
}
function slot(j,gap,car){L(prefix('Car.Behind0'+j+'.',{IsValid:true,CarNumber:car,'Gap.RelativeSec':gap}))}
function lane(){
 props.IsInPitLane=true;T({OnPitRoad:true,SessionTime:50.2});
 L({ActivityPhase:715,RejoinCurrentPitPhase:2,PitScreenActive:true,'Pit.EntryAssistActive':false,'Pit.Box.DistanceM':82,'PitExit.TimeToExitSec':19.2,'Pit.FuelControl.SourceText':'PUSH','Pit.FuelControl.Source':0});
 D({StateText:'COLLECTING',StopIndex:2,Valid:false});
 S({Revision:120,Visit:8,State:'APPROACH',RequestState:'ON',RequestedLitres:20,TankLitres:12});
}
function stall(){
 props.SpeedKmh=0;T({SessionTime:51,PlayerCarInPitStall:true,PitstopActive:true,FuelLevel:20});
 L({ActivityPhase:720,RejoinCurrentPitPhase:3,'Pit.Box.Active':true,'Pit.Box.TargetSec':19,'Pit.Box.RemainingSec':11.8,'PitExit.TimeToExitSec':18,'Pit.FuelControl.SourceText':'NORM','Pit.FuelControl.Source':1});
 S({Revision:121,State:'ESTIMATING',TankLitres:20,DeliveredValid:true,DeliveredLitres:8,ProjectionValid:true,RemainingLitres:12,ExitFuelLitres:32,GuidanceRevision:10,
 'ExitMargin.NormStatus':'VALID','ExitMargin.Norm':0,'ExitMargin.SaveStatus':'VALID','ExitMargin.Save':1,'ExitMargin.PushStatus':'VALID','ExitMargin.Push':-1});
}
function flat(){
 T({SessionTime:51.2,FuelLevel:32,PitRepairLeft:0});
 S({Revision:122,State:'IN_BOX',TankLitres:32,DeliveredLitres:20,ProjectionValid:false});
 L({'Pit.Box.RemainingSec':5.2,'PitExit.TimeToExitSec':13.8});
}
function leave(){
 props.SpeedKmh=78;T({SessionTime:52,PlayerCarInPitStall:false,PitstopActive:false});
 L({ActivityPhase:725,RejoinCurrentPitPhase:4,'Pit.Box.Active':false,'PitExit.TimeToExitSec':2.4,'PitExit.Valid':true,'PitExit.ActivePitCycle':true,
 'PitExit.PredictedPositionInClass':8,'PitExit.Ahead.CarNumber':'24','PitExit.Ahead.GapSec':1.1,'PitExit.Behind.CarNumber':'71','PitExit.Behind.GapSec':0.7,'Fuel.Delta.LitresCurrent':0.8});
 S({Revision:123,State:'DEPARTED',RequestState:'UNAVAILABLE',ProjectionValid:false});
 D({'Box.StationarySec':19.4,'Service.FuelAddedLitres':20,'Entry.SummaryText':'ENTRY GOOD (Δ +0.1s)','SummaryText':'ENTRY GOOD (Δ +0.1s) | BOX MAND REPAIR (Δ +0.4s) | SVC | STRATEGY PENDING','Service.TyreChangeCount':4});
 G({Revision:11,Tank:32,'Runtime.Norm.CurrentStatus':'VALID'});
}
function out(){
 props.IsInPitLane=false;props.PitLimiterOn=false;
 T({SessionTime:53,OnPitRoad:false});L({RejoinCurrentPitPhase:5,ActivityPhase:730,PitScreenActive:false});
 D({StateText:'LANE_EXIT'});overlay(113);
 T({SessionTime:54});L({RejoinCurrentPitPhase:0,ActivityPhase:400});D({StateText:'AWAITING_OUT_LAP'});overlay(113);
}
function finish(delta=-0.6){
 T({SessionTime:55});L({ActivityPhase:300});
 D({Valid:true,StateText:'FINAL',AgeSec:0,'Timing.LossSource':'dtl','Timing.ActualTotalLossSec':42.6+delta,'Timing.PredictedTotalLossSec':42.6,'Timing.LossDeltaSec':delta});
}
function full(){init();lane();overlay(113);stall();overlay(113);flat();overlay(113);leave();overlay(113);out();finish()}
// Record native rectangles and text from each saved item in draw order.
const frames={};
function render(name,index=26) {
 const list=[];
 function draw(items,ox=0,oy=0,scale=1){
  for(const x of items){
   if(['Full Screen Alerts','Display.Dimmer','DarkMode'].includes(x.Name)||x.$type.includes('ButtonItem'))continue;
   if(!read(x,'Visible'))continue;
   if(x.Childrens){draw(x.Childrens,ox,oy,scale);continue}
   let l=ox+scale*read(x,'Left'),t=oy+scale*read(x,'Top'),w=scale*read(x,'Width'),h=scale*read(x,'Height');
   assert(l>=0&&l+w<=1060.001&&t>=0&&t+h<=540.001&&w>0&&h>0,name+' '+x.Name+' '+[l,t,w,h]);
   if(x.FileName){
    const widget=definitions[x.FileName.replace(/\.djson$/,'')],s=x.AutoSizeScale||1;
    assert(Math.abs(widget.BaseWidth*s*scale-w)<0.01&&Math.abs(widget.BaseHeight*s*scale-h)<0.01,x.Name);
    draw(widget.Screens[0].Items,l,t,scale*s);continue
   }
   let border=x.BorderStyle||{};
   list.push([x.Name,l,t,w,h,read(x,'BackgroundColor'),border.BorderColor,border.BorderTop*scale||0,border.RadiusTopLeft*scale||0,read(x,'Text')??'',read(x,'TextColor'),x.FontSize*scale||0,x.HorizontalAlignment]);
  }
 }
 draw(pages[index].Items);
 frames[name]=list;
}
init();test(overlay(26),true,'entry');render('01-pre');
test(active(26).length,6);test(active(6),[]);test(show('Delta.Row'),'NORM');test(show('Delta.Litres'),'+1.6 L');
L({'Debug.Host.CommandEligible':false,'Fuel.Refuel.Valid':false});G({State:'UNAVAILABLE'});T({dpAutoFuel:null});
render('01b-off');test(active(26),[]);
init();lane();render('02-lane');test(show('Delta.Litres'),'−1.2 L');test(show('Exit.Tag','Top')+11.5,80+13*19.2);
S({RequestedLitres:24,TankLitres:32});T({PitSvFuel:24,FuelLevel:32});L({'Fuel.Pit.TankSpaceAvailable':18,'Pit.FuelControl.SourceText':'NORM','Fuel.Delta.LitresWillAdd':-2.4});render('02b-over');
S({RequestedLitres:18});T({PitSvFuel:18});L({'Pit.FuelControl.SourceText':'SAVE','Pit.Command.FuelSetMaxToggleState':true});render('02c-max');test(show('Delta.Status'),'DEG');test(show('Max.Lower'),'—');
init();lane();overlay(113);stall();overlay(113);render('03-rise');test(active(26),['Close.Tap']);
test(show('Delta.Litres'),'0.0 L');test(show('Added.Litres'),'8.0 L');test(show('ToGo.Litres'),'12.0 L');test(show('Tank.WillAdd','Text',gauge),'32.0 L');
flat();render('04-flat');test(show('ToGo.Litres'),'—');test(show('Delta.Litres'),'—');test(show('Added.Litres'),'20.0 L');test(show('Volume.Service','Visible',gauge),false);
T({SessionTime:51.3,PitRepairLeft:6.5,PitOptRepairLeft:10});render('warm');show('Mandatory.Running','Visible');show('Optional.Running','Visible');
T({SessionTime:51.4,PitRepairLeft:6.4});L({'Pit.Box.RemainingSec':16.4,'PitExit.TimeToExitSec':24});render('04b-mand');test(show('Mandatory.Running','Visible'),true);
T({SessionTime:51.5,PitRepairLeft:0,PitOptRepairLeft:7.8});L({'Pit.Box.RemainingSec':7.8,'PitExit.TimeToExitSec':16});render('04c-opt');test(show('Optional.Running','Visible'),true);
test(show('Box.Title'),'OPTIONAL REPAIR','independent repair title');test(show('Box.Title','TextColor'),'#FFFFC452','independent repair colour');
T({SessionTime:51.6,PitOptRepairLeft:0});L({'Pit.Box.RemainingSec':0,'PitExit.TimeToExitSec':7.8});render('04d-done');test(show('Optional.Running','Visible'),false);
leave();overlay(113);render('warm');delete frames.warm;test(show('Delta.Litres'),'—');G({Revision:12});render('05-exit');test(show('Delta.Litres'),'+0.8 L');test(show('Immediate','Visible'),true);
out();test(overlay(26),false);finish();test(overlay(113),true);render('06-fast',113);test(show('delta.Note','Text',pages[113].Items),'QUICKER');
finish(0.6);render('06b-slow',113);finish(0);render('06c-equal',113);test(show('delta.Note','Text',pages[113].Items),'ON PLAN');
D({'Timing.LossSource':'unavailable','Timing.ActualTotalLossSec':0,'Service.FuelAddedLitres':0,'Entry.SummaryText':'ENTRY GOOD (Δ +0.0s)','SummaryText':'ENTRY GOOD (Δ +0.0s) | BOX PENDING | SVC | STRATEGY PENDING'});
render('07-missing',113);test(show('delta.Time','Text',pages[113].Items),'—');
init();lane();slot(1,-0.5,'123456789');slot(2,-0.65,'4');slot(3,-2.75,'404');slot(4,-2.76,'899');slot(5,-25,'88');L({'PitExit.TimeToExitSec':25});render('08-crowded');
test(show('Traffic.Status'),'+2 CLOSE');test(show('Car.1'),'#123…');
init();L({MsgDashShowPitScreen:false});render('09-manual',7);
init();lane();stall();for(const k of Object.keys(props))if(k.includes('Fuel.Service.'))delete props[k];render('10-baseline');
test(show('Added.Litres'),'—');test(show('Tank.Level','Text',gauge),'20.0 L');
init();lane();T({PlayerCarInPitStall:true});L({RejoinCurrentPitPhase:5});render('11-linger');test(active(26),['Close.Tap']);
// Navigation, bounds and positive gates. Never interpret a TriggerAction.
const hit=(b,c)=>b.Left<c.Left+c.Width&&b.Left+b.Width>c.Left&&b.Top<c.Top+c.Height&&b.Top+b.Height>c.Top;
const buttons=items=>expand(items).filter(x=>x.$type.includes('ButtonItem,'));
const rootGuards=pages.filter(s=>!s.IsOverlayLayer).flatMap(s=>buttons(s.Items));
for(const j of [6,7,26]){
 let taps=buttons(pages[j].Items);
 for(let x of taps){
  test(x.SimulateKey,false);test(x.TriggerSimHubInputName,'');test(x.TriggerControlMapperRoleName,'');
  test(Boolean(x.TriggerAction),!x.Behavior);test(x.IsEnabled,false);test(x.Visible,false);
  test(taps.filter(y=>hit(x,y)).length,1);
  if(x.TriggerAction.startsWith('LalaLaunch.Pit.'))test([x.Width,x.Height],[170,170]);
 }
 for(let [x,y] of [[728,85],[8,285],[368,285],[728,285]])test(taps.some(t=>hit(t,{Left:x,Top:y,Width:170,Height:170})),false);
}
test(buttons(panel).length,0);test(buttons(gauge).length,0);test(buttons(pages[113].Items).length,0);
for(const shared of [12,13,35,36,37]){
 init();const widget=pages[shared].Items.find(x=>x.FileName||x.Name.startsWith('ModalCover.'));
 test(read(widget,'Visible'),false,widget.Name)
}
function covered(){
 for(const b of rootGuards){
  const k=['Visible','IsEnabled'].find(q=>b.Bindings?.[q]?.Formula?.Expression?.includes('function cover('));
  assert(k,b.Name+' lacks cover');test(read(b,k),false,b.Name+' behind overlay');
 }
}
init();covered();
for(const j of [6,7]){
 L({MsgDashShowPitScreen:false});test(active(j).length,10);
 let nav=buttons(pages[j].Items).filter(x=>x.Behavior).map(x=>pages.findIndex(s=>s.ScreenId===x.Behavior.Settings.ScreenId));
 test(nav,j===6?[29,4,28,0]:[31,5,30,1],'manual navigation');
}
init();overlay(26);T({OnPitRoad:true,SessionTime:50.1});props.IsInPitLane=true;L({RejoinCurrentPitPhase:2});test(overlay(26),true,'bridge');
T({SessionTime:50.27});test(overlay(26),false,'no infinite bridge');
init();overlay(26);L({RejoinCurrentPitPhase:0});test(overlay(26),false,'abort');
L({PitScreenActive:true,PitScreenMode:'manual'});test(overlay(26),true);test(active(26).includes('Close.Tap'),true);
init();lane();test(overlay(26),true);L({PitScreenActive:false});test(overlay(26),false,'dismiss');
init();lane();L({RejoinAlertReasonCode:60});test(overlay(26),false);test(active(26),[]);covered();
L({MsgDashShowRejoinAssist:false});test(overlay(26),true);L({MsgDashShowTraffic:false,MsgDashShowPitBoxAssist:false});
test(show('Physical','Visible'),false);test(show('Assist.Value'),'—');
init();L({MsgDashShowPitEntryAssist:false});test(show('Entry','Visible'),false);
init();lane();props.SpeedKmh=84;test(active(26),[]);covered();
init();L({LaunchModeActive:true,MsgDashShowLaunchScreen:true});test(overlay(26),false);covered();
init();lane();stall();covered();leave();test(active(26),['Close.Tap']);
for(const bad of [{'Debug.Host.CommandEligible':false},{'Debug.Host.CommandEligible':null},{'Debug.Host.Mode':'Replay'},
 {'Debug.Host.CallbackMode':'Record'},{'Debug.Host.ManagerMode':null},{'Debug.Host.Replay':true},{'Debug.Host.IsGameReplay':true},
 {'Debug.Host.IsReplayPlaying':null},{'Debug.Host.Samples':false},{'RE.Valid':false},{'RE.Driving':false},{'Fuel.ObserverUnavailable':true},
 {'RaceFinish.PlayerSnapshotActive':true},{'Pit.Command.Active':true},{'Pit.Box.BrakeNow':true},{'Pit.Box.Active':true},{'OfflineDataModule':true}]){
 init();L(bad);test(active(26),[],JSON.stringify(bad));
}
init();L({'Debug.Host.Mode':'Record','Debug.Host.CallbackMode':'Record','Debug.Host.ManagerMode':'Record'});test(active(26).length,6);
for(const bad of [{OnPitRoad:true},{PitstopActive:true},{PitstopActive:null},{PlayerCarInPitStall:true},{IsReplayPlaying:null},{IsReplayPlaying:true}]){
 init();T(bad);test(active(26),[],JSON.stringify(bad))
}
init();T({dpAutoFuel:null});test(active(26),['TyreMode.Tap','FastRepair.Tap']);
init();T({dpFuelFill:false});test(show('Request.Value'),'OFF');test(active(26).length,4);
T({dpFuelFill:true,PitSvFuel:0});test(show('Request.Value'),'0.0 L');
init();L({'Fuel.Pit.TankSpaceAvailable':0});test(show('Space.Value'),'0.0 L');
L({'Pit.FuelControl.SourceText':'unexpected'});test(show('Delta.Litres'),'—');test(show('Delta.Row'),'—');
init();lane();stall();
for(let [src,expected] of [['PUSH','−1.0 L'],['SAVE','+1.0 L'],['STBY','0.0 L']]){
 L({'Pit.FuelControl.SourceText':src});test(show('Delta.Litres'),expected);
}
S({'ExitMargin.Norm':-0.01});test(show('Delta.Litres'),'−<0.1 L');
S({'ExitMargin.Norm':NaN});test(show('Delta.Litres'),'—');
S({'ExitMargin.Norm':2,GuidanceRevision:9});test(show('Delta.Litres'),'—');test(show('Added.Litres'),'8.0 L');
S({GuidanceRevision:10,'ExitMargin.NormStatus':'UNAVAILABLE'});test(show('Delta.Litres'),'—');
S({'ExitMargin.NormStatus':'VALID',DeliveredLitres:0});test(show('Added.Litres'),'0.0 L');
S({DeliveredValid:false});test(show('Added.Litres'),'—');test(show('Delta.Litres'),'—');test(show('ToGo.Litres'),'—');
S({DeliveredValid:true});T({dpAutoFuel:null});test(show('ToGo.Litres'),'—');test(show('Delta.Litres'),'—');
T({dpAutoFuel:false});S({RequestState:'OFF'});test(show('Requested.Litres'),'OFF');test(show('ToGo.Litres'),'—');
S({RequestState:'ON',RequestedLitres:31,ProjectionValid:false});test(show('Requested.Litres'),'31.0 L');test(show('ToGo.Litres'),'—');test(show('Volume.Service','Visible',gauge),false);
S({State:'IN_BOX',DeliveredLitres:0,RequestState:'OFF'});test(show('Added.Litres'),'0.0 L');test(show('Tyres.Proof'),'FITTED   —');
T({PitRepairLeft:3,SessionTime:52});test(show('Mandatory.Running','Visible'),false);
T({PitRepairLeft:3,SessionTime:52.1});test(show('Mandatory.Running','Visible'),false);
T({PitRepairLeft:2.9,SessionTime:52.2});test(show('Mandatory.Running','Visible'),true);
T({PitRepairLeft:0,SessionTime:52.3});test(show('Mandatory.Running','Visible'),false);
init();lane();stall();
for(const path of ['LalaLaunch.Fuel.Service.Revision','LalaLaunch.Fuel.Guidance.Revision']){
 let v=props[path];
 Object.defineProperty(props,path,{configurable:true,get:()=>++v});test(show('Delta.Litres'),'—','torn '+path);
 if(path.includes('.Service.'))test(show('Added.Litres'),'—');
 Object.defineProperty(props,path,{configurable:true,writable:true,value:path.includes('.Service.')?121:10});
}
init();lane();L({'PitExit.TimeToExitSec':26});test(show('Marker','Visible'),false);test(show('Beyond','Visible'),true);
L({'PitExit.TimeToExitSec':0,'Car.Valid':false});test(show('Marker','Visible'),false);test(show('Traffic.Status'),'—');
init();lane();L({RejoinCurrentPitPhase:6});test(active(26),['Close.Tap']);test(show('Check','Visible'),true);
leave();D({'Box.StationarySec':0});test(show('Immediate','Visible'),false);
init();lane();stall();flat();leave();test(show('Delta.Litres'),'—');G({Revision:13,Tank:12});test(show('Delta.Litres'),'—');
init();lane();overlay(113);L({RejoinCurrentPitPhase:5});T({PlayerCarInPitStall:true});overlay(113);
for(const k of ['Added.Litres','ToGo.Litres','Immediate'])test(show(k,'Visible'),false);
stall();S({DeliveredLitres:0});overlay(113);test(show('Added.Litres','Visible'),false,'#1082 lingering exit');
leave();D({'Service.FuelAddedLitres':0});test(show('Immediate','Visible'),false);overlay(113);out();finish();test(overlay(113),false);
full();test(overlay(113),true);covered();D({AgeSec:4.999});test(overlay(113),true);D({AgeSec:5});test(overlay(113),false);D({AgeSec:0});test(overlay(113),false);
full();L({RejoinAlertReasonCode:60});test(overlay(113),false);D({AgeSec:2});L({RejoinAlertReasonCode:0});test(overlay(113),true);
D({AgeSec:1});test(overlay(113),false,'age rollback');
full();L({'Pit.Command.Active':true});test(overlay(113),false);D({AgeSec:6});L({'Pit.Command.Active':false});test(overlay(113),false);
init();finish();test(overlay(113),false);test(overlay(113),false,'retained FINAL');
for(const bad of [{'RE.Valid':false},{'RE.ActiveUserID':22},{'RE.Generation':3},{'Pit.Debrief.StopIndex':3},{MsgDashShowPitScreen:false},{'Debug.Host.Samples':false}]){
 full();test(overlay(113),true);let old={...props};L(bad);test(overlay(113),false);props=old;test(overlay(113),false,'no stale resume');
}
full();test(overlay(113),true);T({SessionTime:1});test(overlay(113),false);
full();test(overlay(113),true);lane();D({StopIndex:3});S({Visit:9});T({SessionTime:56});test(overlay(113),false);
stall();T({SessionTime:57});overlay(113);leave();T({SessionTime:58});overlay(113);props.IsInPitLane=false;
T({SessionTime:59,OnPitRoad:false});L({RejoinCurrentPitPhase:0,PitScreenActive:false});D({StateText:'AWAITING_OUT_LAP'});overlay(113);
finish();T({SessionTime:60});test(overlay(113),true,'next stop');
// All changed report and contact formulas must also evaluate with absent properties.
for(const missing of [true,false]){
 init();if(missing)props={};
 for(const items of [panel,gauge,...[6,7,26,29,31,113].map(j=>pages[j].Items),rootGuards]){
  for(const x of expand(items))for(const k of Object.keys(x.Bindings||{})){
   if(x.Bindings[k].Formula.Interpreter!==1)continue;
   const v=read(x,k);
   assert(v!==undefined&&!(typeof v==='number'&&!Number.isFinite(v)),x.Name+' '+k);
  }
 }
}
init();props['DataCorePlugin.GameData.ReplayMode']=true;test(active(26),[]);
init();lane();stall();L({'Fuel.MaxTank':null});test(show('Tank.Level','Text',gauge),'20.0 L');test(show('Volume.Service','Visible',gauge),false);
init();lane();stall();flat();leave();render('stale');G({Revision:12,Tank:28});test(show('Delta.Litres'),'—','post-stop unmatched tank');
init();lane();stall();T({dpAutoFuel:true});test(show('Volume.Service','Visible',gauge),false);test(show('Delta.Litres'),'—');
init();lane();stall();T({PitstopActive:false});test(active(26),['Close.Tap']);
init();lane();stall();L({'Pit.Box.Active':false});test(show('Clock.Remaining'),'—');
init();lane();S({Visit:0});test(show('Request.Value'),'—');
init();lane();stall();S({ProjectionValid:false,DeliveredValid:false,Visit:0});test(show('Added.Litres.Missing','Visible'),true);
init();lane();D({StateText:'EMPTY'});leave();D({StateText:'EMPTY'});test(show('Immediate','Visible'),false);
init();L({RejoinCurrentPitPhase:5});test(overlay(26),false);L({RejoinCurrentPitPhase:1});test(overlay(26),false,'limiter still on after exit');
init();lane();overlay(113);leave();overlay(113);out();finish();test(overlay(113),false,'drive through');
init();lane();slot(1,-1,'WWWWWWWWW');slot(2,-12,'WWW');slot(3,4,'skip');slot(4,null,'skip');slot(5,-28,'skip');L({'PitExit.TimeToExitSec':27});
render('12-beyond');test(show('Slot.3','Visible'),false);
init();T({PitSvFuel:112.9,FuelLevel:108.8,FastRepairAvailable:false});L({'Fuel.Delta.LitresWillAdd':-103.8,'Pit.FuelControl.ModeText':'AUTO','Pit.FuelControl.Mode':2,'Pit.EntryDistanceToLine_m':1234});
render('13-large');
init();lane();stall();T({FuelLevel:110.3,PitRepairLeft:535.5,PitOptRepairLeft:87.2});L({'Pit.Box.RemainingSec':545.2,'Fuel.MaxTank':140});S({RequestedLitres:123.4,TankLitres:110.3,DeliveredLitres:102.7,RemainingLitres:20.7,ExitFuelLitres:131});
render('14-long');
init();lane();L({'Pit.Command.Active':true,'Pit.Command.DisplayText':'CHECK NATIVE SETTINGS   /   COMMAND NOT CONFIRMED'});render('15-feedback');test(active(26),['Close.Tap']);
for(const k of ['MAX','ZERO']){
 init();
 const n='Inactive.Next.'+k;
 for(const state of [null,false,true]){
  L({'Pit.Command.FuelSetMaxToggleState':state});test(show(n,'Visible'),false);
 }
 const art=leaf(panel,n).Childrens;
 test(buttons(art).length,0);test(art.find(x=>x.Name.endsWith('Lower')).Text,k);
 test(art.find(x=>x.Name.endsWith('Top')).Text,k==='MAX'?'ZERO':'MAX');
}
for(const j of [4,5,16,19]){
 init();finish();
 for(const n of ['Feedback','Feedback.Message']){
  const leafNode=leaf(pages[j].Items,n);
  test(JSON.stringify(leafNode.Bindings).includes('Pit.Debrief.AgeSec'),false);
  for(const k of Object.keys(leafNode.Bindings))read(leafNode,k);
 }
}
init();lane();stall();L({'Pit.Box.TargetSec':0});test(show('Clock.Remaining'),'—');
const contract=['Revision','Visit','State','TankLitres','RequestState','RequestedLitres','DeliveredValid','DeliveredLitres','ProjectionValid','RemainingLitres','ExitFuelLitres','GuidanceRevision',...['Push','Norm','Save'].flatMap(row=>['ExitMargin.'+row,'ExitMargin.'+row+'Status'])];
const prefixService='LalaLaunch.Fuel.Service.';
test([...observed].filter(k=>k.startsWith(prefixService)).sort(),contract.map(k=>prefixService+k).sort(),'all 18 service names');
fs.writeFileSync("Observed.txt",[...observed].sort().join("\n")+"\n");
delete frames.stale;
fs.writeFileSync('frames.json',JSON.stringify(frames));
console.log('FINAL PASS',checks,'assertions,',calls,'JS evaluations,',cache.size,'distinct executed expressions,',Object.keys(frames).length,'synthetic frames.');
