"""Read-only DASH 005 checks. Run from a trusted checkout with Python 3 and Node."""
import hashlib
import io
import itertools
import json
from pathlib import Path
import re
import subprocess
from zipfile import ZipFile

here = Path(__file__).resolve().parent
repo = here.parents[2]
parent = here.parent / '2026-12-26_Strategy_Dash_004B'
fuel = here.parent / '2026-12-25_Strategy_Dash_003C'
core = 'e860ca797724ba321bd2574bf1ca20b50279c7bc'
core028 = '8e038d22858fe65f8651030e10de4ba11173b980'
prefix = 'Lala-Strategy Dash '
variants = ('DEV', 'PREVIEW')


def walk(node):
    if isinstance(node, dict):
        yield node
        for value in node.values():
            yield from walk(value)
    elif isinstance(node, list):
        for value in node:
            yield from walk(value)


def find(node, name):
    return next(i for i in walk(node) if i.get('Name') == name)


def files(path):
    with ZipFile(path) as z:
        assert not z.testzip()
        names = [n.replace(chr(92), '/') for n in z.namelist()]
        assert len(names) == len(set(k.casefold() for k in names))
        assert all(n.startswith(path.stem + '/') and '..' not in n for n in names)
        return {n.split('/', 1)[1]: z.read(k) for n, k in zip(names, z.namelist())}


def target(item):
    return item['Behavior']['Settings']['ScreenId']


def actions(node):
    return [i['TriggerAction'] for i in walk(node) if i.get('TriggerAction') not in (None, '', 'None')]


