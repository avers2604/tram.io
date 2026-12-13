#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
runtime=root/'Assets/TramIO/Runtime';core=root/'Assets/TramIO/Core';tests=root/'Assets/TramIO/Tests/Editor';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.16.1 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit(runtime/'TramGame.Replay.cs',[
 ('float replayTime; int replaySpeed=1,replayIndex=-1;','float replayTime,replaySpeed=1; int replayIndex=-1;'),
 ('  static string ReplayClock(float time){int seconds=(int)Math.Min(int.MaxValue,Math.Max(0d,time));return $"{seconds/60:00}:{seconds%60:00}";}','''  void SeekReplay(float time){if(replay==null)return;replayPlaying=false;replayTime=Mathf.Clamp(time,replay.Frames[0].Time,replay.Frames[replay.Frames.Length-1].Time);RefreshReplay();}
  void StepReplay(int direction){if(replay!=null)SeekReplay(ReplayTimeline.Step(replay.Frames,replayTime,direction));}
  void CycleReplaySpeed(){replaySpeed=ReplayTimeline.NextSpeed(replaySpeed);}
  string ReplayRateLabel=>"×"+replaySpeed.ToString("0.##",System.Globalization.CultureInfo.InvariantCulture);
  static string ReplayClock(float time)=>ReplayTimeline.Clock(time);'''),
 ('Mathf.Min(w-80,h-325)','Mathf.Min(350,Mathf.Min(w-80,h-385))'),
 ('if(value!=replayTime){replayTime=value;RefreshReplay();}','if(value!=replayTime)SeekReplay(value);'),
 ('{replayTime=first;RefreshReplay();}if(GUI.Button(new Rect(43+bw*2,yy,bw,43),$"×{replaySpeed}",secondary))replaySpeed=replaySpeed==4?1:replaySpeed*2;','SeekReplay(first);if(GUI.Button(new Rect(43+bw*2,yy,bw,43),ReplayRateLabel,secondary))CycleReplaySpeed();'),
 ('    if(first>0)GUI.Label(new Rect(35,yy+48,w-70,25),','    if(GUI.Button(new Rect(35,yy+48,(w-78)/2,36),"‹ Снимок",secondary))StepReplay(-1);if(GUI.Button(new Rect(39+(w-78)/2,yy+48,(w-78)/2,36),"Снимок ›",secondary))StepReplay(1);\n    if(first>0)GUI.Label(new Rect(35,yy+84,w-70,25),')])
edit(runtime/'TramGame.CanvasExtras.cs',[
 ('if(replaySyncing||replay==null)return;replayTime=v;RefreshReplay();','if(replaySyncing||replay==null)return;SeekReplay(v);'),
 ('()=>{if(replay!=null){replayTime=replay.Frames[0].Time;RefreshReplay();}}','()=>{if(replay!=null)SeekReplay(replay.Frames[0].Time);}'),
 ('()=>replaySpeed=replaySpeed==4?1:replaySpeed*2','CycleReplaySpeed'),
 ('replayTail=ExtraText(replayBody,"Tail","",13,592,30,TextAnchor.MiddleCenter);','ExtraButton(replayBody,"Previous snapshot","‹ Снимок",()=>StepReplay(-1),26,590,186,38,out _);ExtraButton(replayBody,"Next snapshot","Снимок ›",()=>StepReplay(1),218,590,186,38,out _);replayTail=ExtraText(replayBody,"Tail","",13,632,26,TextAnchor.MiddleCenter);'),
 ('HudSet(replaySpeedText,$"×{replaySpeed}");','HudSet(replaySpeedText,ReplayRateLabel);')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.16.1";','PlayerSettings.bundleVersion="0.16.2";')])
for target,source in [(core/'ReplayTimeline.cs','ReplayTimeline.cs'),(tests/'ReplayTimelineTests.cs','ReplayTimelineTests.cs'),(root/'Tools/verify_timeline.py','verify_timeline.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.16.2 applied')
