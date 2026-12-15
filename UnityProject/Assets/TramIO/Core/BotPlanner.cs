using System;
namespace TramIO {
 // Extends the existing MIT clone-derived steering with a local, allocation-free BFS.
 // New implementation; not copied from an upstream bot.
 public sealed class BotPlanner {
  readonly int size; readonly int[] queue, seen, first; int stamp;
  public BotPlanner(int size){if(size<3)throw new ArgumentOutOfRangeException(nameof(size));this.size=size;queue=new int[size*size];seen=new int[queue.Length];first=new int[queue.Length];}
  public bool TryReturn(Board b,int self,int sx,int sy,out int x,out int y){
   x=sx;y=sy;if(b.Size!=size||self<=0||!b.Inside(sx,sy))return false;
   if(b.Owner(sx,sy)==self)return true;if(b.Count(self)==0)return false;
   if(stamp==int.MaxValue){Array.Clear(seen,0,seen.Length);stamp=0;}stamp++;
   int start=sy*size+sx,read=0,write=0;queue[write++]=start;seen[start]=stamp;first[start]=start;
   void Enqueue(int nx,int ny,int parent){if((uint)nx>=(uint)size||(uint)ny>=(uint)size)return;int n=ny*size+nx;if(seen[n]==stamp||!b.Inside(nx,ny)||b.TrailAt(nx,ny)==self)return;seen[n]=stamp;first[n]=parent==start?n:first[parent];queue[write++]=n;}
   while(read<write){int i=queue[read++],cx=i%size,cy=i/size;
    if(b.Owner(cx,cy)==self){int n=first[i];x=n%size;y=n/size;return true;}
    Enqueue(cx+1,cy,i);Enqueue(cx-1,cy,i);Enqueue(cx,cy+1,i);Enqueue(cx,cy-1,i);
   }
   return false;
  }
  // Prefer valid expansion routes to blindly chosen targets outside an irregular arena.
  public bool TryExpansion(Board b,int self,double sx,double sy,double preferred,double distance,out double x,out double y){
   x=sx;y=sy;if(b.Size!=size||self<=0||!b.Inside((int)sx,(int)sy)||distance<2)return false;
   double best=double.NegativeInfinity;int steps=(int)Math.Ceiling(Math.Min(distance,size)*4);
   for(int a=0;a<16;a++){double angle=preferred+a*Math.PI/8,dx=Math.Cos(angle),dy=Math.Sin(angle);int lastX=(int)sx,lastY=(int)sy,gain=0,sampleX=int.MinValue,sampleY=int.MinValue,cellOwner=0;double penalty=Math.Min(a,16-a)*.10;
    for(int k=1;k<=steps;k++){double px=sx+dx*k*.25,py=sy+dy*k*.25;int cx=(int)Math.Floor(px),cy=(int)Math.Floor(py);if(cx!=sampleX||cy!=sampleY){if(!b.Inside(cx,cy)||b.TrailAt(cx,cy)==self&&(cx!=(int)sx||cy!=(int)sy))break;sampleX=cx;sampleY=cy;cellOwner=b.Owner(cx,cy);}
     if(cx!=lastX||cy!=lastY){if(cellOwner!=self)gain++;lastX=cx;lastY=cy;}
     if(k<8||gain==0||cellOwner==self)continue;
     // Leave a margin from the boundary where possible; reward routes crossing new cells.
     int clearance=b.Clearance(cx,cy);
     double score=gain+clearance*.6+k*.015-penalty;if(score>best){best=score;x=px;y=py;}
    }
   }return !double.IsNegativeInfinity(best);
  }
  public bool TryAttack(Board b,int self,int sx,int sy,int radius,out int x,out int y){
   x=sx;y=sy;if(b.Size!=size||self<=0||radius<1||!b.Inside(sx,sy))return false;
   radius=Math.Min(size,radius);int best=radius*radius+1;
   for(int cy=Math.Max(0,sy-radius);cy<=Math.Min(size-1,sy+radius);cy++)for(int cx=Math.Max(0,sx-radius);cx<=Math.Min(size-1,sx+radius);cx++){
    int t=b.TrailAt(cx,cy),dx=cx-sx,dy=cy-sy,d=dx*dx+dy*dy;if(t<=0||t==self||d==0||d>=best)continue;
    int steps=Math.Max(Math.Abs(dx),Math.Abs(dy))*4;bool clear=true;
    for(int k=1;k<=steps;k++){int px=(int)Math.Floor(sx+.5+dx*(double)k/steps),py=(int)Math.Floor(sy+.5+dy*(double)k/steps);if(px==sx&&py==sy)continue;if(!b.Inside(px,py)||b.TrailAt(px,py)==self){clear=false;break;}}
    if(clear){best=d;x=cx;y=cy;}
   }
   return best<=radius*radius;
  }
 }
 public readonly struct BotProfile {
  public readonly string Name; public readonly double Aggression; public readonly float MaxExcursion,LoopDistance,DecisionInterval;public readonly int Awareness;
  BotProfile(string name,double aggression,float excursion,float loop,float interval,int awareness){Name=name;Aggression=aggression;MaxExcursion=excursion;LoopDistance=loop;DecisionInterval=interval;Awareness=awareness;}
  public static BotProfile For(int id){switch(id){
   case 2:return new BotProfile("Hunter",.95,13,9,.08f,12);
   case 3:return new BotProfile("Expander",.25,22,14,.12f,7);
   case 4:return new BotProfile("Defender",.15,9,6,.12f,6);
   case 5:return new BotProfile("Tactician",.75,16,10,.09f,10);
   default:return new BotProfile("Balanced",.50,15,10,.10f,8);
  }}
 }
}