def check(variant):
    previous_name = prefix + variant
    name = 'Lala-Strategy 005 ' + variant
    path = here / (name + '.simhubdash')
    raw = files(path)
    # Compare every native export member with the closed-host inventory.
    assert {name+'/'+k: hashlib.sha256(v).hexdigest() for k,v in raw.items()} == {
        k: v for k,v in retained.items() if k.startswith(name+'/')}
    old = files(parent / (previous_name + '.simhubdash'))
    installed = files(here / 'initial' / path.name)
    assert raw.keys() == installed.keys()
    for k, v in installed.items():
        if k not in (name+'.djson', name+'.djson.metadata'):
            assert raw[k] == v, k
    docs = {k: json.loads(v) for k, v in raw.items() if k.endswith('.djson')}
    root = docs[name + '.djson']
    prior = json.loads(old[previous_name + '.djson'])
    assert root['Id'] != prior['Id'] and root['Metadata']['Title'] == name
    assert (root['BaseWidth'], root['BaseHeight']) == (1060, 540)
    assert len(docs) == len(set(d['Id'] for d in docs.values()))
    meta = json.loads(raw[name + '.djson.metadata'])
    assert root['Metadata'] == meta and meta['DashboardVersion'] == 'v0.5.0'
    # Keep the host-tested material intact outside the amended Shift Assist card.
    initial = json.loads(installed[name+'.djson'])
    assert initial['Metadata'] == json.loads(installed[name+'.djson.metadata'])
    assert initial['Id'] == root['Id']
    initial['Metadata']['Description'] = meta['Description']
    for key in ('Assist.Hint','Assist.State','Assist.Options','Assist.Select'):
        item = find(initial, key)
        item.clear()
        item.update(find(root, key))
    assert initial == root
    pages = {s['Name']: s for s in root['Screens']}
    assert len(pages) == len(root['Screens']) == meta['ScreenCount']
    for role in ['InGame', 'Idle', 'Pit']:
        assert meta[role+'ScreensIndexs'] == [i for i,s in enumerate(pages.values()) if s[role+'Screen']]
    for k in old:
        if k.endswith(('.ttf','.txt','.svg')) or (k.endswith('.djson') and k != previous_name+'.djson'):
            assert old[k] == raw[k], k
    for k, doc in docs.items():
        ids = {s['ScreenId']:s for s in doc['Screens']}
        assert len(ids) == len(doc['Screens'])
        instances = []
        for i in walk(doc):
            if i.get('BackgroundLayerScreenId'):
                assert ids[i['BackgroundLayerScreenId']]['IsBackgroundLayer']
            if '.WidgetItem,' in i.get('$type',''):
                assert i['FileName'] in docs
                instances.append(i['WidgetUniqueInstanceId'])
            if 'GotoScreenBehavior' in i.get('$type',''):
                assert i['Settings']['ScreenId'] in ids
            if variant == 'PREVIEW':
                assert not any((i.get('SimulatedKeyV2') or {}).values()), (k,i.get('Name'))
                for key in ('Expression','Bindings','SimulateKey','SimulatedKey','KeyCode',
                            'TriggerAction','TriggerSimHubInputName','TriggerControlMapperRoleName'):
                    assert not i.get(key), (k,key)
                if i.get('Behavior'):
                    assert re.search(r'\.(Goto|Next)ScreenBehavior,',i['Behavior']['$type'])
        if k != 'H2HStratDash.djson':
            assert len(set(instances)) == len(instances), k
        else:
            assert instances.count('de3fcf98-a127-4e8f-9b16-e146bb2be7e5') == 2  # #1035
    if variant == 'PREVIEW':
        assert not any(k.endswith('.js') for k in raw)
    for k in raw:
        if k.endswith('.ressources'):
            with ZipFile(io.BytesIO(raw[k])) as r:
                assert r.testzip() is None
                assert all(m.endswith('.png') for m in r.namelist())
    ids = {s['ScreenId']:s for s in pages.values()}
    seen = set()
    queue = [root['Screens'][0]['ScreenId']]
    while queue:
        current = queue.pop()
        if current in seen:
            continue
        seen.add(current)
        queue.extend(target(i) for i in walk(ids[current]) if i.get('Behavior'))
    assert all(k in seen for k,s in ids.items() if s['IdleScreen'] or s['InGameScreen'])
    for s in pages.values():
        if s.get('BackgroundLayerScreenId') != pages['Shared configuration']['ScreenId']:
            continue
        for key in ['Driver','Session','Buttons','Messages','Calculator','Track','Shift']:
            dest = ids[target(find(s,key+'.Tap'))]
            assert dest['BackgroundLayerScreenId'] == pages['Shared '+key]['ScreenId']
            assert target(find(dest,'Return.Tap')) == s['ScreenId']
            if key == 'Buttons':
                assert target(find(dest,'Deck.Back.Tap')) == s['ScreenId']
    deck = docs['StreamDeck.djson']['Screens']
    assert [s['Name'] for s in deck] == ['Car','Dre','Sim','Replay']
    for s in deck:
        assert {target(i) for i in walk(s) if i.get('Behavior')} == {v['ScreenId'] for v in deck}
    print(variant,len(docs),'definitions,',len(pages),'root screens,',len(seen),'reachable interactive pages')
    return raw, docs, root, pages, {s['Name']:s for s in prior['Screens']}


retained = {}
for line in (here/'Installed.sha256').read_text().splitlines():
    digest, filename = line.split('  ')
    assert filename not in retained
    assert filename.split('/')[0] in ['Lala-Strategy 005 '+v for v in variants]
    retained[filename] = digest
assert len(retained) == 54
for line in (here/'SHA256SUMS.txt').read_text().splitlines():
    digest, filename = line.split('  ')
    assert hashlib.sha256((here/filename).read_bytes()).hexdigest() == digest
raw, docs, root, pages, old = check('DEV')
_, _, fixed_root, preview, previous = check('PREVIEW')
assert root['Id'] == '3342d051-ffe0-41ea-9944-1abcc835c21b'
assert fixed_root['Id'] == 'bbebe796-5768-4ab2-8960-e7323b4f4efc'
# Dash Studio can add key defaults to inert faces when saving. Require them disabled.
for page in preview.values():
    for item in walk(page):
        if '.ButtonItem,' in item.get('$type','') and not item.get('Behavior'):
            assert item.get('IsEnabled') is False, (page['Name'],item.get('Name'))
