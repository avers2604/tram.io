using NUnit.Framework;
using System.Collections.Generic;
namespace TramIO {
 public class NoveltyTests {
  [TestCase(ArenaShape.Amoeba)][TestCase(ArenaShape.Inkblot)][TestCase(ArenaShape.Clover)][TestCase(ArenaShape.Wave)][TestCase(ArenaShape.Comet)][TestCase(ArenaShape.Coral)][TestCase(ArenaShape.Petals)][TestCase(ArenaShape.Shell)][TestCase(ArenaShape.Ripple)][TestCase(ArenaShape.Nebula)]
  public void AbstractArenaIsConnectedAndSupportsAllSixRiders(ArenaShape shape){
   var b=new Board(96,shape); var starts=ArenaRules.Starts(b); Assert.That(b.PlayableCount,Is.InRange(2500,8000));
   var seen=new HashSet<(int,int)>();var queue=new Queue<(int,int)>();queue.Enqueue(starts[0]);seen.Add(starts[0]);
   int[] dx={1,-1,0,0},dy={0,0,1,-1};while(queue.Count>0){var p=queue.Dequeue();for(int i=0;i<4;i++){var n=(p.Item1+dx[i],p.Item2+dy[i]);if(b.Inside(n.Item1,n.Item2)&&seen.Add(n))queue.Enqueue(n);}}
   Assert.AreEqual(b.PlayableCount,seen.Count);
   for(int i=0;i<6;i++)b.Seed(i+1,starts[i].x,starts[i].y,3);for(int i=1;i<=6;i++)Assert.AreEqual(49,b.Count(i));
  }
  [Test] public void ExistingArenaIdentifiersRemainStable(){Assert.AreEqual(12,(int)ArenaShape.Brazil);Assert.AreEqual(13,(int)ArenaShape.Amoeba);Assert.AreEqual(19,(int)ArenaShape.Generated);Assert.AreEqual(37,MatchRules.ShapeCount);}
  [Test] public void ComboIncrementsForConsecutiveSuccessfulCaptures(){var p=new MatchProgress();p.Reset(1);p.Capture(2,3,2);p.Capture(9,8,5);Assert.AreEqual(2,p.Current(9));Assert.AreEqual(2,p.BestCombo);Assert.AreEqual(8,p.Peak);}
  [Test] public void ComboExpiresAfterWindowAndBestSurvives(){var p=new MatchProgress();p.Reset(1);p.Capture(1,2,1);p.Capture(2,3,1);Assert.AreEqual(0,p.Current(14));p.Capture(14,4,1);Assert.AreEqual(1,p.Current(14));Assert.AreEqual(2,p.BestCombo);}
  [Test] public void NoGrowthDoesNotExtendCombo(){var p=new MatchProgress();p.Reset(1);p.Capture(1,4,3);p.Capture(9,3,0);Assert.AreEqual(0,p.Current(13));Assert.AreEqual(1,p.BestCombo);Assert.AreEqual(4,p.Peak);}
  [Test] public void ResetClearsPreviousMatch(){var p=new MatchProgress();p.Reset(1);p.Capture(1,8,7);p.Reset(2);Assert.AreEqual(0,p.Current(1));Assert.AreEqual(0,p.BestCombo);Assert.AreEqual(2,p.Peak);}
 }
}
