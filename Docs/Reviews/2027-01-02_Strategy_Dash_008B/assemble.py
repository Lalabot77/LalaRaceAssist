"""Recreate the reviewed DEV package from the immutable #1038 export.

Usage: python assemble.py <005B.simhubdash> <empty-output-directory>
Only the new package is written. No plugin, install path or network access.
"""
import copy, hashlib, json, re, sys, uuid, zipfile
from pathlib import Path
B=Path(sys.argv[1])
if hashlib.sha256(B.read_bytes()).hexdigest()!='7541619f8aae9dbb6ab611cd13439db584e4738ce219f2848aea57c5f39ad832':
 raise ValueError('Expected the pinned Strategy 005B DEV export from #1038')
def get(b):
 z=zipfile.ZipFile(b)
 data={p.replace('\\','/').split('/',1)[-1]:z.read(p) for p in z.namelist()}
 d={f[:-6]:json.loads(v.decode('utf-8-sig')) for f,v in data.items() if f.endswith('.djson')}
 r=next(t for t in d if t.startswith('Lala-Strategy'))
 return data,d,r
data,d,r=get(B)
root=d[r];screens=root['Screens']
def typ(x):return x.get('$type','').split(',')[0].split('.')[-1]
def xy(x):return tuple(x.get(f,0) for f in ('Left','Top','Width','Height'))
def exp(x,k):return x.get('Bindings',{}).get(k,{}).get('Formula',{}).get('Expression','')
def walk(it):
 for x in it:
  yield x
  yield from walk(x.get('Childrens',[]))
R=Path(sys.argv[2])
N='Lala-Strategy 008B DEV'
PKG=R/(N+'.simhubdash')
if PKG.exists():raise FileExistsError(PKG)
R.mkdir(exist_ok=True,parents=True)
uid=lambda name:str(uuid.uuid5(uuid.NAMESPACE_DNS,'Lala-Strategy-008B-'+name))
cp=copy.deepcopy
i=screens[6]['Items']; pre=i[4]['Childrens']; btn=pre[1]['Childrens'][-1]
def formula(s):return {'Interpreter':1,'JSExt':1,'Expression':s}
def bind(x,k,s):
 x.setdefault('Bindings',{})[k]={'Mode':2,'Formula':formula(s)}
 return x
def base(template,name,box):
 x=cp(template)
 for k in ['Bindings','Childrens','Behavior']:x.pop(k,None)
 x.update(Name=name,Left=box[0],Top=box[1],Width=box[2],Height=box[3],Visible=True)
 return x
def group(n,items,test=''):
 x={k:v for k,v in i[4].items() if k not in ('Bindings','Childrens')}
 x.update(Name=n,Visible=not bool(test),Childrens=items)
 return bind(x,'Visible',test) if test else x
bg='#FF06151D'; panel='#FF0D2531';cap='#FF0D3543';edge='#FF276278';cyan='#FF47DFF7';white='#FFF4F9FF';grey='#FFB2C7D3';dim='#FF7D95A5';purple='#FFB9A7FF';green='#FF44E990';red='#FFFF5963';amber='#FFFFC452'
def rect(n,x,y,w,h,c=panel,b=None,radius=9,th=1):
 q=base(i[6],n,(x,y,w,h));q.update(BackgroundColor=c)
 q['BorderStyle']={'BorderColor':b or c,**{'Border'+k:th for k in ('Top','Bottom','Left','Right')},**{'Radius'+k:radius for k in ('TopLeft','TopRight','BottomLeft','BottomRight')}}
 return q
def txt(n,x,y,w,h,label,sz=18,color=white,js='',col='',align=1):
 q=base(i[2],n,(x,y,w,h));q.update(FontSize=sz,Text=label,TextColor=color,HorizontalAlignment=align)
 if js:bind(q,'Text',js)
 if col:bind(q,'TextColor',col)
 return q
def widget(n,file,x,y,w,h,scale=1):
 q=base(pre[0],n,(x,y,w,h))
 q.update(WidgetUniqueInstanceId=uid(n),FileName=file+'.djson',AutoSizeScale=scale,FreezePageChanges=True)
 return q
def touch(n,box,check,act=None,old=None):
 q=base(btn,n,box)
 q.update(TriggerAction=act or '',Visible=False,IsEnabled=False,DisabledOpacity=0)
 if old:q['Behavior']=cp(old['Behavior'])
 for k in ('Visible','IsEnabled'):bind(q,k,check)
 return q
