using System;
namespace TramIO {
 // Presentation-only reconstruction of TMR1 snapshots. No simulation or RNG.
 public static class ReplayPresentation {
  public static int Kind(byte cell)=>cell==255?-1:ReplayFrame.Trail(cell)>0?6+ReplayFrame.Trail(cell):ReplayFrame.Owner(cell);
  // Only the visible kind determines replay mesh geometry and color.
  public static bool SameSurface(byte[] a,byte[] b){if(a==null||b==null||a.Length!=b.Length)return false;if(ReferenceEquals(a,b))return true;for(int i=0;i<a.Length;i++)if(a[i]!=b[i]&&Kind(a[i])!=Kind(b[i]))return false;return true;}
  public static float Height(int kind)=>kind<0?-.28f:kind==0?0:kind<=6?.19f:.26f;
  public readonly struct Face {
   public readonly int Kind,X,Y,EndX,EndY,Neighbor;public readonly bool Wall;
   public Face(int kind,int x,int y,int ex,int ey,bool wall=false,int neighbor=-1){Kind=kind;X=x;Y=y;EndX=ex;EndY=ey;Wall=wall;Neighbor=neighbor;}
  }
  public static void Visit(byte[] cells,int width,int height,Action<Face> emit){
   if(cells==null||width<1||height<1||(long)width*height!=cells.Length||emit==null)throw new ArgumentException("Invalid replay grid");
   int At(int x,int y)=>x<0||y<0||x>=width||y>=height?-1:Kind(cells[y*width+x]);
   void Edge(int kind,int other,int x,int y,int ex,int ey){if(Height(kind)>Height(other))emit(new Face(kind,x,y,ex,ey,true,other));}
   for(int y=0;y<height;y++){
    for(int x=0;x<width;){int kind=At(x,y),end=x+1;while(end<width&&At(end,y)==kind)end++;if(kind>=0)emit(new Face(kind,x,y,end,y+1));x=end;}
    for(int x=0;x<width;x++){int kind=At(x,y);if(kind<0)continue;Edge(kind,At(x-1,y),x,y,x,y+1);Edge(kind,At(x+1,y),x+1,y,x+1,y+1);Edge(kind,At(x,y-1),x,y,x+1,y);Edge(kind,At(x,y+1),x,y+1,x+1,y+1);}
   }
  }
  public static bool Continuous(ReplayFrame a,ReplayFrame b,int slot){var p=a.Riders[slot];var q=b.Riders[slot];double dt=b.Time-a.Time,dx=q.X-p.X,dy=q.Y-p.Y;return p.Alive&&q.Alive&&dt>0&&dt<=.5&&dx*dx+dy*dy<=Math.Pow(20*dt+.01,2);}
  public readonly struct Position {
   public readonly float X,Y,DX,DY;public readonly bool Alive;
   public Position(float x,float y,float dx,float dy,bool alive){X=x;Y=y;DX=dx;DY=dy;Alive=alive;}
  }
  static bool Direction(ReplayRider a,ReplayRider b,out float dx,out float dy){dx=b.X-a.X;dy=b.Y-a.Y;return dx*dx+dy*dy>1e-8f;}
  public static Position Pose(ReplayFrame[] frames,int index,float time,int slot,MotionHistory history,double offsetX=0,double offsetY=0){
   var a=frames[index];var p=a.Riders[slot];if(!p.Alive)return new Position(p.X,p.Y,0,1,false);
   int start=index;while(start>0&&index-start<16&&Continuous(frames[start-1],frames[start],slot))start--;
   float x=p.X,y=p.Y,dx=0,dy=1;bool linked=index+1<frames.Length&&Continuous(a,frames[index+1],slot);bool moving=false;
   if(linked){var q=frames[index+1].Riders[slot];float t=Math.Max(0,Math.Min(1,(time-a.Time)/(frames[index+1].Time-a.Time)));x=p.X+(q.X-p.X)*t;y=p.Y+(q.Y-p.Y)*t;moving=Direction(p,q,out dx,out dy);}
   if(!moving)for(int i=index;i>start;i--)if(Direction(frames[i-1].Riders[slot],frames[i].Riders[slot],out dx,out dy)){moving=true;break;}
   if(!moving){dx=0;dy=1;}
   var first=frames[start].Riders[slot];float sx=dx,sy=dy;
   if(start<index&&Direction(first,frames[start+1].Riders[slot],out float tx,out float ty)){sx=tx;sy=ty;}
   history.Reset(first.X+offsetX,first.Y+offsetY,sx,sy);for(int i=start+1;i<=index;i++){var r=frames[i].Riders[slot];history.Push(r.X+offsetX,r.Y+offsetY);}history.Push(x+offsetX,y+offsetY);
   return new Position(x,y,dx,dy,true);
  }
 }
}
