#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve(); here=Path(__file__).resolve().parent
runtime=root/'Assets/TramIO/Runtime'; changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.15.6 baseline: '+a)
  s=s.replace(a,b,1)
 changes[p]=s
edit(runtime/'TramGame.CanvasHud.cs',[('   TickGarageCanvas();','   TickGarageCanvas();\n   TickCanvasPanels();')])
edit(runtime/'TramGame.UI.cs',[('else if(atlasPanel)DrawAtlas(w,h);else if(creativePanel)DrawCreativeMenu(w,h);','else if(atlasPanel){if(!CanvasAtlasActive)DrawAtlas(w,h);}else if(creativePanel){if(!CanvasSettingsActive)DrawCreativeMenu(w,h);}'),('void OnDestroy(){DisposeGarageCanvas();','void OnDestroy(){DisposeCanvasPanels();DisposeGarageCanvas();')])
edit(runtime/'TramGame.AtlasRelief.cs',[('ResetAtlasTouch();GUIUtility.hotControl=0;return;', 'ResetAtlasTouch();if(!CanvasAtlasActive)GUIUtility.hotControl=0;return;')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.15.6";','PlayerSettings.bundleVersion="0.15.7";')])
for target,source in [(runtime/'TramGame.CanvasPanels.cs','TramGame.CanvasPanels.cs'),(root/'Tools/verify_panels.py','verify_panels.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflicting or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.15.7 applied')
