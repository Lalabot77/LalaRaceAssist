"""Synthetic two-car forecasts. Seconds from sample, litres, absolute racing laps."""
from dataclasses import dataclass
from math import ceil, isfinite


def equal(a, b):
    return abs(a - b) <= 1e-12 * max(1, abs(b))


@dataclass(frozen=True)
class Car:
    laps: int
    pct: float
    pace: float
    stops: tuple = ()  # (completed lap, loss seconds), in increasing order
    delay: float = 0   # remaining delay at sample
    fresh: bool = True
    endurance: float | None = None  # remaining laps at current assumed burn

    def usable(self):
        last = self.laps
        for k, loss in self.stops:
            if not (type(k) is int and type(last) is int and k > last
                    and isinstance(loss, (float, int)) and 0 <= loss <= 1e6):
                return False
            last = k
        return (self.fresh and all(isinstance(x, (float, int))
                                   for x in (self.pct, self.pace, self.delay))
                and type(self.laps) is int and 0 <= self.laps <= 100000
                and 0 <= self.pct < 1 and 1 <= self.pace <= 10000
                and 0 <= self.delay <= 1e6
                and (self.endurance is None or 0 <= self.endurance <= 1e6))

    def distance(self, k):
        return (k - self.laps) - self.pct

    def arrival(self, k):
        return (self.distance(k) * self.pace + self.delay
                + sum(s for lap, s in self.stops if lap < k))

    def at(self, target, strict=False):
        # Invert each constant-pace interval, including its terminal line.
        first = self.laps + 1
        delay = self.delay
        for end, loss in (*self.stops, (None, 0)):
            k = max(first, self.laps + ceil(self.pct + (target - delay) / self.pace))
            for j in range(max(first, k - 1), k + 2):
                t = self.distance(j) * self.pace + delay
                if (end is None or j <= end) and (
                        (not strict) if equal(t, target) else t > target):
                    return j
            first, delay = end + 1, delay + loss
        raise ArithmeticError("no crossing")

    def extra(self, k, clock):
        elapsed = max(0, self.arrival(k) - clock)
        overlap = max(0, self.delay - clock)
        prior = self.delay
        for lap, loss in self.stops:
            if lap >= k:
                break
            start = self.distance(lap) * self.pace + prior
            overlap += max(0, start + loss - max(start, clock))
            prior += loss
        return max(0, elapsed - overlap)


def predict(leader, player, *, seconds=None, laps=None, valid=True,
            observed=None, player_p1=False):
    """Exactly one format. observed=(winner's final count, seconds relative to now)
    assumes player has not finished. valid includes caller's clock/identity checks."""
    if player_p1:
        leader = player
    timed = seconds is not None
    if (not valid or timed == (laps is not None) or not player or not player.usable()
            or (timed and not 0 <= seconds <= 1e7)
            or (not timed and (type(laps) is not int or not player.laps < laps <= 100000))):
        return {"valid": False, "reason": "sample or definition"}
    if observed is None:
        if (not leader or not leader.usable() or (not timed and leader.laps >= laps)
                or (leader.laps, leader.pct) < (player.laps, player.pct)):
            return {"valid": False, "reason": "overall progress"}
        win = max(leader.at(seconds), player.at(seconds)) if timed else laps
        t = min(leader.arrival(win), player.arrival(win))
    else:
        win, t = observed
        if (player_p1 or type(win) is not int or not player.laps < win <= 100000
                or not isfinite(t) or t > 0 or (timed and seconds != 0)
                or (not timed and win != laps)):
            return {"valid": False, "reason": "observed finish"}
    k = min(win, player.at(t))
    cover = k
    risks = []
    if timed and observed is None and equal(t, seconds):
        later = max(leader.at(seconds, True), player.at(seconds, True))
        horizon = min(leader.arrival(later), player.arrival(later))
        cover = min(later, player.at(horizon))
        risks.append("expiry tie")
    if not timed and k < win and equal(player.arrival(k), t):
        cover = min(win, player.at(t, True))
        risks.append("lapped tie")
    for name, car, final in (("player", player, cover), ("leader", leader, win)):
        if car is None or (name == "leader" and (player_p1 or observed is not None)):
            continue
        if car.endurance is not None:
            first = min(final, car.stops[0][0]) if car.stops else final
            if car.distance(first) > car.endurance + 1e-10:
                risks.append(name + " endurance short")
    return dict(valid=True, leader_lap=win, leader_time=t, player_lap=k,
                player_time=player.arrival(k), distance=player.distance(k),
                cover_distance=player.distance(cover), deficit=win-k,
                drive_extra=player.extra(k, seconds) if timed else 0,
                risks=risks, basis="fixed future delays")


def events(leader, player, *, seconds=None, laps=None):
    """Independent event queue, for valid bounded scenarios only.
    Advance lap counters, check current race order at each crossing.
    Integrate driving time along player segments. No inversion or arrival calls."""
    cars = (leader, player)
    counts = [c.laps for c in cars]
    stop = [dict(c.stops) for c in cars]
    start = [c.delay for c in cars]
    due = [c.delay + (1 - c.pct) * c.pace for c in cars]
    winner = None
    driving = 0
    for _ in range(300000):
        now = min(due)
        group = [i for i in (0, 1) if abs(due[i]-now) <= max(1, now) * 1e-12]
        for i in group:
            counts[i] += 1
        if winner is None:
            # A trailing car crossing while another has already started
            # the same next lap cannot trigger the flag.
            if laps is not None:
                eligible = max(counts) == laps
            else:
                eligible = (now >= seconds - max(1, seconds) * 1e-12 and
                            (len(group) == 2 or counts[group[0]] > counts[1-group[0]]))
            if eligible:
                winner = (max(counts), now)
        if 1 in group:
            if seconds is not None:
                driving += max(0, due[1] - max(seconds, start[1]))
            if winner:
                return (*winner, counts[1], due[1], driving)
        for i in group:
            start[i] = due[i] + stop[i].get(counts[i], 0)
            due[i] = start[i] + cars[i].pace
    raise ValueError("event budget exceeded")
