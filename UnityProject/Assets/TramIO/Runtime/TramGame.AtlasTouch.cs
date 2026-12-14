using UnityEngine;
namespace TramIO {
 public sealed partial class TramGame {
  bool atlasPinching,atlasSuppressMouse;int atlasReleaseFrame=-1,atlasFingerA=-1,atlasFingerB=-1;
  Vector2 atlasPreviousCenter;float atlasPreviousDistance;
  static Rect AtlasArea(float w){float bw=w-52,mw=Mathf.Min(bw,425);return new Rect(26+(bw-mw)*.5f,155,mw,184);}
  static Vector2 AtlasGuiPoint(Vector2 screen,Rect safe,float scale)=>new Vector2((screen.x-safe.xMin)/scale,(safe.yMax-screen.y)/scale);
  static bool ActiveTouch(Touch t)=>t.phase!=TouchPhase.Ended&&t.phase!=TouchPhase.Canceled;
  void ResetAtlasTouch(){atlasPinching=atlasSuppressMouse=false;atlasReleaseFrame=-1;atlasFingerA=atlasFingerB=-1;}
  void TickAtlasTouch(){
   if(!atlasPanel||atlasOther||!atlasViewReady||!Application.isFocused){ResetAtlasTouch();return;}
   var safe=SafeScreen();float scale=LayoutScale(safe);if(scale<=0){ResetAtlasTouch();return;}
   var area=AtlasArea(safe.width/scale);int count=Input.touchCount;
   if(atlasSuppressMouse){if(count==0){if(atlasReleaseFrame<0)atlasReleaseFrame=Time.frameCount;else if(Time.frameCount>atlasReleaseFrame)ResetAtlasTouch();atlasPinching=false;return;}}
   if(count<2){atlasPinching=false;return;}
   Touch a=default,b=default;int found=0;
   for(int i=0;i<count;i++){var t=Input.GetTouch(i);if(!ActiveTouch(t))continue;if(atlasPinching){if(t.fingerId==atlasFingerA){a=t;found|=1;}if(t.fingerId==atlasFingerB){b=t;found|=2;}}else if(found==0){a=t;found=1;}else if(found==1){b=t;found=3;}}
   if(found!=3){atlasPinching=false;return;}
   var pa=AtlasGuiPoint(a.position,safe,scale);var pb=AtlasGuiPoint(b.position,safe,scale);var center=(pa+pb)*.5f;float distance=Vector2.Distance(pa,pb);
   if(!atlasPinching){if(atlasSuppressMouse||!area.Contains(pa)||!area.Contains(pb)||distance<4)return;atlasPinching=atlasSuppressMouse=true;atlasReleaseFrame=-1;atlasFingerA=a.fingerId;atlasFingerB=b.fingerId;atlasTarget=atlasView;}
   else if(distance>=4&&atlasPreviousDistance>=4){atlasView=atlasTarget=AtlasGestures.Pinch(atlasView,(atlasPreviousCenter.x-area.x)/area.width,(atlasPreviousCenter.y-area.y)/area.height,(center.x-area.x)/area.width,(center.y-area.y)/area.height,atlasPreviousDistance,distance);}
   atlasPreviousCenter=center;atlasPreviousDistance=distance;
  }
  void SuppressAtlasMouse(){if(!atlasSuppressMouse)return;var e=Event.current;var type=e.type;if(type==EventType.MouseDown||type==EventType.MouseUp||type==EventType.MouseDrag||type==EventType.ScrollWheel){GUIUtility.hotControl=0;e.Use();}}
  void DrawAtlasProgress(float x,float y,float width){var p=AtlasGestures.Progress(AtlasRecord);GUI.Label(new Rect(x,y,width,21),$"Геоарены: {p.Completed}/{p.Total} · средний рекорд {p.Mean:F1}%",smallText);Fill(new Rect(x,y+22,width,4),new Color(.86f,.86f,.94f));Fill(new Rect(x,y+22,width*(float)(p.Mean/100),4),new Color(.20f,.72f,.35f));}
 }
}
