using System;
namespace TramIO {
 public static class ReplayTimeline {
  public static float NextSpeed(float speed)=>speed==1?2:speed==2?4:speed==4?.25f:speed==.25f?.5f:1;
  public static float Step(ReplayFrame[] frames,float time,int direction){
   int i=ReplayData.IndexAt(frames,time);
   if(direction<0){if(frames[i].Time>=time)i--;}
   else if(direction>0){if(frames[i].Time<=time)i++;}
   else return Math.Max(frames[0].Time,Math.Min(frames[frames.Length-1].Time,time));
   return frames[Math.Max(0,Math.Min(frames.Length-1,i))].Time;
  }
  public static string Clock(float time){long ticks=(long)Math.Floor(Math.Max(0d,Math.Min(int.MaxValue,(double)time))*100);return $"{ticks/6000:00}:{ticks/100%60:00}.{ticks%100:00}";}
 }
}
