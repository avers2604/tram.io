#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
runtime=root/'Assets/TramIO/Runtime';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.15.7 baseline: '+a)
  s=s.replace(a,b,1)
 changes[p]=s
edit(runtime/'TramGame.CanvasHud.cs',[('t.raycastTarget=false;t.text=value;','t.raycastTarget=false;t.supportRichText=false;t.text=value;'),('label.rectTransform.anchorMin=Vector2.zero;','label.resizeTextForBestFit=true;label.resizeTextMinSize=12;label.resizeTextMaxSize=17;label.fontStyle=FontStyle.Bold;label.rectTransform.anchorMin=Vector2.zero;'),('   TickCanvasPanels();','   TickCanvasPanels();\n   TickCanvasExtras();')])
edit(runtime/'TramGame.UI.cs',[('if(replayPanel)DrawReplay(w,h);else if(libraryPanel)DrawArenaLibrary(w,h);','if(replayPanel){if(!CanvasReplayActive)DrawReplay(w,h);}else if(libraryPanel){if(!CanvasLibraryActive)DrawArenaLibrary(w,h);}'),('if(!CanvasSettingsActive)DrawCreativeMenu(w,h);','if(!CanvasSettingsActive){if(!CanvasHistoryActive)DrawCreativeMenu(w,h);}'),('void OnDestroy(){DisposeCanvasPanels();','void OnDestroy(){DisposeCanvasExtras();DisposeCanvasPanels();')])
edit(runtime/'TramGame.CanvasGarage.cs',[('b.GetComponentInChildren<UiText>().fontSize=13;','b.GetComponentInChildren<UiText>().resizeTextMaxSize=13;')])
edit(runtime/'TramGame.CanvasPanels.cs',[('atlasRegions[i].GetComponentInChildren<UiText>().fontSize=12;','atlasRegions[i].GetComponentInChildren<UiText>().resizeTextMaxSize=12;')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.15.7";','PlayerSettings.bundleVersion="0.15.8";')])
for target,source in [(runtime/'TramGame.CanvasExtras.cs','TramGame.CanvasExtras.cs'),(root/'Tools/verify_extras.py','verify_extras.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.15.8 applied')
