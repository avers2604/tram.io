"""Independent Python model of safe spawn rules. Does not execute C# or Unity."""
import random
from pathlib import Path
import json
N=24
r=random.Random(104)
def safe(inside,owner,trail,x,y):
    return all(0<=a<N and 0<=b<N and inside[b][a] and owner[b][a]==trail[b][a]==0 for b in range(y-4,y+5) for a in range(x-4,x+5))
def search(inside,owner,trail,start,live):
    for k in range(N*N):
        i=(start+k)%(N*N);x,y=i%N,i//N
        if all((x-a)**2+(y-b)**2>=100 for a,b in live) and safe(inside,owner,trail,x,y):return x,y
    return None
count=0
for _ in range(120):
    inside=[[True]*N for _ in range(N)];owner=[[0]*N for _ in range(N)];trail=[[0]*N for _ in range(N)]
    for _ in range(r.randrange(0,100)):
        x,y=r.randrange(N),r.randrange(N);r.choice((owner,trail))[y][x]=1
    live=[(r.randrange(N),r.randrange(N)) for _ in range(r.randrange(0,3))]
    result=search(inside,owner,trail,r.randrange(N*N),live)
    expected=[]
    for y in range(4,N-4):
        for x in range(4,N-4):
            patch=[(a,b) for a in range(x-4,x+5) for b in range(y-4,y+5)]
            if not any(owner[b][a] or trail[b][a] for a,b in patch) and all((x-a)**2+(y-b)**2>=100 for a,b in live):expected.append((x,y))
    assert (result is None)==(not expected)
    if result is not None:assert result in expected
    count+=1
report={'cases':count,'method':'independent Python model; no C# execution'}
Path(__file__).with_name('respawn_report.json').write_text(json.dumps(report,indent=2)+'\n');print(report)
