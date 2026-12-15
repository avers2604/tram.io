namespace TramIO {
 // Presentation-only rate limit; forced refreshes preserve capture/result accuracy.
 public sealed class MapRefreshGate {
  const float Interval=.125f;
  float next;
  public void Reset(){next=0;}
  public bool Try(float now,bool force){if(!force&&now<next)return false;next=now+Interval;return true;}
 }
}
