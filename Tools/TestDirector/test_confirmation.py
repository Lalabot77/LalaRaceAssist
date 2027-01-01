"""004DA offline tests. Injected WebView2 messages exercise routing only, never native qualification."""
import argparse
import json
from pathlib import Path
from tempfile import TemporaryDirectory

from playwright.sync_api import expect, sync_playwright
from test_companion import HOST, ROOT


def exercise(browser, dest):
    ctx = browser.new_context(offline=True, accept_downloads=True, viewport={'width': 1024, 'height': 768})
    errors = []
    ctx.on('request', lambda req: errors.append(req.url) if not req.url.startswith(('file:', 'blob:')) else None)

    def page(host=False):
        tab = ctx.new_page()
        tab.on('pageerror', lambda e: errors.append(str(e)))
        tab.on('dialog', lambda d: d.accept())
        tab.set_default_timeout(3000)
        tab.clock.install(time='2027-01-01T12:00:00Z')
        tab.clock.pause_at('2027-01-01T12:00:01Z')
        if host:
            tab.add_init_script(HOST)
        tab.goto((ROOT/'Test-Director.html').as_uri())
        return tab

    p = page()

    def click(*ids):
        for key in ids:
            p.locator('#'+key).click()

    def js(expr):
        return p.evaluate(expr)

    def load(path):
        with p.expect_file_chooser() as chooser:
            click('load')
        chooser.value.set_files(path)
        expect(p.locator('#fresh')).to_be_enabled()

    def save(key, name):
        with p.expect_download() as download:
            click(key)
        path = dest/name
        download.value.save_as(path)
        return path

    def demo():
        click('assist', 'demoPreset', 'applyControls')

    def state():
        return js('[run.id,run.index,run.held,run.ended,run.attempts,summary(run),reviewData(run)]')

    # Start from a real v1 retry with a running time limit. Add evidence before the request.
    load(ROOT/'examples/interrupted.json')
    click('review', 'importEvidence')
    p.locator('#eFiles').set_input_files(ROOT/'fixtures/SYNTHETIC_MonitorSystem_Events.csv')
    click('readFiles')
    expect(p.locator('#dialog')).not_to_be_visible()
    click('back')
    demo()
    click('tap3')
    p.locator('#value').fill('20')
    before = state()
    click('long3')
    seq = js('deck.endSeq')
    assert seq and js('!run.ended && !run.held && document.querySelector("#content").inert')
    expect(p.get_by_role('alert').filter(has_text='End test?')).to_be_visible()
    ms = js('elapsed()')
    p.clock.fast_forward(90000)
    assert js('elapsed()') == ms
    for key in ['sample','inconclusive','next','hold','repeat']:
        js("document.getElementById('%s')?.click()"%key)
    js("action('END');action('NEXT');action('ASSESS',{result:'PASS',actual:'x'})")
    assert state()==before and js('deck.endSeq')==seq
    assert js('document.documentElement.scrollWidth<=innerWidth')
    p.screenshot(path=dest/'confirmation.png')
    click('muteCue')
    assert js('!deck.cue && deck.endSeq')
    click('muteCue')
    assert js('deck.caption.includes("confirm")')
    click('cancelEnd')
    assert state()==before and js('!deck.endSeq && elapsed()')==ms
    assert js('deck.caption.includes("cancelled") && !deck.caption.includes("confirm")')
    expect(p.locator('#value')).to_have_value('20')
    click('sample')
    assert js("point(run).id==='distance' && run.attempts.at(-2).result==='PASS'")
    print('PASS · v1 retry, timer and scoring suspended, prior evidence and sample retained, progression restored')

    click('tap3','long3','cancelEnd')
    assert js('run.held && !run.ended && !deck.endSeq')
    click('long3')
    checkpoint = save('save','cancelled.json')
    obj = json.loads(checkpoint.read_text())
    assert obj['schema']=='lala.session/3' and obj['state']['held'] and not obj['state']['ended']
    assert any('END CANCELLED' in e['data'].get('detail','') and 'save' in e['data']['detail'] for e in obj['events'])
    assert not any(e['type']=='END' for e in obj['events'])
    p.close()
    p = page()
    load(checkpoint)
    assert js('run.held && !deck.endSeq && !run.ended && !bridge')
    demo()
    click('tap3','long3','review')
    assert js('run.held && !deck.endSeq && !deck.cue')
    click('back','long3','confirmEnd')
    assert js('run.ended && !deck.endSeq && !deck.cue')
    assert js("summary(run).at(-1).status==='OUTSTANDING'")
    report = save('text','confirmed.txt').read_text()
    result = json.loads(save('json','confirmed.json').read_text())
    for key in ['END REQUEST','END CANCELLED','END CONFIRMED']:
        assert key in report
    assert result['results']==obj['results'] and result['evidence']==obj['evidence']
    assert sum(e['type']=='END' for e in result['events'])==1
    assert all(e['data']['source']=='SYNTHETIC' for e in result['events'] if e['data'].get('kind')=='Control')
    load(dest/'confirmed.json')
    assert js('!deck.endSeq && run.ended')
    print('PASS · held cancellation, save/restart, review, confirmed END, outstanding points and both reports')
    p.close()

    # Native-side protocol simulation only. Do not export these fabricated WINMM or WINDOWS messages.
    p = page(True)
    js("reply({type:'inventory',devices:[{id:'fixture',name:'Fixture wheel',count:32}],voices:['Fixture voice']})")

    def arm():
        click('assist')
        p.locator('#inputDevice').select_option('fixture')
        p.locator('#voiceSelect').select_option('Fixture voice')
        p.locator('#reserve').select_option('8')
        p.locator('#bind0').fill('5')
        p.locator('#safeButtons').check()
        click('applyControls')
        js("reply({type:'armed',device:'fixture'})")

    def mask(bits, ms, extra=''):
        js("reply({type:'buttons',device:'fixture',token:deck.token,mask:%d,ms:%d%s})"%(bits,ms,extra))

    def pulse(bits, at, duration=100):
        mask(0,at-1)
        mask(bits,at)
        mask(0,at+duration)

    arm()
    click('start')
    initial = state()
    mask(0,0)
    mask(8,100)
    mask(8,1900)
    mask(8,2700)
    assert not js('deck.endSeq || run.ended')
    mask(0,2800)
    req = js('deck.endSeq')
    prompt = js('outbox.at(-1)')
    assert req and prompt['type']=='speak' and '5 to confirm' in prompt['text']
    assert js("run.events.at(deck.endSeq-1).data.source==='WINMM'")
    assert not p.locator('#confirmEnd').count()
    mask(0,2810)
    mask(16,2860)
    mask(0,2960)
    mask(16,3300,',serial:1')
    mask(0,3400)
    mask(16,3800,',token:-1')
    mask(0,3900)
    pulse(8,4300,1700)
    mask(8,6400)
    mask(24,6500)
    mask(16,6600)
    mask(0,6700)
    for index,bits in enumerate([2,4,128,16,2,4]):
        pulse(bits,7100+index*1300,100 if index<3 else 800)
    assert js('deck.endSeq')==req and state()==initial
    pulse(8,15100)
    assert not js('deck.endSeq') and state()==initial
    assert js('outbox.at(-1).text.includes("cancelled") && outbox.slice(-3).some(x=>x.type==="stop")')
    active = js('deck.cue.seq')
    js("reply({type:'audio',status:'Completed',seq:%d,token:%d})"%(prompt['seq'],prompt['token']))
    assert js('deck.cue.seq')==active
    print('PASS · fixture release edges, rebinding, repeated request, bounce, stale/duplicate messages, overlap, speech invalidation')

    pulse(8,15500,1600)
    assert js('deck.endSeq')
    js("reply({type:'lost',device:'fixture'})")
    assert js('!deck.endSeq && !deck.armed && run.held && !run.ended')
    pulse(16,17500)
    arm()
    pulse(16,18000)
    assert js('run.held && !run.ended && !deck.endSeq')
    pulse(8,18500,1700)
    assert js('deck.endSeq && run.held')
    pulse(16,20600)
    pulse(16,21000)
    assert js("run.ended && !deck.endSeq && !deck.cue && run.events.filter(e=>e.type==='END').length===1")
    assert js("!run.events.some(e=>['ACK','ASSESS','SAMPLE','MARK','NEXT'].includes(e.type))")
    assert js('run.attempts')==initial[4]
    click('fresh','observe','start')
    count = js('outbox.length')
    pulse(8,22000,1800)
    pulse(16,24300)
    assert js('!run.ended && !deck.endSeq && !deck.cue && !run.events.some(e=>e.type==="ASSIST")')
    click('hold','hold','end')
    assert js('!outbox.slice(%d).some(e=>e.type==="speak")'%count)
    assert not errors,errors
    print('PASS · fixture disconnect/re-arm, separate confirmation, no accidental verdict or MARK, silent OBSERVE')
    ctx.close()


if __name__ == '__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('--artifacts',type=Path)
    args=parser.parse_args()
    with TemporaryDirectory() as tmp, sync_playwright() as pw:
        out=args.artifacts or Path(tmp)
        out.mkdir(parents=True,exist_ok=True)
        b=pw.chromium.launch()
        print(b.version)
        exercise(b,out)
        b.close()
