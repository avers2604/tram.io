"""Independent packing model and source/installer checks; not C# or Burst execution."""
from pathlib import Path
import random,sys,unittest
root=Path(sys.argv.pop(1));core=root/'Assets/TramIO/Core'
class Jobs(unittest.TestCase):
 def test_source(self):
  b=(core/'Board.cs').read_text();r=(core/'Replay.cs').read_text()
  self.assertIn('public void CopyReplayCells(byte[] destination)',b)
  self.assertIn('public void CopyReplayInputs(',b)
  self.assertIn('board.CopyReplayCells(cells);',r)
 def test_packing(self):
  rng=random.Random(182)
  for n in [3,8,32,96]:
   for _ in range(100):
    owner=[rng.randrange(7) for i in range(n*n)];trail=[rng.randrange(7) for i in owner];mask=[rng.random()>.3 for i in owner]
    old=bytes(255 if not mask[y*n+x] else owner[y*n+x]|trail[y*n+x]<<3 for y in range(n) for x in range(n))
    new=bytes((o|(t<<3)) if p else 255 for p,o,t in zip(mask,owner,trail));self.assertEqual(old,new)
 def test_invalid(self):
  for o in range(-1,9):
   for t in range(-1,9):
    value=254 if not 0<=o<=6 or not 0<=t<=6 else o|(t<<3)
    self.assertEqual(value==254,not(0<=o<=6 and 0<=t<=6))
    if value!=254:self.assertEqual((value&7,value>>3),(o,t))
if __name__=='__main__':unittest.main()
