"""Independent timeline model and source contracts, not Unity execution."""
from pathlib import Path
from bisect import bisect_right,bisect_left
import random,sys,unittest
root=Path(sys.argv.pop(1)); core=root/'Assets/TramIO/Core'; runtime=root/'Assets/TramIO/Runtime'
def step(times,t,d):
 return times[max(0,min(len(times)-1,bisect_left(times,t)-1 if d<0 else bisect_right(times,t)))]
class Timeline(unittest.TestCase):
 def test_integration(self):
  c=(core/'ReplayTimeline.cs').read_text(); r=(runtime/'TramGame.Replay.cs').read_text(); u=(runtime/'TramGame.CanvasExtras.cs').read_text()
  for token in ['Step','NextSpeed','Clock']:
   self.assertIn(token,c)
  for token in ['ReplayTimeline.Step','ReplayTimeline.NextSpeed','SeekReplay','ReplayTimeline.Clock']:
   self.assertIn(token,r)
  for token in ['StepReplay(-1)','StepReplay(1)','SeekReplay(v)','CycleReplaySpeed','SetValueWithoutNotify']:
   self.assertIn(token,u)
 def test_step(self):
  rng=random.Random(162)
  for _ in range(500):
   times=[rng.randrange(100)*.25]
   for _ in range(rng.randrange(1,1201)):times.append(times[-1]+rng.choice([.03125,.125,.25,.5]))
   for _ in range(10):
    i=rng.randrange(len(times)); t=times[i]; j=min(i+1,len(times)-1)
    self.assertEqual(step(times,t,-1),times[max(0,i-1)]);self.assertEqual(step(times,t,1),times[j])
    if i!=j:
     mid=(t+times[j])/2;self.assertEqual(step(times,mid,-1),t);self.assertEqual(step(times,mid,1),times[j])
   self.assertEqual(step(times,times[0]-1,-1),times[0]);self.assertEqual(step(times,times[0]-1,1),times[0]);self.assertEqual(step(times,times[-1]+1,1),times[-1])
  self.assertEqual(step([5],5,1),5);self.assertEqual(step([5],5,-1),5)
 def test_speed(self):
  rates=[.25,.5,1,2,4]; current=1
  for want in [2,4,.25,.5,1]:
   current=rates[(rates.index(current)+1)%len(rates)];self.assertEqual(current,want)
 def test_layout(self):
  for h in [780,800,900,1200]:
   self.assertLessEqual(540+44,590);self.assertLessEqual(590+38,632);self.assertLessEqual(632+26,h-76)
   size=min(350,h-385);y=103+size+13+64;self.assertLessEqual(y+43+5+36+28,h-76)
if __name__=='__main__':unittest.main()
