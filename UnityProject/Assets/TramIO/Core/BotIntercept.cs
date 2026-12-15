using System;
namespace TramIO {
 // Local, conservative timing heuristic: attack a visible existing trail only.
 public static class BotIntercept {
  const double Margin=.15;
  static double Sq(double x)=>x*x;
  static double HomeDistance(Board b,RivalMotion r,int radius){
   int rx=(int)Math.Floor(r.X),ry=(int)Math.Floor(r.Y);if(b.Owner(rx,ry)==r.Id)return 0;
   // Unknown land beyond the scan could be closer than known land; cap the estimate.
   double best=Sq(radius);
   for(int y=Math.Max(0,ry-radius);y<=Math.Min(b.Size-1,ry+radius);y++)
    for(int x=Math.Max(0,rx-radius);x<=Math.Min(b.Size-1,rx+radius);x++)if(b.Owner(x,y)==r.Id){
     double dx=Math.Max(0,Math.Max(x-r.X,r.X-x-1)),dy=Math.Max(0,Math.Max(y-r.Y,r.Y-y-1));
     best=Math.Min(best,Sq(dx)+Sq(dy));if(best==0)return 0;
    }
   return Math.Sqrt(best);
  }
  public static bool TryChoose(Board b,int self,double sx,double sy,int awareness,double speed,double maxRivalSpeed,RivalMotion[] rivals,out int x,out int y){
   x=(int)Math.Floor(sx);y=(int)Math.Floor(sy);
   if(rivals==null||awareness<1||speed<=0||maxRivalSpeed<=0||!b.Inside(x,y))return false;
   int radius=Math.Min(awareness,b.Size),startX=x,startY=y;double best=double.NegativeInfinity;
   var threat=new BotThreat(self,sx,sy,radius,speed,rivals);
   foreach(var rival in rivals){
    if(rival.Id<=0||rival.Id==self||Sq(rival.X-sx)+Sq(rival.Y-sy)>Sq(radius)||!b.Inside((int)Math.Floor(rival.X),(int)Math.Floor(rival.Y)))continue;
    double homeTime=HomeDistance(b,rival,radius)/maxRivalSpeed;
    if(homeTime<=Margin)continue;
    for(int cy=Math.Max(0,startY-radius);cy<=Math.Min(b.Size-1,startY+radius);cy++)for(int cx=Math.Max(0,startX-radius);cx<=Math.Min(b.Size-1,startX+radius);cx++){
     if(b.TrailAt(cx,cy)!=rival.Id)continue;
     double dx=cx+.5-sx,dy=cy+.5-sy,d=Math.Sqrt(Sq(dx)+Sq(dy));
     if(d<.01||d>radius||homeTime-d/speed<=Margin)continue;
     int steps=(int)Math.Ceiling(d*4);double risk=0;bool clear=true;
     for(int k=1;k<=steps;k++){
      double px=sx+dx*k/steps,py=sy+dy*k/steps;int ix=(int)Math.Floor(px),iy=(int)Math.Floor(py);
      if(ix==startX&&iy==startY)continue;
      if(!b.Inside(ix,iy)||b.TrailAt(ix,iy)==self){clear=false;break;}
      if(b.Owner(ix,iy)!=self)risk=Math.Max(risk,threat.PenaltyAt(px,py,d*k/steps));
     }
     if(!clear)continue;
     double score=Math.Min(2,homeTime-d/speed)-d/speed*.5-risk*.5;
     if(score>best||(score==best&&(cy<y||cy==y&&cx<x))){best=score;x=cx;y=cy;}
    }
   }
   return !double.IsNegativeInfinity(best);
  }
 }
}
