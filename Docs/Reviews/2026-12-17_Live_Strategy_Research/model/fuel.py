"""No host or planner dependencies. SI seconds, litres, racing laps."""
from math import isfinite


def finite(*values):
    return all(isinstance(x, (float, int)) and isfinite(x) for x in values)


def final_fill(distance, burn, aboard, capacity, reserve, *, to_box=0, upper=None,
               mandatory_due=0, verified_done=0):
    """One proposed visit. Caller supplies conservative total remaining distance.
    mandatory_due is the race total. verified_done excludes the proposed visit."""
    upper = distance if upper is None else upper
    if not (finite(distance, burn, aboard, capacity, reserve, to_box, upper)
            and 0 <= to_box <= distance <= upper <= 1e6 and 0 < burn <= 1e4
            and 0 <= aboard <= capacity and capacity > 0 and reserve >= 0
            and type(mandatory_due) is type(verified_done) is int
            and min(mandatory_due, verified_done) >= 0):
        return {"valid": False}
    balance = aboard - to_box * burn
    outstanding = max(0, mandatory_due - verified_done)
    if balance < -1e-9:
        return dict(valid=False, reason="cannot reach box", outstanding=outstanding)
    balance = max(0, balance)
    space = capacity - balance
    essential = (distance - to_box) * burn
    covered = (upper - to_box) * burn
    required = max(0, essential - balance)
    protected = max(0, covered - balance)
    desired = max(0, covered + reserve - balance)
    add = min(desired, space)
    return dict(valid=True, arrival=balance, essential=essential, required=required,
                coverage_add=protected-required, optional=desired-protected,
                desired=desired, add=add, short_essential=max(0, required-space),
                short_coverage=max(0, protected-space), short_target=max(0, desired-space),
                outstanding=outstanding, exit=balance+add)


def advise(*, remaining, total, distance, burn, fuel, reserve, mandatory=False,
           save=None, credible=True, running=True, box=False, confirmed=True):
    """remaining and total are matched predictions to player finish.
    confirmed means fresh, corroborated release evidence this epoch."""
    base = dict(release=False, mandatory=mandatory)
    if not running:
        return dict(base, action="inactive")
    if not (credible and finite(remaining, total, distance, burn, fuel, reserve)
            and 0 <= remaining <= total and total > 0 and 0 < distance <= 1e6
            and 0 < burn <= 1e4 and 0 <= fuel <= 1e9 and 0 <= reserve <= 1e9):
        return dict(base, action="unknown")
    release = confirmed and remaining <= min(600, total / 5)
    essential = distance * burn
    protected = essential + (0 if release else reserve)
    need = max(0, protected - fuel)
    feasible = (finite(save) and 0 < save < burn
                and distance * save + (0 if release else reserve) <= fuel + 1e-9)
    if box:
        action = "service"
    elif need <= 1e-9:
        action = "reserve" if essential + reserve > fuel + 1e-9 else "normal"
    elif feasible:
        action = "save"
    elif not finite(save) or not 0 < save <= burn:
        action = "unproven"
    else:
        action = "refuel"
    return dict(action=action, mandatory=mandatory, release=release, essential=essential,
                required_save=need / distance, full_target=max(0, essential+reserve-fuel))
