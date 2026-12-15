using NUnit.Framework;
namespace TramIO {
 public class MatchRulesTests {
  [TestCase(ArenaShape.Square)][TestCase(ArenaShape.Circle)][TestCase(ArenaShape.Diamond)] public void StartsHaveFullNonOverlappingTerritory(ArenaShape shape){var b=new Board(96,shape);var starts=ArenaRules.Starts(b);for(int i=0;i<6;i++){var p=starts[i];b.Seed(i+1,p.x,p.y,3);}for(int i=1;i<=6;i++)Assert.AreEqual(49,b.Count(i));}
  [Test] public void CircleExcludesCorners(){var b=new Board(96,ArenaShape.Circle);Assert.IsFalse(b.Inside(0,0));Assert.IsTrue(b.Inside(48,48));Assert.Less(b.PlayableCount,96*96);}
  [Test] public void OutsideCellsCannotBeOwned(){var b=new Board(96,ArenaShape.Diamond);b.Seed(1,0,0,2);b.Trail(0,0,1);b.Capture(1);Assert.AreEqual(0,b.Count(1));Assert.AreEqual(0,b.TrailAt(0,0));}
  [TestCase(ArenaShape.Circle)][TestCase(ArenaShape.Diamond)] public void EmptyCaptureDoesNotFillMap(ArenaShape shape){var b=new Board(96,shape);b.Seed(1,48,48,3);b.Capture(1);Assert.AreEqual(49,b.Count(1));}
  [Test] public void CircleClosedLoopClaimsOnlyInterior(){var b=new Board(96,ArenaShape.Circle);for(int x=40;x<=50;x++){b.Trail(x,40,1);b.Trail(x,50,1);}for(int y=41;y<50;y++){b.Trail(40,y,1);b.Trail(50,y,1);}b.Capture(1);Assert.AreEqual(121,b.Count(1));}
  [Test] public void SpeedBonusExpiresAtSimulationTime(){var bonus=new RiderBoost();bonus.Apply(BonusKind.Speed,10);Assert.Greater(bonus.Multiplier(10),1);Assert.AreEqual(1f,bonus.Multiplier(16));}
  [Test] public void SlowBonusExpiresAndDoesNotStack(){var bonus=new RiderBoost();bonus.Apply(BonusKind.Slow,0);var speed=bonus.Multiplier(1);bonus.Apply(BonusKind.Slow,1);Assert.AreEqual(speed,bonus.Multiplier(2));Assert.AreEqual(1f,bonus.Multiplier(7));}
  [Test] public void InvalidSavedOptionsFallBack(){Assert.AreEqual(ArenaShape.Square,MatchRules.ShapeFrom(-1));Assert.AreEqual(ArenaShape.Square,MatchRules.ShapeFrom(99));}
 }
}
