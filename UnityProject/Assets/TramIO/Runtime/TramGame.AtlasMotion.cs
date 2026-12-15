using UnityEngine;
namespace TramIO {
 public sealed partial class TramGame {
  AtlasView atlasView,atlasTarget;bool atlasViewReady;Vector2 atlasDragPrevious;Texture2D atlasMarker;GUIStyle atlasMarkerLabel;
  void RestoreAtlasRegion(){ResetAtlasTouch();atlasRegion=Mathf.Clamp(PlayerPrefs.GetInt("tramio.atlas.region",0),0,ArenaAtlas.RegionCount-1);atlasViewReady=false;}
  void FocusAtlasRegion(int region){atlasRegion=region;PlayerPrefs.SetInt("tramio.atlas.region",region);PlayerPrefs.Save();if(atlasViewReady)atlasTarget=AtlasView.Fit(ArenaAtlas.Bounds(region),atlasTarget.Aspect);}
  void TickAtlas(){if(!atlasPanel||atlasOther){ResetAtlasTouch();HideAtlasRelief();return;}if(atlasLaunching)TickAtlasFlight();else{TickAtlasTouch();if(atlasViewReady&&!atlasPinching)atlasView=atlasView.Blend(atlasTarget,Time.unscaledDeltaTime);}if(atlasPanel&&atlasViewReady)PrepareAtlasRelief();}
  static float LandSample(byte[] data,float u,float v){
   float fx=u*180-.5f,fy=v*90-.5f;int x=Mathf.FloorToInt(fx),y=Mathf.FloorToInt(fy);float tx=fx-x,ty=fy-y;
   return Mathf.Lerp(Mathf.Lerp(LandCell(data,x,y),LandCell(data,x+1,y),tx),Mathf.Lerp(LandCell(data,x,y+1),LandCell(data,x+1,y+1),tx),ty);
  }
  static float LandCell(byte[] data,int x,int y){x=(x%180+180)%180;y=Mathf.Clamp(y,0,89);int i=y*180+x;return (data[i>>3]&(1<<(i&7)))!=0?1:0;}
  static Texture2D ReliefAtlas(byte[] data){
   const int w=720,h=360;var pixels=new Color32[w*h];var sea=new Color(.14f,.67f,.91f);var land=new Color(.95f,.98f,.92f);var shade=new Color(.13f,.48f,.64f);var edge=new Color(.66f,.79f,.70f);
   for(int y=0;y<h;y++)for(int x=0;x<w;x++){float u=(x+.5f)/w,v=(y+.5f)/h;float a=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.37f,.63f,LandSample(data,u,v)));float b=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.37f,.63f,LandSample(data,u-2f/w,v+3f/h)));float inner=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.40f,.72f,LandSample(data,u,v+2f/h)));pixels[y*w+x]=Color.Lerp(Color.Lerp(sea,shade,b*.55f),Color.Lerp(edge,land,inner),a);}
   var t=new Texture2D(w,h,TextureFormat.RGBA32,false);t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;t.SetPixels32(pixels);t.Apply(false,true);return t;
  }
  static bool MarkerInside(float x,float y){float dx=x-.5f,dy=(y-.66f)*64f/48f;return dx*dx+dy*dy<=.41f*.41f||(y>=.07f&&y<=.67f&&Mathf.Abs(dx)<=(y-.07f)*.69f);}
  void EnsureMarker(){if(atlasMarker)return;const int w=48,h=64;var p=new Color32[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++){float u=(x+.5f)/w,v=(y+.5f)/h;if(MarkerInside(u,v)){bool rim=!MarkerInside(u-1f/w,v)||!MarkerInside(u+1f/w,v)||!MarkerInside(u,v-1f/h)||!MarkerInside(u,v+1f/h);p[y*w+x]=rim?new Color32(48,57,76,255):new Color32(255,255,255,255);}else p[y*w+x]=new Color32(0,0,0,0);}atlasMarker=new Texture2D(w,h,TextureFormat.RGBA32,false);atlasMarker.filterMode=FilterMode.Bilinear;atlasMarker.wrapMode=TextureWrapMode.Clamp;atlasMarker.SetPixels32(p);atlasMarker.Apply(false,true);atlasMarkerLabel=Text(15,Ink,FontStyle.Bold,TextAnchor.MiddleCenter);}
  void DrawMovingAtlas(Rect area){
   double aspect=area.width/area.height;if(!atlasViewReady||System.Math.Abs(atlasView.Aspect-aspect)>.001){if(atlasLaunching)CancelAtlasFlight();atlasView=atlasTarget=AtlasView.Fit(ArenaAtlas.Bounds(atlasRegion),aspect);atlasViewReady=true;}
   EnsureMarker();GUI.BeginGroup(area);var bounds=new Rect(0,0,area.width,area.height);
   DrawAtlasSurface(bounds);
   int id=GUIUtility.GetControlID(FocusType.Passive);int number=0;foreach(var pin in ArenaAtlas.Pins(atlasRegion)){number++;double u=atlasView.U(pin.Lon),v=atlasView.V(pin.Lat);if(u<0||u>1||v<0||v>1)continue;float px=(float)u*area.width,py=(float)v*area.height;bool selected=!customActive&&arenaShape==pin.Shape;bool completed=AtlasRecord(pin.Shape)>=90;
    var hit=new Rect(px-18,py-43,36,47);if(GUI.Button(hit,GUIContent.none,GUIStyle.none))SelectAtlas(pin.Shape);
    float bob=selected?Mathf.Sin(Time.unscaledTime*4)*2:0;var old=GUI.color;GUI.color=selected?new Color(1,.79f,.18f):completed?new Color(.30f,.84f,.42f):new Color(.93f,.96f,1);GUI.DrawTexture(new Rect(px-15,py-40+bob,30,40),atlasMarker);GUI.color=old;GUI.Label(new Rect(px-12,py-37+bob,24,20),number.ToString(),atlasMarkerLabel);
   }
   var e=Event.current;
   if(!atlasLaunching)switch(e.GetTypeForControl(id)){
    case EventType.MouseDown:if(e.button==0&&bounds.Contains(e.mousePosition)){GUIUtility.hotControl=id;atlasTarget=atlasView;atlasDragPrevious=e.mousePosition;e.Use();}break;
    case EventType.MouseDrag:if(GUIUtility.hotControl==id){var delta=e.mousePosition-atlasDragPrevious;atlasDragPrevious=e.mousePosition;atlasView=atlasTarget=atlasView.Pan(delta.x/area.width,delta.y/area.height);e.Use();}break;
    case EventType.MouseUp:if(GUIUtility.hotControl==id){GUIUtility.hotControl=0;e.Use();}break;
    case EventType.ScrollWheel:if(bounds.Contains(e.mousePosition)){atlasTarget=atlasTarget.Zoom(e.delta.y>0?1.18:.85,e.mousePosition.x/area.width,e.mousePosition.y/area.height);e.Use();}break;
   }
   GUI.EndGroup();
  }
  void DrawAtlasZoom(Rect r){float width=r.width/3;if(GUI.Button(new Rect(r.x,r.y,width-4,r.height),"−",secondary))atlasTarget=atlasTarget.Zoom(1.25,.5,.5);if(GUI.Button(new Rect(r.x+width,r.y,width-4,r.height),"Регион",secondary))FocusAtlasRegion(atlasRegion);if(GUI.Button(new Rect(r.x+width*2,r.y,width-4,r.height),"+",secondary))atlasTarget=atlasTarget.Zoom(.8,.5,.5);}
 }
}
