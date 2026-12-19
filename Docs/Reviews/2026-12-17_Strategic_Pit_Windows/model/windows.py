"""Research only. Exact integer fuel units and time ticks, exact rational NEC rates."""
from bisect import bisect_right
from dataclasses import dataclass
from fractions import Fraction


@dataclass(frozen=True)
class Plan:
    laps: int                 # accepted nominal racing distance
    stops: int                # supplied by Standard, never chosen here
    tank: int
    start: int                # before formation
    burn: int = 1
    formation: int = 0
    reserve: int = 0
    extra: int = 0            # funded beyond nominal, including boundary cover
    required: tuple = ()      # fixed visits, may add zero
    closed: tuple = ()        # forbidden completed lines
    pace: int = 100
    lane: int = 0
    tyres: int = 0
    base: int = 0
    linear: int = 1
    square: int = 0
    rule: str = 'Default'
    nec: int = 100
    leader: tuple = ()        # actual line times of accepted overall reference
    clock: int = 0            # zero means prescribed if leader supplied
    later: int = 0            # separately solved strict timed reference, when tied

    def __post_init__(self):
        numbers = (self.laps, self.stops, self.tank, self.start, self.burn, self.formation,
                   self.reserve, self.extra, self.pace, self.lane, self.tyres, self.base,
                   self.linear, self.square, self.nec, self.clock, self.later,
                   *self.required, *self.closed, *self.leader)
        if any(type(x) is not int or x < 0 for x in numbers):
            raise ValueError('use nonnegative integer units')
        if not (1 <= self.laps <= self.horizon <= 100000 and self.pace and self.burn and
                self.tank and self.start <= self.tank and self.rule in ('Default','IMSA','NEC')
                and 20 <= self.nec <= 120):
            raise ValueError('invalid race, fuel or service definition')
        if (any(x < 1 or x >= self.laps for x in self.required + self.closed)
                or len(set(self.required)) != len(self.required)):
            raise ValueError('invalid constrained line')
        if self.leader and (not self.leader[0] or any(a >= b for a,b in zip(self.leader,self.leader[1:]))):
            raise ValueError('incoherent leader times')
        if self.clock and (not self.leader or self.leader[-1] < self.clock or
                           (len(self.leader)>1 and self.leader[-2] >= self.clock)):
            raise ValueError('missing first leader crossing')
        tie = self.clock and self.leader[-1] == self.clock
        if (tie and self.later <= self.clock) or (not tie and self.later):
            raise ValueError('strict reference required only on timed ties')

    @property
    def horizon(self):
        return self.laps + self.extra

    @property
    def green(self):
        return self.start - self.formation

    def need(self, line):
        return (self.horizon-line)*self.burn + self.reserve

    def service(self, add):
        fuel = 0
        if add:
            pour = add*(self.linear + self.square*add)
            fuel = self.base + (Fraction(100*pour,self.nec) if self.rule=='NEC' else pour)
        return self.lane + (fuel+self.tyres if self.rule=='Default' else max(fuel,self.tyres))


