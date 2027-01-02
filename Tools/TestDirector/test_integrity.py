"""Public synthetic cases only. Run with --before on the pinned 004EA source."""
import argparse
import json
from copy import deepcopy
from pathlib import Path
from playwright.sync_api import sync_playwright, expect
from test_arrival import LIB, FIX, MON, LOG, CAPTURE, ONE, ROLL, package

ROOT=Path(__file__).resolve().parent
CLOSE='2027-01-01T10:00:24'
OPEN='2027-01-01T10:00:20'
CAUSE='Did MARK cause this Snapshot capture?'

def upload(name,content):
    if not isinstance(content,str):
        content=json.dumps(content)
    return dict(name=name,mimeType='application/octet-stream',buffer=content.encode())

def run(b,before,out):
    ctx=b.new_context(offline=True,accept_downloads=True,viewport={'width':1366,'height':900})
    errors=[]
    ctx.on('request',lambda r:errors.append(r.url) if not r.url.startswith(('file:','blob:')) else None)
    def tab():
        p=ctx.new_page()
        p.set_default_timeout(3500)
        p.on('pageerror',lambda e:errors.append(str(e)))
        p.on('dialog',lambda d:d.accept())
        p.goto((ROOT/'Test-Director.html').as_uri())
        return p
    p=tab()
    def js(code):return p.evaluate(code)
    def el(name):return p.locator('#'+name)
    def click(*names):
        for name in names:el(name).click()
    def load(obj):
        el('file').set_input_files(upload('campaign.json',obj))
    def start(index,expected=None,legacy=False,**changes):
        if js('!!run'):click('fresh')
        lib=deepcopy(LIB)
        card=lib['cards'][0]
        point=card['points'][index]
        card['points']=[point]
        if expected:point['expected']=expected
        if legacy:point['condition'].pop('relation',None)
        point['condition'].update(changes)
        load(lib)
        expect(el('campaign')).to_contain_text('Replay checks')
        click('start')
        assert js('run.card')==card
    def batch(files,offset=60):
        el('batch').set_input_files([upload(k,v) for k,v in package(files,offset).items()])
        for _ in range(200):
            if js('!reading && !!run.scan'):return
            p.wait_for_timeout(15)
        raise AssertionError('scan did not finish')
    def snap(name):
        if out:
            expect(el('toast')).to_be_hidden(timeout=5000)
            p.screenshot(path=out/(name+'.png'))
    def event(stamp):
        return {MON:FIX[MON].replace(OPEN[:-2]+'22.0000000Z',stamp)}
    def pair(clock='17,000'):
        return {LOG:FIX[LOG].replace('17,000',clock),CAPTURE:FIX[CAPTURE]}
    def judge(files,offset=60):
        batch(files,offset)
        click('ack')
        return js('current(run).result')
    results={}
    for name,stamp in [('tick',CLOSE+'.0000001Z'),('subms',CLOSE+'.0009000Z')]:
        start(4)
        results[name]=judge(event(stamp))
        if before and out and name=='tick':(out/'old-event.json').write_text(json.dumps(js('portable(run)')))
        if name=='tick':snap(('before' if before else 'after')+'-boundary')
    for name,clock in [('legacy-causal','17,000'),('equal','18,000')]:
        start(3,CAUSE if name=='legacy-causal' else None,legacy=name=='legacy-causal')
        results[name]=judge(pair(clock))
        if name=='legacy-causal':
            if before and out:(out/'old-causal.json').write_text(json.dumps(js('portable(run)')))
            if before:assert js("run.events.at(-1).data.marker.association")== 'INFERRED'
            snap(('before' if before else 'after')+'-legacy')
    print('Browser verdicts',results)
    assert set(results.values())==({'PASS'} if before else {'INCONCLUSIVE'})
    if before:
        assert not errors,errors
        ctx.close()
        return

    def save(which):
        with p.expect_download() as d:click(which)
        return d.value.path().read_text()

    for stamp,target in [
        ('2027-01-01T10:00:19.9999999Z','INCONCLUSIVE'),
        (OPEN+'.0000000Z','PASS'),(OPEN+'.0000001Z','PASS'),
        ('2027-01-01T10:00:23.9999999Z','PASS'),(CLOSE+'.0000000Z','PASS'),
        (CLOSE+'Z','PASS'),(CLOSE+'.000001Z','INCONCLUSIVE')]:
        start(4)
        assert judge(event(stamp))==target,stamp
        assert js('[...run.audit.items.values()][0].row.stamp')==stamp
    for t,target in [('2027-01-01T23:59:59.9999999Z','PASS'),
                     ('2027-01-02T00:00:00.0000000Z','INCONCLUSIVE')]:
        start(4,**{'from':'2027-01-01T23:59:59Z','until':'2027-01-01T23:59:59.9999999Z'})
        assert judge(event(t))==target
    start(4,until=CLOSE+'.0000001Z')
    assert judge(event(OPEN+'.0000000Z'))=='INCONCLUSIVE'
    assert js('run.events.at(-1).data.observations[0].ageMs')==4000.0001
    assert 'Stale' in js('run.events.at(-1).data.reason')
    # Two disjoint windows separated by exactly one producer tick.
    lib=deepcopy(LIB)
    point=lib['cards'][0]['points'][4]
    nxt=deepcopy(point)
    nxt['id']='following'
    nxt['condition'].update({'from':CLOSE+'.0000001Z','until':CLOSE+'.1Z'})
    lib['cards'][0]['points']=[point,nxt]
    click('fresh')
    load(lib)
    click('start')
    assert judge(event(CLOSE+'.0000001Z'))=='INCONCLUSIVE'
    click('next','ack')
    assert js('current(run).result')=='PASS'
    assert js('current(run).point')=='following'
    assert js("deltaTicks('2027-01-02T00:00:00Z','2027-01-01T23:59:59.9999999Z')===1n")
    assert js("ageMs('2027-01-01T00:00:01.0000001Z','2027-01-01T00:00:00Z')>1000")
    print('PASS · 100 ns, 0.9 ms, inclusive edges, adjacent windows, midnight, mixed precision, freshness')

    for offset,local in [(0,'2027-01-01 10:00'),(-840,'2026-12-31 20:00'),(840,'2027-01-02 00:00'),(-210,'2027-01-01 06:30')]:
        start(3)
        f=pair()
        f[LOG]=f[LOG].replace('2027-01-01 11:00',local)
        assert judge(f,offset)=='PASS'
        assert js('run.events.at(-1).data.marker.causation')=='UNPROVEN'
    for stamp,target in [('17,999','PASS'),('18,000','INCONCLUSIVE'),('18,001','INCONCLUSIVE')]:
        start(3)
        assert judge(pair(stamp))==target
    start(3,CAUSE)
    assert judge(pair())=='INCONCLUSIVE'  # conflicting prose cannot inherit timing authority
    start(3)
    assert judge({**pair(),CAPTURE.replace('-18-000','-18-500'):FIX[CAPTURE]})=='INCONCLUSIVE'
    start(3)
    assert judge({CAPTURE:FIX[CAPTURE]})=='INCONCLUSIVE'
    click('fresh')
    load(json.loads((ROOT/'examples/causal.json').read_text()))
    expect(el('campaign')).to_contain_text('MARK causation')
    click('start')
    expect(el('content')).to_contain_text('No automatic PASS')
    assert judge(pair())=='INCONCLUSIVE'
    click('next')
    expect(el('integrity')).to_contain_text('Supported now · PASS 0')
    snap('causal-review')
    txt=save('text')
    data=json.loads(save('json'))
    if out:
        (out/'causal-report.txt').write_text(txt)
        (out/'causal-results.json').write_text(json.dumps(data,ensure_ascii=False,separators=(',',':')))
    assert 'Causation unproven' in txt and 'Supported now · PASS 0' in txt
    assert data['integrity']['attempts'][0]['causation']=='UNPROVEN'
    assert data['integrity']['original']['PASS']==data['integrity']['reviewed']['PASS']==0
    load(data)
    expect(el('integrity')).to_contain_text('Supported now · PASS 0')
    assert js('run.events.slice(0,-1)')==data['events']
    p.locator('[data-revise="1"]').click()
    assert el('verdict').locator('option[value="PASS"]').count()==0
    click('close')
    for name in ['event','causal']:
        old=json.loads((ROOT/'fixtures'/('old-'+name+'.json')).read_text())
        load(old)
        expect(el('integrity')).to_contain_text('Historical 004EA')
        assert js('run.events.slice(0,-1)')==old['events']
        assert js('integrityData(run).original.PASS===1 && integrityData(run).supported.PASS===0')
        assert 'Historical 004EA' in save('text')
        again=json.loads(save('json'))
        load(again)
        expect(el('integrity')).to_contain_text('Historical 004EA')
        assert js('integrityData(run)')==again['integrity']
    print('PASS · offsets, order, ambiguity, causal contract, reports, frozen legacy evidence and re-export')
    # Independent oracle: generate UTC strings with integer 100 ns positions.
    # Check inclusion across both edges and a full second without using Date.
    for tick in [-10000,-9000,-1,0,1,9000,9999,10000]:
        seconds,frac=divmod(tick,10000000)
        for limit,is_open in [(20,True),(24,False)]:
            iso=f'2027-01-01T10:00:{limit+seconds:02}.{frac:07}Z'
            assert p.evaluate('t=>inWindow(utcTime(t),{from:"'+OPEN+'.000Z",until:"'+CLOSE+'.000Z"})',iso)==(tick>=0 if is_open else tick<=0)
    # The manual importer has a separate ±1 second association path.
    for iso,linked in [('19.9999999',False),('20.0000000',True),('22.0000000',True),('22.0000001',False)]:
        assert p.evaluate("""stamp=>{
          const s={events:[{attempt:1,type:'ACK',utc:'2027-01-01T10:00:21.000Z'}],attempts:[{point:'probe'}]};
          const r=record('row 2','Monitor event','probe','x',{utc:utcTime('2027-01-01T10:00:'+stamp+'Z')});
          return !!correlate(s,{scope:{alignedUtc:true},rows:[r]})[0].link;
        }""",iso)==linked
    # Use independent combinations of order and explicit relation, with no text inference.
    for relation in ['after','caused',None]:
        for clock in ['17,999','18,000','18,001']:
            start(3,legacy=relation is None,**({'relation':relation} if relation else {}))
            verdict=judge(pair(clock))
            assert (verdict=='PASS')==(clock=='17,999' and relation=='after')
    start(3)
    assert judge(pair())=='PASS'
    batch(pair(),offset=0)
    assert js('integrityData(run).supported.PASS')==0
    bad=deepcopy(LIB)
    bad['cards'][0]['points'][3]['condition']['relation']='inferred'
    load(bad)
    expect(el('notice')).to_contain_text('Unsupported evidence relationship')
    click('fresh')
    load(LIB)
    click('edit')
    p.locator('[data-point="3"]').click()
    el('relation').select_option('caused')
    click('commit')
    assert js('library.cards[0].points[3].condition.relation')=='caused'
    assert js('library.cards[0].points[3].expected')=='Prove that MARK caused the one-shot capture.'
    old=json.loads((ROOT/'fixtures/old-causal.json').read_text())
    p.evaluate("record=>localStorage.setItem(slots[0],JSON.stringify({serial:10000,at:record.state.elapsedMs,record}))",old)
    p.close()
    p=tab()
    click('recover')
    expect(el('integrity')).to_contain_text('Historical 004EA')
    assert js('integrityData(run).supported.PASS===0 && !deck.armed && !deck.endSeq')
    start(4)
    incomplete=package({MON:FIX[MON]})
    el('batch').set_input_files(upload('feed.json',incomplete['feed.json']))
    expect(el('feed')).to_contain_text(MON)
    click('ack')
    assert js('!current(run).result')
    print('PASS · independent boundary and eligibility matrix, review anchors, changed clock, contract editor, legacy recovery and unfinished source')

    start(0)
    assert judge({ONE:FIX[ONE]})=='PASS'
    batch({ONE:FIX[ONE].replace('2.62','9.99')})
    assert js('integrityData(run).supported.INCONCLUSIVE===1 && integrityData(run).original.PASS===1')
    assert js('run.events.filter(e=>e.type==="JUDGE").length===1')
    batch({ONE:FIX[ONE].replace('2.62','9.99')})
    assert js('lateRecords(run).length')==1
    p.locator('[data-revise="1"]').click()
    el('verdict').select_option('INCONCLUSIVE')
    el('reason').fill('Inspect conflicting versions')
    click('recordRevision')
    revised=json.loads(save('json'))
    assert revised['integrity']['original']['PASS']==1 and revised['integrity']['reviewed']['INCONCLUSIVE']==1
    load(revised)
    expect(el('integrity')).to_contain_text('Later evidence')
    print('PASS · late conflicting versions retained, duplicate suppression, original and reviewed totals')

    start(1,op='transition',target='false → false',key='Debug.EventMarkerPressed',
          until='2027-01-01T10:00:10.000Z',tolerance=0)
    assert judge({ROLL:FIX[ROLL]})=='INCONCLUSIVE'
    start(4)
    click('ack')
    expect(el('durability')).to_contain_text('Recovery current')
    # Generate an independent 1850-row export. No private evidence.
    header,row=FIX[MON].splitlines(True)
    rows=[row.replace('22.0000000',f'22.{i:07d}').replace('Synthetic','x') for i in range(1850)]
    payload=header+''.join(rows)
    batch({MON:payload})
    assert js('run.audit.items.size')==1850
    assert js('current(run).result')=='PASS'
    expect(el('durability')).to_contain_text('changes newer')
    expect(el('durability')).to_contain_text('exceeds checkpoint capacity')
    expect(el('durability')).to_contain_text('0 records')
    expect(el('durability')).to_contain_text('Save session')
    snap('capacity')
    saved=json.loads(save('save'))
    assert len(saved['evidence']['records'])==1850
    p.close()
    p=tab()
    click('recover')
    assert js('run.held && !deck.armed && !deck.endSeq && settings.voice==="off" && run.audit.items.size===0')
    expect(el('notice')).to_contain_text('0 records restored')
    load(saved)
    expect(el('state')).to_contain_text('ENDED')
    assert js('run.audit.items.size')==1850
    print('PASS · oversized synthetic CSV',len(payload.encode()),'bytes, acknowledged-only checkpoint, portable 1850/1850')
    for name,reason in [('QuotaExceededError','quota exhausted'),('SecurityError','storage denied')]:
        p.close()
        p=tab()
        js("void (Storage.prototype.setItem=function(){throw new DOMException('fixture','"+name+"')})")
        start(0)
        expect(el('durability')).to_contain_text(reason)
        expect(el('durability')).to_contain_text('unavailable for this run')
        assert judge({ONE:FIX[ONE]})=='PASS'
        assert len(json.loads(save('save'))['evidence']['records'])==1
    print('PASS · denied storage and quota failures preserve portable Save session')
    assert not errors,errors
    ctx.close()

if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('--before',action='store_true')
    parser.add_argument('--out',type=Path)
    args=parser.parse_args()
    if args.out:args.out.mkdir(exist_ok=True,parents=True)
    with sync_playwright() as pw:
        b=pw.chromium.launch()
        print(b.version)
        run(b,args.before,args.out)
        b.close()
