"""Independent animation model and patch integration fixture; not Unity execution."""
from pathlib import Path
import random,sys,unittest
root=Path(sys.argv.pop(1));core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime'
class Meter:
 def __init__(self):self.current=self.start=self.target=self.age=0
 def tick(self,target,dt,snap=False):
  target=max(0,min(1,target))
  if snap:self.current=self.start=self.target=target;self.age=.16;return target
  if self.target!=target:self.start=self.current;self.target=target;self.age=0
  if 0<dt< float('inf'):self.age=min(.16,self.age+dt)
  t=self.age/.16;self.current=self.target if t>=1 else self.start+(self.target-self.start)*t*t*(3-2*t)
  return self.current
class Typography(unittest.TestCase):
 def test_source(self):
  s=(runtime/'TramGame.CanvasHud.cs').read_text();p=(runtime/'TramGame.Typography.cs').read_text();c=(core/'UiMeterMotion.cs').read_text()
  self.assertIn('hudFont=ChooseHudFont()',s);self.assertIn('TickHudMeter(watched.id,wasActive);',s);self.assertNotIn('hudProgress.fillAmount=Mathf.Clamp01(percent/100)',s)
  self.assertIn('font.HasCharacter',p);self.assertIn('LegacyRuntime.ttf',p);self.assertIn('TypographyGlyphs.Required',p);self.assertIn('Duration=.16f',c)
 def test_animation(self):
  rng=random.Random(183)
  for fps in [20,30,60,120]:
   for _ in range(500):
    a,b=rng.random(),rng.random();m=Meter();m.tick(a,0,True);last=a
    for _ in range(fps):
     now=m.tick(b,1/fps);self.assertTrue(min(a,b)-1e-12<=now<=max(a,b)+1e-12);self.assertTrue((now-last)*(b-a)>=-1e-12);last=now
    self.assertEqual(last,b)
 def test_retarget_and_snap(self):
  m=Meter();m.tick(.2,0,True);a=m.tick(.9,.06);self.assertEqual(m.tick(.1,0),a);self.assertLess(m.tick(.1,.04),a);self.assertEqual(m.tick(.75,0,True),.75);self.assertEqual(m.tick(0,1),0)
 def test_glyph_contract(self):
  s=(core/'UiMeterMotion.cs').read_text()
  for c in 'АЯаяЁё0123456789%×·‹›−—…№°Ⅱ✓○':self.assertIn(c,s)
if __name__=='__main__':unittest.main()