# Inline only the helpers consumed by a binding. No external JS extension.
F={}
def add(name,s):F[name]=s.strip()+'\n'
add('L',"""function L(k){return $prop('LalaLaunch.'+k)}""")
add('T',"""function T(k){return $prop('DataCorePlugin.GameRawData.Telemetry.'+k)}""")
add('yes',"""function yes(x){return x===true||x===1}""")
add('no',"""function no(x){return x===false||x===0}""")
add('num',"""function num(x){return typeof x==='number'&&isFinite(x)}""")
add('ok',"""function ok(x){return num(x)&&x>=0}""")
add('pos',"""function pos(x){return num(x)&&x>0}""")
add('rev',"""function rev(x){return pos(x)&&Math.floor(x)===x&&x<=9007199254740991}""")
add('amount',"""function amount(x){return ok(x)&&x<1000?(x>0&&x<0.05?'<0.1':x.toFixed(1))+' L':'—'}""")
add('secs',"""function secs(x){if(!ok(x)||x>=3600)return '—';if(x>0&&x<0.05)return '<0.1 s';if(x<59.95)return x.toFixed(1)+' s';var a=Math.round(x);return Math.floor(a/60)+':'+('0'+a%60).slice(-2)}""")
add('signed',"""function signed(x,unit){if(!num(x)||Math.abs(x)>=1000)return '—';return (x<0?'−':x>0?'+':'')+(x!==0&&Math.abs(x)<0.05?'<0.1':Math.abs(x).toFixed(1))+unit}""")
add('paint',"""function paint(x,clock){return !num(x)?'#FFB2C7D3':x===0?'#FFF4F9FF':clock?(x<0?'#FF44E990':'#FFFFC452'):(x>0?'#FF44E990':'#FFFF5963')}""")
add('short',"""function short(x,n){return typeof x==='string'&&x.trim()?(x.length>n?x.slice(0,n-1)+'…':x):'—'}""")
add('lane',"""function lane(){return yes(T('OnPitRoad'))&&yes($prop('IsInPitLane'))}""")
add('road',"""function road(){return no(T('OnPitRoad'))&&no($prop('IsInPitLane'))}""")
add('phase',"""function phase(){return L('RejoinCurrentPitPhase')}""")
add('driver',"""function driver(){
 var s=L('SessionType'),a=L('ActivityPhase');
 return yes($prop('GameRunning'))&&yes(L('RE.Valid'))&&yes(L('RE.Driving'))&&yes(L('Debug.Host.Samples'))&&no(L('Fuel.ObserverUnavailable'))&&
 [100,200,300,310,320,400,410,420,430].indexOf(s)>=0&&num(a)&&a>=100&&a<900&&a!==800&&no(L('RaceFinish.PlayerSnapshotActive'))
}""")
add('rejoin',"""function rejoin(){return yes(L('MsgDashShowRejoinAssist'))&&L('RejoinAlertReasonCode')>50&&L('SessionType')!==310}""")
add('higher',"""function higher(){return rejoin()||yes(L('OfflineDataModule'))||(yes(L('LaunchModeActive'))&&yes(L('MsgDashShowLaunchScreen')))}""")
add('warning',"""function warning(){
 if(!yes(L('MsgDashShowPitLimiter')))return false;
 var v=$prop('SpeedKmh'),lim=$prop('PitLimiterOn'),pit=$prop('IsInPitLane'),pct=T('LapDistPct'),b=$prop('DataCorePlugin.GameRawData.SessionData.DriverInfo.DriverPitTrkPct');
 return (yes(pit)&&v>20&&no($prop('DataCorePlugin.GameData.PitLimiterOn')))||
 ((yes(pit)||yes(lim)||yes(L('Pit.EntryAssistActive')))&&v-1>L('Pit.LimiterSpeedKph'))||
 (yes(lim)&&no(pit)&&num(pct)&&num(b)&&pct>b&&pct<b+0.2)
}""")
add('stage',"""function stage(){
 if(!driver())return 0;
 var p=phase(),stall=T('PlayerCarInPitStall');
 if(road()&&no(stall)&&p===1)return 1;
 if(road()&&no(stall)&&p===0)return 1;
 if(!lane())return 0;
 if(p>=6&&p<=9)return 6;
 if(p===3&&yes(stall))return 3;
 if(p===4&&no(stall))return 4;
 if((p===0||p===1||p===2)&&no(stall))return 2;
 return 0
}""")
add('autoPit',"""function autoPit(){
 var t=T('SessionTime'),enabled=yes(L('MsgDashShowPitScreen'))&&driver(),entry=enabled&&road()&&phase()===1;
 var g=L('RE.Generation');
 if(!enabled||!ok(t)||(!lane()&&!entry)||root.gen!==g)root.bridge=null;
 root.gen=g;
 if(entry&&ok(t)&&rev(g)&&!root.postExit)root.bridge=t;
 if(road()&&phase()===5)root.postExit=true;
 if(phase()===0||lane()||!enabled)root.postExit=false;
 if(root.postExit)entry=false;
 var bridge=lane()&&ok(t)&&ok(root.bridge)&&t>=root.bridge&&t-root.bridge<0.25;
 if(yes(L('PitScreenActive'))&&lane())root.bridge=null;
 return enabled&&!higher()&&(entry||bridge||yes(L('PitScreenActive'))&&(lane()||road()&&L('PitScreenMode')==='manual'))
}""")
add('core',"""function core(){
 var mode=L('Debug.Host.Mode');
 return driver()&&yes(L('Debug.Host.CommandEligible'))&&(mode==='Live'||mode==='Record')&&mode===L('Debug.Host.ManagerMode')&&mode===L('Debug.Host.CallbackMode')&&
 no($prop('DataCorePlugin.GameData.ReplayMode'))&&no(L('Debug.Host.Replay'))&&no(L('Debug.Host.IsGameReplay'))&&no(L('Debug.Host.IsReplayPlaying'))&&no(T('IsReplayPlaying'))&&
 !higher()&&!warning()&&L('ActivityPhase')!==850&&no(L('Pit.Command.Active'))
}""")
add('can',"""function can(k){
 var a=stage(),m=L('Pit.FuelControl.Mode'),fill=T('dpFuelFill');
 if((a!==1&&a!==2)||!core()||!no(T('PitstopActive'))||!no(L('Pit.Box.Active'))||!no(L('Pit.Box.BrakeNow')))return false;
 if(k==='TyreMode')return [0,1,2,3].indexOf(L('Pit.TyreControl.Mode'))>=0&&no(L('Pit.TyreControl.Fault'));
 if(k==='FastRepair')return (yes(T('FastRepairAvailable'))||pos(T('FastRepairAvailable')))&&(yes(T('dpFastRepair'))||no(T('dpFastRepair')));
 if(!no(T('dpAutoFuel'))||!no(L('Pit.FuelControl.Fault')))return false;
 if(k==='Mode')return [0,1,2].indexOf(m)>=0&&['OFF','MAN','AUTO'][m]===L('Pit.FuelControl.ModeText');
 if(k==='Source')return (m===1||m===2)&&row()!==''&&[0,1,2,4].indexOf(L('Pit.FuelControl.Source'))>=0;
 if(k==='Remove1l'||k==='Add 1l')return m===1&&yes(fill)&&ok(T('PitSvFuel'));
 return false
}""")
add('row',"""function row(){var s=L('Pit.FuelControl.SourceText');return s==='STBY'||s==='NORM'?'Norm':s==='PUSH'?'Push':s==='SAVE'?'Save':''}""")
add('G',"""function G(k){return L('Fuel.Guidance.'+k)}""")
add('S',"""function S(k){return L('Fuel.Service.'+k)}""")
add('D',"""function D(k){return L('Pit.Debrief.'+k)}""")
add('ready',"""function ready(r){return rev(r)&&r===G('Revision')&&G('State')==='READY'}""")
add('safeVisit',"""function safeVisit(){
 var v=S('Visit'),p=phase(),f=T('PlayerCarInPitStall');
 if(!driver()||!rev(v)){root.visitKey=null;return false}
 if(root.visitKey!==v){root.visitKey=v;root.disputed=false}
 if(lane()&&(p===5||yes(f)&&p!==3))root.disputed=true;
 return !root.disputed
}""")
add('service',"""function service(key){
 var v=S('Visit'),r=S('Revision'),state=S('State'),a=stage(),x=S(key),req=S('RequestState'),known=yes(S('DeliveredValid')),est=yes(S('ProjectionValid'));
 var usable=safeVisit()&&rev(r)&&rev(v)&&v===S('Visit')&&r===S('Revision');
 if(!usable||!((a===3&&(state==='IN_BOX'||state==='ESTIMATING'))||(a===4&&state==='DEPARTED')||(a===2&&state==='APPROACH')))return null;
 if(key==='DeliveredLitres')return a>=3&&known&&ok(x)?x:null;
 if(key==='RemainingLitres'||key==='ExitFuelLitres')return a===3&&state==='ESTIMATING'&&est&&known&&req==='ON'&&no(T('dpAutoFuel'))&&ok(x)?x:null;
 if(key==='RequestedLitres')return a!==4&&req==='ON'&&ok(x)?x:null;
 if(key==='RequestState')return a===4?null:req;
 return ok(x)?x:null
}""")
add('margin',"""function margin(){
 var r=G('Revision'),m=row(),a=stage(),suffix=m==='Norm'?'':m,status='',x=null,visit=S('Visit'),sr=S('Revision');
 var clear=safeVisit(),sane=cleanStop();if(a!==4||!clear&&rev(visit)){root.leftPoll=null;root.leftStop=null}
 if(a===4&&!sane)return null;
 if(!m||!ready(r))return null;
 if(a===3){
  var state=S('State'),valid=S('ProjectionValid'),gr=S('GuidanceRevision');
  status=S('ExitMargin.'+m+'Status');x=S('ExitMargin.'+m);
  if(!clear||!no(T('dpAutoFuel'))||S('RequestState')!=='ON'||state!=='ESTIMATING'||!yes(valid)||!yes(S('DeliveredValid'))||!rev(sr)||gr!==r||S('GuidanceRevision')!==r||sr!==S('Revision')||visit!==S('Visit'))return null
 }else if(a===1||a===2){
  if(!yes(G('SpaceValid'))||!no(T('PitstopActive'))||!no(L('Pit.Box.Active')))return null;
  status=G('Runtime.'+m+'.WillAddStatus');x=L('Fuel.Delta.LitresWillAdd'+suffix)
 }else if(a===4){
  var id=D('StopIndex');
  if(!currentStop()||!ok(G('Tank'))||G('Tank')!==T('FuelLevel'))return null;
  if(root.leftStop!==id||!rev(root.leftPoll)||r<root.leftPoll){root.leftStop=id;root.leftPoll=r}
  if(r<=root.leftPoll)return null;
  status=G('Runtime.'+m+'.CurrentStatus');x=L('Fuel.Delta.LitresCurrent'+suffix)
 }else return null;
 return row()===m&&ready(r)&&num(x)&&Math.abs(x)<1000&&(status==='VALID'||status==='DEGRADED')?{n:x,weak:status==='DEGRADED'}:null
}""")
add('tank',"""function tank(){
 if(!driver())return null;
 if(stage()===1)return T('FuelLevel');
 var n=service('TankLitres');
 if(!ok(n)&&!rev(S('Revision')))n=T('FuelLevel');
 return ok(n)&&n<1000?n:null
}""")
add('request',"""function request(){
 var v=S('Revision'),kind=service('RequestState'),n=service('RequestedLitres');
 if(stage()===1||stage()===2&&!rev(v)){kind=yes(T('dpFuelFill'))?'ON':no(T('dpFuelFill'))?'OFF':'';n=T('PitSvFuel')}
 else if(v!==S('Revision'))return '—';
 return kind==='OFF'?'OFF':kind==='ON'?amount(n):'—'
}""")
add('tyres',"""function tyres(){
 var names=['LF','RF','LR','RR'],n=0;
 for(var i=0;i<4;i++){var f=T('dp'+names[i]+'TireChange');if(yes(f))n++;else if(!no(f))return '—'}
 return n+' SELECTED'
}""")
add('tyre',"""function tyre(k){var x=T(k);return x===0?'DRY':x===1?'WET':'—'}""")
add('repair',"""function repair(k){
 var x=T(k),t=T('SessionTime'),id=key(),r=root[k];
 if(stage()!==3||!ok(x)||!ok(t)||!id||!yes(T('PitstopActive'))){root[k]=null;return false}
 if(!r||r.id!==id||t<r.t||t-r.t>0.5)r={id:id,t:t,x:x,falling:false};
 else if(t>r.t)r.falling=x>0&&x<r.x;
 r.t=t;r.x=x;root[k]=r;
 return r.falling&&x>0
}""")
add('repairTitle',"""function repairTitle(){
 var mandatory=repair('PitRepairLeft'),optional=repair('PitOptRepairLeft');
 return mandatory?1:optional?2:0
}""")
def js(body):
 # dependency expansion prevents dead helpers at runtime
 known=set()
 def need(t):
  for f in re.findall(r'\b(\w+)\(',t):
   if f in F and f not in known:known.add(f);need(F[f])
 need(body)
 return 'return (function(){\n'+''.join(v for k,v in F.items() if k in known)+body+'\n})();'
