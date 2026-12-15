using System.Collections.Generic;
using UnityEngine;
namespace TramIO {
 public sealed partial class TramGame {
  GarageSession session;
  GameObject matchRoot,garageRoot; Transform previewPivot; Light sun; SceneCameraLease cameraLease;
  readonly List<Material> worldMaterials=new List<Material>();
  Material garageMaterial;
  Texture2D cardTexture,buttonTexture,secondaryTexture;
  GUIStyle heading,body,muted,center,primary,secondary,metric,smallText,cardStyle,centerMuted;
  static readonly Color Ink=new Color(.13f,.12f,.24f), Subtle=new Color(.32f,.33f,.44f), Accent=new Color(.38f,.23f,.75f);
  readonly List<Rider> leaderboard=new List<Rider>(6);
  void SetupEnvironment(){
   cameraLease=new SceneCameraLease(Camera.main);cam=cameraLease.View;
   cam.orthographic=true;cam.allowMSAA=true;cam.clearFlags=CameraClearFlags.SolidColor;
   sun=new GameObject("Sun").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=1.25f;sun.color=new Color(1f,.96f,.90f);sun.transform.rotation=Quaternion.Euler(55,-32,0);sun.shadows=LightShadows.Soft;sun.shadowStrength=.72f;RenderSettings.sun=sun;RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.68f,.71f,.77f);
  }
  void ConfigureMatchCamera(){cam.orthographicSize=17;cam.backgroundColor=Palette[0];cam.transform.rotation=Quaternion.Euler(90,0,0);}
  Material WorldMat(Color c){var m=Mat(c);worldMaterials.Add(m);return m;}
  void ResetInput(){ResetSteering();}
  void DisposeMatch(){
   recording=null;recordedAppearance=null;recordedPalette=null;hudMeterBoard=null;ClearFeedback();
   if(matchRoot){matchRoot.SetActive(false);Destroy(matchRoot);}matchRoot=null;
   DisposeBonusResources();if(mesh)Destroy(mesh);mesh=null;if(map)Destroy(map);map=null;
   foreach(var m in worldMaterials)if(m)Destroy(m);worldMaterials.Clear();
   riders.Clear();leaderboard.Clear();board=null;territories=null;planner=null;pixels=null;ResetInput();
  }
  void DisposeGarage(){if(garageRoot){garageRoot.SetActive(false);Destroy(garageRoot);}garageRoot=null;previewPivot=null;if(garageMaterial)Destroy(garageMaterial);garageMaterial=null;}
  void ShowGarage(){
   CloseReplay();session.Garage();ApplyFrameBudget();DisposeMatch();DisposeGarage();
   cam.backgroundColor=new Color(.88f,.91f,.98f);cam.orthographicSize=5.8f;cam.transform.position=new Vector3(0,10,0);cam.transform.rotation=Quaternion.Euler(90,0,0);
   garageRoot=new GameObject("Garage");garageMaterial=Mat(new Color(.83f,.85f,.95f));
   var pedestal=GameObject.CreatePrimitive(PrimitiveType.Cylinder);pedestal.transform.SetParent(garageRoot.transform,false);pedestal.transform.localPosition=new Vector3(0,-.17f,0);pedestal.transform.localScale=new Vector3(4.5f,.12f,4.5f);pedestal.GetComponent<Renderer>().sharedMaterial=garageMaterial;
   RebuildPreview();
  }
  void RebuildPreview(){
   var angle=previewPivot?previewPivot.localRotation:Quaternion.identity;if(previewPivot){previewPivot.gameObject.SetActive(false);Destroy(previewPivot.gameObject);}
   previewPivot=new GameObject("Preview turntable").transform;previewPivot.SetParent(garageRoot.transform,false);
   var spec=TramCatalog.Get(selected);var model=MakeTram(1,selected);model.transform.SetParent(previewPivot,false);
   float head=(spec.Sections-1)*spec.Pitch*.5f;model.transform.localPosition=new Vector3(0,0,head);
   var history=new MotionHistory(16);history.Reset(0,head,0,1);model.GetComponent<TramVisual>().Pose(history,Vector2.up,0);previewPivot.localRotation=angle;garagePreviewAge=0;previewPivot.localScale=Vector3.one*GarageMotion.Scale(0);
  }
  void ChangeSelection(int direction){if(session.Cycle(direction)){PlayerPrefs.SetInt("tram.selected",selected);PlayerPrefs.Save();RebuildPreview();}}
  void BeginMatch(){if(!session.Start())return;HideAtlasRelief();ApplyFrameBudget();DisposeGarage();DisposeMatch();Init();}
  void PauseGame(){if(session.Pause()){clock.Reset();ApplyFrameBudget();if(dirty||geometryDirty)UpdateVisuals(true);ResetInput();PauseFeedback();}}
  void ResumeGame(){if(session.Resume()){clock.Reset();ApplyFrameBudget();ResetInput();ResumeFeedback();}}
  void OnApplicationPause(bool paused){energyPaused=paused;if(paused){SuspendEnergy();PlayerPrefs.Save();}else ResumeEnergy();}
  void OnApplicationFocus(bool focused){if(!focused)SuspendEnergy();else ResumeEnergy();}
  static Rect SafeScreen()=>Screen.safeArea.width>0?Screen.safeArea:new Rect(0,0,Screen.width,Screen.height);
  static float LayoutScale(Rect safe)=>Mathf.Min(safe.width/430f,safe.height/780f);
  bool CanSteer(Vector2 point){var safe=SafeScreen();if(!safe.Contains(point))return false;float scale=LayoutScale(safe);return scale>0&&point.y<safe.yMax-HudLayout.TopReserved*scale&&point.y>safe.yMin+HudLayout.BottomReserved*scale;}
  static Texture2D Rounded(Color color){const int n=48;const float radius=12;var t=new Texture2D(n,n,TextureFormat.RGBA32,false);t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;var pixels=new Color[n*n];for(int y=0;y<n;y++)for(int x=0;x<n;x++){float dx=Mathf.Max(0,Mathf.Abs(x+.5f-n*.5f)-(n*.5f-radius)),dy=Mathf.Max(0,Mathf.Abs(y+.5f-n*.5f)-(n*.5f-radius));var c=color;c.a*=Mathf.Clamp01(radius-Mathf.Sqrt(dx*dx+dy*dy)+.5f);pixels[y*n+x]=c;}t.SetPixels(pixels);t.Apply(false,true);return t;}
  static GUIStyle Text(int size,Color c,FontStyle weight=FontStyle.Normal,TextAnchor anchor=TextAnchor.MiddleLeft){var s=new GUIStyle(GUI.skin.label){fontSize=size,fontStyle=weight,alignment=anchor,wordWrap=false};s.normal.textColor=c;return s;}
  static GUIStyle ButtonStyle(Texture2D tex,Color c,int size){var s=new GUIStyle(GUI.skin.button){fontSize=size,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,border=new RectOffset(14,14,14,14),padding=new RectOffset(10,10,5,5)};s.normal.background=s.hover.background=s.active.background=s.focused.background=tex;s.normal.textColor=s.hover.textColor=s.active.textColor=s.focused.textColor=c;return s;}
  void Styles(){if(heading!=null)return;cardTexture=Rounded(new Color(1,1,1,.95f));buttonTexture=Rounded(Accent);secondaryTexture=Rounded(new Color(.91f,.90f,.98f));heading=Text(29,Ink,FontStyle.Bold);body=Text(18,Ink,FontStyle.Bold);muted=Text(14,Subtle);center=Text(22,Ink,FontStyle.Bold,TextAnchor.MiddleCenter);metric=Text(27,Accent,FontStyle.Bold);smallText=Text(13,Subtle);centerMuted=Text(14,Subtle,FontStyle.Normal,TextAnchor.MiddleCenter);cardStyle=new GUIStyle(GUIStyle.none){border=new RectOffset(14,14,14,14)};cardStyle.normal.background=cardTexture;primary=ButtonStyle(buttonTexture,Color.white,19);secondary=ButtonStyle(secondaryTexture,Accent,17);}
  void Card(Rect r){GUI.Box(r,GUIContent.none,cardStyle);}
  void Fill(Rect r,Color color){var old=GUI.color;GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;}
  void OnGUI(){
   if(session==null||!EnergyActive)return;var safe=SafeScreen();float scale=LayoutScale(safe);if(scale<=0)return;float w=safe.width/scale,h=safe.height/scale;
   var matrix=GUI.matrix;var oldColor=GUI.color;GUI.matrix=Matrix4x4.TRS(new Vector3(safe.xMin,Screen.height-safe.yMax,0),Quaternion.identity,new Vector3(scale,scale,1));GUI.color=Color.white;Styles();SuppressAtlasMouse();
   if(session.Mode==SessionMode.Garage){if(replayPanel){if(!CanvasReplayActive)DrawReplay(w,h);}else if(libraryPanel){if(!CanvasLibraryActive)DrawArenaLibrary(w,h);}else if(mapEditor){if(!CanvasEditorActive)DrawMapEditor(w,h);}else if(atlasPanel){if(!CanvasAtlasActive)DrawAtlas(w,h);}else if(creativePanel){if(!CanvasSettingsActive){if(!CanvasHistoryActive)DrawCreativeMenu(w,h);}}else if(!GarageCanvasActive)DrawGarage(w,h);}else if(board!=null&&!CanvasHudActive){DrawModernHud(w,h);if(session.Mode==SessionMode.Paused)DrawOverlay(w,h,false);else if(session.Mode==SessionMode.Result)DrawOverlay(w,h,true);}
   GUI.matrix=matrix;GUI.color=oldColor;
  }
  void DrawGarage(float w,float h){
   GUI.Label(new Rect(20,12,w-40,41),"TRAM.IO",heading);GUI.Label(new Rect(20,51,w-40,24),"Гараж • офлайн-игра",muted);
   Card(new Rect(20,90,w-40,67));GUI.Label(new Rect(35,97,190,20),"ЛИЧНЫЙ РЕКОРД",smallText);GUI.Label(new Rect(35,115,190,33),$"{record:F1}%",metric);GUI.Label(new Rect(w-150,108,115,30),"Без рекламы",muted);
   DrawFeedbackOptions(w);if(GUI.Button(new Rect(20,206,w-40,39),"Режимы · цвета · статистика",secondary))creativePanel=true;if(GUI.Button(new Rect(20,252,w-40,39),"Карты мира и арены",secondary))OpenAtlas();if(GUI.Button(new Rect(20,298,w-40,39),"Мои карты · "+library.maps.Count,secondary))OpenArenaLibrary();var spec=TramCatalog.Get(selected);float y=h-320;
   Card(new Rect(20,y,w-40,134));GUI.Label(new Rect(30,y+7,w-60,35),GarageSession.DisplayName(selected),center);
   var info=spec.Sections==1?"1 секция":$"{spec.Sections} секции";GUI.Label(new Rect(w/2-85,y+39,170,25),$"{info}  ·  {selected} из {TramCatalog.Count}",centerMuted);
   if(GUI.Button(new Rect(36,y+72,64,45),"‹",secondary))ChangeSelection(-1);
   if(GUI.Button(new Rect(w-100,y+72,64,45),"›",secondary))ChangeSelection(1);
   for(int i=1;i<=TramCatalog.Count;i++)Fill(new Rect(w/2-39+(i-1)*15,y+92,9,9),i==selected?Accent:new Color(.8f,.8f,.88f));
   DrawMatchOptions(w,h);
   if(GUI.Button(new Rect(20,h-82,w-40,60),Observer?"Наблюдать":mode==PlayMode.Endless?"Бесконечная игра":timedMode?"Последний рейс":"Играть",primary))BeginMatch();
  }
  void DrawHud(float w,float h){
   Card(new Rect(12,12,w-24,146));
   GUI.Label(new Rect(25,17,w-150,26),Observer?"Бот: "+GarageSession.DisplayName(CameraRider().variant):GarageSession.DisplayName(selected),body);
   GUI.Label(new Rect(25,45,130,38),$"{Percent(CameraRider().id):F1}%",metric);GUI.Label(new Rect(25,81,170,22),"Захвачено",smallText);
   Fill(new Rect(25,107,130,9),new Color(.88f,.88f,.94f));Fill(new Rect(25,107,130*Mathf.Clamp01(Percent(CameraRider().id)/100),9),Palette[CameraRider().id]);
   GUI.Label(new Rect(25,124,170,24),$"Устранено: {CameraRider().kills}",smallText);
   bool running=session.IsRunning;
   if(running&&GUI.Button(new Rect(w-77,22,51,39),"Ⅱ",secondary))PauseGame();
   leaderboard.Clear();foreach(var r in riders)if(r.alive)leaderboard.Add(r);leaderboard.Sort((a,b)=>{int cmp=board.Count(b.id).CompareTo(board.Count(a.id));return cmp==0?a.id.CompareTo(b.id):cmp;});
   for(int i=0;i<Mathf.Min(3,leaderboard.Count);i++){var r=leaderboard[i];float y=64+i*25;Fill(new Rect(w-211,y+5,9,12),Palette[r.id]);GUI.Label(new Rect(w-197,y,175,25),$"{GarageSession.DisplayName(r.variant)}  {Percent(r.id):F1}%",smallText);}
   Card(new Rect(12,h-132,124,120));GUI.DrawTexture(new Rect(20,h-125,108,105),map,ScaleMode.StretchToFill);float px=20+CameraRider().pos.x/N*108,py=h-125+(1-CameraRider().pos.y/N)*105;Fill(new Rect(px-2,py-2,5,5),Color.white);
   if(!Observer)DrawBoostHud(w,h);if(timedMode||Observer){int left=Mathf.Max(0,Mathf.CeilToInt(CreativeRules.TimedSeconds-simulationTime));Card(new Rect(w-114,h-132,102,40));GUI.Label(new Rect(w-110,h-129,94,34),$"{left/60:00}:{left%60:00}",center);}
   int combo=Observer?0:progress.Current(simulationTime);if(combo>1){Card(new Rect(w/2-73,166,146,34));GUI.Label(new Rect(w/2-65,169,130,28),$"Серия ×{combo}",centerMuted); }
   if(Observer){if(running&&GUI.Button(new Rect(151,h-53,w-163,39),"Другой вагон ›",secondary))NextWatched();}else GUI.Label(new Rect(151,h-53,w-163,24),"Веди пальцем для поворота",smallText);
  }
  void DrawOverlay(float w,float h,bool result){
   Fill(new Rect(0,0,w,h),new Color(.09f,.08f,.18f,.48f));float width=Mathf.Min(w-40,340),x=(w-width)/2,y=h/2-160;
   Card(new Rect(x,y,width,320));GUI.Label(new Rect(x+10,y+16,width-20,44),result?(Observer?"Наблюдение завершено":won?"Победа!":drawResult?"Ничья":"Матч окончен"):"Пауза",center);
   GUI.Label(new Rect(x+16,y+64,width-32,32),Observer?"Матч ботов · без статистики":result?$"Территория: {Percent(1):F1}%":GarageSession.DisplayName(selected),body);
   if(!Observer)GUI.Label(new Rect(x+16,y+97,width-32,27),$"Рекорд арены: {arenaRecord:F1}%  ·  Устранено: {riders[0].kills}",muted);
   if(result&&!Observer){GUI.Label(new Rect(x+16,y+124,width-32,23),$"Пик: {progress.Peak:F1}%  ·  Серия: {progress.BestCombo}",muted);GUI.Label(new Rect(x+16,y+147,width-32,23),$"Время: {(int)simulationTime/60:00}:{(int)simulationTime%60:00}",muted);}
   if(GUI.Button(new Rect(x+16,y+183,width-32,52),result?"Играть снова":"Продолжить",primary)){if(result)BeginMatch();else ResumeGame();}
   if(GUI.Button(new Rect(x+16,y+247,width-32,52),"В гараж",secondary))ShowGarage();
  }
  void OnDestroy(){ResetInput();DisposeDiagnostics();RestoreQuality();DisposeCanvasEditor();DisposeCanvasExtras();DisposeCanvasPanels();DisposeGarageCanvas();DisposeCanvasHud();DisposeAtlas();CloseReplay();if(draftTexture)Destroy(draftTexture);DisposeGarage();DisposeMatch();cameraLease?.Dispose();cameraLease=null;cam=null;if(sun)Destroy(sun.gameObject);if(arenaPreview)Destroy(arenaPreview);if(cardTexture)Destroy(cardTexture);if(buttonTexture)Destroy(buttonTexture);if(secondaryTexture)Destroy(secondaryTexture);}
 }
}
