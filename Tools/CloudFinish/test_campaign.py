"""Adversarial classifier controls, no SDK required."""
import unittest
from campaign import classify, DEBUG, WRITER


class StatusTests(unittest.TestCase):
    def test_status(self):
        self.assertEqual(classify("strict", "main", 1, WRITER), "KNOWN")
        self.assertEqual(classify("strict", "summary", 1, WRITER), "FAIL")
        self.assertEqual(classify("strict", "main", 0, []), "XPASS")
        self.assertEqual(classify("strict", "driver", 1, WRITER[::-1]), "FAIL")
        self.assertEqual(classify("debug-probe", "main", 1, DEBUG), "KNOWN")
        self.assertEqual(classify("debug-probe", "main", 1, DEBUG[1:]), "FAIL")
        self.assertEqual(classify("pure", "main", 0, []), "FAIL")
        self.assertEqual(classify("pure", "main", 1, ["pure: 9 assertions, 0 failed"]), "FAIL")

    def test_same_counts_different_failures(self):
        lines = ["countdown: 247 assertions, 119 failed", "driver: 17 assertions, 11 failed",
                 "lifecycle variations: 480", "lifecycle: 39641 assertions, 7727 failed",
                 "39905 assertions, 7857 failed"] + ["FAIL changed"] * 7857
        self.assertEqual(classify("timing", "main", 1, lines), "FAIL")


if __name__ == "__main__":
    unittest.main()
