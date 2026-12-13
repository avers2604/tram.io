#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime';tests=root/'Assets/TramIO/Tests/Editor';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.17.0 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit(runtime/'TramIO.Runtime.asmdef',[('"UnityEngine.UI"','"UnityEngine.UI",\n    "Unity.RenderPipelines.Universal.Runtime"')])
edit(runtime/'TramGame.cs',[('SetupEnvironment(); ShowGarage();','SetupEnvironment(); LoadQuality(); ShowGarage();'),('void Update(){if(session==null)return;','void Update(){if(session==null)return;TickQuality();')])
edit(runtime/'TramGame.UI.cs',[('void OnDestroy(){DisposeCanvasEditor();','void OnDestroy(){RestoreQuality();DisposeCanvasEditor();')])
edit(runtime/'TramGame.CanvasPanels.cs',[('PanelButton("Back",r,"Назад",()=>creativePanel=false,26,704,378,48);','qualityLabel=PanelButton("Graphics",r,QualityLabel(),CycleQuality,26,598,378,44).GetComponentInChildren<UiText>();PanelButton("Back",r,"Назад",()=>creativePanel=false,26,704,378,48);'),('HudSet(settingsModeText,ModeLabel());','HudSet(qualityLabel,QualityLabel());HudSet(settingsModeText,ModeLabel());')])
edit(runtime/'TramGame.Creative.cs',[('if(GUI.Button(new Rect(x,y,bw,42),"Повтор последнего матча",secondary))OpenReplay();','if(GUI.Button(new Rect(x,y,bw,42),"Повтор последнего матча",secondary))OpenReplay();y+=49;\n    if(GUI.Button(new Rect(x,y,bw,42),QualityLabel(),secondary))CycleQuality();')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.17.0";','PlayerSettings.bundleVersion="0.17.1";')])
for target,source in [(core/'AdaptiveQuality.cs','AdaptiveQuality.cs'),(runtime/'TramGame.Quality.cs','TramGame.Quality.cs'),(tests/'AdaptiveQualityTests.cs','AdaptiveQualityTests.cs'),(root/'Tools/verify_quality.py','verify_quality.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.17.1 applied')
