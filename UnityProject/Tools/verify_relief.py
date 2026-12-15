"""Independent checks of the row-run geometry and bounded flight, not C# execution."""
from pathlib import Path
import base64,gzip,re,sys,unittest,random
root=Path(sys.argv.pop(1))
core=root/'Assets/TramIO/Core'
source=(core/'AtlasCountries.cs').read_text()
data=gzip.decompress(base64.b64decode(re.search(r'Compressed="([A-Za-z0-9+/=]+)"',source)[1]))
# Ensure the integration files exist before checking the mathematical model.
assert (core/'AtlasReliefLayout.cs').is_file(), 'missing relief implementation'
assert 'AtlasView Flight(' in (core/'AtlasView.cs').read_text(), 'missing flight implementation'
def pieces(data,w,h):
 def at(x,y):return data[y*w+x] if 0<=x<w and 0<=y<h else 0
 for y in range(h):
  x=0
  while x<w:
   cid=at(x,y);end=x+1
   while end<w and at(end,y)==cid:end+=1
   if cid:yield (0,cid,x,y,end,y+1)
   x=end
  for x in range(w):
   cid=at(x,y)
   if not cid:continue
   for nx,ny,coords,primary in [(x-1,y,(x,y,x,y+1),False),(x+1,y,(x+1,y,x+1,y+1),True),(x,y-1,(x,y,x+1,y),False),(x,y+1,(x,y+1,x+1,y+1),True)]:
    n=at(nx,ny)
    if n==0:yield (2,cid,*coords)
    elif n!=cid and primary:yield (1,cid,*coords)
class Checks(unittest.TestCase):
 def test_actual_raster(self):
  p=list(pieces(data,360,180));seen=bytearray(len(data));counts=[0,0,0]
  for k,c,x,y,xx,yy in p:
   counts[k]+=1
   if k==0:
    for j in range(y,yy):
     for i in range(x,xx):self.assertEqual(seen[j*360+i],0);seen[j*360+i]=c
  self.assertEqual(bytes(seen),data);self.assertLess(len(p),64800)
  print('actual atlas quads (top, border, coast):',counts, 'vertices:',4*len(p))
 def test_random_small_masks(self):
  rng=random.Random(154)
  for _ in range(500):
   w,h=rng.randrange(1,12),rng.randrange(1,12);m=bytes(rng.randrange(4) for _ in range(w*h));p=list(pieces(m,w,h));self.assertEqual(sum((xx-x)*(yy-y) for k,c,x,y,xx,yy in p if k==0),sum(v!=0 for v in m))
   def at(x,y):return m[y*w+x] if 0<=x<w and 0<=y<h else 0
   coasts=borders=0
   for y in range(h):
    for x in range(w):
     if not at(x,y):continue
     coasts+=sum(at(x+dx,y+dy)==0 for dx,dy in [(1,0),(-1,0),(0,1),(0,-1)])
     borders+=sum(at(x+dx,y+dy) not in (0,at(x,y)) for dx,dy in [(1,0),(0,1)])
   self.assertEqual(sum(k==2 for k,*_ in p),coasts);self.assertEqual(sum(k==1 for k,*_ in p),borders)
 def test_flight(self):
  rng=random.Random(155)
  for _ in range(500):
   aspect=rng.uniform(1,2.3)
   def view():
    h=rng.uniform(8,min(180,360/aspect));return (rng.uniform(-180+h*aspect/2,180-h*aspect/2),rng.uniform(-90+h/2,90-h/2),h)
   a,b=view(),view()
   for i in range(101):
    t=i/100;t=t*t*(3-2*t);x,y,h=(u+(v-u)*t for u,v in zip(a,b));self.assertLessEqual(abs(x)+h*aspect/2,180+1e-8);self.assertLessEqual(abs(y)+h/2,90+1e-8)
if __name__=='__main__':unittest.main()