def expr(t):return js('return '+t+';')
add('key',"""function key(){
 var g=L('RE.Generation'),u=L('RE.ActiveUserID'),s=T('SessionNum'),id=D('StopIndex');
 return driver()&&rev(g)&&rev(u)&&ok(s)&&rev(id)?[g,u,s,id].join('/'):''
}""")
add('validFinal',"""function validFinal(){
 return D('StateText')==='FINAL'&&yes(D('Valid'))&&ok(D('AgeSec'))&&D('AgeSec')<5
}""")
add('lastStop',"""function lastStop(){
 var k=key(),p=phase(),s=D('StateText'),t=T('SessionTime'),age=D('AgeSec');
 if(!yes(L('MsgDashShowPitScreen'))||!k||k!==root.key||!ok(t)||t<root.time||t-root.time>5||s==='EMPTY'||lane()&&p===5){
  root.key=k;root.step=0;root.time=t;root.bad=lane()&&p===5;root.age=null;return false
 }
 root.time=t;
 if(stage()===3&&s==='COLLECTING'&&!root.bad&&root.step<2&&no(D('Valid'))){root.step=1;return false}
 if(root.step===1&&lane()&&s==='COLLECTING'&&p===4)return false;
 if(!road()||!no(T('PlayerCarInPitStall'))||(p!==0&&p!==5)){root.step=0;return false}
 if((s==='LANE_EXIT'||s==='AWAITING_OUT_LAP')&&(root.step===1||root.step===2)){root.step=2;return false}
 if(!validFinal()||root.step<2||age<root.age||yes(L('PitScreenActive'))){root.step=0;return false}
 root.age=age;root.step=3;
 return !higher()&&!warning()&&!yes(L('Pit.Command.Active'))
}""")
add('cover',"""function cover(){
 var t=T('SessionTime'),enabled=yes(L('MsgDashShowPitScreen'))&&driver();
 if(!enabled||!lane()||!ok(t))root.enter=null;
 else if(yes(L('PitScreenActive')))root.enter=-1;
 else if(root.enter!==-1&&(!ok(root.enter)||t<root.enter))root.enter=t;
 var caution=ok(root.enter)&&t-root.enter<0.25;
 return higher()||autoPit()||caution||warning()||yes(L('MsgDashShowPitScreen'))&&driver()&&road()&&validFinal()
}""")
add('eta',"""function eta(){var v=L('PitExit.TimeToExitSec');return driver()&&lane()&&pos(v)?v:null}""")
add('lim',"""function lim(){var v=$prop('PitLimiterOn');return !yes(L('MsgDashShowPitLimiter'))?'':yes(v)?'LIM ON':no(v)?'LIM OFF':'LIM —'}""")
add('idText',"""function idText(n){return typeof n==='string'&&n.trim()?'#'+short(n.trim(),4):'—'}""")
add('cars',"""function cars(){
 var a=[],z=[],crowd=0;
 if(!yes(L('Car.Valid'))||!yes(L('MsgDashShowTraffic')))return {list:[],note:'—'};
 for(var i=1;i<=5;i++){
  var b='Car.Behind0'+i+'.',v=L(b+'Gap.RelativeSec');
  if(!yes(L(b+'IsValid'))||!num(v)||v>=0||v< -25)continue;
  a.push({t:-v,n:idText(L(b+'CarNumber'))})
 }
 a.sort(function(x,y){return x.t-y.t});
 for(var j=0;j<a.length;j++){
  if(z.length&&a[j].t-z[z.length-1].t<1.95){crowd++;continue}
  z.push(a[j])
 }
 return {list:z,note:crowd?'+'+crowd+' CLOSE':z.length?'BEHIND · SEC':'NO DATA'}
}""")
add('station',"""function station(){var n=D('Box.StationarySec');return pos(n)?secs(n):'—'}""")
add('boxText',"""function boxText(){var s=D('SummaryText');if(typeof s!=='string')return '—';var b=s.split(' | ')[1];return b&&b.indexOf('BOX ')===0?b:'—'}""")
add('entryText',"""function entryText(){var s=D('Entry.SummaryText');return typeof s==='string'&&s.indexOf('ENTRY ')===0?s:'—'}""")
add('count',"""function count(){var n=D('Service.TyreChangeCount');return rev(n)&&n<=4?String(n):'—'}""")
add('timeResult',"""function timeResult(k){
 var a=D('Timing.ActualTotalLossSec'),p=D('Timing.PredictedTotalLossSec'),d=D('Timing.LossDeltaSec'),source=D('Timing.LossSource');
 if(!validFinal())return null;
 if(k==='pred')return pos(p)?p:null;
 if(!pos(a)||(source!=='dtl'&&source!=='direct'))return null;
 return k==='actual'?a:pos(p)&&num(d)?d:null
}""")
add('space',"""function space(){
 var r=G('Revision'),c=G('Capacity'),x=L('Fuel.Pit.TankSpaceAvailable');
 return pos(c)&&ok(x)&&x<=c&&yes(G('SpaceValid'))&&ready(r)?amount(x):'—'
}""")
add('note',"""function note(){
 if(yes(L('Pit.Command.Active')))return short(L('Pit.Command.DisplayText'),46);
 if(stage()===2&&yes(L('MsgDashShowPitBoxAssist'))&&yes(L('Pit.Box.BrakeNow')))return 'BRAKE   /   PIT BOX';
 return ''
}""")
add('currentStop',"""function currentStop(){
 return stage()===4&&key()!==''&&D('StateText')==='COLLECTING'&&pos(D('Box.StationarySec'))
}""")
add('cleanStop',"""function cleanStop(){
 var k=key();
 if(!k)return false;
 if(root.watchKey!==k){root.watchKey=k;root.unsafe=false}
 if(lane()&&phase()===5)root.unsafe=true;
 return !root.unsafe
}""")
# All geometry local to the 1060 x 540 widget except the native tank
def card(n,x,y,w,h,title,b=edge):
 return [rect(n+'.Body',x,y,w,h,panel,b),rect(n+'.Band',x+1,y+1,w-2,31,cap,None,8),txt(n+'.Title',x+3,y+1,w-6,31,title,17,cyan)]
