using UnityEngine;
namespace TramIO {
 public sealed partial class TramGame {
  PlayMode mode; int cameraOption,watchedId=1; float nextRespawnCheck;
  bool Observer=>mode==PlayMode.Observer;
  ArenaLibrary library; bool libraryPanel; int libraryPage;string deleteCandidate;
  static readonly string[] ModeNames={"Классический режим","Последний рейс · 3 мин","Бесконечный режим","Наблюдение за ботами"};
  static readonly string[] CameraNames={"Динамический","Близкий","Широкий"};
  string ModeLabel()=>ModeNames[(int)mode]; string CameraLabel()=>CameraNames[cameraOption];
  string EntryMode(MatchEntry e)=>ModeNames[(int)ExtendedRules.ModeFrom(e.timed?1:e.mode)];
  void LoadExtendedOptions(){mode=ExtendedRules.ModeFrom(PlayerPrefs.GetInt("tram.mode",PlayerPrefs.GetInt("tram.timed",0)!=0?1:0));cameraOption=Mathf.Clamp(PlayerPrefs.GetInt("tram.camera",0),0,2);}
  Rider CameraRider(){if(!Observer)return riders[0];var r=riders[watchedId-1];if(r.alive)return r;foreach(var a in riders)if(a.alive){watchedId=a.id;return a;}return r;}
  void NextWatched(){for(int i=1;i<=riders.Count;i++){int j=(watchedId-1+i)%riders.Count;if(riders[j].alive){watchedId=j+1;return;}}}
  float CameraSize()=>cameraOption==1?15:cameraOption==2?27:Mathf.Lerp(17,24,Mathf.Clamp01(Percent(CameraRider().id)/65f));
  void CheckObserverFinish(){if(!Observer||ended)return;int live=0;foreach(var r in riders)if(r.alive)live++;if(live<=1||CreativeRules.TimeExpired(simulationTime)){ended=true;won=false;}}
  void RespawnBots(){if(mode!=PlayMode.Endless||simulationTime<nextRespawnCheck)return;nextRespawnCheck=simulationTime+1;
   foreach(var r in riders){if(r.id==1||r.alive||simulationTime<r.respawnAt)continue;
    bool Clear(int x,int y){var p=new Vector2(x+.5f,y+.5f);foreach(var other in riders)if(other.alive&&(other.pos-p).sqrMagnitude<100)return false;foreach(var pickup in pickups)if(Mathf.Abs(pickup.x-x)<=4&&Mathf.Abs(pickup.y-y)<=4)return false;return true;}
    if(!ExtendedRules.TrySpawn(board,Random.Range(0,N*N),Clear,out int sx,out int sy))continue;
    r.pos=r.home=new Vector2(sx+.5f,sy+.5f);r.x=sx;r.y=sy;r.dir=Vector2.up;r.target=r.pos+Vector2.up*8;r.outNow=false;r.phase=0;r.until=0;r.nextDecision=0;r.boost=new RiderBoost();r.motion.Reset(r.pos.x,r.pos.y,0,1);ClearTrail(r);board.Seed(r.id,sx,sy,3);r.model.transform.position=new Vector3(r.pos.x,.13f,r.pos.y);r.visual.Pose(r.motion,r.dir,0);r.model.SetActive(true);r.alive=true;dirty=geometryDirty=true;
   }
  }
  void LoadArenaLibrary(){try{library=JsonUtility.FromJson<ArenaLibrary>(PlayerPrefs.GetString("tram.custom.library",""));}catch(System.ArgumentException){library=null;}if(library==null)library=new ArenaLibrary();if(library.maps==null)library.maps=new System.Collections.Generic.List<SavedArena>();library.maps.RemoveAll(m=>m==null||string.IsNullOrEmpty(m.id)||string.IsNullOrEmpty(m.code));if(library.maps.Count>ArenaLibrary.Capacity)library.maps.RemoveRange(ArenaLibrary.Capacity,library.maps.Count-ArenaLibrary.Capacity);}
  void PersistLibrary(){PlayerPrefs.SetString("tram.custom.library",JsonUtility.ToJson(library));PlayerPrefs.Save();}
  void RestoreLibrarySelection(){if(customMask!=null&&library.Save(customMask,out _))PersistLibrary();}
  void OpenArenaLibrary(){libraryPanel=true;libraryPage=0;deleteCandidate=null;}
  void SelectSaved(string id){if(!library.TryLoad(id,out var mask))return;customMask=mask;customId=id;customActive=true;PlayerPrefs.SetString("tram.custom.mask",CustomArena.Encode(mask));PlayerPrefs.SetInt("tram.custom.active",1);PlayerPrefs.Save();RefreshArenaPreview();libraryPanel=false;}
  void DeleteSaved(string id){if(deleteCandidate!=id){deleteCandidate=id;return;}library.Remove(id);if(customId==id){customMask=null;customId=null;UseBuiltIn();PlayerPrefs.DeleteKey("tram.custom.mask");RefreshArenaPreview();}PersistLibrary();deleteCandidate=null;}
  void DrawArenaLibrary(float w,float h){Card(new Rect(20,12,w-40,h-24));float x=35,bw=w-70;GUI.Label(new Rect(x,25,bw,42),"Мои карты",heading);GUI.Label(new Rect(x,70,bw,24),$"{library.maps.Count} / {ArenaLibrary.Capacity} · выбери арену",muted);
   int perPage=Mathf.Max(1,(int)((h-240)/60)),pages=Mathf.Max(1,(library.maps.Count+perPage-1)/perPage);libraryPage=Mathf.Clamp(libraryPage,0,pages-1);float y=107;
   for(int i=libraryPage*perPage;i<Mathf.Min(library.maps.Count,(libraryPage+1)*perPage);i++){var m=library.maps[i];string id=m.id;string shortId=id.Substring(0,Mathf.Min(8,id.Length));if(GUI.Button(new Rect(x,y,bw-110,45),$"Карта {shortId} {(customActive&&customId==id?"✓":"")}",secondary)){SelectSaved(id);return;}if(GUI.Button(new Rect(x+bw-105,y,105,45),deleteCandidate==id?"Удалить?":"Удалить",secondary)){DeleteSaved(id);return;}y+=60;}
   if(GUI.Button(new Rect(x,h-137,65,42),"‹",secondary))libraryPage=Mathf.Max(0,libraryPage-1);GUI.Label(new Rect(x+70,h-137,bw-140,42),$"{libraryPage+1} / {pages}",centerMuted);if(GUI.Button(new Rect(x+bw-65,h-137,65,42),"›",secondary))libraryPage=Mathf.Min(pages-1,libraryPage+1);
   if(GUI.Button(new Rect(x,h-78,bw*.5f-3,48),"Назад",secondary))libraryPanel=false;if(GUI.Button(new Rect(x+bw*.5f+3,h-78,bw*.5f-3,48),"Новая карта",primary)){libraryPanel=false;OpenMapEditor();}
  }
 }
}
