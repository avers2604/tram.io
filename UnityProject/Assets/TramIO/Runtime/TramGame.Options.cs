using System.Collections.Generic;
using UnityEngine;
namespace TramIO {
 public sealed partial class TramGame {
  ArenaShape arenaShape;bool bonusesEnabled;
  Mesh arenaMesh; readonly List<Pickup> pickups=new List<Pickup>();float nextPickup;
  Material speedMaterial,slowMaterial;
  Texture2D arenaPreview;
  sealed class Pickup {public int x,y;public BonusKind kind;public GameObject visual;public float expires;}
  static readonly string[] ArenaNames={"Квадрат","Круг","Ромб","Италия","Япония","Австралия","Великобритания","Мадагаскар","Индия","Исландия","Мексика","Франция","Бразилия","Амёба","Клякса","Клевер","Волна","Комета","Коралл","Случайная форма","Лепестки","Раковина","Рябь","Туманность","Турция","Южная Корея","Гренландия","Аргентина","Африка","Южная Америка","Вихрь","Цветок","Морская звезда","Облако","Капля","Кристалл","Случайная форма +"};
  void LoadMatchOptions(){arenaShape=MatchRules.ShapeFrom(PlayerPrefs.GetInt("tram.arena",3));bonusesEnabled=PlayerPrefs.GetInt("tram.bonuses",1)!=0;PlayerPrefs.DeleteKey("tram.difficulty");}
  void SaveMatchOptions(){PlayerPrefs.SetInt("tram.arena",(int)arenaShape);PlayerPrefs.SetInt("tram.bonuses",bonusesEnabled?1:0);PlayerPrefs.Save();}
  void RefreshArenaPreview(){
   if(!arenaPreview){arenaPreview=new Texture2D(N,N,TextureFormat.RGBA32,false);arenaPreview.filterMode=FilterMode.Bilinear;arenaPreview.wrapMode=TextureWrapMode.Clamp;}
   var data=new Color32[N*N];for(int y=0;y<N;y++)for(int x=0;x<N;x++)data[y*N+x]=IsArenaCell(x,y)?Palette[1]:new Color32(0,0,0,0);
   arenaPreview.SetPixels32(data);arenaPreview.Apply(false);
  }
  void CycleArena(int step){UseBuiltIn();arenaShape=MatchRules.NextShape(arenaShape,step);RefreshArenaPreview();SaveMatchOptions();}
  void DrawMatchOptions(float w,float h){
   float y=h-180;Card(new Rect(20,y,w-40,89));if(!arenaPreview)RefreshArenaPreview();
   if(GUI.Button(new Rect(26,y+5,38,38),"‹",secondary))CycleArena(-1);
   if(GUI.Button(new Rect(w-64,y+5,38,38),"›",secondary))CycleArena(1);
   GUI.DrawTexture(new Rect(70,y+5,38,38),arenaPreview,ScaleMode.ScaleToFit);
   GUI.Label(new Rect(113,y+3,w-220,25),ActiveArenaName(),body);
   GUI.Label(new Rect(113,y+25,w-220,17),$"Рекорд: {PlayerPrefs.GetFloat(ArenaRecordKey(),0):F1}%",smallText);
   if(GUI.Button(new Rect(w-105,y+5,35,38),"↻",secondary)){UseBuiltIn();arenaShape=MatchVariation.OtherArena(arenaShape,Random.Range(0,int.MaxValue));RefreshArenaPreview();SaveMatchOptions();}
   if(GUI.Button(new Rect(26,y+47,w-52,36),bonusesEnabled?"Бонусы: вкл.":"Бонусы: выкл.",secondary)){bonusesEnabled=!bonusesEnabled;SaveMatchOptions();}
  }
  void BuildArena(){
   cam.backgroundColor=new Color(.20f,.22f,.29f);
   var go=new GameObject("Arena");go.transform.SetParent(matchRoot.transform,false);arenaMesh=new Mesh{name="Arena silhouette"};
   new TerritoryRenderer(arenaMesh,1,true).Rebuild(board,true);go.AddComponent<MeshFilter>().sharedMesh=arenaMesh;go.AddComponent<MeshRenderer>().sharedMaterial=WorldMat(Palette[0]);
  }
  void ResetBonuses(){pickups.Clear();nextPickup=5;speedMaterial=slowMaterial=null;}
  void DisposeBonusResources(){pickups.Clear();speedMaterial=slowMaterial=null;if(arenaMesh)Destroy(arenaMesh);arenaMesh=null;}
  void SpawnPickup(){if(pickups.Count>=3)return;for(int tries=0;tries<160;tries++){int x=Random.Range(2,N-2),y=Random.Range(2,N-2);if(!board.Inside(x,y)||board.Owner(x,y)!=0||board.TrailAt(x,y)!=0)continue;bool occupied=false;foreach(var p in pickups)if(Mathf.Abs(p.x-x)+Mathf.Abs(p.y-y)<5)occupied=true;foreach(var r in riders)if(r.alive&&(r.pos-new Vector2(x+.5f,y+.5f)).sqrMagnitude<9)occupied=true;if(occupied)continue;
    var kind=(BonusKind)Random.Range(0,2);var go=GameObject.CreatePrimitive(kind==BonusKind.Speed?PrimitiveType.Cube:PrimitiveType.Sphere);go.name=kind.ToString();go.transform.SetParent(matchRoot.transform,false);go.transform.position=new Vector3(x+.5f,.8f,y+.5f);go.transform.localScale=Vector3.one*.85f;var col=go.GetComponent<Collider>();if(col)Destroy(col);
    if(kind==BonusKind.Speed){if(!speedMaterial)speedMaterial=WorldMat(new Color(1,.78f,.12f));go.GetComponent<Renderer>().sharedMaterial=speedMaterial;}else{if(!slowMaterial)slowMaterial=WorldMat(new Color(.2f,.85f,1));go.GetComponent<Renderer>().sharedMaterial=slowMaterial;}
    pickups.Add(new Pickup{x=x,y=y,kind=kind,visual=go,expires=simulationTime+24});return;
   }}
  void UpdateBonuses(){if(!bonusesEnabled)return;if(simulationTime>=nextPickup){nextPickup=simulationTime+8;SpawnPickup();}for(int i=pickups.Count-1;i>=0;i--){var p=pickups[i];bool remove=simulationTime>=p.expires||board.Owner(p.x,p.y)!=0;foreach(var r in riders){if(remove||!r.alive)continue;if((r.pos-new Vector2(p.x+.5f,p.y+.5f)).sqrMagnitude>.81f)continue;if(p.kind==BonusKind.Speed)r.boost.Apply(BonusKind.Speed,simulationTime);else foreach(var rival in riders)if(rival.alive&&rival.id!=r.id)rival.boost.Apply(BonusKind.Slow,simulationTime);Feedback(FeedbackKind.Pickup,r.pos,r.id);remove=true;break;}if(remove){Destroy(p.visual);pickups.RemoveAt(i);}else{p.visual.transform.Rotate(0,90*(float)SimulationClock.Step,0);p.visual.transform.position=new Vector3(p.x+.5f,.8f+Mathf.Sin(simulationTime*3)*.14f,p.y+.5f);}}}
  void DrawBoostHud(float w,float h){if(!bonusesEnabled)return;var boost=riders[0].boost;string message=boost.Fast(simulationTime)&&boost.Slow(simulationTime)?"Ускорение + замедление":boost.Fast(simulationTime)?"Ускорение ×1,35":boost.Slow(simulationTime)?"Замедление ×0,7":"";if(message.Length>0){Card(new Rect(145,h-111,w-157,42));GUI.Label(new Rect(153,h-106,w-173,32),message,smallText);}}
 }
}
