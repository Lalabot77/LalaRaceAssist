import unittest
from lifecycle import Race, legacy


class Lifecycle(unittest.TestCase):
    def test_sentinel(self):
        self.assertEqual(legacy(4,-1,None,0), (True,False))
        self.assertEqual(legacy(4,-1,1,2), (True,True))
        self.assertEqual(legacy(4,.4,1,2), (False,True))
        for bad in [-1,None,float("nan"),float("inf"),-float("inf"),0]:
            r = Race()
            self.assertEqual(r.tick(1,4,bad),(1,False))
            self.assertEqual(r.tick(3,4,1197.3),(1,False))
            self.assertIsNone(r.origin)

    def test_first_only(self):
        r = Race()
        r.tick(1199,4,1)
        self.assertEqual(r.tick(1200,4,0),(2,True))
        self.assertEqual(r.tick(1238,5,-1,leader_edge=True),(3,True))
        self.assertIsNone(r.finish)
        r.tick(1244.2,5,-1,flag=True,crossed=True)
        r.tick(1356,5,-1,flag=True,crossed=True,leader_edge=True)
        self.assertEqual(r.tick(1357,6,None,flag=True,crossed=True),(4,False))
        self.assertAlmostEqual(r.finish[1],44.2)
        self.assertEqual((r.leader,r.emissions),(1238,1))

    def test_gap_and_zero(self):
        r = Race()
        for t,v in [(0,1),(1,None),(2,0)]:
            r.tick(t,4,v)
        self.assertIsNone(r.origin)
        r.tick(3,5,0,flag=True,crossed=True,proved_zero=True)
        self.assertEqual(r.finish,(3,0))
        r = Race()  # validated new epoch
        self.assertEqual(r.tick(1,4,0,timed=False),(1,False))
        r.tick(2,5,None,timed=False,flag=True,crossed=True,samples=False)
        self.assertIsNone(r.finish)
        r.tick(3,5,None,timed=False,flag=True,crossed=True)
        self.assertEqual(r.finish,(3,None))
        self.assertEqual(r.emissions,1)
