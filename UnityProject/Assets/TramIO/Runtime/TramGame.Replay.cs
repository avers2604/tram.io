using System;
using System.IO;
using UnityEngine;
namespace TramIO {
 public sealed partial class TramGame {
  ReplayRecorder recording;readonly ReplayRider[] replayCapturePoints=new ReplayRider[6]; ReplayAppearance[] recordedAppearance;uint[] recordedPalette;float nextReplaySample;
  ReplayData replay; bool replayPanel,replayPlaying; float replayTime,replaySpeed=1; int replayIndex=-1;
  Texture2D replayTexture; Color32[] replayPixels; string replayNotice="";
  string ReplayPath=>Path.Combine(Application.persistentDataPath,"tram-last.tmr");
  static uint Pack(Color32 c)=>(uint)c.r|((uint)c.g<<8)|((uint)c.b<<16)|((uint)c.a<<24);
  static Color32 Unpack(uint c)=>new Color32((byte)c,(byte)(c>>8),(byte)(c>>16),(byte)(c>>24));
  void BeginRecording(){recording=Observer?null:new ReplayRecorder();recordedAppearance=null;recordedPalette=null;if(recording!=null){recordedAppearance=new ReplayAppearance[6];recordedPalette=new uint[7];for(int i=0;i<7;i++)recordedPalette[i]=Pack(Palette[i]);foreach(var r in riders)recordedAppearance[r.id-1]=new ReplayAppearance(r.variant,Pack(BodyColor(r.id)));}nextReplaySample=0;CaptureReplay(true);}
  void CaptureReplay(bool force=false){if(recording==null||board==null||(!force&&simulationTime+.0001f<nextReplaySample))return;
   Array.Clear(replayCapturePoints,0,replayCapturePoints.Length);foreach(var r in riders)replayCapturePoints[r.id-1]=new ReplayRider(r.pos.x,r.pos.y,r.alive);
   recording.Capture(simulationTime,board,replayCapturePoints);nextReplaySample=simulationTime+ReplayBuffer.Interval;
  }
  void SaveReplay(){if(recording==null)return;string path=ReplayPath;
   try{CaptureReplay(true);ReplayFileStore.Save(path,new ReplayData(recordedPalette,recording.Finish(),recordedAppearance));replayNotice="Последний матч сохранён";}
   catch(Exception e) when(e is IOException||e is UnauthorizedAccessException||e is InvalidDataException||e is ArgumentException){replayNotice="Не удалось сохранить повтор";Debug.LogWarning("Tram.io replay: "+e.Message);}
   finally{recording=null;recordedAppearance=null;recordedPalette=null;}
  }
  void OpenReplay(){CloseReplay();ResetReplayCamera();replay3dWanted=true;replay3dUnavailable=false;replayPanel=true;replayNotice="Нет сохранённого матча";
   foreach(string path in new[]{ReplayPath,ReplayPath+".bak"}){try{if(!File.Exists(path))continue;using(var stream=File.OpenRead(path))replay=ReplayCodec.Read(stream);break;}catch(Exception e) when(e is IOException||e is UnauthorizedAccessException||e is InvalidDataException){replayNotice="Повреждённый или недоступный повтор";Debug.LogWarning("Tram.io replay: "+e.Message);}}
   if(replay==null)return;replayTime=replay.Frames[0].Time;replaySpeed=1;replayTexture=new Texture2D(N,N,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};replayPixels=new Color32[N*N];RefreshReplay();
  }
  void CloseReplay(){ResetReplayCamera();DisposeReplay3D();replayPanel=replayPlaying=false;replay=null;replayIndex=-1;replayPixels=null;if(replayTexture)Destroy(replayTexture);replayTexture=null;}
  void AdvanceReplay(){if(!replayPlaying||replay==null||!Application.isFocused)return;replayTime=Mathf.Min(replay.Frames[replay.Frames.Length-1].Time,replayTime+Time.unscaledDeltaTime*replaySpeed);if(replayTime>=replay.Frames[replay.Frames.Length-1].Time)replayPlaying=false;RefreshReplay();}
  void RefreshReplay(){if(replay==null)return;int i=ReplayData.IndexAt(replay.Frames,replayTime);if(i==replayIndex)return;replayIndex=i;var cells=replay.Frames[i].Cells;for(int k=0;k<cells.Length;k++){byte c=cells[k];if(c==255){replayPixels[k]=new Color32(54,58,77,255);continue;}int t=ReplayFrame.Trail(c);replayPixels[k]=t==0?Unpack(replay.Palette[ReplayFrame.Owner(c)]):(Color32)Color.Lerp(Unpack(replay.Palette[t]),Color.white,.3f);}replayTexture.SetPixels32(replayPixels);replayTexture.Apply(false);}
  void SeekReplay(float time){if(replay==null)return;replayPlaying=false;replayTime=Mathf.Clamp(time,replay.Frames[0].Time,replay.Frames[replay.Frames.Length-1].Time);RefreshReplay();}
  void StepReplay(int direction){if(replay!=null)SeekReplay(ReplayTimeline.Step(replay.Frames,replayTime,direction));}
  void CycleReplaySpeed(){replaySpeed=ReplayTimeline.NextSpeed(replaySpeed);}
  string ReplayRateLabel=>"×"+replaySpeed.ToString("0.##",System.Globalization.CultureInfo.InvariantCulture);
  static string ReplayClock(float time)=>ReplayTimeline.Clock(time);
  void DrawReplay(float w,float h){Card(new Rect(20,12,w-40,h-24));GUI.Label(new Rect(35,25,w-70,42),"Повтор матча",heading);GUI.Label(new Rect(35,67,w-70,24),"Тактическая карта · запись последней игры",smallText);
   if(replay==null){GUI.Label(new Rect(35,130,w-70,40),replayNotice,muted);}else{
    float size=Mathf.Min(350,Mathf.Min(w-80,h-385)),x=(w-size)/2,y=103;var rect=new Rect(x,y,size,size);GUI.DrawTexture(rect,replayTexture,ScaleMode.StretchToFill);
    var f=replay.Frames[replayIndex];for(int i=0;i<6;i++){var r=f.Riders[i];if(!r.Alive)continue;float px=x+r.X/N*size,py=y+(1-r.Y/N)*size;Fill(new Rect(px-5,py-5,10,10),Color.white);Fill(new Rect(px-3,py-3,6,6),Unpack(replay.Palette[i+1]));}
    float first=replay.Frames[0].Time,last=replay.Frames[replay.Frames.Length-1].Time;float yy=y+size+13;GUI.Label(new Rect(35,yy,w-70,28),$"{ReplayClock(replayTime)} / {ReplayClock(last)}",center);yy+=32;
    if(last>first){float value=GUI.HorizontalSlider(new Rect(40,yy,w-80,25),replayTime,first,last);if(value!=replayTime)SeekReplay(value);}yy+=32;
    float bw=(w-78)/3;if(GUI.Button(new Rect(35,yy,bw,43),replayPlaying?"Пауза":"Пуск",secondary)){if(!replayPlaying&&replayTime>=last){replayTime=first;RefreshReplay();}replayPlaying=!replayPlaying&&last>first;}
    if(GUI.Button(new Rect(39+bw,yy,bw,43),"С начала",secondary))SeekReplay(first);if(GUI.Button(new Rect(43+bw*2,yy,bw,43),ReplayRateLabel,secondary))CycleReplaySpeed();
    if(GUI.Button(new Rect(35,yy+48,(w-78)/2,36),"‹ Снимок",secondary))StepReplay(-1);if(GUI.Button(new Rect(39+(w-78)/2,yy+48,(w-78)/2,36),"Снимок ›",secondary))StepReplay(1);
    if(first>0)GUI.Label(new Rect(35,yy+84,w-70,25),"Сохранён конец длинного матча",smallText);
   }if(GUI.Button(new Rect(35,h-76,w-70,48),"Назад",primary))CloseReplay();
  }
 }
}
