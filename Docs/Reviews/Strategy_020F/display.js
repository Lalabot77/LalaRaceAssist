// Each native binding includes only its own dependencies. No inter-item cache.
function V(k){return S('Display.'+k)}
function supported(s){return s==='VALID'||s==='DEGRADED'}
function joined(a,v,r){
 if(a===1)return v===0;
 return rev(r)&&rev(v)&&v===S('Visit')&&r===S('Revision')&&safeVisit()
}
function preview(){
 var d=V('Revision'),r=S('Revision'),a=stage(),v=V('Visit');
 if(!rev(d)||(a!==1&&a!==2)||V('Delivery')!=='BEFORE'||!no(T('PitstopActive'))||!no(L('Pit.Box.Active')))return null;
 var kind=V('RequestState'),request=V('RequestedLitres'),space=V('SpaceLitres'),status=V('CapacityStatus');
 var valid=yes(V('ComparisonValid')),over=yes(V('ExceedsCapacity')),extra=V('ExcessLitres');
 if(!joined(a,v,r)||d!==V('Revision'))return null;
 var known=supported(status)&&ok(space),warn=known&&valid&&over&&kind==='ON'&&ok(request)&&pos(extra);
 return {request:kind==='OFF'?'OFF':kind==='ON'?amount(request):'—',
         space:known?amount(space):'—',weak:status==='DEGRADED',over:warn?amount(extra):''}
}
function selected(){
 var d=V('Revision'),s=V('Strategy');
 if(!rev(d)||s!==L('Pit.FuelControl.SourceText')||d!==V('Revision'))return '';
 return s==='STBY'?'NORM':['NORM','PUSH','SAVE'].indexOf(s)>=0?s:''
}
function balance(){
 var r=G('Revision'),d=V('Revision'),sr=S('Revision'),v=V('Visit'),a=stage(),row=selected();
 // Preserve the 007C dispute witnesses even on a suppressed transition frame.
 var clear=safeVisit(),sane=cleanStop();
 if(!rev(d)||!rev(r)||!row||a<1||a>4||(a>1&&!clear))return null;
 var basis=V('Basis'),delivery=V('Delivery'),status=V('DeltaStatus'),x=V('DeltaLitres'),gr=V('GuidanceRevision');
 var title='EST. FUEL Δ';
 if(a<=2){
  if(delivery!=='BEFORE'||basis!=='WILL_ADD'||!yes(V('ComparisonValid'))||!no(T('PitstopActive'))||!no(L('Pit.Box.Active')))return null
 }else if(a===3){
  if(basis==='ESTIMATE'){
   if(delivery!=='RISING'||!yes(V('ObservedRise'))||!forecast())return null
  }else{
   // A matched on-board balance is useful between steps. Never call it an exit estimate.
   var tank=S('TankLitres');
   if(basis!=='UNAVAILABLE'||S('State')!=='IN_BOX'||!no(S('ProjectionValid'))||
      ['WAITING','STEP_GAP','WITHDRAWN','UNKNOWN'].indexOf(delivery)<0||!ok(tank)||tank!==G('Tank'))return null;
   var name=row==='PUSH'?'Push':row==='SAVE'?'Save':'Norm';
   status=G('Runtime.'+name+'.CurrentStatus');
   x=L('Fuel.Delta.LitresCurrent'+(name==='Norm'?'':name));
   title='TANK Δ'
  }
 }else{
  if(delivery!=='SEALED'||basis!=='ACTUAL'||S('State')!=='DEPARTED'||!yes(S('DeliveredValid'))||!sane||!currentStop())return null;
  title='FUEL Δ'
 }
 if((title!=='TANK Δ'&&gr!==r)||!supported(status)||!num(x)||Math.abs(x)>=1000)return null;
 if(!joined(a,v,sr)||row!==selected()||d!==V('Revision')||!ready(r))return null;
 return {title:title,n:x,weak:status==='DEGRADED'}
}
function forecast(){
 return S('State')==='ESTIMATING'&&yes(S('ProjectionValid'))&&yes(S('DeliveredValid'))&&
  S('RequestState')==='ON'&&no(T('dpAutoFuel'))&&ok(S('RemainingLitres'))&&ok(S('ExitFuelLitres'))
}
function inBox(kind){
 // Keep measurement and current intent independent. Retry a crossed frame once, never a previous visit.
 var v=S('Visit');
 if(!safeVisit()||stage()!==3||!rev(v))return '—';
 for(var i=0;i<2;i++){
  var r=S('Revision'),state=S('State'),text='—';
  if(state==='ESTIMATING'||state==='IN_BOX'){
   if(kind==='added')text=yes(S('DeliveredValid'))?amount(S('DeliveredLitres')):'—';
   if(kind==='request'){
    var k=S('RequestState');
    text=k==='OFF'?'OFF':k==='ON'?amount(S('RequestedLitres')):'—'
   }
   if(kind==='remaining'&&forecast())text=amount(S('RemainingLitres'))
  }
  if(v!==S('Visit'))return '—';
  if(rev(r)&&r===S('Revision'))return text
 }
 return '—'
}
function rise(){
 var d=V('Revision'),r=S('Revision'),v=V('Visit');
 return rev(d)&&stage()===3&&yes(V('ObservedRise'))&&yes(S('DeliveredValid'))&&ok(S('DeliveredLitres'))&&joined(3,v,r)&&d===V('Revision')
}
function M(k){return L('Pit.FuelControl.MaxZero.'+k)}
function offer(){
 var a=stage();
 if((a!==1&&a!==2)||!core()||!no(T('PitstopActive'))||!no(L('Pit.Box.Active'))||!no(L('Pit.Box.BrakeNow'))||
    !no(T('dpAutoFuel'))||!yes(T('dpFuelFill'))||!no(L('Pit.FuelControl.Fault'))||
    L('Pit.FuelControl.Mode')!==1||L('Pit.FuelControl.ModeText')!=='MAN')return '';
 var n=M('Next'),s=M('State'),o=M('Outcome');
 if(!yes(M('Eligible'))||!no(M('Pending'))||M('Reason')!=='READY'||
    ['IDLE','OBSERVED','DENIED','FAILED','UNCONFIRMED'].indexOf(o)<0||
    n!==M('Next')||s!==M('State')||!yes(M('Eligible'))||!no(M('Pending')))return '';
 if(n==='MAX'&&(s==='ZERO'||s==='INTERMEDIATE'))return n;
 return n==='ZERO'&&s==='MAX'?n:''
}
