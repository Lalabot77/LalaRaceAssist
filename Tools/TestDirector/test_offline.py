"""Developer-only regression. Owner use requires just Test-Director.html."""
import argparse
from copy import deepcopy
import json
from pathlib import Path
from tempfile import TemporaryDirectory

from playwright.sync_api import sync_playwright, expect

ROOT = Path(__file__).resolve().parent
APP = ROOT / 'Test-Director.html'
LIBRARY = ROOT / 'examples/library.json'


def exercise(browser, out):
    errors, network = [], []
    context = browser.new_context(offline=True, accept_downloads=True, has_touch=True,
                                  viewport={'width': 1366, 'height': 850})
    context.on('request', lambda r: network.append(r.url) if not r.url.startswith(('file:', 'blob:')) else None)

    def open_app():
        page = context.new_page()
        page.set_default_timeout(3000)
        page.on('pageerror', lambda error: errors.append(str(error)))
        page.on('dialog', lambda dialog: dialog.accept())
        page.clock.install(time='2026-12-30T13:00:00Z')
        page.clock.pause_at('2026-12-30T13:00:01Z')
        page.goto(APP.as_uri())
        expect(page.locator('#start')).to_be_visible()
        return page

    p = open_app()

    def el(name):
        return p.locator('#' + name)

    def press(*names):
        for name in names:
            el(name).click()

    def save(button, name):
        with p.expect_download() as pending:
            press(button)
        dest = out / name
        pending.value.save_as(dest)
        return dest

    def load(path):
        with p.expect_file_chooser() as chooser:
            press('load')
        chooser.value.set_files(path)

    def shot(name, full=False):
        p.clock.fast_forward(3500)
        p.evaluate('window.scrollTo(0, 0)')
        assert p.evaluate('document.documentElement.scrollWidth <= innerWidth')
        p.screenshot(path=out / (name + '.png'), full_page=full)

    def reject(obj):
        f = out / 'invalid.json'
        f.write_text(json.dumps(obj) if not isinstance(obj, str) else obj)
        load(f)
        expect(el('notice')).to_contain_text('File rejected')
        p.evaluate("document.getElementById('notice').textContent=''")

    library = json.loads(LIBRARY.read_text())
    assert json.loads(el('examples').text_content()) == library
    for mutation in [{'limitSec': -3}, {'command': 'unsupported'}, {'enabled': 'yes'},
                     {'condition': {'target': 10}}, {'id': 'stint'}]:
        bad = deepcopy(library)
        bad['cards'][0]['points'][0].update(mutation)
        reject(bad)
    reject('{"schema":"lala.library/1","schema":"duplicate"}')
    reject('not JSON')
    reject({'schema': 'lala.library/2', 'cards': []})
    load(LIBRARY)
    expect(el('toast')).to_contain_text('Library loaded')
    print('PASS · embedded examples and import rejection')

    press('edit', 'newCard')
    for name, value in [('cardTitle', 'Offline audit'), ('description', 'Fixture'),
                        ('pointTitle', 'Manual'), ('instruction', '<img src=x> shown as text'),
                        ('initial', 'Select a fixture'), ('expected', 'Read the label')]:
        el(name).fill(value)
    press('duplicate', 'up')
    el('pointTitle').fill('Automatic')
    el('automatic').check()
    el('target').fill('8')
    el('limit').fill('2')
    press('addPoint', 'remove')
    p.locator('[data-point="0"]').click()
    press('duplicate')
    el('enabled').uncheck()
    press('down')
    saved_library = save('exportLib', 'edited.json')
    authored = json.loads(saved_library.read_text())['cards'][-1]
    assert [q['title'] for q in authored['points']] == ['Automatic', 'Manual', 'Automatic copy']
    assert len({q['id'] for q in authored['points']}) == 3
    load(saved_library)
    expect(el('campaign')).to_have_value('0')
    el('campaign').select_option('3')
    press('edit')
    el('cardTitle').fill('Offline audit 2')
    updated = json.loads(save('exportLib', 'updated.json').read_text())['cards'][-1]
    assert updated['id'] == authored['id'] and updated['revision'] == 2
    assert updated['points'] == authored['points']
    expect(p.locator('h1')).to_contain_text('<img src=x>')
    assert not p.locator('img').count()
    assert p.locator('nav button').count() == 2
    press('start')
    p.clock.fast_forward(5000)
    assert p.evaluate('current(run).result') is None
    press('ack')
    p.clock.fast_forward(1200)
    press('hold')
    p.clock.fast_forward(8000)
    assert p.evaluate('elapsed()') == 6200
    press('hold')
    p.clock.fast_forward(800)
    assert p.evaluate('current(run).result') == 'INCONCLUSIVE'
    press('next', 'ack')
    el('actual').fill('Clipped label')
    press('fail', 'repeat', 'ack')
    el('actual').fill('Second reading confirmed')
    press('pass', 'next')
    assert p.evaluate('run.attempts.map(a=>a.result)') == ['INCONCLUSIVE', 'FAIL', 'PASS']
    print('PASS · editor, stable IDs, revisions, disabled points, timeout and manual repeats')

    p.close()
    p = open_app()
    p.set_viewport_size({'width': 1366, 'height': 1040})
    press('edit')
    shot('editor')
    p.set_viewport_size({'width': 1366, 'height': 850})
    press('close', 'setup')
    el('label').fill('Strategy exercise')
    press('apply', 'start', 'ack')
    shot('direct')
    for width, height in [(1280, 720), (1024, 768), (960, 600), (820, 640), (390, 800)]:
        p.set_viewport_size({'width': width, 'height': height})
        assert p.evaluate('document.documentElement.scrollWidth<=innerWidth')
        if width >= 1024:
            assert el('next').bounding_box()['y']+52 <= height
    p.set_viewport_size({'width': 1024, 'height': 768})
    el('value').fill('')
    press('sample')
    expect(el('notice')).to_contain_text('MISSING')
    el('value').fill('2.55')
    el('age').fill('6')
    press('sample')
    expect(el('notice')).to_contain_text('STALE')
    el('age').fill('0')
    el('invalid').check()
    press('sample')
    expect(el('notice')).to_contain_text('INVALID')
    assert p.evaluate('run.index===0 && !current(run).result')
    el('invalid').uncheck()
    el('sample').tap()
    expect(p.locator('h1')).to_contain_text('remaining stints')
    press('ack')
    el('mark').tap()
    el('actual').fill('Two future stints shown separately')
    press('pass','next')
    p.clock.fast_forward(3000)
    press('sample')
    assert p.evaluate('current(run).result') == 'FAIL'
    el('note').fill('Sample exceeds the upper bound by 0.9 s.')
    el('ref').fill('fixture/service-01')
    press('annotate', 'repeat')
    p.clock.fast_forward(2000)
    press('hold')
    shot('tablet')
    assert el('sample').is_disabled()
    press('hold')
    expect(el('value')).to_have_value('')
    p.clock.fast_forward(1300)
    snapshot = save('save', 'interrupted.json')
    data = json.loads(snapshot.read_text())
    assert data['state']['held'] and data['state']['position'] == 'service'
    assert [r['status'] for r in data['results']] == ['PASS', 'PASS', 'OUTSTANDING', 'OUTSTANDING']
    assert [e['outcome'] for e in data['events'] if e['type']=='MARK'] == ['Local annotation only']
    assert data['results'][2]['attempts'][0]['result']=='FAIL'
    print('PASS · offline layouts, touch, missing, stale, invalid, inclusive boundary, notes, MARK and save')

    p.close()
    p = open_app()
    p.clock.fast_forward(90000)
    load(snapshot)
    expect(el('state')).to_contain_text('ON HOLD')
    p.clock.fast_forward(120000)
    assert p.evaluate('elapsed()') == data['state']['elapsedMs']
    assert p.evaluate('run.events.slice(0,-1)') == data['events']
    assert p.evaluate('run.id') == data['id']
    press('hold')
    el('value').fill('20')
    el('age').fill('1')
    press('sample')
    expect(el('notice')).to_contain_text('OUTSIDE ATTEMPT')
    el('age').fill('0')
    el('value').fill('21.4')
    press('sample', 'next', 'sample', 'inconclusive', 'next')
    expect(p.locator('h2')).to_have_text('Session review')
    shot('review', full=True)
    text = save('text','report.txt').read_text()
    assert all(x in text for x in ['PASS', 'FAIL', 'INCONCLUSIVE', 'fixture/service-01',
                                    'OUTSIDE ATTEMPT', 'synthetic automatic', 'manual', 'REPEAT', 'OPEN'])
    results = save('json','results.json')
    obj = json.loads(results.read_text())
    assert [r['status'] for r in obj['results']]==['PASS','PASS','FAIL','INCONCLUSIVE']
    assert obj['results'][:2] == data['results'][:2]
    assert obj['events'][:len(data['events'])] == data['events']
    p.close()
    p = open_app()
    load(results)
    expect(p.locator('h2')).to_have_text('Session review')
    assert p.evaluate('summary(run)') == obj['results']
    assert p.evaluate('run.events.slice(0,-1)') == obj['events']
    for key, value in [('outcome','PASS'),('ms',-1),('attempt',55),('type','UNKNOWN')]:
        bad = deepcopy(obj)
        bad['events'][0][key] = value
        reject(bad)
    bad = deepcopy(obj)
    bad['results'][2]['status']='PASS'
    reject(bad)
    assert p.evaluate('summary(run)') == obj['results']
    print('PASS · interrupted session replay, preserved results, both reports, JSON re-import and rejection')

    press('fresh', 'observe', 'start')
    el('key').fill('synthetic.temperature')
    el('reading').fill('21 °C')
    press('observeValue', 'mark')
    el('note').fill('Local practice only')
    press('annotate')
    shot('observe', full=True)
    press('end')
    assert not p.evaluate('run.attempts.length')
    assert '21 °C' in save('text','observation.txt').read_text()
    press('fresh')
    el('campaign').select_option('1')
    press('start','ack','end')
    assert all(r['status']=='OUTSTANDING' for r in p.evaluate('summary(run)'))
    press('fresh')
    el('campaign').select_option('1')
    press('start','ack')
    el('actual').fill('Traffic positions match')
    press('pass','next','sample','ack','sample')
    expect(p.locator('h1')).to_contain_text('recorded stop')
    el('actual').fill('Stop count correct')
    press('pass','next')
    assert [r['status'] for r in p.evaluate('summary(run)')] == ['PASS']*4
    press('fresh')
    el('campaign').select_option('2')
    press('start','ack')
    el('actual').fill('Readable')
    press('pass','next','hold','hold')
    el('actual').fill('Held display verified')
    press('pass','next')
    dash = save('save','dashboard.json')
    press('fresh')
    load(dash)
    expect(el('state')).to_contain_text('ON HOLD')
    press('hold')
    el('actual').fill('Correct point restored')
    press('pass','next','ack','mark')
    el('actual').fill('Marker visible')
    press('pass','next')
    assert [r['status'] for r in p.evaluate('summary(run)')] == ['PASS']*4
    el('attach').select_option('2')
    el('note').fill('Reviewed on screen')
    press('annotate')
    expect(p.locator('.review').nth(1)).to_contain_text('Reviewed on screen')
    print('PASS · Race Engineer and Dashboard sequences and review annotations')
    assert not network, network
    assert not errors, errors
    print('PASS · OBSERVE, early end, no network requests or page errors')
    context.close()


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--artifacts', type=Path)
    parser.add_argument('--browser', choices=['chromium','firefox'], default='chromium')
    args = parser.parse_args()
    with TemporaryDirectory() as temp, sync_playwright() as pw:
        output = args.artifacts or Path(temp)
        output.mkdir(exist_ok=True, parents=True)
        engine = getattr(pw, args.browser).launch(timeout=15000)
        print(args.browser, engine.version)
        exercise(engine, output)
        engine.close()
