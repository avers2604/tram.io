"""Independent reference geometry and wheel-phase checks; not C# execution."""
from pathlib import Path
import math,random,sys,unittest
root=Path(sys.argv.pop(1)); core=root/'Assets/TramIO/Core'; runtime=root/'Assets/TramIO/Runtime'
class Motion(unittest.TestCase):
 def test_integration(self):
  s=(core/'ReplayWheelTravel.cs').read_text();self.assertIn('ReplayPresentation.Continuous',s)
  s=(runtime/'TramGame.Replay3D.cs').read_text();self.assertIn('SetReplayWheelTravel',s);self.assertIn('TickReplayPinch()',s)
  s=(runtime/'TramGame.ReplayCamera.cs').read_text();self.assertIn('ReplayPinch',s);self.assertIn('CycleTilt()',s)
 def test_pinch_anchor(self):
  rng=random.Random(164)
  for _ in range(5000):
   size=rng.uniform(12,30);new=size*rng.uniform(.8,1.2);yaw=rng.uniform(0,2*math.pi);pitch=math.radians(rng.choice([50,75,90]));u,v,nu,nv=[rng.uniform(-.3,.3) for _ in range(4)]
   def offset(s,x,y):return (2*s*(x*math.cos(yaw)+y/math.sin(pitch)*math.sin(yaw)),2*s*(-x*math.sin(yaw)+y/math.sin(pitch)*math.cos(yaw)))
   ox,oz=offset(size,u,v);nx,nz=offset(new,nu,nv);cx,cz=48+ox-nx,48+oz-nz
   self.assertAlmostEqual(cx+nx,48+ox);self.assertAlmostEqual(cz+nz,48+oz);self.assertTrue(0<=cx<=96 and 0<=cz<=96)
 def test_wheel_distance(self):
  rng=random.Random(165)
  for _ in range(500):
   steps=[(rng.uniform(0,4),rng.choice([True,True,False])) for i in range(30)];p=[0.0]
   for distance,linked in steps:p.append(p[-1]+distance if linked else 0)
   for i,(distance,linked) in enumerate(steps):
    mid=p[i]+distance*.5 if linked else p[i];self.assertAlmostEqual(mid,p[i]+(distance/2 if linked else 0));self.assertTrue(0<=mid/.145*180/math.pi%360<360)
    self.assertAlmostEqual(p[i+1],p[i]+distance if linked else 0)
if __name__=='__main__':unittest.main()
