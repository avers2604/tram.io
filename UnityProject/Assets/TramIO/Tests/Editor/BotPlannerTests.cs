using NUnit.Framework;
namespace TramIO {
 public class BotPlannerTests {
  [Test] public void ExpansionAvoidsArenaEdge(){var b=new Board(16);b.Seed(1,1,7,0);var p=new BotPlanner(16);Assert.IsTrue(p.TryExpansion(b,1,1.5,7.5,System.Math.PI,6,out double x,out double y));Assert.IsTrue(b.Inside((int)x,(int)y));Assert.Greater(x,1.5);}
  [Test] public void ExpansionFailsWhenNoNeutralOrEnemyLandReachable(){var b=new Board(16);b.Seed(1,8,8,16);var p=new BotPlanner(16);Assert.IsFalse(p.TryExpansion(b,1,8.5,8.5,0,6,out _,out _));}
  [Test] public void ExpansionDoesNotCrossOwnTrail(){var b=new Board(16);b.Seed(1,7,7,0);for(int y=0;y<16;y++)b.Trail(8,y,1);var p=new BotPlanner(16);Assert.IsTrue(p.TryExpansion(b,1,7.5,7.5,0,6,out double x,out _));Assert.Less(x,8);}
  [Test] public void ReturnFindsCurrentTerritoryNotOldSpawn(){var b=new Board(16);b.Seed(1,11,8,1);var p=new BotPlanner(16);Assert.IsTrue(p.TryReturn(b,1,7,8,out int x,out int y));Assert.AreEqual(8,x);Assert.AreEqual(8,y);}
  [Test] public void ReturnAvoidsOwnTrail(){var b=new Board(16);b.Seed(1,11,8,0);b.Trail(8,8,1);var p=new BotPlanner(16);Assert.IsTrue(p.TryReturn(b,1,7,8,out int x,out int y));Assert.AreNotEqual(1,b.TrailAt(x,y));Assert.AreEqual(1,System.Math.Abs(x-7)+System.Math.Abs(y-8));}
  [Test] public void ReturnHandlesNoRemainingTerritory(){var b=new Board(16);var p=new BotPlanner(16);Assert.IsFalse(p.TryReturn(b,1,7,8,out _,out _));}
  [Test] public void ReturnCanLeaveCurrentTrailCell(){var b=new Board(16);b.Seed(1,9,8,0);b.Trail(7,8,1);var p=new BotPlanner(16);Assert.IsTrue(p.TryReturn(b,1,7,8,out int x,out int y));Assert.AreEqual(8,x);Assert.AreEqual(8,y);}
  [Test] public void AttackFindsReachableEnemyTrailNotOwn(){var b=new Board(20);b.Trail(9,8,1);b.Trail(8,11,2);var p=new BotPlanner(20);Assert.IsTrue(p.TryAttack(b,1,8,8,5,out int x,out int y));Assert.AreEqual(8,x);Assert.AreEqual(11,y);}
  [Test] public void AttackRejectsTrailOutsideAwareness(){var b=new Board(20);b.Trail(15,8,2);var p=new BotPlanner(20);Assert.IsFalse(p.TryAttack(b,1,8,8,4,out _,out _));}
  [Test] public void AttackRejectsBlockedDirectRoute(){var b=new Board(20);b.Trail(9,8,1);b.Trail(11,8,2);var p=new BotPlanner(20);Assert.IsFalse(p.TryAttack(b,1,8,8,5,out _,out _));}
  [Test] public void DefenderReturnsEarlierThanExpander(){Assert.Less(BotProfile.For(4).MaxExcursion,BotProfile.For(3).MaxExcursion);}
  [Test] public void HunterHasHigherAggressionThanDefender(){Assert.Greater(BotProfile.For(2).Aggression,BotProfile.For(4).Aggression);}
  [Test] public void ReturnReportsAlreadyAtHome(){var b=new Board(16);b.Seed(1,7,8,0);var p=new BotPlanner(16);Assert.IsTrue(p.TryReturn(b,1,7,8,out int x,out int y));Assert.AreEqual(7,x);Assert.AreEqual(8,y);}
 }
}
