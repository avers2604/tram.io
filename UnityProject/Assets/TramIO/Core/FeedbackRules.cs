namespace TramIO {
 public enum FeedbackKind { Capture, Elimination, Pickup }
 public static class FeedbackRules {
  public static bool Enabled(int saved)=>saved!=0;
  public static bool ForPlayer(FeedbackKind kind,int actor,int victim)=>actor==1||(kind==FeedbackKind.Elimination&&victim==1);
  public static float Duration(FeedbackKind kind)=>kind==FeedbackKind.Elimination?.75f:kind==FeedbackKind.Capture?.55f:.42f;
 }
 public sealed class FeedbackGate {
  float next=float.NegativeInfinity;
  public bool Try(float now,float cooldown){if(now<next)return false;next=now+cooldown;return true;}
  public void Reset(){next=float.NegativeInfinity;}
 }
}
