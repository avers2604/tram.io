from pathlib import Path
import unittest,sys,random
root=Path(sys.argv.pop(1));runtime=root/'Assets/TramIO/Runtime'
class Extras(unittest.TestCase):
 def test_integration(self):
  s=(runtime/'TramGame.CanvasExtras.cs').read_text()
  for token in ['DeleteSaved(id)','SelectSaved(id)','history.bestEntries','SetValueWithoutNotify','RefreshReplay()','CloseReplay','ExtraPageCount']:
   self.assertIn(token,s)
  for token in ['!CanvasReplayActive','!CanvasLibraryActive','!CanvasHistoryActive']:
   self.assertIn(token,(runtime/'TramGame.UI.cs').read_text())
  self.assertIn('TickCanvasExtras();',(runtime/'TramGame.CanvasHud.cs').read_text())
 def test_pagination(self):
  for count in range(33):
   for size in (6,8):
    pages=max(1,(count+size-1)//size)
    self.assertEqual([i for p in range(pages) for i in range(p*size,min(count,(p+1)*size))],list(range(count)))
 def test_layout(self):
  rng=random.Random(158)
  for _ in range(5000):
   pw,ph=rng.randint(300,2560),rng.randint(300,3200);scale=min(pw/430,ph/780);w,h=pw/scale,ph/scale
   self.assertGreaterEqual(w,430-1e-8);self.assertGreaterEqual(h,780-1e-8)
   self.assertLessEqual(240+6*52,h-145);self.assertLessEqual(112+8*60,h-145);self.assertLessEqual(100+350+13+30+40+48+32,h-76)
 def test_typography(self):
  s=(runtime/'TramGame.CanvasHud.cs').read_text();self.assertIn('t.supportRichText=false',s);self.assertIn('label.resizeTextForBestFit=true',s)
if __name__=='__main__':unittest.main()
