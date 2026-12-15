"""Independent checks of layout and animation contracts; not Unity execution."""
from pathlib import Path
import random,sys,unittest
root=Path(sys.argv.pop(1))
class GarageChecks(unittest.TestCase):
 def test_source(self):
  source=(root/'Assets/TramIO/Core/GarageLayout.cs').read_text()
  for token in ['Header=new HudLayout.Box(20,12,w-40,72)','Fleet=new HudLayout.Box(20,h-278,w-40,108)','Arena=new HudLayout.Box(20,h-162,w-40,64)','Start=new HudLayout.Box(20,h-82,w-40,60)','Duration=.32','FadeDuration=.18']:
   self.assertIn(token,source)
 def test_layout(self):
  rng=random.Random(156)
  for _ in range(5000):
   pw,ph=rng.randint(300,2560),rng.randint(300,3200);scale=min(pw/430,ph/780);w,h=pw/scale,ph/scale
   boxes=[(20,12,w-40,72),(20,90,w-40,52),(20,150,w-40,40),(20,198,w-40,40),(20,h-278,w-40,108),(20,h-162,w-40,64),(20,h-82,w-40,60)]
   for x,y,a,b in boxes:self.assertTrue(x>=0 and y>=0 and a>0 and b>0 and x+a<=w+1e-8 and y+b<=h+1e-8)
   for a,b in zip(boxes,boxes[1:]):self.assertLessEqual(a[1]+a[3],b[1])
   self.assertGreaterEqual(boxes[4][1]-238,264-1e-8)
  print('Independent layouts: 5000')
 def test_motion(self):
  def ease(t):t=max(0,min(1,t));return t*t*(3-2*t)
  for duration,low in [(.32,.82),(.18,0)]:
   values=[low+(1-low)*ease(i*duration/1000/duration) for i in range(1001)]
   self.assertAlmostEqual(values[0],low);self.assertAlmostEqual(values[-1],1)
   self.assertTrue(all(a<=b for a,b in zip(values,values[1:])))
  print('Animation samples: 2002')
if __name__=='__main__':unittest.main()
