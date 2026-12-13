using NUnit.Framework;
namespace TramIO {
 public class UiMeterMotionTests {
  [TestCase(20)][TestCase(30)][TestCase(60)][TestCase(120)] public void ReachesTargetAtAnyFrameRate(int fps){var m=new UiMeterMotion();m.Tick(.1f,0,true);float last=.1f;for(int i=0;i<fps;i++){float next=m.Tick(.9f,1f/fps);Assert.GreaterOrEqual(next,last-1e-6f);Assert.LessOrEqual(next,.900001f);last=next;}Assert.AreEqual(.9f,last);}
  [Test] public void RetargetDoesNotJump(){var m=new UiMeterMotion();m.Tick(.2f,0,true);float old=m.Tick(.9f,.06f);Assert.AreEqual(old,m.Tick(.1f,0));Assert.Less(m.Tick(.1f,.04f),old);}
  [Test] public void SnapAndClamp(){var m=new UiMeterMotion();Assert.AreEqual(1f,m.Tick(8,0,true));Assert.AreEqual(0f,m.Tick(-3,0,true));Assert.AreEqual(.5f,m.Tick(.5f,0,true));Assert.AreEqual(.5f,m.Tick(float.NaN,0));}
 }
}
