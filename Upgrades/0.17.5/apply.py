#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime';tests=root/'Assets/TramIO/Tests/Editor';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.17.4 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit(runtime/'TramGame.cs',[('TickQuality();if(session.Mode','TickQuality();TickDiagnostics();if(session.Mode')])
edit(runtime/'TramGame.Energy.cs',[('void SuspendEnergy(){','void SuspendEnergy(){ResetDiagnostics();'),('void ResumeEnergy(){','void ResumeEnergy(){ResetDiagnostics();')])
edit(runtime/'TramGame.CanvasHud.cs',[('   TickCanvasEditor();','   TickCanvasEditor();\n   TickDiagnosticsCanvas();')])
edit(runtime/'TramGame.CanvasPanels.cs',[('PanelButton("Back",r,"Назад",()=>creativePanel=false,26,704,378,48);','diagnosticsButton=PanelButton("Diagnostics",r,DiagnosticsLabel(),ToggleDiagnostics,26,650,378,44).GetComponentInChildren<UiText>();PanelButton("Back",r,"Назад",()=>creativePanel=false,26,704,378,48);'),('HudSet(qualityLabel,QualityLabel());','HudSet(diagnosticsButton,DiagnosticsLabel());HudSet(qualityLabel,QualityLabel());')])
edit(runtime/'TramGame.UI.cs',[('void OnDestroy(){RestoreQuality();','void OnDestroy(){DisposeDiagnostics();RestoreQuality();')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.17.4";','PlayerSettings.bundleVersion="0.17.5";')])
for target,source in [(core/'FrameDiagnostics.cs','FrameDiagnostics.cs'),(runtime/'TramGame.Diagnostics.cs','TramGame.Diagnostics.cs'),(tests/'FrameDiagnosticsTests.cs','FrameDiagnosticsTests.cs'),(root/'Tools/verify_diagnostics.py','verify_diagnostics.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.17.5 applied')
