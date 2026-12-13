#!/usr/bin/env python3
from pathlib import Path
import sys
root=Path(sys.argv[1]).resolve();here=Path(__file__).resolve().parent
core=root/'Assets/TramIO/Core';runtime=root/'Assets/TramIO/Runtime';tests=root/'Assets/TramIO/Tests/Editor';changes={}
def edit(p,pairs):
 s=p.read_text()
 for a,b in pairs:
  if s.count(a)!=1:raise SystemExit('Unexpected 0.16.4 baseline: '+a[:120])
  s=s.replace(a,b,1)
 changes[p]=s
edit(runtime/'TramGame.UI.cs',[
 ('Quaternion.Euler(72,0,0)','Quaternion.Euler(90,0,0)'),
 ('cam.orthographicSize=4.8f;','cam.orthographicSize=5.8f;'),
 ('cam.transform.position=new Vector3(5,6,-7);cam.transform.LookAt(new Vector3(0,.8f,0));','cam.transform.position=new Vector3(0,10,0);cam.transform.rotation=Quaternion.Euler(90,0,0);')])
edit(runtime/'TramGame.cs',[('new Vector3(p.x,32,p.y-10.4f)','new Vector3(p.x,32,p.y)')])
edit(runtime/'TramGame.Extended.cs',[('"Динамическая","Близкая","Широкая"','"Динамический","Близкий","Широкий"')])
for file in ['TramGame.Creative.cs','TramGame.CanvasPanels.cs']:
 edit(runtime/file,[('"Камера: "+CameraLabel()','"Масштаб: "+CameraLabel()')])
edit(core/'ReplayCameraView.cs',[
 ('Pitch=75','Pitch=90'),('public readonly double X,Z,Size,Yaw,Tilt;','public readonly double X,Z,Size;'),
 ('double size,double yaw,double tilt=Pitch){Tilt=Clamp(tilt,50,90);','double size){'),(';Yaw=(yaw%360+360)%360;',';'),
 ('new ReplayCameraView(48,48,52,0)','new ReplayCameraView(48,48,52)'),
 ('new ReplayCameraView(x,z,Size,Yaw,Tilt)','new ReplayCameraView(x,z,Size)'),('new ReplayCameraView(X,Z,Size*factor,Yaw,Tilt)','new ReplayCameraView(X,Z,Size*factor)'),
 ('  public ReplayCameraView Rotate(double degrees)=>new ReplayCameraView(X,Z,Size,Yaw+degrees,Tilt);\n',''),
 ('double a=Yaw*Math.PI/180;double s=Math.Sin(a),c=Math.Cos(a),vertical=v/Math.Sin(Tilt*Math.PI/180);return Focus(X-2*Size*(u*c+vertical*s),Z-2*Size*(-u*s+vertical*c));','return Focus(X-2*Size*u,Z-2*Size*v);'),
 ('  public ReplayCameraView CycleTilt()=>new ReplayCameraView(X,Z,Size,Yaw,Tilt==75?50:Tilt==50?90:75);\n','')])
edit(runtime/'TramGame.ReplayCamera.cs',[
 ('replayFollowLabel,replayTiltLabel','replayFollowLabel'),
 ('Quaternion.Euler((float)replayCameraView.Tilt,(float)replayCameraView.Yaw,0)','Quaternion.Euler(90,0,0)'),
 ('center-rotation*Vector3.forward*104','center+Vector3.up*104'),
 ('   ExtraButton(replayCameraControls,"Rotate","↻ 45°",()=>{if(ReplayCameraInput)replayCameraView=replayCameraView.Rotate(45);},88,0,56,34,out _);\n',''),
 ('   ExtraButton(replayCameraControls,"Tilt","75°",()=>{if(ReplayCameraInput)replayCameraView=replayCameraView.CycleTilt();},148,0,52,34,out replayTiltLabel);\n',''),
 ('204,0,108,34,out replayFollowLabel','88,0,202,34,out replayFollowLabel'),('316,0,62,34,out _','294,0,84,34,out _'),
 ('HudSet(replayTiltLabel,$"{replayCameraView.Tilt:0}°");','')])
edit(core/'ReplayPresentation.cs',[
 ('  public static float Height','''  // Only the visible kind determines replay mesh geometry and color.
  public static bool SameSurface(byte[] a,byte[] b){if(a==null||b==null||a.Length!=b.Length)return false;if(ReferenceEquals(a,b))return true;for(int i=0;i<a.Length;i++)if(a[i]!=b[i]&&Kind(a[i])!=Kind(b[i]))return false;return true;}
  public static float Height''')])
