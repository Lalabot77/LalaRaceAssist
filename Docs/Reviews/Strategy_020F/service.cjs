// No host, action invocation or simulated input. Supply individual provider publications.
const view=p=>S(prefix('Display.',p)), maxView=p=>L(prefix('Pit.FuelControl.MaxZero.',p));
function approach(visit=0,strategy='STBY'){
 view({Revision:91,Visit:visit,Strategy:strategy,Delivery:'BEFORE',Basis:'WILL_ADD',GuidanceRevision:10,
       DeltaStatus:'VALID',DeltaLitres:20.6,RequestState:'ON',RequestedLitres:20,SpaceLitres:18.3,
       CapacityStatus:'VALID',ComparisonValid:true,ExceedsCapacity:true,ExcessLitres:1.7,ObservedRise:false});
}
function rising(){
 init();lane();stall();
 view({Revision:92,Visit:8,Strategy:'NORM',Delivery:'RISING',Basis:'ESTIMATE',GuidanceRevision:10,
       DeltaStatus:'VALID',DeltaLitres:0,ObservedRise:true});
}
function boxValues(request,added,remaining,margin){
 test(show('Requested.Litres'),request);
 test(show('Added.Litres'),added);
 test(show('Added.Litres','Visible'),true);
 test(show('ToGo.Litres'),remaining);
 test(show('Delta.Litres'),margin);
}
for(const j of [6,7,26]){
 init();L({MsgDashShowPitScreen:j===26});
 const enabled=()=>active(j).includes('MaxZero.Tap');
 const offer=(state,next)=>maxView({State:state,Next:next,Eligible:true,Pending:false,Reason:'READY',Outcome:'IDLE'});
 test(enabled(),false);
 for(const [state,next] of [['ZERO','MAX'],['INTERMEDIATE','MAX'],['MAX','ZERO']]){
  offer(state,next);
  for(const raw of [0,20,99,null]){
   T({PitSvFuel:raw});test(enabled(),true);
   for(const k of ['MAX','ZERO'])test(show('Inactive.Next.'+k,'Visible'),k===next);
  }
 }
 for(const patch of [{Next:'MAX'},{Pending:true},{Reason:'STALE'},{State:'AMBIGUOUS'},{Eligible:false},{Outcome:'PENDING'},
                    ...['State','Next','Eligible','Pending','Reason','Outcome'].map(k=>({[k]:null}))]){
  offer('MAX','ZERO');maxView(patch);test(enabled(),false);
  for(const k of ['MAX','ZERO'])test(show('Inactive.Next.'+k,'Visible'),false);
 }
 for(const patch of [{'Pit.FuelControl.Mode':2},{'Pit.FuelControl.ModeText':'AUTO'},{'Debug.Host.CommandEligible':false},
                    {'Pit.Command.Active':true},{'Debug.Host.Replay':true},{'RejoinAlertReasonCode':60}]){
  offer('ZERO','MAX');let prev={...props};L(patch);test(enabled(),false);props=prev;
 }
 T({dpAutoFuel:null});test(enabled(),false);T({dpAutoFuel:false});
 lane();stall();test(enabled(),false);leave();test(enabled(),false);
}
init();approach();
test(show('Delta.Row'),'NORM');test(show('Delta.Litres'),'+20.6 L');test(show('Request.Value'),'20.0 L');
test(show('Space.Label'),'SPACE 18.3 L');test(show('Space.Value'),'OVER 1.7 L');
test(show('Space.Value','TextColor'),'#FFFF5963');render('lime');
G({State:'STALE'});test(show('Delta.Litres'),'—');test(show('Space.Value'),'OVER 1.7 L');
G({State:'READY'});view({CapacityStatus:'DEGRADED',DeltaStatus:'DEGRADED'});
test(show('Space.Label'),'EST SPACE 18.3 L');test(show('Delta.Status'),'DEG');
view({ExcessLitres:0.001});test(show('Space.Value'),'OVER <0.1 L');
view({ComparisonValid:false});test(show('Space.Value'),'18.3 L');test(show('Delta.Litres'),'—');
view({ComparisonValid:true,ExceedsCapacity:false,ExcessLitres:0,SpaceLitres:20});
test(show('Space.Value'),'20.0 L');view({RequestedLitres:0,SpaceLitres:0});
test(show('Space.Value'),'0.0 L');test(show('Request.Value'),'0.0 L');
view({RequestState:'OFF'});test(show('Request.Value'),'OFF');
lane();approach(8,'PUSH');test(show('Space.Value'),'OVER 1.7 L');test(show('Assist.Value'),'82 m');
view({Visit:7});test(show('Space.Value'),'—');test(show('Delta.Litres'),'—');
rising();boxValues('20.0 L','8.0 L','12.0 L','0.0 L');
test(show('Tank.WillAdd','Text',gauge),'32.0 L');test(show('Added.Title'),'ADDED (RISE)');
for(const [src,x,expected] of [['PUSH',-1,'−1.0 L'],['SAVE',1,'+1.0 L'],['STBY',0,'0.0 L'],['NORM',-0.01,'−<0.1 L']]){
 L({'Pit.FuelControl.SourceText':src});test(show('Delta.Litres'),'—');
 view({Strategy:src,DeltaLitres:x});test(show('Delta.Litres'),expected);
 test(show('Delta.Row'),src==='STBY'?'NORM':src);
}
view({GuidanceRevision:9});boxValues('20.0 L','8.0 L','12.0 L','—');
view({Visit:900,GuidanceRevision:10});test(show('Delta.Litres'),'—');test(show('Added.Title'),'ADDED');
rising();T({dpAutoFuel:null});boxValues('20.0 L','8.0 L','—','—');
rising();S({State:'IN_BOX',ProjectionValid:false});view({Delivery:'STEP_GAP',Basis:'UNAVAILABLE',DeltaStatus:'UNAVAILABLE',DeltaLitres:NaN,GuidanceRevision:0,ObservedRise:false});
G({Tank:20,'Runtime.Norm.CurrentStatus':'VALID'});L({'Fuel.Delta.LitresCurrent':-12});
boxValues('20.0 L','8.0 L','—','−12.0 L');test(show('Delta.Title'),'TANK Δ');
G({Tank:19});test(show('Delta.Litres'),'—');test(show('NoForecast','Visible'),true);
for(const n of [21,19,12]){
 S({RequestedLitres:n,DeliveredLitres:9,TankLitres:21});view({Delivery:'WITHDRAWN',ObservedRise:true});
 boxValues(n+'.0 L','9.0 L','—','—');test(show('Added.Title'),'ADDED (RISE)');
}
S({RequestState:'OFF'});boxValues('OFF','9.0 L','—','—');
S({RequestState:'UNAVAILABLE'});boxValues('—','9.0 L','—','—');
S({DeliveredValid:false});boxValues('—','—','—','—');
test(show('Tyres.Proof'),'FITTED   —');
for(const name of ['Requested.Litres','Added.Litres']){
 rising();let reads=0;
 Object.defineProperty(props,'LalaLaunch.Fuel.Service.Revision',{get:()=>++reads===1?120:121});
 test(show(name),name==='Added.Litres'?'8.0 L':'20.0 L');
}
for(const name of ['Revision','Visit','Display.Revision']){
 rising();let tick=1;
 Object.defineProperty(props,'LalaLaunch.Fuel.Service.'+name,{get:()=>tick++});
 test(show('Delta.Litres'),'—');
 if(name!=='Display.Revision')test(show('Added.Litres'),'—');
}
rising();S({RemainingLitres:0,DeliveredLitres:20});test(show('ToGo.Litres'),'0.0 L');
rising();overlay(113);flat();overlay(113);
T({SessionTime:51.3,PitRepairLeft:6.5,PitOptRepairLeft:10});render('warm');
T({SessionTime:51.4,PitRepairLeft:6.4,PitOptRepairLeft:9.9});
test(show('Mandatory.Running','Visible'),true);test(show('Optional.Running','Visible'),true);
T({SessionTime:51.5,PitRepairLeft:0,PitOptRepairLeft:9.8});test(show('Box.Title'),'OPTIONAL REPAIR');
leave();overlay(113);view({Revision:94,Delivery:'SEALED',Basis:'ACTUAL',GuidanceRevision:12,DeltaLitres:0.8});
test(show('Immediate','Visible'),true);test(show('Delta.Litres'),'—');
G({Revision:12});test(show('Delta.Litres'),'+0.8 L');test(show('Delta.Title'),'FUEL Δ');
test([...observed].filter(k=>k.includes('Fuel.Service.Display.')).length,16);
test([...observed].filter(k=>k.includes('FuelControl.MaxZero.')).length,6);
test([...observed].filter(k=>k.includes('Fuel.Service.')).length,27);
