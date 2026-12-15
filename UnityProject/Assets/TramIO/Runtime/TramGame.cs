using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace TramIO {
 public sealed partial class TramGame : MonoBehaviour {
  const int N=96; const float Speed=8f;
  readonly Color32[] Palette={new Color32(224,248,241,255),new Color32(176,107,246,255),new Color32(255,87,185,255),new Color32(28,164,240,255),new Color32(255,153,42,255),new Color32(52,199,121,255),new Color32(236,85,91,255)};
  sealed class Rider {public int id,variant,x,y,kills,phase;public Vector2 pos,dir,target,home;public bool outNow,alive=true;public float until,nextDecision,respawnAt;public GameObject model;public TramVisual visual;public MotionHistory motion;public LineRenderer line;public BotProfile profile;public RiderBoost boost=new RiderBoost();public readonly List<Vector3> path=new List<Vector3>();}
  readonly MatchProgress progress=new MatchProgress(); Board board; BotPlanner planner; readonly List<Rider> riders=new List<Rider>(); Camera cam; Texture2D map; Mesh mesh; TerritoryRenderer territories; Color32[] pixels; bool dirty,geometryDirty,ended,won; float record,finalPercent;  int selected=>session.Selected; float simulationTime; readonly SimulationClock clock=new SimulationClock(); float arenaRecord; readonly MapRefreshGate mapGate=new MapRefreshGate(); static readonly Unity.Profiling.ProfilerMarker MapMarker=new Unity.Profiling.ProfilerMarker("TramIO.Minimap"), TerritoryMarker=new Unity.Profiling.ProfilerMarker("TramIO.Territories");
  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Boot(){if(FindFirstObjectByType<TramGame>()==null)new GameObject("Tram.io").AddComponent<TramGame>();}
  void Start(){InitEnergy();Application.targetFrameRate=30; Screen.orientation=ScreenOrientation.Portrait; QualitySettings.vSyncCount=0; record=PlayerPrefs.GetFloat("tram.best",0); session=new GarageSession(PlayerPrefs.GetInt("tram.selected",1)); LoadMatchOptions(); LoadCreative(); LoadCustomArena(); LoadFeedbackOptions(); SetupEnvironment(); LoadQuality(); ShowGarage();}
  Material Mat(Color c){var shader=Shader.Find(GraphicsSettings.currentRenderPipeline==null?"Standard":"Universal Render Pipeline/Lit");if(shader==null)shader=Shader.Find("Standard");var template=Resources.Load<Material>("TramBase");var m=template!=null&&template.shader==shader?new Material(template):new Material(shader);m.color=c;if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.68f);if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",.68f);return m;}
  void Init(){
   simulationTime=0; watchedId=1; nextRespawnCheck=0; clock.Reset(); arenaRecord=PlayerPrefs.GetFloat(ArenaRecordKey(),0); mapGate.Reset(); ended=won=drawResult=false;finalPercent=0;riders.Clear();ResetInput(); board=CreateBoard(); planner=new BotPlanner(N); pixels=new Color32[N*N]; map=new Texture2D(N,N,TextureFormat.RGBA32,false);map.filterMode=FilterMode.Point;map.wrapMode=TextureWrapMode.Clamp;
   ConfigureMatchCamera();
   matchRoot=new GameObject("Match");
   BuildArena();
   var surface=new GameObject("Territories");surface.transform.SetParent(matchRoot.transform);mesh=new Mesh(){name="Territory surface",indexFormat=IndexFormat.UInt32};surface.AddComponent<MeshFilter>().sharedMesh=mesh;// Per-owner mesh submaterials carry colors.
   var mats=new Material[Palette.Length-1];for(int i=1;i<Palette.Length;i++){var m=WorldMat(Palette[i]);if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.42f);if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",.42f);mats[i-1]=m;}surface.AddComponent<MeshRenderer>().sharedMaterials=mats;territories=new TerritoryRenderer(mesh,mats.Length);
   var starts=MatchVariation.ShuffleStarts(ArenaRules.Starts(board),Random.Range(0,int.MaxValue));for(int i=0;i<6;i++){var start=starts[i];var pos=new Vector2(start.x+.5f,start.y+.5f);var r=new Rider{id=i+1,variant=session.TramForSlot(i),profile=BotProfile.For(i+1),pos=pos,home=pos,dir=Vector2.up};r.x=(int)r.pos.x;r.y=(int)r.pos.y; r.target=r.pos+Vector2.up*8;r.model=MakeTram(r.id,r.variant);r.model.transform.SetParent(matchRoot.transform);r.visual=r.model.GetComponent<TramVisual>();r.motion=new MotionHistory(256);r.motion.Reset(r.pos.x,r.pos.y,r.dir.x,r.dir.y);r.model.transform.position=new Vector3(r.pos.x,.13f,r.pos.y);r.visual.Pose(r.motion,r.dir,0);r.line=CreateTrail(r.id);riders.Add(r);board.Seed(r.id,r.x,r.y,3);}
   progress.Reset(Percent(1));ResetBonuses();InitFeedback();dirty=geometryDirty=true;UpdateVisuals();Follow(true);BeginRecording();
  }
  GameObject MakeTram(int id,int variant){var spec=TramCatalog.Get(variant);var root=new GameObject(spec.Name);root.AddComponent<TramVisual>().Build(spec,BodyColor(id),Mat,Palette[id]);return root;}
  LineRenderer CreateTrail(int id){var go=new GameObject("Trail "+id);go.transform.SetParent(matchRoot.transform);var l=go.AddComponent<LineRenderer>();l.useWorldSpace=true;l.alignment=LineAlignment.View;l.widthMultiplier=.72f;l.numCornerVertices=5;l.numCapVertices=6;l.positionCount=0;l.sharedMaterial=WorldMat(Palette[id]);l.shadowCastingMode=ShadowCastingMode.Off;l.receiveShadows=false;return l;}
  void ClearTrail(Rider r){r.path.Clear();r.line.positionCount=0;}
  void AddTrail(Rider r,Vector2 position){var v=new Vector3(position.x,.24f,position.y);if(r.path.Count>0&&(r.path[r.path.Count-1]-v).sqrMagnitude<.20f)return;r.path.Add(v);r.line.positionCount=r.path.Count;r.line.SetPosition(r.path.Count-1,v);}
  void Update(){if(session==null)return;if(!TickEnergy())return;TickQuality();TickDiagnostics();if(session.Mode==SessionMode.Garage){TickAtlas();TickGaragePresentation();if(replayPanel)AdvanceReplay();return;}if(session.Mode==SessionMode.Result){if(Application.isFocused)UpdateFeedback(Time.unscaledDeltaTime);return;}if(!session.IsRunning||board==null||ended)return;if(Input.GetKeyDown(KeyCode.Escape)){PauseGame();return;}if(!Observer)ReadInput();int ticks=clock.Advance(Time.deltaTime);float dt=ticks*(float)SimulationClock.Step;
   for(int tick=0;tick<ticks&&!ended;tick++){
    simulationTime+=(float)SimulationClock.Step;
    // All bots choose from the pre-move board. Movement and capture are committed in batches.
    CaptureRivalMotion();
    foreach(var r in riders)if(r.alive&&(r.id!=1||Observer))Bot(r);
    MoveTogether((float)SimulationClock.Step);
    if(!ended){UpdateBonuses();RespawnBots();CompleteTimedIfNeeded();CheckObserverFinish();}
    if(ExtendedRules.EndOnArea(mode)&&!ended&&board.Count(1)>=board.PlayableCount*.9f){won=ended=true;Save();}CaptureReplay();
   }
   UpdateFeedback(dt);
   foreach(var r in riders){if(!r.alive)continue;if(r.outNow)AddTrail(r,r.pos);r.model.transform.position=new Vector3(r.pos.x,.13f,r.pos.y);if(dt>0)r.visual.Pose(r.motion,r.dir,dt);}
   if(dirty||geometryDirty)UpdateVisuals();Follow(false);if(ended){if(dirty||geometryDirty)UpdateVisuals(true);FinishFeedback();SaveReplay();StoreResult();session.Finish();ApplyFrameBudget();ResetInput();}
  }
  void ReadInput(){var r=riders[0];Vector2 v=new Vector2((Input.GetKey(KeyCode.RightArrow)||Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.LeftArrow)||Input.GetKey(KeyCode.A)?1:0),(Input.GetKey(KeyCode.UpArrow)||Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.DownArrow)||Input.GetKey(KeyCode.S)?1:0));if(v.sqrMagnitude>.1f)r.dir=v.normalized;
   v=ReadSteeringPointer();if(v.sqrMagnitude>0)r.dir=v.normalized;
  }
  readonly RivalMotion[] rivalMotion=new RivalMotion[6];
  float RiderSpeed(Rider r)=>Speed*(r.id==1&&!Observer?1:MatchRules.BotSpeed)*r.boost.Multiplier(simulationTime);
  void CaptureRivalMotion(){
   System.Array.Clear(rivalMotion,0,rivalMotion.Length);
   foreach(var r in riders)if(r.alive){float speed=RiderSpeed(r);rivalMotion[r.id-1]=new RivalMotion(r.id,r.pos.x,r.pos.y,r.dir.x*speed,r.dir.y*speed);}
  }
  void Bot(Rider r){
   if(simulationTime<r.nextDecision)return;
   var profile=r.profile;r.nextDecision=simulationTime+profile.DecisionInterval;
   float oldAngle=Mathf.Atan2(r.dir.y,r.dir.x);
   bool outside=board.Owner(r.x,r.y)!=r.id;
   var threat=new BotThreat(r.id,r.pos.x,r.pos.y,profile.Awareness,RiderSpeed(r),rivalMotion);
   // Recover toward current ownership, not a stale home coordinate.
   if(outside&&(r.phase>=2||Vector2.Distance(r.pos,r.home)>profile.MaxExcursion||simulationTime>r.until||threat.TrailThreatened(board))){
    r.phase=2;
    if(planner.TryReturn(board,r.id,r.x,r.y,out int hx,out int hy)){
     r.target=new Vector2(hx+.5f,hy+.5f);Vector2 step=r.target-r.pos;
     // Follow the BFS first step exactly; weighted steering could undo the safe route.
     if(step.sqrMagnitude>.0001f)r.dir=step.normalized;return;
    }
    // No reachable home: survive with existing local steering instead of targeting stale land.
    r.target=r.pos+r.dir*3;
   }else if(!outside){
    if(profile.Aggression>=.7&&BotIntercept.TryChoose(board,r.id,r.pos.x,r.pos.y,profile.Awareness,RiderSpeed(r),Speed*RiderBoost.MaxMultiplier,rivalMotion,out int ax,out int ay)){
     r.home=r.pos;r.phase=0;r.until=simulationTime+2.5f;r.target=new Vector2(ax+.5f,ay+.5f);
    }else if(r.phase==2||simulationTime>r.until||Vector2.Distance(r.pos,r.target)<1.5f){
     r.home=r.pos;r.phase=0;r.until=simulationTime+Random.Range(3.5f,5.5f);
     float preferred=Random.Range(0f,2*Mathf.PI);
     if(planner.TryExpansion(board,r.id,r.pos.x,r.pos.y,preferred,profile.LoopDistance,out double ex,out double ey))r.target=new Vector2((float)ex,(float)ey);
     else r.target=r.pos+new Vector2(Mathf.Cos(preferred),Mathf.Sin(preferred))*profile.LoopDistance;
    }
   }else if(Vector2.Distance(r.pos,r.target)<1.2f){
    if(r.phase==0){Vector2 radial=(r.pos-r.home).normalized;r.target=r.pos+new Vector2(-radial.y,radial.x)*profile.LoopDistance*.65f;r.phase=1;}
    else{r.phase=2;r.nextDecision=0;return;}
   }
   r.target=new Vector2(Mathf.Clamp(r.target.x,2,N-2),Mathf.Clamp(r.target.y,2,N-2));
   Vector2 desired=r.target-r.pos;float desiredAngle=desired.sqrMagnitude>.01f?Mathf.Atan2(desired.y,desired.x):oldAngle;
   double angle=CloneBotSteering.Choose(board,r.id,r.pos.x,r.pos.y,oldAngle,desiredAngle,r.phase==2,profile.Aggression,threat);
   r.dir=new Vector2((float)System.Math.Cos(angle),(float)System.Math.Sin(angle));
  }
  readonly CellMove[] stepMoves=new CellMove[6];readonly int[] closing=new int[6],beforeCapture=new int[6];
  readonly CollisionBatch directCuts=new CollisionBatch(6);
  void MoveTogether(float dt){
   int count=0;
   foreach(var r in riders){
    if(!r.alive)continue;
    var next=r.pos+r.dir*RiderSpeed(r)*dt;
    if(next.x<.05f||next.y<.05f||next.x>N-.05f||next.y>N-.05f||!board.Inside((int)next.x,(int)next.y)){
     if(r.id==1&&!Observer){stepMoves[count++]=new CellMove(r.id,-1,-1,true);continue;}
     double heading=CloneBotSteering.Choose(board,r.id,r.pos.x,r.pos.y,Mathf.Atan2(r.dir.y,r.dir.x),Mathf.Atan2(-r.dir.y,-r.dir.x),r.phase==2,r.profile.Aggression);
     r.dir=new Vector2((float)System.Math.Cos(heading),(float)System.Math.Sin(heading));r.target=r.pos+r.dir*4;r.nextDecision=simulationTime+.1f;continue;
    }
    int x=(int)next.x,y=(int)next.y;r.pos=next;r.motion.Push(next.x,next.y);
    if(x==r.x&&y==r.y)continue;r.x=x;r.y=y;if((r.id!=1||Observer)&&r.phase==2)r.nextDecision=0;
    stepMoves[count++]=new CellMove(r.id,x,y);
   }
   directCuts.Resolve(board,stepMoves,count);ApplyDeaths(directCuts);
   int closures=0;
   for(int i=0;i<count;i++){
    var m=stepMoves[i];var r=riders[m.Id-1];if(!r.alive)continue;
    if(board.Owner(m.X,m.Y)==r.id){if(r.outNow){closing[closures]=r.id;beforeCapture[closures++]=board.Count(r.id);}}
    else{if(!r.outNow){ClearTrail(r);AddTrail(r,r.pos);}r.outNow=true;board.Trail(m.X,m.Y,r.id);dirty=true;}
   }
   if(closures>0){
    var cuts=board.CaptureTogether(closing,closures);
    for(int i=0;i<closures;i++){
     var r=riders[closing[i]-1];if(r.id==1&&!Observer){progress.Capture(simulationTime,Percent(1),board.Count(1)-beforeCapture[i]);Save();}
     Feedback(FeedbackKind.Capture,r.pos,r.id);r.outNow=false;ClearTrail(r);r.home=r.pos;r.phase=0;r.until=0;
    }
    dirty=geometryDirty=true;ApplyDeaths(cuts);
   }
   if(Observer){CheckObserverFinish();return;}
   int live=0;foreach(var r in riders)if(r.alive)live++;
   var result=StepOutcome.Evaluate(riders[0].alive,live,mode);
   if(result!=StepResult.Continue){ended=true;won=result==StepResult.Win;drawResult=result==StepResult.Draw;if(won)Save();}
  }
  void ApplyDeaths(CollisionBatch cuts){
   // Credit all causes before removing anyone; a mutual cut can count for both.
   foreach(var r in riders){if(!r.alive||!cuts.Dead(r.id))continue;int actor=cuts.Actor(r.id);if(actor>0&&actor<=riders.Count&&actor!=r.id&&riders[actor-1].alive)riders[actor-1].kills++;}
   foreach(var r in riders){if(!r.alive||!cuts.Dead(r.id))continue;Feedback(FeedbackKind.Elimination,r.pos,cuts.Actor(r.id),r.id);if(r.id==1&&!Observer){finalPercent=Percent(1);Save();}r.alive=false;r.model.SetActive(false);ClearTrail(r);board.Remove(r.id);dirty=geometryDirty=true;r.respawnAt=simulationTime+ExtendedRules.RespawnDelay;}
  }
  float Percent(int id)=>id==1&&!Observer&&ended&&!won?finalPercent:100f*board.Count(id)/board.PlayableCount;
  void Save(){if(Observer)return;float p=Percent(1);float overall=MatchVariation.Best(record,p),local=MatchVariation.Best(arenaRecord,p);if(overall==record&&local==arenaRecord)return;record=overall;arenaRecord=local;PlayerPrefs.SetFloat("tram.best",record);PlayerPrefs.SetFloat(ArenaRecordKey(),arenaRecord);PlayerPrefs.Save();}
  void Follow(bool instant){var p=CameraRider().pos;var target=new Vector3(p.x,32,p.y);float size=CameraSize();cam.orthographicSize=instant?size:Mathf.Lerp(cam.orthographicSize,size,1-Mathf.Exp(-Time.deltaTime*2));cam.transform.position=instant?target:Vector3.Lerp(cam.transform.position,target,1-Mathf.Exp(-Time.deltaTime*8));}
  void UpdateVisuals(bool force=false){
   bool refresh=mapGate.Try(simulationTime,force||geometryDirty||ended);
   if(dirty&&refresh){using(MapMarker.Auto()){
   for(int y=0;y<N;y++)for(int x=0;x<N;x++){int o=board.Owner(x,y),t=board.TrailAt(x,y);pixels[y*N+x]=!board.Inside(x,y)?new Color32(54,58,77,255):t==0?Palette[o]:(Color32)Color.Lerp(Palette[t],Color.white,.3f);}map.SetPixels32(pixels);map.Apply(false);dirty=false;}}
   if(geometryDirty){geometryDirty=false;using(TerritoryMarker.Auto()){territories.Rebuild(board);}}
  }
 }
}