print('Verified both retained root IDs, 54 installed member hashes and PREVIEW input isolation')
production = files(repo/'Dash Files/Lala-Strategy Dash.simhubdash')
calculator = files(repo/'Dash Files/Lala-Fuel Calculator.simhubdash')
for k in ('FuelCalculator.djson','FuelCalculator.djson.carclasses'):
    assert raw[k] == calculator[k]
for k in ('StreamDeck.djson','StreamDeck.djson.ressources','dashlaunchpopup.djson',
          'H2HStratDash.djson','H2HTrack.djson','H2HRace.djson','H2HDelta.djson'):
    assert raw[k] == production[next(n for n in production if n.lower()==k.lower())]
prod = json.loads(production['Lala-Strategy Dash.djson'])
assert pages['TrackLearning'] == find(prod,'TrackLearning')
assert actions(docs['TrackLearning.djson']) == actions(pages['TrackLearning'])
assert actions(docs['ShiftLearning.djson']) == actions(json.loads(production['ShiftLearning.djson']))
assert 'LalaLaunch.ShiftAssist_Unlock_G7' in actions(docs['ShiftLearning.djson'])
for name in ('ShiftLearning','TrackLearning'):
    original = json.loads(production[name+'.djson']) if name=='ShiftLearning' else pages['TrackLearning']['Items'][0]
    for i in walk(original):
        if i.get('Bindings') and not i.get('Behavior'):
            assert any(j.get('Bindings') == i['Bindings'] for j in walk(docs[name+'.djson'])), i['Name']
src = find(json.loads(production['DashOptions.djson']),'GeneratedMapItem')
dst = find(pages['Shared Session'],'Circuit.Map')
assert all(dst[k]==v for k,v in src.items() if k not in ['Name','Left','Top','Width','Height'])
assert not actions(pages['Shared Session'])
assert len([s for s in pages.values() if s.get('BackgroundLayerScreenId')==pages['Shared configuration']['ScreenId']])==10
assert 'StrategyDash.ModeToggle' not in str(docs) and 'BurnDisplayToggle' not in str(docs)
for name in ['AutoPit','Rejoin Assist','Shared Burn Analysis'] + [
        m+k for m in ('Basic','Advanced') for k in (' pit',' stop report',' fuel',' burn')]:
    assert json.loads(json.dumps(old[name]).replace('v0.4.0','v0.5.0')) == pages[name],name
for mode in ('Basic','Advanced'):
    for k in ('',' fuel',' burn',' pit'):
        menu = pages[mode+(k+' settings' if k else ' menu')]
        assert target(find(menu,'Return.Tap')) == pages[mode+k]['ScreenId']
        assert target(find(pages[mode+k],'Settings.Tap')) == menu['ScreenId']
    for k in (' session',' track',' shift'):
        assert target(find(pages[mode+k],'Return.Tap')) == pages[mode]['ScreenId']
    assert find(pages[mode],'Shortcut.Launch')['Bindings'] == find(find(prod,'MainScreen'),'LaunchToggle')['Bindings']
    assert find(pages[mode],'Shortcut.Launch.Tap')['TriggerAction']=='LalaLaunch.LaunchMode'
    assert find(pages[mode],'Shortcut.Track.Tap')['TriggerAction']=='LalaLaunch.OfflineDataModule_Toggle'
    for original, candidate in zip(old[mode]['Items'][:-2],pages[mode]['Items'][:-2]):
        for i in walk(original):
            if i.get('Behavior') and re.search(r'\.(Track/Air|TrackUsage|Surface|Track|Conditions|TrackConditions)\.Tap$',i['Name']):
                i['Behavior']['Settings']['ScreenId']=pages[mode+' session']['ScreenId']
        assert original == candidate,original['Name']
    assert not find(pages[mode+' burn'],'Return.Tap').get('TriggerAction')
assert [i for i in actions(pages['Shared Fuel detail']) if 'Contingency' in i] == [
    'LalaLaunch.StrategyContingencyRemove1L','LalaLaunch.StrategyContingencyAdd1L']