def value(n,x,y,w,h,code,sz=25,c=white,col='',align=1):
 return txt(n,x,y,w,h,'—',sz,c,expr(code),col,align)
def badge(n,x,y,w,title,code,c=white,sz=25):
 return [txt(n+'.Label',x,y,w,24,title,15,grey),value(n+'.Value',x,y+22,w,35,code,sz,c)]
header=[rect('Delta.Body',8,8,365,68,panel),rect('Delta.Rule',8,8,6,68,cyan,None,3),
 txt('Delta.Title',25,12,150,26,'EST. FUEL Δ',15,grey,expr("stage()===4?'FUEL Δ':'EST. FUEL Δ'"),align=0),
 value('Delta.Row',25,35,142,32,"row().toUpperCase()||'—'",21,cyan,align=0),
 txt('Delta.Status',93,38,49,26,'—',14,amber,js("var m=margin();return m&&m.weak?'DEG':'';")),
 txt('Delta.Litres',139,9,220,65,'—',43,white,js("var m=margin();return m?signed(m.n,' L'):'—';"),js("var m=margin();return m&&m.weak?'"+amber+"':paint(m?m.n:null,false);"),2),
 rect('Context',381,8,517,68,panel)]
positions={'Mode':(8,85),'Source':(188,85),'Remove1l':(368,85),'Add 1l':(548,85),'Max':(728,85),'TyreMode':(188,285),'FastRepair':(548,285),'Clear':(728,285)}
def pba(k,title,code='',sz=34,ready=True):
 x,y=positions[k];enabled="can('"+k+"')" if ready else 'false'
 def ink(c,g=dim):return expr(enabled+"?'"+c+"':'"+g+"'") if ready else ''
 q=rect(k+'.Face',x,y,170,170,'#FF11212B','#FF344E5A',10,2)
 if ready:bind(q,'BackgroundColor',ink('#FF103C49' if not code else '#FF183344','#FF11212B'))
 a=[q,group(k+'.Rim',[rect(k+'.Active',x,y,170,170,'#00000000',cyan if not code else '#FF8CAAB9',10,2)],expr(enabled))] if ready else [q]
 if code:
  a+=[txt(k+'.Top',x+3,y+12,164,61,title,19,dim,col=ink(grey)),rect(k+'.Divide',x+16,y+84,138,2,'#FF507181',None,0),value(k+'.Lower',x+3,y+89,164,70,code,sz,dim,ink(cyan))]
 else:a+=[txt(k+'.Label',x+3,y,164,170,title,sz,dim,col=ink(cyan))]
 return a
