using NUnit.Framework;
using System.Linq;
using System.Collections.Generic;
namespace TramIO {
 public class CreativeModesTests {
  [TestCase(0)][TestCase(1)][TestCase(42)][TestCase(int.MaxValue)]
  public void GeneratedArenaIsConnectedAndHasSixSafeStarts(int seed){
   var board=new Board(96,ArenaShape.Generated,seed); var starts=ArenaRules.Starts(board);
   var seen=new HashSet<(int,int)>();var queue=new Queue<(int,int)>();seen.Add(starts[0]);queue.Enqueue(starts[0]);
   while(queue.Count>0){var p=queue.Dequeue();foreach(var n in new[]{(p.Item1+1,p.Item2),(p.Item1-1,p.Item2),(p.Item1,p.Item2+1),(p.Item1,p.Item2-1)})if(board.Inside(n.Item1,n.Item2)&&seen.Add(n))queue.Enqueue(n);}
   Assert.AreEqual(board.PlayableCount,seen.Count);for(int i=0;i<6;i++)board.Seed(i+1,starts[i].x,starts[i].y,3);for(int i=1;i<=6;i++)Assert.AreEqual(49,board.Count(i));
  }
  [Test] public void SeedIsRepeatableAndChangesShape(){var a=new Board(96,ArenaShape.Generated,3);var b=new Board(96,ArenaShape.Generated,3);var c=new Board(96,ArenaShape.Generated,4);int diff=0;for(int y=0;y<96;y++)for(int x=0;x<96;x++){Assert.AreEqual(a.Inside(x,y),b.Inside(x,y));if(a.Inside(x,y)!=c.Inside(x,y))diff++;}Assert.Greater(diff,0);}
  [TestCase(10,9,1)][TestCase(9,10,-1)][TestCase(10,10,0)] public void TimedResultUsesTerritoryAndReportsTies(int player,int opponent,int outcome){Assert.AreEqual(outcome,CreativeRules.CompareTerritory(player,opponent));}
  [Test] public void ClockEndsAtThreeMinutes(){Assert.IsFalse(CreativeRules.TimeExpired(179.99f));Assert.IsTrue(CreativeRules.TimeExpired(180));}
  [Test] public void HistoryIsBoundedAndRecordsStatistics(){var s=new LocalHistory();for(int i=0;i<30;i++)s.Add(new MatchEntry{peak=i,kills=2,win=i%2==0});Assert.AreEqual(30,s.matches);Assert.AreEqual(15,s.wins);Assert.AreEqual(60,s.kills);Assert.AreEqual(20,s.entries.Count);Assert.AreEqual(29,s.entries[0].peak);Assert.AreEqual(29,s.best);}
 }
}
