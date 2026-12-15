using UnityEngine;
namespace TramIO {
 public sealed partial class TramGame {
  int arenaSeed,paintIndex,teamIndex,season;bool timedMode=>mode==PlayMode.Timed;bool drawResult,creativePanel,historyPanel,bestFirst;string seedText;LocalHistory history;int historyPage;
  static readonly Color32[] DefaultColors={new Color32(224,248,241,255),new Color32(176,107,246,255),new Color32(255,87,185,255),new Color32(28,164,240,255),new Color32(255,153,42,255),new Color32(52,199,121,255),new Color32(236,85,91,255)};
  static readonly Color32[] SeasonColors={new Color32(224,248,241,255),new Color32(225,237,251,255),new Color32(248,232,206,255),new Color32(213,241,219,255)};
  static readonly string[] SeasonNames={"Классика","Зима","Осень","Лето"};
  static int Index(int value,int n)=>((value%n)+n)%n;
  void ApplyPalette(){System.Array.Copy(DefaultColors,Palette,Palette.Length);Palette[0]=SeasonColors[season];var c=Palette[1];Palette[1]=Palette[teamIndex+1];Palette[teamIndex+1]=c;}
  void LoadCreative(){arenaSeed=PlayerPrefs.GetInt("tram.seed",12345);seedText=arenaSeed.ToString();LoadExtendedOptions();paintIndex=Index(PlayerPrefs.GetInt("tram.paint",0),6);teamIndex=Index(PlayerPrefs.GetInt("tram.team",0),6);season=Index(PlayerPrefs.GetInt("tram.season",0),4);ApplyPalette();try{history=JsonUtility.FromJson<LocalHistory>(PlayerPrefs.GetString("tram.history",""));}catch(System.ArgumentException){history=null;}if(history==null)history=new LocalHistory();if(history.entries==null)history.entries=new System.Collections.Generic.List<MatchEntry>();history.EnsureGallery();}
  void SaveCreative(){PlayerPrefs.SetInt("tram.seed",arenaSeed);PlayerPrefs.SetInt("tram.timed",timedMode?1:0);PlayerPrefs.SetInt("tram.mode",(int)mode);PlayerPrefs.SetInt("tram.camera",cameraOption);PlayerPrefs.SetInt("tram.paint",paintIndex);PlayerPrefs.SetInt("tram.team",teamIndex);PlayerPrefs.SetInt("tram.season",season);PlayerPrefs.Save();}
  Color BodyColor(int id)=>id==1?(Color)DefaultColors[paintIndex+1]:Palette[id];
  string ArenaRecordKey()=>(customActive?"tram.best.custom."+customId:MatchVariation.RecordKey(arenaShape))+(timedMode?".timed":mode==PlayMode.Endless?".endless":""); // generated maps share one bounded record
  void CompleteTimedIfNeeded(){if(!timedMode||ended||!CreativeRules.TimeExpired(simulationTime))return;int other=0;foreach(var r in riders)if(r.id!=1&&r.alive)other=Mathf.Max(other,board.Count(r.id));int result=CreativeRules.CompareTerritory(board.Count(1),other);finalPercent=Percent(1);won=result>0;drawResult=result==0;ended=true;Save();}
  void StoreResult(){if(Observer)return;history.Add(new MatchEntry{arena=ActiveArenaName(),seed=!customActive&&MatchRules.IsGenerated(arenaShape)?arenaSeed:0,kills=riders[0].kills,combo=progress.BestCombo,seconds=(int)simulationTime,peak=progress.Peak,timed=timedMode,mode=(int)mode,win=won,draw=drawResult});PlayerPrefs.SetString("tram.history",JsonUtility.ToJson(history));PlayerPrefs.Save();}
  void DrawCreativeMenu(float w,float h){
   Card(new Rect(20,12,w-40,h-24));GUI.Label(new Rect(35,25,w-70,42),historyPanel?"История матчей":"Настройки игры",heading);
   float x=35,bw=w-70,y=85;
   if(historyPanel){
    GUI.Label(new Rect(x,y,bw,28),$"Матчи: {history.matches}  ·  Победы: {history.wins}",body);y+=32;
    GUI.Label(new Rect(x,y,bw,28),$"Устранено: {history.kills}  ·  Пик: {history.best:F1}%",muted);y+=35;
    GUI.Label(new Rect(x,y,bw,25),"Личные достижения",body);y+=27;
    GUI.Label(new Rect(x,y,bw,25),$"{(history.wins>0?"✓":"○")} Первая победа  {(history.best>=50?"✓":"○")} Половина арены",smallText);y+=31;
    GUI.Label(new Rect(x,y,bw,25),$"{(history.kills>=50?"✓":"○")} 50 соперников  {(history.matches>=20?"✓":"○")} 20 матчей",smallText);y+=28;
    GUI.Label(new Rect(x,y,bw,25),$"{(history.best>=90?"✓":"○")} 90% арены  {(history.wins>=10?"✓":"○")} 10 побед",smallText);y+=32;
    if(GUI.Button(new Rect(x,y,bw,35),bestFirst?"Лучшие за всё время":"Последние матчи",secondary)){bestFirst=!bestFirst;historyPage=0;}y+=43;var entries=new System.Collections.Generic.List<MatchEntry>(bestFirst?history.bestEntries:history.entries);
    int pageSize=Mathf.Max(1,(int)((h-145-y)/47)),pages=Mathf.Max(1,(entries.Count+pageSize-1)/pageSize);historyPage=Mathf.Clamp(historyPage,0,pages-1);
    for(int i=historyPage*pageSize;i<Mathf.Min(entries.Count,(historyPage+1)*pageSize);i++){var e=entries[i];if(e==null)continue;GUI.Label(new Rect(x,y,bw,22),$"{e.arena} · {(e.win?"Победа":e.draw?"Ничья":"Матч окончен")} · {e.peak:F1}%",smallText);GUI.Label(new Rect(x,y+21,bw,20),$"{EntryMode(e)} · {e.seconds/60:00}:{e.seconds%60:00} · ×{e.combo}",smallText);y+=47;}
    if(GUI.Button(new Rect(x,h-129,62,38),"‹",secondary))historyPage=Mathf.Max(0,historyPage-1);GUI.Label(new Rect(x+65,h-129,bw-130,38),$"{historyPage+1} / {pages}",centerMuted);if(GUI.Button(new Rect(x+bw-62,h-129,62,38),"›",secondary))historyPage=Mathf.Min(pages-1,historyPage+1);
   }else{
    if(GUI.Button(new Rect(x,y,bw,45),ModeLabel(),secondary)){mode=ExtendedRules.ModeFrom(((int)mode+1)%4);SaveCreative();}y+=57;
    if(GUI.Button(new Rect(x,y,bw,45),arenaShape==ArenaShape.WildGenerated?"Новая случайная форма +":"Новая случайная форма",secondary)){UseBuiltIn();arenaShape=arenaShape==ArenaShape.WildGenerated?ArenaShape.WildGenerated:ArenaShape.Generated;arenaSeed=Random.Range(0,int.MaxValue);seedText=arenaSeed.ToString();RefreshArenaPreview();SaveMatchOptions();SaveCreative();}y+=49;
    seedText=GUI.TextField(new Rect(x,y,bw-105,30),seedText??"",10);if(GUI.Button(new Rect(x+bw-100,y,100,30),"По коду",secondary)&&int.TryParse(seedText,out int code)&&code>=0){UseBuiltIn();arenaSeed=code;arenaShape=arenaShape==ArenaShape.WildGenerated?ArenaShape.WildGenerated:ArenaShape.Generated;RefreshArenaPreview();SaveMatchOptions();SaveCreative();}y+=38;
    GUI.Label(new Rect(x,y,bw,25),"Цвет трамвая",body);y+=28;
    for(int i=0;i<6;i++){float step=bw/6;var rect=new Rect(x+i*step,y,step-4,38);if(GUI.Button(rect,paintIndex==i?"✓":"",secondary)){paintIndex=i;SaveCreative();RebuildPreview();}Fill(new Rect(rect.x+4,rect.y+4,rect.width-8,8),DefaultColors[i+1]);}y+=54;
    GUI.Label(new Rect(x,y,bw,25),"Цвет территории",body);y+=28;
    for(int i=0;i<6;i++){float step=bw/6;var rect=new Rect(x+i*step,y,step-4,38);if(GUI.Button(rect,teamIndex==i?"✓":"",secondary)){teamIndex=i;ApplyPalette();SaveCreative();RefreshArenaPreview();}Fill(new Rect(rect.x+4,rect.y+4,rect.width-8,8),DefaultColors[i+1]);}y+=54;
    if(GUI.Button(new Rect(x,y,bw,45),"Палитра: "+SeasonNames[season],secondary)){season=(season+1)%SeasonNames.Length;ApplyPalette();SaveCreative();}y+=57;
    if(GUI.Button(new Rect(x,y,bw,45),"История и достижения",secondary)){historyPanel=true;historyPage=0;}y+=55;
    if(GUI.Button(new Rect(x,y,bw,45),"Масштаб: "+CameraLabel(),secondary)){cameraOption=(cameraOption+1)%3;SaveCreative();}y+=54;
    if(GUI.Button(new Rect(x,y,bw,42),"Повтор последнего матча",secondary))OpenReplay();y+=49;
    if(GUI.Button(new Rect(x,y,bw,42),QualityLabel(),secondary))CycleQuality();
   }
   if(GUI.Button(new Rect(x,h-76,bw,48),"Назад",primary)){if(historyPanel)historyPanel=false;else creativePanel=false;}
  }
 }
}