approach=badge('Request',385,13,147,'MFD REQUEST','request()')+badge('Space',535,13,170,'TANK SPACE','space()')
approach+=[txt('Assist.Label',712,13,181,24,'MFD FILL',15,grey,expr("stage()===2?'TO BOX':'MFD FILL'")),
 value('Assist.Value',712,35,181,35,"stage()===2?(yes(L('MsgDashShowPitBoxAssist'))&&ok(L('Pit.Box.DistanceM'))?Math.round(L('Pit.Box.DistanceM'))+' m':'—'):(yes(T('dpFuelFill'))?'ON':no(T('dpFuelFill'))?'OFF':'—')",25,purple)]
adjust=pba('Remove1l','−1 L',sz=47)+pba('Add 1l','+1 L',sz=47)
approach+=pba('Mode','REFUEL',"short(L('Pit.FuelControl.ModeText'),5)")+pba('Source','STRAT',"row()?L('Pit.FuelControl.SourceText'):'—'")+adjust
approach+=pba('Max','MAX / ZERO',"'—'",33,False)+pba('TyreMode','TYRE',"short(L('Pit.TyreControl.ModeText'),5)")+pba('FastRepair','FAST REPAIR',"yes(T('dpFastRepair'))?'ON':no(T('dpFastRepair'))?'OFF':'—'")+pba('Clear','CLEAR ALL',sz=24,ready=False)
for nextAction,alternate in [('MAX','ZERO'),('ZERO','MAX')]:
 art=pba('Max',alternate,"'"+nextAction+"'",34,False)
 for item in art:
  item['Name']='Preview.'+nextAction+'.'+item['Name']
  if item['Name'].endswith('Lower'):
   item.pop('Bindings',None);item.update(Text=nextAction,TextColor=cyan)
  if item['Name'].endswith('Face'):
   item.update(BackgroundColor='#FF183344');item['BorderStyle']['BorderColor']='#FF8CAAB9'
 approach.append(group('Inactive.Next.'+nextAction,art,'return false;'))
for x,k,title,prop in [(8,'Fitted','ON CAR','PlayerTireCompound'),(368,'Next','MFD NEXT','PitSvTireCompound')]:
 approach += [rect(k+'.Readout',x,285,170,170,'#FF0B212B',None,3),txt(k+'.Title',x,294,170,34,title,17,grey),
 rect(k+'.Tread',x+61,332,48,66,panel,'#FF7297AB',12,2),rect(k+'.Centre',x+83,334,4,62,bg,None,0),
 group(k+'.Dry',[rect(k+'.Line'+str(xx),x+xx,339,2,51,dim,None,0) for xx in [70,98]],expr("tyre('"+prop+"')==='DRY'")),
 group(k+'.Wet',[rect(k+'.Groove'+str(xx)+'.'+str(yy),x+xx,yy,13,3,cyan,None,1) for xx in [67,90] for yy in range(341,394,12)],expr("tyre('"+prop+"')==='WET'")),
 value(k+'.Compound',x,399,170,42,"tyre('"+prop+"')",28)]
approach+=[rect('Capacity.Reserved',8,465,890,67,panel)]
approach+=badge('Tank',10,469,123,'TANK','amount(tank())',white,22)+badge('Guide',137,469,170,'FUEL GUIDE',"yes(L('Fuel.Refuel.Valid'))?amount(L('Fuel.Refuel.NextLitres')):'—'",purple,22)+badge('Stationary',310,469,180,'EST. STOPPED',"'—'",grey,22)+badge('Selections',493,469,217,'TYRES','tyres()',white,20)
approach+=[value('Ownership',712,466,180,64,"stage()===2?lim():no(T('dpAutoFuel'))?'AUTO OFF':yes(T('dpAutoFuel'))?'AUTO ON':'USE CREW'",20,cyan)]
entry=[rect('Rail.Entry',908,8,144,428,panel,edge),txt('Rail.Title',908,12,144,32,'PIT ENTRY',18,cyan),
 txt('Rail.Unit',908,51,144,23,'TO LINE',15,grey),
 value('Rail.Distance',908,73,144,48,"yes(L('Pit.EntryAssistActive'))&&ok(L('Pit.EntryDistanceToLine_m'))?Math.round(L('Pit.EntryDistanceToLine_m'))+' m':'—'",30),
 rect('Rail.Sign',933,129,94,94,white,red,47,7),value('Rail.Limit',938,133,84,85,"pos(L('Pit.LimiterSpeedKph'))?String(Math.round(L('Pit.LimiterSpeedKph'))):'—'",39,bg),
 txt('Rail.LimitUnit',908,226,144,24,'LIMIT km/h',15,grey),txt('Rail.SpeedUnit',908,267,144,24,'SPEED km/h',15,grey),
 value('Rail.Speed',908,286,144,63,"ok($prop('SpeedKmh'))?String(Math.round($prop('SpeedKmh'))):'—'",46),
 value('Rail.Cue',909,353,142,35,"yes(L('Pit.EntryAssistActive'))?short(L('Pit.EntryBrakeCueText'),12):'—'",16,amber),
 value('Rail.Limiter',908,390,144,35,"lim()",19,cyan)]
traffic=[rect('Traffic.Body',908,8,144,428,panel,edge),txt('Traffic.Title',908,12,144,28,'TRAFFIC',17,cyan),value('Traffic.Status',910,40,140,23,"yes(L('MsgDashShowTraffic'))?cars().note:'OFF'",15,grey)]
grid=[]
for j in range(26):
 y=80+13*j
 grid+=[rect('Tick.'+str(j),938,y,109 if j%5==0 else 8,1,'#FF53788C',None,0)]
 if j%5==0:grid+=[txt('Second.'+str(j),910,y-12,26,24,str(j),16,grey)]

for j in range(5):
 key='cars().list['+str(j)+']'
 t=value('Car.'+str(j+1),983,80+65*j,66,24,key+'?'+key+".n:'—'",15,bg);t['BackgroundColor']=cyan
 bind(t,'Top',expr(key+'?68+13*'+key+'.t:68'))
 grid+=[group('Slot.'+str(j+1),[t],expr('!!'+key))]
