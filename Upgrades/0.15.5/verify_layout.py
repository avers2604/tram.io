"""Independent layout regression; also check production source has the expected formulas."""
from pathlib import Path
import random, re, sys, unittest
ROOT=Path(sys.argv.pop(1))
class HudChecks(unittest.TestCase):
 def test_layout_contract(self):
  source=(ROOT/'Assets/TramIO/Core/HudLayout.cs').read_text()
  for token in ['TopReserved=178','BottomReserved=164','Top=new Box(12,12,w-24,58)','Map=new Box(12,h-132,120,120)','Timer=new Box(w-114,h-156,102,40)']:
   self.assertIn(token,source)
 def test_screen_variations(self):
  rng=random.Random(155); count=0
  def intersects(a,b):
   x,y,w,h=a;u,v,s,t=b;return x<u+s and u<x+w and y<v+t and v<y+h
  for _ in range(5000):
   pw,ph=rng.randint(300,2560),rng.randint(300,3200);scale=min(pw/430,ph/780);w,h=pw/scale,ph/scale
   r={'top':(12,12,w-24,58),'kills':(12,78,112,42),'leaders':(w-202,78,190,96),'combo':(12,128,112,34),'map':(12,h-132,120,120),'action':(145,h-53,w-157,39),'boost':(145,h-111,w-157,42),'timer':(w-114,h-156,102,40),'dialog':((w-340)/2,h/2-160,340,320)}
   for x,y,a,b in r.values():self.assertTrue(x>=0 and y>=0 and a>0 and b>0 and x+a<=w+1e-8 and y+b<=h+1e-8)
   for a,b in [('top','kills'),('kills','leaders'),('map','action'),('map','boost'),('action','boost'),('boost','timer'),('map','timer'),('leaders','timer'),('combo','leaders')]:self.assertFalse(intersects(r[a],r[b]))
   count+=1
  print('Independent layouts:',count)
if __name__=='__main__':unittest.main()
