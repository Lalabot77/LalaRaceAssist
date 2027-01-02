"""Require the same expanded findings under identical archive labels."""
from collections import Counter
from pathlib import Path
import subprocess
import sys
import tempfile
from build import INPUTS, ROOT, HERE, original, name

tool = ROOT/'Tools'/'Audit-Dashboard.py'


def run(folder):
    files = sorted(folder.glob('*.simhubdash'))
    assert len(files)==len(INPUTS)
    subprocess.run([sys.executable,'-B',tool,*files],stdout=subprocess.DEVNULL,check=True)
    result=subprocess.run([sys.executable,'-B',tool,'--contracts',*files],stdout=subprocess.PIPE,text=True)
    assert result.returncode==1 and 'Finding groups' in result.stdout
    return Counter(line for line in result.stdout.splitlines()
                   if line.startswith(('ERROR ','WARNING ','UNRESOLVED ','INFORMATION ')))


with tempfile.TemporaryDirectory() as tmp:
    for key in INPUTS:
        (Path(tmp)/(name(key)+'.simhubdash')).write_bytes(original(key))
    old=run(Path(tmp))
new=run(HERE/'Candidates')
assert old==new, (old-new,new-old)
print('Structural pass. Expanded audit unchanged and still failing.')
print(Counter(line.split()[0] for line in new.elements()))
for key in INPUTS:
    print(key,Counter(line.split()[0] for line in new.elements() if name(key)+'.simhubdash' in line))
