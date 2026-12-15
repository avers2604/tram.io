"""Independent numerical check, not execution of C# or Unity."""
import numpy as np
from scipy import ndimage as ndi
from pathlib import Path
import json
N=96
x,y=np.meshgrid((np.arange(N)+.5-48)/48,(np.arange(N)+.5-48)/48)
a=np.arctan2(y,x);r2=x*x+y*y

def h(v):
    v &= 0xffffffff;v ^= v>>16;v=v*0x7feb352d&0xffffffff;v ^= v>>15;v=v*0x846ca68b&0xffffffff;return v^(v>>16)
def mask(seed):
    u=lambda salt:h(seed+salt)/4294967295
    limit=.73+(.08+.07*u(11))*np.cos((2+int(u(23)*3.999))*a+2*np.pi*u(31))+(.05+.05*u(41))*np.cos((5+int(u(53)*3.999))*a+2*np.pi*u(61))
    return r2<=limit*limit
seeds=list(range(512))+[2147483647,12345,987654321]
areas=[]
for seed in seeds:
    m=mask(seed);assert ndi.label(m)[1]==1,seed;assert np.array_equal(ndi.binary_fill_holes(m),m),seed
    candidates=np.argwhere(ndi.binary_erosion(m,np.ones((9,9),bool))); chosen=[]
    for i in range(6):
        assert len(candidates),seed
        scores=-np.sum((candidates-47.5)**2,axis=1) if i==0 else np.min([np.sum((candidates-p)**2,axis=1) for p in chosen],axis=0)
        p=candidates[np.argmax(scores)];chosen.append(p);yy,xx=p;assert m[yy-3:yy+4,xx-3:xx+4].all();candidates=candidates[np.max(abs(candidates-p),axis=1)>=10]
    areas.append(int(m.sum()))
assert np.array_equal(mask(42),mask(42));assert not np.array_equal(mask(42),mask(43))
report={'seeds_checked':len(seeds),'min_cells':min(areas),'max_cells':max(areas),'method':'independent Python model; no Unity execution'}
Path(__file__).with_name('generated_report.json').write_text(json.dumps(report,indent=2)+'\n');print(report)
