using System;
namespace TramIO {
 // Cosmetic statistics only; does not change speeds, capture or victory rules.
 public sealed class MatchProgress {
  public const float ComboWindow=12f;
  float lastCapture;int combo;
  public int BestCombo{get;private set;}
  public float Peak{get;private set;}
  public void Reset(float initial){Peak=initial;BestCombo=combo=0;lastCapture=float.NegativeInfinity;}
  public int Current(float time)=>combo>0&&time>=lastCapture&&time-lastCapture<ComboWindow?combo:0;
  public void Capture(float time,float percent,int gained){if(gained<=0)return;combo=Current(time)+1;lastCapture=time;BestCombo=Math.Max(BestCombo,combo);Peak=Math.Max(Peak,percent);}
 }
}
