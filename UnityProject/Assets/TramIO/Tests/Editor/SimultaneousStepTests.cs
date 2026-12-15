using NUnit.Framework;
namespace TramIO {
 public class SimultaneousStepTests {
  [Test] public void MutualTrailCutsEliminateBoth(){var b=new Board(12);b.Trail(4,4,1);b.Trail(7,7,2);var s=new CollisionBatch(6);s.Resolve(b,new[]{new CellMove(1,7,7),new CellMove(2,4,4)});Assert.IsTrue(s.Dead(1));Assert.IsTrue(s.Dead(2));Assert.AreEqual(2,s.Actor(1));Assert.AreEqual(1,s.Actor(2));}
  [Test] public void ReversingMoveOrderDoesNotChangeCuts(){var b=new Board(12);b.Trail(5,5,3);var a=new CollisionBatch(6);var c=new CollisionBatch(6);a.Resolve(b,new[]{new CellMove(1,5,5),new CellMove(2,5,5)});c.Resolve(b,new[]{new CellMove(2,5,5),new CellMove(1,5,5)});for(int i=1;i<=6;i++){Assert.AreEqual(a.Dead(i),c.Dead(i));Assert.AreEqual(a.Actor(i),c.Actor(i));}Assert.IsTrue(a.Dead(3));Assert.AreEqual(0,a.Actor(3));}
  [Test] public void NewTrailsInSameCellEliminateBoth(){var b=new Board(12);var s=new CollisionBatch(6);s.Resolve(b,new[]{new CellMove(1,5,5),new CellMove(2,5,5)});Assert.IsTrue(s.Dead(1));Assert.IsTrue(s.Dead(2));}
  [Test] public void OwnTrailIsFatal(){var b=new Board(12);b.Trail(5,5,1);var s=new CollisionBatch(6);s.Resolve(b,new[]{new CellMove(1,5,5)});Assert.IsTrue(s.Dead(1));Assert.AreEqual(0,s.Actor(1));}
  [Test] public void BoundaryDeathHasNoKiller(){var b=new Board(12);var s=new CollisionBatch(6);s.Resolve(b,new[]{new CellMove(1,-1,5,true)});Assert.IsTrue(s.Dead(1));Assert.AreEqual(0,s.Actor(1));}
  [Test] public void ResetClearsPreviousDeaths(){var b=new Board(12);var s=new CollisionBatch(6);s.Resolve(b,new[]{new CellMove(1,-1,5,true)});s.Resolve(b,new[]{new CellMove(1,4,4)});Assert.IsFalse(s.Dead(1));}
  [TestCase(PlayMode.Classic,false,0,StepResult.Draw)]
  [TestCase(PlayMode.Classic,false,1,StepResult.Loss)]
  [TestCase(PlayMode.Classic,true,1,StepResult.Win)]
  [TestCase(PlayMode.Endless,true,1,StepResult.Continue)]
  [TestCase(PlayMode.Observer,false,0,StepResult.Continue)]
  public void ResultUsesAllDeaths(PlayMode mode,bool alive,int live,StepResult expected){Assert.AreEqual(expected,StepOutcome.Evaluate(alive,live,mode));}
  static void Ring(Board b,int id,int x1,int y1,int x2,int y2){for(int x=x1;x<=x2;x++){b.Trail(x,y1,id);b.Trail(x,y2,id);}for(int y=y1+1;y<y2;y++){b.Trail(x1,y,id);b.Trail(x2,y,id);}}
  [Test] public void OverlappingCapturesAreOrderIndependent(){var a=new Board(20);var b=new Board(20);foreach(var board in new[]{a,b}){Ring(board,1,2,2,16,16);Ring(board,2,5,5,10,10);}a.CaptureTogether(new[]{1,2},2);b.CaptureTogether(new[]{2,1},2);for(int y=0;y<20;y++)for(int x=0;x<20;x++){Assert.AreEqual(a.Owner(x,y),b.Owner(x,y));Assert.AreEqual(a.TrailAt(x,y),b.TrailAt(x,y));}Assert.AreEqual(0,a.Owner(7,7));Assert.AreEqual(1,a.Owner(3,3));}
  [Test] public void SimultaneousCaptureReportsCutBeforeClearingClosingTrails(){var b=new Board(20);Ring(b,1,2,2,16,16);Ring(b,2,5,5,10,10);var r=b.CaptureTogether(new[]{1,2},2);Assert.IsTrue(r.Dead(2));Assert.AreEqual(1,r.Actor(2));Assert.AreEqual(0,b.TrailAt(5,5));}
  [Test] public void SingleCaptureRetainsOriginalResult(){var a=new Board(20);var b=new Board(20);foreach(var board in new[]{a,b}){Ring(board,1,2,2,16,16);board.Trail(5,5,2);}a.Capture(1);var r=b.CaptureTogether(new[]{1,0},1);Assert.IsTrue(r.Dead(2));for(int y=0;y<20;y++)for(int x=0;x<20;x++){Assert.AreEqual(a.Owner(x,y),b.Owner(x,y));Assert.AreEqual(a.TrailAt(x,y),b.TrailAt(x,y));}}
 }
}
