using System;
namespace TramIO {
 // Prefix path distances, reset at discontinuities; independent of playback speed and seeks.
 public sealed class ReplayWheelTravel {
  readonly ReplayFrame[] frames;readonly double[,] prefix;
  public ReplayWheelTravel(ReplayFrame[] frames){this.frames=frames;prefix=new double[frames.Length,6];for(int i=1;i<frames.Length;i++)for(int s=0;s<6;s++)if(ReplayPresentation.Continuous(frames[i-1],frames[i],s))prefix[i,s]=prefix[i-1,s]+Distance(i-1,s);}
  double Distance(int i,int slot){var a=frames[i].Riders[slot];var b=frames[i+1].Riders[slot];double x=b.X-a.X,y=b.Y-a.Y;return Math.Sqrt(x*x+y*y);}
  public double At(int i,float time,int slot){double d=prefix[i,slot];if(i+1<frames.Length&&ReplayPresentation.Continuous(frames[i],frames[i+1],slot)){double t=Math.Max(0,Math.Min(1,(time-frames[i].Time)/(frames[i+1].Time-frames[i].Time)));d+=Distance(i,slot)*t;}return d;}
 }
}
