// Run via verify.py. Compile each emitted JS site, with no access to a real plugin.
const assert=require('node:assert/strict');
const rows=JSON.parse(require('fs').readFileSync(0,'utf8'));
const stats={compiled:0,changedJS:0,evaluations:0,checks:0,legacyMinutes:0,primaryRows:0,skipped:0};
const matrix=[], visuals=[];
function check(x,y,why){assert.equal(x,y,why);stats.checks++;}
function call(r,env,hook){
  stats.evaluations++;
  const value=r.run(key=>{
    key=key.replace(/^LalaLaunch\./,'');
    if(hook)hook(key);
    return env[key];
  });
  if(typeof value==='number')assert(Number.isFinite(value),r.p);
  assert(!/NaN|Infinity|undefined/.test(String(value)),r.p);
  return value;
}
for(const r of rows){
  if(r.lang!=='JS')continue;
  try{r.run=new Function('$prop',r.expr);stats.compiled++;}
  catch(e){throw new Error([r.k,r.f,r.p,e].join(' '))}
  if(!r.changed)continue;
  stats.changedJS++;
  for(const x of [NaN,Infinity,-Infinity,undefined,null,'0',0,false,{}]){
    call(r,new Proxy({},{get(){return x;}}));
  }
  call(r,{},()=>{throw Error('missing property')});
}
const lookup=(list,name,sub='',field='Text',screen='')=>{
  const m=list.filter(r=>r.p.endsWith(' '+name)&&r.p.includes(sub)&&r.a.endsWith('/'+field+'/Formula')&&(!screen||screen===r.s));
  check(m.length,1,[list[0]?.k,list[0]?.f,name,sub,field,screen].join('/'));
  return m[0];
};
// 39 original DASH 007 vectors and time-conversion domain model.
const cases=[
 ['reset/no target',false,-1,NaN,'--'],['Race held cosmetics',false,-1,NaN,'--'],
 ['retained finite on invalid side',false,7,3.5,'--'],['absent index',true,-1,2,'--'],
 ['zero index and zero',true,0,0,'0.0'],['zero index live',true,0,2.5,'2.5'],
 ['zero index missing gap',true,0,NaN,'--'],['live no gap',true,4,NaN,'--'],
 ['explicit zero',true,4,0,'0.0'],['minus zero',1,4,-0,'0.0'],
 ['short',true,4,3.25,'3.3'],['injected negative short',true,4,-3.25,'-3.3'],
 ['59.94',true,4,59.94,'59.9'],['59.95',true,4,59.95,'1:00'],
 ['59.999',true,4,59.999,'1:00'],['minute',true,4,60,'1:00'],
 ['minute plus',true,4,60.01,'1:00'],['negative minute',true,4,-60,'-1:00'],
 ['over a minute',true,4,72.8,'1:12'],['negative long',true,4,-72.8,'-1:12'],
 ['last second',true,4,3599,'59:59'],['hour',true,4,3600,'60:00'],
 ['day plus',true,4,90002,'1500:02'],['infinity',true,4,Infinity,'--'],
 ['-infinity',true,4,-Infinity,'--'],['huge finite',true,4,1e20,'--'],
 ['null',true,4,null,'--'],['missing',true,4,undefined,'--'],['empty',true,4,'','--'],
 ['blank',true,4,'  ','--'],['numeric text',true,4,'0','--'],['NaN text',true,4,'NaN','--'],
 ['bogus text',true,4,'n/a','--'],['Boolean',true,4,false,'--'],['missing valid',undefined,4,0,'--'],
 ['valid text','true',4,1,'--'],['missing index',true,null,0,'--'],['invalid index',true,NaN,0,'--'],
 ['recovery',true,2,4.5,'4.5']
];
// Model only the time-conversion domain of Tools/EngineerBindings.cs:39.
// Numbers supplied at the expression boundary. Host coercion, NCalc order,
// visibility semantics, fallback and painting are deliberately not inferred.
function legacy(x) {
 if(typeof x!=='number')return 'host coercion unknown';
 if(Number.isNaN(x))return 'ArgumentException (model)';
 if(!Number.isFinite(x)||Math.abs(x)>=922337203685.4775)return 'OverflowException (model)';
 let sec=Math.floor(Math.abs(x)+0.0005);
 return Math.floor(sec/60)%60+':'+String(sec%60).padStart(2,'0');
}
function assign(env,prefix,props){for(const [key,val] of Object.entries(props))env[prefix+'.'+key]=val;}
function frame(f,s,x=8.2,i=0,valid=true){
  const b='H2H'+f+'.'+s, env={'RE.Driving':true,SessionTypeName:'Race'};
  const subject={CarIdx:i,CarNumber:'7',Name:'Rival B',IsValid:true,IsOnTrack:true,IsOnPitRoad:false};
  assign(env,b,{...subject,IdentityKey:'GT/7',Valid:valid,PositionInClass:3,LiveGapSec:x,
    LastLapSec:84.25,BestLapSec:82,LastLapDeltaToPlayerSec:0,S1State:2,S1DeltaSec:0});
  assign(env,'H2H'+f+'.Player',{LastLapSec:84.25,BestLapSec:82,PositionInClass:4});
  // A is the closest physical car and has a different class. B is the selected car.
  assign(env,'Opp.'+s+'1',subject);
  assign(env,'Car.'+s+'01',{...subject,CarIdx:3,Name:'Rival A',CarNumber:'41',
    'Gap.RelativeSec':1.5,'Gap.TrackSec':1.7,BorderMode:'FRIEND',BorderHex:'Red'});
  assign(env,'Car.'+s+'02',{...subject,'Gap.TrackSec':x});
  env['Car.'+s+'01P.Gap.Sec']=1.3;
  env['RE.'+b+'.Name']=subject.Name;
  return env;
}
for(const k of new Set(rows.map(r=>r.k))){
  const doc=f=>rows.filter(r=>r.k===k&&r.f.toLowerCase()===f.toLowerCase()+'.djson');
  for(const f of ['Track','Race'])for(const s of ['Ahead','Behind']){
    const list=doc('H2H'+f),b='H2H'+f+'.'+s,opp='Opp.'+s+'1',slot='Car.'+s+'01';
    const row=lookup(list,s+'RelativeSecs'),name=lookup(list,'Driver'+s);
    const old=k==='Head2Head'?(f==='Track'?slot+'.Gap.RelativeSec':opp+'.GapToPlayerSec'):b+'.LiveGapSec';
    check(row.old,'[LalaLaunch.'+old+']');
    check(row.minutes,'secondstotimespan('+row.old+')');
    check(row.visible,row.old+'<60');
    check(legacy(NaN),'ArgumentException (model)');stats.legacyMinutes++;
    check(legacy(Infinity),'OverflowException (model)');
    check(legacy(0),'0:00');
    for(const [test,v,i,x,want] of cases){
      const env=frame(f,s,x,i,v);
      // Override JS default arguments for deliberately absent properties.
      env[b+'.Valid']=v;env[b+'.LiveGapSec']=x;
      for(const mode of ['visible','hidden eager','hidden skipped']){
        const skip=mode==='hidden skipped';
        if(skip)stats.skipped++;
        const actual=skip?'skipped':call(row,env);
        check(actual,skip?'skipped':want,k+' '+b+' '+test);
        stats.primaryRows++;
        matrix.push([k,b,test,mode,String(v),String(i),typeof x,Object.is(x,-0)?'-0':String(x),actual]);
      }
    }
    const read=(e,hook)=>call(row,e,hook),good=frame(f,s);
    check(read(good),'8.2');
    const size=lookup(list,s+'RelativeSecs','','FontSize');
    check(call(size,good),50);
    assert(call(size,frame(f,s,-90002))<40);
    check(call(size,frame(f,s,NaN)),50);
    const engineer=k.startsWith('Engineer ')&&k!=='Engineer Original';
    const id=engineer?'RE.'+b+'.Name':b+'.Name';
    for(const key of [id,b+'.IdentityKey',b+'.CarNumber',b+'.CarIdx',b+'.LiveGapSec',b+'.Valid']){
      const e={...good};delete e[key];check(read(e),'--');
      const z={...good};check(read(z,p=>{if(p===b+'.LiveGapSec')z[key]=undefined;}),'--');
    }
    for(const key of [id,b+'.IdentityKey',b+'.CarNumber'])for(const missing of ['','--',' ','NaN','-'])
      check(read({...good,[key]:missing}),'--');
    if(engineer)check(read({...good,'RE.Driving':false}),'--');
    const compare=lookup(list,s+'DeltaMeLL'),sector=lookup(list,'ADS1',s+'Sectors/');
    const lap=lookup(list,s+'LastLap'),rank=lookup(list,s+'Pos');
    check(call(lap,good),'1:24.25');check(call(rank,good),'3');check(call(compare,good),'0.0');
    for(const v of [0,-1,NaN,undefined,null,Infinity,'0']){
      check(call(compare,{...good,[b+'.LastLapSec']:v}),'--');
      check(call(lap,{...good,[b+'.LastLapSec']:v}),'--');
      check(call(compare,{...good,['H2H'+f+'.Player.LastLapSec']:v}),'--');
      check(call(rank,{...good,[b+'.PositionInClass']:v}),'--');
      check(read({...good,[b+'.PositionInClass']:v}),'8.2');
    }
    for(const v of [0,1,2,null])check(call(sector,{...good,[b+'.S1State']:v}),v===2?'0.0':'--');
    check(call(sector,{...good,[id]:''}),'--');
    check(call(compare,{...good,[b+'.LastLapDeltaToPlayerSec']:-2}),'2.0');
    check(call(compare,{...good,[b+'.LastLapDeltaToPlayerSec']:2}),'-2.0');
    const held=frame(f,s,NaN,-1,false);
    check(call(name,held),f==='Race'&&!engineer?'Rival B':'--');
    check(read(held),'--');check(call(lap,held),'--');check(call(compare,held),'--');
    for(const [event,i,x,who,want] of [
      ['A',3,1.5,'A','1.5'],['B',0,8.2,'B','8.2'],['blink',0,NaN,'B','--'],
      ['withdraw',-1,8.2,'','--'],['index reassigned',0,0,'C','0.0'],
      ['session reset',-1,NaN,'','--'],['recover',0,4.2,'D','4.2']]){
      const e=frame(f,s,x,i,i>=0);
      e[id]=e[b+'.Name']=e[opp+'.Name']=who;e[b+'.IdentityKey']=who?'GT/'+who:'';
      check(read(e),want,event);check(call(name,e),who||'--',event);
    }
    if(f==='Race'){
      for(const key of ['CarIdx','CarNumber','IsValid'])check(read({...good,[opp+'.'+key]:undefined}),'--');
      check(read({...good,[opp+'.GapToPlayerSec']:0}),'8.2');
    }else{
      const zero=frame(f,s,0);
      for(const x of [NaN,undefined,Infinity,1.7]){
        // Old DEV maps a missing Track measurement to zero. #1075 preserves NaN.
        const unknown={...zero,['Car.'+s+'02.Gap.TrackSec']:x,[slot+'.Gap.TrackSec']:0};
        check(read(unknown),'--');check(read({...unknown,[b+'.LiveGapSec']:NaN}),'--');
      }
      for(const n of ['01','02','03','04','05']){
        const e={...zero,['Car.'+s+'02.IsValid']:false};
        for(const key of ['CarIdx','CarNumber','IsValid','IsOnTrack','Gap.TrackSec'])
          e['Car.'+s+n+'.'+key]=zero['Car.'+s+'02.'+key];
        check(read(e),'0.0');
      }
    }
    if(k==='Head2Head'&&f==='Track'&&s==='Ahead'){
      for(const [test,x,y] of [['Aligned traffic',8.2,8.2],['Mixed classes',8.2,1.5],
          ['Unavailable',NaN,NaN],['Measured zero',0,0],['One hour',3600,3600]]){
        const e=frame(f,s,x);
        if(test!=='Mixed classes'){
          for(const key of ['CarIdx','CarNumber','Name','Gap.TrackSec'])
            e[slot+'.'+key]=e['Car.'+s+'02.'+key];
          e['Car.'+s+'02.IsValid']=false;
        }
        e[slot+'.Gap.RelativeSec']=y;
        const before=e[old],out=read(e);
        visuals.push({test,rank:call(rank,e),name:call(name,e),lap:call(lap,e),
          before:Number.isNaN(before)?'reject':before<60?before.toFixed(1):legacy(before),after:out});
      }
      check(visuals[1].before,'1.5');check(visuals[1].after,'8.2');
    }
  }
  const delta=doc('H2HDelta');
  for(const [s,r,short] of [['Ahead','ProfileBest','AB'],['Behind','SessionBest','SB']]){
    const timing=lookup(delta,s+'RelativeSecs'),vs=lookup(delta,short+'DeltaMeLL');
    const e={'LapRef.Player.Valid':true,'LapRef.Player.LapTimeSec':80};
    assign(e,'LapRef.'+r,{Valid:true,LapTimeSec:80});
    e['LapRef.DeltaTo'+r+'Sec']=0;e['LapRef.DeltaTo'+r+'Valid']=true;
    check(call(timing,e),'0.0');check(call(vs,e),'0.0');
    check(call(vs,{...e,'LapRef.Player.LapTimeSec':0}),'--');
    check(call(timing,{...e,['LapRef.DeltaTo'+r+'Valid']:false}),'--');
    check(call(timing,{...e,['LapRef.DeltaTo'+r+'Sec']:NaN}),'--');
  }
  if(k==='Driver'){
    for(const s of ['Timing','Practice']){
      const l=lookup(doc('DashMain'),'LastLap','','Text',s);
      for(const [x,want] of [[NaN,'--'],[0,'--'],[82.902,'1:22.902'],[59.9996,'1:00.000']])
        check(call(l,{'GameRawData.Telemetry.LapLastLapTime':x}),want);
    }
  }
  if(k==='Driver')for(const s of ['Ahead','Behind'])for(const screen of ['Main',s]){
    const track=doc('OnTrackOpp'),race=doc('Racing AHD BHD');
    const get=(doc,n,a='Text')=>lookup(doc,n,'Driver '+s+'/',a,screen);
    const physical=get(track,s+(screen==='Main'?' GapReal':' Gap'));
    const diff=get(track,s==='Ahead'?'LLDA':'LLDB'),slot='Car.'+s+'01';
    const e=frame('Track',s),source=slot+(screen==='Main'?'P.Gap.Sec':'.Gap.RelativeSec');
    const expected=screen==='Main'?'1.3':s==='Ahead'?'1.50':'1.5';
    check(call(physical,e),(s==='Behind'?'-':'')+expected);
    check(call(diff,e),'--');
    check(call(physical,{...e,[source]:NaN}),'--');
    check(call(physical,{...e,[source]:0}),expected.length===4?'0.00':'0.0');
    check(call(physical,{...e,[slot+'.IsOnTrack']:false,[slot+'.IsOnPitRoad']:true}),screen==='Main'?'--':'Pit');
    for(const k of ['CarIdx','CarNumber','Name'])e[slot+'.'+k]=e['H2HTrack.'+s+'.'+k];
    check(call(diff,e),'0.0');
    const row=get(race,s+' Gap Time'),opp='Opp.'+s+'1';
    for(const [x,want] of [[60,'1:00'],[0,'0.0'],[NaN,'--'],[-1,'-1.0']]){
      const e=frame('Race',s,x);
      check(call(row,e),want);
      check(call(row,{...e,[opp+'.Name']:'Other'}),'--');
      check(call(get(race,'ChgAhdLL'),e),'0.0');
      check(call(get(race,'DeltaLastBest'),e),'2.3');
      check(call(get(race,s+'Pitting','Visible'),{...e,[slot+'.IsOnPitRoad']:true}),false);
      check(call(get(race,s+'Pitting','Visible'),{...e,[opp+'.IsOnPitRoad']:true}),true);
      check(call(get(race,'Driver','TextColor'),e),'White');
      if(screen!=='Main')check(call(get(race,'Friend','Visible'),e),false);
    }
  }
  if(k==='Strategy Original'){
    const q=rows.filter(r=>r.k===k&&r.p.includes('Qualifying/')&&r.changed&&r.a.includes('/Text/'));
    check(q.length,3);
    for(const r of q){
      const e=frame('Race',r.p.endsWith('Ahead')?'Ahead':'Behind');
      check(call(r,e),r.s.endsWith('Basic')?'Δ AHD 0.00':'0.00');
      check(call(r,{...e,'H2HRace.Player.BestLapSec':0}),'--');
    }
  }
  for(const f of ['Physical','Race'])for(const s of ['Ahead','Behind']){
    const list=doc('EngineerObserver'+f);if(!list.length)continue;
    const gap=lookup(list,s+'RelativeSecs'),p='RE.'+f+'.'+s;
    for(const v of ['-1.2s','+00:59','-1L','+2.0s +1L','+0.0s','--','NaN',null]){
      const e={'RE.Observer':true,'RE.Driving':false,[p+'.Name']:'B',[p+'.Gap']:v};
      check(call(gap,{...e,[p+'.Gap']:'-- +1L'}),'+1L');
      check(call(gap,e),v==null||v==='NaN'?'--':v);
      check(call(gap,{...e,'RE.Driving':true}),'--');
      check(call(gap,{...e,[p+'.Name']:''}),'--');
    }
  }
}
check(stats.legacyMinutes,32);
process.stdout.write(JSON.stringify({stats,matrix,visuals}));
