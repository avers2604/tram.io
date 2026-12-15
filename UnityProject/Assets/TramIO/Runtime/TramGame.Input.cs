using UnityEngine;
namespace TramIO {
 public sealed partial class TramGame {
  readonly SteeringGesture steering=new SteeringGesture();
  partial void TryEnhancedSteering(float threshold,ref bool handled,ref Vector2 movement);
  partial void ResetEnhancedInput();
  void ResetSteering(){steering.Reset();ResetEnhancedInput();}
  Vector2 ReadSteeringPointer(){float threshold=Mathf.Max(6,10*LayoutScale(SafeScreen()));bool handled=false;Vector2 movement=Vector2.zero;TryEnhancedSteering(threshold,ref handled,ref movement);return handled?movement:ReadLegacyPointer(threshold);}
  Vector2 ReadLegacyPointer(float threshold){int count=Input.touchCount;bool held=Input.GetMouseButton(0);steering.StartFrame(count>0,held);Vector2 movement=Vector2.zero;
   if(count>0){for(int i=0;i<count;i++){var t=Input.GetTouch(i);bool began=t.phase==TouchPhase.Began,ended=t.phase==TouchPhase.Ended||t.phase==TouchPhase.Canceled;if(steering.Touch(t.fingerId,began,ended,began&&CanSteer(t.position),t.position.x,t.position.y,threshold,out float x,out float y))movement=new Vector2(x,y);}}
   else{var p=Input.mousePosition;bool down=Input.GetMouseButtonDown(0);if(steering.Mouse(down,held,down&&CanSteer(p),p.x,p.y,threshold,out float x,out float y))movement=new Vector2(x,y);}
   steering.EndFrame();return movement;
  }
 }
}
