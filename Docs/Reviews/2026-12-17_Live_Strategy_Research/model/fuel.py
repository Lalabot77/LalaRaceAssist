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