expected = json.loads(json.dumps(old['Shared Fuel detail']).replace('v0.4.0','v0.5.0'))
updated = json.loads(json.dumps(pages['Shared Fuel detail']))
updated['Items'] = [i for i in updated['Items'] if i['Name'] not in ('Reserve.Add','Reserve.Remove')]
for key in ('Left','Width','FontSize'):
    find(updated,'Phase.Title')[key] = find(expected,'Phase.Title')[key]
assert expected == updated
print('Protected pages, original widget bytes, learning contracts, session map and local returns passed')


def contacts(items, x=0, y=0):
    for i in items:
        left, top = x+i.get('Left',0), y+i.get('Top',0)
        if '.ButtonItem,' in i['$type'] and (i.get('Behavior') or i.get('TriggerAction')):
            yield (left,top,i['Width'],i['Height'],i['Name'])
        yield from contacts(i.get('Childrens',[]),left,top)


def geometry(items, width=1060, height=540, minimum=(92,50)):
    buttons = list(contacts(items))
    for x,y,w,h,n in buttons:
        assert 0 <= x <= width-w and 0 <= y <= height-h,n
        assert w >= (66 if n=='Settings.Tap' else minimum[0]) and h>=minimum[1],(n,w,h)
    for (x,y,w,h,n),(a,b,c,d,m) in itertools.combinations(buttons,2):
        assert x+w<=a or a+c<=x or y+h<=b or b+d<=y,(n,m)


for name in ('Basic','Advanced'):
    geometry(find(pages[name],'Navigation')['Childrens'])
    geometry(pages[name+' fuel']['Items']+pages['Shared Fuel detail']['Items'])
for s in pages.values():
    if s.get('BackgroundLayerScreenId') == pages['Shared configuration']['ScreenId']:
        geometry(s['Items'] + pages['Shared configuration']['Items'])
for k in ('Driver','Messages','Buttons','Calculator','Track','Shift','Session'):
    combined = pages['Basic menu / '+k]['Items'] + pages['Shared '+k]['Items']
    geometry(combined)
    for item in combined:
        if 'FileName' not in item:
            continue
        x,y,w,h = (item[q] for q in ('Left','Top','Width','Height'))
        assert x>=0 and y>=0 and x+w<=1060 and y+h<=540
        panel = docs[item['FileName']]
        for screen in panel['Screens']:
            geometry(screen['Items'],panel['BaseWidth'],panel['BaseHeight'])
            for a,b,c,d,n in contacts(screen['Items']):
                scale = item['AutoSizeScale']
                for l,t,r,u,m in contacts(combined):
                    assert x+(a+c)*scale<=l or l+r<=x+a*scale or y+(b+d)*scale<=t or t+u<=y+b*scale,(n,m)
geometry(pages['Shared idle']['Items'])
print('Touch bounds, intersections, nested widgets and separate host RETURN passed')
source = (repo/'LalaLaunch.cs').read_text(encoding='utf-8-sig')
driver = pages['Shared Driver']
assert 'ShiftAssist.State' not in str(driver)
assert find(driver,'Assist.Select.Tap')['TriggerAction'] == 'LalaLaunch.ShiftAssistToggle'
assert not find(driver,'Assist.Select.Tap')['IsEnabled']
assert find(driver,'Assist.State')['Text'] == 'UNAVAILABLE'
assert find(preview['Shared Driver'],'Assist.State')['Text'] == 'UNAVAILABLE'
# Check the exact external registration without installing or loading a DLL.
for name in ('Assist.State', 'Assist.Select.Label', 'Assist.Select.Tap'):
    for binding in find(driver, name)['Bindings'].values():
        expression = binding['Formula']['Expression']
        assert re.findall(r"\$prop\('([^']+)'\)", expression) == ['LalaLaunch.ShiftAssist.Enabled'], name
registration = subprocess.run(['git', 'show', core028 + ':LalaLaunch.cs'], cwd=repo, capture_output=True)
if registration.returncode:
    print('CORE 028 source unavailable. Fetch #1039 for registration checks.')
