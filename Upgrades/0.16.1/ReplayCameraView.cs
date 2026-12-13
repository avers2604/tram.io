using System;
namespace TramIO {
 public readonly struct ReplayCameraView {
  public const double MinSize=8,MaxSize=70,Pitch=75;
  public readonly double X,Z,Size,Yaw;
  static double Clamp(double x,double a,double b)=>Math.Max(a,Math.Min(b,x));
  public ReplayCameraView(double x,double z,double size,double yaw){X=Clamp(x,0,96);Z=Clamp(z,0,96);Size=Clamp(size,MinSize,MaxSize);Yaw=(yaw%360+360)%360;}
  public static ReplayCameraView Overview()=>new ReplayCameraView(48,48,52,0);
  public ReplayCameraView Focus(double x,double z)=>new ReplayCameraView(x,z,Size,Yaw);
  public ReplayCameraView Zoom(double factor)=>new ReplayCameraView(X,Z,Size*factor,Yaw);
  public ReplayCameraView Rotate(double degrees)=>new ReplayCameraView(X,Z,Size,Yaw+degrees);
  public ReplayCameraView Pan(double u,double v){double a=Yaw*Math.PI/180;double s=Math.Sin(a),c=Math.Cos(a),vertical=v/Math.Sin(Pitch*Math.PI/180);return Focus(X-2*Size*(u*c+vertical*s),Z-2*Size*(-u*s+vertical*c));}
  public static int NextSlot(int current,ReplayRider[] riders){for(int i=Math.Max(0,current+1);i<riders.Length;i++)if(riders[i].Alive)return i;return -1;}
 }
}
