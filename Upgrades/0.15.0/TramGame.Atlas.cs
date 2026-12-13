using System.Collections.Generic;
using UnityEngine;
namespace TramIO {
 public sealed partial class TramGame {
  bool atlasPanel,atlasOther;int atlasRegion,atlasPage;
  Texture2D atlasWorld,atlasGold,atlasGreen;GUIStyle atlasTab,atlasPin,atlasSelected,atlasCompleted,atlasWhiteText;
  readonly Dictionary<ArenaShape,Texture2D> atlasThumbs=new Dictionary<ArenaShape,Texture2D>();
  static readonly string[] AtlasRegions={"Америка","Европа","Азия","Африка","Океания"};
  void OpenAtlas(){atlasPanel=true;atlasOther=false;atlasPage=0;}
  void SelectAtlas(ArenaShape shape){UseBuiltIn();arenaShape=shape;RefreshArenaPreview();SaveMatchOptions();}
  float AtlasRecord(ArenaShape shape)=>PlayerPrefs.GetFloat(MatchVariation.RecordKey(shape)+(timedMode?".timed":mode==PlayMode.Endless?".endless":""),0);
  void AtlasTextures(){if(atlasTab==null){atlasTab=ButtonStyle(secondaryTexture,Accent,13);atlasPin=ButtonStyle(buttonTexture,Color.white,14);atlasGold=Rounded(new Color(1,.79f,.18f));atlasGreen=Rounded(new Color(.2f,.72f,.35f));atlasSelected=ButtonStyle(atlasGold,Ink,14);atlasCompleted=ButtonStyle(atlasGreen,Color.white,14);foreach(var style in new[]{atlasPin,atlasSelected,atlasCompleted})style.padding=new RectOffset(0,0,0,0);atlasWhiteText=Text(13,Color.white);}if(atlasWorld)return;var data=ArenaAtlas.LandMask();var colors=new Color32[180*90];for(int i=0;i<colors.Length;i++)colors[i]=(data[i>>3]&(1<<(i&7)))!=0?new Color32(237,246,233,255):new Color32(36,170,231,255);atlasWorld=new Texture2D(180,90,TextureFormat.RGBA32,false);atlasWorld.wrapMode=TextureWrapMode.Clamp;atlasWorld.filterMode=FilterMode.Bilinear;atlasWorld.SetPixels32(colors);atlasWorld.Apply(false,true);}
  Texture2D AtlasThumb(ArenaShape shape){if(atlasThumbs.TryGetValue(shape,out var existing))return existing;const int n=48;var t=new Texture2D(n,n,TextureFormat.RGBA32,false);var colors=new Color32[n*n];for(int y=0;y<n;y++)for(int x=0;x<n;x++)colors[y*n+x]=ArenaRules.Contains(shape,n,x,y,12345)?new Color32(166,112,230,255):new Color32(0,0,0,0);t.SetPixels32(colors);t.Apply(false,true);atlasThumbs.Add(shape,t);return t;}
  void DrawAtlas(float w,float h){
   AtlasTextures();Card(new Rect(12,12,w-24,h-24));GUI.Label(new Rect(26,22,w-52,36),"Выберите арену",heading);
   float x=26,bw=w-52,half=bw*.5f;
   if(GUI.Button(new Rect(x,64,half-3,40),"Карта мира",atlasOther?secondary:primary)){atlasOther=false;atlasPage=0;}
   if(GUI.Button(new Rect(x+half+3,64,half-3,40),"Другие формы",atlasOther?primary:secondary)){atlasOther=true;atlasPage=0;}
   if(!atlasOther){
    float step=bw/ArenaAtlas.RegionCount;for(int i=0;i<ArenaAtlas.RegionCount;i++){var old=GUI.color;GUI.color=i==atlasRegion?Color.white:new Color(.8f,.8f,.8f);if(GUI.Button(new Rect(x+i*step,112,step-3,34),AtlasRegions[i],atlasTab))atlasRegion=i;GUI.color=old;}
    var region=ArenaAtlas.Bounds(atlasRegion);var area=new Rect(x,155,bw,216);GUI.DrawTextureWithTexCoords(area,atlasWorld,new Rect((float)((region.West+180)/360),(float)((region.South+90)/180),(float)((region.East-region.West)/360),(float)((region.North-region.South)/180)));
    int iPin=0;foreach(var pin in ArenaAtlas.Pins(atlasRegion)){iPin++;float px=area.x+(float)region.U(pin.Lon)*area.width,py=area.y+(float)region.V(pin.Lat)*area.height;var rect=new Rect(Mathf.Clamp(px-14,area.x,area.xMax-28),Mathf.Clamp(py-14,area.y,area.yMax-28),28,28);var style=!customActive&&arenaShape==pin.Shape?atlasSelected:AtlasRecord(pin.Shape)>=90?atlasCompleted:atlasPin;if(GUI.Button(rect,iPin.ToString(),style))SelectAtlas(pin.Shape);}
    int iTile=0;foreach(var pin in ArenaAtlas.Pins(atlasRegion)){float tx=x+iTile%2*half,ty=385+iTile/2*55;DrawAtlasTile(pin.Shape,new Rect(tx,ty,half-5,50),(iTile+1)+". ");iTile++;}
   }else{
    var items=new List<ArenaShape>(ArenaAtlas.OtherShapes());const int perPage=12;int pages=Mathf.Max(1,(items.Count+perPage-1)/perPage);atlasPage=Mathf.Clamp(atlasPage,0,pages-1);float tileH=Mathf.Min(72,(h-285)/6);for(int i=0;i<perPage&&i+atlasPage*perPage<items.Count;i++){int index=i+atlasPage*perPage;DrawAtlasTile(items[index],new Rect(x+i%2*half,118+i/2*(tileH+4),half-5,tileH),"");}float y=118+6*(tileH+4)+4;if(GUI.Button(new Rect(x,y,55,34),"‹",secondary))atlasPage=Mathf.Max(0,atlasPage-1);GUI.Label(new Rect(x+60,y,bw-120,34),$"{atlasPage+1} / {pages}",centerMuted);if(GUI.Button(new Rect(x+bw-55,y,55,34),"›",secondary))atlasPage=Mathf.Min(pages-1,atlasPage+1);
   }
   GUI.Label(new Rect(x,h-155,bw,23),"Выбрано: "+ActiveArenaName(),body);GUI.Label(new Rect(x,h-129,bw,22),$"Рекорд: {PlayerPrefs.GetFloat(ArenaRecordKey(),0):F1}% · все арены открыты",smallText);
   if(GUI.Button(new Rect(x,h-95,half-3,36),"Редактор / PNG",secondary)){atlasPanel=false;OpenMapEditor();}
   if(GUI.Button(new Rect(x+half+3,h-95,half-3,36),"В гараж",secondary))atlasPanel=false;
   if(GUI.Button(new Rect(x,h-53,bw,37),Observer?"Наблюдать":"Играть",primary)){atlasPanel=false;BeginMatch();}
  }
  void DrawAtlasTile(ArenaShape shape,Rect r,string prefix){bool chosen=!customActive&&arenaShape==shape;if(GUI.Button(r,"",chosen?primary:secondary))SelectAtlas(shape);GUI.DrawTexture(new Rect(r.x+5,r.y+4,36,r.height-8),AtlasThumb(shape),ScaleMode.ScaleToFit);var style=chosen?atlasWhiteText:smallText;GUI.Label(new Rect(r.x+43,r.y+3,r.width-46,23),prefix+ArenaNames[(int)shape],style);GUI.Label(new Rect(r.x+43,r.y+25,r.width-46,20),MatchRules.IsGenerated(shape)?"По коду":$"{AtlasRecord(shape):F1}%",style);}
  void DisposeAtlas(){if(atlasWorld)Destroy(atlasWorld);if(atlasGold)Destroy(atlasGold);if(atlasGreen)Destroy(atlasGreen);foreach(var t in atlasThumbs.Values)if(t)Destroy(t);atlasThumbs.Clear();}
  void DrawModernHud(float w,float h){
   var watched=CameraRider();float percent=Percent(watched.id);bool running=session.IsRunning;
   Card(new Rect(12,12,w-24,58));GUI.Label(new Rect(23,16,155,25),$"{percent:F1}%",body);GUI.Label(new Rect(23,39,155,23),Observer?"Наблюдение":"Захвачено",smallText);
   float bx=145,bw=w-223;Fill(new Rect(bx,34,bw,10),new Color(.86f,.86f,.94f));Fill(new Rect(bx,34,bw*Mathf.Clamp01(percent/100),10),Palette[watched.id]);if(running&&GUI.Button(new Rect(w-65,20,43,42),"Ⅱ",secondary))PauseGame();
   Card(new Rect(12,78,112,42));GUI.Label(new Rect(22,81,104,35),$"Устранено: {watched.kills}",smallText);
   leaderboard.Clear();foreach(var r in riders)if(r.alive)leaderboard.Add(r);leaderboard.Sort((a,b)=>{int cmp=board.Count(b.id).CompareTo(board.Count(a.id));return cmp==0?a.id.CompareTo(b.id):cmp;});
   for(int i=0;i<Mathf.Min(3,leaderboard.Count);i++){var r=leaderboard[i];float y=78+i*33;Card(new Rect(w-202,y,190,30));Fill(new Rect(w-196,y+6,10,18),Palette[r.id]);GUI.Label(new Rect(w-181,y,115,30),$"{i+1}. {GarageSession.DisplayName(r.variant)}",smallText);GUI.Label(new Rect(w-66,y,54,30),$"{Percent(r.id):F1}%",smallText);}
   Card(new Rect(12,h-132,124,120));GUI.DrawTexture(new Rect(20,h-125,108,105),map,ScaleMode.StretchToFill);foreach(var r in riders)if(r.alive){float px=20+r.pos.x/N*108,py=h-125+(1-r.pos.y/N)*105;Fill(new Rect(px-2,py-2,5,5),r.id==watched.id?Color.white:Palette[r.id]);}
   if(!Observer)DrawBoostHud(w,h);if(timedMode||Observer){int left=Mathf.Max(0,Mathf.CeilToInt(CreativeRules.TimedSeconds-simulationTime));Card(new Rect(w-114,h-156,102,40));GUI.Label(new Rect(w-110,h-153,94,34),$"{left/60:00}:{left%60:00}",center);}
   int combo=Observer?0:progress.Current(simulationTime);if(combo>1){Card(new Rect(12,128,112,34));GUI.Label(new Rect(17,130,102,30),$"Серия ×{combo}",centerMuted);}
   if(Observer){if(running&&GUI.Button(new Rect(151,h-53,w-163,39),"Другой вагон ›",secondary))NextWatched();}else GUI.Label(new Rect(151,h-53,w-163,24),"Веди пальцем для поворота",smallText);
  }
 }
}
