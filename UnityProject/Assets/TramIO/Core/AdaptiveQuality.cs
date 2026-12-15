namespace TramIO {
 // Presentation-only policy. Tier 0=high, 1=balanced, 2=low.
 public sealed class AdaptiveQuality {
  public int Tier{get;private set;}
  double elapsed,cooldown=2;int frames,bad,good;
  public void ResetSamples(){elapsed=0;frames=bad=good=0;cooldown=2;}
  public bool Sample(double dt){
   if(!(dt>0&&dt<=.5)){ResetSamples();return false;}
   if(cooldown>0){cooldown-=dt;return false;}
   elapsed+=dt;frames++;if(elapsed<2)return false;
   double fps=frames/elapsed;elapsed=0;frames=0;
   bad=fps<48?bad+1:0;good=fps>=58?good+1:0;
   int next=bad>=2?System.Math.Min(2,Tier+1):good>=8?System.Math.Max(0,Tier-1):Tier;
   if(next==Tier){if(bad>=2)bad=0;if(good>=8)good=0;return false;}
   Tier=next;ResetSamples();cooldown=8;return true;
  }
  public static float Scale(int tier)=>tier==0?1f:tier==1?.85f:.7f;
 }
}
