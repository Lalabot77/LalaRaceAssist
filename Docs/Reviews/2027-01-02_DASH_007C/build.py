"""One-off native copy migration from the retained 007A archives."""
import json
from pathlib import Path
import re
import sys
import uuid

HERE = Path(__file__).resolve().parent
PRIOR = HERE.parent / '2027-01-02_H2H_DASH_007A'
sys.path.insert(0, str(PRIOR))
from inputs import INPUTS, blob, title, unpack, items, doc
from assemble import pack, encode, output_name
from expressions import bind

PARENT = '43c73925da5802c7abffdd34bcb78eb155afc5ed'
ROOT = HERE.parents[2]
PHASE = '5c04a90d5d4741952e75474011f3fefc5b62cd61'
PLAYER = (HERE/'player.js').read_text().strip()
FINAL = (HERE/'final.js').read_text().strip()


def original(key):
    path = (PRIOR/'Candidates'/(title(key)+'.simhubdash')).relative_to(ROOT)
    return blob(PARENT, path.as_posix())


def name(key):
    return title(key).replace('007A', '007C')


def js_binding(item, field, code):
    item.setdefault('Bindings', {})[field] = {
        'Mode': 2, 'Formula': {'Interpreter': 1, 'JSExt': 1, 'Expression': code}}


def qualify(node):
    if isinstance(node, list):
        for child in node:
            qualify(child)
    if not isinstance(node, dict):
        return
    for field, child in node.items():
        if field != 'Expression' or not child:
            qualify(child)
            continue
        # Includes root overlay triggers, nested bindings and secondary pages.
        expr = child.replace('[GameRunning]', '[DataCorePlugin.GameRunning]')
        expr = re.sub(r"if\((run|active)==null\) *\1=\$prop\('DataCorePlugin.GameRunning'\);", '', expr)
        expr = expr.replace("$prop('GameRunning')", "$prop('DataCorePlugin.GameRunning')")
        if 'function lastStop(){' in expr:
            start = expr.index('function lastStop(){')
            end = expr.index('\nreturn lastStop();', start)
            expr = expr[:start] + FINAL + expr[end:]
        node[field] = expr


def resize(wrapper):
    # Match the parent in native units. Only non-interactive children scale.
    wrapper.update(BaseWidth=848, BaseHeight=432)
    wrapper['Metadata'].update(Width=848, Height=432)
    for screen in wrapper['Screens']:
        child, heading, button = screen['Items']
        assert 'NextScreenBehavior' in button['Behavior']['$type']
        child.update(Left=4, Top=84, Width=840.8, Height=343.2, AutoSize=True, AutoSizeScale=0.8)
        heading.update(Width=848, Height=80, FontSize=48)
        button.update(Left=0, Top=0, Width=848, Height=432)


def update(key, file, tree, root):
    if key == 'Strategy 008B':
        qualify(tree)
        if file == 'H2HStratDash.djson':
            resize(tree)
    for screen in tree['Screens']:
        for path, item in items(screen['Items']):
            label = item['Name']
            if file.lower() in ('h2hrace.djson','h2htrack.djson') and label == 'PlayerName':
                family = 'H2HTrack' if 'track' in file.lower() else 'H2HRace'
                projected = key.startswith('Engineer ') and key != 'Engineer Original'
                subject = ('RE.' if projected else '') + family
                assert item['Bindings']['Text']['Formula']['Expression']=='[DataCorePlugin.GameData.PlayerName]'
                js_binding(item,'Text',PLAYER.replace('FAMILY',family).replace('SUBJECT',subject))
                item['Text'] = '--'
            if key == 'Driver' and file == 'DashMain.djson' and screen['Name']=='AHD BHD' and label=='Title':
                item.update(FontSize=16, TextColor='#FFDCDCDC')
            if key=='Strategy Original' and file==root and screen['Name']=='H2H' and label.startswith('Exit'):
                # Existing late Advanced targets intercepted the Basic edge zones.
                condition = 'mode===false||mode===0' if 'Simple' in label else '!(mode===false||mode===0)'
                for field in ('Visible','IsEnabled'):
                    bind(item,field,'var mode=@StrategyDash.AdvancedMode;return '+condition+';', 'false' if 'Simple' in label else 'true')


def build(key):
    old, files = unpack(original(key))
    root = old+'.djson'
    new = name(key)
    version = doc(files[root])['Metadata']['DashboardVersion']
    assert version.endswith('.7')
    version = version[:-2]+'.73'
    meta = dict(Title=new, DashboardVersion=version)
    result = {}
    for file, raw in files.items():
        if file.endswith('.djson'):
            data = doc(raw)
            if file == root:
                data['Id'] = str(uuid.uuid5(uuid.NAMESPACE_URL, 'LalaRaceAssist/1071/'+new))
                data['Metadata'].update(meta)
            update(key,file,data,root)
            if data != doc(raw):
                raw = encode(data)
        elif file == root+'.metadata':
            raw = encode(dict(doc(raw), **meta))
        elif file == 'JavascriptExtensions/LalaDashboardVersion.js':
            for symbol,value in [('VERSION',version),('NAME',new)]:
                raw, count = re.subn((r'const LALA_DASH_'+symbol+r' = "[^"]*";').encode(),
                                     f'const LALA_DASH_{symbol} = "{value}";'.encode(),raw)
                assert count == 1
        result[new+'/'+output_name(old,new,file)] = raw
    return pack(result)


if __name__ == '__main__':
    out = Path(sys.argv[1])
    out.mkdir(exist_ok=False)
    for key in INPUTS:
        (out/(name(key)+'.simhubdash')).write_bytes(build(key))
