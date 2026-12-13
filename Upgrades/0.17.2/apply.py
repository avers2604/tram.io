#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime';tests=root/'Assets/TramIO/Tests/Editor';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.17.1 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit(runtime/'TramGame.cs',[
 ('void Start(){Application.targetFrameRate=30;','void Start(){InitEnergy();Application.targetFrameRate=30;'),
 ('if(session==null)return;TickQuality();','if(session==null)return;if(!TickEnergy())return;TickQuality();'),
 ('session.Finish();Application.targetFrameRate=30;','session.Finish();ApplyFrameBudget();')])
edit(runtime/'TramGame.UI.cs',[
 ('session.Garage();Application.targetFrameRate=30;','session.Garage();ApplyFrameBudget();'),
 ('HideAtlasRelief();Application.targetFrameRate=60;','HideAtlasRelief();ApplyFrameBudget();'),
 ('clock.Reset();Application.targetFrameRate=30;','clock.Reset();ApplyFrameBudget();'),
 ('clock.Reset();Application.targetFrameRate=60;','clock.Reset();ApplyFrameBudget();'),
 ('void OnApplicationPause(bool paused){if(paused&&session!=null){PauseGame();PlayerPrefs.Save();}}','void OnApplicationPause(bool paused){energyPaused=paused;if(paused){SuspendEnergy();PlayerPrefs.Save();}else ResumeEnergy();}'),
 ('void OnApplicationFocus(bool focused){if(!focused){StopEditorStroke();if(session!=null)PauseGame();}}','void OnApplicationFocus(bool focused){if(!focused)SuspendEnergy();else ResumeEnergy();}'),
 ('if(session==null)return;var safe=SafeScreen();','if(session==null||!EnergyActive)return;var safe=SafeScreen();')])
edit(runtime/'TramGame.CanvasHud.cs',[('void LateUpdate(){','void LateUpdate(){\n   if(!EnergyActive)return;'),('r.id==watched.id?Color.white:Palette[r.id]','r.id==watched.id?Color.white:(Color)Palette[r.id]')])
edit(runtime/'TramGame.Replay3D.cs',[
 ('void BuildReplay3D(){','void BuildReplay3D(){\n   replayRenderGate.Invalidate();'),
 ('replay3dRoot.SetActive(true);replayReadyFrame','replay3dRoot.SetActive(true);replayRenderGate.Invalidate();replayReadyFrame'),
 ('if(!replay3dTarget.IsCreated()){','if(!replay3dTarget.IsCreated()){replayRenderGate.Invalidate();'),
 ('TickReplayPinch();UpdateReplayCamera();return','TickReplayPinch();UpdateReplayCamera();replay3dCamera.enabled=replayRenderGate.Request(Time.frameCount,replayIndex,replayTime,(float)replayCameraView.X,(float)replayCameraView.Z,(float)replayCameraView.Size,EffectiveQuality);return'),
 ('void DisposeReplay3D(){','void DisposeReplay3D(){replayRenderGate.Invalidate();')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.17.1";','PlayerSettings.bundleVersion="0.17.2";')])
for target,source in [(core/'EnergyPolicy.cs','EnergyPolicy.cs'),(runtime/'TramGame.Energy.cs','TramGame.Energy.cs'),(tests/'EnergyPolicyTests.cs','EnergyPolicyTests.cs'),(root/'Tools/verify_energy.py','verify_energy.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.17.2 applied')
