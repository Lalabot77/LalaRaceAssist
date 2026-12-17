"""Synthetic transitions. Caller establishes race epoch and validated crossing edges."""
from math import isfinite


def legacy(state, remaining, previous, completed):
    """Source predicates from UpdateFinishTiming, without any host integration."""
    seen = remaining is not None and remaining == remaining
    last = state == 5 or (state == 4 and seen and remaining <= 0)
    origin = seen and previous is not None and previous > .5 >= remaining and completed > 0
    return last, origin


class Race:
    def __init__(self):
        self.origin = self.leader = self.finish = self.previous = None
        self.emissions = 0

    def tick(self, now, state, remaining, *, timed=True, crossed=False, flag=False,
             samples=True, leader_edge=False, proved_zero=False):
        # State 6 on its own never supplies a new driver crossing.
        clock = (timed and remaining is not None and isfinite(remaining)
                 and remaining >= 0 and state in (4, 5))
        continuous = (self.previous is not None and self.previous > 0)
        if self.origin is None and clock and remaining == 0 and (continuous or proved_zero):
            self.origin = now
        self.previous = remaining if clock else None
        if leader_edge and self.leader is None:
            self.leader = now
        if (self.finish is None and samples and state in (4, 5) and crossed and flag):
            self.finish = (now, None if self.origin is None else now - self.origin)
            self.emissions += 1
        after = timed and self.origin is not None
        phase = 4 if state >= 6 else 3 if state == 5 else (
            (2 if after else 1) if state == 4 else 0)
        return phase, phase in (2,3)
