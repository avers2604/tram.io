"""Independent adaptive-quality model and source checks, not Unity execution."""
from pathlib import Path
import sys,unittest
root=Path(sys.argv.pop(1));core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime'
class Model:
 def __init__(self):self.tier=0;self.reset()
 def reset(self):self.elapsed=0;self.frames=0;self.bad=0;self.good=0;self.cooldown=2
 def sample(self,dt):
  if not 0<dt<=.5:self.reset();return
  if self.cooldown>0:self.cooldown-=dt;return
  self.elapsed+=dt;self.frames+=1
  if self.elapsed<2:return
  fps=self.frames/self.elapsed;self.elapsed=0;self.frames=0
  self.bad=self.bad+1 if fps<48 else 0;self.good=self.good+1 if fps>=58 else 0
  next_tier=min(2,self.tier+1) if self.bad>=2 else max(0,self.tier-1) if self.good>=8 else self.tier
  if next_tier!=self.tier:self.tier=next_tier;self.reset();self.cooldown=8
 def run(self,fps,seconds):
  for _ in range(round(fps*seconds)):self.sample(1/fps)
class Quality(unittest.TestCase):
 def test_source(self):
  c=(core/'AdaptiveQuality.cs').read_text();r=(runtime/'TramGame.Quality.cs').read_text()
  for token in ['fps<48','fps>=58','bad>=2','good>=8','cooldown=8','elapsed<2']:self.assertIn(token,c)
  for token in ['renderScale','LightShadows.Hard','LightShadows.None','PlayerPrefs','session.IsRunning','Time.unscaledDeltaTime']:self.assertIn(token,r)
  self.assertIn('TickQuality();',(runtime/'TramGame.cs').read_text())
  self.assertIn('RestoreQuality();',(runtime/'TramGame.UI.cs').read_text())
 def test_sustained_load_and_recovery(self):
  m=Model();m.run(30,8);self.assertEqual(m.tier,1);m.run(30,15);self.assertEqual(m.tier,2);m.run(60,12);self.assertEqual(m.tier,2);m.run(60,40);self.assertEqual(m.tier,0)
 def test_neutral_band(self):
  m=Model();m.tier=1;m.run(52,180);self.assertEqual(m.tier,1)
 def test_stall_and_pause_reset(self):
  m=Model();m.run(30,3);m.sample(4);m.run(60,10);self.assertEqual(m.tier,0);m.tier=1;m.reset();m.run(30,1);self.assertEqual(m.tier,1)
 def test_no_reaction_to_short_dip(self):
  m=Model();m.run(60,3);m.run(30,1);m.run(60,20);self.assertEqual(m.tier,0)
if __name__=='__main__':unittest.main()
