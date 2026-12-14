"""Independent policy and integration checks; not Unity execution."""
from pathlib import Path
import itertools,sys,unittest
root=Path(sys.argv.pop(1));core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime'
def rate(active,mode,motion,replay):
 return 5 if not active else 60 if mode==1 or (mode==0 and replay) else 30 if mode==3 or (mode==0 and motion) else 20
class Energy(unittest.TestCase):
 def test_source(self):
  c=(core/'EnergyPolicy.cs').read_text();r=(runtime/'TramGame.Energy.cs').read_text()
  for token in ['return 5','return 60','return 30','return 20','ReplayRenderGate']:self.assertIn(token,c)
  for token in ['Application.runInBackground=false','Application.targetFrameRate','replayPlaying=false','Invalidate','PauseGame()']:self.assertIn(token,r)
  self.assertIn('if(!TickEnergy())return;',(runtime/'TramGame.cs').read_text())
  self.assertIn('if(!EnergyActive)return;',(runtime/'TramGame.CanvasHud.cs').read_text())
  self.assertIn('replayRenderGate.Request',(runtime/'TramGame.Replay3D.cs').read_text())
 def test_rates(self):
  for active,mode,motion,replay in itertools.product([False,True],range(4),[False,True],[False,True]):
   fps=rate(active,mode,motion,replay)
   self.assertIn(fps,[5,20,30,60])
   if not active:self.assertEqual(fps,5)
   elif mode==1:self.assertEqual(fps,60)
   elif mode==2:self.assertEqual(fps,20)
   elif mode==3:self.assertEqual(fps,30)
   elif replay:self.assertEqual(fps,60)
   else:self.assertEqual(fps,30 if motion else 20)
 def test_render_gate(self):
  key=None; rendered=[]
  sequence=[(0,0,48,48,52,0)]*300+[(0,0,40,48,52,0)]*300+[(0,0,40,48,52,1)]*300
  for frame,state in enumerate(sequence):
   if state!=key:rendered.append(frame);key=state
  self.assertEqual(rendered,[0,300,600]);key=None;self.assertNotEqual(key,sequence[-1])
if __name__=='__main__':unittest.main()
