"""Synthetic rendered checks for reviewed eligibility and live evidence changes."""
from copy import deepcopy
import argparse
import json
from pathlib import Path
import tempfile
from playwright.sync_api import sync_playwright, expect
from make_cases import build
from test_arrival import FIX, CAPTURE, LOG, MON, package

ROOT=Path(__file__).resolve().parent

def file(name, obj):
    data=obj if isinstance(obj,str) else json.dumps(obj)
    return dict(name=name,mimeType='application/octet-stream',buffer=data.encode())

def exercise(browser, checks, before, out):
    ctx=browser.new_context(offline=True,accept_downloads=True,viewport={'width':1440,'height':1020})
    errors=[]
    ctx.on('request',lambda r:errors.append(r.url) if not r.url.startswith(('file:','blob:')) else None)
    def tab():
        t=ctx.new_page()
        t.set_default_timeout(4500)
        t.on('pageerror',lambda e:errors.append(str(e)))
        t.on('dialog',lambda d:d.accept())
        t.goto((ROOT/'Test-Director.html').as_uri())
        return t
    p=tab()
    def el(i):return p.locator('#'+i)
    def click(*ids):
        for i in ids:el(i).click()
    def js(expr):return p.evaluate(expr)
    def load(obj):
        el('file').set_input_files(file('input.json',obj))
    def start(lib):
        if js('!!run'):click('fresh')
        load(lib)
        expect(el('campaign')).to_contain_text(lib['cards'][0]['title'])
        click('start')
        assert js('run.card')==lib['cards'][0]
    def batch(files):
        if isinstance(files,str):inputs=list((checks/files).glob('*'))
        else:inputs=[file(k,v) for k,v in files.items()]
        with p.expect_file_chooser() as fc:click('pickBatch')
        fc.value.set_files(inputs)
        for _ in range(300):
            if js('!reading && !!run.scan'):return
            p.wait_for_timeout(10)
        raise AssertionError(('scan unfinished',el('feed').inner_text(),errors))
    def link(target='a:1',query='',conflict=False):
        click('browse')
        if query:el('query').fill(query)
        if target:el('target').select_option(target)
        if conflict:el('conflict').check()
        el('why').fill('Inspect the synthetic observation against the declared criterion')
        click('link' if target else 'unlink')
        expect(el('dialog')).not_to_be_visible()
    def revise(verdict):
        p.locator('[data-revise="1"]').click()
        el('verdict').select_option(verdict)
        el('reason').fill('Operator decision from the disconnected exercise')
        click('recordRevision')
        expect(el('dialog')).not_to_be_visible()
    def save(key):
        with p.expect_download() as d:click(key)
        return d.value.path().read_text()
    def shot(label):
        if out:
            expect(el('toast')).to_be_hidden()
            p.evaluate('window.scrollTo(0,0)')
            p.screenshot(path=out/(('before-' if before else 'after-')+label+'.png'))
    def result():
        return js('integrityData(run).attempts[0].supported')
    def review(files,ack=True):
        start(monitor)
        if ack:click('ack')
        click('inconclusive','next')
        batch(files)
        link(query='CAUTION' if isinstance(files,dict) and MON in files and CAPTURE in files else '')
        revise('PASS')
    monitor=json.loads((checks/'monitor.json').read_text())
    review('one-tick-late')
    ed1=result()
    shot('review')
    text=save('text')
    record=json.loads(save('json'))
    if before and out:(out/'review-history.json').write_text(json.dumps(record,separators=(',',':')))
    assert record['integrity']['original']['INCONCLUSIVE']==record['integrity']['reviewed']['PASS']==1
    assert record['integrity']['supported'][ed1]==1
    load(record)
    expect(el('integrity')).to_contain_text('Reviewed decisions · PASS 1')
    assert result()==ed1
    p.close()
    p=tab()
    click('recover')
    assert result()==ed1 and js('!deck.armed && !deck.endSeq')
    print('ED-1 · original INCONCLUSIVE, reviewed PASS, supported',ed1,'including JSON and recovery')

    live=json.loads((checks/'timing.json').read_text())
    card=live['cards'][0]
    card.update(id='live-order',title='Live status')
    manual=dict(id='observation',title='Driver check',instruction='Record the display text',
                expected='Driver observes the selected display',enabled=True,initial='SYNTHETIC · offline observation',
                ack=True,limitSec=0,condition=None)
    card['points'].append(manual)
    start(live)
    batch('ordered')
    click('ack','ack')
    first=p.locator('[data-preview="0"]')
    expect(first).to_contain_text('✓')
    el('actual').fill('Display still readable')
    el('note').fill('Unsubmitted draft')
    el('ref').fill('case 2')
    extra={LOG:FIX[LOG],CAPTURE:FIX[CAPTURE],CAPTURE.replace('-18-000','-18-500'):FIX[CAPTURE]}
    batch(package(extra))
    assert result()=='INCONCLUSIVE'
    tick='✓' in first.inner_text()
    print('ED-2 · current support INCONCLUSIVE, rendered tab',first.inner_text())
    shot('live')
    assert el('note').input_value()=='Unsubmitted draft' and el('ref').input_value()=='case 2'
    assert el('actual').input_value()=='Display still readable'
    if before:
        assert ed1=='PASS' and tick
        ctx.close()
        return
    assert (ed1,tick)==('INCONCLUSIVE',False),(ed1,tick)
    expect(first).to_contain_text('?')
    assert first.locator('.PASS').count()==0
    expect(el('state')).to_contain_text('0 SUPPORTED PASS')
    expect(el('feed')).to_contain_text('A1 supported INCONCLUSIVE')
    assert record['integrity']['outstanding']==['monitor']
    assert 'outside window' in text and 'Supported now · PASS 0' in text
    if out:
        (out/'reviewed-report.txt').write_text(text)
        (out/'reviewed-results.json').write_text(json.dumps(record,separators=(',',':')))
        (out/'live.json').write_text(json.dumps(live,indent=2)+'\n')
    click('pass','next')
    expect(el('integrity')).to_contain_text('Supported now · PASS 1')
    expect(el('integrity')).to_contain_text('Outstanding discrepancies · marker')
    assert js('integrityData(run).original.PASS===2')
    assert js('integrityData(run).attempts[1].supported')=='PASS'
    assert p.locator('.review').first.locator('b').first.inner_text()=='Supported · INCONCLUSIVE'
    live_report=json.loads(save('json'))
    assert live_report['integrity']['supported']['PASS']==1
    assert 'Display still readable' in save('text')
    assert sum(e['type']=='NOTE' for e in live_report['events'])==1
    p.close()
    p=tab()
    click('recover')
    assert js('integrityData(run)')==live_report['integrity']
    print('PASS · rendered live update, retained drafts, manual-only criterion, summary, review and recovery')

    first=p.locator('[data-preview="0"]')
    # A manual point does not need a file. Explicit conflicts still matter.
    mixedlib=deepcopy(monitor)
    mixedlib['cards'][0]['points'].insert(0,deepcopy(manual))
    if out:(out/'mixed.json').write_text(json.dumps(mixedlib,indent=2)+'\n')
    observed=[]
    mixed_records=[]
    for sample in (False,True):
        candidate=deepcopy(mixedlib)
        if sample:
            candidate['cards'][0]['points'][0]['condition']=dict(key='demo',unit='s',target=2,tolerance=0,sample=2,maxAgeSec=4)
        start(candidate)
        click('ack')
        if sample:click('sample')
        else:
            el('actual').fill('Display text confirmed by driver')
            click('pass','next')
        assert result()=='PASS' and js('run.audit.items.size===0')
        expect(first).to_contain_text('✓')
        click('review')
        batch('on-close')
        assert result()=='PASS'
        link()
        assert result()=='PASS'  # unrelated, unflagged optional evidence
        link('a:1',conflict=True)
        observed.append(result())
        assert js('integrityData(run).attempts[0].reviewed')=='PASS'
        if not sample:shot('manual-conflict')
        mixed_records.append(json.loads(save('json')))
        link('p:observation',conflict=True)
        observed.append(result())
        link('p:monitor',conflict=True)
        assert result()=='PASS'  # a different point's unresolved issue
        link(None)
        assert result()=='PASS'
        click('back')
        expect(first).to_contain_text('✓')
    for required in (True,False):
        candidate=deepcopy(mixedlib)
        candidate['cards'][0]['points'][0]['ack']=required
        start(candidate)
        click('inconclusive','next','review')
        batch('on-close')
        link()
        revise('PASS')
        observed.append(result())
        assert js('integrityData(run).attempts[0].reviewed')=='PASS'
        if required:mixed_records.append(json.loads(save('json')))
    print('Mixed · manual attempt/point, sample attempt/point, required/optional ACK',observed)
    assert observed==['INCONCLUSIVE']*5+['PASS']
    prior=json.loads((ROOT/'fixtures/old-mixed.json').read_text())
    assert prior['integrity']['supported']['PASS']==1
    mixed_records.append(prior)
    for portable in mixed_records:
        load(portable)
        expect(el('integrity')).to_contain_text('Supported now · PASS 0')
        assert js('run.events.slice(0,-1)')==portable['events']
        assert js('integrityData(run).attempts[0].reviewed')=='PASS'
        click('back')
        expect(first).to_contain_text('?')
    print('PASS · manual observation without files, explicit and unrelated conflicts, required and optional ACK, mixed portable history')


    old=json.loads((ROOT/'fixtures/old-reviewed.json').read_text())
    load(old)
    expect(el('integrity')).to_contain_text('outside window')
    assert js('run.events.slice(0,-1)')==old['events']
    assert js('integrityData(run).supported.PASS')==0
    assert old['integrity']['supported']['PASS']==1
    assert js('run.audit.revisions.length')==1
    new=json.loads(save('json'))
    assert new['integrity']['policy']=='004EE'
    assert new['integrity']['reviewed']['PASS']==1
    load(new)
    expect(el('integrity')).to_contain_text('outside window')
    assert js('integrityData(run)')==new['integrity']
    p.evaluate("record=>localStorage.setItem(slots[0],JSON.stringify({serial:10000,at:record.state.elapsedMs,record}))",old)
    p.close()
    p=tab()
    click('recover')
    expect(el('integrity')).to_contain_text('outside window')
    assert js('!deck.armed && !deck.endSeq && settings.voice==="off"')
    assert result()=='INCONCLUSIVE'
    print('PASS · verified old projection, original history, re-export and recovered historical manual decision')

    review('on-close')
    assert result()=='PASS'
    expect(el('integrity')).to_contain_text('Outstanding discrepancies · none')
    for v in ['FAIL','INCONCLUSIVE','PASS']:
        revise(v)
        assert result()==v
    assert js('run.audit.revisions.map(r=>r.result)')==['PASS','FAIL','INCONCLUSIVE','PASS']
    shot('valid-review')
    link('p:monitor')
    assert result()=='INCONCLUSIVE'
    expect(el('integrity')).to_contain_text('Supported now · PASS 0')
    link()
    assert result()=='PASS'
    link(None)
    assert result()=='INCONCLUSIVE'
    withdrawn=json.loads(save('json'))
    load(withdrawn)
    expect(el('integrity')).to_contain_text('unlinked')
    assert js('integrityData(run)')==withdrawn['integrity']
    link()
    assert result()=='PASS'
    batch('ordered')
    assert result()=='INCONCLUSIVE'
    batch('on-close')
    assert result()=='PASS'
    batch(package({MON:FIX[MON]},session='wrong-session'))
    expect(el('integrity')).to_contain_text('Supported now · PASS 0')
    batch('on-close')
    assert result()=='PASS'
    conflict=FIX[MON].replace('22.0000000','24.0000000').replace('CHECK FUEL DATA','DIFFERENT')
    batch(package({MON:conflict}))
    assert result()=='INCONCLUSIVE'
    expect(el('integrity')).to_contain_text('Later evidence')
    assert js("[...run.audit.items.values()].filter(i=>i.file.format==='MonitorSystem').length")==2
    assert js('run.audit.items.size')==5
    batch('on-close')
    assert result()=='INCONCLUSIVE'
    print('PASS · eligible review, successive revisions, reassignment, unlink, current scan membership, wrong session and late conflict')

    # An already imported but previously unrelated row can be flagged later.
    mixed={MON:FIX[MON],CAPTURE:FIX[CAPTURE]}
    review(package(mixed))
    assert result()=='PASS'
    link(query='Fuel.LiveFuelPerLap_Stable',conflict=True)
    assert result()=='INCONCLUSIVE','A new explicit contradiction cannot retain support'
    expect(el('integrity')).to_contain_text('Unresolved contradiction')
    link('p:monitor','Fuel.LiveFuelPerLap_Stable',True)
    assert result()=='INCONCLUSIVE'
    link(None,'Fuel.LiveFuelPerLap_Stable')
    assert result()=='PASS'
    review('one-tick-late')
    batch('on-close')
    assert result()=='INCONCLUSIVE'
    link(query='CAUTION')
    # New evidence cannot silently promote a previously unsupported review.
    assert result()=='INCONCLUSIVE'
    revise('INCONCLUSIVE')
    revise('PASS')
    assert result()=='PASS'
    print('PASS · later explicit contradiction on attempt or point and explicit review of new proof')
    review('on-close',False)
    assert result()=='INCONCLUSIVE'
    expect(el('integrity')).to_contain_text('acknowledgement missing')
    review(package({MON:FIX[MON].replace('CHECK FUEL DATA','OTHER')}))
    assert result()=='INCONCLUSIVE'
    review(package({MON:FIX[MON]},sealed=False))
    assert result()=='INCONCLUSIVE'
    review(package({CAPTURE:FIX[CAPTURE]}))
    assert result()=='INCONCLUSIVE'
    print('PASS · no ACK, wrong event, unsealed file and wrong source produce no support')

    # Change the source set repeatedly while an operator is typing on the next point.
    # A simulated directory handle exercises the browser's actual 2 s poll while
    # focus remains in the observation input. No native permission claim.
    first=p.locator('[data-preview="0"]')
    def supply(folder):
        p.evaluate('rows=>window.sources=rows',{f.name:f.read_text() for f in (checks/folder).iterdir()})
    js('''void (window.showDirectoryPicker=async()=>({getFileHandle:async key=>({
          getFile:async()=>new File([window.sources[key]],key)})}))''')
    supply('ordered')
    start(live)
    click('pickFeed')
    expect(el('feed')).to_contain_text('Sealed fixture')
    click('ack')
    expect(first).to_contain_text('✓')
    click('ack')
    el('actual').fill('Keep this typed observation')
    el('actual').evaluate('(e)=>e.setSelectionRange(2,8)')
    el('ref').fill('Keep this reference')
    el('note').fill('Keep this draft')
    el('actual').focus()
    el('actual').evaluate('(e)=>e.setSelectionRange(2,8)')
    for key,tick in [('equal',False),('ordered',False),('ordered',False)]:
        supply(key)
        if key=='equal':expect(first).to_contain_text('?')
        else:js('pollEvidence()')
        assert ('✓' in first.inner_text())==tick
        assert el('actual').input_value()=='Keep this typed observation'
        assert el('actual').evaluate('e=>[e===document.activeElement,e.selectionStart,e.selectionEnd]')==[True,2,8]
        assert el('note').input_value()=='Keep this draft' and el('ref').input_value()=='Keep this reference'
        assert js('run.events.every(e=>e.type!=="NOTE")')
    start(live)
    batch('ordered')
    click('ack')
    for files,expected in [({LOG:FIX[LOG]},False),({LOG:FIX[LOG],CAPTURE:FIX[CAPTURE]},True)]*3:
        batch(package(files))
        assert ('✓' in first.inner_text())==expected
        expect(el('state')).to_contain_text(str(int(expected))+' SUPPORTED PASS')
    assert js('run.events.filter(e=>e.type==="JUDGE").length')==1
    click('review')
    el('attach').select_option('1')
    el('note').fill('Keep this A1 note')
    el('ref').fill('Review reference')
    batch(package(extra))
    assert el('attach').input_value()=='1' and el('note').input_value()=='Keep this A1 note'
    assert el('ref').input_value()=='Review reference'
    expect(el('integrity')).to_contain_text('Supported now · PASS 0')
    print('PASS · rapid support changes, selection and focus, review note target and duplicate suppression')
    assert not errors,errors
    ctx.close()

if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('--before',action='store_true')
    parser.add_argument('--out',type=Path)
    args=parser.parse_args()
    if args.out:args.out.mkdir(exist_ok=True,parents=True)
    with tempfile.TemporaryDirectory() as tmp,sync_playwright() as pw:
        checks=Path(tmp)/'checks'
        build(checks)
        browser=pw.chromium.launch()
        print(browser.version)
        exercise(browser,checks,args.before,args.out)
        browser.close()
