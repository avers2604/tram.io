"""Independent regression checks, not C# or Unity execution."""
from pathlib import Path
import random,sys,unittest
root=Path(sys.argv.pop(1)); core=root/'Assets/TramIO/Core'; runtime=root/'Assets/TramIO/Runtime'
class TopDown(unittest.TestCase):
 def test_source(self):
  s=(core/'ReplayCameraView.cs').read_text();self.assertIn('Pitch=90',s);self.assertNotIn('CycleTilt',s);self.assertNotIn('Yaw',s)
  for name in ['TramGame.UI.cs','TramGame.Replay3D.cs','TramGame.ReplayCamera.cs','TramGame.AtlasRelief.cs']:
   t=(runtime/name).read_text();self.assertIn('Quaternion.Euler(90,0,0)',t,name)
  self.assertIn('new Vector3(p.x,32,p.y)',(runtime/'TramGame.cs').read_text())
  self.assertNotIn('"Tilt"',(runtime/'TramGame.ReplayCamera.cs').read_text())
  self.assertNotIn('"Rotate"',(runtime/'TramGame.ReplayCamera.cs').read_text())
  self.assertIn('ReplayPresentation.SameSurface',(runtime/'TramGame.Replay3D.cs').read_text())
  self.assertIn('if(a==0&&b==0&&c==0&&d==0)continue;',(runtime/'TerritoryRenderer.cs').read_text())
 def test_pan_pinch(self):
  rng=random.Random(170)
  for _ in range(5000):
   size=rng.uniform(12,30);new=size*rng.uniform(.8,1.2);u,v,nu,nv=[rng.uniform(-.3,.3) for _ in range(4)]
   x,z=48+2*size*u-2*new*nu,48+2*size*v-2*new*nv
   self.assertAlmostEqual(x+2*new*nu,48+2*size*u);self.assertAlmostEqual(z+2*new*nv,48+2*size*v);self.assertTrue(0<=x<=96 and 0<=z<=96)
 def test_surface_reuse(self):
  rng=random.Random(171)
  def kind(c):return -1 if c==255 else 6+(c>>3&7) if c>>3&7 else c&7
  for _ in range(1000):
   a=bytes(rng.choice([255]+[o|(t<<3) for o in range(7) for t in range(7)]) for _ in range(96));b=bytearray(a);i=rng.randrange(len(a));b[i]=rng.choice([0,1,8,255]);self.assertEqual(all(x==y or kind(x)==kind(y) for x,y in zip(a,b)),list(map(kind,a))==list(map(kind,b)))
  self.assertEqual(kind(8),kind(9));self.assertNotEqual(kind(8),kind(16));self.assertNotEqual(kind(0),kind(255))
 def test_empty_tiles(self):
  import itertools
  for a,b,c,d in itertools.product(range(7),repeat=4):
   old=[(i,(a==i)+2*(b==i)+4*(c==i)+8*(d==i)) for i in range(1,7)];old=[p for p in old if p[1]]
   optimized=[]
   if a or b or c or d:
    for i in range(1,7):
     mask=(a==i)+2*(b==i)+4*(c==i)+8*(d==i)
     if mask:optimized.append((i,mask))
   self.assertEqual(old,optimized)
if __name__=='__main__':unittest.main()
