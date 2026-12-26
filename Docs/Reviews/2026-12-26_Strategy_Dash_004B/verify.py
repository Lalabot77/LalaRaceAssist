# Offline checks for the trusted review packages. Never connects to SimHub.
import itertools
import json
import re
import subprocess
from hashlib import sha256
from pathlib import Path
from zipfile import ZipFile

root = Path(__file__).resolve().parent
previous = root.parent / '2026-12-25_Strategy_Dash_003C'
hashes = {'DEV': '89f536f2862d456654cc069eaf9dc871f64a0cfeeef4e16f14797bbd3f04c1dc',
          'PREVIEW': '7a3c6f65f1574a5f2fbb6c1fb985d08c3392fd1bc3d93c7db29663ce9f251f32'}


def walk(node):
    if isinstance(node, dict):
        yield node
        for child in node.values():
            yield from walk(child)
    if isinstance(node, list):
        for child in node:
            yield from walk(child)


def obj(node, name):
    return next(i for i in walk(node) if i.get('Name') == name)


def read(variant):
    name = 'Lala-Strategy Dash ' + variant
    path = root / (name + '.simhubdash')
    assert sha256(path.read_bytes()).hexdigest() == hashes[variant]
    stem = name + '/' + name + '.djson'
    with ZipFile(previous / path.name) as old, ZipFile(path) as z:
        assert z.testzip() is None and len(z.namelist()) == len({k.lower() for k in z.namelist()})
        assert all(k.startswith(name + '/') and '..' not in k and chr(92) not in k for k in z.namelist())
        for k in z.namelist():
            if k.endswith(('.ttf', '.txt', '.svg')):
                assert old.read(k) == z.read(k)
        docs = {Path(k).name: json.loads(z.read(k)) for k in z.namelist() if k.endswith('.djson')}
        doc = docs[Path(stem).name]
        meta = json.loads(z.read(stem + '.metadata'))
        if meta.get('Category') is None:
            meta.pop('Category', None)
        if meta['SettingsBuilder'].get('Prefix') is None:
            meta['SettingsBuilder'].pop('Prefix', None)
        assert doc['Metadata'] == meta and meta['DashboardVersion'] == 'v0.4.0'
        assert (doc['BaseWidth'], doc['BaseHeight']) == (1060, 540)
        assert len(doc['Screens']) == meta['ScreenCount']
        for role in ['Idle', 'InGame', 'Pit']:
            assert meta[role + 'ScreensIndexs'] == [i for i, s in enumerate(doc['Screens']) if s[role + 'Screen']]
        for page in docs.values():
            ids = {s['ScreenId'] for s in page['Screens']}
            assert len(ids) == len(page['Screens'])
            for i in walk(page):
                if '.WidgetItem,' in i.get('$type', ''):
                    assert i['FileName'] in docs
                if 'GotoScreenBehavior' in i.get('$type', ''):
                    assert i['Settings']['ScreenId'] in ids
                if variant == 'PREVIEW':
                    for key in ('Bindings', 'TriggerAction', 'TriggerSimHubInputName', 'SimulateKey',
                                'SimulatedKey', 'TriggerControlMapperRoleName', 'Expression'):
                        assert not i.get(key), (key, str(i)[:100])
                    if i.get('Behavior'):
                        assert re.search(r'\.(Goto|Next)ScreenBehavior,', i['Behavior']['$type'])
        return doc, docs, json.loads(old.read(stem))


def check_rects(buttons):
    for i in buttons:
        assert 0 <= i['Left'] <= 1060 - i['Width'] and 0 <= i['Top'] <= 540 - i['Height'], i['Name']
        assert i['Width'] >= 92 and i['Height'] >= 50
    for a, b in itertools.combinations(buttons, 2):
        assert any(a[k] >= b[k] + b[s] or b[k] >= a[k] + a[s]
                   for k, s in [('Left', 'Width'), ('Top', 'Height')]), (a['Name'], b['Name'])


d, widgets, old = read('DEV')
v, fixed, _ = read('PREVIEW')
assert len(v['Screens']) == 117 and len(fixed) == 14
assert len(d['Screens']) == 32 and len(widgets) == 5
for s in old['Screens']:
    if s['Name'] not in ('Basic pit', 'Advanced pit', 'AutoPit', 'Shared configuration'):
        assert json.loads(re.sub(r'v0\.(2\.2|3\.1)', 'v0.4.0', json.dumps(s))) == obj(d, s['Name']), s['Name']
