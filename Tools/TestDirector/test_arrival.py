"""Synthetic directory API, digest, clock, ambiguity and interruption fixtures."""
import hashlib
import json
from pathlib import Path
from playwright.sync_api import sync_playwright, expect

BASE=Path(__file__).resolve().parent
LIB=json.loads((BASE/'examples/replay.json').read_text())
FIX={p.name:p.read_text() for p in (BASE/'replay').glob('SYNTHETIC*')}
ONE, CAPTURE=sorted(k for k in FIX if '_PropertySnapshot_' in k)
LOG='SYNTHETIC_SimHub.txt'
ROLL='SYNTHETIC_Rolling.csv'
MON='SYNTHETIC_MonitorSystem_Events.csv'


def package(files, offset=60, session='practice-17', sealed=True):
    entries=[dict(name=k,hash=hashlib.sha256(v.encode()).hexdigest() if sealed else None) for k,v in files.items()]
    data=dict(schema='lala.feed/1',synthetic=True,session=session,generation='segment-1',offset=offset,files=entries)
    return {**files,'feed.json':json.dumps(data)}


def test(browser):
    ctx=browser.new_context(offline=True,accept_downloads=True)
    errors=[]
    ctx.on('request',lambda r:errors.append(r.url) if not r.url.startswith(('file:','blob:')) else None)

    def tab():
        p=ctx.new_page()
        p.set_default_timeout(3000)
        p.on('pageerror',lambda err:errors.append(str(err)))
        p.on('dialog',lambda d:d.accept())
        p.clock.install(time='2027-01-01T14:00:00Z')
        p.clock.pause_at('2027-01-01T14:00:01Z')
        p.add_init_script("""window.reads=[];
        window.showDirectoryPicker=async()=>({getFileHandle:async name=>({getFile:async()=>{
          reads.push(name);
          if(!Object.hasOwn(window.files,name))throw Error('Temporarily unavailable');
          return new File([window.files[name]],name);
        }})});""")
        p.goto((BASE/'Test-Director.html').as_uri())
        return p

    p=tab()

    def js(expr):
        return p.evaluate(expr)

    def click(*ids):
        for key in ids:p.locator('#'+key).click()

    def start(idx,**changes):
        library=json.loads(json.dumps(LIB))
        c=library['cards'][0]
        c['points']=[c['points'][idx]]
        c['points'][0]['condition'].update(changes)
        p.locator('#file').set_input_files({'name':'fixture.json','mimeType':'application/json','buffer':json.dumps(library).encode()})
        expect(p.locator('#start')).to_be_enabled()
        click('start')

    def wait():
        for _ in range(100):
            if not js('reading'):return
            p.wait_for_timeout(10)
        raise AssertionError('scan never completed')

    def read(data,first=False):
        p.evaluate('data=>window.files=data',data)
        if first:click('pickFeed')
        else:p.clock.fast_forward(2100)
        wait()

    def accepted(value):
        wait()
        assert js('current(run).result')==value,js('[run.scan,run.events.at(-1)]')

    def fresh():
        click('fresh')

    start(0)
    click('ack')
    read({},True)
    accepted(None)
    read(package({ONE:FIX[ONE]},session='elsewhere'))
    assert js('run.audit.items.size===0 && !run.scan.ready')
    unsafe=package({'../outside.csv':'unknown'})
    read(unsafe)
    assert js('reads.every(n=>n==="feed.json")')
    read(package({ONE:'unsupported,header\nvalue,row\n'}))
    accepted(None)
    read(package({ONE:FIX[ONE][:-4]}))
    accepted(None)
    read(package({ONE:FIX[ONE]}))
    accepted('PASS')
    before=js('run.events.length')
    read(package({ONE:FIX[ONE]}))
    assert js('run.events.length')==before
    read(package({ONE:FIX[ONE].replace('2.62','9.99')}))
    assert js('lateRecords(run).length===1 && run.audit.items.size===2')
    accepted('PASS')
    assert js('run.events.filter(e=>e.type==="JUDGE").length===1')
    print('PASS · missing, malformed, basename isolation, wrong scope, delayed arrival, duplicate, late replacement')
    fresh()
    start(4)
    prefix=FIX[MON].replace('10:00:22','10:00:19')
    full=prefix+FIX[MON].splitlines(True)[1]
    part=package({MON:full})
    part[MON]=full[:-5]
    read(part,True)
    click('ack')
    accepted(None)
    assert js('run.audit.items.size===1')
    read(package({MON:full}))
    accepted('PASS')
    assert js('run.audit.items.size===2')
    print('PASS · growing Monitor file, torn final record, resumed offset and completion')
    fresh()
    start(1)
    read(package({ROLL:FIX[ROLL]},sealed=False),True)
    read(package({ROLL:FIX[ROLL].replace('21.4','20.0')}))
    click('ack')
    accepted('INCONCLUSIVE')
    fresh()
    start(1)
    read(package({ROLL:FIX[ROLL].replace('21.4','20.0')}),True)
    read(package({ROLL:FIX[ROLL].replace('21.4','20.0').replace('10-00-09','10-00-07')}))
    click('ack')
    accepted('INCONCLUSIVE')
    print('PASS · contradictory versions and ambiguous readings block automatic pass')
    fresh()
    start(3)
    click('ack','mark')
    read(package({LOG:FIX[LOG]},sealed=False),True)
    accepted(None)
    read(package({LOG:FIX[LOG],CAPTURE:FIX[CAPTURE],ROLL:FIX[ROLL]}))
    accepted('PASS')
    assert js("run.events.filter(e=>e.type==='MARK').length===1 && run.events.filter(e=>e.type==='REQUEST').length===1")
    assert js("run.events.find(e=>e.type==='JUDGE').data.marker.rolling.length===1")
    restarted=FIX[LOG].splitlines(True)[0].replace('count=7','count=1').replace('17,000','17,400')
    fresh()
    start(3)
    read(package({LOG:FIX[LOG]},sealed=False),True)
    read(package({'SYNTHETIC_old.txt':FIX[LOG],LOG:restarted,CAPTURE:FIX[CAPTURE]}))
    click('ack')
    accepted('INCONCLUSIVE')
    assert js("run.events.find(e=>e.type==='JUDGE').data.marker.receipts.length===2")
    fresh()
    start(3)
    read(package({LOG:FIX[LOG],CAPTURE:FIX[CAPTURE]},offset=0),True)
    read(package({LOG:FIX[LOG],CAPTURE:FIX[CAPTURE]}))
    click('ack')
    accepted('INCONCLUSIVE')
    for files,offset in [({LOG:FIX[LOG]},60),({CAPTURE:FIX[CAPTURE]},60),
                         ({LOG:FIX[LOG],ROLL:FIX[ROLL]},60),({LOG:FIX[LOG],CAPTURE:FIX[CAPTURE]},None),
                         ({LOG:FIX[LOG].splitlines(True)[1],CAPTURE:FIX[CAPTURE]},60)]:
        fresh()
        start(3)
        read(package(files,offset),True)
        click('ack')
        accepted('INCONCLUSIVE')
    print('PASS · independent MARK, two receipts sharing one capture, echo only, rotation, counter restart, unknown zone, PER LAP coexistence')
    for op,target,values,duration,verdict in [
       ('maintained','true','true,true,true',3,'PASS'),('maintained','true','true,false,true',3,'FAIL'),
       ('maintained','true','true,true,true',6,'INCONCLUSIVE'),('transition','false → true','false,true,true',0,'PASS'),
       ('transition','true → false','false,false,true',0,'INCONCLUSIVE'),('state','true','true,true,true',0,'PASS'),
       ('state','true','false,false,false',0,'FAIL'),('max','10','10,10,10',0,'PASS'),('min','11','10,10,10',0,'FAIL'),
       ('near','0','1e-20,1e-20,1e-20',0,'FAIL'),('min','0','NaN,NaN,NaN',0,'INCONCLUSIVE'),
       ('near','0','1e-999,1e-999,1e-999',0,'INCONCLUSIVE')]:
        fresh()
        start(1,op=op,target=target,key='Debug.EventMarkerPressed',durationSec=duration,
              until='2027-01-01T10:00:10.000Z',tolerance=0)
        read(package({ROLL:FIX[ROLL].replace('false,false,true',values)}),True)
        click('ack')
        accepted(verdict)
    fresh()
    start(4,target='MISSING')
    read(package({MON:FIX[MON]}),True)
    click('ack')
    accepted('INCONCLUSIVE')
    print('PASS · thresholds, discrete, transition, sampled duration, invalid values, absent events')
    # Stop publication at a specific event. A close-time HOLD cannot update the previous slot.
    def interrupt(condition):
        p.evaluate("""when=>{
          const original=Storage.prototype.setItem;
          let failed=false;
          Storage.prototype.setItem=function(k,v){
           const x=JSON.parse(v);
           if(failed||when===x.record.events.at(-1).type||when==='PENDING'&&x.pending){
             failed=true; throw Error('Simulated write failure');
           }
           original.call(this,k,v);
          };
        }""",condition)

    def restart():
        nonlocal p
        p.close()
        p=tab()
        click('recover')
        assert js('run.held && !run.ended && !deck.endSeq && settings.voice==="off" && settings.device==="off" && !reader')

    fresh()
    start(0)
    interrupt('SCAN')
    read(package(FIX),True)
    expect(p.locator('#durability')).to_contain_text('failed')
    restart()
    assert js('run.audit.items.size===17 && !run.scan')
    read(package(FIX),True)
    assert js('run.audit.items.size===17 && run.scan.ready')
    click('hold')
    interrupt('JUDGE')
    click('ack')
    accepted('PASS')
    restart()
    assert js('current(run).ackAt!==null && !current(run).result')
    click('hold')
    accepted(None)
    read(package(FIX),True)
    accepted('PASS')
    assert js('run.events.filter(e=>e.type==="JUDGE").length===1')
    fresh()
    start(1)
    read(package(FIX),True)
    click('ack')
    accepted('FAIL')
    click('repeat')
    p.clock.fast_forward(5200)
    interrupt('HOLD')
    restart()
    assert js('run.attempts.length===2 && run.attempts[0].result==="FAIL" && run.elapsed>=5000')
    click('assist','demoPreset','applyControls','long3')
    assert js('deck.endSeq && run.held')
    interrupt('ASSIST')
    restart()
    assert js('run.events.at(-1).data.pending && run.attempts.length===2')
    click('hold')
    read(package(FIX),True)
    click('ack')
    accepted('INCONCLUSIVE')
    click('hold')
    p.close()
    p=tab()
    js("localStorage.setItem(slots[serialEA%2],'{broken')")
    click('recover')
    assert js('run.held && run.attempts.length===2 && !deck.endSeq')
    print('PASS · interrupted ingestion, decision, retry, timed checkpoint, pending END, held and torn publication recovery')
    assert not errors,errors
    ctx.close()


if __name__=='__main__':
    with sync_playwright() as pw:
        b=pw.chromium.launch()
        test(b)
        b.close()
