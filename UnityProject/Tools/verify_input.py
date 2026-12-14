"""Independent gesture policy and integration checks; not C# execution."""
from pathlib import Path
import random,sys,unittest
root=Path(sys.argv.pop(1));core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime'
class Gesture:
 def __init__(self):self.reset()
 def reset(self):self.owner=None;self.claimed=True;self.block=True;self.mouse=False;self.seen=False;self.touches=False;self.start=(0,0)
 def frame(self,touches,held):
  self.touches=bool(touches);self.seen=False
  if self.touches:self.mouse=False;self.block=True
  else:
   self.owner=None;self.claimed=False
   if not held:self.block=False;self.mouse=False
 def move(self,x,y,threshold=10):
  dx,dy=x-self.start[0],y-self.start[1];return (dx,dy) if dx*dx+dy*dy>threshold*threshold else None
 def touch(self,id,began,ended,allowed,x,y):
  if not self.touches:return None
  if not self.claimed and began and not ended and allowed:self.owner=id;self.claimed=True;self.start=(x,y)
  if self.owner!=id:return None
  self.seen=True
  if ended:self.owner=None;return None
  return self.move(x,y)
 def mouse_move(self,down,held,allowed,x,y):
  if self.touches or self.block or not held:self.mouse=False;return None
  if down:self.mouse=allowed;self.start=(x,y)
  return self.move(x,y) if self.mouse else None
 def end(self):
  if not self.seen:self.owner=None
class InputTests(unittest.TestCase):
 def test_source(self):
  c=(core/'SteeringGesture.cs').read_text();r=(runtime/'TramGame.Input.cs').read_text();m=(runtime/'TramGame.cs').read_text();u=(runtime/'TramGame.UI.cs').read_text()
  for token in ['touchClaimed','mouseBlocked','seen','EndFrame','Reset()']:self.assertIn(token,c)
  self.assertIn('ReadSteeringPointer()',m);self.assertIn('steering.Reset()',r);self.assertIn('void ResetInput(){ResetSteering();}',u)
  self.assertIn('TryEnhancedSteering',r);self.assertNotIn('Input.touches',r)
 def test_ownership_and_loss(self):
  g=Gesture();g.frame(0,False);g.frame(2,True);self.assertIsNone(g.touch(1,True,False,False,100,100));self.assertIsNone(g.touch(2,True,False,True,0,0));g.end();g.frame(2,True);self.assertIsNone(g.touch(1,False,False,True,100,0));self.assertEqual(g.touch(2,False,False,True,20,0),(20,0));g.end();g.frame(1,True);self.assertIsNone(g.touch(3,True,False,True,0,0));g.end();self.assertIsNone(g.owner);g.frame(1,True);self.assertIsNone(g.touch(3,False,False,True,30,0));g.end();g.frame(0,False);g.frame(1,True);g.touch(3,True,False,True,0,0);self.assertEqual(g.owner,3)
 def test_mouse_suppression_and_reset(self):
  g=Gesture();g.frame(0,False);g.frame(1,True);g.touch(1,True,False,True,0,0);g.end();g.frame(0,True);self.assertIsNone(g.mouse_move(True,True,True,100,100));g.frame(0,False);g.frame(0,True);self.assertIsNone(g.mouse_move(True,True,True,0,0));self.assertEqual(g.mouse_move(False,True,True,11,0),(11,0));g.reset();g.frame(0,True);self.assertIsNone(g.mouse_move(False,True,True,50,0))
 def test_random_non_owner_never_steers(self):
  rng=random.Random(184)
  for _ in range(1000):
   g=Gesture();g.frame(0,False);g.frame(2,True);id=rng.randrange(100);g.touch(id,True,False,True,0,0);g.touch(id+1,True,False,True,0,0);g.end()
   for _ in range(10):
    g.frame(2,True);self.assertIsNone(g.touch(id+1,False,False,True,rng.uniform(-100,100),rng.uniform(-100,100)));g.touch(id,False,False,True,20,0);g.end()
    self.assertEqual(g.owner,id)
if __name__=='__main__':unittest.main()
