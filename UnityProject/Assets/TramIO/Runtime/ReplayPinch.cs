using UnityEngine;
namespace TramIO {
 public sealed partial class TramGame {
  bool replayPinching,replayPinchBlock;int replayFingerA,replayFingerB;Vector2 replayPinchCenter;float replayPinchDistance;
  void ResetReplayPinch(){replayPinching=replayPinchBlock=false;}
  bool ReplayTouchPoint(Vector2 screen,out Vector2 p){p=default;if(!replayMapRect||!RectTransformUtility.ScreenPointToLocalPointInRectangle(replayMapRect,screen,null,out var local))return false;var r=replayMapRect.rect;if(r.width<=0||r.height<=0)return false;p=new Vector2((local.x-r.center.x)/r.width,(local.y-r.center.y)/r.height);return true;}
  static bool ReplayInside(Vector2 p)=>Mathf.Abs(p.x)<=.5f&&Mathf.Abs(p.y)<=.5f;
  void TickReplayPinch(){
   if(!Application.isFocused){ResetReplayPinch();return;}
   int count=Input.touchCount;if(count==0){ResetReplayPinch();return;}if(count<2){replayPinching=false;return;}
   Touch a=default,b=default;int found=0;
   for(int i=0;i<count;i++){var t=Input.GetTouch(i);if(!ActiveTouch(t))continue;if(replayPinching){if(t.fingerId==replayFingerA){a=t;found|=1;}if(t.fingerId==replayFingerB){b=t;found|=2;}}else if(found==0){a=t;found=1;}else if(found==1){b=t;found=3;}}
   if(found!=3){replayPinching=false;return;}
   if(!ReplayTouchPoint(a.position,out var pa)||!ReplayTouchPoint(b.position,out var pb)){replayPinching=false;return;}
   float distance=Vector2.Distance(a.position,b.position);var center=(pa+pb)*.5f;
   if(!replayPinching){if(replayPinchBlock||distance<4||!ReplayInside(pa)||!ReplayInside(pb))return;replayPinching=replayPinchBlock=true;replayFingerA=a.fingerId;replayFingerB=b.fingerId;replayDragId=int.MinValue;replayFollow=-1;}
   else if(distance>=4&&replayPinchDistance>=4)replayCameraView=replayCameraView.Pinch(replayPinchCenter.x,replayPinchCenter.y,center.x,center.y,replayPinchDistance,distance);
   replayPinchCenter=center;replayPinchDistance=distance;
  }
 }
}
