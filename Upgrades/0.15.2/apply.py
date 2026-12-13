#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime';tests=root/'Assets/TramIO/Tests/Editor'
changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.15.1 baseline: '+a)
  s=s.replace(a,b,1)
 changes[p]=s
edit(runtime/'TramGame.AtlasMotion.cs',[('void RestoreAtlasRegion(){atlasRegion=','void RestoreAtlasRegion(){ResetAtlasTouch();atlasRegion='),('void TickAtlas(){if(atlasPanel&&!atlasOther&&atlasViewReady)atlasView=atlasView.Blend(atlasTarget,Time.unscaledDeltaTime);}','void TickAtlas(){TickAtlasTouch();if(atlasPanel&&!atlasOther&&atlasViewReady&&!atlasPinching)atlasView=atlasView.Blend(atlasTarget,Time.unscaledDeltaTime);}')])
edit(runtime/'TramGame.Atlas.cs',[('float mapWidth=Mathf.Min(bw,425);var area=new Rect(x+(bw-mapWidth)*.5f,155,mapWidth,184);DrawMovingAtlas(area);DrawAtlasZoom(new Rect(area.x,344,mapWidth,34));','var area=AtlasArea(w);DrawMovingAtlas(area);DrawAtlasZoom(new Rect(area.x,344,area.width,34));'),('GUI.Label(new Rect(x,h-155,bw,23),','if(!atlasOther)DrawAtlasProgress(x,554,bw);\n   GUI.Label(new Rect(x,h-155,bw,23),')])
edit(runtime/'TramGame.UI.cs',[('GUI.color=Color.white;Styles();','GUI.color=Color.white;Styles();SuppressAtlasMouse();')])
for target,source in [(core/'AtlasGestures.cs','AtlasGestures.cs'),(runtime/'TramGame.AtlasTouch.cs','TramGame.AtlasTouch.cs'),(tests/'AtlasGesturesTests.cs','AtlasGesturesTests.cs'),(root/'Tools/verify_gestures.py','verify_gestures.py')]:
 if target.exists():raise SystemExit('Already exists: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.15.2 applied')
