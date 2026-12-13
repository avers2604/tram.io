"""Independent differential models and source contracts, not C# execution."""
from pathlib import Path
from collections import deque
import math,random,sys,unittest
root=Path(sys.argv.pop(1));core=root/'Assets/TramIO/Core'
class Grid:
 def __init__(self,n,mask,owner,trail):
  self.n=n;self.mask=mask;self.owner=owner;self.trail=trail;self.reads=0
  self.clear=[sum(self.inside(x+dx,y+dy) for dx,dy in ((-1,0),(1,0),(0,-1),(0,1))) for y in range(n) for x in range(n)];self.reads=0
 def inside(self,x,y):self.reads+=1;return 0<=x<self.n and 0<=y<self.n and self.mask[y*self.n+x]
 def get(self,a,x,y):return a[y*self.n+x] if self.inside(x,y) else 0
 def expansion(self,sx,sy,angle,distance,opt):
  best=-math.inf;target=None;start=(int(sx),int(sy))
  for a in range(16):
   t=angle+a*math.pi/8;dx,dy=math.cos(t),math.sin(t);last=start;sample=None;gain=0;penalty=min(a,16-a)*.10
   for k in range(1,math.ceil(min(distance,self.n)*4)+1):
    px,py=sx+dx*k*.25,sy+dy*k*.25;x,y=math.floor(px),math.floor(py);cell=x,y
    if not opt or sample!=cell:
     if not self.inside(x,y) or (self.get(self.trail,x,y)==1 and cell!=start):break
     own=self.get(self.owner,x,y);sample=cell
    if cell!=last:
     if own!=1:gain+=1
     last=cell
    if k<8 or gain==0 or own==1:continue
    clearance=self.clear[y*self.n+x] if opt else sum(self.inside(x+ox,y+oy) for ox,oy in ((-1,0),(1,0),(0,-1),(0,1)))
    score=gain+clearance*.6+k*.015-penalty
    if score>best:best=score;target=px,py
  return target
 def route(self,sx,sy,opt):
  start=sx,sy
  if opt and 1 not in self.owner:return None
  q=deque([(start,start)]);seen={start}
  while q:
   (x,y),first=q.popleft()
   if self.get(self.owner,x,y)==1:return first
   for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)):
    p=x+dx,y+dy
    if opt and p in seen:continue
    if not self.inside(*p) or self.get(self.trail,*p)==1 or p in seen:continue
    seen.add(p);q.append((p,p if (x,y)==start else first))
  return None
class Bots(unittest.TestCase):
 def test_source(self):
  b=(core/'Board.cs').read_text();p=(core/'BotPlanner.cs').read_text();i=(core/'BotIntercept.cs').read_text()
  self.assertIn('public int Clearance(',b);self.assertIn('b.Clearance(cx,cy)',p);self.assertIn('b.Count(self)==0',p);self.assertIn('sampleX',p);self.assertIn('best==0',i)
 def test_differential(self):
  rng=random.Random(173);before=after=0
  for _ in range(1200):
   n=rng.randrange(8,33);mask=[rng.random()>.16 for i in range(n*n)];owner=[rng.choice([0,0,0,1,2]) if v else 0 for v in mask];trail=[rng.choice([0]*15+[1,2]) if v else 0 for v in mask];sx,sy=rng.randrange(n),rng.randrange(n);mask[sy*n+sx]=True
   if _%8==0:owner=[0 if x==1 else x for x in owner]
   g=Grid(n,mask,owner,trail);x,y=sx+rng.random(),sy+rng.random();a=rng.uniform(-math.pi,math.pi);d=rng.uniform(2,n)
   g.reads=0;old=g.expansion(x,y,a,d,False);before+=g.reads;g.reads=0;new=g.expansion(x,y,a,d,True);after+=g.reads;self.assertEqual(old,new)
   self.assertEqual(g.route(sx,sy,False),g.route(sx,sy,True))
  self.assertLess(after,before);print(f'Expansion reference Inside calls: {before} -> {after} ({100*(1-after/before):.1f}% fewer)')
 def test_clearance(self):
  rng=random.Random(174)
  for _ in range(100):
   n=16;m=[rng.random()>.3 for i in range(n*n)];g=Grid(n,m,[0]*(n*n),[0]*(n*n))
   for y in range(n):
    for x in range(n):self.assertEqual(g.clear[y*n+x],sum(0<=a<n and 0<=b<n and m[b*n+a] for a,b in [(x-1,y),(x+1,y),(x,y-1),(x,y+1)]))
 def test_home_distance(self):
  rng=random.Random(175)
  for _ in range(1000):
   x,y=rng.uniform(0,20),rng.uniform(0,20);cells=[(rng.randrange(20),rng.randrange(20)) for i in range(100)];r=12
   def distance(early):
    best=r*r
    for a,b in cells:
     best=min(best,max(0,a-x,x-a-1)**2+max(0,b-y,y-b-1)**2)
     if early and best==0:return 0
    return math.sqrt(best)
   self.assertEqual(distance(False),distance(True))
if __name__=='__main__':unittest.main()
