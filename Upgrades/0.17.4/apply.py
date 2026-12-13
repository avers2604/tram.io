#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime';tests=root/'Assets/TramIO/Tests/Editor';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.17.3 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit(core/'Replay.cs',[
 ('int n=board.Size;var cells=new byte[n*n];for(int y=0;y<n;y++)for(int x=0;x<n;x++){','int n=board.Size;var cells=new byte[n*n];FillCells(board,cells);return new ReplayFrame(time,cells,(ReplayRider[])riders.Clone());\n  }\n  internal static void FillCells(Board board,byte[] cells){int n=board.Size;for(int y=0;y<n;y++)for(int x=0;x<n;x++){'),
 ('}return new ReplayFrame(time,cells,(ReplayRider[])riders.Clone());','}')])
edit(runtime/'TramGame.Replay.cs',[
 ('ReplayBuffer recording;','ReplayRecorder recording;readonly ReplayRider[] replayCapturePoints=new ReplayRider[6];'),
 ('Observer?null:new ReplayBuffer()','Observer?null:new ReplayRecorder()'),
 ('var points=new ReplayRider[6];foreach(var r in riders)points[r.id-1]=new ReplayRider(r.pos.x,r.pos.y,r.alive);','Array.Clear(replayCapturePoints,0,replayCapturePoints.Length);foreach(var r in riders)replayCapturePoints[r.id-1]=new ReplayRider(r.pos.x,r.pos.y,r.alive);'),
 ('recording.Add(ReplayFrame.Capture(simulationTime,board,points))','recording.Capture(simulationTime,board,replayCapturePoints)'),
 ('recording.Frames()','recording.Finish()')])
edit(runtime/'TramGame.UI.cs',[('recording=null;ClearFeedback();','recording=null;recordedAppearance=null;recordedPalette=null;ClearFeedback();')])
edit(runtime/'TramGame.Replay3D.cs',[('replayTriangles.Clear();replayWheelTravel=null;','replayTriangles.Clear();replayVertices.TrimExcess();replayColors.TrimExcess();replayTriangles.TrimExcess();replayWheelTravel=null;')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.17.3";','PlayerSettings.bundleVersion="0.17.4";')])
for target,source in [(core/'ReplayRecorder.cs','ReplayRecorder.cs'),(tests/'ReplayRecorderTests.cs','ReplayRecorderTests.cs'),(root/'Tools/verify_memory.py','verify_memory.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.17.4 applied')
