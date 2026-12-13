"""Independent checks of embedded geographic masks and radial formula; not C# tests."""
from pathlib import Path
import base64,re,json,sys
import numpy as np
from scipy import ndimage as ndi
root=Path(sys.argv[1]) if len(sys.argv)>1 else Path(__file__).resolve().parents[1]
source=(root/'Assets/TramIO/Core/ExtraArenas.cs').read_text()
N=96
x,y=np.meshgrid((np.arange(N)+.5-48)/48,(np.arange(N)+.5-48)/48);a=np.arctan2(y,x);r2=x*x+y*y
masks={}
for data,key in re.findall(r'FromBase64String\("([A-Za-z0-9+/=]+)"\), // (\w+)',source):
 raw=base64.b64decode(data,validate=True);assert len(raw)==1152
 masks[key]=np.unpackbits(np.frombuffer(raw,dtype=np.uint8),bitorder='little').reshape(N,N).astype(bool)
for row,key in re.findall(r'\{([.0-9,]+)\}, // (\w+)',source):
 p,b,c,d,e,f,g=map(float,row.split(','));masks[key]=r2<=(p+b*np.cos(c*a+d)+e*np.cos(f*a+g))**2
assert len(masks)==12
def check(m):
 assert ndi.label(m)[1]==1 and np.array_equal(m,ndi.binary_fill_holes(m))
 candidates=np.argwhere(ndi.binary_erosion(m,np.ones((9,9),bool)));chosen=[]
 for i in range(6):
  assert len(candidates);score=-np.sum((candidates-47.5)**2,axis=1) if not chosen else np.min([np.sum((candidates-p)**2,axis=1) for p in chosen],axis=0);p=candidates[np.argmax(score)];chosen.append(p);candidates=candidates[np.max(abs(candidates-p),axis=1)>=10]
  yy,xx=p;assert m[yy-3:yy+4,xx-3:xx+4].all()
  owned=np.zeros_like(m);owned[yy-3:yy+4,xx-3:xx+4]=True;free=m&~owned;assert np.array_equal(ndi.binary_propagation((m&~ndi.binary_erosion(m))&free,mask=free),free)
 return int(m.sum())
def h(v):
 v&=0xffffffff;v^=v>>16;v=v*0x7feb352d&0xffffffff;v^=v>>15;v=v*0x846ca68b&0xffffffff;return v^(v>>16)
def wild(seed):
 u=lambda salt:h(seed+salt)/4294967295
 limit=.70+(.10+.06*u(101))*np.cos((1+int(u(103)*4.999))*a+2*np.pi*u(107))+(.04+.05*u(109))*np.cos((5+int(u(113)*3.999))*a+2*np.pi*u(127))+.03*np.cos(2*a+2*np.pi*u(131))
 return r2<=limit**2
report={k:check(m) for k,m in masks.items()}
seeds=list(range(512))+[12345,2147483647,987654321];areas=[check(wild(s)) for s in seeds]
assert np.array_equal(wild(42),wild(42)) and not np.array_equal(wild(42),wild(43))
print(json.dumps({'fixed':report,'wild_seeds':len(seeds),'wild_area_range':[min(areas),max(areas)]},ensure_ascii=False))
