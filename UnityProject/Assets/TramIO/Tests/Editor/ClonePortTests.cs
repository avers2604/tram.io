using NUnit.Framework;
namespace TramIO {
 public class ClonePortTests {
  [Test] public void CaptureReportsEnemyTrailAndClearsIt(){
   var b=new Board(12);b.Seed(1,3,3,0);b.Seed(2,10,10,0);
   for(int x=3;x<=8;x++){b.Trail(x,3,1);b.Trail(x,8,1);}for(int y=4;y<8;y++){b.Trail(3,y,1);b.Trail(8,y,1);}
   b.Trail(5,5,2);var victims=b.Capture(1);CollectionAssert.AreEquivalent(new[]{2},victims);Assert.AreEqual(0,b.TrailAt(5,5));Assert.AreEqual(1,b.Owner(5,5));
  }
  [Test] public void RepeatedCaptureDoesNotReuseStaleVisitedState(){var b=new Board(12);b.Seed(1,2,2,1);b.Trail(4,2,1);b.Capture(1);b.Seed(2,9,9,1);b.Trail(7,9,2);b.Capture(2);Assert.AreEqual(1,b.Owner(4,2));Assert.AreEqual(2,b.Owner(7,9));Assert.AreEqual(0,b.Owner(6,6));}
  [Test] public void SteeringRejectsImmediateSelfTrail(){var b=new Board(30);b.Trail(11,10,1);b.Trail(12,10,1);var a=CloneBotSteering.Choose(b,1,10.5,10.5,0,0,false,.5);Assert.Greater(System.Math.Abs(a),.3);}
  [Test] public void SteeringTurnsAwayFromWall(){var b=new Board(30);var a=CloneBotSteering.Choose(b,1,29.7,15.5,0,0,false,.5);Assert.Less(System.Math.Cos(a),.01);}
  [Test] public void SteeringKeepsClearDesiredHeading(){var b=new Board(60);var a=CloneBotSteering.Choose(b,1,30.5,30.5,0,0,false,.5);Assert.AreEqual(0,a,.001);}
 }
}
