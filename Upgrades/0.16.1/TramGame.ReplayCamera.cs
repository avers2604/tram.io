using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UiText=UnityEngine.UI.Text;
namespace TramIO {
 public sealed partial class TramGame {
  ReplayCameraView replayCameraView=ReplayCameraView.Overview();int replayFollow=-1,replayDragId=int.MinValue;
  RectTransform replayCameraControls;UiText replayFollowLabel;
  bool ReplayCameraInput=>replayPanel&&replay3dWanted&&!replay3dUnavailable&&replay3dCamera&&replay3dRoot.activeSelf&&replayIndex>=0&&Application.isFocused&&Input.touchCount<2;
  void ResetReplayCamera(){replayCameraView=ReplayCameraView.Overview();replayFollow=-1;replayDragId=int.MinValue;}
  void CycleReplayFollow(){if(!ReplayCameraInput)return;replayFollow=ReplayCameraView.NextSlot(replayFollow,replay.Frames[replayIndex].Riders);if(replayFollow>=0&&replayCameraView.Size>24)replayCameraView=replayCameraView.Zoom(24/replayCameraView.Size);}
  void UpdateReplayCamera(){
   if(replayFollow>=0){var tram=replay3dTrams[replayFollow];if(tram&&tram.gameObject.activeSelf){var p=tram.transform.localPosition;replayCameraView=replayCameraView.Focus(p.x,p.z);}}
   var rotation=Quaternion.Euler((float)ReplayCameraView.Pitch,(float)replayCameraView.Yaw,0);var center=new Vector3((float)replayCameraView.X,0,(float)replayCameraView.Z);replay3dCamera.transform.localRotation=rotation;replay3dCamera.transform.localPosition=center-rotation*Vector3.forward*104;replay3dCamera.orthographicSize=(float)replayCameraView.Size;
  }
  void BuildReplayCameraControls(){
   replayCameraControls=HudNode("Camera controls",replayBody);HudPlace(replayCameraControls,26,428,378,34);
   ExtraButton(replayCameraControls,"Zoom out","−",()=>{if(ReplayCameraInput)replayCameraView=replayCameraView.Zoom(1.25);},0,0,46,34,out _);
   ExtraButton(replayCameraControls,"Zoom in","+",()=>{if(ReplayCameraInput)replayCameraView=replayCameraView.Zoom(.8);},50,0,46,34,out _);
   ExtraButton(replayCameraControls,"Rotate","↻ 45°",()=>{if(ReplayCameraInput)replayCameraView=replayCameraView.Rotate(45);},100,0,66,34,out _);
   ExtraButton(replayCameraControls,"Follow","Камера: свободно",CycleReplayFollow,170,0,136,34,out replayFollowLabel);
   ExtraButton(replayCameraControls,"Reset","Обзор",()=>{if(ReplayCameraInput)ResetReplayCamera();},310,0,68,34,out _);
   var trigger=replayMapRect.gameObject.AddComponent<EventTrigger>();
   void Add(EventTriggerType type,System.Action<PointerEventData> callback){var entry=new EventTrigger.Entry{eventID=type};entry.callback.AddListener(e=>callback((PointerEventData)e));trigger.triggers.Add(entry);}
   Add(EventTriggerType.BeginDrag,e=>{if(ReplayCameraInput&&e.button==PointerEventData.InputButton.Left&&replayDragId==int.MinValue){replayDragId=e.pointerId;replayFollow=-1;}});
   Add(EventTriggerType.Drag,e=>{if(!ReplayCameraInput){replayDragId=int.MinValue;return;}if(replayDragId!=e.pointerId)return;float scale=extrasCanvas.scaleFactor;if(scale>0)replayCameraView=replayCameraView.Pan(e.delta.x/(scale*replayMapRect.rect.width),e.delta.y/(scale*replayMapRect.rect.height));});
   Add(EventTriggerType.EndDrag,e=>{if(replayDragId==e.pointerId)replayDragId=int.MinValue;});Add(EventTriggerType.PointerUp,e=>{if(replayDragId==e.pointerId)replayDragId=int.MinValue;});
   Add(EventTriggerType.Scroll,e=>{if(ReplayCameraInput&&e.scrollDelta.y!=0)replayCameraView=replayCameraView.Zoom(e.scrollDelta.y>0?.85:1.18);});
  }
  void RefreshReplayCameraControls(bool three){HudVisible(replayCameraControls,three);replayImage.raycastTarget=three;if(!three||!Application.isFocused||Input.touchCount>=2)replayDragId=int.MinValue;if(!three)return;HudSet(replayFollowLabel,replayFollow<0?"Свободно":$"Вагон {replayFollow+1}"+(replay.Frames[replayIndex].Riders[replayFollow].Alive?"":" · выбыл"));}
 }
}
