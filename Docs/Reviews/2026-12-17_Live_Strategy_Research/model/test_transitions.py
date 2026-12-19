"""Synthetic adapters and hostile edge tests, not proposed host interfaces."""
import unittest
from dataclasses import replace
from inspect import signature

from fuel import advise, final_fill
from finish import Car, predict
from lifecycle import Race


def sample(previous, current, player, seconds):
    # A tuple is epoch, overall index, class index, live, car.
    epoch, idx, _, live, leader = current
    if not live or previous[:2] != current[:2] or not previous[3]:
        return None
    old = previous[4]
    delta = leader.laps-old.laps+leader.pct-old.pct
    if not 0 < delta < .1:  # fixture only, samples 0.5s apart, moving on track
        return None
    return predict(leader,player,seconds=seconds)


class Transitions(unittest.TestCase):
    def test_handoff_multiclass(self):
        p = Car(4,.5,100)
        a = ("race",23,17,True,Car(6,.999,80))
        b = ("race",23,17,True,Car(7,.00525,80))
        self.assertTrue(sample(a,b,p,10)["valid"])
        self.assertIsNone(sample(b,b,p,10))
        self.assertIsNone(sample(a,(*a[:4],Car(6,.005,80)),p,10))
        self.assertIsNone(sample(a,(*a[:4],Car(7,.999,80)),p,10))
        self.assertIsNone(sample(a,(*a[:3],False,b[4]),p,10))
        self.assertIsNone(sample(a,("next",*b[1:]),p,10))
        new = ("race",2,17,True,Car(7,.006,90))
        self.assertIsNone(sample(b,new,p,10))
        live = (*new[:4],Car(7,.012,90))
        self.assertEqual(sample(new,live,p,10),sample(new,(*live[:2],22,*live[3:]),p,10))
        self.assertAlmostEqual(sample(new,live,p,10)["leader_time"],88.92)

    def test_corroboration_and_noise(self):
        last = None
        answers = []
        for epoch,left,valid in [(1,240,True),(1,239,True),(1,241,True),
                                 (1,239,True),(1,None,False),(1,239,True),
                                 (1,238,True),(2,238,True)]:
            proof = valid and left <= 240
            r = advise(total=1200,remaining=left,credible=valid,confirmed=last==epoch,
                       distance=4,burn=3,save=2.8,fuel=12,reserve=2)
            answers.append(r["release"])
            last = epoch if proof else None
        self.assertEqual(answers,[False,True,False,False,False,False,True,False])
        for fuel in (11.18,11.2,11.22):
            r=advise(total=1200,remaining=230,distance=4,burn=3,save=2.8,
                     reserve=2,fuel=fuel)
            self.assertEqual(r["action"],"refuel" if fuel<11.2 else "save")

    def test_wrong_phase_and_missing_inputs(self):
        p = Car(0,.2,95)
        for c in [replace(p, pct=None),replace(p, pace=None),replace(p,pct=float("nan"))]:
            self.assertFalse(predict(c,p,seconds=10)["valid"])
        # Already processed at the line, no new finish inferred.
        r = Race()
        r.tick(1,6,0,flag=True,crossed=True)
        self.assertIsNone(r.finish)
        self.assertFalse(advise(total=10,remaining=0,distance=0,burn=1,fuel=1,
                                reserve=0,running=False)["release"])
        self.assertFalse(final_fill(5,1,11,10,2)["valid"])
        for fn in (predict, advise, final_fill):
            self.assertFalse(set(signature(fn).parameters) &
                             {"simulator","formation","what_if","class_leader"})

    def test_shift_invariance(self):
        for n in (0,1,90000):
            r=predict(Car(1+n,.6,90), Car(n,.5,100,((n+1,20),)),seconds=300)
            self.assertEqual((r["distance"],r["drive_extra"],r["deficit"]),(3.5,70,1))
