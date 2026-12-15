"""Independent numerical reference, not execution of C# or Unity."""
import math, json, random
from pathlib import Path
r=.145
class Phase:
    def __init__(self): self.last=None; self.angle=0
    def update(self,x,y,reset=False):
        if reset or self.last is None: self.angle=0
        else: self.angle=(self.angle+math.dist(self.last,(x,y))/r*180/math.pi)%360
        self.last=(x,y)
        if min(self.angle,360-self.angle)<1e-8: self.angle=0
        return self.angle
p=Phase();assert p.update(0,0,True)==0
assert abs(p.update(math.pi*r/2,0)-90)<1e-8
assert abs(p.update(math.pi*r/2,0)-90)<1e-8
assert p.update(80,80,True)==0
p.update(0,0,True);assert p.update(2*math.pi*r,0)==0
rng=random.Random(12)
for trial in range(100):
    p=Phase();p.update(0,0,True);x=y=total=0
    for _ in range(20):
        dx,dy=rng.uniform(-1,1),rng.uniform(-1,1);x+=dx;y+=dy;total+=math.hypot(dx,dy)
        a=p.update(x,y);expected=(total/r*180/math.pi)%360
        assert abs((a-expected+180)%360-180)<1e-8
report={'independent_python_checks':2005,'unity_nunit':'not executed; editor unavailable','seed':12}
Path(__file__).with_name('wheel_motion_report.json').write_text(json.dumps(report,indent=2)+'\n');print(report)
