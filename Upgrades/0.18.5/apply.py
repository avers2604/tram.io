#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent;changes={}
def edit(path,pairs):
 p=root/path;s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.18.4 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit('Assets/TramIO/Runtime/TramGame.Diagnostics.cs',[
 ('void ResetDiagnostics(){diagnostics.Reset();','void ResetDiagnostics(){ResetProfileTiming();diagnostics.Reset();'),
 ('diagnosticsEnabled=!diagnosticsEnabled;PlayerPrefs.SetInt','diagnosticsEnabled=!diagnosticsEnabled;if(diagnosticsEnabled&&profileHistory!=null)profileHistory.Clear();PlayerPrefs.SetInt'),
 ('if(!diagnosticsEnabled)return;int budget=Application.targetFrameRate;','if(!diagnosticsEnabled)return;if(!session.IsRunning){if(diagnosticBudget!=-1)ResetDiagnostics();return;}int budget=Application.targetFrameRate;'),
 ('if(!diagnostics.Sample(Time.unscaledDeltaTime,out var report))return;','CaptureProfileTiming();if(!diagnostics.Sample(Time.unscaledDeltaTime,out var report))return;'),
 ('lastCollections=gc;diagnosticReport=','lastCollections=gc;long unity=Profiler.GetTotalAllocatedMemoryLong(),managed=GC.GetTotalMemory(false);diagnosticReport='),
 ('DiagnosticMemory(Profiler.GetTotalAllocatedMemoryLong())','DiagnosticMemory(unity)'),
 ('DiagnosticMemory(GC.GetTotalMemory(false))','DiagnosticMemory(managed)'),
 ('{ThermalLabel(thermalStatus)}";}','{ThermalLabel(thermalStatus)}"+StoreProfileSample(report,budget,unity,managed,delta);}'),
 ('HudPlace(diagnosticsText.rectTransform,8,2,374,60);','HudPlace(diagnosticsText.rectTransform,8,2,374,76);'),
 ('h-HudLayout.BottomReserved-68,390,64','h-HudLayout.BottomReserved-84,390,80')])
edit('Assets/TramIO/Runtime/TramGame.CanvasPanels.cs',[('PanelButton("Replay",r,"Повтор последнего матча",OpenReplay,26,553,378,37);','PanelButton("Replay",r,"Повтор матча",OpenReplay,26,553,186,37);PanelButton("Profile report",r,"Отчёт FPS",CopyProfileReport,218,553,186,37);')])
edit('Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.18.4";','PlayerSettings.bundleVersion="0.18.5";')])
for target,source in [('Assets/TramIO/Core/ProfileHistory.cs','ProfileHistory.cs'),('Assets/TramIO/Runtime/TramGame.Profile.cs','TramGame.Profile.cs'),('Assets/TramIO/Tests/Editor/ProfileHistoryTests.cs','ProfileHistoryTests.cs')]:
 p=root/target
 if p.exists() or not p.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(p))
 changes[p]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.18.5 applied')
