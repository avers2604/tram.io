using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace TramIO {
 public sealed partial class TramGame {
  const int ReplayLayer=29;const float ReplayOffset=10000;
  bool replay3dWanted=true,replay3dUnavailable;GameObject replay3dRoot;Camera replay3dCamera;Mesh replay3dMesh;Material replay3dMaterial;RenderTexture replay3dTarget;
  readonly TramVisual[] replay3dTrams=new TramVisual[6];readonly MotionHistory[] replay3dPaths=new MotionHistory[6];
  readonly List<Vector3> replayVertices=new List<Vector3>();readonly List<Color> replayColors=new List<Color>();readonly List<int> replayTriangles=new List<int>();
  ReplayWheelTravel replayWheelTravel;int replayMeshIndex=-1,replayReadyFrame;float replayPoseTime=float.NaN;
  void BuildReplay3D(){
   replayRenderGate.Invalidate();
   replayWheelTravel=new ReplayWheelTravel(replay.Frames);
   var shader=Resources.Load<Shader>("AtlasVertexColor");if(!shader||!shader.isSupported)throw new InvalidOperationException("Replay shader unavailable");
   replay3dRoot=new GameObject("Replay stage");replay3dRoot.transform.position=new Vector3(ReplayOffset,0,ReplayOffset);replay3dRoot.layer=ReplayLayer;
   var surface=new GameObject("Recorded territory");surface.layer=ReplayLayer;surface.transform.SetParent(replay3dRoot.transform,false);replay3dMesh=new Mesh{name="Replay territory",indexFormat=IndexFormat.UInt32};replay3dMesh.MarkDynamic();surface.AddComponent<MeshFilter>().sharedMesh=replay3dMesh;replay3dMaterial=new Material(shader);var renderer=surface.AddComponent<MeshRenderer>();renderer.sharedMaterial=replay3dMaterial;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
   for(int i=0;i<6;i++){var g=new GameObject("Replay tram "+i);g.transform.SetParent(replay3dRoot.transform,false);var v=g.AddComponent<TramVisual>();replay3dTrams[i]=v;Color color=Unpack(replay.Palette[i+1]);var appearance=replay.AppearanceAt(i);v.Build(TramCatalog.Get(appearance.Model),Unpack(appearance.Body),Mat,color);foreach(var child in g.GetComponentsInChildren<Transform>(true))child.gameObject.layer=ReplayLayer;replay3dPaths[i]=new MotionHistory(32);}
   var go=new GameObject("Replay camera");go.transform.SetParent(replay3dRoot.transform,false);replay3dCamera=go.AddComponent<Camera>();replay3dCamera.enabled=false;replay3dCamera.orthographic=true;replay3dCamera.orthographicSize=52;replay3dCamera.aspect=1;replay3dCamera.cullingMask=1<<ReplayLayer;replay3dCamera.clearFlags=CameraClearFlags.SolidColor;replay3dCamera.backgroundColor=new Color(.21f,.23f,.30f);replay3dCamera.nearClipPlane=.1f;replay3dCamera.farClipPlane=220;replay3dCamera.allowHDR=false;replay3dCamera.allowMSAA=false;replay3dCamera.depth=-9;go.transform.localPosition=new Vector3(48,104,48);go.transform.localRotation=Quaternion.Euler(90,0,0);
   replay3dTarget=new RenderTexture(512,512,24,RenderTextureFormat.ARGB32){name="Replay preview",antiAliasing=1,filterMode=FilterMode.Bilinear};if(!replay3dTarget.Create())throw new InvalidOperationException("Replay RenderTexture unavailable");replay3dCamera.targetTexture=replay3dTarget;replay3dCamera.enabled=true;replayReadyFrame=Time.frameCount+1;
  }
  Color ReplaySurfaceColor(int kind)=>kind<=6?(Color)Unpack(replay.Palette[kind]):Color.Lerp(Unpack(replay.Palette[kind-6]),Color.white,.3f);
  void RebuildReplayMesh(){
   replayVertices.Clear();replayColors.Clear();replayTriangles.Clear();
   void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color color){int i=replayVertices.Count;replayVertices.Add(a);replayVertices.Add(b);replayVertices.Add(c);replayVertices.Add(d);for(int j=0;j<4;j++)replayColors.Add(color);replayTriangles.Add(i);replayTriangles.Add(i+1);replayTriangles.Add(i+2);replayTriangles.Add(i);replayTriangles.Add(i+2);replayTriangles.Add(i+3);}
   ReplayPresentation.Visit(replay.Frames[replayIndex].Cells,N,N,p=>{float h=ReplayPresentation.Height(p.Kind);Color color=ReplaySurfaceColor(p.Kind);var a=new Vector3(p.X,h,p.Y);var b=new Vector3(p.EndX,h,p.EndY);if(p.Wall){float bottom=ReplayPresentation.Height(p.Neighbor);Quad(a,b,new Vector3(b.x,bottom,b.z),new Vector3(a.x,bottom,a.z),Color.Lerp(color,Color.black,.30f));}else Quad(a,new Vector3(a.x,h,b.z),b,new Vector3(b.x,h,a.z),color);});
   replay3dMesh.Clear();replay3dMesh.SetVertices(replayVertices);replay3dMesh.SetColors(replayColors);replay3dMesh.SetTriangles(replayTriangles,0);replay3dMesh.RecalculateBounds();replayMeshIndex=replayIndex;
  }
  bool UpdateReplay3D(){
   if(!replay3dWanted||replay3dUnavailable||replay==null||replayIndex<0){if(replay3dRoot)replay3dRoot.SetActive(false);return false;}
   try{
    if(!replay3dRoot)BuildReplay3D();else if(!replay3dRoot.activeSelf){replay3dRoot.SetActive(true);replayRenderGate.Invalidate();replayReadyFrame=Time.frameCount+1;}
    if(!replay3dTarget.IsCreated()){replayRenderGate.Invalidate();if(!replay3dTarget.Create())throw new InvalidOperationException("Replay target lost");replayReadyFrame=Time.frameCount+1;}
    if(replayMeshIndex!=replayIndex){if(replayMeshIndex<0||!ReplayPresentation.SameSurface(replay.Frames[replayMeshIndex].Cells,replay.Frames[replayIndex].Cells))RebuildReplayMesh();else replayMeshIndex=replayIndex;}
    if(replayPoseTime!=replayTime){for(int i=0;i<6;i++){var v=replay3dTrams[i];var p=ReplayPresentation.Pose(replay.Frames,replayIndex,replayTime,i,replay3dPaths[i],ReplayOffset,ReplayOffset);v.gameObject.SetActive(p.Alive);if(!p.Alive)continue;v.transform.localPosition=new Vector3(p.X,.28f,p.Y);v.Pose(replay3dPaths[i],new Vector2(p.DX,p.DY),0);v.SetReplayWheelTravel(replayWheelTravel.At(replayIndex,replayTime,i));}replayPoseTime=replayTime;}
    TickReplayPinch();UpdateReplayCamera();replay3dCamera.enabled=replayRenderGate.Request(Time.frameCount,replayIndex,replayTime,(float)replayCameraView.X,(float)replayCameraView.Z,(float)replayCameraView.Size,EffectiveQuality);return Time.frameCount>=replayReadyFrame;
   }catch(Exception e){Debug.LogWarning("Tram.io 3D replay fallback: "+e.Message);DisposeReplay3D();replay3dUnavailable=true;return false;}
  }
  void DisposeReplay3D(){replayRenderGate.Invalidate();if(replay3dCamera){replay3dCamera.enabled=false;replay3dCamera.targetTexture=null;}if(replay3dRoot){replay3dRoot.SetActive(false);Destroy(replay3dRoot);}if(replay3dMesh)Destroy(replay3dMesh);if(replay3dMaterial)Destroy(replay3dMaterial);if(replay3dTarget){replay3dTarget.Release();Destroy(replay3dTarget);}replay3dRoot=null;replay3dCamera=null;replay3dMesh=null;replay3dMaterial=null;replay3dTarget=null;for(int i=0;i<6;i++){replay3dTrams[i]=null;replay3dPaths[i]=null;}replayVertices.Clear();replayColors.Clear();replayTriangles.Clear();replayVertices.TrimExcess();replayColors.TrimExcess();replayTriangles.TrimExcess();replayWheelTravel=null;ResetReplayPinch();replayMeshIndex=-1;replayPoseTime=float.NaN;}
 }
}
