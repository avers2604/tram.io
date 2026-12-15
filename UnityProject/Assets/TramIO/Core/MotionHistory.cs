using System;
namespace TramIO {
 public readonly struct PathPoint {
  public readonly double X,Y,Distance;
  public PathPoint(double x,double y,double distance){X=x;Y=y;Distance=distance;}
 }
 // Fixed-size ring. Samples distance travelled, not elapsed time or yaw.
 public sealed class MotionHistory {
  readonly PathPoint[] points; int head,count;
  public MotionHistory(int capacity){if(capacity<2)throw new ArgumentOutOfRangeException(nameof(capacity));points=new PathPoint[capacity];}
  int Index(int back)=>(head-back+points.Length)%points.Length;
  public void Reset(double x,double y,double dx,double dy){
   double len=Math.Sqrt(dx*dx+dy*dy);if(len<1e-8){dx=0;dy=1;len=1;}dx/=len;dy/=len;
   // One initial straight segment extending behind the car, with space for new samples.
   head=0;count=1;points[0]=new PathPoint(x-8*dx,y-8*dy,0);Push(x,y);
  }
  public void Push(double x,double y){
   if(count==0){head=0;count=1;points[0]=new PathPoint(x,y,0);return;}
   var p=points[head];double dx=x-p.X,dy=y-p.Y;double d=Math.Sqrt(dx*dx+dy*dy);if(d<.00001)return;
   head=(head+1)%points.Length;points[head]=new PathPoint(x,y,p.Distance+d);count=Math.Min(count+1,points.Length);
  }
  public PathPoint Sample(double behind){
   if(count==0)throw new InvalidOperationException("Reset motion history first");
   var newer=points[head];double target=newer.Distance-Math.Max(0,behind);if(target>=newer.Distance)return newer;
   for(int i=1;i<count;i++){var older=points[Index(i)];if(older.Distance<=target){double t=(target-older.Distance)/(newer.Distance-older.Distance);return new PathPoint(older.X+(newer.X-older.X)*t,older.Y+(newer.Y-older.Y)*t,target);}newer=older;}
   return newer;
  }
 }
}
