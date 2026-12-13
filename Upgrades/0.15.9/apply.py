#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
runtime=root/'Assets/TramIO/Runtime';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.15.8 baseline: '+a)
  s=s.replace(a,b,1)
 changes[p]=s
edit(runtime/'TramGame.CanvasHud.cs',[('   TickCanvasExtras();','   TickCanvasExtras();\n   TickCanvasEditor();')])
edit(runtime/'TramGame.UI.cs',[('else if(mapEditor)DrawMapEditor(w,h);','else if(mapEditor){if(!CanvasEditorActive)DrawMapEditor(w,h);}'),('void OnDestroy(){DisposeCanvasExtras();','void OnDestroy(){DisposeCanvasEditor();DisposeCanvasExtras();'),('void OnApplicationFocus(bool focused){if(!focused&&session!=null)PauseGame();}','void OnApplicationFocus(bool focused){if(!focused){StopEditorStroke();if(session!=null)PauseGame();}}')])
edit(runtime/'TramGame.MapEditor.cs',[('void OpenMapEditor(){draftMask=','void OpenMapEditor(){StopEditorStroke();draftMask='),('void CloseMapEditor(){mapEditor=false;','void CloseMapEditor(){StopEditorStroke();mapEditor=false;')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.15.8";','PlayerSettings.bundleVersion="0.15.9";')])
for target,source in [(runtime/'TramGame.CanvasEditor.cs','TramGame.CanvasEditor.cs'),(root/'Tools/verify_editor.py','verify_editor.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.15.9 applied')
