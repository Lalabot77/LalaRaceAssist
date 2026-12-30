"""004C offline regression. Requires Playwright Chromium for testing only."""
import argparse
import json
from pathlib import Path
from tempfile import TemporaryDirectory

from playwright.sync_api import expect, sync_playwright

ROOT = Path(__file__).resolve().parent
FIX = ROOT / 'fixtures'
EXAMPLES = ROOT / 'examples'
REFS = FIX / 'SYNTHETIC_references.json'


def exercise(browser, out):
    errors, requests = [], []
    ctx = browser.new_context(offline=True, accept_downloads=True, viewport={'width': 1366, 'height': 900})
    ctx.on('request', lambda req: requests.append(req.url) if not req.url.startswith(('file:', 'blob:')) else None)

    def open_app():
        page = ctx.new_page()
        page.on('pageerror', lambda err: errors.append(str(err)))
        page.on('dialog', lambda dlg: dlg.accept())
        page.set_default_timeout(3000)
        page.clock.install(time='2026-12-30T14:00:00Z')
        page.clock.pause_at('2026-12-30T14:00:01Z')
        page.goto((ROOT / 'Test-Director.html').as_uri())
        return page

    p = open_app()

    def loc(name):
        return p.locator('#'+name)

    def click(*names):
        for name in names:
            loc(name).click()

    def load(file):
        with p.expect_file_chooser() as fc:
            click('load')
        fc.value.set_files(file)

    def imported(paths, aligned=False, synthetic=True, keys=''):
        click('importEvidence')
        loc('eFiles').set_input_files(paths)
        loc('aligned').set_checked(aligned)
        loc('isSynthetic').set_checked(synthetic)
        loc('includeKeys').fill(keys)
        click('readFiles')
        expect(loc('dialog')).not_to_be_visible()
        return p.evaluate('run.events.at(-1).type')

    def save(control, filename):
        with p.expect_download() as pending:
            click(control)
        pending.value.save_as(out / filename)
        return out / filename

    def capture(name, full=False):
        p.clock.fast_forward(3500)
        p.evaluate("window.scrollTo(0,0)")
        assert p.evaluate('document.documentElement.scrollWidth<=innerWidth')
        p.screenshot(path=out / (name+'.png'), full_page=full)

    def temp(name, content):
        path=out / name
        path.write_text(content if isinstance(content,str) else json.dumps(content))
        return path

    def records():
        return p.evaluate('[...run.audit.items.values()].map(({id,row,link,conflict,basis})=>({id,row,link,conflict,basis}))')

    base = json.loads((EXAMPLES/'results.json').read_text())
    load(EXAMPLES/'results.json')
    expect(loc('importEvidence')).to_be_visible()
    assert imported(REFS)=='IMPORT'
    rows=records()
    assert len(rows)==13 and rows[0]['link']['method']=='EXACT'
    assert rows[3]['link']['method']=='INFERRED' and rows[3]['link']['attempt']==2
    assert 'lap' in rows[3]['link']['reason']
    assert rows[5]['conflict'] and rows[6]['conflict'] and not rows[7]['conflict']
    assert not rows[10]['link'] and 'mismatch' in rows[10]['basis']
    assert rows[11]['link']['method']=='INFERRED' and '200 ms' in rows[11]['basis']
    assert rows[12]['link']['attempt'] is None
    assert rows[8]['row']['status']=='missing' and rows[9]['row']['status']=='stale'
    assert not rows[8]['link'] and not rows[9]['link']
    assert p.evaluate('summary(run)')==base['results']
    print('PASS · exact event, point-only, lap + simulator time, aligned UTC, conflict and mismatched clock')

    assert imported(sorted(FIX.glob('*.csv'))+[FIX/'SYNTHETIC_SimHub.log'])=='IMPORT'
    rows=records()
    assert len(rows)==43, len(rows)
    raw=rows[13:]
    assert not any(i['link'] for i in raw)
    assert sum(i['row']['kind']=='Plugin receipt' for i in raw)==2
    assert sum(i['row']['kind']=='Dash corroboration' for i in raw)==1
    assert sum(i['row']['kind']=='Snapshot value' for i in raw)==6
    assert sum(i['row']['kind']=='Rolling value' for i in raw)==15
    assert [i['row']['lap'] for i in raw if i['row']['kind']=='Lap trace']==[27,28,29]
    assert all(i['row']['utc'] is None for i in raw if i['row']['kind']=='Plugin receipt')
    assert sum(e['type']=='MARK' for e in p.evaluate('run.events'))==1
    assert 'Synthetic "recovery"' in raw[1]['row']['detail']
    assert p.evaluate('run.audit.files.every(f=>f.synthetic)')
    assert p.evaluate("reviewData(run).coverage.at(-1).status")== 'UNAVAILABLE'
    print('PASS · recorded layouts, quoting, unscoped separation, two receipts, independent Snapshot and lap columns')

    click('browse')
    loc('query').fill('count=7')
    capture('records')
    loc('target').select_option('a:1')
    loc('why').fill('Synthetic session checked against fixture')
    click('link')
    receipt=next(i for i in records() if 'count=7' in i['row']['value'])
    rid=receipt['id']
    for action, target in [('link','a:2'),('unlink',None),('link','a:2')]:
        click('browse')
        loc('query').fill('count=7')
        if target:
            loc('target').select_option(target)
        loc('why').fill('Owner verified fixture identity and local MARK context')
        click(action)
        item=next(i for i in records() if i['id']==rid)
        assert (not item['link'] if not target else item['link']['attempt']==2)
    click('browse')
    loc('query').fill('RE.Ahead.PaceDeltaSec')
    loc('target').select_option('a:2')
    loc('why').fill('Owner matched session and Engineer reference')
    click('link')
    assert p.evaluate("run.events.filter(e=>e.type==='ASSOCIATE').length")==5
    print('PASS · operator link, correction, removal, re-link and Snapshot association')

    p.locator('[data-revise="3"]').click()
    loc('verdict').select_option('PASS')
    loc('reason').fill('Contradictory accounts')
    click('recordRevision')
    expect(loc('error')).to_contain_text('Resolve conflicting')
    loc('verdict').select_option('INCONCLUSIVE')
    loc('reason').fill('Two accounts disagree on service. Check original frames before retesting.')
    capture('revision')
    click('recordRevision')
    assert p.evaluate('lastVerdict(run,3)')=='INCONCLUSIVE'
    assert p.evaluate('summary(run)')==base['results']
    loc('attach').select_option('3')
    loc('note').fill('Request a settled view of service and a complete final lap.')
    click('annotate')
    capture('review',True)
    p.set_viewport_size({'width':1024,'height':768})
    click('browse')
    loc('filter').select_option('Contradictory')
    capture('landscape')
    click('close')
    text=save('text','evidence-report.txt').read_text()
    for term in ['SYNTHETIC','INFERRED','UNAVAILABLE','CONTRADICTORY','FAIL → INCONCLUSIVE',
                 'Clock or event identity mismatch','Owner matched session','RE.Ahead.PaceDeltaSec','Plugin receipt']:
        assert term in text,term
    results=save('json','evidence-results.json')
    obj=json.loads(results.read_text())
    assert obj['schema']=='lala.results/2' and obj['results']==base['results']
    assert obj['evidence']['revisions'][0]['previous']=='FAIL'
    assert obj['evidence']['coverage'][2]['status']=='CONTRADICTORY'
    assert obj['evidence']['coverage'][3]['reviewed']=='FAIL'
    assert obj['events'][:len(base['events'])]==base['events']
    p.close()
    p=open_app()
    load(results)
    expect(loc('browse')).to_be_enabled()
    assert p.evaluate('reviewData(run)')==obj['evidence']
    assert p.evaluate('run.events.slice(0,-1)')==obj['events']
    assert imported(REFS)=='REJECT'
    expect(loc('notice')).to_contain_text('Duplicate')
    altered=json.loads(results.read_text())
    altered['evidence']['revisions'][0]['previous']='PASS'
    load(temp('changed.json',altered))
    expect(loc('notice')).to_contain_text('File rejected')
    assert p.evaluate('reviewData(run)')==obj['evidence']
    print('PASS · revision, prior attempts, manual notes, text and JSON replay, duplicate and altered history')

    for key,value in [('session','other'),('generation','other'),('simulator','other'),('revision',42)]:
        ref=json.loads(REFS.read_text())
        ref[key]=value
        assert imported(temp('other.json',ref))=='REJECT'
        expect(loc('notice')).to_contain_text('Different')
    for file,content in [
        ('image.bin','test'),('malformed.csv','SimHubProperty,InternalSource,Value,GroupType\n"oops'),
        ('wrong.csv','a,b\n1,2'),('truncated.csv','SimHubProperty,InternalSource,Value,GroupType\ntest,v'),
        ('wrong.log','[bad] INFO - [LalaPlugin:Debug] Event Marker press registered (count=8).'),
        ('wrong.json','{"schema":"unknown"}'), ('dates.csv','SimHubProperty,2026-02-31_00-00-00-000\nx,2')]:
        assert imported(temp(file,content))=='REJECT',file
    assert len(records())==43
    print('PASS · cross-session, generation and revision rejection, unsupported, malformed and incomplete inputs')

    p.close()
    p=open_app()
    load(EXAMPLES/'interrupted.json')
    expect(loc('state')).to_contain_text('ON HOLD')
    click('review')
    assert imported(FIX/'SYNTHETIC_MonitorSystem_Events.csv',aligned=True)=='IMPORT'
    auto=records()
    assert auto[0]['link']['method']=='INFERRED' and auto[0]['link']['attempt']==1
    assert not auto[1]['link'] and 'Ambiguous' in auto[1]['basis']
    assert auto[2]['link']['attempt']==3
    assert imported(FIX/'SYNTHETIC_PropertySnapshot_Rolling.csv',keys='RE.StintLaps')=='IMPORT'
    assert len(records())==6
    # Generated in memory only. Verify the owner-declared recorded route, no recorded inputs.
    sample=temp('manual.csv','SimHubProperty,InternalSource,Value,GroupType\nLocal,local,<img src=x>,RawDebug')
    assert imported(sample,synthetic=False)=='IMPORT'
    assert p.evaluate('reviewData(run).records.at(-1).classification')=='OBSERVED'
    click('browse')
    loc('query').fill('<img')
    assert not p.locator('img').count()
    click('close')
    # Unchanged values at a later one-shot capture are separate evidence.
    original=next(FIX.glob('*PropertySnapshot_*_Sess*.csv'))
    assert imported(original)=='IMPORT'
    assert imported(original)=='REJECT'
    assert imported(temp(original.name.replace('13-00-08','13-00-09'),original.read_text()))=='IMPORT'
    assert records()[-1]['row']['utc']=='2026-12-30T13:00:09.000Z'
    checkpoint=save('save','resume.json')
    before=json.loads(checkpoint.read_text())
    p.close()
    p=open_app()
    load(checkpoint)
    expect(loc('state')).to_contain_text('ON HOLD')
    p.clock.fast_forward(600000)
    assert p.evaluate('elapsed()')==before['state']['elapsedMs']
    assert p.evaluate('reviewData(run)')==before['evidence']
    click('hold')
    loc('value').fill('20')
    click('sample')
    assert p.evaluate('point(run).id')=='distance'
    assert p.evaluate('summary(run)[2].attempts[0].result')=='FAIL'
    assert not requests and not errors,(requests,errors)
    print('PASS · 004B compatibility, timed ambiguity, selected keys, literal text, 004C resume, offline only')
    ctx.close()


if __name__ == '__main__':
    parser=argparse.ArgumentParser()
    parser.add_argument('--artifacts',type=Path)
    args=parser.parse_args()
    with TemporaryDirectory() as temp, sync_playwright() as pw:
        out=args.artifacts or Path(temp)
        out.mkdir(parents=True,exist_ok=True)
        browser=pw.chromium.launch()
        print(browser.version)
        exercise(browser,out)
        browser.close()
