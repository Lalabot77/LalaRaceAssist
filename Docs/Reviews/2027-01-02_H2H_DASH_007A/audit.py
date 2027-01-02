"""Compare expanded audit results against each parent under the same audit label."""
from collections import Counter
from pathlib import Path
import subprocess
import sys
import tempfile

from inputs import HERE, INPUTS, blob, title

tool = HERE.parents[2]/'Tools'/'Audit-Dashboard.py'


def findings(directory):
    archives = sorted(directory.glob('*.simhubdash'))
    assert len(archives) == len(INPUTS)
    subprocess.run([sys.executable,'-B',tool,*archives],check=True,stdout=subprocess.DEVNULL)
    result = subprocess.run([sys.executable,'-B',tool,'--contracts',*archives],
                            stdout=subprocess.PIPE,text=True)
    assert result.returncode == 1 and 'Finding groups' in result.stdout
    return Counter(line for line in result.stdout.splitlines()
                   if line.startswith(('ERROR ','WARNING ','UNRESOLVED ','INFORMATION ')))


with tempfile.TemporaryDirectory() as temp:
    for key, pin in INPUTS.items():
        (Path(temp)/(title(key)+'.simhubdash')).write_bytes(blob(*pin))
    before = findings(Path(temp))
after = findings(HERE/'Candidates')
assert not after-before, after-before
removed = list((before-after).elements())
assert len(removed)==1 and 'DriverBehind_00_Gap' in removed[0]
print('Structural audits passed. No additional findings. Removed',removed[0])
print('Still open',Counter(line.split()[0] for line in after.elements()))
for key in INPUTS:
    print(key,Counter(line.split()[0] for line in after.elements() if title(key)+'.simhubdash' in line))
for line in sorted(after.elements()):
    if line.startswith(('ERROR ','UNRESOLVED ')) and 'additional/' in line:
        print(line)
