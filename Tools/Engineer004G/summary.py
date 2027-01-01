"""After worker exit only. Write aggregate timings, without IDs, paths or raw data."""
import csv
import json
import math
from pathlib import Path
import sys

root=Path(sys.argv[1])
assert __debug__
writer=csv.writer(sys.stdout,lineterminator='\n')
writer.writerow('version workload result kind span count median_ms p95_ms p99_ms max_ms'.split())


def emit(label, name, status, kind, span, rows):
    values=sorted(float(r[span]) if span!='service' else float(r['latency'])-float(r['wait']) for r in rows)
    def q(x):
        return round(values[math.ceil(len(values)*x)-1],5)
    writer.writerow([label,name,status,kind,span,len(rows),q(.5),q(.95) if len(rows)>=20 else '',
                     q(.99) if len(rows)>=100 else '',q(1)])


for version in ('f','f1'):
    for name in ('short','full','gap','burst','choices')+(('sample',) if version=='f1' else ()):
        path=root/('ops-'+version if name=='choices' else version)/name
        lines=next(path.glob('*.journal')).read_bytes().splitlines()
        ops=[json.loads(line[47:]) for line in lines[::2]]
        with (path/'metrics.csv').open() as f:
            data=list(csv.DictReader(f))
        if name!='sample':
            ops=ops[1:]
        assert [op['Id'] for op in ops]==[r['id'] for r in data]
        for index,(row,item) in enumerate(zip(data,ops)):
            row['kind']=item['Kind']
            if name=='choices':
                assert item['Kind']==(('Override','Override','Reset')[index%3] if index<72 else 'Report')
                if index<72 and index%3==0:
                    row['kind']='Zero'
        for status in ('True','False'):
            rows=[r for r in data if r['committed']==status]
            if not rows:
                continue
            key='004'+version.upper(),name,'C' if status=='True' else 'R'
            for kind in sorted(set(r['kind'] for r in rows)):
                emit(*key,kind,'latency',[r for r in rows if r['kind']==kind])
            for col in ('latency','wait','service','snapshot','encode','prep','journal','readback','pending','terminal',
                        'admission','tempFlush','lineFlush','proofFlush','proofCheck','proofInstall','replace','publish','separation'):
                if col in ('snapshot','admission') and not any(float(r[col]) for r in rows):
                    continue
                if col in rows[0] or col=='service':
                    emit(*key,name+'-all',col,rows)
            if name=='burst':
                for part,start in [('early',0),('middle',160),('late',352)]:
                    emit(*key,part,'latency',rows[start:start+32])
