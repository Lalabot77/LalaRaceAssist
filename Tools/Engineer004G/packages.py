"""Read each pinned binding source with its own named archive. No fallback search."""
import hashlib
import io
import json
import subprocess
from zipfile import ZipFile


def member(sha, name):
    return subprocess.check_output(['git','show',sha+':'+name])


def expressions(doc, path=''):
    if isinstance(doc, dict):
        for key,value in doc.items():
            if key=='Expression' and isinstance(value,str):
                yield path, value
            else:
                yield from expressions(value,path+'/'+key)
    elif isinstance(doc,list):
        for i,item in enumerate(doc):
            yield from expressions(item,path+'/'+str(i))


dashboard='Lala-Race Engineer'
for sha, expected in [('140dc67c8bdb122a5523ff788214c3cdff6d2e7b',1),
                      ('45f21c8593c88928b2bfa54a5d31a7d067cba1ec',0)]:
    fixture=member(sha,'Tools/EngineerBindings.cs')
    archive=member(sha,'Dash Files/'+dashboard+'.simhubdash')
    print(sha, hashlib.sha256(fixture).hexdigest(), hashlib.sha256(archive).hexdigest())
    assert b'const string rejoinPackage = "Lala-Race Engineer";' in fixture
    with ZipFile(io.BytesIO(archive)) as z:
        assert z.testzip() is None
        pairs=list(expressions(json.loads(z.read(dashboard+'/'+dashboard+'.djson'))))
    for signature in ('changed(20000, [LalaLaunch.MsgCxPressed])',
                      'isnull([variable.RERejoinActive],false)' if expected else '[variable.RERejoinActive]'):
        assert signature.encode() in fixture
        found=[(p,s) for p,s in pairs if (s==signature if signature.startswith('isnull') else signature in s)]
        print(signature,len(found),*found[:4])
        assert len({s for _,s in found})==expected
    print('INTENDED' if expected else 'NEGATIVE lookup has no element, #1072 remains open')
