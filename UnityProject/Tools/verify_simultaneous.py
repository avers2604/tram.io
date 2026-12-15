"""Independent Python reference for batch rules; does not execute C# or Unity."""
from collections import defaultdict, deque
from itertools import permutations
from pathlib import Path
import random, json
rng=random.Random(106)

def collision(owner,trail,moves):
    n=len(owner); causes=defaultdict(set)
    for i,x,y,wall in moves:
        if wall or not(0<=x<n and 0<=y<n):causes[i].add(0);continue
        t=trail[y][x]
        if t:causes[t].add(i if i!=t else 0)
    for j,(i,x,y,wall) in enumerate(moves):
        if wall or not(0<=x<n and 0<=y<n) or owner[y][x]==i:continue
        for k,a,b,otherwall in moves[j+1:]:
            if not otherwall and i!=k and (x,y)==(a,b) and owner[b][a]!=k:
                causes[i].add(k);causes[k].add(i)
    return {i:next(iter(v)) if len(v)==1 else 0 for i,v in causes.items()}

def capture(owner,trail,ids):
    n=len(owner); claims=defaultdict(set); causes=defaultdict(set)
    for i in ids:
        blocked=lambda x,y:owner[y][x]==i or trail[y][x]==i
        seen={(x,y) for y in range(n) for x in range(n) if (x in (0,n-1) or y in (0,n-1)) and not blocked(x,y)}
        q=deque(seen)
        while q:
            x,y=q.popleft()
            for a,b in [(x+1,y),(x-1,y),(x,y+1),(x,y-1)]:
                if 0<=a<n and 0<=b<n and (a,b) not in seen and not blocked(a,b):seen.add((a,b));q.append((a,b))
        for y in range(n):
            for x in range(n):
                if (x,y) in seen or owner[y][x]==i and trail[y][x]!=i:continue
                claims[x,y].add(i)
                t=trail[y][x]
                if t and t!=i:causes[t].add(i)
    out=[row.copy() for row in owner]
    for (x,y),ids2 in claims.items():
        if len(ids2)==1:out[y][x]=next(iter(ids2))
    return out, {i:next(iter(v)) if len(v)==1 else 0 for i,v in causes.items()}

def blank(n=20):return [[0]*n for _ in range(n)]
def ring(t,i,a,b,c,d):
    for x in range(a,c+1):t[b][x]=t[d][x]=i
    for y in range(b,d+1):t[y][a]=t[y][c]=i

owner=blank();t=blank();t[4][4]=1;t[7][7]=2
assert collision(owner,t,[(1,7,7,False),(2,4,4,False)])=={1:2,2:1}
assert collision(owner,blank(),[(1,5,5,False),(2,5,5,False)])=={1:2,2:1}
t=blank();ring(t,1,2,2,16,16);ring(t,2,5,5,10,10)
a,k=capture(owner,t,[1,2]);assert a[7][7]==0 and a[3][3]==1 and k=={2:1}
assert (a,k)==capture(owner,t,[2,1])
checks=0
for _ in range(160):
    owner=blank(8);t=blank(8)
    for y in range(8):
        for x in range(8):
            owner[y][x]=rng.choice([0,0,0,1,2,3,4]);t[y][x]=rng.choice([0,0,0,0,0,1,2,3,4])
    moves=[(i,rng.randrange(8),rng.randrange(8),rng.random()<.08) for i in range(1,5)]
    baseline=collision(owner,t,moves)
    for order in permutations(moves):assert collision(owner,t,order)==baseline;checks+=1
capture_checks=0
for _ in range(80):
    owner=blank(12);t=blank(12)
    for i in range(1,4):
        a,b=rng.randrange(1,6),rng.randrange(1,6);c,d=rng.randrange(6,11),rng.randrange(6,11);ring(t,i,a,b,c,d)
    for _ in range(15):owner[rng.randrange(12)][rng.randrange(12)]=rng.randrange(4)
    baseline=capture(owner,t,[1,2,3])
    for order in permutations([1,2,3]):assert capture(owner,t,order)==baseline;capture_checks+=1
report={'scope':'independent reference only; Unity and C# not executed','collision_permutations':checks,'capture_permutations':capture_checks,'explicit_scenarios':4,'passed':True}
Path(__file__).with_name('simultaneous_report.json').write_text(json.dumps(report,indent=2)+'\n')
print(report)
