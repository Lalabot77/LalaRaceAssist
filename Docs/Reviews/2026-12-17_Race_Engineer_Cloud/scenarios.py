"""Review hypotheses for #931 and #932. No plugin code, host properties or recordings."""
from dataclasses import dataclass, replace
import unittest


def count(value):
    return value if type(value) is int and 0 <= value <= 2147483647 else None


def ladder(total, initial, step, dq, verified=False):
    """Conditional next DT, headroom, DQ. Unknown DQ ordering vetoes the forecast."""
    total, initial, step = map(count, (total, initial, step))
    limit = "unlimited" if dq == "unlimited" else count(dq) or None
    unknown = (None, None, limit)
    if not verified or total is None or not initial or limit is None:
        return unknown
    target = initial
    if total >= initial:
        if not step:
            return unknown
        target += ((total - initial) // step + 1) * step
    if count(target) is None or (limit != "unlimited" and target >= limit):
        return unknown
    return target, target - total, limit


@dataclass(frozen=True)
class Subject:
    event: int = 1
    generation: int = 1
    entry: int = 7
    driver: int = 3
    camera: int = 1

    def key(self):
        return self.event, self.generation, self.entry


@dataclass(frozen=True)
class Frame:
    subject: Subject = Subject()
    cursor: int = 10
    total: int = 25
    active: int = 1
    local: int = 13
    fuel: float = 24.5


def attributed(frame, player, rows):
    """Cross-check one indexed subject, never use camera or a row ordinal as the key."""
    matches = [row for row in rows if row[0] == player]
    if len(matches) != 1 or matches[0][1:3] != (frame.subject.entry, frame.subject.driver):
        return None
    if (frame.total, frame.active) != matches[0][3:]:
        return None
    return count(frame.total), count(frame.active), count(frame.local)


class Review:
    """A control event is trustworthy only under the proposed independent host contract."""
    def __init__(self):
        self.view = None

    def event(self, frame, *, host="running", replay=True, connected=True, trusted=True,
              coherent=True, seek=False, advanced=False):
        previous = self.view
        self.view = None
        if not (connected and trusted and replay and coherent and frame.subject.entry and
                frame.subject.driver and not seek):
            return "withdraw"
        if host == "paused" and previous and previous.cursor == frame.cursor and (
                previous.subject.key() == frame.subject.key() and previous.subject.driver == frame.subject.driver):
            self.view = previous
            return "REPLAY PAUSED"
        if host == "running" and advanced and (not previous or (
                previous.subject.key() == frame.subject.key() and frame.cursor > previous.cursor)):
            self.view = frame
            return "current"
        return "withdraw"


class Cases(unittest.TestCase):
    def test_recurring(self):
        for total, target in [(0, 100), (25, 100), (99, 100), (100, 120), (101, 120),
                              (119, 120), (120, 140), (123, 140), (164, 180)]:
            with self.subTest(total=total):
                self.assertEqual(ladder(total, 100, 20, "unlimited", True),
                                 (target, target - total, "unlimited"))

    def test_gates(self):
        self.assertEqual(ladder(25, 100, 20, "unlimited"), (None, None, "unlimited"))
        self.assertEqual(ladder(25, 100, None, 145, True), (100, 75, 145))
        for inputs in [(25, None, 20, 150), (25, "unlimited", 20, "unlimited"),
                       (25, 100, 20, None), (25, 0, 20, 120), (100, 100, 0, 130),
                       (100, 100, None, 125), (100, 100, "unlimited", 125),
                       (99, 100, 20, 90), (100, 100, 20, 120), (121, 100, 20, 120),
                       (2147483647, 100, 20, "unlimited")]:
            with self.subTest(inputs=inputs):
                self.assertEqual(ladder(*inputs, verified=True)[:2], (None, None))
        for invalid in (None, False, -1, 1.5, float("nan"), "bad"):
            self.assertEqual(ladder(invalid, 100, 20, 150, True), (None, None, 150))

    def test_subjects(self):
        a = Frame()
        b = replace(a, subject=replace(a.subject, driver=4, camera=12), active=0)
        row = (0, 7, 3, 25, 1)
        other = (12, 8, 4, -1, -1)
        self.assertEqual(attributed(a, 0, [other, row]), (25, 1, 13))
        self.assertIsNone(attributed(b, 0, [row, other]))
        self.assertEqual(attributed(b, 0, [(0, 7, 4, 25, 0), other]), (25, 0, 13))
        self.assertIsNone(attributed(a, 0, [row, row]))
        self.assertIsNone(attributed(a, 0, [other]))
        self.assertIsNone(attributed(a, 0, [(0, 8, 3, 25, 1)]))
        self.assertIsNone(attributed(a, 0, [(0, 7, 3, 24, 1)]))
        self.assertEqual(attributed(replace(a, local=-1), 0, [row]), (25, 1, None))
        c = replace(b, subject=replace(b.subject, event=2), total=0, active=0, local=0)
        self.assertNotEqual(b.subject.key(), c.subject.key())
        self.assertEqual(ladder(c.total, 17, 5, 25, True), (17, 17, 25))

    def test_solo(self):
        solo = Frame(total=2, active=2, local=2)
        self.assertEqual(attributed(solo, 1, [(1, 7, 3, 2, 2)]), (2, 2, 2))
        self.assertIsNone(attributed(solo, 1, [(1, 7, 3, -1, -1)]))


class PauseCases(unittest.TestCase):
    def setUp(self):
        self.r, self.f = Review(), Frame()
        self.assertEqual(self.r.event(self.f, advanced=True), "current")

    def test_pause_resume(self):
        for _ in range(100):
            self.assertEqual(self.r.event(replace(self.f, fuel=0, total=26), host="paused"), "REPLAY PAUSED")
            self.assertIs(self.r.view, self.f)
        self.assertEqual(self.r.event(self.f), "withdraw")
        self.assertEqual(self.r.event(replace(self.f, cursor=11), advanced=True), "current")

    def test_lost_context(self):
        for changes in (dict(entry=None), dict(entry=8), dict(generation=2), dict(event=2), dict(driver=9)):
            view = Review()
            view.event(self.f, advanced=True)
            changed = replace(self.f, subject=replace(self.f.subject, **changes))
            self.assertEqual(view.event(changed, host="paused"), "withdraw")
            self.assertEqual(view.event(self.f, host="paused"), "withdraw")

    def test_invalidation(self):
        for flags in (dict(replay=False), dict(connected=False), dict(trusted=False),
                      dict(seek=True), dict(coherent=False)):
            view = Review()
            view.event(self.f, advanced=True)
            self.assertEqual(view.event(self.f, host="paused"), "REPLAY PAUSED")
            self.assertEqual(view.event(self.f, host="paused", **flags), "withdraw")
            self.assertIsNone(view.view)
        for cursor in (9, 11):
            self.r.event(self.f, advanced=True)
            self.assertEqual(self.r.event(replace(self.f, cursor=cursor), host="paused"), "withdraw")

    def test_no_pause_from_silence(self):
        self.assertEqual(self.r.event(self.f, replay=False), "withdraw")
        self.assertEqual(self.r.event(self.f, host="paused"), "withdraw")
        self.assertEqual(self.r.event(self.f, host="unknown"), "withdraw")


if __name__ == "__main__":
    unittest.main(verbosity=2)
