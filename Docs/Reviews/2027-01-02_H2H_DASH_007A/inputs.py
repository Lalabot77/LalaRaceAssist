"""DASH 007A input lock and read-only preflight. Git objects, never installed templates."""
import csv
import hashlib
import io
import json
from pathlib import Path
import re
import subprocess
import zipfile

HERE = Path(__file__).resolve().parent
DEV = '45f21c8593c88928b2bfa54a5d31a7d067cba1ec'
CORE = '101030301413d382df33af29e06d41f90a70c2dc'
PIT = '247a85a1934363aebc9eed0ac3df01aa6f4024e1'
PIT_DIR = 'Docs/Reviews/2027-01-02_Strategy_Dash_008B/'
ENG = 'Dash Files/Lala-Race Engineer.simhubdash'
INPUTS = {
    'Head2Head': (DEV, 'Dash Files/Lala-Head2Head.simhubdash'),
    'Driver': (DEV, 'Dash Files/Lala-Driver Dash.simhubdash'),
    'Strategy 008B': (PIT, PIT_DIR + 'Lala-Strategy 008B DEV.simhubdash'),
    'Strategy Original': (DEV, 'Dash Files/Lala-Strategy Dash.simhubdash'),
    'Engineer Original': (DEV, ENG),
    'Engineer 003G': ('8ed026227b460c536557825be3195dc8500252b7',
        'Docs/Reviews/2026-12-24_Race_Engineer_003G/Lala-Race Engineer DEV.simhubdash'),
    'Engineer 004O': ('56d1ba06ca56b5edab619a84d23b6f7a87392262', ENG),
    'Engineer 006A': ('4b98f31c60d56201ab4f4ac262fe29a0eeb5ca1f', ENG)
}


def title(key):
    return 'Lala-' + key + (' ' if key == 'Head2Head' else ' H2H ') + '007A DEV'


def sha(data):
    return hashlib.sha256(data).hexdigest()


def blob(ref, name):
    return subprocess.check_output(['git', 'show', ref + ':' + name], cwd=HERE)


def unpack(raw):
    with zipfile.ZipFile(io.BytesIO(raw)) as z:
        assert z.testzip() is None
        names = [n.replace(chr(92), '/') for n in z.namelist() if not n.endswith('/')]
        roots = {n.split('/')[0] for n in names}
        assert len(roots) == 1 and len(names) == len(set(n.lower() for n in names))
        return roots.pop(), {n.replace(chr(92), '/').split('/', 1)[1]: z.read(n)
                             for n in z.namelist() if not n.endswith('/')}


def doc(data):
    return json.loads(data.decode('utf-8-sig'))


def items(tree, parent=''):
    for i, item in enumerate(tree):
        path = parent + '/' + str(i) + ' ' + item['Name']
        yield path, item
        yield from items(item.get('Childrens', []), path)


def formulas(obj, path=''):
    if isinstance(obj, dict):
        for k, v in obj.items():
            if k == 'Childrens':
                continue
            if k == 'Expression' and v:
                yield path, 'JS' if obj.get('Interpreter') == 1 else 'NCalc', v
            elif isinstance(v, (list, dict)):
                yield from formulas(v, path + '/' + k)
    if isinstance(obj, list):
        for i, v in enumerate(obj):
            yield from formulas(v, path + '/' + str(i))


def census(key, files):
    for file, data in files.items():
        if not file.lower().endswith('.djson'):
            continue
        for screen in doc(data)['Screens']:
            for path, item in items(screen['Items']):
                for prop, lang, exp in formulas(item):
                    if (file.lower().startswith(('h2h', 'engineerduel', 'engineerobserver'))
                            or re.search('H2H(Race|Track)[.]', exp, re.I)
                            or (file in ('OnTrackOpp.djson', 'Racing AHD BHD.djson') and 'Gap' in path)):
                        yield key, file, screen['Name'], path, prop, lang, exp


if __name__ == '__main__':
    for key, (revision, filename) in INPUTS.items():
        data = blob(revision, filename)
        root, files = unpack(data)
        version = doc(files[root + '.djson'])['Metadata']['DashboardVersion']
        rows = list(census(key, files))
        conversions = [r for r in rows if 'RelativeMins' in r[3] and 'secondstotimespan' in r[-1]]
        assert len(conversions) == 4
        print(key, version, sha(data), len(rows), 'sites,', len(conversions), 'unguarded gap clocks')
        print(' ', ', '.join(n + ' ' + sha(v)[:9] for n, v in files.items()
                             if n.lower().startswith('h2h') and n.lower().endswith('djson')))
