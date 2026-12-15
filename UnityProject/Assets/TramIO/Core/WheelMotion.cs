using System;
namespace TramIO {
 // Presentation-only wheel phase. Explicit reset is used for preview, start and respawn.
 public sealed class WheelMotion {
  double x,y,angle; bool ready;
  public double Update(double nextX,double nextY,double radius,bool reset){
   if(reset||!ready){ready=true;x=nextX;y=nextY;angle=0;return angle;}
   double dx=nextX-x,dy=nextY-y;x=nextX;y=nextY;
   if(radius<=0)return angle;
   angle=(angle+Math.Sqrt(dx*dx+dy*dy)/radius*180/Math.PI)%360;
   if(angle<1e-8||360-angle<1e-8)angle=0;
   return angle;
  }
 }
}
