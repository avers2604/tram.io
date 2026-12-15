"""Independent numerical model of ContourTiles and the bevel. Not execution of C#."""
import math,json,itertools
from pathlib import Path
from shapely.geometry import Polygon
from shapely.ops import unary_union
C=[(0,0),(0,1),(1,1),(1,0)]; steps=6

def mid(a,b):return tuple((C[a][i]+C[b][i])/2 for i in range(2))
def arc(k,s):
 if s==0:return mid(k,(k+1)%4)
 if s==steps:return mid(k,(k-1)%4)
 a=s*math.pi/(2*steps)
 return tuple(C[k][i]+.5*((C[(k+1)%4][i]-C[k][i])*math.cos(a)+(C[(k-1)%4][i]-C[k][i])*math.sin(a)) for i in range(2))
def single(k):return [C[k]]+[arc(k,s) for s in range(steps+1)]
def shapes(m):
 ks=[k for k in range(4) if m>>k&1];n=len(ks)
 if n==0:return []
 if n==4:return [C]
 if n==1:return [single(ks[0])]
 if n==3:
  k=next(k for k in range(4) if k not in ks)
  return [[C[(k+2)%4],C[(k+3)%4]]+[arc(k,s) for s in reversed(range(steps+1))]+[C[(k+1)%4]]]
 if m in (5,10):return [single(k) for k in ks]
 k=next(k for k in ks if (k+1)%4 in ks)
 return [[C[k],C[(k+1)%4],mid((k+1)%4,(k+2)%4),mid(k,(k-1)%4)]]
def tile(a,b):return (a[0]==b[0] and a[0] in (0,1)) or (a[1]==b[1] and a[1] in (0,1))
def right(a,b):
 x,y=b[0]-a[0],b[1]-a[1];l=math.hypot(x,y);return y/l,-x/l

def inset(p):
 q=[]
 for i,a in enumerate(p):
  prev=p[i-1];nxt=p[(i+1)%len(p)];ns=[right(x,y) for x,y in [(prev,a),(a,nxt)] if not tile(x,y)]
  x=sum(n[0] for n in ns) if a[0] not in (0,1) else 0;y=sum(n[1] for n in ns) if a[1] not in (0,1) else 0;l=math.hypot(x,y)
  q.append((a[0]+.065*x/l,a[1]+.065*y/l) if l else a)
 return q

def area_signed(p):return sum(a[0]*b[1]-b[0]*a[1] for a,b in zip(p,p[1:]+p[:1]))/2

def fan(p):
 return [Polygon([p[0],p[k],p[k+1]]) for k in range(1,len(p)-1)]
base={m:unary_union([Polygon(p) for p in shapes(m)]) for m in range(16)}
bev={m:unary_union([Polygon(inset(p)) for p in shapes(m)]) for m in range(16)}
polys=0
for m in range(16):
 for p in shapes(m):
  for q in (p,inset(p)):
   assert Polygon(q).is_valid,(m,q)
   assert area_signed(q)<0,(m,q)
   assert all(0<=v<=1 for a in q for v in a),(m,q)
   assert all(area_signed([q[0],q[i],q[i+1]])<=1e-8 for i in range(1,len(q)-1)),(m,q)
   assert abs(sum(t.area for t in fan(q))-Polygon(q).area)<1e-8,(m,q)
   polys+=1
assert all(abs(base[1<<i].area+base[15^(1<<i)].area-1)<1e-9 for i in range(4))
pairs=0
for m,n in itertools.product(range(16),repeat=2):
 if not m&n:
  assert base[m].intersection(base[n]).area<1e-9,(m,n)
  assert bev[m].intersection(bev[n]).area<1e-9,(m,n)
  pairs+=1
 if m&n==m:assert base[m].difference(base[n]).area<1e-9,(m,n)
# Actual tile boundaries must agree for equal sample values along adjacent edge.
from shapely.geometry import LineString
seams=0
for m,n in itertools.product(range(16),repeat=2):
 if bool(m&8)==bool(n&1) and bool(m&4)==bool(n&2):
  for table in (base,bev):
   a=table[m].intersection(LineString([(1,0),(1,1)]));b=table[n].intersection(LineString([(0,0),(0,1)]))
   assert abs(a.length-b.length)<1e-8,(m,n,a,b)
   if a.length>1e-8:assert abs(a.bounds[1]-b.bounds[1])<1e-8 and abs(a.bounds[3]-b.bounds[3])<1e-8,(m,n,a,b)
   seams+=1
 if bool(m&2)==bool(n&1) and bool(m&4)==bool(n&8):
  for table in (base,bev):
   a=table[m].intersection(LineString([(0,1),(1,1)]));b=table[n].intersection(LineString([(0,0),(1,0)]))
   assert abs(a.length-b.length)<1e-8,(m,n,a,b)
   if a.length>1e-8:assert abs(a.bounds[0]-b.bounds[0])<1e-8 and abs(a.bounds[2]-b.bounds[2])<1e-8,(m,n,a,b)
   seams+=1
report={'masks':16,'polygon_variants_checked':polys,'disjoint_mask_pairs':pairs,'shared_edge_checks':seams,'status':'pass','scope':'independent Python model, not Unity or C#'}
print(json.dumps(report,indent=2));Path(__file__).with_name('contour_report.json').write_text(json.dumps(report,indent=2)+'\n')