strip = lambda s: {k: v for k, v in s.items() if k != 'Items'}
assert strip(obj(old, 'AutoPit')) == strip(obj(d, 'AutoPit'))
assert obj(obj(old, 'AutoPit'), 'Full Screen Alerts') == obj(obj(d, 'AutoPit'), 'Full Screen Alerts')
for variant in ('Basic', 'Advanced'):
    back = obj(obj(d, variant + ' burn'), 'Return.Tap')
    assert not back.get('TriggerAction')
    assert back['Behavior']['Settings']['ScreenId'] == obj(d, variant + ' fuel')['ScreenId']
deck = widgets['StrategyPit.djson']
tank = widgets['StrategyFuelTank.djson']
assert not any(i.get('Behavior') or i.get('TriggerAction') for i in walk(tank))
assert not any(i.get('TriggerAction') for i in walk(deck))
assert not any(k in json.dumps(widgets) for k in ['Pit.FuelControl.SetMax', 'Fuel.Guidance.'])
for key in ['Compare.Uncovered', 'Compare.Surplus']:
    assert not obj(tank, key)['Visible'] and 'Visible' not in obj(tank, key).get('Bindings', {})
for n in ['Half', 'One', 'Three']:
    assert obj(tank, n + '.Tick') and n + '.Label' not in json.dumps(tank)
for page in deck['Screens']:
    rail = obj(page, 'Rail.Switch')
    assert 'NextScreenBehavior' in rail['Behavior']['$type']
    assert [rail[k] for k in ('Left', 'Top', 'Width', 'Height')] == [941, 0, 112, 484]
actions = ['ToggleFuel', 'FuelControl.ModeCycle', 'FuelControl.SourceCycle', 'FuelControl.CycleData',
           'TyreControl.ModeCycle', 'ToggleFastRepair', 'FuelRemove1', 'FuelAdd1',
           'FuelSetMax', 'FuelSetZero', 'ClearAll']
instances = set()
for mode in ['Basic', 'Advanced', 'Auto']:
    auto = mode == 'Auto'
    page = obj(d, 'AutoPit' if auto else mode + ' pit')
    pit = obj(page, mode + '.Pit.View')
    assert pit['FileName'] == 'StrategyPit.djson' and pit['InitialScreenIndex'] == int(auto)
    instances.add(pit['WidgetUniqueInstanceId'])
    buttons = [i for i in walk(page) if '.ButtonItem,' in i.get('$type', '')]
    ops = [i for i in buttons if i.get('TriggerAction')]
    assert [i['TriggerAction'] for i in ops] == ['LalaLaunch.Pit.' + k for k in actions] + (['LalaLaunch.MsgCx'] if auto else [])
    assert all('IsEnabled' in i['Bindings'] for i in ops)
    check_rects(buttons + [dict(rail, Top=rail['Top'] + pit['Top'])])
    if not auto:
        for src, dest in [(' pit', ''), (' pit settings', ' pit'), (' stop report', ' pit')]:
            link = obj(obj(d, mode + src), 'Return.Tap')
            assert link['Behavior']['Settings']['ScreenId'] == obj(d, mode + dest)['ScreenId']
assert len(instances) == 3
for page in v['Screens'][:15]:
    contacts = [i for i in walk(page) if '.ButtonItem,' in i.get('$type', '')]
    assert len(contacts) == 3
    check_rects(contacts + [dict(rail, Top=47)])
for name, widget in fixed.items():
    if not name.startswith('Study'):
        continue
    for s in widget['Screens']:
        assert obj(s, 'Rail.Switch')['Behavior'] == rail['Behavior']
        assert len([i for i in walk(s) if i.get('Behavior')]) == 1
print('Archive, source regression, overlays, routes, actions, rail, contact geometry and PREVIEW checks passed.')
subprocess.run(['node', str(root / 'verify.cjs')], input=json.dumps(
    [deck, tank, obj(d, 'Basic pit'), obj(d, 'Basic stop report')]).encode(), check=True)
