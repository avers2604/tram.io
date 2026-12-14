"""Independent geometry and interpolation checks; not execution of C# or Unity."""
from pathlib import Path
import math,random,sys,unittest
root=Path(sys.argv.pop(1));core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime'
def kind(c):return -1 if c==255 else (6+(c>>3&7) if c>>3&7 else c&7)
def runs(cells,w,h):
 for y in range(h):
  x=0
  while x<w:
   k=kind(cells[y*w+x]);end=x+1
   while end<w and kind(cells[y*w+end])==k:end+=1
   if k>=0:yield x,end,y,k
   x=end
def height(k):return -.28 if k<0 else 0 if k==0 else .19 if k<=6 else .26
def walls(cells,w,h):
 def at(x,y):return kind(cells[y*w+x]) if 0<=x<w and 0<=y<h else -1
 for y in range(h):
  for x in range(w):
   k=at(x,y)
   if k<0:continue
   for dx,dy in [(-1,0),(1,0),(0,-1),(0,1)]:
    n=at(x+dx,y+dy)
    if height(k)>height(n):yield k,n,tuple(sorted(((x,y),(x+dx,y+dy))))
def linked(a,b,dt):return a[2] and b[2] and 0<dt<=.5 and math.hypot(b[0]-a[0],b[1]-a[1])<=20*dt+.01
def sample(a,b,dt,t):
 if not linked(a,b,dt):return a[:2]
 t=max(0,min(1,t/dt));return tuple(x+(y-x)*t for x,y in zip(a[:2],b[:2]))
class Replay3D(unittest.TestCase):
 def test_integration(self):
  s=(runtime/'TramGame.Replay3D.cs').read_text();c=(core/'ReplayPresentation.cs').read_text()
  for token in ['ReplayPresentation.Visit','ReplayPresentation.Pose','RenderTexture','TramVisual','DisposeReplay3D']:
   self.assertIn(token,s)
  for token in ['ReplayPresentation','Continuous','MotionHistory']:
   self.assertIn(token,c)
  self.assertIn('DisposeReplay3D();',(runtime/'TramGame.Replay.cs').read_text())
  self.assertIn('UpdateReplay3D()',(runtime/'TramGame.CanvasExtras.cs').read_text())
 def test_geometry(self):
  rng=random.Random(160);valid=[255]+[o|(t<<3) for o in range(7) for t in range(7)]
  for w,h in [(96,96)]+[(rng.randrange(1,20),rng.randrange(1,20)) for _ in range(500)]:
   cells=[rng.choice(valid) for _ in range(w*h)];out=[-1]*(w*h)
   for x,end,y,k in runs(cells,w,h):
    for i in range(x,end):self.assertEqual(out[y*w+i],-1);out[y*w+i]=k
   self.assertEqual(out,list(map(kind,cells)))
   edges=list(walls(cells,w,h));self.assertEqual(len(edges),len({e[2] for e in edges}));self.assertTrue(all(height(k)>height(n) for k,n,_ in edges))
   def at(x,y):return kind(cells[y*w+x]) if 0<=x<w and 0<=y<h else -1
   expected=sum(height(at(x,y))!=height(at(x+1,y)) for y in range(h) for x in range(-1,w))+sum(height(at(x,y))!=height(at(x,y+1)) for y in range(-1,h) for x in range(w))
   self.assertEqual(len(edges),expected)
 def test_motion(self):
  rng=random.Random(161)
  for _ in range(2000):
   a=(rng.uniform(10,80),rng.uniform(10,80),True);b=(a[0]+rng.uniform(-2,2),a[1]+rng.uniform(-2,2),True)
   self.assertEqual(sample(a,b,.25,0),a[:2]);self.assertEqual(sample(a,b,.25,.25),b[:2]);p=sample(a,b,.25,.125)
   for i in range(2):self.assertAlmostEqual(p[i],(a[i]+b[i])/2)
  for b,dt in [((80,80,True),.25),((2,2,False),.25),((2,2,True),2),((2,2,True),0)]:self.assertEqual(sample((1,1,True),b,dt,.125),(1,1))
if __name__=='__main__':unittest.main()
