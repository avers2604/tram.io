using System;
namespace TramIO {
 // Fixed simulation rate, bounded catch-up after stalls. No Unity dependencies.
 public sealed class SimulationClock {
  public const double Step=1d/60d;
  public const int MaxTicks=6;
  double remainder;
  public int Advance(double delta){
   if(double.IsNaN(delta)||delta<=0)return 0;
   remainder+=Math.Min(delta,Step*MaxTicks);
   int ticks=Math.Min(MaxTicks,(int)Math.Floor((remainder+1e-10)/Step));
   remainder=Math.Max(0,remainder-ticks*Step);
   return ticks;
  }
  public void Reset()=>remainder=0;
 }
 public static class MatchVariation {
  public static (int x,int y)[] ShuffleStarts((int x,int y)[] original,int seed){
   if(original==null)throw new ArgumentNullException(nameof(original));
   var result=((int x,int y)[])original.Clone();var random=new Random(seed);
   for(int i=result.Length-1;i>0;i--){int j=random.Next(i+1);var temp=result[i];result[i]=result[j];result[j]=temp;}
   return result;
  }
  public static ArenaShape OtherArena(ArenaShape current,int seed){int c=(int)MatchRules.ShapeFrom((int)current);int r=new Random(seed).Next(MatchRules.ShapeCount-1);return MatchRules.ShapeFrom(r>=c?r+1:r);}
  public static string RecordKey(ArenaShape arena)=>"tram.best.arena."+MatchRules.ShapeFrom((int)arena).ToString();
  public static float Best(float old,float candidate)=>float.IsNaN(candidate)||float.IsInfinity(candidate)||candidate<0||candidate>100?old:Math.Max(old,candidate);
 }
}
