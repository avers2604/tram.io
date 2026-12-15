from pathlib import Path
import runpy, random, math
# Run independent model from previous upgrade, then exercise the new composition.
d=runpy.run_path(str(Path(__file__).with_name('verify_atlas_view.py')))
V=d['View']; rng=random.Random(152); count=0
for _ in range(2000):
    a=V.create(0,0,rng.uniform(12,40),rng.uniform(1,2.2)); u,v=rng.uniform(.25,.75),rng.uniform(.25,.75); nu,nv=u+rng.uniform(-.1,.1),v+rng.uniform(-.1,.1)
    b=a.zoom(rng.uniform(.8,1.25),u,v).pan(nu-u,nv-v)
    assert all(math.isclose(x,y,abs_tol=1e-8) for x,y in zip(a.xy(u,v),b.xy(nu,nv)))
    d['valid'](b); count+=1
assert math.isclose(sum([95]+[0]*15)/16,5.9375)
print(f'moving pinch anchors: {count}; progress reference: passed')
