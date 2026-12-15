"""Independent reference checks of the TMR1 format; does not execute C#."""
from collections import deque
from bisect import bisect_right
import struct, json, pathlib
N=96; CELLS=N*N; CAP=1201; HEADER=36; FRAME=4+CELLS+54
valid=[o|(t<<3) for o in range(7) for t in range(7)]+[255]
for c in valid[:-1]:
 assert (c&7)|(((c>>3)&7)<<3)==c
assert len(set(valid))==50
frames=deque(maxlen=CAP)
for i in range(2000): frames.append(i*.25)
assert len(frames)==CAP and frames[-1]-frames[0]==300
for t in [0,frames[0],frames[0]+.1,frames[0]+.25,frames[-1],1e6]:
 i=max(0,bisect_right(frames,t)-1)
 assert 0<=i<len(frames) and (i==0 or frames[i]<=t) and (i==len(frames)-1 or frames[i+1]>t)
colors=[0xFF000000+i for i in range(7)]
header=struct.pack('<II7I',0x31524D54,2,*colors)
assert len(header)==HEADER and header[:4]==b'TMR1'
cellbytes=bytes(valid[i%len(valid)] for i in range(CELLS))
points=b''.join(struct.pack('<ffB',i+.5,i+.5,1) for i in range(6))
blob=header+b''.join(struct.pack('<f',t)+cellbytes+points for t in [0.,.25])
assert len(blob)==HEADER+2*FRAME
assert blob[HEADER+4:HEADER+4+CELLS]==cellbytes
assert struct.unpack_from('<ffB',blob,HEADER+4+CELLS)==(.5,.5,1)
report={'valid_cell_values':len(valid),'capacity':CAP,'recorded_seconds_nominal':300,'max_bytes':HEADER+CAP*FRAME,'method':'independent Python reference only; Unity and C# tests not executed'}
pathlib.Path(__file__).with_name('replay_model_report.json').write_text(json.dumps(report,indent=2)+'\n')
print(report)
