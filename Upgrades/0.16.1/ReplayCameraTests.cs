using NUnit.Framework;
namespace TramIO {
 public class ReplayCameraTests {
  [Test] public void OverviewCentersArena(){var v=ReplayCameraView.Overview();Assert.AreEqual(48,v.X);Assert.AreEqual(48,v.Z);Assert.AreEqual(52,v.Size);}
  [Test] public void ZoomAndPanStayBounded(){var v=ReplayCameraView.Overview().Zoom(.001).Pan(100,-100);Assert.AreEqual(8,v.Size);Assert.AreEqual(0,v.X);Assert.AreEqual(96,v.Z);Assert.AreEqual(70,v.Zoom(100).Size);}
  [Test] public void DragRespectsCameraYaw(){var a=ReplayCameraView.Overview().Pan(.1,0);var b=ReplayCameraView.Overview().Rotate(90).Pan(.1,0);Assert.AreEqual(37.6,a.X,1e-8);Assert.AreEqual(48,a.Z,1e-8);Assert.AreEqual(48,b.X,1e-8);Assert.AreEqual(58.4,b.Z,1e-8);}
  [Test] public void RotationWraps(){Assert.AreEqual(315,ReplayCameraView.Overview().Rotate(-45).Yaw);Assert.AreEqual(0,ReplayCameraView.Overview().Rotate(720).Yaw);}
  [Test] public void FollowCyclesLiveSlotsAndFreeMode(){var r=new ReplayRider[6];r[1]=new ReplayRider(10,20,true);r[5]=new ReplayRider(30,40,true);Assert.AreEqual(1,ReplayCameraView.NextSlot(-1,r));Assert.AreEqual(5,ReplayCameraView.NextSlot(1,r));Assert.AreEqual(-1,ReplayCameraView.NextSlot(5,r));Assert.AreEqual(-1,ReplayCameraView.NextSlot(-1,new ReplayRider[6]));}
 }
}
