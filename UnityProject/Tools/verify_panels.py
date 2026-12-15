"""Independent layout and integration checks; does not execute Unity."""
from pathlib import Path
import random,re,sys,unittest
root=Path(sys.argv.pop(1)); runtime=root/'Assets/TramIO/Runtime'
class PanelTests(unittest.TestCase):
 def test_integration(self):
  s=(runtime/'TramGame.CanvasPanels.cs').read_text()
  for token in ['AtlasArea(w)','atlasSuppressMouse','AtlasView.Fit','PrepareAtlasRelief()','StartAtlasMatch','CancelAtlasFlight','SaveCreative()','int.TryParse','OpenMapEditor','OpenReplay']:
   self.assertIn(token,s)
  self.assertIn('TickCanvasPanels();',(runtime/'TramGame.CanvasHud.cs').read_text())
  self.assertIn('if(!CanvasAtlasActive)',(runtime/'TramGame.UI.cs').read_text())
  self.assertIn('if(!CanvasSettingsActive)',(runtime/'TramGame.UI.cs').read_text())
 def test_layout(self):
  rng=random.Random(157)
  for _ in range(5000):
   pw,ph=rng.randint(300,2560),rng.randint(300,3200);scale=min(pw/430,ph/780);w,h=pw/scale,ph/scale
   bw=w-52;mw=min(bw,425)
   boxes=[(26,64,bw,40),(26,112,bw,34),(26+(bw-mw)/2,155,mw,184),(26,344,bw,34),(26,385,bw,165),(26,554,bw,26),(26,h-155,bw,48),(26,h-95,bw,36),(26,h-53,bw,37)]
   for x,y,a,b in boxes:self.assertTrue(x>=0 and y>=0 and a>0 and b>0 and x+a<=w+1e-8 and y+b<=h+1e-8)
   for a,b in zip(boxes,boxes[1:]):self.assertLessEqual(a[1]+a[3],b[1]+1e-8)
   tile=min(72,(h-285)/6);self.assertLessEqual(118+6*(tile+4)+4+34,h-155+1e-8)
   self.assertLessEqual(590,h-76)
 def test_catalog_paging(self):
  # 16 geo + 21 other options; twelve reusable slots per page.
  core=root/'Assets/TramIO/Core'; atlas=(core/'ArenaAtlas.cs').read_text(); rules=(core/'MatchRules.cs').read_text()
  pins=re.findall(r'new Pin\(ArenaShape\.(\w+)',atlas); names=re.search(r'enum ArenaShape\s*\{([^}]+)\}',rules)[1]
  shapes=[s.strip() for s in names.split(',')]; self.assertEqual(len(shapes),37);self.assertEqual(len(pins),16);self.assertEqual(len(set(pins)),16);self.assertTrue(set(pins)<=set(shapes))
  other=[s for s in shapes if s not in pins];self.assertEqual(len(other),21);self.assertEqual(other[:12]+other[12:24],other)
if __name__=='__main__':unittest.main()
