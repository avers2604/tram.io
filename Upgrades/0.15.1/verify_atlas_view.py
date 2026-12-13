"""Independent numerical model of AtlasView, not execution of C# or Unity."""
from dataclasses import dataclass
from math import exp, isclose
import random

def clamp(x,a,b):return max(a,min(b,x))
@dataclass(frozen=True)
class View:
    lon:float;lat:float;h:float;aspect:float
    @property
    def w(self):return self.h*self.aspect
    @classmethod
    def create(cls,lon,lat,h,aspect):
        aspect=clamp(aspect,.5,2.4);h=clamp(h,8,min(180,360/aspect));w=h*aspect
        return cls(clamp(lon,-180+w/2,180-w/2),clamp(lat,-90+h/2,90-h/2),h,aspect)
    def xy(self,u,v):return self.lon+(u-.5)*self.w,self.lat+(.5-v)*self.h
    def uv(self,lon,lat):return .5+(lon-self.lon)/self.w,.5-(lat-self.lat)/self.h
    def zoom(self,f,u,v):
        h=clamp(self.h*f,8,min(180,360/self.aspect));lon,lat=self.xy(u,v)
        return self.create(lon+(.5-u)*h*self.aspect,lat+(v-.5)*h,h,self.aspect)
    def pan(self,du,dv):return self.create(self.lon-du*self.w,self.lat+dv*self.h,self.h,self.aspect)
    def blend(self,b,dt):
        t=1-exp(-10*clamp(dt,0,.1));return self.create(self.lon+(b.lon-self.lon)*t,self.lat+(b.lat-self.lat)*t,self.h+(b.h-self.h)*t,b.aspect)
regions=[(-135,-15,-60,85),(-35,50,30,75),(45,155,-5,60),(-25,60,-40,40),(105,180,-50,0)]
def fit(r,a):
    w,e,s,n=r;return View.create((w+e)/2,(s+n)/2,max(n-s,(e-w)/a)*1.06,a)
checks=0
def valid(v):
    global checks
    assert 8-1e-8<=v.h<=180+1e-8 and v.w<=360+1e-8
    assert -180-1e-8<=v.lon-v.w/2<=v.lon+v.w/2<=180+1e-8
    assert -90-1e-8<=v.lat-v.h/2<=v.lat+v.h/2<=90+1e-8
    checks+=1
for a in [1.,2.05,2.1,2.2,2.3,425/184]:
    for r in regions:
        v=fit(r,a);valid(v)
        w,e,s,n=r
        for x,y in [(w,s),(e,n)]:
            u,z=v.uv(x,y);assert -1e-8<=u<=1+1e-8 and -1e-8<=z<=1+1e-8
        for target in regions:
            b=fit(target,a);c=v
            for _ in range(120):c=c.blend(b,1/60);valid(c)
            assert max(abs(c.lon-b.lon),abs(c.lat-b.lat),abs(c.h-b.h))<.001
rng=random.Random(151)
anchors=0
for _ in range(1000):
    a=rng.uniform(2.05,2.31);v=View.create(0,0,rng.uniform(10,40),a);u,z=rng.random(),rng.random();b=v.zoom(.8,u,z)
    assert all(isclose(p,q,abs_tol=1e-8) for p,q in zip(v.xy(u,z),b.xy(u,z)))
    anchors+=1;valid(b)
    v=b.pan(rng.uniform(-10,10),rng.uniform(-10,10));valid(v)
    v=v.zoom(rng.choice([.001,100]),u,z);valid(v)
print(f'viewport bounds: {checks}; zoom anchors: {anchors}; region fits: {len(regions)*6}; animated transitions: {len(regions)**2*6}')