# Own lane for exit, even if aligned with a car.
mark=txt('Exit.Tag',937,170,44,23,'EXIT',15,bg);mark['BackgroundColor']=amber
bind(mark,'Top',expr('pos(eta())?68.5+13*eta():68.5'))
grid+=[group('Marker',[mark],expr('pos(eta())&&eta()<=25')),group('Beyond',[txt('Beyond.Tag',934,386,48,24,'>25 s',15,amber)],expr('eta()>25'))]
traffic+=[group('Physical',grid,expr("yes(L('MsgDashShowTraffic'))"))]
# Stationary service
box=[value('Box.Title',395,8,340,68,"['IN BOX','MANDATORY REPAIR','OPTIONAL REPAIR'][repairTitle()]",24,white,expr("['"+white+"','"+red+"','"+amber+"'][repairTitle()]"),0)]
box+=badge('Exit.ETA',738,12,154,'PIT EXIT ETA',"secs(eta())",purple,23)
box+=[rect('Tank.Frame',8,85,124,447,panel,edge),widget('Service.Tank','StrategyFuelTank',18,86,103.04,445.28,0.92)]
box+=card('Clock',142,85,216,170,'EST. BOX LEFT')
box+=[value('Clock.Remaining',145,129,210,78,"yes(L('Pit.Box.Active'))&&pos(L('Pit.Box.TargetSec'))?secs(L('Pit.Box.RemainingSec')):'—'",50,purple),txt('Clock.Crew',144,204,212,32,'CHECK CREW',17,grey)]
box+=pba('Remove1l','−1 L',sz=47,ready=False)+pba('Add 1l','+1 L',sz=47,ready=False)
box+=card('Tyres',728,85,170,170,'TYRE REQUEST')+[value('Tyres.Next',729,125,168,52,"tyre('PitSvTireCompound')",30),value('Tyres.Count',729,174,168,30,'tyres()',16,grey),txt('Tyres.Proof',729,208,168,30,'FITTED   —',16,dim)]
for n,x,w,title,code,sz in [('Requested',142,216,'REQUESTED','request()',34),('Added',368,192,'ADDED',"amount(service('DeliveredLitres'))",34),('ToGo',570,328,'EST. TO GO',"amount(service('RemainingLitres'))",46)]:
 box+=card(n,x,265,w,129,title)+[value(n+'.Litres',x+4,299,w-8,77,code,sz,purple if n=='ToGo' else white)]
box+=[group('NoForecast',[txt('NoForecast.Label',575,365,318,25,'NO ESTIMATE',14,grey)],expr("!ok(service('RemainingLitres'))"))]
for n,x,k,hue in [('Mandatory',142,'PitRepairLeft',red),('Optional',525,'PitOptRepairLeft',amber)]:
 running="repair('"+k+"')"
 box+=[rect(n+'.Frame',x,404,373,128,'#FF0C1E28',edge),
 group(n+'.Running',[rect(n+'.Outline',x,404,373,128,'#FF371D28' if n=='Mandatory' else '#FF352B1E',hue,10,3)],expr(running)),
 txt(n+'.Label',x+4,417,365,27,n.upper()+' REPAIRS',17,grey,col=expr(running+"?'"+hue+"':'"+grey+"'")),
 value(n+'.Time',x+4,444,365,50,"secs(T('"+k+"'))",34),
 value(n+'.Evidence',x+4,494,365,25,running+"?'COUNTING DOWN':ok(T('"+k+"'))?'REPORTED LEFT':'—'",14,dim,expr(running+"?'"+hue+"':'"+dim+"'"))]
# Lane departure and immediate debrief
add('projection',"""function projection(){return yes(L('MsgDashShowTraffic'))&&yes(L('PitExit.Valid'))&&yes(L('PitExit.ActivePitCycle'))}""")
leave=[txt('Departure.Label',395,8,340,68,'LEAVING BOX',24,white,align=0),value('Departure.Limiter',735,8,160,68,'lim()',20,cyan)]
leave+=card('Departure.Time',8,85,440,144,'EST. TIME TO EXIT')+[value('Departure.ETA',12,119,432,107,'secs(eta())',62,purple)]
leave+=card('Departure.Class',458,85,440,144,'PROJECTED CLASS POSITION')+[value('Departure.Position',462,119,432,107,"projection()&&rev(L('PitExit.PredictedPositionInClass'))?'P'+L('PitExit.PredictedPositionInClass'):'—'",62,purple)]
for n,x in [('Ahead',8),('Behind',458)]:
 car="idText(L('PitExit."+n+".CarNumber'))";gap="L('PitExit."+n+".GapSec')"
 leave+=card(n,x,239,440,107,'PROJECTED '+n.upper())+[value(n+'.ID',x+16,273,175,69,"projection()?"+car+":'—'",34,white,align=0),value(n+'.Gap',x+198,273,226,69,"projection()&&"+car+"!=='—'&&ok("+gap+")?secs("+gap+"):'—'",40,purple,align=2)]
details=[rect('Debrief.Strip',8,356,890,44,panel),value('Debrief.Stop',23,356,495,44,"'PIT DEBRIEF   /   STOP '+D('StopIndex')",19,cyan,align=0),value('Debrief.Stationary',518,356,364,44,"'STATIONARY  '+station()",19,white,align=2),
 rect('Debrief.EntryFrame',8,410,430,56,panel,edge),value('Debrief.Entry',12,411,422,54,'entryText()',17),
 rect('Debrief.BoxFrame',448,410,450,56,panel,edge),value('Debrief.Box',452,411,442,54,'boxText()',20),
 rect('Debrief.Service',8,476,890,56,panel),txt('Debrief.FuelLabel',23,476,165,56,'FUEL ADDED',17,grey,align=0),value('Debrief.Added',195,476,225,56,"amount(D('Service.FuelAddedLitres'))",24),
 txt('Debrief.CountLabel',505,476,245,56,'TYRES EST.',17,grey),value('Debrief.Count',751,476,131,56,'count()',24)]
leave+=[group('Immediate',details,expr('currentStop()')),group('Await',[txt('NoStop',8,365,890,75,'PIT DEBRIEF   —',21,grey)],expr('!currentStop()'))]
# Native overlay, no interaction and no page switch
final=[rect('Final.Base',0,0,1060,540,bg,None,0),rect('Final.Strip',8,8,1044,68,panel),txt('Final.Label',22,8,389,68,'PIT DEBRIEF',29,white,align=0),value('Final.Stop',415,8,207,68,"'STOP '+D('StopIndex')",20,cyan),txt('Final.Phase',627,8,410,68,'FINAL  /  OUT-LAP COMPLETE',18,cyan,align=2)]
for n,x,title,label in [('actual',8,'ACTUAL TOTAL LOSS','TOTAL STOP'),('pred',359,'PREDICTED TOTAL LOSS','AT ENTRY'),('delta',710,'STRATEGY Δ','')]:
 code="timeResult('"+n+"')"
 final+=card(n,x,85,342,190,title)+[value(n+'.Time',x+5,127,332,100,"signed("+code+",' s')" if not label else "secs("+code+")",56,white if x==8 else purple,expr("paint("+code+",true)") if not label else ''),
 txt(n+'.Note',x+6,217,330,38,'—',17,grey,js("var v="+code+";return !num(v)?'UNAVAILABLE':"+("'"+label+"'" if label else "v===0?'ON PLAN':v<0?'QUICKER':'SLOWER'")+";"))]
