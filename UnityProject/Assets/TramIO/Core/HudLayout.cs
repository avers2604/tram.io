namespace TramIO {
 public readonly struct HudLayout {
  public const float TopReserved=178,BottomReserved=164;
  public readonly struct Box {
   public readonly float X,Y,Width,Height;
   public Box(float x,float y,float w,float h){X=x;Y=y;Width=w;Height=h;}
   public bool Fits(float w,float h)=>X>=0&&Y>=0&&Width>0&&Height>0&&X+Width<=w+.001f&&Y+Height<=h+.001f;
   public bool Overlaps(Box b)=>X<b.X+b.Width&&b.X<X+Width&&Y<b.Y+b.Height&&b.Y<Y+Height;
  }
  public readonly Box Top,Kills,Leaders,Combo,Map,Action,Boost,Timer,Dialog;
  public HudLayout(float w,float h){Top=new Box(12,12,w-24,58);Kills=new Box(12,78,112,42);Leaders=new Box(w-202,78,190,96);Combo=new Box(12,128,112,34);Map=new Box(12,h-132,120,120);Action=new Box(145,h-53,w-157,39);Boost=new Box(145,h-111,w-157,42);Timer=new Box(w-114,h-156,102,40);Dialog=new Box((w-340)/2,h/2-160,340,320);}
 }
}
