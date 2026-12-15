using NUnit.Framework;
using System.Linq;
namespace TramIO {
 public class SimulationUpgradeTests {
  [Test] public void SameElapsedTimeProducesSameTickCount(){var a=new SimulationClock();var b=new SimulationClock();int x=0,y=0;for(int i=0;i<60;i++)x+=a.Advance(1d/60);for(int i=0;i<30;i++)y+=b.Advance(1d/30);Assert.That(x,Is.EqualTo(60));Assert.That(y,Is.EqualTo(x));}
  [Test] public void LargeFrameHasBoundedCatchUp(){var clock=new SimulationClock();Assert.That(clock.Advance(5),Is.EqualTo(6));Assert.That(clock.Advance(0),Is.Zero);}
  [Test] public void ResetDiscardsFractionalTime(){var clock=new SimulationClock();clock.Advance(.01);clock.Reset();Assert.That(clock.Advance(.01),Is.Zero);}
  [Test] public void ShufflePreservesAllSafeStarts(){var board=new Board(96,ArenaShape.Japan);var original=ArenaRules.Starts(board);var shuffled=MatchVariation.ShuffleStarts(original,24);CollectionAssert.AreEquivalent(original,shuffled);CollectionAssert.AreEqual(shuffled,MatchVariation.ShuffleStarts(original,24));}
  [Test] public void ShuffleDoesNotModifyOriginal(){var original=ArenaRules.Starts(new Board(96));var saved=original.ToArray();MatchVariation.ShuffleStarts(original,4);CollectionAssert.AreEqual(saved,original);}
  [Test] public void RandomArenaAlwaysDiffersWhenPossible(){for(int i=0;i<100;i++){var next=MatchVariation.OtherArena(ArenaShape.Italy,i);Assert.That(next,Is.Not.EqualTo(ArenaShape.Italy));Assert.That((int)next,Is.InRange(0,MatchRules.ShapeCount-1));}}
  [Test] public void RecordKeysArePerArena(){Assert.That(MatchVariation.RecordKey(ArenaShape.Japan),Is.Not.EqualTo(MatchVariation.RecordKey(ArenaShape.Italy)));}
  [Test] public void RecordsNeverDecrease(){Assert.That(MatchVariation.Best(25,10),Is.EqualTo(25));Assert.That(MatchVariation.Best(25,30),Is.EqualTo(30));}
  [Test] public void RecordRejectsInvalidPercent(){Assert.That(MatchVariation.Best(25,float.NaN),Is.EqualTo(25));Assert.That(MatchVariation.Best(25,150),Is.EqualTo(25));}
 }
}
