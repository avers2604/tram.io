using NUnit.Framework;
namespace TramIO {
 public class EnergyPolicyTests {
  [TestCase(false,SessionMode.Playing,true,true,5)]
  [TestCase(true,SessionMode.Playing,false,false,60)]
  [TestCase(true,SessionMode.Garage,false,true,60)]
  [TestCase(true,SessionMode.Garage,true,false,30)]
  [TestCase(true,SessionMode.Garage,false,false,20)]
  [TestCase(true,SessionMode.Paused,true,true,20)]
  [TestCase(true,SessionMode.Result,false,false,30)]
  public void FrameBudget(bool active,SessionMode mode,bool motion,bool replay,int expected)=>Assert.AreEqual(expected,EnergyPolicy.FrameRate(active,mode,motion,replay));
  [Test] public void UnchangedReplayRendersOnlyOnce(){var g=new ReplayRenderGate();Assert.IsTrue(g.Request(1,0,0,48,48,52,0));Assert.IsTrue(g.Request(1,0,0,48,48,52,0));Assert.IsFalse(g.Request(2,0,0,48,48,52,0));Assert.IsTrue(g.Request(3,0,0,49,48,52,0));Assert.IsFalse(g.Request(4,0,0,49,48,52,0));Assert.IsTrue(g.Request(5,0,0,49,48,52,1));g.Invalidate();Assert.IsTrue(g.Request(6,0,0,49,48,52,1));}
 }
}
