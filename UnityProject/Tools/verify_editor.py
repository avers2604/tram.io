"""Independent geometry checks and source contracts, not Unity execution."""
from pathlib import Path
import math,random,sys,unittest
root=Path(sys.argv.pop(1)); runtime=root/'Assets/TramIO/Runtime'
class Editor(unittest.TestCase):
 def test_integration(self):
  s=(runtime/'TramGame.CanvasEditor.cs').read_text()
  for token in ['CustomArena.Stroke','PickPng','SaveDraft','ValidateDraft','CustomArena.TryDecode','CustomArena.Encode','PointerDown','PointerUp','PointerExit','EndDrag','pointerId','pickerPending']:
   self.assertIn(token,s)
  self.assertIn('TickCanvasEditor();',(runtime/'TramGame.CanvasHud.cs').read_text())
  self.assertIn('!CanvasEditorActive',(runtime/'TramGame.UI.cs').read_text())
 def test_layout(self):
  rng=random.Random(159)
  for _ in range(5000):
   pw,ph=rng.randint(300,2560),rng.randint(300,3200);scale=min(pw/430,ph/780);w,h=pw/scale,ph/scale
   side=min(350,h-468);y=88+side+10
   self.assertGreaterEqual((w-430)/2,-1e-8);self.assertGreaterEqual(side,312-1e-8)
   self.assertLessEqual(y+270,h-76+1e-8)
 def test_coordinates(self):
  def cell(u,v):return (int(u*96),int(v*96)) if 0<=u<1 and 0<=v<1 else None
  self.assertEqual(cell(0,0),(0,0));self.assertEqual(cell(.99999,.99999),(95,95));self.assertIsNone(cell(1,.5));self.assertIsNone(cell(-.001,.5));self.assertIsNone(cell(.5,1))
  for i in range(96):
   for j in range(96):self.assertEqual(cell((i+.5)/96,(j+.5)/96),(i,j))
if __name__=='__main__':unittest.main()
