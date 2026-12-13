#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
runtime=root/'Assets/TramIO/Runtime';core=root/'Assets/TramIO/Core';tests=root/'Assets/TramIO/Tests/Editor';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.16.0 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit(runtime/'TramGame.Replay3D.cs',[('    return Time.frameCount>=replayReadyFrame;','    UpdateReplayCamera();return Time.frameCount>=replayReadyFrame;')])
edit(runtime/'TramGame.Replay.cs',[('CloseReplay();replay3dWanted=true;','CloseReplay();ResetReplayCamera();replay3dWanted=true;'),('void CloseReplay(){DisposeReplay3D();','void CloseReplay(){ResetReplayCamera();DisposeReplay3D();')])
edit(runtime/'TramGame.CanvasExtras.cs',[
 ('HudPlace(replayMapRect,40,100,350,350);','HudPlace(replayMapRect,55,100,320,320);'),
 ('replayTimeText=ExtraText(replayBody,','BuildReplayCameraControls();replayTimeText=ExtraText(replayBody,'),
 ('bool three=UpdateReplay3D();','bool three=UpdateReplay3D();RefreshReplayCameraControls(three);'),
 ('r.X/N*350-4,0,342','r.X/N*320-4,0,312'),('(1-r.Y/N)*350-4,0,342','(1-r.Y/N)*320-4,0,312')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.16.0";','PlayerSettings.bundleVersion="0.16.1";')])
for target,source in [(core/'ReplayCameraView.cs','ReplayCameraView.cs'),(runtime/'TramGame.ReplayCamera.cs','TramGame.ReplayCamera.cs'),(tests/'ReplayCameraTests.cs','ReplayCameraTests.cs'),(root/'Tools/verify_camera.py','verify_camera.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.16.1 applied')
