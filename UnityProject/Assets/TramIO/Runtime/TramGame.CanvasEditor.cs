using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UiText=UnityEngine.UI.Text;
namespace TramIO {
 public sealed partial class TramGame {
  Canvas editorCanvas;RectTransform editorSafe,editorRoot,editorSurface,editorTools;RawImage editorImage;CanvasGroup editorControls;
  UiText editorMessage,editorBrushLabel;Button editorPaint,editorErase;Slider editorSlider;Rect editorLastSafe;int editorLastW,editorLastH;
  int editorPointer=int.MinValue;int editorX,editorY;
  bool EditorFront=>session!=null&&session.Mode==SessionMode.Garage&&mapEditor&&!replayPanel&&!libraryPanel;
  bool CanvasEditorActive=>EditorFront&&editorCanvas&&editorCanvas.gameObject.activeSelf;
  void StopEditorStroke(){editorPointer=int.MinValue;brushDown=false;}
  bool EditorCell(PointerEventData e,out int x,out int y){x=y=0;if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(editorSurface,e.position,e.pressEventCamera,out Vector2 p))return false;var r=editorSurface.rect;if(r.width<=0||r.height<=0)return false;float u=(p.x-r.xMin)/r.width,v=(p.y-r.yMin)/r.height;if(u<0||u>=1||v<0||v>=1)return false;x=Mathf.Min(N-1,(int)(u*N));y=Mathf.Min(N-1,(int)(v*N));return true;}
  void EditorStroke(PointerEventData e,bool begin){
   if(!EditorFront||pickerPending||!Application.isFocused||draftMask==null){StopEditorStroke();return;}
   if(begin){if(editorPointer!=int.MinValue||e.button!=PointerEventData.InputButton.Left)return;if(!EditorCell(e,out editorX,out editorY))return;editorPointer=e.pointerId;}
   else if(editorPointer!=e.pointerId)return;
   if(!EditorCell(e,out int x,out int y)){StopEditorStroke();return;}
   CustomArena.Stroke(draftMask,editorX,editorY,x,y,brushRadius,!eraseMode);editorX=x;editorY=y;editorStatus="Изменено — проверь перед сохранением";RefreshDraft();
  }
  void EditorAction(Action action){if(!EditorFront||pickerPending||draftMask==null)return;StopEditorStroke();action();}
  Button EditorButton(string name,string label,Action action,float x,float y,float w,float h){var b=GarageSecondary(name,editorTools,label,()=>EditorAction(action),out _);HudPlace((RectTransform)b.transform,x,y,w,h);return b;}
  void BuildCanvasEditor(){
   if(!EnsureCanvasAssets())return;var go=new GameObject("Map editor UI",typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster));go.transform.SetParent(transform,false);editorCanvas=go.GetComponent<Canvas>();editorCanvas.renderMode=RenderMode.ScreenSpaceOverlay;editorCanvas.sortingOrder=16;editorSafe=HudNode("Safe area",go.transform);editorRoot=HudPanel("Editor",editorSafe,Color.white,true,true);editorControls=editorRoot.gameObject.AddComponent<CanvasGroup>();
   var title=HudLabel("Title",editorRoot,"Редактор карты",26,Ink,TextAnchor.MiddleCenter);title.fontStyle=FontStyle.Bold;HudPlace(title.rectTransform,26,12,378,42);var hint=HudLabel("Hint",editorRoot,"Нарисуй собственную игровую арену",14,Subtle,TextAnchor.MiddleCenter);HudPlace(hint.rectTransform,26,56,378,26);
   editorSurface=HudNode("Drawing surface",editorRoot);editorImage=editorSurface.gameObject.AddComponent<RawImage>();editorImage.raycastTarget=true;var trigger=editorSurface.gameObject.AddComponent<EventTrigger>();
   void Add(EventTriggerType type,Action<PointerEventData> callback){var entry=new EventTrigger.Entry{eventID=type};entry.callback.AddListener(e=>callback((PointerEventData)e));trigger.triggers.Add(entry);}
   void End(PointerEventData e){if(editorPointer==e.pointerId)StopEditorStroke();}
   Add(EventTriggerType.PointerDown,e=>EditorStroke(e,true));Add(EventTriggerType.Drag,e=>EditorStroke(e,false));Add(EventTriggerType.PointerUp,End);Add(EventTriggerType.PointerExit,End);Add(EventTriggerType.EndDrag,End);
   var init=new EventTrigger.Entry{eventID=EventTriggerType.InitializePotentialDrag};init.callback.AddListener(e=>((PointerEventData)e).useDragThreshold=false);trigger.triggers.Add(init);
   editorTools=HudNode("Tools",editorRoot);editorPaint=EditorButton("Paint","Рисовать",()=>eraseMode=false,0,0,186,34);editorErase=EditorButton("Erase","Стирать",()=>eraseMode=true,192,0,186,34);
   editorBrushLabel=HudLabel("Brush",editorTools,"",14,Ink);HudPlace(editorBrushLabel.rectTransform,0,39,112,30);var rail=HudPanel("Brush slider",editorTools,new Color(.91f,.90f,.98f),true,true);HudPlace(rail,116,39,262,30);editorSlider=rail.gameObject.AddComponent<Slider>();var track=HudNode("Travel",rail);HudPlace(track,12,0,238,30);var handle=HudPanel("Handle",track,Accent);handle.anchorMin=handle.anchorMax=new Vector2(0,.5f);handle.pivot=new Vector2(.5f,.5f);handle.anchoredPosition=Vector2.zero;handle.sizeDelta=new Vector2(24,28);editorSlider.handleRect=handle;editorSlider.targetGraphic=handle.GetComponent<Image>();editorSlider.minValue=2;editorSlider.maxValue=12;editorSlider.wholeNumbers=true;editorSlider.onValueChanged.AddListener(v=>{StopEditorStroke();brushRadius=Mathf.RoundToInt(v);});
   EditorButton("Clear","Очистить",()=>{Array.Clear(draftMask,0,draftMask.Length);RefreshDraft();editorStatus="Пустое поле";},0,75,186,34);EditorButton("Random","Новый силуэт",()=>{int seed=UnityEngine.Random.Range(0,int.MaxValue);for(int y=0;y<N;y++)for(int x=0;x<N;x++)draftMask[y*N+x]=GeneratedArena.Contains(seed,N,x,y);RefreshDraft();editorStatus="Новый черновик";},192,75,186,34);
   EditorButton("Import","Импорт PNG",PickPng,0,115,378,34);EditorButton("Copy","Копировать код",()=>{GUIUtility.systemCopyBuffer=CustomArena.Encode(draftMask);editorStatus="Код скопирован";},0,155,186,34);EditorButton("Paste","Вставить код",()=>{if(CustomArena.TryDecode(GUIUtility.systemCopyBuffer,out var imported)){draftMask=imported;RefreshDraft();ValidateDraft();}else editorStatus="Неверный код карты TA1";},192,155,186,34);
   EditorButton("Check","Проверить карту",()=>ValidateDraft(),0,195,378,34);editorMessage=HudLabel("Status",editorRoot,"",13,Subtle,TextAnchor.MiddleCenter);
   GarageSecondary("Cancel",editorRoot,"Отмена",()=>EditorAction(CloseMapEditor),out _);HudButton("Save",editorRoot,"Сохранить",()=>EditorAction(SaveDraft),out _);
  }
  void LayoutCanvasEditor(Rect safe){float scale=LayoutScale(safe),w=safe.width/scale,h=safe.height/scale;editorCanvas.scaleFactor=scale;editorSafe.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);editorSafe.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);editorSafe.offsetMin=editorSafe.offsetMax=Vector2.zero;HudPlace(editorRoot,(w-430)*.5f,0,430,h);float side=Mathf.Min(350,h-468),y=88+side+10;HudPlace(editorSurface,(430-side)*.5f,88,side,side);HudPlace(editorTools,26,y,378,229);HudPlace(editorMessage.rectTransform,26,y+230,378,40);HudPlace((RectTransform)editorRoot.Find("Cancel"),26,h-76,136,48);HudPlace((RectTransform)editorRoot.Find("Save"),168,h-76,236,48);StopEditorStroke();}
  void TickCanvasEditor(){if(!EditorFront){StopEditorStroke();if(editorCanvas)HudVisible(editorCanvas,false);return;}if(!editorCanvas){BuildCanvasEditor();if(!editorCanvas)return;}var safe=SafeScreen();if(safe.width<=0||safe.height<=0||Screen.width<=0||Screen.height<=0)return;HudVisible(editorCanvas,true);if(safe!=editorLastSafe||Screen.width!=editorLastW||Screen.height!=editorLastH){LayoutCanvasEditor(safe);editorLastSafe=safe;editorLastW=Screen.width;editorLastH=Screen.height;}if(pickerPending||!Application.isFocused)StopEditorStroke();editorControls.interactable=!pickerPending;editorImage.raycastTarget=!pickerPending;editorImage.texture=draftTexture;editorSlider.SetValueWithoutNotify(brushRadius);HudSet(editorBrushLabel,"Кисть: "+brushRadius);SetPanelButton(editorPaint,!eraseMode);SetPanelButton(editorErase,eraseMode);HudSet(editorMessage,editorStatus);}
  void DisposeCanvasEditor(){StopEditorStroke();if(editorCanvas){editorCanvas.gameObject.SetActive(false);Destroy(editorCanvas.gameObject);}}
 }
}
