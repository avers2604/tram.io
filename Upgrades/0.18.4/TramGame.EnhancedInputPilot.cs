#if ENABLE_INPUT_SYSTEM && ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using ETouch=UnityEngine.InputSystem.EnhancedTouch.Touch;
using EPhase=UnityEngine.InputSystem.TouchPhase;
namespace TramIO {
 public sealed partial class TramGame {
  bool ownsEnhancedInput;
  partial void ResetEnhancedInput(){if(ownsEnhancedInput){EnhancedTouchSupport.Disable();ownsEnhancedInput=false;}}
  partial void TryEnhancedSteering(float threshold,ref bool handled,ref Vector2 movement){
   if(!EnhancedTouchSupport.enabled){EnhancedTouchSupport.Enable();ownsEnhancedInput=true;}
   handled=true;var contacts=ETouch.activeTouches;var mouse=Mouse.current;bool held=mouse!=null&&mouse.leftButton.isPressed;steering.StartFrame(contacts.Count>0,held);
   if(contacts.Count>0){for(int i=0;i<contacts.Count;i++){var t=contacts[i];if(t.finger.screen!=Touchscreen.current)continue;var p=t.screenPosition;bool began=t.phase==EPhase.Began,ended=t.phase==EPhase.Ended||t.phase==EPhase.Canceled;if(steering.Touch(t.touchId,began,ended,began&&CanSteer(p),p.x,p.y,threshold,out float x,out float y))movement=new Vector2(x,y);}}
   else if(mouse!=null){var p=mouse.position.ReadValue();bool down=mouse.leftButton.wasPressedThisFrame;if(steering.Mouse(down,held,down&&CanSteer(p),p.x,p.y,threshold,out float x,out float y))movement=new Vector2(x,y);}
   steering.EndFrame();
  }
 }
}
#endif
