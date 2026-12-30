"""Fresh x86 recovery reads of completed, fully receipted synthetic workloads only."""
import json
from pathlib import Path
import subprocess
import sys
import time
from campaign import get
from report import stats

if __name__=="__main__":
    assert __debug__ and sys.flags.utf8_mode
    exe=Path(sys.argv[1]).resolve(strict=True)/"out/Measured.exe"
    for value in sys.argv[2:]:
        folder=Path(value).resolve(strict=True)
        assert folder.name in ("gap","full","physical","burst","stress")
        assert not folder.is_relative_to(Path(__file__).resolve().parents[2])
        def evidence():
            return [get(folder,s) for s in ("",".bak",".tmp",".journal")]
        before=evidence()
        assert before[2] is None and before[3].endswith(b" C\n")
        txn=json.loads(before[0])["Transaction"]
        wall,read=[],[]
        for _ in range(12):
            start=time.perf_counter_ns()
            p=subprocess.run([exe,folder,"storage/cold/"+txn],cwd=exe.parent,
                             text=True,capture_output=True,check=True)
            wall.append((time.perf_counter_ns()-start)/1e6)
            read.append(float(p.stdout.splitlines()[0].split()[1]))
            assert before==evidence()
        print(folder.name,"read",*stats(read),"wall",*stats(wall),flush=True)