edit(runtime/'TramGame.Replay3D.cs',[
 ('new Vector3(48,100,21.2f);go.transform.localRotation=Quaternion.Euler(75,0,0)','new Vector3(48,104,48);go.transform.localRotation=Quaternion.Euler(90,0,0)'),
 ('if(replayMeshIndex!=replayIndex)RebuildReplayMesh();','if(replayMeshIndex!=replayIndex){if(replayMeshIndex<0||!ReplayPresentation.SameSurface(replay.Frames[replayMeshIndex].Cells,replay.Frames[replayIndex].Cells))RebuildReplayMesh();else replayMeshIndex=replayIndex;}')])
edit(runtime/'TerritoryRenderer.cs',[('    if(a>0&&a<=indices.Length','    if(a==0&&b==0&&c==0&&d==0)continue;\n    if(a>0&&a<=indices.Length')])
edit(tests/'ReplayCameraTests.cs',[
 ('[Test] public void DragRespectsCameraYaw(){var a=ReplayCameraView.Overview().Pan(.1,0);var b=ReplayCameraView.Overview().Rotate(90).Pan(.1,0);Assert.AreEqual(37.6,a.X,1e-8);Assert.AreEqual(48,a.Z,1e-8);Assert.AreEqual(48,b.X,1e-8);Assert.AreEqual(58.4,b.Z,1e-8);}','[Test] public void DragUsesFixedTopDownAxes(){var a=ReplayCameraView.Overview().Pan(.1,.1);Assert.AreEqual(37.6,a.X,1e-8);Assert.AreEqual(37.6,a.Z,1e-8);}'),
 ('[Test] public void RotationWraps(){Assert.AreEqual(315,ReplayCameraView.Overview().Rotate(-45).Yaw);Assert.AreEqual(0,ReplayCameraView.Overview().Rotate(720).Yaw);}','[Test] public void PitchIsFixed(){Assert.AreEqual(90,ReplayCameraView.Pitch);}')])
edit(tests/'ReplayMotionTests.cs',[
 ('[TestCase(50)][TestCase(75)][TestCase(90)] public void PinchKeepsAnchor(double tilt){var a=new ReplayCameraView(48,48,20,45,tilt);','[Test] public void PinchKeepsAnchor(){var a=new ReplayCameraView(48,48,20);'),
 ('[Test] public void TiltCyclesAndResetRestoresDefault(){var a=ReplayCameraView.Overview();Assert.AreEqual(50,a.CycleTilt().Tilt);Assert.AreEqual(90,a.CycleTilt().CycleTilt().Tilt);Assert.AreEqual(75,a.CycleTilt().CycleTilt().CycleTilt().Tilt);}','[Test] public void SurfaceReuseIgnoresOwnerUnderSameTrail(){Assert.IsTrue(ReplayPresentation.SameSurface(new byte[]{8,255},new byte[]{9,255}));Assert.IsFalse(ReplayPresentation.SameSurface(new byte[]{8},new byte[]{16}));Assert.IsFalse(ReplayPresentation.SameSurface(new byte[]{0},new byte[]{255}));Assert.IsFalse(ReplayPresentation.SameSurface(new byte[0],null));}')])
edit(root/'Tools/verify_camera.py',[
 ('for token in [\'Pan\',\'Zoom\',\'Rotate\',\'Focus\',\'NextSlot\']:','for token in [\'Pan\',\'Zoom\',\'Focus\',\'NextSlot\']:'),
 ('dx=-2*size*(u*math.cos(a)+v/math.sin(math.radians(75))*math.sin(a));dz=-2*size*(-u*math.sin(a)+v/math.sin(math.radians(75))*math.cos(a))','dx=-2*size*u;dz=-2*size*v'),
 ('(2*size)**2*(u*u+(v/math.sin(math.radians(75)))**2)','(2*size)**2*(u*u+v*v)')])
edit(root/'Tools/verify_motion.py',[('self.assertIn(\'CycleTilt()\',s)','self.assertIn(\'Quaternion.Euler(90,0,0)\',s)'),('yaw=rng.uniform(0,2*math.pi);pitch=math.radians(rng.choice([50,75,90]))','yaw=0;pitch=math.pi/2')])
edit(root/'Assets/TramIO/Editor/Setup.cs',[('PlayerSettings.bundleVersion="0.16.4";','PlayerSettings.bundleVersion="0.17.0";')])
for target,source in [(root/'Tools/verify_topdown.py','verify_topdown.py')]:
 if target.exists() or not target.parent.is_dir():raise SystemExit('Conflict or missing baseline: '+str(target))
 changes[target]=(here/source).read_text()
for p,s in changes.items():p.write_text(s)
print('0.17.0 applied')
