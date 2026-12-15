"""Independent tile-cache reference and source contracts, not Unity execution."""
from pathlib import Path
import random,sys,unittest
root=Path(sys.argv.pop(1));runtime=root/'Assets/TramIO/Runtime'
def tiles(n,cells,cache):
 reads=0;out=[];stride=n+2;padded=[0]*(stride*stride)
 def raw(x,z):
  nonlocal reads
  reads+=1
  return cells[z*n+x] if 0<=x<n and 0<=z<n else 0
 if cache:
  for z in range(n):
   for x in range(n):padded[(z+1)*stride+x+1]=raw(x,z)
 def get(x,z):return padded[(z+1)*stride+x+1] if cache else raw(x,z)
 for z in range(-1,n):
  x=-1
  while x<n:
   a,b,c,d=get(x,z),get(x,z+1),get(x+1,z+1),get(x+1,z)
   if a and a==b==c==d:
    end=x+1
    while end<n and get(end+1,z)==a and get(end+1,z+1)==a:end+=1
    out.append((a,x,z,end));x=end;continue
   for owner in range(1,7):
    mask=(a==owner)+2*(b==owner)+4*(c==owner)+8*(d==owner)
    if mask:out.append((owner,x,z,mask,'patch'))
   x+=1
 return out,reads
class Geometry(unittest.TestCase):
 def test_source(self):
  s=(runtime/'TerritoryRenderer.cs').read_text();self.assertIn('PrepareSamples(board,arena);',s);self.assertIn('samples[(z+1)*stride+x+1]',s)
 def test_differential(self):
  rng=random.Random(181);old=new=0
  for n in [3,8,16,32,96]:
   for k in range(60):
    cells=[rng.randrange(7) if k%3==0 else rng.choice([0,0,1]) if k%3==1 else 1 for _ in range(n*n)]
    a,r=tiles(n,cells,False);b,s=tiles(n,cells,True);self.assertEqual(a,b);self.assertEqual(s,n*n);old+=r;new+=s
  print('Reference board reads:',old,'->',new);self.assertLess(new,old)
if __name__=='__main__':unittest.main()
