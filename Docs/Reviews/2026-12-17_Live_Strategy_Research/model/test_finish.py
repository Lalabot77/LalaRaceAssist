import unittest
from dataclasses import replace
from finish import Car, predict, events


def compare(a, b, **race):
    r = predict(a, b, **race)
    expected = events(a, b, **race)
    actual = tuple(r[key] for key in ("leader_lap", "leader_time", "player_lap",
                                      "player_time", "drive_extra"))
    if any(abs(x-y) > 1e-7 for x, y in zip(actual, expected)):
        raise AssertionError((a, b, race, actual, expected))
    assert r["distance"] >= 0 and r["cover_distance"] >= r["distance"]
    assert r["deficit"] == actual[0] - actual[2] >= 0
    assert actual[2] - b.laps == round(r["distance"] + b.pct, 10)
    return r


class Crossings(unittest.TestCase):
    def test_ties(self):
        c = Car(0, 0, 100)
        for t, n, f in [(1199.4,12,12), (1200,12,13), (1200.6,13,13),
                        (1200+1e-10,12,13), (1200+2e-9,13,13)]:
            r = compare(c, c, seconds=t)
            self.assertEqual((r["player_lap"], r["cover_distance"]), (n,f))
        r = compare(Car(0,0,90), c, laps=10)
        self.assertEqual((r["distance"], r["cover_distance"]), (9,10))
        self.assertEqual(compare(Car(0,0,95), c, laps=19)["distance"], 19)

    def test_service(self):
        a = Car(0, 0, 100, ((12,11.5),))
        r = compare(a,a,seconds=1200.6)
        self.assertEqual(r["player_time"],1311.5)
        self.assertAlmostEqual(r["drive_extra"],100)
        a, b = Car(13,.8,100), Car(12,.2,100)
        self.assertAlmostEqual(compare(a,b,seconds=10)["distance"],.8)
        self.assertAlmostEqual(compare(replace(a,delay=70),b,seconds=10)["distance"],1.8)
        r = predict(a, replace(b,endurance=.6), seconds=10)
        self.assertIn("player endurance short", r["risks"])

    def test_lead_and_wrap(self):
        p = Car(3,.2,60)
        self.assertEqual(compare(Car(3,.4,100),p,seconds=5)["leader_time"],48)
        self.assertEqual(compare(Car(6,.4,100),p,seconds=5)["deficit"],2)
        self.assertEqual(predict(None,p,seconds=5,player_p1=True)["deficit"],0)
        self.assertEqual(compare(Car(5,.99999,100),Car(4,.00001,100),
                                 seconds=.002)["player_lap"],6)
        self.assertGreater(compare(Car(6,.99999,100),Car(4,0,100),
                                   seconds=.002)["drive_extra"],199.99)
        self.assertEqual(predict(None,p,seconds=0,observed=(6,-2))["distance"],.8)
        self.assertEqual(compare(p,p,seconds=.001)["player_lap"],4)

    def test_invalid_and_recovery(self):
        p = Car(5,.25,100)
        for a in [None, Car(6,1,90), Car(5,.2,100), Car(6,0,0),
                  Car(5,.3,100,fresh=False)]:
            self.assertFalse(predict(a,p,seconds=10)["valid"])
        for t in [-1, None, float("nan"),float("inf")]:
            self.assertFalse(predict(p,p,seconds=t)["valid"])
        self.assertFalse(predict(p,p,laps=6,valid=False)["valid"])
        self.assertTrue(predict(Car(6,.6,91),p,laps=9)["valid"])

    def test_long(self):
        self.assertEqual(compare(Car(0,0,21), Car(0,0,899),laps=100000)["leader_lap"],100000)
        compare(Car(20,.9,85),Car(12,.1,105),seconds=86400)
