namespace TramIO {
 public static class EnergyPolicy {
  public static int FrameRate(bool active,SessionMode mode,bool animatedMenu,bool playingReplay){
   if(!active)return 5;
   if(mode==SessionMode.Playing||(mode==SessionMode.Garage&&playingReplay))return 60;
   if(mode==SessionMode.Result||(mode==SessionMode.Garage&&animatedMenu))return 30;
   return 20;
  }
 }
 // A request applies to one frame; reissue after resource loss or app resume.
 public sealed class ReplayRenderGate {
  bool valid;int index,tier,lastFrame;float time,x,z,size;
  public void Invalidate(){valid=false;}
  public bool Request(int frame,int snapshot,float t,float cx,float cz,float zoom,int quality){
   if(!valid||index!=snapshot||time!=t||x!=cx||z!=cz||size!=zoom||tier!=quality){valid=true;index=snapshot;time=t;x=cx;z=cz;size=zoom;tier=quality;lastFrame=frame;}
   return frame==lastFrame;
  }
 }
}
