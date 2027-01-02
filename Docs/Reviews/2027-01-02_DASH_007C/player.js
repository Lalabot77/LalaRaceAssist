// RE already resolves the local driver. Never infer a driver from the camera.
function yes(v){return v===true || v===1;}
function no(v){return v===false || v===0;}
function index(v){return typeof v==='number' && isFinite(v) && v>=0 && v===Math.floor(v);}
function authorised(){
  return yes($prop('LalaLaunch.RE.Valid')) && yes($prop('LalaLaunch.RE.RoleKnown')) &&
    yes($prop('LalaLaunch.RE.Driving')) && no($prop('DataCorePlugin.GameData.Spectating')) &&
    gen===$prop('LalaLaunch.RE.Generation') && user===$prop('LalaLaunch.RE.LocalUserID') &&
    user===$prop('LalaLaunch.RE.ActiveUserID') && car===$prop('LalaLaunch.RE.PlayerCarIdx') &&
    car===$prop('DataCorePlugin.GameRawData.Telemetry.PlayerCarIdx') &&
    car===$prop('LalaLaunch.RE.DriverCarIdx');
}
function conflict(valid,id,name){
  return (yes(valid) && id===car) || (typeof name==='string' && name.trim()===driver.trim());
}
try {
  var gen=$prop('LalaLaunch.RE.Generation'), user=$prop('LalaLaunch.RE.LocalUserID');
  var car=$prop('LalaLaunch.RE.PlayerCarIdx');
  if(!index(gen)||!index(user)||!user||!index(car)||!authorised())return '--';
  var driver=$prop('LalaLaunch.RE.Driver');
  if(typeof driver!=='string'||!driver.trim()||driver.trim()==='--')return '--';
  if(conflict($prop('LalaLaunch.FAMILY.Ahead.Valid'),$prop('LalaLaunch.FAMILY.Ahead.CarIdx'),$prop('LalaLaunch.SUBJECT.Ahead.Name')) ||
     conflict($prop('LalaLaunch.FAMILY.Behind.Valid'),$prop('LalaLaunch.FAMILY.Behind.CarIdx'),$prop('LalaLaunch.SUBJECT.Behind.Name')))return '--';
  return authorised() && driver===$prop('LalaLaunch.RE.Driver') ? driver : '--';
} catch(e){return '--';}