for n,x,title,code in [('Entry',8,'ENTRY','entryText()'),('Box',535,'BOX Δ','boxText()')]:
 final+=card(n,x,285,517,123,title)+[value('Final.'+n,x+6,321,505,83,code,20)]
for n,x,title,code in [('Stationary',8,'STATIONARY','station()'),('Fuel',359,'FUEL ADDED',"amount(D('Service.FuelAddedLitres'))"),('Count',710,'TYRES EST.','count()')]:
 final+=card(n,x,418,342,114,title)+[value('Final.'+n,x+6,451,330,78,code,39)]
# Layout groups are mutually exclusive. Only root hosts carry buttons.
panelItems=[rect('Foundation',0,0,1060,540,bg,None,0)]+header+[
 group('Approach',approach,expr('stage()===1||stage()===2')),
 group('Stationary',box,expr('stage()===3')),
 group('Leaving',leave,expr('stage()===4')),
 group('Check',[value('Fallback.Title',15,136,877,130,"stage()===6?'CHECK PIT BOX':'PIT DATA UNAVAILABLE'",38,amber),txt('Fallback.Detail',15,275,877,64,'USE CREW  /  CHECK NATIVE CONTROLS',21,grey)],expr('stage()===0||stage()===6')),
 group('Entry',entry,expr("stage()===1&&yes(L('MsgDashShowPitEntryAssist'))")),
 group('Lane',traffic,expr("driver()&&lane()")),
 group('Message',[rect('Message.Mask',8,465,890,67,'#FF2D2422',amber,8,2),value('Message.Text',16,465,874,67,'note()',19,amber)],expr("stage()!==3&&stage()!==4&&note()!==''")),
 group('Crew.Message',[rect('Crew.Mask',381,8,517,68,'#FF2D2422',amber,8,2),value('Crew.Text',385,9,509,66,"short(note(),34)",16,amber)],expr("(stage()===3||stage()===4)&&note()!==''"))]
for layer in list(panelItems):
 if layer['Name'] not in ['Stationary','Leaving']:continue
 for leaf in list(layer['Childrens']):
  if leaf['Name'] not in ['Added.Litres','ToGo.Litres','Immediate','Await','NoForecast']:continue
  layer['Childrens'].remove(leaf)
  if leaf['Name']=='Immediate':bind(leaf,'Visible',expr('cleanStop()&&currentStop()'))
  elif leaf['Name']=='Await':bind(leaf,'Visible',js("var safe=cleanStop();return stage()===4&&(!safe||!currentStop());"))
  elif leaf['Name']=='NoForecast':bind(leaf,'Visible',js("var safe=safeVisit();return stage()===3&&(!safe||!ok(service('RemainingLitres')));"))
  else:
   bind(leaf,'Visible',expr("safeVisit()&&stage()===3"))
   # Persistent fallback on absent contract
   fallback=txt(leaf['Name']+'.Missing',*xy(leaf),'—',leaf['FontSize'],grey)
   bind(fallback,'Visible',js('var safe=safeVisit();return !safe&&stage()===3;'))
   panelItems.insert(-2,fallback)
  panelItems.insert(-2,leaf)
