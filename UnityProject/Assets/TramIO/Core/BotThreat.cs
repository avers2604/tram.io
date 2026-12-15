using System;
namespace TramIO {
 // Immutable motion samples captured before any bot chooses its next direction.
 public readonly struct RivalMotion {
  public readonly int Id;
  public readonly double X,Y,Vx,Vy;
  public RivalMotion(int id,double x,double y,double vx,double vy){Id=id;X=x;Y=y;Vx=vx;Vy=vy;}
 }
 public readonly struct BotThreat {
  const double Horizon=.65, Radius=1.5, Avoidance=3.0;
  readonly int self;
  readonly double sx,sy,awarenessSquared,speed;
  readonly RivalMotion[] rivals;
  public BotThreat(int id,double x,double y,double awareness,double speed,RivalMotion[] rivals){self=id;sx=x;sy=y;awarenessSquared=awareness*awareness;this.speed=Math.Max(1,speed);this.rivals=rivals;}
  bool Visible(RivalMotion r){double dx=r.X-sx,dy=r.Y-sy;return r.Id>0&&r.Id!=self&&dx*dx+dy*dy<=awarenessSquared;}
  static double SegmentDistanceSquared(double x,double y,RivalMotion r,double horizon){
   double vx=r.Vx*horizon,vy=r.Vy*horizon,dx=x-r.X,dy=y-r.Y;
   double len=vx*vx+vy*vy,t=len>0?Math.Max(0,Math.Min(1,(dx*vx+dy*vy)/len)):0;
   dx-=t*vx;dy-=t*vy;return dx*dx+dy*dy;
  }
  // Predict a short straight-line sweep. This is a conservative heuristic, not a future simulation.
  public bool TrailThreatened(Board b){
   if(rivals==null)return false;
   foreach(var r in rivals){if(!Visible(r))continue;
    double ex=r.X+r.Vx*Horizon,ey=r.Y+r.Vy*Horizon;
    int x0=Math.Max(0,(int)Math.Floor(Math.Min(r.X,ex)-Radius)),x1=Math.Min(b.Size-1,(int)Math.Floor(Math.Max(r.X,ex)+Radius));
    int y0=Math.Max(0,(int)Math.Floor(Math.Min(r.Y,ey)-Radius)),y1=Math.Min(b.Size-1,(int)Math.Floor(Math.Max(r.Y,ey)+Radius));
    for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++)if(b.TrailAt(x,y)==self&&SegmentDistanceSquared(x+.5,y+.5,r,Horizon)<=Radius*Radius)return true;
   }return false;
  }
  // Only evaluated for exposed cells. Max rather than sum makes the score order-independent.
  public double PenaltyAt(double x,double y,double distance){
   if(rivals==null)return 0;
   double horizon=Math.Min(Horizon,Math.Max(0,distance)/speed),penalty=0;
   foreach(var r in rivals){if(!Visible(r))continue;
    double d=SegmentDistanceSquared(x,y,r,horizon);
    if(d<Avoidance*Avoidance)penalty=Math.Max(penalty,1-d/(Avoidance*Avoidance));
   }return penalty;
  }
 }
}
