using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace TramIO {
 public sealed partial class TramGame {
  const int AtlasLayer=30;
  GameObject atlasReliefRoot;Camera atlasReliefCamera;Mesh atlasReliefMesh;Material atlasReliefMaterial;RenderTexture atlasReliefTarget;
  int atlasReliefSource,atlasReliefReadyFrame,atlasMainMask;bool atlasMainMaskSaved,atlasReliefUnavailable;
  bool atlasLaunching;float atlasFlightElapsed;AtlasView atlasFlightStart,atlasFlightEnd;
  const float AtlasFlightSeconds=.75f;
  void BuildAtlasReliefMesh(){
   var vertices=new List<Vector3>();var colors=new List<Color>();var indices=new List<int>();
   void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color color){int i=vertices.Count;vertices.Add(a);vertices.Add(b);vertices.Add(c);vertices.Add(d);for(int j=0;j<4;j++)colors.Add(color);indices.Add(i);indices.Add(i+1);indices.Add(i+2);indices.Add(i);indices.Add(i+2);indices.Add(i+3);}
   AtlasReliefLayout.Visit(atlasCountryRaster,360,180,p=>{
    float x=p.X0-180,z=p.Y0-90,xx=p.X1-180,zz=p.Y1-90;
    Color land=atlasCountryFlags[p.Id]?new Color(.25f,.76f,.30f):new Color(.95f,.98f,.92f);
    if(p.Kind==AtlasReliefLayout.Top){Quad(new Vector3(x,0,z),new Vector3(x,0,zz),new Vector3(xx,0,zz),new Vector3(xx,0,z),land);return;}
    if(p.Kind==AtlasReliefLayout.Coast){var a=new Vector3(x,0,z);var b=new Vector3(xx,0,zz);var offset=new Vector3(.35f,-.8f,-.65f);Quad(a,b,b+offset,a+offset,Color.Lerp(land,new Color(.13f,.48f,.64f),.65f));return;}
    const float line=.055f;float dx=x==xx?line:0,dz=z==zz?line:0;
    Quad(new Vector3(x-dx,.03f,z-dz),new Vector3(xx-dx,.03f,zz-dz),new Vector3(xx+dx,.03f,zz+dz),new Vector3(x+dx,.03f,z+dz),new Color(.99f,1,.98f));
   });
   atlasReliefMesh.Clear();atlasReliefMesh.SetVertices(vertices);atlasReliefMesh.SetColors(colors);atlasReliefMesh.SetTriangles(indices,0);atlasReliefMesh.RecalculateBounds();atlasReliefSource=atlasWorld.GetInstanceID();
  }
  bool PrepareAtlasRelief(){
   if(atlasReliefUnavailable||!atlasWorld||atlasCountryRaster==null||!atlasViewReady)return false;
   if(!atlasReliefRoot){
    var shader=Resources.Load<Shader>("AtlasVertexColor");if(!shader||!shader.isSupported){atlasReliefUnavailable=true;return false;}
    atlasReliefRoot=new GameObject("Atlas relief scene");atlasReliefRoot.transform.position=new Vector3(10000,0,10000);
    var land=new GameObject("Country relief mesh");land.layer=AtlasLayer;land.transform.SetParent(atlasReliefRoot.transform,false);
    atlasReliefMesh=new Mesh{name="Atlas relief",indexFormat=IndexFormat.UInt32};land.AddComponent<MeshFilter>().sharedMesh=atlasReliefMesh;
    atlasReliefMaterial=new Material(shader);var renderer=land.AddComponent<MeshRenderer>();renderer.sharedMaterial=atlasReliefMaterial;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
    var cameraObject=new GameObject("Atlas camera");cameraObject.transform.SetParent(atlasReliefRoot.transform,false);atlasReliefCamera=cameraObject.AddComponent<Camera>();atlasReliefCamera.enabled=false;atlasReliefCamera.orthographic=true;atlasReliefCamera.clearFlags=CameraClearFlags.SolidColor;atlasReliefCamera.backgroundColor=new Color(.14f,.67f,.91f);atlasReliefCamera.cullingMask=1<<AtlasLayer;atlasReliefCamera.nearClipPlane=.1f;atlasReliefCamera.farClipPlane=50;atlasReliefCamera.allowHDR=false;atlasReliefCamera.allowMSAA=false;atlasReliefCamera.depth=-10;atlasReliefCamera.transform.localRotation=Quaternion.Euler(90,0,0);
   }
   if(atlasReliefSource!=atlasWorld.GetInstanceID())BuildAtlasReliefMesh();
   int height=Mathf.RoundToInt(640/(float)atlasView.Aspect);
   if(!atlasReliefTarget||atlasReliefTarget.height!=height||!atlasReliefTarget.IsCreated()){
    atlasReliefCamera.targetTexture=null;if(atlasReliefTarget){atlasReliefTarget.Release();Destroy(atlasReliefTarget);}atlasReliefTarget=new RenderTexture(640,height,24,RenderTextureFormat.ARGB32){name="Atlas preview",antiAliasing=1,filterMode=FilterMode.Bilinear};
    if(!atlasReliefTarget.Create()){atlasReliefUnavailable=true;HideAtlasRelief();return false;}atlasReliefCamera.targetTexture=atlasReliefTarget;atlasReliefReadyFrame=Time.frameCount+1;
   }
   if(!atlasMainMaskSaved&&cam){atlasMainMask=cam.cullingMask;cam.cullingMask&=~(1<<AtlasLayer);atlasMainMaskSaved=true;atlasReliefReadyFrame=Time.frameCount+1;}
   atlasReliefRoot.SetActive(true);atlasReliefCamera.enabled=true;atlasReliefCamera.aspect=(float)atlasView.Aspect;atlasReliefCamera.orthographicSize=(float)atlasView.Height*.5f;atlasReliefCamera.transform.localPosition=new Vector3((float)atlasView.CenterLon,20,(float)atlasView.CenterLat);return Time.frameCount>=atlasReliefReadyFrame;
  }
  void HideAtlasRelief(){if(atlasReliefRoot)atlasReliefRoot.SetActive(false);if(atlasMainMaskSaved){if(cam)cam.cullingMask=atlasMainMask;atlasMainMaskSaved=false;}}
  void DisposeAtlasRelief(){HideAtlasRelief();if(atlasReliefCamera)atlasReliefCamera.targetTexture=null;if(atlasReliefTarget){atlasReliefTarget.Release();Destroy(atlasReliefTarget);}if(atlasReliefRoot)Destroy(atlasReliefRoot);if(atlasReliefMesh)Destroy(atlasReliefMesh);if(atlasReliefMaterial)Destroy(atlasReliefMaterial);}
  void DrawAtlasSurface(Rect bounds){if(PrepareAtlasRelief())GUI.DrawTexture(bounds,atlasReliefTarget,ScaleMode.StretchToFill);else GUI.DrawTextureWithTexCoords(bounds,atlasWorld,new Rect((float)((atlasView.West+180)/360),(float)((atlasView.South+90)/180),(float)(atlasView.Width/360),(float)(atlasView.Height/180)));}
  void StartAtlasMatch(){
   if(atlasLaunching)return;
   if(!atlasOther&&!customActive&&atlasViewReady){for(int region=0;region<ArenaAtlas.RegionCount;region++)foreach(var pin in ArenaAtlas.Pins(region))if(pin.Shape==arenaShape){FocusAtlasRegion(region);atlasFlightStart=atlasView;atlasFlightEnd=atlasView.Focus(pin.Lon,pin.Lat,System.Math.Min(24,atlasView.Height*.4));atlasFlightElapsed=0;atlasLaunching=true;ResetAtlasTouch();if(!CanvasAtlasActive)GUIUtility.hotControl=0;return;}}
   atlasPanel=false;HideAtlasRelief();BeginMatch();
  }
  void CancelAtlasFlight(){atlasLaunching=false;atlasTarget=atlasView;atlasFlightElapsed=0;}
  void TickAtlasFlight(){
   if(!Application.isFocused)return;if(Input.GetKeyDown(KeyCode.Escape)){CancelAtlasFlight();return;}
   atlasFlightElapsed+=Time.unscaledDeltaTime;atlasView=atlasTarget=atlasFlightStart.Flight(atlasFlightEnd,atlasFlightElapsed/AtlasFlightSeconds);
   if(atlasFlightElapsed>=AtlasFlightSeconds){atlasLaunching=false;atlasPanel=false;HideAtlasRelief();BeginMatch();}
  }
 }
}
