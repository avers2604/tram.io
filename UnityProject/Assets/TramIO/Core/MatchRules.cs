using System;
namespace TramIO {
 public enum ArenaShape { Square, Circle, Diamond, Italy, Japan, Australia, UnitedKingdom, Madagascar, India, Iceland, Mexico, France, Brazil, Amoeba, Inkblot, Clover, Wave, Comet, Coral, Generated, Petals, Shell, Ripple, Nebula, Turkey, SouthKorea, Greenland, Argentina, Africa, SouthAmerica, Vortex, Flower, Starfish, Cloud, Drop, Crystal, WildGenerated }
 public enum BonusKind { Speed, Slow }
 public static class ArenaRules {
  public static bool Contains(ArenaShape shape,int size,int x,int y,int seed=0){
   if(x<0||y<0||x>=size||y>=size)return false;
   double dx=Math.Abs(x+.5-size*.5),dy=Math.Abs(y+.5-size*.5);
   if((int)shape>=(int)ArenaShape.Turkey)return ExtraArenas.Contains(shape,size,x,y,seed);
   switch(shape){case ArenaShape.Generated:return GeneratedArena.Contains(seed,size,x,y);case ArenaShape.Square:return true;case ArenaShape.Circle:return dx*dx+dy*dy<=size*size*.25;case ArenaShape.Diamond:return dx+dy<=size*.5;default:return (int)shape>=(int)ArenaShape.Amoeba?AbstractArenas.Contains(shape,size,x,y):CountryMasks.Contains(shape,size,x,y);}
  }
  // Deterministic farthest-point seeding, with a one-cell safety margin around each 7x7 patch.
  public static (int x,int y)[] Starts(Board board){
   int size=board.Size; var chosen=new (int x,int y)[6];
   for(int slot=0;slot<chosen.Length;slot++){
    double best=double.NegativeInfinity; int bx=-1,by=-1;
    for(int y=4;y<size-4;y++)for(int x=4;x<size-4;x++){
     bool valid=true;for(int j=y-4;j<=y+4&&valid;j++)for(int i=x-4;i<=x+4;i++)if(!board.Inside(i,j)){valid=false;break;}
     if(!valid)continue;double score=-(Math.Pow(x-(size-1)*.5,2)+Math.Pow(y-(size-1)*.5,2));
     if(slot>0){score=double.PositiveInfinity;for(int i=0;i<slot;i++){int dx=x-chosen[i].x,dy=y-chosen[i].y;if(Math.Max(Math.Abs(dx),Math.Abs(dy))<10){valid=false;break;}score=Math.Min(score,dx*dx+dy*dy);}}
     if(valid&&score>best){best=score;bx=x;by=y;}
    }
    if(bx<0)throw new InvalidOperationException("Arena lacks six safe spawn areas");chosen[slot]=(bx,by);
   }return chosen;
  }
 }
 public static class MatchRules {
  public const int ShapeCount=37;
  public static bool IsGenerated(ArenaShape shape)=>shape==ArenaShape.Generated||shape==ArenaShape.WildGenerated;
  public const float BotSpeed=.86f;
  public static ArenaShape ShapeFrom(int value)=>value>=0&&value<ShapeCount?(ArenaShape)value:ArenaShape.Square;
  public static ArenaShape NextShape(ArenaShape shape,int direction)=>ShapeFrom(((int)ShapeFrom((int)shape)+(direction%ShapeCount)+ShapeCount)%ShapeCount);
 }
 public sealed class RiderBoost {
  public const float Duration=6f, MaxMultiplier=1.35f;
  float fastUntil,slowUntil;
  public void Apply(BonusKind kind,float time){if(kind==BonusKind.Speed)fastUntil=time+Duration;else slowUntil=time+Duration;}
  public bool Fast(float time)=>time<fastUntil;
  public bool Slow(float time)=>time<slowUntil;
  public float Multiplier(float time)=>(Fast(time)?MaxMultiplier:1f)*(Slow(time)?.7f:1f);
 }
}
