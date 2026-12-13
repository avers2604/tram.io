#!/usr/bin/env python3
from pathlib import Path
import sys,json
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
runtime=root/'Assets/TramIO/Runtime';core=root/'Assets/TramIO/Core';tests=root/'Assets/TramIO/Tests/Editor';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.15.4 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit(runtime/'TramGame.UI.cs',[('else if(board!=null){DrawModernHud(w,h);','else if(board!=null&&!CanvasHudActive){DrawModernHud(w,h);'),('void OnDestroy(){DisposeAtlas();','void OnDestroy(){DisposeCanvasHud();DisposeAtlas();'),('safe.yMax-178*scale&&point.y>safe.yMin+164*scale','safe.yMax-HudLayout.TopReserved*scale&&point.y>safe.yMin+HudLayout.BottomReserved*scale')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.15.4";','PlayerSettings.bundleVersion="0.15.5";')])
for p in [root/'Packages/manifest.json',runtime/'TramIO.Runtime.asmdef']:
 d=json.loads(p.read_text())
 if p.name=='manifest.json':
  if 'com.unity.ugui' in d['dependencies']:raise SystemExit('Unexpected existing uGUI')
  d['dependencies']['com.unity.ugui']='2.0.0'
 else:
  if 'UnityEngine.UI' in d['references']:raise SystemExit('Unexpected existing UI reference')
  d['references'].append('UnityEngine.UI')
 changes[p]=json.dumps(d,indent=2)+'\n'
for target,source in [(core/'HudLayout.cs','HudLayout.cs'),(runtime/'TramGame.CanvasHud.cs','TramGame.CanvasHud.cs'),(tests/'HudLayoutTests.cs','HudLayoutTests.cs'),(root/'Tools/verify_layout.py','verify_layout.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.15.5 applied')
