"""Generate offline 96x96 masks from a Natural Earth low-res countries shapefile.
Usage: python Tools/generate_country_arenas.py /path/to/countries.shp
Requires geopandas, shapely, scipy, pyproj, numpy (development only).
"""
import sys, base64, json
from pathlib import Path
import geopandas as gpd
import numpy as np
import shapely
from shapely import affinity
from shapely.geometry import LineString
from shapely.ops import transform, nearest_points, unary_union
from pyproj import CRS, Transformer
from scipy import ndimage as ndi
N=96
COUNTRIES=[('Italy','Italy'),('Japan','Japan'),('Australia','Australia'),('United Kingdom','UnitedKingdom'),('Madagascar','Madagascar'),('India','India'),('Iceland','Iceland'),('Mexico','Mexico'),('France','France'),('Brazil','Brazil')]
root=Path(__file__).resolve().parents[1]
df=gpd.read_file(sys.argv[1]).to_crs(4326)
xx,yy=np.meshgrid(np.arange(N)+.5,np.arange(N)+.5)
def starts(mask):
    good=ndi.binary_erosion(mask,np.ones((9,9),bool)); candidates=np.argwhere(good)
    center=np.array([47.5,47.5]); out=[]
    for i in range(6):
        if not len(candidates): raise ValueError('not enough start cells')
        score=-np.sum((candidates-center)**2,axis=1) if not out else np.min([np.sum((candidates-p)**2,axis=1) for p in out],axis=0)
        p=candidates[np.argmax(score)];out.append(p)
        candidates=candidates[np.max(abs(candidates-p),axis=1)>=10]
    return out
masks={}; report={}
for name,key in COUNTRIES:
    geom=df.loc[df['name']==name,'geometry'].iloc[0];parts=list(geom.geoms) if geom.geom_type=='MultiPolygon' else [geom]
    if key=='France': parts=[p for p in parts if p.centroid.x>-10 and p.centroid.y>35]
    largest=max(parts,key=lambda p:p.area); c=largest.centroid
    proj=Transformer.from_crs(4326,CRS.from_proj4(f'+proj=laea +lat_0={c.y} +lon_0={c.x} +datum=WGS84 +units=m +no_defs'),always_xy=True).transform
    parts=sorted([transform(proj,p) for p in parts],key=lambda p:p.area,reverse=True)
    # Keep large islands near the main landmass; Japan intentionally retains major islands.
    keep=[parts[0]]
    if key in ('Japan','Italy','Australia','UnitedKingdom','France'):
        keep += [p for p in parts[1:] if p.area/parts[0].area>.035 and p.distance(parts[0])<600000]
    b=unary_union(keep).bounds; sx=84/(b[2]-b[0]); sy=84/(b[3]-b[1]);
    # Mild aspect adjustment for narrow countries, not a geographical projection.
    s=min(sx,sy); sx=min(sx,s*1.6); sy=min(sy,s*1.6)
    keep=[affinity.translate(affinity.scale(p,xfact=sx,yfact=sy,origin=(0,0)),48-(b[0]+b[2])*sx/2,48-(b[1]+b[3])*sy/2) for p in keep]
    geom=keep[0]
    for p in keep[1:]:
        a,b=nearest_points(geom,p); geom=unary_union([geom,p,LineString([a,b]).buffer(3.2)])
    geom=geom.buffer(3.0 if key=="Japan" else 1.7).buffer(-.5).simplify(.55,preserve_topology=True)
    mask=shapely.contains_xy(geom,xx,yy); mask=ndi.binary_fill_holes(mask)
    # Remove stray raster islands, close very small gaps; retain the main 4-connected component.
    mask=ndi.binary_fill_holes(ndi.binary_closing(mask,structure=np.ones((3,3)))); labels,k=ndi.label(mask); counts=np.bincount(labels.ravel());counts[0]=0;mask=labels==counts.argmax()
    sp=starts(mask); assert mask.sum()>1000
    data=base64.b64encode(np.packbits(mask.ravel(),bitorder='little').tobytes()).decode();masks[key]=data
    report[key]={'cells':int(mask.sum()),'starts':[[int(p[1]),int(p[0])] for p in sp]}
    print(name,report[key])
source=['// Generated from Natural Earth low-resolution country outlines (public domain).','// Game silhouettes, not geographic or political boundary representations.','using System;','namespace TramIO {',' internal static class CountryMasks {','  const int Resolution=96;','  static readonly byte[][] Data={']
for key,data in masks.items(): source.append(f'   Convert.FromBase64String("{data}"), // {key}')
source += ['  };','  internal static bool Contains(ArenaShape shape,int size,int x,int y){','   int index=(int)shape-3; if(index<0||index>=Data.Length)return false;','   int px=(int)((x+.5)*Resolution/size),py=(int)((y+.5)*Resolution/size);','   int bit=py*Resolution+px;return (Data[index][bit>>3]&(1<<(bit&7)))!=0;','  }',' }','}']
(root/'Assets/TramIO/Core/CountryMasks.cs').write_text('\n'.join(source)+'\n')
(root/'Tools/country_mask_report.json').write_text(json.dumps(report,indent=2)+'\n')
