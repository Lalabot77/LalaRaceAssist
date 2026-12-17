import unittest
from windows import ledger, choices, service
from finish import Car, events


class Windows(unittest.TestCase):
    def test_ranges(self):
        self.assertEqual(list(choices(80,1,cap=44)),list(range(36,45)))
        self.assertEqual(list(choices(80,1,cap=44,formation=2,reserve=3)),list(range(39,43)))
        self.assertEqual(list(choices(25,2,(5,),cap=10)),[15])
        self.assertEqual(list(choices(25,2,(10,),cap=10)),list(range(15,21)))
        self.assertEqual(list(choices(80,1,cap=44,allowed={36,38,40})),[36,38,40])
        self.assertEqual(list(choices(80,1,cap=44,departure=38)),[36,37,38])
        self.assertEqual(choices(80,1,cap=39),{})
        self.assertEqual(list(choices(80,1,cap=40)),[40])
        self.assertEqual(choices(20,0,cap=25),{})
        self.assertEqual(list(choices(10,1,cap=10,reserve=2))[-1],9)

    def test_service(self):
        self.assertIsNone(ledger(5,(2,),cap=8))
        v=ledger(5,(2,),cap=8,compulsory=(2,),tyres=5)["visits"][0]
        self.assertEqual(v,(2,3,0,5))
        self.assertEqual(service(4,tyres=5,base=1,curve=.25),14)
        self.assertEqual(service(4,rule="nec",factor=.5,tyres=5,base=1,curve=.25),17)
        self.assertEqual(service(4,rule="imsa",tyres=5,base=1,curve=.25),9)

    def test_timed(self):
        # P1 completes lap 30 at 2516.5. Timer expires at 2500.
        for n,stops,delay,finish_lap in [
                (25,(10,20),17,25),(25,(8,17),15,26),(26,(8,17),16,26)]:
            r=ledger(n,stops,cap=10,rule="imsa",tyres=7)
            self.assertEqual(r["delay"],delay)
            player=Car(0,0,100,tuple((k,s) for k,_,_,s in r["visits"]))
            outcome=events(Car(0,0,2516.5/30),player,seconds=2500)
            self.assertAlmostEqual(outcome[1],2516.5)
            self.assertEqual(outcome[2],finish_lap)