wp=d['StrategyPit'];sc=wp['Screens'][0]
sc.update(Name='Pit service',Items=panelItems,ScreenId=uid('panel'))
wp.update(BaseHeight=540,Id=uid('widget'),Screens=[sc])
wp['Metadata'].update(ScreenCount=1,Height=540,InGameScreensIndexs=[0],IdleScreensIndexs=[0],MainPreviewIndex=0,DashboardVersion='v0.8.2')
actions=dict(Mode=2,Source=3,TyreMode=5,FastRepair=6,Remove1l=7,**{'Add 1l':8})
for j,mode in [(6,'Basic'),(7,'Advanced'),(26,'Auto')]:
 s=screens[j];old=s['Items'];auto=j==26
 host=[widget(mode+'.Pit.View','StrategyPit',0,0,1060,540)]
 valid="autoPit()" if auto else "!cover()"
 for k,l in actions.items():
  act=pre[l]['Childrens'][-1]['TriggerAction']
  host.append(touch(k+'.Tap',(*positions[k],170,170),expr(valid+"&&can('"+k+"')"),act))
 if auto:
  s['OverlayTriggerExpression']=formula(expr("autoPit()"))
  close="autoPit()&&!warning()&&yes(L('PitScreenActive'))&&(lane()||road()&&L('PitScreenMode')==='manual'&&phase()!==1)"
  host+=[group('Dismiss',[rect('Close.Face',908,449,144,80,cap,edge),txt('Close.Label',908,449,144,80,'DISMISS',18,cyan)],expr(close)),touch('Close.Tap',(908,449,144,80),expr(close),'LalaLaunch.TogglePitScreen')]
 else:
  for jn,n in enumerate(['REPORT','FUEL','SETTINGS','RETURN']):
   x=908+74*(jn%2);y=442+47*(jn//2)
   host+=[rect(n+'.Face',x,y,70,43,cap,edge,6),txt(n+'.Label',x,y,70,43,n,13,cyan),touch(n+'.Tap',(x,y,70,43),expr(valid),old=old[8+jn*3])]
 s['Items']=host+old[-2:]
fin=cp(screens[26]);fin.update(Name='Final pit debrief',ScreenId=uid('final'),OverlayTriggerExpression=formula(expr('lastStop()')),Items=final+[cp(i[-1])])
screens.append(fin)
# Reuse the developed tank. Unmodified setup and pre-flow geometry.
gauge=d['StrategyFuelTank']
gauge['Metadata']['DashboardVersion']='v0.8.2'
g=gauge['Screens'][0]['Items']
for j,x in enumerate(g):
 for k in list(x.get('Bindings',{})):
  body,ret=exp(x,k).rsplit('\n',1)
  if j==1 and k=='Text':
   ret="return state==='Box'&&driving&&nn(fuel)&&fuel<1000?fmt(fuel,1,' L'):actual?fmt(fuel,1,' L'):setup?fmt($prop('LalaLaunch.Fuel.Setup.FuelLevel'),1,' L'):'--';"
  body=re.sub(r'^var (rest|known)=.*$','',body,flags=re.M)
  if j in [7,18,19]:
   body+="""\nvar ver=$prop('LalaLaunch.Fuel.Service.Revision'),rest=service('RemainingLitres'),forecast=service('ExitFuelLitres');
var known=actual&&state==='Box'&&scale&&ok(rest)&&ok(forecast)&&forecast<=cap&&forecast>=fuel&&ver===$prop('LalaLaunch.Fuel.Service.Revision');
"""
   # Keep the old widget's local variables isolated from helper functions
   body=body.replace("rest=service(","rest=readSvc(").replace("forecast=service(","forecast=readSvc(")
   if j==7:ret={'Top':'return known?bottom-pixels(forecast):408;', 'Height':'return known?Math.max(0.01,pixels(rest)):1;', 'Visible':'return known&&pos(rest)&&forecast>fuel;'}[k]
   if j==18:ret="return state==='Box'?'EST EXIT':state==='Exit'?'ADDED':'WILL ADD';"
   if j==19:ret="return state==='Box'?(known?fmt(forecast,1,' L'):'—'):state==='Exit'?amount(readSvc('DeliveredLitres')):intent?fmt($prop('LalaLaunch.Fuel.Pit.WillAdd'),1,' L'):'—';"
   bind(x,k,js("return (function(readSvc){\n"+body+'\n'+ret+"\n})(function(k){return service(k)});"))
  else:bind(x,k,body+'\n'+ret)
add('pitAllowed',"""function pitAllowed(){
 return core()&&(stage()===1||stage()===2)&&no(T('PitstopActive'))&&no(L('Pit.Box.Active'))&&no(L('Pit.Box.BrakeNow'))&&no(T('dpAutoFuel'))&&no(L('Pit.FuelControl.Fault'))
}""")
# Native Goto targets remain unchanged. Keep existing restrictions, including NCalc.
def protect(x,test):
 k='Visible' if not exp(x,'Visible') else 'IsEnabled'
 if exp(x,k) and x['Bindings'][k]['Formula'].get('Interpreter')!=1:k='Visible'
 old=exp(x,k)
 if old:assert x['Bindings'][k]['Formula'].get('Interpreter')==1
 if not old and not x.get(k,True):return
 bind(x,k,js('if(!('+test+'))return false;\n'+('return (function(){\n'+old+'\n})();' if old else 'return true;')))
 x[k]=False
changes={'Service.1.FuelService.Value0':"amount(service('DeliveredLitres'))",'Service.1.FuelService.Value1':"amount(service('RemainingLitres'))",'Service.1.FuelService.Note':'request()','Service.2.FuelAdded.Value':"amount(service('DeliveredLitres'))",'Service.2.FuelAdded.Note':'request()','Service.3.FuelToGo.Value':"amount(service('RemainingLitres'))",'Box.1.Detail':"'ADDED   '+amount(service('DeliveredLitres'))",'Box.2.Value':"amount(service('RemainingLitres'))",'Box.2.Detail':"'REQUEST   '+request()"}
def guard(items):
 for x in items[:]:
  n=x['Name'];act=x.get('TriggerAction','')
  if act=='LalaLaunch.Pit.FuelSetMax':
   items.remove(x);continue
  if n in changes:bind(x,'Text',expr(changes[n]))
  if x.get('Text')=='LATCHED ADD':x['Text']='REQUESTED'
  if x.get('Text')=='FUEL TO GO':x['Text']='EST. TO GO'
  if n=='Box.2.Title':x['Text']='EST. TO GO'
  if n=='Adjust.2.Label':x.update(Text='MAX / ZERO   —',TextColor=dim)
  if n=='Adjust.2.Surface':x.update(BackgroundColor=panel)
  if typ(x)=='ButtonItem' or x.get('FileName') in ['StreamDeck.djson','FuelCalculator.djson','ShiftLearning.djson','H2HStratDash.djson']:
   rule='!cover()'
   if act.startswith('LalaLaunch.Pit.'):
    cmd=act.split('.')[-1];serviceKeys={'FuelRemove1':'Remove1l','FuelAdd1':'Add 1l','SourceCycle':'Source','ModeCycle':'TyreMode' if 'TyreControl' in act else 'Mode'}
    rule+='&&'+("can('"+serviceKeys[cmd]+"')" if cmd in serviceKeys else 'pitAllowed()')
   if typ(x)=='WidgetItem' and exp(x,'Visible'):
    items[items.index(x)]=group('ModalCover.'+n,[x],expr(rule))
   else:protect(x,rule)
  if x.get('Childrens'):guard(x['Childrens'])
for j,s in enumerate(screens):
 if not s['IsOverlayLayer'] and j not in [6,7]:guard(s['Items'])
 for x in walk(s['Items']):
  if 'Text' in x:x['Text']=x['Text'].replace('v0.5.0','v0.8.2')
  if j in (4,5,16,19) and x['Name'] in ('Feedback','Feedback.Message'):
   # The obsolete 30-second summary otherwise resurfaces below the expired overlay.
   for field in list(x.get('Bindings',{})):
    code=exp(x,field)
    if 'Pit.Debrief.AgeSec' in code:
     code='\n'.join(line for line in code.splitlines() if 'Pit.Debrief.AgeSec' not in line)
     bind(x,field,code.replace('(pit===4||pit===5)','pit===4'))
  if j in [29,31] and 'WillAddRemaining' in exp(x,'Text'):
   # The report uses latched debrief evidence, remove unused legacy calculation block
   code=exp(x,'Text')
   a=code.index('var latch=');b=code.index('var actual=stop')
   code=code[:a]+code[b:]
   code=code[:code.index('var basis=')]+code.splitlines()[-1]
   bind(x,'Text',code)
root['Id']=uid(N)
root['Metadata'].update(Title=N,ScreenCount=len(screens),DashboardVersion='v0.8.2',Description='Native Strategy DEV | Live controls | HOLD | Pit service #1079 conditional')
def encode(t):return json.dumps(t,ensure_ascii=False,indent=1).replace('\n','\r\n').encode()
for name in (r,'StrategyPit','StrategyFuelTank'):data[name+'.djson']=encode(d[name])
data[r+'.djson.metadata']=encode(root['Metadata'])
with zipfile.ZipFile(PKG,'w') as z:
 for name,blob in data.items():
  path=N+'\\'+name.replace(r,N).replace('/','\\')
  z.writestr(zipfile.ZipInfo(path,(2027,1,2,0,0,0)),blob,compress_type=zipfile.ZIP_DEFLATED,compresslevel=9)
print(PKG,PKG.stat().st_size,root['Id'])
