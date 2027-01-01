"""Disconnected browser tests. The injected host is a fixture, never an audio or wheel measurement."""
import argparse
import json
from pathlib import Path
from tempfile import TemporaryDirectory

from playwright.sync_api import sync_playwright, expect

ROOT = Path(__file__).resolve().parent
HOST = """
window.outbox=[];
let serial=0;
window.chrome=window.chrome||{};
window.chrome.webview={
 addEventListener:(type,fn)=>window.reply=m=>fn({data:{serial:++serial,...m}}),
 postMessage:m=>outbox.push(m)
};
"""


def exercise(browser, dest):
    errors, external = [], []
    ctx = browser.new_context(offline=True, accept_downloads=True, viewport={'width': 1366, 'height': 900})
    ctx.on('request', lambda req: external.append(req.url) if not req.url.startswith(('file:', 'blob:')) else None)

    def open_page(host=False, minute='00'):
        page = ctx.new_page()
        page.set_default_timeout(3500)
        page.on('dialog', lambda dlg: dlg.accept())
        page.on('pageerror', lambda err: errors.append(str(err)))
        page.clock.install(time=f'2026-12-30T16:{minute}:00Z')
        page.clock.pause_at(f'2026-12-30T16:{minute}:01Z')
        if host:
            page.add_init_script(HOST)
        page.goto((ROOT/'Test-Director.html').as_uri())
        return page

    p = open_page()

    def el(key):
        return p.locator('#'+key)

    def click(*keys):
        for key in keys:
            el(key).click()

    def js(expr):
        return p.evaluate(expr)

    def capture(name):
        p.clock.fast_forward(3500)
        js('window.scrollTo(0,0)')
        assert js('document.documentElement.scrollWidth<=innerWidth')
        p.screenshot(path=dest/(name+'.png'))

    def save(key, name):
        with p.expect_download() as download:
            click(key)
        target = dest/name
        download.value.save_as(target)
        return target

    def load(path):
        with p.expect_file_chooser() as chooser:
            click('load')
        chooser.value.set_files(path)
        expect(el('fresh')).to_be_enabled()

    def demo():
        click('assist', 'demoPreset', 'applyControls')

    assert js('!bridge && !deck.ready')
    click('assist', 'demoPreset')
    el('bind1').fill('1')
    click('applyControls')
    expect(el('error')).to_contain_text('distinct')
    el('bind1').fill('2')
    el('bind1').blur()
    capture('setup')
    click('applyControls', 'start')
    assert js('deck.caption.includes("Fuel burn")')
    click('tap0', 'long0')
    assert js('current(run).id===1 && current(run).ackAt!==null')
    click('tap0')
    assert js('run.index===1 && run.attempts[0].result==="PASS"')
    capture('driving')
    click('tap0', 'tap3')
    assert js('run.held && deck.caption==="On hold."')
    p.set_viewport_size({'width':1024,'height':768})
    capture('hold')
    paused = js('elapsed()')
    p.clock.fast_forward(45000)
    assert paused == js('elapsed()')
    click('tap3', 'tap2')
    assert js('current(run).result==="FAIL" && deck.caption.includes("FAIL")')
    click('long2')
    assert js('run.attempts[1].result==="FAIL" && current(run).id===3 && !current(run).result')
    click('tap0', 'tap1', 'tap0', 'tap0')
    assert js('current(run).result==="FAIL" && current(run).id===4')
    checkpoint = save('save', 'assisted-session.json')
    before = json.loads(checkpoint.read_text())
    assert before['schema']=='lala.session/3' and before['state']['held']
    p.close()
    p = open_page(minute='02')
    load(checkpoint)
    expect(el('state')).to_contain_text('ON HOLD')
    assert js('run.events.slice(0,-1)') == before['events']
    assert js('settings.device==="off" && settings.voice==="off"')
    demo()
    click('tap3', 'tap0', 'tap0')
    assert js('run.events.some(e=>e.outcome==="MISSING") && !current(run).result')
    assert js('deck.caption.includes("missing") && !deck.caption.includes("Continue")')
    click('long1', 'tap0')
    assert js('run.ended && !deck.cue && view==="REVIEW"')
    assert js('run.attempts.map(a=>a.result)') == ['PASS','FAIL','PASS','FAIL','INCONCLUSIVE']
    click('importEvidence')
    el('eFiles').set_input_files(ROOT/'fixtures/SYNTHETIC_MonitorSystem_Events.csv')
    click('readFiles')
    expect(el('dialog')).not_to_be_visible()
    capture('review')
    report = save('text', 'assisted-report.txt').read_text()
    for phrase in ['SYNTHETIC · Control', 'Simulation only', 'EVIDENCE REVIEW', 'SYNTHETIC_MonitorSystem']:
        assert phrase in report
    result = save('json', 'assisted-results.json')
    obj = json.loads(result.read_text())
    times = [e['utc'] for e in obj['events']]
    assert times == sorted(times)
    assert obj['schema']=='lala.results/3' and len(obj['evidence']['records'])==3
    assert all(e['data']['source']=='SYNTHETIC' for e in obj['events'] if e['type']=='ASSIST')
    p.close()
    p = open_page()
    load(result)
    assert js('summary(run)') == obj['results']
    assert js('reviewData(run)') == obj['evidence']
    load(ROOT/'examples/evidence-results.json')
    expect(el('browse')).to_be_enabled()
    assert js('run.audit.items.size===43 && lastVerdict(run,3)==="INCONCLUSIVE"')
    load(ROOT/'examples/interrupted.json')
    expect(el('state')).to_contain_text('ON HOLD')
    demo()
    click('long3')
    assert js('deck.endSeq && run.held && !run.ended')
    click('confirmEnd')
    assert js('run.ended && !deck.cue')
    print('PASS · browser only, full Strategy exercise, synthetic speech, held retry, v1/v2/v3, both reports')
    p.close()

    p = open_page(True)
    assert js('outbox[0].type==="scan"')
    js("""reply({type:'inventory',devices:[{id:'fixture',name:'Simulated wheel',count:32}],voices:['Fixture voice']})""")
    click('assist')
    el('inputDevice').select_option('fixture')
    el('voiceSelect').select_option('Fixture voice')
    el('volume').fill('35')
    el('reserve').select_option('1')
    el('safeButtons').check()
    el('pinWindow').check()
    el('passiveWindow').check()
    click('applyControls')
    expect(el('error')).to_contain_text('MARK')
    el('reserve').select_option('8')
    el('bind0').fill('32')
    click('applyControls')
    assert js('outbox.some(m=>m.type==="configure"&&m.top&&m.passive&&m.buttons.join()==="32,2,3,4")')
    js("reply({type:'armed',device:'fixture'})")
    click('start')
    first = js('outbox.at(-1)')
    assert first['type']=='speak' and first['volume']==35 and first['attempt']==1 and first['session']==js('run.id')
    assert js('deck.armed')
    js("reply({type:'unlocked'})")
    assert js('!settings.passive')
    p.set_viewport_size({'width':1024,'height':768})

    def mask(bits, ms, extra=''):
        js("reply({type:'buttons',device:'fixture',token:deck.token,mask:%d,ms:%d%s})"%(bits,ms,extra))

    def pulse(bits, ms, duration=100):
        mask(0, ms-1)
        mask(bits, ms)
        mask(bits, ms+duration//2)
        mask(0, ms+duration)

    a = 1<<31
    mask(a,0)
    mask(0,100)
    pulse(128,200)
    pulse(a|2,500)
    pulse(a,800,20)
    assert js('current(run).ackAt===null')
    pulse(a,1200)
    assert js('current(run).ackAt!==null && run.events.filter(e=>e.type==="ACK").length===1')
    pulse(a,1350)
    mask(a,1800,',serial:1')
    mask(0,1850)
    mask(a,1880,',token:-1')
    mask(0,1980)
    assert js('run.index===0')
    pulse(a,2200,900)
    assert js('run.attempts.length===1 && outbox.at(-1).text.includes("Fuel burn")')
    pulse(a,3500)
    assert js('run.index===1 && outbox.at(-1).attempt===2')
    assert js('outbox.at(-1).text.includes("Passed") && outbox.at(-1).text.includes("Stint plan")')
    assert js("outbox.filter(m=>m.type==='stop').length>=3")
    js("reply({type:'audio',status:'Completed',seq:%d,token:%d})"%(first['seq'],first['token']))
    assert js('deck.cue!==null && !run.events.some(e=>e.data.detail?.includes("Completed"))')
    js("reply({type:'audio',status:'Started',seq:deck.cue.seq,token:deck.token})")
    click('muteCue')
    assert js('outbox.at(-1).type==="stop" && !deck.cue')
    count = js('outbox.filter(m=>m.type==="speak").length')
    pulse(a,3900)
    assert js('outbox.filter(m=>m.type==="speak").length')==count
    click('muteCue', 'stopCue')
    assert js('!deck.cue')
    pulse(a,4400,750)
    assert js('outbox.at(-1).text.includes("Stint plan")')
    js("reply({type:'audio',status:'Unavailable',seq:deck.cue.seq,token:deck.token})")
    expect(el('assistPanel')).to_contain_text('unavailable')
    pulse(8,5500,1900)
    assert js('deck.endSeq && !run.ended && !run.held')
    pulse(8,7650)
    assert js('!deck.endSeq && !run.ended && !run.held')
    pulse(8,8000)
    assert js('run.held && outbox.at(-1).text==="On hold."')
    pulse(8,8500)
    assert js('!run.held && outbox.at(-1).text.includes("Resumed")')
    js("reply({type:'lost',device:'fixture'})")
    assert js('!deck.armed && run.held')
    pulse(8,9100)
    assert js('run.held')
    assert js('!run.events.some(e=>e.type==="MARK")')
    print('PASS · simulated bridge, MARK exclusion, neutral, debounce, chords, bit 32, disconnect, display intents')
    # No automatic reconnection. Explicitly select the spare switches again.
    click('assist')
    el('safeButtons').check()
    click('applyControls')
    js("reply({type:'armed',device:'fixture'})")
    pulse(8,10000,900)
    assert js('run.held && !run.ended')
    pulse(8,12000,1700)
    assert js('run.held && deck.endSeq && !run.ended')
    pulse(a,14000)
    assert js('run.ended && !deck.cue && outbox.at(-1).direct===false')
    click('fresh', 'observe')
    count = js('outbox.filter(m=>m.type==="speak").length')
    click('start', 'hold', 'hold', 'mark', 'end')
    assert js('outbox.filter(m=>m.type==="speak").length')==count
    assert js('!run.events.some(e=>e.type==="ASSIST") && !deck.cue')
    assert not external and not errors,(external,errors)
    print('PASS · cancellation, stale callback, interruption, mute, volume, speech failure, silent OBSERVE, offline')
    ctx.close()


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--artifacts', type=Path)
    args = parser.parse_args()
    with TemporaryDirectory() as directory, sync_playwright() as pw:
        out = args.artifacts or Path(directory)
        out.mkdir(parents=True, exist_ok=True)
        chromium = pw.chromium.launch()
        print(chromium.version)
        exercise(chromium, out)
        chromium.close()
