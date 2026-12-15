"""Independent ring-buffer reference and integration checks, not C# execution."""
from pathlib import Path
from collections import deque
import random,sys,unittest
root=Path(sys.argv.pop(1));core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime'
class Ring:
 def __init__(self,n):self.slots=[None]*n;self.start=self.count=self.alloc=0
 def capture(self,t,cells,riders):
  n=len(self.slots);last=(self.start+self.count-1)%n
  if self.count and t<self.slots[last][0]:raise ValueError('reversal')
  same=self.count and t==self.slots[last][0];i=last if same else (self.start+self.count)%n
  if self.slots[i] is None:self.slots[i]=[0,bytearray(len(cells)),[0]*len(riders)];self.alloc+=1
  s=self.slots[i];s[0]=t;s[1][:]=cells;s[2][:]=riders
  if not same:
   if self.count==n:self.start=(self.start+1)%n
   else:self.count+=1
 def frames(self):return [(s[0],bytes(s[1]),tuple(s[2])) for s in (self.slots[(self.start+i)%len(self.slots)] for i in range(self.count))]
class Memory(unittest.TestCase):
 def test_source(self):
  c=(core/'ReplayRecorder.cs').read_text();r=(runtime/'TramGame.Replay.cs').read_text()
  for token in ['ReplayFrame.FillCells','Array.Copy','Finish()','finished','ReplayBuffer.Capacity']:self.assertIn(token,c)
  self.assertIn('recording.Capture(simulationTime,board,replayCapturePoints)',r);self.assertIn('recording.Finish()',r)
  self.assertIn('replayVertices.TrimExcess()', (runtime/'TramGame.Replay3D.cs').read_text())
 def test_ring_differential(self):
  rng=random.Random(174);total=0
  for capacity in [1,2,3,7,32,1201]:
   q=deque(maxlen=capacity);ring=Ring(capacity);t=0
   for i in range(3000):
    t+=rng.choice([0,.25,.5]);cells=rng.randbytes(64);riders=tuple(rng.randrange(96) for _ in range(6));f=(t,cells,riders)
    if q and t==q[-1][0]:q[-1]=f
    else:q.append(f)
    ring.capture(t,cells,riders);total+=1
    if i%31==0:self.assertEqual(ring.frames(),list(q))
   self.assertEqual(ring.frames(),list(q));self.assertLessEqual(ring.alloc,capacity)
  print('Ring captures checked:',total)
 def test_full_buffer_reuses_arrays(self):
  r=Ring(1201);cells=bytes(9216);riders=(1,2,3,4,5,6)
  for i in range(1201):r.capture(i*.25,cells,riders)
  identities=[id(s[1]) for s in r.slots]
  for i in range(1201,6001):r.capture(i*.25,cells,riders)
  self.assertEqual(identities,[id(s[1]) for s in r.slots]);self.assertEqual(r.alloc,1201);self.assertEqual(r.frames()[0][0],1200)
  print('Cell arrays avoided after warmup:',6001-1201,'payload bytes:',(6001-1201)*9216)
if __name__=='__main__':unittest.main()
