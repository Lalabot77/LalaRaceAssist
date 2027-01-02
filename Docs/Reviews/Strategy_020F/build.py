"""One-time disposable migration. Never imports into SimHub or overwrites a source archive."""
import copy
import json
from pathlib import Path
import re
import sys
import uuid
import zipfile

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE.parent / '2027-01-02_H2H_DASH_007A'))
from assemble import encode, output_name, pack

OLD = 'Lala-Strategy 008B H2H 007C DEV'
NEW = 'Lala-Strategy 020F DEV'
SOURCE = HERE.parent / '2027-01-02_DASH_007C/Candidates' / (OLD + '.simhubdash')
OUTPUT = HERE / (NEW + '.simhubdash')


def flatten(items):
    for i in items:
        yield i
        yield from flatten(i.get('Childrens', []))


def build():
    with zipfile.ZipFile(SOURCE) as z:
        files = {n.split('/', 1)[1]: z.read(n) for n in z.namelist()}
    root = OLD + '.djson'
    dash = json.loads(files[root])
    meta = json.loads(files[root + '.metadata'])
    pit = json.loads(files['StrategyPit.djson'])
    nodes = list(flatten(pit['Screens'][0]['Items']))

    def node(name):
        return next(i for i in nodes if i['Name'] == name)

    # Share 007C phase, host, warning, navigation and formatting functions verbatim.
    functions = {}
    button = dash['Screens'][6]['Items'][6]
    sources = [node(n)['Bindings'][k]['Formula']['Expression'] for n, k in (
        ('Delta.Litres', 'Text'), ('Delta.Litres', 'TextColor'), ('Added.Litres', 'Text'))]
    sources += [button['Bindings']['Visible']['Formula']['Expression'], (HERE/'display.js').read_text()]
    for code in sources:
        for body, name in re.findall(r'^(function (\w+)\([^\n]*?\)\{(?:[^\n]*\}|.*?^\}))$', code, re.M | re.S):
            functions[name] = body

    def bind(i, key, expression):
        needed = set()
        todo = [expression]
        while todo:
            for call in re.findall(r'\b(\w+)\(', todo.pop()):
                if call in functions and call not in needed:
                    needed.add(call)
                    todo.append(functions[call])
        parts = [body for name, body in functions.items() if name in needed]
        binding = copy.deepcopy(node('Delta.Litres')['Bindings']['Text'])
        binding['Formula']['Expression'] = '\n'.join(['return (function(){', *parts, expression, '})();'])
        i.setdefault('Bindings', {})[key] = binding

    def label(name, expression):
        bind(node(name), 'Text', expression)

    label('Delta.Row', "return selected()||'—';")
    label('Delta.Title', "var m=balance();return m?m.title:'FUEL Δ';")
    label('Delta.Status', "var m=balance();return m&&m.weak?'DEG':'';")
    label('Delta.Litres', "var m=balance();return m?signed(m.n,' L'):'—';")
    bind(node('Delta.Litres'), 'TextColor', "var m=balance();return m&&m.weak?'#FFFFC452':paint(m?m.n:null,false);")
    label('Request.Value', "var p=preview();return p?p.request:'—';")
    label('Space.Label', "var p=preview();return (p&&p.weak?'EST ':'')+(p&&p.over?'SPACE '+p.space:'TANK SPACE');")
    label('Space.Value', "var p=preview();return !p?'—':p.over?'OVER '+p.over:p.space;")
    node('Space.Value')['FontSize'] = 21
    bind(node('Space.Value'), 'TextColor', "var p=preview();return p&&p.over?'#FFFF5963':p&&p.weak?'#FFFFC452':'#FFF4F9FF';")
    label('Added.Title', "return rise()?'ADDED (RISE)':'ADDED';")
    for field, kind in [('Requested', 'request'), ('Added', 'added'), ('ToGo', 'remaining')]:
        label(field+'.Litres', "return inBox('"+kind+"');")
    bind(node('NoForecast'), 'Visible', "return stage()===3&&inBox('remaining')==='—';")

    # Wake the two approved PBA faces. Only the three root routes own touch.
    for direction in ('MAX', 'ZERO'):
        bind(node('Inactive.Next.'+direction), 'Visible', "return offer()==='"+direction+"';")
    for j in (6, 7, 26):
        items = dash['Screens'][j]['Items']
        tap = copy.deepcopy(next(i for i in items if i['Name'] == 'Add 1l.Tap'))
        tap.update(Name='MaxZero.Tap', Left=728, TriggerAction='LalaLaunch.Pit.FuelControl.ApplyMaxZero')
        guard = 'autoPit()' if j == 26 else '!cover()'
        for key in ('Visible', 'IsEnabled'):
            bind(tap, key, "return "+guard+"&&offer()!=='';")
        items.insert(7, tap)
    dash['Id'] = str(uuid.uuid5(uuid.NAMESPACE_URL, 'LalaRaceAssist/1074/'+NEW))
    for m in (dash['Metadata'], meta):
        m.update(Title=NEW, DashboardVersion='v0.8.2.74',
                 Description='Disposable 020F | Live actions | HOLD | Requires #1083 #1085 #1084 stacks')
    files[root] = encode(dash)
    files[root+'.metadata'] = encode(meta)
    files['StrategyPit.djson'] = encode(pit)
    return pack({NEW+'/'+output_name(OLD, NEW, k): b for k, b in files.items()})


if __name__ == '__main__':
    with OUTPUT.open('xb') as output:
        output.write(build())
