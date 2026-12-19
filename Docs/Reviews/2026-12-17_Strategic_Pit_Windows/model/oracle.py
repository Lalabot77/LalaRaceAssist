"""Independent small-race reference. No target bounds, segment search or imported solver."""
from fractions import Fraction
from itertools import combinations


def brute(p):
    accepted = {}
    for chosen in combinations(range(1,p.laps),p.stops):
        if not set(p.required).issubset(chosen) or set(chosen).intersection(p.closed):
            continue
        amount = p.start
        amount -= p.formation
        lap_times = []
        ledger = []
        clock = 0
        fuel_at_finish = None
        for lap in range(1,p.laps+p.extra+1):
            amount -= p.burn
            if amount < 0:
                break
            clock += p.pace
            lap_times.append(clock)
            if lap==p.laps:
                fuel_at_finish = amount
            if lap in chosen:
                # Buy up to remaining total demand, bounded by room in tank.
                outstanding = p.reserve + (p.laps+p.extra)*p.burn + p.formation
                outstanding -= p.start + sum(row[2] for row in ledger)
                litres = min(p.tank-amount,max(0,outstanding))
                if not litres and lap not in p.required:
                    break
                seconds = 0
                if litres:
                    # Integrate the quadratic by discrete increments.
                    units = sum(p.linear+p.square*(2*j+1) for j in range(litres))
                    seconds = p.base + Fraction(units*100,p.nec if p.rule=='NEC' else 100)
                stop = p.lane + p.tyres + seconds
                if p.rule!='Default':
                    stop -= min(seconds,p.tyres)
                ledger.append((lap,amount,litres,stop))
                clock += stop
                amount += litres
        else:
            if amount < p.reserve:
                continue
            if p.leader:
                # Chronological line events, including simultaneous P1 crossings.
                crossed = None
                leader_count = 0
                for i,t in enumerate(lap_times,1):
                    while leader_count<len(p.leader) and p.leader[leader_count]<=t:
                        leader_count += 1
                    if leader_count==len(p.leader) or (not p.clock and i==len(p.leader)):
                        crossed = i
                        break
                if crossed != p.laps or len(lap_times)>len(p.leader) and not p.clock:
                    continue
                if crossed > len(p.leader):
                    continue
                if p.later and not any(t>=p.later for t in lap_times):
                    continue
                if not p.clock and crossed<len(p.leader) and lap_times[-1]<=p.leader[-1]:
                    continue
            accepted[chosen] = (tuple(ledger),fuel_at_finish,clock-len(lap_times)*p.pace)
    return accepted


def final_events(p,rows):
    if not p.leader:
        return None
    crossings = []
    now = 0
    for line in range(1,p.laps+1):
        now += p.pace
        crossings.append(sum(t<=now for t in p.leader)-line)
        now += sum(x[3] for x in rows if x[0]==line)
    answer=[]
    for deficit in range(1,min(3,len(p.leader)-p.laps)+1):
        j=len(crossings)
        while j and crossings[j-1]>=deficit:
            j-=1
        answer.append(j+1 if j<len(crossings) else None)
    return tuple(answer)
