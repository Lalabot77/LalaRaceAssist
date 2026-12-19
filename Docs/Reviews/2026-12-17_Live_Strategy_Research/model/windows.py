"""Small synthetic schedules for #921. Exhaustive only for bounded tests."""
from itertools import combinations
from math import isfinite


def service(add, rule="default", lane=0, tyres=0, rate=1, factor=1, base=0, curve=0):
    if (rule not in ("default", "imsa", "nec") or not .2 <= factor <= 1.2
            or not rate > 0 or not all(isfinite(x) and x >= 0 for x in
                                        (add, lane, tyres, rate, base, curve))):
        raise ValueError("bad service assumptions")
    pour = (add / rate + curve * add**2) / (factor if rule == "nec" else 1)
    fuel = base + pour if add else 0
    return lane + (fuel + tyres if rule == "default" else max(fuel, tyres))


def ledger(n, stops, *, cap, burn=1, formation=0, reserve=0, departure=None,
           compulsory=(), pace=100, **rules):
    """Greedy prefix target and actual shortfall, with optional fixed departure."""
    if (type(n) is not int or n < 1 or any(type(k) is not int for k in stops)
            or any(k <= 0 or k >= n for k in stops)
            or tuple(sorted(set(stops))) != tuple(stops)
            or not set(compulsory).issubset(stops)
            or not all(isfinite(x) and x >= 0 for x in (cap,burn,formation,reserve,pace))
            or min(burn, pace, cap) <= 0):
        return None
    if departure is None:
        departure = min(cap, n*burn + formation + reserve)
    if not formation <= departure <= cap:
        return None
    tank = departure - formation
    last = 0
    visits = []
    elapsed = 0
    for k in (*stops, n):
        tank -= (k-last)*burn
        if tank < -1e-9:
            return None
        tank = max(0, tank)
        last = k
        if k == n:
            break
        add = max(0, min(cap, (n-k)*burn + reserve) - tank)
        if add <= 1e-9 and k not in compulsory:
            return None
        loss = service(add, **rules)
        visits.append((k,tank,add,loss))
        elapsed += loss
        tank += add
    if tank < reserve - 1e-9:
        return None
    return dict(visits=visits, residual=tank, delay=elapsed, finish=n*pace+elapsed)


def choices(n, count, prefix=(), allowed=None, **kw):
    """Return candidate lap → one complete feasible witness schedule."""
    result = {}
    if count <= len(prefix):
        return result
    start = prefix[-1]+1 if prefix else 1
    pool = [k for k in range(start,n) if allowed is None or k in allowed]
    for tail in combinations(pool, count-len(prefix)):
        if tail[0] not in result and ledger(n,prefix+tail,**kw):
            result[tail[0]] = prefix+tail
    return result
