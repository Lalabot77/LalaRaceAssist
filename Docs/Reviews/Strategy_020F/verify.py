"""Read the saved native objects, run offline JS scenarios and compare the 007C routes."""
import json
import subprocess
import sys
import tempfile
import zipfile

from build import HERE, NEW, OLD, OUTPUT, SOURCE, build

PIT = '247a85a1934363aebc9eed0ac3df01aa6f4024e1'
BASE = 'Docs/Reviews/2027-01-02_Strategy_Dash_008B/scenarios.cjs'


def load(path, title):
    with zipfile.ZipFile(path) as z:
        assert not z.testzip()
        return {n.split('/', 1)[1].replace(title, 'Root'): z.read(n) for n in z.namelist()}


before, after = load(SOURCE, OLD), load(OUTPUT, NEW)
assert OUTPUT.read_bytes() == build()
assert before.keys() == after.keys()
assert {k for k in before if before[k] != after[k]} == {'Root.djson', 'Root.djson.metadata', 'StrategyPit.djson'}
old, new = [json.loads(p['Root.djson']) for p in (before, after)]
assert old['Id'] != new['Id'] and new['Metadata']['Title'] == NEW
assert json.loads(after['Root.djson.metadata'])['Title'] == NEW
for j in (6, 7, 26):
    tap = new['Screens'][j]['Items'].pop(7)
    assert tap['TriggerAction'] == 'LalaLaunch.Pit.FuelControl.ApplyMaxZero'
    assert (tap['Left'], tap['Top'], tap['Width'], tap['Height']) == (728, 85, 170, 170)
assert old['Screens'] == new['Screens']
base = subprocess.check_output(['git', 'show', PIT+':'+BASE], cwd=HERE).decode()
base = base.replace('GameRunning:true', "'DataCorePlugin.GameRunning':1,GameRunning:null")
extra = '\nconst legacy=false;\n' + (SOURCE.parents[1]/'pit.cjs').read_text()
# Reuse the archived scenario harness, geometry, guards, traffic, repairs and debrief checks.
# The former assertions about a permanently empty MAX contact and legacy delta are superseded.
candidate = (base[:base.index("init();test(overlay(26)")] + (HERE/'service.cjs').read_text()
             + base[base.index("out();test(overlay(26),false);finish()"):base.index('init();T({dpFuelFill:false});test')]
             .replace('[[728,85],[8,285]', '[[8,285]')
             + base[base.index('init();lane();stall();\nfor(const path'):base.index('const contract=')])
if len(sys.argv) == 2:
    fixture = subprocess.check_output([sys.executable, '-B', sys.argv[1], '--frames'], text=True)
    frames = [json.loads(line[6:]) for line in fixture.splitlines() if line.startswith('FRAME ')]
    assert len(frames) == 8
    candidate += '\nconst published='+json.dumps(frames)+';\n'+(HERE/'frames.cjs').read_text()
candidate += """
rising();L({RejoinCurrentPitPhase:5});test(show('Delta.Litres'),'—');
stall();test(show('Delta.Litres'),'—','do not revive a disputed visit');
"""
for files, code in [(before, base), (after, candidate)]:
    docs = {k[:-6]: json.loads(v) for k, v in files.items() if k.endswith('.djson')}
    docs['Lala-Strategy 008B DEV'] = docs.pop('Root')
    with tempfile.TemporaryDirectory() as work:
        with open(work+'/pit.cjs', 'w', encoding='utf-8') as script:
            script.write(code+extra+"\nconsole.log('including 007C checks:',checks)")
        subprocess.run(['node', 'pit.cjs'],
                       input=json.dumps(docs).encode(), cwd=work, check=True)
