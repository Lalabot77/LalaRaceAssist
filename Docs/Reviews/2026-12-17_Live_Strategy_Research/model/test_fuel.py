import unittest
from fuel import advise, final_fill
from finish import Car, predict


def call(**kwargs):
    args = dict(remaining=240, total=1200, distance=4, burn=3, fuel=12,
                reserve=2, save=2.8)
    return advise(**{**args, **kwargs})


class Fuel(unittest.TestCase):
    def test_fill(self):
        for delay, distance in [(0, 3.5), (70, 4.5)]:
            r = predict(Car(35,.6,90,delay=delay), Car(34,.5,100,((35,20),)), seconds=300)
            self.assertEqual(r["distance"], distance)
        for cap in [11,12,14,100]:
            r = final_fill(3.5,3,4,cap,2,to_box=.5,upper=4.5,
                           mandatory_due=2,verified_done=1)
            self.assertEqual((r["required"], r["optional"], r["coverage_add"]), (6.5,2,3))
            self.assertEqual((r["exit"], r["outstanding"]), (min(cap,14),1))
            self.assertEqual(r["short_coverage"], max(0,12-cap))
        self.assertFalse(final_fill(2,3,1,10,1,to_box=.5)["valid"])
        self.assertEqual(final_fill(2,3,6,10,0)["add"],0)

    def test_windows(self):
        for total, window in [(1200,240),(2400,480),(3000,600),(3600,600),(86400,600)]:
            for offset in [-.001,0,.001]:
                self.assertEqual(call(total=total,remaining=window+offset)["release"],offset<=0)
        for t in [None,-1,float("nan"),float("inf")]:
            self.assertEqual(call(remaining=t)["action"], "unknown")
        self.assertFalse(call(credible=False)["release"])
        self.assertFalse(call(confirmed=False)["release"])
        self.assertFalse(call(running=False)["release"])
        self.assertEqual([call(total=t+960,remaining=t)["release"]
                          for t in [240,241,239]], [True,False,True])

    def test_decisions(self):
        for fuel, label in [(14,"normal"),(12,"reserve"),(11.6,"save"),
                            (11.2,"save"),(11.199,"refuel")]:
            r = call(fuel=fuel,mandatory=True)
            self.assertEqual(r["action"], label)
            self.assertTrue(r["mandatory"])
            self.assertAlmostEqual(r["full_target"],14-fuel)
        self.assertEqual(call(remaining=241)["action"],"refuel")
        self.assertEqual(call(fuel=11,save=None)["action"],"unproven")
        self.assertEqual(call(fuel=11.6,save=2.95)["action"],"refuel")
        self.assertEqual(call(fuel=11.6,distance=5)["action"],"refuel")
        self.assertEqual(call(fuel=11.6,box=True)["action"],"service")
        self.assertEqual(call(fuel=15)["action"],"normal")
        self.assertTrue(call(credible=False,mandatory=True)["mandatory"])

    def test_service_replay(self):
        # #883, necessary visits after lap 10, neither car has reserve.
        from test_finish import compare
        from windows import service
        def loss(litres):
            return service(litres, rate=2, lane=10)
        leader = Car(0,0,81,((10,loss(18)),))
        for funded, actual, time in [(13,14,1414.5),(14,13,1316)]:
            f = final_fill(funded,3,30,30,0,to_box=10)
            p = Car(0,0,100,((10,loss(f["add"])),))
            r = compare(leader,p,seconds=1300)
            self.assertEqual((r["leader_time"],r["player_lap"],r["player_time"]),
                             (1315,actual,time))
            self.assertEqual(f["exit"]-3*(actual-10),-3 if funded==13 else 3)

    def test_release_never_cancels_mandatory_visit(self):
        # Actual completed visits and obligations can disagree.
        for completed in (0,1,2):
            f = final_fill(4,3,12,20,2,mandatory_due=2,verified_done=completed)
            r = call(mandatory=f["outstanding"] > 0)
            self.assertEqual(r["action"],"reserve")
            self.assertEqual(r["mandatory"],completed < 2)
            self.assertEqual(r["full_target"],f["desired"])
