using System;
using System.IO;
using UnityEngine;
using UnityEngine.Scripting;
namespace TramIO {
 public sealed partial class TramGame {
  bool customActive,mapEditor,eraseMode,brushDown,pickerPending;
  bool[] customMask,draftMask;string customId,editorStatus="";
  Texture2D draftTexture;int lastBrushX,lastBrushY,brushRadius=5;
  const int MaxPngBytes=4*1024*1024;
  void LoadCustomArena(){LoadArenaLibrary();if(CustomArena.TryDecode(PlayerPrefs.GetString("tram.custom.mask",""),out var saved)&&CustomArena.Validate(saved)==CustomArenaError.None){customMask=saved;customId=CustomArena.Id(saved);customActive=PlayerPrefs.GetInt("tram.custom.active",0)!=0;}else customActive=false;RestoreLibrarySelection();}
  void UseBuiltIn(){customActive=false;PlayerPrefs.SetInt("tram.custom.active",0);}
  bool IsArenaCell(int x,int y)=>customActive&&customMask!=null?customMask[y*N+x]:ArenaRules.Contains(arenaShape,N,x,y,arenaSeed);
  string ActiveArenaName()=>customActive?"Своя карта "+(customId??"").Substring(0,System.Math.Min(8,(customId??"").Length)):ArenaNames[(int)arenaShape];
  Board CreateBoard()=>customActive&&customMask!=null?new Board(N,customMask):new Board(N,arenaShape,arenaSeed);
  void OpenMapEditor(){StopEditorStroke();draftMask=new bool[N*N];for(int y=0;y<N;y++)for(int x=0;x<N;x++)draftMask[y*N+x]=IsArenaCell(x,y);if(customActive&&customMask!=null)draftMask=(bool[])customMask.Clone();mapEditor=true;eraseMode=false;brushDown=false;editorStatus="Рисуй или стирай форму";RefreshDraft();}
  void RefreshDraft(){if(!draftTexture){draftTexture=new Texture2D(N,N,TextureFormat.RGBA32,false);draftTexture.filterMode=FilterMode.Point;draftTexture.wrapMode=TextureWrapMode.Clamp;}var pixels=new Color32[N*N];for(int i=0;i<pixels.Length;i++)pixels[i]=draftMask[i]?Palette[1]:new Color32(42,48,68,255);draftTexture.SetPixels32(pixels);draftTexture.Apply(false);}
  static string Describe(CustomArenaError e){switch(e){case CustomArenaError.None:return "Карта готова: 6 стартов";case CustomArenaError.TooSmall:return "Добавь больше площади (от 1500 клеток)";case CustomArenaError.Disconnected:return "Соедини все отдельные острова";case CustomArenaError.NoStarts:return "Расширь поле: нужно 6 стартовых площадок";default:return "Некорректный размер карты";}}
  bool ValidateDraft(){var result=CustomArena.Validate(draftMask);editorStatus=Describe(result);return result==CustomArenaError.None;}
  void SaveDraft(){if(!ValidateDraft())return;if(!library.Save(draftMask,out _)){editorStatus="Библиотека заполнена (32 карты)";return;}PersistLibrary();customMask=(bool[])draftMask.Clone();customId=CustomArena.Id(customMask);customActive=true;PlayerPrefs.SetString("tram.custom.mask",CustomArena.Encode(customMask));PlayerPrefs.SetInt("tram.custom.active",1);PlayerPrefs.Save();RefreshArenaPreview();CloseMapEditor();}
  void CloseMapEditor(){StopEditorStroke();mapEditor=false;brushDown=false;draftMask=null;if(draftTexture)Destroy(draftTexture);draftTexture=null;}
  void PaintAt(Rect canvas,Event e){if(pickerPending)return;var pos=e.mousePosition;bool inside=canvas.Contains(pos);if(e.type==EventType.MouseUp){brushDown=false;return;}if(!inside){if(e.type==EventType.MouseDrag)brushDown=false;return;}if((e.type!=EventType.MouseDown&&e.type!=EventType.MouseDrag)||e.button!=0)return;int x=Mathf.Clamp((int)((pos.x-canvas.x)/canvas.width*N),0,N-1),y=Mathf.Clamp(N-1-(int)((pos.y-canvas.y)/canvas.height*N),0,N-1);if(!brushDown||e.type==EventType.MouseDown){lastBrushX=x;lastBrushY=y;}CustomArena.Stroke(draftMask,lastBrushX,lastBrushY,x,y,brushRadius,!eraseMode);lastBrushX=x;lastBrushY=y;brushDown=true;editorStatus="Изменено — проверь перед сохранением";RefreshDraft();e.Use();}
  void DrawMapEditor(float w,float h){
   Card(new Rect(20,12,w-40,h-24));float x=35,bw=w-70;GUI.Label(new Rect(x,24,bw,40),"Редактор карты",heading);GUI.Label(new Rect(x,65,bw,24),"Нарисуй собственную игровую арену",muted);
   float side=Mathf.Min(bw,h-515);var canvas=new Rect((w-side)/2,96,side,side);GUI.DrawTexture(canvas,draftTexture,ScaleMode.StretchToFill);PaintAt(canvas,Event.current);float y=canvas.yMax+12;
   bool enabled=GUI.enabled;GUI.enabled=enabled&&!pickerPending;
   if(GUI.Button(new Rect(x,y,bw*.5f-3,36),eraseMode?"Рисовать":"Рисовать ✓",secondary))eraseMode=false;if(GUI.Button(new Rect(x+bw*.5f+3,y,bw*.5f-3,36),eraseMode?"Стирать ✓":"Стирать",secondary))eraseMode=true;y+=42;
   GUI.Label(new Rect(x,y,100,26),"Кисть: "+brushRadius,smallText);brushRadius=Mathf.RoundToInt(GUI.HorizontalSlider(new Rect(x+105,y+7,bw-105,24),brushRadius,2,12));y+=34;
   if(GUI.Button(new Rect(x,y,bw*.5f-3,36),"Очистить",secondary)){Array.Clear(draftMask,0,draftMask.Length);RefreshDraft();editorStatus="Пустое поле";}if(GUI.Button(new Rect(x+bw*.5f+3,y,bw*.5f-3,36),"Новый силуэт",secondary)){int seed=UnityEngine.Random.Range(0,int.MaxValue);for(int j=0;j<N;j++)for(int i=0;i<N;i++)draftMask[j*N+i]=GeneratedArena.Contains(seed,N,i,j);RefreshDraft();editorStatus="Новый черновик";}y+=42;
   if(GUI.Button(new Rect(x,y,bw,38),"Импорт PNG",secondary))PickPng();y+=44;
   if(GUI.Button(new Rect(x,y,bw*.5f-3,34),"Копировать код",secondary)){GUIUtility.systemCopyBuffer=CustomArena.Encode(draftMask);editorStatus="Код скопирован";}if(GUI.Button(new Rect(x+bw*.5f+3,y,bw*.5f-3,34),"Вставить код",secondary)){if(CustomArena.TryDecode(GUIUtility.systemCopyBuffer,out var imported)){draftMask=imported;RefreshDraft();ValidateDraft();}else editorStatus="Неверный код карты TA1";}y+=40;
   if(GUI.Button(new Rect(x,y,bw,34),"Проверить карту",secondary))ValidateDraft();y+=39;
   var style=new GUIStyle(smallText){wordWrap=true};GUI.Label(new Rect(x,y,bw,44),editorStatus,style);
   if(GUI.Button(new Rect(x,h-78,bw*.36f-3,48),"Отмена",secondary))CloseMapEditor();if(GUI.Button(new Rect(x+bw*.36f+3,h-78,bw*.64f-3,48),"Сохранить",primary))SaveDraft();GUI.enabled=enabled;
  }
  void PickPng(){
#if UNITY_EDITOR
   string path=UnityEditor.EditorUtility.OpenFilePanel("Импорт силуэта PNG","","png");if(!string.IsNullOrEmpty(path))ReadPng(path);
#elif UNITY_ANDROID
   try{using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))using(var activity=unity.GetStatic<AndroidJavaObject>("currentActivity"))using(var picker=new AndroidJavaClass("local.tramio.game.ArenaPicker")){pickerPending=true;editorStatus="Выбери PNG (до 4 МБ)";picker.CallStatic("open",activity,gameObject.name);}}catch(Exception){pickerPending=false;editorStatus="Не удалось открыть выбор файла";}
#else
   editorStatus="Импорт доступен на Android и в Unity Editor";
#endif
  }
  [Preserve] public void OnArenaPngResult(string message){bool wasPending=pickerPending;pickerPending=false;if(string.IsNullOrEmpty(message))return;if(message=="CANCEL"){editorStatus="Выбор отменён";return;}if(message=="ERROR"){editorStatus="Не удалось прочитать PNG (до 4 МБ)";return;}if(!message.StartsWith("OK:",StringComparison.Ordinal))return;string path=message.Substring(3);if(!IsPickerCacheFile(path))return;try{if(wasPending&&mapEditor)ReadPng(path);}finally{try{File.Delete(path);}catch(IOException){}catch(UnauthorizedAccessException){}}}
  static bool IsPickerCacheFile(string path){
#if UNITY_ANDROID && !UNITY_EDITOR
   try{using(var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer"))using(var activity=unity.GetStatic<AndroidJavaObject>("currentActivity"))using(var cache=activity.Call<AndroidJavaObject>("getCacheDir")){return Path.GetDirectoryName(Path.GetFullPath(path))==Path.GetFullPath(cache.Call<string>("getAbsolutePath"))&&Path.GetFileName(path).StartsWith("tram-arena-",StringComparison.Ordinal)&&Path.GetExtension(path)==".png";}}catch(Exception){return false;}
#else
   return false;
#endif
  }
  void ReadPng(string path){Texture2D image=null;try{
    byte[] bytes;using(var input=File.OpenRead(path)){if(input.Length<33||input.Length>MaxPngBytes)throw new IOException();bytes=new byte[(int)input.Length];int pos=0;while(pos<bytes.Length){int n=input.Read(bytes,pos,bytes.Length-pos);if(n==0)throw new IOException();pos+=n;}if(input.ReadByte()!=-1)throw new IOException();}
    if(bytes.Length<33||bytes.Length>MaxPngBytes||bytes[0]!=137||bytes[1]!=80||bytes[2]!=78||bytes[3]!=71||bytes[4]!=13||bytes[5]!=10||bytes[6]!=26||bytes[7]!=10||bytes[12]!=73||bytes[13]!=72||bytes[14]!=68||bytes[15]!=82)throw new IOException();
    uint Read32(int offset)=>((uint)bytes[offset]<<24)|((uint)bytes[offset+1]<<16)|((uint)bytes[offset+2]<<8)|bytes[offset+3];uint width=Read32(16),height=Read32(20);if(Read32(8)!=13||width<1||height<1||width>2048||height>2048)throw new IOException();
    image=new Texture2D(2,2,TextureFormat.RGBA32,false);if(!ImageConversion.LoadImage(image,bytes,false)||image.width!=(int)width||image.height!=(int)height)throw new IOException();var pixels=image.GetPixels32();bool alpha=false;foreach(var p in pixels)if(p.a<128){alpha=true;break;}var mask=new bool[pixels.Length];for(int i=0;i<mask.Length;i++){var p=pixels[i];mask[i]=alpha?p.a>=128:(299*p.r+587*p.g+114*p.b)<128000;}draftMask=CustomArena.Fit(mask,image.width,image.height);RefreshDraft();ValidateDraft();
   }catch(Exception e) when(e is IOException||e is UnauthorizedAccessException||e is ArgumentException||e is UnityException){editorStatus="Нужен PNG до 2048×2048 и 4 МБ";}finally{if(image)Destroy(image);}}
 }
}
