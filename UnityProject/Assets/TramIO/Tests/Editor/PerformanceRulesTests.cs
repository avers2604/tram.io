using NUnit.Framework;
namespace TramIO {
 public class PerformanceRulesTests {
  static void AssertCounts(Board b){for(int id=0;id<8;id++){int expected=0;for(int y=0;y<b.Size;y++)for(int x=0;x<b.Size;x++)if(b.Inside(x,y)&&b.Owner(x,y)==id)expected++;Assert.AreEqual(expected,b.Count(id),"owner "+id);}}
  [TestCase(ArenaShape.Square)][TestCase(ArenaShape.Circle)][TestCase(ArenaShape.Diamond)] public void CountsMatchGridAfterEveryMutation(ArenaShape shape){var b=new Board(24,shape);AssertCounts(b);b.Seed(1,10,10,3);AssertCounts(b);b.Seed(2,12,12,3);AssertCounts(b);for(int x=5;x<=18;x++){b.Trail(x,5,1);b.Trail(x,18,1);}for(int y=6;y<18;y++){b.Trail(5,y,1);b.Trail(18,y,1);}b.Capture(1);AssertCounts(b);b.Remove(1);AssertCounts(b);b.Remove(2);AssertCounts(b);}
  [Test] public void CountsStayCorrectWhenSeedingSameOwner(){var b=new Board(24);b.Seed(1,12,12,3);b.Seed(1,12,12,3);Assert.AreEqual(49,b.Count(1));AssertCounts(b);}
  [Test] public void MapThrottleAllowsImmediateForcedRefresh(){var gate=new MapRefreshGate();Assert.IsTrue(gate.Try(0,true));Assert.IsFalse(gate.Try(.03f,false));Assert.IsTrue(gate.Try(.04f,true));Assert.IsFalse(gate.Try(.10f,false));Assert.IsTrue(gate.Try(.20f,false));}
  [Test] public void MapThrottleResetAllowsFirstRefresh(){var gate=new MapRefreshGate();Assert.IsTrue(gate.Try(30,true));gate.Reset();Assert.IsTrue(gate.Try(0,false));}
 }
}
