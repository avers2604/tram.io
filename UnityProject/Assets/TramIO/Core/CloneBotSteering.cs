using System;
namespace TramIO {
 // Adapted from the directional feature weighting of stevenjoezhang/paper.io bot.js
 // (MIT, copyright 2017 theKidOfArcrania). Network and cardinal-only movement removed.
 // Uses a continuous heading and a safety veto before weighting candidate headings.
 public static class CloneBotSteering {
  static readonly double[] Offsets={0,.25,-.25,.5,-.5,.85,-.85,1.2,-1.2,1.57,-1.57,2.1,-2.1,Math.PI};
  static double Difference(double a,double b)=>Math.Atan2(Math.Sin(a-b),Math.Cos(a-b));
  public static double Choose(Board b,int self,double x,double y,double current,double desired,bool returning,double aggression,BotThreat threat=default(BotThreat)){
   aggression=Math.Max(0,Math.Min(1,aggression));double best=desired, bestScore=double.NegativeInfinity;
   foreach(double offset in Offsets){double angle=desired+offset,dx=Math.Cos(angle),dy=Math.Sin(angle);
    double score=-Math.Abs(Difference(angle,desired))*12-Math.Abs(Difference(angle,current))*.4;
    int lastX=(int)Math.Floor(x),lastY=(int)Math.Floor(y);
    for(int s=1;s<=12;s++){
     double distance=s*.45;int cx=(int)Math.Floor(x+dx*distance),cy=(int)Math.Floor(y+dy*distance);
     if(cx==lastX&&cy==lastY)continue;lastX=cx;lastY=cy;
     if(!b.Inside(cx,cy)){score-=s<=4?1000:10;break;}
     int t=b.TrailAt(cx,cy);if(t==self){score-=s<=4?1000:70.0/s;break;}
     double weight=(13-s)/12.0;
     if(t!=0)score+=aggression*5*weight;
     if(b.Owner(cx,cy)==self)score+=(returning?3.5:-.35)*weight;
     else score-=8*weight*threat.PenaltyAt(cx+.5,cy+.5,distance);
    }
    if(score>bestScore){bestScore=score;best=angle;}
   }
   return best;
  }
 }
}
