using NUnit.Framework;
using System.Collections.Generic;
namespace TramIO {
 public class CountryArenaTests {
  [TestCase(ArenaShape.Italy)][TestCase(ArenaShape.Japan)][TestCase(ArenaShape.Australia)][TestCase(ArenaShape.UnitedKingdom)][TestCase(ArenaShape.Madagascar)][TestCase(ArenaShape.India)][TestCase(ArenaShape.Iceland)][TestCase(ArenaShape.Mexico)][TestCase(ArenaShape.France)][TestCase(ArenaShape.Brazil)]
  public void CountryIsConnectedAndHasSixFullStarts(ArenaShape shape){
   var b=new Board(96,shape);var starts=ArenaRules.Starts(b);Assert.AreEqual(6,starts.Length);
   Assert.Greater(b.PlayableCount,1000);Assert.Less(b.PlayableCount,96*96);
   for(int i=0;i<6;i++)b.Seed(i+1,starts[i].x,starts[i].y,3);
   for(int i=1;i<=6;i++)Assert.AreEqual(49,b.Count(i));
   var seen=new HashSet<(int,int)>();var q=new Queue<(int,int)>();q.Enqueue(starts[0]);seen.Add(starts[0]);
   int[] dx={1,-1,0,0},dy={0,0,1,-1};while(q.Count>0){var p=q.Dequeue();for(int i=0;i<4;i++){var n=(p.Item1+dx[i],p.Item2+dy[i]);if(b.Inside(n.Item1,n.Item2)&&seen.Add(n))q.Enqueue(n);}}
   Assert.AreEqual(b.PlayableCount,seen.Count);
  }
  [Test] public void SelectorWrapsBothWays(){Assert.AreEqual(ArenaShape.WildGenerated,MatchRules.NextShape(ArenaShape.Square,-1));Assert.AreEqual(ArenaShape.Square,MatchRules.NextShape(ArenaShape.WildGenerated,1));}
  [Test] public void FixedBotSpeed(){Assert.AreEqual(.86f,MatchRules.BotSpeed);}
 }
}
