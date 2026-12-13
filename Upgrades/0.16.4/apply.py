#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime';tests=root/'Assets/TramIO/Tests/Editor';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.16.3 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit(core/'ReplayCameraView.cs',[
 ('public readonly double X,Z,Size,Yaw;','public readonly double X,Z,Size,Yaw,Tilt;'),
 ('double size,double yaw){X=','double size,double yaw,double tilt=Pitch){Tilt=Clamp(tilt,50,90);X='),
 ('new ReplayCameraView(x,z,Size,Yaw);','new ReplayCameraView(x,z,Size,Yaw,Tilt);'),
 ('new ReplayCameraView(X,Z,Size*factor,Yaw);','new ReplayCameraView(X,Z,Size*factor,Yaw,Tilt);'),
 ('new ReplayCameraView(X,Z,Size,Yaw+degrees);','new ReplayCameraView(X,Z,Size,Yaw+degrees,Tilt);'),
 ('Math.Sin(Pitch*Math.PI/180)','Math.Sin(Tilt*Math.PI/180)'),
 ('  public static int NextSlot','''  public ReplayCameraView CycleTilt()=>new ReplayCameraView(X,Z,Size,Yaw,Tilt==75?50:Tilt==50?90:75);
  public ReplayCameraView Pinch(double u,double v,double nu,double nv,double oldDistance,double newDistance){if(oldDistance<=0||newDistance<=0)return this;var next=Zoom(Clamp(oldDistance/newDistance,.5,2));return next.Pan(nu-u*Size/next.Size,nv-v*Size/next.Size);}
  public static int NextSlot''')])
edit(runtime/'TramVisual.cs',[('  void OnDestroy(){','''  public void SetReplayWheelTravel(double distance){if(wheels==null)return;float angle=(float)((distance/WheelRadius*180/Math.PI)%360);foreach(var set in wheels)foreach(var wheel in set)wheel.localRotation=Quaternion.Euler(angle,0,0);}
  void OnDestroy(){''')])
edit(runtime/'TramGame.Replay3D.cs',[
 ('int replayMeshIndex=-1,','ReplayWheelTravel replayWheelTravel;int replayMeshIndex=-1,'),
 ('  void BuildReplay3D(){','  void BuildReplay3D(){\n   replayWheelTravel=new ReplayWheelTravel(replay.Frames);'),
 ('v.Pose(replay3dPaths[i],new Vector2(p.DX,p.DY),0);','v.Pose(replay3dPaths[i],new Vector2(p.DX,p.DY),0);v.SetReplayWheelTravel(replayWheelTravel.At(replayIndex,replayTime,i));'),
 ('UpdateReplayCamera();return','TickReplayPinch();UpdateReplayCamera();return'),
 ('replayMeshIndex=-1;replayPoseTime=float.NaN;','replayWheelTravel=null;ResetReplayPinch();replayMeshIndex=-1;replayPoseTime=float.NaN;')])
edit(runtime/'TramGame.ReplayCamera.cs',[
 ('UiText replayFollowLabel;','UiText replayFollowLabel,replayTiltLabel;'),
 ('Input.touchCount<2;','Input.touchCount<2&&!replayPinchBlock;'),
 ('void ResetReplayCamera(){replayCameraView','void ResetReplayCamera(){ResetReplayPinch();replayCameraView'),
 ('(float)ReplayCameraView.Pitch','(float)replayCameraView.Tilt'),
 ('},0,0,46,34,out _);','},0,0,40,34,out _);'),
 ('50,0,46,34,out _);','44,0,40,34,out _);'),
 ('100,0,66,34,out _);','88,0,56,34,out _);\n   ExtraButton(replayCameraControls,"Tilt","75°",()=>{if(ReplayCameraInput)replayCameraView=replayCameraView.CycleTilt();},148,0,52,34,out replayTiltLabel);'),
 ('170,0,136,34,out replayFollowLabel);','204,0,108,34,out replayFollowLabel);'),
 ('310,0,68,34,out _);','316,0,62,34,out _);'),
 ('if(!three)return;HudSet(replayFollowLabel','if(!three){ResetReplayPinch();return;}HudSet(replayTiltLabel,$"{replayCameraView.Tilt:0}°");HudSet(replayFollowLabel')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.16.3";','PlayerSettings.bundleVersion="0.16.4";')])
for target,source in [(core/'ReplayWheelTravel.cs','ReplayWheelTravel.cs'),(runtime/'ReplayPinch.cs','ReplayPinch.cs'),(tests/'ReplayMotionTests.cs','ReplayMotionTests.cs'),(root/'Tools/verify_motion.py','verify_motion.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.16.4 applied')
