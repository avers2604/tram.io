#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime';tests=root/'Assets/TramIO/Tests/Editor';resources=root/'Assets/TramIO/Resources'
changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.15.3 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit(core/'AtlasView.cs',[('  public AtlasView Blend(','''  public AtlasView Focus(double lon,double lat,double height)=>new AtlasView(lon,lat,height,Aspect);
  public AtlasView Flight(AtlasView target,double fraction){double t=Clamp(fraction,0,1);t=t*t*(3-2*t);return new AtlasView(CenterLon+(target.CenterLon-CenterLon)*t,CenterLat+(target.CenterLat-CenterLat)*t,Height+(target.Height-Height)*t,Aspect);}
  public AtlasView Blend(''')])
edit(runtime/'TramGame.AtlasMotion.cs',[
 ('void TickAtlas(){TickAtlasTouch();if(atlasPanel&&!atlasOther&&atlasViewReady&&!atlasPinching)atlasView=atlasView.Blend(atlasTarget,Time.unscaledDeltaTime);}', 'void TickAtlas(){if(!atlasPanel||atlasOther){ResetAtlasTouch();HideAtlasRelief();return;}if(atlasLaunching)TickAtlasFlight();else{TickAtlasTouch();if(atlasViewReady&&!atlasPinching)atlasView=atlasView.Blend(atlasTarget,Time.unscaledDeltaTime);}if(atlasPanel&&atlasViewReady)PrepareAtlasRelief();}'),
 ('atlasView=atlasTarget=AtlasView.Fit(ArenaAtlas.Bounds(atlasRegion),aspect);atlasViewReady=true;','if(atlasLaunching)CancelAtlasFlight();atlasView=atlasTarget=AtlasView.Fit(ArenaAtlas.Bounds(atlasRegion),aspect);atlasViewReady=true;'),
 ('GUI.DrawTextureWithTexCoords(bounds,atlasWorld,new Rect((float)((atlasView.West+180)/360),(float)((atlasView.South+90)/180),(float)(atlasView.Width/360),(float)(atlasView.Height/180)));','DrawAtlasSurface(bounds);'),
 ('switch(e.GetTypeForControl(id)){','if(!atlasLaunching)switch(e.GetTypeForControl(id)){')])
edit(runtime/'TramGame.Atlas.cs',[
 ('AtlasTextures();Card(new Rect(12,12,w-24,h-24));','AtlasTextures();bool enabled=GUI.enabled;GUI.enabled=enabled&&!atlasLaunching;Card(new Rect(12,12,w-24,h-24));'),
 ('if(GUI.Button(new Rect(x,h-53,bw,37),Observer?"Наблюдать":"Играть",primary)){atlasPanel=false;BeginMatch();}', 'GUI.enabled=enabled;if(atlasLaunching){if(GUI.Button(new Rect(x,h-53,bw,37),"Приближение… Отмена",secondary))CancelAtlasFlight();}else if(GUI.Button(new Rect(x,h-53,bw,37),Observer?"Наблюдать":"Играть",primary))StartAtlasMatch();'),
 ('void DisposeAtlas(){if(atlasMarker)','void DisposeAtlas(){DisposeAtlasRelief();if(atlasMarker)')])
edit(runtime/'TramGame.UI.cs',[('void BeginMatch(){if(!session.Start())return;','void BeginMatch(){if(!session.Start())return;HideAtlasRelief();')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.12.0";','PlayerSettings.bundleVersion="0.15.4";')])
for target,source in [(core/'AtlasReliefLayout.cs','AtlasReliefLayout.cs'),(runtime/'TramGame.AtlasRelief.cs','TramGame.AtlasRelief.cs'),(resources/'AtlasVertexColor.shader','AtlasVertexColor.shader'),(tests/'AtlasReliefTests.cs','AtlasReliefTests.cs'),(root/'Tools/verify_relief.py','verify_relief.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.15.4 applied')
