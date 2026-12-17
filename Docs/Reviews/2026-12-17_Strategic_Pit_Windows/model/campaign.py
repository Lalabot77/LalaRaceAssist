"""Run with python3 -B campaign.py. No external data or dependencies."""
from dataclasses import replace
from itertools import product
from time import perf_counter
from windows import Plan, schedules, single_bounds, windows, losses, finish, alternatives
from oracle import brute, final_events

cases = witnesses = prefixes = schedules_tested = holes = 0


def expand(ranges):
    return {n for start,end in ranges for n in range(start,end+1)}


def verify(p):
    global cases,witnesses,prefixes,schedules_tested,holes
    from math import comb
    expected = brute(p)
    got = schedules(p)
    assert got == expected, (p,expected,got)
    cases += 1
    schedules_tested += comb(p.laps-1,p.stops)
    witnesses += len(got)
    for path,(rows,fuel,delay) in got.items():
        assert fuel>=p.reserve+p.extra*p.burn
        assert p.start + sum(x[2] for x in rows) == p.formation+p.laps*p.burn+fuel
        assert all(0<=r<=r+a<=p.tank for _,r,a,_ in rows)
        assert losses(p,rows)==final_events(p,rows), (p,path)
    if not (p.leader or p.closed or p.required) and p.stops==1:
        bounds = single_bounds(p)
        assert (expand([bounds]) if bounds else set()) == {k[0] for k in expected}
    choices = {():set()}
    if not (p.leader or p.closed or p.required) and p.stops>1:
        for k in range(p.laps+1):
            choices[k,]=set()
    for path in expected:
        for j,k in enumerate(path):
            choices.setdefault(path[:j],set()).add(k)
    for prefix,allowed in choices.items():
        result = windows(p,prefix)
        assert expand(result)==allowed, (p,prefix,result,allowed)
        if prefix:
            assert schedules(p,prefix)=={k:v for k,v in expected.items() if k[:len(prefix)]==prefix}
        prefixes += 1
        holes += len(result)>1
    return got


