"""Independent Python model for custom arena acceptance and TA1 format, not a Unity/C# test."""
from pathlib import Path
import base64, json, hashlib
import numpy as np
from scipy import ndimage as ndi
N=96

def encode(mask):
    return 'TA1:'+base64.b64encode(np.packbits(mask.ravel(),bitorder='little')).decode('ascii')

def decode(code):
    if len(code)!=1540 or not code.startswith('TA1:'): return None
    try: raw=base64.b64decode(code[4:],validate=True)
    except ValueError: return None
    if len(raw)!=1152:return None
    return np.unpackbits(np.frombuffer(raw,np.uint8),bitorder='little').reshape(N,N).astype(bool)

def validate(mask):
    if mask.shape!=(N,N):return 'InvalidSize'
    if mask.sum()<1500:return 'TooSmall'
    if ndi.label(mask)[1]!=1:return 'Disconnected'
    candidates=np.argwhere(ndi.binary_erosion(mask,np.ones((9,9),bool)))
    chosen=[]
    for _ in range(6):
        if not len(candidates):return 'NoStarts'
        scores=-np.sum((candidates-47.5)**2,axis=1) if not chosen else np.min([np.sum((candidates-p)**2,axis=1) for p in chosen],axis=0)
        p=candidates[np.argmax(scores)];chosen.append(p)
        candidates=candidates[np.max(abs(candidates-p),axis=1)>=10]
    return 'None'

def fit(mask):
    ys,xs=np.where(mask); result=np.zeros((N,N),bool)
    if not len(xs):return result
    src=mask[ys.min():ys.max()+1,xs.min():xs.max()+1];h,w=src.shape
    scale=88/max(h,w);tw=max(1,round(w*scale));th=max(1,round(h*scale))
    xx=np.minimum(w-1,((np.arange(tw)+.5)*w/tw).astype(int));yy=np.minimum(h-1,((np.arange(th)+.5)*h/th).astype(int))
    bottom=(N-th)//2;left=(N-tw)//2;result[bottom:bottom+th,left:left+tw]=src[np.ix_(yy,xx)];return result

square=np.zeros((N,N),bool);square[8:88,8:88]=True
island=square.copy();island[0,0]=True
comb=np.broadcast_to(np.arange(N)%8<7,(N,N)).copy();comb[0,:]=True
hole=square.copy();hole[40:56,40:56]=False
fixtures={'square':(square,'None'),'empty':(np.zeros_like(square),'TooSmall'),'island':(island,'Disconnected'),'comb':(comb,'NoStarts'),'hole':(hole,'None')}
report={}
for name,(mask,expected) in fixtures.items():
    assert validate(mask)==expected,name
    code=encode(mask);assert len(code)==1540 and np.array_equal(decode(code),mask)
    report[name]={'result':expected,'cells':int(mask.sum()),'sha256':hashlib.sha256(base64.b64decode(code[4:])).hexdigest()}
for bad in ['','bad','TA1:AAAA','TA1:'+'!'*1536]:assert decode(bad) is None
src=np.zeros((40,80),bool);src[10:30,10:70]=True
fitted=fit(src);assert fitted[48,48] and fitted[48,5] and not fitted[5,48] and not fitted[48,0]
assert validate(fitted)=='None'
report['fit']={'cells':int(fitted.sum()),'result':'None'}
path=Path(__file__).with_name('custom_arena_report.json');path.write_text(json.dumps(report,indent=2)+'\n')
print('PASS: 5 validation fixtures, 5 code roundtrips, 4 malformed codes, aspect-preserving fit (independent model).')
