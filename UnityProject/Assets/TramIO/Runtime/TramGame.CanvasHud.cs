using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UiText=UnityEngine.UI.Text;
namespace TramIO {
 public sealed partial class TramGame {
  Canvas hudCanvas;RectTransform hudSafe,hudTop,hudKills,hudLeaders,hudCombo,hudMap,hudAction,hudBoost,hudTimer,hudDialog,hudShade;
  UiText hudPercent,hudCaption,hudKillText,hudComboText,hudActionText,hudBoostText,hudTimerText,hudTitle,hudDetail,hudRecord,hudPeak,hudDuration,hudPrimaryText;
  readonly UiText[] hudNames=new UiText[3],hudScores=new UiText[3];readonly Image[] hudSwatches=new Image[3];readonly RectTransform[] hudRows=new RectTransform[3];readonly Image[] hudDots=new Image[6];
  Image hudProgress;RawImage hudMapImage;Button hudPause,hudNext;Font hudFont;Sprite hudSprite;Texture2D hudRound;GameObject hudEvents;Rect hudLastSafe;int hudLastWidth,hudLastHeight;float hudRefreshAt;SessionMode hudLastMode;bool hudUnavailable;
  static RectTransform HudNode(string name,Transform parent){var go=new GameObject(name,typeof(RectTransform));var r=(RectTransform)go.transform;r.SetParent(parent,false);r.anchorMin=r.anchorMax=r.pivot=new Vector2(0,1);return r;}
  static void HudPlace(RectTransform r,float x,float y,float w,float h){r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);}
  static void HudPlace(RectTransform r,HudLayout.Box b)=>HudPlace(r,b.X,b.Y,b.Width,b.Height);
  static void HudVisible(Component c,bool value){if(c.gameObject.activeSelf!=value)c.gameObject.SetActive(value);}
  RectTransform HudPanel(string name,Transform parent,Color color,bool rounded=true,bool hit=false){var r=HudNode(name,parent);var i=r.gameObject.AddComponent<Image>();i.color=color;i.raycastTarget=hit;if(rounded){i.sprite=hudSprite;i.type=Image.Type.Sliced;}return r;}
  UiText HudLabel(string name,Transform parent,string value,int size,Color color,TextAnchor anchor=TextAnchor.MiddleLeft){var r=HudNode(name,parent);var t=r.gameObject.AddComponent<UiText>();t.font=hudFont;t.fontSize=size;t.fontStyle=UiPresentation.Heading(size)?FontStyle.Bold:FontStyle.Normal;t.color=color;t.alignment=anchor;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;t.raycastTarget=false;t.supportRichText=false;t.text=value;return t;}
  Button HudButton(string name,Transform parent,string value,System.Action click,out UiText label){var r=HudPanel(name,parent,Accent,true,true);var b=r.gameObject.AddComponent<Button>();b.targetGraphic=r.GetComponent<Image>();var nav=b.navigation;nav.mode=Navigation.Mode.None;b.navigation=nav;SetUiButtonMotion(b);b.onClick.AddListener(()=>click());label=HudLabel("Label",r,value,17,Color.white,TextAnchor.MiddleCenter);label.resizeTextForBestFit=true;label.resizeTextMinSize=12;label.resizeTextMaxSize=17;label.fontStyle=FontStyle.Bold;label.rectTransform.anchorMin=Vector2.zero;label.rectTransform.anchorMax=Vector2.one;label.rectTransform.offsetMin=new Vector2(4,2);label.rectTransform.offsetMax=new Vector2(-4,-2);return b;}
  static void HudSet(UiText t,string value){if(t.text!=value)t.text=value;}
  bool EnsureCanvasAssets(){
   if(hudUnavailable)return false;if(!hudFont)hudFont=ChooseHudFont();if(!hudFont){hudUnavailable=true;return false;}
   if(!hudSprite){hudRound=Rounded(Color.white);hudSprite=Sprite.Create(hudRound,new Rect(0,0,48,48),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(14,14,14,14));}
   if(!EventSystem.current){hudEvents=new GameObject("Tram EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));hudEvents.transform.SetParent(transform,false);}return true;
  }
  void BuildCanvasHud(){
   if(!EnsureCanvasAssets())return;
   var go=new GameObject("Match UI",typeof(RectTransform),typeof(Canvas),typeof(GraphicRaycaster));go.transform.SetParent(transform,false);hudCanvas=go.GetComponent<Canvas>();hudCanvas.renderMode=RenderMode.ScreenSpaceOverlay;hudCanvas.sortingOrder=20;
   hudSafe=HudNode("Safe area",go.transform);var white=new Color(1,1,1,.95f);
   hudTop=HudPanel("Territory",hudSafe,white);hudPercent=HudLabel("Percent",hudTop,"",24,Accent);HudPlace(hudPercent.rectTransform,10,0,128,34);hudCaption=HudLabel("Caption",hudTop,"",13,Subtle);HudPlace(hudCaption.rectTransform,10,32,128,22);
   var rail=HudPanel("Progress track",hudTop,new Color(.86f,.86f,.94f));hudProgress=HudPanel("Progress fill",rail,Accent).GetComponent<Image>();hudProgress.type=Image.Type.Filled;hudProgress.fillMethod=Image.FillMethod.Horizontal;hudProgress.fillOrigin=0;hudProgress.rectTransform.anchorMin=Vector2.zero;hudProgress.rectTransform.anchorMax=Vector2.one;hudProgress.rectTransform.offsetMin=hudProgress.rectTransform.offsetMax=Vector2.zero;
   hudPause=HudButton("Pause",hudTop,"Ⅱ",PauseGame,out _);
   hudKills=HudPanel("Eliminations",hudSafe,white);hudKillText=HudLabel("Count",hudKills,"",14,Ink,TextAnchor.MiddleCenter);HudPlace(hudKillText.rectTransform,3,0,106,42);
   hudLeaders=HudNode("Leaders",hudSafe);for(int i=0;i<3;i++){var r=hudRows[i]=HudPanel("Leader "+i,hudLeaders,white);HudPlace(r,0,i*33,190,30);hudSwatches[i]=HudPanel("Color",r,Accent).GetComponent<Image>();HudPlace(hudSwatches[i].rectTransform,6,6,9,18);hudNames[i]=HudLabel("Name",r,"",13,Ink);HudPlace(hudNames[i].rectTransform,19,0,112,30);hudScores[i]=HudLabel("Score",r,"",13,Subtle,TextAnchor.MiddleRight);HudPlace(hudScores[i].rectTransform,132,0,52,30);}
   hudCombo=HudPanel("Combo",hudSafe,white);hudComboText=HudLabel("Series",hudCombo,"",14,Accent,TextAnchor.MiddleCenter);HudPlace(hudComboText.rectTransform,0,0,112,34);
   hudMap=HudPanel("Minimap",hudSafe,white);var mapRect=HudNode("Texture",hudMap);HudPlace(mapRect,6,6,108,108);hudMapImage=mapRect.gameObject.AddComponent<RawImage>();hudMapImage.raycastTarget=false;for(int i=0;i<6;i++)hudDots[i]=HudPanel("Rider "+(i+1),mapRect,Color.white).GetComponent<Image>();
   hudAction=HudNode("Action",hudSafe);hudActionText=HudLabel("Hint",hudAction,"Веди пальцем для поворота",13,Subtle,TextAnchor.MiddleCenter);hudNext=HudButton("Next rider",hudAction,"Другой вагон ›",NextWatched,out _);
   hudBoost=HudPanel("Boost",hudSafe,white);hudBoostText=HudLabel("Effect",hudBoost,"",14,Ink,TextAnchor.MiddleCenter);hudTimer=HudPanel("Timer",hudSafe,white);hudTimerText=HudLabel("Time",hudTimer,"",22,Ink,TextAnchor.MiddleCenter);HudPlace(hudTimerText.rectTransform,0,0,102,40);
   hudShade=HudPanel("Modal blocker",hudSafe,new Color(.09f,.08f,.18f,.48f),false,true);hudDialog=HudPanel("Dialog",hudShade,Color.white);hudTitle=HudLabel("Title",hudDialog,"",24,Ink,TextAnchor.MiddleCenter);HudPlace(hudTitle.rectTransform,10,10,320,44);hudDetail=HudLabel("Detail",hudDialog,"",18,Ink);HudPlace(hudDetail.rectTransform,16,60,308,34);hudRecord=HudLabel("Record",hudDialog,"",14,Subtle);HudPlace(hudRecord.rectTransform,16,95,308,28);hudPeak=HudLabel("Peak",hudDialog,"",14,Subtle);HudPlace(hudPeak.rectTransform,16,124,308,24);hudDuration=HudLabel("Duration",hudDialog,"",14,Subtle);HudPlace(hudDuration.rectTransform,16,148,308,24);
   var main=HudButton("Continue or restart",hudDialog,"",()=>{if(session.Mode==SessionMode.Result)BeginMatch();else ResumeGame();},out hudPrimaryText);HudPlace((RectTransform)main.transform,16,183,308,52);var garage=HudButton("Garage",hudDialog,"В гараж",ShowGarage,out _);HudPlace((RectTransform)garage.transform,16,247,308,52);
  }
  void LayoutCanvasHud(Rect safe){float scale=LayoutScale(safe),w=safe.width/scale,h=safe.height/scale;hudCanvas.scaleFactor=scale;hudSafe.anchorMin=new Vector2(safe.xMin/Screen.width,safe.yMin/Screen.height);hudSafe.anchorMax=new Vector2(safe.xMax/Screen.width,safe.yMax/Screen.height);hudSafe.offsetMin=hudSafe.offsetMax=Vector2.zero;var p=new HudLayout(w,h);
   HudPlace(hudTop,p.Top);HudPlace((RectTransform)hudPause.transform,p.Top.Width-52,8,44,42);HudPlace((RectTransform)hudProgress.transform.parent,140,24,p.Top.Width-202,10);HudPlace(hudKills,p.Kills);HudPlace(hudLeaders,p.Leaders);HudPlace(hudCombo,p.Combo);HudPlace(hudMap,p.Map);HudPlace(hudAction,p.Action);HudPlace(hudActionText.rectTransform,0,0,p.Action.Width,p.Action.Height);HudPlace((RectTransform)hudNext.transform,0,0,p.Action.Width,p.Action.Height);HudPlace(hudBoost,p.Boost);HudPlace(hudBoostText.rectTransform,0,0,p.Boost.Width,p.Boost.Height);HudPlace(hudTimer,p.Timer);HudPlace(hudShade,0,0,w,h);HudPlace(hudDialog,p.Dialog);
  }
  void LateUpdate(){
   if(!EnergyActive)return;
   TickGarageCanvas();
   TickCanvasPanels();
   TickCanvasExtras();
   TickCanvasEditor();
   TickDiagnosticsCanvas();
   if(session==null||session.Mode==SessionMode.Garage||board==null||riders.Count==0){hudMeterBoard=null;if(hudCanvas)HudVisible(hudCanvas,false);return;}
   if(hudUnavailable)return;if(!hudCanvas){BuildCanvasHud();if(!hudCanvas)return;}bool wasActive=hudCanvas.gameObject.activeSelf;HudVisible(hudCanvas,true);
   var safe=SafeScreen();if(safe.width<=0||safe.height<=0||Screen.width<=0||Screen.height<=0)return;if(safe!=hudLastSafe||Screen.width!=hudLastWidth||Screen.height!=hudLastHeight){LayoutCanvasHud(safe);hudLastSafe=safe;hudLastWidth=Screen.width;hudLastHeight=Screen.height;}
   var watched=CameraRider();hudMapImage.texture=map;for(int i=0;i<6;i++){bool live=i<riders.Count&&riders[i].alive;HudVisible(hudDots[i],live);if(!live)continue;var r=riders[i];hudDots[i].color=r.id==watched.id?Color.white:(Color)Palette[r.id];HudPlace(hudDots[i].rectTransform,Mathf.Clamp(r.pos.x/N*108-2.5f,0,103),Mathf.Clamp((1-r.pos.y/N)*108-2.5f,0,103),5,5);}
   TickHudMeter(watched.id,wasActive);bool changed=hudLastMode!=session.Mode;hudLastMode=session.Mode;if(wasActive&&!changed&&Time.unscaledTime<hudRefreshAt)return;hudRefreshAt=Time.unscaledTime+.1f;
   float percent=Percent(watched.id);HudSet(hudPercent,$"{percent:F1}%");HudSet(hudCaption,Observer?"Наблюдение":"Захвачено");HudVisible(hudPause,session.IsRunning);HudSet(hudKillText,$"Устранено: {watched.kills}");
   leaderboard.Clear();foreach(var r in riders)if(r.alive)leaderboard.Add(r);leaderboard.Sort((a,b)=>{int cmp=board.Count(b.id).CompareTo(board.Count(a.id));return cmp==0?a.id.CompareTo(b.id):cmp;});for(int i=0;i<3;i++){HudVisible(hudRows[i],i<leaderboard.Count);if(i>=leaderboard.Count)continue;var r=leaderboard[i];hudSwatches[i].color=Palette[r.id];HudSet(hudNames[i],$"{i+1}. {GarageSession.DisplayName(r.variant)}");HudSet(hudScores[i],$"{Percent(r.id):F1}%");}
   int combo=Observer?0:progress.Current(simulationTime);HudVisible(hudCombo,combo>1);HudSet(hudComboText,$"Серия ×{combo}");HudVisible(hudNext,Observer&&session.IsRunning);HudVisible(hudActionText,!Observer);var boost=riders[0].boost;bool fast=boost.Fast(simulationTime),slow=boost.Slow(simulationTime);HudVisible(hudBoost,!Observer&&bonusesEnabled&&(fast||slow));HudSet(hudBoostText,fast&&slow?"Ускорение + замедление":fast?"Ускорение ×1,35":"Замедление ×0,7");HudVisible(hudTimer,timedMode||Observer);int left=Mathf.Max(0,Mathf.CeilToInt(CreativeRules.TimedSeconds-simulationTime));HudSet(hudTimerText,$"{left/60:00}:{left%60:00}");
   bool result=session.Mode==SessionMode.Result,modal=result||session.Mode==SessionMode.Paused;HudVisible(hudShade,modal);if(!modal)return;HudSet(hudTitle,result?(Observer?"Наблюдение завершено":won?"Победа!":drawResult?"Ничья":"Матч окончен"):"Пауза");HudSet(hudDetail,Observer?"Матч ботов · без статистики":result?$"Территория: {Percent(1):F1}%":GarageSession.DisplayName(selected));HudSet(hudRecord,Observer?"":$"Рекорд арены: {arenaRecord:F1}% · Устранено: {riders[0].kills}");HudSet(hudPeak,result&&!Observer?$"Пик: {progress.Peak:F1}% · Серия: {progress.BestCombo}":"");HudSet(hudDuration,result&&!Observer?$"Время: {(int)simulationTime/60:00}:{(int)simulationTime%60:00}":"");HudSet(hudPrimaryText,result?"Играть снова":"Продолжить");
  }
  bool CanvasHudActive=>hudCanvas&&hudCanvas.gameObject.activeSelf;
  void DisposeCanvasHud(){if(hudCanvas){hudCanvas.gameObject.SetActive(false);Destroy(hudCanvas.gameObject);}if(hudEvents)Destroy(hudEvents);if(hudSprite)Destroy(hudSprite);if(hudRound)Destroy(hudRound);}
 }
}
