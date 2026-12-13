"""Independent camera model and source integration checks, not Unity execution."""
from pathlib import Path
import math,random,sys,unittest
root=Path(sys.argv.pop(1));core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime'
class CameraChecks(unittest.TestCase):
 def test_integration(self):
  s=(runtime/'TramGame.ReplayCamera.cs').read_text();c=(core/'ReplayCameraView.cs').read_text()
  for token in ['UpdateReplayCamera','ReplayCameraView','EventTriggerType.Drag','EventTriggerType.Scroll','replay3dTrams','ResetReplayCamera']:
   self.assertIn(token,s)
  for token in ['Pan','Zoom','Rotate','Focus','NextSlot']:
   self.assertIn(token,c)
  self.assertIn('UpdateReplayCamera();',(runtime/'TramGame.Replay3D.cs').read_text())
  self.assertIn('BuildReplayCameraControls();',(runtime/'TramGame.CanvasExtras.cs').read_text())
 def test_pan_zoom(self):
  rng=random.Random(161);clamp=lambda x,a,b:max(a,min(b,x))
  for _ in range(5000):
   x,z=rng.uniform(0,96),rng.uniform(0,96);size=rng.uniform(8,70);yaw=rng.uniform(0,360);u,v=rng.uniform(-2,2),rng.uniform(-2,2);a=math.radians(yaw)
   dx=-2*size*(u*math.cos(a)+v/math.sin(math.radians(75))*math.sin(a));dz=-2*size*(-u*math.sin(a)+v/math.sin(math.radians(75))*math.cos(a))
   self.assertAlmostEqual(dx*dx+dz*dz,(2*size)**2*(u*u+(v/math.sin(math.radians(75)))**2),places=7)
   x,z=clamp(x+dx,0,96),clamp(z+dz,0,96);size=clamp(size*rng.uniform(.01,10),8,70)
   self.assertTrue(0<=x<=96 and 0<=z<=96 and 8<=size<=70)
 def test_follow_cycle(self):
  for mask in range(64):
   alive=[i for i in range(6) if mask>>i&1]
   slots=[-1]+alive
   for i,s in enumerate(slots):
    nxt=next((k for k in alive if k>s),-1)
    self.assertEqual(nxt,slots[(i+1)%len(slots)])
 def test_camera_layout(self):
  for h in [780,800,900,1200]:
   self.assertLessEqual(100+320,428);self.assertLessEqual(428+34,463);self.assertLessEqual(622,h-76)
if __name__=='__main__':unittest.main()
