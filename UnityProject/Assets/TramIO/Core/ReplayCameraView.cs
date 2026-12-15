using System;
namespace TramIO {
 public readonly struct ReplayCameraView {
  public const double MinSize=8,MaxSize=70,Pitch=90;
  public readonly double X,Z,Size;
  static double Clamp(double x,double a,double b)=>Math.Max(a,Math.Min(b,x));
  public ReplayCameraView(double x,double z,double size){X=Clamp(x,0,96);Z=Clamp(z,0,96);Size=Clamp(size,MinSize,MaxSize);}
  public static ReplayCameraView Overview()=>new ReplayCameraView(48,48,52);
  public ReplayCameraView Focus(double x,double z)=>new ReplayCameraView(x,z,Size);
  public ReplayCameraView Zoom(double factor)=>new ReplayCameraView(X,Z,Size*factor);
  public ReplayCameraView Pan(double u,double v){return Focus(X-2*Size*u,Z-2*Size*v);}
  public ReplayCameraView Pinch(double u,double v,double nu,double nv,double oldDistance,double newDistance){if(oldDistance<=0||newDistance<=0)return this;var next=Zoom(Clamp(oldDistance/newDistance,.5,2));return next.Pan(nu-u*Size/next.Size,nv-v*Size/next.Size);}
  public static int NextSlot(int current,ReplayRider[] riders){for(int i=Math.Max(0,current+1);i<riders.Length;i++)if(riders[i].Alive)return i;return -1;}
 }
}
