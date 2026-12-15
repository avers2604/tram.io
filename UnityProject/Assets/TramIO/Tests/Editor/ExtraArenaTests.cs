using NUnit.Framework;
namespace TramIO {
 public class ExtraArenaTests {
  [TestCase(ArenaShape.Turkey)][TestCase(ArenaShape.SouthKorea)][TestCase(ArenaShape.Greenland)][TestCase(ArenaShape.Argentina)][TestCase(ArenaShape.Africa)][TestCase(ArenaShape.SouthAmerica)]
  [TestCase(ArenaShape.Vortex)][TestCase(ArenaShape.Flower)][TestCase(ArenaShape.Starfish)][TestCase(ArenaShape.Cloud)][TestCase(ArenaShape.Drop)][TestCase(ArenaShape.Crystal)]
  public void NewArenaHasSixSafeStarts(ArenaShape shape){var b=new Board(96,shape);var starts=ArenaRules.Starts(b);Assert.Greater(b.PlayableCount,1000);Assert.AreEqual(6,starts.Length);for(int i=0;i<6;i++)b.Seed(i+1,starts[i].x,starts[i].y,3);for(int i=1;i<=6;i++)Assert.AreEqual(49,b.Count(i));}
  [TestCase(0)][TestCase(42)][TestCase(12345)][TestCase(int.MaxValue)]
  public void WildGeneratorIsRepeatableAndHasStarts(int seed){var b=new Board(96,ArenaShape.WildGenerated,seed);var again=new Board(96,ArenaShape.WildGenerated,seed);Assert.AreEqual(6,ArenaRules.Starts(b).Length);for(int y=0;y<96;y++)for(int x=0;x<96;x++)Assert.AreEqual(b.Inside(x,y),again.Inside(x,y));}
  [Test] public void OldIdentifiersArePreserved(){Assert.AreEqual(19,(int)ArenaShape.Generated);Assert.AreEqual(23,(int)ArenaShape.Nebula);Assert.AreEqual(37,MatchRules.ShapeCount);Assert.IsTrue(MatchRules.IsGenerated(ArenaShape.WildGenerated));}
  [Test] public void GeneratorsAreDistinct(){int diff=0;for(int y=0;y<96;y++)for(int x=0;x<96;x++)if(ArenaRules.Contains(ArenaShape.Generated,96,x,y,42)!=ArenaRules.Contains(ArenaShape.WildGenerated,96,x,y,42))diff++;Assert.Greater(diff,0);}
 }
}
