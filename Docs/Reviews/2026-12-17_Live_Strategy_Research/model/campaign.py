"""Run with python3 -B campaign.py. Deterministic, no external inputs."""
from collections import Counter
from itertools import product
from math import floor, isclose
from timeit import timeit
import csv
import json
import sys
from pathlib import Path

from finish import Car, predict
from test_finish import compare
from fuel import advise, final_fill
from windows import choices, ledger

ROOT = Path(__file__).parent
if not __debug__:
    raise RuntimeError("Assertions must be enabled")


def sweep():
    counts = Counter()
    for lp, pp, gap, phases, delay, horizon in product(
            [21,75,89.7,100,124,899], [21,80,100,110.4,300,899],
            [0,1,4,20], [(0,0),(.5,.5),(.8,.2),(.01,.99),(.99999,0)],
            [0,7,65], [0,.001,59.9,100,100.00001,599.99,1200,2500,7200,None]):
        a,b = phases
        if gap == 0 and a < b:
            continue
        leader = Car(24,a,lp,((25,delay),(34,delay*2)))
        player = Car(24-gap,b,pp,((26-gap,delay),(35-gap,delay/2)))
        race = dict(laps=55) if horizon is None else dict(seconds=horizon)
        r = compare(leader,player,**race)
        counts["lap" if horizon is None else "timed"] += 1
        # Joint sweep, a proposed box now, upper exposure held separately.
        for burn, cap, reserve in product([.1,1,3.17,9], [5,44,200], [0,2,7]):
            aboard = cap * .23
            f = final_fill(r["distance"],burn,aboard,cap,reserve,
                           upper=r["cover_distance"])
            assert 0 <= f["add"] <= cap-aboard and f["exit"] <= cap + 1e-9
            assert isclose(f["essential"],burn*(r["player_lap"]-player.laps-b),abs_tol=1e-8)
            assert isclose(f["exit"]+f["short_target"],
                           max(aboard,burn*r["cover_distance"]+reserve),abs_tol=1e-8)
            assert f["short_target"] >= f["short_coverage"] >= f["short_essential"]
            counts["joint_fills"] += 1
    for total, shift, distance, normal, reserve, fraction, mandatory, valid in product(
            [60,1200,2400,3000,3600,86400], [-.01,0,.01], [.001,.7,4,200],
            [.1,1,3,8], [0,1,5], [0,.89,.9,.99,1,1.01,2], [True,False], [True,False]):
        left = min(600,total*.2) + shift
        aboard = distance*normal*fraction
        r = advise(remaining=left,total=total,distance=distance,burn=normal,
                   fuel=aboard,reserve=reserve,mandatory=mandatory,credible=valid,
                   save=.9*normal)
        assert r["mandatory"] == mandatory
        assert r["release"] == (valid and shift <= 0)
        if valid:
            available = aboard if shift <= 0 else aboard-reserve
            expected = ("normal" if aboard+1e-9 >= distance*normal+reserve
                        else "reserve" if available+1e-9 >= distance*normal
                        else "save" if available+1e-9 >= .9*normal*distance
                        else "refuel")
            assert r["action"] == expected
            if expected == "refuel":
                assert isclose(r["full_target"],distance*normal+reserve-aboard)
        else:
            assert r["action"] == "unknown"
        counts["advice"] += 1
    # Independent integer bounds vs. actual prefix and suffix conservation.
    for cap, burn, n, formation, reserve in product(
            [5,10,23,44], [1,2,3], range(2,90), [0,1,3], [0,1,3]):
        kw = dict(cap=cap,burn=burn,formation=formation,reserve=reserve)
        lo = max(1,n-floor((cap-reserve)/burn))
        hi = min(n-1,floor((cap-formation)/burn))
        expected = [] if n*burn+formation+reserve <= cap else list(range(lo,hi+1))
        assert list(choices(n,1,**kw)) == expected
        for k in expected:
            r = ledger(n,(k,),**kw)
            assert cap + r["visits"][0][2] == n*burn + formation + reserve
            assert r["residual"] == reserve
        counts["single_window"] += 1
    return dict(counts)


def samples():
    for leader_pace,player_pace,time,delay in product(
            [90,100],[95,100],[299,300,306,306.01,310],[0,70]):
        a=Car(35,.6,leader_pace,delay=delay)
        b=Car(34,.5,player_pace,((35,20),))
        r=compare(a,b,seconds=time)
        f=final_fill(r["distance"],3,4,12,2,to_box=.5,upper=r["cover_distance"])
        yield [leader_pace,player_pace,time,delay,r["leader_lap"],r["leader_time"],
               r["player_lap"],r["player_time"],r["distance"],r["drive_extra"],
               r["deficit"],r["cover_distance"],f["add"],f["short_target"]]


def benchmark():
    a,b = Car(12,.7,91),Car(10,.3,100,((15,25),))
    for t in (600,86400):
        cost = min(timeit(lambda: predict(a,b,seconds=t),number=10000)
                   for _ in range(3))
        print(t, "s horizon", round(cost*100,2), "microseconds per direct forecast")


if __name__ == "__main__":
    counts = sweep()
    print(json.dumps(counts,sort_keys=True))
    rows = [["p1_pace","player_pace","seconds","p1_delay","p1_line","p1_finish",
             "player_line","player_finish","distance","drive_extra","deficit",
             "coverage","add","target_short"]]
    rows.extend([[format(x,".10g") for x in row] for row in samples()])
    data = ROOT/"scenarios.csv"
    manifest = ROOT/"expected.json"
    if "--record" in sys.argv:
        with data.open("w",newline="") as out:
            csv.writer(out,lineterminator="\n").writerows(rows)
        manifest.write_text(json.dumps(counts,sort_keys=True,indent=2)+"\n")
    else:
        with data.open(newline="") as src:
            assert list(csv.reader(src)) == rows
        assert json.loads(manifest.read_text()) == counts
    print(len(rows)-1,"synthetic scenarios")
    benchmark()
