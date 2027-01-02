const rows=JSON.parse(require('fs').readFileSync(0,'utf8'));
const assert=require('node:assert/strict');
let checks=0;
for(const r of rows){
  const run=new Function('$prop',r.expr);
  const q='RE.',d='DataCorePlugin.', f=r.f.toLowerCase()==='h2hrace.djson'?'H2HRace.':'H2HTrack.';
  const env={'RE.Generation':7,'RE.Valid':true,'RE.RoleKnown':true,'RE.Driving':true,
    'RE.ActiveUserID':3,'RE.LocalUserID':3,'RE.Driver':'Driver P','RE.DriverCarIdx':0,'RE.PlayerCarIdx':0,
    [d+'GameRawData.Telemetry.PlayerCarIdx']:0,[d+'GameData.Spectating']:false,
    [d+'GameData.PlayerName']:'Rival B','RE.CameraCarIdx':2};
  for(const [side,id] of [['Ahead',1],['Behind',2]]){
    env[f+side+'.Valid']=true;env[f+side+'.CarIdx']=id;
    env[f+side+'.Name']=env[q+f+side+'.Name']=id===1?'Rival A':'Rival B';
  }
  function test(delta,expected='--',hook){
    const x={...env,...delta};
    const value=run(k=>{
      const key=k.replace(/^LalaLaunch\./,'');
      if(hook)hook(x,key);
      return x[key];
    });
    assert.equal(value,expected,r.k+' '+r.f+' '+JSON.stringify(delta));checks++;
  }
  assert.equal(r.before,'[DataCorePlugin.GameData.PlayerName]');
  test({},'Driver P');
  for(const rival of ['Rival B','Rival A']){
    test({'RE.Driving':false,[d+'GameData.PlayerName']:rival,'RE.Driver':rival});
    test({'RE.Driver':rival});
  }
  for(const key of Object.keys(env).filter(k=>k.startsWith(q)&&!k.includes('H2H')&&!k.includes('Camera')))
    test({[key]:undefined});
  for(const x of [{'RE.PlayerCarIdx':2},{'RE.ActiveUserID':4},{'RE.RoleKnown':false},
      {[d+'GameData.Spectating']:true},{[d+'GameData.Spectating']:null},
      {[f+'Behind.CarIdx']:0},{[d+'GameRawData.Telemetry.PlayerCarIdx']:3},
      {'RE.Valid':false},{'RE.Driver':' '},{'RE.DriverCarIdx':-1}])test(x);
  test({'RE.CameraCarIdx':1,[f+'Ahead.Valid']:false,[f+'Behind.Valid']:false},'Driver P');
  test({},'--',(x,key)=>{if(key==='RE.Driver')x['RE.Generation']++});
  test({'RE.Valid':false});test({'RE.Generation':8,'RE.Driver':'Recovered'},'Recovered');
}
assert.equal(rows.length,16);
console.log('Player identity',rows.length,'bindings',checks,'checks');
