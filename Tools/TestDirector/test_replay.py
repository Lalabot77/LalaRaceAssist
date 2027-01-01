"""Synthetic end-to-end checkpoint. No installed evidence or hardware."""
from pathlib import Path
from playwright.sync_api import sync_playwright,expect
import argparse,json,tempfile
ROOT=Path(__file__).resolve().parent
FIX=ROOT/'replay'

def exercise(browser,out):
    ctx=browser.new_context(offline=True,accept_downloads=True,viewport={'width':1366,'height':920})
    failures=[]
    ctx.on('request',lambda r: failures.append(r.url) if not r.url.startswith(('file:','blob:')) else None)
    def open_page():
        p=ctx.new_page()
        p.on('dialog',lambda d:d.accept())
        p.on('pageerror',lambda e:failures.append(str(e)))
        p.set_default_timeout(3000)
        p.goto((ROOT/'Test-Director.html').as_uri())
        return p
    p=open_page()
    def el(i):return p.locator('#'+i)
    def click(*keys):
        for i in keys:el(i).click()
    def load(file):
        el('file').set_input_files(file)
    def capture(name):
        p.evaluate('window.scrollTo(0,0)')
        p.screenshot(path=out/(name+'.png'))
    def batch():
        el('batch').set_input_files(sorted(FIX.iterdir()))
        p.evaluate('async()=>{while(reading)await new Promise(r=>setTimeout(r,10))}')
        assert p.evaluate('run.scan.ready'),p.evaluate('run.scan')
    def save(i,name):
        with p.expect_download() as d:click(i)
        d.value.save_as(out/name)
    load(ROOT/'examples/replay.json')
    expect(el('campaign')).to_contain_text('Replay checks')
    click('start')
    batch()
    click('ack','ack')
    assert p.evaluate('run.attempts.map(a=>a.result)')==['PASS','FAIL']
    capture('assessment')
    prior=p.evaluate('run.events')
    batch()
    assert p.evaluate('run.events')==prior
    p.close()
    p=open_page()
    click('recover')
    expect(el('state')).to_contain_text('ON HOLD')
    assert p.evaluate('run.events.slice(0,'+str(len(prior))+')')==prior
    assert p.evaluate("run.events.at(-1).type==='RECOVER'")
    restored=p.evaluate("run.events.length")
    assert p.evaluate('settings.device==="off"&&settings.voice==="off"&&!deck.endSeq&&!reader')
    batch()
    assert p.evaluate('run.events.length')==restored
    capture('recovered')
    click('hold','next','ack','next','ack','ack')
    assert p.evaluate('run.attempts.map(a=>a.result)')==['PASS','FAIL','INCONCLUSIVE','PASS','PASS']
    p.locator('[data-revise="2"]').click()
    el('verdict').select_option('INCONCLUSIVE')
    el('reason').fill('Verify the timer reference before accepting the discrepancy.')
    click('recordRevision')
    capture('discrepancy')
    save('text','replay-report.txt')
    save('json','replay-results.json')
    data=json.loads((out/'replay-results.json').read_text())
    assert data['schema']=='lala.results/4'
    index=data['analysis']
    assert not index['outstanding'] and not index['late'] and len(index['interruptions'])==1
    assert index['decisions'][1]['original']=='FAIL' and index['decisions'][1]['current']=='INCONCLUSIVE'
    scan=data['events'][index['lastScan']-1]['data']
    assert sum(len(f['locations']) for f in scan['files'])==17
    assert data['evidence']['revisions'][0]['previous']=='FAIL'
    assert data['evidence']['coverage'][1]['reviewed']=='INCONCLUSIVE'
    marker=next(e['data']['marker'] for e in data['events'] if 'marker' in e['data'])
    assert [len(marker[x]) for x in ['receipts','echoes','captures','rolling']]==[1,1,1,1]
    assert marker['association']=='INFERRED'
    assert 'DISCREPANCIES' in (out/'replay-report.txt').read_text()
    p.close()
    p=open_page()
    load(out/'replay-results.json')
    expect(el('state')).to_contain_text('ENDED')
    assert p.evaluate('run.events.slice(0,-1)')==data['events']
    load(ROOT/'examples/replay-results.json')
    expect(el('state')).to_contain_text('ENDED')
    click('fresh')
    load(ROOT/'examples/replay.json')
    click('edit')
    el('rTol').fill('0.10')
    click('commit','start','ack')
    assert p.evaluate('run.card.revision===2 && point(run).condition.tolerance===0.1 && !current(run).result')
    batch()
    assert p.evaluate('run.attempts[0].result==="PASS"')
    assert not failures,failures
    print('PASS · sealed windows, duplicate discovery, interruption, MARK, override, reports and reopening')
    ctx.close()

if __name__=='__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('--artifacts',type=Path)
    args=parser.parse_args()
    with tempfile.TemporaryDirectory() as temp,sync_playwright() as pw:
        out=args.artifacts or Path(temp)
        out.mkdir(exist_ok=True,parents=True)
        b=pw.chromium.launch()
        print(b.version)
        exercise(b,out)
        b.close()
