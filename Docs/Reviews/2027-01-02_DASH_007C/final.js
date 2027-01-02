function lastStop(){
 var k=key(),p=phase(),s=D('StateText'),t=T('SessionTime'),age=D('AgeSec');
 var enabled=yes(L('MsgDashShowPitScreen'))&&k&&ok(t);
 var reset=!enabled||root.key!==k||t<root.time||t-root.time>5||s==='EMPTY';
 if(reset){
  root.key=enabled?k:'';root.step=0;root.bad=false;root.age=null;
 }
 root.time=t;
 if(s==='EMPTY')root.completed='';
 if(!enabled||s==='EMPTY'||(k===root.completed&&root.step!==3))return false;
 if(lane()&&p===5){root.bad=true;root.step=0}
 if(root.bad)return false;
 // The first evaluated sample may already be in the stall.
 if(stage()===3&&s==='COLLECTING'&&no(D('Valid'))&&root.step<2){
  root.step=1;return false
 }
 if(root.step===1&&s==='COLLECTING'&&no(D('Valid'))&&
   ((lane()&&(p===3||p===4))||(road()&&(p===0||p===5))))return false;
 if(!road()||!no(T('PlayerCarInPitStall'))||(p!==0&&p!==5)){
  root.step=0;return false
 }
 if(root.step===1||root.step===2){
  if(s==='LANE_EXIT'||s==='AWAITING_OUT_LAP'){root.step=2;return false}
  // Separate getters can straddle the FINAL / Valid publication.
  if(root.step===2&&s==='FINAL'&&!yes(D('Valid')))return false;
 }
 if(root.step<2||s!=='FINAL'||!yes(D('Valid'))||!ok(age)||age>=5||
    (root.age!==null&&age<root.age)||!no(L('PitScreenActive'))||key()!==k){
  root.step=0;return false
 }
 root.completed=k;root.age=age;root.step=3;
 // Age is CORE's elapsed wall time since finalisation, including covered time.
 return !higher()&&!warning()&&no(L('Pit.Command.Active'))
}
