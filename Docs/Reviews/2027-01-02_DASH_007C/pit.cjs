// Appended to #1086 scenarios in the same sandbox, never sends commands.
function native(checkpoint){
  init();
  props.GameRunning=null;props['DataCorePlugin.GameRunning']=1;
  L({'Debug.Host.CommandEligible':false});
  if(checkpoint!=='entry')lane();
  if(checkpoint==='box')stall();
}
function observe(name){
  const v=overlay(113);
  return {name,overlay:v,age:props['LalaLaunch.Pit.Debrief.AgeSec']};
}
const states=[];
for(const point of ['entry','lane','box']){
  native(point);
  const label=point==='box'?'Stationary':'Approach';
  for(const j of [6,7,26]){
    test(show(label,'Visible'),!legacy);
    test(show('Check','Visible'),legacy);
    test(active(j).filter(x=>!x.includes('Close')&&!['FUEL.Tap','REPORT.Tap','SETTINGS.Tap','RETURN.Tap'].includes(x)),[]);
    const view=pages[j].Items[0];test(view.FileName,'StrategyPit.djson');
  }
  test(overlay(26),!legacy);
  if(point==='box'){
    for(const k of Object.keys(props))if(k.includes('Fuel.Service.'))delete props[k];
    test(show('Stationary','Visible'),!legacy);
    test(show('Delta.Litres'),'—');
    render(legacy?'before':'after');
  }
}
function startBox(){
  init();props.GameRunning=true;props['DataCorePlugin.GameRunning']=1;
  lane();stall();overlay(113);leave();overlay(113);out();
}
startBox();finish();
test(overlay(113),!legacy,'first evaluated sample in box');
full();D({Valid:false});test(overlay(113),false);
D({Valid:true,AgeSec:0.12});test(overlay(113),!legacy,'split FINAL/Valid');
if(!legacy){
  for(const invalid of [0,null,false,undefined,'1']){
    native('box');props.GameRunning=1;props['DataCorePlugin.GameRunning']=invalid;
    test(overlay(26),false);test(show('Check','Visible'),true);
  }
  native('entry');T({OnPitRoad:true});test(active(26),[]);test(show('Check','Visible'),true);
  native('box');props.IsInPitLane=null;test(show('Check','Visible'),true);test(overlay(26),false);
  native('box');L({ActivityPhase:0});test(show('Check','Visible'),true);
  native('entry');L({SessionType:100,ActivityPhase:310,RejoinCurrentPitPhase:0,PitScreenMode:'manual',PitScreenActive:true});
  test(overlay(26),true);test(show('Approach','Visible'),true);
  L({PitScreenActive:false});test(overlay(26),false);
  for(const j of [6,7]){
    test(active(j).sort(),['FUEL.Tap','REPORT.Tap','RETURN.Tap','SETTINGS.Tap']);
    L({'Debug.Host.CommandEligible':true});props['DataCorePlugin.GameData.ReplayMode']=true;
    test(active(j).length,4);
  }
  for(const j of [0,1]){
    native('entry');L({SessionType:430,ActivityPhase:300,RejoinCurrentPitPhase:0});
    test(show('Multi','Visible',pages[j].Items),true);
    lane();overlay(113);stall();overlay(113);leave();overlay(113);out();
    states.push(observe('pending'));finish();
    D({Valid:false});test(overlay(113),false);D({Valid:true,AgeSec:0.05});
    states.push(observe('final'));test(overlay(113),true);
    test(show('Multi','Visible',pages[j].Items),true,'home remains under overlay');
    render('final',113);
    L({RejoinAlertReasonCode:65});D({AgeSec:1});states.push(observe('warning'));test(overlay(113),false);
    L({RejoinAlertReasonCode:0});D({AgeSec:4.999});states.push(observe('clear'));test(overlay(113),true);
    D({AgeSec:5});states.push(observe('expired'));test(overlay(113),false);
    D({AgeSec:0});test(overlay(113),false);
  }
  for(const change of [{'RE.Generation':4},{'RE.Driving':false},{'RE.ActiveUserID':999},{'Pit.Debrief.StopIndex':9}]){
    startBox();const copy={...props};L(change);overlay(113);props=copy;finish();test(overlay(113),false);
  }
  full();T({SessionTime:80});test(overlay(113),false,'hidden gap');
  full();L({LaunchModeActive:true,MsgDashShowLaunchScreen:true});test(overlay(113),false);
  D({AgeSec:5.1});L({LaunchModeActive:false});test(overlay(113),false);
  full();test(overlay(113),true);D({Valid:false});test(overlay(113),false);D({Valid:true});test(overlay(113),false);
  full();test(overlay(113),true);D({AgeSec:5});test(overlay(113),false);
  // Repeating the same completed visit without an EMPTY reset cannot rearm it.
  lane();stall();overlay(113);leave();overlay(113);out();finish();test(overlay(113),false);
  full();memory.clear();test(overlay(113),false,'cannot infer history on reopening');
}
fs.writeFileSync('extra.json',JSON.stringify({states,checks,scenes:legacy?{before:frames.before}:{after:frames.after,final:frames.final}}));