def single_bounds(p):
    """Unconstrained one-stop *fuel* interval. No visit solely to discard fuel."""
    if p.stops != 1 or p.required or p.closed:
        raise ValueError('requires one unconstrained visit')
    if p.green >= p.need(0):
        return None
    lo = max(1, p.horizon - (p.tank-p.reserve)//p.burn)
    hi = min(p.laps-1, p.green//p.burn)
    return (lo, hi) if lo <= hi else None


def spans(lines):
    result = []
    for x in sorted(set(lines)):
        if result and result[-1][1]+1 == x:
            result[-1] = (result[-1][0], x)
        else:
            result.append((x,x))
    return result


def finish(p, stops, delay):
    """Return reason for accepting or withdrawing a fixed Standard comparison."""
    if not p.leader:
        return 'same'
    flag = p.leader[-1]
    n = p.laps
    cap = len(p.leader)
    if n > cap:
        return 'changed'
    end = p.pace*n + delay
    if n > 1:
        # Last stop may occur immediately AFTER n-1, never before that crossing.
        prev = end - p.pace - (stops[-1][3] if stops and stops[-1][0]==n-1 else 0)
        if prev >= flag:
            return 'earlier'
    if end < flag and p.clock and n == cap and end >= p.clock:
        return 'changed'  # possible player leadership, requires a new reference
    if end < flag and (p.clock or n < cap):
        return 'longer'
    if not p.clock and p.horizon > cap:
        return 'changed'
    if p.later and p.horizon*p.pace + delay < p.later:
        return 'cover'
    if not p.clock and n < cap and end == flag and not p.extra:
        return 'cover'
    return 'same'


def schedules(p, prefix=(), budget=250000):
    """Pruned search. Returns only complete schedules matching the supplied target."""
    if any(type(k) is not int for k in prefix):
        return {}
    if len(prefix) > p.stops or p.stops >= p.laps or len(p.required) > p.stops:
        return {}
    if p.stops > 100:
        raise OverflowError('research depth limit')
    result = {}
    full = p.tank//p.burn
    final = (p.tank-p.reserve)//p.burn - p.extra
    if p.green < p.burn or final < 1:
        return result

    def visit(line, fuel, rows, delay):
        nonlocal budget
        left = p.stops-len(rows)
        required = [x for x in p.required if x>line]
        if len(required)>left:
            return
        if left == 0:
            if fuel >= p.need(line) and finish(p,rows,delay)=='same':
                result[tuple(x[0] for x in rows)] = (rows, fuel-(p.laps-line)*p.burn, delay)
            return
        lo = max(line+1, p.laps-final-(left-1)*full)
        hi = min(p.laps-left, line+fuel//p.burn, min(required,default=p.laps))
        if len(rows)<len(prefix):
            fixed = prefix[len(rows)]
            lo,hi = max(lo,fixed),min(hi,fixed)
        for k in range(lo,hi+1):
            budget -= 1
            if budget<0:
                raise OverflowError('incomplete search, withhold all windows')
            if k in p.closed:
                continue
            residual = fuel-(k-line)*p.burn
            add = max(0,min(p.tank,p.need(k))-residual)
            if not add and k not in p.required:
                continue
            loss = p.service(add)
            visit(k,residual+add,rows+((k,residual,add,loss),),delay+loss)
    visit(0,p.green,(),0)
    return result


def interval(p, prefix=()):
    """Exact O(len(prefix)+1) for unconstrained fuel-only schedules with positive additions."""
    if p.required or p.closed or p.leader:
        raise ValueError("timing or constraints require complete witnesses")
    if (len(prefix)>=p.stops or p.green>=p.need(0) or p.stops>=p.laps
            or p.tank<p.reserve+(1+p.extra)*p.burn):
        return None
    # From line boundary onward a fill can cover everything. Any further
    # voluntary visit would add zero. Thus all nonfinal stops precede it.
    boundary=p.horizon-(p.tank-p.reserve)//p.burn
    reach=p.tank//p.burn
    last=0
    for j in range(len(prefix)+1):
        remaining=p.stops-j-1
        lower=max(last+1,boundary-remaining*reach)
        upper=min(last+(reach if j else p.green//p.burn),
                  boundary-remaining if remaining else p.laps-1)
        if lower>upper:
            return None
        if j==len(prefix):
            return lower,upper
        last=prefix[j]
        if type(last) is not int or not lower<=last<=upper:
            return None


def windows(p,prefix=(),budget=250000):
    if not (p.leader or p.required or p.closed):
        bounds = interval(p,prefix)
        return [] if bounds is None else [bounds]
    return spans(s[len(prefix)] for s in schedules(p,prefix,budget) if len(s)>len(prefix))


def losses(p, rows):
    """Start of each final uninterrupted deficit, up to three. P1 only."""
    if not p.leader:
        return None
    onset = [None]*min(3,max(0,len(p.leader)-p.laps))
    delay = 0
    visits = {x[0]:x[3] for x in rows}
    for line in range(1,p.laps+1):
        gap = bisect_right(p.leader,line*p.pace+delay)-line
        for i in range(len(onset)):
            onset[i] = (onset[i] or line) if gap>i else None
        delay += visits.get(line,0)
    return tuple(onset)


def alternatives(p, path, limit=10000):
    """Small timed exploration. Report minimum funding per consistent distance for fixed visits."""
    from dataclasses import replace
    if not p.clock or len(path)!=p.stops:
        raise ValueError("requires timed reference and fixed stop count")
    # For gross distance, all service is nonnegative. Strict coverage may need one more.
    bound=max(p.later//p.pace+1 if p.later else 0,
              (p.leader[-1]+p.pace-1)//p.pace)
    if bound*(bound+1)//2>limit:
        raise OverflowError("too many horizons")
    result={}
    for n in range(1+max((*path,*p.required),default=0),min(len(p.leader),bound)+1):
        for funded in range(n,bound+1):
            trial=replace(p,laps=n,extra=funded-n,closed=tuple(k for k in p.closed if k<n))
            found=schedules(trial,path)
            if path in found:
                result[(n,funded)]=found[path]
                # First sufficient funding for this actual distance. No arbitrary extra fill.
                break
    return result
