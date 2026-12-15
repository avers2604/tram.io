using NUnit.Framework;
namespace TramIO {
 public class BotThreatTests {
  static BotThreat Threat(params RivalMotion[] rivals)=>new BotThreat(1,8.5,8.5,10,8,rivals);
  [Test] public void ApproachingRivalThreatensTrail(){var b=new Board(24);b.Trail(10,8,1);Assert.IsTrue(Threat(new RivalMotion(2,14.5,8.5,-8,0)).TrailThreatened(b));}
  [Test] public void DepartingRivalDoesNotThreatenTrail(){var b=new Board(24);b.Trail(10,8,1);Assert.IsFalse(Threat(new RivalMotion(2,14.5,8.5,8,0)).TrailThreatened(b));}
  [Test] public void EnemyTrailIsNotOurVulnerability(){var b=new Board(24);b.Trail(10,8,3);Assert.IsFalse(Threat(new RivalMotion(2,14.5,8.5,-8,0)).TrailThreatened(b));}
  [Test] public void DistantRivalIsIgnored(){var b=new Board(32);b.Trail(20,8,1);Assert.IsFalse(Threat(new RivalMotion(2,20.5,8.5,0,0)).TrailThreatened(b));}
  [Test] public void OwnMotionIsIgnored(){var b=new Board(24);b.Trail(10,8,1);Assert.IsFalse(Threat(new RivalMotion(1,10.5,8.5,0,0)).TrailThreatened(b));}
  [Test] public void EmptySnapshotIsSafe(){Assert.AreEqual(0,default(BotThreat).PenaltyAt(10,8,2));}
  [Test] public void ForecastPrefersRouteAwayFromRival(){var t=Threat(new RivalMotion(2,14.5,8.5,-8,0));Assert.Greater(t.PenaltyAt(11.5,8.5,3),t.PenaltyAt(5.5,8.5,3));}
  [Test] public void SnapshotOrderDoesNotChangePenalty(){var a=new RivalMotion(2,14.5,8.5,-8,0);var b=new RivalMotion(3,10.5,10.5,0,-8);Assert.AreEqual(Threat(a,b).PenaltyAt(10,8,2),Threat(b,a).PenaltyAt(10,8,2));}
  [Test] public void InvalidArenaCellIsNotThreatened(){var mask=new bool[24*24];mask[8*24+8]=true;var b=new Board(24,mask);b.Trail(10,8,1);Assert.IsFalse(Threat(new RivalMotion(2,14.5,8.5,-8,0)).TrailThreatened(b));}
 }
}