else:
    code = registration.stdout.decode('utf-8-sig')
    assert 'object BoxedTrue = true;' in code and 'object BoxedFalse = false;' in code
    assert 'AttachCore("ShiftAssist.Enabled", () => Settings?.ShiftAssistEnabled == true ? BoxedTrue : BoxedFalse)' in code
    assert 'AddAction("ShiftAssistToggle", (a, b) => ShiftAssistToggle())' in code
    print('Verified CORE 028 Boolean getter and existing toggle at', core028)

messages = pages['Shared Messages']
for n in range(1,11):
    nn = f'{n:02}'
    slot = find(messages,'Slot'+nn)
    assert actions(slot)==['LalaLaunch.CustomMessage'+nn]
    assert not find(slot,'Slot'+nn+'.Tap')['IsEnabled']
    assert set(re.findall(r'Pit.CustomMessage\d+\.\w+',str(slot))) == {
        'Pit.CustomMessage'+nn+'.Name','Pit.CustomMessage'+nn+'.Configured'}
    assert f'AddAction("CustomMessage{nn}", (a, b) => TriggerCustomMessageSlot({n}))' in source
assert 'Pit.Command.DisplayText' in str(messages) and 'Pit.Command.Active' in str(messages)
assert not re.search('LastRaw|MessageText|READY|SENT',str(messages))
result = subprocess.run(['git','show',core+':LalaLaunch.cs'],cwd=repo,capture_output=True)
if result.returncode:
    print('CORE 027 source unavailable. Fetch #1032 for registration checks.')
else:
    dependency = result.stdout.decode('utf-8-sig')
    for token in ('CustomPitMessageSlotCount = 10','slotNumber <= CustomPitMessageSlotCount',
                  'Pit.CustomMessage{slotNumber:00}','AttachCore(prefix + ".Name"',
                  'AttachCore(prefix + ".Configured"', 'IsNullOrWhiteSpace(ReadSlot()?.MessageText)',
                  'AttachCustomMessageExports();'):
        assert token in dependency,token
    print('Verified CORE 027 metadata registration loop and ten existing dispatch mappings')


def run(folder, data):
    subprocess.run(['node',str(folder/'verify.cjs')],input=json.dumps(data).encode(),check=True)


run(here,{k:v for k,v in pages.items() if k.startswith('Shared ') and k!='Shared Burn Analysis'})
# The historical main fixture selects by the 004B title. Adapt only that lookup.
main_input = dict(root, Metadata=dict(root['Metadata'], Title=prefix+'DEV'))
run(here.parent/'2026-12-24_Strategy_Dash_002D',[main_input])
tank = docs['StrategyFuelTank.djson']
# The original detail fixture compares every displayed text item to a top-level
# gallery item. Test the two new nested reserve groups separately above.
detail = [s for k,s in pages.items() if k.endswith((' fuel',' burn')) or k in ('Shared Fuel detail','Shared Burn Analysis')]
detail = json.loads(json.dumps(detail))
shared = find(detail,'Shared Fuel detail')
shared['Items'] = [i for i in shared['Items'] if i['Name'] not in ('Reserve.Add','Reserve.Remove')]
# 004B deliberately changed the Service study to a partially delivered stop.
# Check the retained 004B presentation and use the 003C frame with its own fixture.
for k, page in previous.items():
    if k.startswith(('Detail ', 'Analysis ', 'Pit ')):
        for i in walk(page):
            if i.get('IsTextItem'):
                assert find(preview[k],i['Name'])['Text'] == i['Text'].replace('v0.4.0','v0.5.0'), (k,i['Name'])
assert find(preview['Detail Service'],'Tank.WillAdd')['Text']=='12.0 L'
assert find(preview['Detail Service'],'Tank.AddLabel')['Text']=='TO GO'
study = json.loads(files(fuel/(prefix+'PREVIEW.simhubdash'))[prefix+'PREVIEW.djson'])
study_tank = json.loads(files(fuel/(prefix+'DEV.simhubdash'))['StrategyFuelTank.djson'])
run(fuel,[detail,[s for s in study['Screens'] if s['Name'].startswith(('Detail ','Analysis '))],study_tank['Screens'][0]['Items']])
run(parent,[docs['StrategyPit.djson'],tank,pages['Basic pit'],pages['Basic stop report']])
