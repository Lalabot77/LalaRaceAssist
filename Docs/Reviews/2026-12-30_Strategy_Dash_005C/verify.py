"""DASH 005C. Run only on trusted archives. No host or device access."""
import hashlib
import io
import json
from pathlib import Path
import re
import runpy
import subprocess

from PIL import ImageFont

here = Path(__file__).resolve().parent
parent = here.parent / '2026-12-28_Strategy_Dash_005'
# Includes retained hashes, safety, original widgets, navigation and historical fixtures.
prior = runpy.run_path(str(parent / 'verify.py'))
walk, find, files, run = (prior[k] for k in ('walk', 'find', 'files', 'run'))
for digest in (here / 'SHA256SUMS.txt').read_text().splitlines():
    expected, name = digest.split('  ')
    assert hashlib.sha256((here / name).read_bytes()).hexdigest() == expected


def bindings(item):
    return {k: b['Formula']['Expression'] for k, b in item['Bindings'].items()}


def inspect(variant):
    old = 'Lala-Strategy 005 ' + variant
    name = old.replace('005', '005C')
    raw = files(here / (name + '.simhubdash'))
    previous = files(parent / (old + '.simhubdash'))
    assert {k.replace(old, name) for k in previous} == set(raw)
    for k, data in previous.items():
        if k not in (old + '.djson', old + '.djson.metadata'):
            assert raw[k.replace(old, name)] == data, k
    base = json.loads(previous[old + '.djson'])
    root = json.loads(raw[name + '.djson'])
    assert root['Id'] != base['Id']
    assert root['Metadata'] == json.loads(raw[name + '.djson.metadata'])
    assert root['Metadata']['Title'] == name and root['Metadata']['DashboardVersion'] == 'v0.5.1'
    base['Id'] = root['Id']
    for field in ('Title', 'Description', 'DashboardVersion'):
        base['Metadata'][field] = root['Metadata'][field]
    pairs = {}
    shared = {}
    count = 0
    for before, after in zip(base['Screens'], root['Screens'], strict=True):
        page = before['Name']
        for item in walk(before):
            if item.get('Name') in ('Revision', 'Header.Build', 'Host.Build', 'Review.Identity'):
                item['Text'] = item['Text'].replace('v0.5.0', 'v0.5.1')
        if page == 'Shared Session':
            for key in ('Competition.Limit', 'Competition.Left'):
                if variant == 'DEV':
                    dst = find(after, key)
                    shared[key] = bindings(dst)
                    find(before, key)['Bindings'] = dst['Bindings']
            links = [s['Name'] for s in root['Screens'] if s.get('BackgroundLayerScreenId') == after['ScreenId']]
            assert len(links) == (12 if variant == 'DEV' else 17)
        sections = zip(before['Items'], after['Items'], strict=True) if page in ('Basic', 'Advanced') else [(before, after)]
        for old_part, new_part in sections:
            if not any(i.get('Name') == 'Session.Limit' for i in walk(old_part)):
                continue
            path = page + '/' + old_part['Name'] if variant == 'DEV' else page
            pair = []
            for key, top, size in [('Session.Limit', 46, 16), ('Session.Left', 67, 28)]:
                src, dst = find(old_part, key), find(new_part, key)
                assert (dst['Left'], dst['Top'], dst['Width'], dst['FontSize']) == (310, top, 204, size)
                assert dst['Visible'] and dst['FontWeight'] == 'Bold'
                count += 1
                if variant == 'DEV':
                    assert set(dst['Bindings']) == {'Text'}
                    assert dst['Bindings']['Text']['Formula']['Interpreter'] == 1
                    pair.append(bindings(dst)['Text'])
                    src['Bindings']['Text']['Formula']['Expression'] = pair[-1]
                else:
                    pair.append(dst['Text'])
                    if page.split()[1] not in 'PracticeGarage QualGarage Practice Solo Open QualOut OpenOut'.split():
                        src['Text'] = dst['Text']
            pairs[path] = pair
        assert before == after, page
    assert base == root and len(pairs) == 44 and count == 88
    assert sum(i.get('Name') in ('Session.Limit', 'Session.Left') for i in walk(root)) == count
    if variant == 'PREVIEW':
        for i in walk(root):
            assert not any(i.get(k) for k in ('Bindings', 'Expression', 'SimulateKey', 'TriggerAction'))
        assert not any(k.endswith('.js') for k in raw)
    print(variant, len(raw), 'members, 44 pairs,', len(links), 'Session links. Semantic diff passed.')
    return root, pairs, shared, raw


dev, pairs, utility, archive = inspect('DEV')
fixed, examples, _, _ = inspect('PREVIEW')
assert dev['Id'] != fixed['Id']
pages = {s['Name']: s for s in dev['Screens']}
for key, pair in pairs.items():
    assert pair == pairs['Advanced/' + key.split('/')[1]]
    for expr in pair:
        assert not re.search(r'LiveLapsRemaining|RE\.|\.Header|\broot\b|Date\(|setTimeout', expr)
font = archive['_SHFonts/Roboto-Bold.ttf']
run(parent, {k: v for k, v in pages.items() if k.startswith('Shared ') and k != 'Shared Burn Analysis'})
run(here.parent / '2026-12-24_Strategy_Dash_002D',
    [dict(dev, Metadata=dict(dev['Metadata'], Title=prior['prefix']+'DEV'))])
run(prior['parent'], [json.loads(archive['StrategyPit.djson']), json.loads(archive['StrategyFuelTank.djson']),
                      pages['Basic pit'], pages['Basic stop report']])
detail = [s for k, s in pages.items() if k.endswith((' fuel', ' burn')) or k in ('Shared Fuel detail', 'Shared Burn Analysis')]
shared = find(detail, 'Shared Fuel detail')
shared['Items'] = [i for i in shared['Items'] if i['Name'] not in ('Reserve.Add', 'Reserve.Remove')]
run(prior['fuel'], [detail, [s for s in prior['study']['Screens'] if s['Name'].startswith(('Detail ', 'Analysis '))],
                    prior['study_tank']['Screens'][0]['Items']])
payload = dict(pairs=pairs, examples=examples, utility=utility,
               legacy=[bindings(find(prior['pages']['Basic'], 'Session.' + k))['Text'] for k in ('Limit', 'Left')],
               visibility={mode: {i['Name']: bindings(i)['Visible'] for i in pages[mode]['Items'][:-2]}
                           for mode in ('Basic', 'Advanced')})
out = subprocess.check_output(['node', here / 'verify.cjs'], input=json.dumps(payload).encode())
results = json.loads(out)
for col, size in enumerate((16, 28)):
    face = ImageFont.truetype(io.BytesIO(font), size)
    widest = max((face.getlength(pair[col]), pair[col]) for pair in results['values'] + list(examples.values()))
    assert widest[0] <= 204, widest
    print('Roboto Bold', size, 'widest', widest)
print(results['checks'], 'packaged pair evaluations passed. Synthetic only.')
