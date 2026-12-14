"""Independent frame-window reference and source checks, not C# execution."""
from pathlib import Path
import math,random,sys,unittest
root=Path(sys.argv.pop(1));core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime'
class Window:
 def __init__(self):self.reset()
 def reset(self):self.total=0;self.peak=0;self.count=0;self.slow=0
 def sample(self,dt):
  if not 0<dt<=10:self.reset();return None
  self.total+=dt;self.count+=1;self.peak=max(self.peak,dt);self.slow+=dt>1/30
  if self.total<1:return None
  result=(self.count/self.total,1000*self.total/self.count,1000*self.peak,self.slow);self.reset();return result
class Diagnostics(unittest.TestCase):
 def test_source(self):
  c=(core/'FrameDiagnostics.cs').read_text();r=(runtime/'TramGame.Diagnostics.cs').read_text()
  for token in ['dt<=10','elapsed<1','1d/30','1000']:self.assertIn(token,c)
  for token in ['getCurrentThermalStatus','Profiler.GetTotalAllocatedMemoryLong','GC.GetTotalMemory(false)','GC.CollectionCount(0)','tram.diagnostics','Time.unscaledDeltaTime']:self.assertIn(token,r)
  self.assertIn('TickDiagnostics();',(runtime/'TramGame.cs').read_text())
  self.assertIn('ResetDiagnostics();',(runtime/'TramGame.Energy.cs').read_text())
  self.assertIn('ToggleDiagnostics',(runtime/'TramGame.CanvasPanels.cs').read_text())
 def test_constant_rates(self):
  for fps in [20,30,60,90,120]:
   w=Window();results=[r for _ in range(3*fps) if (r:=w.sample(1/fps)) is not None];self.assertTrue(results)
   for r in results:self.assertAlmostEqual(r[0],fps);self.assertAlmostEqual(r[1],1000/fps);self.assertAlmostEqual(r[2],1000/fps);self.assertEqual(r[3]>0,fps<30)
 def test_mixed_intervals(self):
  rng=random.Random(175)
  for _ in range(1000):
   w=Window();samples=[];result=None
   while result is None:
    dt=rng.uniform(.005,.09);samples.append(dt);result=w.sample(dt)
   self.assertAlmostEqual(result[0],len(samples)/sum(samples));self.assertAlmostEqual(result[2],max(samples)*1000);self.assertEqual(result[3],sum(x>1/30 for x in samples))
 def test_reset_and_stall(self):
  w=Window();self.assertIsNone(w.sample(.7));self.assertIsNone(w.sample(float('nan')));self.assertIsNone(w.sample(.4));self.assertIsNone(w.sample(11));r=w.sample(1.5);self.assertAlmostEqual(r[0],1/1.5);self.assertEqual(r[2],1500);self.assertEqual(r[3],1)
if __name__=='__main__':unittest.main()