def reference(count,end):
    return tuple(i*end//count for i in range(1,count+1))


def directed():
    p=Plan(80,1,44,44)
    assert single_bounds(p)==(36,44)
    assert verify(p)[(36,)][0]==((36,8,36,36),)
    assert verify(replace(p,start=38)).keys()=={(36,),(37,),(38,)}
    with_reserve=replace(p,formation=2,reserve=3)
    assert windows(with_reserve)==[(39,42)]
    assert verify(with_reserve)[(39,)][0]==((39,3,41,41),)
    assert windows(Plan(80,1,39,39))==[]
    assert windows(Plan(80,1,40,40))==[(40,40)]
    assert windows(Plan(10,1,10,10,reserve=2))==[(2,9)]
    assert windows(Plan(10,1,10,10))==[]
    assert windows(Plan(10,1,10,10,extra=1))==[(1,9)]
    assert verify(Plan(5,1,8,5,required=(2,),tyres=7,lane=3))[(2,)][0]==((2,3,0,10),)
    assert verify(Plan(1,0,2,2,reserve=1))=={():((),1,0)}
    assert not verify(Plan(1,1,2,2))
    assert not windows(Plan(25,2,10,10),(5.5,))
    assert windows(Plan(7,2,6,6))==[]  # second voluntary addition would be zero
    assert not verify(Plan(2,1,4,4,burn=3,formation=2))
    assert not verify(Plan(2,1,4,4,burn=3,reserve=2))
    assert verify(Plan(6,1,6,6,burn=2))[(3,)][1]==0
    assert not verify(Plan(8,2,4,4,required=(3,),closed=(3,)))
    multi=Plan(25,2,10,10)
    verify(multi)
    assert windows(multi)==[(5,10)] and windows(multi,(5,))==[(15,15)]
    assert windows(multi,(10,))==[(15,20)] and not schedules(multi,(5,20))
    assert windows(multi,(4,))==[]
    assert windows(replace(p,closed=(37,39,41,42,43,44)))==[(36,36),(38,38),(40,40)]

    # Sustained loss at L38 with an illustrative supplied reference.
    lapped=replace(p,leader=reference(82,7990))
    assert losses(lapped,verify(lapped)[(44,)][0])[0]==38
    assert losses(lapped,verify(lapped)[(36,)][0])[0]<38
    # A threshold reached at L2 is recovered at L3 and incurred again at L5.
    recovered=Plan(5,0,5,5,leader=(70,140,190,350,440,490))
    assert losses(recovered,verify(recovered)[()][0])==(5,)

    # Lap cap: lapped equality requires funding a strict crossing.
    cap=Plan(9,0,10,9,leader=reference(10,900))
    assert not verify(cap)
    assert verify(replace(cap,extra=1,start=10))
    assert verify(Plan(10,0,10,10,leader=reference(10,1000)))
    assert verify(Plan(10,0,10,10,leader=reference(10,1010)))
    # Timed tie and larger positive fill make cover feasible.
    tie=Plan(10,0,11,11,leader=reference(10,1000),clock=1000,later=1100)
    assert not verify(tie)
    assert verify(replace(tie,extra=1))
    assert not verify(replace(tie,extra=1,tank=10,start=10))
    assert verify(replace(tie,extra=1,tank=10,start=10,stops=1))

    timed=Plan(25,2,10,10,pace=100000,rule='IMSA',tyres=7000,linear=1000,
               leader=reference(30,2516500),clock=2500000)
    same=verify(timed)
    assert same[(10,20)][2]==17000 and (8,17) not in same
    assert losses(timed,same[(10,20)][0])[0]==6
    raw=replace(timed,clock=0,leader=())
    assert schedules(raw,(8,17))[(8,17)][2]==15000
    assert (8,17) not in verify(replace(timed,extra=1))
    assert verify(replace(timed,laps=26))[(8,17)][2]==16000
    assert set(alternatives(timed,(8,17)))=={(26,26)}
    assert set(alternatives(timed,(10,20)))=={(25,25)}
    # Accepted #883 surplus: extra fuel delays the earlier crossing over the line.
    delay=Plan(13,1,30,30,burn=3,pace=1000,linear=5,base=0,lane=100,
               leader=reference(16,13150),clock=13000)
    assert not verify(delay)
    assert (10,) in verify(replace(delay,extra=1))
    assert (13,14) in alternatives(delay,(10,))
    for offset in (-1,0,1):
        # Exact tick on either side of an inclusive lapped tie.
        finish_time=900000+offset
        t=Plan(9,0,10,10,pace=100000,leader=reference(10,finish_time))
        assert bool(verify(t))==(offset<0)
        assert bool(verify(replace(t,extra=1)))==(offset<=0)
    assert finish(timed,(),15000)=='longer'
    assert finish(replace(timed,laps=26),(),17000)=='earlier'

    # 11 L supply including reserve. Two positive fills x and 6-x.
    gap=Plan(10,2,5,5,reserve=1,square=1,leader=reference(11,1027),clock=1000)
    yes=verify(gap)
    assert windows(gap)==[(1,1),(5,5)] and set(yes)=={(1,6),(5,6),(5,7),(5,8),(5,9)}
    print("nonlinear hole",list(yes),"IMSA same-distance paths",len(same))
    for args in [dict(laps=0),dict(formation=-1),dict(burn=0),dict(start=45),dict(nec=0),
                 dict(clock=1),dict(leader=(2,1)),dict(clock=100,leader=(100,)),dict(laps=2.5)]:
        try:
            replace(p,**args)
        except ValueError:
            continue
        raise AssertionError(args)
    try:
        windows(replace(multi,required=(5,)),budget=1)
    except OverflowError:
        pass
    else:
        raise AssertionError("exposed incomplete range")


def sweep():
    for n,c,r,g,b,k in product(range(1,13),range(2,8),range(3),range(3),(1,2),range(4)):
        verify(Plan(n,k,c,c,b,g,r))
    for n,c,k,rule,offset,cover in product((6,8,10,12),(3,5,7),(1,2,3),
            ('Default','IMSA','NEC'),(-5,0,3,10,20,35),(0,1)):
        end = n*100+offset
        p=Plan(n,k,c,c,extra=cover,base=1,tyres=6,lane=2,linear=2,square=1,rule=rule,
               nec=75,leader=reference(n+1,end),clock=end-1)
        verify(p)
        verify(replace(p,required=(2,),closed=(4,),clock=0,start=c-1))
        verify(replace(p,clock=end,later=end+95))
    for n,c,k,a,r,cover in product((7,10,13),(4,7,10),(1,2,3),range(2,5),(0,2),(0,1)):
        verify(Plan(n,k,c,a,formation=1,reserve=r,extra=cover))
    for n,c,k,a in product(range(5,11),(4,6),(0,1,2),range(1,5)):
        verify(Plan(n,k,c,a,formation=1,reserve=1,extra=1,required=(3,),rule='NEC',nec=120))


if __name__=="__main__":
    if not __debug__:
        raise RuntimeError("assertions required")
    start=perf_counter()
    directed()
    sweep()
    print("plans",cases,"enumerated",schedules_tested,"witnesses",witnesses,
          "prefixes",prefixes,"disjoint projections",holes)
    large=Plan(100000,1,55000,55000)
    assert windows(large)==[(45000,55000)]
    assert windows(Plan(100000,999,100,100),(100,200))==[(300,300)]
    print("100k-lap bounds",windows(large),"seconds",round(perf_counter()-start,3))
