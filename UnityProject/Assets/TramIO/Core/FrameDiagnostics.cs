namespace TramIO {
 public readonly struct FrameReport {
  public readonly double Fps,MeanMs,MaxMs;public readonly int SlowFrames;
  public FrameReport(double fps,double mean,double max,int slow){Fps=fps;MeanMs=mean;MaxMs=max;SlowFrames=slow;}
 }
 public sealed class FrameDiagnostics {
  double elapsed,peak;int frames,slow;
  public void Reset(){elapsed=peak=0;frames=slow=0;}
  public bool Sample(double dt,out FrameReport report){report=default;if(!(dt>0&&dt<=10)){Reset();return false;}elapsed+=dt;frames++;if(dt>peak)peak=dt;if(dt>1d/30)slow++;if(elapsed<1)return false;report=new FrameReport(frames/elapsed,1000*elapsed/frames,1000*peak,slow);Reset();return true;}
 }
}
