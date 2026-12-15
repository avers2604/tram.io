using NUnit.Framework;
namespace TramIO {
 public class BoardTests {
  [Test] public void ClosedLoopCapturesInteriorAndTrail() {
   var b=new Board(12); b.Seed(1,3,3,1);
   for(int x=5;x<=8;x++) b.Trail(x,3,1);
   for(int y=4;y<=7;y++) b.Trail(8,y,1);
   for(int x=7;x>=3;x--) b.Trail(x,7,1);
   for(int y=6;y>=5;y--) b.Trail(3,y,1);
   b.Capture(1); Assert.AreEqual(1,b.Owner(6,5)); Assert.AreEqual(1,b.Owner(8,7)); Assert.AreEqual(0,b.Owner(0,0)); Assert.AreEqual(0,b.TrailAt(8,7));
  }
  [Test] public void OpenTrailDoesNotClaimUnboundedArea() {
   var b=new Board(12); b.Seed(1,3,3,1); b.Trail(5,3,1); b.Capture(1);
   Assert.AreEqual(0,b.Owner(8,8)); Assert.AreEqual(1,b.Owner(5,3));
  }
  [Test] public void CapturingEnemyLandTransfersOwnership() {
   var b=new Board(12); b.Seed(2,7,7,0); b.Seed(1,3,3,0);
   for(int x=3;x<=9;x++){b.Trail(x,3,1);b.Trail(x,9,1);} for(int y=4;y<9;y++){b.Trail(3,y,1);b.Trail(9,y,1);} b.Capture(1);
   Assert.AreEqual(1,b.Owner(7,7)); Assert.AreEqual(0,b.Count(2));
  }
  [Test] public void EliminationClearsOnlyThatPlayersLandAndTrail() {
   var b=new Board(12); b.Seed(1,2,2,1); b.Seed(2,8,8,1); b.Trail(5,5,1); b.Trail(6,6,2); b.Remove(1);
   Assert.AreEqual(0,b.Count(1)); Assert.AreEqual(0,b.TrailAt(5,5)); Assert.AreEqual(9,b.Count(2)); Assert.AreEqual(2,b.TrailAt(6,6));
  }
 }
}
