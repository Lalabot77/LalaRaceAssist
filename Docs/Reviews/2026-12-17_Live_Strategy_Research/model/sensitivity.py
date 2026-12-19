"""A/B/C comparison on paired synthetic observations, with known future events."""
from itertools import product
from collections import defaultdict
from statistics import mean
from dataclasses import replace
from finish import Car, predict, events


def evaluate():
    errors = defaultdict(list)
    for clock, gap, lp, pp, a, b, ld, pd in product(
            [10,100,299,300,306,360,590], [1,3], [85,90,100], [90,100,115],
            [.1,.6,.99], [0,.5,.9], [0,70], [0,20]):
        # Actual schedules. A and B have no advance service information.
        p1 = Car(35,a,lp,delay=ld)
        player = Car(35-gap,b,pp,((36-gap,pd),))
        truth = events(p1,player,seconds=clock)[2] - player.laps - b
        for allowance in [0,50,100]:
            errors["A"+str(allowance)].append((clock+allowance)/pp-truth)
        for name,leader,me in [
                ("B", replace(p1,delay=0), replace(player,stops=())),
                ("B+player", replace(p1,delay=0), player),
                ("C", p1, player),
                ("C+1%", replace(p1,pace=lp*1.01), player),
                ("C+phantom", replace(p1,delay=ld+70), player)]:
            errors[name].append(predict(leader,me,seconds=clock)["distance"]-truth)
    for name, group in errors.items():
        print(name, len(group), "MAE %.4f" % mean(map(abs,group)),
              "under",sum(x < -1e-9 for x in group),
              "over",sum(x > 1e-9 for x in group))
    assert max(map(abs, errors["C"])) < 1e-9


if __name__ == "__main__":
    evaluate()
