"""Independent model of the count-cache invariant, not execution of C#."""
import contextlib, io, random, json
from collections import Counter
from pathlib import Path
import numpy as np
from scipy import ndimage as ndi
with contextlib.redirect_stdout(io.StringIO()):
    from verify_arenas import masks
rng=random.Random(920)
checks=0
for name,mask in masks.items():
    owner=np.zeros(mask.shape,dtype=int)
    trail=np.zeros_like(owner)
    counts=Counter({0:int(mask.sum())})
    cells=list(zip(*np.nonzero(mask)))
    def set_owner(y,x,who):
        old=int(owner[y,x])
        if old==who: return
        counts[old]-=1
        if counts[old]==0: del counts[old]
        owner[y,x]=who
        counts[who]+=1
    for _ in range(100):
        who=rng.randint(1,6); y,x=rng.choice(cells); op=rng.randrange(4)
        if op==0:
            for yy in range(max(0,y-3),min(96,y+4)):
                for xx in range(max(0,x-3),min(96,x+4)):
                    if mask[yy,xx]: set_owner(yy,xx,who);trail[yy,xx]=0
        elif op==1:
            for yy,xx in zip(*np.nonzero(owner==who)): set_owner(yy,xx,0)
            trail[trail==who]=0
        elif op==2:
            trail[y,x]=who
        else:
            for yy,xx in zip(*np.nonzero(trail==who)): set_owner(yy,xx,who);trail[yy,xx]=0
            free=mask&(owner!=who)
            reached=ndi.binary_propagation((mask&~ndi.binary_erosion(mask))&free,mask=free)
            for yy,xx in zip(*np.nonzero(free&~reached)): set_owner(yy,xx,who);trail[yy,xx]=0
        assert counts==Counter(map(int,owner[mask])), (name,op,counts)
        checks+=1
report={'independent_model_checks':checks,'arenas':len(masks),'seed':920,'unity_tests_executed':False}
Path(__file__).with_name('count_model_report.json').write_text(json.dumps(report,indent=2)+'\n')
print(report)
