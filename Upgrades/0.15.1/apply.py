#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
runtime=root/'Assets/TramIO/Runtime';core=root/'Assets/TramIO/Core';tests=root/'Assets/TramIO/Tests/Editor'
p=runtime/'TramGame.Atlas.cs';s=p.read_text();q=runtime/'TramGame.cs';r=q.read_text()
def replace(s,a,b):
 if s.count(a)!=1:raise SystemExit('Unexpected 0.15.0 baseline: '+a[:120])
 return s.replace(a,b,1)
s=replace(s,'void OpenAtlas(){atlasPanel=true;','void OpenAtlas(){RestoreAtlasRegion();atlasPanel=true;')
s=replace(s,'AtlasRegions[i],atlasTab))atlasRegion=i;','AtlasRegions[i],atlasTab))FocusAtlasRegion(i);')
a=s.index('var region=ArenaAtlas.Bounds(atlasRegion);var area=');b=s.index('int iTile=0;',a)
s=s[:a]+'float mapWidth=Mathf.Min(bw,425);var area=new Rect(x+(bw-mapWidth)*.5f,155,mapWidth,184);DrawMovingAtlas(area);DrawAtlasZoom(new Rect(area.x,344,mapWidth,34));\n    '+s[b:]
a=s.index('var data=ArenaAtlas.LandMask();var colors=new Color32[180*90];');b=s.index('\n  Texture2D AtlasThumb',a)
s=s[:a]+'atlasWorld=ReliefAtlas(ArenaAtlas.LandMask());}'+s[b:]
s=replace(s,'void DisposeAtlas(){if(atlasWorld)','void DisposeAtlas(){if(atlasMarker)Destroy(atlasMarker);if(atlasWorld)')
r=replace(r,'if(session.Mode==SessionMode.Garage){if(replayPanel)','if(session.Mode==SessionMode.Garage){TickAtlas();if(replayPanel)')
files={core/'AtlasView.cs':here/'AtlasView.cs',runtime/'TramGame.AtlasMotion.cs':here/'TramGame.AtlasMotion.cs',tests/'AtlasViewTests.cs':here/'AtlasViewTests.cs'}
for target,source in files.items():
 if target.exists() and target.read_bytes()!=source.read_bytes():raise SystemExit('Conflicting file: '+str(target))
for target,source in files.items():target.write_bytes(source.read_bytes())
p.write_text(s);q.write_text(r)
print('0.15.1 applied')
